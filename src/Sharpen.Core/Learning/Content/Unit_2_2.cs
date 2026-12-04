namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.2, Properties: how a class shares its data safely, from get and set to the field keyword.</summary>
internal static class Unit_2_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyProperties(),
        GetAndSet(),
        AutoProperties(),
        ReadOnlyAndInitOnly(),
        TheFieldKeyword(),
        ComputedProperties(),
        RequiredMembers(),
        ValidationInSetters(),
        PartialProperties(),
    ];

    private static LessonContent WhyProperties() => new()
    {
        LessonId = "2.2.1",
        Concept = """
            A **property** is a member of a class that looks like a field from the outside, but runs code when you read it or change it. Properties are how C# classes share their data safely, and almost every value you read from an object, yours or .NET's, comes through one.

            **The problem with public fields.** Unit 2.1 gave classes public fields like this:

            ```
            class Hero
            {
                public int Health = 100;
            }
            ```

            Any code anywhere can now write `hero.Health = -50;`, and the class can't stop it. A hero with negative health, a quest with a blank name, a sword with a price below zero: a public field accepts them all, and the bug shows up far away from the line that caused it.

            **An analogy.** Think of an armoury. A public field is a weapon rack left out in the street: anyone can take or leave anything. A property is a quartermaster behind a counter. You still ask for things and hand things over the same way, but the quartermaster checks every request, and the rack itself stays out of reach.

            **What a property looks like.** The data moves into a **private** field, which only code inside the class can use (unit 2.4 covers access in full). A public property stands guard in front of it:

            ```
            class Hero
            {
                private int _health = 100;

                public int Health
                {
                    get { return _health; }
                    set { _health = Math.Max(0, value); }
                }
            }
            ```

            - `get` runs when code reads `hero.Health`. It hands back the field.
            - `set` runs when code assigns `hero.Health = ...`. The new value arrives as `value`, and this setter refuses to store anything below 0.

            The next lesson takes `get` and `set` apart properly. For now, look at the outside: `hero.Health -= 30;` and `Console.WriteLine(hero.Health);` read exactly like a field. Callers don't need to know a check exists.

            **You've used properties before.** `name.Length` on a string and `scores.Length` on an array are properties. That's why they have no brackets: you read them like data rather than call them like methods.

            **Why not methods?** Some languages use pairs of methods, `GetHealth()` and `SetHealth(int)`. They work, but `hero.SetHealth(hero.GetHealth() - 30)` is hard to read. A property gives the same protection with field-like syntax.

            **Naming.** Properties use PascalCase, like `Health`. Private fields use camelCase with an underscore in front, like `_health`. The underscore tells a reader at a glance that a name is private storage.

            **Common errors:**

            - **CS0122**: '_health' is inaccessible due to its protection level. Code outside the class tried to use a private field. Use the property instead.
            - **CS0102**: the type already contains a definition for that name. A field and a property can't share a name: call the field `_health` and the property `Health`.
            - **CS0206**: a property can't be passed as a `ref` or `out` argument (lesson 1.13.4), because it isn't a place in memory. Copy it into a variable first.
            """,
        UnderTheHood = """
            A property isn't a new kind of storage. It's a promise about syntax. When the compiler meets the `Health` property, it writes two ordinary methods:

            ```
            int get_Health()            // the get accessor
            void set_Health(int value)  // the set accessor
            ```

            It also records a **property** entry in the compiled metadata that ties the name `Health` to those two methods, so tools and other code can find them.

            Every use of the property becomes a method call. `hero.Health -= 30;` compiles to roughly `hero.set_Health(hero.get_Health() - 30);`. That's also why CS0206 exists: `ref` needs a real storage location to point at, and a property is a pair of methods, not a location.

            Calls cost a little, but you won't notice. The JIT compiler usually **inlines** small accessors like these: it copies the accessor's body into the code that uses it, so reading `hero.Health` ends up about as fast as reading the field.

            Professionals use properties from the start for two more reasons:

            1. **Turning a field into a property later breaks compiled code.** Code that used the field was compiled to "load this field", and it has to be recompiled to "call this method". Your own programs just recompile, but a .NET library used by other people can't take that back, so libraries expose properties from day one.
            2. **Many tools only look at properties.** `System.Text.Json`, which you'll use for save files in unit 4.8, saves an object's public properties and skips its fields unless you ask it not to. Data binding in app frameworks works with properties too.
            """,
        Examples =
        [
            new WorkedExample(
                "A field can't protect itself",
                """
                var hero = new Hero();
                hero.Health = hero.Health - 130;
                Console.WriteLine($"Health: {hero.Health}");

                class Hero
                {
                    public int Health = 100;
                }
                """,
                """
                This prints `Health: -30`.

                - `Health` is a public field, so the top of the program can store anything in it.
                - 100 - 130 is -30, and the field takes it without a word.

                Nothing in `Hero` ever got a chance to say "health can't be negative". Every line in your program that changes health would need its own check, and one day somebody would forget. The next example moves that rule into the class, where it only has to be written once.
                """),
            new WorkedExample(
                "A property stands guard",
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
                        set { _health = Math.Max(0, value); }
                    }
                }
                """,
                """
                This prints `Health: 0`, then `Health: 25`.

                1. `hero.Health -= 130;` reads the property (`get` returns 100), works out 100 - 130 = -30, then assigns it (`set` runs with `value` equal to -30).
                2. The setter stores `Math.Max(0, -30)`, which is 0. The bad value never reaches `_health`.
                3. `hero.Health += 25;` reads 0, adds 25 and stores 25, which passes the check unchanged.

                The top of the program uses `Health` exactly as if it were a field. Try adding `hero._health = -99;` to the top: you'll get CS0122, because `_health` is private.
                """),
            new WorkedExample(
                "Properties you already know",
                """
                string name = "Odalys";
                string[] party = ["Odalys", "Brannoc", "Wren"];

                Console.WriteLine($"{name} has {name.Length} letters.");
                Console.WriteLine($"The party has {party.Length} members.");
                """,
                """
                This prints `Odalys has 6 letters.` and `The party has 3 members.`

                `Length` on a string and `Length` on an array are both properties written by the .NET team. You read them without brackets, the same way you'll read your own properties.

                They only have a `get`, because changing a string's length by assigning a number makes no sense. Try adding `name.Length = 3;` and read the error: CS0200 says the property is read only. You'll write read-only properties of your own in lesson 2.2.4.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest();
                chest.Gold = -40;
                Console.WriteLine(chest.Gold);

                class Chest
                {
                    private int _gold;

                    public int Gold
                    {
                        get { return _gold; }
                        set { _gold = Math.Max(0, value); }
                    }
                }
                """,
                "What does this print?",
                ["0", "-40", "40", "An error, because Gold can't be negative"],
                0,
                "The setter runs with value equal to -40, and stores Math.Max(0, -40), which is 0. The program compiles fine: the check happens while it runs."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Health -= 30;
                hero.Health -= 30;
                Console.WriteLine(hero.Health);

                class Hero
                {
                    private int _health = 50;

                    public int Health
                    {
                        get { return _health; }
                        set { _health = Math.Max(0, value); }
                    }
                }
                """,
                "What does this print?",
                ["0", "-10", "20", "50"],
                0,
                "The first hit leaves 20. The second works out 20 - 30 = -10, and the setter turns that into 0."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero._health);

                class Hero
                {
                    private int _health = 100;

                    public int Health
                    {
                        get { return _health; }
                        set { _health = value; }
                    }
                }
                """,
                "What happens?",
                ["Error CS0122: _health is private to Hero", "It prints 100", "It prints 0", "It prints Health"],
                0,
                "_health is private, so only code inside Hero can use it. Outside code reads hero.Health instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Take a hit through the property",
                Prompt = "The goblin hits for 35. Lower the hero's health with `hero.Health -= 35;`, then print `Health: ` followed by the new value.",
                StarterCode = """
                    var hero = new Hero();
                    // The goblin hits for 35. Lower hero.Health, then print it.

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(0, value); }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 65",
                MustContain = ["hero.Health -= 35;"],
                MustNotContain = ["65"],
                Hint = "Use the property exactly like a field: hero.Health -= 35; then print hero.Health inside an interpolated string.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 35;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(0, value); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The guard holds",
                Prompt = "A dragon breathes fire for 250 damage, far more than the hero's 100 health. Subtract 250 with `-=`, then print `Health: ` and the value. The property keeps it from going below 0.",
                StarterCode = """
                    var hero = new Hero();
                    // The dragon hits for 250. Subtract it, then print the health.

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(0, value); }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 0",
                MustContain = ["-= 250"],
                MustNotContain = ["Health: 0"],
                Hint = "Write hero.Health -= 250; and print hero.Health. You don't need any check of your own: the setter already has one.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 250;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get { return _health; }
                            set { _health = Math.Max(0, value); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "From field to property",
                Prompt = "Turn the public `Gold` field into a private field called `_gold` and a public property called `Gold` with a `get` and a `set`, following the pattern in the lesson. Don't change the top of the program. It should still print `Gold: 75`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Gold += 50;
                    purse.Gold += 25;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["private int _gold", "public int Gold"],
                Hint = "Inside Purse: private int _gold; then public int Gold with get { return _gold; } and set { _gold = value; } between its braces.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold += 50;
                    purse.Gold += 25;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = value; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Through the front door",
                Prompt = "The compiler says **CS0122: 'Hero._level' is inaccessible due to its protection level**. Read the level through the property instead, so the program prints `Level: 4`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Level = 4;
                    Console.WriteLine($"Level: {hero._level}");

                    class Hero
                    {
                        private int _level = 1;

                        public int Level
                        {
                            get { return _level; }
                            set { _level = value; }
                        }
                    }
                    """,
                ExpectedOutput = "Level: 4",
                MustContain = ["{hero.Level}"],
                Hint = "_level is private storage. Which public member of Hero gives you its value?",
                Solution = """
                    var hero = new Hero();
                    hero.Level = 4;
                    Console.WriteLine($"Level: {hero.Level}");

                    class Hero
                    {
                        private int _level = 1;

                        public int Level
                        {
                            get { return _level; }
                            set { _level = value; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e5",
                Tier = ExerciseTier.Core,
                Title = "Properties you've already used",
                Prompt = "Use the `Length` property of `heroName` and of `pack` to print `Name: 5 letters` and `Pack: 4 items`.",
                StarterCode = """
                    string heroName = "Kesra";
                    string[] pack = ["Rope", "Torch", "Bread", "Flint"];
                    // Print the letters in heroName and the items in pack.
                    """,
                ExpectedOutput = "Name: 5 letters\nPack: 4 items",
                MustContain = ["heroName.Length", "pack.Length"],
                MustNotContain = ["5 letters", "4 items"],
                Hint = "Length has no brackets, because it's a property: heroName.Length, not heroName.Length().",
                Solution = """
                    string heroName = "Kesra";
                    string[] pack = ["Rope", "Torch", "Bread", "Flint"];

                    Console.WriteLine($"Name: {heroName.Length} letters");
                    Console.WriteLine($"Pack: {pack.Length} items");
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Same outside, safer inside",
                Prompt = "The innkeeper's purse can go negative. Without changing the top three lines, turn `Gold` into a property with a private `_gold` field, whose setter stores `Math.Max(0, value)`. The program should print `Gold: 0`.",
                StarterCode = """
                    var keeper = new Innkeeper();
                    keeper.Gold -= 20;
                    Console.WriteLine($"Gold: {keeper.Gold}");

                    class Innkeeper
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Gold: 0",
                MustContain = ["private int _gold", "Math.Max(0, value)"],
                Hint = "Copy the shape of the Health property from the lesson: a private field, then a property whose set stores Math.Max(0, value) in it.",
                Solution = """
                    var keeper = new Innkeeper();
                    keeper.Gold -= 20;
                    Console.WriteLine($"Gold: {keeper.Gold}");

                    class Innkeeper
                    {
                        private int _gold;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = Math.Max(0, value); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Goodbye, get and set methods",
                Prompt = "This quiver uses `GetArrows()` and `SetArrows()` methods. Replace them with a property called `Arrows` that keeps the same rule, and change the line that fires three arrows to `quiver.Arrows -= 3;`. It should print `Arrows: 17`.",
                StarterCode = """
                    var quiver = new Quiver();
                    quiver.SetArrows(quiver.GetArrows() - 3);
                    Console.WriteLine($"Arrows: {quiver.GetArrows()}");

                    class Quiver
                    {
                        private int _arrows = 20;

                        public int GetArrows()
                        {
                            return _arrows;
                        }

                        public void SetArrows(int arrows)
                        {
                            _arrows = Math.Max(0, arrows);
                        }
                    }
                    """,
                ExpectedOutput = "Arrows: 17",
                MustContain = ["quiver.Arrows -= 3;"],
                MustNotContain = ["GetArrows", "SetArrows", "17"],
                Hint = "GetArrows becomes the get accessor and SetArrows becomes the set accessor. Inside set, the new value is called value, not arrows.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Arrows -= 3;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        private int _arrows = 20;

                        public int Arrows
                        {
                            get { return _arrows; }
                            set { _arrows = Math.Max(0, value); }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A loyal companion",
                Prompt = "A companion's loyalty must stay between 0 and 100. Turn `Loyalty` into a property with a private `_loyalty` field starting at 80, whose setter stores `Math.Clamp(value, 0, 100)`. Don't change the top of the program. It should print `Loyalty: 100` and then `Loyalty: 0`.",
                StarterCode = """
                    var companion = new Companion();
                    companion.Loyalty += 40;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");
                    companion.Loyalty -= 150;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    class Companion
                    {
                        public int Loyalty = 80;
                    }
                    """,
                ExpectedOutput = "Loyalty: 100\nLoyalty: 0",
                MustContain = ["private int _loyalty", "Math.Clamp(value, 0, 100)"],
                Hint = "Math.Clamp(value, 0, 100) gives back value, but never less than 0 and never more than 100. The starting 80 moves to the private field.",
                Solution = """
                    var companion = new Companion();
                    companion.Loyalty += 40;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");
                    companion.Loyalty -= 150;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    class Companion
                    {
                        private int _loyalty = 80;

                        public int Loyalty
                        {
                            get { return _loyalty; }
                            set { _loyalty = Math.Clamp(value, 0, 100); }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.1.d1",
                Prompt = "Should print `Mana: 30`. The compiler says **CS0122: 'Mage._mana' is inaccessible due to its protection level**.",
                BrokenCode = """
                    var mage = new Mage();
                    mage._mana -= 20;
                    Console.WriteLine($"Mana: {mage.Mana}");

                    class Mage
                    {
                        private int _mana = 50;

                        public int Mana
                        {
                            get { return _mana; }
                            set { _mana = Math.Max(0, value); }
                        }
                    }
                    """,
                ExpectedOutput = "Mana: 30",
                Hint = "Only code inside Mage can touch _mana. Outside code goes through the public property.",
                Solution = """
                    var mage = new Mage();
                    mage.Mana -= 20;
                    Console.WriteLine($"Mana: {mage.Mana}");

                    class Mage
                    {
                        private int _mana = 50;

                        public int Mana
                        {
                            get { return _mana; }
                            set { _mana = Math.Max(0, value); }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.1.d2",
                Prompt = "Should print `Gold: 12`. The compiler says **CS0102: The type 'Purse' already contains a definition for 'Gold'**.",
                BrokenCode = """
                    var purse = new Purse();
                    purse.Gold = 12;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int Gold;

                        public int Gold
                        {
                            get { return Gold; }
                            set { Gold = value; }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 12",
                Hint = "The field and the property share a name. Rename the private field to _gold, everywhere it's used inside the class.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold = 12;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = value; }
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
                ["A member that reads like a field but runs code when it's read or set", "A field that can never change", "A method that takes no arguments", "Another name for a local variable"],
                0,
                "From outside it looks like a field. Inside, get and set run whenever it's read or assigned."),
            new QuizQuestion(
                "Why is a public field risky?",
                null,
                ["Any code can store any value in it, and the class can't check it", "Public fields are much slower than properties", "Public fields can't be read from outside the class", "Public fields lose their value when a method ends"],
                0,
                "A field is just storage. A property lets the class check every value on the way in."),
            new QuizQuestion(
                "Which of these is a property you've already used?",
                null,
                ["name.Length", "Console.WriteLine", "Math.Max", "int.Parse"],
                0,
                "Length has no brackets because it's a property. The others are methods, which you call with brackets."),
            new QuizQuestion(
                "By convention, what do you call the private field behind a `Gold` property?",
                null,
                ["_gold", "Gold", "goldField", "GOLD"],
                0,
                "Private fields use camelCase with a leading underscore. The property gets the PascalCase name."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "var hero = new Hero();\nhero._health = 5;\n\nclass Hero\n{\n    private int _health = 100;\n}",
                ["_health is private, so only code inside Hero can use it (CS0122)", "_health doesn't exist", "5 is the wrong type for _health", "Fields can't be assigned after an object is created"],
                0,
                "private means only the class's own code can use the member. Outside code needs a public property."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.1.c1", "What is a property?", "A class member used like a field. Reading it runs its get accessor; assigning it runs its set accessor, so the class can check values."),
            new RecapCard("2.2.1.c2", "Why use a property instead of a public field?", "The class keeps control: it can check or tidy every value on the way in, and callers' code reads exactly the same."),
            new RecapCard("2.2.1.c3", "How are a property and its private field usually named?", "The property in PascalCase (Gold) and the field in camelCase with an underscore (_gold)."),
            new RecapCard("2.2.1.c4", "What does CS0122 mean?", "The member is inaccessible due to its protection level: code outside the class tried to use something private."),
        ],
    };

    private static LessonContent GetAndSet() => new()
    {
        LessonId = "2.2.2",
        Concept = """
            Every property is built from **accessors**: small blocks of code that run when the property is used. There are two you'll use all the time.

            - The **get accessor** runs whenever code reads the property. It must return a value of the property's type, like a method with no parameters.
            - The **set accessor** runs whenever code assigns to the property. The value being assigned arrives in a hidden parameter called `value`.

            ```
            class Lantern
            {
                private int _oil = 50;

                public int Oil
                {
                    get { return _oil; }
                    set { _oil = value; }
                }
            }
            ```

            Read `lantern.Oil` and `get` runs. Write `lantern.Oil = 30;` and `set` runs, with `value` equal to 30.

            **An analogy.** Picture the letter rack behind an inn's front desk, with a clerk in charge. `get` is the clerk telling you what's in your slot. `set` is the clerk taking your new letter, the `value`, and deciding where it goes. You never reach behind the desk yourself.

            **Short accessors.** When an accessor is a single expression, write it with `=>`, just like an expression-bodied method (lesson 1.7.9):

            ```
            public int Oil
            {
                get => _oil;
                set => _oil = value;
            }
            ```

            This means exactly the same as the block version, and it's the style you'll see most in modern code. Use a block `{ }` when an accessor needs more than one statement.

            **Get-only properties.** Leave out `set`, and the property can be read but not assigned. Outside code that tries gets **CS0200**: the property cannot be assigned to, because it is read only. When there's only a getter, you can drop the accessor braces too:

            ```
            public int Kills => _kills;
            ```

            **Set-only properties** exist (reading one gives **CS0154**), but they surprise people. If something can only be written, use a method instead.

            **Compound assignment runs both.** `lantern.Oil -= 10;` reads the property (`get`), subtracts 10, then stores the result (`set`). So does `lantern.Oil++`.

            **The rules:**

            - `value` only exists inside `set`. Use it in `get` and you get **CS0103: The name 'value' does not exist in the current context**.
            - `get` must return a value on every path, or you get **CS0161**: not all code paths return a value.
            - Never return the property from its own getter. `get => Oil;` calls `get` again, and again, forever, until the program crashes with a stack overflow. That's one reason the private field has a different name.
            """,
        UnderTheHood = """
            The name `value` isn't magic. The compiler turns each accessor into an ordinary method, and the set accessor's single parameter is called `value`:

            ```
            public int get_Oil() { return _oil; }
            public void set_Oil(int value) { _oil = value; }
            ```

            That's why `value` has the property's type, why it only exists inside `set`, and why you could even assign to it (though you never should).

            Expression-bodied accessors compile to exactly the same methods as block bodies. `=>` is only shorter to write.

            **Compound assignment in detail.** For `lantern.Oil -= 10;` the compiler works out `lantern` once, then calls `get_Oil()`, does the subtraction and calls `set_Oil(...)` with the result. `lantern.Oil++` follows the same plan: one get, one set.

            **Get-only shorthand.** `public int Kills => _kills;` and `public int Kills { get => _kills; }` compile to the same single method, `get_Kills`. There's no `set_Kills` at all, which is how the compiler knows to report CS0200 when you assign it.

            **What a stack overflow is.** Every method call adds a **frame** to the call stack (unit 1.14). A getter that reads its own property calls itself, which calls itself again, with no base case to stop it. The stack has a fixed size, so after many thousands of frames it runs out. .NET can't recover from a **StackOverflowException**: it ends the program at once, without running any of your error handling. The compiler doesn't warn you about this, so take care whenever a field and a property have similar names.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching the accessors run",
                """
                var lantern = new Lantern();
                lantern.Oil -= 10;
                Console.WriteLine($"Oil left: {lantern.Oil}");

                class Lantern
                {
                    private int _oil = 50;

                    public int Oil
                    {
                        get
                        {
                            Console.WriteLine("(get runs)");
                            return _oil;
                        }
                        set
                        {
                            Console.WriteLine($"(set runs with value {value})");
                            _oil = value;
                        }
                    }
                }
                """,
                """
                The accessors print a note each time they run, so you can see the order. The output is:

                ```
                (get runs)
                (set runs with value 40)
                (get runs)
                Oil left: 40
                ```

                1. `lantern.Oil -= 10;` reads first: `get` runs and returns 50.
                2. Then it stores 50 - 10: `set` runs with `value` equal to 40.
                3. The last line builds its text before printing it. Building `{lantern.Oil}` runs `get` again, so `(get runs)` appears before `Oil left: 40`.

                Real accessors shouldn't print anything; this is only to make the invisible visible. Try changing `-=` to `++` and predict the notes before you run it.
                """),
            new WorkedExample(
                "Short accessors and a get-only property",
                """
                var ranger = new Ranger();
                ranger.Name = "Tamsin";
                ranger.RecordKill();
                ranger.RecordKill();

                Console.WriteLine($"{ranger.Name} has {ranger.Kills} kills.");

                class Ranger
                {
                    private string _name = "";
                    private int _kills;

                    public string Name
                    {
                        get => _name;
                        set => _name = value;
                    }

                    public int Kills => _kills;

                    public void RecordKill()
                    {
                        _kills++;
                    }
                }
                """,
                """
                This prints `Tamsin has 2 kills.`

                - `Name` has both accessors, written with `=>`.
                - `Kills` has only a getter, written in the shortest form. Outside code can read it, but the only way to change the count is `RecordKill()`, so nobody can award themselves a hundred kills.
                - `_name` starts as `""` so it's never null. Unit 2.13 explains why that matters.

                Try adding `ranger.Kills = 100;` and read the CS0200 error.
                """),
            new WorkedExample(
                "A setter that does more than store",
                """
                var clock = new WorldClock();
                clock.Hour = 22;
                Console.WriteLine($"Hour {clock.Hour}");

                clock.Hour += 5;
                Console.WriteLine($"Hour {clock.Hour}");

                class WorldClock
                {
                    private int _hour;

                    public int Hour
                    {
                        get => _hour;
                        set => _hour = value % 24;
                    }
                }
                """,
                """
                This prints `Hour 22`, then `Hour 3`.

                - The first assignment stores 22 % 24, which is 22.
                - `clock.Hour += 5;` reads 22, adds 5 and hands 27 to the setter, which stores 27 % 24 = 3. Five hours after 10 at night is 3 in the morning.

                The setter is the one place every new hour passes through, so it's the right place for the wrap-around rule. Try `clock.Hour += 50;` and work out the answer before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bag = new Bag();
                bag.Coins++;
                bag.Coins++;
                Console.WriteLine(bag.Coins);

                class Bag
                {
                    private int _coins = 10;

                    public int Coins
                    {
                        get => _coins;
                        set
                        {
                            Console.WriteLine("Clink!");
                            _coins = value;
                        }
                    }
                }
                """,
                "What does this print?",
                ["Clink! twice, then 12", "12 only", "Clink! once, then 12", "Clink! twice, then 10"],
                0,
                "Each ++ reads the property and then sets it, so the setter runs twice. Reading it at the end runs only get, which prints nothing."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Kills = 5;
                Console.WriteLine(hero.Kills);

                class Hero
                {
                    private int _kills;

                    public int Kills => _kills;
                }
                """,
                "What happens?",
                ["Error CS0200: Kills is read only", "It prints 5", "It prints 0", "Error CS0103: value doesn't exist"],
                0,
                "Kills has only a getter, so there's nothing to run when you assign it. The compiler refuses with CS0200."),
            new PredictQuestion(
                """
                var torch = new Torch();
                torch.Fuel = 8;
                Console.WriteLine(torch.Fuel);

                class Torch
                {
                    private int _fuel;

                    public int Fuel
                    {
                        get => _fuel * 10;
                        set => _fuel = value;
                    }
                }
                """,
                "What does this print?",
                ["80", "8", "0", "An error, because get and set don't match"],
                0,
                "set stores 8 in _fuel. get runs code too: it returns _fuel * 10. Real code shouldn't surprise readers like this, but it shows that get is a method, not storage."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Write the accessors",
                Prompt = "Finish the `Gold` property: its `get` returns `_gold` and its `set` stores `value` in `_gold`. Use block bodies, `get { ... }` and `set { ... }`. It should print `Gold: 30`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Gold = 30;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            // Add get and set here.
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 30",
                MustContain = ["return _gold;", "_gold = value;"],
                Hint = "get needs a return statement. set assigns the hidden parameter value to the field.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold = 30;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            get { return _gold; }
                            set { _gold = value; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Shorter accessors",
                Prompt = "Rewrite both accessors of `Stamina` with `=>` instead of braces. The output stays `Stamina: 65`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Stamina -= 35;
                    Console.WriteLine($"Stamina: {hero.Stamina}");

                    class Hero
                    {
                        private int _stamina = 100;

                        public int Stamina
                        {
                            get { return _stamina; }
                            set { _stamina = value; }
                        }
                    }
                    """,
                ExpectedOutput = "Stamina: 65",
                MustContain = ["get => _stamina;", "set => _stamina = value;"],
                Hint = "Drop the braces and the word return: get => _stamina; and set => _stamina = value;",
                Solution = """
                    var hero = new Hero();
                    hero.Stamina -= 35;
                    Console.WriteLine($"Stamina: {hero.Stamina}");

                    class Hero
                    {
                        private int _stamina = 100;

                        public int Stamina
                        {
                            get => _stamina;
                            set => _stamina = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A read-only count",
                Prompt = "The top of the program reads `ranger.Kills`, but `Ranger` has no such property yet. Add a get-only property, `public int Kills => _kills;`, so it prints `Kills: 3`.",
                StarterCode = """
                    var ranger = new Ranger();
                    ranger.RecordKill();
                    ranger.RecordKill();
                    ranger.RecordKill();
                    Console.WriteLine($"Kills: {ranger.Kills}");

                    class Ranger
                    {
                        private int _kills;

                        public void RecordKill()
                        {
                            _kills++;
                        }
                    }
                    """,
                ExpectedOutput = "Kills: 3",
                MustContain = ["Kills => _kills"],
                MustNotContain = ["set"],
                Hint = "Put the property inside Ranger, next to the field. It needs no set: only RecordKill should change the count.",
                Solution = """
                    var ranger = new Ranger();
                    ranger.RecordKill();
                    ranger.RecordKill();
                    ranger.RecordKill();
                    Console.WriteLine($"Kills: {ranger.Kills}");

                    class Ranger
                    {
                        private int _kills;

                        public int Kills => _kills;

                        public void RecordKill()
                        {
                            _kills++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Announce the change",
                Prompt = "Give the `Gold` setter a block body that first prints `Gold: `, the old amount, ` -> ` and the new `value`, and then stores the new value. It should print `Gold: 0 -> 30` and `Gold: 30 -> 45`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Gold = 30;
                    purse.Gold += 15;

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            get => _gold;
                            set => _gold = value;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 0 -> 30\nGold: 30 -> 45",
                MustContain = ["{value}"],
                Hint = "Inside set, _gold still holds the old amount until you assign it. Print first, then store.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold = 30;
                    purse.Gold += 15;

                    class Purse
                    {
                        private int _gold;

                        public int Gold
                        {
                            get => _gold;
                            set
                            {
                                Console.WriteLine($"Gold: {_gold} -> {value}");
                                _gold = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Tidy on the way in",
                Prompt = "Players type names with stray spaces. Make the `Name` setter store `value.Trim()`, so the program prints `[Wren]`.",
                StarterCode = """
                    var companion = new Companion();
                    companion.Name = "   Wren  ";
                    Console.WriteLine($"[{companion.Name}]");

                    class Companion
                    {
                        private string _name = "";

                        public string Name
                        {
                            get => _name;
                            set => _name = value;
                        }
                    }
                    """,
                ExpectedOutput = "[Wren]",
                MustContain = ["value.Trim()"],
                Hint = "Trim (unit 1.9) returns a copy of the string without spaces at either end. Store that copy instead of value itself.",
                Solution = """
                    var companion = new Companion();
                    companion.Name = "   Wren  ";
                    Console.WriteLine($"[{companion.Name}]");

                    class Companion
                    {
                        private string _name = "";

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
                Id = "2.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A property without a field of its own",
                Prompt = "A property doesn't need a field of its own. Add a `Leader` property to `Party` whose `get` returns `_members[0]` and whose `set` stores `value` in `_members[0]`. It should print `Leader: Brannoc`, then `Leader: Isolde`.",
                StarterCode = """
                    var party = new Party();
                    Console.WriteLine($"Leader: {party.Leader}");
                    party.Leader = "Isolde";
                    Console.WriteLine($"Leader: {party.Leader}");

                    class Party
                    {
                        private string[] _members = ["Brannoc", "Wren", "Tamsin"];

                        // Add the Leader property here.
                    }
                    """,
                ExpectedOutput = "Leader: Brannoc\nLeader: Isolde",
                MustContain = ["_members[0]"],
                Hint = "The property's type is string. Both accessors work on the first element of the array.",
                Solution = """
                    var party = new Party();
                    Console.WriteLine($"Leader: {party.Leader}");
                    party.Leader = "Isolde";
                    Console.WriteLine($"Leader: {party.Leader}");

                    class Party
                    {
                        private string[] _members = ["Brannoc", "Wren", "Tamsin"];

                        public string Leader
                        {
                            get => _members[0];
                            set => _members[0] = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Remember the last value",
                Prompt = "Make the `Gold` setter save the old amount in `_previousGold` before it stores the new one, and add a get-only property `PreviousGold => _previousGold`. It should print `Gold: 50 (was 20)`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Gold = 20;
                    purse.Gold = 50;
                    Console.WriteLine($"Gold: {purse.Gold} (was {purse.PreviousGold})");

                    class Purse
                    {
                        private int _gold;
                        private int _previousGold;

                        public int Gold
                        {
                            get => _gold;
                            set => _gold = value;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 50 (was 20)",
                MustContain = ["PreviousGold => _previousGold"],
                MustNotContain = ["(was 20)"],
                Hint = "The setter now needs two statements, so give it a block: copy _gold into _previousGold first, then store value.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold = 20;
                    purse.Gold = 50;
                    Console.WriteLine($"Gold: {purse.Gold} (was {purse.PreviousGold})");

                    class Purse
                    {
                        private int _gold;
                        private int _previousGold;

                        public int Gold
                        {
                            get => _gold;
                            set
                            {
                                _previousGold = _gold;
                                _gold = value;
                            }
                        }

                        public int PreviousGold => _previousGold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Day and night",
                Prompt = """
                    Finish `WorldClock`. The `Hour` setter should store `value % 24`, so hours wrap past midnight. Then add a get-only property `IsNight` that is `true` when the hour is 20 or later, or earlier than 6. Don't change the top of the program. It should print:

                    ```
                    18:00 day
                    22:00 night
                    07:00 day
                    ```
                    """,
                StarterCode = """
                    var clock = new WorldClock();
                    clock.Hour = 18;
                    Report(clock);
                    clock.Hour += 4;
                    Report(clock);
                    clock.Hour += 9;
                    Report(clock);

                    void Report(WorldClock worldClock)
                    {
                        string light = worldClock.IsNight ? "night" : "day";
                        Console.WriteLine($"{worldClock.Hour:00}:00 {light}");
                    }

                    class WorldClock
                    {
                        private int _hour;

                        public int Hour
                        {
                            get => _hour;
                            set => _hour = value;
                        }

                        // Add IsNight here.
                    }
                    """,
                ExpectedOutput = "18:00 day\n22:00 night\n07:00 day",
                MustContain = ["% 24"],
                Hint = "22 + 9 is 31, and 31 % 24 is 7. For IsNight, combine two comparisons with ||: _hour >= 20 || _hour < 6.",
                Solution = """
                    var clock = new WorldClock();
                    clock.Hour = 18;
                    Report(clock);
                    clock.Hour += 4;
                    Report(clock);
                    clock.Hour += 9;
                    Report(clock);

                    void Report(WorldClock worldClock)
                    {
                        string light = worldClock.IsNight ? "night" : "day";
                        Console.WriteLine($"{worldClock.Hour:00}:00 {light}");
                    }

                    class WorldClock
                    {
                        private int _hour;

                        public int Hour
                        {
                            get => _hour;
                            set => _hour = value % 24;
                        }

                        public bool IsNight => _hour >= 20 || _hour < 6;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.2.d1",
                Prompt = "Should print `Arrows: 12`. The compiler says **CS0103: The name 'value' does not exist in the current context**.",
                BrokenCode = """
                    var quiver = new Quiver();
                    quiver.Arrows = 12;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        private int _arrows;

                        public int Arrows
                        {
                            get => value;
                            set => _arrows = value;
                        }
                    }
                    """,
                ExpectedOutput = "Arrows: 12",
                Hint = "value only exists inside set. What should get hand back?",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Arrows = 12;
                    Console.WriteLine($"Arrows: {quiver.Arrows}");

                    class Quiver
                    {
                        private int _arrows;

                        public int Arrows
                        {
                            get => _arrows;
                            set => _arrows = value;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.2.d2",
                Prompt = "The hero should have 40 gold, but the program prints `Gold: 0`. The setter runs, yet nothing is ever stored. Read it right to left.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Gold = 40;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        private int _gold;

                        public int Gold
                        {
                            get => _gold;
                            set => value = _gold;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 40",
                Hint = "= stores the right-hand side in the left-hand side. Which one should receive the new value?",
                Solution = """
                    var hero = new Hero();
                    hero.Gold = 40;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        private int _gold;

                        public int Gold
                        {
                            get => _gold;
                            set => _gold = value;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a property's set accessor run?",
                null,
                ["When code assigns to the property", "When code reads the property", "Once, when the object is created", "Only when the new value is different"],
                0,
                "Every assignment runs set, including the second half of += and ++."),
            new QuizQuestion(
                "What is `value` inside a set accessor?",
                null,
                ["The new value being assigned", "The value the property had before", "The private field", "A keyword that means zero"],
                0,
                "value is the set accessor's parameter. It has the property's type."),
            new QuizQuestion(
                "Given this class, what happens when code runs `bell.Rings = 3;`?",
                "class Bell\n{\n    private int _rings;\n    public int Rings => _rings;\n}",
                ["Error CS0200: Rings is read only", "Rings becomes 3", "_rings becomes 3", "It compiles, but nothing changes"],
                0,
                "A property written with => after its name has only a getter. Assigning it is a compile error."),
            new QuizQuestion(
                "How many accessor calls does `hero.Level++;` make?",
                null,
                ["Two: one get, then one set", "One set", "One get", "Three: get, set, then get again"],
                0,
                "++ reads the current value, adds 1, and stores the result."),
            new QuizQuestion(
                "Why does `get => Gold;` inside the `Gold` property crash the program?",
                null,
                ["The getter calls itself forever, until the stack overflows", "Gold has no value yet", "get can't be written with =>", "A property can't mention its own name"],
                0,
                "Reading Gold runs get, which reads Gold, which runs get... Return the private field instead."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.2.c1", "What do get and set do?", "get runs when a property is read and returns its value. set runs when it's assigned and receives the new value as value."),
            new RecapCard("2.2.2.c2", "How do you make a property that outside code can read but not assign?", "Give it only a get accessor, such as public int Kills => _kills; Assigning it is error CS0200."),
            new RecapCard("2.2.2.c3", "What does hero.Gold += 5 do behind the scenes?", "It calls get, adds 5, then calls set with the result."),
            new RecapCard("2.2.2.c4", "Why must a getter never return its own property?", "get => Gold; calls the getter again and again until the stack overflows and the program ends. Return the field instead."),
        ],
    };

    private static LessonContent AutoProperties() => new()
    {
        LessonId = "2.2.3",
        Concept = """
            Most properties need no logic at all: they store a value and hand it back. Writing a private field and two accessors every time would be noise, so C# lets you write an **auto-property** (short for auto-implemented property):

            ```
            class Hero
            {
                public string Name { get; set; } = "";
                public int Level { get; set; } = 1;
                public int Gold { get; set; }
            }
            ```

            `{ get; set; }` with no bodies tells the compiler: make a hidden field for me, and write the obvious get and set. You use it exactly like any other property: `hero.Gold += 25;`.

            **An analogy.** An auto-property is a locker with a standard lock. You didn't design the lock, but it's still a lock, and you can swap in a special one later without moving the locker.

            **Starting values.** Put `= value;` after the closing brace to give an auto-property a starting value, called an **initializer**. Notice the semicolon at the end: leave it out and you get **CS1002: ; expected**. With no initializer, the property starts at its type's default: `0` for numbers, `false` for `bool`, and `null` for reference types like `string`.

            **Strings need a starting value.** Nullable checking is on in Sharpen, so a `string` property that would start as `null` earns warning **CS8618**: non-nullable property 'Name' must contain a non-null value when exiting constructor. For now, give it `= ""`. Lesson 2.2.7 shows a better fix for values with no sensible default.

            **Different access for get and set.** You can put an access modifier on one accessor. The most common is `private set`:

            ```
            public int Gold { get; private set; }
            ```

            Anyone can read `Gold`, but only code inside the class can change it, through methods such as `Loot(25)`. Outside code that tries to assign it gets **CS0272**: the set accessor is inaccessible. That's how a class keeps its own rules: gold only arrives through looting, and the class sees every change.

            **Why not a public field?** `public int Gold;` is even shorter. But an auto-property keeps your options open:

            - You can add a check later by turning it into a full property, and every line that uses `hero.Gold` stays the same.
            - You can give get and set different access, which a field can't do.
            - Tools such as JSON saving (unit 4.8) and interfaces (unit 2.8) work with properties, not fields.

            So the professional default is simple: data a class shares goes in auto-properties, and fields stay private.

            **When to write a full property instead:** when an accessor needs to do something, like check, tidy or log a value. The next lessons show shortcuts for exactly that.

            **Common errors:**

            - **CS1002**: the semicolon after an initializer is missing.
            - **CS0272**: outside code assigned a property whose setter is private.
            - **CS8618** (a warning): a `string` property could start as null.
            """,
        UnderTheHood = """
            For each auto-property, the compiler adds a private field to the class and writes the accessors for you. The field gets a name you could never type, such as `<Gold>k__BackingField`. Angle brackets aren't allowed in C# names, so it can never clash with anything you write, and your code can't reach it: the property is the only way in.

            So these two classes compile to almost the same thing:

            ```
            class A
            {
                public int Gold { get; set; }
            }

            class B
            {
                private int _gold;
                public int Gold { get => _gold; set => _gold = value; }
            }
            ```

            The generated field and accessors are marked with the `[CompilerGenerated]` attribute, which tells debuggers and other tools that no person wrote them.

            **Where defaults come from.** When you write `new Hero()`, the runtime sets aside memory for the object with every byte set to zero. Zero bytes read as `0` for numbers, `false` for `bool` and `null` for references, which is why those are the defaults.

            **Initializers run next.** They run in the order they appear in the class, storing straight into the hidden fields. Only after that does any constructor code you write run (unit 2.3).

            **Each object gets its own field.** The hidden field is an ordinary instance field, so two heroes have two separate `Gold` values. Unit 2.5 covers `static` members, which are shared by every object.

            **`private set` is access on a method.** The setter is still the method `set_Gold`, just marked private, so the compiler refuses calls to it from outside the class. That's CS0272: the method exists, but you aren't allowed to call it from there.
            """,
        Examples =
        [
            new WorkedExample(
                "A class made of auto-properties",
                """
                var hero = new Hero();
                hero.Name = "Odalys";
                hero.Gold += 25;
                hero.Level++;

                Console.WriteLine($"{hero.Name}, level {hero.Level}, {hero.Gold} gold");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; } = 1;
                    public int Gold { get; set; }
                }
                """,
                """
                This prints `Odalys, level 2, 25 gold`.

                - `Name` starts as `""`, then is set to `Odalys`.
                - `Gold` has no initializer, so it starts at 0. `+= 25` makes it 25.
                - `Level` starts at 1, and `++` makes it 2.

                Three properties, three lines, no hand-written fields. Try removing `= ""` from `Name`: the program still runs, but Sharpen shows warning CS8618.
                """),
            new WorkedExample(
                "private set keeps the class in charge",
                """
                var purse = new Purse();
                purse.Loot(25);
                purse.Loot(40);
                Console.WriteLine($"Gold: {purse.Gold} from {purse.Pickups} pickups");

                class Purse
                {
                    public int Gold { get; private set; }
                    public int Pickups { get; private set; }

                    public void Loot(int amount)
                    {
                        Gold += amount;
                        Pickups++;
                    }
                }
                """,
                """
                This prints `Gold: 65 from 2 pickups`.

                - Both properties can be read anywhere, which is how the last line works.
                - Only `Loot`, inside the class, can change them. That guarantees the two numbers always agree: you can't add gold without counting a pickup.

                Try adding `purse.Gold = 1000;` before the last line and read the CS0272 error.
                """),
            new WorkedExample(
                "Upgrading an auto-property later",
                """
                var hero = new Hero();
                hero.Health -= 130;
                Console.WriteLine($"Health: {hero.Health}");

                class Hero
                {
                    // This was once: public int Health { get; set; } = 100;
                    private int _health = 100;

                    public int Health
                    {
                        get => _health;
                        set => _health = Math.Max(0, value);
                    }
                }
                """,
                """
                This prints `Health: 0`.

                Imagine `Health` started life as a plain auto-property. Later, a playtest found heroes with negative health. The fix only touched the class: a private field and a full property with a check. The top of the program, and every other line that uses `hero.Health`, didn't change at all.

                That's the promise of starting with an auto-property: you can always add rules later. Lesson 2.2.5 shows an even shorter way to write this upgrade.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var scout = new Scout();
                Console.WriteLine(scout.Level);
                Console.WriteLine(scout.IsHidden);

                class Scout
                {
                    public int Level { get; set; }
                    public bool IsHidden { get; set; }
                }
                """,
                "What does this print?",
                ["0, then False", "1, then True", "Two empty lines", "An error, because the properties were never set"],
                0,
                "Auto-properties without initializers start at their type's default: 0 for int and false for bool, which prints as False."),
            new PredictQuestion(
                """
                var first = new Chest();
                var second = new Chest();
                first.Gold += 30;
                Console.WriteLine(second.Gold);

                class Chest
                {
                    public int Gold { get; set; } = 10;
                }
                """,
                "What does this print?",
                ["10", "40", "30", "0"],
                0,
                "Each chest has its own hidden field, and each starts at 10. Changing first doesn't touch second."),
            new PredictQuestion(
                """
                var purse = new Purse();
                purse.Gold = 500;
                Console.WriteLine(purse.Gold);

                class Purse
                {
                    public int Gold { get; private set; }
                }
                """,
                "What happens?",
                ["Error CS0272: the set accessor is inaccessible", "It prints 500", "It prints 0", "Error CS0200: Gold is read only"],
                0,
                "Gold has a setter, but it's private, so only code inside Purse can use it. The top of the program is outside."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Fields to auto-properties",
                Prompt = "Turn the three public fields into auto-properties with `{ get; set; }`, keeping their starting values as initializers. The output stays `Brannoc, level 3, 120 gold`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Brannoc";
                    hero.Level = 3;
                    Console.WriteLine($"{hero.Name}, level {hero.Level}, {hero.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Gold = 120;
                    }
                    """,
                ExpectedOutput = "Brannoc, level 3, 120 gold",
                MustContain = ["public string Name { get; set; }", "public int Level { get; set; }", "public int Gold { get; set; }"],
                Hint = "Insert { get; set; } between each name and its = sign. The initializer and its semicolon stay at the end.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Brannoc";
                    hero.Level = 3;
                    Console.WriteLine($"{hero.Name}, level {hero.Level}, {hero.Gold} gold");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; } = 1;
                        public int Gold { get; set; } = 120;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Starting values",
                Prompt = "A new soldier should start with the name `Recruit` and 100 health. Give both auto-properties initializers, so the program prints `Recruit: 100 health`.",
                StarterCode = """
                    var recruit = new Soldier();
                    Console.WriteLine($"{recruit.Name}: {recruit.Health} health");

                    class Soldier
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "Recruit: 100 health",
                MustContain = ["= \"Recruit\";", "= 100;"],
                Hint = "An initializer goes after the closing brace of { get; set; } and ends with a semicolon.",
                Solution = """
                    var recruit = new Soldier();
                    Console.WriteLine($"{recruit.Name}: {recruit.Health} health");

                    class Soldier
                    {
                        public string Name { get; set; } = "Recruit";
                        public int Health { get; set; } = 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Only the purse adds gold",
                Prompt = "Anyone can write to `Gold`, and the top of the program cheats. Make the setter private with `{ get; private set; }`, then delete the cheating line, so the program prints `Gold: 35`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Loot(20);
                    purse.Gold = 9999;
                    purse.Loot(15);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold { get; set; }

                        public void Loot(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 35",
                MustContain = ["{ get; private set; }"],
                Hint = "Once the setter is private, the cheating line won't compile (CS0272). That's the point: delete it.",
                Solution = """
                    var purse = new Purse();
                    purse.Loot(20);
                    purse.Loot(15);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public void Loot(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Count the defeats",
                Prompt = "Give `Hunter` an auto-property `Kills` that anyone can read but only the class can change, and make `Defeat` add 1 to it. It should print `Defeated a wolf`, `Defeated a boar` and `Kills: 2`.",
                StarterCode = """
                    var hunter = new Hunter();
                    hunter.Defeat("wolf");
                    hunter.Defeat("boar");
                    Console.WriteLine($"Kills: {hunter.Kills}");

                    class Hunter
                    {
                        public void Defeat(string foe)
                        {
                            Console.WriteLine($"Defeated a {foe}");
                        }
                    }
                    """,
                ExpectedOutput = "Defeated a wolf\nDefeated a boar\nKills: 2",
                MustContain = ["private set;"],
                Hint = "public int Kills { get; private set; } goes at the top of the class. Inside Defeat, Kills++ works because Defeat is inside the class.",
                Solution = """
                    var hunter = new Hunter();
                    hunter.Defeat("wolf");
                    hunter.Defeat("boar");
                    Console.WriteLine($"Kills: {hunter.Kills}");

                    class Hunter
                    {
                        public int Kills { get; private set; }

                        public void Defeat(string foe)
                        {
                            Kills++;
                            Console.WriteLine($"Defeated a {foe}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Write the class",
                Prompt = "The program uses a `Companion` class that doesn't exist yet. Write it with three auto-properties: `Name` and `Role`, strings that start empty, and `Loyalty`, an `int` that starts at 50. It should print `Sable the scout, loyalty 60`.",
                StarterCode = """
                    var sable = new Companion();
                    sable.Name = "Sable";
                    sable.Role = "scout";
                    sable.Loyalty += 10;
                    Console.WriteLine($"{sable.Name} the {sable.Role}, loyalty {sable.Loyalty}");

                    // Write the Companion class here.
                    """,
                ExpectedOutput = "Sable the scout, loyalty 60",
                MustContain = ["class Companion", "{ get; set; } = 50;"],
                Hint = "Classes go below the top-level code. Strings that start empty get = \"\" so they're never null.",
                Solution = """
                    var sable = new Companion();
                    sable.Name = "Sable";
                    sable.Role = "scout";
                    sable.Loyalty += 10;
                    Console.WriteLine($"{sable.Name} the {sable.Role}, loyalty {sable.Loyalty}");

                    class Companion
                    {
                        public string Name { get; set; } = "";
                        public string Role { get; set; } = "";
                        public int Loyalty { get; set; } = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Upgrade without breaking callers",
                Prompt = "Mana must never go below 0. Turn the auto-property into a full property with a private `_mana` field starting at 40 and a setter that stores `Math.Max(0, value)`. Don't change the top of the program. It should print `Mana: 15` and then `Mana: 0`.",
                StarterCode = """
                    var mage = new Mage();
                    mage.Mana -= 25;
                    Console.WriteLine($"Mana: {mage.Mana}");
                    mage.Mana -= 25;
                    Console.WriteLine($"Mana: {mage.Mana}");

                    class Mage
                    {
                        public int Mana { get; set; } = 40;
                    }
                    """,
                ExpectedOutput = "Mana: 15\nMana: 0",
                MustContain = ["private int _mana", "Math.Max(0, value)"],
                Hint = "The starting 40 moves from the property's initializer to the field's: private int _mana = 40;",
                Solution = """
                    var mage = new Mage();
                    mage.Mana -= 25;
                    Console.WriteLine($"Mana: {mage.Mana}");
                    mage.Mana -= 25;
                    Console.WriteLine($"Mana: {mage.Mana}");

                    class Mage
                    {
                        private int _mana = 40;

                        public int Mana
                        {
                            get => _mana;
                            set => _mana = Math.Max(0, value);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Done or not done",
                Prompt = "Add a `bool` auto-property `IsComplete` to `Quest` that anyone can read but only the class can change, and a method `Complete()` that sets it to `true`. It should print `Rats in the cellar: not done`, then `Rats in the cellar: done`.",
                StarterCode = """
                    var quest = new Quest();
                    quest.Title = "Rats in the cellar";
                    Report(quest);
                    quest.Complete();
                    Report(quest);

                    void Report(Quest entry)
                    {
                        string state = entry.IsComplete ? "done" : "not done";
                        Console.WriteLine($"{entry.Title}: {state}");
                    }

                    class Quest
                    {
                        public string Title { get; set; } = "";

                        // Add IsComplete and Complete here.
                    }
                    """,
                ExpectedOutput = "Rats in the cellar: not done\nRats in the cellar: done",
                MustContain = ["public bool IsComplete { get; private set; }"],
                Hint = "A bool auto-property starts as false, which is exactly right for a quest nobody has finished yet.",
                Solution = """
                    var quest = new Quest();
                    quest.Title = "Rats in the cellar";
                    Report(quest);
                    quest.Complete();
                    Report(quest);

                    void Report(Quest entry)
                    {
                        string state = entry.IsComplete ? "done" : "not done";
                        Console.WriteLine($"{entry.Title}: {state}");
                    }

                    class Quest
                    {
                        public string Title { get; set; } = "";
                        public bool IsComplete { get; private set; }

                        public void Complete()
                        {
                            IsComplete = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log",
                Prompt = """
                    Write a `Quest` class with auto-properties `Id` and `Title` (strings that start empty), `Xp` (an `int`) and `IsComplete` (a `bool` only the class can change), plus a `Complete()` method. Make these three quests in an array: `Z01-Q001` Rats in the cellar (45 XP), `Z01-Q002` The miller's debt (60 XP) and `Z01-Q003` Wolves at the ford (75 XP). Complete the first and third, then print each quest and the XP earned from completed ones:

                    ```
                    Z01-Q001 Rats in the cellar: done
                    Z01-Q002 The miller's debt: not done
                    Z01-Q003 Wolves at the ford: done
                    XP earned: 120
                    ```
                    """,
                StarterCode = """
                    // Write the Quest class, make the three quests in an array,
                    // complete the first and third, then print each one and the XP earned.
                    """,
                ExpectedOutput = "Z01-Q001 Rats in the cellar: done\nZ01-Q002 The miller's debt: not done\nZ01-Q003 Wolves at the ford: done\nXP earned: 120",
                MustContain = ["{ get; private set; }"],
                MustNotContain = ["120"],
                Hint = "A small local function that creates a quest and sets its three properties saves repeating yourself. Then loop over the array, add up Xp for completed quests, and print the total after the loop.",
                Solution = """
                    Quest[] quests =
                    [
                        MakeQuest("Z01-Q001", "Rats in the cellar", 45),
                        MakeQuest("Z01-Q002", "The miller's debt", 60),
                        MakeQuest("Z01-Q003", "Wolves at the ford", 75),
                    ];

                    quests[0].Complete();
                    quests[2].Complete();

                    int xpEarned = 0;
                    foreach (var quest in quests)
                    {
                        string state = quest.IsComplete ? "done" : "not done";
                        Console.WriteLine($"{quest.Id} {quest.Title}: {state}");

                        if (quest.IsComplete)
                        {
                            xpEarned += quest.Xp;
                        }
                    }

                    Console.WriteLine($"XP earned: {xpEarned}");

                    Quest MakeQuest(string id, string title, int xp)
                    {
                        var created = new Quest();
                        created.Id = id;
                        created.Title = title;
                        created.Xp = xp;
                        return created;
                    }

                    class Quest
                    {
                        public string Id { get; set; } = "";
                        public string Title { get; set; } = "";
                        public int Xp { get; set; }
                        public bool IsComplete { get; private set; }

                        public void Complete()
                        {
                            IsComplete = true;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.3.d1",
                Prompt = "Should print `Torches: 6`. The compiler says **CS1002: ; expected** at the end of the property line.",
                BrokenCode = """
                    var pack = new Pack();
                    Console.WriteLine($"Torches: {pack.Torches}");

                    class Pack
                    {
                        public int Torches { get; set; } = 6
                    }
                    """,
                ExpectedOutput = "Torches: 6",
                Hint = "A property with braces normally needs no semicolon, but an initializer is different: it ends like a statement.",
                Solution = """
                    var pack = new Pack();
                    Console.WriteLine($"Torches: {pack.Torches}");

                    class Pack
                    {
                        public int Torches { get; set; } = 6;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.3.d2",
                Prompt = "Should print `Gold: 70`. The compiler says **CS0272: The property or indexer 'Merchant.Gold' cannot be used in this context because the set accessor is inaccessible**. Use the method the class gives you.",
                BrokenCode = """
                    var merchant = new Merchant();
                    merchant.Gold += 70;
                    Console.WriteLine($"Gold: {merchant.Gold}");

                    class Merchant
                    {
                        public int Gold { get; private set; }

                        public void Sell(int price)
                        {
                            Gold += price;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 70",
                Hint = "The private set is deliberate: merchants earn gold by selling. Which method adds to Gold from inside the class?",
                Solution = """
                    var merchant = new Merchant();
                    merchant.Sell(70);
                    Console.WriteLine($"Gold: {merchant.Gold}");

                    class Merchant
                    {
                        public int Gold { get; private set; }

                        public void Sell(int price)
                        {
                            Gold += price;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `public int Gold { get; set; }` give you?",
                null,
                ["A property with a hidden field the compiler makes for you", "A public field called Gold", "A property that can never change", "A method called Gold"],
                0,
                "With no accessor bodies, the compiler writes the field and the obvious get and set."),
            new QuizQuestion(
                "A new object has `public int Level { get; set; }` with no initializer. What does `Level` hold?",
                null,
                ["0", "1", "null", "Nothing: reading it is an error"],
                0,
                "Every number starts at 0 unless an initializer says otherwise."),
            new QuizQuestion(
                "Who can assign `public int Gold { get; private set; }`?",
                null,
                ["Only code inside the class", "Any code", "No code at all", "Only code in the same file"],
                0,
                "The getter is public, the setter private. Outside assignments are CS0272."),
            new QuizQuestion(
                "What's missing?",
                "public int Arrows { get; set; } = 20",
                ["A semicolon after 20", "A body for get", "The private keyword", "Brackets around 20"],
                0,
                "An initializer ends with a semicolon, or you get CS1002."),
            new QuizQuestion(
                "Why prefer an auto-property to a public field?",
                null,
                ["You can add rules later without changing callers, and give get and set different access", "Auto-properties use less memory", "Fields can't hold numbers", "Auto-properties can't be changed by mistake"],
                0,
                "Auto-properties are just as short to use, and they leave room to grow."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.3.c1", "What is an auto-property?", "A property written { get; set; } with no bodies: the compiler creates the hidden field and the accessors."),
            new RecapCard("2.2.3.c2", "How do you give an auto-property a starting value?", "Add an initializer after the braces, ending with a semicolon: public int Level { get; set; } = 1;"),
            new RecapCard("2.2.3.c3", "What does { get; private set; } mean?", "Anyone can read the property, but only code inside the class can assign it. Outside assignments are error CS0272."),
            new RecapCard("2.2.3.c4", "What does an auto-property hold if nothing sets it?", "Its type's default: 0 for numbers, false for bool and null for strings, which is why strings get = \"\"."),
        ],
    };

    private static LessonContent ReadOnlyAndInitOnly() => new()
    {
        LessonId = "2.2.4",
        Concept = """
            Some values should never change once an object exists: a quest's id, a monster's family, the level of a sword. If any code can change them, one day some code will. C# gives you several ways to lock a property, depending on who may set it and when.

            **Get-only: `{ get; }`.** An auto-property with no setter at all. Its initializer sets it (so can a constructor, which unit 2.3 teaches), and then nothing can:

            ```
            public string Family { get; } = "Beast";
            ```

            Any other assignment is **CS0200**: the property cannot be assigned to, because it is read only.

            **Init-only: `{ get; init; }`.** An **init accessor** is a setter that only works while the object is being created. The usual place to use it is an **object initializer**: a list of property assignments in braces straight after `new`.

            ```
            var staff = new Item { Name = "Ashwood Staff", Level = 15 };
            ```

            The braces set `Name` and `Level` as the object is made, with commas between them. Properties you leave out keep their starting values. Once the object is finished, it's locked: `staff.Level = 20;` is error **CS8852**, which says an init-only property can only be assigned in an object initializer, a constructor or another init accessor. Object initializers also work with ordinary `set` properties, and with target-typed `new()` (lesson 2.1.8): `Item staff = new() { Name = "Ashwood Staff" };`. Unit 2.3 covers them in more depth.

            **Private set: `{ get; private set; }`.** You met this in the last lesson. Outside code can't change it (CS0272), but the class's own methods can, at any time.

            **An analogy.** A blacksmith stamps the maker's mark on a sword while the steel is hot. That's `init`: easy while it's being made, then fixed for good. The sword's edge, on the other hand, changes with use, and only the whetstone, the class's own method, can restore it. That's `private set`.

            **Choosing:**

            - Set once, by whoever creates the object: `{ get; init; }`.
            - Fixed by the class itself: `{ get; }` with an initializer.
            - Changed later, but only by the class's rules: `{ get; private set; }`.
            - Changed by anyone: `{ get; set; }`.

            Start with the most locked-down option that works. It's easy to open a property up later, and hard to lock one down once code depends on changing it.

            **Read-only isn't the same as frozen.** A get-only property stops you replacing what it holds. If it holds an object, such as an array, that object can still change:

            ```
            public int[] Slots { get; } = new int[4];
            ```

            `bag.Slots = new int[8];` is CS0200, but `bag.Slots[0] = 7;` works, because it changes the array, not the property (lesson 1.15.5 explains why). Unit 2.4.6 shows how to make whole objects immutable.

            **Common errors:**

            - **CS0200**: assigning a get-only property after creation, even in an object initializer.
            - **CS8852**: assigning an init-only property after the object was created.
            - **CS0272**: assigning a `private set` property from outside the class.
            """,
        UnderTheHood = """
            **Get-only auto-properties.** The hidden field behind `{ get; }` is a **readonly** field, marked `initonly` in the compiled code. The compiler only lets code write to it while the object is being built: in initializers and constructors. There's no `set_` method at all, which is why even an object initializer can't reach it.

            **Init accessors.** An `init` accessor compiles to a method that looks just like a setter, `set_Level`, with one twist: its signature carries a marker type called `IsExternalInit` as a **required modifier**. A compiler that doesn't understand init accessors sees a required modifier it doesn't know and refuses to call the method, so older code can't sneak around the rule. A compiler that does understand it only allows the call while an object is being created.

            **What an object initializer becomes.** This line:

            ```
            var staff = new Item { Name = "Ashwood Staff", Level = 15 };
            ```

            compiles to roughly:

            ```
            var temp = new Item();
            temp.Name = "Ashwood Staff";
            temp.Level = 15;
            var staff = temp;
            ```

            The object is created and its own initializers run first. Then each setter or init accessor runs, in the order you wrote them, and only then is the finished object stored in `staff`. No code can see a half-built `staff`.

            **It's the compiler's rule.** The runtime doesn't track init rules; the C# compiler enforces them when it compiles your code. Code that uses reflection, a way of inspecting and changing objects while a program runs, can still get around them, but that's deliberately breaking the rules, and you won't need it for a long time.
            """,
        Examples =
        [
            new WorkedExample(
                "Making items with object initializers",
                """
                var staff = new Item { Name = "Ashwood Staff", Level = 15, Rarity = "Rare" };
                var cloak = new Item { Name = "Moth-grey Cloak", Level = 12 };

                Console.WriteLine($"{staff.Name}: level {staff.Level}, {staff.Rarity}");
                Console.WriteLine($"{cloak.Name}: level {cloak.Level}, {cloak.Rarity}");

                class Item
                {
                    public string Name { get; init; } = "";
                    public int Level { get; init; } = 1;
                    public string Rarity { get; init; } = "Common";
                }
                """,
                """
                This prints `Ashwood Staff: level 15, Rare` and `Moth-grey Cloak: level 12, Common`.

                - Each `new Item { ... }` creates an item and sets the listed properties in one statement.
                - The cloak doesn't mention `Rarity`, so it keeps its starting value, `Common`.
                - After these two lines, neither item can change: they're finished.

                Try adding `staff.Level = 20;` at the end and read the CS8852 error.
                """),
            new WorkedExample(
                "Three kinds of locked",
                """
                var wolf = new Monster { Name = "Grey Wolf" };
                wolf.TakeHit(12);
                wolf.TakeHit(9);

                Console.WriteLine($"{wolf.Name} ({wolf.Family}): {wolf.Health} health");

                class Monster
                {
                    public string Family { get; } = "Beast";
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeHit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                    }
                }
                """,
                """
                This prints `Grey Wolf (Beast): 19 health`.

                - `Family` is get-only: every monster of this class is a beast, and nobody can say otherwise, not even in an object initializer.
                - `Name` is init-only: whoever creates the monster chooses it, once.
                - `Health` changes during the fight, but only through `TakeHit`, which keeps it at 0 or above. 40 - 12 - 9 is 19.

                Try adding `Family = "Undead"` to the object initializer and read the CS0200 error.
                """),
            new WorkedExample(
                "Read-only property, changeable contents",
                """
                var belt = new Belt();
                belt.Potions[0] = 3;
                belt.Potions[2] = 1;

                int total = 0;
                foreach (int count in belt.Potions)
                {
                    total += count;
                }

                Console.WriteLine($"Potions on the belt: {total}");

                class Belt
                {
                    public int[] Potions { get; } = new int[4];
                }
                """,
                """
                This prints `Potions on the belt: 4`.

                `Potions` is get-only, so the belt always has the same array. But the array itself can still change: `belt.Potions[0] = 3;` reads the property, gets the array, and changes one of its slots.

                So read-only means "you can't swap this for another one", not "nothing inside can change". Try `belt.Potions = new int[8];` and you'll get CS0200.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quest = new Quest { Id = "Z02-Q004" };
                Console.WriteLine(quest.Id);

                class Quest
                {
                    public string Id { get; } = "";
                }
                """,
                "What happens?",
                ["Error CS0200: Id is read only, even in an object initializer", "It prints Z02-Q004", "It prints an empty line", "Error CS8852"],
                0,
                "A get-only property has no setter or init accessor for the object initializer to call. Only its own initializer or a constructor can set it."),
            new PredictQuestion(
                """
                var potion = new Item { Name = "Minor Potion" };
                potion.Name = "Major Potion";
                Console.WriteLine(potion.Name);

                class Item
                {
                    public string Name { get; init; } = "";
                }
                """,
                "What happens?",
                ["Error CS8852: Name can only be set while the object is created", "It prints Major Potion", "It prints Minor Potion", "Error CS0272"],
                0,
                "The object initializer is allowed to set Name. The next line runs after the object is finished, so the compiler refuses it."),
            new PredictQuestion(
                """
                var torch = new Torch { Fuel = 5, Name = "Pitch torch" };
                Console.WriteLine($"{torch.Name}: {torch.Fuel}");

                class Torch
                {
                    public string Name { get; init; } = "Torch";
                    public int Fuel { get; init; } = 10;
                }
                """,
                "What does this print?",
                ["Pitch torch: 5", "Torch: 10", "Pitch torch: 10", "Torch: 5"],
                0,
                "The class's own initializers run first, then the object initializer replaces both values. The order inside the braces doesn't matter here."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it with an initializer",
                Prompt = "The program creates an item and then tries to set its init-only properties, which is error **CS8852**. Set `Name` and `Level` in an object initializer instead, so it prints `Ashwood Staff, level 15`.",
                StarterCode = """
                    var staff = new Item();
                    staff.Name = "Ashwood Staff";
                    staff.Level = 15;
                    Console.WriteLine($"{staff.Name}, level {staff.Level}");

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                    }
                    """,
                ExpectedOutput = "Ashwood Staff, level 15",
                MustNotContain = ["staff.Name =", "staff.Level ="],
                Hint = "Put the two assignments inside braces after new Item, separated by a comma: new Item { Name = ..., Level = ... }",
                Solution = """
                    var staff = new Item { Name = "Ashwood Staff", Level = 15 };
                    Console.WriteLine($"{staff.Name}, level {staff.Level}");

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Lock it with init",
                Prompt = "A monster's name and family are chosen when it's created and should never change. Change both properties from `set` to `init`. The output stays `Grey Wolf (Beast)`.",
                StarterCode = """
                    var wolf = new Monster { Name = "Grey Wolf", Family = "Beast" };
                    Console.WriteLine($"{wolf.Name} ({wolf.Family})");

                    class Monster
                    {
                        public string Name { get; set; } = "";
                        public string Family { get; set; } = "";
                    }
                    """,
                ExpectedOutput = "Grey Wolf (Beast)",
                MustContain = ["public string Name { get; init; }", "public string Family { get; init; }"],
                MustNotContain = ["set;"],
                Hint = "Swap the word set for init in both properties. The object initializer keeps working, because that's exactly where init is allowed.",
                Solution = """
                    var wolf = new Monster { Name = "Grey Wolf", Family = "Beast" };
                    Console.WriteLine($"{wolf.Name} ({wolf.Family})");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string Family { get; init; } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Fixed by the class",
                Prompt = "Every goblin has a `MaxHealth` of 35, and nobody should be able to change it. Make `MaxHealth` a get-only auto-property with the initializer `= 35`, and delete the line that changes it. It should print `Goblin: 35 max health`.",
                StarterCode = """
                    var goblin = new Goblin();
                    goblin.MaxHealth = 999;
                    Console.WriteLine($"Goblin: {goblin.MaxHealth} max health");

                    class Goblin
                    {
                        public int MaxHealth { get; set; } = 35;
                    }
                    """,
                ExpectedOutput = "Goblin: 35 max health",
                MustContain = ["public int MaxHealth { get; } = 35;"],
                Hint = "Remove set; from the braces. The line that assigns 999 then becomes CS0200, so delete it.",
                Solution = """
                    var goblin = new Goblin();
                    Console.WriteLine($"Goblin: {goblin.MaxHealth} max health");

                    class Goblin
                    {
                        public int MaxHealth { get; } = 35;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Target-typed and initialized",
                Prompt = "Create the potion with `Potion potion = new() { ... };`, setting `Name` to `Minor Healing Draught` and `Heals` to 30. It should print `Minor Healing Draught heals 30`.",
                StarterCode = """
                    // Create potion here.
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}");

                    class Potion
                    {
                        public string Name { get; init; } = "";
                        public int Heals { get; init; }
                    }
                    """,
                ExpectedOutput = "Minor Healing Draught heals 30",
                MustContain = ["new()"],
                MustNotContain = ["heals 30"],
                Hint = "The type goes on the left, so new() knows what to create. The object initializer follows new() as usual.",
                Solution = """
                    Potion potion = new() { Name = "Minor Healing Draught", Heals = 30 };
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}");

                    class Potion
                    {
                        public string Name { get; init; } = "";
                        public int Heals { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Read-only, but not frozen",
                Prompt = "The pack's `Slots` property is get-only, but the array inside can change. Put `Rope` in slot 0 and `Lantern` in slot 1 by changing the array, then print every slot with a `foreach`. It should print `Rope`, `Lantern` and `-`.",
                StarterCode = """
                    var pack = new Pack();
                    // Fill slots 0 and 1, then print every slot.

                    class Pack
                    {
                        public string[] Slots { get; } = ["-", "-", "-"];
                    }
                    """,
                ExpectedOutput = "Rope\nLantern\n-",
                MustContain = ["pack.Slots[0] = \"Rope\";", "foreach"],
                Hint = "pack.Slots gives you the array, and [0] picks a slot in it, so pack.Slots[0] = \"Rope\"; changes the array, not the property.",
                Solution = """
                    var pack = new Pack();
                    pack.Slots[0] = "Rope";
                    pack.Slots[1] = "Lantern";

                    foreach (string slot in pack.Slots)
                    {
                        Console.WriteLine(slot);
                    }

                    class Pack
                    {
                        public string[] Slots { get; } = ["-", "-", "-"];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Pick the right lock",
                Prompt = "Give each property the right accessors. `Name` is chosen once, when the hero is created (`init`). `Race` is always `Human` in this starting zone (get-only, with an initializer). `Xp` changes only through `GainXp` (`private set`). The output stays `Maren, Human, 95 XP`.",
                StarterCode = """
                    var hero = new Hero { Name = "Maren" };
                    hero.GainXp(40);
                    hero.GainXp(55);
                    Console.WriteLine($"{hero.Name}, {hero.Race}, {hero.Xp} XP");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public string Race { get; set; } = "Human";
                        public int Xp { get; set; }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Maren, Human, 95 XP",
                MustContain = ["public string Name { get; init; }", "public string Race { get; } = \"Human\";", "public int Xp { get; private set; }"],
                Hint = "Only the accessors change: { get; init; }, { get; } and { get; private set; }. The rest of the program keeps compiling, because it only does what each lock allows.",
                Solution = """
                    var hero = new Hero { Name = "Maren" };
                    hero.GainXp(40);
                    hero.GainXp(55);
                    Console.WriteLine($"{hero.Name}, {hero.Race}, {hero.Xp} XP");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Race { get; } = "Human";
                        public int Xp { get; private set; }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Which blade is better?",
                Prompt = "Create two weapons with object initializers: `Notched Cleaver` at level 6 and `Ember Fang` at level 9. Then compare their levels to pick the better one, and print its name followed by ` is the upgrade`. Don't type the winner's name into the output yourself.",
                StarterCode = """
                    // Create the two weapons, pick the higher level one, and print it.

                    class Weapon
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                    }
                    """,
                ExpectedOutput = "Ember Fang is the upgrade",
                MustContain = ["Level = 6", "Level = 9"],
                MustNotContain = ["\"Ember Fang is", "Fang is the"],
                Hint = "Store the winner in a variable with the conditional operator: Weapon better = fang.Level > cleaver.Level ? fang : cleaver; then print better.Name.",
                Solution = """
                    var cleaver = new Weapon { Name = "Notched Cleaver", Level = 6 };
                    var fang = new Weapon { Name = "Ember Fang", Level = 9 };

                    Weapon better = fang.Level > cleaver.Level ? fang : cleaver;
                    Console.WriteLine($"{better.Name} is the upgrade");

                    class Weapon
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An item's budget",
                Prompt = """
                    In Emberfall, an item's stat budget is its level × its rarity's multiplier × its slot's weight, rounded down. Write a `Gear` class with init-only properties `Name` (string), `Level` (int), `RarityMultiplier` and `SlotWeight` (both `decimal`, so the maths is exact), and a method `Budget()` that returns the budget as an `int`. Create these two items with object initializers:

                    - `Ashwood Staff`: level 15, multiplier 1.8 (rare), weight 1.6 (weapon)
                    - `Tanner's Gloves`: level 14, multiplier 1.35 (uncommon), weight 0.8 (hands)

                    Then print:

                    ```
                    Ashwood Staff: 43 to spend
                    Tanner's Gloves: 15 to spend
                    ```
                    """,
                StarterCode = """
                    // Write the Gear class, create the two items, then print their budgets.
                    """,
                ExpectedOutput = "Ashwood Staff: 43 to spend\nTanner's Gloves: 15 to spend",
                MustContain = ["{ get; init; }", "decimal"],
                MustNotContain = ["43", "15 to"],
                Hint = "decimal literals end in m, like 1.8m. Level * RarityMultiplier * SlotWeight is a decimal, and casting it with (int) drops the part after the point, which rounds down.",
                Solution = """
                    var staff = new Gear
                    {
                        Name = "Ashwood Staff",
                        Level = 15,
                        RarityMultiplier = 1.8m,
                        SlotWeight = 1.6m,
                    };

                    var gloves = new Gear
                    {
                        Name = "Tanner's Gloves",
                        Level = 14,
                        RarityMultiplier = 1.35m,
                        SlotWeight = 0.8m,
                    };

                    Console.WriteLine($"{staff.Name}: {staff.Budget()} to spend");
                    Console.WriteLine($"{gloves.Name}: {gloves.Budget()} to spend");

                    class Gear
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                        public decimal RarityMultiplier { get; init; } = 1.0m;
                        public decimal SlotWeight { get; init; } = 1.0m;

                        public int Budget()
                        {
                            return (int)(Level * RarityMultiplier * SlotWeight);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.4.d1",
                Prompt = "Should print `Z03-Q011: The silent bell`. The compiler says **CS8852: Init-only property or indexer 'Quest.Title' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor**.",
                BrokenCode = """
                    var quest = new Quest { Id = "Z03-Q011" };
                    quest.Title = "The silent bell";
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public string Id { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Z03-Q011: The silent bell",
                Hint = "The title is set one line too late. Move it into the braces with the Id.",
                Solution = """
                    var quest = new Quest { Id = "Z03-Q011", Title = "The silent bell" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public string Id { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.4.d2",
                Prompt = "Should print `Ember Wyrm (Dragon)`. The compiler says **CS0200: Property or indexer 'Monster.Family' cannot be assigned to -- it is read only**. Each monster's family should be chosen when it's created.",
                BrokenCode = """
                    var wyrm = new Monster { Name = "Ember Wyrm", Family = "Dragon" };
                    Console.WriteLine($"{wyrm.Name} ({wyrm.Family})");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string Family { get; } = "";
                    }
                    """,
                ExpectedOutput = "Ember Wyrm (Dragon)",
                Hint = "A get-only property can't be set by an object initializer. Which accessor allows setting a value only while the object is created?",
                Solution = """
                    var wyrm = new Monster { Name = "Ember Wyrm", Family = "Dragon" };
                    Console.WriteLine($"{wyrm.Name} ({wyrm.Family})");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string Family { get; init; } = "";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When can an `init` accessor run?",
                null,
                ["Only while the object is being created, such as in an object initializer", "Any time, from anywhere", "Only inside the class's own methods", "Never: init properties always keep their starting value"],
                0,
                "init is a setter that only works during creation. Afterwards, assigning is CS8852."),
            new QuizQuestion(
                "What does this line do?",
                "var tonic = new Item { Name = \"Tonic\", Price = 4 };",
                ["Creates an Item and sets Name and Price before storing it in tonic", "Creates two objects", "Calls a method called Item", "Sets Name and Price on every Item"],
                0,
                "An object initializer sets properties on the new object as part of creating it."),
            new QuizQuestion(
                "Which property can only be set by its own initializer or a constructor?",
                null,
                ["public int Max { get; } = 10;", "public int Max { get; set; }", "public int Max { get; init; }", "public int Max { get; private set; }"],
                0,
                "A get-only property has no setter at all, so not even an object initializer can set it."),
            new QuizQuestion(
                "A bag has `public int[] Slots { get; } = new int[3];`. Which line compiles?",
                null,
                ["bag.Slots[0] = 5;", "bag.Slots = new int[3];", "bag.Slots = new int[5];", "bag.Slots = bag.Slots;"],
                0,
                "You can't replace the array, but you can change what's inside it."),
            new QuizQuestion(
                "A hero's gold changes as they loot, but only through the class's methods. Which accessors fit?",
                null,
                ["{ get; private set; }", "{ get; init; }", "{ get; }", "{ get; set; }"],
                0,
                "It changes after creation, so it can't be init or get-only, and outsiders mustn't change it, so the setter is private."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.4.c1", "What's the difference between { get; } and { get; init; }?", "Get-only can only be set by its initializer or a constructor. Init-only can also be set in an object initializer while the object is created."),
            new RecapCard("2.2.4.c2", "What is an object initializer?", "Braces after new that set properties as the object is made: new Item { Name = \"Staff\", Level = 15 }"),
            new RecapCard("2.2.4.c3", "What does CS8852 mean?", "An init-only property was assigned after the object was created. Set it in the object initializer instead."),
            new RecapCard("2.2.4.c4", "Does a get-only array property stop the array's contents changing?", "No. You can't replace the array, but you can still change its elements."),
        ],
    };

    private static LessonContent TheFieldKeyword() => new()
    {
        LessonId = "2.2.5",
        Concept = """
            Often only one accessor needs any logic. Health should never go below zero, but reading it is plain. Before C# 14, that one rule meant writing everything by hand: a private field, a getter that returns it, and a setter that checks the value. C# 14, which comes with .NET 10, adds a shortcut: the **field keyword**.

            ```
            public int Health
            {
                get;
                set => field = Math.Max(0, value);
            }
            ```

            Inside a property's accessors, `field` means "this property's hidden backing field". The compiler creates that field for you, exactly as it does for an auto-property. Here `get;` stays automatic, and only `set` has a body. Properties like this are called **field-backed properties**.

            **An analogy.** An auto-property is a locker with a standard lock. A full property means building your own locker from planks. The field keyword keeps the standard locker and just fits a better lock.

            **What you can do with it:**

            - Give one accessor a body and leave the other automatic: `get;` with `set => ...`, or `get => ...` with `set;`.
            - Use it in `init`: `init => field = value.Trim();` tidies a name once, when the object is made.
            - Give both accessors bodies that use `field`, when both need logic.
            - Add an initializer after the braces, like any auto-property: `{ get; set => field = Math.Max(0, value); } = 100;`
            - Put the property on one line when it's short, as in that last bullet.

            **One catch: initializers skip your setter.** An initializer stores its value straight into the backing field, without calling `set`. So a starting value has to be valid on its own: `= -5` would store -5, and no check would run.

            **When to use it.** Reach for `field` when a property needs a small rule. Keep an explicit private field when other members also need the stored value directly, or when two properties share one piece of data. A property is still the only way into its backing field: methods in the class go through the property, so its rule always applies.

            **`field` only means something inside accessors.** In a method, `field` is just an ordinary name, so using it there gives **CS0103: The name 'field' does not exist in the current context**. Use the property instead. If an older class has a member that's actually called `field`, write `this.field` or `@field` inside an accessor to reach it, because plain `field` there now means the backing field.

            **What older code looks like.** You'll still meet plenty of code from before C# 14, with a private `_health` field and a full property around it. It means the same thing. `field` just saves you writing, naming and guarding the field yourself.

            **Common errors:**

            - **CS0103**: `field` used outside a property accessor.
            - A setter like `set => Math.Max(0, value);` compiles but never stores anything. It works out a value and throws it away, so remember `field =`.
            """,
        UnderTheHood = """
            The compiler treats a property as field-backed when any accessor is automatic (`get;`, `set;` or `init;`) or any accessor body uses `field`. For such a property it creates one hidden field, just like an auto-property's, and every `field` in the accessors becomes a read or write of that field. The compiled code is the same as if you'd written the private field and the full property yourself.

            **Why initializers skip the setter.** Initializers run very early in object creation: before any constructor code, and even before a base class's constructor (unit 2.6). Calling an instance method, such as a setter, that early isn't allowed, so the compiler stores the starting value directly in the backing field. Auto-properties have always worked this way, and field-backed properties follow the same rule.

            **How `field` became a keyword without breaking old code.** Adding a keyword can break programs that already use the word as a name. To keep the damage small, `field` is a **contextual keyword**: it's only special inside property accessors, and everywhere else it's an ordinary name, like `value`. The feature was available as a preview in C# 13 and became a full part of the language in C# 14.

            **Nullability.** The hidden field has the property's type. A `string` property that uses `field` still needs a starting value, or `required` (lesson 2.2.7), or it gets warning CS8618, the same as an auto-property.
            """,
        Examples =
        [
            new WorkedExample(
                "One rule, no hand-written field",
                """
                var hero = new Hero();
                hero.Health -= 30;
                Console.WriteLine($"Health: {hero.Health}");

                hero.Health -= 500;
                Console.WriteLine($"Health: {hero.Health}");

                class Hero
                {
                    public int Health
                    {
                        get;
                        set => field = Math.Max(0, value);
                    } = 100;
                }
                """,
                """
                This prints `Health: 70`, then `Health: 0`.

                - `get;` is automatic: it returns the backing field.
                - `set` stores `Math.Max(0, value)` in `field`, so 70 - 500 becomes 0.
                - `= 100` after the braces is the initializer. It fills the backing field before anything else happens.

                Compare this with lesson 2.2.1's version: same behaviour, no `_health` to declare or name. Try deleting `field = ` from the setter and predict what happens to health.
                """),
            new WorkedExample(
                "Tidy once, with init",
                """
                var sable = new Companion { Name = "   Sable ", Role = "scout" };
                Console.WriteLine($"[{sable.Name}] the {sable.Role}");

                class Companion
                {
                    public string Name { get; init => field = value.Trim(); } = "";
                    public string Role { get; init; } = "";
                }
                """,
                """
                This prints `[Sable] the scout`.

                `Name`'s init accessor trims the value before storing it, so stray spaces typed on a creation screen never reach the rest of the game. `Role` is a plain init-only auto-property.

                The whole property fits on one line, which is the usual style when an accessor is this short. The `= ""` initializer keeps the compiler happy that `Name` is never null.
                """),
            new WorkedExample(
                "The initializer doesn't go through the setter",
                """
                var mage = new Mage();
                Console.WriteLine($"Starting mana: {mage.Mana}");

                mage.Mana = -5;
                Console.WriteLine($"After setting -5: {mage.Mana}");

                class Mage
                {
                    public int Mana { get; set => field = Math.Max(0, value); } = -5;
                }
                """,
                """
                This prints `Starting mana: -5`, then `After setting -5: 0`.

                1. The initializer `= -5` stores -5 straight into the backing field. The setter never runs, so its check never runs either.
                2. `mage.Mana = -5;` goes through the setter, which turns -5 into 0.

                The lesson: a starting value must already obey the property's rules. Here it's an obvious typo, but in a big class it's easy to miss. Change the initializer to `= 30` and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Stamina -= 25;
                hero.Stamina -= 25;
                Console.WriteLine(hero.Stamina);

                class Hero
                {
                    public int Stamina { get; set => field = Math.Max(0, value); } = 40;
                }
                """,
                "What does this print?",
                ["0", "-10", "15", "40"],
                0,
                "40 - 25 is 15. Then 15 - 25 is -10, which the setter turns into 0."),
            new PredictQuestion(
                """
                var shield = new Shield();
                Console.WriteLine(shield.Durability);

                class Shield
                {
                    public int Durability { get; set => field = Math.Min(100, value); } = 150;
                }
                """,
                "What does this print?",
                ["150", "100", "0", "An error, because 150 breaks the rule"],
                0,
                "The initializer stores 150 directly in the backing field. The setter, with its Math.Min, never runs."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Rest();
                Console.WriteLine(hero.Energy);

                class Hero
                {
                    public int Energy { get; set => field = Math.Min(10, value); }

                    public void Rest()
                    {
                        field = 10;
                    }
                }
                """,
                "What happens?",
                ["Error CS0103: field doesn't exist inside a method", "It prints 10", "It prints 0", "Error CS0200: Energy is read only"],
                0,
                "field only means the backing field inside the property's own accessors. Rest should write Energy = 10; instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Drop the hand-written field",
                Prompt = "Rewrite `Health` with the field keyword: delete `_health`, make `get` automatic, give it the setter `set => field = Math.Max(0, value);`, and an initializer of 100. The output stays `Health: 0`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 140;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Max(0, value);
                        }
                    }
                    """,
                ExpectedOutput = "Health: 0",
                MustContain = ["field = Math.Max(0, value)", "= 100;"],
                MustNotContain = ["_health"],
                Hint = "The whole class can become one line: public int Health { get; set => field = Math.Max(0, value); } = 100;",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 140;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; set => field = Math.Max(0, value); } = 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Trim the name",
                Prompt = "Make `Name` trim stray spaces when it's set, with `init => field = value.Trim();`. It should print `[Odalys]`.",
                StarterCode = """
                    var hero = new Hero { Name = "  Odalys   " };
                    Console.WriteLine($"[{hero.Name}]");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "[Odalys]",
                MustContain = ["field = value.Trim()"],
                Hint = "Keep get; automatic and replace init; with init => field = value.Trim(); The initializer = \"\" stays.",
                Solution = """
                    var hero = new Hero { Name = "  Odalys   " };
                    Console.WriteLine($"[{hero.Name}]");

                    class Hero
                    {
                        public string Name { get; init => field = value.Trim(); } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Loyalty between 0 and 100",
                Prompt = "Give `Loyalty` a setter that stores `Math.Clamp(value, 0, 100)` in `field`. It should print `Loyalty: 100` and then `Loyalty: 0`.",
                StarterCode = """
                    var companion = new Companion();
                    companion.Loyalty += 45;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");
                    companion.Loyalty -= 130;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    class Companion
                    {
                        public int Loyalty { get; set; } = 70;
                    }
                    """,
                ExpectedOutput = "Loyalty: 100\nLoyalty: 0",
                MustContain = ["field = Math.Clamp(value, 0, 100)"],
                Hint = "70 + 45 is 115, which should become 100. Replace set; with set => field = ...; and keep the initializer.",
                Solution = """
                    var companion = new Companion();
                    companion.Loyalty += 45;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");
                    companion.Loyalty -= 130;
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    class Companion
                    {
                        public int Loyalty { get; set => field = Math.Clamp(value, 0, 100); } = 70;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Upper-case ids",
                Prompt = "Quest ids are always upper case. Make `Id`'s init accessor store `value.ToUpper()` in `field`. It should print `Z04-Q012`.",
                StarterCode = """
                    var quest = new Quest { Id = "z04-q012" };
                    Console.WriteLine(quest.Id);

                    class Quest
                    {
                        public string Id { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Z04-Q012",
                MustContain = ["field = value.ToUpper()"],
                MustNotContain = ["Z04-Q012"],
                Hint = "init => field = value.ToUpper(); runs once, as the object initializer sets Id.",
                Solution = """
                    var quest = new Quest { Id = "z04-q012" };
                    Console.WriteLine(quest.Id);

                    class Quest
                    {
                        public string Id { get; init => field = value.ToUpper(); } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Log every change",
                Prompt = "Give `Xp` a block-bodied setter that prints `XP `, the old value, ` -> ` and the new value, then stores the new value in `field`. Keep `get` automatic. It should print `XP 0 -> 45` and `XP 45 -> 105`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Xp += 45;
                    hero.Xp += 60;

                    class Hero
                    {
                        public int Xp { get; set; }
                    }
                    """,
                ExpectedOutput = "XP 0 -> 45\nXP 45 -> 105",
                MustContain = ["{field}", "field = value;"],
                Hint = "Inside set, field still holds the old value until you assign it, so print first and store second.",
                Solution = """
                    var hero = new Hero();
                    hero.Xp += 45;
                    hero.Xp += 60;

                    class Hero
                    {
                        public int Xp
                        {
                            get;
                            set
                            {
                                Console.WriteLine($"XP {field} -> {value}");
                                field = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A mount's hunger",
                Prompt = "A mount's `Hunger` runs from 0 (fed) to 10 (starving). Give it a field-backed setter that clamps to that range, keeping its starting value of 4. Don't change anything else. It should print `Hunger: 0` after feeding and `Hunger: 9` after three rides.",
                StarterCode = """
                    var mount = new Mount();
                    mount.Feed();
                    Console.WriteLine($"Hunger: {mount.Hunger}");
                    mount.Ride();
                    mount.Ride();
                    mount.Ride();
                    Console.WriteLine($"Hunger: {mount.Hunger}");

                    class Mount
                    {
                        public int Hunger { get; set; } = 4;

                        public void Feed()
                        {
                            Hunger -= 6;
                        }

                        public void Ride()
                        {
                            Hunger += 3;
                        }
                    }
                    """,
                ExpectedOutput = "Hunger: 0\nHunger: 9",
                MustContain = ["field = Math.Clamp(value, 0, 10)"],
                Hint = "Feed and Ride already go through the property, so one rule in the setter covers both.",
                Solution = """
                    var mount = new Mount();
                    mount.Feed();
                    Console.WriteLine($"Hunger: {mount.Hunger}");
                    mount.Ride();
                    mount.Ride();
                    mount.Ride();
                    Console.WriteLine($"Hunger: {mount.Hunger}");

                    class Mount
                    {
                        public int Hunger { get; set => field = Math.Clamp(value, 0, 10); } = 4;

                        public void Feed()
                        {
                            Hunger -= 6;
                        }

                        public void Ride()
                        {
                            Hunger += 3;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A getter with a fallback",
                Prompt = "A hero with no title should show as `Wanderer`. Give `Title` an automatic `set;` and a getter that returns `Wanderer` when `field` is empty, and `field` otherwise. It should print `Wanderer` and then `Warden of the Ford`.",
                StarterCode = """
                    var hero = new Hero();
                    Console.WriteLine(hero.Title);
                    hero.Title = "Warden of the Ford";
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Title { get; set; } = "";
                    }
                    """,
                ExpectedOutput = "Wanderer\nWarden of the Ford",
                MustContain = ["get => field"],
                Hint = "Use the conditional operator in the getter: get => field.Length == 0 ? \"Wanderer\" : field; and leave set; automatic.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine(hero.Title);
                    hero.Title = "Warden of the Ford";
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Title
                        {
                            get => field.Length == 0 ? "Wanderer" : field;
                            set;
                        } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Wear and repair",
                Prompt = """
                    Finish `Weapon`. `Durability` must stay between 0 and `MaxDurability`: give it an automatic `get` and a private, field-backed setter that clamps, starting at 40. `Strike()` lowers durability by 15, `Repair()` sets it back to `MaxDurability`, and a get-only property `IsBroken` is `true` when durability is 0. Don't change the top of the program. It should print:

                    ```
                    25 (broken: False)
                    0 (broken: True)
                    40 (broken: False)
                    ```
                    """,
                StarterCode = """
                    var axe = new Weapon();
                    axe.Strike();
                    Report(axe);
                    axe.Strike();
                    axe.Strike();
                    Report(axe);
                    axe.Repair();
                    Report(axe);

                    void Report(Weapon weapon)
                    {
                        Console.WriteLine($"{weapon.Durability} (broken: {weapon.IsBroken})");
                    }

                    class Weapon
                    {
                        public int MaxDurability { get; init; } = 40;
                        public int Durability { get; set; } = 40;

                        // Add IsBroken, Strike and Repair.
                    }
                    """,
                ExpectedOutput = "25 (broken: False)\n0 (broken: True)\n40 (broken: False)",
                MustContain = ["private set => field = Math.Clamp("],
                Hint = "The setter is private set => field = Math.Clamp(value, 0, MaxDurability); Strike and Repair go through Durability, so the clamp applies to both. 10 - 15 would be -5, which becomes 0.",
                Solution = """
                    var axe = new Weapon();
                    axe.Strike();
                    Report(axe);
                    axe.Strike();
                    axe.Strike();
                    Report(axe);
                    axe.Repair();
                    Report(axe);

                    void Report(Weapon weapon)
                    {
                        Console.WriteLine($"{weapon.Durability} (broken: {weapon.IsBroken})");
                    }

                    class Weapon
                    {
                        public int MaxDurability { get; init; } = 40;

                        public int Durability
                        {
                            get;
                            private set => field = Math.Clamp(value, 0, MaxDurability);
                        } = 40;

                        public bool IsBroken => Durability == 0;

                        public void Strike()
                        {
                            Durability -= 15;
                        }

                        public void Repair()
                        {
                            Durability = MaxDurability;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.5.d1",
                Prompt = "Should print `Energy: 10`. The compiler says **CS0103: The name 'field' does not exist in the current context**.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Energy = 3;
                    hero.Rest();
                    Console.WriteLine($"Energy: {hero.Energy}");

                    class Hero
                    {
                        public int Energy { get; set => field = Math.Clamp(value, 0, 10); }

                        public void Rest()
                        {
                            field = 10;
                        }
                    }
                    """,
                ExpectedOutput = "Energy: 10",
                Hint = "field only exists inside Energy's own accessors. From a method, go through the property.",
                Solution = """
                    var hero = new Hero();
                    hero.Energy = 3;
                    hero.Rest();
                    Console.WriteLine($"Energy: {hero.Energy}");

                    class Hero
                    {
                        public int Energy { get; set => field = Math.Clamp(value, 0, 10); }

                        public void Rest()
                        {
                            Energy = 10;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.5.d2",
                Prompt = "The goblin's hit should leave the hero on `Health: 70`, but health stays at 100. There's no error: the setter runs every time. Look at what it does with its result.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health -= 30;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; set => Math.Max(0, value); } = 100;
                    }
                    """,
                ExpectedOutput = "Health: 70",
                Hint = "Math.Max works out an answer, but nothing stores it. Where should the answer go?",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 30;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; set => field = Math.Max(0, value); } = 100;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside a property accessor, what does `field` mean?",
                null,
                ["The property's hidden backing field, made by the compiler", "Any field in the class", "The new value being assigned", "The value the property had when the object was created"],
                0,
                "field is the storage behind this one property. value is still the new value in set and init."),
            new QuizQuestion(
                "When is the field keyword a good choice?",
                null,
                ["When a property needs a small rule in one accessor and the other can stay automatic", "When a property should be read-only", "When two properties need to share one value", "When you want the property to be faster"],
                0,
                "It's for adding logic without writing the field yourself. Shared data still wants an explicit private field."),
            new QuizQuestion(
                "What does `new Bag().Weight` give?",
                "class Bag\n{\n    public int Weight { get; set => field = Math.Max(0, value); } = -3;\n}",
                ["-3", "0", "3", "An error"],
                0,
                "The initializer stores -3 straight into the backing field, without running the setter."),
            new QuizQuestion(
                "Where can you write `field` to mean the backing field?",
                null,
                ["Only inside a property's get, set or init accessor", "Anywhere in the class", "Only in methods", "Only in object initializers"],
                0,
                "Outside accessors, field is an ordinary name, so the compiler reports CS0103."),
            new QuizQuestion(
                "What's wrong with this property?",
                "public int Gold { get; set => Math.Max(0, value); }",
                ["The setter works out a value but never stores it in field", "get; must have a body", "Math.Max can't take value", "Gold needs an initializer"],
                0,
                "It compiles, because calling a method is a valid statement, but the result is thrown away. Write set => field = Math.Max(0, value);"),
        ],
        RecapCards =
        [
            new RecapCard("2.2.5.c1", "What does the field keyword do?", "Inside a property's accessors, field is the hidden backing field, so you can add logic to an accessor without declaring a private field yourself."),
            new RecapCard("2.2.5.c2", "Write a property whose setter never goes below zero, using field.", "public int Health { get; set => field = Math.Max(0, value); }"),
            new RecapCard("2.2.5.c3", "Does a property's initializer run its setter?", "No. It stores the value straight into the backing field, so the starting value must already obey the rules."),
        ],
    };

    private static LessonContent ComputedProperties() => new()
    {
        LessonId = "2.2.6",
        Concept = """
            Some values don't need storing at all, because they can be worked out from values you already have. A hero's maximum health comes from their level and Vigour. Whether a monster is alive comes from its health. A **computed property** works its value out every time it's read:

            ```
            class Hero
            {
                public int Level { get; set; } = 1;
                public int Vigour { get; set; } = 5;

                public int MaxHealth => 50 + Level * 14 + Vigour * 10;
            }
            ```

            There's no field behind `MaxHealth`. Each read runs the formula with the current `Level` and `Vigour`, so the answer is never out of date. Level up, and `MaxHealth` is right straight away, because there's nothing to remember to update.

            **An analogy.** A stored value is a number written on your character sheet in pen: when your level changes, someone has to cross it out and write it again. A computed property is a formula printed on the sheet instead, so the answer is always current.

            **Shapes of computed property.** Use `=>` for a single expression, or a `get` block when you need statements:

            ```
            public bool IsAlive => Health > 0;

            public string Condition
            {
                get
                {
                    if (Health * 100 >= MaxHealth * 75)
                    {
                        return "unhurt";
                    }

                    return Health > 0 ? "wounded" : "fallen";
                }
            }
            ```

            Computed properties can use fields, other properties and methods, including other computed properties.

            **`=>` is not `=`.** These look alike, and behave very differently:

            - `public int Max => Level * 10;` is a computed property. It runs every time it's read.
            - `public int Max { get; } = 10;` stores a value once, when the object is created.
            - `public int Max = Level * 10;` is a field. A field's initializer can't read other members of the object, so this is error **CS0236**: a field initializer cannot reference the non-static field, method, or property 'Level'.

            **Property or method?** Make it a computed property when the value is cheap to work out, has no side effects, and gives the same answer every time until something changes. It should feel like reading data. Make it a method when the work is slow, changes something, needs parameters, or gives a new answer on every call. `hero.IsAlive` is a property; `hero.RollDamage()` is a method.

            **Common errors:**

            - **CS0200**: assigning a computed property. It has no setter, because there's nowhere to store the value. Change the inputs instead: raise `Level`, not `MaxHealth`.
            - **CS0236**: `=` where you meant `=>`.
            """,
        UnderTheHood = """
            A computed property compiles to a single method, `get_MaxHealth`, holding your expression. There's no backing field, so the object is no bigger, and there's no `set_MaxHealth`, which is why assigning it is CS0200.

            Every read is a call. The JIT inlines small getters, so `hero.MaxHealth` usually costs about the same as writing the formula out where you use it. Nothing is cached: read it ten times and the formula runs ten times. For a little arithmetic that's nothing. If a getter did heavy work, like searching a long list, callers couldn't tell from the syntax, which is exactly why heavy work belongs in a method, where the brackets warn the reader.

            **Why side effects in getters are dangerous.** Debuggers show you property values by calling their getters. A getter that changes something, say one that counts how many times it's been read, would change your program's state just because you looked at it in the debugger. Keep getters free of side effects, and they're safe to read anywhere, any number of times.

            **Why CS0236 exists.** Field and property initializers run before the object is fully built, before any constructor (unit 2.3). Reading another member of the object at that point could see a value that isn't set yet, so C# doesn't allow it. A computed property doesn't have this problem, because it doesn't run until someone reads it, long after the object is ready.
            """,
        Examples =
        [
            new WorkedExample(
                "Max health that's always right",
                """
                var hero = new Hero { Name = "Maren", Level = 3, Vigour = 4 };
                Console.WriteLine($"{hero.Name}: {hero.MaxHealth} max health");

                hero.Level++;
                Console.WriteLine($"After levelling up: {hero.MaxHealth} max health");

                class Hero
                {
                    public string Name { get; init; } = "";
                    public int Level { get; set; } = 1;
                    public int Vigour { get; set; } = 5;

                    public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                }
                """,
                """
                This prints `Maren: 132 max health`, then `After levelling up: 146 max health`.

                - At level 3 with Vigour 4: 50 + 3 × 14 + 4 × 10 = 50 + 42 + 40 = 132.
                - `hero.Level++;` only changes `Level`. Nothing else needs updating.
                - The next read of `MaxHealth` runs the formula again: 50 + 56 + 40 = 146.

                This is Emberfall's health formula, with a base of 50. Try raising `Vigour` instead of `Level` and work out the new maximum before you run it.
                """),
            new WorkedExample(
                "A state line built from computed properties",
                """
                var wolf = new Monster { Name = "Grey Wolf", MaxHealth = 60, Health = 60 };
                Console.WriteLine(wolf.StateLine);

                wolf.Health -= 25;
                Console.WriteLine(wolf.StateLine);

                wolf.Health -= 30;
                Console.WriteLine(wolf.StateLine);

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int MaxHealth { get; init; } = 1;
                    public int Health { get; set; }

                    public string Condition
                    {
                        get
                        {
                            if (Health * 100 >= MaxHealth * 75)
                            {
                                return "unhurt";
                            }

                            if (Health * 100 >= MaxHealth * 35)
                            {
                                return "wounded";
                            }

                            return "near death";
                        }
                    }

                    public string StateLine => $"{Name}: {Health}/{MaxHealth}, {Condition}";
                }
                """,
                """
                This prints:

                ```
                Grey Wolf: 60/60, unhurt
                Grey Wolf: 35/60, wounded
                Grey Wolf: 5/60, near death
                ```

                - `Condition` needs several statements, so it uses a `get` block. Multiplying by 100 compares percentages with whole numbers: 35 × 100 = 3,500 is below 60 × 75 = 4,500, but above 60 × 35 = 2,100, so the wolf is wounded.
                - `StateLine` is built from other properties, including the computed `Condition`.

                Emberfall's combat round starts with a state line like this, health in numbers and in plain words. Try adding a fourth line for when health reaches 0.
                """),
            new WorkedExample(
                "Property or method?",
                """
                var hero = new Hero { Name = "Tamsin", Level = 4, Xp = 380 };
                Console.WriteLine($"{hero.Name} is level {hero.Level}.");
                Console.WriteLine($"Needs {hero.XpToNextLevel} more XP.");
                Console.WriteLine($"After a 90 XP quest: {hero.XpAfter(90)} XP");

                class Hero
                {
                    public string Name { get; init; } = "";
                    public int Level { get; set; } = 1;
                    public int Xp { get; set; }

                    public int XpForNextLevel => Level * 150;
                    public int XpToNextLevel => XpForNextLevel - Xp;

                    public int XpAfter(int reward) => Xp + reward;
                }
                """,
                """
                This prints `Tamsin is level 4.`, `Needs 220 more XP.` and `After a 90 XP quest: 470 XP`.

                - `XpForNextLevel` and `XpToNextLevel` are computed properties: cheap, no side effects, no parameters. One is built from the other.
                - `XpAfter` needs to know the reward, so it takes a parameter, and properties can't take parameters. It's a method, written with `=>` like lesson 1.7.9.

                Neither changes anything: they only answer questions. The real XP curve, which grows by about a tenth each level, comes in unit 6.3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var mage = new Mage();
                mage.Level = 5;
                Console.WriteLine(mage.MaxMana);

                class Mage
                {
                    public int Level { get; set; } = 1;
                    public int MaxMana => 20 + Level * 8;
                }
                """,
                "What does this print?",
                ["60", "28", "20", "0"],
                0,
                "MaxMana is worked out when it's read, after Level became 5: 20 + 5 × 8 = 60. 28 would be the level 1 value, which is never stored anywhere."),
            new PredictQuestion(
                """
                var rune = new Rune();
                Console.WriteLine(rune.Glow);
                Console.WriteLine(rune.Glow);

                class Rune
                {
                    public string Glow
                    {
                        get
                        {
                            Console.WriteLine("(working it out)");
                            return "faint";
                        }
                    }
                }
                """,
                "What does this print?",
                ["(working it out), faint, (working it out), faint", "(working it out) once, then faint twice", "faint twice", "(working it out) twice, then faint twice"],
                0,
                "Each read runs the getter. Its own WriteLine runs first, then the outer WriteLine prints the value it returned. Nothing is remembered between reads."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.MaxHealth = 200;
                Console.WriteLine(hero.MaxHealth);

                class Hero
                {
                    public int Level { get; set; } = 1;
                    public int MaxHealth => 50 + Level * 14;
                }
                """,
                "What happens?",
                ["Error CS0200: MaxHealth is read only", "It prints 200", "Level changes so that MaxHealth is 200", "It compiles, but the 200 is ignored"],
                0,
                "A computed property has no setter, because there's nowhere to store a value. Change Level to change MaxHealth."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Alive or not",
                Prompt = "Add a computed property `public bool IsAlive => Health > 0;` so the program prints `Alive: True` and then `Alive: False`.",
                StarterCode = """
                    var rat = new Monster { Health = 8 };
                    Console.WriteLine($"Alive: {rat.IsAlive}");
                    rat.Health -= 8;
                    Console.WriteLine($"Alive: {rat.IsAlive}");

                    class Monster
                    {
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "Alive: True\nAlive: False",
                MustContain = ["IsAlive => Health > 0"],
                Hint = "The property goes inside Monster, under Health. A bool prints as True or False.",
                Solution = """
                    var rat = new Monster { Health = 8 };
                    Console.WriteLine($"Alive: {rat.IsAlive}");
                    rat.Health -= 8;
                    Console.WriteLine($"Alive: {rat.IsAlive}");

                    class Monster
                    {
                        public int Health { get; set; }
                        public bool IsAlive => Health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The health formula",
                Prompt = "In Emberfall, max health is 50 + level × 14 + Vigour × 10. Add a computed property `MaxHealth` with that formula. It should print `Max health: 132`, then `Max health: 146` after the level-up.",
                StarterCode = """
                    var hero = new Hero { Level = 3, Vigour = 4 };
                    Console.WriteLine($"Max health: {hero.MaxHealth}");
                    hero.Level++;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;
                    }
                    """,
                ExpectedOutput = "Max health: 132\nMax health: 146",
                MustContain = ["MaxHealth =>"],
                MustNotContain = ["132", "146"],
                Hint = "public int MaxHealth => followed by the formula, using Level and Vigour. * happens before +, so no brackets are needed.",
                Solution = """
                    var hero = new Hero { Level = 3, Vigour = 4 };
                    Console.WriteLine($"Max health: {hero.MaxHealth}");
                    hero.Level++;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A full title",
                Prompt = "Add a computed property `Title` that joins `Name`, ` the ` and `Epithet`, so the program prints `Maren the Unbowed`.",
                StarterCode = """
                    var hero = new Hero { Name = "Maren", Epithet = "Unbowed" };
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Epithet { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Maren the Unbowed",
                MustContain = ["Title =>"],
                MustNotContain = ["Maren the"],
                Hint = "An interpolated string works well: public string Title => $\"{Name} the {Epithet}\";",
                Solution = """
                    var hero = new Hero { Name = "Maren", Epithet = "Unbowed" };
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Epithet { get; init; } = "";

                        public string Title => $"{Name} the {Epithet}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Health as a percentage",
                Prompt = "Add a computed property `HealthPercent` that returns `Health * 100 / MaxHealth`. It should print `Health: 25%`.",
                StarterCode = """
                    var hero = new Hero { MaxHealth = 180, Health = 45 };
                    Console.WriteLine($"Health: {hero.HealthPercent}%");

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set; } = 100;
                    }
                    """,
                ExpectedOutput = "Health: 25%",
                MustNotContain = ["25"],
                Hint = "Multiply before dividing. Health / MaxHealth would be integer division (lesson 1.10.1), which gives 0 here.",
                Solution = """
                    var hero = new Hero { MaxHealth = 180, Health = 45 };
                    Console.WriteLine($"Health: {hero.HealthPercent}%");

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set; } = 100;

                        public int HealthPercent => Health * 100 / MaxHealth;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Health in plain words",
                Prompt = "Add a computed property `Condition` with a `get` block. Return `unhurt` when health is at least 75% of `MaxHealth`, `wounded` when it's at least 35%, and `near death` otherwise. Compare with whole numbers, like `Health * 100 >= MaxHealth * 75`. It should print `unhurt`, `wounded` and `near death`.",
                StarterCode = """
                    var hero = new Hero { MaxHealth = 120, Health = 120 };
                    Console.WriteLine(hero.Condition);
                    hero.Health = 50;
                    Console.WriteLine(hero.Condition);
                    hero.Health = 20;
                    Console.WriteLine(hero.Condition);

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set; } = 100;
                    }
                    """,
                ExpectedOutput = "unhurt\nwounded\nnear death",
                MustContain = ["Condition"],
                Hint = "Check the highest band first and return straight away. Each if that doesn't match falls through to the next check, and the last line returns near death.",
                Solution = """
                    var hero = new Hero { MaxHealth = 120, Health = 120 };
                    Console.WriteLine(hero.Condition);
                    hero.Health = 50;
                    Console.WriteLine(hero.Condition);
                    hero.Health = 20;
                    Console.WriteLine(hero.Condition);

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set; } = 100;

                        public string Condition
                        {
                            get
                            {
                                if (Health * 100 >= MaxHealth * 75)
                                {
                                    return "unhurt";
                                }

                                if (Health * 100 >= MaxHealth * 35)
                                {
                                    return "wounded";
                                }

                                return "near death";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Never out of date",
                Prompt = "`MaxMana` is stored once by `Setup` and goes stale when the level changes. Replace the stored property and the `Setup` method with a computed property `MaxMana => 20 + Level * 8`, and delete the call to `Setup`. It should print `Max mana: 28`, then `Max mana: 60`.",
                StarterCode = """
                    var mage = new Mage();
                    mage.Setup();
                    Console.WriteLine($"Max mana: {mage.MaxMana}");
                    mage.Level = 5;
                    Console.WriteLine($"Max mana: {mage.MaxMana}");

                    class Mage
                    {
                        public int Level { get; set; } = 1;
                        public int MaxMana { get; private set; }

                        public void Setup()
                        {
                            MaxMana = 20 + Level * 8;
                        }
                    }
                    """,
                ExpectedOutput = "Max mana: 28\nMax mana: 60",
                MustContain = ["MaxMana => 20 + Level * 8"],
                MustNotContain = ["Setup"],
                Hint = "The formula moves from Setup into the property itself. With nothing stored, there's nothing to go stale.",
                Solution = """
                    var mage = new Mage();
                    Console.WriteLine($"Max mana: {mage.MaxMana}");
                    mage.Level = 5;
                    Console.WriteLine($"Max mana: {mage.MaxMana}");

                    class Mage
                    {
                        public int Level { get; set; } = 1;
                        public int MaxMana => 20 + Level * 8;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Budget as a property",
                Prompt = "`Budget()` is cheap, has no side effects and takes no parameters, so it reads better as a property. Turn it into a computed property `Budget` and update the two lines that use it. It should print `Ashwood Staff: 43` and `Tanner's Gloves: 15`.",
                StarterCode = """
                    var staff = new Gear { Name = "Ashwood Staff", Level = 15, RarityMultiplier = 1.8m, SlotWeight = 1.6m };
                    var gloves = new Gear { Name = "Tanner's Gloves", Level = 14, RarityMultiplier = 1.35m, SlotWeight = 0.8m };

                    Console.WriteLine($"{staff.Name}: {staff.Budget()}");
                    Console.WriteLine($"{gloves.Name}: {gloves.Budget()}");

                    class Gear
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                        public decimal RarityMultiplier { get; init; } = 1.0m;
                        public decimal SlotWeight { get; init; } = 1.0m;

                        public int Budget()
                        {
                            return (int)(Level * RarityMultiplier * SlotWeight);
                        }
                    }
                    """,
                ExpectedOutput = "Ashwood Staff: 43\nTanner's Gloves: 15",
                MustContain = ["Budget =>"],
                MustNotContain = ["Budget()"],
                Hint = "public int Budget => (int)(Level * RarityMultiplier * SlotWeight); then drop the brackets where it's used: staff.Budget.",
                Solution = """
                    var staff = new Gear { Name = "Ashwood Staff", Level = 15, RarityMultiplier = 1.8m, SlotWeight = 1.6m };
                    var gloves = new Gear { Name = "Tanner's Gloves", Level = 14, RarityMultiplier = 1.35m, SlotWeight = 0.8m };

                    Console.WriteLine($"{staff.Name}: {staff.Budget}");
                    Console.WriteLine($"{gloves.Name}: {gloves.Budget}");

                    class Gear
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                        public decimal RarityMultiplier { get; init; } = 1.0m;
                        public decimal SlotWeight { get; init; } = 1.0m;

                        public int Budget => (int)(Level * RarityMultiplier * SlotWeight);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The state line",
                Prompt = """
                    Finish `Hero` so its combat state line works. Add four computed properties:

                    - `MaxHealth`: 50 + `Level` × 14 + `Vigour` × 10
                    - `IsAlive`: health above 0
                    - `HealthPercent`: `Health * 100 / MaxHealth`
                    - `StateLine`: `Name: Health/MaxHealth (HealthPercent%)`, or `Name has fallen` when the hero isn't alive

                    Don't change the top of the program. It should print:

                    ```
                    Ilsa: 132/132 (100%)
                    Ilsa: 99/132 (75%)
                    Ilsa has fallen
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero { Name = "Ilsa", Level = 3, Vigour = 4 };
                    hero.Health = hero.MaxHealth;
                    Console.WriteLine(hero.StateLine);

                    hero.Health -= 33;
                    Console.WriteLine(hero.StateLine);

                    hero.Health -= 120;
                    Console.WriteLine(hero.StateLine);

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;
                        public int Health { get; set; }

                        // Add MaxHealth, IsAlive, HealthPercent and StateLine.
                    }
                    """,
                ExpectedOutput = "Ilsa: 132/132 (100%)\nIlsa: 99/132 (75%)\nIlsa has fallen",
                MustContain = ["IsAlive", "HealthPercent"],
                MustNotContain = ["132", "99"],
                Hint = "StateLine can use the conditional operator: IsAlive ? one interpolated string : the other. Each computed property can use the ones before it.",
                Solution = """
                    var hero = new Hero { Name = "Ilsa", Level = 3, Vigour = 4 };
                    hero.Health = hero.MaxHealth;
                    Console.WriteLine(hero.StateLine);

                    hero.Health -= 33;
                    Console.WriteLine(hero.StateLine);

                    hero.Health -= 120;
                    Console.WriteLine(hero.StateLine);

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;
                        public int Health { get; set; }

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                        public bool IsAlive => Health > 0;
                        public int HealthPercent => Health * 100 / MaxHealth;

                        public string StateLine => IsAlive
                            ? $"{Name}: {Health}/{MaxHealth} ({HealthPercent}%)"
                            : $"{Name} has fallen";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.6.d1",
                Prompt = "The hero levels up, so this should print `Max health: 146`. The compiler says **CS0200: Property or indexer 'Hero.MaxHealth' cannot be assigned to -- it is read only**. Change what `MaxHealth` is worked out from instead.",
                BrokenCode = """
                    var hero = new Hero { Level = 3, Vigour = 4 };
                    hero.MaxHealth += 14;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
                ExpectedOutput = "Max health: 146",
                Hint = "Levelling up means changing Level. MaxHealth will follow by itself.",
                Solution = """
                    var hero = new Hero { Level = 3, Vigour = 4 };
                    hero.Level++;
                    Console.WriteLine($"Max health: {hero.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; } = 5;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.6.d2",
                Prompt = "Should print `Alive: True`. The compiler says **CS0236: A field initializer cannot reference the non-static field, method, or property 'Monster.Health'**.",
                BrokenCode = """
                    var bat = new Monster { Health = 12 };
                    Console.WriteLine($"Alive: {bat.IsAlive}");

                    class Monster
                    {
                        public int Health { get; set; }
                        public bool IsAlive = Health > 0;
                    }
                    """,
                ExpectedOutput = "Alive: True",
                Hint = "One character turns this field into a computed property that runs every time it's read.",
                Solution = """
                    var bat = new Monster { Health = 12 };
                    Console.WriteLine($"Alive: {bat.IsAlive}");

                    class Monster
                    {
                        public int Health { get; set; }
                        public bool IsAlive => Health > 0;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a computed property?",
                null,
                ["A get-only property that works out its value from other data every time it's read", "A property that stores the result of a calculation once", "A method with no brackets", "A property whose setter does maths"],
                0,
                "It has no storage of its own, so its answer is always up to date."),
            new QuizQuestion(
                "What's the difference between these two?",
                "public int A => Level * 2;\npublic int B { get; } = 2;",
                ["A is worked out on every read; B is stored once when the object is made", "They mean the same thing", "A is stored once; B is worked out on every read", "A can be assigned; B can't"],
                0,
                "=> after the name makes a computed property. { get; } = stores a value in a hidden field."),
            new QuizQuestion(
                "Which of these should be a method rather than a property?",
                null,
                ["RollDamage, which gives a new random number on every call", "IsAlive, which checks Health > 0", "FullName, which joins two names", "MaxHealth, which applies a formula"],
                0,
                "Reading a property should give the same answer until something changes. A new value on every call is a method's job."),
            new QuizQuestion(
                "Why is `hero.MaxHealth = 200;` an error when `MaxHealth` is computed?",
                null,
                ["It has no setter, because there's nowhere to store the value", "200 is too large", "MaxHealth is private", "Computed properties can't be read either"],
                0,
                "That's CS0200. Change the values the formula uses instead."),
            new QuizQuestion(
                "What causes CS0236 here, and what fixes it?",
                "public bool IsAlive = Health > 0;",
                ["A field initializer can't read another member; => makes it a computed property", "IsAlive must be an int", "Health is private, so make it public", "bool can't hold a comparison; use if"],
                0,
                "With =, IsAlive is a field whose starting value reads Health too early. With =>, it's worked out on each read."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.6.c1", "What is a computed property?", "A property with only a getter that works out its value from other members every time it's read, like public bool IsAlive => Health > 0;"),
            new RecapCard("2.2.6.c2", "When should a value be a property rather than a method?", "When it's cheap, has no side effects, takes no parameters and gives the same answer until something changes."),
            new RecapCard("2.2.6.c3", "What's the difference between => and = after a member's name?", "=> makes a computed property that runs on every read. = gives a starting value once, and a field's starting value can't read other members (CS0236)."),
        ],
    };

    private static LessonContent RequiredMembers() => new()
    {
        LessonId = "2.2.7",
        Concept = """
            Some properties have no sensible default. What should a quest's id be before anyone gives it one? An empty string is a lie, and a forgotten id is a bug waiting to happen. The **required** modifier makes the compiler check that every caller sets the property when it creates the object:

            ```
            class Quest
            {
                public required string Id { get; init; }
                public required string Title { get; init; }
                public int Xp { get; init; } = 50;
            }
            ```

            Now `new Quest { Id = "Z02-Q007", Title = "The drowned bell" }` is fine, but leave out `Title` and you get error **CS9035**: required member 'Quest.Title' must be set in the object initializer or attribute constructor. `Xp` isn't required, so it can be left out, and keeps its starting value of 50.

            **An analogy.** Think of a form at the guild hall with some boxes marked with a star. You can't hand it in with a starred box empty: the clerk, the compiler, hands it straight back before anything else happens.

            **Why it matters.** Without `required`, a `string` property with no real default leaves you two poor choices:

            - Give it no starting value, and nullable checking warns **CS8618**: non-nullable property 'Title' must contain a non-null value when exiting constructor.
            - Give it `= ""`, which silences the warning but lets a blank title slip through to the quest log.

            With `required`, the warning goes away, because the compiler knows every caller must set the property, and a missing value becomes a compile error instead of a blank title.

            **The rules:**

            - `required` goes on properties (and fields) that callers can set, with `set` or `init`. `required` with `init` is the most common pairing: set once, when the object is made, and never forgotten.
            - A required member must be at least as visible as its class. A class can't require a private property, because callers couldn't set it.
            - Callers set required members in object initializers. Unit 2.3 shows how a constructor can promise to set them instead.
            - The order inside the initializer doesn't matter, and required and optional properties mix freely.

            **Choosing between `required` and a default.** If there's a value that's right most of the time, use an initializer: a new monster's `Level = 1`, a quest's `IsHidden = false`. If every object needs its own value and there's no honest default, make it `required`: names, ids, a monster's family. In Emberfall's content tables, every row's id is required.

            **Common errors:**

            - **CS9035**: a required member wasn't set. Add it to the object initializer.
            - **CS8618** (a warning): a non-nullable property might be left as null. `required`, an initializer or a constructor fixes it.
            """,
        UnderTheHood = """
            `required` is checked entirely by the compiler. When it compiles a class with required members, it marks the class and each required member with a `RequiredMember` attribute, so any code that uses the class, even from another compiled library, knows what must be set.

            The compiler also guards against older compilers that don't know about `required` and would let callers skip it. It marks the class's constructors with two attributes: `Obsolete`, with a message saying the compiler is too old, and `CompilerFeatureRequired("RequiredMembers")`. Up-to-date compilers know to ignore that `Obsolete`; old ones refuse to call the constructor at all.

            At run time, nothing checks `required`. Code that builds objects in other ways, such as reflection, can skip a required member. Serializers can choose to honour it: `System.Text.Json` (unit 4.8) refuses to load JSON that's missing a required property. That makes `required` a good fit for content loaded from files, like quest tables, where a missing id should stop the load rather than create a nameless quest.

            When a constructor really does set every required member itself, it can be marked with the `SetsRequiredMembers` attribute, and callers no longer have to set them in an initializer. You'll meet constructors in unit 2.3.
            """,
        Examples =
        [
            new WorkedExample(
                "A quest that can't be half-made",
                """
                var bell = new Quest { Id = "Z02-Q007", Title = "The drowned bell" };
                var ferry = new Quest { Id = "Z02-Q008", Title = "Fare for the ferryman", Xp = 80 };

                Console.WriteLine($"{bell.Id}: {bell.Title} ({bell.Xp} XP)");
                Console.WriteLine($"{ferry.Id}: {ferry.Title} ({ferry.Xp} XP)");

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                    public int Xp { get; init; } = 50;
                }
                """,
                """
                This prints `Z02-Q007: The drowned bell (50 XP)` and `Z02-Q008: Fare for the ferryman (80 XP)`.

                - Both quests set `Id` and `Title`, so the compiler is happy.
                - The bell quest leaves out `Xp`, so it keeps the default of 50. The ferry quest sets its own.
                - There's no `= ""` on the strings, and no CS8618 warning either: `required` guarantees they're set.

                Try deleting `Title = "The drowned bell"` and read the CS9035 error. The program won't even start.
                """),
            new WorkedExample(
                "Required, with set",
                """
                var wren = new Companion { Name = "Wren", Stance = "protect" };
                Console.WriteLine($"{wren.Name}: {wren.Stance}");

                wren.Stance = "hold";
                Console.WriteLine($"{wren.Name}: {wren.Stance}");

                class Companion
                {
                    public required string Name { get; init; }
                    public required string Stance { get; set; }
                }
                """,
                """
                This prints `Wren: protect`, then `Wren: hold`.

                `required` only says "you must set this when you create the object". It doesn't lock anything afterwards. `Name` is `init`, so it's fixed; `Stance` is `set`, so the player can change a companion's orders between fights.

                Emberfall's companions take four orders in a fight: focus, protect, hold and unleash. Unit 11.4 builds a full companion system around ideas like this.
                """),
            new WorkedExample(
                "A bestiary from required members",
                """
                Monster[] bestiary =
                [
                    new Monster { Name = "Grey Wolf", Family = "Beast", Level = 3 },
                    new Monster { Name = "Barrow Wight", Family = "Undead", Level = 7 },
                    new Monster { Name = "Cave Rat", Family = "Beast" },
                ];

                foreach (var monster in bestiary)
                {
                    Console.WriteLine($"{monster.Name,-14}{monster.Family,-8}level {monster.Level}");
                }

                class Monster
                {
                    public required string Name { get; init; }
                    public required string Family { get; init; }
                    public int Level { get; init; } = 1;
                }
                """,
                """
                This prints a small table:

                ```
                Grey Wolf     Beast   level 3
                Barrow Wight  Undead  level 7
                Cave Rat      Beast   level 1
                ```

                - Object initializers work inside a collection expression, so each element is created and filled in place.
                - The rat leaves out `Level` and gets 1, but no monster can leave out its name or family.
                - `,-14` pads the name to 14 characters, lining up the columns (lesson 1.9.11).

                A table of content like this is exactly where `required` earns its keep: add a fourth monster and forget its family, and the compiler tells you.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Monster { Name = "Grey Wolf" };
                Console.WriteLine(wolf.Name);

                class Monster
                {
                    public required string Name { get; init; }
                    public required string Family { get; init; }
                }
                """,
                "What happens?",
                ["Error CS9035: Family must be set", "It prints Grey Wolf", "It prints Grey Wolf, then crashes when Family is read", "It prints Grey Wolf and an empty line"],
                0,
                "required is checked when the code compiles. The program never runs until every required member is set."),
            new PredictQuestion(
                """
                var rat = new Monster { Name = "Cave Rat", Family = "Beast" };
                Console.WriteLine($"{rat.Name}, level {rat.Level}");

                class Monster
                {
                    public required string Name { get; init; }
                    public required string Family { get; init; }
                    public int Level { get; init; } = 1;
                }
                """,
                "What does this print?",
                ["Cave Rat, level 1", "Cave Rat, level 0", "Error CS9035: Level must be set", "Cave Rat, Beast"],
                0,
                "Level isn't required, so it can be left out. It keeps its starting value of 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Make the name required",
                Prompt = "Nobody set this hero's name, so it prints as `Hero:` with nothing after it. Make `Name` required (and remove its empty-string initializer), then set it to `Ilsa` in the object initializer. It should print `Hero: Ilsa`.",
                StarterCode = """
                    var hero = new Hero { Level = 2 };
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; } = 1;
                    }
                    """,
                ExpectedOutput = "Hero: Ilsa",
                MustContain = ["public required string Name { get; init; }"],
                Hint = "Once Name is required, the compiler reports CS9035 until the object initializer sets it.",
                Solution = """
                    var hero = new Hero { Name = "Ilsa", Level = 2 };
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero
                    {
                        public required string Name { get; init; }
                        public int Level { get; init; } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill in the missing member",
                Prompt = "The compiler says **CS9035: Required member 'Quest.Id' must be set in the object initializer or attribute constructor**. Set `Id` to `Z02-Q007`, so it prints `Z02-Q007: The drowned bell`.",
                StarterCode = """
                    var quest = new Quest { Title = "The drowned bell" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
                ExpectedOutput = "Z02-Q007: The drowned bell",
                MustContain = ["Id = \"Z02-Q007\""],
                Hint = "Add Id = \"Z02-Q007\" to the braces, with a comma between it and Title.",
                Solution = """
                    var quest = new Quest { Id = "Z02-Q007", Title = "The drowned bell" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Required and optional",
                Prompt = "Make `Name` and `Family` required, and give `Level` a starting value of 1. It should print `Grey Wolf (Beast), level 3` and `Cave Rat (Beast), level 1`.",
                StarterCode = """
                    var wolf = new Monster { Name = "Grey Wolf", Family = "Beast", Level = 3 };
                    var rat = new Monster { Name = "Cave Rat", Family = "Beast" };

                    Console.WriteLine($"{wolf.Name} ({wolf.Family}), level {wolf.Level}");
                    Console.WriteLine($"{rat.Name} ({rat.Family}), level {rat.Level}");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string Family { get; init; } = "";
                        public int Level { get; init; }
                    }
                    """,
                ExpectedOutput = "Grey Wolf (Beast), level 3\nCave Rat (Beast), level 1",
                MustContain = ["required string Name", "required string Family", "Level { get; init; } = 1;"],
                Hint = "Required properties lose their = \"\". The optional one gains = 1.",
                Solution = """
                    var wolf = new Monster { Name = "Grey Wolf", Family = "Beast", Level = 3 };
                    var rat = new Monster { Name = "Cave Rat", Family = "Beast" };

                    Console.WriteLine($"{wolf.Name} ({wolf.Family}), level {wolf.Level}");
                    Console.WriteLine($"{rat.Name} ({rat.Family}), level {rat.Level}");

                    class Monster
                    {
                        public required string Name { get; init; }
                        public required string Family { get; init; }
                        public int Level { get; init; } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Every named person wants something",
                Prompt = "In Emberfall, every named person has a want. Write an `Npc` class with three init-only properties: `Name` and `Want` are required, and `Mood` starts as `calm`. It should print `Hesper wants her brother home (calm)`.",
                StarterCode = """
                    var hesper = new Npc { Name = "Hesper", Want = "her brother home" };
                    Console.WriteLine($"{hesper.Name} wants {hesper.Want} ({hesper.Mood})");

                    // Write the Npc class here.
                    """,
                ExpectedOutput = "Hesper wants her brother home (calm)",
                MustContain = ["required string Name", "required string Want"],
                Hint = "Mood isn't required: give it an initializer, = \"calm\";",
                Solution = """
                    var hesper = new Npc { Name = "Hesper", Want = "her brother home" };
                    Console.WriteLine($"{hesper.Name} wants {hesper.Want} ({hesper.Mood})");

                    class Npc
                    {
                        public required string Name { get; init; }
                        public required string Want { get; init; }
                        public string Mood { get; init; } = "calm";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Required, but changeable",
                Prompt = "A companion's `Name` never changes, but their `Stance` does. Make both required, with `init` for `Name` and `set` for `Stance`. Then change Wren's stance to `hold` and print again. It should print `Wren: protect`, then `Wren: hold`.",
                StarterCode = """
                    var wren = new Companion { Name = "Wren", Stance = "protect" };
                    Console.WriteLine($"{wren.Name}: {wren.Stance}");
                    // Change Wren's stance to hold, then print again.

                    class Companion
                    {
                        public string Name { get; init; } = "";
                        public string Stance { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Wren: protect\nWren: hold",
                MustContain = ["required string Name { get; init; }", "required string Stance { get; set; }"],
                Hint = "required decides what must be set at creation. init or set decides what may change afterwards.",
                Solution = """
                    var wren = new Companion { Name = "Wren", Stance = "protect" };
                    Console.WriteLine($"{wren.Name}: {wren.Stance}");
                    wren.Stance = "hold";
                    Console.WriteLine($"{wren.Name}: {wren.Stance}");

                    class Companion
                    {
                        public required string Name { get; init; }
                        public required string Stance { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Silence CS8618 properly",
                Prompt = "This program works, but Sharpen shows warning **CS8618**, because `Title` could be left as null. Fix it the honest way: mark `Title` as required. The output stays `Codex: The Ashen Accord`.",
                StarterCode = """
                    var book = new LoreBook { Title = "The Ashen Accord" };
                    Console.WriteLine($"Codex: {book.Title}");

                    class LoreBook
                    {
                        public string Title { get; init; }
                    }
                    """,
                ExpectedOutput = "Codex: The Ashen Accord",
                MustContain = ["public required string Title { get; init; }"],
                Hint = "required goes after public and before the type. Every caller already sets Title, so nothing else changes.",
                Solution = """
                    var book = new LoreBook { Title = "The Ashen Accord" };
                    Console.WriteLine($"Codex: {book.Title}");

                    class LoreBook
                    {
                        public required string Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The general store",
                Prompt = "Make an array of three items with object initializers: `Rope` for 2 gold, `Lantern` for 9 and `Whetstone` for 4. Then loop over it, printing each item like `Rope: 2 gold`, and finish with `Total: 15 gold`.",
                StarterCode = """
                    // Make the three items in an array, print each one, then the total.

                    class Item
                    {
                        public required string Name { get; init; }
                        public required int Price { get; init; }
                    }
                    """,
                ExpectedOutput = "Rope: 2 gold\nLantern: 9 gold\nWhetstone: 4 gold\nTotal: 15 gold",
                MustContain = ["foreach"],
                MustNotContain = ["15"],
                Hint = "Item[] stock = [ new Item { ... }, ... ]; then add each Price to a running total inside the loop.",
                Solution = """
                    Item[] stock =
                    [
                        new Item { Name = "Rope", Price = 2 },
                        new Item { Name = "Lantern", Price = 9 },
                        new Item { Name = "Whetstone", Price = 4 },
                    ];

                    int total = 0;
                    foreach (var item in stock)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                        total += item.Price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    class Item
                    {
                        public required string Name { get; init; }
                        public required int Price { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Quest templates",
                Prompt = """
                    Write a `Quest` class for Emberfall's quest table. `Id`, `Giver`, `Type` and `Xp` are required and init-only, and `Type` is a `QuestType` enum with `Kill`, `Gather`, `Deliver` and `Escort`. `IsHidden` is init-only and starts as `false`. Add a computed property `Summary` like `Z01-Q004 Kill for Old Garrow, 60 XP`, with ` (hidden)` on the end for hidden quests.

                    Make these quests in an array: `Z01-Q004`, a Kill for Old Garrow worth 60 XP; `Z01-Q005`, a Deliver for Sister Ama worth 45 XP; and `Z01-Q006`, a hidden Gather for Old Garrow worth 70 XP. Print each summary, then the total XP of the quests that aren't hidden:

                    ```
                    Z01-Q004 Kill for Old Garrow, 60 XP
                    Z01-Q005 Deliver for Sister Ama, 45 XP
                    Z01-Q006 Gather for Old Garrow, 70 XP (hidden)
                    Visible XP: 105
                    ```
                    """,
                StarterCode = """
                    // Write the QuestType enum and the Quest class,
                    // then make the three quests and print them.
                    """,
                ExpectedOutput = "Z01-Q004 Kill for Old Garrow, 60 XP\nZ01-Q005 Deliver for Sister Ama, 45 XP\nZ01-Q006 Gather for Old Garrow, 70 XP (hidden)\nVisible XP: 105",
                MustContain = ["required QuestType Type", "Summary =>"],
                MustNotContain = ["105"],
                Hint = "An enum value in an interpolated string prints its name, such as Kill. For the ending, add (IsHidden ? \" (hidden)\" : \"\") to the summary.",
                Solution = """
                    Quest[] quests =
                    [
                        new Quest { Id = "Z01-Q004", Giver = "Old Garrow", Type = QuestType.Kill, Xp = 60 },
                        new Quest { Id = "Z01-Q005", Giver = "Sister Ama", Type = QuestType.Deliver, Xp = 45 },
                        new Quest { Id = "Z01-Q006", Giver = "Old Garrow", Type = QuestType.Gather, Xp = 70, IsHidden = true },
                    ];

                    int visibleXp = 0;
                    foreach (var quest in quests)
                    {
                        Console.WriteLine(quest.Summary);

                        if (!quest.IsHidden)
                        {
                            visibleXp += quest.Xp;
                        }
                    }

                    Console.WriteLine($"Visible XP: {visibleXp}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Giver { get; init; }
                        public required QuestType Type { get; init; }
                        public required int Xp { get; init; }
                        public bool IsHidden { get; init; }

                        public string Summary => $"{Id} {Type} for {Giver}, {Xp} XP" + (IsHidden ? " (hidden)" : "");
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.7.d1",
                Prompt = "Should print `Barrow Wight (Undead)`. The compiler says **CS9035: Required member 'Monster.Family' must be set in the object initializer or attribute constructor**.",
                BrokenCode = """
                    var wight = new Monster { Name = "Barrow Wight" };
                    Console.WriteLine($"{wight.Name} ({wight.Family})");

                    class Monster
                    {
                        public required string Name { get; init; }
                        public required string Family { get; init; }
                    }
                    """,
                ExpectedOutput = "Barrow Wight (Undead)",
                Hint = "The expected output tells you the wight's family. Add it to the object initializer.",
                Solution = """
                    var wight = new Monster { Name = "Barrow Wight", Family = "Undead" };
                    Console.WriteLine($"{wight.Name} ({wight.Family})");

                    class Monster
                    {
                        public required string Name { get; init; }
                        public required string Family { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.7.d2",
                Prompt = "Each quest should show its giver, but the second line prints `Z03-Q002 from` with nothing after it. Nobody set `Giver`, and the compiler didn't notice. Make `Giver` required, then give the second quest its giver, `Brother Tolm`.",
                BrokenCode = """
                    var first = new Quest { Id = "Z03-Q001", Giver = "Hesper" };
                    var second = new Quest { Id = "Z03-Q002" };

                    Console.WriteLine($"{first.Id} from {first.Giver}");
                    Console.WriteLine($"{second.Id} from {second.Giver}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public string Giver { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Z03-Q001 from Hesper\nZ03-Q002 from Brother Tolm",
                Hint = "Once Giver is required, the compiler points at the exact line that forgot it.",
                Solution = """
                    var first = new Quest { Id = "Z03-Q001", Giver = "Hesper" };
                    var second = new Quest { Id = "Z03-Q002", Giver = "Brother Tolm" };

                    Console.WriteLine($"{first.Id} from {first.Giver}");
                    Console.WriteLine($"{second.Id} from {second.Giver}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Giver { get; init; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the `required` modifier do?",
                null,
                ["Makes the compiler check that callers set the member when they create the object", "Gives the property a default value", "Makes the property read-only", "Checks the value isn't negative while the program runs"],
                0,
                "Leaving a required member out of the object initializer is compile error CS9035."),
            new QuizQuestion(
                "What happens with `var hero = new Hero();`?",
                "class Hero\n{\n    public required string Name { get; init; }\n}",
                ["Error CS9035: Name must be set", "hero.Name is null", "hero.Name is an empty string", "It crashes while the program runs"],
                0,
                "The check happens at compile time, so the program never runs with a missing name."),
            new QuizQuestion(
                "Which property is the best fit for `required`?",
                null,
                ["A quest's Id, which has no honest default", "A new monster's Level, which is 1 unless stated", "A quest's IsHidden flag, which is false unless stated", "A hero's kill count, which starts at 0"],
                0,
                "Values with a sensible default get an initializer. Values every object must choose for itself get required."),
            new QuizQuestion(
                "Which warning does `required` fix for a `string` property with no starting value?",
                null,
                ["CS8618", "CS0200", "CS0272", "CS8852"],
                0,
                "CS8618 warns that a non-nullable property could be left null. required guarantees callers set it."),
            new QuizQuestion(
                "Does `required` stop a property being changed after the object is created?",
                null,
                ["No: that depends on set or init", "Yes, required properties are always read-only", "Yes, but only for strings", "No, and required properties can't use init"],
                0,
                "required controls creation. public required string Stance { get; set; } can still change later."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.7.c1", "What does the required modifier do?", "It makes the compiler insist that every object initializer sets that member. Leaving it out is error CS9035."),
            new RecapCard("2.2.7.c2", "When should a property be required rather than given a default?", "When every object needs its own value and there's no honest default, like a name or an id."),
            new RecapCard("2.2.7.c3", "What's the usual pairing for a required property that never changes?", "required with init: public required string Id { get; init; }"),
        ],
    };

    private static LessonContent ValidationInSetters() => new()
    {
        LessonId = "2.2.8",
        Concept = """
            A setter is the one gate every new value passes through, which makes it the right place to enforce a class's rules. **Validation** means checking a value and deciding what to do when it breaks a rule. There are three good choices, and choosing the right one matters more than the code.

            **1. Clamp it.** Force the value into range. This suits game values where going past a limit is normal play: a big hit takes health below zero, and a strong potion overshoots the maximum.

            ```
            public int Health
            {
                get;
                set => field = Math.Clamp(value, 0, MaxHealth);
            }
            ```

            **2. Normalise it.** Tidy the value into one standard form: trim stray spaces, make ids upper case.

            ```
            public string Id { get; init => field = value.Trim().ToUpper(); } = "";
            ```

            **3. Reject it.** When a value can only come from a bug, like a negative price or a level of 500, stop and say why. You do that by **throwing an exception**:

            ```
            public int Price
            {
                get;
                set
                {
                    if (value < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                    }

                    field = value;
                }
            }
            ```

            `throw` stops the setter at once, so the bad value is never stored. Unless something catches the exception, the program ends and shows its message. That sounds harsh, but it's kind: the error points at the line that caused the bug, instead of a strange price turning up an hour later. This is called **failing fast**. Units 4.1 and 4.2 teach exceptions properly, including catching them, and shortcuts like `ArgumentOutOfRangeException.ThrowIfNegative(value);`.

            **An analogy.** A city gate has three guards. One unloads an overloaded cart down to the legal weight (clamp). One makes every merchant write their name the same way in the ledger (normalise). One sounds the alarm at a forged pass (reject).

            **Don't silently ignore.** A setter that quietly keeps the old value hides bugs: the caller believes the change worked. Clamp, normalise or reject, but don't pretend.

            **When a change can fail in normal play,** like buying something you can't afford, don't use a setter at all. Use a method that reports what happened, like `TryParse` from unit 1.11:

            ```
            public bool TrySpend(int cost)
            ```

            **What skips your checks:**

            - An initializer stores straight into the field (lesson 2.2.5), so starting values must already be valid.
            - Inside the class, code that writes to a private field directly skips the property. Go through the property, so its rule always applies.
            - In an object initializer, properties are set in the order you write them. If `Health` is checked against `MaxHealth`, set `MaxHealth` first.
            """,
        UnderTheHood = """
            **What `throw` does.** `new ArgumentOutOfRangeException(...)` creates an ordinary object describing the problem. `throw` hands it to the runtime, which stops the current method and looks for code prepared to handle that kind of exception: first in the method that called this one, then in its caller, and so on up the call stack. If nothing handles it, the program ends, and Sharpen shows the exception's type and message. The setter never reaches `field = value;`, so the object keeps its old, valid value.

            **`nameof`.** The compiler turns `nameof(value)` into the text `"value"`. It's used instead of typing the name in quotes, so renaming something can't leave a stale name behind. An `ArgumentOutOfRangeException` built this way adds the name to the end of its message, as `(Parameter 'value')`.

            **How `Math.Clamp` works.** `Math.Clamp(value, min, max)` returns `min` if the value is below it, `max` if it's above, and the value itself otherwise. If `min` is greater than `max`, it throws an `ArgumentException`, because the range itself is a bug.

            **The throw helpers.** `ArgumentOutOfRangeException.ThrowIfNegative(value)` and its relatives, added in .NET 8, do the check and the throw in one line, and fill in the parameter's name for you. They also keep the code that builds the exception out of your setter, so the setter stays small.

            **Validation happens per write.** A setter only checks the values that go through it. If `MaxHealth` drops below the current `Health`, nothing checks `Health` again unless you write that rule too, for example by having `MaxHealth`'s setter bring `Health` down with it.
            """,
        Examples =
        [
            new WorkedExample(
                "Clamping health both ways",
                """
                var hero = new Hero { MaxHealth = 120, Health = 120 };

                hero.Health -= 45;
                Console.WriteLine($"After the ambush: {hero.Health}/{hero.MaxHealth}");

                hero.Health += 70;
                Console.WriteLine($"After the potion: {hero.Health}/{hero.MaxHealth}");

                hero.Health -= 300;
                Console.WriteLine($"After the dragon: {hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    public int MaxHealth { get; init; } = 100;

                    public int Health
                    {
                        get;
                        set => field = Math.Clamp(value, 0, MaxHealth);
                    }
                }
                """,
                """
                This prints `After the ambush: 75/120`, `After the potion: 120/120` and `After the dragon: 0/120`.

                - 120 - 45 = 75, inside the range, so it's stored as it is.
                - 75 + 70 = 145, too high, so the clamp stores 120.
                - 120 - 300 = -180, too low, so the clamp stores 0.

                The object initializer sets `MaxHealth` before `Health`, so the clamp already knows the real maximum. Try swapping them, `{ Health = 120, MaxHealth = 120 }`, and see what the first line prints.
                """),
            new WorkedExample(
                "Rejecting a bad price",
                """
                var lantern = new ShopItem { Name = "Lantern", Price = 9 };
                Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                lantern.Price = 12;
                Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                class ShopItem
                {
                    public required string Name { get; init; }

                    public int Price
                    {
                        get;
                        set
                        {
                            if (value < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                            }

                            field = value;
                        }
                    }
                }
                """,
                """
                This prints `Lantern: 9 gold`, then `Lantern: 12 gold`. Both prices pass the check, so nothing unusual happens.

                Now try changing `12` to `-5` and run it. The second line never prints. Instead the program stops with an `ArgumentOutOfRangeException`, whose message says a price can't be negative. A negative price can only come from a bug, such as a discount worked out wrongly, and this way you find out at the exact moment it happens.

                Clamping a price to 0 would be wrong here: the shop would quietly start giving lanterns away.
                """),
            new WorkedExample(
                "Spending with a method, not a setter",
                """
                var purse = new Purse();
                purse.Earn(20);

                bool boughtLantern = purse.TrySpend(9);
                Console.WriteLine($"Bought a lantern: {boughtLantern}, gold left {purse.Gold}");

                bool boughtMount = purse.TrySpend(500);
                Console.WriteLine($"Bought a mount: {boughtMount}, gold left {purse.Gold}");

                class Purse
                {
                    public int Gold { get; private set; }

                    public void Earn(int amount)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(amount);
                        Gold += amount;
                    }

                    public bool TrySpend(int cost)
                    {
                        if (cost > Gold)
                        {
                            return false;
                        }

                        Gold -= cost;
                        return true;
                    }
                }
                """,
                """
                This prints `Bought a lantern: True, gold left 11`, then `Bought a mount: False, gold left 11`.

                - Not having enough gold is normal play, not a bug, so `TrySpend` returns `false` and changes nothing. The caller can then tell the player.
                - Earning a negative amount can only be a bug, so `Earn` rejects it with `ThrowIfNegative`, the one-line helper.
                - `Gold` has a private setter, so these two methods are the only ways in, and both have rules.

                Try `purse.Earn(-3);` at the top to see the helper's message.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero { Health = 150, MaxHealth = 200 };
                Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                class Hero
                {
                    public int MaxHealth { get; init; } = 100;
                    public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                }
                """,
                "What does this print?",
                ["100/200", "150/200", "150/100", "200/200"],
                0,
                "The object initializer runs in order. Health is set first, while MaxHealth is still 100, so 150 is clamped to 100. Then MaxHealth becomes 200."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Level = 75;
                Console.WriteLine(hero.Level);

                class Hero
                {
                    public int Level { get; set => field = Math.Clamp(value, 1, 60); } = 1;
                }
                """,
                "What does this print?",
                ["60", "75", "1", "An error, because 75 is out of range"],
                0,
                "Math.Clamp brings 75 down to the top of the range, 60."),
            new PredictQuestion(
                """
                var item = new ShopItem();
                item.Price = -3;
                Console.WriteLine("Price set");

                class ShopItem
                {
                    public int Price
                    {
                        get;
                        set
                        {
                            if (value < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                            }

                            field = value;
                        }
                    }
                }
                """,
                "What happens?",
                ["The program stops with an ArgumentOutOfRangeException, and Price set never prints", "It prints Price set, and Price is 0", "It prints Price set, and Price is -3", "A compile error, because -3 isn't allowed"],
                0,
                "The compiler can't know which values will arrive, so the check happens while the program runs. throw stops the setter and, with nothing to catch it, the program."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Clamp health",
                Prompt = "Health must stay between 0 and `MaxHealth`. Give `Health` a setter that stores `Math.Clamp(value, 0, MaxHealth)` in `field`. It should print `120`, then `0`.",
                StarterCode = """
                    var hero = new Hero { MaxHealth = 120, Health = 90 };
                    hero.Health += 60;
                    Console.WriteLine(hero.Health);
                    hero.Health -= 500;
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "120\n0",
                MustContain = ["Math.Clamp(value, 0, MaxHealth)"],
                Hint = "Keep get; automatic and write set => field = Math.Clamp(value, 0, MaxHealth);",
                Solution = """
                    var hero = new Hero { MaxHealth = 120, Health = 90 };
                    hero.Health += 60;
                    Console.WriteLine(hero.Health);
                    hero.Health -= 500;
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Tidy the id",
                Prompt = "Quest ids arrive messy. Make `Id`'s init accessor store `value.Trim().ToUpper()` in `field`. It should print `[Z03-Q011]`.",
                StarterCode = """
                    var quest = new Quest { Id = "  z03-q011 " };
                    Console.WriteLine($"[{quest.Id}]");

                    class Quest
                    {
                        public required string Id { get; init; }
                    }
                    """,
                ExpectedOutput = "[Z03-Q011]",
                MustContain = ["value.Trim().ToUpper()"],
                Hint = "Methods can be chained: value.Trim() gives a trimmed string, and .ToUpper() on that gives the upper-case version.",
                Solution = """
                    var quest = new Quest { Id = "  z03-q011 " };
                    Console.WriteLine($"[{quest.Id}]");

                    class Quest
                    {
                        public required string Id { get; init => field = value.Trim().ToUpper(); }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The level cap",
                Prompt = "Levels run from 1 to 60. Make `Level`'s setter clamp to that range, keeping its starting value of 1. It should print `1`, then `60`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Level = 0;
                    Console.WriteLine(hero.Level);
                    hero.Level = 75;
                    Console.WriteLine(hero.Level);

                    class Hero
                    {
                        public int Level { get; set; } = 1;
                    }
                    """,
                ExpectedOutput = "1\n60",
                MustContain = ["Math.Clamp(value, 1, 60)"],
                Hint = "The same shape as clamping health, with 1 and 60 as the ends of the range.",
                Solution = """
                    var hero = new Hero();
                    hero.Level = 0;
                    Console.WriteLine(hero.Level);
                    hero.Level = 75;
                    Console.WriteLine(hero.Level);

                    class Hero
                    {
                        public int Level { get; set => field = Math.Clamp(value, 1, 60); } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "A name for the nameless",
                Prompt = "If the player leaves a companion's name blank, it should become `Nameless wanderer`. Make `Name`'s init accessor store that when `string.IsNullOrWhiteSpace(value)` is true, and the trimmed value otherwise. It should print `[Nameless wanderer]` and `[Wren]`.",
                StarterCode = """
                    var first = new Companion { Name = "   " };
                    var second = new Companion { Name = " Wren " };
                    Console.WriteLine($"[{first.Name}]");
                    Console.WriteLine($"[{second.Name}]");

                    class Companion
                    {
                        public required string Name { get; init; }
                    }
                    """,
                ExpectedOutput = "[Nameless wanderer]\n[Wren]",
                MustContain = ["string.IsNullOrWhiteSpace(value)"],
                Hint = "The conditional operator picks between the two: string.IsNullOrWhiteSpace(value) ? \"Nameless wanderer\" : value.Trim()",
                Solution = """
                    var first = new Companion { Name = "   " };
                    var second = new Companion { Name = " Wren " };
                    Console.WriteLine($"[{first.Name}]");
                    Console.WriteLine($"[{second.Name}]");

                    class Companion
                    {
                        public required string Name
                        {
                            get;
                            init => field = string.IsNullOrWhiteSpace(value) ? "Nameless wanderer" : value.Trim();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Lowering the maximum",
                Prompt = "When a curse lowers `MaxHealth`, current health must come down with it. Give `MaxHealth` a block-bodied setter that stores the new maximum in `field` and then sets `Health = Math.Min(Health, field);`. Keep its starting value of 100. It should print `90/150`, then `60/60`.",
                StarterCode = """
                    var hero = new Hero { MaxHealth = 150, Health = 90 };
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");
                    hero.MaxHealth = 60;
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth { get; set; } = 100;
                        public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                    }
                    """,
                ExpectedOutput = "90/150\n60/60",
                MustContain = ["Math.Min(Health, field)"],
                Hint = "The setter needs two statements, so give it braces. Store the new maximum first, so Health's own clamp sees it.",
                Solution = """
                    var hero = new Hero { MaxHealth = 150, Health = 90 };
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");
                    hero.MaxHealth = 60;
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth
                        {
                            get;
                            set
                            {
                                field = value;
                                Health = Math.Min(Health, field);
                            }
                        } = 100;

                        public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Try to cast",
                Prompt = "Running out of mana is normal play, so casting is a method, not a setter. Write `public bool TryCast(int cost)`: if `cost` is more than `Mana`, return `false` and change nothing; otherwise subtract it and return `true`. It should print `Firebolt: True, mana 18`, then `Inferno: False, mana 18`.",
                StarterCode = """
                    var mage = new Mage();

                    bool castFirebolt = mage.TryCast(12);
                    Console.WriteLine($"Firebolt: {castFirebolt}, mana {mage.Mana}");

                    bool castInferno = mage.TryCast(25);
                    Console.WriteLine($"Inferno: {castInferno}, mana {mage.Mana}");

                    class Mage
                    {
                        public int Mana { get; private set; } = 30;

                        // Write TryCast here.
                    }
                    """,
                ExpectedOutput = "Firebolt: True, mana 18\nInferno: False, mana 18",
                MustContain = ["bool TryCast(int cost)"],
                Hint = "Check first and return false early (a guard clause, lesson 1.12.5). Only after the check passes, subtract and return true.",
                Solution = """
                    var mage = new Mage();

                    bool castFirebolt = mage.TryCast(12);
                    Console.WriteLine($"Firebolt: {castFirebolt}, mana {mage.Mana}");

                    bool castInferno = mage.TryCast(25);
                    Console.WriteLine($"Inferno: {castInferno}, mana {mage.Mana}");

                    class Mage
                    {
                        public int Mana { get; private set; } = 30;

                        public bool TryCast(int cost)
                        {
                            if (cost > Mana)
                            {
                                return false;
                            }

                            Mana -= cost;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Order matters",
                Prompt = "This hero should start on `180/200`, but the program prints `100/200`: `Health` is clamped against `MaxHealth` before `MaxHealth` is set. Fix the object initializer so it prints `180/200`, without changing the class.",
                StarterCode = """
                    var hero = new Hero { Health = 180, MaxHealth = 200 };
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                    }
                    """,
                ExpectedOutput = "180/200",
                MustContain = ["Math.Clamp(value, 0, MaxHealth)"],
                Hint = "An object initializer sets properties in the order you write them.",
                Solution = """
                    var hero = new Hero { MaxHealth = 200, Health = 180 };
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth { get; init; } = 100;
                        public int Health { get; set => field = Math.Clamp(value, 0, MaxHealth); }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Refuse a bad price",
                Prompt = """
                    Make `Price`'s setter reject negative prices: when `value` is below 0, throw `new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.")`; otherwise store it in `field`. The `try` and `catch` at the top are already written: they catch the exception so the program can carry on and report it (unit 4.1 explains them). It should print:

                    ```
                    Lantern: 9 gold
                    Refused a negative price.
                    Lantern: 9 gold
                    ```
                    """,
                StarterCode = """
                    var lantern = new ShopItem { Name = "Lantern", Price = 9 };
                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                    try
                    {
                        lantern.Price = -4;
                        Console.WriteLine("The price changed.");
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Refused a negative price.");
                    }

                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                    class ShopItem
                    {
                        public required string Name { get; init; }
                        public int Price { get; set; }
                    }
                    """,
                ExpectedOutput = "Lantern: 9 gold\nRefused a negative price.\nLantern: 9 gold",
                Hint = "Give set a block: an if that throws, then field = value; after it. Because throw leaves the setter straight away, the bad price is never stored, so the last line still shows 9.",
                Solution = """
                    var lantern = new ShopItem { Name = "Lantern", Price = 9 };
                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                    try
                    {
                        lantern.Price = -4;
                        Console.WriteLine("The price changed.");
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Refused a negative price.");
                    }

                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold");

                    class ShopItem
                    {
                        public required string Name { get; init; }

                        public int Price
                        {
                            get;
                            set
                            {
                                if (value < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                                }

                                field = value;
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
                Id = "2.2.8.d1",
                Prompt = "Health should never go below 0, but this prints `Health: -15`. The `Health` property clamps, so why doesn't it work? Look at how `TakeHit` changes health.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.TakeHit(40);
                    hero.TakeHit(75);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, 100);
                        }

                        public void TakeHit(int damage)
                        {
                            _health -= damage;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 0",
                Hint = "TakeHit writes straight to the private field, so the setter never runs. Go through the property instead.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeHit(40);
                    hero.TakeHit(75);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 100;

                        public int Health
                        {
                            get => _health;
                            set => _health = Math.Clamp(value, 0, 100);
                        }

                        public void TakeHit(int damage)
                        {
                            Health -= damage;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.8.d2",
                Prompt = "Setting the rope's price to 12 should work, but the program stops with an **ArgumentOutOfRangeException** saying a price can't be negative. 12 isn't negative: the check is the wrong way round.",
                BrokenCode = """
                    var rope = new ShopItem { Name = "Rope" };
                    rope.Price = 12;
                    Console.WriteLine($"{rope.Name}: {rope.Price} gold");

                    class ShopItem
                    {
                        public required string Name { get; init; }

                        public int Price
                        {
                            get;
                            set
                            {
                                if (value > 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                                }

                                field = value;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Rope: 12 gold",
                Hint = "Read the condition aloud: \"if the value is greater than zero, refuse it\". Which values should actually be refused?",
                Solution = """
                    var rope = new ShopItem { Name = "Rope" };
                    rope.Price = 12;
                    Console.WriteLine($"{rope.Name}: {rope.Price} gold");

                    class ShopItem
                    {
                        public required string Name { get; init; }

                        public int Price
                        {
                            get;
                            set
                            {
                                if (value < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(value), "A price can't be negative.");
                                }

                                field = value;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A big hit would take health below zero. Which policy fits?",
                null,
                ["Clamp it to 0, because overshooting is normal play", "Throw an exception, because it's a bug", "Ignore the hit and keep the old health", "Store the negative number"],
                0,
                "Big hits happen all the time in a fight. Clamping keeps health sensible without treating play as an error."),
            new QuizQuestion(
                "A shop item is given a price of -5. Which policy fits?",
                null,
                ["Reject it by throwing, because a negative price can only come from a bug", "Clamp it to 0 and carry on", "Store it: prices can be anything", "Silently keep the old price"],
                0,
                "Clamping would hide the bug and give the item away. Failing fast points straight at the cause."),
            new QuizQuestion(
                "Why is a setter that silently keeps the old value a bad idea?",
                null,
                ["The caller believes the change worked, so the bug stays hidden", "It's slower than throwing", "C# doesn't allow it", "It makes the property read-only"],
                0,
                "Clamp, normalise or reject, so what happened is never a secret."),
            new QuizQuestion(
                "What does `Math.Clamp(130, 0, 100)` return?",
                null,
                ["100", "130", "0", "30"],
                0,
                "130 is above the top of the range, so Clamp returns the maximum."),
            new QuizQuestion(
                "Why is spending gold a `TrySpend` method rather than a `Gold` setter?",
                null,
                ["Not having enough is normal play, so the caller needs to know whether it worked", "Setters can't subtract", "Methods are always faster than properties", "Gold can't have a setter"],
                0,
                "A bool result lets the caller react, like TryParse. A setter can't report failure without throwing."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.8.c1", "What are the three ways a setter can handle a bad value?", "Clamp it into range, normalise it into a standard form, or reject it by throwing an exception."),
            new RecapCard("2.2.8.c2", "When should a setter throw instead of clamping?", "When the value can only come from a bug, like a negative price. Failing fast points straight at the cause."),
            new RecapCard("2.2.8.c3", "Name two ways a value can skip a setter's validation.", "A property initializer stores straight into the field, and code inside the class can write to a private field directly."),
            new RecapCard("2.2.8.c4", "What should you use when a change can fail in normal play, like buying without enough gold?", "A method that reports what happened, such as bool TrySpend(int cost), not a setter."),
        ],
    };

    private static LessonContent PartialProperties() => new()
    {
        LessonId = "2.2.9",
        Concept = """
            A class can be written in several pieces with the `partial` keyword. Each piece starts `partial class Hero`, and the compiler joins them into one class. Unit 2.12 covers partial classes in depth. Since C# 13, a single property can be split too. A **partial property** has two halves:

            - The **declaring declaration** says the property exists: its type, its name and its accessors, with no bodies. It looks like an auto-property with `partial` added.
            - The **implementing declaration** gives the accessors their bodies.

            ```
            partial class Hero
            {
                public partial string Name { get; set; }
            }

            partial class Hero
            {
                private string _name = "";

                public partial string Name
                {
                    get => _name;
                    set => _name = value.Trim();
                }
            }
            ```

            Callers can't tell the difference: `hero.Name = " Ilsa ";` works exactly as it would with any other property.

            **Why split a property?** Mostly for **source generators**: tools that run inside the compiler and write extra C# for you. You write the declaring half, often with an attribute saying what you want, and the generator writes the implementing half. .NET's own generator for regular expressions works this way, and app frameworks use it to write the repetitive code that tells a screen a value has changed. Sharpen doesn't run generators, so in this lesson you write both halves yourself. That's the best way to learn the rules, and it means generated code won't be a mystery when you meet it.

            **An analogy.** An architect draws a room on the plan: "Armoury, two doors". Later, a builder builds it. The plan is the declaring declaration and the room is the implementing one. If the builder adds a third door or leaves one out, the room doesn't match the plan, and the inspector, the compiler, won't sign it off.

            **The rules:**

            - Every piece of the class must say `partial`. Leave it off one and you get **CS0260**: missing partial modifier on declaration of type 'Hero'; another partial declaration of this type exists.
            - There's exactly one declaring declaration and one implementing declaration.
            - The two halves must match: the same type, the same name, the same access such as `public`, and the same accessors. If one has `get; set;`, the other needs `get` and `set`, not `init`.
            - The implementing half must give its accessors bodies. Written as `{ get; set; }`, it would just be a second declaring half.
            - In real projects, the halves usually live in different files, one of them written by the generator.

            **When to write one yourself.** Hardly ever by hand: an ordinary property is simpler. Partial properties earn their keep when a generator writes one half. Partial methods (unit 2.12) work the same way, and C# 14 added partial events and constructors too.
            """,
        UnderTheHood = """
            Partial types and members only exist while the code is being compiled. The compiler collects every piece of a partial class, from every file, and builds a single class from them. For a partial property, it pairs the declaring half with the implementing half by name, checks that they agree, and produces one ordinary property with the same `get_Name` and `set_Name` methods as any other. Nothing in the compiled program records that it was ever split.

            **How a source generator fits in.** When you build, the compiler parses your code and hands a model of it to each generator. A generator can look for, say, partial properties marked with its attribute, and return new source text. That text joins the same compilation and is compiled alongside your own files, so its implementing declarations meet your declaring ones. Generated files usually end in `.g.cs`, and code editors on a computer let you open them to read what was written.

            **Why bodies tell the halves apart.** `{ get; set; }` on a partial property always means "declaring". If both halves were written that way, there would be two declarations and no implementation, and the compiler would report an error. Giving the implementing half bodies is what marks it as the implementation.

            **Where attributes go.** Attributes and documentation comments usually sit on the declaring half, which is the half people read. A generator reads those attributes to decide what to write.
            """,
        Examples =
        [
            new WorkedExample(
                "Two halves, one property",
                """
                var hero = new Hero();
                hero.Name = "   Ilsa ";
                Console.WriteLine($"[{hero.Name}]");

                // The half you'd write: what the property is.
                partial class Hero
                {
                    public partial string Name { get; set; }
                }

                // The half a generator would usually write: how it works.
                partial class Hero
                {
                    private string _name = "";

                    public partial string Name
                    {
                        get => _name;
                        set => _name = value.Trim();
                    }
                }
                """,
                """
                This prints `[Ilsa]`.

                - Both pieces of `Hero` say `partial`, so the compiler joins them into one class.
                - The first piece declares `Name`: a public string with `get` and `set`.
                - The second piece implements it, trimming spaces on the way in.

                The top of the program can't tell `Name` was ever split. Try deleting `partial` from the second `class Hero` and read the CS0260 error.
                """),
            new WorkedExample(
                "What a generator might write for you",
                """
                var companion = new Companion();
                companion.Loyalty = 60;
                companion.Loyalty = 75;
                companion.Stance = "protect";

                // You write the declarations.
                partial class Companion
                {
                    public partial int Loyalty { get; set; }
                    public partial string Stance { get; set; }
                }

                // A generator would write this repetitive part.
                partial class Companion
                {
                    private int _loyalty;
                    private string _stance = "hold";

                    public partial int Loyalty
                    {
                        get => _loyalty;
                        set
                        {
                            Console.WriteLine($"Loyalty changed: {_loyalty} -> {value}");
                            _loyalty = value;
                        }
                    }

                    public partial string Stance
                    {
                        get => _stance;
                        set
                        {
                            Console.WriteLine($"Stance changed: {_stance} -> {value}");
                            _stance = value;
                        }
                    }
                }
                """,
                """
                This prints:

                ```
                Loyalty changed: 0 -> 60
                Loyalty changed: 60 -> 75
                Stance changed: hold -> protect
                ```

                Look at how alike the two implementations are: same shape, different names. Writing that by hand for twenty properties would be dull and easy to get wrong. That's exactly the kind of code generators write, while you only write the two short declarations at the top.

                Real generators for app screens send a "this changed" message instead of printing, so the screen can redraw itself.
                """),
            new WorkedExample(
                "A get-only partial property",
                """
                var wolf = new Monster { Health = 12 };
                Console.WriteLine($"Alive: {wolf.IsAlive}");

                wolf.Health -= 12;
                Console.WriteLine($"Alive: {wolf.IsAlive}");

                partial class Monster
                {
                    public int Health { get; set; }
                    public partial bool IsAlive { get; }
                }

                partial class Monster
                {
                    public partial bool IsAlive
                    {
                        get => Health > 0;
                    }
                }
                """,
                """
                This prints `Alive: True`, then `Alive: False`.

                - The declaring half says `IsAlive` has only a `get`, so the implementing half has only a `get` too.
                - The implementation is a computed property (lesson 2.2.6): it needs no field at all.
                - A piece of a partial class can hold ordinary members too, like `Health`.

                Try adding `set => ...` to the implementing half only, and the compiler will tell you the halves no longer match.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Gold = 25;
                hero.Gold += 10;
                Console.WriteLine(hero.Gold);

                partial class Hero
                {
                    public partial int Gold { get; set; }
                }

                partial class Hero
                {
                    private int _gold;

                    public partial int Gold
                    {
                        get => _gold;
                        set => _gold = Math.Max(0, value);
                    }
                }
                """,
                "What does this print?",
                ["35", "25", "10", "An error, because Gold is declared twice"],
                0,
                "The two halves make one ordinary property. 25 + 10 is 35, which passes the Math.Max check."),
            new PredictQuestion(
                """
                Console.WriteLine("Ready");

                partial class Hero
                {
                    public partial string Title { get; set; }
                }

                class Hero
                {
                    private string _title = "";

                    public partial string Title
                    {
                        get => _title;
                        set => _title = value;
                    }
                }
                """,
                "Does this compile?",
                ["No: CS0260, because the second piece of Hero is missing partial", "Yes: partial is only needed on one piece", "No: CS0102, because Title is declared twice", "Yes, and it prints Ready"],
                0,
                "Every piece of a partial class must say partial. Without it, the second piece looks like a second, separate class called Hero."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Write the implementing half",
                Prompt = "The declaring half of `Name` is written. In the second piece of the class, write the implementing half: `public partial string Name` with `get => _name;` and `set => _name = value;`. It should print `Hero: Odalys`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Odalys";
                    Console.WriteLine($"Hero: {hero.Name}");

                    partial class Hero
                    {
                        public partial string Name { get; set; }
                    }

                    partial class Hero
                    {
                        private string _name = "";

                        // Write the implementing half of Name here.
                    }
                    """,
                ExpectedOutput = "Hero: Odalys",
                MustContain = ["get => _name;", "set => _name = value;"],
                Hint = "It looks like a full property from lesson 2.2.2, with partial after public.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Odalys";
                    Console.WriteLine($"Hero: {hero.Name}");

                    partial class Hero
                    {
                        public partial string Name { get; set; }
                    }

                    partial class Hero
                    {
                        private string _name = "";

                        public partial string Name
                        {
                            get => _name;
                            set => _name = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "One class, two pieces",
                Prompt = "`Hero` is written in two pieces. Add a method `public void Heal(int amount)` to the second piece that adds `amount` to `Health`, which lives in the first piece. It should print `Health: 75`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Heal(25);
                    Console.WriteLine($"Health: {hero.Health}");

                    partial class Hero
                    {
                        public int Health { get; set; } = 50;
                    }

                    partial class Hero
                    {
                        // Add Heal here.
                    }
                    """,
                ExpectedOutput = "Health: 75",
                MustContain = ["void Heal(int amount)"],
                Hint = "Both pieces are the same class once compiled, so code in one piece can use members from the other as if they were side by side.",
                Solution = """
                    var hero = new Hero();
                    hero.Heal(25);
                    Console.WriteLine($"Health: {hero.Health}");

                    partial class Hero
                    {
                        public int Health { get; set; } = 50;
                    }

                    partial class Hero
                    {
                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Write the declaring half",
                Prompt = "The implementing half of `Gold` exists, but the declaring half is missing. Add `public partial int Gold { get; set; }` to the first piece of the class. It should print `Gold: 45`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Gold += 45;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    partial class Purse
                    {
                        // Declare Gold here.
                    }

                    partial class Purse
                    {
                        private int _gold;

                        public partial int Gold
                        {
                            get => _gold;
                            set => _gold = Math.Max(0, value);
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 45",
                MustContain = ["public partial int Gold { get; set; }"],
                Hint = "The declaring half looks like an auto-property with partial added, and no bodies.",
                Solution = """
                    var purse = new Purse();
                    purse.Gold += 45;
                    Console.WriteLine($"Gold: {purse.Gold}");

                    partial class Purse
                    {
                        public partial int Gold { get; set; }
                    }

                    partial class Purse
                    {
                        private int _gold;

                        public partial int Gold
                        {
                            get => _gold;
                            set => _gold = Math.Max(0, value);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Change only the implementation",
                Prompt = "Quest ids should be tidied as they're stored. Change the implementing half so its setter stores `value.Trim().ToUpper()`. The declaring half doesn't change. It should print `Z05-Q020`.",
                StarterCode = """
                    var quest = new Quest();
                    quest.Id = " z05-q020 ";
                    Console.WriteLine(quest.Id);

                    partial class Quest
                    {
                        public partial string Id { get; set; }
                    }

                    partial class Quest
                    {
                        private string _id = "";

                        public partial string Id
                        {
                            get => _id;
                            set => _id = value;
                        }
                    }
                    """,
                ExpectedOutput = "Z05-Q020",
                MustContain = ["value.Trim().ToUpper()"],
                Hint = "Rules about how a property behaves live in the implementing half. The declaring half only says what exists.",
                Solution = """
                    var quest = new Quest();
                    quest.Id = " z05-q020 ";
                    Console.WriteLine(quest.Id);

                    partial class Quest
                    {
                        public partial string Id { get; set; }
                    }

                    partial class Quest
                    {
                        private string _id = "";

                        public partial string Id
                        {
                            get => _id;
                            set => _id = value.Trim().ToUpper();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A get-only pair",
                Prompt = "Add a partial property `IsAlive` that's get-only in both halves. Declare `public partial bool IsAlive { get; }` in the first piece, and implement it in the second piece with `get => Health > 0;`. It should print `Alive: True`, then `Alive: False`.",
                StarterCode = """
                    var bat = new Monster { Health = 6 };
                    Console.WriteLine($"Alive: {bat.IsAlive}");
                    bat.Health -= 6;
                    Console.WriteLine($"Alive: {bat.IsAlive}");

                    partial class Monster
                    {
                        public int Health { get; set; }
                    }

                    partial class Monster
                    {
                    }
                    """,
                ExpectedOutput = "Alive: True\nAlive: False",
                MustContain = ["public partial bool IsAlive { get; }", "get => Health > 0;"],
                Hint = "The implementing half is public partial bool IsAlive with braces holding a single get accessor.",
                Solution = """
                    var bat = new Monster { Health = 6 };
                    Console.WriteLine($"Alive: {bat.IsAlive}");
                    bat.Health -= 6;
                    Console.WriteLine($"Alive: {bat.IsAlive}");

                    partial class Monster
                    {
                        public int Health { get; set; }
                        public partial bool IsAlive { get; }
                    }

                    partial class Monster
                    {
                        public partial bool IsAlive
                        {
                            get => Health > 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Matching accessors",
                Prompt = "The declaring half says `Name` is `{ get; init; }`, but the implementing half has `set`, so the halves don't match and the program won't compile. Change the implementing half to use `init`, so the program prints `Sable`.",
                StarterCode = """
                    var sable = new Companion { Name = "Sable" };
                    Console.WriteLine(sable.Name);

                    partial class Companion
                    {
                        public partial string Name { get; init; }
                    }

                    partial class Companion
                    {
                        private string _name = "";

                        public partial string Name
                        {
                            get => _name;
                            set => _name = value;
                        }
                    }
                    """,
                ExpectedOutput = "Sable",
                MustContain = ["init => _name = value;"],
                Hint = "Only one word in the implementing half needs to change.",
                Solution = """
                    var sable = new Companion { Name = "Sable" };
                    Console.WriteLine(sable.Name);

                    partial class Companion
                    {
                        public partial string Name { get; init; }
                    }

                    partial class Companion
                    {
                        private string _name = "";

                        public partial string Name
                        {
                            get => _name;
                            init => _name = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A generator-style change log",
                Prompt = "Write what a generator might write: implement the partial `Health` property so its setter prints `Health: `, the old value, ` -> ` and the new value, then stores the new value in `_health`. It should print `Health: 50 -> 38`, then `Health: 38 -> 50`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 12;
                    hero.Health += 12;

                    partial class Hero
                    {
                        public partial int Health { get; set; }
                    }

                    partial class Hero
                    {
                        private int _health = 50;

                        // Implement Health here.
                    }
                    """,
                ExpectedOutput = "Health: 50 -> 38\nHealth: 38 -> 50",
                MustContain = ["{value}", "_health = value;"],
                Hint = "Inside set, _health still holds the old value until you assign it. Print first, then store.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 12;
                    hero.Health += 12;

                    partial class Hero
                    {
                        public partial int Health { get; set; }
                    }

                    partial class Hero
                    {
                        private int _health = 50;

                        public partial int Health
                        {
                            get => _health;
                            set
                            {
                                Console.WriteLine($"Health: {_health} -> {value}");
                                _health = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two generated properties",
                Prompt = """
                    Declare and implement two partial properties on `Hero`, the way a generator pairs them. In the first piece, declare `public partial int Level { get; set; }` and `public partial int Xp { get; set; }`. In the second, implement them with the private fields provided. `Level` stays between 1 and 60, and `Xp` never goes below 0. Each setter works out the value it will store, prints a change line showing the old and stored values, then stores it. Don't change the top of the program. It should print:

                    ```
                    Level: 1 -> 2
                    Xp: 0 -> 140
                    Xp: 140 -> 0
                    Level: 2 -> 60
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Level++;
                    hero.Xp += 140;
                    hero.Xp -= 200;
                    hero.Level = 99;

                    partial class Hero
                    {
                        // Declare Level and Xp here.
                    }

                    partial class Hero
                    {
                        private int _level = 1;
                        private int _xp;

                        // Implement Level and Xp here.
                    }
                    """,
                ExpectedOutput = "Level: 1 -> 2\nXp: 0 -> 140\nXp: 140 -> 0\nLevel: 2 -> 60",
                MustContain = ["public partial int Level { get; set; }", "public partial int Xp { get; set; }", "Math.Clamp", "Math.Max"],
                Hint = "In each setter, store the checked value in a local variable first, such as int clamped = Math.Clamp(value, 1, 60); then print the old field and clamped, then assign.",
                Solution = """
                    var hero = new Hero();
                    hero.Level++;
                    hero.Xp += 140;
                    hero.Xp -= 200;
                    hero.Level = 99;

                    partial class Hero
                    {
                        public partial int Level { get; set; }
                        public partial int Xp { get; set; }
                    }

                    partial class Hero
                    {
                        private int _level = 1;
                        private int _xp;

                        public partial int Level
                        {
                            get => _level;
                            set
                            {
                                int clamped = Math.Clamp(value, 1, 60);
                                Console.WriteLine($"Level: {_level} -> {clamped}");
                                _level = clamped;
                            }
                        }

                        public partial int Xp
                        {
                            get => _xp;
                            set
                            {
                                int checkedXp = Math.Max(0, value);
                                Console.WriteLine($"Xp: {_xp} -> {checkedXp}");
                                _xp = checkedXp;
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
                Id = "2.2.9.d1",
                Prompt = "Should print `Torches: 3`. The compiler says **CS0260: Missing partial modifier on declaration of type 'Pack'; another partial declaration of this type exists**.",
                BrokenCode = """
                    var pack = new Pack();
                    pack.Torches = 3;
                    Console.WriteLine($"Torches: {pack.Torches}");

                    class Pack
                    {
                        public partial int Torches { get; set; }
                    }

                    partial class Pack
                    {
                        private int _torches;

                        public partial int Torches
                        {
                            get => _torches;
                            set => _torches = Math.Max(0, value);
                        }
                    }
                    """,
                ExpectedOutput = "Torches: 3",
                Hint = "Compare the first line of each piece of Pack. Every piece needs the same keyword.",
                Solution = """
                    var pack = new Pack();
                    pack.Torches = 3;
                    Console.WriteLine($"Torches: {pack.Torches}");

                    partial class Pack
                    {
                        public partial int Torches { get; set; }
                    }

                    partial class Pack
                    {
                        private int _torches;

                        public partial int Torches
                        {
                            get => _torches;
                            set => _torches = Math.Max(0, value);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.9.d2",
                Prompt = "This should print `Sable the scout`, but it prints `scout the scout`. The halves match, so the compiler is happy. Find the slip in the implementing half.",
                BrokenCode = """
                    var sable = new Companion();
                    sable.Name = "Sable";
                    sable.Role = "scout";
                    Console.WriteLine($"{sable.Name} the {sable.Role}");

                    partial class Companion
                    {
                        public partial string Name { get; set; }
                        public partial string Role { get; set; }
                    }

                    partial class Companion
                    {
                        private string _name = "";
                        private string _role = "";

                        public partial string Name
                        {
                            get => _role;
                            set => _name = value;
                        }

                        public partial string Role
                        {
                            get => _role;
                            set => _role = value;
                        }
                    }
                    """,
                ExpectedOutput = "Sable the scout",
                Hint = "Check that each getter returns the same field its setter stores into.",
                Solution = """
                    var sable = new Companion();
                    sable.Name = "Sable";
                    sable.Role = "scout";
                    Console.WriteLine($"{sable.Name} the {sable.Role}");

                    partial class Companion
                    {
                        public partial string Name { get; set; }
                        public partial string Role { get; set; }
                    }

                    partial class Companion
                    {
                        private string _name = "";
                        private string _role = "";

                        public partial string Name
                        {
                            get => _name;
                            set => _name = value;
                        }

                        public partial string Role
                        {
                            get => _role;
                            set => _role = value;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What are the two halves of a partial property?",
                null,
                ["A declaring half with no bodies, and an implementing half with bodies", "A getter and a setter", "A public half and a private half", "A field and a property"],
                0,
                "The declaring half says what exists. The implementing half says how it works."),
            new QuizQuestion(
                "What are partial properties mainly for?",
                null,
                ["Letting a source generator write the implementation of a property you declare", "Making properties faster", "Sharing one property between two different classes", "Making a property read-only"],
                0,
                "You declare the property, often with an attribute, and the generator writes the repetitive implementation."),
            new QuizQuestion(
                "The declaring half is `public partial string Name { get; set; }`. Which implementing half matches?",
                null,
                ["public partial string Name { get => _name; set => _name = value; }", "public partial string Name { get => _name; }", "public partial string Name { get => _name; init => _name = value; }", "public partial string Name { get; set; }"],
                0,
                "It needs the same accessors with bodies. Written as { get; set; }, it would be a second declaring half."),
            new QuizQuestion(
                "What does CS0260 mean?",
                null,
                ["One piece of a partial class is missing the partial keyword", "The property has no setter", "Two properties share a name", "The class has no constructor"],
                0,
                "Every piece of a partial type must say partial."),
            new QuizQuestion(
                "In the compiled program, what does a partial property look like?",
                null,
                ["Like any other property, with one get method and one set method", "Like two separate properties", "Like a public field", "Like a method called partial"],
                0,
                "The halves are joined while compiling. Nothing in the running program knows the property was split."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.9.c1", "What is a partial property?", "A property split into a declaring declaration (no bodies) and an implementing declaration (with bodies), inside a partial class."),
            new RecapCard("2.2.9.c2", "Why do partial properties exist?", "So a source generator can write a property's implementation while you write its declaration."),
            new RecapCard("2.2.9.c3", "What must match between the two halves?", "The type, the name, the access and the accessors: get, set or init."),
        ],
    };
}
