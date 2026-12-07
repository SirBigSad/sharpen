namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.2, Keeping objects safe: public and private, encapsulation, the rules an object keeps, readonly fields and
/// choosing what other code can see, for someone who has just written their first classes in unit 2.1. Fields get their
/// starting values where they're declared, because constructors only arrive in unit 2.4.
/// </summary>
internal static class Unit_2_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        PublicAndPrivate(),
        HidingFieldsShowingMethods(),
        RulesAnObjectKeeps(),
        ReadonlyFields(),
        DecidingWhatOthersCanSee(),
        ProjectTheLockedChest(),
    ];

    private static LessonContent PublicAndPrivate() => new()
    {
        LessonId = "2.2.1",
        Concept = """
            A public field can be read and changed by any code, anywhere in the program. That's handy while you're learning, but it means nothing protects an object's state: one wrong line, anywhere, can put nonsense in it. This lesson shows the keyword that stops that.

            An **access modifier** is a keyword at the start of a member that says which code may use it. You met the first one in lesson 1.13.1: `public`, which lets code anywhere use the member. Its opposite is **private**. A private member can only be used by code inside its own class.

            **Why you'd want it.** Picture a hero whose gold is a public field. A line in the shop, one in a quest and one at the inn can all change it, and one day the hero has -40 gold. To find out why, you'd have to search every line of the game. Make the field private, and only the Hero class's own code can change it, so there's only one place to look.

            Think of an inn. The common room is public: anyone can walk in. The kitchen is private: only the staff go in there. Guests still get their supper. They ask at the bar, and the staff fetch it from the kitchen.

            **A class with a private field:**

            ```
            var hero = new Hero();
            hero.Earn(30);
            hero.Earn(12);
            hero.ShowGold();

            class Hero
            {
                private int _gold = 0;

                public void Earn(int amount)
                {
                    _gold += amount;
                }

                public void ShowGold()
                {
                    Console.WriteLine($"Gold: {_gold}");
                }
            }
            ```

            ```text
            Gold: 42
            ```

            **Piece by piece:**

            - `private int _gold = 0;` is a field like the ones in unit 2.1, with `private` in front. Only code between Hero's braces can use it.
            - The name starts with an underscore. That's how C# programmers name private fields: an underscore, then camelCase. Wherever you see `_gold`, you know it's a private field of the class you're reading.
            - Earn and ShowGold are public, so the code at the top can call them. They're inside Hero, so they can use `_gold`. They're the bar, and `_gold` is the kitchen.
            - At the top, `hero.Earn(30)` is allowed, but `hero._gold = 9999;` isn't. The compiler stops it before the program runs.

            **Methods can be private too.** A method that only the class's own methods use, such as a small sum they share, is a private helper. Code outside can't call it, so you can change it whenever you like without breaking anything outside the class.

            **The rules:**

            1. Start every member with `public` or `private`.
            2. Code inside a class can use all of its members, public and private.
            3. Code outside a class can only use its public members.
            4. A member with no access modifier is private. That's why, in lesson 1.13.1, leaving out `public` hid a method. Write `private` anyway, so nobody reading has to remember the rule.

            **Common mistakes:**

            - Using a private member from outside its class: **CS0122**, 'Hero._gold' is inaccessible due to its protection level. The member is there, but it's private. Use one of the class's public methods instead.
            - Forgetting `public` on a method that code outside calls. With no modifier it's private, so you get the same **CS0122**, naming the method.
            - Writing two, as in `public private int _gold`: **CS0107**, More than one protection modifier. A member has one access level, so keep one of the words.
            """,
        UnderTheHood = """
            The compiler does the checking. It knows every member's access modifier, and each time your code uses a member, it checks where that code is: inside the member's class, anything goes; outside it, only public members. A program that breaks the rule never runs, so the check costs nothing while the game is playing.

            `private` is about code, not objects. Code inside Hero can use the private fields of any Hero, not only the one it's running for. That comes in handy once objects are handed to each other's methods, in unit 2.5.

            `private` keeps out mistakes, not people. Anyone with your program's files can look inside them with the right tools. What access modifiers protect is your design: a line in the shop can't change the gold by accident, months after you've forgotten how gold works.

            Classes have access modifiers too. A class with nothing in front, like Hero, can be used by all the code in your program, and unit 2.16 explains its modifier. Until then, `class Hero` with nothing in front is all you need.

            Well-written Unity scripts, from Part 5, are classes like these: they keep their fields private and let other scripts in through a few public methods.
            """,
        Examples =
        [
            new WorkedExample(
                "A private field",
                """
                var hero = new Hero();
                hero.Earn(30);
                hero.Earn(12);
                hero.ShowGold();

                class Hero
                {
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public void ShowGold()
                    {
                        Console.WriteLine($"Gold: {_gold}");
                    }
                }
                """,
                """
                This prints `Gold: 42`.

                Line 1 makes a hero, whose `_gold` starts at 0. The two calls to Earn add 30 and then 12: Earn is inside Hero, so it's allowed to change `_gold`. ShowGold, also inside Hero, reads it and prints it.

                The code at the top never names `_gold`. It doesn't need to: the public methods do everything it wants.

                **Try this:** add `hero._gold = 9999;` as a new line under the first one, and run it. Read the error, CS0122, then take the line out again.
                """),
            new WorkedExample(
                "A private helper",
                """
                var forge = new Forge();
                forge.Strike();
                forge.Strike();
                forge.Strike();

                class Forge
                {
                    private int _strikes = 0;

                    public void Strike()
                    {
                        _strikes++;
                        Console.WriteLine($"Strike {_strikes}: {Sound()}");
                    }

                    private string Sound()
                    {
                        return _strikes % 3 == 0 ? "CLANG! The blade takes an edge." : "clink";
                    }
                }
                """,
                """
                This prints `Strike 1: clink`, `Strike 2: clink`, then `Strike 3: CLANG! The blade takes an edge.`

                Strike is public: it's what the smith does, so the code at the top calls it. Sound is private. It's how the forge decides what each strike sounds like, and nothing outside needs to know. Strike calls it by its name alone, because they're in the same class.

                Because Sound is private, you could change its rule tomorrow, to every fourth strike, say, and no code outside Forge would need to change.

                **Try this:** add `Console.WriteLine(forge.Sound());` at the end of the statements at the top, and read the error. It's CS0122 again, naming the method this time.
                """),
            new WorkedExample(
                "Each object keeps its own",
                """
                var ayla = new Hero();
                var bram = new Hero();
                ayla.Earn(25);
                bram.Earn(8);
                ayla.Earn(5);
                ayla.ShowGold("Ayla");
                bram.ShowGold("Bram");

                class Hero
                {
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public void ShowGold(string name)
                    {
                        Console.WriteLine($"{name} has {_gold} gold.");
                    }
                }
                """,
                """
                This prints `Ayla has 30 gold.` and then `Bram has 8 gold.`

                Each hero is a separate object, so each has its own `_gold`, as in lesson 2.1.6. Making the field private doesn't change that: it only changes which code can use it. Ayla's Earn adds to Ayla's gold, and Bram's to Bram's.

                ShowGold is handed the name to print, because the class doesn't keep one. Unit 2.4 shows how to give each object its own name as it's made.

                **Try this:** make a third hero, Cole, who earns 50, and show his gold too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest();
                Console.WriteLine(chest._coins);

                class Chest
                {
                    private int _coins = 25;
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: _coins is private, so code outside Chest can't use it", "It prints 25", "It prints 0", "Error CS0103: _coins doesn't exist"],
                0,
                "The field exists, but it's private, so only code inside Chest can use it. The top of the program is outside the class."),
            new PredictQuestion(
                """
                var chest = new Chest();
                chest.Open();

                class Chest
                {
                    private int _coins = 25;

                    public void Open()
                    {
                        Console.WriteLine($"Inside: {_coins} coins");
                    }
                }
                """,
                "What does this print?",
                ["Inside: 25 coins", "Error CS0122: Open can't use the private _coins", "Inside: 0 coins", "Inside: _coins coins"],
                0,
                "Open is inside Chest, so it can use the private field. The top of the program only calls Open, which is public."),
            new PredictQuestion(
                """
                var bell = new Bell();
                bell.Ring();

                class Bell
                {
                    void Ring()
                    {
                        Console.WriteLine("Dong!");
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: Ring has no access modifier, so it's private", "It prints Dong!", "Error CS0103: Ring doesn't exist", "It runs but prints nothing"],
                0,
                "A member written with no access modifier is private, so the top of the program can't call it. Writing public in front of void fixes it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Lock the gold",
                Prompt = "Any code can change this hero's gold, because the field is public. Make it private, and rename it `_gold`, the way private fields are named, everywhere it's used. The program should still print `Gold: 50`, because the code at the top only uses the public methods.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Earn(20);
                    hero.Earn(30);
                    hero.ShowGold();

                    class Hero
                    {
                        public int gold = 0;

                        public void Earn(int amount)
                        {
                            gold += amount;
                        }

                        public void ShowGold()
                        {
                            Console.WriteLine($"Gold: {gold}");
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["private int _gold"],
                Hint = "Change public to private on the field's line, then put an underscore in front of the name in all three places it appears.",
                Solution = """
                    var hero = new Hero();
                    hero.Earn(20);
                    hero.Earn(30);
                    hero.ShowGold();

                    class Hero
                    {
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            _gold += amount;
                        }

                        public void ShowGold()
                        {
                            Console.WriteLine($"Gold: {_gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A lantern from scratch",
                Prompt = """
                    Write a class `Lantern` with a private field `_oil` that starts at 3, and a public method `Burn` that takes one away and prints how much is left. Make a lantern and burn it twice:

                    ```text
                    The lantern flickers. Oil left: 2
                    The lantern flickers. Oil left: 1
                    ```
                    """,
                ExpectedOutput = "The lantern flickers. Oil left: 2\nThe lantern flickers. Oil left: 1",
                MustContain = ["private int _oil", "public void Burn("],
                MustNotContain = ["left: 2", "left: 1"],
                Hint = "Copy the shape of the first example: a private field with a starting value, and a public method that changes it and then prints it.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn();
                    lantern.Burn();

                    class Lantern
                    {
                        private int _oil = 3;

                        public void Burn()
                        {
                            _oil--;
                            Console.WriteLine($"The lantern flickers. Oil left: {_oil}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Through the bar, not the kitchen",
                Prompt = "This program won't run. Sharpen reports **CS0122**: 'Hero._health' is inaccessible due to its protection level. Keep the field private, and change the second line to use the public `Drink` method instead, so the program prints `Health: 80`.",
                StarterCode = """
                    var hero = new Hero();
                    hero._health += 30;
                    hero.ShowHealth();

                    class Hero
                    {
                        private int _health = 50;

                        public void Drink(int healing)
                        {
                            _health += healing;
                        }

                        public void ShowHealth()
                        {
                            Console.WriteLine($"Health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 80",
                MustContain = ["private int _health", ".Drink(30)"],
                MustNotContain = ["hero._health"],
                Hint = "Code outside the class can't touch _health, but it can call Drink and hand it the amount to heal.",
                Solution = """
                    var hero = new Hero();
                    hero.Drink(30);
                    hero.ShowHealth();

                    class Hero
                    {
                        private int _health = 50;

                        public void Drink(int healing)
                        {
                            _health += healing;
                        }

                        public void ShowHealth()
                        {
                            Console.WriteLine($"Health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A private helper",
                Prompt = """
                    The smith is having a sale: everything costs 10% less. Write a class `Smithy` with a private helper method `Discount`, which takes a price and hands back `price * 90 / 100`, and a public method `ShowPrice`, which takes an item's name and its price and prints the sale price, using Discount. Show the sword, at 100 gold, and the shield, at 50 gold:

                    ```text
                    Sword: 90 gold
                    Shield: 45 gold
                    ```
                    """,
                ExpectedOutput = "Sword: 90 gold\nShield: 45 gold",
                MustContain = ["private int Discount(", "public void ShowPrice("],
                MustNotContain = ["90 gold", "45"],
                Hint = "Discount can be one line with =>. Inside ShowPrice, call it by its name alone, inside the braces of the $ string.",
                Solution = """
                    var smithy = new Smithy();
                    smithy.ShowPrice("Sword", 100);
                    smithy.ShowPrice("Shield", 50);

                    class Smithy
                    {
                        public void ShowPrice(string item, int price)
                        {
                            Console.WriteLine($"{item}: {Discount(price)} gold");
                        }

                        private int Discount(int price) => price * 90 / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the purse",
                Prompt = """
                    Without looking back, write a class `Purse` with a private field `_gold` that starts at 0, a public method `Add` that takes an amount and adds it, and a public method `Show` that prints what's inside. Add 15 gold, then 25, then show it:

                    ```text
                    Purse: 40 gold
                    ```
                    """,
                ExpectedOutput = "Purse: 40 gold",
                MustContain = ["private int _gold", "public void Add(", "public void Show("],
                MustNotContain = ["40"],
                Hint = "Three members: the private field with its starting value, then two public void methods. Add uses +=; Show uses Console.WriteLine with $.",
                Solution = """
                    var purse = new Purse();
                    purse.Add(15);
                    purse.Add(25);
                    purse.Show();

                    class Purse
                    {
                        private int _gold = 0;

                        public void Add(int amount)
                        {
                            _gold += amount;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Purse: {_gold} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Say what you mean",
                Prompt = """
                    This program won't run: Sharpen reports **CS0122** for 'Quiver.Shoot()'. None of the members has an access modifier, so they're all private. Write one on every member: the field and the helper `IsEmpty` stay private, and the method the top of the program calls becomes public. It should then print:

                    ```text
                    Twang! Arrows left: 1
                    Twang! Arrows left: 0
                    The quiver is empty.
                    ```
                    """,
                StarterCode = """
                    var quiver = new Quiver();
                    quiver.Shoot();
                    quiver.Shoot();
                    quiver.Shoot();

                    class Quiver
                    {
                        int _arrows = 2;

                        void Shoot()
                        {
                            if (IsEmpty())
                            {
                                Console.WriteLine("The quiver is empty.");
                                return;
                            }

                            _arrows--;
                            Console.WriteLine($"Twang! Arrows left: {_arrows}");
                        }

                        bool IsEmpty() => _arrows == 0;
                    }
                    """,
                ExpectedOutput = "Twang! Arrows left: 1\nTwang! Arrows left: 0\nThe quiver is empty.",
                MustContain = ["private int _arrows", "public void Shoot()", "private bool IsEmpty()"],
                Hint = "Each access modifier goes at the very start of its member: before int, before void and before bool.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Shoot();
                    quiver.Shoot();
                    quiver.Shoot();

                    class Quiver
                    {
                        private int _arrows = 2;

                        public void Shoot()
                        {
                            if (IsEmpty())
                            {
                                Console.WriteLine("The quiver is empty.");
                                return;
                            }

                            _arrows--;
                            Console.WriteLine($"Twang! Arrows left: {_arrows}");
                        }

                        private bool IsEmpty() => _arrows == 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two heroes, two purses",
                Prompt = """
                    Write a class `Hero` with a private field `_gold` that starts at 0, a public method `Loot` that adds an amount, and a public method `Report` that takes the hero's name and prints how much gold they have. Make two heroes. Ayla loots 12 and then 30, Bram loots 7, then report both:

                    ```text
                    Ayla has 42 gold.
                    Bram has 7 gold.
                    ```

                    Each hero is a separate object, so each has its own private `_gold`.
                    """,
                ExpectedOutput = "Ayla has 42 gold.\nBram has 7 gold.",
                MustContain = ["private int _gold", "public void Loot(", "public void Report(string"],
                MustNotContain = ["42", "has 7"],
                Hint = "Make two objects with new, one for each hero. Report prints the name it's handed and the object's own _gold.",
                Solution = """
                    var ayla = new Hero();
                    var bram = new Hero();
                    ayla.Loot(12);
                    ayla.Loot(30);
                    bram.Loot(7);
                    ayla.Report("Ayla");
                    bram.Report("Bram");

                    class Hero
                    {
                        private int _gold = 0;

                        public void Loot(int amount)
                        {
                            _gold += amount;
                        }

                        public void Report(string name)
                        {
                            Console.WriteLine($"{name} has {_gold} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The training dummy",
                Prompt = """
                    Write a class `Dummy` for the training yard. It keeps two private fields: how many hits it has taken and the total damage. It has:

                    - a public method `Hit`, which takes the damage, adds it to the totals and prints the hit;
                    - a private helper `Rating`, which hands back `Mighty` when the total damage is 40 or more, `Steady` when it's 20 or more, and `Keep practising` otherwise;
                    - a public method `Summary`, which prints the totals and the rating.

                    Hit it with each damage in `[7, 12, 5, 20]`, using a loop, then show the summary:

                    ```text
                    Hit 1: 7 damage
                    Hit 2: 12 damage
                    Hit 3: 5 damage
                    Hit 4: 20 damage
                    4 hits, 44 damage. Mighty
                    ```
                    """,
                ExpectedOutput = "Hit 1: 7 damage\nHit 2: 12 damage\nHit 3: 5 damage\nHit 4: 20 damage\n4 hits, 44 damage. Mighty",
                MustContain = ["private string Rating()", "public void Hit(int", "public void Summary()"],
                MustNotContain = ["44"],
                Hint = "Keep the array at the top and call Hit inside a foreach. Rating can be a switch expression with patterns, like >= 40, from lesson 1.12.3.",
                Solution = """
                    var dummy = new Dummy();
                    int[] blows = [7, 12, 5, 20];
                    foreach (int damage in blows)
                    {
                        dummy.Hit(damage);
                    }

                    dummy.Summary();

                    class Dummy
                    {
                        private int _hits = 0;
                        private int _totalDamage = 0;

                        public void Hit(int damage)
                        {
                            _hits++;
                            _totalDamage += damage;
                            Console.WriteLine($"Hit {_hits}: {damage} damage");
                        }

                        public void Summary()
                        {
                            Console.WriteLine($"{_hits} hits, {_totalDamage} damage. {Rating()}");
                        }

                        private string Rating() => _totalDamage switch
                        {
                            >= 40 => "Mighty",
                            >= 20 => "Steady",
                            _ => "Keep practising",
                        };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.1.d1",
                Prompt = "This should print `The fire crackles.` Sharpen reports **CS0122**: 'Campfire.Light()' is inaccessible due to its protection level, yet nothing in the code says private. Fix it.",
                BrokenCode = """
                    var fire = new Campfire();
                    fire.Light();

                    class Campfire
                    {
                        void Light()
                        {
                            Console.WriteLine("The fire crackles.");
                        }
                    }
                    """,
                ExpectedOutput = "The fire crackles.",
                Hint = "A member with no access modifier is private. Code outside the class needs to light the fire.",
                Solution = """
                    var fire = new Campfire();
                    fire.Light();

                    class Campfire
                    {
                        public void Light()
                        {
                            Console.WriteLine("The fire crackles.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.1.d2",
                Prompt = "This should print `Gold: 15`, but Sharpen reports **CS0107**: More than one protection modifier. The field should be private. Fix it.",
                BrokenCode = """
                    var purse = new Purse();
                    purse.Add(15);
                    purse.Show();

                    class Purse
                    {
                        public private int _gold = 0;

                        public void Add(int amount)
                        {
                            _gold += amount;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Gold: {_gold}");
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 15",
                Hint = "A member has exactly one access level. Which of the two words should stay on the field?",
                Solution = """
                    var purse = new Purse();
                    purse.Add(15);
                    purse.Show();

                    class Purse
                    {
                        private int _gold = 0;

                        public void Add(int amount)
                        {
                            _gold += amount;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Gold: {_gold}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does private mean on a member?",
                null,
                ["Only code inside its own class can use it", "Only the first object made from the class can use it", "Nothing can ever change it", "Code anywhere can read it, but not change it"],
                0,
                "private limits which code can use the member: the code between its class's braces. That code can read it and change it."),
            new QuizQuestion(
                "What access does a method get when you write no access modifier?",
                null,
                ["private", "public", "It depends on the method's name", "None: leaving it out is an error"],
                0,
                "Members of a class are private unless you say otherwise. Writing private anyway makes it plain to anyone reading."),
            new QuizQuestion(
                "What does error CS0122 tell you?",
                null,
                ["The member exists, but its access modifier hides it from where you're using it", "The member doesn't exist", "The member's name is spelt wrong", "The class has no methods"],
                0,
                "CS0122 says the member is inaccessible due to its protection level. It's there, but private, so go through one of the class's public methods."),
            new QuizQuestion(
                "Why does a private field's name start with an underscore, as in _gold?",
                null,
                ["It's the convention, so private fields stand out wherever they're used", "The compiler needs it to make the field private", "Without it, the field would be public", "It makes the field faster to use"],
                0,
                "The underscore is a naming convention, not a rule the compiler checks. It's private because of the word private; the underscore lets readers see that at a glance."),
            new QuizQuestion(
                "Can Heal change _health here?",
                """
                class Hero
                {
                    private int _health = 30;

                    public void Heal()
                    {
                        _health += 10;
                    }
                }
                """,
                ["Yes: Heal is inside Hero, and code inside a class can use its private members", "No: private fields can never be changed", "Only if Heal is private too", "Only when it's called from inside Hero"],
                0,
                "private keeps out code from outside the class. Heal is a member of Hero, so it can read and change _health, and code outside can call Heal because it's public."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.1.c1", "What is an access modifier?", "A keyword such as public or private at the start of a member, saying which code may use it."),
            new RecapCard("2.2.1.c2", "What does private mean?", "Only code inside the member's own class can use it."),
            new RecapCard("2.2.1.c3", "What access does a member get with no modifier?", "private. Write private anyway, so nobody reading has to remember."),
            new RecapCard("2.2.1.c4", "What does CS0122 mean?", "You used a member whose access modifier hides it from your code. Go through a public method instead."),
            new RecapCard("2.2.1.c5", "How are private fields named?", "An underscore, then camelCase, such as _gold."),
        ],
    };

    private static LessonContent HidingFieldsShowingMethods() => new()
    {
        LessonId = "2.2.2",
        Concept = """
            Lesson 2.2.1 made one field private. This lesson makes that the way you write every class: all the fields private, and public methods as the only way in. It's called **encapsulation**: an object keeps its data inside it, and other code can change that data only through the object's methods.

            **Why you'd want it.** Gold changes all over a game: quest rewards, loot, the shop, the inn, repairs. If each of those changes a gold field itself, each does it its own way, and sooner or later one forgets something. Emberfall's design keeps a gold ledger, a record of every coin earned and spent, to check that the game's economy is fair. With encapsulation, gold can only change through two methods, Earn and Spend, so the ledger line is written in one place, and no change can skip it.

            Think of a shop's till. Customers never reach into it. They hand their coins over the counter, and the shopkeeper puts them in, writes the sale in the book and gives the change. Whatever happens to the money happens the shopkeeper's way.

            **A purse with a ledger:**

            ```
            var purse = new Purse();
            purse.Earn(50, "quest reward");
            purse.Spend(20, "new boots");
            purse.Earn(5, "wolf pelt");
            Console.WriteLine($"Purse: {purse.GetGold()} gold");

            class Purse
            {
                private int _gold = 0;

                public void Earn(int amount, string reason)
                {
                    _gold += amount;
                    Console.WriteLine($"+{amount} gold ({reason})");
                }

                public void Spend(int amount, string reason)
                {
                    _gold -= amount;
                    Console.WriteLine($"-{amount} gold ({reason})");
                }

                public int GetGold()
                {
                    return _gold;
                }
            }
            ```

            ```text
            +50 gold (quest reward)
            -20 gold (new boots)
            +5 gold (wolf pelt)
            Purse: 35 gold
            ```

            **Piece by piece:**

            - The field is private, so nothing outside Purse can change `_gold`.
            - Earn and Spend are the only ways the gold can change. Each one changes the field and writes its line of the ledger, so every change gets a line.
            - GetGold lets other code know the gold without being able to change it. It hands back the number, and changing that number outside changes nothing in the purse. Unit 2.3 shows properties, C#'s neater way to do this, but a method does the job.
            - The code at the top says what happens in the game, earning and spending, and never touches the field.

            **Name methods for what happens.** Earn, Spend, TakeDamage, Heal, Rest. Not a method like this:

            ```
            public void SetGold(int amount)
            {
                _gold = amount;
            }
            ```

            SetGold lets any code put any number in the field, which opens the door that private closed. A method named for something that happens in the game can do the right thing for it, every time.

            **The recipe:**

            1. Make every field private.
            2. For each thing other code needs to do, write a public method named for it.
            3. For each thing other code needs to know, write a public method that answers, such as GetGold or Describe.
            4. Keep everything else private.

            **Common mistakes:**

            - A public method that sets a field to anything it's given. It compiles, but the field might as well be public.
            - Reading a private field from outside its class: **CS0122**. Call the method that answers instead.
            - Leaving off the brackets: `int gold = purse.GetGold;` is **CS0428**, as in lesson 1.7.1. A method needs `()` to run, even when there's nothing between them.
            """,
        UnderTheHood = """
            Encapsulation shrinks the number of places that can change a field. When a gold field is public, any line in the game might change it, and a game has thousands of lines. When it's private, only Purse's own methods can, and only two of them do.

            That makes bugs easy to find. If the gold comes out wrong, put a breakpoint (lesson 1.6.2) on the first line inside Earn and another inside Spend. Every change to the gold, from anywhere in the game, stops there, with the amount and the reason ready to read.

            It also lets you change your mind. Suppose you later decide to count money in copper coins, 100 to a gold piece. Only Purse's insides change: the field and the sums in its methods. Every line of the game that calls Earn and Spend stays as it is. Lesson 2.2.5 looks at that closely.

            Calling a small method like GetGold isn't noticeably slower than reading a field. When the program runs, the JIT compiler (lesson 1.18.1) usually copies a method that small straight into the code that calls it.
            """,
        Examples =
        [
            new WorkedExample(
                "The ledger",
                """
                var purse = new Purse();
                purse.Earn(50, "quest reward");
                purse.Spend(20, "new boots");
                purse.Earn(5, "wolf pelt");
                Console.WriteLine($"Purse: {purse.GetGold()} gold");

                class Purse
                {
                    private int _gold = 0;

                    public void Earn(int amount, string reason)
                    {
                        _gold += amount;
                        Console.WriteLine($"+{amount} gold ({reason})");
                    }

                    public void Spend(int amount, string reason)
                    {
                        _gold -= amount;
                        Console.WriteLine($"-{amount} gold ({reason})");
                    }

                    public int GetGold()
                    {
                        return _gold;
                    }
                }
                """,
                """
                This prints three ledger lines, `+50 gold (quest reward)`, `-20 gold (new boots)` and `+5 gold (wolf pelt)`, then `Purse: 35 gold`.

                Each call at the top says what happened and why. Inside, Earn and Spend each change `_gold` and print a line, so there's no way to change the gold without a line appearing. The last statement asks the purse for its gold with GetGold, which hands back 50 - 20 + 5.

                **Try this:** add a fourth call at the top, spending 3 gold on a bridge toll. Its ledger line appears without you writing one, because Spend writes it.
                """),
            new WorkedExample(
                "Health that changes through methods",
                """
                var hero = new Hero();
                hero.TakeDamage(12);
                hero.TakeDamage(7);
                hero.Heal(10);
                Console.WriteLine(hero.Describe());

                class Hero
                {
                    private int _health = 60;
                    private int _hitsTaken = 0;

                    public void TakeDamage(int amount)
                    {
                        _health -= amount;
                        _hitsTaken++;
                        Console.WriteLine($"Ouch! {amount} damage.");
                    }

                    public void Heal(int amount)
                    {
                        _health += amount;
                        Console.WriteLine($"You drink a potion: +{amount} health.");
                    }

                    public string Describe() => $"Health: {_health}. Hits taken: {_hitsTaken}.";
                }
                """,
                """
                This prints `Ouch! 12 damage.`, `Ouch! 7 damage.`, `You drink a potion: +10 health.` and then `Health: 51. Hits taken: 2.`

                TakeDamage does two jobs every time: it lowers the health and counts the hit. Because it's the only way to take damage, the count can never fall behind. If code at the top changed the health itself, it would have to remember to count the hit too.

                Describe answers a question, "how is the hero?", with a line of text built from both private fields.

                **Try this:** add a private field that counts potions drunk, and put it in Describe's line.
                """),
            new WorkedExample(
                "Asking for a number",
                """
                var purse = new Purse();
                purse.Earn(30);

                int price = 25;
                if (purse.GetGold() >= price)
                {
                    purse.Spend(price);
                    Console.WriteLine("You buy the lantern.");
                }

                Console.WriteLine($"Gold left: {purse.GetGold()}");

                class Purse
                {
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public void Spend(int amount)
                    {
                        _gold -= amount;
                    }

                    public int GetGold() => _gold;
                }
                """,
                """
                This prints `You buy the lantern.` and then `Gold left: 5`.

                The code at the top needs to know the gold to decide, so it asks with GetGold, written here in one line with =>. It gets a copy of the number: it can compare it, print it or store it, but nothing it does to that copy changes the purse.

                Notice that the check "can I afford it?" is at the top, outside the class. Every place in the game that spends gold would have to remember it. Lesson 2.2.3 moves the check inside Spend, so it can't be forgotten.

                **Try this:** change the price to 35 and run it. The lantern isn't bought, and the gold stays at 30.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var purse = new Purse();
                int gold = purse.GetGold();
                gold = 1000;
                Console.WriteLine(purse.GetGold());

                class Purse
                {
                    private int _gold = 20;

                    public int GetGold() => _gold;
                }
                """,
                "What does this print?",
                ["20", "1000", "Error CS0122: _gold is private", "0"],
                0,
                "GetGold hands back a copy of the number. Changing the variable gold at the top changes that copy, not the purse's private field."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Earn(10);
                hero.Earn(5);

                class Hero
                {
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                        Console.WriteLine($"Gold: {_gold}");
                    }
                }
                """,
                "What does this print?",
                ["Gold: 10, then Gold: 15", "Gold: 15, once", "Gold: 10, then Gold: 5", "Nothing: _gold is private"],
                0,
                "Earn prints after every change, so each call prints the running total. The field is private, but Earn is inside the class, so it can use it."),
            new PredictQuestion(
                """
                var torch = new Torch();
                int turns = torch.GetTurns;
                Console.WriteLine(turns);

                class Torch
                {
                    private int _turns = 5;

                    public int GetTurns() => _turns;
                }
                """,
                "What happens when you run this?",
                ["Error CS0428: GetTurns needs its brackets to run", "It prints 5", "Error CS0122: GetTurns is private", "It prints 0"],
                0,
                "Without brackets, torch.GetTurns names the method but doesn't call it. A method needs () to run: torch.GetTurns()."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Hide the health",
                Prompt = "The code at the top changes the hero's health field itself. Make the field private, named `_health`, add a public method `TakeDamage` that takes an amount and subtracts it, and use it at the top instead. The program should still print `Health: 33`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.health -= 12;
                    hero.health -= 15;
                    hero.ShowHealth();

                    class Hero
                    {
                        public int health = 60;

                        public void ShowHealth()
                        {
                            Console.WriteLine($"Health: {health}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 33",
                MustContain = ["private int _health", "public void TakeDamage(int", ".TakeDamage(12)", ".TakeDamage(15)"],
                Hint = "TakeDamage has one line inside: _health -= amount;. At the top, hero.TakeDamage(12); replaces hero.health -= 12;.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(12);
                    hero.TakeDamage(15);
                    hero.ShowHealth();

                    class Hero
                    {
                        private int _health = 60;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                        }

                        public void ShowHealth()
                        {
                            Console.WriteLine($"Health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A quiver of your own",
                Prompt = """
                    Write a class `Quiver` that keeps its arrows in a private field `_arrows`, starting at 10. Give it two public methods: `Shoot`, which uses one arrow and prints how many are left, and `Refill`, which takes a number of arrows, adds them and prints the new count. Shoot twice, refill 5, then shoot once more:

                    ```text
                    Twang! Arrows left: 9
                    Twang! Arrows left: 8
                    You refill the quiver: 13 arrows.
                    Twang! Arrows left: 12
                    ```
                    """,
                ExpectedOutput = "Twang! Arrows left: 9\nTwang! Arrows left: 8\nYou refill the quiver: 13 arrows.\nTwang! Arrows left: 12",
                MustContain = ["private int _arrows", "public void Shoot()", "public void Refill(int"],
                MustNotContain = ["left: 9", "13 arrows"],
                Hint = "Two methods, each changing _arrows and then printing it. The top of the program makes one quiver and calls them in order.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Shoot();
                    quiver.Shoot();
                    quiver.Refill(5);
                    quiver.Shoot();

                    class Quiver
                    {
                        private int _arrows = 10;

                        public void Shoot()
                        {
                            _arrows--;
                            Console.WriteLine($"Twang! Arrows left: {_arrows}");
                        }

                        public void Refill(int count)
                        {
                            _arrows += count;
                            Console.WriteLine($"You refill the quiver: {_arrows} arrows.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask the torch",
                Prompt = """
                    Write a class `Torch` with a private field `_turns` starting at 5, a public method `Burn` that takes one turn away, and a public method `GetTurns` that hands back how many turns are left. At the top, burn the torch twice, then print the turns left, using GetTurns:

                    ```text
                    Turns of light left: 3
                    ```
                    """,
                ExpectedOutput = "Turns of light left: 3",
                MustContain = ["private int _turns", "public int GetTurns()", ".GetTurns()"],
                MustNotContain = ["left: 3"],
                Hint = "GetTurns returns an int, so it starts public int GetTurns(). It can be one line: => _turns;.",
                Solution = """
                    var torch = new Torch();
                    torch.Burn();
                    torch.Burn();
                    Console.WriteLine($"Turns of light left: {torch.GetTurns()}");

                    class Torch
                    {
                        private int _turns = 5;

                        public void Burn()
                        {
                            _turns--;
                        }

                        public int GetTurns() => _turns;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Close the back door",
                Prompt = "This purse has a private field, but its public `SetGold` method lets any code put any number in it, so the field might as well be public. Replace SetGold with two methods named for what happens, `Earn` and `Spend`, each taking an amount, and change the top of the program to use them. It should still print `Gold: 22`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.SetGold(purse.GetGold() + 30);
                    purse.SetGold(purse.GetGold() - 8);
                    Console.WriteLine($"Gold: {purse.GetGold()}");

                    class Purse
                    {
                        private int _gold = 0;

                        public void SetGold(int amount)
                        {
                            _gold = amount;
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                ExpectedOutput = "Gold: 22",
                MustContain = ["public void Earn(int", "public void Spend(int", ".Earn(30)", ".Spend(8)"],
                MustNotContain = ["SetGold"],
                Hint = "Earn adds its amount to _gold and Spend takes its amount away. At the top, purse.Earn(30); says the same as the first SetGold line, in words that mean something.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(30);
                    purse.Spend(8);
                    Console.WriteLine($"Gold: {purse.GetGold()}");

                    class Purse
                    {
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            _gold += amount;
                        }

                        public void Spend(int amount)
                        {
                            _gold -= amount;
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the gold ledger",
                Prompt = """
                    Without looking back, write a class `Purse` with a private `_gold` field starting at 0, and public methods `Earn` and `Spend` that each take an amount and a reason, change the gold, and print a line of the ledger. Add a public `GetGold` that hands back the gold. Earn 40 as a quest reward, spend 15 on a healing potion, then print the total:

                    ```text
                    +40 gold (quest reward)
                    -15 gold (healing potion)
                    Purse: 25 gold
                    ```
                    """,
                ExpectedOutput = "+40 gold (quest reward)\n-15 gold (healing potion)\nPurse: 25 gold",
                MustContain = ["private int _gold", "public void Earn(int", "public void Spend(int", "public int GetGold()"],
                MustNotContain = ["25"],
                Hint = "Earn and Spend each take two parameters, an int and a string. The ledger line is $\"+{amount} gold ({reason})\".",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(40, "quest reward");
                    purse.Spend(15, "healing potion");
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");

                    class Purse
                    {
                        private int _gold = 0;

                        public void Earn(int amount, string reason)
                        {
                            _gold += amount;
                            Console.WriteLine($"+{amount} gold ({reason})");
                        }

                        public void Spend(int amount, string reason)
                        {
                            _gold -= amount;
                            Console.WriteLine($"-{amount} gold ({reason})");
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A hero who keeps count",
                Prompt = """
                    Write a class `Hero` with private fields for its health, starting at 80, and the number of potions it has drunk, starting at 0. Give it public methods `TakeDamage` and `DrinkPotion`, which each take an amount and print what happened, and a public `Describe` that hands back a line about the hero. Take each bite in `int[] bites = [9, 14, 6];` with a loop, then drink a 25-health potion and print the description:

                    ```text
                    The wolf bites: -9 health.
                    The wolf bites: -14 health.
                    The wolf bites: -6 health.
                    You drink a potion: +25 health.
                    Health: 76. Potions drunk: 1.
                    ```
                    """,
                ExpectedOutput = "The wolf bites: -9 health.\nThe wolf bites: -14 health.\nThe wolf bites: -6 health.\nYou drink a potion: +25 health.\nHealth: 76. Potions drunk: 1.",
                MustContain = ["private int _health", "public void TakeDamage(int", "public void DrinkPotion(int", "public string Describe()"],
                MustNotContain = ["76"],
                Hint = "DrinkPotion changes two fields: it adds to the health and counts the potion. Describe can be one line with => and a $ string.",
                Solution = """
                    var hero = new Hero();
                    int[] bites = [9, 14, 6];
                    foreach (int bite in bites)
                    {
                        hero.TakeDamage(bite);
                    }

                    hero.DrinkPotion(25);
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        private int _health = 80;
                        private int _potionsDrunk = 0;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"The wolf bites: -{amount} health.");
                        }

                        public void DrinkPotion(int healing)
                        {
                            _health += healing;
                            _potionsDrunk++;
                            Console.WriteLine($"You drink a potion: +{healing} health.");
                        }

                        public string Describe() => $"Health: {_health}. Potions drunk: {_potionsDrunk}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One place for the job",
                Prompt = """
                    Every time the hero gains experience, the top of this program adds it to the field and prints a line, the same way three times. Move that job into the class: make the field private, named `_xp`, and write a public method `GainXP` that takes an amount, adds it and prints the line. The top of the program becomes three calls, and the output stays the same:

                    ```text
                    +40 XP. Total: 40
                    +25 XP. Total: 65
                    +60 XP. Total: 125
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();

                    hero.xp += 40;
                    Console.WriteLine($"+40 XP. Total: {hero.xp}");

                    hero.xp += 25;
                    Console.WriteLine($"+25 XP. Total: {hero.xp}");

                    hero.xp += 60;
                    Console.WriteLine($"+60 XP. Total: {hero.xp}");

                    class Hero
                    {
                        public int xp = 0;
                    }
                    """,
                ExpectedOutput = "+40 XP. Total: 40\n+25 XP. Total: 65\n+60 XP. Total: 125",
                MustContain = ["private int _xp", "public void GainXP(int", ".GainXP(40)", ".GainXP(25)", ".GainXP(60)"],
                MustNotContain = ["hero.xp", "hero._xp"],
                Hint = "The line GainXP prints uses its parameter for the amount and _xp for the total: $\"+{amount} XP. Total: {_xp}\".",
                Solution = """
                    var hero = new Hero();
                    hero.GainXP(40);
                    hero.GainXP(25);
                    hero.GainXP(60);

                    class Hero
                    {
                        private int _xp = 0;

                        public void GainXP(int amount)
                        {
                            _xp += amount;
                            Console.WriteLine($"+{amount} XP. Total: {_xp}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's till",
                Prompt = """
                    Write a class `Till` for the Sleeping Fox inn. It keeps private fields for the gold taken and the number of sales. Give it:

                    - a public method `Sell`, which takes an item and a price, records the sale and prints it;
                    - a public method `Refund`, which takes an item and a price, takes the gold back out, counts one sale fewer and prints it;
                    - a public method `Report`, which prints the day's totals.

                    Sell everything in these two arrays, in order, with a loop:

                    ```
                    string[] items = ["a night's stay", "stew", "ale"];
                    int[] prices = [1, 2, 1];
                    ```

                    Then refund the stew, and show the report:

                    ```text
                    Sold a night's stay for 1 gold.
                    Sold stew for 2 gold.
                    Sold ale for 1 gold.
                    Refunded stew: 2 gold.
                    Sales today: 2. Takings: 2 gold.
                    ```
                    """,
                ExpectedOutput = "Sold a night's stay for 1 gold.\nSold stew for 2 gold.\nSold ale for 1 gold.\nRefunded stew: 2 gold.\nSales today: 2. Takings: 2 gold.",
                MustContain = ["public void Sell(string", "public void Refund(string", "public void Report()"],
                MustNotContain = ["Takings: 2", "Sales today: 2"],
                Hint = "Use a for loop over the positions, so items[i] and prices[i] go together. Sell adds to both fields; Refund takes away from both.",
                Solution = """
                    var till = new Till();
                    string[] items = ["a night's stay", "stew", "ale"];
                    int[] prices = [1, 2, 1];
                    for (int i = 0; i < items.Length; i++)
                    {
                        till.Sell(items[i], prices[i]);
                    }

                    till.Refund("stew", 2);
                    till.Report();

                    class Till
                    {
                        private int _takings = 0;
                        private int _sales = 0;

                        public void Sell(string item, int price)
                        {
                            _takings += price;
                            _sales++;
                            Console.WriteLine($"Sold {item} for {price} gold.");
                        }

                        public void Refund(string item, int price)
                        {
                            _takings -= price;
                            _sales--;
                            Console.WriteLine($"Refunded {item}: {price} gold.");
                        }

                        public void Report()
                        {
                            Console.WriteLine($"Sales today: {_sales}. Takings: {_takings} gold.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.2.d1",
                Prompt = "This should print `Turns left: 3`. Sharpen reports **CS0122**: 'Torch._turns' is inaccessible due to its protection level. Don't make the field public: the class already has a way to answer.",
                BrokenCode = """
                    var torch = new Torch();
                    torch.Burn();
                    Console.WriteLine($"Turns left: {torch._turns}");

                    class Torch
                    {
                        private int _turns = 4;

                        public void Burn()
                        {
                            _turns--;
                        }

                        public int GetTurns() => _turns;
                    }
                    """,
                ExpectedOutput = "Turns left: 3",
                Hint = "Look for a public method that hands back the turns, and call it, brackets and all.",
                Solution = """
                    var torch = new Torch();
                    torch.Burn();
                    Console.WriteLine($"Turns left: {torch.GetTurns()}");

                    class Torch
                    {
                        private int _turns = 4;

                        public void Burn()
                        {
                            _turns--;
                        }

                        public int GetTurns() => _turns;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.2.d2",
                Prompt = "This should print `Turns left: 5`. Sharpen reports **CS0428**: Cannot convert method group 'GetTurns' to non-delegate type 'int'. Did you intend to invoke the method?",
                BrokenCode = """
                    var torch = new Torch();
                    torch.Burn();
                    int turns = torch.GetTurns;
                    Console.WriteLine($"Turns left: {turns}");

                    class Torch
                    {
                        private int _turns = 6;

                        public void Burn()
                        {
                            _turns--;
                        }

                        public int GetTurns() => _turns;
                    }
                    """,
                ExpectedOutput = "Turns left: 5",
                Hint = "The message's last question is the clue: did you mean to call the method? A call needs brackets.",
                Solution = """
                    var torch = new Torch();
                    torch.Burn();
                    int turns = torch.GetTurns();
                    Console.WriteLine($"Turns left: {turns}");

                    class Torch
                    {
                        private int _turns = 6;

                        public void Burn()
                        {
                            _turns--;
                        }

                        public int GetTurns() => _turns;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is encapsulation?",
                null,
                ["Keeping an object's fields private, so other code changes them only through the object's methods", "Putting every class in a file of its own", "Making every member public, so it's easy to use", "Copying an object before changing it"],
                0,
                "Encapsulation keeps the data inside the object. Other code asks the object to do things, through its public methods, and the object changes its own fields."),
            new QuizQuestion(
                "Why is a public SetGold(int amount) method, which sets the gold to any number, a poor choice?",
                null,
                ["It lets any code put any number in the field, so the private field protects nothing", "Methods can't change private fields", "It would need to be private to work", "Its name is too short"],
                0,
                "A method that sets a field to anything it's given is a public field in disguise. Methods named for what happens, like Earn and Spend, can each do the right thing."),
            new QuizQuestion(
                "Before unit 2.3, how can other code read the value of a private field?",
                null,
                ["Through a public method that hands it back, such as GetGold()", "By writing the field's name with its underscore", "It can't, ever", "By making a second, public field that holds the same value"],
                0,
                "A public method can return the value. The caller gets a copy of the number and can't change the field through it."),
            new QuizQuestion(
                "Gold is a private field, changed only by Earn and Spend. The gold comes out wrong. Where do you look?",
                null,
                ["In Earn and Spend: they're the only code that can change it", "In every line of the program that mentions gold", "In the compiler's settings", "Nowhere: private fields can't go wrong"],
                0,
                "That's the payoff of encapsulation. Only the class's own methods can change the field, so a breakpoint in each of them catches every change."),
            new QuizQuestion(
                "Which method name fits encapsulation best?",
                null,
                ["Heal", "SetHealthField", "ChangeValue", "DoHealth"],
                0,
                "Name methods for what happens in the game. Heal says what the caller wants; the others describe fields and values, which are the class's own business."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.2.c1", "What is encapsulation?", "Keeping an object's fields private, so other code can only change them through its public methods."),
            new RecapCard("2.2.2.c2", "How should a method that changes an object be named?", "For what happens in the game, like Earn, Spend or TakeDamage, not SetGold."),
            new RecapCard("2.2.2.c3", "How does other code read a private value, before unit 2.3?", "Through a public method that hands it back, such as GetGold()."),
            new RecapCard("2.2.2.c4", "Why does encapsulation make bugs easier to find?", "Only the class's own methods change its fields, so a breakpoint in them catches every change."),
        ],
    };

    private static LessonContent RulesAnObjectKeeps() => new()
    {
        LessonId = "2.2.3",
        Concept = """
            With encapsulation, only an object's own methods change its fields. That gives you something powerful: if every one of those methods follows a rule, the rule can never be broken. A rule that's always true for an object is called an **invariant**. A hero's health is never below 0 and never above its maximum. A purse never holds less than 0 gold. Those are invariants.

            **Why you'd want it.** A hero on -15 health, or on 140 health out of 100, is a bug the player sees straight away. You could check the rule everywhere damage and healing happen, but there are hundreds of those places, and one day one of them forgets. Put the rule inside the class, and no code anywhere can break it, even by mistake.

            Think of a bank. You can ask for any amount at the counter, but the cashier checks your balance first and won't hand over money you don't have. The bank keeps its rule however strange the request.

            **A hero whose health stays in range:**

            ```
            var hero = new Hero();
            hero.TakeDamage(130);
            hero.Heal(40);
            hero.Heal(90);

            class Hero
            {
                // Rule: 0 <= _health <= _maxHealth
                private int _health = 100;
                private int _maxHealth = 100;

                public void TakeDamage(int amount)
                {
                    _health = Math.Max(_health - amount, 0);
                    Console.WriteLine($"Health: {_health}/{_maxHealth}");
                }

                public void Heal(int amount)
                {
                    _health = Math.Min(_health + amount, _maxHealth);
                    Console.WriteLine($"Health: {_health}/{_maxHealth}");
                }
            }
            ```

            ```text
            Health: 0/100
            Health: 40/100
            Health: 100/100
            ```

            **Piece by piece:**

            - The comment at the top of the class writes the rule down, so anyone who changes the class later knows what it must keep.
            - Both fields start at values that keep the rule: 100 out of 100.
            - TakeDamage works out the new health, and `Math.Max` (lesson 1.10.3) makes sure it's at least 0. 130 damage leaves 0, not -30.
            - Heal uses `Math.Min`, so the health is at most the maximum. 40 + 90 would be 130, but it stops at 100.
            - Whatever the code at the top passes in, the health ends in range. The rule holds after every method.

            **Three ways to keep a rule.** Each public method that changes the fields picks one:

            1. Clamp: bring the value back into range, as TakeDamage and Heal do. `Math.Clamp(value, low, high)` does both ends at once.
            2. Refuse: leave the fields alone and say no. A Spend method that can't afford the price changes nothing and returns false, so the caller can tell the player.
            3. Ignore nonsense: an amount that makes no sense, such as damage of -20, which would heal, is turned away by a guard clause (lesson 1.12.5) before anything changes.

            **A method that refuses:**

            ```
            public bool Spend(int price)
            {
                if (price > _gold)
                {
                    return false;
                }

                _gold -= price;
                return true;
            }
            ```

            **The rules for keeping rules:**

            1. Write each invariant down, as a comment in the class.
            2. Start every field at a value that keeps them.
            3. Check every public method: whatever it's given, the invariants must be true when it ends.
            4. Check before you change. Once a field holds a bad value, the rule is already broken.

            **Common mistakes.** These all compile and run, which is what makes them dangerous:

            - Checking in the code that calls the method, instead of in the class. Every caller has to remember, and one won't.
            - Forgetting negative amounts. `TakeDamage(-20)` adds 20 health unless something stops it.
            - Changing the field first and checking afterwards: by then the purse is already below 0.
            - Keeping only one end of a range: the health can't fall below 0, but healing still takes it past the maximum.
            """,
        UnderTheHood = """
            An invariant isn't a C# keyword, and the compiler doesn't check it. It's a promise you make in your design and keep in your code. What C# gives you is the private field: because nothing outside the class can change `_health`, checking the class's own methods is enough to know the rule always holds. With a public field, no amount of checking inside the class would help, because any line anywhere could break it.

            That's the real reason for encapsulation. Hiding fields isn't secrecy for its own sake: it's what makes an object's rules something you can be sure of.

            Professional code often treats a nonsense request as a bug in the caller, not something to fix quietly. Instead of ignoring damage of -20, it stops the program with an exception that says what went wrong, and unit 4.1 shows how. Until then, clamping, refusing and ignoring are your tools, and games often prefer them anyway: a player shouldn't see a crash because a potion healed a little too much.

            A debugging trick: when a rule seems to break, put a breakpoint on the last line of each method that changes the fields, and look at them there. The first time the rule is false, you've found the method with the bug.
            """,
        Examples =
        [
            new WorkedExample(
                "Health between 0 and the maximum",
                """
                var hero = new Hero();
                hero.TakeDamage(130);
                hero.Heal(40);
                hero.Heal(90);

                class Hero
                {
                    // Rule: 0 <= _health <= _maxHealth
                    private int _health = 100;
                    private int _maxHealth = 100;

                    public void TakeDamage(int amount)
                    {
                        _health = Math.Max(_health - amount, 0);
                        Console.WriteLine($"Health: {_health}/{_maxHealth}");
                    }

                    public void Heal(int amount)
                    {
                        _health = Math.Min(_health + amount, _maxHealth);
                        Console.WriteLine($"Health: {_health}/{_maxHealth}");
                    }
                }
                """,
                """
                This prints `Health: 0/100`, `Health: 40/100` and `Health: 100/100`.

                The 130 damage would take the health to -30. `Math.Max(-30, 0)` picks the bigger of the two, 0, so the health stops there. The first heal brings it to 40. The second would make 130, and `Math.Min(130, 100)` picks the smaller, 100.

                The code at the top asks for strange things on purpose, and the hero still ends every call in range. That's the invariant at work.

                **Try this:** in both methods, use `Math.Clamp(..., 0, _maxHealth)` instead of Max and Min, and check that the output stays the same.
                """),
            new WorkedExample(
                "A purse that says no",
                """
                var purse = new Purse();
                purse.Earn(20);

                if (purse.Spend(12))
                {
                    Console.WriteLine("You buy a lantern.");
                }

                if (purse.Spend(12))
                {
                    Console.WriteLine("You buy another lantern.");
                }
                else
                {
                    Console.WriteLine("You can't afford another lantern.");
                }

                Console.WriteLine($"Gold: {purse.GetGold()}");

                class Purse
                {
                    // Rule: _gold is never below 0.
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public bool Spend(int price)
                    {
                        if (price > _gold)
                        {
                            return false;
                        }

                        _gold -= price;
                        return true;
                    }

                    public int GetGold() => _gold;
                }
                """,
                """
                This prints `You buy a lantern.`, `You can't afford another lantern.` and `Gold: 8`.

                Spend checks first. With 20 gold, the first lantern costs 12, which isn't more than 20, so it takes the gold and returns true. With 8 left, the second check finds 12 is more than 8, and it returns false before changing anything.

                The purse doesn't print anything itself. It answers true or false, and the code at the top decides what to tell the player. In a shop, the answer might be a shopkeeper's line; at a toll bridge, something else.

                **Try this:** call `purse.Earn(-50);` before the first Spend. The gold goes below 0, because Earn doesn't keep the rule yet. Add a guard clause to Earn that ignores amounts of 0 or less.
                """),
            new WorkedExample(
                "Ignoring nonsense",
                """
                var hero = new Hero();
                hero.TakeDamage(15);
                hero.TakeDamage(-20);
                hero.TakeDamage(0);

                class Hero
                {
                    // Rule: 0 <= _health <= 50
                    private int _health = 50;

                    public void TakeDamage(int amount)
                    {
                        if (amount <= 0)
                        {
                            Console.WriteLine($"Ignored: {amount} isn't damage.");
                            return;
                        }

                        _health = Math.Max(_health - amount, 0);
                        Console.WriteLine($"Health: {_health}");
                    }
                }
                """,
                """
                This prints `Health: 35`, then `Ignored: -20 isn't damage.` and `Ignored: 0 isn't damage.`

                The guard clause comes first, before any field changes. Damage of -20 would have added 20 health, taking the hero past her maximum of 50, so the method turns it away and returns early. Damage of 0 would change nothing, so it's turned away too.

                **Try this:** take out the guard clause and run it again. The second call takes the health to 55, breaking the rule written in the comment.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Heal(30);

                class Hero
                {
                    private int _health = 90;
                    private int _maxHealth = 100;

                    public void Heal(int amount)
                    {
                        _health = Math.Min(_health + amount, _maxHealth);
                        Console.WriteLine(_health);
                    }
                }
                """,
                "What does this print?",
                ["100", "120", "30", "90"],
                0,
                "90 + 30 is 120, and Math.Min(120, 100) picks the smaller value, so the health stops at its maximum, 100."),
            new PredictQuestion(
                """
                var purse = new Purse();
                Console.WriteLine(purse.Spend(15));
                Console.WriteLine(purse.Spend(5));

                class Purse
                {
                    private int _gold = 10;

                    public bool Spend(int price)
                    {
                        if (price > _gold)
                        {
                            return false;
                        }

                        _gold -= price;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "15 is more than 10, so the first Spend refuses and changes nothing. 5 isn't more than 10, so the second takes the gold and returns true."),
            new PredictQuestion(
                """
                var purse = new Purse();
                purse.Spend(15);
                Console.WriteLine(purse.GetGold());

                class Purse
                {
                    private int _gold = 10;

                    public void Spend(int price)
                    {
                        _gold -= price;
                        if (_gold < 0)
                        {
                            Console.WriteLine("Not enough gold!");
                        }
                    }

                    public int GetGold() => _gold;
                }
                """,
                "What does this print?",
                ["Not enough gold!, then -5", "Not enough gold!, then 10", "Only -5", "Only 10"],
                0,
                "Spend changes the gold first and checks afterwards. By the time it notices, the gold is already -5, and nothing puts it back. Check before you change."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Cap the healing",
                Prompt = """
                    Healing takes this hero past her maximum. Change Heal so the health never goes above `_maxHealth`, using `Math.Min`. It should print:

                    ```text
                    Health: 70/100
                    Health: 100/100
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Heal(20);
                    hero.Heal(50);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _health = 50;
                        private int _maxHealth = 100;

                        public void Heal(int amount)
                        {
                            _health += amount;
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 70/100\nHealth: 100/100",
                MustContain = ["Math.Min("],
                Hint = "Work out the new health and the maximum, and keep whichever is smaller: _health = Math.Min(..., _maxHealth);.",
                Solution = """
                    var hero = new Hero();
                    hero.Heal(20);
                    hero.Heal(50);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _health = 50;
                        private int _maxHealth = 100;

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Morale from 0 to 100",
                Prompt = """
                    A party's morale is always between 0 and 100. Write a class `Morale` with a private `_value` starting at 50, and a public method `Change` that takes an amount, positive or negative, adds it, keeps the value between 0 and 100 with `Math.Clamp`, and prints it. Change it by 30, then 45, then -200:

                    ```text
                    Morale: 80
                    Morale: 100
                    Morale: 0
                    ```
                    """,
                ExpectedOutput = "Morale: 80\nMorale: 100\nMorale: 0",
                MustContain = ["private int _value", "Math.Clamp("],
                MustNotContain = ["Morale: 80", "Morale: 100", "Morale: 0"],
                Hint = "One line keeps the rule: _value = Math.Clamp(_value + amount, 0, 100);. Then print it.",
                Solution = """
                    var morale = new Morale();
                    morale.Change(30);
                    morale.Change(45);
                    morale.Change(-200);

                    class Morale
                    {
                        // Rule: 0 <= _value <= 100
                        private int _value = 50;

                        public void Change(int amount)
                        {
                            _value = Math.Clamp(_value + amount, 0, 100);
                            Console.WriteLine($"Morale: {_value}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse that refuses",
                Prompt = """
                    Write a class `Purse` with a private `_gold` starting at 25, and a public method `Spend` that takes a price and returns true or false. If the price is more than the gold, it changes nothing and returns false; otherwise it takes the gold and returns true. Try to buy a cloak for 18 gold, then boots for 10 gold, printing what happened each time:

                    ```text
                    You buy the cloak.
                    You can't afford the boots.
                    ```
                    """,
                ExpectedOutput = "You buy the cloak.\nYou can't afford the boots.",
                MustContain = ["private int _gold", "public bool Spend(int"],
                Hint = "Copy the shape of the Spend method in the lesson: check, return false if it can't, then change and return true. At the top, ?: picks the line to print.",
                Solution = """
                    var purse = new Purse();
                    Console.WriteLine(purse.Spend(18) ? "You buy the cloak." : "You can't afford the cloak.");
                    Console.WriteLine(purse.Spend(10) ? "You buy the boots." : "You can't afford the boots.");

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 25;

                        public bool Spend(int price)
                        {
                            if (price > _gold)
                            {
                                return false;
                            }

                            _gold -= price;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Damage that heals",
                Prompt = """
                    A cursed trap hands this hero -20 damage, and she ends up with more health than she can have. Add a guard clause at the start of TakeDamage that ignores any amount of 0 or less, printing `Ignored.`, so it prints:

                    ```text
                    Health: 42
                    Ignored.
                    Health: 30
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(8);
                    hero.TakeDamage(-20);
                    hero.TakeDamage(12);

                    class Hero
                    {
                        // Rule: 0 <= _health <= 50
                        private int _health = 50;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 42\nIgnored.\nHealth: 30",
                Hint = "An if at the very start of the method: when amount is 0 or less, print Ignored. and return, before the health changes.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(8);
                    hero.TakeDamage(-20);
                    hero.TakeDamage(12);

                    class Hero
                    {
                        // Rule: 0 <= _health <= 50
                        private int _health = 50;

                        public void TakeDamage(int amount)
                        {
                            if (amount <= 0)
                            {
                                Console.WriteLine("Ignored.");
                                return;
                            }

                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: health in range",
                Prompt = """
                    Without looking back, write a class `Hero` whose health is always between 0 and its maximum of 60, starting full. Give it public methods `TakeDamage` and `Heal`, which each take an amount, keep the rule and print the health, and `IsDefeated`, which returns true when the health is 0. Take 25 damage, heal 40, take 70 damage, then print whether the hero is defeated:

                    ```text
                    Health: 35/60
                    Health: 60/60
                    Health: 0/60
                    Defeated: True
                    ```
                    """,
                ExpectedOutput = "Health: 35/60\nHealth: 60/60\nHealth: 0/60\nDefeated: True",
                MustContain = ["private int _health", "public bool IsDefeated()"],
                MustNotContain = ["Defeated: True", "/60"],
                Hint = "Two private fields, _health and _maxHealth, both 60. Math.Max keeps the bottom of the range, Math.Min the top. IsDefeated can be one line: => _health == 0;.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    hero.Heal(40);
                    hero.TakeDamage(70);
                    Console.WriteLine($"Defeated: {hero.IsDefeated()}");

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _health = 60;
                        private int _maxHealth = 60;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public bool IsDefeated() => _health == 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A quiver that's never overfull",
                Prompt = """
                    A quiver holds at most 20 arrows. Write a class `Quiver` with private fields for the arrows, starting at 12, and the capacity, 20. Its public method `Add` takes a number of arrows and adds as many as fit, printing how many it took and, if some were left over, how many didn't fit. A number of 0 or less is ignored, with `Ignored.`. Add 5, then 6, then -4:

                    ```text
                    Added 5. Arrows: 17
                    Added 3. Arrows: 20. 3 didn't fit.
                    Ignored.
                    ```
                    """,
                ExpectedOutput = "Added 5. Arrows: 17\nAdded 3. Arrows: 20. 3 didn't fit.\nIgnored.",
                MustContain = ["private int _arrows", "private int _capacity", "public void Add(int"],
                MustNotContain = ["Arrows: 17", "Arrows: 20"],
                Hint = "Room left is _capacity - _arrows. The arrows taken are the smaller of the number offered and the room left, so Math.Min works it out. What doesn't fit is the number offered minus the arrows taken.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Add(5);
                    quiver.Add(6);
                    quiver.Add(-4);

                    class Quiver
                    {
                        // Rule: 0 <= _arrows <= _capacity
                        private int _arrows = 12;
                        private int _capacity = 20;

                        public void Add(int count)
                        {
                            if (count <= 0)
                            {
                                Console.WriteLine("Ignored.");
                                return;
                            }

                            int taken = Math.Min(count, _capacity - _arrows);
                            _arrows += taken;
                            int leftOver = count - taken;
                            if (leftOver > 0)
                            {
                                Console.WriteLine($"Added {taken}. Arrows: {_arrows}. {leftOver} didn't fit.");
                            }
                            else
                            {
                                Console.WriteLine($"Added {taken}. Arrows: {_arrows}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mend the lamp",
                Prompt = """
                    The lamp's rule is that its oil stays between 0 and its capacity, 10. Burn already keeps it, but Fill breaks it two ways: a negative amount takes oil out, and too much overfills the lamp. Make Fill ignore an amount of 0 or less, printing `Ignored.`, and never fill past the capacity, so it prints:

                    ```text
                    Oil: 8/10
                    Ignored.
                    The lamp burns. Oil: 7/10
                    Oil: 10/10
                    ```
                    """,
                StarterCode = """
                    var lamp = new Lamp();
                    lamp.Fill(6);
                    lamp.Fill(-3);
                    lamp.Burn();
                    lamp.Fill(9);

                    class Lamp
                    {
                        // Rule: 0 <= _oil <= _capacity
                        private int _oil = 2;
                        private int _capacity = 10;

                        public void Fill(int amount)
                        {
                            _oil += amount;
                            Console.WriteLine($"Oil: {_oil}/{_capacity}");
                        }

                        public void Burn()
                        {
                            if (_oil == 0)
                            {
                                Console.WriteLine("The lamp is dry.");
                                return;
                            }

                            _oil--;
                            Console.WriteLine($"The lamp burns. Oil: {_oil}/{_capacity}");
                        }
                    }
                    """,
                ExpectedOutput = "Oil: 8/10\nIgnored.\nThe lamp burns. Oil: 7/10\nOil: 10/10",
                Hint = "Two fixes in Fill: a guard clause at the start for amounts of 0 or less, then Math.Min to stop the oil going past _capacity.",
                Solution = """
                    var lamp = new Lamp();
                    lamp.Fill(6);
                    lamp.Fill(-3);
                    lamp.Burn();
                    lamp.Fill(9);

                    class Lamp
                    {
                        // Rule: 0 <= _oil <= _capacity
                        private int _oil = 2;
                        private int _capacity = 10;

                        public void Fill(int amount)
                        {
                            if (amount <= 0)
                            {
                                Console.WriteLine("Ignored.");
                                return;
                            }

                            _oil = Math.Min(_oil + amount, _capacity);
                            Console.WriteLine($"Oil: {_oil}/{_capacity}");
                        }

                        public void Burn()
                        {
                            if (_oil == 0)
                            {
                                Console.WriteLine("The lamp is dry.");
                                return;
                            }

                            _oil--;
                            Console.WriteLine($"The lamp burns. Oil: {_oil}/{_capacity}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Mana that overheats",
                Prompt = """
                    A ley-mage's mana overheats if she casts too fast. Write a class `ManaWell` that keeps two rules: mana is between 0 and 30, starting at 20, and heat is between 0 and 3, starting at 0. It has:

                    - `Cast`, which takes a spell's name and its mana cost. A cost of 0 or less is ignored with `That's not a spell.` When the heat is at 3, it refuses with `Too hot to cast spark!` (with the spell's name). When the cost is more than the mana left, it refuses with `Not enough mana for fireball.` Otherwise it spends the mana, adds 1 heat and prints the spell and the new state.
                    - `Rest`, which restores 10 mana, never past 30, cools the heat to 0 and prints the new state.

                    Cast spark (4), spark (4) and fireball (9); spark (4) again; rest; cast fireball (9) twice; then cast nothing (0):

                    ```text
                    You cast spark. Mana: 16/30, heat: 1/3
                    You cast spark. Mana: 12/30, heat: 2/3
                    You cast fireball. Mana: 3/30, heat: 3/3
                    Too hot to cast spark!
                    You rest. Mana: 13/30, heat: 0/3
                    You cast fireball. Mana: 4/30, heat: 1/3
                    Not enough mana for fireball.
                    That's not a spell.
                    ```
                    """,
                ExpectedOutput = "You cast spark. Mana: 16/30, heat: 1/3\nYou cast spark. Mana: 12/30, heat: 2/3\nYou cast fireball. Mana: 3/30, heat: 3/3\nToo hot to cast spark!\nYou rest. Mana: 13/30, heat: 0/3\nYou cast fireball. Mana: 4/30, heat: 1/3\nNot enough mana for fireball.\nThat's not a spell.",
                MustContain = ["private int _mana", "private int _heat", "public void Cast(string", "public void Rest()"],
                MustNotContain = ["Mana: 16", "Mana: 13"],
                Hint = "Keep four private fields: the mana and heat, and their maximums. In Cast, three guard clauses come first, in the order the prompt gives, each printing and returning. A private helper that builds the state line saves writing it twice.",
                Solution = """
                    var well = new ManaWell();
                    well.Cast("spark", 4);
                    well.Cast("spark", 4);
                    well.Cast("fireball", 9);
                    well.Cast("spark", 4);
                    well.Rest();
                    well.Cast("fireball", 9);
                    well.Cast("fireball", 9);
                    well.Cast("nothing", 0);

                    class ManaWell
                    {
                        // Rules: 0 <= _mana <= _maxMana, and 0 <= _heat <= _maxHeat
                        private int _mana = 20;
                        private int _maxMana = 30;
                        private int _heat = 0;
                        private int _maxHeat = 3;

                        public void Cast(string spell, int cost)
                        {
                            if (cost <= 0)
                            {
                                Console.WriteLine("That's not a spell.");
                                return;
                            }

                            if (_heat == _maxHeat)
                            {
                                Console.WriteLine($"Too hot to cast {spell}!");
                                return;
                            }

                            if (cost > _mana)
                            {
                                Console.WriteLine($"Not enough mana for {spell}.");
                                return;
                            }

                            _mana -= cost;
                            _heat++;
                            Console.WriteLine($"You cast {spell}. {State()}");
                        }

                        public void Rest()
                        {
                            _mana = Math.Min(_mana + 10, _maxMana);
                            _heat = 0;
                            Console.WriteLine($"You rest. {State()}");
                        }

                        private string State() => $"Mana: {_mana}/{_maxMana}, heat: {_heat}/{_maxHeat}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.3.d1",
                Prompt = """
                    This purse should never go below 0 gold, but it ends on -7. Fix Spend so it checks before it changes anything. It should print:

                    ```text
                    Bought a map.
                    Can't afford the lantern.
                    Gold: 5
                    ```
                    """,
                BrokenCode = """
                    var purse = new Purse();
                    Console.WriteLine(purse.Spend(10) ? "Bought a map." : "Can't afford the map.");
                    Console.WriteLine(purse.Spend(12) ? "Bought a lantern." : "Can't afford the lantern.");
                    Console.WriteLine($"Gold: {purse.GetGold()}");

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 15;

                        public bool Spend(int price)
                        {
                            _gold -= price;
                            if (_gold < 0)
                            {
                                return false;
                            }

                            return true;
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                ExpectedOutput = "Bought a map.\nCan't afford the lantern.\nGold: 5",
                Hint = "Spend takes the gold before it knows whether it can afford the price. Compare the price with the gold first, and only take it when there's enough.",
                Solution = """
                    var purse = new Purse();
                    Console.WriteLine(purse.Spend(10) ? "Bought a map." : "Can't afford the map.");
                    Console.WriteLine(purse.Spend(12) ? "Bought a lantern." : "Can't afford the lantern.");
                    Console.WriteLine($"Gold: {purse.GetGold()}");

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 15;

                        public bool Spend(int price)
                        {
                            if (price > _gold)
                            {
                                return false;
                            }

                            _gold -= price;
                            return true;
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.3.d2",
                Prompt = """
                    After healing, this hero has more health than her maximum. Fix Heal so it keeps the rule, and the program prints:

                    ```text
                    Health: 70/100
                    Health: 100/100
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    hero.Heal(50);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _health = 100;
                        private int _maxHealth = 100;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Max(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 70/100\nHealth: 100/100",
                Hint = "Math.Max picks the bigger of two values. To keep the health at most the maximum, you need the smaller one.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    hero.Heal(50);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _health = 100;
                        private int _maxHealth = 100;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an invariant?",
                null,
                ["A rule that's always true for an object, such as its health never going below 0", "A field whose value never changes", "A method that never returns", "A variable declared inside a method"],
                0,
                "An invariant is a rule about an object's state that holds after every method. The values can change; the rule about them can't."),
            new QuizQuestion(
                "Why can a class only keep an invariant if its fields are private?",
                null,
                ["If code outside can change the fields, any line anywhere could break the rule, whatever the class's methods do", "Private fields can't hold negative numbers", "The compiler checks invariants only on private fields", "Public fields are slower"],
                0,
                "Private fields mean only the class's own methods change them, so checking those methods is enough. A public field could be broken from anywhere."),
            new QuizQuestion(
                "A Spend method is asked for more gold than the purse holds. What keeps the rule and helps the caller?",
                null,
                ["Change nothing and return false, so the caller can tell the player", "Take the gold anyway and fix it later", "Set the gold to 0", "Print a message, then take the gold"],
                0,
                "Refusing leaves the purse as it was, and returning false lets the caller decide what to say."),
            new QuizQuestion(
                "Which line keeps the health between 0 and 100 in one go?",
                null,
                ["_health = Math.Clamp(_health + amount, 0, 100);", "_health = Math.Max(_health + amount, 100);", "_health = Math.Min(_health + amount, 0);", "_health += Math.Clamp(amount, 0, 100);"],
                0,
                "Math.Clamp keeps a value between a low and a high limit. The last option only limits the amount, so the health itself can still pass 100."),
            new QuizQuestion(
                "When should a method check its rule?",
                null,
                ["Before it changes the fields", "After it changes the fields", "Only when the program starts", "Only in the code that calls it"],
                0,
                "Check first. Once a field holds a bad value, the rule is already broken, and an early return can leave it that way."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.3.c1", "What is an invariant?", "A rule that's always true for an object, such as 0 <= health <= max health."),
            new RecapCard("2.2.3.c2", "What are three ways a method can keep a rule?", "Clamp the value into range, refuse the change and say so, or ignore nonsense like negative damage."),
            new RecapCard("2.2.3.c3", "Why do invariants need private fields?", "Only the class's own methods can change private fields, so checking those methods is enough."),
            new RecapCard("2.2.3.c4", "Check first, or change first?", "Check first. Once a field holds a bad value, the rule is already broken."),
        ],
    };

    private static LessonContent ReadonlyFields() => new()
    {
        LessonId = "2.2.4",
        Concept = """
            Some facts about an object should never change once it exists: a sword's base damage, a quest's ID, the key that opens a chest. `private` stops other code changing them, but the class's own methods still could, by mistake. A field marked **readonly** gets its value when the object is made, and after that nothing can change it, not even the class itself. The compiler checks.

            **Why you'd want it.** Emberfall gives every quest an ID, such as Z01-Q003 for zone 1, quest 3, and an ID never changes, because saves and the journal point at it. If a quest's ID were an ordinary field, one wrong line in a method could change it, and every save that mentions the quest would point at nothing. Make it readonly, and that line won't compile.

            Think of a sword with its maker's mark carved into the blade. You can sharpen the sword, polish it and fight with it, but the mark stays as it was carved on the day it was made. A name chalked on a slate could be rubbed out by anyone.

            **A readonly field:**

            ```
            var sword = new Sword();
            sword.Swing();
            sword.Swing();

            class Sword
            {
                private readonly int _damage = 12;
                private int _swings = 0;

                public void Swing()
                {
                    _swings++;
                    Console.WriteLine($"Swing {_swings}: {_damage} damage");
                }
            }
            ```

            ```text
            Swing 1: 12 damage
            Swing 2: 12 damage
            ```

            **Piece by piece:**

            - `readonly` goes after the access modifier and before the type: `private readonly int _damage`.
            - `= 12` gives it its value. A field's starting value is set as the object is made with new, so that's when `_damage` gets its 12.
            - Swing reads `_damage` as often as it likes. Reading is fine; only changing it is stopped.
            - `_swings` isn't readonly, because it changes with every swing.

            If a method tries to change it, with a line such as `_damage = 20;`, the program won't run: **CS0191**, A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer). In plain words: a readonly field gets its value in its declaration, the `= 12`, or in a constructor, a special method that runs as an object is made. Unit 2.4 shows constructors, and with them each object can get its own value for a readonly field.

            **readonly and arrays.** A readonly field that holds an array can't be given a different array, but the array's elements can still change:

            ```
            private readonly string[] _slots = ["empty", "empty", "empty"];
            ```

            Inside the class, `_slots[0] = "rope";` is fine, but `_slots = ["rope"];` is CS0191. Lesson 1.15.5 compared an array variable to a key to a chest. `readonly` fixes the key in place, so it always opens the same chest, but you can still take things out of the chest and put things in.

            **The rules:**

            1. Write `readonly` after the access modifier: `private readonly int _damage = 12;`.
            2. Give it its value where it's declared. From unit 2.4, a constructor can set it instead.
            3. After that, nothing can assign to it, not even the class's own methods.
            4. `readonly` fixes the field, not the elements of the array it refers to.
            5. Make a field readonly whenever nothing should change it once it's set: one less thing that can go wrong.

            **Common mistakes:**

            - Assigning a readonly field in a method: **CS0191**. If the value really has to change, the field shouldn't be readonly.
            - Making a field readonly when it's part of the object's changing state, such as a hero's level. A readonly field is for facts, not for things that grow.
            - Starting one field from another, as in `private int _health = _maxHealth;`: **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Hero._maxHealth'. For now, write the number itself; unit 2.4's constructors can do it properly.
            """,
        UnderTheHood = """
            When the compiler meets a line that assigns to a field, it checks whether the field is readonly and where the line is. In the field's declaration, or, from unit 2.4, in a constructor, it's allowed. Anywhere else it's CS0191, and the program never runs.

            The mark survives into the IL (lesson 1.18.1): there, a readonly field is marked initonly.

            A field's starting value is worked out each time an object is made with new, before you get the object back. That's why every Sword gets its 12, and why every object with a readonly array gets an array of its own, not one shared with the others.

            `readonly` or `const`? A const (lesson 1.10.9) is a value written in the code, such as a number or a piece of text, fixed before the program even runs, and the same everywhere. A readonly field can hold any type, an array included, and gets its value as each object is made. Lesson 2.6.3 compares them properly.

            Visual Studio and other editors notice private fields that nothing changes after they're set, and suggest making them readonly. Professional code takes that advice wherever it can: the fewer fields that can change, the fewer ways an object can go wrong. An object that can't change at all after it's made is immutable, like a string (lesson 1.9.6). Units 2.11 and 2.12 build types like that.
            """,
        Examples =
        [
            new WorkedExample(
                "A sword's damage",
                """
                var sword = new Sword();
                sword.Swing();
                sword.Swing();

                class Sword
                {
                    private readonly int _damage = 12;
                    private int _swings = 0;

                    public void Swing()
                    {
                        _swings++;
                        Console.WriteLine($"Swing {_swings}: {_damage} damage");
                    }
                }
                """,
                """
                This prints `Swing 1: 12 damage` and then `Swing 2: 12 damage`.

                `_damage` gets 12 as the sword is made, and Swing reads it every time. `_swings` is an ordinary private field, because counting swings means changing it.

                **Try this:** add the line `_damage = 20;` at the start of Swing, and read the error, CS0191. Then take it out again.
                """),
            new WorkedExample(
                "A maximum that never moves",
                """
                var hero = new Hero();
                hero.TakeDamage(45);
                hero.Heal(60);

                class Hero
                {
                    // Rule: 0 <= _health <= _maxHealth
                    private readonly int _maxHealth = 120;
                    private int _health = 120;

                    public void TakeDamage(int amount)
                    {
                        _health = Math.Max(_health - amount, 0);
                        Console.WriteLine($"Health: {_health}/{_maxHealth}");
                    }

                    public void Heal(int amount)
                    {
                        _health = Math.Min(_health + amount, _maxHealth);
                        Console.WriteLine($"Health: {_health}/{_maxHealth}");
                    }
                }
                """,
                """
                This prints `Health: 75/120` and then `Health: 120/120`.

                It's the hero from lesson 2.2.3, with one word added. The health changes all the time, but the maximum is a fact about this hero, so it's readonly. Now the rule "health is never above the maximum" can't be broken by a method that moves the maximum.

                Notice `_health` starts at 120 written out, not at `_maxHealth`: a field's starting value can't use another field (CS0236).

                **Try this:** add a public method `Train` that adds 10 to `_maxHealth`. The compiler stops it. If a hero's maximum should grow with levels, it isn't a readonly fact after all.
                """),
            new WorkedExample(
                "A readonly array",
                """
                var bag = new Bag();
                bag.Put(0, "rope");
                bag.Put(2, "torch");
                bag.Show();

                class Bag
                {
                    private readonly string[] _slots = ["empty", "empty", "empty"];

                    public void Put(int slot, string item)
                    {
                        _slots[slot] = item;
                    }

                    public void Show()
                    {
                        Console.WriteLine(string.Join(", ", _slots));
                    }
                }
                """,
                """
                This prints `rope, empty, torch`.

                The bag always has the same three slots: the field is readonly, so it always refers to the array made with the bag. Put changes what's in a slot, which readonly allows, because it changes an element, not the field.

                **Try this:** add a method `Empty` that does `_slots = ["empty", "empty", "empty"];`. That's CS0191: it tries to give the field a new array. A loop that sets each element back to `empty` is allowed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quest = new Quest();
                quest.Rename();

                class Quest
                {
                    private readonly string _id = "Z01-Q003";

                    public void Rename()
                    {
                        _id = "Z01-Q004";
                        Console.WriteLine(_id);
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0191: a readonly field can't be assigned in a method", "It prints Z01-Q004", "It prints Z01-Q003", "Error CS0122: _id is private"],
                0,
                "Rename is inside Quest, so private isn't the problem. But _id is readonly, and a method isn't one of the places a readonly field can be given a value."),
            new PredictQuestion(
                """
                var rack = new Rack();
                rack.Hang("axe");
                rack.Show();

                class Rack
                {
                    private readonly string[] _hooks = ["-", "-"];

                    public void Hang(string weapon)
                    {
                        _hooks[0] = weapon;
                    }

                    public void Show()
                    {
                        Console.WriteLine(string.Join(" ", _hooks));
                    }
                }
                """,
                "What happens when you run this?",
                ["It prints axe -", "Error CS0191: the array is readonly", "It prints - -", "It prints axe"],
                0,
                "readonly stops the field being given a different array. Changing one of the array's elements is allowed."),
            new PredictQuestion(
                """
                var sword = new Sword();
                sword.Sharpen();
                sword.Sharpen();
                sword.Describe();

                class Sword
                {
                    private readonly int _baseDamage = 10;
                    private int _sharpness = 0;

                    public void Sharpen()
                    {
                        _sharpness += 2;
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"Damage: {_baseDamage + _sharpness}");
                    }
                }
                """,
                "What does this print?",
                ["Damage: 14", "Damage: 10", "Error CS0191: Describe uses a readonly field", "Damage: 12"],
                0,
                "Reading a readonly field is always fine. The sharpness, an ordinary field, goes up 2 twice, so the damage is 10 + 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Carve it in",
                Prompt = """
                    Nothing should ever change this hero's maximum health. Make `_maxHealth` readonly. The program prints the same as before:

                    ```text
                    Health: 40/90
                    Health: 90/90
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(50);
                    hero.Heal(70);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private int _maxHealth = 90;
                        private int _health = 90;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 40/90\nHealth: 90/90",
                MustContain = ["private readonly int _maxHealth"],
                Hint = "One word, on one line: readonly goes between private and int.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(50);
                    hero.Heal(70);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private readonly int _maxHealth = 90;
                        private int _health = 90;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A word of power",
                Prompt = """
                    Write a class `Sigil` with a private readonly field `_word` holding `ember`, a private field `_uses` that counts how often it's spoken, and a public method `Speak` that counts the use and prints it. Speak it three times, with a loop:

                    ```text
                    You speak the word "ember". (use 1)
                    You speak the word "ember". (use 2)
                    You speak the word "ember". (use 3)
                    ```
                    """,
                ExpectedOutput = "You speak the word \"ember\". (use 1)\nYou speak the word \"ember\". (use 2)\nYou speak the word \"ember\". (use 3)",
                MustContain = ["private readonly string _word", "private int _uses", "{_word}"],
                Hint = "To put double quotes inside a string, write \\\" (lesson 1.9.9). The word comes from the field: \\\"{_word}\\\".",
                Solution = """
                    var sigil = new Sigil();
                    for (int i = 0; i < 3; i++)
                    {
                        sigil.Speak();
                    }

                    class Sigil
                    {
                        private readonly string _word = "ember";
                        private int _uses = 0;

                        public void Speak()
                        {
                            _uses++;
                            Console.WriteLine($"You speak the word \"{_word}\". (use {_uses})");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Which one is the fact?",
                Prompt = """
                    This program won't run: Sharpen reports **CS0191** inside LevelUp. Someone made the wrong field readonly. A hero's name never changes, but her level does. Make `_name` readonly and `_level` an ordinary private field, so it prints:

                    ```text
                    Wren reaches level 2.
                    Wren reaches level 3.
                    ```

                    Until unit 2.4, every hero this class makes is called Wren.
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();

                    class Hero
                    {
                        private string _name = "Wren";
                        private readonly int _level = 1;

                        public void LevelUp()
                        {
                            _level++;
                            Console.WriteLine($"{_name} reaches level {_level}.");
                        }
                    }
                    """,
                ExpectedOutput = "Wren reaches level 2.\nWren reaches level 3.",
                MustContain = ["private readonly string _name", "private int _level"],
                Hint = "Move the word readonly from one field to the other.",
                Solution = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();

                    class Hero
                    {
                        private readonly string _name = "Wren";
                        private int _level = 1;

                        public void LevelUp()
                        {
                            _level++;
                            Console.WriteLine($"{_name} reaches level {_level}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A belt of pouches",
                Prompt = """
                    Write a class `Belt` with a private readonly array `_pouches` of four strings, each `empty`, a public method `Fill` that takes a pouch number and an item and puts the item in that pouch, and a public method `Show` that prints each pouch on its own line, numbered from 1. Fill pouch 0 with herbs and pouch 3 with chalk, then show the belt:

                    ```text
                    1: herbs
                    2: empty
                    3: empty
                    4: chalk
                    ```
                    """,
                ExpectedOutput = "1: herbs\n2: empty\n3: empty\n4: chalk",
                MustContain = ["private readonly string[] _pouches", "public void Fill(int", "public void Show()"],
                MustNotContain = ["1: herbs", "4: chalk"],
                Hint = "Fill changes one element: _pouches[pouch] = item;. Show loops with for, printing i + 1 and the element at i.",
                Solution = """
                    var belt = new Belt();
                    belt.Fill(0, "herbs");
                    belt.Fill(3, "chalk");
                    belt.Show();

                    class Belt
                    {
                        private readonly string[] _pouches = ["empty", "empty", "empty", "empty"];

                        public void Fill(int pouch, string item)
                        {
                            _pouches[pouch] = item;
                        }

                        public void Show()
                        {
                            for (int i = 0; i < _pouches.Length; i++)
                            {
                                Console.WriteLine($"{i + 1}: {_pouches[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the sword",
                Prompt = """
                    Without looking back, write a class `Sword` with a private readonly base damage of 10, a private readonly maximum sharpness of 9, and a private sharpness that starts at 0. Its public method `Sharpen` adds 3 sharpness, never going past the maximum, and prints the damage: the base damage plus the sharpness. Sharpen it four times, with a loop:

                    ```text
                    The blade gleams. Damage: 13
                    The blade gleams. Damage: 16
                    The blade gleams. Damage: 19
                    The blade gleams. Damage: 19
                    ```
                    """,
                ExpectedOutput = "The blade gleams. Damage: 13\nThe blade gleams. Damage: 16\nThe blade gleams. Damage: 19\nThe blade gleams. Damage: 19",
                MustContain = ["private readonly int", "private int _sharpness", "public void Sharpen()"],
                MustNotContain = ["Damage: 13", "Damage: 19"],
                Hint = "Two readonly fields for the facts and one ordinary field for the sharpness. Math.Min keeps the sharpness at most 9.",
                Solution = """
                    var sword = new Sword();
                    for (int i = 0; i < 4; i++)
                    {
                        sword.Sharpen();
                    }

                    class Sword
                    {
                        // Rule: 0 <= _sharpness <= _maxSharpness
                        private readonly int _baseDamage = 10;
                        private readonly int _maxSharpness = 9;
                        private int _sharpness = 0;

                        public void Sharpen()
                        {
                            _sharpness = Math.Min(_sharpness + 3, _maxSharpness);
                            Console.WriteLine($"The blade gleams. Damage: {_baseDamage + _sharpness}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A quest with an ID",
                Prompt = """
                    Emberfall's quest IDs never change. Write a class `Quest` with private readonly fields for the ID, `Z01-Q003`, the title, `Wolves at the mill`, and the number of wolves needed, 5, and a private field counting the wolves defeated. `Defeat` counts one wolf, but never more than are needed. `Describe` returns a line about the quest, ending in ` (complete)` once every wolf is defeated. Defeat three wolves and print the description, then defeat three more and print it again:

                    ```text
                    Z01-Q003 Wolves at the mill: 3/5
                    Z01-Q003 Wolves at the mill: 5/5 (complete)
                    ```
                    """,
                ExpectedOutput = "Z01-Q003 Wolves at the mill: 3/5\nZ01-Q003 Wolves at the mill: 5/5 (complete)",
                MustContain = ["private readonly string _id", "private readonly int _needed", "private int _defeated"],
                MustNotContain = ["3/5", "5/5"],
                Hint = "Defeat is one line with Math.Min. Describe builds the line, then adds \" (complete)\" when _defeated equals _needed.",
                Solution = """
                    var quest = new Quest();
                    for (int i = 0; i < 3; i++)
                    {
                        quest.Defeat();
                    }

                    Console.WriteLine(quest.Describe());

                    for (int i = 0; i < 3; i++)
                    {
                        quest.Defeat();
                    }

                    Console.WriteLine(quest.Describe());

                    class Quest
                    {
                        // Rule: 0 <= _defeated <= _needed
                        private readonly string _id = "Z01-Q003";
                        private readonly string _title = "Wolves at the mill";
                        private readonly int _needed = 5;
                        private int _defeated = 0;

                        public void Defeat()
                        {
                            _defeated = Math.Min(_defeated + 1, _needed);
                        }

                        public string Describe()
                        {
                            string line = $"{_id} {_title}: {_defeated}/{_needed}";
                            return _defeated == _needed ? line + " (complete)" : line;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Empty the bag, keep the bag",
                Prompt = """
                    This won't run: Sharpen reports **CS0191** inside Empty, which tries to give `_slots` a brand-new array. The field is readonly, and it should stay that way. Change Empty so it sets each slot back to `empty` with a loop instead. It should print:

                    ```text
                    rope, map, empty
                    empty, empty, empty
                    ```
                    """,
                StarterCode = """
                    var bag = new Bag();
                    bag.Put(0, "rope");
                    bag.Put(1, "map");
                    bag.Show();
                    bag.Empty();
                    bag.Show();

                    class Bag
                    {
                        private readonly string[] _slots = ["empty", "empty", "empty"];

                        public void Put(int slot, string item)
                        {
                            _slots[slot] = item;
                        }

                        public void Empty()
                        {
                            _slots = ["empty", "empty", "empty"];
                        }

                        public void Show()
                        {
                            Console.WriteLine(string.Join(", ", _slots));
                        }
                    }
                    """,
                ExpectedOutput = "rope, map, empty\nempty, empty, empty",
                MustContain = ["private readonly string[] _slots"],
                Hint = "A for loop over the positions of _slots, setting each element to \"empty\", changes the elements without changing the field.",
                Solution = """
                    var bag = new Bag();
                    bag.Put(0, "rope");
                    bag.Put(1, "map");
                    bag.Show();
                    bag.Empty();
                    bag.Show();

                    class Bag
                    {
                        private readonly string[] _slots = ["empty", "empty", "empty"];

                        public void Put(int slot, string item)
                        {
                            _slots[slot] = item;
                        }

                        public void Empty()
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                _slots[i] = "empty";
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine(string.Join(", ", _slots));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The spell book",
                Prompt = """
                    Write a class `SpellBook`. Its spells and their costs never change, so keep them in private readonly arrays: `spark` costs 3 mana, `frost` 5 and `flame` 8. Its mana is between 0 and 12, starting at 12. It has:

                    - `Cast`, which takes a spell's number. A number that isn't in the book gets `There's no spell 7.` (with the number). A spell that costs more than the mana left gets `Not enough mana for flame.` (with its name). Otherwise it spends the mana and prints the spell and the mana left.
                    - `Rest`, which restores 6 mana, never past 12, and prints the mana.

                    Cast spell 1, rest, cast spell 2 twice, then spell 7, then spell 0:

                    ```text
                    You cast frost. Mana: 7/12
                    You rest. Mana: 12/12
                    You cast flame. Mana: 4/12
                    Not enough mana for flame.
                    There's no spell 7.
                    You cast spark. Mana: 1/12
                    ```
                    """,
                ExpectedOutput = "You cast frost. Mana: 7/12\nYou rest. Mana: 12/12\nYou cast flame. Mana: 4/12\nNot enough mana for flame.\nThere's no spell 7.\nYou cast spark. Mana: 1/12",
                MustContain = ["private readonly string[]", "private readonly int[]", "private int _mana"],
                MustNotContain = ["Mana: 7", "Mana: 12/12"],
                Hint = "A spell's number is a position in both arrays. Check the number is between 0 and the length minus 1 first, then the cost, each with a guard clause.",
                Solution = """
                    var book = new SpellBook();
                    book.Cast(1);
                    book.Rest();
                    book.Cast(2);
                    book.Cast(2);
                    book.Cast(7);
                    book.Cast(0);

                    class SpellBook
                    {
                        // Rule: 0 <= _mana <= _maxMana
                        private readonly string[] _names = ["spark", "frost", "flame"];
                        private readonly int[] _costs = [3, 5, 8];
                        private readonly int _maxMana = 12;
                        private int _mana = 12;

                        public void Cast(int spell)
                        {
                            if (spell < 0 || spell >= _names.Length)
                            {
                                Console.WriteLine($"There's no spell {spell}.");
                                return;
                            }

                            if (_costs[spell] > _mana)
                            {
                                Console.WriteLine($"Not enough mana for {_names[spell]}.");
                                return;
                            }

                            _mana -= _costs[spell];
                            Console.WriteLine($"You cast {_names[spell]}. Mana: {_mana}/{_maxMana}");
                        }

                        public void Rest()
                        {
                            _mana = Math.Min(_mana + 6, _maxMana);
                            Console.WriteLine($"You rest. Mana: {_mana}/{_maxMana}");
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
                Prompt = """
                    This won't run: Sharpen reports **CS0191**: A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer). One of the two fields should be readonly and the other shouldn't. Fix it so it prints:

                    ```text
                    Still locked.
                    The lid creaks open.
                    ```
                    """,
                BrokenCode = """
                    var chest = new Chest();
                    chest.TryKey("rust");
                    chest.TryKey("ember");

                    class Chest
                    {
                        private readonly string _key = "ember";
                        private readonly bool _locked = true;

                        public void TryKey(string key)
                        {
                            if (key == _key)
                            {
                                _locked = false;
                            }

                            Console.WriteLine(_locked ? "Still locked." : "The lid creaks open.");
                        }
                    }
                    """,
                ExpectedOutput = "Still locked.\nThe lid creaks open.",
                Hint = "The key is a fact about the chest. Whether it's locked is state that changes when the right key turns.",
                Solution = """
                    var chest = new Chest();
                    chest.TryKey("rust");
                    chest.TryKey("ember");

                    class Chest
                    {
                        private readonly string _key = "ember";
                        private bool _locked = true;

                        public void TryKey(string key)
                        {
                            if (key == _key)
                            {
                                _locked = false;
                            }

                            Console.WriteLine(_locked ? "Still locked." : "The lid creaks open.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.4.d2",
                Prompt = "This should print `Health: 50/80`, but Sharpen reports **CS0236**: A field initializer cannot reference the non-static field, method, or property 'Hero._maxHealth'. A field's starting value can't use another field. Until unit 2.4, give `_health` the number itself.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.TakeDamage(30);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private readonly int _maxHealth = 80;
                        private int _health = _maxHealth;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 50/80",
                Hint = "The hero starts with full health, so _health starts at the same number as _maxHealth. Write that number.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(30);

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private readonly int _maxHealth = 80;
                        private int _health = 80;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                            Console.WriteLine($"Health: {_health}/{_maxHealth}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does readonly mean on a field?",
                null,
                ["It gets its value as the object is made, and nothing can change it after that", "Only code inside the class can read it", "It can be read by anyone but changed only by public methods", "It's the same for every object and fixed before the program runs"],
                0,
                "A readonly field is set once, as the object is made, and then only read. The last option describes const."),
            new QuizQuestion(
                "With what you know so far, where can a readonly field get its value?",
                null,
                ["In its declaration, as in private readonly int _damage = 12;", "In any method of its class", "In the code at the top of the file", "Anywhere, as long as it's only once"],
                0,
                "For now, the declaration is the only place. Unit 2.4 adds constructors, which can set it too."),
            new QuizQuestion(
                "Does Score compile?",
                """
                class Board
                {
                    private readonly int[] _scores = [0, 0];

                    public void Score()
                    {
                        _scores[0] = 5;
                    }
                }
                """,
                ["Yes: readonly fixes which array the field refers to, not its elements", "No: CS0191, because the array is readonly", "No: CS0122, because _scores is private", "Yes, but the change is thrown away"],
                0,
                "Changing an element leaves the field referring to the same array, so readonly allows it. _scores = [5, 0]; would be CS0191."),
            new QuizQuestion(
                "Which of these should be a readonly field?",
                null,
                ["A quest's ID", "A hero's current health", "The gold in a purse", "The arrows left in a quiver"],
                0,
                "An ID is a fact that never changes once the quest exists. The others change as the game is played."),
            new QuizQuestion(
                "What does CS0191 mean?",
                null,
                ["Code tried to assign a readonly field somewhere it isn't allowed", "A private field was used outside its class", "A field has no starting value", "Two fields have the same name"],
                0,
                "CS0191 is the compiler keeping readonly's promise: the field can only get its value in its declaration or a constructor."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.4.c1", "What does readonly do to a field?", "It gets its value as the object is made, and after that nothing can assign to it, not even the class."),
            new RecapCard("2.2.4.c2", "Where does a readonly field get its value?", "In its declaration for now. From unit 2.4, a constructor can set it too."),
            new RecapCard("2.2.4.c3", "Can a readonly array's elements change?", "Yes. readonly fixes which array the field refers to; the elements can still change."),
            new RecapCard("2.2.4.c4", "What error does assigning a readonly field in a method give?", "CS0191."),
        ],
    };

    private static LessonContent DecidingWhatOthersCanSee() => new()
    {
        LessonId = "2.2.5",
        Concept = """
            Every class now has two sides. The inside is its private fields and helpers: how it works. The outside is its **public surface**: its public members, everything other code can see and use. Designing a class is mostly deciding what goes on the outside. The rule of thumb: start with everything private, and make a member public only when other code needs it.

            **Why it matters.** Every public member is a promise. Other code starts calling it, and the more code calls it, the harder it is to change. Private members are promises to nobody, so you can rename them, split them or delete them whenever you like. A Hero class whose public surface is just TakeDamage, Heal and Describe can change completely inside as Emberfall grows armour, shields and blessings, and not one line of the rest of the game has to change.

            Think of a lantern. Its outside is a handle and a little knob: turn the knob, and the flame comes up. Inside are the wick and the oil. A lantern maker can fit a better wick next year, and everyone who knows how to turn the knob can still use the lantern.

            **Same outside, different inside.** These two Hero classes keep their health in different ways, but their public surfaces match, so code that uses one works with the other, unchanged. `hero.TakeDamage(20)` followed by `hero.Describe()` gives `Health: 30/50` with either.

            ```
            class Hero
            {
                private readonly int _maxHealth = 50;
                private int _health = 50;

                public void TakeDamage(int amount)
                {
                    _health = Math.Max(_health - amount, 0);
                }

                public string Describe() => $"Health: {_health}/{_maxHealth}";
            }
            ```

            ```
            class Hero
            {
                private readonly int _maxHealth = 50;
                private int _damageTaken = 0;

                public void TakeDamage(int amount)
                {
                    _damageTaken = Math.Min(_damageTaken + amount, _maxHealth);
                }

                public string Describe() => $"Health: {_maxHealth - _damageTaken}/{_maxHealth}";
            }
            ```

            **Four questions to ask of each member:**

            1. Does code outside the class need it? If not, it's private. Fields always are.
            2. Is it named for what the caller wants? Buy, Rest and IsDefeated say what they're for. A name like UpdateArray says how the class works inside, which is nobody else's business.
            3. Could it answer a question instead of handing over data? `CanAfford(price)` is better than GetGold when what the caller really wants to know is whether they can buy something. With GetGold, every caller does the sum, and one of them gets it wrong.
            4. Does it hand out something the caller could use to break the rules? A public method that returns a private array hands over a reference to it (lesson 1.15.5), and the caller can change its elements behind the class's back. Return a copy, `[.. _items]`, or answer the question the caller really has.

            **The rules:**

            1. Fields are private.
            2. Methods start private, and become public when code outside needs them.
            3. Keep the public surface small, with names that say what the caller gets.
            4. Never hand out a private array: hand out a copy, or an answer.

            **Common mistakes.** None of these stops the program compiling, which is why they're easy to miss:

            - Making members public "in case they're needed". Each one is something you can no longer change freely.
            - Returning a private array. The class's rules can then be broken from anywhere.
            - Leaving a helper public when only the class's own methods call it.
            """,
        UnderTheHood = """
            Programmers often design the outside first. Before writing a class, write the code that will use it, the way you wish it read: `if (purse.CanAfford(price))`, `hero.TakeDamage(12)`. Whatever that code calls is the public surface. Everything else the class needs is private.

            When you change a public member, say by renaming it, the compiler reports every line that used the old name, so nothing is missed. But in a big game that can be hundreds of lines in dozens of places. Changing a private member only ever touches one class.

            Why does returning an array leak? An array variable holds a reference, not the elements. `return _items;` hands back the reference, so the caller ends up with a second key to the same chest, like `backup = hp` in lesson 1.15.5. `return [.. _items];` builds a new array with the same elements, so the caller's changes go to that one. Copying takes a little time for a big array, but for the handful of things a class like this holds, it's nothing. Part 3 shows ways to let other code read a collection without being able to change it, and without a copy.

            `readonly` and a copy work together. `readonly` stops the class itself swapping the array for another; handing out copies stops everyone else changing what's in it.
            """,
        Words =
        [
            new GlossaryWord("public surface", "A class's public members: everything other code can see and use. Everything else is the class's own business."),
        ],
        Examples =
        [
            new WorkedExample(
                "Answering, not handing over",
                """
                var purse = new Purse();
                purse.Earn(20);

                int[] prices = [12, 25, 30];
                foreach (int price in prices)
                {
                    string answer = purse.CanAfford(price) ? "yes" : "no";
                    Console.WriteLine($"Can afford {price} gold? {answer}");
                }

                class Purse
                {
                    private int _gold = 0;

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public bool CanAfford(int price) => price <= _gold;
                }
                """,
                """
                This prints `Can afford 12 gold? yes`, `Can afford 25 gold? no` and `Can afford 30 gold? no`.

                The purse never hands out its gold. Code outside asks the question it really has, "can I afford this?", and the purse answers. The sum lives in one place, CanAfford, so if buying rules change, for example a discount for members of a guild, only that method changes.

                **Try this:** add a method `public int Shortfall(int price)` that returns how much more gold is needed, or 0 if none, and print it for each price.
                """),
            new WorkedExample(
                "Same outside, new inside",
                """
                var hero = new Hero();
                hero.TakeDamage(20);
                Console.WriteLine(hero.Describe());
                hero.TakeDamage(45);
                Console.WriteLine(hero.Describe());

                class Hero
                {
                    // Rule: 0 <= _damageTaken <= _maxHealth
                    private readonly int _maxHealth = 50;
                    private int _damageTaken = 0;

                    public void TakeDamage(int amount)
                    {
                        _damageTaken = Math.Min(_damageTaken + amount, _maxHealth);
                    }

                    public string Describe() => $"Health: {_maxHealth - _damageTaken}/{_maxHealth}";
                }
                """,
                """
                This prints `Health: 30/50` and then `Health: 0/50`.

                This hero keeps the damage taken, not the health left, and works the health out when Describe is called. The code at the top can't tell: it only ever sees TakeDamage and Describe. Swap in the other Hero from the lesson, and the output is the same.

                Why would you change the inside? Keeping damage taken makes some things easier later, such as a log of how much each fight cost. Because the public surface stayed the same, you could make that change without touching any other code.

                **Try this:** add a public method `IsDefeated` that returns `_damageTaken == _maxHealth`, and print it at the end.
                """),
            new WorkedExample(
                "Handing out a copy",
                """
                var pack = new Pack();
                string[] list = pack.GetItems();
                list[0] = "gold bar";
                Console.WriteLine($"Your list: {string.Join(", ", list)}");
                pack.Show();

                class Pack
                {
                    private readonly string[] _items = ["rope", "bread", "flint"];

                    public string[] GetItems() => [.. _items];

                    public void Show()
                    {
                        Console.WriteLine($"Pack: {string.Join(", ", _items)}");
                    }
                }
                """,
                """
                This prints `Your list: gold bar, bread, flint` and then `Pack: rope, bread, flint`.

                GetItems returns `[.. _items]`, a new array with the same elements. The code at the top changes its own copy, and the pack's array isn't touched.

                **Try this:** change GetItems to `=> _items;` and run it again. Now the pack really does hold a gold bar: the code at the top changed the private array through the reference it was handed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pack = new Pack();
                string[] list = pack.GetItems();
                list[1] = "dragon egg";
                pack.Show();

                class Pack
                {
                    private readonly string[] _items = ["rope", "bread"];

                    public string[] GetItems() => _items;

                    public void Show()
                    {
                        Console.WriteLine(string.Join(", ", _items));
                    }
                }
                """,
                "What does this print?",
                ["rope, dragon egg", "rope, bread", "Error CS0191: _items is readonly", "Error CS0122: _items is private"],
                0,
                "GetItems hands back the reference to the private array, so list and _items are the same array. Changing an element through list changes the pack."),
            new PredictQuestion(
                """
                var pack = new Pack();
                string[] list = pack.GetItems();
                list[1] = "dragon egg";
                pack.Show();

                class Pack
                {
                    private readonly string[] _items = ["rope", "bread"];

                    public string[] GetItems() => [.. _items];

                    public void Show()
                    {
                        Console.WriteLine(string.Join(", ", _items));
                    }
                }
                """,
                "This time GetItems returns [.. _items]. What does it print?",
                ["rope, bread", "rope, dragon egg", "dragon egg, bread", "Error CS0191: _items is readonly"],
                0,
                "[.. _items] makes a new array with the same elements. The code at the top changes the copy, and the pack's own array stays as it was."),
            new PredictQuestion(
                """
                var gate = new Gate();
                Console.WriteLine(gate.CanPass(3));
                Console.WriteLine(gate.CanPass(9));

                class Gate
                {
                    private readonly int _toll = 5;

                    public bool CanPass(int gold) => gold >= _toll;
                }
                """,
                "What does this print?",
                ["False, then True", "True, then False", "5, then 5", "Error CS0122: _toll is private"],
                0,
                "The toll stays private; the gate only answers the question. 3 gold isn't enough for a toll of 5, and 9 is."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Hide the helper",
                Prompt = "Only the shop's own Sell method uses `Discount`, but it's public, so it's part of the shop's public surface by mistake. Make it private. The program still prints `The lantern is yours for 30 gold.` and `The rope is yours for 7 gold.`",
                StarterCode = """
                    var shop = new Shop();
                    shop.Sell("lantern", 40);
                    shop.Sell("rope", 10);

                    class Shop
                    {
                        public void Sell(string item, int price)
                        {
                            Console.WriteLine($"The {item} is yours for {Discount(price)} gold.");
                        }

                        public int Discount(int price) => price * 3 / 4;
                    }
                    """,
                ExpectedOutput = "The lantern is yours for 30 gold.\nThe rope is yours for 7 gold.",
                MustContain = ["private int Discount("],
                Hint = "One word changes, on the line that declares Discount.",
                Solution = """
                    var shop = new Shop();
                    shop.Sell("lantern", 40);
                    shop.Sell("rope", 10);

                    class Shop
                    {
                        public void Sell(string item, int price)
                        {
                            Console.WriteLine($"The {item} is yours for {Discount(price)} gold.");
                        }

                        private int Discount(int price) => price * 3 / 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask, don't take",
                Prompt = """
                    Write a class `Purse` with a private `_gold` starting at 0, a public `Earn`, and a public method `CanAfford` that takes a price and answers whether the purse can pay it. Don't give the purse any way to hand out its gold. Earn 18, then check the prices in `[10, 18, 25]` with a loop:

                    ```text
                    10 gold: yes
                    18 gold: yes
                    25 gold: no
                    ```
                    """,
                ExpectedOutput = "10 gold: yes\n18 gold: yes\n25 gold: no",
                MustContain = ["private int _gold", "public bool CanAfford(int"],
                MustNotContain = ["GetGold", "public int"],
                Hint = "CanAfford can be one line: => price <= _gold;. At the top, ?: turns its answer into yes or no.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(18);

                    int[] prices = [10, 18, 25];
                    foreach (int price in prices)
                    {
                        string answer = purse.CanAfford(price) ? "yes" : "no";
                        Console.WriteLine($"{price} gold: {answer}");
                    }

                    class Purse
                    {
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            _gold += amount;
                        }

                        public bool CanAfford(int price) => price <= _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Stop the leak",
                Prompt = """
                    GetItems hands out the pack's private array, so the code at the top changes the pack without meaning to. Change GetItems so it returns a copy. It should print:

                    ```text
                    Your list: dragon scale, map, salt
                    Pack: torch, map, salt
                    ```
                    """,
                StarterCode = """
                    var pack = new Pack();
                    string[] list = pack.GetItems();
                    list[0] = "dragon scale";
                    Console.WriteLine($"Your list: {string.Join(", ", list)}");
                    pack.Show();

                    class Pack
                    {
                        private readonly string[] _items = ["torch", "map", "salt"];

                        public string[] GetItems() => _items;

                        public void Show()
                        {
                            Console.WriteLine($"Pack: {string.Join(", ", _items)}");
                        }
                    }
                    """,
                ExpectedOutput = "Your list: dragon scale, map, salt\nPack: torch, map, salt",
                Hint = "A spread from lesson 1.15.1 makes a new array with the same elements: [.. _items].",
                Solution = """
                    var pack = new Pack();
                    string[] list = pack.GetItems();
                    list[0] = "dragon scale";
                    Console.WriteLine($"Your list: {string.Join(", ", list)}");
                    pack.Show();

                    class Pack
                    {
                        private readonly string[] _items = ["torch", "map", "salt"];

                        public string[] GetItems() => [.. _items];

                        public void Show()
                        {
                            Console.WriteLine($"Pack: {string.Join(", ", _items)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A small surface",
                Prompt = """
                    Write a class `Campfire` whose public surface is exactly three methods: `AddWood`, `Burn` and `IsLit`. Inside, keep the wood in a private field `_wood`, starting at 0. AddWood adds 2 wood. Burn uses 1 wood, if there is any. IsLit answers whether any wood is left. Add wood once, then burn three times with a loop, printing whether the fire is lit after each burn:

                    ```text
                    Lit: True
                    Lit: False
                    Lit: False
                    ```
                    """,
                ExpectedOutput = "Lit: True\nLit: False\nLit: False",
                MustContain = ["private int _wood", "public void AddWood()", "public void Burn()", "public bool IsLit()"],
                MustNotContain = ["Lit: True", "Lit: False"],
                Hint = "Burn only takes wood away when _wood is more than 0, which keeps the rule that the wood never goes below 0. IsLit is one line: => _wood > 0;.",
                Solution = """
                    var fire = new Campfire();
                    fire.AddWood();
                    for (int i = 0; i < 3; i++)
                    {
                        fire.Burn();
                        Console.WriteLine($"Lit: {fire.IsLit()}");
                    }

                    class Campfire
                    {
                        // Rule: _wood is never below 0.
                        private int _wood = 0;

                        public void AddWood()
                        {
                            _wood += 2;
                        }

                        public void Burn()
                        {
                            if (_wood > 0)
                            {
                                _wood--;
                            }
                        }

                        public bool IsLit() => _wood > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quote",
                Prompt = """
                    Without looking back, write a class `Shop` whose wares and prices are in private readonly arrays: `rope` at 3 gold, `torch` at 1 and `lantern` at 12. Its public surface is one method, `Quote`, which takes an item and returns a line about it. A private helper, `Find`, returns the item's position in the wares, or -1 if the shop doesn't sell it: `Array.IndexOf` (lesson 1.8.8) does exactly that. Ask the player for an item, twice, with `What would you like?`.

                    If the player types `torch` and then `sword`:

                    ```text
                    What would you like?
                    A torch costs 1 gold.
                    What would you like?
                    Sorry, no sword here.
                    ```
                    """,
                Input = ["torch", "sword"],
                ExpectedOutput = "What would you like?\nA torch costs 1 gold.\nWhat would you like?\nSorry, no sword here.",
                MustContain = ["private readonly string[]", "private readonly int[]", "public string Quote(string", "private int Find(string"],
                Hint = "Quote calls Find first. If it gets -1, it returns the sorry line; otherwise it uses the position to look up the price.",
                Solution = """
                    var shop = new Shop();
                    for (int i = 0; i < 2; i++)
                    {
                        Console.WriteLine("What would you like?");
                        string item = Console.ReadLine() ?? "";
                        Console.WriteLine(shop.Quote(item));
                    }

                    class Shop
                    {
                        private readonly string[] _wares = ["rope", "torch", "lantern"];
                        private readonly int[] _prices = [3, 1, 12];

                        public string Quote(string item)
                        {
                            int index = Find(item);
                            if (index == -1)
                            {
                                return $"Sorry, no {item} here.";
                            }

                            return $"A {item} costs {_prices[index]} gold.";
                        }

                        private int Find(string item) => Array.IndexOf(_wares, item);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "New inside, same outside",
                Prompt = "This Hero keeps its health in `_health`. Rewrite its inside to keep `_damageTaken` instead, starting at 0, with no `_health` field at all. Don't change its public methods or the code at the top: the output must stay `Health: 65/80`, then `Health: 0/80`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    hero.Heal(10);
                    Console.WriteLine(hero.Describe());
                    hero.TakeDamage(90);
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        // Rule: 0 <= _health <= _maxHealth
                        private readonly int _maxHealth = 80;
                        private int _health = 80;

                        public void TakeDamage(int amount)
                        {
                            _health = Math.Max(_health - amount, 0);
                        }

                        public void Heal(int amount)
                        {
                            _health = Math.Min(_health + amount, _maxHealth);
                        }

                        public string Describe() => $"Health: {_health}/{_maxHealth}";
                    }
                    """,
                ExpectedOutput = "Health: 65/80\nHealth: 0/80",
                MustContain = ["private int _damageTaken", "public void TakeDamage(int amount)", "public void Heal(int amount)", "public string Describe()"],
                MustNotContain = ["_health"],
                Hint = "Damage taken goes up when the hero is hit and down when she's healed, staying between 0 and _maxHealth. The health to describe is _maxHealth - _damageTaken.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    hero.Heal(10);
                    Console.WriteLine(hero.Describe());
                    hero.TakeDamage(90);
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        // Rule: 0 <= _damageTaken <= _maxHealth
                        private readonly int _maxHealth = 80;
                        private int _damageTaken = 0;

                        public void TakeDamage(int amount)
                        {
                            _damageTaken = Math.Min(_damageTaken + amount, _maxHealth);
                        }

                        public void Heal(int amount)
                        {
                            _damageTaken = Math.Max(_damageTaken - amount, 0);
                        }

                        public string Describe() => $"Health: {_maxHealth - _damageTaken}/{_maxHealth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count, don't hand over",
                Prompt = """
                    Write a class `Backpack` that holds up to four items in a private readonly array, with a private count of how many are packed. Its public surface:

                    - `Add`, which takes an item and packs it if there's room, printing `Packed the rope.`, or prints `No room for the anvil.` if the backpack is full;
                    - `Count`, which returns how many items are packed;
                    - `Has`, which takes an item and answers whether it's packed.

                    Add each of `["rope", "bread", "map", "flint", "anvil"]` with a loop, then print:

                    ```text
                    Packed the rope.
                    Packed the bread.
                    Packed the map.
                    Packed the flint.
                    No room for the anvil.
                    Items: 4
                    Has a map: True
                    Has an anvil: False
                    ```
                    """,
                ExpectedOutput = "Packed the rope.\nPacked the bread.\nPacked the map.\nPacked the flint.\nNo room for the anvil.\nItems: 4\nHas a map: True\nHas an anvil: False",
                MustContain = ["private readonly string[] _items", "private int _count", "public int Count()", "public bool Has(string"],
                MustNotContain = ["Items: 4"],
                Hint = "Start the array as four empty strings, \"\". The next free slot is always at position _count. Has only needs to look at the first _count slots.",
                Solution = """
                    var backpack = new Backpack();
                    string[] things = ["rope", "bread", "map", "flint", "anvil"];
                    foreach (string thing in things)
                    {
                        backpack.Add(thing);
                    }

                    Console.WriteLine($"Items: {backpack.Count()}");
                    Console.WriteLine($"Has a map: {backpack.Has("map")}");
                    Console.WriteLine($"Has an anvil: {backpack.Has("anvil")}");

                    class Backpack
                    {
                        // Rule: 0 <= _count <= _items.Length
                        private readonly string[] _items = ["", "", "", ""];
                        private int _count = 0;

                        public void Add(string item)
                        {
                            if (_count == _items.Length)
                            {
                                Console.WriteLine($"No room for the {item}.");
                                return;
                            }

                            _items[_count] = item;
                            _count++;
                            Console.WriteLine($"Packed the {item}.");
                        }

                        public int Count() => _count;

                        public bool Has(string item)
                        {
                            for (int i = 0; i < _count; i++)
                            {
                                if (_items[i] == item)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log",
                Prompt = """
                    Write a class `QuestLog` for three quests. Their names never change, so keep them in a private readonly array: `Wolves at the mill`, `The drowned bell` and `Salt for the shrine`. Keep which ones are done in a private readonly array of bools, all false at the start. Its public surface:

                    - `Complete`, which takes a quest's number, marks it done and prints `Quest complete: The drowned bell`. A number that isn't in the log, or a quest that's already done, changes nothing and prints `Nothing to complete.`
                    - `Report`, which prints each quest with `[x]` in front if it's done or `[ ]` if not, then how many are done.

                    A private helper, `CountDone`, counts the finished quests for Report. Complete quest 1, quest 1 again, quest 5 and quest 0, then show the report:

                    ```text
                    Quest complete: The drowned bell
                    Nothing to complete.
                    Nothing to complete.
                    Quest complete: Wolves at the mill
                    [x] Wolves at the mill
                    [x] The drowned bell
                    [ ] Salt for the shrine
                    Done: 2 of 3
                    ```
                    """,
                ExpectedOutput = "Quest complete: The drowned bell\nNothing to complete.\nNothing to complete.\nQuest complete: Wolves at the mill\n[x] Wolves at the mill\n[x] The drowned bell\n[ ] Salt for the shrine\nDone: 2 of 3",
                MustContain = ["private readonly string[] _names", "private readonly bool[] _done", "private int CountDone()", "public void Complete(int", "public void Report()"],
                MustNotContain = ["Done: 2"],
                Hint = "One guard clause in Complete covers all three refusals, joined with ||; check the number is in range before looking at _done[quest]. CountDone is a loop with a counter, as in lesson 1.8.6.",
                Solution = """
                    var log = new QuestLog();
                    log.Complete(1);
                    log.Complete(1);
                    log.Complete(5);
                    log.Complete(0);
                    log.Report();

                    class QuestLog
                    {
                        private readonly string[] _names = ["Wolves at the mill", "The drowned bell", "Salt for the shrine"];
                        private readonly bool[] _done = [false, false, false];

                        public void Complete(int quest)
                        {
                            if (quest < 0 || quest >= _names.Length || _done[quest])
                            {
                                Console.WriteLine("Nothing to complete.");
                                return;
                            }

                            _done[quest] = true;
                            Console.WriteLine($"Quest complete: {_names[quest]}");
                        }

                        public void Report()
                        {
                            for (int i = 0; i < _names.Length; i++)
                            {
                                string box = _done[i] ? "[x]" : "[ ]";
                                Console.WriteLine($"{box} {_names[i]}");
                            }

                            Console.WriteLine($"Done: {CountDone()} of {_names.Length}");
                        }

                        private int CountDone()
                        {
                            int count = 0;
                            foreach (bool done in _done)
                            {
                                if (done)
                                {
                                    count++;
                                }
                            }

                            return count;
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
                Prompt = """
                    Somebody's code set the rope's price to 0, through the array that GetPrices handed out. Change GetPrices so it hands back a copy, and the shop's own prices are safe. It should print:

                    ```text
                    rope: 3 gold
                    torch: 1 gold
                    ```
                    """,
                BrokenCode = """
                    var shop = new Shop();
                    int[] prices = shop.GetPrices();
                    prices[0] = 0;
                    shop.Show();

                    class Shop
                    {
                        private readonly string[] _wares = ["rope", "torch"];
                        private readonly int[] _prices = [3, 1];

                        public int[] GetPrices() => _prices;

                        public void Show()
                        {
                            for (int i = 0; i < _wares.Length; i++)
                            {
                                Console.WriteLine($"{_wares[i]}: {_prices[i]} gold");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "rope: 3 gold\ntorch: 1 gold",
                Hint = "Returning _prices hands out a reference to the shop's own array. Return a new array with the same elements instead.",
                Solution = """
                    var shop = new Shop();
                    int[] prices = shop.GetPrices();
                    prices[0] = 0;
                    shop.Show();

                    class Shop
                    {
                        private readonly string[] _wares = ["rope", "torch"];
                        private readonly int[] _prices = [3, 1];

                        public int[] GetPrices() => [.. _prices];

                        public void Show()
                        {
                            for (int i = 0; i < _wares.Length; i++)
                            {
                                Console.WriteLine($"{_wares[i]}: {_prices[i]} gold");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.5.d2",
                Prompt = "This should print `Your bill: 7 gold` for 3 nights and 2 meals, but Sharpen reports **CS0122**: 'Inn.RoomCost(int)' is inaccessible due to its protection level. RoomCost is one of the inn's private helpers. Use its public method instead.",
                BrokenCode = """
                    var inn = new Inn();
                    Console.WriteLine($"Your bill: {inn.RoomCost(3)} gold");

                    class Inn
                    {
                        private readonly int _pricePerNight = 1;
                        private readonly int _pricePerMeal = 2;

                        public int Bill(int nights, int meals) => RoomCost(nights) + meals * _pricePerMeal;

                        private int RoomCost(int nights) => nights * _pricePerNight;
                    }
                    """,
                ExpectedOutput = "Your bill: 7 gold",
                Hint = "The inn's public surface has one method. It takes the nights and the meals.",
                Solution = """
                    var inn = new Inn();
                    Console.WriteLine($"Your bill: {inn.Bill(3, 2)} gold");

                    class Inn
                    {
                        private readonly int _pricePerNight = 1;
                        private readonly int _pricePerMeal = 2;

                        public int Bill(int nights, int meals) => RoomCost(nights) + meals * _pricePerMeal;

                        private int RoomCost(int nights) => nights * _pricePerNight;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a class's public surface?",
                null,
                ["Its public members: everything other code can see and use", "The first method written in the class", "All of its fields, public or private", "The statements at the top of the file"],
                0,
                "The public surface is the outside of the class. Everything private is its own business, which it can change freely."),
            new QuizQuestion(
                "When should a method be public?",
                null,
                ["When code outside the class needs to call it", "Always, in case it's needed later", "Never: every method should be private", "When it's longer than ten lines"],
                0,
                "Start private, and widen a method only when other code needs it. Every public member is a promise that's hard to take back."),
            new QuizQuestion(
                "A public method does return _items;, where _items is a private array. What's the risk?",
                null,
                ["The caller gets a reference to the same array, and can change its elements behind the class's back", "It won't compile: CS0122", "The array is copied every time, which is slow", "The caller can't read the elements"],
                0,
                "Returning the array returns a reference to it. Return a copy, [.. _items], or an answer such as Count() or Has(item)."),
            new QuizQuestion(
                "A shop needs to know whether the hero can pay. Which purse method gives away the least?",
                null,
                ["CanAfford(int price), which answers yes or no", "GetGold(), which returns the number", "SetGold(int amount)", "GetPurse(), which returns everything inside"],
                0,
                "Answering the question the caller really has keeps the gold, and the sum, inside the purse."),
            new QuizQuestion(
                "Why can you change a private member whenever you like?",
                null,
                ["No code outside the class uses it, so only the class itself has to change", "The compiler skips private members", "Private members can't have bugs", "Private members are copied each time they're used"],
                0,
                "Only the class's own code can use a private member, so a change to it never reaches past the class."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.5.c1", "What is a class's public surface?", "Its public members: everything other code can see and use."),
            new RecapCard("2.2.5.c2", "What's the rule of thumb for access?", "Fields private. Methods start private, and become public only when other code needs them."),
            new RecapCard("2.2.5.c3", "How do you hand out a private array safely?", "Return a copy, [.. _items], or answer the caller's real question instead."),
            new RecapCard("2.2.5.c4", "Why keep the public surface small?", "Every public member is a promise other code relies on. Private members can change freely."),
        ],
    };

    private static LessonContent ProjectTheLockedChest() => new()
    {
        LessonId = "2.2.6",
        Concept = """
            **What you'll build:** a locked chest in a crypt, the kind of small puzzle an RPG is full of. The chest keeps its rules whatever the player does: it gives nothing while it's locked, three wrong keys jam it for good, and its gold and treasures can each be taken only once. The player types commands to look at it, try keys and open it, and leaves with whatever they found.

            It uses the whole unit, and no new C#: private fields and public methods, rules checked inside the class, readonly fields for the facts that never change, and a small public surface that never hands out the chest's own array. Commands are read the way the command reader in lesson 1.9.13 read them.

            **A sample run.** The program asks with `> `, written with Write, so the player types on the same line. The sample shows only what the program prints, the way the checks see it. If the player types `look`, `open`, `try bone`, `TRY  Ember`, `open`, `open`, `look`, `dance` and `leave`, it prints:

            ```text
            A CHEST IN THE CRYPT
            Commands: look, try <key>, open, leave
            > An iron-bound chest. It is locked.
            > The lid won't budge.
            > The key won't turn.
            > The lock clicks open.
            > You take 40 gold.
            You take a silver ring.
            You take a map of the marsh.
            > The chest is empty.
            > An iron-bound chest. It is open and empty.
            > Nothing happens.
            > You leave the crypt with 40 gold. Pack: a silver ring, a map of the marsh
            ```

            **The plan:**

            1. A Chest class with a private lock, and Describe.
            2. The key: a readonly key, and TryKey.
            3. The gold, which a locked chest won't give, and a Purse to keep it in.
            4. Three wrong keys jam the lock for good.
            5. The treasures, in a readonly array, handed out as a copy, once.
            6. The player's turn: a loop that reads look, try and leave.
            7. Opening the chest.
            8. A Pack for the treasures, and what you leave with.

            Steps 2 to 5 build the chest and test it with a few calls written at the top of the program, each chosen to try a rule on purpose. Step 6 swaps those calls for the player. Each step starts from your code for the step before.

            **One thing to know first.** Every chest this class makes is the same: the key is always ember and the gold always 40, because each object gets its starting values from its fields. Unit 2.4's constructors let each chest be made with its own key and its own treasure.
            """,
        UnderTheHood = """
            A class like the chest is built in an order worth copying.

            **Rules first.** Before writing a method, write the rules down as a comment at the top of the class. Each method you add is then checked against them: whatever it's given, does it leave every rule true?

            **The outside next.** Decide what the rest of the game needs from a chest: to describe it, to try a key, to know whether it's locked, and to take what's inside. That's the public surface, and everything else stays private. The chest knows nothing about the purse, the pack or the commands. It only keeps its own rules, so it could go into any room of the game unchanged.

            **Test the class on its own.** Steps 2 to 5 call the chest straight from the top of the program, with calls chosen to try the awkward cases: taking while it's locked, a fourth key after three wrong ones, taking twice. Known calls give known output, so a broken rule shows at once. Only then does the player arrive, in step 6. Unit 4.4 shows how professionals keep tests like these and run them after every change, testing a class through its public methods, just as here.

            **Then the player.** The loop at the top only reads commands and passes them on. It never decides whether the chest can open: the chest does that. If the loop has a bug, the chest's rules still hold.
            """,
        Examples =
        [
            new WorkedExample(
                "A door with a password",
                """
                var door = new Door();

                Console.WriteLine("A DOOR WITH NO HANDLE");
                string command = "";
                while (command != "leave")
                {
                    Console.Write("> ");
                    command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                    if (command.StartsWith("say "))
                    {
                        Console.WriteLine(door.Hear(command.Substring(4).Trim()));
                    }
                    else if (command == "leave")
                    {
                        Console.WriteLine("You walk away.");
                    }
                    else
                    {
                        Console.WriteLine("The door waits.");
                    }
                }

                class Door
                {
                    // Rule: once open, the door stays open.
                    private readonly string _password = "moonrise";
                    private bool _open = false;

                    public string Hear(string word)
                    {
                        if (_open)
                        {
                            return "The door is already open.";
                        }

                        if (word != _password)
                        {
                            return "Nothing happens.";
                        }

                        _open = true;
                        return "The door grinds open.";
                    }
                }
                """,
                """
                If you type `say hello`, `say Moonrise` and `leave`, it prints:

                ```text
                A DOOR WITH NO HANDLE
                > Nothing happens.
                > The door grinds open.
                > You walk away.
                ```

                The Door keeps its password in a readonly field and its state in a private one. Its public surface is one method, Hear, which returns a line for the loop to print. The loop tidies each command, cuts off `say ` with Substring, and passes the rest to the door. It never looks inside the door.

                Reading with `?? "leave"` means that when there's nothing more to read, the game leaves instead of looping for ever.

                **Try this:** add a command `knock` that prints `Knock, knock.`, as another else if.
                """),
            new WorkedExample(
                "Testing a class with known calls",
                """
                var well = new Well();
                Console.WriteLine(well.Draw());
                Console.WriteLine(well.Draw());
                Console.WriteLine(well.Draw());
                well.Rain();
                Console.WriteLine(well.Draw());

                class Well
                {
                    // Rule: 0 <= _buckets <= _depth
                    private readonly int _depth = 2;
                    private int _buckets = 2;

                    public string Draw()
                    {
                        if (_buckets == 0)
                        {
                            return "The bucket comes up dry.";
                        }

                        _buckets--;
                        return $"You draw cold water. Buckets left: {_buckets}";
                    }

                    public void Rain()
                    {
                        _buckets = _depth;
                    }
                }
                """,
                """
                This prints `You draw cold water. Buckets left: 1`, then `... Buckets left: 0`, then `The bucket comes up dry.`, and after the rain, `You draw cold water. Buckets left: 1`.

                The calls at the top aren't a game. They're a test, chosen to try the awkward case on purpose: drawing from an empty well. Because the calls are fixed, the output is always the same, so you can see at a glance whether the rule held.

                **Try this:** add a test that the rain never overfills the well: call Rain twice in a row, then draw three times.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest();
                Console.WriteLine(chest.TakeGold());
                Console.WriteLine(chest.TakeGold());

                class Chest
                {
                    private bool _locked = false;
                    private int _gold = 25;

                    public int TakeGold()
                    {
                        if (_locked)
                        {
                            return 0;
                        }

                        int taken = _gold;
                        _gold = 0;
                        return taken;
                    }
                }
                """,
                "What does this print?",
                ["25, then 0", "25, then 25", "0, then 0", "0, then 25"],
                0,
                "The chest is open, so the first call hands over the 25 and sets the field to 0. The second call finds 0 left."),
            new PredictQuestion(
                """
                string command = (Console.ReadLine() ?? "leave").Trim().ToLower();
                Console.WriteLine(command);
                """,
                "The player types Look, with two spaces before it and two after. What does this print?",
                ["look", "  Look  ", "Look", "leave"],
                0,
                "Trim takes the spaces off both ends, and ToLower makes it lower case. leave would only be used if ReadLine gave back null."),
            new PredictQuestion(
                """
                string[] slots = ["a silver ring", "a map", "", ""];
                int count = 2;
                Console.WriteLine(string.Join(", ", slots[..count]));
                """,
                "What does this print?",
                ["a silver ring, a map", "a silver ring, a map, , ", "a silver ring", "a map"],
                0,
                "slots[..count] is a range from lesson 1.15.2: the elements before position 2, as a new array. Joining them gives just the two packed items."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the chest",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The locked chest`. Write a class `Chest` with a private bool `_locked`, starting as true, and a public method `Describe` that returns `An iron-bound chest. It is locked.` while it's locked and `An iron-bound chest. It is open.` when it isn't. Make a chest and print its description:

                    ```text
                    An iron-bound chest. It is locked.
                    ```
                    """,
                ExpectedOutput = "An iron-bound chest. It is locked.",
                MustContain = ["// The locked chest", "private bool _locked", "public string Describe()", ".Describe()"],
                Hint = "Describe can pick the second sentence with ?:, then return it after \"An iron-bound chest. \".",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        private bool _locked = true;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the key",
                Prompt = """
                    The chest opens with one key, `ember`, and that never changes. Add a private readonly field `_key` holding it, and a public method `TryKey` that takes a key and returns a message:

                    - `It's already open.` if the chest isn't locked;
                    - `The lock clicks open.` for the right key, which unlocks it;
                    - `The key won't turn.` for any other key.

                    At the top, after the first description, try `rust`, then `ember`, then `ember` again, printing each message, and then print the description once more:

                    ```text
                    An iron-bound chest. It is locked.
                    The key won't turn.
                    The lock clicks open.
                    It's already open.
                    An iron-bound chest. It is open.
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        private bool _locked = true;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }
                    }
                    """,
                ExpectedOutput = "An iron-bound chest. It is locked.\nThe key won't turn.\nThe lock clicks open.\nIt's already open.\nAn iron-bound chest. It is open.",
                MustContain = ["private readonly string _key", "public string TryKey(string"],
                Hint = "TryKey is three guard clauses in a row: already open, wrong key, and then what's left is the right key, which sets _locked to false.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    Console.WriteLine(chest.Describe());
                    Console.WriteLine(chest.TryKey("rust"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        private readonly string _key = "ember";
                        private bool _locked = true;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }

                        public string TryKey(string key)
                        {
                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the gold",
                Prompt = """
                    The chest holds 40 gold, in a private field. Add a public method `TakeGold` that returns 0 while the chest is locked. Once it's open, it hands over all the gold and leaves none behind, so the gold can only be taken once. Write the chest's rules in a comment at the top of the class.

                    The hero needs somewhere to keep the gold. Write a second class, `Purse`, with a private `_gold` starting at 0, a public `Earn` that adds an amount but ignores amounts of 0 or less, and a public `GetGold`.

                    Then replace the code at the top with this test. It tries to take the gold while the chest is locked, unlocks it, and takes the gold twice:

                    ```
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.TryKey("ember"));
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    ```

                    It should print:

                    ```text
                    Purse: 0 gold
                    The lock clicks open.
                    Purse: 40 gold
                    Purse: 40 gold
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    Console.WriteLine(chest.Describe());
                    Console.WriteLine(chest.TryKey("rust"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        private readonly string _key = "ember";
                        private bool _locked = true;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }

                        public string TryKey(string key)
                        {
                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }
                    }
                    """,
                ExpectedOutput = "Purse: 0 gold\nThe lock clicks open.\nPurse: 40 gold\nPurse: 40 gold",
                MustContain = ["public int TakeGold()", "class Purse", "public void Earn(int", "public int GetGold()"],
                Hint = "TakeGold starts with a guard clause for the lock. After it, keep the gold in a local variable, set the field to 0, and return the local.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.TryKey("ember"));
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, and its gold can be taken only once.
                        private readonly string _key = "ember";
                        private bool _locked = true;
                        private int _gold = 40;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }

                        public string TryKey(string key)
                        {
                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: three tries",
                Prompt = """
                    Three wrong keys jam the lock for good. Add a private readonly `_maxTries` of 3, and a private `_wrongTries` that counts wrong keys. In TryKey:

                    - once the lock is jammed, every key gets `The lock is jammed.`, even the right one;
                    - a wrong key adds 1 to the count, and the one that jams the lock gets `The key won't turn. The lock jams!` instead of the usual message.

                    Once it's jammed, Describe says `An iron-bound chest. The lock is jammed.` A private helper, `IsJammed`, saves working the rule out in more than one place. Add the new rule to the comment, and replace the test at the top with:

                    ```
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine(chest.TryKey("rust"));
                    Console.WriteLine(chest.TryKey("bone"));
                    Console.WriteLine(chest.TryKey("iron"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.Describe());
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    ```

                    It should print:

                    ```text
                    The key won't turn.
                    The key won't turn.
                    The key won't turn. The lock jams!
                    The lock is jammed.
                    An iron-bound chest. The lock is jammed.
                    Purse: 0 gold
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.TryKey("ember"));
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, and its gold can be taken only once.
                        private readonly string _key = "ember";
                        private bool _locked = true;
                        private int _gold = 40;

                        public string Describe()
                        {
                            string state = _locked ? "It is locked." : "It is open.";
                            return $"An iron-bound chest. {state}";
                        }

                        public string TryKey(string key)
                        {
                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                ExpectedOutput = "The key won't turn.\nThe key won't turn.\nThe key won't turn. The lock jams!\nThe lock is jammed.\nAn iron-bound chest. The lock is jammed.\nPurse: 0 gold",
                MustContain = ["private readonly int _maxTries", "private int _wrongTries", "private bool IsJammed()"],
                Hint = "IsJammed is one line: => _wrongTries == _maxTries;. TryKey checks it first of all. After counting a wrong key, check it again to choose the message.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine(chest.TryKey("rust"));
                    Console.WriteLine(chest.TryKey("bone"));
                    Console.WriteLine(chest.TryKey("iron"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.Describe());
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold can be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            return _locked ? "It is locked." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the treasures",
                Prompt = """
                    Besides the gold, the chest holds two treasures that never change, so keep them in a private readonly array `_treasures`: `a silver ring` and `a map of the marsh`. Add a public method `TakeTreasures` that keeps the same rules as the gold: it returns an empty array, `[]`, while the chest is locked or once the treasures have been taken, and otherwise a copy of the array, never the array itself. A private bool, `_treasuresTaken`, remembers whether they've gone. Describe now says `It is open and empty.` once the gold and the treasures have both been taken. Update the rules comment, and replace the test at the top with:

                    ```
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine($"While it's locked: {chest.TakeTreasures().Length} treasures");
                    Console.WriteLine(chest.TryKey("ember"));
                    foreach (string treasure in chest.TakeTreasures())
                    {
                        Console.WriteLine($"You take {treasure}.");
                    }

                    Console.WriteLine($"A second time: {chest.TakeTreasures().Length} treasures");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.Describe());
                    ```

                    It should print:

                    ```text
                    While it's locked: 0 treasures
                    The lock clicks open.
                    You take a silver ring.
                    You take a map of the marsh.
                    A second time: 0 treasures
                    Purse: 40 gold
                    An iron-bound chest. It is open and empty.
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine(chest.TryKey("rust"));
                    Console.WriteLine(chest.TryKey("bone"));
                    Console.WriteLine(chest.TryKey("iron"));
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine(chest.Describe());
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold can be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            return _locked ? "It is locked." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                ExpectedOutput = "While it's locked: 0 treasures\nThe lock clicks open.\nYou take a silver ring.\nYou take a map of the marsh.\nA second time: 0 treasures\nPurse: 40 gold\nAn iron-bound chest. It is open and empty.",
                MustContain = ["private readonly string[] _treasures", "private bool _treasuresTaken", "public string[] TakeTreasures()", "[.. _treasures]"],
                Hint = "TakeTreasures starts with one guard clause, _locked || _treasuresTaken, that returns []. After it, mark the treasures taken and return [.. _treasures]. State needs one more check, before its last line.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine($"While it's locked: {chest.TakeTreasures().Length} treasures");
                    Console.WriteLine(chest.TryKey("ember"));
                    foreach (string treasure in chest.TakeTreasures())
                    {
                        Console.WriteLine($"You take {treasure}.");
                    }

                    Console.WriteLine($"A second time: {chest.TakeTreasures().Length} treasures");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the player's turn",
                Prompt = """
                    The chest keeps its rules; now put the player in front of it. The classes stay as they are. Replace the test at the top with a loop that reads commands until `leave`:

                    - Before the loop, print `A CHEST IN THE CRYPT` and `Commands: look, try <key>, leave`.
                    - Before reading each command, print `> ` with Write. Read it with `Console.ReadLine() ?? "leave"`, so the game ends if there's nothing more to read, and tidy it with Trim and ToLower.
                    - `look` prints the chest's description.
                    - `try` on its own prints `Try which key?`. `try` and a key, such as `try ember`, tries that key, trimmed, and prints the message.
                    - `leave` prints `You leave the crypt with 0 gold.`, with the gold from the purse.
                    - Anything else prints `Nothing happens.`

                    If the player types `look`, `try`, `TRY  Bone`, `try ember`, `Look`, `dance` and `leave`:

                    ```text
                    A CHEST IN THE CRYPT
                    Commands: look, try <key>, leave
                    > An iron-bound chest. It is locked.
                    > Try which key?
                    > The key won't turn.
                    > The lock clicks open.
                    > An iron-bound chest. It is open.
                    > Nothing happens.
                    > You leave the crypt with 0 gold.
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine($"While it's locked: {chest.TakeTreasures().Length} treasures");
                    Console.WriteLine(chest.TryKey("ember"));
                    foreach (string treasure in chest.TakeTreasures())
                    {
                        Console.WriteLine($"You take {treasure}.");
                    }

                    Console.WriteLine($"A second time: {chest.TakeTreasures().Length} treasures");
                    purse.Earn(chest.TakeGold());
                    Console.WriteLine($"Purse: {purse.GetGold()} gold");
                    Console.WriteLine(chest.Describe());

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                Input = ["look", "try", "TRY  Bone", "try ember", "Look", "dance", "leave"],
                ExpectedOutput = "A CHEST IN THE CRYPT\nCommands: look, try <key>, leave\n> An iron-bound chest. It is locked.\n> Try which key?\n> The key won't turn.\n> The lock clicks open.\n> An iron-bound chest. It is open.\n> Nothing happens.\n> You leave the crypt with 0 gold.",
                MustContain = ["while (", "Console.ReadLine() ?? \"leave\"", ".Trim()", ".ToLower()"],
                Hint = "Check `try` on its own before `try ` with a space, with StartsWith. command.Substring(4) is everything after \"try \"; trim it before handing it to TryKey.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine("A CHEST IN THE CRYPT");
                    Console.WriteLine("Commands: look, try <key>, leave");

                    string command = "";
                    while (command != "leave")
                    {
                        Console.Write("> ");
                        command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine(chest.Describe());
                        }
                        else if (command == "try")
                        {
                            Console.WriteLine("Try which key?");
                        }
                        else if (command.StartsWith("try "))
                        {
                            Console.WriteLine(chest.TryKey(command.Substring(4).Trim()));
                        }
                        else if (command == "leave")
                        {
                            Console.WriteLine($"You leave the crypt with {purse.GetGold()} gold.");
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens.");
                        }
                    }

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: open",
                Prompt = """
                    Add the `open` command, and add it to the commands line: `Commands: look, try <key>, open, leave`. The code at the top needs to know whether the chest is locked, so add a public method `IsLocked` to the chest's public surface. Then `open`:

                    - prints `The lid won't budge.` while the chest is locked;
                    - otherwise takes the gold and the treasures. If there's nothing, it prints `The chest is empty.` If there is something, the gold goes in the purse, and it prints `You take 40 gold.` (with the amount), then a line for each treasure, such as `You take a silver ring.`

                    If the player types `open`, `try ember`, `open`, `open`, `look` and `leave`:

                    ```text
                    A CHEST IN THE CRYPT
                    Commands: look, try <key>, open, leave
                    > The lid won't budge.
                    > The lock clicks open.
                    > You take 40 gold.
                    You take a silver ring.
                    You take a map of the marsh.
                    > The chest is empty.
                    > An iron-bound chest. It is open and empty.
                    > You leave the crypt with 40 gold.
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine("A CHEST IN THE CRYPT");
                    Console.WriteLine("Commands: look, try <key>, leave");

                    string command = "";
                    while (command != "leave")
                    {
                        Console.Write("> ");
                        command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine(chest.Describe());
                        }
                        else if (command == "try")
                        {
                            Console.WriteLine("Try which key?");
                        }
                        else if (command.StartsWith("try "))
                        {
                            Console.WriteLine(chest.TryKey(command.Substring(4).Trim()));
                        }
                        else if (command == "leave")
                        {
                            Console.WriteLine($"You leave the crypt with {purse.GetGold()} gold.");
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens.");
                        }
                    }

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                Input = ["open", "try ember", "open", "open", "look", "leave"],
                ExpectedOutput = "A CHEST IN THE CRYPT\nCommands: look, try <key>, open, leave\n> The lid won't budge.\n> The lock clicks open.\n> You take 40 gold.\nYou take a silver ring.\nYou take a map of the marsh.\n> The chest is empty.\n> An iron-bound chest. It is open and empty.\n> You leave the crypt with 40 gold.",
                MustContain = ["public bool IsLocked()", "chest.IsLocked()", "chest.TakeGold()", "chest.TakeTreasures()"],
                Hint = "IsLocked is one line: => _locked;. In the open branch, take the gold and the treasures into local variables first; the chest is empty when the gold is 0 and the array's Length is 0.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine("A CHEST IN THE CRYPT");
                    Console.WriteLine("Commands: look, try <key>, open, leave");

                    string command = "";
                    while (command != "leave")
                    {
                        Console.Write("> ");
                        command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine(chest.Describe());
                        }
                        else if (command == "try")
                        {
                            Console.WriteLine("Try which key?");
                        }
                        else if (command.StartsWith("try "))
                        {
                            Console.WriteLine(chest.TryKey(command.Substring(4).Trim()));
                        }
                        else if (command == "open")
                        {
                            if (chest.IsLocked())
                            {
                                Console.WriteLine("The lid won't budge.");
                            }
                            else
                            {
                                int gold = chest.TakeGold();
                                string[] treasures = chest.TakeTreasures();
                                if (gold == 0 && treasures.Length == 0)
                                {
                                    Console.WriteLine("The chest is empty.");
                                }
                                else
                                {
                                    purse.Earn(gold);
                                    Console.WriteLine($"You take {gold} gold.");
                                    foreach (string treasure in treasures)
                                    {
                                        Console.WriteLine($"You take {treasure}.");
                                    }
                                }
                            }
                        }
                        else if (command == "leave")
                        {
                            Console.WriteLine($"You leave the crypt with {purse.GetGold()} gold.");
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens.");
                        }
                    }

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public bool IsLocked() => _locked;

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: what you carry",
                Prompt = """
                    The treasures need somewhere to go. Write a third class, `Pack`, with a private readonly array `_slots` of four empty strings, `""`, and a private `_count` of the items packed. Its public surface is two methods:

                    - `Add`, which takes an item and puts it in the next free slot, if there's room;
                    - `Describe`, which returns the packed items joined with `, `, or `nothing` if there are none. A range, `_slots[.._count]` (lesson 1.15.2), gives just the packed ones.

                    When the player opens the chest, each treasure also goes in the pack, and leaving says what they carry. That's the finished game. If the player types `look`, `open`, `try bone`, `TRY  Ember`, `open`, `open`, `look`, `dance` and `leave`:

                    ```text
                    A CHEST IN THE CRYPT
                    Commands: look, try <key>, open, leave
                    > An iron-bound chest. It is locked.
                    > The lid won't budge.
                    > The key won't turn.
                    > The lock clicks open.
                    > You take 40 gold.
                    You take a silver ring.
                    You take a map of the marsh.
                    > The chest is empty.
                    > An iron-bound chest. It is open and empty.
                    > Nothing happens.
                    > You leave the crypt with 40 gold. Pack: a silver ring, a map of the marsh
                    ```
                    """,
                StarterCode = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();

                    Console.WriteLine("A CHEST IN THE CRYPT");
                    Console.WriteLine("Commands: look, try <key>, open, leave");

                    string command = "";
                    while (command != "leave")
                    {
                        Console.Write("> ");
                        command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine(chest.Describe());
                        }
                        else if (command == "try")
                        {
                            Console.WriteLine("Try which key?");
                        }
                        else if (command.StartsWith("try "))
                        {
                            Console.WriteLine(chest.TryKey(command.Substring(4).Trim()));
                        }
                        else if (command == "open")
                        {
                            if (chest.IsLocked())
                            {
                                Console.WriteLine("The lid won't budge.");
                            }
                            else
                            {
                                int gold = chest.TakeGold();
                                string[] treasures = chest.TakeTreasures();
                                if (gold == 0 && treasures.Length == 0)
                                {
                                    Console.WriteLine("The chest is empty.");
                                }
                                else
                                {
                                    purse.Earn(gold);
                                    Console.WriteLine($"You take {gold} gold.");
                                    foreach (string treasure in treasures)
                                    {
                                        Console.WriteLine($"You take {treasure}.");
                                    }
                                }
                            }
                        }
                        else if (command == "leave")
                        {
                            Console.WriteLine($"You leave the crypt with {purse.GetGold()} gold.");
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens.");
                        }
                    }

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public bool IsLocked() => _locked;

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }
                    """,
                Input = ["look", "open", "try bone", "TRY  Ember", "open", "open", "look", "dance", "leave"],
                ExpectedOutput = "A CHEST IN THE CRYPT\nCommands: look, try <key>, open, leave\n> An iron-bound chest. It is locked.\n> The lid won't budge.\n> The key won't turn.\n> The lock clicks open.\n> You take 40 gold.\nYou take a silver ring.\nYou take a map of the marsh.\n> The chest is empty.\n> An iron-bound chest. It is open and empty.\n> Nothing happens.\n> You leave the crypt with 40 gold. Pack: a silver ring, a map of the marsh",
                MustContain = ["class Pack", "private readonly string[] _slots", "private int _count", "public void Add(string", "pack.Add("],
                MustNotContain = ["Pack: a silver ring"],
                Hint = "Make the pack at the top, next to the purse. In the open branch, add each treasure to the pack inside the same foreach that prints it. Pack's Describe can be one line with ?:.",
                Solution = """
                    // The locked chest
                    var chest = new Chest();
                    var purse = new Purse();
                    var pack = new Pack();

                    Console.WriteLine("A CHEST IN THE CRYPT");
                    Console.WriteLine("Commands: look, try <key>, open, leave");

                    string command = "";
                    while (command != "leave")
                    {
                        Console.Write("> ");
                        command = (Console.ReadLine() ?? "leave").Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine(chest.Describe());
                        }
                        else if (command == "try")
                        {
                            Console.WriteLine("Try which key?");
                        }
                        else if (command.StartsWith("try "))
                        {
                            Console.WriteLine(chest.TryKey(command.Substring(4).Trim()));
                        }
                        else if (command == "open")
                        {
                            if (chest.IsLocked())
                            {
                                Console.WriteLine("The lid won't budge.");
                            }
                            else
                            {
                                int gold = chest.TakeGold();
                                string[] treasures = chest.TakeTreasures();
                                if (gold == 0 && treasures.Length == 0)
                                {
                                    Console.WriteLine("The chest is empty.");
                                }
                                else
                                {
                                    purse.Earn(gold);
                                    Console.WriteLine($"You take {gold} gold.");
                                    foreach (string treasure in treasures)
                                    {
                                        pack.Add(treasure);
                                        Console.WriteLine($"You take {treasure}.");
                                    }
                                }
                            }
                        }
                        else if (command == "leave")
                        {
                            Console.WriteLine($"You leave the crypt with {purse.GetGold()} gold. Pack: {pack.Describe()}");
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens.");
                        }
                    }

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, a jammed lock never opens,
                        // and the gold and the treasures can each be taken only once.
                        private readonly string _key = "ember";
                        private readonly int _maxTries = 3;
                        private readonly string[] _treasures = ["a silver ring", "a map of the marsh"];
                        private bool _locked = true;
                        private int _wrongTries = 0;
                        private int _gold = 40;
                        private bool _treasuresTaken = false;

                        public string Describe() => $"An iron-bound chest. {State()}";

                        public string TryKey(string key)
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (!_locked)
                            {
                                return "It's already open.";
                            }

                            if (key != _key)
                            {
                                _wrongTries++;
                                return IsJammed() ? "The key won't turn. The lock jams!" : "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public bool IsLocked() => _locked;

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }

                        public string[] TakeTreasures()
                        {
                            if (_locked || _treasuresTaken)
                            {
                                return [];
                            }

                            _treasuresTaken = true;
                            return [.. _treasures];
                        }

                        private bool IsJammed() => _wrongTries == _maxTries;

                        private string State()
                        {
                            if (IsJammed())
                            {
                                return "The lock is jammed.";
                            }

                            if (_locked)
                            {
                                return "It is locked.";
                            }

                            return _gold == 0 && _treasuresTaken ? "It is open and empty." : "It is open.";
                        }
                    }

                    class Purse
                    {
                        // Rule: _gold is never below 0.
                        private int _gold = 0;

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                _gold += amount;
                            }
                        }

                        public int GetGold() => _gold;
                    }

                    class Pack
                    {
                        // Rule: 0 <= _count <= _slots.Length
                        private readonly string[] _slots = ["", "", "", ""];
                        private int _count = 0;

                        public void Add(string item)
                        {
                            if (_count < _slots.Length)
                            {
                                _slots[_count] = item;
                                _count++;
                            }
                        }

                        public string Describe() => _count == 0 ? "nothing" : string.Join(", ", _slots[.._count]);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.2.6.d1",
                Prompt = """
                    The chest's gold should only be taken once, but this one hands it over every time. Fix TakeGold so it prints:

                    ```text
                    The lock clicks open.
                    You take 40 gold.
                    You take 0 gold.
                    ```
                    """,
                BrokenCode = """
                    var chest = new Chest();
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, and its gold can be taken only once.
                        private readonly string _key = "ember";
                        private bool _locked = true;
                        private int _gold = 40;

                        public string TryKey(string key)
                        {
                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            return _gold;
                        }
                    }
                    """,
                ExpectedOutput = "The lock clicks open.\nYou take 40 gold.\nYou take 0 gold.",
                Hint = "Handing the gold over should leave the chest with none. Keep the amount in a local variable, set the field to 0, then return the local.",
                Solution = """
                    var chest = new Chest();
                    Console.WriteLine(chest.TryKey("ember"));
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");

                    class Chest
                    {
                        // Rules: a locked chest gives nothing, and its gold can be taken only once.
                        private readonly string _key = "ember";
                        private bool _locked = true;
                        private int _gold = 40;

                        public string TryKey(string key)
                        {
                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            _locked = false;
                            return "The lock clicks open.";
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.2.6.d2",
                Prompt = "This should print `The lid won't budge.`, but Sharpen reports **CS0122**: 'Chest._locked' is inaccessible due to its protection level. Keep the field private, and ask the chest instead.",
                BrokenCode = """
                    var chest = new Chest();
                    if (chest._locked)
                    {
                        Console.WriteLine("The lid won't budge.");
                    }

                    class Chest
                    {
                        private bool _locked = true;

                        public bool IsLocked() => _locked;
                    }
                    """,
                ExpectedOutput = "The lid won't budge.",
                Hint = "The chest's public surface has a method that answers exactly this question.",
                Solution = """
                    var chest = new Chest();
                    if (chest.IsLocked())
                    {
                        Console.WriteLine("The lid won't budge.");
                    }

                    class Chest
                    {
                        private bool _locked = true;

                        public bool IsLocked() => _locked;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the chest keep its key in a readonly field?",
                null,
                ["The key is a fact about the chest that should never change once it's made", "So code outside the chest can read it", "readonly fields run faster", "So the player can change it"],
                0,
                "The key never changes, so readonly lets the compiler stop any method changing it by mistake. It's still private, so nothing outside can read it either."),
            new QuizQuestion(
                "Where should the rule \"a jammed lock never opens\" be checked?",
                null,
                ["Inside Chest's TryKey, so no caller can get round it", "In the loop at the top, before TryKey is called", "In the Purse class", "Nowhere: the player won't try"],
                0,
                "A rule checked inside the class holds whatever the calling code does. A check in the loop could be forgotten, or skipped by some other caller."),
            new QuizQuestion(
                "Why does TakeTreasures return [.. _treasures] rather than _treasures?",
                null,
                ["So code outside gets a copy, and can't change the chest's own array", "Because a private array can't be returned", "Because a readonly array can't be returned", "To sort the treasures"],
                0,
                "Returning the field would hand out a reference to the chest's array. The copy keeps the chest's treasures out of reach."),
            new QuizQuestion(
                "Why read each command with (Console.ReadLine() ?? \"leave\")?",
                null,
                ["When there's nothing more to read, ReadLine gives null, and leave ends the loop instead of it running for ever", "It makes every command lower case", "It takes off the spaces", "ReadLine won't compile without it"],
                0,
                "With ?? \"\", running out of input would give blank commands for ever. Turning null into leave gives the loop a way out."),
            new QuizQuestion(
                "Why test the chest with a few fixed calls before writing the command loop?",
                null,
                ["Each rule can be tried on purpose, with known output, before a player is involved", "The compiler needs it", "A loop can't call methods", "Fixed calls run faster"],
                0,
                "Calls chosen to try the awkward cases, such as taking twice or a fourth key, show at once whether each rule holds."),
        ],
        RecapCards =
        [
            new RecapCard("2.2.6.c1", "How did the chest keep its rules?", "All its fields are private, so only its own methods change them, and each method checks the rules before changing anything."),
            new RecapCard("2.2.6.c2", "What was on the chest's public surface?", "Describe, TryKey, IsLocked, TakeGold and TakeTreasures: only what the game needed."),
            new RecapCard("2.2.6.c3", "In what order do you build a class like the chest?", "Write its rules down, choose its public methods, test it with fixed calls, then add the player."),
        ],
    };
}
