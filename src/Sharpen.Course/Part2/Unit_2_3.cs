namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.3, Properties: members that look like fields from outside but run code, from get and set through
/// auto-properties, read-only and init properties, computed properties and checking values in a setter, to C# 14's field
/// keyword, for someone who has just learned to keep fields private in unit 2.2. Constructors and object initializers
/// only arrive in unit 2.4, so every property gets its value from its starting value or the class's own methods.
/// </summary>
internal static class Unit_2_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyProperties(),
        GetAndSet(),
        AutoProperties(),
        ReadOnlyProperties(),
        InitSetOnce(),
        ComputedProperties(),
        CheckingValuesInASetter(),
        TheFieldKeyword(),
        ProjectTheStatBlock(),
    ];

    private static LessonContent WhyProperties() => new()
    {
        LessonId = "2.3.1",
        Concept = """
            Unit 2.2 locked every field away and let other code in through methods: Earn and Spend to change the gold, GetGold to read it. That keeps an object's rules, but it makes simple things wordy. Knocking 12 off a health kept that way takes `hero.SetHealth(hero.GetHealth() - 12);`. A public field would let you write `hero.Health -= 12;`, but then nothing stops `hero.Health = -500;` either. This lesson shows C#'s way of having both.

            A **property** is a member that looks like a field from outside, but runs code when it's read or set. Other code uses it just like a field, with no brackets. Inside, the class decides what reading it and setting it do, so it can keep its rules.

            **Why you'd want it.** Health changes all over a game: wolves bite, potions heal, traps spring. With a property, each of those places writes the natural line, `hero.Health -= 12;`, and the Hero class still makes sure the health never drops below 0.

            Think of a town gate. From the road it's just a way in: carts roll through as if the wall weren't there. But a guard stands in it, and every cart is looked at on its way past. A public field is a gap in the wall with no guard. A property is the gate.

            **A property that keeps a rule:**

            ```
            var hero = new Hero();
            hero.Health -= 130;
            Console.WriteLine($"Health: {hero.Health}");
            hero.Health += 25;
            Console.WriteLine($"Health: {hero.Health}");

            class Hero
            {
                private int _health = 100;

                public int Health
                {
                    get { return _health; }
                    set { _health = Math.Max(value, 0); }
                }
            }
            ```

            ```text
            Health: 0
            Health: 25
            ```

            **Piece by piece:**

            - `private int _health = 100;` is a private field, as in unit 2.2. It's where the health is really kept.
            - `public int Health` starts the property: public, its type, and its name in PascalCase, the field's name without the underscore. There are no brackets after the name. That's how C# tells a property from a method.
            - `get { return _health; }` is code that runs whenever something reads Health. Like a method with a return value, it hands back an int: the field.
            - `set { _health = Math.Max(value, 0); }` is code that runs whenever something gives Health a value. `value` is the value being given. Math.Max (lesson 1.10.3) makes it at least 0, and the answer is stored in the field.
            - At the top, `hero.Health -= 130;` reads the health, 100, takes 130 off, and gives Health the answer, -30. The set code stores 0 instead.

            The next lesson takes get and set apart properly.

            **You've used properties already.** `name.Length`, a StringBuilder's `Length` and a date's `Year` are all properties: they read like data, with no brackets, but code runs. As lesson 1.17.1 said, a DateTime doesn't keep its year anywhere; the year is worked out from the date when you ask for it.

            **The rules:**

            1. Keep the value in a private field, named with an underscore: `_health`.
            2. Write a public property for it: its type, its name in PascalCase, and braces, with no brackets after the name.
            3. In get, return the field. In set, store `value` in the field, checking it first if there's a rule.
            4. Outside the class, use the property as you'd use a field: read it, set it with =, and use += and -= on it.
            5. Inside the class, the class's own methods can use the property by name too, and its rule applies to them as well.

            **Common mistakes:**

            - Brackets after a property: `hero.Health()` is **CS1955**, Non-invocable member 'Hero.Health' cannot be used like a method. A property is used without brackets.
            - The same name for the field and the property: **CS0102**, The type 'Hero' already contains a definition for 'Health'. The field is `_health`; the property is `Health`.
            - Using the field from outside: `hero._health` is **CS0122**, as in lesson 2.2.1. Use the property.
            """,
        UnderTheHood = """
            A property doesn't hold anything itself. When the compiler meets Health, it writes two hidden methods, one holding the get code and one holding the set code, and turns every use of the property into a call. `hero.Health -= 130;` becomes, roughly, "call the get method, take 130 off the answer, call the set method with that". That's how a property keeps its rule: no change can get past the set code.

            Calls sound slow, but these aren't. When the program runs, the JIT compiler (lesson 1.18.1) usually copies small get and set code straight into the code that uses it, so reading `hero.Health` is as quick as reading a field.

            Professional C# keeps every field private and shares data through properties, for two more reasons. Much of .NET works with properties, not fields: System.Text.Json, which saves games to files in unit 4.8, saves an object's public properties and leaves its fields out unless you ask. And if a public field later needs a rule, turning it into a property means every program that used the field has to be compiled again. Your own programs recompile in a moment, but code that other people use can't change so easily, so it uses properties from the start.
            """,
        Examples =
        [
            new WorkedExample(
                "A health that never goes below 0",
                """
                var hero = new Hero();
                hero.Health -= 130;
                Console.WriteLine($"Health: {hero.Health}");
                hero.Health += 25;
                Console.WriteLine($"Health: {hero.Health}");

                class Hero
                {
                    private int _health = 100;

                    public int Health
                    {
                        get { return _health; }
                        set { _health = Math.Max(value, 0); }
                    }
                }
                """,
                """
                This prints `Health: 0` and then `Health: 25`.

                `hero.Health -= 130;` runs the get code to read 100, works out -30, and runs the set code with -30 as `value`. Math.Max gives 0, and that's what's stored. The next line reads 0, adds 25 and sets 25, which passes the check as it is.

                From the top of the program, Health looks exactly like a field. Only the Hero class knows a rule is being kept.

                **Try this:** add `hero.Health = -500;` and print the health again. Then try `hero._health = -500;` and read the error, CS0122.
                """),
            new WorkedExample(
                "A lantern's oil",
                """
                var lantern = new Lantern();
                lantern.Oil -= 30;
                Console.WriteLine($"Oil: {lantern.Oil}");
                lantern.Oil = 250;
                Console.WriteLine($"Oil: {lantern.Oil}");

                class Lantern
                {
                    // Rule: 0 <= _oil <= 100
                    private int _oil = 50;

                    public int Oil
                    {
                        get { return _oil; }
                        set { _oil = Math.Clamp(value, 0, 100); }
                    }
                }
                """,
                """
                This prints `Oil: 20` and then `Oil: 100`.

                A lantern holds at most 100 units of oil, and never less than none. `Math.Clamp(value, 0, 100)` keeps both ends of that rule at once (lesson 2.2.3): 20 is fine as it is, and 250 becomes 100.

                The comment at the top of the class writes the rule down, as unit 2.2 did, so anyone changing the class later knows what the property keeps.

                **Try this:** add `lantern.Oil += 1000;` and then `lantern.Oil -= 1000;`, printing after each.
                """),
            new WorkedExample(
                "Properties you've already used",
                """
                string name = "Ayla";
                Console.WriteLine(name.Length);

                var log = new System.Text.StringBuilder();
                log.Append("Ayla fires. Bram blocks.");
                Console.WriteLine(log.Length);
                log.Length = 11;
                Console.WriteLine(log.ToString());
                """,
                """
                This prints `4`, then `24`, then `Ayla fires.`.

                `name.Length` and `log.Length` are properties: no brackets, but code inside .NET runs to answer them. A StringBuilder's Length has a set as well as a get, and its set code does real work: setting Length to 11 cuts the text down to its first 11 characters.

                You can't set a string's Length, because strings never change (lesson 1.9.6). Lesson 2.3.4 shows how to write properties like that, which can be read but not set.

                **Try this:** set `log.Length = 0;` and print the log. What's left?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Health = -20;
                Console.WriteLine(hero.Health);

                class Hero
                {
                    private int _health = 100;

                    public int Health
                    {
                        get { return _health; }
                        set { _health = Math.Max(value, 0); }
                    }
                }
                """,
                "What does this print?",
                ["0", "-20", "100", "80"],
                0,
                "Setting Health runs the set code with -20 as value. Math.Max(-20, 0) is 0, so 0 is stored, and reading Health returns it."),
            new PredictQuestion(
                """
                var lantern = new Lantern();
                lantern.Oil += 30;
                lantern.Oil += 30;
                Console.WriteLine(lantern.Oil);

                class Lantern
                {
                    private int _oil = 50;

                    public int Oil
                    {
                        get { return _oil; }
                        set { _oil = Math.Min(value, 100); }
                    }
                }
                """,
                "What does this print?",
                ["100", "110", "80", "50"],
                0,
                "The first line makes 80, which is stored as it is. The second works out 110, and the set code stores Math.Min(110, 100), which is 100."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero.Health());

                class Hero
                {
                    private int _health = 100;

                    public int Health
                    {
                        get { return _health; }
                        set { _health = Math.Max(value, 0); }
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS1955: a property is used without brackets", "It prints 100", "Error CS0122: Health is private", "It prints Health"],
                0,
                "Health is a property, not a method, so it can't be called with brackets. hero.Health on its own reads it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Use the property",
                Prompt = """
                    Hero has a Health property. At the top, take 30 off the hero's health with `-=`, then print it, so the program prints:

                    ```text
                    Health: 70
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    // Take 30 off the hero's health here, then print it.

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(value, 0); }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 70",
                MustContain = ["hero.Health -= 30"],
                MustNotContain = ["Health: 70"],
                Hint = "Use the property just like a field: hero.Health -= 30; and then $\"Health: {hero.Health}\" inside a WriteLine.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 30;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A lantern from scratch",
                Prompt = """
                    Write a class `Lantern` with a private field `_oil` starting at 50, and a public property `Oil`. Its get returns the field. Its set stores the value kept between 0 and 100, with `Math.Clamp`. At the top, make a lantern, take 20 off its oil and print it, then set its oil to 250 and print it again:

                    ```text
                    Oil: 30
                    Oil: 100
                    ```
                    """,
                ExpectedOutput = "Oil: 30\nOil: 100",
                MustContain = ["private int _oil", "public int Oil", "Math.Clamp(value"],
                MustNotContain = ["Oil: 30", "Oil: 100"],
                Hint = "Copy the shape of the Hero class: a private field, then public int Oil with get { return _oil; } and a set that stores Math.Clamp(value, 0, 100).",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Oil -= 20;
                    Console.WriteLine($"Oil: {lantern.Oil}");
                    lantern.Oil = 250;
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern
                    {
                        // Rule: 0 <= _oil <= 100
                        private int _oil = 50;

                        public int Oil
                        {
                            get { return _oil; }
                            set { _oil = Math.Clamp(value, 0, 100); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "From field to property",
                Prompt = """
                    This quiver ends up with -13 arrows, because its public field takes any number. Keep the count in a private field `_arrows` instead, and make `Arrows` a property whose set never stores less than 0. Don't change the code at the top. It should print:

                    ```text
                    Arrows: 0
                    ```
                    """,
                StarterCode = """
                    var quiver = new Quiver();
                    quiver.Arrows -= 5;
                    quiver.Arrows -= 20;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        public int Arrows = 12;
                    }
                    """,
                ExpectedOutput = "Arrows: 0",
                MustContain = ["private int _arrows", "public int Arrows"],
                Hint = "The field becomes private int _arrows = 12;. The property's set stores Math.Max(value, 0) in it.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Arrows -= 5;
                    quiver.Arrows -= 20;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        // Rule: _arrows >= 0
                        private int _arrows = 12;

                        public int Arrows
                        {
                            get { return _arrows; }
                            set { _arrows = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A torch burns down",
                Prompt = """
                    Write a class `Torch` with a private field `_fuel` starting at 3, and a property `Fuel` that never stores less than 0. At the top, make a torch and use a loop that runs 5 times, taking 1 off its fuel and printing it each time:

                    ```text
                    Fuel: 2
                    Fuel: 1
                    Fuel: 0
                    Fuel: 0
                    Fuel: 0
                    ```
                    """,
                ExpectedOutput = "Fuel: 2\nFuel: 1\nFuel: 0\nFuel: 0\nFuel: 0",
                MustContain = ["private int _fuel", "public int Fuel", "for ("],
                MustNotContain = ["Fuel: 2", "Fuel: 0"],
                Hint = "Inside the loop: torch.Fuel -= 1; then print it. Once the fuel is 0, taking 1 off makes -1, and the set stores 0 instead.",
                Solution = """
                    var torch = new Torch();
                    for (int i = 0; i < 5; i++)
                    {
                        torch.Fuel -= 1;
                        Console.WriteLine($"Fuel: {torch.Fuel}");
                    }

                    class Torch
                    {
                        // Rule: _fuel >= 0
                        private int _fuel = 3;

                        public int Fuel
                        {
                            get { return _fuel; }
                            set { _fuel = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a wolf",
                Prompt = """
                    Without looking back, write a class `Wolf` with a private field `_health` starting at 40, and a property `Health` that never stores less than 0. At the top, make a wolf, then use a loop to take 15 off its health three times, printing it each time:

                    ```text
                    Wolf health: 25
                    Wolf health: 10
                    Wolf health: 0
                    ```
                    """,
                ExpectedOutput = "Wolf health: 25\nWolf health: 10\nWolf health: 0",
                MustContain = ["private int _health", "public int Health", "set"],
                MustNotContain = ["health: 25", "health: 10"],
                Hint = "A property has its type and name, then braces holding get, which returns the field, and set, which stores Math.Max(value, 0).",
                Solution = """
                    var wolf = new Wolf();
                    for (int i = 0; i < 3; i++)
                    {
                        wolf.Health -= 15;
                        Console.WriteLine($"Wolf health: {wolf.Health}");
                    }

                    class Wolf
                    {
                        // Rule: _health >= 0
                        private int _health = 40;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Goodbye, GetMorale",
                Prompt = """
                    This camp shares its morale through two methods, GetMorale and SetMorale, which makes the code at the top hard to read. Replace both methods with a property `Morale` that keeps the same rule, and change the top to use `camp.Morale += 30;` and `camp.Morale -= 200;`. It should still print:

                    ```text
                    Morale: 80
                    Morale: 0
                    ```
                    """,
                StarterCode = """
                    var camp = new Camp();
                    camp.SetMorale(camp.GetMorale() + 30);
                    Console.WriteLine($"Morale: {camp.GetMorale()}");
                    camp.SetMorale(camp.GetMorale() - 200);
                    Console.WriteLine($"Morale: {camp.GetMorale()}");

                    class Camp
                    {
                        // Rule: 0 <= _morale <= 100
                        private int _morale = 50;

                        public int GetMorale()
                        {
                            return _morale;
                        }

                        public void SetMorale(int morale)
                        {
                            _morale = Math.Clamp(morale, 0, 100);
                        }
                    }
                    """,
                ExpectedOutput = "Morale: 80\nMorale: 0",
                MustContain = ["public int Morale", "camp.Morale += 30", "camp.Morale -= 200"],
                MustNotContain = ["GetMorale", "SetMorale"],
                Hint = "GetMorale's body becomes the get, and SetMorale's body becomes the set, with value in place of the parameter.",
                Solution = """
                    var camp = new Camp();
                    camp.Morale += 30;
                    Console.WriteLine($"Morale: {camp.Morale}");
                    camp.Morale -= 200;
                    Console.WriteLine($"Morale: {camp.Morale}");

                    class Camp
                    {
                        // Rule: 0 <= _morale <= 100
                        private int _morale = 50;

                        public int Morale
                        {
                            get { return _morale; }
                            set { _morale = Math.Clamp(value, 0, 100); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The campfire",
                Prompt = """
                    Write a class `Campfire` with a private field `_wood` starting at 2, a property `Wood` that never stores less than 0, and a public method `Burn`. Burn prints `The fire is out.` if there's no wood. Otherwise it takes 1 off Wood, using the property, and prints `The fire crackles. Wood: ` and the wood left.

                    At the top, make a fire, add 1 to its wood with the property, then burn it four times:

                    ```text
                    The fire crackles. Wood: 2
                    The fire crackles. Wood: 1
                    The fire crackles. Wood: 0
                    The fire is out.
                    ```
                    """,
                ExpectedOutput = "The fire crackles. Wood: 2\nThe fire crackles. Wood: 1\nThe fire crackles. Wood: 0\nThe fire is out.",
                MustContain = ["private int _wood", "public int Wood", "public void Burn()", "Wood -= 1"],
                MustNotContain = ["Wood: 2", "Wood: 1"],
                Hint = "Inside Burn, use Wood by name, as you'd use a field: a guard clause for Wood == 0 first, then Wood -= 1;.",
                Solution = """
                    var fire = new Campfire();
                    fire.Wood += 1;
                    for (int i = 0; i < 4; i++)
                    {
                        fire.Burn();
                    }

                    class Campfire
                    {
                        // Rule: _wood >= 0
                        private int _wood = 2;

                        public int Wood
                        {
                            get { return _wood; }
                            set { _wood = Math.Max(value, 0); }
                        }

                        public void Burn()
                        {
                            if (Wood == 0)
                            {
                                Console.WriteLine("The fire is out.");
                                return;
                            }

                            Wood -= 1;
                            Console.WriteLine($"The fire crackles. Wood: {Wood}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A day of ups and downs",
                Prompt = """
                    Write a class `Hero` with a property `Health` kept between 0 and 100, starting at 100. At the top, go through this array of changes with foreach, adding each one to the hero's health with `+=` and printing what happened. Keep track of the lowest health the hero reached, and print it at the end:

                    ```
                    int[] changes = [-35, -35, 50, -90, 200];
                    ```

                    ```text
                    Change -35: health 65
                    Change -35: health 30
                    Change 50: health 80
                    Change -90: health 0
                    Change 200: health 100
                    Lowest health: 0
                    ```
                    """,
                ExpectedOutput = "Change -35: health 65\nChange -35: health 30\nChange 50: health 80\nChange -90: health 0\nChange 200: health 100\nLowest health: 0",
                MustContain = ["public int Health", "Math.Clamp(value", "foreach"],
                MustNotContain = ["health 65", "Lowest health: 0"],
                Hint = "Start the lowest at the hero's health before the loop. After each change, if the health is lower than the lowest so far, keep it (lesson 1.5.5).",
                Solution = """
                    var hero = new Hero();
                    int[] changes = [-35, -35, 50, -90, 200];
                    int lowest = hero.Health;

                    foreach (int change in changes)
                    {
                        hero.Health += change;
                        Console.WriteLine($"Change {change}: health {hero.Health}");
                        lowest = Math.Min(lowest, hero.Health);
                    }

                    Console.WriteLine($"Lowest health: {lowest}");

                    class Hero
                    {
                        // Rule: 0 <= _health <= 100
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Clamp(value, 0, 100); }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.1.d1",
                Prompt = """
                    The hero's health never changes, however much damage she takes. Find the bug in the property, so it prints:

                    ```text
                    Health: 70
                    Health: 0
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health -= 30;
                    Console.WriteLine($"Health: {hero.Health}");
                    hero.Health -= 90;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { Math.Max(value, 0); }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 70\nHealth: 0",
                Hint = "Math.Max works out an answer, but where does the answer go? The set has to store it in the field.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 30;
                    Console.WriteLine($"Health: {hero.Health}");
                    hero.Health -= 90;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.1.d2",
                Prompt = "This should print `Gold: 25`, but Sharpen reports **CS1955**: Non-invocable member 'Purse.Gold' cannot be used like a method. Fix it.",
                BrokenCode = """
                    var purse = new Purse();
                    purse.Gold += 15;
                    Console.WriteLine($"Gold: {purse.Gold()}");

                    class Purse
                    {
                        private int _gold = 10;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = Math.Max(value, 0); }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 25",
                Hint = "Gold is a property, so it's read like a field. Look for brackets that don't belong.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold += 15;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold = 10;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = Math.Max(value, 0); }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a property?",
                null,
                ["A member that looks like a field from outside, but runs code when it's read or set", "A field that only its own class can see", "A method that must always be called with brackets", "A variable declared at the top of the program"],
                0,
                "Other code reads and sets a property just like a field, but each time, the class's get or set code runs."),
            new QuizQuestion(
                "Why share a hero's health through a property instead of a public field?",
                null,
                ["The set code runs on every change, so the class can keep its rule", "Properties use less memory than fields", "A public field can't be read from outside its class", "Only properties can hold numbers"],
                0,
                "A public field takes any value from anywhere. A property's set code sees every new value, so it can make sure the health never drops below 0."),
            new QuizQuestion(
                "What's wrong with this line?",
                "int left = quiver.Arrows();",
                ["Arrows is a property, so it's used without brackets: CS1955", "Nothing: it reads the arrows", "A property can't be put in a variable", "It has to use the field: quiver._arrows"],
                0,
                "Brackets call a method. A property is read like a field: int left = quiver.Arrows;."),
            new QuizQuestion(
                "Which of these is a property?",
                null,
                ["name.Length", "name.ToUpper()", "Console.WriteLine(name)", "Math.Max(3, 9)"],
                0,
                "Length is read with no brackets, like data, but code inside .NET answers it. The others are methods, called with brackets."),
            new QuizQuestion(
                "A class keeps its health in a private field and shares it through a property. How are they usually named?",
                null,
                ["_health for the field, Health for the property", "Health for both", "health for the field, HEALTH for the property", "Health for the field, _health for the property"],
                0,
                "Private fields are camelCase with an underscore, and public members are PascalCase. Giving both the same name is CS0102."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.1.c1", "What is a property?", "A member that's used like a field from outside, but runs the class's code when it's read or set."),
            new RecapCard("2.3.1.c2", "How do you use a property from outside its class?", "Like a field, with no brackets: hero.Health -= 12; or Console.WriteLine(hero.Health);."),
            new RecapCard("2.3.1.c3", "Why share data through a property instead of a public field?", "Its set code runs on every change, so the class can keep its rules, such as health never going below 0."),
            new RecapCard("2.3.1.c4", "How are a property and its field usually named?", "Health for the public property, and _health for the private field it keeps the value in."),
        ],
    };

    private static LessonContent GetAndSet() => new()
    {
        LessonId = "2.3.2",
        Concept = """
            The get and set inside a property's braces are its **accessors**: small blocks of code that run at particular moments. This lesson looks at each one closely, and at the shorter way they're usually written.

            - The get accessor runs whenever code reads the property. It works like a method with no parameters that returns the property's type, so it must hand a value back with return.
            - The set accessor runs whenever code gives the property a value, with =, += or any of their relatives. It works like a void method with one parameter, and that parameter is always called `value`. It has the property's type.

            Programmers often call them the getter and the setter.

            The private field a property keeps its value in is its **backing field**. `_oil` is the backing field of Oil. Nothing joins the two except your code: the get reads the field, and the set writes it.

            **Why it matters.** Knowing exactly when each accessor runs is what lets you put a rule in the right place, and work out what a line such as `hero.Health -= 12;` really does in a fight: one read, a sum, and one write, with the set's rule checking the result.

            Think of the cloakroom at an inn. You never go behind the counter yourself. Hand your cloak over, and the attendant hangs it on the rack: that's set. Ask for it back, and the attendant fetches it: that's get. The rack, where the cloaks really hang, is the backing field.

            **Watching the accessors run:**

            ```
            var lantern = new Lantern();
            lantern.Oil -= 10;
            Console.WriteLine($"Oil: {lantern.Oil}");

            class Lantern
            {
                private int _oil = 50;

                public int Oil
                {
                    get
                    {
                        Console.WriteLine($"get: {_oil}");
                        return _oil;
                    }
                    set
                    {
                        Console.WriteLine($"set: {value}");
                        _oil = value;
                    }
                }
            }
            ```

            ```text
            get: 50
            set: 40
            get: 40
            Oil: 40
            ```

            **Piece by piece:**

            - Each accessor here has a block of two statements, just like a method body. The printing is only there so you can watch; real accessors stay quiet.
            - `lantern.Oil -= 10;` both reads and sets. get runs first and hands back 50, 10 is taken off, and then set runs with 40 as `value`.
            - The WriteLine reads Oil again, so get runs again. Its line comes out first, because the text has to be built before WriteLine can print it.

            **Short accessors.** When an accessor is a single statement or a single value, write it with =>, the way lesson 1.7.9 wrote short methods:

            ```
            public int Oil
            {
                get => _oil;
                set => _oil = Math.Clamp(value, 0, 100);
            }
            ```

            `get => _oil;` means the same as `get { return _oil; }`, and the set stores the clamped value, exactly as a block would. This is the style you'll see most in modern C#. Use a block when an accessor needs more than one statement.

            **The rules:**

            1. get returns a value of the property's type, on every path through it.
            2. set receives the new value in `value`, and usually stores it in the backing field.
            3. `value` only exists inside set.
            4. Inside get and set, use the backing field, never the property itself.
            5. +=, -=, ++ and -- on a property run get, then set.

            **Common mistakes:**

            - A get that doesn't return on every path: **CS0161**, 'Lantern.Oil.get': not all code paths return a value.
            - `value` inside get: **CS0103**, The name 'value' does not exist in the current context. Only set is handed a new value.
            - The property inside its own accessor: `get => Oil;` reads Oil, which runs get, which reads Oil, and so on for ever. It compiles, but when it runs, the calls pile up until the stack overflows (lesson 1.14.4), which ends the program and can close Sharpen too. Use the backing field: `get => _oil;`.
            - Passing a property with ref, as in `Refill(ref lantern.Oil);`: **CS0206**. ref needs a variable (lesson 1.13.3), and a property isn't one. Copy it into a variable first.
            """,
        UnderTheHood = """
            The compiler turns each accessor into an ordinary method. Oil's get becomes a method called get_Oil, which takes nothing and returns an int. Its set becomes set_Oil, a void method with one int parameter, and that parameter is named value. That's all value is: the set method's parameter, which is why it has the property's type and exists only inside set.

            Every use of the property becomes a call. `lantern.Oil -= 10;` becomes, roughly, `lantern.set_Oil(lantern.get_Oil() - 10);`, with lantern worked out only once. `lantern.Oil++` is the same: one get, one set.

            That also explains CS0206. A ref argument hands a method the place where a variable lives, so the method can change it there. A property has no such place: it's a pair of methods. Its backing field does have one, but the field is private, and the property's rules would be skipped if anyone changed it directly.

            get, set and value are only special inside a property. Anywhere else they're ordinary names, so a method can have a parameter called value, or a variable called get, without any trouble, though it would be confusing to read.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching the accessors run",
                """
                var lantern = new Lantern();
                lantern.Oil -= 10;
                Console.WriteLine($"Oil: {lantern.Oil}");

                class Lantern
                {
                    private int _oil = 50;

                    public int Oil
                    {
                        get
                        {
                            Console.WriteLine($"get: {_oil}");
                            return _oil;
                        }
                        set
                        {
                            Console.WriteLine($"set: {value}");
                            _oil = value;
                        }
                    }
                }
                """,
                """
                This prints `get: 50`, `set: 40`, `get: 40` and then `Oil: 40`.

                The first two lines come from one statement, `lantern.Oil -= 10;`: get to read the oil, then set to store the new amount. The last two come from the WriteLine, which reads Oil before it can print.

                **Try this:** change `-= 10` to `++`. You'll see get, then set with 51. Then change it to `= 10` and see that only set runs: a plain = doesn't need the old value.
                """),
            new WorkedExample(
                "Short accessors with =>",
                """
                var lantern = new Lantern();
                lantern.Oil += 80;
                Console.WriteLine($"Oil: {lantern.Oil}");
                lantern.Oil--;
                Console.WriteLine($"Oil: {lantern.Oil}");

                class Lantern
                {
                    // Rule: 0 <= _oil <= 100
                    private int _oil = 50;

                    public int Oil
                    {
                        get => _oil;
                        set => _oil = Math.Clamp(value, 0, 100);
                    }
                }
                """,
                """
                This prints `Oil: 100` and then `Oil: 99`.

                50 + 80 is 130, and the set stores Math.Clamp(130, 0, 100), which is 100. `lantern.Oil--` reads 100 and sets 99.

                Each accessor is one line: `get =>` and the value to return, `set =>` and the statement to run. The backing field `_oil` is the only place the oil is stored.

                **Try this:** add `lantern.Oil -= 500;` and print it. Which end of the clamp does that hit?
                """),
            new WorkedExample(
                "A set with two jobs",
                """
                var purse = new Purse();
                purse.Gold += 25;
                purse.Gold -= 40;
                purse.Gold -= 100;

                class Purse
                {
                    // Rule: _gold >= 0
                    private int _gold = 30;

                    public int Gold
                    {
                        get => _gold;
                        set
                        {
                            int newGold = Math.Max(value, 0);
                            Console.WriteLine($"Gold: {_gold} -> {newGold}");
                            _gold = newGold;
                        }
                    }
                }
                """,
                """
                This prints `Gold: 30 -> 55`, `Gold: 55 -> 15` and `Gold: 15 -> 0`.

                The get is short, so it uses =>. The set needs three statements, so it has a block: it works out the new gold, never below 0, writes a ledger line showing the old and new amounts, and only then stores the new amount. Before the last statement, `_gold` still holds the old gold, which is how the ledger line can show both.

                Every change to the gold, from anywhere in the game, gets its ledger line, because every change goes through set.

                **Try this:** add `purse.Gold = purse.Gold;` at the top. It runs get and then set, and prints a line where nothing changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var torch = new Torch();
                torch.Fuel += 5;

                class Torch
                {
                    private int _fuel = 3;

                    public int Fuel
                    {
                        get
                        {
                            Console.WriteLine("get");
                            return _fuel;
                        }
                        set
                        {
                            Console.WriteLine($"set {value}");
                            _fuel = value;
                        }
                    }
                }
                """,
                "What does this print?",
                ["get, then set 8", "set 8, then get", "Only set 8", "Only get"],
                0,
                "+= needs the old fuel before it can add 5, so get runs first. Then set runs with 3 + 5 as value."),
            new PredictQuestion(
                """
                class Shield
                {
                    private int _durability = 20;

                    public int Durability
                    {
                        get => value;
                        set => _durability = value;
                    }
                }
                """,
                "What happens when this is compiled?",
                ["Error CS0103: value doesn't exist inside get", "It compiles, and Durability always reads 20", "It compiles, and Durability reads whatever was last set", "Error CS0161: get doesn't return"],
                0,
                "value is the set accessor's parameter, so it only exists inside set. The get should return the backing field, _durability."),
            new PredictQuestion(
                """
                var lantern = new Lantern();
                lantern.Oil++;
                Console.WriteLine(lantern.Oil);

                class Lantern
                {
                    private int _oil = 100;

                    public int Oil
                    {
                        get => _oil;
                        set => _oil = Math.Clamp(value, 0, 100);
                    }
                }
                """,
                "What does this print?",
                ["100", "101", "99", "Error: ++ can't be used on a property"],
                0,
                "++ runs get, which gives 100, then set with 101. The set clamps that to 100."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Shorten the accessors",
                Prompt = """
                    This torch's accessors are written with blocks. Rewrite both with `=>`, so the get is `get => _fuel;`. The program prints the same as before:

                    ```text
                    Fuel: 5
                    Fuel: 10
                    ```
                    """,
                StarterCode = """
                    var torch = new Torch();
                    torch.Fuel -= 3;
                    Console.WriteLine($"Fuel: {torch.Fuel}");
                    torch.Fuel += 9;
                    Console.WriteLine($"Fuel: {torch.Fuel}");

                    class Torch
                    {
                        // Rule: 0 <= _fuel <= 10
                        private int _fuel = 8;

                        public int Fuel
                        {
                            get { return _fuel; }
                            set { _fuel = Math.Clamp(value, 0, 10); }
                        }
                    }
                    """,
                ExpectedOutput = "Fuel: 5\nFuel: 10",
                MustContain = ["get => _fuel;", "set => _fuel ="],
                MustNotContain = ["return _fuel"],
                Hint = "get => and then what get returns. set => and then the statement set runs, without its braces or its semicolon inside them.",
                Solution = """
                    var torch = new Torch();
                    torch.Fuel -= 3;
                    Console.WriteLine($"Fuel: {torch.Fuel}");
                    torch.Fuel += 9;
                    Console.WriteLine($"Fuel: {torch.Fuel}");

                    class Torch
                    {
                        // Rule: 0 <= _fuel <= 10
                        private int _fuel = 8;

                        public int Fuel
                        {
                            get => _fuel;
                            set => _fuel = Math.Clamp(value, 0, 10);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A shield",
                Prompt = """
                    Write a class `Shield` with a backing field `_durability` starting at 30, and a property `Durability` whose accessors are written with `=>`. Its set never stores less than 0. At the top, make a shield and take 12 off its durability twice, printing it each time:

                    ```text
                    Durability: 18
                    Durability: 6
                    ```
                    """,
                ExpectedOutput = "Durability: 18\nDurability: 6",
                MustContain = ["private int _durability", "get => _durability", "set => _durability ="],
                MustNotContain = ["Durability: 18", "Durability: 6"],
                Hint = "get => _durability; and set => _durability = Math.Max(value, 0);.",
                Solution = """
                    var shield = new Shield();
                    shield.Durability -= 12;
                    Console.WriteLine($"Durability: {shield.Durability}");
                    shield.Durability -= 12;
                    Console.WriteLine($"Durability: {shield.Durability}");

                    class Shield
                    {
                        // Rule: _durability >= 0
                        private int _durability = 30;

                        public int Durability
                        {
                            get => _durability;
                            set => _durability = Math.Max(value, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Watch the order",
                Prompt = """
                    Write a class `Chest` with a backing field `_gold` starting at 40, and a property `Gold`. Its get prints `(reading)` and then returns the field. Its set prints `(storing ` and the new value and `)`, then stores it. At the top, add 15 to a chest's gold with `+=`, then print `Gold: ` and its gold:

                    ```text
                    (reading)
                    (storing 55)
                    (reading)
                    Gold: 55
                    ```
                    """,
                ExpectedOutput = "(reading)\n(storing 55)\n(reading)\nGold: 55",
                MustContain = ["(reading)", "(storing {value})"],
                MustNotContain = ["(storing 55)", "Gold: 55"],
                Hint = "Both accessors need blocks, because each does two things: print, then return or store. In set, put value inside the interpolated string.",
                Solution = """
                    var chest = new Chest();
                    chest.Gold += 15;
                    Console.WriteLine($"Gold: {chest.Gold}");

                    class Chest
                    {
                        private int _gold = 40;

                        public int Gold
                        {
                            get
                            {
                                Console.WriteLine("(reading)");
                                return _gold;
                            }
                            set
                            {
                                Console.WriteLine($"(storing {value})");
                                _gold = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A set with a warning",
                Prompt = """
                    Give this hero's set a block, so that it stores the health just as it does now, and then prints `Ayla falls!` if the health it stored is 0. It should print:

                    ```text
                    Ayla falls!
                    Health: 0
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 60;
                    hero.Health -= 60;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        // Rule: _health >= 0
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(value, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla falls!\nHealth: 0",
                MustContain = ["_health = Math.Max(value, 0);"],
                Hint = "Inside set's braces: first the line that stores the health, then an if that checks _health == 0 and prints.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 60;
                    hero.Health -= 60;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        // Rule: _health >= 0
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set
                            {
                                _health = Math.Max(value, 0);
                                if (_health == 0)
                                {
                                    Console.WriteLine("Ayla falls!");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a quiver",
                Prompt = """
                    Without looking back, write a class `Quiver` with a backing field `_arrows` starting at 6, and a property `Arrows`, with accessors written with `=>`, that never stores less than 0 or more than 20. At the top, add 30 arrows and print, then take 25 off and print:

                    ```text
                    Arrows: 20
                    Arrows: 0
                    ```
                    """,
                ExpectedOutput = "Arrows: 20\nArrows: 0",
                MustContain = ["private int _arrows", "get =>", "set =>"],
                MustNotContain = ["Arrows: 20", "Arrows: 0"],
                Hint = "Math.Clamp(value, 0, 20) keeps both ends. The get returns _arrows.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Arrows += 30;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");
                    quiver.Arrows -= 25;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        // Rule: 0 <= _arrows <= 20
                        private int _arrows = 6;

                        public int Arrows
                        {
                            get => _arrows;
                            set => _arrows = Math.Clamp(value, 0, 20);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Level up, and down",
                Prompt = """
                    Write a class `Hero` with a backing field `_level` starting at 1, and a property `Level`, with `=>` accessors, kept between 1 and 10. At the top, make a hero called `hero` and use `hero.Level++` in a loop that runs 12 times, then print the level. Then take 20 off it and print it again:

                    ```text
                    Level: 10
                    Level: 1
                    ```
                    """,
                ExpectedOutput = "Level: 10\nLevel: 1",
                MustContain = ["hero.Level++", "private int _level", "set =>"],
                MustNotContain = ["Level: 10", "Level: 1\""],
                Hint = "Each ++ runs get and then set, and the set clamps with Math.Clamp(value, 1, 10), so the level stops at 10.",
                Solution = """
                    var hero = new Hero();
                    for (int i = 0; i < 12; i++)
                    {
                        hero.Level++;
                    }

                    Console.WriteLine($"Level: {hero.Level}");
                    hero.Level -= 20;
                    Console.WriteLine($"Level: {hero.Level}");

                    class Hero
                    {
                        // Rule: 1 <= _level <= 10
                        private int _level = 1;

                        public int Level
                        {
                            get => _level;
                            set => _level = Math.Clamp(value, 1, 10);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two properties, two rules",
                Prompt = """
                    Write a class `Hero` with two backing fields, `_health` starting at 100 and `_mana` starting at 40, and two properties with `=>` accessors: `Health`, kept between 0 and 100, and `Mana`, kept between 0 and 50. At the top, take 120 off the health and add 15 to the mana, and print both. Then add 35 to the health and take 20 off the mana, and print both again:

                    ```text
                    Health 0, mana 50
                    Health 35, mana 30
                    ```
                    """,
                ExpectedOutput = "Health 0, mana 50\nHealth 35, mana 30",
                MustContain = ["private int _health", "private int _mana", "get => _health", "get => _mana"],
                MustNotContain = ["Health 0", "mana 50"],
                Hint = "Each property has its own backing field and its own clamp. Check each get returns its own field, not the other one.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 120;
                    hero.Mana += 15;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    hero.Health += 35;
                    hero.Mana -= 20;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    class Hero
                    {
                        // Rules: 0 <= _health <= 100, and 0 <= _mana <= 50.
                        private int _health = 100;
                        private int _mana = 40;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, 100);
                        }

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Clamp(value, 0, 50);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The gold ledger",
                Prompt = """
                    Emberfall keeps a ledger of every coin. Write a class `Purse` with a backing field `_gold` starting at 20, and a property `Gold` whose set does four things: works out the new gold, never below 0; works out the change from the old gold; prints a ledger line if the gold really changed; and stores the new gold. A rise prints with a `+`, as in `+15 gold (now 35)`, and a fall with its minus sign, as in `-35 gold (now 0)`. No change prints nothing.

                    At the top, add 15, take 50, take 10, then add 7:

                    ```text
                    +15 gold (now 35)
                    -35 gold (now 0)
                    +7 gold (now 7)
                    ```
                    """,
                ExpectedOutput = "+15 gold (now 35)\n-35 gold (now 0)\n+7 gold (now 7)",
                MustContain = ["private int _gold", "set"],
                MustNotContain = ["gold (now 35)", "gold (now 0)"],
                Hint = "Work out newGold first, then int change = newGold - _gold; while _gold still holds the old amount. Print with \"+\" in front when change > 0, as it is when change < 0, and not at all when it's 0.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold += 15;
                    purse.Gold -= 50;
                    purse.Gold -= 10;
                    purse.Gold += 7;

                    class Purse
                    {
                        // Rule: _gold >= 0
                        private int _gold = 20;

                        public int Gold
                        {
                            get => _gold;
                            set
                            {
                                int newGold = Math.Max(value, 0);
                                int change = newGold - _gold;
                                if (change > 0)
                                {
                                    Console.WriteLine($"+{change} gold (now {newGold})");
                                }
                                else if (change < 0)
                                {
                                    Console.WriteLine($"{change} gold (now {newGold})");
                                }

                                _gold = newGold;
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
                Id = "2.3.2.d1",
                Prompt = "This should print `Durability: 15`, but Sharpen reports **CS0103**: The name 'value' does not exist in the current context. Fix the accessor that's wrong.",
                BrokenCode = """
                    var shield = new Shield();
                    shield.Durability -= 5;
                    Console.WriteLine($"Durability: {shield.Durability}");

                    class Shield
                    {
                        private int _durability = 20;

                        public int Durability
                        {
                            get => value;
                            set => _durability = Math.Max(value, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Durability: 15",
                Hint = "value only exists inside set. What should get hand back?",
                Solution = """
                    var shield = new Shield();
                    shield.Durability -= 5;
                    Console.WriteLine($"Durability: {shield.Durability}");

                    class Shield
                    {
                        private int _durability = 20;

                        public int Durability
                        {
                            get => _durability;
                            set => _durability = Math.Max(value, 0);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.2.d2",
                Prompt = """
                    The hero took 25 damage and spent 10 mana, but the health comes out wrong. Find the copying mistake, so it prints:

                    ```text
                    Health 75, mana 30
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health -= 25;
                    hero.Mana -= 10;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    class Hero
                    {
                        private int _health = 100;
                        private int _mana = 40;

                        public int Health
                        {
                            get => _mana;
                            set => _health = Math.Max(value, 0);
                        }

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Max(value, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Health 75, mana 30",
                Hint = "Read each get and ask: is that this property's own backing field?",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 25;
                    hero.Mana -= 10;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    class Hero
                    {
                        private int _health = 100;
                        private int _mana = 40;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(value, 0);
                        }

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Max(value, 0);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an accessor?",
                null,
                ["The get or set part of a property: code that runs when it's read or set", "The private field a property keeps its value in", "Any public member of a class", "A method whose name starts with Get"],
                0,
                "A property is made of accessors. get runs when the property is read; set runs when it's given a value."),
            new QuizQuestion(
                "What is a backing field?",
                null,
                ["The private field a property keeps its value in", "A field that keeps a copy of every old value", "The value parameter of set", "A field marked readonly"],
                0,
                "The property's get reads its backing field and its set writes it, as Oil does with _oil."),
            new QuizQuestion(
                "Which accessors run, and in what order?",
                "lantern.Oil -= 10;",
                ["get, then set", "set, then get", "Only set", "Only get"],
                0,
                "-= needs the old value first, so get runs. Then set runs with the old value minus 10."),
            new QuizQuestion(
                "What's wrong with this property?",
                """
                public int Gold
                {
                    get => Gold;
                    set => _gold = value;
                }
                """,
                ["get reads Gold itself, which runs get again for ever, until the stack overflows", "Nothing: it returns the gold", "set can't use value", "It should use a block instead of =>"],
                0,
                "Inside its own accessors, a property must use its backing field. get => _gold; is the fix."),
            new QuizQuestion(
                "Why is Refill(ref hero.Health) an error, CS0206?",
                null,
                ["A property is a pair of methods, not a variable, so ref has nothing to point at", "ref only works with strings", "Health is private", "A property can't be changed by a method"],
                0,
                "ref hands over the place where a variable lives. A property has get and set methods, not a place of its own, so copy it into a variable first."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.2.c1", "What does a property's get accessor do?", "It runs when the property is read, and returns its value, as in get => _oil;."),
            new RecapCard("2.3.2.c2", "What is value inside a set accessor?", "The new value being given to the property. It has the property's type, and only exists inside set."),
            new RecapCard("2.3.2.c3", "What is a backing field?", "The private field a property keeps its value in, such as _oil for Oil."),
            new RecapCard("2.3.2.c4", "What runs when you write lantern.Oil += 5;?", "get, to read the oil, and then set, with the old oil plus 5 as value."),
        ],
    };

    private static LessonContent AutoProperties() => new()
    {
        LessonId = "2.3.3",
        Concept = """
            Plenty of values have no rule to keep. A hero's name can be any text, and a quest is either complete or not. A property for one of those would still need a backing field and two accessors that do nothing but read and write it. C# writes all of that for you if you write an **auto-property**:

            ```
            public string Name { get; set; } = "Ayla";
            ```

            `{ get; set; }`, with a semicolon after each accessor and no code, tells C# to make the backing field itself, along with a get that returns it and a set that stores `value` in it. You use an auto-property exactly like any other property.

            **Why you'd want it.** A character sheet is full of values like these: a name, a title, a level, a home town. Writing a backing field and two accessors for each would be a page of code that says nothing. An auto-property is one line.

            Think of a storage chest from the carpenter's shop. It holds what you put in and hands it back when you ask, and you didn't have to build it. When you need a chest with a special lock, you have one made to order: that's a full property.

            **A hero made of auto-properties:**

            ```
            var hero = new Hero();
            Console.WriteLine($"{hero.Name} {hero.Title}, level {hero.Level}");
            hero.Title = "the Swift";
            hero.Level += 1;
            Console.WriteLine($"{hero.Name} {hero.Title}, level {hero.Level}");

            class Hero
            {
                public string Name { get; set; } = "Ayla";
                public string Title { get; set; } = "the Wanderer";
                public int Level { get; set; } = 1;
            }
            ```

            ```text
            Ayla the Wanderer, level 1
            Ayla the Swift, level 2
            ```

            **Piece by piece:**

            - `public string Name` starts like any property: public, its type and its name.
            - `{ get; set; }` gives both accessors with no code. C# writes them, and the backing field.
            - `= "Ayla";` after the braces is the starting value, set as each object is made, just like a field's. The `;` at the end finishes the line.
            - Leave the starting value out, and the property starts at its type's default value (lesson 2.1.4): 0 for numbers, false for bool, null for a string. As with fields, always give a string one.
            - At the top, Title and Level are set and read just like fields.

            **Why not a public field?** `public string Name = "Ayla";` is even shorter. But an auto-property keeps a door open. If the name later needs a rule, such as never being blank, you turn it into a full property, and every line that uses `hero.Name` stays exactly as it is. .NET's tools work with properties too, such as the JSON saving in unit 4.8. So professional C# has one simple habit: fields are private, and data that other code needs is shared through properties.

            **Auto-property or full property?**

            - Any value of the type is fine: an auto-property.
            - There's a rule to keep: a full property, with a backing field and a set that checks, as in the last two lessons. Lesson 2.3.8 shows a shortcut that sits between the two.

            **The rules:**

            1. Write `{ get; set; }`, with a semicolon after each accessor and no code.
            2. Give a starting value after the braces, ending with `;`. Always give strings one.
            3. Use an auto-property when any value is fine, and a full property when there's a rule.
            4. Keep fields private, and share data through properties.

            **Common mistakes:**

            - No `;` after the starting value: **CS1002**, ; expected.
            - A string with no starting value gets warning **CS8618**, Non-nullable property 'Name' must contain a non-null value when exiting constructor. Give it one, such as `= ""`. Unit 2.5 explains null and these checks.
            - A starting value made from another property: `public int Health { get; set; } = MaxHealth;` is **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Hero.MaxHealth'. It's the same rule as for fields in lesson 2.1.4, and the message says field even for a property.
            - An auto-property where a rule is needed. It compiles, and then `hero.Health = -50;` is accepted without a word.
            """,
        UnderTheHood = """
            For each auto-property, the compiler adds a private backing field to the class and writes the get and set for you. The field gets a name like `<Name>k__BackingField`. Angle brackets aren't allowed in names you write, so it can never clash with one of yours, and your code can't reach it: the property is the only way in.

            So these two classes compile to almost exactly the same thing:

            ```
            class Quiver
            {
                public int Arrows { get; set; } = 12;
            }

            class OldQuiver
            {
                private int _arrows = 12;

                public int Arrows
                {
                    get => _arrows;
                    set => _arrows = value;
                }
            }
            ```

            A starting value goes straight into the backing field as the object is made, the same way a field's starting value does. It doesn't run the set.

            Each object gets its own backing field, just as each gets its own copy of a field. Two heroes have two Names, and changing one never touches the other.

            Auto-properties arrived in C# 3, in 2007, and starting values for them in C# 6. You'll still meet older code with a backing field and a full property for every value, even ones with no rule. It works the same, it's just longer.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero made of auto-properties",
                """
                var hero = new Hero();
                Console.WriteLine($"{hero.Name} {hero.Title}, level {hero.Level}");
                hero.Title = "the Swift";
                hero.Level += 1;
                Console.WriteLine($"{hero.Name} {hero.Title}, level {hero.Level}");

                class Hero
                {
                    public string Name { get; set; } = "Ayla";
                    public string Title { get; set; } = "the Wanderer";
                    public int Level { get; set; } = 1;
                }
                """,
                """
                This prints `Ayla the Wanderer, level 1` and then `Ayla the Swift, level 2`.

                Three properties, three lines, and no backing fields or accessor code to write. Each property starts at the value after its braces. The code at the top can't tell these from full properties, and doesn't need to.

                **Try this:** remove `= 1` from Level and run it. The first line now says level 0, the default for an int.
                """),
            new WorkedExample(
                "A quest card",
                """
                var quest = new Quest();
                Console.WriteLine(quest.Describe());
                quest.IsComplete = true;
                quest.Reward += 10;
                Console.WriteLine(quest.Describe());

                class Quest
                {
                    public string Title { get; set; } = "Wolves at the mill";
                    public int Reward { get; set; } = 25;
                    public bool IsComplete { get; set; } = false;

                    public string Describe()
                    {
                        string status = IsComplete ? "done" : "open";
                        return $"{Title} ({Reward} gold): {status}";
                    }
                }
                """,
                """
                This prints `Wolves at the mill (25 gold): open` and then `Wolves at the mill (35 gold): done`.

                Describe is an instance method, and it uses the auto-properties by name, just as it would use fields. A bool auto-property, IsComplete, is named as a yes-or-no question.

                **Try this:** add an auto-property `Giver`, starting as `the miller`, and put it in Describe's line.
                """),
            new WorkedExample(
                "Auto where you can, full where you must",
                """
                var hero = new Hero();
                hero.Name = "Bram";
                hero.Health -= 150;
                Console.WriteLine($"{hero.Name}: {hero.Health} health");

                class Hero
                {
                    // Rule: _health >= 0
                    private int _health = 120;

                    public string Name { get; set; } = "Hero";

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Max(value, 0);
                    }
                }
                """,
                """
                This prints `Bram: 0 health`.

                Any name is fine, so Name is an auto-property. Health has a rule, so it's a full property with a backing field and a set that checks. Most classes mix the two like this.

                **Try this:** change Health into an auto-property, `{ get; set; } = 120;`, and run it. The hero ends on -30 health: the rule is gone.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest();
                chest.Gold += 5;
                Console.WriteLine(chest.Gold);

                class Chest
                {
                    public int Gold { get; set; }
                }
                """,
                "What does this print?",
                ["5", "Error: Gold has no starting value", "0", "Error: there's no backing field"],
                0,
                "With no starting value, Gold starts at the default for an int, 0. Adding 5 makes 5. C# made the backing field."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Health = -40;
                Console.WriteLine(hero.Health);

                class Hero
                {
                    public int Health { get; set; } = 100;
                }
                """,
                "What does this print?",
                ["-40", "0", "100", "Error: Health can't be negative"],
                0,
                "An auto-property's set stores any value it's given. A rule needs a full property with a set that checks."),
            new PredictQuestion(
                """
                var first = new Hero();
                var second = new Hero();
                first.Name = "Ayla";
                Console.WriteLine(second.Name);

                class Hero
                {
                    public string Name { get; set; } = "Hero";
                }
                """,
                "What does this print?",
                ["Hero", "Ayla", "Nothing: an empty line", "Error: Name is already set"],
                0,
                "Each object has its own backing field. Setting first's Name leaves second's at its starting value."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Fields to auto-properties",
                Prompt = """
                    Turn both of this potion's public fields into auto-properties, keeping their starting values. The program prints the same as before:

                    ```text
                    Healing draught heals 40.
                    ```
                    """,
                StarterCode = """
                    var potion = new Potion();
                    potion.Heals += 10;
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}.");

                    class Potion
                    {
                        public string Name = "Healing draught";
                        public int Heals = 30;
                    }
                    """,
                ExpectedOutput = "Healing draught heals 40.",
                MustContain = ["public string Name { get; set; }", "public int Heals { get; set; }"],
                Hint = "Put { get; set; } between the name and the = of each one.",
                Solution = """
                    var potion = new Potion();
                    potion.Heals += 10;
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}.");

                    class Potion
                    {
                        public string Name { get; set; } = "Healing draught";
                        public int Heals { get; set; } = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A companion",
                Prompt = """
                    Write a class `Companion` with three auto-properties: `Name`, starting as `Wren`; `Role`, starting as `healer`; and `Loyalty`, starting at 50. At the top, make a companion, add 15 to its loyalty, and print:

                    ```text
                    Wren the healer, loyalty 65
                    ```
                    """,
                ExpectedOutput = "Wren the healer, loyalty 65",
                MustContain = ["Name { get; set; }", "Role { get; set; }", "Loyalty { get; set; }"],
                MustNotContain = ["loyalty 65", "Wren the healer"],
                Hint = "Three lines like public string Name { get; set; } = \"Wren\";. At the top, companion.Loyalty += 15; and then an interpolated string.",
                Solution = """
                    var companion = new Companion();
                    companion.Loyalty += 15;
                    Console.WriteLine($"{companion.Name} the {companion.Role}, loyalty {companion.Loyalty}");

                    class Companion
                    {
                        public string Name { get; set; } = "Wren";
                        public string Role { get; set; } = "healer";
                        public int Loyalty { get; set; } = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The hidden door",
                Prompt = """
                    Write a class `Door` with auto-properties `Name`, starting as `the cellar door`; `IsFound`, starting as false; and `IsLocked`, starting as true. Its method `Describe` returns `You see nothing unusual.` while the door isn't found. Once it is, it returns `You find the cellar door. It is locked.`, or `unlocked`, using the properties.

                    At the top, print the description, set IsFound to true and print it again, then set IsLocked to false and print it once more:

                    ```text
                    You see nothing unusual.
                    You find the cellar door. It is locked.
                    You find the cellar door. It is unlocked.
                    ```
                    """,
                ExpectedOutput = "You see nothing unusual.\nYou find the cellar door. It is locked.\nYou find the cellar door. It is unlocked.",
                MustContain = ["public bool IsFound { get; set; }", "public bool IsLocked { get; set; }", "public string Describe()"],
                MustNotContain = ["You find the cellar door"],
                Hint = "Describe starts with a guard clause for !IsFound. After it, pick \"locked\" or \"unlocked\" with ?:, and build the sentence from Name.",
                Solution = """
                    var door = new Door();
                    Console.WriteLine(door.Describe());
                    door.IsFound = true;
                    Console.WriteLine(door.Describe());
                    door.IsLocked = false;
                    Console.WriteLine(door.Describe());

                    class Door
                    {
                        public string Name { get; set; } = "the cellar door";
                        public bool IsFound { get; set; } = false;
                        public bool IsLocked { get; set; } = true;

                        public string Describe()
                        {
                            if (!IsFound)
                            {
                                return "You see nothing unusual.";
                            }

                            string state = IsLocked ? "locked" : "unlocked";
                            return $"You find {Name}. It is {state}.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "No more GetTitle",
                Prompt = """
                    This book's title has no rule at all, yet it takes a private field and two methods. Replace the field and both methods with one auto-property, `Title`, starting as `""`, and change the top to use it. It should print:

                    ```text
                    You read A History of Emberfall.
                    ```
                    """,
                StarterCode = """
                    var book = new Book();
                    book.SetTitle("A History of Emberfall");
                    Console.WriteLine($"You read {book.GetTitle()}.");

                    class Book
                    {
                        private string _title = "";

                        public string GetTitle()
                        {
                            return _title;
                        }

                        public void SetTitle(string title)
                        {
                            _title = title;
                        }
                    }
                    """,
                ExpectedOutput = "You read A History of Emberfall.",
                MustContain = ["public string Title { get; set; }"],
                MustNotContain = ["GetTitle", "SetTitle", "_title"],
                Hint = "The whole class becomes one line inside its braces. At the top, book.Title = \"...\"; sets it and {book.Title} reads it.",
                Solution = """
                    var book = new Book();
                    book.Title = "A History of Emberfall";
                    Console.WriteLine($"You read {book.Title}.");

                    class Book
                    {
                        public string Title { get; set; } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two monsters",
                Prompt = """
                    Without looking back, write a class `Monster` with auto-properties `Name`, starting as `Grey wolf`; `Health`, starting at 40; and `IsElite`, starting as false. Its method `Describe` returns the name and health, with ` (elite)` on the end for an elite. At the top, make two monsters. Leave the first as it is. Rename the second `Old Scar`, give it 70 health and make it elite. Print both:

                    ```text
                    Grey wolf: 40 health
                    Old Scar: 70 health (elite)
                    ```
                    """,
                ExpectedOutput = "Grey wolf: 40 health\nOld Scar: 70 health (elite)",
                MustContain = ["{ get; set; }", "public string Describe()"],
                MustNotContain = ["Grey wolf: 40", "Old Scar: 70"],
                Hint = "Describe can build the line, then add IsElite ? \" (elite)\" : \"\" to the end.",
                Solution = """
                    var wolf = new Monster();
                    var scar = new Monster();
                    scar.Name = "Old Scar";
                    scar.Health = 70;
                    scar.IsElite = true;

                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(scar.Describe());

                    class Monster
                    {
                        public string Name { get; set; } = "Grey wolf";
                        public int Health { get; set; } = 40;
                        public bool IsElite { get; set; } = false;

                        public string Describe()
                        {
                            string elite = IsElite ? " (elite)" : "";
                            return $"{Name}: {Health} health{elite}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Auto where you can",
                Prompt = """
                    Every property in this Hero is written out in full, but only Gold has a rule. Turn `Name` and `Title` into auto-properties with the same starting values, and remove their backing fields. Keep Gold's rule as it is. The program prints the same:

                    ```text
                    Cole the Bold has 0 gold.
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Cole";
                    hero.Title = "the Bold";
                    hero.Gold -= 50;
                    Console.WriteLine($"{hero.Name} {hero.Title} has {hero.Gold} gold.");

                    class Hero
                    {
                        // Rule: _gold >= 0
                        private string _name = "Hero";
                        private string _title = "";
                        private int _gold = 20;

                        public string Name
                        {
                            get => _name;
                            set => _name = value;
                        }

                        public string Title
                        {
                            get => _title;
                            set => _title = value;
                        }

                        public int Gold
                        {
                            get => _gold;
                            set => _gold = Math.Max(value, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Cole the Bold has 0 gold.",
                MustContain = ["public string Name { get; set; }", "public string Title { get; set; }", "private int _gold"],
                MustNotContain = ["_name", "_title"],
                Hint = "A property whose get only returns its field and whose set only stores value has no rule: that's exactly what { get; set; } writes for you.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Cole";
                    hero.Title = "the Bold";
                    hero.Gold -= 50;
                    Console.WriteLine($"{hero.Name} {hero.Title} has {hero.Gold} gold.");

                    class Hero
                    {
                        // Rule: _gold >= 0
                        private int _gold = 20;

                        public string Name { get; set; } = "Hero";
                        public string Title { get; set; } = "";

                        public int Gold
                        {
                            get => _gold;
                            set => _gold = Math.Max(value, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rooms at the inn",
                Prompt = """
                    Write a class `Room` with auto-properties `Name`, starting as `The attic`; `Beds`, starting at 1; and `Price`, starting at 1. Its method `Sign` returns a line like the ones below, with `bed` for one bed and `beds` for more. At the top, make two rooms. Leave the first as it is, and change the second to `The river room`, with 2 beds at 3 gold. Print both signs:

                    ```text
                    The attic: 1 bed, 1 gold a night
                    The river room: 2 beds, 3 gold a night
                    ```
                    """,
                ExpectedOutput = "The attic: 1 bed, 1 gold a night\nThe river room: 2 beds, 3 gold a night",
                MustContain = ["{ get; set; }", "public string Sign()"],
                MustNotContain = ["1 bed,", "2 beds,"],
                Hint = "In Sign, pick the word with Beds == 1 ? \"bed\" : \"beds\", then build the line from the properties.",
                Solution = """
                    var attic = new Room();
                    var river = new Room();
                    river.Name = "The river room";
                    river.Beds = 2;
                    river.Price = 3;

                    Console.WriteLine(attic.Sign());
                    Console.WriteLine(river.Sign());

                    class Room
                    {
                        public string Name { get; set; } = "The attic";
                        public int Beds { get; set; } = 1;
                        public int Price { get; set; } = 1;

                        public string Sign()
                        {
                            string beds = Beds == 1 ? "bed" : "beds";
                            return $"{Name}: {Beds} {beds}, {Price} gold a night";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The options screen",
                Prompt = """
                    Write a class `Settings` with auto-properties `PlayerName`, starting as `Traveller`; `TextSize`, starting at 16; and `ShowHints`, starting as true, and a method `Summary` that returns a line like the ones below. The player types options until they type `done`, or the input runs out:

                    - `name ` and a name sets PlayerName to it, without spaces at either end;
                    - `size ` and a number sets TextSize, if the number parses;
                    - `hints` turns ShowHints over: on becomes off, and off becomes on;
                    - anything else prints `Unknown option.`

                    After each option that works, print the summary. If the player types `size 18`, `hints`, `name  Wren `, `fly` and `done`, it prints:

                    ```text
                    Traveller | text 18 | hints on
                    Traveller | text 18 | hints off
                    Wren | text 18 | hints off
                    Unknown option.
                    ```
                    """,
                Input = ["size 18", "hints", "name  Wren ", "fly", "done"],
                ExpectedOutput = "Traveller | text 18 | hints on\nTraveller | text 18 | hints off\nWren | text 18 | hints off\nUnknown option.",
                MustContain = ["PlayerName { get; set; }", "TextSize { get; set; }", "ShowHints { get; set; }", "Console.ReadLine()"],
                MustNotContain = ["Wren |", "text 18"],
                Hint = "Read with (Console.ReadLine() ?? \"done\").Trim() in a while loop. StartsWith(\"name \") and Substring(5) take the name; int.TryParse checks the size. ShowHints = !ShowHints turns it over.",
                Solution = """
                    var settings = new Settings();
                    string option = (Console.ReadLine() ?? "done").Trim();

                    while (option != "done")
                    {
                        if (option.StartsWith("name "))
                        {
                            settings.PlayerName = option.Substring(5).Trim();
                            Console.WriteLine(settings.Summary());
                        }
                        else if (option.StartsWith("size ") && int.TryParse(option.Substring(5), out int size))
                        {
                            settings.TextSize = size;
                            Console.WriteLine(settings.Summary());
                        }
                        else if (option == "hints")
                        {
                            settings.ShowHints = !settings.ShowHints;
                            Console.WriteLine(settings.Summary());
                        }
                        else
                        {
                            Console.WriteLine("Unknown option.");
                        }

                        option = (Console.ReadLine() ?? "done").Trim();
                    }

                    class Settings
                    {
                        public string PlayerName { get; set; } = "Traveller";
                        public int TextSize { get; set; } = 16;
                        public bool ShowHints { get; set; } = true;

                        public string Summary()
                        {
                            string hints = ShowHints ? "on" : "off";
                            return $"{PlayerName} | text {TextSize} | hints {hints}";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.3.d1",
                Prompt = "This should print `Ayla has 12 gold.`, but Sharpen reports **CS1002**: ; expected. Find the missing semicolon.",
                BrokenCode = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name { get; set; } = "Ayla"
                        public int Gold { get; set; } = 12;
                    }
                    """,
                ExpectedOutput = "Ayla has 12 gold.",
                Hint = "An auto-property with a starting value ends with a semicolon after the value, like a field does.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name { get; set; } = "Ayla";
                        public int Gold { get; set; } = 12;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.3.d2",
                Prompt = """
                    A trap hits this hero for 120, and her health ends up below 0. Health needs a rule, so an auto-property won't do. Make it a full property with a backing field `_health`, starting at 100, whose set never stores less than 0. It should print:

                    ```text
                    Wren: 0 health
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health -= 120;
                    Console.WriteLine($"{hero.Name}: {hero.Health} health");

                    class Hero
                    {
                        public string Name { get; set; } = "Wren";
                        public int Health { get; set; } = 100;
                    }
                    """,
                ExpectedOutput = "Wren: 0 health",
                Hint = "Name can stay an auto-property. Health needs private int _health = 100; and accessors: get => _health; and a set that stores Math.Max(value, 0).",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 120;
                    Console.WriteLine($"{hero.Name}: {hero.Health} health");

                    class Hero
                    {
                        // Rule: _health >= 0
                        private int _health = 100;

                        public string Name { get; set; } = "Wren";

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(value, 0);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an auto-property?",
                null,
                ["A property written { get; set; }, whose backing field C# makes for you", "A property that sets itself when the program starts", "A public field with a starting value", "A property that works out its value each time it's read"],
                0,
                "With no code in the accessors, C# writes the backing field, the get and the set itself."),
            new QuizQuestion(
                "When should you write a full property instead of an auto-property?",
                null,
                ["When there's a rule to keep, such as health never going below 0", "Whenever the property is a string", "Whenever the property has a starting value", "Never: an auto-property can do everything"],
                0,
                "An auto-property's set stores any value. Only a set you write yourself can check it."),
            new QuizQuestion(
                "What does Gold start at?",
                "public int Gold { get; set; }",
                ["0, the default for an int", "Nothing: the code won't compile", "null", "1"],
                0,
                "With no starting value, an auto-property starts at its type's default, as a field does: 0 for an int."),
            new QuizQuestion(
                "Why share a name through an auto-property instead of a public field?",
                null,
                ["It can become a full property with a rule later, and no code that uses it has to change", "It runs faster than a field", "A public field can't have a starting value", "An auto-property can't be changed from outside"],
                0,
                "Code uses hero.Name the same way whether Name is an auto-property or a full property, so adding a rule later changes only the class."),
            new QuizQuestion(
                "Why doesn't this compile?",
                """
                class Hero
                {
                    public int MaxHealth { get; set; } = 100;
                    public int Health { get; set; } = MaxHealth;
                }
                """,
                ["A starting value can't use another member of the object: CS0236", "Health has to be a full property", "MaxHealth has to be private", "A class can't have two auto-properties"],
                0,
                "Starting values are set while the object is being made, so they can't read its other members. Write the number itself."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.3.c1", "What does { get; set; } with no code mean?", "It's an auto-property: C# makes the backing field, the get and the set for you."),
            new RecapCard("2.3.3.c2", "How do you give an auto-property a starting value?", "After its braces, ending with a semicolon: public int Level { get; set; } = 1;"),
            new RecapCard("2.3.3.c3", "Auto-property or full property?", "An auto-property when any value is fine; a full property with a backing field when there's a rule to keep."),
        ],
    };

    private static LessonContent ReadOnlyProperties() => new()
    {
        LessonId = "2.3.4",
        Concept = """
            Lesson 2.2.2's purse let other code read its gold through a method, GetGold, while only Earn and Spend could change it. A property does that job more neatly. A **read-only property** is one that other code can read but not change.

            **Why you'd want it.** A hero's gold, her experience, a quest's progress: everyone needs to read them, for the screen, the shop and the journal. But they should only change through the class's own methods, where the rules and the ledger are. A read-only property gives the reading to everyone and keeps the changing inside.

            Think of the price board in a shop. Anyone who walks in can read it, but only the shopkeeper writes on it.

            **The first way, a private set:**

            ```
            var purse = new Purse();
            purse.Earn(50);
            purse.Spend(20);
            Console.WriteLine($"Gold: {purse.Gold}");

            class Purse
            {
                // Rule: Gold >= 0
                public int Gold { get; private set; } = 0;

                public void Earn(int amount)
                {
                    Gold += Math.Max(amount, 0);
                }

                public bool Spend(int price)
                {
                    if (price > Gold)
                    {
                        return false;
                    }

                    Gold -= price;
                    return true;
                }
            }
            ```

            ```text
            Gold: 30
            ```

            **Piece by piece:**

            - `{ get; private set; }` is an auto-property with `private` on its set. The get is as public as the property, so any code can read Gold. The set is private, so only code inside Purse can set it.
            - Earn and Spend are inside Purse, so they can change Gold. Every change goes through them, and they keep the rule.
            - At the top, `purse.Gold` reads the gold, and there's no GetGold method to write.
            - `purse.Gold = 999;` at the top would be **CS0272**, The property or indexer 'Purse.Gold' cannot be used in this context because the set accessor is inaccessible.

            **The second way, no set at all.** Some values never change once the object exists, such as a quest's ID. Leave the set out completely:

            ```
            public string Id { get; } = "Z01-Q003";
            ```

            A get-only property gets its value as the object is made, from its starting value now, and from a constructor once unit 2.4 shows you those. After that, nothing can change it, not even the class's own methods, just like a readonly field (lesson 2.2.4). Trying is **CS0200**, Property or indexer 'Quest.Id' cannot be assigned to -- it is read only.

            **The third way, a get written short.** A property with only a get that returns a private field can be written on one line, with => straight after its name:

            ```
            public int Gold => _gold;
            ```

            It means the same as a property whose only accessor is `get => _gold;`. The class's methods change `_gold`, and everyone else can only read Gold. You'll meet this a lot in older code. For a stored value, `{ get; private set; }` does the same job without the field, and lesson 2.3.6 uses this short form for values that are worked out.

            **You've used read-only properties.** A string's Length and a date's Year can be read but never set: `name.Length = 3;` is CS0200 too.

            **Choosing:**

            1. Anyone may change it, and any value is fine: `{ get; set; }`.
            2. Only the class changes it, through its methods: `{ get; private set; }`.
            3. Nothing changes it once the object is made: `{ get; }`.

            Start with the most locked-down choice that works. Opening a property up later is easy; locking it down once other code changes it is hard.

            **Common mistakes:**

            - Setting a private-set property from outside its class: **CS0272**. Call the method made for the job, such as Earn.
            - Setting a get-only property after the object is made, even inside its class: **CS0200**. If the class needs to change it, it wants a private set.
            - Thinking read-only means frozen. A get-only property that holds an array can't be given a different array, but the array's elements can still change, as with a readonly field.
            """,
        UnderTheHood = """
            A private set is still a set method, just marked private. The compiler checks where each use of it is: inside the class, fine; outside, CS0272. The method exists, but that code isn't allowed to call it. As lesson 2.2.1 said of private, the check is about code, not objects: a Purse's method could change another Purse's Gold.

            A get-only auto-property has no set method at all, so there's nothing to call: that's CS0200. Its backing field is made readonly, the same as a field you mark readonly yourself. That's why only its starting value, or from unit 2.4 a constructor, can give it a value.

            `public int Gold => _gold;` compiles to a single get method, which returns the field. With no set method, assigning it is CS0200 as well.

            Read-only properties are how .NET shares data that shouldn't be changed from outside. A string's Length is read-only, because a string never changes (lesson 1.9.6). A DateTime's Year is read-only, because a date is a single value: to get a different year, you make a new date, with a method such as AddYears.
            """,
        Examples =
        [
            new WorkedExample(
                "A purse others can read",
                """
                var purse = new Purse();
                purse.Earn(50);
                Console.WriteLine(purse.Spend(20) ? "Bought new boots." : "Not enough gold.");
                Console.WriteLine(purse.Spend(45) ? "Bought a horse." : "Not enough gold.");
                Console.WriteLine($"Gold: {purse.Gold}");

                class Purse
                {
                    // Rule: Gold >= 0
                    public int Gold { get; private set; } = 0;

                    public void Earn(int amount)
                    {
                        Gold += Math.Max(amount, 0);
                    }

                    public bool Spend(int price)
                    {
                        if (price > Gold)
                        {
                            return false;
                        }

                        Gold -= price;
                        return true;
                    }
                }
                """,
                """
                This prints `Bought new boots.`, `Not enough gold.` and `Gold: 30`.

                Gold is read at the top, but only Earn and Spend change it. Spend refuses the horse and leaves the gold alone, so the rule holds: the purse is never below 0.

                Compare it with lesson 2.2.2's purse. The private field and GetGold have gone; one line does both jobs.

                **Try this:** add `purse.Gold = 999;` at the top and read the error, CS0272. Then take it out again.
                """),
            new WorkedExample(
                "A quest with a fixed ID",
                """
                var quest = new Quest();
                quest.Defeat();
                quest.Defeat();
                Console.WriteLine($"{quest.Id} {quest.Title}: {quest.Defeated}/{quest.Needed}");

                class Quest
                {
                    // Rule: 0 <= Defeated <= Needed
                    public string Id { get; } = "Z01-Q003";
                    public string Title { get; } = "Wolves at the mill";
                    public int Needed { get; } = 5;
                    public int Defeated { get; private set; } = 0;

                    public void Defeat()
                    {
                        Defeated = Math.Min(Defeated + 1, Needed);
                    }
                }
                """,
                """
                This prints `Z01-Q003 Wolves at the mill: 2/5`.

                The ID, title and number needed are facts about this quest, so they're get-only: nothing can change them once the quest exists. The count of wolves defeated changes as the player fights, but only through Defeat, so it has a private set.

                **Try this:** add a method `Rename` that sets Id to `"Z01-Q004"`. It's CS0200, even inside the class.
                """),
            new WorkedExample(
                "The short form",
                """
                var bow = new Bow();
                bow.Shoot();
                bow.Shoot();
                Console.WriteLine($"Arrows shot: {bow.Shots}");

                class Bow
                {
                    private int _shots = 0;

                    public int Shots => _shots;

                    public void Shoot()
                    {
                        _shots++;
                        Console.WriteLine("Thwip!");
                    }
                }
                """,
                """
                This prints `Thwip!` twice, then `Arrows shot: 2`.

                `public int Shots => _shots;` is a property with only a get, written on one line. Shoot changes the private field; the code at the top can only read Shots.

                **Try this:** rewrite it as `public int Shots { get; private set; } = 0;`, delete `_shots`, and change Shoot to use `Shots++`. It prints the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var purse = new Purse();
                purse.Gold = 100;
                Console.WriteLine(purse.Gold);

                class Purse
                {
                    public int Gold { get; private set; } = 0;
                }
                """,
                "What happens when you run this?",
                ["Error CS0272: Gold's set is private", "It prints 100", "It prints 0", "Error CS0200: Gold has no set"],
                0,
                "Gold has a set, but it's private, so code outside Purse can't use it. CS0200 would mean there's no set at all."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.LevelUp();
                Console.WriteLine(hero.Level);

                class Hero
                {
                    public int Level { get; } = 1;

                    public void LevelUp()
                    {
                        Level++;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0200: Level has no set, even inside Hero", "It prints 2", "It prints 1", "Error CS0272: Level's set is private"],
                0,
                "A get-only property can't be changed after the object is made, not even by its own class. A level that grows wants { get; private set; }."),
            new PredictQuestion(
                """
                var quiver = new Quiver();
                quiver.Shoot();
                quiver.Shoot();
                Console.WriteLine(quiver.Arrows);

                class Quiver
                {
                    public int Arrows { get; private set; } = 5;

                    public void Shoot()
                    {
                        Arrows = Math.Max(Arrows - 2, 0);
                    }
                }
                """,
                "What does this print?",
                ["1", "5", "3", "Error CS0272"],
                0,
                "Shoot is inside Quiver, so it can use the private set. Two shots take 5 down to 3, then to 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Goodbye, GetGold",
                Prompt = """
                    Replace this purse's private field and its GetGold method with one property, `Gold`, that other code can read but only Purse can change, starting at 0. Change Earn and the top to use it. It should print:

                    ```text
                    Gold: 55
                    ```
                    """,
                StarterCode = """
                    var purse = new Purse();
                    purse.Earn(40);
                    purse.Earn(15);
                    Console.WriteLine($"Gold: {purse.GetGold()}");

                    class Purse
                    {
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            _gold += Math.Max(amount, 0);
                        }

                        public int GetGold()
                        {
                            return _gold;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 55",
                MustContain = ["public int Gold { get; private set; }", "purse.Gold"],
                MustNotContain = ["GetGold", "_gold"],
                Hint = "public int Gold { get; private set; } = 0; replaces the field. Earn adds to Gold, and the top reads purse.Gold.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(40);
                    purse.Earn(15);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        // Rule: Gold >= 0
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount)
                        {
                            Gold += Math.Max(amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A quiver",
                Prompt = """
                    Write a class `Quiver` with a property `Arrows`, starting at 3, that other code can read but only Quiver can change. Its method `Shoot` prints `Thwip! Arrows left: ` and the arrows left, after using one, or `The quiver is empty.` if there are none. At the top, shoot four times with a loop, then print the arrows:

                    ```text
                    Thwip! Arrows left: 2
                    Thwip! Arrows left: 1
                    Thwip! Arrows left: 0
                    The quiver is empty.
                    Arrows: 0
                    ```
                    """,
                ExpectedOutput = "Thwip! Arrows left: 2\nThwip! Arrows left: 1\nThwip! Arrows left: 0\nThe quiver is empty.\nArrows: 0",
                MustContain = ["{ get; private set; }", "public void Shoot()", ".Arrows}"],
                MustNotContain = ["Arrows left: 2", "Arrows: 0"],
                Hint = "Shoot starts with a guard clause for Arrows == 0. After it, Arrows--; and the Thwip line.",
                Solution = """
                    var quiver = new Quiver();
                    for (int i = 0; i < 4; i++)
                    {
                        quiver.Shoot();
                    }

                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        // Rule: Arrows >= 0
                        public int Arrows { get; private set; } = 3;

                        public void Shoot()
                        {
                            if (Arrows == 0)
                            {
                                Console.WriteLine("The quiver is empty.");
                                return;
                            }

                            Arrows--;
                            Console.WriteLine($"Thwip! Arrows left: {Arrows}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Through the front door",
                Prompt = "This won't run: Sharpen reports **CS0272**, The property or indexer 'Hero.Xp' cannot be used in this context because the set accessor is inaccessible. The code at the top tries to set Xp itself. Use the method Hero gives for it instead, so the program prints `XP: 120`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Xp = hero.Xp + 120;
                    Console.WriteLine($"XP: {hero.Xp}");

                    class Hero
                    {
                        public int Xp { get; private set; } = 0;

                        public void GainXp(int amount)
                        {
                            Xp += Math.Max(amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "XP: 120",
                MustContain = ["GainXp(120)", "{ get; private set; }"],
                MustNotContain = ["hero.Xp ="],
                Hint = "Experience only arrives through GainXp. Call it with the amount.",
                Solution = """
                    var hero = new Hero();
                    hero.GainXp(120);
                    Console.WriteLine($"XP: {hero.Xp}");

                    class Hero
                    {
                        public int Xp { get; private set; } = 0;

                        public void GainXp(int amount)
                        {
                            Xp += Math.Max(amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A sword's facts",
                Prompt = """
                    Write a class `Sword` with two get-only properties, `Name`, which is `Ember Fang`, and `BaseDamage`, which is 14, and a property `Sharpness`, starting at 0, that only Sword can change. Its method `Sharpen` adds 2 sharpness, never going past 6. At the top, sharpen the sword four times, then print its name and its damage, the base damage plus the sharpness:

                    ```text
                    Ember Fang: 20 damage
                    ```
                    """,
                ExpectedOutput = "Ember Fang: 20 damage",
                MustContain = ["Name { get; }", "BaseDamage { get; }", "Sharpness { get; private set; }"],
                MustNotContain = ["20 damage", "Ember Fang:"],
                Hint = "Sharpen sets Sharpness = Math.Min(Sharpness + 2, 6);. At the top, the damage is sword.BaseDamage + sword.Sharpness.",
                Solution = """
                    var sword = new Sword();
                    for (int i = 0; i < 4; i++)
                    {
                        sword.Sharpen();
                    }

                    Console.WriteLine($"{sword.Name}: {sword.BaseDamage + sword.Sharpness} damage");

                    class Sword
                    {
                        // Rule: 0 <= Sharpness <= 6
                        public string Name { get; } = "Ember Fang";
                        public int BaseDamage { get; } = 14;
                        public int Sharpness { get; private set; } = 0;

                        public void Sharpen()
                        {
                            Sharpness = Math.Min(Sharpness + 2, 6);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: levelling up",
                Prompt = """
                    Without looking back, write a class `Hero` whose `Xp` and `Level` other code can read but only Hero can change, starting at 0 and 1. Its method `GainXp` adds the experience, ignoring amounts of 0 or less. Then, while the experience is at least 100, it takes 100 off, adds a level and prints `Level up! Now level ` and the level. At the top, give the hero 250 experience, then 60, then print her level and experience:

                    ```text
                    Level up! Now level 2.
                    Level up! Now level 3.
                    Level up! Now level 4.
                    Level 4, 10 XP
                    ```
                    """,
                ExpectedOutput = "Level up! Now level 2.\nLevel up! Now level 3.\nLevel up! Now level 4.\nLevel 4, 10 XP",
                MustContain = ["Xp { get; private set; }", "Level { get; private set; }", "public void GainXp(int"],
                MustNotContain = ["Level 4, 10", "level 2."],
                Hint = "A guard clause for amount <= 0, then Xp += amount;, then a while loop: while (Xp >= 100) { ... }.",
                Solution = """
                    var hero = new Hero();
                    hero.GainXp(250);
                    hero.GainXp(60);
                    Console.WriteLine($"Level {hero.Level}, {hero.Xp} XP");

                    class Hero
                    {
                        public int Xp { get; private set; } = 0;
                        public int Level { get; private set; } = 1;

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            while (Xp >= 100)
                            {
                                Xp -= 100;
                                Level++;
                                Console.WriteLine($"Level up! Now level {Level}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Lock it down",
                Prompt = """
                    Anyone can change anything in this quest. Lock it down without changing the code at the top: `Id`, `Title` and `Needed` never change, so make them get-only; `Progress` only changes through Advance, so give it a private set; `Notes` is the player's own, so anyone may change it. It still prints:

                    ```text
                    Z01-Q004 Rats in the cellar: 3/4
                    Notes: The miller pays well.
                    ```
                    """,
                StarterCode = """
                    var quest = new Quest();
                    quest.Advance();
                    quest.Advance();
                    quest.Advance();
                    quest.Notes = "The miller pays well.";
                    Console.WriteLine($"{quest.Id} {quest.Title}: {quest.Progress}/{quest.Needed}");
                    Console.WriteLine($"Notes: {quest.Notes}");

                    class Quest
                    {
                        // Rule: 0 <= Progress <= Needed
                        public string Id { get; set; } = "Z01-Q004";
                        public string Title { get; set; } = "Rats in the cellar";
                        public int Needed { get; set; } = 4;
                        public int Progress { get; set; } = 0;
                        public string Notes { get; set; } = "";

                        public void Advance()
                        {
                            Progress = Math.Min(Progress + 1, Needed);
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q004 Rats in the cellar: 3/4\nNotes: The miller pays well.",
                MustContain = ["Id { get; }", "Title { get; }", "Needed { get; }", "Progress { get; private set; }", "Notes { get; set; }"],
                Hint = "Three properties lose their set completely, one gets private in front of its set, and one stays as it is.",
                Solution = """
                    var quest = new Quest();
                    quest.Advance();
                    quest.Advance();
                    quest.Advance();
                    quest.Notes = "The miller pays well.";
                    Console.WriteLine($"{quest.Id} {quest.Title}: {quest.Progress}/{quest.Needed}");
                    Console.WriteLine($"Notes: {quest.Notes}");

                    class Quest
                    {
                        // Rule: 0 <= Progress <= Needed
                        public string Id { get; } = "Z01-Q004";
                        public string Title { get; } = "Rats in the cellar";
                        public int Needed { get; } = 4;
                        public int Progress { get; private set; } = 0;
                        public string Notes { get; set; } = "";

                        public void Advance()
                        {
                            Progress = Math.Min(Progress + 1, Needed);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No room at the inn",
                Prompt = """
                    Write a class `Inn` with a get-only property `Rooms`, which is 3, and a property `Guests`, starting at 0, that only Inn can change. `CheckIn` takes a name and prints `Ayla takes a room.`, with the name, if a room is free, or `Sorry, Wren, we're full.` if not. `CheckOut` takes a name, prints `Cole leaves.`, with the name, and frees a room, never going below 0 guests.

                    At the top, check in Ayla, Bram, Cole and Wren, print the rooms taken, check Cole out, try Wren again, and print the rooms taken again:

                    ```text
                    Ayla takes a room.
                    Bram takes a room.
                    Cole takes a room.
                    Sorry, Wren, we're full.
                    Rooms taken: 3/3
                    Cole leaves.
                    Wren takes a room.
                    Rooms taken: 3/3
                    ```
                    """,
                ExpectedOutput = "Ayla takes a room.\nBram takes a room.\nCole takes a room.\nSorry, Wren, we're full.\nRooms taken: 3/3\nCole leaves.\nWren takes a room.\nRooms taken: 3/3",
                MustContain = ["Rooms { get; }", "Guests { get; private set; }"],
                MustNotContain = ["Rooms taken: 3/3", "Ayla takes a room"],
                Hint = "CheckIn is a guard clause, Guests == Rooms, then Guests++;. CheckOut uses Math.Max(Guests - 1, 0).",
                Solution = """
                    var inn = new Inn();
                    inn.CheckIn("Ayla");
                    inn.CheckIn("Bram");
                    inn.CheckIn("Cole");
                    inn.CheckIn("Wren");
                    Console.WriteLine($"Rooms taken: {inn.Guests}/{inn.Rooms}");
                    inn.CheckOut("Cole");
                    inn.CheckIn("Wren");
                    Console.WriteLine($"Rooms taken: {inn.Guests}/{inn.Rooms}");

                    class Inn
                    {
                        // Rule: 0 <= Guests <= Rooms
                        public int Rooms { get; } = 3;
                        public int Guests { get; private set; } = 0;

                        public void CheckIn(string name)
                        {
                            if (Guests == Rooms)
                            {
                                Console.WriteLine($"Sorry, {name}, we're full.");
                                return;
                            }

                            Guests++;
                            Console.WriteLine($"{name} takes a room.");
                        }

                        public void CheckOut(string name)
                        {
                            Guests = Math.Max(Guests - 1, 0);
                            Console.WriteLine($"{name} leaves.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A ledger that balances",
                Prompt = """
                    Write a class `Purse` with three properties that other code can read but only Purse can change, all starting at 0: `Gold`, `Earned` and `Spent`.

                    - `Earn` takes an amount and a reason. It ignores amounts of 0 or less. Otherwise it adds the amount to Gold and to Earned, and prints `+50 gold (quest reward)`, with the amount and reason.
                    - `Spend` takes a price and a reason. If the price is more than the gold, it prints `Can't afford a horse (45 gold)` and changes nothing. Otherwise it takes the price off Gold, adds it to Spent, and prints `-20 gold (new boots)`.

                    At the top, earn 50 for a quest reward, spend 20 on new boots, try to spend 45 on a horse, earn 15 for wolf pelts, spend 13 on rope and torches, and try to earn 0 for nothing. Then print the totals, and `The ledger balances.` if what was earned minus what was spent equals the gold:

                    ```text
                    +50 gold (quest reward)
                    -20 gold (new boots)
                    Can't afford a horse (45 gold)
                    +15 gold (wolf pelts)
                    -13 gold (rope and torches)
                    Earned 65, spent 33, gold 32
                    The ledger balances.
                    ```
                    """,
                ExpectedOutput = "+50 gold (quest reward)\n-20 gold (new boots)\nCan't afford a horse (45 gold)\n+15 gold (wolf pelts)\n-13 gold (rope and torches)\nEarned 65, spent 33, gold 32\nThe ledger balances.",
                MustContain = ["Gold { get; private set; }", "Earned { get; private set; }", "Spent { get; private set; }"],
                MustNotContain = ["Earned 65", "gold 32"],
                Hint = "Each method starts with a guard clause. The check at the end compares purse.Earned - purse.Spent with purse.Gold.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(50, "quest reward");
                    purse.Spend(20, "new boots");
                    purse.Spend(45, "a horse");
                    purse.Earn(15, "wolf pelts");
                    purse.Spend(13, "rope and torches");
                    purse.Earn(0, "nothing");

                    Console.WriteLine($"Earned {purse.Earned}, spent {purse.Spent}, gold {purse.Gold}");
                    if (purse.Earned - purse.Spent == purse.Gold)
                    {
                        Console.WriteLine("The ledger balances.");
                    }

                    class Purse
                    {
                        // Rules: Gold >= 0, and Earned - Spent == Gold.
                        public int Gold { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;
                        public int Spent { get; private set; } = 0;

                        public void Earn(int amount, string reason)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Gold += amount;
                            Earned += amount;
                            Console.WriteLine($"+{amount} gold ({reason})");
                        }

                        public void Spend(int price, string reason)
                        {
                            if (price > Gold)
                            {
                                Console.WriteLine($"Can't afford {reason} ({price} gold)");
                                return;
                            }

                            Gold -= price;
                            Spent += price;
                            Console.WriteLine($"-{price} gold ({reason})");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.4.d1",
                Prompt = "This should print `Level 3`, but Sharpen reports **CS0200**: Property or indexer 'Hero.Level' cannot be assigned to -- it is read only. A hero's level does change, but only through LevelUp. Fix the property.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        public int Level { get; } = 1;

                        public void LevelUp()
                        {
                            Level++;
                        }
                    }
                    """,
                ExpectedOutput = "Level 3",
                Hint = "{ get; } means nothing can ever change it. Which accessor lets only the class's own methods change it?",
                Solution = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        public int Level { get; private set; } = 1;

                        public void LevelUp()
                        {
                            Level++;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a read-only property?",
                null,
                ["A property other code can read but not change", "A property no code can read", "A public field marked readonly", "A property that can only be read once"],
                0,
                "Other code can read it. Whether the class itself can change it depends on how it's written: a private set lets it; no set at all doesn't."),
            new QuizQuestion(
                "Who can change Gold?",
                "public int Gold { get; private set; } = 0;",
                ["Only code inside its own class", "Any code", "No code, once the object is made", "Only the code at the top of the program"],
                0,
                "The get is public and the set is private, so anyone can read Gold, but only the class's own code can set it."),
            new QuizQuestion(
                "Who can change Id once the quest is made?",
                "public string Id { get; } = \"Z01-Q003\";",
                ["Nobody, not even the class's own methods", "Only the class's own methods", "Any code", "Only code that uses ref"],
                0,
                "With no set at all, a get-only property keeps the value it got as the object was made."),
            new QuizQuestion(
                "Which error do you get for setting a property from outside its class, when its set is private?",
                null,
                ["CS0272", "CS0200", "CS0122", "CS1955"],
                0,
                "CS0272 means the set exists but this code can't use it. CS0200 means there's no set at all."),
            new QuizQuestion(
                "A hero's XP only changes when she wins a fight, through GainXp. Which property fits?",
                null,
                ["public int Xp { get; private set; } = 0;", "public int Xp { get; set; } = 0;", "public int Xp { get; } = 0;", "private int Xp { get; set; } = 0;"],
                0,
                "Everyone needs to read the XP, and GainXp has to change it, so the set is private. With no set, GainXp couldn't change it; a private property couldn't be read from outside."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.4.c1", "How do you make a property others can read but only its class can change?", "Give it a private set: public int Gold { get; private set; } = 0;"),
            new RecapCard("2.3.4.c2", "What does { get; } with no set mean?", "Nothing can change the property once the object is made, not even its own class."),
            new RecapCard("2.3.4.c3", "CS0272 or CS0200?", "CS0272: the set exists, but it's private. CS0200: there's no set at all."),
            new RecapCard("2.3.4.c4", "What's the short way to write a property that only returns a private field?", "public int Gold => _gold;"),
        ],
    };

    private static LessonContent InitSetOnce() => new()
    {
        LessonId = "2.3.5",
        Concept = """
            Some values belong to an object from the moment it's made, and should never change after that: a quest's ID, a hero's race, the zone a monster comes from. C# has an accessor made for exactly those values.

            An **init accessor** is written `init` where set would go. It lets the property be set while the object is being made, and never again after that.

            ```
            public string Id { get; init; } = "Z02-Q007";
            ```

            **Why you'd want it.** Emberfall's saves and journal point at quests by their IDs, so an ID that changed halfway through a game would break them. With init, the ID is fixed the moment the quest exists, and any line that tries to change it later, even inside the Quest class, won't compile.

            Think of a blacksmith stamping a maker's mark into a blade while the steel is hot. Once it cools, the mark is there for good. You can sharpen the blade as often as you like, but never stamp it again.

            **A quest set once, at the start:**

            ```
            var quest = new Quest();
            quest.Advance();
            Console.WriteLine($"{quest.Id}: {quest.Title} ({quest.Progress}/{quest.Needed})");

            class Quest
            {
                // Rule: 0 <= Progress <= Needed
                public string Id { get; init; } = "Z02-Q007";
                public string Title { get; init; } = "The drowned bell";
                public int Needed { get; init; } = 3;
                public int Progress { get; private set; } = 0;

                public void Advance()
                {
                    Progress = Math.Min(Progress + 1, Needed);
                }
            }
            ```

            ```text
            Z02-Q007: The drowned bell (1/3)
            ```

            **Piece by piece:**

            - `{ get; init; }` is an auto-property with init in place of set. C# makes its backing field, as for any auto-property.
            - `= "Z02-Q007"` is its starting value, set as the quest is made: that's the start.
            - Progress changes as the player plays, through Advance, so it has a private set, as in lesson 2.3.4.
            - After the quest is made, `quest.Id = "Z02-Q008";` anywhere, even in one of Quest's own methods, is **CS8852**: Init-only property or indexer 'Quest.Id' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.

            That message lists the ways to set an init property while the object is being made. Unit 2.4 teaches the two that matter: constructors, and object initializers, which let the code that makes an object hand it values of its own, such as each quest its own ID. That's where init really pays off. Until then, a starting value is the only way, so an init property behaves like a get-only one, and writing init says what you mean: this is set once, at the start.

            **init or get-only?** The difference arrives in unit 2.4. A get-only property can only be given its value by its own class. An init property can also be given its value by the code that makes the object, as it's made. Both are fixed after that.

            **The four choices, from most open to most locked:**

            1. `{ get; set; }`: anyone can change it, at any time.
            2. `{ get; private set; }`: only its own class can change it, at any time.
            3. `{ get; init; }`: set while the object is being made, then never.
            4. `{ get; }`: set while the object is being made, only by its own class, then never.

            **The rules:**

            1. Write init in place of set: `{ get; init; }`.
            2. For now, give it a starting value.
            3. Use it for facts that never change once an object exists: IDs, where something comes from, what kind of thing it is.
            4. Anything that changes as the game is played wants set or a private set instead.

            **Common mistakes:**

            - Setting an init property after the object is made: **CS8852**. If it really needs to change, it isn't an init property.
            - Using init for something that changes during play, such as health. Every change becomes CS8852.
            - Mixing up init and a private set. A private set lets the class change the value whenever it likes; init doesn't let anyone change it after the start.
            """,
        UnderTheHood = """
            The compiler writes an init accessor as a set method with a special mark on it. A C# compiler that understands the mark only lets code call that method while the object is being made, in the places the CS8852 message lists. A compiler too old to understand the mark refuses to call the method at all, so even old code can't get round the rule.

            Like private and readonly, init is checked when your code is compiled. Nothing checks it while the program runs, and it costs nothing: the backing field behind `{ get; init; }` is an ordinary field, and reading the property is as quick as any other.

            init arrived in C# 9, in 2020. Before that, a value set once was written `{ get; }` and given its value in a constructor, and you'll see that in plenty of code. Unit 2.12's records are built on init properties: a record's data is usually set once, as it's made, and never changed.

            Programmers call an object that can never change after it's made immutable, like a string (lesson 1.9.6). A class that keeps all its data in init and get-only properties is immutable, as long as none of them holds something that can still change, such as an array.
            """,
        Examples =
        [
            new WorkedExample(
                "A quest set once, at the start",
                """
                var quest = new Quest();
                quest.Advance();
                Console.WriteLine($"{quest.Id}: {quest.Title} ({quest.Progress}/{quest.Needed})");

                class Quest
                {
                    // Rule: 0 <= Progress <= Needed
                    public string Id { get; init; } = "Z02-Q007";
                    public string Title { get; init; } = "The drowned bell";
                    public int Needed { get; init; } = 3;
                    public int Progress { get; private set; } = 0;

                    public void Advance()
                    {
                        Progress = Math.Min(Progress + 1, Needed);
                    }
                }
                """,
                """
                This prints `Z02-Q007: The drowned bell (1/3)`.

                The ID, title and number needed are set as the quest is made, and fixed from then on. Progress is the only part that moves, and only through Advance.

                **Try this:** add `quest.Id = "Z02-Q008";` at the top and read the error, CS8852. Then try the same line inside Advance: the error is the same.
                """),
            new WorkedExample(
                "A companion's past and present",
                """
                var wren = new Companion();
                wren.Praise();
                wren.Praise();
                wren.Ignore();
                Console.WriteLine($"{wren.Name} of {wren.Home}: loyalty {wren.Loyalty}");

                class Companion
                {
                    // Rule: 0 <= Loyalty <= 100
                    public string Name { get; init; } = "Wren";
                    public string Home { get; init; } = "Ashford";
                    public int Loyalty { get; private set; } = 50;

                    public void Praise()
                    {
                        Loyalty = Math.Min(Loyalty + 10, 100);
                    }

                    public void Ignore()
                    {
                        Loyalty = Math.Max(Loyalty - 15, 0);
                    }
                }
                """,
                """
                This prints `Wren of Ashford: loyalty 55`.

                Where Wren comes from is part of her story, set once. How loyal she is changes with what the player does, through Praise and Ignore, and those methods keep it between 0 and 100.

                **Try this:** make Loyalty init as well, and see every line that changes it turn into CS8852.
                """),
            new WorkedExample(
                "All four choices in one class",
                """
                var wolf = new Monster();
                wolf.Name = "Old Scar";
                wolf.TakeDamage(25);
                Console.WriteLine($"{wolf.Name} ({wolf.Family}): {wolf.Health}/{wolf.MaxHealth}");

                class Monster
                {
                    // Rule: 0 <= Health <= MaxHealth
                    public string Name { get; set; } = "Grey wolf";
                    public string Family { get; init; } = "Beast";
                    public int MaxHealth { get; } = 70;
                    public int Health { get; private set; } = 70;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - Math.Max(amount, 0), 0);
                    }
                }
                """,
                """
                This prints `Old Scar (Beast): 45/70`.

                Each property's accessors say who may change it. Anyone may rename the wolf. Its family is set once, at the start. Its maximum health is fixed by the class. Its health changes only through TakeDamage, which ignores negative damage and never lets the health go below 0.

                **Try this:** at the top, try setting each property in turn, and read which error each one gives: none, CS8852, CS0200 and CS0272.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quest = new Quest();
                quest.Rename();
                Console.WriteLine(quest.Id);

                class Quest
                {
                    public string Id { get; init; } = "Z02-Q007";

                    public void Rename()
                    {
                        Id = "Z02-Q008";
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS8852: an init property can't be set in a method", "It prints Z02-Q008", "It prints Z02-Q007", "Error CS0272: Id's set is private"],
                0,
                "Rename runs after the quest is made, so it's too late to set Id, even from inside the class."),
            new PredictQuestion(
                """
                var relic = new Relic();
                Console.WriteLine($"{relic.Name} from {relic.Origin}");

                class Relic
                {
                    public string Name { get; init; } = "Ashen Crown";
                    public string Origin { get; init; } = "the Cinder Vaults";
                }
                """,
                "What does this print?",
                ["Ashen Crown from the Cinder Vaults", "Nothing: init properties start empty", "Error CS8852", " from "],
                0,
                "Reading an init property is always fine. Each one holds the starting value it was given as the relic was made."),
            new PredictQuestion(
                """
                var quest = new Quest();
                quest.Progress = 2;
                Console.WriteLine(quest.Progress);

                class Quest
                {
                    public string Id { get; init; } = "Z02-Q007";
                    public int Progress { get; private set; } = 0;
                }
                """,
                "What happens when you run this?",
                ["Error CS0272: Progress's set is private", "Error CS8852: Progress is init", "It prints 2", "It prints 0"],
                0,
                "Progress isn't init: it has a private set, so code outside Quest can't set it. The error is about the private set."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Stamp it",
                Prompt = """
                    A relic's name and where it was found never change. Make both properties init instead of set. The program prints the same:

                    ```text
                    Ashen Crown, found in the Cinder Vaults
                    ```
                    """,
                StarterCode = """
                    var relic = new Relic();
                    Console.WriteLine($"{relic.Name}, found in {relic.Origin}");

                    class Relic
                    {
                        public string Name { get; set; } = "Ashen Crown";
                        public string Origin { get; set; } = "the Cinder Vaults";
                    }
                    """,
                ExpectedOutput = "Ashen Crown, found in the Cinder Vaults",
                MustContain = ["Name { get; init; }", "Origin { get; init; }"],
                Hint = "Swap the word set for init in both properties.",
                Solution = """
                    var relic = new Relic();
                    Console.WriteLine($"{relic.Name}, found in {relic.Origin}");

                    class Relic
                    {
                        public string Name { get; init; } = "Ashen Crown";
                        public string Origin { get; init; } = "the Cinder Vaults";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Where she's from",
                Prompt = """
                    Write a class `Companion` with two init properties, `Name`, starting as `Wren`, and `Home`, starting as `Ashford`, and a property `Mood`, starting as `calm`, that anyone can change. At the top, print where she's from and her mood, change her mood to `restless`, and print it again:

                    ```text
                    Wren of Ashford is calm.
                    Wren of Ashford is restless.
                    ```
                    """,
                ExpectedOutput = "Wren of Ashford is calm.\nWren of Ashford is restless.",
                MustContain = ["Name { get; init; }", "Home { get; init; }", "Mood { get; set; }"],
                MustNotContain = ["Wren of Ashford"],
                Hint = "Two lines with { get; init; } and one with { get; set; }. Build each sentence from the three properties.",
                Solution = """
                    var wren = new Companion();
                    Console.WriteLine($"{wren.Name} of {wren.Home} is {wren.Mood}.");
                    wren.Mood = "restless";
                    Console.WriteLine($"{wren.Name} of {wren.Home} is {wren.Mood}.");

                    class Companion
                    {
                        public string Name { get; init; } = "Wren";
                        public string Home { get; init; } = "Ashford";
                        public string Mood { get; set; } = "calm";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The wrong property",
                Prompt = """
                    This won't run: Sharpen reports **CS8852**, because the second line sets the relic's Name, which is init. The line was meant to record that the relic is cracked, which is its condition, not its name. Fix it so it prints:

                    ```text
                    Ashen Crown (cracked)
                    ```
                    """,
                StarterCode = """
                    var relic = new Relic();
                    relic.Name = "cracked";
                    Console.WriteLine($"{relic.Name} ({relic.Condition})");

                    class Relic
                    {
                        public string Name { get; init; } = "Ashen Crown";
                        public string Condition { get; set; } = "whole";
                    }
                    """,
                ExpectedOutput = "Ashen Crown (cracked)",
                MustContain = ["Name { get; init; }"],
                MustNotContain = ["relic.Name ="],
                Hint = "Keep Name init. Which property should the second line set?",
                Solution = """
                    var relic = new Relic();
                    relic.Condition = "cracked";
                    Console.WriteLine($"{relic.Name} ({relic.Condition})");

                    class Relic
                    {
                        public string Name { get; init; } = "Ashen Crown";
                        public string Condition { get; set; } = "whole";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Where a monster comes from",
                Prompt = """
                    Write a class `Monster` with three init properties, `Name`, starting as `Marsh lurker`, `Family`, starting as `Beast`, and `Zone`, starting as `the Reedlands`, and a property `Health`, starting at 60, that only Monster can change. Its method `TakeDamage` takes an amount off the health, never going below 0. At the top, hit it for 25 twice, then print:

                    ```text
                    Marsh lurker (Beast, the Reedlands): 10 health
                    ```
                    """,
                ExpectedOutput = "Marsh lurker (Beast, the Reedlands): 10 health",
                MustContain = ["Name { get; init; }", "Family { get; init; }", "Zone { get; init; }", "Health { get; private set; }"],
                MustNotContain = ["10 health", "Marsh lurker ("],
                Hint = "Three init properties, one with a private set, and TakeDamage using Math.Max(Health - amount, 0).",
                Solution = """
                    var lurker = new Monster();
                    lurker.TakeDamage(25);
                    lurker.TakeDamage(25);
                    Console.WriteLine($"{lurker.Name} ({lurker.Family}, {lurker.Zone}): {lurker.Health} health");

                    class Monster
                    {
                        // Rule: Health >= 0
                        public string Name { get; init; } = "Marsh lurker";
                        public string Family { get; init; } = "Beast";
                        public string Zone { get; init; } = "the Reedlands";
                        public int Health { get; private set; } = 60;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a worn key",
                Prompt = """
                    Without looking back, write a class `Item` with an init property `Name`, starting as `Iron key`, and a property `Uses`, starting at 3, that only Item can change. Its method `Use` takes one use and prints `You use the Iron key. Uses left: ` and the uses left, using Name; or, if there are none left, prints `The Iron key is worn out.`. At the top, use it four times with a loop:

                    ```text
                    You use the Iron key. Uses left: 2
                    You use the Iron key. Uses left: 1
                    You use the Iron key. Uses left: 0
                    The Iron key is worn out.
                    ```
                    """,
                ExpectedOutput = "You use the Iron key. Uses left: 2\nYou use the Iron key. Uses left: 1\nYou use the Iron key. Uses left: 0\nThe Iron key is worn out.",
                MustContain = ["Name { get; init; }", "Uses { get; private set; }", "public void Use()"],
                MustNotContain = ["the Iron key", "Uses left: 2"],
                Hint = "Use starts with a guard clause for Uses == 0. Both sentences take the name from {Name}.",
                Solution = """
                    var key = new Item();
                    for (int i = 0; i < 4; i++)
                    {
                        key.Use();
                    }

                    class Item
                    {
                        // Rule: Uses >= 0
                        public string Name { get; init; } = "Iron key";
                        public int Uses { get; private set; } = 3;

                        public void Use()
                        {
                            if (Uses == 0)
                            {
                                Console.WriteLine($"The {Name} is worn out.");
                                return;
                            }

                            Uses--;
                            Console.WriteLine($"You use the {Name}. Uses left: {Uses}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "All four choices",
                Prompt = """
                    Every property in this Hero can be changed by anyone. Give each one the right accessors, without changing the code at the top:

                    - `Name` and `Race` are set once, at the start: init.
                    - `MaxHealth` is fixed by the class itself: get-only.
                    - `Health` only changes through TakeDamage: a private set.
                    - `Title` can be changed by anyone: get and set.

                    It still prints:

                    ```text
                    Ayla the Scarred, Emberkin: 70/100
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    hero.Title = "the Scarred";
                    Console.WriteLine($"{hero.Name} {hero.Title}, {hero.Race}: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public string Name { get; set; } = "Ayla";
                        public string Race { get; set; } = "Emberkin";
                        public int MaxHealth { get; set; } = 100;
                        public int Health { get; set; } = 100;
                        public string Title { get; set; } = "the Wanderer";

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla the Scarred, Emberkin: 70/100",
                MustContain = ["Name { get; init; }", "Race { get; init; }", "MaxHealth { get; }", "Health { get; private set; }", "Title { get; set; }"],
                Hint = "Go through them one at a time, changing only what's between the braces.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    hero.Title = "the Scarred";
                    Console.WriteLine($"{hero.Name} {hero.Title}, {hero.Race}: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public int MaxHealth { get; } = 100;
                        public int Health { get; private set; } = 100;
                        public string Title { get; set; } = "the Wanderer";

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The waystone",
                Prompt = """
                    Emberfall's waystones let you travel back to places you've attuned to. Write a class `Waystone` with an init property `Place`, starting as `Ember Ford`, and a property `IsAttuned`, starting as false, that only Waystone can change.

                    - `Attune` attunes it and prints `The waystone hums. Ember Ford is attuned.`, or prints `Ember Ford is already attuned.` if it was.
                    - `Travel` prints `You travel to Ember Ford.` if it's attuned, or `You don't know the way to Ember Ford.` if not.

                    Use Place in every message. At the top, travel, attune, attune again, and travel:

                    ```text
                    You don't know the way to Ember Ford.
                    The waystone hums. Ember Ford is attuned.
                    Ember Ford is already attuned.
                    You travel to Ember Ford.
                    ```
                    """,
                ExpectedOutput = "You don't know the way to Ember Ford.\nThe waystone hums. Ember Ford is attuned.\nEmber Ford is already attuned.\nYou travel to Ember Ford.",
                MustContain = ["Place { get; init; }", "IsAttuned { get; private set; }"],
                MustNotContain = ["to Ember Ford.", "Ember Ford is"],
                Hint = "Each method is an if: Attune checks IsAttuned first, and Travel checks it too. Build every message with {Place}.",
                Solution = """
                    var stone = new Waystone();
                    stone.Travel();
                    stone.Attune();
                    stone.Attune();
                    stone.Travel();

                    class Waystone
                    {
                        public string Place { get; init; } = "Ember Ford";
                        public bool IsAttuned { get; private set; } = false;

                        public void Attune()
                        {
                            if (IsAttuned)
                            {
                                Console.WriteLine($"{Place} is already attuned.");
                                return;
                            }

                            IsAttuned = true;
                            Console.WriteLine($"The waystone hums. {Place} is attuned.");
                        }

                        public void Travel()
                        {
                            if (IsAttuned)
                            {
                                Console.WriteLine($"You travel to {Place}.");
                            }
                            else
                            {
                                Console.WriteLine($"You don't know the way to {Place}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bounty notice",
                Prompt = """
                    Write a class `Bounty` with three init properties, `Target`, starting as `Old Scar`, `Reward`, starting at 40, and `Zone`, starting as `the Greywood`, and two properties that only Bounty can change: `Sightings`, starting at 0, and `IsClaimed`, starting as false.

                    - `Sight` takes a place, adds a sighting and prints `Old Scar seen near the mill. Sightings: 1`, with the place and count.
                    - `Claim` refuses with `This bounty is already claimed.` if it's claimed, or `Nobody has tracked Old Scar yet.` if there are fewer than 2 sightings. Otherwise it marks the bounty claimed and prints `Bounty claimed: 40 gold for Old Scar.`

                    Use the properties in every message. At the top, claim, sight it near `the mill` and near `the old bridge`, then claim twice, and finally print the notice's last line, `Old Scar, the Greywood: claimed`:

                    ```text
                    Nobody has tracked Old Scar yet.
                    Old Scar seen near the mill. Sightings: 1
                    Old Scar seen near the old bridge. Sightings: 2
                    Bounty claimed: 40 gold for Old Scar.
                    This bounty is already claimed.
                    Old Scar, the Greywood: claimed
                    ```
                    """,
                ExpectedOutput = "Nobody has tracked Old Scar yet.\nOld Scar seen near the mill. Sightings: 1\nOld Scar seen near the old bridge. Sightings: 2\nBounty claimed: 40 gold for Old Scar.\nThis bounty is already claimed.\nOld Scar, the Greywood: claimed",
                MustContain = ["Target { get; init; }", "Reward { get; init; }", "Zone { get; init; }", "Sightings { get; private set; }", "IsClaimed { get; private set; }"],
                MustNotContain = ["40 gold for Old Scar", "Old Scar seen", "Old Scar, the Greywood"],
                Hint = "Claim is two guard clauses, IsClaimed first, then Sightings < 2. The last line at the top picks \"claimed\" or \"open\" with ?:.",
                Solution = """
                    var bounty = new Bounty();
                    bounty.Claim();
                    bounty.Sight("the mill");
                    bounty.Sight("the old bridge");
                    bounty.Claim();
                    bounty.Claim();

                    string status = bounty.IsClaimed ? "claimed" : "open";
                    Console.WriteLine($"{bounty.Target}, {bounty.Zone}: {status}");

                    class Bounty
                    {
                        public string Target { get; init; } = "Old Scar";
                        public int Reward { get; init; } = 40;
                        public string Zone { get; init; } = "the Greywood";
                        public int Sightings { get; private set; } = 0;
                        public bool IsClaimed { get; private set; } = false;

                        public void Sight(string place)
                        {
                            Sightings++;
                            Console.WriteLine($"{Target} seen near {place}. Sightings: {Sightings}");
                        }

                        public void Claim()
                        {
                            if (IsClaimed)
                            {
                                Console.WriteLine("This bounty is already claimed.");
                                return;
                            }

                            if (Sightings < 2)
                            {
                                Console.WriteLine($"Nobody has tracked {Target} yet.");
                                return;
                            }

                            IsClaimed = true;
                            Console.WriteLine($"Bounty claimed: {Reward} gold for {Target}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.5.d1",
                Prompt = "This should print `Grey wolf: 25 health`, but Sharpen reports **CS8852** inside TakeDamage. A wolf's health changes in every fight, so it can't be init. Give Health the accessors it needs: other code reads it, and only Wolf changes it.",
                BrokenCode = """
                    var wolf = new Wolf();
                    wolf.TakeDamage(15);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    class Wolf
                    {
                        public string Name { get; init; } = "Grey wolf";
                        public int Health { get; init; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf: 25 health",
                Hint = "Name can stay init: it never changes. Health wants { get; private set; }.",
                Solution = """
                    var wolf = new Wolf();
                    wolf.TakeDamage(15);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    class Wolf
                    {
                        public string Name { get; init; } = "Grey wolf";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does an init accessor allow?",
                null,
                ["Setting the property while the object is being made, and never after that", "Setting the property at any time, from inside its class", "Reading the property only once", "Setting the property from anywhere, as often as you like"],
                0,
                "init is set while the object is being made. After that, no code can set it, not even the class's own."),
            new QuizQuestion(
                "The quest's Id is { get; init; }. What happens with this line, once the quest has been made?",
                "quest.Id = \"Z01-Q002\";",
                ["Error CS8852: it's too late to set Id", "Id changes to Z01-Q002", "The change is quietly ignored", "Error CS1955: Id is a property"],
                0,
                "An init property can't be set once the object is made. The compiler stops the line with CS8852."),
            new QuizQuestion(
                "Which of these should be an init property?",
                null,
                ["A monster's family, such as Beast", "A monster's current health", "A hero's gold", "The arrows left in a quiver"],
                0,
                "What kind of thing a monster is never changes once it exists. The others change as the game is played."),
            new QuizQuestion(
                "What's the difference between { get; init; } and { get; private set; }?",
                null,
                ["A private set lets the class change it at any time; init only lets it be set while the object is being made", "There's no difference", "init can be changed by any code; a private set can't", "A private set can only be used once"],
                0,
                "Use a private set for state the class changes, such as Progress, and init for facts fixed at the start, such as Id."),
            new QuizQuestion(
                "With what you know so far, how does an init property get its value?",
                null,
                ["From its starting value; unit 2.4 adds constructors and object initializers", "From any method in its class", "From the first line of the program", "It always starts empty"],
                0,
                "For now, the starting value after the braces is the only way. Unit 2.4 shows how the code that makes an object can give it values of its own."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.5.c1", "What does { get; init; } mean?", "The property can be set while the object is being made, then never again."),
            new RecapCard("2.3.5.c2", "What does CS8852 mean?", "Code tried to set an init property after the object was made."),
            new RecapCard("2.3.5.c3", "Which accessors for a quest's ID, and for its progress?", "The ID is set once, at the start: init. The progress changes through the quest's methods: a private set."),
        ],
    };

    private static LessonContent ComputedProperties() => new()
    {
        LessonId = "2.3.6",
        Concept = """
            Some values don't need storing at all, because they can be worked out from values the object already has. A hero's maximum health comes from her level and her Vigour. Whether a wolf is defeated comes from its health. A **computed property** works its value out each time it's read, instead of storing it.

            ```
            public int MaxHealth => 50 + Level * 14 + Vigour * 10;
            ```

            **Why you'd want it.** If MaxHealth were stored, every method that changed the level or the Vigour would also have to work out the new maximum and store it, and one day one of them would forget. Then the hero would have the wrong maximum until something else happened to fix it. A computed property can never be out of date, because there's nothing to update.

            Think of a character sheet. A number written on it in pen has to be rubbed out and written again whenever something changes. A formula printed on the sheet is always right, because you work it out each time you look.

            **A maximum that keeps up:**

            ```
            var hero = new Hero();
            Console.WriteLine($"Level {hero.Level}: {hero.MaxHealth} max health");
            hero.LevelUp();
            Console.WriteLine($"Level {hero.Level}: {hero.MaxHealth} max health");

            class Hero
            {
                public int Level { get; private set; } = 1;
                public int Vigour { get; set; } = 4;

                public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                public void LevelUp()
                {
                    Level++;
                }
            }
            ```

            ```text
            Level 1: 104 max health
            Level 2: 118 max health
            ```

            **Piece by piece:**

            - `public int MaxHealth` starts like any property.
            - `=>` and then a value is the short get-only form from lesson 2.3.4. Here the value isn't a field: it's a sum, the health rule from lesson 2.1.9, worked out from two other properties.
            - There's no backing field. Each time MaxHealth is read, the sum runs with the hero's Level and Vigour as they are right then.
            - LevelUp only changes Level. It doesn't touch MaxHealth, and it doesn't need to.

            **More than one line.** When working the value out takes statements, give the property a get block, with return, as in lesson 2.3.2:

            ```
            public string Condition
            {
                get
                {
                    if (Health == 0)
                    {
                        return "fallen";
                    }

                    return Health * 2 >= MaxHealth ? "steady" : "badly hurt";
                }
            }
            ```

            **Questions as properties.** A computed bool reads like a question: `public bool IsDefeated => Health == 0;`, used as `if (wolf.IsDefeated)`. Name them with Is, Has or Can.

            **Property or method?** Make it a computed property when the answer is quick to work out, changes nothing, needs no arguments, and stays the same until the object changes. It should feel like reading a fact. Make it a method when it needs arguments, changes something, or takes real work. `hero.IsDefeated` and `hero.MaxHealth` are properties; `hero.TakeDamage(12)` and `purse.CanAfford(price)` are methods.

            **The rules:**

            1. Write `=>` and an expression after the name, or a get block, and no set.
            2. Work the value out from the object's other members.
            3. Keep it quick, and never change anything in it: reading must be safe at any time.
            4. Name yes-or-no ones as questions: IsDefeated, HasKey, CanCast.

            **Common mistakes:**

            - Setting one: `hero.MaxHealth = 200;` is **CS0200**, because there's nowhere to store the value. Change what it's worked out from instead.
            - `=` where you meant `=>`: `public int MaxHealth = 50 + Level * 14;` declares a field whose starting value uses a property, which is **CS0236**. `public int MaxHealth { get; } = 50 + Level * 14;` is CS0236 too. A starting value is worked out once, as the object is made, and can't use other members; `=>` is worked out every time.
            - Changing something in a get, such as counting how often it's read. Then reading the property changes the object, which nobody expects.
            """,
        UnderTheHood = """
            A computed property compiles to a single get method holding your expression. There's no backing field, so it makes the object no bigger, and there's no set method, which is why assigning it is CS0200.

            Every read runs the expression again; nothing is remembered between reads. For a few sums, that costs about the same as writing the sum out where you use it, because the JIT compiler usually copies small get methods straight into the code that reads them. If a get did slow work, such as searching thousands of items, the code reading it couldn't tell from the outside: `hero.Total` looks as cheap as any field. That's why slow work belongs in a method, whose brackets warn the reader that something is being done.

            Debuggers on a computer, such as the one in Visual Studio, show an object's properties by running their gets. A get that changed something would change your program just because you looked at it while debugging. That's the strongest reason to keep gets free of changes: then reading a property is always safe, from anywhere, as often as you like.

            You've met computed properties in .NET already: as lesson 1.17.1 said, a DateTime works out its Year from the date each time you ask.
            """,
        Examples =
        [
            new WorkedExample(
                "A maximum that keeps up",
                """
                var hero = new Hero();
                Console.WriteLine($"Level {hero.Level}: {hero.MaxHealth} max health");
                hero.LevelUp();
                Console.WriteLine($"Level {hero.Level}: {hero.MaxHealth} max health");

                class Hero
                {
                    public int Level { get; private set; } = 1;
                    public int Vigour { get; set; } = 4;

                    public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                    public void LevelUp()
                    {
                        Level++;
                    }
                }
                """,
                """
                This prints `Level 1: 104 max health` and then `Level 2: 118 max health`.

                At level 1, the sum is 50 + 14 + 40 = 104. After LevelUp, it's 50 + 28 + 40 = 118. Nothing stored 104 or 118 anywhere: each is worked out as it's read.

                **Try this:** add `hero.Vigour += 2;` before the last line. The maximum goes up by 20, and LevelUp still knows nothing about it.
                """),
            new WorkedExample(
                "A question as a property",
                """
                var wolf = new Wolf();
                int round = 1;
                while (!wolf.IsDefeated)
                {
                    wolf.TakeDamage(15);
                    Console.WriteLine($"Round {round}: the wolf has {wolf.Health} health.");
                    round++;
                }

                Console.WriteLine("The wolf limps away into the trees.");

                class Wolf
                {
                    public int Health { get; private set; } = 40;

                    public bool IsDefeated => Health == 0;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }
                """,
                """
                This prints three rounds, with the wolf on 25, 10 and then 0 health, followed by `The wolf limps away into the trees.`.

                `while (!wolf.IsDefeated)` reads like the sentence it means. Each time round, IsDefeated is worked out again from the health right then.

                **Try this:** add `public bool IsHurt => Health < 40;` and print it before the loop and after it.
                """),
            new WorkedExample(
                "A get block",
                """
                var hero = new Hero();
                Console.WriteLine(hero.Condition);
                hero.TakeDamage(60);
                Console.WriteLine(hero.Condition);
                hero.TakeDamage(60);
                Console.WriteLine(hero.Condition);

                class Hero
                {
                    public int MaxHealth { get; } = 100;
                    public int Health { get; private set; } = 100;

                    public string Condition
                    {
                        get
                        {
                            if (Health == 0)
                            {
                                return "fallen";
                            }

                            return Health * 2 >= MaxHealth ? "steady" : "badly hurt";
                        }
                    }

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }
                """,
                """
                This prints `steady`, `badly hurt` and `fallen`.

                Condition turns numbers into words for the player. At 100 health, 200 is at least 100, so the hero is steady. At 40, 80 isn't, so she's badly hurt. At 0, the guard clause answers first. `Health * 2 >= MaxHealth` means "at least half", without dividing.

                **Try this:** add a fourth answer, `unhurt`, for when Health equals MaxHealth. Where does its if have to go?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Vigour += 2;
                Console.WriteLine(hero.MaxHealth);

                class Hero
                {
                    public int Level { get; set; } = 3;
                    public int Vigour { get; set; } = 5;

                    public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                }
                """,
                "What does this print?",
                ["162", "142", "Error: MaxHealth has no set", "50"],
                0,
                "MaxHealth is worked out when it's read, after Vigour went up to 7: 50 + 42 + 70 = 162. 142 is what it was before."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int Level { get; set; } = 1;
                    public int MaxHealth = 50 + Level * 14;
                }
                """,
                "What happens when this is compiled?",
                ["Error CS0236: a field's starting value can't use Level", "It compiles, and MaxHealth keeps up with Level", "It compiles, and MaxHealth is always 64", "Error CS0200"],
                0,
                "With = instead of =>, MaxHealth is a field, and its starting value can't read another member. => would make it a computed property."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.LevelUp();
                Console.WriteLine(hero.MaxHealth);

                class Hero
                {
                    public int Level { get; private set; } = 1;
                    public int MaxHealth { get; private set; } = 64;

                    public void LevelUp()
                    {
                        Level++;
                    }
                }
                """,
                "What does this print?",
                ["64", "78", "Error CS0200", "0"],
                0,
                "MaxHealth is stored, and LevelUp never updates it, so it's still 64. As a computed property, 50 + Level * 14, it would have been 78."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it a question",
                Prompt = """
                    IsDefeated is a method here, but it's a quick question about the wolf with no arguments: it should be a computed property. Change it to `public bool IsDefeated => Health == 0;` and change the loop to match. It prints the same:

                    ```text
                    The wolf has 18 health.
                    The wolf has 0 health.
                    The wolf is defeated.
                    ```
                    """,
                StarterCode = """
                    var wolf = new Wolf();
                    while (!wolf.IsDefeated())
                    {
                        wolf.TakeDamage(18);
                        Console.WriteLine($"The wolf has {wolf.Health} health.");
                    }

                    Console.WriteLine("The wolf is defeated.");

                    class Wolf
                    {
                        public int Health { get; private set; } = 36;

                        public bool IsDefeated() => Health == 0;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "The wolf has 18 health.\nThe wolf has 0 health.\nThe wolf is defeated.",
                MustContain = ["public bool IsDefeated =>"],
                MustNotContain = ["IsDefeated()"],
                Hint = "Remove the brackets from both places: the declaration and the loop's condition.",
                Solution = """
                    var wolf = new Wolf();
                    while (!wolf.IsDefeated)
                    {
                        wolf.TakeDamage(18);
                        Console.WriteLine($"The wolf has {wolf.Health} health.");
                    }

                    Console.WriteLine("The wolf is defeated.");

                    class Wolf
                    {
                        public int Health { get; private set; } = 36;

                        public bool IsDefeated => Health == 0;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Max health",
                Prompt = """
                    Write a class `Hero` with two properties anyone can change, `Level`, starting at 1, and `Vigour`, starting at 3, and a computed property `MaxHealth`: 50 + Level × 14 + Vigour × 10. At the top, print the maximum, set the level to 5, and print it again:

                    ```text
                    Max health: 94
                    Max health: 150
                    ```
                    """,
                ExpectedOutput = "Max health: 94\nMax health: 150",
                MustContain = ["MaxHealth =>"],
                MustNotContain = ["94", "150"],
                Hint = "public int MaxHealth => 50 + Level * 14 + Vigour * 10;. At the top, hero.Level = 5; between the two lines.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"Max health: {hero.MaxHealth}");
                    hero.Level = 5;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 3;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Is the torch lit?",
                Prompt = """
                    Write a class `Torch` with a property `Fuel`, starting at 2, that only Torch can change, a method `Burn` that takes 1 off the fuel, never going below 0, and a computed property `IsLit` that's true while there's fuel. At the top, while the torch is lit, burn it and print the fuel. Then print `Darkness.`:

                    ```text
                    The torch flickers. Fuel: 1
                    The torch flickers. Fuel: 0
                    Darkness.
                    ```
                    """,
                ExpectedOutput = "The torch flickers. Fuel: 1\nThe torch flickers. Fuel: 0\nDarkness.",
                MustContain = ["public bool IsLit =>", "while (torch.IsLit)"],
                MustNotContain = ["Fuel: 1", "Fuel: 0"],
                Hint = "IsLit => Fuel > 0;. Name the torch torch, so the loop reads while (torch.IsLit).",
                Solution = """
                    var torch = new Torch();
                    while (torch.IsLit)
                    {
                        torch.Burn();
                        Console.WriteLine($"The torch flickers. Fuel: {torch.Fuel}");
                    }

                    Console.WriteLine("Darkness.");

                    class Torch
                    {
                        public int Fuel { get; private set; } = 2;

                        public bool IsLit => Fuel > 0;

                        public void Burn()
                        {
                            Fuel = Math.Max(Fuel - 1, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A stale number",
                Prompt = """
                    This hero's maximum health is stored, and LevelUp forgets to update it, so after two level-ups it's still 64. Make MaxHealth a computed property, 50 + Level × 14, so it can never be out of date:

                    ```text
                    Level 3, max health 92
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}, max health {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; private set; } = 1;
                        public int MaxHealth { get; private set; } = 64;

                        public void LevelUp()
                        {
                            Level++;
                        }
                    }
                    """,
                ExpectedOutput = "Level 3, max health 92",
                MustContain = ["MaxHealth =>"],
                Hint = "Replace the whole MaxHealth line with one that uses => and the formula. LevelUp doesn't need to change.",
                Solution = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}, max health {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; private set; } = 1;

                        public int MaxHealth => 50 + Level * 14;

                        public void LevelUp()
                        {
                            Level++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a sale",
                Prompt = """
                    Without looking back, write a class `Item` with a get-only `Name`, `Lantern`; two properties anyone can change, `BasePrice`, starting at 40, and `Discount`, a percentage starting at 0; and a computed property `Price`: the base price minus the discount's share of it, `BasePrice - BasePrice * Discount / 100`. At the top, print the item, set the discount to 25, and print it again:

                    ```text
                    Lantern: 40 gold
                    Lantern: 30 gold
                    ```
                    """,
                ExpectedOutput = "Lantern: 40 gold\nLantern: 30 gold",
                MustContain = ["Price =>", "Name { get; }"],
                MustNotContain = ["30 gold", "Lantern:"],
                Hint = "public int Price => BasePrice - BasePrice * Discount / 100;. Print {item.Name}: {item.Price} gold.",
                Solution = """
                    var item = new Item();
                    Console.WriteLine($"{item.Name}: {item.Price} gold");
                    item.Discount = 25;
                    Console.WriteLine($"{item.Name}: {item.Price} gold");

                    class Item
                    {
                        public string Name { get; } = "Lantern";
                        public int BasePrice { get; set; } = 40;
                        public int Discount { get; set; } = 0;

                        public int Price => BasePrice - BasePrice * Discount / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Condition in words",
                Prompt = """
                    Write a class `Hero` with a get-only `MaxHealth` of 80, a `Health`, starting at 80, that only Hero changes, a method `TakeDamage` that never takes the health below 0, and a computed property `Condition` with a get block. It gives `unhurt` at full health, `wounded` at half health or more, `badly hurt` below that, and `down` at 0. At the top, print the condition, then take 20, 30 and 50 damage, printing it after each:

                    ```text
                    Ayla is unhurt.
                    Ayla is wounded.
                    Ayla is badly hurt.
                    Ayla is down.
                    ```
                    """,
                ExpectedOutput = "Ayla is unhurt.\nAyla is wounded.\nAyla is badly hurt.\nAyla is down.",
                MustContain = ["public string Condition", "get", "MaxHealth { get; }"],
                MustNotContain = ["is wounded", "is down"],
                Hint = "Check in order: Health == MaxHealth, then Health * 2 >= MaxHealth, then Health > 0. Whatever's left is down.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"Ayla is {hero.Condition}.");
                    hero.TakeDamage(20);
                    Console.WriteLine($"Ayla is {hero.Condition}.");
                    hero.TakeDamage(30);
                    Console.WriteLine($"Ayla is {hero.Condition}.");
                    hero.TakeDamage(50);
                    Console.WriteLine($"Ayla is {hero.Condition}.");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public int MaxHealth { get; } = 80;
                        public int Health { get; private set; } = 80;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Property or method?",
                Prompt = """
                    This pack has three methods. Two of them are quick questions with no arguments that change nothing: make them computed properties, `Space` and `IsFull`. The third changes the pack, so it stays a method. Change the top to match. It prints the same:

                    ```text
                    Space left: 18, full: False
                    Space left: 0, full: True
                    ```
                    """,
                StarterCode = """
                    var pack = new Pack();
                    pack.Add(12);
                    Console.WriteLine($"Space left: {pack.Space()}, full: {pack.IsFull()}");
                    pack.Add(18);
                    Console.WriteLine($"Space left: {pack.Space()}, full: {pack.IsFull()}");

                    class Pack
                    {
                        // Rule: 0 <= Weight <= Limit
                        public int Limit { get; } = 30;
                        public int Weight { get; private set; } = 0;

                        public int Space() => Limit - Weight;

                        public bool IsFull() => Weight >= Limit;

                        public void Add(int weight)
                        {
                            Weight = Math.Min(Weight + Math.Max(weight, 0), Limit);
                        }
                    }
                    """,
                ExpectedOutput = "Space left: 18, full: False\nSpace left: 0, full: True",
                MustContain = ["public int Space =>", "public bool IsFull =>", "public void Add(int"],
                MustNotContain = ["Space()", "IsFull()"],
                Hint = "Take the brackets off the two questions, where they're declared and where they're used. Add keeps its brackets.",
                Solution = """
                    var pack = new Pack();
                    pack.Add(12);
                    Console.WriteLine($"Space left: {pack.Space}, full: {pack.IsFull}");
                    pack.Add(18);
                    Console.WriteLine($"Space left: {pack.Space}, full: {pack.IsFull}");

                    class Pack
                    {
                        // Rule: 0 <= Weight <= Limit
                        public int Limit { get; } = 30;
                        public int Weight { get; private set; } = 0;

                        public int Space => Limit - Weight;

                        public bool IsFull => Weight >= Limit;

                        public void Add(int weight)
                        {
                            Weight = Math.Min(Weight + Math.Max(weight, 0), Limit);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The stat line",
                Prompt = """
                    Write a class `Hero` with:

                    - `Level`, starting at 1, and `Xp`, starting at 0, which only Hero changes;
                    - `Vigour`, starting at 4, and `Might`, starting at 6, which anyone can change;
                    - computed properties `MaxHealth`, 50 + Level × 14 + Vigour × 10; `XpToNext`, Level × 100; `Attack`, Might × 2 + Level; and `StatLine`, a line like the ones below;
                    - a method `GainXp`, which adds the experience, then, while it's at least XpToNext, takes XpToNext off, adds a level and prints `Level up! Level ` and the level.

                    At the top, print the stat line, give the hero 250 experience, and print the stat line again:

                    ```text
                    Level 1 | Health 104 | Attack 13 | XP 0/100
                    Level up! Level 2.
                    Level 2 | Health 118 | Attack 14 | XP 150/200
                    ```
                    """,
                ExpectedOutput = "Level 1 | Health 104 | Attack 13 | XP 0/100\nLevel up! Level 2.\nLevel 2 | Health 118 | Attack 14 | XP 150/200",
                MustContain = ["MaxHealth =>", "XpToNext =>", "Attack =>", "StatLine =>"],
                MustNotContain = ["Health 104", "XP 150"],
                Hint = "Inside GainXp's loop, take XpToNext off before adding the level, because XpToNext changes as soon as Level does.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine(hero.StatLine);
                    hero.GainXp(250);
                    Console.WriteLine(hero.StatLine);

                    class Hero
                    {
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Vigour { get; set; } = 4;
                        public int Might { get; set; } = 6;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                        public int XpToNext => Level * 100;
                        public int Attack => Might * 2 + Level;
                        public string StatLine => $"Level {Level} | Health {MaxHealth} | Attack {Attack} | XP {Xp}/{XpToNext}";

                        public void GainXp(int amount)
                        {
                            Xp += Math.Max(amount, 0);
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! Level {Level}.");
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
                Id = "2.3.6.d1",
                Prompt = "This should print `Max health: 106`, but Sharpen reports **CS0236**: A field initializer cannot reference the non-static field, method, or property 'Hero.Level'. MaxHealth was meant to be a computed property. Fix it.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Level = 4;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int MaxHealth = 50 + Level * 14;
                    }
                    """,
                ExpectedOutput = "Max health: 106",
                Hint = "One character makes the difference between a field with a starting value and a computed property.",
                Solution = """
                    var hero = new Hero();
                    hero.Level = 4;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int MaxHealth => 50 + Level * 14;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.6.d2",
                Prompt = "The plan was to raise the hero's maximum health by 30, but this won't run: Sharpen reports **CS0200**, because MaxHealth is computed. Each point of Vigour is worth 10 health, so raise her Vigour by 3 instead. It should print `Max health: 148`.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.MaxHealth += 30;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 2;
                        public int Vigour { get; set; } = 4;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
                ExpectedOutput = "Max health: 148",
                Hint = "A computed property can't be set. Change one of the values it's worked out from.",
                Solution = """
                    var hero = new Hero();
                    hero.Vigour += 3;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 2;
                        public int Vigour { get; set; } = 4;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a computed property?",
                null,
                ["A property that works out its value each time it's read, instead of storing it", "A property whose value is worked out once, when the object is made", "A property that can only hold numbers", "A method that's called with brackets"],
                0,
                "It has no backing field. Its get works the answer out from the object's other members, every time."),
            new QuizQuestion(
                "When does Health == 0 run?",
                "public bool IsDefeated => Health == 0;",
                ["Every time IsDefeated is read", "Once, when the object is made", "Whenever Health changes", "Never: IsDefeated is a field"],
                0,
                "A computed property's expression runs on each read. Nothing runs when Health changes."),
            new QuizQuestion(
                "Which of these should be a method, not a computed property?",
                null,
                ["TakeDamage, because it changes the hero and needs an amount", "IsDefeated", "MaxHealth", "XpToNext"],
                0,
                "The others are quick answers worked out from the hero's state. TakeDamage changes things and needs an argument."),
            new QuizQuestion(
                "What's the difference between A and B?",
                """
                public int A => Level * 10;
                public int B { get; } = 10;
                """,
                ["A is worked out on every read; B is stored once, when the object is made", "They're the same", "A is stored; B is worked out on every read", "B can be changed by any code"],
                0,
                "=> after the name makes a computed property. { get; } = 10 is a get-only auto-property with a starting value."),
            new QuizQuestion(
                "Why does hero.MaxHealth = 200; fail with CS0200, when MaxHealth is computed?",
                null,
                ["A computed property has no set: there's nowhere to store the value", "MaxHealth is private", "200 is too big for an int", "The hero must level up first"],
                0,
                "To change a computed property's answer, change what it's worked out from, such as Level or Vigour."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.6.c1", "What is a computed property?", "A property with no backing field that works its value out every time it's read, such as MaxHealth => 50 + Level * 14."),
            new RecapCard("2.3.6.c2", "Why compute MaxHealth instead of storing it?", "A stored copy goes out of date when Level changes; a computed one is always right."),
            new RecapCard("2.3.6.c3", "Computed property or method?", "A property when the answer is quick, changes nothing and needs no arguments. A method when it needs arguments, changes something or takes real work."),
        ],
    };

    private static LessonContent CheckingValuesInASetter() => new()
    {
        LessonId = "2.3.7",
        Concept = """
            A property's set is the one door every new value comes through. That makes it the place to check values, so the object's rules hold however a value arrives: from the shop, a quest, a trap or the player's typing. Lesson 2.3.1 kept health from going below 0 with Math.Max. This lesson looks at the choices a setter has, and at the traps around it.

            **What a setter can do with a value.** Each setter picks whichever of these fits its rule, much as lesson 2.2.3's methods did:

            1. Clamp it: bring it back into range. This suits numbers where going past a limit is a normal part of play: a big hit takes the health below 0, and a strong potion overshoots the maximum. `set => _health = Math.Clamp(value, 0, MaxHealth);`
            2. Tidy it: turn it into one standard form. This suits text the player types, with stray spaces at the ends or odd capitals. `set => _name = value.Trim();`
            3. Ignore nonsense: keep the old value when the new one makes no sense, such as a blank name. The setter checks first and only stores a value that passes.

            Think of the guards at a town gate. One lets every cart through but unloads anything over the legal weight: that's clamping. One makes every traveller write their name in the book the same way: tidying. One turns back a cart with nobody driving it: ignoring nonsense.

            **A hero who keeps her rules:**

            ```
            var hero = new Hero();
            hero.Name = "   Ayla ";
            hero.Health -= 150;
            Console.WriteLine($"[{hero.Name}] {hero.Health}/{hero.MaxHealth}");
            hero.Name = "  ";
            hero.Health += 500;
            Console.WriteLine($"[{hero.Name}] {hero.Health}/{hero.MaxHealth}");

            class Hero
            {
                // Rules: Name is never blank, and 0 <= Health <= MaxHealth.
                private string _name = "Hero";
                private int _health = 100;

                public int MaxHealth { get; } = 100;

                public string Name
                {
                    get => _name;
                    set
                    {
                        string name = value.Trim();
                        if (name.Length > 0)
                        {
                            _name = name;
                        }
                    }
                }

                public int Health
                {
                    get => _health;
                    set => _health = Math.Clamp(value, 0, MaxHealth);
                }
            }
            ```

            ```text
            [Ayla] 0/100
            [Ayla] 100/100
            ```

            **Piece by piece:**

            - Name's set tidies the value with Trim (lesson 1.9.2) into a local variable first, then stores it only if something is left. `"   Ayla "` is stored as `Ayla`, and `"  "` is ignored, so the hero keeps her name. Tidy first, then check: `"  "` only looks empty once it's trimmed.
            - Health's set clamps between 0 and MaxHealth: -50 is stored as 0, and 500 as 100.
            - The square brackets in the output show there are no stray spaces left in the name.

            **A setter can't say no out loud.** It has no return value, so the code that set the property can't tell whether its value was used. When a change can fail as a normal part of play, such as buying something you can't afford, write a method that returns bool instead, like Spend in lesson 2.2.3, so the caller can tell the player. For values that can only come from a bug, unit 4.1 shows a louder way: stopping the program with an exception that says what went wrong.

            **Three traps:**

            1. Changing the backing field directly. A method that writes `_health -= amount;` goes round the setter and skips its rule. Write `Health -= amount;` and the rule is kept. The setter is only the one door if the class's own code uses it too.
            2. Starting values aren't checked. `private int _health = 500;` is stored as it is, without the setter running. Choose starting values that keep the rules.
            3. Rules that link two properties. If MaxHealth can change, Health's rule depends on it. When MaxHealth drops below the current health, nothing brings the health down unless MaxHealth's setter does it, with a line such as `Health = Math.Min(Health, _maxHealth);`.

            **The rules:**

            1. Write each property's rule in a comment at the top of the class.
            2. In the setter, clamp numbers, tidy text, and ignore values that make no sense.
            3. Everywhere else in the class, use the property, not its backing field.
            4. Give backing fields starting values that keep the rules.
            5. When one property's rule depends on another, the other's setter has to keep it too.
            6. When a change can fail in normal play, use a method that returns bool, not a setter.

            **Common mistakes.** None of these stops the program compiling:

            - A method that changes the backing field, skipping the setter's rule.
            - A setter that checks a tidied value, then stores the untidied `value` by mistake.
            - A maximum that drops without bringing the value it limits down with it.
            - A setter that quietly ignores a change the player needed to hear about.
            """,
        UnderTheHood = """
            Why put the check in the setter, and not in the code that changes the health? Count the places in a game that change a hero's health: every enemy, every trap, every potion, every spell, every fall. A check written at each of them will be forgotten at one. A check written in the setter is written once and can't be forgotten, because there's no other way in.

            One door also makes bugs easy to catch. If a hero's health ever comes out wrong, put a breakpoint (lesson 1.6.2) on the setter's line. Every change to the health, from anywhere in the game, stops there, with value ready to read.

            A setter that ignores nonsense is quiet: nothing tells the caller. That's right for a blank name typed by mistake, which the player can see wasn't used. It's wrong for anything the player needs to know about, such as a purchase that didn't happen. That's why buying is a method that returns bool, and why professional code often stops the program, with the exceptions of unit 4.1, when a value could only have come from a bug, such as a negative price. Games still clamp most values that come from play, because a player should never see a crash just because a potion healed a little too much.

            Order matters inside a setter. Work the new value out completely, into a local variable, and store it last. Until the last line, the backing field still holds the old value, which is often useful, as the gold ledger in lesson 2.3.2 showed.
            """,
        Examples =
        [
            new WorkedExample(
                "Clamp, tidy and ignore",
                """
                var hero = new Hero();
                hero.Name = "   Ayla ";
                hero.Health -= 150;
                Console.WriteLine($"[{hero.Name}] {hero.Health}/{hero.MaxHealth}");
                hero.Name = "  ";
                hero.Health += 500;
                Console.WriteLine($"[{hero.Name}] {hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    // Rules: Name is never blank, and 0 <= Health <= MaxHealth.
                    private string _name = "Hero";
                    private int _health = 100;

                    public int MaxHealth { get; } = 100;

                    public string Name
                    {
                        get => _name;
                        set
                        {
                            string name = value.Trim();
                            if (name.Length > 0)
                            {
                                _name = name;
                            }
                        }
                    }

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Clamp(value, 0, MaxHealth);
                    }
                }
                """,
                """
                This prints `[Ayla] 0/100` and then `[Ayla] 100/100`.

                The name is tidied and then checked; the health is clamped. Whatever the code at the top throws at the hero, the rules in the comment are true after every line.

                **Try this:** set the name to `"Bram"` and print it. Then set it to `""`, and check that Bram is kept.
                """),
            new WorkedExample(
                "One door, even inside the class",
                """
                var hero = new Hero();
                hero.TakeDamage(30);
                hero.Heal(50);
                hero.TakeDamage(-40);
                Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    // Rule: 0 <= Health <= MaxHealth
                    private int _health = 80;

                    public int MaxHealth { get; } = 80;

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Clamp(value, 0, MaxHealth);
                    }

                    public void TakeDamage(int amount)
                    {
                        Health -= Math.Max(amount, 0);
                    }

                    public void Heal(int amount)
                    {
                        Health += Math.Max(amount, 0);
                    }
                }
                """,
                """
                This prints `Health: 80/80`.

                30 damage leaves 50. Healing 50 would make 100, but the setter clamps it to 80. Damage of -40 would heal, so TakeDamage ignores it: `Math.Max(-40, 0)` is 0.

                TakeDamage and Heal change `Health`, not `_health`, so the setter's rule covers them too. Only the property's own accessors touch the backing field.

                **Try this:** change Heal to `_health += Math.Max(amount, 0);`, and move `hero.Heal(50);` down to just before the WriteLine. The hero ends on 100 out of 80: the rule was skipped.
                """),
            new WorkedExample(
                "When the maximum drops",
                """
                var hero = new Hero();
                hero.MaxHealth = 60;
                Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                hero.MaxHealth = 120;
                hero.Health += 100;
                Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    // Rules: MaxHealth >= 1, and 0 <= Health <= MaxHealth.
                    private int _maxHealth = 100;
                    private int _health = 100;

                    public int MaxHealth
                    {
                        get => _maxHealth;
                        set
                        {
                            _maxHealth = Math.Max(value, 1);
                            Health = Math.Min(Health, _maxHealth);
                        }
                    }

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Clamp(value, 0, MaxHealth);
                    }
                }
                """,
                """
                This prints `Health: 60/60` and then `Health: 120/120`.

                A curse might lower a hero's maximum health. MaxHealth's setter stores the new maximum, then brings Health down to it if it's above it. Without that second line, the first print would say 100/60, breaking the rule.

                Raising the maximum to 120 doesn't heal the hero. Then 60 + 100 is clamped to the new maximum, 120.

                **Try this:** delete the line `Health = Math.Min(Health, _maxHealth);` and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Name = " Ayla ";
                hero.Name = "   ";
                Console.WriteLine($"[{hero.Name}]");

                class Hero
                {
                    private string _name = "Hero";

                    public string Name
                    {
                        get => _name;
                        set
                        {
                            string name = value.Trim();
                            if (name.Length > 0)
                            {
                                _name = name;
                            }
                        }
                    }
                }
                """,
                "What does this print?",
                ["[Ayla]", "[ Ayla ]", "[]", "[Hero]"],
                0,
                "\" Ayla \" is trimmed and stored. \"   \" trims to nothing, so it's ignored, and Ayla is kept."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.TakeDamage(130);
                Console.WriteLine(hero.Health);

                class Hero
                {
                    private int _health = 100;

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Max(value, 0);
                    }

                    public void TakeDamage(int amount)
                    {
                        _health -= amount;
                    }
                }
                """,
                "What does this print?",
                ["-30", "0", "100", "130"],
                0,
                "TakeDamage changes the backing field directly, so the setter's Math.Max never runs. Writing Health -= amount; would have kept the rule."),
            new PredictQuestion(
                """
                var mage = new Mage();
                Console.WriteLine(mage.Mana);

                class Mage
                {
                    private int _mana = 80;

                    public int Mana
                    {
                        get => _mana;
                        set => _mana = Math.Clamp(value, 0, 50);
                    }
                }
                """,
                "What does this print?",
                ["80", "50", "0", "Error: 80 breaks the rule"],
                0,
                "A backing field's starting value is stored as it is; the setter never runs. The starting value has to keep the rule itself."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Tidy the name",
                Prompt = """
                    This hero's name keeps the spaces it was typed with. Change Name's set so it stores the value with the spaces at both ends trimmed off. It should print:

                    ```text
                    [Wren]
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "  Wren  ";
                    Console.WriteLine($"[{hero.Name}]");

                    class Hero
                    {
                        private string _name = "Hero";

                        public string Name
                        {
                            get => _name;
                            set => _name = value;
                        }
                    }
                    """,
                ExpectedOutput = "[Wren]",
                MustContain = ["value.Trim()"],
                Hint = "Trim gives back the text without the spaces at its ends. Store that, not value as it is.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "  Wren  ";
                    Console.WriteLine($"[{hero.Name}]");

                    class Hero
                    {
                        private string _name = "Hero";

                        public string Name
                        {
                            get => _name;
                            set => _name = value.Trim();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Text speed",
                Prompt = """
                    Write a class `Settings` with a backing field `_textSpeed` starting at 5, and a property `TextSpeed` whose set clamps the value between 1 and 10. At the top, set the speed to 15 and print it, then set it to 0 and print it:

                    ```text
                    Text speed: 10
                    Text speed: 1
                    ```
                    """,
                ExpectedOutput = "Text speed: 10\nText speed: 1",
                MustContain = ["private int _textSpeed", "Math.Clamp(value, 1, 10)"],
                MustNotContain = ["speed: 10", "speed: 1\""],
                Hint = "set => _textSpeed = Math.Clamp(value, 1, 10);",
                Solution = """
                    var settings = new Settings();
                    settings.TextSpeed = 15;
                    Console.WriteLine($"Text speed: {settings.TextSpeed}");
                    settings.TextSpeed = 0;
                    Console.WriteLine($"Text speed: {settings.TextSpeed}");

                    class Settings
                    {
                        // Rule: 1 <= _textSpeed <= 10
                        private int _textSpeed = 5;

                        public int TextSpeed
                        {
                            get => _textSpeed;
                            set => _textSpeed = Math.Clamp(value, 1, 10);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "No blank names",
                Prompt = """
                    Write a class `Companion` with a backing field `_name` starting as `Wren`, and a property `Name` whose set trims the value and stores it only if something is left. At the top, set the name to `"  Moss  "`, then to `"   "`, then to `"Briar"`, printing it after each:

                    ```text
                    Your companion is Moss.
                    Your companion is Moss.
                    Your companion is Briar.
                    ```
                    """,
                ExpectedOutput = "Your companion is Moss.\nYour companion is Moss.\nYour companion is Briar.",
                MustContain = ["private string _name", "value.Trim()", "public string Name"],
                MustNotContain = ["is Moss", "is Briar"],
                Hint = "The set needs a block: trim into a local variable, then an if that stores it when its Length is more than 0.",
                Solution = """
                    var companion = new Companion();
                    companion.Name = "  Moss  ";
                    Console.WriteLine($"Your companion is {companion.Name}.");
                    companion.Name = "   ";
                    Console.WriteLine($"Your companion is {companion.Name}.");
                    companion.Name = "Briar";
                    Console.WriteLine($"Your companion is {companion.Name}.");

                    class Companion
                    {
                        // Rule: Name is never blank.
                        private string _name = "Wren";

                        public string Name
                        {
                            get => _name;
                            set
                            {
                                string name = value.Trim();
                                if (name.Length > 0)
                                {
                                    _name = name;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Through the door",
                Prompt = """
                    Health's setter keeps it from going below 0, but TakeDamage goes round it by changing the backing field directly, so a big hit leaves the hero on -20. Make TakeDamage change the property instead. It should print:

                    ```text
                    Health: 0
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(120);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        // Rule: _health >= 0
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(value, 0);
                        }

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 0",
                MustContain = ["Health -= amount"],
                MustNotContain = ["_health -= amount"],
                Hint = "One character: the property's name has no underscore and starts with a capital.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(120);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        // Rule: _health >= 0
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(value, 0);
                        }

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: damage and healing",
                Prompt = """
                    Without looking back, write a class `Hero` with a get-only `MaxHealth` of 90, a backing field `_health` starting at 90, and a property `Health` whose set keeps it between 0 and MaxHealth. Add methods `TakeDamage` and `Heal` that change Health through the property, and ignore negative amounts. At the top, take 35 damage, heal -50, heal 100, then take 200 damage, printing the health after each:

                    ```text
                    Health: 55/90
                    Health: 55/90
                    Health: 90/90
                    Health: 0/90
                    ```
                    """,
                ExpectedOutput = "Health: 55/90\nHealth: 55/90\nHealth: 90/90\nHealth: 0/90",
                MustContain = ["Math.Clamp(value, 0, MaxHealth)", "Health -=", "Health +="],
                MustNotContain = ["_health -=", "_health +=", "55/90"],
                Hint = "Each method is one line: Health -= Math.Max(amount, 0); and Health += Math.Max(amount, 0);.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(35);
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    hero.Heal(-50);
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    hero.Heal(100);
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    hero.TakeDamage(200);
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        private int _health = 90;

                        public int MaxHealth { get; } = 90;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, MaxHealth);
                        }

                        public void TakeDamage(int amount)
                        {
                            Health -= Math.Max(amount, 0);
                        }

                        public void Heal(int amount)
                        {
                            Health += Math.Max(amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Quest IDs in one form",
                Prompt = """
                    Emberfall's quest IDs are always written like `Z04-Q012`: eight characters, upper case. Write a class `Quest` with a backing field `_id` starting as `Z00-Q000`, and a property `Id` whose set trims the value and makes it upper case, then stores it only if it's exactly 8 characters long. At the top, set the ID to `" z04-q012 "`, then `"q12"`, then `"z05-q001"`, printing it after each:

                    ```text
                    Quest Z04-Q012
                    Quest Z04-Q012
                    Quest Z05-Q001
                    ```
                    """,
                ExpectedOutput = "Quest Z04-Q012\nQuest Z04-Q012\nQuest Z05-Q001",
                MustContain = ["private string _id", "Trim()", "ToUpper()"],
                MustNotContain = ["Quest Z0"],
                Hint = "Tidy first, into a local variable: value.Trim().ToUpper(). Then store it only if its Length is 8.",
                Solution = """
                    var quest = new Quest();
                    quest.Id = " z04-q012 ";
                    Console.WriteLine($"Quest {quest.Id}");
                    quest.Id = "q12";
                    Console.WriteLine($"Quest {quest.Id}");
                    quest.Id = "z05-q001";
                    Console.WriteLine($"Quest {quest.Id}");

                    class Quest
                    {
                        // Rule: Id is 8 characters, in upper case, with no spaces at its ends.
                        private string _id = "Z00-Q000";

                        public string Id
                        {
                            get => _id;
                            set
                            {
                                string id = value.Trim().ToUpper();
                                if (id.Length == 8)
                                {
                                    _id = id;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "When the maximum drops",
                Prompt = """
                    A curse lowers this hero's maximum health to 50, but her health stays at 100, which breaks the rule. Change MaxHealth's set so that, after storing the new maximum, it brings Health down to it, through the property. It should print:

                    ```text
                    Health: 50/50
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.MaxHealth = 50;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rules: MaxHealth >= 1, and 0 <= Health <= MaxHealth.
                        private int _maxHealth = 100;
                        private int _health = 100;

                        public int MaxHealth
                        {
                            get => _maxHealth;
                            set => _maxHealth = Math.Max(value, 1);
                        }

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, MaxHealth);
                        }
                    }
                    """,
                ExpectedOutput = "Health: 50/50",
                MustContain = ["Health = Math.Min(Health, "],
                Hint = "MaxHealth's set needs a block with two statements: store the maximum, then Health = Math.Min(Health, _maxHealth);.",
                Solution = """
                    var hero = new Hero();
                    hero.MaxHealth = 50;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rules: MaxHealth >= 1, and 0 <= Health <= MaxHealth.
                        private int _maxHealth = 100;
                        private int _health = 100;

                        public int MaxHealth
                        {
                            get => _maxHealth;
                            set
                            {
                                _maxHealth = Math.Max(value, 1);
                                Health = Math.Min(Health, _maxHealth);
                            }
                        }

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, MaxHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Name your hero",
                Prompt = """
                    Write a class `Hero` with a backing field `_name` starting as `Hero`, and a property `Name` whose set:

                    - trims the value, and ignores it if nothing is left;
                    - cuts it to its first 12 characters if it's longer than that;
                    - stores it with a capital first letter and the rest in lower case.

                    At the top, the player types names until they type `done`, or the input runs out. Set each one as the hero's name and print `Name: ` and the name. If the player types `  ayla  `, `   `, `bRAM`, `Thessalindrawyn` and `done`, it prints:

                    ```text
                    Name: Ayla
                    Name: Ayla
                    Name: Bram
                    Name: Thessalindra
                    ```
                    """,
                Input = ["  ayla  ", "   ", "bRAM", "Thessalindrawyn", "done"],
                ExpectedOutput = "Name: Ayla\nName: Ayla\nName: Bram\nName: Thessalindra",
                MustContain = ["private string _name", "Trim()", "Substring(", "Console.ReadLine()"],
                MustNotContain = ["Name: Ayla", "Name: Bram"],
                Hint = "Guard clause first: if the trimmed name's Length is 0, return. Then cut it with Substring(0, 12) if it's too long. char.ToUpper(name[0]) + name.Substring(1).ToLower() gives the capital and the rest.",
                Solution = """
                    var hero = new Hero();
                    string typed = Console.ReadLine() ?? "done";

                    while (typed != "done")
                    {
                        hero.Name = typed;
                        Console.WriteLine($"Name: {hero.Name}");
                        typed = Console.ReadLine() ?? "done";
                    }

                    class Hero
                    {
                        // Rule: Name is 1 to 12 characters, with a capital first letter and the rest in lower case.
                        private string _name = "Hero";

                        public string Name
                        {
                            get => _name;
                            set
                            {
                                string name = value.Trim();
                                if (name.Length == 0)
                                {
                                    return;
                                }

                                if (name.Length > 12)
                                {
                                    name = name.Substring(0, 12);
                                }

                                _name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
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
                Id = "2.3.7.d1",
                Prompt = """
                    This setter trims the name and checks it, but the name still comes out with its spaces. Find the bug, so it prints:

                    ```text
                    [Moss]
                    ```
                    """,
                BrokenCode = """
                    var companion = new Companion();
                    companion.Name = "  Moss ";
                    Console.WriteLine($"[{companion.Name}]");

                    class Companion
                    {
                        private string _name = "Wren";

                        public string Name
                        {
                            get => _name;
                            set
                            {
                                string name = value.Trim();
                                if (name.Length > 0)
                                {
                                    _name = value;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Moss]",
                Hint = "Two variables hold the new name here, one tidied and one not. Which one is stored?",
                Solution = """
                    var companion = new Companion();
                    companion.Name = "  Moss ";
                    Console.WriteLine($"[{companion.Name}]");

                    class Companion
                    {
                        private string _name = "Wren";

                        public string Name
                        {
                            get => _name;
                            set
                            {
                                string name = value.Trim();
                                if (name.Length > 0)
                                {
                                    _name = name;
                                }
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.7.d2",
                Prompt = """
                    The rule says a mage's mana is never above 50, but she starts on 80 of 50. The setter is right; something else isn't. Fix it so it prints:

                    ```text
                    Mana: 50/50
                    Mana: 30/50
                    ```
                    """,
                BrokenCode = """
                    var mage = new Mage();
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");
                    mage.Mana -= 20;
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");

                    class Mage
                    {
                        // Rule: 0 <= Mana <= MaxMana
                        private int _mana = 80;

                        public int MaxMana { get; } = 50;

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Clamp(value, 0, MaxMana);
                        }
                    }
                    """,
                ExpectedOutput = "Mana: 50/50\nMana: 30/50",
                Hint = "A backing field's starting value doesn't go through the setter, so nothing checks it.",
                Solution = """
                    var mage = new Mage();
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");
                    mage.Mana -= 20;
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");

                    class Mage
                    {
                        // Rule: 0 <= Mana <= MaxMana
                        private int _mana = 50;

                        public int MaxMana { get; } = 50;

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Clamp(value, 0, MaxMana);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why check values in a property's set?",
                null,
                ["Every new value comes through it, so the rule holds however the value arrives", "Setters run faster than methods", "The compiler checks the rule for you there", "A value can't be checked anywhere else"],
                0,
                "The set is the one door into the property. A check written there is written once and can't be skipped from outside."),
            new QuizQuestion(
                "A strong potion would take a hero past her maximum health. What should Health's setter do?",
                null,
                ["Clamp it to the maximum", "Ignore the potion completely", "Stop the program", "Store it as it is"],
                0,
                "Going past a limit is a normal part of play here, so the setter brings the value back into range."),
            new QuizQuestion(
                "What's wrong with this method, in a class whose Gold property keeps gold at 0 or more?",
                """
                public void Pay(int price)
                {
                    _gold -= price;
                }
                """,
                ["It changes the backing field directly, so Gold's setter and its rule are skipped", "Nothing", "It's CS0122: _gold is private", "It should use += instead"],
                0,
                "Inside the class, the backing field can be reached, but going through it skips the setter. Gold -= price; keeps the rule."),
            new QuizQuestion(
                "Does a backing field's starting value go through the setter?",
                null,
                ["No: it's stored as it is, so it must keep the rules itself", "Yes, always", "Only for strings", "Only if the setter uses Math.Clamp"],
                0,
                "Starting values are stored straight into the field as the object is made. No set runs."),
            new QuizQuestion(
                "Buying an item the player can't afford should be handled by…",
                null,
                ["a method that returns bool, so the caller can tell the player", "a setter that quietly ignores the change", "a setter that clamps the gold to 0", "a computed property"],
                0,
                "A setter can't say whether it used the value. A method like Spend can answer, and the shop can then explain."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.7.c1", "What three things can a setter do with a value that breaks a rule?", "Clamp it into range, tidy it into one form, or ignore it if it makes no sense."),
            new RecapCard("2.3.7.c2", "Why should a class's own methods use the property, not the backing field?", "So every change goes through the setter, and its rule is never skipped."),
            new RecapCard("2.3.7.c3", "When should a change be a method that returns bool, not a setter?", "When it can fail as a normal part of play, such as buying something you can't afford, so the caller can tell the player."),
            new RecapCard("2.3.7.c4", "Is a backing field's starting value checked by the setter?", "No. It's stored as it is, so choose one that keeps the rules."),
        ],
    };

    private static LessonContent TheFieldKeyword() => new()
    {
        LessonId = "2.3.8",
        Concept = """
            Lesson 2.3.7's Health needed a backing field, `_health`, only so that its setter could clamp. Its get did nothing but return the field. C# 14, which came with .NET 10, cuts that down. Inside a property's accessors, the **field keyword**, `field`, means the backing field C# made for that property. You don't declare one yourself:

            ```
            public int Health
            {
                get;
                set => field = Math.Clamp(value, 0, MaxHealth);
            } = 100;
            ```

            **Why you'd want it.** Most rules need code in only one accessor, usually set. Before C# 14, one small rule meant writing the whole thing by hand: a private field, a name for it, a get to return it and a set to check it. With field, the property stays almost as short as an auto-property, and the rule still has a place to live.

            Think of the storage chest from lesson 2.3.3. An auto-property is the chest from the carpenter's shop. A full property is a chest you build yourself, plank by plank, just to fit a special lock. The field keyword is buying the ready-made chest and changing only the lock.

            **A health with no backing field to write:**

            ```
            var hero = new Hero();
            hero.Health -= 130;
            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
            hero.Health += 70;
            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

            class Hero
            {
                // Rule: 0 <= Health <= MaxHealth
                public int MaxHealth { get; } = 100;

                public int Health
                {
                    get;
                    set => field = Math.Clamp(value, 0, MaxHealth);
                } = 100;
            }
            ```

            ```text
            Health: 0/100
            Health: 70/100
            ```

            **Piece by piece:**

            - `get;` has no code, as in an auto-property: C# writes it, and it returns the backing field.
            - `set => field = ...` has code. `field` is the backing field C# made for Health, so the clamped value is stored there.
            - `= 100;` after the closing brace is the starting value, as for an auto-property. A property that uses field, or has an accessor with no code, can have one.
            - There's no `_health` anywhere. The backing field has no name you can use outside Health's own accessors.

            **What else it can do:**

            - Tidy text, on one line when it's short: `public string Title { get; set => field = value.Trim(); } = "the Wanderer";`
            - Have a set block, to ignore nonsense: check the value, and only then write `field = name;`.
            - Use field in get as well, when both accessors need code.
            - Have a private set, as in `{ get; private set => field = Math.Max(value, 0); }`.

            **A bonus: the rule can't be skipped.** Lesson 2.3.7's first trap was a method changing `_health` and going round the setter. With field, methods have no backing field to reach, so they must go through the property, and its rule always runs.

            **The rules:**

            1. Inside get, set or init, `field` means the property's backing field.
            2. Give the accessor that needs a rule a body, and leave the other with no code, or give both bodies.
            3. A starting value after the braces is allowed. It's stored straight into the backing field, without running set, so it must keep the rule itself.
            4. Outside the property's accessors, use the property.

            **Common mistakes:**

            - Forgetting `field =`: `set => Math.Clamp(value, 0, 100);` compiles, but it works the value out and throws it away, so the property never changes.
            - Using field in a method: there it's an ordinary name, and with nothing called field, it's **CS0103**, The name 'field' does not exist in the current context. Use the property.
            - A starting value that breaks the rule, such as `= 500` on a health clamped to 100. It's stored as it is.
            """,
        UnderTheHood = """
            When a property uses field, or has an accessor with no code, the compiler makes one hidden backing field for it, just as it does for an auto-property, and turns every field in the accessors into a read or a write of that hidden field. The compiled program is the same as if you had written `_health` and a full property yourself. Nothing is slower, and nothing new happens while the program runs.

            Adding a keyword to a language can break programs that already used the word as a name, and plenty of old code has a variable or field called field. So field is only special inside a property's accessors, like value, get and set; everywhere else it's an ordinary name. Inside the accessors of a class that has a member of its own called field, the word now means the backing field, and C# 14 reaches the class's own member with `this.field` or `@field`.

            The field keyword was tried out as a preview in C# 13 and became part of the language in C# 14, in 2025. A lot of C# was written before then, so you'll keep meeting `_health` and a full property in other people's code. It does the same job.

            When should you still write the backing field yourself? When two properties share one stored value, or when the class's methods need the stored value for something the property can't give them. Those are rare; for a property with one rule, field is the modern way.
            """,
        Examples =
        [
            new WorkedExample(
                "A health with no _health",
                """
                var hero = new Hero();
                hero.Health -= 130;
                Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                hero.Health += 70;
                Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    // Rule: 0 <= Health <= MaxHealth
                    public int MaxHealth { get; } = 100;

                    public int Health
                    {
                        get;
                        set => field = Math.Clamp(value, 0, MaxHealth);
                    } = 100;
                }
                """,
                """
                This prints `Health: 0/100` and then `Health: 70/100`.

                It behaves exactly like the full property in lesson 2.3.7, with three fewer lines and no backing field to name. The get has no code; the set clamps and stores into field.

                **Try this:** change the starting value to `= 500` and print the health before anything else happens. It says 500 out of 100: starting values skip the setter.
                """),
            new WorkedExample(
                "Tidy text with field",
                """
                var companion = new Companion();
                companion.Name = "  Moss ";
                companion.Role = "  scout";
                Console.WriteLine($"[{companion.Name}] the [{companion.Role}]");
                companion.Name = "   ";
                Console.WriteLine($"[{companion.Name}] the [{companion.Role}]");

                class Companion
                {
                    // Rules: Name is never blank, and neither has spaces at its ends.
                    public string Role { get; set => field = value.Trim(); } = "wanderer";

                    public string Name
                    {
                        get;
                        set
                        {
                            string name = value.Trim();
                            if (name.Length > 0)
                            {
                                field = name;
                            }
                        }
                    } = "Wren";
                }
                """,
                """
                This prints `[Moss] the [scout]` twice.

                Role only needs tidying, so the whole property fits on one line. Name also ignores blanks, so its set has a block, with field written only when the trimmed name passes the check. The blank name on the second try is ignored, and Moss is kept.

                **Try this:** set the role to `"   "`. Role doesn't ignore blanks, so it's stored as an empty string. Give Role a block like Name's.
                """),
            new WorkedExample(
                "Methods go through the property",
                """
                var purse = new Purse();
                purse.Earn(40);
                Console.WriteLine(purse.Spend(25) ? "Bought a lantern." : "Not enough gold.");
                Console.WriteLine(purse.Spend(25) ? "Bought a lantern." : "Not enough gold.");
                Console.WriteLine($"Gold: {purse.Gold}");

                class Purse
                {
                    // Rule: Gold >= 0
                    public int Gold { get; private set => field = Math.Max(value, 0); } = 0;

                    public void Earn(int amount)
                    {
                        Gold += Math.Max(amount, 0);
                    }

                    public bool Spend(int price)
                    {
                        if (price > Gold)
                        {
                            return false;
                        }

                        Gold -= price;
                        return true;
                    }
                }
                """,
                """
                This prints `Bought a lantern.`, `Not enough gold.` and `Gold: 15`.

                Gold is read-only to other code, because its set is private, and the set keeps the rule. Earn and Spend can't reach a `_gold`, because there isn't one: they change Gold, so every change goes through the setter. Spend still checks first and returns false, because the shop needs to know the purchase failed.

                **Try this:** in Earn, write `field += amount;` instead. Read the error, CS0103: outside Gold's accessors, field is just a name.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var torch = new Torch();
                torch.Fuel -= 3;
                Console.WriteLine(torch.Fuel);

                class Torch
                {
                    public int Fuel
                    {
                        get;
                        set => Math.Clamp(value, 0, 10);
                    } = 10;
                }
                """,
                "What does this print?",
                ["10", "7", "0", "Error CS0103"],
                0,
                "The set works out Math.Clamp(7, 0, 10) and throws the answer away, because nothing stores it. It needs field = in front."),
            new PredictQuestion(
                """
                var mage = new Mage();
                Console.WriteLine(mage.Mana);
                mage.Mana += 0;
                Console.WriteLine(mage.Mana);

                class Mage
                {
                    public int Mana { get; set => field = Math.Clamp(value, 0, 50); } = 80;
                }
                """,
                "What does this print?",
                ["80, then 50", "50, then 50", "80, then 80", "Error: 80 breaks the rule"],
                0,
                "The starting value goes straight into the backing field, so Mana starts at 80. Adding 0 runs the set with 80, which clamps it to 50."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int Health { get; set => field = Math.Max(value, 0); } = 100;

                    public void Rest()
                    {
                        field = 100;
                    }
                }
                """,
                "What happens when this is compiled?",
                ["Error CS0103: field doesn't mean anything inside Rest", "Rest sets the health to 100", "Rest sets every field in Hero to 100", "It compiles, but Rest does nothing"],
                0,
                "field only means the backing field inside Health's own accessors. In a method, use the property: Health = 100;."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Lose the backing field",
                Prompt = """
                    Rewrite Oil with the field keyword: leave the get with no code, make the set store into field, and put the starting value, 50, after the property's closing brace. Delete `_oil`. It prints the same:

                    ```text
                    Oil: 20
                    Oil: 100
                    ```
                    """,
                StarterCode = """
                    var lantern = new Lantern();
                    lantern.Oil -= 30;
                    Console.WriteLine($"Oil: {lantern.Oil}");
                    lantern.Oil += 500;
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern
                    {
                        // Rule: 0 <= Oil <= 100
                        private int _oil = 50;

                        public int Oil
                        {
                            get => _oil;
                            set => _oil = Math.Clamp(value, 0, 100);
                        }
                    }
                    """,
                ExpectedOutput = "Oil: 20\nOil: 100",
                MustContain = ["get;", "field = Math.Clamp(value, 0, 100)"],
                MustNotContain = ["_oil"],
                Hint = "get; on its own, set => field = Math.Clamp(value, 0, 100);, and } = 50; at the end.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Oil -= 30;
                    Console.WriteLine($"Oil: {lantern.Oil}");
                    lantern.Oil += 500;
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern
                    {
                        // Rule: 0 <= Oil <= 100
                        public int Oil
                        {
                            get;
                            set => field = Math.Clamp(value, 0, 100);
                        } = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Stamina",
                Prompt = """
                    Write a class `Hero` with a property `Stamina`, starting at 20, that uses the field keyword: its get has no code, and its set stores the value kept between 0 and 20. At the top, take 8 off and print it, then add 30 and print it:

                    ```text
                    Stamina: 12
                    Stamina: 20
                    ```
                    """,
                ExpectedOutput = "Stamina: 12\nStamina: 20",
                MustContain = ["get;", "field ="],
                MustNotContain = ["_stamina", "Stamina: 12"],
                Hint = "public int Stamina { get; set => field = Math.Clamp(value, 0, 20); } = 20;",
                Solution = """
                    var hero = new Hero();
                    hero.Stamina -= 8;
                    Console.WriteLine($"Stamina: {hero.Stamina}");
                    hero.Stamina += 30;
                    Console.WriteLine($"Stamina: {hero.Stamina}");

                    class Hero
                    {
                        // Rule: 0 <= Stamina <= 20
                        public int Stamina
                        {
                            get;
                            set => field = Math.Clamp(value, 0, 20);
                        } = 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A tidy title",
                Prompt = """
                    Write a class `Hero` with an auto-property `Name`, starting as `Ayla`, and a property `Title`, starting as `the Wanderer`, whose set stores the value trimmed, using field, all on one line. At the top, print the name and title, set the title to `"   the Bold  "`, and print them again:

                    ```text
                    Ayla the Wanderer
                    Ayla the Bold
                    ```
                    """,
                ExpectedOutput = "Ayla the Wanderer\nAyla the Bold",
                MustContain = ["field = value.Trim()", "Name { get; set; }"],
                MustNotContain = ["Ayla the"],
                Hint = "public string Title { get; set => field = value.Trim(); } = \"the Wanderer\";",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Name} {hero.Title}");
                    hero.Title = "   the Bold  ";
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; set; } = "Ayla";
                        public string Title { get; set => field = value.Trim(); } = "the Wanderer";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Not in a method",
                Prompt = "This should print `Mana: 30/30`, but Sharpen reports **CS0103**: The name 'field' does not exist in the current context, inside Rest. Outside a property's accessors, field means nothing. Make Rest fill the mana through the property instead.",
                StarterCode = """
                    var mage = new Mage();
                    mage.Mana -= 25;
                    mage.Rest();
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");

                    class Mage
                    {
                        // Rule: 0 <= Mana <= MaxMana
                        public int MaxMana { get; } = 30;

                        public int Mana
                        {
                            get;
                            set => field = Math.Clamp(value, 0, MaxMana);
                        } = 30;

                        public void Rest()
                        {
                            field = MaxMana;
                        }
                    }
                    """,
                ExpectedOutput = "Mana: 30/30",
                MustContain = ["Mana = MaxMana;"],
                Hint = "Inside Rest, set the property by its name, just as the code at the top does.",
                Solution = """
                    var mage = new Mage();
                    mage.Mana -= 25;
                    mage.Rest();
                    Console.WriteLine($"Mana: {mage.Mana}/{mage.MaxMana}");

                    class Mage
                    {
                        // Rule: 0 <= Mana <= MaxMana
                        public int MaxMana { get; } = 30;

                        public int Mana
                        {
                            get;
                            set => field = Math.Clamp(value, 0, MaxMana);
                        } = 30;

                        public void Rest()
                        {
                            Mana = MaxMana;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a wolf",
                Prompt = """
                    Without looking back, write a class `Wolf` whose `Health` uses the field keyword to stay between 0 and 40, starting at 40, and a computed property `IsDefeated`. At the top, while the wolf isn't defeated, take 12 off its health and print it. Then print `The wolf is defeated.`:

                    ```text
                    The wolf has 28 health.
                    The wolf has 16 health.
                    The wolf has 4 health.
                    The wolf has 0 health.
                    The wolf is defeated.
                    ```
                    """,
                ExpectedOutput = "The wolf has 28 health.\nThe wolf has 16 health.\nThe wolf has 4 health.\nThe wolf has 0 health.\nThe wolf is defeated.",
                MustContain = ["field =", "IsDefeated =>"],
                MustNotContain = ["_health", "28 health"],
                Hint = "Health is { get; set => field = Math.Clamp(value, 0, 40); } = 40;, and IsDefeated => Health == 0;.",
                Solution = """
                    var wolf = new Wolf();
                    while (!wolf.IsDefeated)
                    {
                        wolf.Health -= 12;
                        Console.WriteLine($"The wolf has {wolf.Health} health.");
                    }

                    Console.WriteLine("The wolf is defeated.");

                    class Wolf
                    {
                        // Rule: 0 <= Health <= 40
                        public int Health { get; set => field = Math.Clamp(value, 0, 40); } = 40;

                        public bool IsDefeated => Health == 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Blank names, with field",
                Prompt = """
                    Write a class `Companion` with a property `Name`, starting as `Wren`, whose get has no code and whose set has a block: it trims the value, and stores it into field only if something is left. At the top, set the name to `" Moss"`, then `""`, then `"  Briar  "`, printing it after each:

                    ```text
                    Companion: Moss
                    Companion: Moss
                    Companion: Briar
                    ```
                    """,
                ExpectedOutput = "Companion: Moss\nCompanion: Moss\nCompanion: Briar",
                MustContain = ["field = ", "value.Trim()"],
                MustNotContain = ["_name", "Companion: Moss"],
                Hint = "Inside set's block: string name = value.Trim(); then if (name.Length > 0), field = name;.",
                Solution = """
                    var companion = new Companion();
                    companion.Name = " Moss";
                    Console.WriteLine($"Companion: {companion.Name}");
                    companion.Name = "";
                    Console.WriteLine($"Companion: {companion.Name}");
                    companion.Name = "  Briar  ";
                    Console.WriteLine($"Companion: {companion.Name}");

                    class Companion
                    {
                        // Rule: Name is never blank, and has no spaces at its ends.
                        public string Name
                        {
                            get;
                            set
                            {
                                string name = value.Trim();
                                if (name.Length > 0)
                                {
                                    field = name;
                                }
                            }
                        } = "Wren";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two backing fields to go",
                Prompt = """
                    Rewrite both of this hero's properties with the field keyword, deleting `_health` and `_mana`, and keeping both rules and both starting values. The methods already use the properties, so they don't change. It prints the same:

                    ```text
                    Health 55, mana 0
                    Health 100, mana 50
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(45);
                    hero.Cast(70);
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    hero.Rest();
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    class Hero
                    {
                        // Rules: 0 <= Health <= 100, and 0 <= Mana <= 50.
                        private int _health = 100;
                        private int _mana = 40;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, 100);
                        }

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Clamp(value, 0, 50);
                        }

                        public void TakeDamage(int amount)
                        {
                            Health -= Math.Max(amount, 0);
                        }

                        public void Cast(int cost)
                        {
                            Mana -= Math.Max(cost, 0);
                        }

                        public void Rest()
                        {
                            Health = 100;
                            Mana = 50;
                        }
                    }
                    """,
                ExpectedOutput = "Health 55, mana 0\nHealth 100, mana 50",
                MustContain = ["field = Math.Clamp(value, 0, 100)", "field = Math.Clamp(value, 0, 50)"],
                MustNotContain = ["_health", "_mana"],
                Hint = "Each property becomes { get; set => field = ...; } with its starting value after the closing brace.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(45);
                    hero.Cast(70);
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    hero.Rest();
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    class Hero
                    {
                        // Rules: 0 <= Health <= 100, and 0 <= Mana <= 50.
                        public int Health { get; set => field = Math.Clamp(value, 0, 100); } = 100;
                        public int Mana { get; set => field = Math.Clamp(value, 0, 50); } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health -= Math.Max(amount, 0);
                        }

                        public void Cast(int cost)
                        {
                            Mana -= Math.Max(cost, 0);
                        }

                        public void Rest()
                        {
                            Health = 100;
                            Mana = 50;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The guardian's rage",
                Prompt = """
                    A guardian builds rage by being hit, and spends it on big attacks. Write a class `Guardian` with a get-only `MaxRage` of 100 and a property `Rage`, starting at 0, that only Guardian changes, and that uses the field keyword to stay between 0 and MaxRage. Its methods:

                    - `TakeHit` takes the damage, adds half of it, rounded down, to the rage, and prints `You take 30 damage. Rage: 15/100`, with the numbers.
                    - `Unleash` needs at least 50 rage. With enough, it spends 50 and prints `You unleash a roaring cleave! Rage: 10/100`. Without, it prints `Not angry enough. Rage: 15/100`.

                    At the top, take a hit of 30, unleash, take hits of 40 and 50, unleash, then take a hit of 200:

                    ```text
                    You take 30 damage. Rage: 15/100
                    Not angry enough. Rage: 15/100
                    You take 40 damage. Rage: 35/100
                    You take 50 damage. Rage: 60/100
                    You unleash a roaring cleave! Rage: 10/100
                    You take 200 damage. Rage: 100/100
                    ```
                    """,
                ExpectedOutput = "You take 30 damage. Rage: 15/100\nNot angry enough. Rage: 15/100\nYou take 40 damage. Rage: 35/100\nYou take 50 damage. Rage: 60/100\nYou unleash a roaring cleave! Rage: 10/100\nYou take 200 damage. Rage: 100/100",
                MustContain = ["field = Math.Clamp(value, 0, MaxRage)", "private set", "MaxRage { get; }"],
                MustNotContain = ["Rage: 15", "Rage: 100/100"],
                Hint = "damage / 2 is half, rounded down, because both are ints. Unleash starts with a guard clause for Rage < 50. Every message ends with Rage: {Rage}/{MaxRage}.",
                Solution = """
                    var guardian = new Guardian();
                    guardian.TakeHit(30);
                    guardian.Unleash();
                    guardian.TakeHit(40);
                    guardian.TakeHit(50);
                    guardian.Unleash();
                    guardian.TakeHit(200);

                    class Guardian
                    {
                        // Rule: 0 <= Rage <= MaxRage
                        public int MaxRage { get; } = 100;
                        public int Rage { get; private set => field = Math.Clamp(value, 0, MaxRage); } = 0;

                        public void TakeHit(int damage)
                        {
                            Rage += damage / 2;
                            Console.WriteLine($"You take {damage} damage. Rage: {Rage}/{MaxRage}");
                        }

                        public void Unleash()
                        {
                            if (Rage < 50)
                            {
                                Console.WriteLine($"Not angry enough. Rage: {Rage}/{MaxRage}");
                                return;
                            }

                            Rage -= 50;
                            Console.WriteLine($"You unleash a roaring cleave! Rage: {Rage}/{MaxRage}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.8.d1",
                Prompt = """
                    The hero earns 25 gold, but her gold never changes. Find the bug in the property, so it prints:

                    ```text
                    Gold: 35
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.Gold += 25;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        // Rule: Gold >= 0
                        public int Gold
                        {
                            get;
                            set => Math.Max(value, 0);
                        } = 10;
                    }
                    """,
                ExpectedOutput = "Gold: 35",
                Hint = "The set works out the right number. Where does it put it?",
                Solution = """
                    var hero = new Hero();
                    hero.Gold += 25;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        // Rule: Gold >= 0
                        public int Gold
                        {
                            get;
                            set => field = Math.Max(value, 0);
                        } = 10;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside a property's accessors, what does field mean?",
                null,
                ["The backing field C# made for that property", "Any field in the class", "The new value being set", "The first field declared in the class"],
                0,
                "field is the property's own hidden backing field. value is still the new value, in set."),
            new QuizQuestion(
                "What does Mana's get return?",
                "public int Mana { get; set => field = Math.Max(value, 0); } = 20;",
                ["The backing field, which set stores into", "Always 20", "Nothing: get has no code", "value"],
                0,
                "A get with no code returns the backing field, the same one field means in the set. It starts at 20."),
            new QuizQuestion(
                "What's wrong with this property's set?",
                """
                public int Fuel
                {
                    get;
                    set => Math.Clamp(value, 0, 10);
                } = 10;
                """,
                ["It works the value out but never stores it: it needs field = in front", "Math.Clamp can't be used in a setter", "value doesn't exist in set", "Nothing"],
                0,
                "Without field =, the clamped value is thrown away, so the property keeps whatever it had."),
            new QuizQuestion(
                "Does a property's starting value go through its setter, when the setter uses field?",
                null,
                ["No: it's stored straight into the backing field", "Yes, always", "Only when the setter clamps", "Only for strings"],
                0,
                "Starting values never run set, so a starting value must keep the property's rule itself."),
            new QuizQuestion(
                "When might you still write a backing field yourself?",
                null,
                ["When two properties share one stored value, or in code written before C# 14", "Whenever the property is an int", "Whenever the property has a private set", "Never: field can do everything"],
                0,
                "For a property with one rule of its own, field is the modern way. A shared value needs a field both properties can use."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.8.c1", "What does the field keyword mean?", "Inside a property's get, set or init, field is the backing field C# made for that property."),
            new RecapCard("2.3.8.c2", "Write a Health that stays between 0 and 100, starting at 100, using field.", "public int Health { get; set => field = Math.Clamp(value, 0, 100); } = 100;"),
            new RecapCard("2.3.8.c3", "Can a method in the class use field?", "No. Outside the property's accessors, field is an ordinary name (CS0103). Use the property, so its rule runs."),
        ],
    };

    private static LessonContent ProjectTheStatBlock() => new()
    {
        LessonId = "2.3.9",
        Concept = """
            **What you'll build:** a stat block for Emberfall, the panel on a character sheet that says who a hero is and what she can do. A StatBlock class holds her identity, set once; her five stats, Might, Finesse, Lore, Will and Vigour, each kept between 1 and 20; her level and experience, which only grow through the class's own methods; and her health, always between 0 and a maximum worked out from her level and Vigour. The program shows Ayla's block, plays out a rough stretch of her adventure, lets the player spend her training points, and shows the block again.

            It uses the whole unit, and no new C#: init properties, auto-properties, read-only properties, computed properties, setters that check values, and the field keyword. The numbers follow lesson 2.1.9: maximum health is 50 + level × 14 + Vigour × 10, and each level takes level × 100 experience. Every level-up gives 2 training points, and training a stat raises it by 1.

            **A sample run.** The program asks with Write, so the player types on the same line. The sample shows only what the program prints, the way the checks see it. If the player types `Vigour`, `Charm`, `Finesse`, `Finesse` and `Finesse`, it prints:

            ```text
            == Ayla the Swift ==
            Emberkin Ranger, level 1
            Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12
            Health 184/184 | XP 0/100 | Points 0
            Condition: unhurt

            Ayla takes 70 damage.
            Ayla takes 70 damage.
            Ayla heals 60.
            Ayla earns 320 XP.
            Level up! Ayla is now level 2.
            Level up! Ayla is now level 3.
            Points left: 4. Train which stat? Ayla trains Vigour.
            Points left: 3. Train which stat? There's no stat called Charm.
            Points left: 3. Train which stat? Ayla trains Finesse.
            Points left: 2. Train which stat? Ayla trains Finesse.
            Points left: 1. Train which stat? Ayla trains Finesse.

            == Ayla the Swift ==
            Emberkin Ranger, level 3
            Might 8 | Finesse 17 | Lore 10 | Will 9 | Vigour 13
            Health 104/222 | XP 20/300 | Points 0
            Condition: badly hurt
            ```

            **The plan:**

            1. Who she is: a name, race and role set once, and a title anyone can change.
            2. A tidy title: trimmed, and never blank.
            3. The five stats, each kept between 1 and 20.
            4. Level and experience, which only the stat block changes.
            5. Health, kept between 0 and a maximum worked out from her level and Vigour.
            6. Her condition, in words.
            7. Training points, earned by levelling up and spent on stats.
            8. The player's turn: a rough day, then the player chooses what to train.

            Steps 2 to 7 build the class and test it with calls written at the top of the program, chosen to try each rule on purpose. Step 8 swaps those tests for the real run. Each step starts from your code for the step before.

            **One thing to know first.** Every stat block this class makes is Ayla, an Emberkin Ranger, because init properties get their values from their starting values until unit 2.4. That unit's project, the character creator, lets the player make anyone.
            """,
        UnderTheHood = """
            A class like the stat block is mostly properties, and the work is choosing the right accessors for each one. Programmers ask four questions:

            1. Does it ever change once the object exists? A name, race and role don't: init.
            2. Can it be worked out from other values? Maximum health, the experience for the next level and the condition can: computed, stored nowhere, never out of date.
            3. Who changes it? The title and the stats can be set by the code that uses the class: set. Level, experience, health and training points only change through the class's own methods: a private set.
            4. Is there a rule? The title, the stats and the health have rules, so their setters check values, using field. The rules go in a comment at the top of the class.

            **Write each rule once.** Five stats share one rule, so it lives in one private helper, ClampStat, and each stat's setter calls it. Changing the limit to 25 one day means changing one line.

            **Mind the linked rules.** Health's limit depends on Vigour. Lowering Vigour lowers the maximum, so Vigour's setter brings the health down with it, as lesson 2.3.7 warned.

            **Test the rules on purpose.** The tests at the top use values chosen to break things: a Vigour of 25, a Lore of 0, a blank title, damage of -20, a heal of 500, and training with no points left. If the output still keeps every rule, the class is doing its job. Work the numbers out by hand before you run each step: at level 1 with Vigour 12, the maximum is 50 + 14 + 120 = 184. If the program disagrees with your sums, one of you is wrong, and finding out which is how bugs get caught.
            """,
        Examples =
        [
            new WorkedExample(
                "A weapon card",
                """
                var blade = new Weapon();
                blade.Show();
                blade.Hone();
                blade.Hone();
                blade.Show();
                blade.Strike();
                blade.Strike();
                blade.Strike();
                blade.Show();

                class Weapon
                {
                    // Rule: 0 <= Sharpness <= MaxSharpness
                    public string Name { get; init; } = "Ember Fang";
                    public int BaseDamage { get; init; } = 12;
                    public int MaxSharpness { get; } = 5;
                    public int Sharpness { get; private set => field = Math.Clamp(value, 0, MaxSharpness); } = 1;

                    public int Damage => BaseDamage + Sharpness;

                    public void Hone()
                    {
                        Sharpness += 3;
                    }

                    public void Strike()
                    {
                        Console.WriteLine($"The {Name} strikes for {Damage} damage.");
                        Sharpness--;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{Name}: damage {Damage}, sharpness {Sharpness}/{MaxSharpness}");
                    }
                }
                """,
                """
                This prints `Ember Fang: damage 13, sharpness 1/5`, then `... damage 17, sharpness 5/5` after honing twice, then three strikes for 17, 16 and 15 damage, and finally `... damage 14, sharpness 2/5`.

                It has the same shape as the stat block, in miniature. The name and base damage are set once. The maximum is fixed by the class. Sharpness only changes through Hone and Strike, and its setter keeps it in range: two hones would make 7, but it stops at 5. Damage is computed, so it follows the sharpness without anyone updating it.

                **Try this:** strike six more times. Does the damage ever drop below the base damage?
                """),
            new WorkedExample(
                "Testing a setter's rules",
                """
                var banner = new Banner();
                banner.Text = "  Welcome  ";
                Console.WriteLine($"[{banner.Text}]");
                banner.Text = "    ";
                Console.WriteLine($"[{banner.Text}]");
                banner.Text = "Ember Festival";
                Console.WriteLine($"[{banner.Text}]");

                class Banner
                {
                    // Rules: Text is never blank, has no spaces at its ends, and is at most 10 characters.
                    public string Text
                    {
                        get;
                        set
                        {
                            string text = value.Trim();
                            if (text.Length == 0)
                            {
                                return;
                            }

                            field = text.Length > 10 ? text.Substring(0, 10).Trim() : text;
                        }
                    } = "Emberfall";
                }
                """,
                """
                This prints `[Welcome]`, `[Welcome]` and `[Ember Fest]`.

                The calls at the top aren't a game: they're a test, each chosen to try one rule. Spaces at the ends, a blank, and text too long to fit. Because the calls are fixed, the output is the same every time, and the square brackets show at a glance whether each rule held.

                **Try this:** add a test for text that's exactly 10 characters long, such as `"Wolf Hunts"`. Testing right at a limit is where mistakes like to hide.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.LevelUp();
                Console.WriteLine(hero.MaxHealth);

                class Hero
                {
                    public int Level { get; private set; } = 1;
                    public int Vigour { get; set; } = 12;

                    public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                    public void LevelUp()
                    {
                        Level++;
                    }
                }
                """,
                "What does this print?",
                ["198", "184", "212", "Error CS0200"],
                0,
                "MaxHealth is worked out when it's read, at level 2: 50 + 28 + 120 = 198. 184 was the level 1 answer."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Might = 19;
                hero.Might++;
                hero.Might++;
                Console.WriteLine(hero.Might);

                class Hero
                {
                    public int Might { get; set => field = Math.Clamp(value, 1, 20); } = 10;
                }
                """,
                "What does this print?",
                ["20", "21", "19", "10"],
                0,
                "Each ++ runs get and then set. 19 becomes 20; then 21 is clamped back to 20."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Title = "   ";
                Console.WriteLine($"{hero.Name} {hero.Title}");

                class Hero
                {
                    public string Name { get; init; } = "Ayla";

                    public string Title
                    {
                        get;
                        set
                        {
                            string title = value.Trim();
                            if (title.Length > 0)
                            {
                                field = title;
                            }
                        }
                    } = "the Wanderer";
                }
                """,
                "What does this print?",
                ["Ayla the Wanderer", "Ayla", "Ayla followed by four spaces", "Error CS8852"],
                0,
                "The blank title trims to nothing, so the setter ignores it and the starting title stays. Setting Title is allowed: only Name is init."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: who she is",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The stat block`. Write a class `StatBlock` with three init properties, `Name`, starting as `Ayla`, `Race`, starting as `Emberkin`, and `Role`, starting as `Ranger`, and an auto-property `Title`, starting as `the Wanderer`, that anyone can change. Its method `Show` prints the name and title between `==` marks, then the race and role. Make a stat block and show it:

                    ```text
                    == Ayla the Wanderer ==
                    Emberkin Ranger
                    ```
                    """,
                ExpectedOutput = "== Ayla the Wanderer ==\nEmberkin Ranger",
                MustContain = ["// The stat block", "Name { get; init; }", "Race { get; init; }", "Role { get; init; }", "Title { get; set; }", "public void Show()"],
                MustNotContain = ["Ayla the Wanderer", "Emberkin Ranger"],
                Hint = "Three lines with { get; init; } and one with { get; set; }. Show is two WriteLines, each built from the properties: $\"== {Name} {Title} ==\" and $\"{Race} {Role}\".",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Show();

                    class StatBlock
                    {
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";
                        public string Title { get; set; } = "the Wanderer";

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: a tidy title",
                Prompt = """
                    A title typed by the player may come with spaces around it, or be blank. Rewrite `Title` with the field keyword: its get has no code, and its set trims the value and stores it into field only if something is left. Write the rule in a comment at the top of the class. Then change the code at the top to this test:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Show();
                    hero.Title = "   ";
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    == Ayla the Swift ==
                    Emberkin Ranger
                    == Ayla the Swift ==
                    Emberkin Ranger
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Show();

                    class StatBlock
                    {
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";
                        public string Title { get; set; } = "the Wanderer";

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla the Swift ==\nEmberkin Ranger\n== Ayla the Swift ==\nEmberkin Ranger",
                MustContain = ["field =", "value.Trim()"],
                MustNotContain = ["Ayla the Swift"],
                Hint = "It's the setter from lesson 2.3.8: string title = value.Trim();, then if (title.Length > 0), field = title;. The starting value goes after the closing brace.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Show();
                    hero.Title = "   ";
                    hero.Show();

                    class StatBlock
                    {
                        // Rule: the title is never blank, and has no spaces at its ends.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the five stats",
                Prompt = """
                    Add five stats, `Might`, `Finesse`, `Lore`, `Will` and `Vigour`, each starting at 10, that anyone can set, but each kept between 1 and 20. Write the rule once, in a private static method `ClampStat` that takes a stat and returns it clamped, and have each stat's set store `ClampStat(value)` into field. Update the rule comment. Show prints a third line with all five. Then test it with a Vigour too high and a Lore too low:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 25;
                    hero.Lore = 0;
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    == Ayla the Swift ==
                    Emberkin Ranger
                    Might 8 | Finesse 14 | Lore 1 | Will 9 | Vigour 20
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Show();
                    hero.Title = "   ";
                    hero.Show();

                    class StatBlock
                    {
                        // Rule: the title is never blank, and has no spaces at its ends.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla the Swift ==\nEmberkin Ranger\nMight 8 | Finesse 14 | Lore 1 | Will 9 | Vigour 20",
                MustContain = ["private static int ClampStat(int", "field = ClampStat(value)"],
                MustNotContain = ["Vigour 20", "Lore 1 |"],
                Hint = "Each stat is one line: public int Might { get; set => field = ClampStat(value); } = 10;. ClampStat is => Math.Clamp(stat, 1, 20);.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 25;
                    hero.Lore = 0;
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, and every stat is 1 to 20.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;
                        public int Vigour { get; set => field = ClampStat(value); } = 10;

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: level and experience",
                Prompt = """
                    Add `Level`, starting at 1, and `Xp`, starting at 0, that other code can read but only StatBlock can change, and a computed property `XpToNext`: Level × 100. Add a method `GainXp` that ignores amounts of 0 or less. Otherwise it adds the experience and prints `Ayla earns 320 XP.`, then, while Xp is at least XpToNext, takes XpToNext off, adds a level and prints `Level up! Ayla is now level 2.`, with the numbers. Use Name in both messages.

                    Show's second line now ends with `, level ` and the level, and a last line shows the experience. Test it:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.GainXp(-50);
                    hero.GainXp(320);
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    Ayla earns 320 XP.
                    Level up! Ayla is now level 2.
                    Level up! Ayla is now level 3.
                    == Ayla the Swift ==
                    Emberkin Ranger, level 3
                    Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12
                    XP 20/300
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 25;
                    hero.Lore = 0;
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, and every stat is 1 to 20.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;
                        public int Vigour { get; set => field = ClampStat(value); } = 10;

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
                ExpectedOutput = "Ayla earns 320 XP.\nLevel up! Ayla is now level 2.\nLevel up! Ayla is now level 3.\n== Ayla the Swift ==\nEmberkin Ranger, level 3\nMight 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12\nXP 20/300",
                MustContain = ["Level { get; private set; }", "Xp { get; private set; }", "XpToNext =>", "public void GainXp(int"],
                MustNotContain = ["XP 20/300", "level 3"],
                Hint = "Inside the while loop, take XpToNext off before adding the level: once Level changes, so does XpToNext.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.GainXp(-50);
                    hero.GainXp(320);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, and every stat is 1 to 20.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;
                        public int Vigour { get; set => field = ClampStat(value); } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"XP {Xp}/{XpToNext}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: health",
                Prompt = """
                    Add a computed `MaxHealth`, 50 + Level × 14 + Vigour × 10, and a `Health`, starting at 0, that only StatBlock changes, and whose private set uses the field keyword to keep it between 0 and MaxHealth. Add three methods, using Name in their messages:

                    - `Rest` fills the health to the maximum.
                    - `TakeDamage` ignores amounts of 0 or less; otherwise it takes the damage and prints `Ayla takes 70 damage.`
                    - `Heal` ignores amounts of 0 or less; otherwise it heals and prints how much it really healed, as in `Ayla heals 70.`

                    Lowering Vigour lowers the maximum, so Vigour's set must also bring the health down: give it a block that stores the stat, then sets `Health = Math.Min(Health, MaxHealth);`. Update the rule comment. Show's last line becomes the health and the experience. Test it:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    hero.TakeDamage(70);
                    hero.TakeDamage(-20);
                    hero.Heal(500);
                    hero.Vigour = 2;
                    hero.Show();
                    hero.TakeDamage(200);
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    Ayla takes 70 damage.
                    Ayla heals 70.
                    == Ayla the Swift ==
                    Emberkin Ranger, level 1
                    Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 2
                    Health 84/84 | XP 0/100
                    Ayla takes 200 damage.
                    == Ayla the Swift ==
                    Emberkin Ranger, level 1
                    Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 2
                    Health 0/84 | XP 0/100
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.GainXp(-50);
                    hero.GainXp(320);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, and every stat is 1 to 20.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;
                        public int Vigour { get; set => field = ClampStat(value); } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"XP {Xp}/{XpToNext}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
                ExpectedOutput = "Ayla takes 70 damage.\nAyla heals 70.\n== Ayla the Swift ==\nEmberkin Ranger, level 1\nMight 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 2\nHealth 84/84 | XP 0/100\nAyla takes 200 damage.\n== Ayla the Swift ==\nEmberkin Ranger, level 1\nMight 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 2\nHealth 0/84 | XP 0/100",
                MustContain = ["MaxHealth =>", "field = Math.Clamp(value, 0, MaxHealth)", "Health = Math.Min(Health, MaxHealth)", "public void Rest()"],
                MustNotContain = ["184", "84/84"],
                Hint = "Health is { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;. In Heal, keep the health in a local variable before healing, so you can print the difference.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    hero.TakeDamage(70);
                    hero.TakeDamage(-20);
                    hero.Heal(500);
                    hero.Vigour = 2;
                    hero.Show();
                    hero.TakeDamage(200);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: her condition",
                Prompt = """
                    Add a computed property `Condition`, with a get block: `unhurt` at full health, `wounded` at half health or more, `badly hurt` below that, and `down` at 0. Show prints `Condition: ` and it on a last line. Test each answer:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(80);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(20);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(100);
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    unhurt
                    Ayla takes 80 damage.
                    wounded
                    Ayla takes 20 damage.
                    badly hurt
                    Ayla takes 100 damage.
                    == Ayla the Swift ==
                    Emberkin Ranger, level 1
                    Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12
                    Health 0/184 | XP 0/100
                    Condition: down
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    hero.TakeDamage(70);
                    hero.TakeDamage(-20);
                    hero.Heal(500);
                    hero.Vigour = 2;
                    hero.Show();
                    hero.TakeDamage(200);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
                ExpectedOutput = "unhurt\nAyla takes 80 damage.\nwounded\nAyla takes 20 damage.\nbadly hurt\nAyla takes 100 damage.\n== Ayla the Swift ==\nEmberkin Ranger, level 1\nMight 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12\nHealth 0/184 | XP 0/100\nCondition: down",
                MustContain = ["public string Condition"],
                MustNotContain = ["Condition: down"],
                Hint = "Check in order: Health == MaxHealth first, then Health * 2 >= MaxHealth. The last return picks between badly hurt and down.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(80);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(20);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(100);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext}");
                            Console.WriteLine($"Condition: {Condition}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: training",
                Prompt = """
                    Add `TrainingPoints`, starting at 0, that only StatBlock changes. Each level-up in GainXp gives 2 points. Add a method `Train` that takes a stat's name:

                    - with no points, it prints `Ayla can't train Might: no points left.`, with the name as typed;
                    - for a stat it doesn't know, it prints `There's no stat called Charm.`;
                    - otherwise it raises that stat by 1, spends a point and prints `Ayla trains Vigour.`

                    Stat names match in any case, so `finesse` trains Finesse. Show's health line ends with ` | Points ` and the points. Test it:

                    ```
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Train("Might");
                    hero.GainXp(100);
                    hero.Train("Vigour");
                    hero.Train("Charm");
                    hero.Train("finesse");
                    hero.Train("Lore");
                    hero.Rest();
                    hero.Show();
                    ```

                    It should print:

                    ```text
                    Ayla can't train Might: no points left.
                    Ayla earns 100 XP.
                    Level up! Ayla is now level 2.
                    Ayla trains Vigour.
                    There's no stat called Charm.
                    Ayla trains finesse.
                    Ayla can't train Lore: no points left.
                    == Ayla the Swift ==
                    Emberkin Ranger, level 2
                    Might 8 | Finesse 15 | Lore 10 | Will 9 | Vigour 13
                    Health 208/208 | XP 0/200 | Points 0
                    Condition: unhurt
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(80);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(20);
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(100);
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext}");
                            Console.WriteLine($"Condition: {Condition}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
                ExpectedOutput = "Ayla can't train Might: no points left.\nAyla earns 100 XP.\nLevel up! Ayla is now level 2.\nAyla trains Vigour.\nThere's no stat called Charm.\nAyla trains finesse.\nAyla can't train Lore: no points left.\n== Ayla the Swift ==\nEmberkin Ranger, level 2\nMight 8 | Finesse 15 | Lore 10 | Will 9 | Vigour 13\nHealth 208/208 | XP 0/200 | Points 0\nCondition: unhurt",
                MustContain = ["TrainingPoints { get; private set; }", "public void Train(string"],
                MustNotContain = ["Points 0", "Finesse 15"],
                Hint = "A guard clause for no points first, then a switch on stat.ToLower() with a case for each stat and a default that prints and returns. Spend the point after the switch.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Train("Might");
                    hero.GainXp(100);
                    hero.Train("Vigour");
                    hero.Train("Charm");
                    hero.Train("finesse");
                    hero.Train("Lore");
                    hero.Rest();
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int TrainingPoints { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                TrainingPoints += 2;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Train(string stat)
                        {
                            if (TrainingPoints == 0)
                            {
                                Console.WriteLine($"{Name} can't train {stat}: no points left.");
                                return;
                            }

                            switch (stat.ToLower())
                            {
                                case "might":
                                    Might++;
                                    break;
                                case "finesse":
                                    Finesse++;
                                    break;
                                case "lore":
                                    Lore++;
                                    break;
                                case "will":
                                    Will++;
                                    break;
                                case "vigour":
                                    Vigour++;
                                    break;
                                default:
                                    Console.WriteLine($"There's no stat called {stat}.");
                                    return;
                            }

                            TrainingPoints--;
                            Console.WriteLine($"{Name} trains {stat}.");
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext} | Points {TrainingPoints}");
                            Console.WriteLine($"Condition: {Condition}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's turn",
                Prompt = """
                    Now the real run. Replace the tests at the top: after the setup, rest and show the block. Then, after a blank line, Ayla takes 70 damage twice, heals 60 and earns 320 XP. While she has training points, ask `Points left: 4. Train which stat? `, with Write and the number, and train whatever the player types, trimmed. A blank answer, or the input running out, stops the training. Finally, print a blank line and show the block again.

                    If the player types `Vigour`, `Charm`, `Finesse`, `Finesse` and `Finesse`, it prints:

                    ```text
                    == Ayla the Swift ==
                    Emberkin Ranger, level 1
                    Might 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12
                    Health 184/184 | XP 0/100 | Points 0
                    Condition: unhurt

                    Ayla takes 70 damage.
                    Ayla takes 70 damage.
                    Ayla heals 60.
                    Ayla earns 320 XP.
                    Level up! Ayla is now level 2.
                    Level up! Ayla is now level 3.
                    Points left: 4. Train which stat? Ayla trains Vigour.
                    Points left: 3. Train which stat? There's no stat called Charm.
                    Points left: 3. Train which stat? Ayla trains Finesse.
                    Points left: 2. Train which stat? Ayla trains Finesse.
                    Points left: 1. Train which stat? Ayla trains Finesse.

                    == Ayla the Swift ==
                    Emberkin Ranger, level 3
                    Might 8 | Finesse 17 | Lore 10 | Will 9 | Vigour 13
                    Health 104/222 | XP 20/300 | Points 0
                    Condition: badly hurt
                    ```
                    """,
                StarterCode = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Train("Might");
                    hero.GainXp(100);
                    hero.Train("Vigour");
                    hero.Train("Charm");
                    hero.Train("finesse");
                    hero.Train("Lore");
                    hero.Rest();
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int TrainingPoints { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                TrainingPoints += 2;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Train(string stat)
                        {
                            if (TrainingPoints == 0)
                            {
                                Console.WriteLine($"{Name} can't train {stat}: no points left.");
                                return;
                            }

                            switch (stat.ToLower())
                            {
                                case "might":
                                    Might++;
                                    break;
                                case "finesse":
                                    Finesse++;
                                    break;
                                case "lore":
                                    Lore++;
                                    break;
                                case "will":
                                    Will++;
                                    break;
                                case "vigour":
                                    Vigour++;
                                    break;
                                default:
                                    Console.WriteLine($"There's no stat called {stat}.");
                                    return;
                            }

                            TrainingPoints--;
                            Console.WriteLine($"{Name} trains {stat}.");
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext} | Points {TrainingPoints}");
                            Console.WriteLine($"Condition: {Condition}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
                Input = ["Vigour", "Charm", "Finesse", "Finesse", "Finesse"],
                ExpectedOutput = "== Ayla the Swift ==\nEmberkin Ranger, level 1\nMight 8 | Finesse 14 | Lore 10 | Will 9 | Vigour 12\nHealth 184/184 | XP 0/100 | Points 0\nCondition: unhurt\n\nAyla takes 70 damage.\nAyla takes 70 damage.\nAyla heals 60.\nAyla earns 320 XP.\nLevel up! Ayla is now level 2.\nLevel up! Ayla is now level 3.\nPoints left: 4. Train which stat? Ayla trains Vigour.\nPoints left: 3. Train which stat? There's no stat called Charm.\nPoints left: 3. Train which stat? Ayla trains Finesse.\nPoints left: 2. Train which stat? Ayla trains Finesse.\nPoints left: 1. Train which stat? Ayla trains Finesse.\n\n== Ayla the Swift ==\nEmberkin Ranger, level 3\nMight 8 | Finesse 17 | Lore 10 | Will 9 | Vigour 13\nHealth 104/222 | XP 20/300 | Points 0\nCondition: badly hurt",
                MustContain = ["Console.ReadLine()", "TrainingPoints > 0"],
                MustNotContain = ["Finesse 17", "222"],
                Hint = "Read with (Console.ReadLine() ?? \"\").Trim(), so the input running out gives a blank answer, and break out of the loop on a blank. The class doesn't change in this step.",
                Solution = """
                    // The stat block
                    var hero = new StatBlock();
                    hero.Title = "  the Swift  ";
                    hero.Might = 8;
                    hero.Finesse = 14;
                    hero.Will = 9;
                    hero.Vigour = 12;
                    hero.Rest();
                    hero.Show();

                    Console.WriteLine();
                    hero.TakeDamage(70);
                    hero.TakeDamage(70);
                    hero.Heal(60);
                    hero.GainXp(320);

                    while (hero.TrainingPoints > 0)
                    {
                        Console.Write($"Points left: {hero.TrainingPoints}. Train which stat? ");
                        string stat = (Console.ReadLine() ?? "").Trim();
                        if (stat == "")
                        {
                            break;
                        }

                        hero.Train(stat);
                    }

                    Console.WriteLine();
                    hero.Show();

                    class StatBlock
                    {
                        // Rules: the title is never blank, every stat is 1 to 20, and 0 <= Health <= MaxHealth.
                        public string Name { get; init; } = "Ayla";
                        public string Race { get; init; } = "Emberkin";
                        public string Role { get; init; } = "Ranger";

                        public string Title
                        {
                            get;
                            set
                            {
                                string title = value.Trim();
                                if (title.Length > 0)
                                {
                                    field = title;
                                }
                            }
                        } = "the Wanderer";

                        public int Might { get; set => field = ClampStat(value); } = 10;
                        public int Finesse { get; set => field = ClampStat(value); } = 10;
                        public int Lore { get; set => field = ClampStat(value); } = 10;
                        public int Will { get; set => field = ClampStat(value); } = 10;

                        public int Vigour
                        {
                            get;
                            set
                            {
                                field = ClampStat(value);
                                Health = Math.Min(Health, MaxHealth);
                            }
                        } = 10;

                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int TrainingPoints { get; private set; } = 0;

                        public int XpToNext => Level * 100;
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void GainXp(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            while (Xp >= XpToNext)
                            {
                                Xp -= XpToNext;
                                Level++;
                                TrainingPoints += 2;
                                Console.WriteLine($"Level up! {Name} is now level {Level}.");
                            }
                        }

                        public void Train(string stat)
                        {
                            if (TrainingPoints == 0)
                            {
                                Console.WriteLine($"{Name} can't train {stat}: no points left.");
                                return;
                            }

                            switch (stat.ToLower())
                            {
                                case "might":
                                    Might++;
                                    break;
                                case "finesse":
                                    Finesse++;
                                    break;
                                case "lore":
                                    Lore++;
                                    break;
                                case "will":
                                    Will++;
                                    break;
                                case "vigour":
                                    Vigour++;
                                    break;
                                default:
                                    Console.WriteLine($"There's no stat called {stat}.");
                                    return;
                            }

                            TrainingPoints--;
                            Console.WriteLine($"{Name} trains {stat}.");
                        }

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            if (amount <= 0)
                            {
                                return;
                            }

                            int before = Health;
                            Health += amount;
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"== {Name} {Title} ==");
                            Console.WriteLine($"{Race} {Role}, level {Level}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Health {Health}/{MaxHealth} | XP {Xp}/{XpToNext} | Points {TrainingPoints}");
                            Console.WriteLine($"Condition: {Condition}");
                        }

                        private static int ClampStat(int stat) => Math.Clamp(stat, 1, 20);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.9.d1",
                Prompt = "The hero should start the day at full health, but Sharpen reports **CS0236**: A field initializer cannot reference the non-static field, method, or property 'Hero.MaxHealth'. A starting value can't use another property. Start Health at 0 instead: Rest already fills it. It should print `Health 104/104`.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Rest();
                    Console.WriteLine($"Health {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public int Level { get; private set; } = 1;
                        public int Vigour { get; set; } = 4;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = MaxHealth;

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }
                    }
                    """,
                ExpectedOutput = "Health 104/104",
                Hint = "Only the starting value after Health's braces needs to change.",
                Solution = """
                    var hero = new Hero();
                    hero.Rest();
                    Console.WriteLine($"Health {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public int Level { get; private set; } = 1;
                        public int Vigour { get; set; } = 4;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 0;

                        public void Rest()
                        {
                            Health = MaxHealth;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.9.d2",
                Prompt = """
                    A hero at full health is called wounded. The checks in Condition are right, but one is in the wrong place. Fix it so it prints:

                    ```text
                    unhurt
                    wounded
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(30);
                    Console.WriteLine(hero.Condition);

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public int MaxHealth { get; } = 100;
                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 100;

                        public string Condition
                        {
                            get
                            {
                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void TakeDamage(int amount)
                        {
                            Health -= Math.Max(amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "unhurt\nwounded",
                Hint = "Full health is also at least half health, so whichever check comes first wins. Which one should get the first look?",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine(hero.Condition);
                    hero.TakeDamage(30);
                    Console.WriteLine(hero.Condition);

                    class Hero
                    {
                        // Rule: 0 <= Health <= MaxHealth
                        public int MaxHealth { get; } = 100;
                        public int Health { get; private set => field = Math.Clamp(value, 0, MaxHealth); } = 100;

                        public string Condition
                        {
                            get
                            {
                                if (Health == MaxHealth)
                                {
                                    return "unhurt";
                                }

                                if (Health * 2 >= MaxHealth)
                                {
                                    return "wounded";
                                }

                                return Health > 0 ? "badly hurt" : "down";
                            }
                        }

                        public void TakeDamage(int amount)
                        {
                            Health -= Math.Max(amount, 0);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A hero's race never changes once she's made. Which accessor fits?",
                null,
                ["init", "set", "private set", "None: make it a method"],
                0,
                "Race is a fact fixed at the start, so it's set once, as the object is made, and never again."),
            new QuizQuestion(
                "Why is MaxHealth a computed property, and not stored?",
                null,
                ["It's always right, even straight after a level-up or training", "Computed properties are quicker to set", "So other code can change it", "Because it's an int"],
                0,
                "MaxHealth is worked out from Level and Vigour each time it's read, so nothing has to remember to update it."),
            new QuizQuestion(
                "Why does Health have a private set?",
                null,
                ["Only the stat block's own methods should change it: Rest, TakeDamage and Heal", "So nobody can read it", "Because it uses field", "So it can't go below 0"],
                0,
                "The private set decides who may change Health. Keeping it between 0 and MaxHealth is the job of the set's code."),
            new QuizQuestion(
                "Why do the tests use values like a Vigour of 25 and damage of -20?",
                null,
                ["They break the rules on purpose, so the output shows whether the setters keep them", "They're Ayla's real stats", "The compiler needs them", "To make the output longer"],
                0,
                "Tests at the limits, and past them, are where a missing check shows up."),
            new QuizQuestion(
                "Why does Vigour's set also change Health?",
                null,
                ["Lowering Vigour lowers MaxHealth, so the health has to come down with it to keep the rule", "Every set has to change two properties", "So training Vigour heals the hero", "Because Health's set is private"],
                0,
                "Health's rule depends on MaxHealth, which depends on Vigour, so changing Vigour must keep Health's rule too."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.9.c1", "What four questions choose a property's accessors?", "Does it ever change? Can it be worked out from other values? Who changes it? Is there a rule to keep?"),
            new RecapCard("2.3.9.c2", "Where does a rule shared by several properties go?", "In one private helper, such as ClampStat, that each property's setter calls, so the rule is written once."),
            new RecapCard("2.3.9.c3", "How do you test a class's rules before the player arrives?", "Call it from the top of the program with values chosen to break the rules, and check the output against sums worked out by hand."),
        ],
    };
}
