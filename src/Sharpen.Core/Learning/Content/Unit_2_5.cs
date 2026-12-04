namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.5, Static members: what belongs to the class instead of to each object, and when sharing helps or hurts.</summary>
internal static class Unit_2_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        StaticFieldsAndMethods(),
        StaticClasses(),
        ConstVersusStaticReadonly(),
        StaticVersusInstance(),
        SingletonsAndTheirProblems(),
        UsingStatic(),
    ];

    private static LessonContent StaticFieldsAndMethods() => new()
    {
        LessonId = "2.5.1",
        Concept = """
            Every member you've written so far has belonged to an object. Each hero has their own `Health`, and `ayla.Heal(10)` heals Ayla, not Bram. Those are **instance members**: every instance, every object made with `new`, gets its own.

            Some things don't belong to any one object. How many monsters have spawned so far? What's the next free quest ID? How much health does level 5 give? Those are questions about the whole class. Mark a member **static** and it belongs to the class itself: there's exactly one copy, shared by every object, and you reach it through the class name.

            ```
            class Monster
            {
                public static int Spawned { get; private set; }

                public string Name { get; }

                public Monster(string name)
                {
                    Name = name;
                    Spawned++;
                }
            }
            ```

            After three `new Monster(...)` calls there are three names, one per monster, but only one `Monster.Spawned`, and it's 3.

            **An everyday analogy.** Think of an adventurers' guild. Every member carries their own purse: that's an instance field. The guild keeps one treasury in its hall: that's a static field. When any member pays their dues, the one treasury grows. To find out what's in it, you ask the guild, not a member.

            **You've used static members all along.** `Console.WriteLine`, `Math.Max`, `int.Parse` and `string.Join` are static methods. You never write `new Console()` first: you call them through the type's name. `Main` is static too (lesson 1.18.3), because the program has to start before any objects exist. Static factory methods such as `Monster.Elite(...)` (lesson 2.3.8) and static constructors (lesson 2.3.6) are the same idea.

            **The rules:**

            - Outside the class, reach a static member through the class name: `Monster.Spawned`, `Formulas.MaxHealth(5, 12)`. Going through an object, as in `wolf.Spawned`, is error **CS0176**.
            - Inside the class, any member can use a static member by its plain name. An instance method can read `Spawned`, and so can a static method.
            - A static method isn't called on an object, so it has no `this`. Using an instance member by its plain name inside one is **CS0120**: an object reference is required. Writing `this` inside one is **CS0026**.
            - A static method can still work with objects you hand it as parameters: `Hero.Stronger(ayla, bram)` can read both heroes' properties.
            - Static fields start at their default value (0, false or null), like instance fields, and keep their value for the whole run.

            **What static is good for:** counters and the next free ID, values and tables shared by the whole class, and methods that only need their parameters, such as a formula. Lesson 2.5.4 goes deeper into choosing between static and instance.

            **Naming.** Static properties and methods use PascalCase like any others. This course writes private static fields as `_camelCase`, like `_nextId`. Microsoft's own .NET source code writes them `s_nextId`, so you'll meet that style too.

            **The errors to know:** **CS0176** (a static member reached through an object), **CS0120** (an instance member used without an object) and **CS0026** (`this` in a static method).
            """,
        UnderTheHood = """
            **Where the data lives.** Each object on the heap holds its own copy of every instance field (lesson 2.1.9). A static field isn't inside any object. The runtime keeps one storage area per type for its static fields, set up when the type is first used (lesson 2.3.6). That's why there's exactly one `Spawned`, however many monsters exist, and why it exists even when there are no monsters at all.

            **Different instructions.** The compiler uses different IL instructions for the two kinds of field. `ldfld` and `stfld` load and store an instance field, and they need an object reference first. `ldsfld` and `stsfld` load and store a static field, and need nothing but the field itself.

            **No hidden argument.** Lesson 2.1.6 showed that every instance method receives its object as a hidden first argument, `this`, which is argument 0 in IL. A static method has no such argument: its own first parameter is argument 0. With no object passed in, there's nothing for `this` or a plain instance name to refer to, which is exactly what CS0120 and CS0026 are telling you.

            **Nothing to be null.** Calling an instance method through a null reference crashes with a NullReferenceException, because there's no object to pass as `this`. A static method call never needs an object, so it can't fail that way.

            **Lifetime.** Static fields are roots for the garbage collector (lesson 2.1.9). Anything a static field refers to stays alive for the rest of the run, even if nothing else uses it. A static array that collected every monster ever spawned would only ever grow. Sharpen loads your program fresh for every run, so each run starts its static fields over.

            **One per program, not one per thread.** A static field is shared by every thread too. When several threads change one at the same moment, you need the locking tools of unit 8.6.
            """,
        Examples =
        [
            new WorkedExample(
                "One count, many monsters",
                """
                var wolf = new Monster("Wolf");
                var boar = new Monster("Boar");
                var rat = new Monster("Rat");

                Console.WriteLine($"{wolf.Name} is #{wolf.Id}");
                Console.WriteLine($"{rat.Name} is #{rat.Id}");
                Console.WriteLine($"Monsters spawned: {Monster.Spawned}");

                class Monster
                {
                    private static int _nextId = 1;

                    public static int Spawned { get; private set; }

                    public string Name { get; }
                    public int Id { get; }

                    public Monster(string name)
                    {
                        Name = name;
                        Id = _nextId++;
                        Spawned++;
                    }
                }
                """,
                """
                This prints:

                ```
                Wolf is #1
                Rat is #3
                Monsters spawned: 3
                ```

                - `_nextId` is a private static field. There's one for the whole class, and it starts at 1.
                - Each constructor call copies the current `_nextId` into that monster's own `Id`, then adds 1 (`_nextId++` hands back the old value first). So the wolf gets 1, the boar 2 and the rat 3.
                - `Spawned` is a static property with a private setter, so only `Monster` can change it. Outside the class you read it through the class name: `Monster.Spawned`.
                - `Name` and `Id` are instance properties: each monster has its own.

                Try adding `Console.WriteLine(wolf.Spawned);` as the last top-level line. The compiler says CS0176: a static member has to be reached through the class name.
                """),
            new WorkedExample(
                "Methods that only need their parameters",
                """
                Console.WriteLine($"Level 1, Vigour 10: {Formulas.MaxHealth(1, 10)} HP");
                Console.WriteLine($"Level 5, Vigour 12: {Formulas.MaxHealth(5, 12)} HP");
                Console.WriteLine($"30% armour turns {Formulas.Blocked(50, 30)} of a 50-damage hit");

                class Formulas
                {
                    private const int BaseHealth = 50;

                    public static int MaxHealth(int level, int vigour) => BaseHealth + level * 14 + vigour * 10;

                    public static int Blocked(int damage, int armourPercent) => damage * armourPercent / 100;
                }
                """,
                """
                No `Formulas` object is ever created. Each method works only from its parameters, plus a constant, so there's no object for it to need.

                - `MaxHealth` is Emberfall's health formula: a base, plus 14 per level, plus 10 per point of Vigour. Level 1 with 10 Vigour gives 50 + 14 + 100 = 164.
                - `Blocked` works out how much of a hit armour stops: 30% of 50 is 15.
                - A `const` belongs to the class too, so the static methods can use `BaseHealth`. Lesson 2.5.3 compares const with static readonly.

                It prints `164 HP`, `240 HP` and `turns 15`. Try writing `var tools = new Formulas();`: it compiles, but an object of `Formulas` has nothing in it to use. Lesson 2.5.2 shows how to forbid that.
                """),
            new WorkedExample(
                "Instance methods can use static members",
                """
                var ayla = new Hero("Ayla");
                var bram = new Hero("Bram");

                ayla.Loot(30);
                bram.Loot(12);
                ayla.Spend(5);

                Console.WriteLine($"Party gold: {Hero.PartyGold}");

                class Hero
                {
                    public static int PartyGold { get; private set; }

                    public string Name { get; }

                    public Hero(string name)
                    {
                        Name = name;
                    }

                    public void Loot(int gold)
                    {
                        PartyGold += gold;
                        Console.WriteLine($"{Name} loots {gold} gold");
                    }

                    public void Spend(int gold)
                    {
                        PartyGold -= gold;
                        Console.WriteLine($"{Name} spends {gold} gold");
                    }
                }
                """,
                """
                The party shares one purse, so `PartyGold` is static. Each hero still has their own `Name`.

                - `Loot` and `Spend` are instance methods. They use `Name`, which belongs to the hero they're called on, and `PartyGold`, which belongs to the class. An instance method can use both.
                - 30 + 12 - 5 is 37, so the last line is `Party gold: 37`, whichever hero did the looting.

                The reverse doesn't work. Try adding `static` to `Loot`: the compiler reports CS0120 on `Name`, because a static method has no hero whose name it could mean, and CS0176 where `ayla.Loot(30)` calls it through an object.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new Coin();
                new Coin();
                new Coin();
                Console.WriteLine(Coin.Minted);

                class Coin
                {
                    public static int Minted { get; private set; }

                    public Coin()
                    {
                        Minted++;
                    }
                }
                """,
                "What does this print?",
                ["3", "1", "0", "Error CS0120"],
                0,
                "Minted is static, so all three coins add to the same count. Each constructor call adds 1."),
            new PredictQuestion(
                """
                var a = new Lantern();
                var b = new Lantern();
                a.Light();
                a.Light();
                b.Light();
                Console.WriteLine($"{a.Uses} {b.Uses} {Lantern.TotalUses}");

                class Lantern
                {
                    public static int TotalUses { get; private set; }
                    public int Uses { get; private set; }

                    public void Light()
                    {
                        Uses++;
                        TotalUses++;
                    }
                }
                """,
                "What does this print?",
                ["2 1 3", "3 3 3", "2 1 1", "2 1 2"],
                0,
                "Uses is an instance property, so each lantern counts its own lights: 2 and 1. TotalUses is static, so every Light call adds to the one shared count: 3."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int Health { get; private set; } = 100;

                    public static void Heal()
                    {
                        Health += 10;
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0120: an object reference is required for Hero.Health", "Nothing, it compiles", "Error CS0176: Health must be reached through the class name", "Nothing, and Heal heals every hero by 10"],
                0,
                "Heal is static, so it isn't called on any hero. Health belongs to one hero, and there's no hero to take it from."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the spawns",
                Prompt = "Add a static property `Spawned` to `Monster`, and increase it in the constructor, so the program prints `Wolf appears`, `Boar appears` and then `Monsters: 2`.",
                StarterCode = """
                    new Monster("Wolf");
                    new Monster("Boar");
                    Console.WriteLine($"Monsters: {Monster.Spawned}");

                    class Monster
                    {
                        // Add a static Spawned count here.

                        public Monster(string name)
                        {
                            Console.WriteLine($"{name} appears");
                        }
                    }
                    """,
                ExpectedOutput = "Wolf appears\nBoar appears\nMonsters: 2",
                MustContain = ["static int Spawned"],
                Hint = "Declare it with static between public and int, and give it a private setter so only Monster can change it. Then add one to it in the constructor.",
                Solution = """
                    new Monster("Wolf");
                    new Monster("Boar");
                    Console.WriteLine($"Monsters: {Monster.Spawned}");

                    class Monster
                    {
                        public static int Spawned { get; private set; }

                        public Monster(string name)
                        {
                            Spawned++;
                            Console.WriteLine($"{name} appears");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask the class, not the object",
                Prompt = "The compiler says **CS0176**: Member 'Weapon.Forged' cannot be accessed with an instance reference; qualify it with a type name instead. Fix the last line so the program prints `Ashen blade: 12 damage` and `Weapons forged: 1`.",
                StarterCode = """
                    var sword = new Weapon("Ashen blade", 12);
                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");
                    Console.WriteLine($"Weapons forged: {sword.Forged}");

                    class Weapon
                    {
                        public static int Forged { get; private set; }

                        public string Name { get; }
                        public int Damage { get; }

                        public Weapon(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                            Forged++;
                        }
                    }
                    """,
                ExpectedOutput = "Ashen blade: 12 damage\nWeapons forged: 1",
                MustContain = ["Weapon.Forged"],
                Hint = "Forged doesn't belong to the sword. It belongs to the Weapon class. Which name goes in front of the dot?",
                Solution = """
                    var sword = new Weapon("Ashen blade", 12);
                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");
                    Console.WriteLine($"Weapons forged: {Weapon.Forged}");

                    class Weapon
                    {
                        public static int Forged { get; private set; }

                        public string Name { get; }
                        public int Damage { get; }

                        public Weapon(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                            Forged++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A static formula",
                Prompt = "Add a static method `MaxHealth(int level, int vigour)` to `Formulas`. It returns 50, plus 14 for each level, plus 10 for each point of Vigour. The program should print `Ayla: 164 HP`, `Bram: 186 HP` and `Cora: 340 HP`.",
                StarterCode = """
                    Console.WriteLine($"Ayla: {Formulas.MaxHealth(1, 10)} HP");
                    Console.WriteLine($"Bram: {Formulas.MaxHealth(4, 8)} HP");
                    Console.WriteLine($"Cora: {Formulas.MaxHealth(10, 15)} HP");

                    class Formulas
                    {
                        // Add a static MaxHealth method here.
                    }
                    """,
                ExpectedOutput = "Ayla: 164 HP\nBram: 186 HP\nCora: 340 HP",
                MustContain = ["static int MaxHealth"],
                MustNotContain = ["164", "186", "340"],
                Hint = "public static int MaxHealth(int level, int vigour) can be one line with =>. Work it out from the parameters: 50 + level * 14 + vigour * 10.",
                Solution = """
                    Console.WriteLine($"Ayla: {Formulas.MaxHealth(1, 10)} HP");
                    Console.WriteLine($"Bram: {Formulas.MaxHealth(4, 8)} HP");
                    Console.WriteLine($"Cora: {Formulas.MaxHealth(10, 15)} HP");

                    class Formulas
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Healing needs a hero",
                Prompt = "The compiler says **CS0120**: An object reference is required for the non-static field, method, or property 'Hero.Health'. Healing changes one hero's health, so `Heal` should belong to each hero, not to the class. Fix it so the program prints `Ayla: 85 HP`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 60);
                    ayla.Heal(25);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");

                    class Hero
                    {
                        public string Name { get; }
                        public int Health { get; private set; }

                        public Hero(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public static void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 85 HP",
                MustNotContain = ["static void Heal"],
                Hint = "One word in Heal's declaration makes it belong to the class. Remove it, and Heal is called on a hero, so Health means that hero's health.",
                Solution = """
                    var ayla = new Hero("Ayla", 60);
                    ayla.Heal(25);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");

                    class Hero
                    {
                        public string Name { get; }
                        public int Health { get; private set; }

                        public Hero(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e5",
                Tier = ExerciseTier.Core,
                Title = "No object needed",
                Prompt = "`ToSilver` only uses its parameters, yet the program has to make a `Coins` object just to call it. Make `ToSilver` static, call it as `Coins.ToSilver(3, 45)`, and delete the `coins` object. It still prints `3 gold and 45 silver is 345 silver`.",
                StarterCode = """
                    var coins = new Coins();
                    Console.WriteLine($"3 gold and 45 silver is {coins.ToSilver(3, 45)} silver");

                    class Coins
                    {
                        public int ToSilver(int gold, int silver) => gold * 100 + silver;
                    }
                    """,
                ExpectedOutput = "3 gold and 45 silver is 345 silver",
                MustContain = ["static int ToSilver", "Coins.ToSilver("],
                MustNotContain = ["new Coins"],
                Hint = "Add static to the method, then put the class name in front of the dot where it's called. The first line can go.",
                Solution = """
                    Console.WriteLine($"3 gold and 45 silver is {Coins.ToSilver(3, 45)} silver");

                    class Coins
                    {
                        public static int ToSilver(int gold, int silver) => gold * 100 + silver;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One purse for the party",
                Prompt = "The party should share one purse, but each hero keeps their own `Gold`, so the total is wrong. Rename `Gold` to `PartyGold` and make it static, so every hero adds to the same purse, and print it through the class name. The output should be the three loot lines and then `Party gold: 50`.",
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");

                    ayla.Loot(30);
                    bram.Loot(12);
                    bram.Loot(8);

                    Console.WriteLine($"Party gold: {ayla.Gold}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Gold { get; private set; }

                        public Hero(string name)
                        {
                            Name = name;
                        }

                        public void Loot(int amount)
                        {
                            Gold += amount;
                            Console.WriteLine($"{Name} loots {amount} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla loots 30 gold\nBram loots 12 gold\nBram loots 8 gold\nParty gold: 50",
                MustContain = ["static int PartyGold", "Hero.PartyGold"],
                MustNotContain = ["50"],
                Hint = "A static member's name should make sense for the whole class, which is why it becomes PartyGold. Loot can keep adding to it by its plain name. The last line reads it through Hero.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");

                    ayla.Loot(30);
                    bram.Loot(12);
                    bram.Loot(8);

                    Console.WriteLine($"Party gold: {Hero.PartyGold}");

                    class Hero
                    {
                        public static int PartyGold { get; private set; }

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }

                        public void Loot(int amount)
                        {
                            PartyGold += amount;
                            Console.WriteLine($"{Name} loots {amount} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Quest IDs that tell the truth",
                Prompt = """
                    Every quest in zone 1 should get the next number: `Z01-Q001`, then `Z01-Q002`, and so on. Right now every quest is number 1, because `number` is a local variable that starts again at 1 each time the constructor runs. Replace it with a private static field `_nextNumber`, so the program prints:

                    ```
                    Z01-Q001: Thin the wolves
                    Z01-Q002: Gather marsh herbs
                    Z01-Q003: Deliver the letter
                    ```
                    """,
                StarterCode = """
                    var wolves = new Quest("Thin the wolves");
                    var herbs = new Quest("Gather marsh herbs");
                    var letter = new Quest("Deliver the letter");

                    Console.WriteLine($"{wolves.Id}: {wolves.Title}");
                    Console.WriteLine($"{herbs.Id}: {herbs.Title}");
                    Console.WriteLine($"{letter.Id}: {letter.Title}");

                    class Quest
                    {
                        public string Id { get; }
                        public string Title { get; }

                        public Quest(string title)
                        {
                            int number = 1;
                            Id = $"Z01-Q{number:D3}";
                            Title = title;
                            number++;
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q001: Thin the wolves\nZ01-Q002: Gather marsh herbs\nZ01-Q003: Deliver the letter",
                MustContain = ["static int _nextNumber"],
                Hint = "A local variable is made fresh on every call. A static field is made once and remembered between calls. Declare it in the class, starting at 1, and use it where number was.",
                Solution = """
                    var wolves = new Quest("Thin the wolves");
                    var herbs = new Quest("Gather marsh herbs");
                    var letter = new Quest("Deliver the letter");

                    Console.WriteLine($"{wolves.Id}: {wolves.Title}");
                    Console.WriteLine($"{herbs.Id}: {herbs.Title}");
                    Console.WriteLine($"{letter.Id}: {letter.Title}");

                    class Quest
                    {
                        private static int _nextNumber = 1;

                        public string Id { get; }
                        public string Title { get; }

                        public Quest(string title)
                        {
                            Id = $"Z01-Q{_nextNumber:D3}";
                            Title = title;
                            _nextNumber++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The stronger hero",
                Prompt = "Add a static method `Stronger(Hero a, Hero b)` to `Hero` that returns whichever hero has more `Might`. On a tie, it returns `a`. The program should print `Bram`, `Bram` and `Cora`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 14);
                    var bram = new Hero("Bram", 17);
                    var cora = new Hero("Cora", 17);

                    Console.WriteLine(Hero.Stronger(ayla, bram).Name);
                    Console.WriteLine(Hero.Stronger(bram, cora).Name);
                    Console.WriteLine(Hero.Stronger(cora, ayla).Name);

                    class Hero
                    {
                        public string Name { get; }
                        public int Might { get; }

                        public Hero(string name, int might)
                        {
                            Name = name;
                            Might = might;
                        }

                        // Add a static Stronger method here.
                    }
                    """,
                ExpectedOutput = "Bram\nBram\nCora",
                MustContain = ["static Hero Stronger"],
                Hint = "A static method has no hero of its own, but it can read a.Might and b.Might from its parameters. Return b only when b's Might is greater.",
                Solution = """
                    var ayla = new Hero("Ayla", 14);
                    var bram = new Hero("Bram", 17);
                    var cora = new Hero("Cora", 17);

                    Console.WriteLine(Hero.Stronger(ayla, bram).Name);
                    Console.WriteLine(Hero.Stronger(bram, cora).Name);
                    Console.WriteLine(Hero.Stronger(cora, ayla).Name);

                    class Hero
                    {
                        public string Name { get; }
                        public int Might { get; }

                        public Hero(string name, int might)
                        {
                            Name = name;
                            Might = might;
                        }

                        public static Hero Stronger(Hero a, Hero b) => b.Might > a.Might ? b : a;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Defeat and report",
                Prompt = """
                    Finish `Monster` so the program prints:

                    ```
                    Boar is defeated
                    Rat is defeated
                    Alive: 1 of 3
                    ```

                    - Static properties `Spawned` and `Alive` count every monster made and every monster still standing.
                    - An instance property `IsDefeated` says whether this monster has been beaten.
                    - An instance method `Defeat()` beats the monster and prints `<Name> is defeated`. Beating a monster that's already defeated does nothing at all, so the boar only counts once.
                    - A static method `Report()` prints `Alive: <alive> of <spawned>`.
                    """,
                StarterCode = """
                    new Monster("Wolf");
                    var boar = new Monster("Boar");
                    var rat = new Monster("Rat");

                    boar.Defeat();
                    boar.Defeat();
                    rat.Defeat();

                    Monster.Report();

                    class Monster
                    {
                        public string Name { get; }

                        public Monster(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Boar is defeated\nRat is defeated\nAlive: 1 of 3",
                MustContain = ["static void Report", "bool IsDefeated"],
                Hint = "The constructor adds one to both static counts. Defeat should return straight away if IsDefeated is already true; otherwise it sets it, takes one from Alive and prints. Report is static because it describes the whole class, not one monster.",
                Solution = """
                    new Monster("Wolf");
                    var boar = new Monster("Boar");
                    var rat = new Monster("Rat");

                    boar.Defeat();
                    boar.Defeat();
                    rat.Defeat();

                    Monster.Report();

                    class Monster
                    {
                        public static int Spawned { get; private set; }
                        public static int Alive { get; private set; }

                        public string Name { get; }
                        public bool IsDefeated { get; private set; }

                        public Monster(string name)
                        {
                            Name = name;
                            Spawned++;
                            Alive++;
                        }

                        public void Defeat()
                        {
                            if (IsDefeated)
                            {
                                return;
                            }

                            IsDefeated = true;
                            Alive--;
                            Console.WriteLine($"{Name} is defeated");
                        }

                        public static void Report()
                        {
                            Console.WriteLine($"Alive: {Alive} of {Spawned}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.1.d1",
                Prompt = "The rat is the third monster made, so this should print `Rat is monster number 3`. It prints `Rat is monster number 1` instead.",
                BrokenCode = """
                    new Monster("Wolf");
                    new Monster("Boar");
                    var rat = new Monster("Rat");
                    Console.WriteLine($"{rat.Name} is monster number {rat.Number}");

                    class Monster
                    {
                        private int _created;

                        public string Name { get; }
                        public int Number { get; }

                        public Monster(string name)
                        {
                            Name = name;
                            _created++;
                            Number = _created;
                        }
                    }
                    """,
                ExpectedOutput = "Rat is monster number 3",
                Hint = "Each new monster gets its own fresh _created, starting at 0. Which kind of field is shared by every monster?",
                Solution = """
                    new Monster("Wolf");
                    new Monster("Boar");
                    var rat = new Monster("Rat");
                    Console.WriteLine($"{rat.Name} is monster number {rat.Number}");

                    class Monster
                    {
                        private static int _created;

                        public string Name { get; }
                        public int Number { get; }

                        public Monster(string name)
                        {
                            Name = name;
                            _created++;
                            Number = _created;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.1.d2",
                Prompt = "This should print `Welcome back, Ayla`. The compiler says **CS0026**: Keyword 'this' is not valid in a static property, static method, or static field initializer.",
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine(Hero.Greet(ayla));

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }

                        public static string Greet(Hero hero)
                        {
                            return $"Welcome back, {this.Name}";
                        }
                    }
                    """,
                ExpectedOutput = "Welcome back, Ayla",
                Hint = "Greet is static, so there's no current hero for this to mean. Which hero did the caller hand it?",
                Solution = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine(Hero.Greet(ayla));

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }

                        public static string Greet(Hero hero)
                        {
                            return $"Welcome back, {hero.Name}";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `static` mean on a field?",
                null,
                ["There's one copy, belonging to the class and shared by every object", "Each object gets its own copy that can't change", "The field can never change", "The field can only be used inside the class"],
                0,
                "A static field belongs to the class itself. Every object sees the same one. Making a value unchangeable is readonly's job, and hiding it is private's."),
            new QuizQuestion(
                "`Dice` has a static method `Roll()`. How do you call it from outside the class?",
                null,
                ["Dice.Roll()", "new Dice().Roll()", "Roll(Dice)", "this.Roll()"],
                0,
                "Static members are reached through the type name. Calling one through an object, as in dice.Roll(), is error CS0176."),
            new QuizQuestion(
                "Why can't a static method use `this`?",
                null,
                ["It isn't called on an object, so there's no current object for this to mean", "this is reserved for constructors", "Static methods can only use constants", "this only works in public methods"],
                0,
                "An instance method gets its object as a hidden first argument. A static method has no such argument. Writing this in one is CS0026."),
            new QuizQuestion(
                "Inside an instance method, which members can you use by their plain names?",
                null,
                ["Both the class's instance members and its static members", "Only instance members", "Only static members", "Only members marked public"],
                0,
                "An instance method has an object (this) and also sees everything that belongs to the class. It's static methods that are limited to static members."),
            new QuizQuestion(
                "What does error CS0120 mean?",
                "An object reference is required for the non-static field, method, or property 'Hero.Health'",
                ["Code with no object, such as a static method, tried to use an instance member", "A static member was reached through an object", "The property Health doesn't exist", "Health was used before it had a value"],
                0,
                "Health belongs to one hero. Code that has no hero, such as a static method or top-level code using the class name, can't say whose health it means."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.1.c1", "Static member or instance member?", "An instance member belongs to each object, so every object has its own. A static member belongs to the class: one copy, shared, reached as ClassName.Member."),
            new RecapCard("2.5.1.c2", "What does CS0176 mean?", "A static member was reached through an object, as in wolf.Spawned. Use the class name instead: Monster.Spawned."),
            new RecapCard("2.5.1.c3", "What does CS0120 mean?", "Code with no object, such as a static method, used an instance member. Either pass an object in and use it, or make the member static if it truly belongs to the class."),
            new RecapCard("2.5.1.c4", "What are static fields good for?", "Counters and the next free ID, values and tables shared by the whole class. Each one lives for the whole run."),
        ],
    };

    private static LessonContent StaticClasses() => new()
    {
        LessonId = "2.5.2",
        Concept = """
            In lesson 2.5.1, `Formulas` held nothing but static methods. Nothing stopped anyone writing `new Formulas()`, though, and that object would be useless: it has no data of its own. When a class exists only to hold static members, say so by marking the class itself **static**:

            ```
            static class Formulas
            {
                public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
            }
            ```

            A **static class** is a container for static members. It can never have objects, and the compiler makes sure of it.

            **An everyday analogy.** A blacksmith's forge has a chart on the wall: metals down one side, heats along the top. Nobody takes a copy home, and nobody owns it. You walk up, read it and work out what you need. A static class is that chart: something to look things up in and work things out with, never something to own.

            **The rules:**

            - Every field, property and method must be static, and so must its constructor, if it has one (lesson 2.3.6). Constants are allowed, because a const is already static (lesson 2.5.3). An instance member is **CS0708**: cannot declare instance members in a static class.
            - No objects: `new Formulas()` is **CS0712**: cannot create an instance of the static class.
            - No instance constructors, since nothing is ever constructed: **CS0710**.
            - A static class can't be the type of a variable or a parameter, because no value of that type could ever exist.
            - Nothing can inherit from a static class, and it can't inherit from anything else (inheritance is unit 2.6).

            **You know some already.** `Math`, `Console`, `Convert`, `File` and `Path` are static classes. Compare `int` and `string`: they have static methods too, such as `int.Parse` and `string.Join`, but they aren't static classes, because you make values of them all the time. An ordinary class can mix static and instance members; a static class has only static ones.

            **When to use one:**

            - A family of related helpers that only need their parameters: combat formulas, coin conversions, text formatting.
            - Fixed tables set up once, like an XP table or a pool of names.
            - Constants that belong together, like the rules of the game.

            **Name it after its job.** `XpTable`, `Coins` and `Formulas` each tell you what's inside. Be wary of a static class called `Helpers` or `Utils`: it turns into a drawer for anything that didn't fit anywhere else, and nobody can guess what's in it.

            **A word of caution.** A static class can hold static fields that change, like a counter. That's one set of values shared by the entire program, which is handy and risky in equal measure. Lessons 2.5.4 and 2.5.5 look at why.

            **The errors to know:** **CS0712** (`new` on a static class), **CS0708** (an instance member inside one) and **CS0710** (an instance constructor inside one).
            """,
        UnderTheHood = """
            **Abstract and sealed.** IL has no flag that means "static class". Instead, the compiler marks a static class as both **abstract** and **sealed**. Abstract means no objects can be created from it; sealed means no class can inherit from it. You'll meet both words properly in unit 2.6. Together they say exactly "a class with no objects and no children". The C# compiler adds its own checks on top, which is where errors like CS0708 come from.

            **No constructor at all.** An ordinary class with no constructor gets a hidden public parameterless one, which is why `new Formulas()` compiled in lesson 2.5.1. A static class gets no instance constructor, so there's nothing for `new` to call.

            **The old way.** Static classes arrived in C# 2. Before that, people got close by hand: a `sealed` class with a `private` constructor and only static members. You'll still see that shape in older code. It works, but the compiler can't stop someone adding an instance member by mistake, and nothing tells a reader the intent as clearly as the word `static` on the class.

            **The cost.** Calling a method of a static class is an ordinary static call. No object is created, so there's nothing for the garbage collector to clean up afterwards.

            **One more job.** Extension methods, which let you add methods to types you didn't write, must be declared inside a static class. They're lesson 2.12.1.
            """,
        Examples =
        [
            new WorkedExample(
                "A static class of formulas",
                """
                Console.WriteLine($"Level 10, Vigour 12: {Formulas.MaxHealth(10, 12)} HP");
                Console.WriteLine($"Rare staff, level 15: {Formulas.ItemBudget(15, 1.8, 1.6):F0} points to spend");

                static class Formulas
                {
                    public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                    public static double ItemBudget(int level, double rarity, double slotWeight) => level * rarity * slotWeight;
                }
                """,
                """
                This prints `Level 10, Vigour 12: 310 HP` and `Rare staff, level 15: 43 points to spend`.

                - `static class Formulas` says this class is only a home for static methods. Each one is still marked `static` itself.
                - `ItemBudget` is Emberfall's item budget: level × rarity multiplier × slot weight. A rare item multiplies by 1.8 and a weapon by 1.6, so a level 15 rare staff has 15 × 1.8 × 1.6, about 43, to spend on its stats. `:F0` shows it with no decimals.

                Try adding `var formulas = new Formulas();` as the first line. The compiler stops you with CS0712, which is exactly the point: there's nothing to make.
                """),
            new WorkedExample(
                "A toolbox with constants",
                """
                Console.WriteLine(Coins.Format(12345));
                Console.WriteLine(Coins.Format(250));
                Console.WriteLine(Coins.Format(7));

                static class Coins
                {
                    private const int CopperPerSilver = 100;
                    private const int CopperPerGold = 10_000;

                    public static string Format(int copper)
                    {
                        int gold = copper / CopperPerGold;
                        int silver = copper % CopperPerGold / CopperPerSilver;
                        int rest = copper % CopperPerSilver;
                        return $"{gold}g {silver}s {rest}c";
                    }
                }
                """,
                """
                The game keeps money as one whole number of copper, and `Coins.Format` turns it into gold, silver and copper for the screen. It prints:

                ```
                1g 23s 45c
                0g 2s 50c
                0g 0s 7c
                ```

                - The two constants give the magic numbers names. They're `private`, because nothing outside needs them.
                - `copper / CopperPerGold` is whole-number division, so 12345 gives 1 gold.
                - `copper % CopperPerGold / CopperPerSilver` works left to right: 12345 % 10000 is 2345, and 2345 / 100 is 23 silver.
                - `copper % CopperPerSilver` is what's left: 45 copper.

                Keeping money in one unit and formatting it only for display is how real games avoid rounding errors. Try `Coins.Format(1_000_000)`.
                """),
            new WorkedExample(
                ".NET's own static classes",
                """
                Console.WriteLine(Math.Clamp(130, 0, 100));
                Console.WriteLine(Path.GetExtension("save.json"));
                Console.WriteLine(Convert.ToInt32("41") + 1);
                Console.WriteLine(int.Parse("41") + 1);
                Console.WriteLine(string.Join(", ", "Wolf", "Boar", "Rat"));
                """,
                """
                This prints `100`, `.json`, `42`, `42` and `Wolf, Boar, Rat`.

                - `Math`, `Path` and `Convert` are static classes: you can't write `new Math()`, and you never need to.
                - `int.Parse` and `string.Join` are static methods on types that are not static. You make ints and strings all the time; these methods just don't need one to start from.

                So "static method" and "static class" are different things. Any class can have static methods. A static class has nothing else.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var tools = new Formulas();

                static class Formulas
                {
                    public static int Double(int value) => value * 2;
                }
                """,
                "What does the compiler say?",
                ["Error CS0712: cannot create an instance of the static class", "Nothing, it compiles", "Error CS0708: cannot declare instance members in a static class", "Nothing, but tools is null"],
                0,
                "A static class can never have objects, so new on it is an error."),
            new PredictQuestion(
                """
                Console.WriteLine(Dice.Sides);
                Dice.Sides = 20;
                Console.WriteLine(Dice.Sides);

                static class Dice
                {
                    public static int Sides { get; set; } = 6;
                }
                """,
                "What does this print?",
                ["6, then 20", "6, then 6", "An error: a static class can't have a setter", "20, then 20"],
                0,
                "A static class can hold static state that changes. There's one Sides for the whole program, and the second line changes it."),
            new PredictQuestion(
                """
                static class Inventory
                {
                    public int Slots = 20;
                }
                """,
                "What does the compiler say?",
                ["Error CS0708: cannot declare instance members in a static class", "Nothing, it compiles", "Error CS0712: cannot create an instance of the static class", "Error CS0710: static classes cannot have instance constructors"],
                0,
                "Slots has no static, so it would belong to each Inventory object. A static class never has objects, so that can't work."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Say it's static",
                Prompt = "`Formulas` only holds static methods, but nothing stops anyone creating a pointless `Formulas` object. Make it a static class. The program still prints `Level 3: 192 HP` and `Level 8: 302 HP`.",
                StarterCode = """
                    Console.WriteLine($"Level 3: {Formulas.MaxHealth(3, 10)} HP");
                    Console.WriteLine($"Level 8: {Formulas.MaxHealth(8, 14)} HP");

                    class Formulas
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
                ExpectedOutput = "Level 3: 192 HP\nLevel 8: 302 HP",
                MustContain = ["static class Formulas"],
                Hint = "One word goes in front of class.",
                Solution = """
                    Console.WriteLine($"Level 3: {Formulas.MaxHealth(3, 10)} HP");
                    Console.WriteLine($"Level 8: {Formulas.MaxHealth(8, 14)} HP");

                    static class Formulas
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Nothing to create",
                Prompt = "The compiler says **CS0712**: Cannot create an instance of the static class 'Damage'. Call `AfterArmour` through the class name instead, and delete the `calc` object. The program should print `30`.",
                StarterCode = """
                    var calc = new Damage();
                    Console.WriteLine(calc.AfterArmour(40, 25));

                    static class Damage
                    {
                        public static int AfterArmour(int damage, int armourPercent) => damage - damage * armourPercent / 100;
                    }
                    """,
                ExpectedOutput = "30",
                MustContain = ["Damage.AfterArmour("],
                MustNotContain = ["new Damage"],
                Hint = "A static class has no objects, so its methods are always reached through its name, like Math.Max.",
                Solution = """
                    Console.WriteLine(Damage.AfterArmour(40, 25));

                    static class Damage
                    {
                        public static int AfterArmour(int damage, int armourPercent) => damage - damage * armourPercent / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Only static inside",
                Prompt = "The compiler says **CS0708**: 'Travel.Days(int, int)': cannot declare instance members in a static class. Fix `Days` so the program prints `4` and then `5`. (Days rounds up: a 121-mile road at 30 miles a day takes 5 days.)",
                StarterCode = """
                    Console.WriteLine(Travel.Days(120, 30));
                    Console.WriteLine(Travel.Days(121, 30));

                    static class Travel
                    {
                        public int Days(int miles, int milesPerDay)
                        {
                            return (miles + milesPerDay - 1) / milesPerDay;
                        }
                    }
                    """,
                ExpectedOutput = "4\n5",
                MustContain = ["static int Days"],
                Hint = "Every member of a static class must itself be marked static.",
                Solution = """
                    Console.WriteLine(Travel.Days(120, 30));
                    Console.WriteLine(Travel.Days(121, 30));

                    static class Travel
                    {
                        public static int Days(int miles, int milesPerDay)
                        {
                            return (miles + milesPerDay - 1) / milesPerDay;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The adventure journal",
                Prompt = """
                    Write a static class `Journal` with a static property `Entries` (the number of entries so far) and a static method `Write(string text)` that adds one to `Entries` and prints the entry with its number. The program should print:

                    ```
                    1. Arrived at Emberwatch
                    2. Took the wolf contract
                    3. Bought a torch
                    3 entries
                    ```
                    """,
                StarterCode = """
                    Journal.Write("Arrived at Emberwatch");
                    Journal.Write("Took the wolf contract");
                    Journal.Write("Bought a torch");
                    Console.WriteLine($"{Journal.Entries} entries");

                    // Add the Journal class here.
                    """,
                ExpectedOutput = "1. Arrived at Emberwatch\n2. Took the wolf contract\n3. Bought a torch\n3 entries",
                MustContain = ["static class Journal"],
                Hint = "Give Entries a private setter so only Journal can change it. In Write, add one first, then print the number, a full stop, a space and the text.",
                Solution = """
                    Journal.Write("Arrived at Emberwatch");
                    Journal.Write("Took the wolf contract");
                    Journal.Write("Bought a torch");
                    Console.WriteLine($"{Journal.Entries} entries");

                    static class Journal
                    {
                        public static int Entries { get; private set; }

                        public static void Write(string text)
                        {
                            Entries++;
                            Console.WriteLine($"{Entries}. {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Ranks by level",
                Prompt = """
                    Write a static class `Ranks` with a static method `TitleFor(int level)` that returns `Novice` below level 10, `Adept` from 10 to 29, `Veteran` from 30 to 49 and `Champion` from 50 up. The program should print:

                    ```
                    Level 1: Novice
                    Level 12: Adept
                    Level 30: Veteran
                    Level 60: Champion
                    ```
                    """,
                StarterCode = """
                    int[] levels = [1, 12, 30, 60];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Ranks.TitleFor(level)}");
                    }

                    // Add the Ranks class here.
                    """,
                ExpectedOutput = "Level 1: Novice\nLevel 12: Adept\nLevel 30: Veteran\nLevel 60: Champion",
                MustContain = ["static class Ranks", "static string TitleFor"],
                Hint = "Check the highest band first: if the level is at least 50, return Champion. Then at least 30, then at least 10. Anything left is Novice.",
                Solution = """
                    int[] levels = [1, 12, 30, 60];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Ranks.TitleFor(level)}");
                    }

                    static class Ranks
                    {
                        public static string TitleFor(int level)
                        {
                            if (level >= 50)
                            {
                                return "Champion";
                            }

                            if (level >= 30)
                            {
                                return "Veteran";
                            }

                            return level >= 10 ? "Adept" : "Novice";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The old way",
                Prompt = "This class is written the way C# programmers had to before static classes existed: `sealed`, with a private constructor so nobody can make one. Rewrite it as a static class, and delete the `sealed` and the private constructor. It still prints `12 miles is 4 leagues` and `5 leagues is 15 miles`.",
                StarterCode = """
                    Console.WriteLine($"12 miles is {Distances.ToLeagues(12)} leagues");
                    Console.WriteLine($"5 leagues is {Distances.ToMiles(5)} miles");

                    sealed class Distances
                    {
                        private Distances()
                        {
                        }

                        public static int ToLeagues(int miles) => miles / 3;

                        public static int ToMiles(int leagues) => leagues * 3;
                    }
                    """,
                ExpectedOutput = "12 miles is 4 leagues\n5 leagues is 15 miles",
                MustContain = ["static class Distances"],
                MustNotContain = ["sealed", "private Distances()"],
                Hint = "static on the class does both jobs at once: no objects, and nothing can inherit from it.",
                Solution = """
                    Console.WriteLine($"12 miles is {Distances.ToLeagues(12)} leagues");
                    Console.WriteLine($"5 leagues is {Distances.ToMiles(5)} miles");

                    static class Distances
                    {
                        public static int ToLeagues(int miles) => miles / 3;

                        public static int ToMiles(int leagues) => leagues * 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gather the formulas",
                Prompt = "Game formulas are creeping into every class: `Hero` has one and `Monster` has another. Move `HealthFor` and `HitChance` into a new static class `Formulas`, and update the two places that call them. The program still prints `Ayla: 240 HP` and `Wolf hits Ayla 70% of the time`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 5, 12);
                    var wolf = new Monster("Wolf", 4);

                    Console.WriteLine($"{ayla.Name}: {ayla.MaxHealth} HP");
                    Console.WriteLine($"{wolf.Name} hits Ayla {wolf.ChanceToHit(5)}% of the time");

                    class Hero
                    {
                        public string Name { get; }
                        public int MaxHealth { get; }

                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                            MaxHealth = HealthFor(level, vigour);
                        }

                        public static int HealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }

                    class Monster
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Monster(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public int ChanceToHit(int targetLevel) => HitChance(Level, targetLevel);

                        public static int HitChance(int attackerLevel, int defenderLevel) =>
                            Math.Clamp(75 + (attackerLevel - defenderLevel) * 5, 5, 95);
                    }
                    """,
                ExpectedOutput = "Ayla: 240 HP\nWolf hits Ayla 70% of the time",
                MustContain = ["static class Formulas", "Formulas.HealthFor(", "Formulas.HitChance("],
                Hint = "Cut both static methods out of their classes and paste them into static class Formulas. Inside Hero and Monster, the plain names no longer work, so put Formulas. in front of each call.",
                Solution = """
                    var ayla = new Hero("Ayla", 5, 12);
                    var wolf = new Monster("Wolf", 4);

                    Console.WriteLine($"{ayla.Name}: {ayla.MaxHealth} HP");
                    Console.WriteLine($"{wolf.Name} hits Ayla {wolf.ChanceToHit(5)}% of the time");

                    class Hero
                    {
                        public string Name { get; }
                        public int MaxHealth { get; }

                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                            MaxHealth = Formulas.HealthFor(level, vigour);
                        }
                    }

                    class Monster
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Monster(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public int ChanceToHit(int targetLevel) => Formulas.HitChance(Level, targetLevel);
                    }

                    static class Formulas
                    {
                        public static int HealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int HitChance(int attackerLevel, int defenderLevel) =>
                            Math.Clamp(75 + (attackerLevel - defenderLevel) * 5, 5, 95);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Coins, properly formatted",
                Prompt = """
                    Write a static class `Coins`. There are 100 copper in a silver and 100 silver in a gold.

                    - `ToCopper(int gold, int silver, int copper)` returns the total in copper.
                    - `Format(int copper)` shows an amount using only the parts that aren't zero, separated by spaces: `1g 2s 50c`, `2s 50c`, `3g`. An amount of 0 is `0c`.

                    Use named constants rather than bare 100s. The program should print:

                    ```
                    1g 2s 50c
                    2s 50c
                    3g
                    4s
                    0c
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Coins.Format(Coins.ToCopper(1, 2, 50)));
                    Console.WriteLine(Coins.Format(250));
                    Console.WriteLine(Coins.Format(Coins.ToCopper(3, 0, 0)));
                    Console.WriteLine(Coins.Format(Coins.ToCopper(0, 4, 0)));
                    Console.WriteLine(Coins.Format(0));

                    // Add the Coins class here.
                    """,
                ExpectedOutput = "1g 2s 50c\n2s 50c\n3g\n4s\n0c",
                MustContain = ["static class Coins", "const int"],
                Hint = "Handle 0 first. Otherwise split the amount into gold, silver and copper with / and %, add each part that isn't zero to a string with a space after it, and trim the last space with TrimEnd.",
                Solution = """
                    Console.WriteLine(Coins.Format(Coins.ToCopper(1, 2, 50)));
                    Console.WriteLine(Coins.Format(250));
                    Console.WriteLine(Coins.Format(Coins.ToCopper(3, 0, 0)));
                    Console.WriteLine(Coins.Format(Coins.ToCopper(0, 4, 0)));
                    Console.WriteLine(Coins.Format(0));

                    static class Coins
                    {
                        private const int CopperPerSilver = 100;
                        private const int SilverPerGold = 100;
                        private const int CopperPerGold = CopperPerSilver * SilverPerGold;

                        public static int ToCopper(int gold, int silver, int copper) =>
                            gold * CopperPerGold + silver * CopperPerSilver + copper;

                        public static string Format(int copper)
                        {
                            if (copper == 0)
                            {
                                return "0c";
                            }

                            int gold = copper / CopperPerGold;
                            int silver = copper % CopperPerGold / CopperPerSilver;
                            int rest = copper % CopperPerSilver;

                            string text = "";
                            if (gold > 0)
                            {
                                text += $"{gold}g ";
                            }

                            if (silver > 0)
                            {
                                text += $"{silver}s ";
                            }

                            if (rest > 0)
                            {
                                text += $"{rest}c";
                            }

                            return text.TrimEnd();
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.2.d1",
                Prompt = "This should print `Bag slots: 16`. The compiler says **CS0710**: Static classes cannot have instance constructors.",
                BrokenCode = """
                    Console.WriteLine($"Bag slots: {Bag.Slots}");

                    static class Bag
                    {
                        public static int Slots { get; }

                        public Bag()
                        {
                            Slots = 16;
                        }
                    }
                    """,
                ExpectedOutput = "Bag slots: 16",
                Hint = "Nothing ever creates a Bag, so a constructor for one can never run. A static property can get its value from an initializer instead.",
                Solution = """
                    Console.WriteLine($"Bag slots: {Bag.Slots}");

                    static class Bag
                    {
                        public static int Slots { get; } = 16;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.2.d2",
                Prompt = "This should print `Sell for 75 gold` and `Buy for 125 gold`. The compiler says **CS0708**: 'Pricing._markupPercent': cannot declare instance members in a static class.",
                BrokenCode = """
                    Console.WriteLine($"Sell for {Pricing.Sell(100)} gold");
                    Console.WriteLine($"Buy for {Pricing.Buy(100)} gold");

                    static class Pricing
                    {
                        private int _markupPercent = 25;

                        public static int Sell(int value) => value - value * _markupPercent / 100;

                        public static int Buy(int value) => value + value * _markupPercent / 100;
                    }
                    """,
                ExpectedOutput = "Sell for 75 gold\nBuy for 125 gold",
                Hint = "The markup never changes and belongs to the whole class. Which kind of member is both fixed and already static?",
                Solution = """
                    Console.WriteLine($"Sell for {Pricing.Sell(100)} gold");
                    Console.WriteLine($"Buy for {Pricing.Buy(100)} gold");

                    static class Pricing
                    {
                        private const int MarkupPercent = 25;

                        public static int Sell(int value) => value - value * MarkupPercent / 100;

                        public static int Buy(int value) => value + value * MarkupPercent / 100;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can a static class contain?",
                null,
                ["Only static members, such as static methods, static fields and constants", "Anything an ordinary class can", "Only constants", "Only methods"],
                0,
                "Every member of a static class must be static. Constants count, because a const is already static. An instance member is CS0708."),
            new QuizQuestion(
                "Which of these .NET types is a static class?",
                null,
                ["Math", "string", "Random", "StringBuilder"],
                0,
                "You can't make a Math object. You make strings, Random generators and StringBuilders all the time, so those can't be static classes, even though string has static methods like string.Join."),
            new QuizQuestion(
                "What happens with `new Journal()` when `Journal` is a static class?",
                null,
                ["Error CS0712: cannot create an instance of the static class", "It creates an empty Journal", "It returns null", "It creates a Journal but warns about it"],
                0,
                "A static class can never have objects, and the compiler enforces that."),
            new QuizQuestion(
                "When is a static class the right choice?",
                null,
                ["For a group of related helpers or tables that need no object of their own", "For anything that only has one object", "Whenever a class is small", "For classes that need to be fast"],
                0,
                "Formulas, conversions and fixed tables are perfect. Something with one object is a different idea, covered in lesson 2.5.5."),
            new QuizQuestion(
                "How does IL mark a static class?",
                null,
                ["As both abstract and sealed", "With a static flag", "As private", "It doesn't: static classes are compiled away"],
                0,
                "Abstract means no objects can be made from it, and sealed means nothing can inherit from it. IL has no separate static flag for classes."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.2.c1", "What is a static class?", "A class marked static, holding only static members. It can never have objects: new on it is CS0712."),
            new RecapCard("2.5.2.c2", "CS0708 and CS0710", "CS0708: an instance member inside a static class. CS0710: an instance constructor inside one. Every member must be static."),
            new RecapCard("2.5.2.c3", "When should a class be static?", "When it's a group of related helpers, tables or constants that need no object, like Math or a Formulas class. Name it after its job, not Helpers."),
            new RecapCard("2.5.2.c4", "How did code do this before static classes?", "A sealed class with a private constructor and only static members. You'll still see it in older code."),
        ],
    };

    private static LessonContent ConstVersusStaticReadonly() => new()
    {
        LessonId = "2.5.3",
        Concept = """
            You've met two ways to give a value a name and stop it changing: a **const** (lesson 1.10.9) and a **readonly** field (lesson 2.1.4). Put `static` together with `readonly` and you get a value that belongs to the class and is set once. So when a class needs a fixed value, which should it use?

            ```
            static class Rules
            {
                public const int MaxLevel = 60;
                public static readonly TimeSpan InnRest = TimeSpan.FromHours(8);
            }
            ```

            **The difference is when the value is known.**

            - A `const` is fixed when the program is **compiled**. The compiler copies the value into every place that uses it, as if you'd typed the number there yourself.
            - A `static readonly` field is set when the program **runs**: once, as the class is set up, by its initializer or by the static constructor (lesson 2.3.6). After that, it can't change.

            **An everyday analogy.** A const is a distance carved into a milestone: it was decided when the stone was cut. A static readonly field is the founding date painted over a town's gate on the day the town opened: nobody could know it beforehand, but once it's painted, it stays.

            **What a const can be.** Only values the compiler can work out by itself: numbers, `bool`, `char`, `string` and enums, built from literals and other constants. A `TimeSpan`, a `DateOnly`, an array or an object can't be a const: `const TimeSpan Rest = ...` is **CS0283**, the type cannot be declared const. A method call is never constant either, so `const int Cap = Formulas.Cap();` is **CS0133**.

            **What static readonly can be.** Anything: any type, any expression, method calls and `new` included. That's why it suits a starting date, a time span, or a table built at startup.

            **A const is already static.** It belongs to the class, not to objects, so you use it through the class name: `Rules.MaxLevel`. Writing `static const` is **CS0504**, because the `static` is already implied.

            **Only const works where C# needs a constant.** A default parameter value, a `case` label and a pattern in a switch must all be known when compiling. `void Rest(int hours = Inn.FullRest)` compiles when `FullRest` is a const. When it's static readonly, that's **CS1736**: the default value must be a compile-time constant.

            **static readonly is set during setup, never after.** Assigning it anywhere except its initializer or the static constructor is **CS0198**. That includes ordinary methods and instance constructors. A count that goes up with every new object can't be readonly, because it changes.

            **readonly protects the field, not the object.** `static readonly int[] Prices` means `Prices` always refers to the same array. The numbers inside that array can still be changed by any code that can reach it. Keep a table like that `private`, and offer a method such as `PriceOf(slot)` for reading it.

            **How to choose:**

            - **const** for simple values that are true for good: minutes in an hour, the four points of the compass, a fixed rule of this version of your game.
            - **static readonly** for anything that isn't a simple type, anything worked out at run time, and public values in a library that might change in a later version. The Under the hood step explains that last one.

            **The errors to know:** **CS0283**, **CS0133**, **CS0504**, **CS1736** and **CS0198**.
            """,
        UnderTheHood = """
            **A const has no storage.** `public const int MaxLevel = 60;` goes into the assembly's metadata as a **literal**: a name with a value attached, and no memory set aside for it while the program runs. When the compiler meets `Rules.MaxLevel`, it looks the value up and writes 60 straight into the IL, exactly as if you'd typed `60`. Nothing reads a field at run time.

            **A static readonly field is a real field.** It's marked `initonly` in the metadata, IL's word for readonly. Its value is stored with the class's other static fields (lesson 2.5.1), it's assigned in the type initializer, the `.cctor` from lesson 2.3.6, and every use reads it with `ldsfld`.

            **Why it matters between assemblies.** When your game uses a class library (lesson 10.8.2), the library's public constants are copied into your game's IL when your game is compiled. Suppose the library says `public const int MaxLevel = 60;`, and its next version changes that to 70. If your game isn't rebuilt, it still has 60 baked in, while the library itself now uses 70. The two disagree, and nothing warns you. A `public static readonly int MaxLevel` is read from the library while the program runs, so everyone sees 70. Inside a single program, like everything you write in Sharpen, every use is compiled together, so this can't happen.

            **Speed isn't the reason to choose.** Reading a static readonly field costs a memory load where a const costs nothing. Modern .NET narrows even that: once a class has been set up, the JIT can treat its static readonly numbers as constants when it recompiles a busy method. Choose by meaning, not by speed.

            **Reference types are only half frozen.** For a static readonly array or object, `initonly` fixes the reference stored in the field. The array or object it points to lives on the heap like any other and can be changed through that reference.
            """,
        Examples =
        [
            new WorkedExample(
                "The rules of the game",
                """
                Console.WriteLine($"{Rules.GameTitle}: levels 1 to {Rules.MaxLevel}");
                Console.WriteLine($"A night at the inn lasts {Rules.InnRest.TotalHours} hours");
                Console.WriteLine($"A new hero starts with {Rules.StartingHealth} HP");

                static class Rules
                {
                    public const string GameTitle = "Emberfall";
                    public const int MaxLevel = 60;

                    public static readonly TimeSpan InnRest = TimeSpan.FromHours(8);
                    public static readonly int StartingHealth = MaxHealth(1, 10);

                    private static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
                }
                """,
                """
                This prints:

                ```
                Emberfall: levels 1 to 60
                A night at the inn lasts 8 hours
                A new hero starts with 164 HP
                ```

                - `GameTitle` and `MaxLevel` are a string and an int written as literals, so they can be constants.
                - `InnRest` is a `TimeSpan`, made by calling `TimeSpan.FromHours`. That's not something the compiler can work out, so it has to be static readonly.
                - `StartingHealth` is an int, but its value comes from calling a method, so it's static readonly too. It's worked out once, when `Rules` is first used.

                Try changing `InnRest` to a `const`. The compiler answers with CS0283: the type TimeSpan cannot be declared const.
                """),
            new WorkedExample(
                "Where only a const will do",
                """
                Rest();
                Rest(3);
                Console.WriteLine(Describe(1));
                Console.WriteLine(Describe(Rules.MaxLevel));

                void Rest(int hours = Rules.FullRest)
                {
                    Console.WriteLine($"You rest for {hours} hours");
                }

                string Describe(int level) => level switch
                {
                    1 => "Fresh from the village",
                    Rules.MaxLevel => "At the level cap",
                    _ => "On the road",
                };

                static class Rules
                {
                    public const int FullRest = 8;
                    public const int MaxLevel = 60;
                }
                """,
                """
                This prints:

                ```
                You rest for 8 hours
                You rest for 3 hours
                Fresh from the village
                At the level cap
                ```

                - `Rules.FullRest` is the default value of `hours`. The compiler copies 8 into every call that leaves the argument out, so it must know 8 while compiling.
                - `Rules.MaxLevel` is a pattern in the switch expression. Patterns are checked while compiling too, so they need constants.

                Change `FullRest` to `public static readonly int FullRest = 8;` and read CS1736: the default value must be a compile-time constant. Change `MaxLevel` the same way and the switch arm stops compiling as well.
                """),
            new WorkedExample(
                "readonly guards the field, not the array",
                """
                OpenShop.Prices[0] = 1;
                Console.WriteLine($"Open shop potion: {OpenShop.Prices[0]} gold");
                Console.WriteLine($"Guarded shop potion: {GuardedShop.PriceOf(0)} gold");

                static class OpenShop
                {
                    public static readonly int[] Prices = [25, 60, 140];
                }

                static class GuardedShop
                {
                    private static readonly int[] Prices = [25, 60, 140];

                    public static int PriceOf(int slot) => Prices[slot];
                }
                """,
                """
                This prints `Open shop potion: 1 gold`, then `Guarded shop potion: 25 gold`.

                - `OpenShop.Prices` is static readonly, but that only means the field always points at the same array. The first line changes a number inside that array, which readonly allows. Anyone could set the potion's price to 1.
                - `GuardedShop` keeps its array `private` and only offers `PriceOf`, which reads a price and can't change one. That's encapsulation (unit 2.4) doing what readonly alone can't.

                Try adding `OpenShop.Prices = [1, 2, 3];` as the first line. That tries to point the field at a different array, and the compiler refuses with CS0198.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Hero
                {
                    public static const int MaxLevel = 60;
                }
                """,
                "What does the compiler say?",
                ["Error CS0504: a constant cannot be marked static", "Nothing, it compiles", "Error CS0283: the type cannot be declared const", "A warning that static isn't needed"],
                0,
                "A const always belongs to the class, so it's static already. C# doesn't let you say it twice."),
            new PredictQuestion(
                """
                Console.WriteLine(Clock.HoursPerDay);
                Clock.HoursPerDay = 20;
                Console.WriteLine(Clock.HoursPerDay);

                static class Clock
                {
                    public static readonly int HoursPerDay = 24;
                }
                """,
                "What happens?",
                ["Error CS0198, so nothing runs", "It prints 24, then 20", "It prints 24, then 24", "It prints 24, then crashes"],
                0,
                "A static readonly field can only be assigned by its initializer or the static constructor. Assigning it from anywhere else doesn't compile, so the program never runs."),
            new PredictQuestion(
                """
                Console.WriteLine(Loot.Names[1]);
                Loot.Names[1] = "Ember shard";
                Console.WriteLine(Loot.Names[1]);

                static class Loot
                {
                    public static readonly string[] Names = ["Wolf pelt", "Iron ore", "Tallow"];
                }
                """,
                "What does this print?",
                ["Iron ore, then Ember shard", "Iron ore, then Iron ore", "Error CS0198", "Wolf pelt, then Ember shard"],
                0,
                "readonly stops the field being pointed at a different array. It doesn't stop the array's elements changing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Already static",
                Prompt = "The compiler says **CS0504**: The constant 'Party.MaxSize' cannot be marked static. A const belongs to the class already. Fix the declaration so the program prints `Party size: up to 5`.",
                StarterCode = """
                    Console.WriteLine($"Party size: up to {Party.MaxSize}");

                    static class Party
                    {
                        public static const int MaxSize = 5;
                    }
                    """,
                ExpectedOutput = "Party size: up to 5",
                MustContain = ["const int MaxSize = 5;"],
                MustNotContain = ["static const"],
                Hint = "Keep const and remove the word that it already implies.",
                Solution = """
                    Console.WriteLine($"Party size: up to {Party.MaxSize}");

                    static class Party
                    {
                        public const int MaxSize = 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A date can't be a constant",
                Prompt = "The compiler says **CS0283**: the type `DateOnly` cannot be declared const. A date is made by calling a constructor while the program runs. Make `FestivalDay` a `static readonly` field instead, so the program prints `The ember festival falls on June 21`.",
                StarterCode = """
                    Console.WriteLine($"The ember festival falls on {Festivals.FestivalDay:MMMM d}");

                    static class Festivals
                    {
                        public const DateOnly FestivalDay = new(2026, 6, 21);
                    }
                    """,
                ExpectedOutput = "The ember festival falls on June 21",
                MustContain = ["static readonly DateOnly FestivalDay"],
                Hint = "Replace const with static readonly. The initializer can stay exactly as it is.",
                Solution = """
                    Console.WriteLine($"The ember festival falls on {Festivals.FestivalDay:MMMM d}");

                    static class Festivals
                    {
                        public static readonly DateOnly FestivalDay = new(2026, 6, 21);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Set it during setup",
                Prompt = "The compiler says **CS0198**: A static readonly field cannot be assigned to (except in a static constructor or a variable initializer). Give `WaystoneCooldown` its value of 30 minutes where a static readonly field may be set, and delete `Load`, so the program prints `Waystone cooldown: 30 minutes`.",
                StarterCode = """
                    Console.WriteLine($"Waystone cooldown: {Travel.WaystoneCooldown.TotalMinutes} minutes");

                    static class Travel
                    {
                        public static readonly TimeSpan WaystoneCooldown;

                        public static void Load()
                        {
                            WaystoneCooldown = TimeSpan.FromMinutes(30);
                        }
                    }
                    """,
                ExpectedOutput = "Waystone cooldown: 30 minutes",
                MustNotContain = ["Load"],
                Hint = "The simplest place is the field's own initializer: = TimeSpan.FromMinutes(30); straight after its name. A static constructor would work too.",
                Solution = """
                    Console.WriteLine($"Waystone cooldown: {Travel.WaystoneCooldown.TotalMinutes} minutes");

                    static class Travel
                    {
                        public static readonly TimeSpan WaystoneCooldown = TimeSpan.FromMinutes(30);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Constants live on the class",
                Prompt = "The compiler says **CS0176**: Member 'Hero.MaxLevel' cannot be accessed with an instance reference; qualify it with a type name instead. A const is static, so it belongs to the class. Fix the second line so the program prints `Ayla can reach level 60`.",
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine($"{ayla.Name} can reach level {ayla.MaxLevel}");

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla can reach level 60",
                MustContain = ["Hero.MaxLevel"],
                Hint = "Name stays on ayla, because it's hers. MaxLevel is reached through the class.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine($"{ayla.Name} can reach level {Hero.MaxLevel}");

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A default needs a constant",
                Prompt = "The compiler says **CS1736**: Default parameter value for 'hours' must be a compile-time constant. A static readonly value isn't known until the program runs. Change `FullRest` so it can be a default value, and the program prints `You rest for 8 hours`, then `You rest for 3 hours`.",
                StarterCode = """
                    Rest();
                    Rest(3);

                    void Rest(int hours = Inn.FullRest)
                    {
                        Console.WriteLine($"You rest for {hours} hours");
                    }

                    static class Inn
                    {
                        public static readonly int FullRest = 8;
                    }
                    """,
                ExpectedOutput = "You rest for 8 hours\nYou rest for 3 hours",
                MustContain = ["const int FullRest = 8;"],
                Hint = "Which kind of fixed value does the compiler know while it's compiling?",
                Solution = """
                    Rest();
                    Rest(3);

                    void Rest(int hours = Inn.FullRest)
                    {
                        Console.WriteLine($"You rest for {hours} hours");
                    }

                    static class Inn
                    {
                        public const int FullRest = 8;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Sort them out",
                Prompt = "Two of these four values can't be constants, so the class doesn't compile. Keep `Name` and `MaxLevel` as constants, and make the other two `static readonly`. The program should print `Emberfall, levels 1 to 60`, `A day lasts 48 minutes` and `Zones: 4`.",
                StarterCode = """
                    Console.WriteLine($"{World.Name}, levels 1 to {World.MaxLevel}");
                    Console.WriteLine($"A day lasts {World.DayLength.TotalMinutes} minutes");
                    Console.WriteLine($"Zones: {World.Zones.Length}");

                    static class World
                    {
                        public const string Name = "Emberfall";
                        public const int MaxLevel = 60;
                        public const TimeSpan DayLength = TimeSpan.FromMinutes(48);
                        public const string[] Zones = ["Cindermoor", "Grimfen", "Saltreach", "Thornwood"];
                    }
                    """,
                ExpectedOutput = "Emberfall, levels 1 to 60\nA day lasts 48 minutes\nZones: 4",
                MustContain = ["const string Name", "const int MaxLevel", "static readonly TimeSpan DayLength", "static readonly string[] Zones"],
                Hint = "Only numbers, bool, char, string and enums can be const. A TimeSpan made by a method and an array made at run time can't.",
                Solution = """
                    Console.WriteLine($"{World.Name}, levels 1 to {World.MaxLevel}");
                    Console.WriteLine($"A day lasts {World.DayLength.TotalMinutes} minutes");
                    Console.WriteLine($"Zones: {World.Zones.Length}");

                    static class World
                    {
                        public const string Name = "Emberfall";
                        public const int MaxLevel = 60;
                        public static readonly TimeSpan DayLength = TimeSpan.FromMinutes(48);
                        public static readonly string[] Zones = ["Cindermoor", "Grimfen", "Saltreach", "Thornwood"];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the tables private",
                Prompt = "The shop's arrays are public, so any code could change a price. Make both arrays `private`, and add three static members for reading them: a `Count` property and the methods `NameOf(int slot)` and `PriceOf(int slot)`. The program should print `Minor potion: 25 gold`, `Torch: 2 gold` and `Rope: 5 gold`.",
                StarterCode = """
                    for (int slot = 0; slot < Shop.Count; slot++)
                    {
                        Console.WriteLine($"{Shop.NameOf(slot)}: {Shop.PriceOf(slot)} gold");
                    }

                    static class Shop
                    {
                        public static readonly string[] Names = ["Minor potion", "Torch", "Rope"];
                        public static readonly int[] Prices = [25, 2, 5];
                    }
                    """,
                ExpectedOutput = "Minor potion: 25 gold\nTorch: 2 gold\nRope: 5 gold",
                MustContain = ["private static readonly string[] Names", "private static readonly int[] Prices"],
                Hint = "Count can be an expression-bodied property: => Names.Length. Each method returns one element of its array.",
                Solution = """
                    for (int slot = 0; slot < Shop.Count; slot++)
                    {
                        Console.WriteLine($"{Shop.NameOf(slot)}: {Shop.PriceOf(slot)} gold");
                    }

                    static class Shop
                    {
                        private static readonly string[] Names = ["Minor potion", "Torch", "Rope"];
                        private static readonly int[] Prices = [25, 2, 5];

                        public static int Count => Names.Length;

                        public static string NameOf(int slot) => Names[slot];

                        public static int PriceOf(int slot) => Prices[slot];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An XP table built once",
                Prompt = """
                    Write a static class `XpTable`:

                    - `public const int MaxLevel = 10;` and a private const for the first step, 165 XP to reach level 2.
                    - A private static readonly array holding the XP needed to reach each level. Each level after 2 needs 10% more than the one before, rounded down: multiply by 110 and divide by 100, in whole numbers.
                    - `public static readonly int TotalToCap`: the XP needed to go all the way from level 1 to `MaxLevel`, which is every step added up.
                    - `ToReach(int level)`, which returns the XP needed to reach that level.

                    Fill the array and work out the total in a static constructor. The program should print:

                    ```
                    Level 2 needs 165 XP
                    Level 10 needs 347 XP
                    From level 1 to 10: 2215 XP
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Level 2 needs {XpTable.ToReach(2)} XP");
                    Console.WriteLine($"Level {XpTable.MaxLevel} needs {XpTable.ToReach(XpTable.MaxLevel)} XP");
                    Console.WriteLine($"From level 1 to {XpTable.MaxLevel}: {XpTable.TotalToCap} XP");

                    // Add the XpTable class here.
                    """,
                ExpectedOutput = "Level 2 needs 165 XP\nLevel 10 needs 347 XP\nFrom level 1 to 10: 2215 XP",
                MustContain = ["const int MaxLevel = 10;", "static readonly int TotalToCap", "static XpTable()"],
                MustNotContain = ["347", "2215"],
                Hint = "Make the array MaxLevel + 1 long so it can be indexed by level. In the static constructor, set the entry for level 2, fill the rest with a loop, then add up entries 2 to MaxLevel into TotalToCap. A static readonly field can be assigned as many times as you like inside the static constructor.",
                Solution = """
                    Console.WriteLine($"Level 2 needs {XpTable.ToReach(2)} XP");
                    Console.WriteLine($"Level {XpTable.MaxLevel} needs {XpTable.ToReach(XpTable.MaxLevel)} XP");
                    Console.WriteLine($"From level 1 to {XpTable.MaxLevel}: {XpTable.TotalToCap} XP");

                    static class XpTable
                    {
                        public const int MaxLevel = 10;
                        private const int FirstStep = 165;

                        public static readonly int TotalToCap;

                        private static readonly int[] Needed = new int[MaxLevel + 1];

                        static XpTable()
                        {
                            Needed[2] = FirstStep;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                Needed[level] = Needed[level - 1] * 110 / 100;
                            }

                            for (int level = 2; level <= MaxLevel; level++)
                            {
                                TotalToCap += Needed[level];
                            }
                        }

                        public static int ToReach(int level) => Needed[level];
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.3.d1",
                Prompt = "This should print `Wren joins you`, `Tobin joins you` and `Companions recruited: 2`. The compiler says **CS0198**: A static readonly field cannot be assigned to (except in a static constructor or a variable initializer).",
                BrokenCode = """
                    new Companion("Wren");
                    new Companion("Tobin");
                    Console.WriteLine($"Companions recruited: {Companion.Recruited}");

                    class Companion
                    {
                        public static readonly int Recruited;

                        public Companion(string name)
                        {
                            Recruited++;
                            Console.WriteLine($"{name} joins you");
                        }
                    }
                    """,
                ExpectedOutput = "Wren joins you\nTobin joins you\nCompanions recruited: 2",
                Hint = "The count goes up every time a companion joins, long after the class was set up. Something that keeps changing can't be readonly. A static property with a private setter still stops outside code changing it.",
                Solution = """
                    new Companion("Wren");
                    new Companion("Tobin");
                    Console.WriteLine($"Companions recruited: {Companion.Recruited}");

                    class Companion
                    {
                        public static int Recruited { get; private set; }

                        public Companion(string name)
                        {
                            Recruited++;
                            Console.WriteLine($"{name} joins you");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.3.d2",
                Prompt = "The sale price is right, but afterwards the normal price is wrong too: it prints `Normal price: 30 gold` instead of `Normal price: 40 gold`. `Prices` is readonly, so how did it change?",
                BrokenCode = """
                    Console.WriteLine($"Sale price: {Shop.SalePrice(0)} gold");
                    Console.WriteLine($"Normal price: {Shop.PriceOf(0)} gold");

                    static class Shop
                    {
                        private static readonly int[] Prices = [40, 12, 90];

                        public static int PriceOf(int slot) => Prices[slot];

                        public static int SalePrice(int slot)
                        {
                            Prices[slot] = Prices[slot] * 3 / 4;
                            return Prices[slot];
                        }
                    }
                    """,
                ExpectedOutput = "Sale price: 30 gold\nNormal price: 40 gold",
                Hint = "readonly only stops Prices being pointed at a different array. SalePrice writes into the array itself. Does it need to store anything, or only work out a number?",
                Solution = """
                    Console.WriteLine($"Sale price: {Shop.SalePrice(0)} gold");
                    Console.WriteLine($"Normal price: {Shop.PriceOf(0)} gold");

                    static class Shop
                    {
                        private static readonly int[] Prices = [40, 12, 90];

                        public static int PriceOf(int slot) => Prices[slot];

                        public static int SalePrice(int slot) => Prices[slot] * 3 / 4;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A class needs a fixed `TimeSpan` for how long a waystone takes to recharge. Which can hold it?",
                null,
                ["static readonly", "const", "Either: they're the same", "Neither: TimeSpan values can't be fixed"],
                0,
                "Only numbers, bool, char, string and enums can be const. A TimeSpan is made while the program runs, so it needs static readonly."),
            new QuizQuestion(
                "When does a static readonly field get its value?",
                null,
                ["Once, while the program runs, when the class is set up: by its initializer or the static constructor", "When the program is compiled", "Every time it's read", "Whenever any method assigns it"],
                0,
                "That's the key difference from const, which is fixed when compiling. After setup, assigning it is CS0198."),
            new QuizQuestion(
                "Why is `static const int MaxLevel = 60;` an error?",
                null,
                ["A const is already static, so C# doesn't allow the word (CS0504)", "A const can't be an int", "A const must be private", "static and const mean opposite things"],
                0,
                "A constant always belongs to the class. You use it as Hero.MaxLevel, never through an object."),
            new QuizQuestion(
                "A library you use has `public const int MaxLevel = 60;`. Its next version changes it to 70, but your game isn't rebuilt. What does your game use?",
                null,
                ["60, because the value was copied into your game when it was compiled", "70, because it reads the library while running", "It crashes", "0"],
                0,
                "Constants are baked into the code that uses them. A public static readonly field would be read from the library at run time, so your game would see 70."),
            new QuizQuestion(
                "A class has `private static readonly int[] Prices = [25, 60];`. Which line compiles inside one of the class's ordinary static methods?",
                null,
                ["Prices[0] = 99;", "Prices = [99, 60];", "Prices = new int[2];", "None of them"],
                0,
                "readonly fixes which array the field points to, so assigning the field is CS0198. Changing an element of the array is allowed."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.3.c1", "const or static readonly?", "const is fixed when compiling and only for numbers, bool, char, string and enums. static readonly is set once while running and can be any type or expression."),
            new RecapCard("2.5.3.c2", "Where can a static readonly field be assigned?", "Only in its initializer or the static constructor. Anywhere else is CS0198."),
            new RecapCard("2.5.3.c3", "Does static readonly make an array unchangeable?", "No. It fixes which array the field points to. Its elements can still change, so keep the array private and offer methods to read it."),
            new RecapCard("2.5.3.c4", "Where does only a const work?", "Where C# needs a value while compiling: default parameter values (CS1736 otherwise), case labels and switch patterns."),
        ],
    };

    private static LessonContent StaticVersusInstance() => new()
    {
        LessonId = "2.5.4",
        Concept = """
            You can now make any member static. The harder question is when you should. Ask this of every field and method:

            **Does it need one particular object?**

            - If it reads or changes one object's data, like `TakeDamage` lowering this monster's health, it's an **instance** member.
            - If it only uses its parameters, like a formula, it can be **static**.
            - If it's a fact about the whole class, the same for every object, like the level cap, it's static too, usually a const.

            **An everyday analogy.** Every traveller carries their own waterskin; the village has one well. A waterskin is instance data: drink from yours and mine stays full. The well is static: everyone draws from the same one. That's convenient, until someone drops something in the well and the whole village is drinking it.

            **Prefer instance state.** A static field that changes is shared by the entire program for the entire run. That brings three kinds of trouble:

            - **Hidden coupling.** Code that changes a static field affects every other piece of code that reads it, and nothing in either place says so.
            - **Only one, ever.** A static `PartyGold` means there can only be one party. The day you want a second save slot, a practice arena or a preview of a different build, they all share the same gold, whether you like it or not.
            - **Hard to test.** Many tests (unit 4.4) run inside the same program. A static value left behind by one test is still there when the next one starts.

            **Static is great for:**

            - Constants and fixed tables that never change after setup.
            - **Pure** methods: methods whose result depends only on their parameters, and which change nothing else, such as `Formulas.MaxHealth(level, vigour)`. They're easy to read, easy to test and safe to call from anywhere.
            - Static factory methods (lesson 2.3.8), which create the objects in the first place.

            **Watch for these smells:**

            - A static method that takes an object and mostly works with its data, like `HeroTools.Heal(hero, 30)`. It wants to be an instance method, `hero.Heal(30)`, so the behaviour lives with the data it changes. That also lets the data stay private.
            - An instance method that never touches its object, like `wolf.XpFor(5)` when the wolf's own data isn't used. Make it static, so callers don't need an object they don't use.
            - A static method that reads a static field instead of taking a parameter. Its answer depends on something set somewhere else, so you can't predict it from the call. Pass the value in.
            - An instance field that holds the same value in every object, like each hero storing their own copy of the level cap. Make it a const or static.

            **One more difference.** Only instance methods can be overridden by derived classes (unit 2.6), and overriding is what polymorphism is built on (unit 2.7). If a behaviour might need to work differently for different kinds of object, it has to be an instance member.

            **The error to know:** **CS0120** often appears when you're halfway through this decision. A static method tried to use an instance member: either the method should be an instance method, or the member it uses should be static.
            """,
        UnderTheHood = """
            **The hidden argument.** An instance method is a lot like a static method with one extra parameter. `ayla.Heal(30)` compiles to a call that passes `ayla` as argument 0, the `this` from lesson 2.1.6, followed by 30. Inside the method, every plain use of `Health` is really `this.Health`. So the choice between static and instance isn't about speed: the difference in the call is one argument. Choose by design.

            **Calls and null.** For instance methods on classes, the C# compiler usually emits the `callvirt` instruction, which checks that the object isn't null before calling. That's why calling a method through a null reference stops right there with a NullReferenceException. A static call uses `call`, and there's no object to check.

            **Static state and threads.** A static field is one storage location shared by every thread in the program. When two threads change it at the same moment, one change can be lost. Unit 8.6 covers the locks that prevent that. State owned by one object, used by one thread at a time, avoids the problem altogether.

            **Static state and memory.** A static field keeps whatever it refers to alive until the program ends (lesson 2.1.9). Instance state is collected when nothing can reach its object any more.

            **Why static methods can't be overridden.** Overriding (unit 2.6) works through a table of methods attached to each object's type, which the runtime looks up through the object at the moment of the call. A static call has no object to look through, so the compiler picks the method from the type name you wrote, and that's final. Interfaces can declare static abstract members (lesson 2.8.6), which is a different mechanism that works with generics.
            """,
        Examples =
        [
            new WorkedExample(
                "Instance for one object, static for a formula",
                """
                var wolf = new Monster("Wolf", 40);
                wolf.TakeDamage(12);
                Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");

                Console.WriteLine($"After 30% armour, 20 damage becomes {Combat.AfterArmour(20, 30)}");

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; private set; }

                    public Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(0, Health - amount);
                    }
                }

                static class Combat
                {
                    public static int AfterArmour(int damage, int armourPercent) => damage - damage * armourPercent / 100;
                }
                """,
                """
                This prints `Wolf: 28 HP` and `After 30% armour, 20 damage becomes 14`.

                - `TakeDamage` changes one monster's health, so it's an instance method, called on the wolf. Because it lives in `Monster`, `Health` can keep its private setter: only the monster's own code changes it.
                - `AfterArmour` only needs two numbers. It doesn't care whose damage or whose armour, so it's static, in a static class with the other combat formulas.

                Each has the kind that fits. Try making `TakeDamage` static: the compiler reports CS0120 on `Health`, because a static method has no monster, and CS0176 on `wolf.TakeDamage(12)`.
                """),
            new WorkedExample(
                "Shared state leaks between saves",
                """
                var morning = new Party("Morning save");
                var evening = new Party("Evening save");

                morning.Loot(50);
                evening.Loot(20);

                morning.Report();
                evening.Report();

                class Party
                {
                    private static int _sharedGold;
                    private int _gold;

                    public string Save { get; }

                    public Party(string save)
                    {
                        Save = save;
                    }

                    public void Loot(int amount)
                    {
                        _sharedGold += amount;
                        _gold += amount;
                    }

                    public void Report()
                    {
                        Console.WriteLine($"{Save}: instance gold {_gold}, static gold {_sharedGold}");
                    }
                }
                """,
                """
                Two save slots, each with its own party. The class tracks gold two ways at once, so you can compare them:

                ```
                Morning save: instance gold 50, static gold 70
                Evening save: instance gold 20, static gold 70
                ```

                - `_gold` is an instance field, so each party has its own, and the numbers are right.
                - `_sharedGold` is static, so both parties pour into the same pot. The morning save now shows gold earned in the evening save, which is a bug that could easily ship.

                Static felt natural when the game had one party. It stopped being true the moment a second one appeared. Try adding a third party: it starts with 70 static gold before it's looted anything.
                """),
            new WorkedExample(
                "Static to make, instance to describe",
                """
                var wolf = Monster.Normal("Wolf", 40);
                var alpha = Monster.Elite("Wolf", 40);

                Console.WriteLine(wolf.Describe());
                Console.WriteLine(alpha.Describe());

                class Monster
                {
                    private const int EliteMultiplier = 3;

                    public string Name { get; }
                    public int Health { get; }

                    private Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public static Monster Normal(string name, int health) => new(name, health);

                    public static Monster Elite(string name, int health) => new($"Elite {name}", health * EliteMultiplier);

                    public string Describe() => $"{Name} ({Health} HP)";
                }
                """,
                """
                This prints `Wolf (40 HP)` and `Elite Wolf (120 HP)`. One class uses all three kinds of member, each for its own job:

                - `EliteMultiplier` is a const: one rule for every monster.
                - `Normal` and `Elite` are static factory methods (lesson 2.3.8). Before they run there's no monster yet, so they can't be instance methods.
                - `Describe` talks about one particular monster, so it's an instance method.

                Try adding `static` to `Describe`. The compiler reports CS0120 on `Name` and `Health`, and CS0176 where `wolf.Describe()` calls it through an object. A static method has no monster to describe, which is exactly why this one isn't static.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Scoreboard();
                var b = new Scoreboard();
                a.Add(5);
                b.Add(3);
                Console.WriteLine(a.Total);

                class Scoreboard
                {
                    private static int _total;

                    public int Total => _total;

                    public void Add(int points)
                    {
                        _total += points;
                    }
                }
                """,
                "What does this print?",
                ["8", "5", "3", "0"],
                0,
                "_total is static, so both scoreboards add to the same number. Total looks like it belongs to a, but it reads the shared field."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int Level { get; private set; }
                    public int Vigour { get; private set; }

                    public ??? int HealthAtLevel(int level, int vigour) => 50 + level * 14 + vigour * 10;
                }
                """,
                "`HealthAtLevel` works out the health for any level and Vigour. What's the best choice for the `???`?",
                ["static, because it only uses its parameters", "Nothing, because it's inside Hero, so it must be an instance method", "static, because static methods run faster", "Nothing, because methods that return a value can't be static"],
                0,
                "It never touches Level or Vigour, so it doesn't need a hero. Making it static means callers can use it without one, for example to show what the next level would give."),
            new PredictQuestion(
                """
                Console.WriteLine(Loot.Roll(3));

                class Loot
                {
                    public static string Roll(int kills) => Describe(kills);

                    private string Describe(int kills) => $"{kills} kills";
                }
                """,
                "What happens?",
                ["Error CS0120: Roll is static, and Describe needs an object", "It prints 3 kills", "Error CS0176: Describe must be called through the class name", "It prints nothing"],
                0,
                "Describe is an instance method, and a static method has no object to call it on. Describe only uses its parameter, so the fix is to make it static too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "One purse per party",
                Prompt = "Each save slot has its own party, but the gold is static, so both parties share it and both show 75. Fix it so the program prints `Morning save: 55 gold` and `Evening save: 20 gold`.",
                StarterCode = """
                    var morning = new Party("Morning save");
                    var evening = new Party("Evening save");

                    morning.Loot(50);
                    evening.Loot(20);
                    morning.Loot(5);

                    Console.WriteLine($"{morning.Save}: {morning.Gold} gold");
                    Console.WriteLine($"{evening.Save}: {evening.Gold} gold");

                    class Party
                    {
                        private static int _gold;

                        public string Save { get; }
                        public int Gold => _gold;

                        public Party(string save)
                        {
                            Save = save;
                        }

                        public void Loot(int amount)
                        {
                            _gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Morning save: 55 gold\nEvening save: 20 gold",
                MustNotContain = ["static"],
                Hint = "Gold belongs to one party, not to every party there will ever be. Which word makes a field shared?",
                Solution = """
                    var morning = new Party("Morning save");
                    var evening = new Party("Evening save");

                    morning.Loot(50);
                    evening.Loot(20);
                    morning.Loot(5);

                    Console.WriteLine($"{morning.Save}: {morning.Gold} gold");
                    Console.WriteLine($"{evening.Save}: {evening.Gold} gold");

                    class Party
                    {
                        private int _gold;

                        public string Save { get; }
                        public int Gold => _gold;

                        public Party(string save)
                        {
                            Save = save;
                        }

                        public void Loot(int amount)
                        {
                            _gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "No dummy required",
                Prompt = "`XpFor` works only from its parameter, yet the program has to make a dummy monster to call it. Make `XpFor` static, call it through the class name, and delete the dummy. The program should print `A level 3 kill gives 60 XP` and `A level 10 kill gives 95 XP`.",
                StarterCode = """
                    var dummy = new Monster("Dummy");
                    Console.WriteLine($"A level 3 kill gives {dummy.XpFor(3)} XP");
                    Console.WriteLine($"A level 10 kill gives {dummy.XpFor(10)} XP");

                    class Monster
                    {
                        public string Name { get; }

                        public Monster(string name)
                        {
                            Name = name;
                        }

                        public int XpFor(int level) => 45 + level * 5;
                    }
                    """,
                ExpectedOutput = "A level 3 kill gives 60 XP\nA level 10 kill gives 95 XP",
                MustContain = ["static int XpFor", "Monster.XpFor("],
                MustNotContain = ["dummy", "Dummy"],
                Hint = "Add static to XpFor, then put Monster in front of the dot instead of the dummy object.",
                Solution = """
                    Console.WriteLine($"A level 3 kill gives {Monster.XpFor(3)} XP");
                    Console.WriteLine($"A level 10 kill gives {Monster.XpFor(10)} XP");

                    class Monster
                    {
                        public string Name { get; }

                        public Monster(string name)
                        {
                            Name = name;
                        }

                        public static int XpFor(int level) => 45 + level * 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Healing belongs to the hero",
                Prompt = "`HeroTools.Heal` takes a hero and changes its health, which forces `Health` to have a public setter. Move healing into `Hero` as an instance method `public void Heal(int amount)`, call it as `ayla.Heal(...)`, make the `Health` setter `private`, and delete `HeroTools`. The program still prints `Ayla: 80/120` and `Ayla: 120/120`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(70);
                    HeroTools.Heal(ayla, 30);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");
                    HeroTools.Heal(ayla, 60);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");

                    class Hero
                    {
                        public string Name { get; }
                        public int MaxHealth { get; }
                        public int Health { get; set; }

                        public Hero(string name, int maxHealth)
                        {
                            Name = name;
                            MaxHealth = maxHealth;
                            Health = maxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(0, Health - amount);
                        }
                    }

                    static class HeroTools
                    {
                        public static void Heal(Hero hero, int amount)
                        {
                            hero.Health = Math.Min(hero.MaxHealth, hero.Health + amount);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 80/120\nAyla: 120/120",
                MustContain = ["public void Heal(int amount)", "ayla.Heal(", "private set"],
                MustNotContain = ["HeroTools"],
                Hint = "Inside Hero, the method doesn't need a hero parameter: it is the hero. hero.Health becomes plain Health. Once only Hero changes Health, its setter can be private.",
                Solution = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(70);
                    ayla.Heal(30);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");
                    ayla.Heal(60);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");

                    class Hero
                    {
                        public string Name { get; }
                        public int MaxHealth { get; }
                        public int Health { get; private set; }

                        public Hero(string name, int maxHealth)
                        {
                            Name = name;
                            MaxHealth = maxHealth;
                            Health = maxHealth;
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(0, Health - amount);
                        }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(MaxHealth, Health + amount);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Everyone's own copy of the cap",
                Prompt = "The level cap is a rule of the game, the same for every hero, yet each hero stores a copy that anyone could change. Replace the field with `public const int MaxLevel = 60;` and read it through the class name. The program still prints `Ayla can reach level 60` and `Bram can reach level 60`.",
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    Console.WriteLine($"{ayla.Name} can reach level {ayla.MaxLevel}");
                    Console.WriteLine($"{bram.Name} can reach level {bram.MaxLevel}");

                    class Hero
                    {
                        public int MaxLevel = 60;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla can reach level 60\nBram can reach level 60",
                MustContain = ["public const int MaxLevel = 60;", "Hero.MaxLevel"],
                Hint = "Once MaxLevel is a const, it's static, so ayla.MaxLevel becomes CS0176. Both lines read Hero.MaxLevel.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    Console.WriteLine($"{ayla.Name} can reach level {Hero.MaxLevel}");
                    Console.WriteLine($"{bram.Name} can reach level {Hero.MaxLevel}");

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "No hidden inputs",
                Prompt = "`EnemyHit` secretly reads `DamagePercent`, a static property that the program forgets to set back, so the third line prints `Story again: 25`. Delete `DamagePercent` and give `EnemyHit` a second parameter instead, `EnemyHit(int baseDamage, int damagePercent)`, so each call says exactly what it uses: 75 for Story and 125 for Heroic. The program should print `Story: 15`, `Heroic: 25` and `Story again: 15`.",
                StarterCode = """
                    Combat.DamagePercent = 75;
                    Console.WriteLine($"Story: {Combat.EnemyHit(20)}");
                    Combat.DamagePercent = 125;
                    Console.WriteLine($"Heroic: {Combat.EnemyHit(20)}");
                    Console.WriteLine($"Story again: {Combat.EnemyHit(20)}");

                    static class Combat
                    {
                        public static int DamagePercent { get; set; } = 100;

                        public static int EnemyHit(int baseDamage) => baseDamage * DamagePercent / 100;
                    }
                    """,
                ExpectedOutput = "Story: 15\nHeroic: 25\nStory again: 15",
                MustContain = ["EnemyHit(int baseDamage, int damagePercent)"],
                MustNotContain = ["DamagePercent"],
                Hint = "Once the percentage is a parameter, the three set-up lines have nothing to set. Each call passes its own percentage: Combat.EnemyHit(20, 75).",
                Solution = """
                    Console.WriteLine($"Story: {Combat.EnemyHit(20, 75)}");
                    Console.WriteLine($"Heroic: {Combat.EnemyHit(20, 125)}");
                    Console.WriteLine($"Story again: {Combat.EnemyHit(20, 75)}");

                    static class Combat
                    {
                        public static int EnemyHit(int baseDamage, int damagePercent) => baseDamage * damagePercent / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Read the call site",
                Prompt = """
                    Add two methods to `Companion`, choosing static or instance for each from how the program calls them:

                    - `Witness(bool approves)` changes this companion's loyalty: up 10 when they approve, down 15 when they don't, always kept between 0 and 100.
                    - `Mood(int loyalty)` describes any loyalty: `Devoted` from 70 up, `Steady` from 30 to 69, and `Wary` below 30.

                    Use named constants for 10 and 15. The program should print `Wren: 70 (Devoted)` and then `Wren: 25 (Wary)`.
                    """,
                StarterCode = """
                    var wren = new Companion("Wren", 50);
                    wren.Witness(approves: true);
                    wren.Witness(approves: true);
                    Console.WriteLine($"{wren.Name}: {wren.Loyalty} ({Companion.Mood(wren.Loyalty)})");

                    wren.Witness(approves: false);
                    wren.Witness(approves: false);
                    wren.Witness(approves: false);
                    Console.WriteLine($"{wren.Name}: {wren.Loyalty} ({Companion.Mood(wren.Loyalty)})");

                    class Companion
                    {
                        public string Name { get; }
                        public int Loyalty { get; private set; }

                        public Companion(string name, int loyalty)
                        {
                            Name = name;
                            Loyalty = loyalty;
                        }
                    }
                    """,
                ExpectedOutput = "Wren: 70 (Devoted)\nWren: 25 (Wary)",
                MustContain = ["void Witness(bool approves)", "static string Mood(int loyalty)", "const int"],
                Hint = "wren.Witness(...) is called on a companion, so Witness is an instance method. Companion.Mood(...) is called on the class, so Mood is static. Math.Clamp keeps loyalty between 0 and 100.",
                Solution = """
                    var wren = new Companion("Wren", 50);
                    wren.Witness(approves: true);
                    wren.Witness(approves: true);
                    Console.WriteLine($"{wren.Name}: {wren.Loyalty} ({Companion.Mood(wren.Loyalty)})");

                    wren.Witness(approves: false);
                    wren.Witness(approves: false);
                    wren.Witness(approves: false);
                    Console.WriteLine($"{wren.Name}: {wren.Loyalty} ({Companion.Mood(wren.Loyalty)})");

                    class Companion
                    {
                        private const int Approval = 10;
                        private const int Disapproval = 15;

                        public string Name { get; }
                        public int Loyalty { get; private set; }

                        public Companion(string name, int loyalty)
                        {
                            Name = name;
                            Loyalty = loyalty;
                        }

                        public void Witness(bool approves)
                        {
                            int change = approves ? Approval : -Disapproval;
                            Loyalty = Math.Clamp(Loyalty + change, 0, 100);
                        }

                        public static string Mood(int loyalty)
                        {
                            if (loyalty >= 70)
                            {
                                return "Devoted";
                            }

                            return loyalty >= 30 ? "Steady" : "Wary";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count both ways",
                Prompt = """
                    Each torch should count how many times it has been lit, in an instance property `TimesLit`, and the class should count every light of every torch, in a static property `TotalLit`. The program should print:

                    ```
                    Pine torch flares up
                    Pine torch flares up
                    Tallow torch flares up
                    Pine torch lit: 2
                    Tallow torch lit: 1
                    Lights in total: 3
                    ```
                    """,
                StarterCode = """
                    var pine = new Torch("Pine torch");
                    var tallow = new Torch("Tallow torch");

                    pine.Light();
                    pine.Light();
                    tallow.Light();

                    Console.WriteLine($"{pine.Name} lit: {pine.TimesLit}");
                    Console.WriteLine($"{tallow.Name} lit: {tallow.TimesLit}");
                    Console.WriteLine($"Lights in total: {Torch.TotalLit}");

                    class Torch
                    {
                        public string Name { get; }

                        public Torch(string name)
                        {
                            Name = name;
                        }

                        public void Light()
                        {
                            Console.WriteLine($"{Name} flares up");
                        }
                    }
                    """,
                ExpectedOutput = "Pine torch flares up\nPine torch flares up\nTallow torch flares up\nPine torch lit: 2\nTallow torch lit: 1\nLights in total: 3",
                MustContain = ["static int TotalLit", "int TimesLit"],
                Hint = "Both properties get a private setter, and Light adds one to each. Only one of them is static.",
                Solution = """
                    var pine = new Torch("Pine torch");
                    var tallow = new Torch("Tallow torch");

                    pine.Light();
                    pine.Light();
                    tallow.Light();

                    Console.WriteLine($"{pine.Name} lit: {pine.TimesLit}");
                    Console.WriteLine($"{tallow.Name} lit: {tallow.TimesLit}");
                    Console.WriteLine($"Lights in total: {Torch.TotalLit}");

                    class Torch
                    {
                        public static int TotalLit { get; private set; }

                        public string Name { get; }
                        public int TimesLit { get; private set; }

                        public Torch(string name)
                        {
                            Name = name;
                        }

                        public void Light()
                        {
                            TimesLit++;
                            TotalLit++;
                            Console.WriteLine($"{Name} flares up");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Worlds that count for themselves",
                Prompt = """
                    Everything in `World` is static, so two worlds share one count and number their monsters as if they were one world. Fix the design:

                    - Each world numbers its own monsters from 1, and counts them in an instance property `Spawned`, read as `first.Spawned` and `second.Spawned`.
                    - One figure really does belong to every world at once: add a static property `AllTime`, counting monsters spawned in any world, and print it last.

                    The program should print:

                    ```
                    Cindermoor #1: Wolf
                    Cindermoor #2: Boar
                    Grimfen #1: Bog wight
                    Cindermoor #3: Rat
                    Cindermoor: 3 spawned
                    Grimfen: 1 spawned
                    All worlds: 4 spawned
                    ```
                    """,
                StarterCode = """
                    var first = new World("Cindermoor");
                    var second = new World("Grimfen");

                    first.Spawn("Wolf");
                    first.Spawn("Boar");
                    second.Spawn("Bog wight");
                    first.Spawn("Rat");

                    Console.WriteLine($"{first.Name}: {World.Spawned} spawned");
                    Console.WriteLine($"{second.Name}: {World.Spawned} spawned");

                    class World
                    {
                        public static int Spawned { get; private set; }

                        public string Name { get; }

                        public World(string name)
                        {
                            Name = name;
                        }

                        public void Spawn(string monster)
                        {
                            Spawned++;
                            Console.WriteLine($"{Name} #{Spawned}: {monster}");
                        }
                    }
                    """,
                ExpectedOutput = "Cindermoor #1: Wolf\nCindermoor #2: Boar\nGrimfen #1: Bog wight\nCindermoor #3: Rat\nCindermoor: 3 spawned\nGrimfen: 1 spawned\nAll worlds: 4 spawned",
                MustContain = ["static int AllTime", "first.Spawned", "second.Spawned", "World.AllTime"],
                Hint = "Spawned moves from the class to each world, so remove its static and read it through first and second. AllTime is the one that stays static: Spawn adds one to both.",
                Solution = """
                    var first = new World("Cindermoor");
                    var second = new World("Grimfen");

                    first.Spawn("Wolf");
                    first.Spawn("Boar");
                    second.Spawn("Bog wight");
                    first.Spawn("Rat");

                    Console.WriteLine($"{first.Name}: {first.Spawned} spawned");
                    Console.WriteLine($"{second.Name}: {second.Spawned} spawned");
                    Console.WriteLine($"All worlds: {World.AllTime} spawned");

                    class World
                    {
                        public static int AllTime { get; private set; }

                        public string Name { get; }
                        public int Spawned { get; private set; }

                        public World(string name)
                        {
                            Name = name;
                        }

                        public void Spawn(string monster)
                        {
                            Spawned++;
                            AllTime++;
                            Console.WriteLine($"{Name} #{Spawned}: {monster}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.4.d1",
                Prompt = "The smithy sold two items, so this should print `Smithy: 1 left` and `Tannery: 5 left`. It prints `3 left` for both.",
                BrokenCode = """
                    var smithy = new Shop("Smithy", 3);
                    var tannery = new Shop("Tannery", 5);

                    smithy.Sell();
                    smithy.Sell();

                    Console.WriteLine($"{smithy.Name}: {smithy.Stock} left");
                    Console.WriteLine($"{tannery.Name}: {tannery.Stock} left");

                    class Shop
                    {
                        private static int _stock;

                        public string Name { get; }
                        public int Stock => _stock;

                        public Shop(string name, int stock)
                        {
                            Name = name;
                            _stock = stock;
                        }

                        public void Sell()
                        {
                            _stock--;
                        }
                    }
                    """,
                ExpectedOutput = "Smithy: 1 left\nTannery: 5 left",
                Hint = "Opening the tannery changed the smithy's stock as well. How many _stock fields are there, however many shops you open?",
                Solution = """
                    var smithy = new Shop("Smithy", 3);
                    var tannery = new Shop("Tannery", 5);

                    smithy.Sell();
                    smithy.Sell();

                    Console.WriteLine($"{smithy.Name}: {smithy.Stock} left");
                    Console.WriteLine($"{tannery.Name}: {tannery.Stock} left");

                    class Shop
                    {
                        private int _stock;

                        public string Name { get; }
                        public int Stock => _stock;

                        public Shop(string name, int stock)
                        {
                            Name = name;
                            _stock = stock;
                        }

                        public void Sell()
                        {
                            _stock--;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.4.d2",
                Prompt = "This should print `Ayla, a seasoned adventurer`. The compiler says **CS0120**: An object reference is required for the non-static field, method, or property 'Hero.Title(int)'.",
                BrokenCode = """
                    Console.WriteLine(Hero.Introduce("Ayla", 3));

                    class Hero
                    {
                        public static string Introduce(string name, int level)
                        {
                            return $"{name}, {Title(level)}";
                        }

                        private string Title(int level) => level >= 3 ? "a seasoned adventurer" : "a fresh recruit";
                    }
                    """,
                ExpectedOutput = "Ayla, a seasoned adventurer",
                Hint = "Introduce is static, so it has no hero to call Title on. Does Title use anything except its parameter?",
                Solution = """
                    Console.WriteLine(Hero.Introduce("Ayla", 3));

                    class Hero
                    {
                        public static string Introduce(string name, int level)
                        {
                            return $"{name}, {Title(level)}";
                        }

                        private static string Title(int level) => level >= 3 ? "a seasoned adventurer" : "a fresh recruit";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A method works out the gold value of a stack of items from its price and count, and touches nothing else. What should it be?",
                null,
                ["static, because it only needs its parameters", "An instance method, so it can be overridden later", "static, because static methods run much faster", "An instance method, because every method should belong to an object"],
                0,
                "A pure method like this doesn't need an object. Static means callers don't have to make one just to use it."),
            new QuizQuestion(
                "A method lowers one monster's health. What should it be?",
                null,
                ["An instance method on Monster", "A static method on Monster that takes the monster", "A static method in a Combat helper class", "A const"],
                0,
                "It changes one object's data, so it belongs with that data. That also lets Health keep a private setter."),
            new QuizQuestion(
                "What's the main danger of a static field that changes?",
                null,
                ["It's shared by everything for the whole run, so separate games, saves or tests affect each other", "It's slower to read than an instance field", "It can't be private", "It's reset every time an object is created"],
                0,
                "There's only one of it. That's fine while there's truly one of the thing it describes, and a bug the moment there are two."),
            new QuizQuestion(
                "What is `ayla.Heal(30)` underneath?",
                null,
                ["A call to Heal that passes ayla as a hidden first argument, this, followed by 30", "A copy of Heal made just for ayla", "A static call with no object", "A call that looks Heal up by name while the program runs"],
                0,
                "Every instance method receives its object as argument 0. That's the only real difference from a static method."),
            new QuizQuestion(
                "Which kind of method can a derived class override?",
                null,
                ["Instance methods", "Static methods", "Both", "Neither"],
                0,
                "Overriding works through the object being called on. A static call has no object, so it's settled by the type name you wrote."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.4.c1", "The question that decides static or instance", "Does it need one particular object? If it reads or changes one object's data, instance. If it only uses its parameters, or is a fact about the whole class, static."),
            new RecapCard("2.5.4.c2", "Why prefer instance state to static state?", "Static state is shared by everything for the whole run: hidden coupling, only one ever, and tests that affect each other."),
            new RecapCard("2.5.4.c3", "A static method that takes an object and changes its data", "A smell. Make it an instance method of that object's class, so the behaviour lives with the data and the data can stay private."),
            new RecapCard("2.5.4.c4", "What is a pure method?", "One whose result depends only on its parameters, and which changes nothing else. Pure methods make good static methods."),
        ],
    };

    private static LessonContent SingletonsAndTheirProblems() => new()
    {
        LessonId = "2.5.5",
        Concept = """
            Some things in a game feel as if there should only ever be one: the settings, the save system, the game log. The **singleton** is a classic way to guarantee exactly one object of a class. It's a **design pattern**: a named, well-known solution to a problem that keeps coming up. It's also one of the most argued-about patterns there is.

            ```
            sealed class GameSettings
            {
                public static GameSettings Instance { get; } = new();

                private GameSettings()
                {
                }

                public int TextSpeed { get; set; } = 3;
            }
            ```

            Three pieces make it work:

            1. A **private constructor**, so no code outside the class can write `new GameSettings()`. Trying is **CS0122** (lesson 2.3.8).
            2. A **static property** holding the one object, created once when the class is set up.
            3. `sealed`, so no other class can inherit from it and make objects of its own kind (lesson 2.6.7).

            Anywhere in the program, `GameSettings.Instance.TextSpeed` reaches the same object.

            **An everyday analogy.** A town has one bell tower. Anyone can climb it and ring the bell, and everyone hears it. That's handy while it's the only bell in town. It's less handy when you can't tell who rang it, or when a second town wants a bell of its own.

            **Why people reach for it.** It's easy. Nothing has to be passed around: any method can reach `Instance`. And there really is only one object.

            **Its problems:**

            - **Hidden dependencies.** `Combat.Attack(hero, wolf)` might quietly use `GameLog.Instance` and `GameSettings.Instance`. Nothing in its parameters says so; you only find out by reading every line.
            - **Global state that changes.** Every part of the program can change the one object. When the text speed is suddenly wrong, any line in the game could be responsible.
            - **"Only one" stops being true.** One save slot becomes three. One party gains a practice arena beside the real game. A singleton can't become two without rewriting everything that uses `Instance`.
            - **Hard to test.** Every test shares the one object, and you can't hand a method a fake one for a test (unit 4.5), because it never asks for one.

            **The alternative: pass it in.** Create the one object at the start of the program, and hand it to whatever needs it through constructor parameters:

            ```
            var log = new GameLog();
            var combat = new Combat(log);
            ```

            There's still only one log. But now `Combat`'s constructor says out loud that it needs one, and a practice arena could be given a different log. The decision about how many there are moves out of the class and into the code that sets up the program. This is the simplest form of **dependency injection**, which unit 10.6 turns into a full tool.

            **When one shared object is fine.** When it holds no state that changes, like `StringComparer.Ordinal`, or when it's a gateway to something there truly is one of, like the system clock behind `TimeProvider.System` (lesson 1.17.7). Notice that neither holds your game's data.

            **The error to know:** **CS0122**: the constructor is inaccessible due to its protection level. The class doesn't want you making objects with `new`; use the way in it offers, such as `Instance` or a factory method.
            """,
        UnderTheHood = """
            **Made exactly once, even with threads.** In the version above, `= new()` is a static property initializer, so it runs as part of the type initializer (lesson 2.3.6). The runtime runs a type initializer only once, and holds a lock while it does. Even if several threads reach `Instance` at the same moment, only one object is ever made.

            **The lazy version.** Sometimes the object is expensive to build, so you only want to make it if something actually uses it:

            ```
            private static GameSettings? _instance;

            public static GameSettings Instance
            {
                get
                {
                    if (_instance is null)
                    {
                        _instance = new GameSettings();
                    }

                    return _instance;
                }
            }
            ```

            On one thread that's fine. With several threads, two could both see null and both make an object. .NET's `Lazy<T>` class solves that safely, but it needs generics (unit 2.14) and lambdas (unit 3.6), so it waits until then.

            **A private constructor isn't a wall.** Reflection (unit 13.5) can call private constructors, so determined code can still make a second object. The pattern protects against accidents, not intent.

            **It lives for the whole run.** The object is reachable from a static property's hidden field, so the garbage collector never collects it (lesson 2.1.9). Anything it refers to stays alive too.

            **Tests share it.** A test runner such as xUnit runs many tests inside one program. A singleton changed by one test is still changed when the next test starts, so the tests begin to depend on the order they happen to run in.

            **"Singleton" in dependency injection.** When you meet dependency injection containers (lesson 10.6.3), you'll register services with a "singleton" lifetime. That means the container makes one object and passes it to everyone who asks for one. It's the pass-it-in approach with the container doing the passing, and there's no static `Instance` anywhere.
            """,
        Examples =
        [
            new WorkedExample(
                "The classic singleton",
                """
                var first = GameSettings.Instance;
                var second = GameSettings.Instance;

                first.TextSpeed = 5;

                Console.WriteLine($"Same object: {first == second}");
                Console.WriteLine($"Text speed: {second.TextSpeed}");

                sealed class GameSettings
                {
                    public static GameSettings Instance { get; } = new();

                    private GameSettings()
                    {
                    }

                    public int TextSpeed { get; set; } = 3;
                }
                """,
                """
                This prints `Same object: True` and `Text speed: 5`.

                - `Instance` is created once, by its initializer, when `GameSettings` is first used.
                - `first` and `second` both read `Instance`, so they refer to the same object. For classes, `==` asks "the same object?" (lesson 2.1.7), and the answer is `True`.
                - The change made through `first` is seen through `second`, because there's only one object to change.

                Try adding `var third = new GameSettings();`. The private constructor stops it with CS0122, which is the whole point.
                """),
            new WorkedExample(
                "A hidden dependency",
                """
                GameLog.Instance.Write("You enter the cave");
                Combat.Attack("Ayla", "wolf", 12);

                GameLog.Instance.Muted = true;
                Combat.Attack("Ayla", "wolf", 9);
                GameLog.Instance.Muted = false;

                GameLog.Instance.Write("The wolf flees");
                Console.WriteLine($"Lines written: {GameLog.Instance.Lines}");

                sealed class GameLog
                {
                    public static GameLog Instance { get; } = new();

                    private GameLog()
                    {
                    }

                    public bool Muted { get; set; }
                    public int Lines { get; private set; }

                    public void Write(string text)
                    {
                        if (Muted)
                        {
                            return;
                        }

                        Lines++;
                        Console.WriteLine(text);
                    }
                }

                static class Combat
                {
                    public static void Attack(string attacker, string target, int damage)
                    {
                        GameLog.Instance.Write($"{attacker} hits the {target} for {damage}");
                    }
                }
                """,
                """
                This prints:

                ```
                You enter the cave
                Ayla hits the wolf for 12
                The wolf flees
                Lines written: 3
                ```

                The second attack happened, but it never reached the log. Look at `Combat.Attack`'s parameters: an attacker, a target and some damage. Nothing says it writes to a log, or that its output depends on a `Muted` setting that any line in the program can switch.

                In a program this size you can spot the cause. In a game with hundreds of files that all touch `GameLog.Instance`, the attack that "didn't happen" could take an afternoon to track down.
                """),
            new WorkedExample(
                "Pass it in instead",
                """
                var log = new GameLog();
                var combat = new Combat(log);

                log.Write("You enter the cave");
                combat.Attack("Ayla", "wolf", 12);
                Console.WriteLine($"Lines written: {log.Lines}");

                var practiceLog = new GameLog();
                var practice = new Combat(practiceLog);
                practice.Attack("Ayla", "training dummy", 5);
                Console.WriteLine($"Practice lines: {practiceLog.Lines}");

                class GameLog
                {
                    public int Lines { get; private set; }

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine(text);
                    }
                }

                class Combat
                {
                    private readonly GameLog _log;

                    public Combat(GameLog log)
                    {
                        _log = log;
                    }

                    public void Attack(string attacker, string target, int damage)
                    {
                        _log.Write($"{attacker} hits the {target} for {damage}");
                    }
                }
                """,
                """
                This prints:

                ```
                You enter the cave
                Ayla hits the wolf for 12
                Lines written: 2
                Ayla hits the training dummy for 5
                Practice lines: 1
                ```

                - `GameLog` is now an ordinary class. The top of the program decides how many to make.
                - `Combat` asks for a log in its constructor and keeps it in a private readonly field. Anyone reading `new Combat(log)` can see what it depends on.
                - The practice arena gets its own log, so practice swings don't count towards the real game's log. With a singleton, that wasn't possible.

                Try passing `log` to `practice` instead of `practiceLog`. Now practice swings land in the real game's log, and `Practice lines` shows 0. Sometimes that's what you want, and either way it's a choice made in plain sight, on one line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = Bank.Instance;
                var b = Bank.Instance;
                a.Deposit(40);
                b.Deposit(10);
                Console.WriteLine(a.Gold);

                sealed class Bank
                {
                    public static Bank Instance { get; } = new();

                    private Bank()
                    {
                    }

                    public int Gold { get; private set; }

                    public void Deposit(int gold) => Gold += gold;
                }
                """,
                "What does this print?",
                ["50", "40", "10", "Error CS0122: Bank's constructor is private"],
                0,
                "a and b are the same object, so both deposits land in one Gold. The private constructor is only called inside the class, which is allowed."),
            new PredictQuestion(
                """
                var settings = new GameSettings();

                sealed class GameSettings
                {
                    public static GameSettings Instance { get; } = new();

                    private GameSettings()
                    {
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0122: the constructor is inaccessible due to its protection level", "Nothing: it returns Instance", "Nothing: it creates a second GameSettings", "Error CS0712: cannot create an instance of the static class"],
                0,
                "The constructor is private, so only code inside GameSettings can use new. GameSettings isn't a static class, so it isn't CS0712."),
            new PredictQuestion(
                """
                var first = SaveSlot.Instance;
                first.HeroName = "Ayla";

                var second = SaveSlot.Instance;
                second.HeroName = "Bram";

                Console.WriteLine(first.HeroName);

                sealed class SaveSlot
                {
                    public static SaveSlot Instance { get; } = new();

                    private SaveSlot()
                    {
                    }

                    public string HeroName { get; set; } = "";
                }
                """,
                "What does this print?",
                ["Bram", "Ayla", "Ayla, then Bram", "An error, because Instance can only be read once"],
                0,
                "There's only one SaveSlot, so first and second are the same object. Setting Bram overwrote Ayla. A singleton can't hold two save slots."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "One calendar",
                Prompt = "Make `WorldCalendar` a singleton: add a private constructor and a static `Instance` property that holds the one calendar. The program should print `Day 3`.",
                StarterCode = """
                    WorldCalendar.Instance.Advance();
                    WorldCalendar.Instance.Advance();
                    Console.WriteLine($"Day {WorldCalendar.Instance.Day}");

                    sealed class WorldCalendar
                    {
                        // Add a static Instance property and a private constructor.

                        public int Day { get; private set; } = 1;

                        public void Advance()
                        {
                            Day++;
                        }
                    }
                    """,
                ExpectedOutput = "Day 3",
                MustContain = ["private WorldCalendar()", "static WorldCalendar Instance"],
                Hint = "public static WorldCalendar Instance { get; } = new(); makes the one calendar. The constructor can have an empty body.",
                Solution = """
                    WorldCalendar.Instance.Advance();
                    WorldCalendar.Instance.Advance();
                    Console.WriteLine($"Day {WorldCalendar.Instance.Day}");

                    sealed class WorldCalendar
                    {
                        public static WorldCalendar Instance { get; } = new();

                        private WorldCalendar()
                        {
                        }

                        public int Day { get; private set; } = 1;

                        public void Advance()
                        {
                            Day++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Use the one that exists",
                Prompt = "The compiler says **CS0122**: 'GameLog.GameLog()' is inaccessible due to its protection level. `GameLog` is a singleton, so use its one instance instead of making another. The program should print both lines and then `Lines written: 2`.",
                StarterCode = """
                    var log = new GameLog();
                    log.Write("The gate creaks open");
                    log.Write("A cold wind blows");
                    Console.WriteLine($"Lines written: {GameLog.Instance.Lines}");

                    sealed class GameLog
                    {
                        public static GameLog Instance { get; } = new();

                        private GameLog()
                        {
                        }

                        public int Lines { get; private set; }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }
                    """,
                ExpectedOutput = "The gate creaks open\nA cold wind blows\nLines written: 2",
                MustNotContain = ["new GameLog()"],
                Hint = "Only the first line needs to change. Where does the one GameLog live?",
                Solution = """
                    var log = GameLog.Instance;
                    log.Write("The gate creaks open");
                    log.Write("A cold wind blows");
                    Console.WriteLine($"Lines written: {GameLog.Instance.Lines}");

                    sealed class GameLog
                    {
                        public static GameLog Instance { get; } = new();

                        private GameLog()
                        {
                        }

                        public int Lines { get; private set; }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Lock the door",
                Prompt = "Someone made a second `Settings` with `new`, so the change went to the wrong object and the program prints `Text speed: 3`. Add a private constructor so that can't happen again, then fix the first line so the program prints `Text speed: 5`.",
                StarterCode = """
                    var settings = new Settings();
                    settings.TextSpeed = 5;
                    Console.WriteLine($"Text speed: {Settings.Instance.TextSpeed}");

                    sealed class Settings
                    {
                        public static Settings Instance { get; } = new();

                        public int TextSpeed { get; set; } = 3;
                    }
                    """,
                ExpectedOutput = "Text speed: 5",
                MustContain = ["private Settings()"],
                Hint = "With the constructor private, the first line stops compiling. That's the compiler pointing you at the line to fix.",
                Solution = """
                    var settings = Settings.Instance;
                    settings.TextSpeed = 5;
                    Console.WriteLine($"Text speed: {Settings.Instance.TextSpeed}");

                    sealed class Settings
                    {
                        public static Settings Instance { get; } = new();

                        private Settings()
                        {
                        }

                        public int TextSpeed { get; set; } = 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Two save slots",
                Prompt = "The game now has two save slots, but `SaveSlot` is a singleton, so both variables are the same object and the program prints `Bram, level 3` twice. Turn it into an ordinary class with no `Instance` and no private constructor, and create one slot per variable with `new`. It should print `Ayla, level 7` and then `Bram, level 3`.",
                StarterCode = """
                    var morning = SaveSlot.Instance;
                    morning.HeroName = "Ayla";
                    morning.Level = 7;

                    var evening = SaveSlot.Instance;
                    evening.HeroName = "Bram";
                    evening.Level = 3;

                    Console.WriteLine(morning.Describe());
                    Console.WriteLine(evening.Describe());

                    sealed class SaveSlot
                    {
                        public static SaveSlot Instance { get; } = new();

                        private SaveSlot()
                        {
                        }

                        public string HeroName { get; set; } = "";
                        public int Level { get; set; }

                        public string Describe() => $"{HeroName}, level {Level}";
                    }
                    """,
                ExpectedOutput = "Ayla, level 7\nBram, level 3",
                MustContain = ["new SaveSlot"],
                MustNotContain = ["Instance", "private SaveSlot()"],
                Hint = "Delete the Instance property and the private constructor; the class then gets a public parameterless constructor for free. An object initializer (lesson 2.3.5) can set both properties as each slot is made.",
                Solution = """
                    var morning = new SaveSlot { HeroName = "Ayla", Level = 7 };
                    var evening = new SaveSlot { HeroName = "Bram", Level = 3 };

                    Console.WriteLine(morning.Describe());
                    Console.WriteLine(evening.Describe());

                    sealed class SaveSlot
                    {
                        public string HeroName { get; set; } = "";
                        public int Level { get; set; }

                        public string Describe() => $"{HeroName}, level {Level}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Load it only once",
                Prompt = "Loading the bestiary is slow, so it should happen the first time `Instance` is used and never again. Right now `Instance` makes a new bestiary every time it's read. Use the `_instance` field so the program prints `The game starts`, `Loading the bestiary` once, and then `Entries: 42` twice.",
                StarterCode = """
                    Console.WriteLine("The game starts");
                    Console.WriteLine($"Entries: {Bestiary.Instance.Entries}");
                    Console.WriteLine($"Entries: {Bestiary.Instance.Entries}");

                    sealed class Bestiary
                    {
                        private static Bestiary? _instance;

                        private Bestiary()
                        {
                            Console.WriteLine("Loading the bestiary");
                            Entries = 42;
                        }

                        public int Entries { get; }

                        public static Bestiary Instance
                        {
                            get
                            {
                                return new Bestiary();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The game starts\nLoading the bestiary\nEntries: 42\nEntries: 42",
                MustContain = ["_instance"],
                Hint = "In the getter, create a bestiary and store it in _instance only if _instance is null. Then return _instance.",
                Solution = """
                    Console.WriteLine("The game starts");
                    Console.WriteLine($"Entries: {Bestiary.Instance.Entries}");
                    Console.WriteLine($"Entries: {Bestiary.Instance.Entries}");

                    sealed class Bestiary
                    {
                        private static Bestiary? _instance;

                        private Bestiary()
                        {
                            Console.WriteLine("Loading the bestiary");
                            Entries = 42;
                        }

                        public int Entries { get; }

                        public static Bestiary Instance
                        {
                            get
                            {
                                if (_instance is null)
                                {
                                    _instance = new Bestiary();
                                }

                                return _instance;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Pass the purse in",
                Prompt = """
                    `Shop` quietly uses `Purse.Instance`, so nothing tells you it spends your gold. Make the dependency visible:

                    - Make `Purse` an ordinary class: no `Instance`, no private constructor.
                    - Give `Shop` a constructor that takes a `Purse` and keeps it in a `private readonly Purse _purse` field, and spend from that.
                    - At the top, create `var purse = new Purse();` and pass it in with `new Shop(purse)`.

                    The output stays the same: the two purchases, then `Gold left: 13`.
                    """,
                StarterCode = """
                    var shop = new Shop();
                    shop.Buy("Torch", 2);
                    shop.Buy("Rope", 5);
                    Console.WriteLine($"Gold left: {Purse.Instance.Gold}");

                    sealed class Purse
                    {
                        public static Purse Instance { get; } = new();

                        private Purse()
                        {
                        }

                        public int Gold { get; private set; } = 20;

                        public void Spend(int gold) => Gold -= gold;
                    }

                    class Shop
                    {
                        public void Buy(string item, int price)
                        {
                            Purse.Instance.Spend(price);
                            Console.WriteLine($"Bought {item} for {price} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Bought Torch for 2 gold\nBought Rope for 5 gold\nGold left: 13",
                MustContain = ["private readonly Purse _purse", "new Shop(purse)"],
                MustNotContain = ["Instance"],
                Hint = "The constructor stores its parameter: _purse = purse; Buy then calls _purse.Spend(price). The last line reads purse.Gold.",
                Solution = """
                    var purse = new Purse();
                    var shop = new Shop(purse);
                    shop.Buy("Torch", 2);
                    shop.Buy("Rope", 5);
                    Console.WriteLine($"Gold left: {purse.Gold}");

                    sealed class Purse
                    {
                        public int Gold { get; private set; } = 20;

                        public void Spend(int gold) => Gold -= gold;
                    }

                    class Shop
                    {
                        private readonly Purse _purse;

                        public Shop(Purse purse)
                        {
                            _purse = purse;
                        }

                        public void Buy(string item, int price)
                        {
                            _purse.Spend(price);
                            Console.WriteLine($"Bought {item} for {price} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Say what you need",
                Prompt = "`Describe` secretly reads `Settings.Instance.ShowNumbers`, so its answer depends on something set far away. Give `Describe` a parameter instead, `Describe(bool showNumbers)`, delete the `Settings` class, and pass `true` or `false` at each call. The program still prints `Wolf: 28/40`, `Boar: 9/30`, `Wolf: steady` and `Boar: wounded`.",
                StarterCode = """
                    var wolf = new Monster("Wolf", 28, 40);
                    var boar = new Monster("Boar", 9, 30);

                    Settings.Instance.ShowNumbers = true;
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(boar.Describe());

                    Settings.Instance.ShowNumbers = false;
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(boar.Describe());

                    sealed class Settings
                    {
                        public static Settings Instance { get; } = new();

                        private Settings()
                        {
                        }

                        public bool ShowNumbers { get; set; }
                    }

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int MaxHealth { get; }

                        public Monster(string name, int health, int maxHealth)
                        {
                            Name = name;
                            Health = health;
                            MaxHealth = maxHealth;
                        }

                        public string Describe()
                        {
                            if (Settings.Instance.ShowNumbers)
                            {
                                return $"{Name}: {Health}/{MaxHealth}";
                            }

                            return Health * 2 >= MaxHealth ? $"{Name}: steady" : $"{Name}: wounded";
                        }
                    }
                    """,
                ExpectedOutput = "Wolf: 28/40\nBoar: 9/30\nWolf: steady\nBoar: wounded",
                MustContain = ["Describe(bool showNumbers)"],
                MustNotContain = ["Settings"],
                Hint = "Inside Describe, the if checks showNumbers. A named argument makes each call read clearly: wolf.Describe(showNumbers: true).",
                Solution = """
                    var wolf = new Monster("Wolf", 28, 40);
                    var boar = new Monster("Boar", 9, 30);

                    Console.WriteLine(wolf.Describe(showNumbers: true));
                    Console.WriteLine(boar.Describe(showNumbers: true));

                    Console.WriteLine(wolf.Describe(showNumbers: false));
                    Console.WriteLine(boar.Describe(showNumbers: false));

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int MaxHealth { get; }

                        public Monster(string name, int health, int maxHealth)
                        {
                            Name = name;
                            Health = health;
                            MaxHealth = maxHealth;
                        }

                        public string Describe(bool showNumbers)
                        {
                            if (showNumbers)
                            {
                                return $"{Name}: {Health}/{MaxHealth}";
                            }

                            return Health * 2 >= MaxHealth ? $"{Name}: steady" : $"{Name}: wounded";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A practice arena",
                Prompt = """
                    `Arena` counts kills in the `KillTally` singleton, so practice fights would count as real ones. Rebuild it:

                    - `KillTally` becomes an ordinary class with a public constructor and no `Instance`.
                    - `Arena` becomes an ordinary class whose constructor takes the `KillTally` to record into, kept in a `private readonly KillTally _tally` field. `Fight` becomes an instance method.
                    - At the top, make two tallies and two arenas, a real one and a practice one, and run: wolf, boar and rat in the real arena, and two training dummies in the practice arena, in this order: wolf, training dummy, boar, training dummy, rat.

                    The program should print:

                    ```
                    You defeat the wolf
                    You defeat the training dummy
                    You defeat the boar
                    You defeat the training dummy
                    You defeat the rat
                    Kills: 3
                    Practice kills: 2
                    ```
                    """,
                StarterCode = """
                    Arena.Fight("wolf");
                    Arena.Fight("boar");
                    Console.WriteLine($"Kills: {KillTally.Instance.Count}");

                    sealed class KillTally
                    {
                        public static KillTally Instance { get; } = new();

                        private KillTally()
                        {
                        }

                        public int Count { get; private set; }

                        public void Record() => Count++;
                    }

                    static class Arena
                    {
                        public static void Fight(string monster)
                        {
                            Console.WriteLine($"You defeat the {monster}");
                            KillTally.Instance.Record();
                        }
                    }
                    """,
                ExpectedOutput = "You defeat the wolf\nYou defeat the training dummy\nYou defeat the boar\nYou defeat the training dummy\nYou defeat the rat\nKills: 3\nPractice kills: 2",
                MustContain = ["private readonly KillTally _tally", "new Arena("],
                MustNotContain = ["Instance", "static class Arena"],
                Hint = "Create the tallies first, then pass each into an arena: new Arena(tally) and new Arena(practiceTally). Fight records into _tally. The last two lines read each tally's Count.",
                Solution = """
                    var tally = new KillTally();
                    var practiceTally = new KillTally();
                    var arena = new Arena(tally);
                    var practice = new Arena(practiceTally);

                    arena.Fight("wolf");
                    practice.Fight("training dummy");
                    arena.Fight("boar");
                    practice.Fight("training dummy");
                    arena.Fight("rat");

                    Console.WriteLine($"Kills: {tally.Count}");
                    Console.WriteLine($"Practice kills: {practiceTally.Count}");

                    sealed class KillTally
                    {
                        public int Count { get; private set; }

                        public void Record() => Count++;
                    }

                    class Arena
                    {
                        private readonly KillTally _tally;

                        public Arena(KillTally tally)
                        {
                            _tally = tally;
                        }

                        public void Fight(string monster)
                        {
                            Console.WriteLine($"You defeat the {monster}");
                            _tally.Record();
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.5.d1",
                Prompt = "This should print `Atlases created: 1` and `Same atlas: True`. Instead a new atlas appears every time `Instance` is read.",
                BrokenCode = """
                    var first = Atlas.Instance;
                    var second = Atlas.Instance;
                    Console.WriteLine($"Atlases created: {Atlas.Created}");
                    Console.WriteLine($"Same atlas: {first == second}");

                    sealed class Atlas
                    {
                        public static int Created { get; private set; }

                        public static Atlas Instance => new();

                        private Atlas()
                        {
                            Created++;
                        }
                    }
                    """,
                ExpectedOutput = "Atlases created: 1\nSame atlas: True",
                Hint = "Look closely at how Instance is declared. => runs its expression every time the property is read. A property with { get; } and an initializer runs it once.",
                Solution = """
                    var first = Atlas.Instance;
                    var second = Atlas.Instance;
                    Console.WriteLine($"Atlases created: {Atlas.Created}");
                    Console.WriteLine($"Same atlas: {first == second}");

                    sealed class Atlas
                    {
                        public static int Created { get; private set; }

                        public static Atlas Instance { get; } = new();

                        private Atlas()
                        {
                            Created++;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.5.d2",
                Prompt = "This should print `The bestiary opens at page 1`, but it says page 0. Every value in the code looks right.",
                BrokenCode = """
                    Console.WriteLine($"The bestiary opens at page {Bestiary.Instance.FirstPage}");

                    sealed class Bestiary
                    {
                        public static Bestiary Instance { get; } = new();

                        private static readonly int StartPage = 1;

                        private Bestiary()
                        {
                            FirstPage = StartPage;
                        }

                        public int FirstPage { get; }
                    }
                    """,
                ExpectedOutput = "The bestiary opens at page 1",
                Hint = "Static initializers run from top to bottom (lesson 2.3.6). When Instance's new() runs the constructor, has StartPage been given its value yet?",
                Solution = """
                    Console.WriteLine($"The bestiary opens at page {Bestiary.Instance.FirstPage}");

                    sealed class Bestiary
                    {
                        private const int StartPage = 1;

                        public static Bestiary Instance { get; } = new();

                        private Bestiary()
                        {
                            FirstPage = StartPage;
                        }

                        public int FirstPage { get; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which two pieces make a class a singleton?",
                null,
                ["A private constructor and a static property holding the one instance", "A static class and a const", "A public constructor and a static counter", "A sealed class and a readonly field"],
                0,
                "The private constructor stops anyone else using new, and the static property gives everyone the same object. sealed adds a third guard against derived classes."),
            new QuizQuestion(
                "What's the biggest problem with singletons?",
                null,
                ["Any code can reach and change them without saying so, which hides dependencies and makes testing hard", "They're slow to create", "They use more memory than other objects", "C# doesn't support them properly"],
                0,
                "The convenience of reaching Instance from anywhere is also the problem: nothing in a method's signature shows it depends on the singleton."),
            new QuizQuestion(
                "What's the usual alternative to a singleton?",
                null,
                ["Create one object at the start and pass it to whatever needs it, through constructor parameters", "Make every member of the class static", "Create a new object each time one is needed", "Use a global variable instead"],
                0,
                "There's still one object, but each class says what it needs, and different parts of the program can be given different objects. That's dependency injection."),
            new QuizQuestion(
                "What does `public static Settings Instance => new();` do?",
                null,
                ["Creates a new Settings every time Instance is read", "Creates one Settings and returns it every time", "Doesn't compile", "Returns null until Settings is created"],
                0,
                "=> is an expression body: it runs each time the property is read. { get; } = new(); runs its initializer once."),
            new QuizQuestion(
                "Why is `public static Settings Instance { get; } = new();` safe even with several threads?",
                null,
                ["Its initializer runs in the type initializer, which the runtime runs only once, under a lock", "Properties are always thread-safe", "new is thread-safe", "It isn't: two threads could each make one"],
                0,
                "The runtime guarantees a type initializer runs once. The hand-written lazy version with an if is the one that two threads can break."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.5.c1", "What is a singleton?", "A class with exactly one object: a private constructor, a static Instance property holding the object, and usually sealed."),
            new RecapCard("2.5.5.c2", "Why are singletons risky?", "Hidden dependencies, global state anyone can change, 'only one' that later stops being true, and tests that share the one object."),
            new RecapCard("2.5.5.c3", "What's the alternative to a singleton?", "Create one object at the start and pass it in through constructor parameters. Each class says what it needs, and how many there are is decided in one place."),
            new RecapCard("2.5.5.c4", "Instance => new() or Instance { get; } = new()?", "=> new() makes a new object on every read. { get; } = new() makes one, once, when the class is set up."),
        ],
    };

    private static LessonContent UsingStatic() => new()
    {
        LessonId = "2.5.6",
        Concept = """
            In lesson 1.18.4 you met `using static System.Math;`, which let you write `Max(3, 9)` instead of `Math.Max(3, 9)`. Now that you write static members of your own, it's worth knowing exactly what it does, and when it helps or hurts.

            A **using static directive** names a type, and brings that type's static members into view for the whole file:

            ```
            using static Formulas;

            Console.WriteLine(MaxHealth(5, 12));
            ```

            Here `MaxHealth` means `Formulas.MaxHealth`, without the prefix.

            **An everyday analogy.** Inside your own guild hall, you just say "the treasurer" and everyone knows who you mean. Out in a city with ten guilds, you'd say "the Ironbound Guild's treasurer". `using static` declares which hall you're standing in: short names now mean that guild's people. It saves time, as long as nobody's left guessing which treasurer you meant.

            **What it brings in:**

            - Static methods, properties and fields, and constants.
            - **Enum members.** `using static Rarity;` lets you write `Rare` instead of `Rarity.Rare`, which tidies up tables and switches.
            - Nested types, which you'll meet in lesson 2.12.4.

            **What it doesn't bring in:** instance members. They belong to an object, and a bare name gives no object to call them on. You still write `ayla.Describe()`.

            **It works on any type.** The type doesn't have to be a static class. `using static Hero;` brings in `Hero.MaxLevel` and `Hero.Create(...)`, and leaves `Hero`'s instance members alone.

            **The rules:**

            - It goes at the top of the file with the other using directives, and it covers that one file. `global using static` (lesson 1.18.6) covers every file in the project.
            - It needs the word `static`. `using System.Math;` is **CS0138**: a using namespace directive can only be applied to namespaces, and `Math` is a type, not a namespace.
            - **Closer names win.** Local variables, parameters and the members of the class you're writing in are found first. Only when nothing closer matches does the compiler look at what `using static` brought in. Inside a class with its own `Round` method, `Round(...)` means that one.
            - **Ties are errors.** Bring in two types that both have `Restore(int)`, and `Restore(5)` is **CS0121**: the call is ambiguous. Write the type name on that call to settle it. If the two methods take different parameter types, the compiler simply picks the one that fits best, as it does with any overloads.

            **When to use it:**

            - Maths-heavy code, where `Sqrt(Pow(dx, 2) + Pow(dy, 2))` reads like the formula it is.
            - Enum members in tables and switches, where the enum's name would otherwise repeat on every line.
            - A small set of your own helpers that one file uses constantly.

            **When not to:** when the bare name doesn't explain itself. `Create("Ayla")` hides what's being created; `Hero.Create("Ayla")` doesn't. If a reader would have to hunt for where a name came from, keep the type name.

            **The errors to know:** **CS0138** (the word `static` is missing) and **CS0121** (two imported methods match equally well).
            """,
        UnderTheHood = """
            **Compile time only.** Like every using directive (lesson 1.18.5), `using static` exists only while compiling. When the compiler binds `Max(3, 9)`, it finds `Math.Max` and records a call to it. The IL is identical to what `Math.Max(3, 9)` produces, so it costs nothing, and nothing at run time knows the directive was there.

            **How a bare name is looked up.** The compiler searches outwards and stops at the first place where it finds the name:

            1. Local variables and parameters, from the innermost block outwards.
            2. Members of the type you're inside, then of any type around it.
            3. Each namespace level, from the innermost out to the global namespace: first the types declared there, then the names brought in by that level's using directives, `using static` included.

            That's why a class's own `Round` beats `Math.Round` inside that class: the search stops at step 2. Top-level statements live inside a class the compiler generates for you, which has no members of its own to clash with, so at the top level the imports are usually what you get.

            **Methods gather, other names clash.** When two `using static` types both supply methods with the same name, the compiler gathers them all into one group and runs ordinary overload resolution, exactly as for overloads in a single class (lesson 1.13.2). It only fails when two are equally good, which is CS0121. Two imported fields or constants with the same name can't be gathered like that, so using that bare name is an error.

            **Enum members are constants.** Each member of an enum is compiled as a constant static field of the enum type. That's why `using static` can bring them in, and why `Rare` still works as a `case` label or a switch pattern after `using static Rarity;`.
            """,
        Examples =
        [
            new WorkedExample(
                "Your own helpers, without the prefix",
                """
                using static Formulas;

                Console.WriteLine($"Level 1: {MaxHealth(1, 10)} HP");
                Console.WriteLine($"Level 5: {MaxHealth(5, 12)} HP");
                Console.WriteLine($"Rare staff budget: {ItemBudget(15, 1.8, 1.6):F0}");

                static class Formulas
                {
                    public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                    public static double ItemBudget(int level, double rarity, double slotWeight) => level * rarity * slotWeight;
                }
                """,
                """
                This prints `Level 1: 164 HP`, `Level 5: 240 HP` and `Rare staff budget: 43`.

                - `using static Formulas;` names a class declared further down this same file. Using directives can name your own types, not only .NET's.
                - From then on, `MaxHealth` and `ItemBudget` work on their own anywhere in the file.
                - The compiled program is exactly the same as if every call said `Formulas.`.

                Try deleting the first line: every call now fails with CS0103, the name does not exist in the current context, until you put `Formulas.` back in front.
                """),
            new WorkedExample(
                "Enum members on their own",
                """
                using static Rarity;

                Rarity[] drops = [Common, Uncommon, Common, Rare];
                foreach (Rarity drop in drops)
                {
                    Console.WriteLine($"{drop} x{BudgetMultiplier(drop):0.00}");
                }

                double BudgetMultiplier(Rarity rarity) => rarity switch
                {
                    Common => 1.0,
                    Uncommon => 1.35,
                    Rare => 1.8,
                    Epic => 2.4,
                    Legendary => 3.2,
                    _ => 1.0,
                };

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
                This prints:

                ```
                Common x1.00
                Uncommon x1.35
                Common x1.00
                Rare x1.80
                ```

                - `using static Rarity;` brings the enum's members into view, so the array and the switch say `Common` and `Rare` rather than `Rarity.Common` and `Rarity.Rare`. The table of multipliers reads like the table in a design document.
                - The type name `Rarity` itself is still written where a type is needed: the array, the loop variable and the parameter.
                - The last arm, `_`, covers numbers that aren't named members, such as `(Rarity)9`, which an enum variable can still hold.

                The multipliers are Emberfall's item budget multipliers, from Common at 1.0 to Legendary at 3.2.
                """),
            new WorkedExample(
                "Closer names win",
                """
                using static System.Math;

                Console.WriteLine(Round(2.5));
                Console.WriteLine(Combat.Describe(3));

                static class Combat
                {
                    public static string Describe(int number) => Round(number);

                    private static string Round(int number) => $"Round {number}";
                }
                """,
                """
                This prints `2` and then `Round 3`.

                - At the top level, `Round(2.5)` finds nothing closer, so it's `Math.Round`. Halfway values round to the even neighbour by default (lesson 1.10.8), so 2.5 becomes 2.
                - Inside `Combat`, the compiler finds `Combat`'s own `Round` first, a round of combat, and stops looking. `Math.Round` is never considered there.

                Two meanings of one word, each settled by where it's used. That's correct, but it's also a warning: if you're ever surprised by which method a bare name calls, check for a closer one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using static System.Math;

                Console.WriteLine(Clamp(150, 0, 100));
                """,
                "What does this print?",
                ["100", "150", "0", "Error CS0103: Clamp doesn't exist"],
                0,
                "using static System.Math brings Math.Clamp into view. Clamp keeps 150 between 0 and 100, so it gives 100."),
            new PredictQuestion(
                """
                using static Healing;
                using static Repairs;

                Console.WriteLine(Restore(10));

                static class Healing
                {
                    public static string Restore(int amount) => $"+{amount} health";
                }

                static class Repairs
                {
                    public static string Restore(int amount) => $"+{amount} durability";
                }
                """,
                "What happens?",
                ["Error CS0121: the call is ambiguous", "It prints +10 health, because Healing comes first", "It prints +10 durability, because Repairs comes last", "It prints both lines"],
                0,
                "Both Restore methods take an int, so neither fits better than the other. The order of the using directives doesn't matter."),
            new PredictQuestion(
                """
                using static System.Math;

                Console.WriteLine(Combat.Next(1));

                static class Combat
                {
                    public static string Next(int round) => Round(round + 1);

                    private static string Round(int number) => $"Round {number}";
                }
                """,
                "What does this print?",
                ["Round 2", "2", "Error CS0121: the call is ambiguous", "Round 1"],
                0,
                "Inside Combat, its own Round is found before anything using static brought in, so Math.Round is never considered. 1 + 1 is 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Read it like a formula",
                Prompt = "Add `using static System.Math;` at the top, and remove every `Math.` so `Distance` reads like the formula it is. The program still prints `To the well: 5 leagues` and `To the ruins: 3.6 leagues`.",
                StarterCode = """
                    Console.WriteLine($"To the well: {Distance(3, 4)} leagues");
                    Console.WriteLine($"To the ruins: {Distance(2, 3)} leagues");

                    double Distance(int dx, int dy) => Math.Round(Math.Sqrt(Math.Pow(dx, 2) + Math.Pow(dy, 2)), 1);
                    """,
                ExpectedOutput = "To the well: 5 leagues\nTo the ruins: 3.6 leagues",
                MustContain = ["using static System.Math;"],
                MustNotContain = ["Math."],
                Hint = "The using directive goes on the very first line. After it, Round, Sqrt and Pow work on their own.",
                Solution = """
                    using static System.Math;

                    Console.WriteLine($"To the well: {Distance(3, 4)} leagues");
                    Console.WriteLine($"To the ruins: {Distance(2, 3)} leagues");

                    double Distance(int dx, int dy) => Round(Sqrt(Pow(dx, 2) + Pow(dy, 2)), 1);
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Import your own class",
                Prompt = "Add `using static Formulas;` and remove every `Formulas.` from the calls. The program still prints `Level 2: 178 HP`, `Hit chance: 85%` and `Blocked: 10`.",
                StarterCode = """
                    Console.WriteLine($"Level 2: {Formulas.MaxHealth(2, 10)} HP");
                    Console.WriteLine($"Hit chance: {Formulas.HitChance(6, 4)}%");
                    Console.WriteLine($"Blocked: {Formulas.Blocked(40, 25)}");

                    static class Formulas
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int HitChance(int attackerLevel, int defenderLevel) =>
                            Math.Clamp(75 + (attackerLevel - defenderLevel) * 5, 5, 95);

                        public static int Blocked(int damage, int armourPercent) => damage * armourPercent / 100;
                    }
                    """,
                ExpectedOutput = "Level 2: 178 HP\nHit chance: 85%\nBlocked: 10",
                MustContain = ["using static Formulas;"],
                MustNotContain = ["Formulas."],
                Hint = "using static works with your own classes too, even one declared further down the same file. It goes on the first line.",
                Solution = """
                    using static Formulas;

                    Console.WriteLine($"Level 2: {MaxHealth(2, 10)} HP");
                    Console.WriteLine($"Hit chance: {HitChance(6, 4)}%");
                    Console.WriteLine($"Blocked: {Blocked(40, 25)}");

                    static class Formulas
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int HitChance(int attackerLevel, int defenderLevel) =>
                            Math.Clamp(75 + (attackerLevel - defenderLevel) * 5, 5, 95);

                        public static int Blocked(int damage, int armourPercent) => damage * armourPercent / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Weather without the prefix",
                Prompt = "`Weather.` is repeated on almost every line. Add `using static Weather;` and remove every `Weather.` prefix. The output stays the same five lines, starting with `Clear: travel takes 6 hours`.",
                StarterCode = """
                    Weather[] week = [Weather.Clear, Weather.Rain, Weather.Fog, Weather.Clear, Weather.Storm];
                    foreach (Weather day in week)
                    {
                        Console.WriteLine($"{day}: travel takes {TravelHours(day)} hours");
                    }

                    int TravelHours(Weather weather) => weather switch
                    {
                        Weather.Clear => 6,
                        Weather.Rain => 8,
                        Weather.Fog => 9,
                        Weather.Storm => 12,
                        _ => 6,
                    };

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Fog,
                        Storm,
                    }
                    """,
                ExpectedOutput = "Clear: travel takes 6 hours\nRain: travel takes 8 hours\nFog: travel takes 9 hours\nClear: travel takes 6 hours\nStorm: travel takes 12 hours",
                MustContain = ["using static Weather;"],
                MustNotContain = ["Weather."],
                Hint = "Enum members are constants, so using static brings them in. Keep Weather where it names the type: the array, the loop variable and the parameter.",
                Solution = """
                    using static Weather;

                    Weather[] week = [Clear, Rain, Fog, Clear, Storm];
                    foreach (Weather day in week)
                    {
                        Console.WriteLine($"{day}: travel takes {TravelHours(day)} hours");
                    }

                    int TravelHours(Weather weather) => weather switch
                    {
                        Clear => 6,
                        Rain => 8,
                        Fog => 9,
                        Storm => 12,
                        _ => 6,
                    };

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Fog,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A type, not a namespace",
                Prompt = "The compiler says **CS0138**: a 'using namespace' directive can only be applied to namespaces, and `Math` is a type, not a namespace. It even suggests the fix: a 'using static' directive. Fix the first line so the program prints `30` and `7`.",
                StarterCode = """
                    using System.Math;

                    Console.WriteLine(Max(12, 30));
                    Console.WriteLine(Abs(-7));
                    """,
                ExpectedOutput = "30\n7",
                MustContain = ["using static System.Math;"],
                Hint = "The error message tells you the missing word.",
                Solution = """
                    using static System.Math;

                    Console.WriteLine(Max(12, 30));
                    Console.WriteLine(Abs(-7));
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e5",
                Tier = ExerciseTier.Core,
                Title = "Instance members stay out",
                Prompt = "`using static Hero;` brings in `MaxLevel` and `Create`, because they're static. `Describe` belongs to one hero, so it isn't brought in, and the last line doesn't compile. Call it on Ayla, so the program prints `Level cap: 60` and `Ayla, level 1 of 60`.",
                StarterCode = """
                    using static Hero;

                    var ayla = Create("Ayla");
                    Console.WriteLine($"Level cap: {MaxLevel}");
                    Console.WriteLine(Describe());

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }
                        public int Level { get; } = 1;

                        private Hero(string name)
                        {
                            Name = name;
                        }

                        public static Hero Create(string name) => new(name);

                        public string Describe() => $"{Name}, level {Level} of {MaxLevel}";
                    }
                    """,
                ExpectedOutput = "Level cap: 60\nAyla, level 1 of 60",
                MustContain = ["using static Hero;", "ayla.Describe()"],
                Hint = "Which hero should describe itself? Put that object in front of the call.",
                Solution = """
                    using static Hero;

                    var ayla = Create("Ayla");
                    Console.WriteLine($"Level cap: {MaxLevel}");
                    Console.WriteLine(ayla.Describe());

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }
                        public int Level { get; } = 1;

                        private Hero(string name)
                        {
                            Name = name;
                        }

                        public static Hero Create(string name) => new(name);

                        public string Describe() => $"{Name}, level {Level} of {MaxLevel}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Settle the tie",
                Prompt = """
                    Both classes have a `Restore(int)` method, so the two `Restore` calls are ambiguous: **CS0121**. The first should heal and the second should repair. Keep both `using static` lines, and write the class name on those two calls only, so the program prints:

                    ```
                    Bandage: +15 health
                    Whetstone: +3 sharpness
                    Rest: +20 health
                    Mend: +5 durability
                    ```
                    """,
                StarterCode = """
                    using static Healing;
                    using static Repairs;

                    Console.WriteLine(Bandage(15));
                    Console.WriteLine(Whetstone(3));
                    Console.WriteLine(Restore(20));
                    Console.WriteLine(Restore(5));

                    static class Healing
                    {
                        public static string Bandage(int amount) => $"Bandage: +{amount} health";

                        public static string Restore(int amount) => $"Rest: +{amount} health";
                    }

                    static class Repairs
                    {
                        public static string Whetstone(int amount) => $"Whetstone: +{amount} sharpness";

                        public static string Restore(int amount) => $"Mend: +{amount} durability";
                    }
                    """,
                ExpectedOutput = "Bandage: +15 health\nWhetstone: +3 sharpness\nRest: +20 health\nMend: +5 durability",
                MustContain = ["using static Healing;", "using static Repairs;", "Healing.Restore(20)", "Repairs.Restore(5)", "Bandage(15)", "Whetstone(3)"],
                MustNotContain = ["Healing.Bandage", "Repairs.Whetstone"],
                Hint = "Bandage and Whetstone each exist in only one class, so they can stay bare. A type name in front of a call always wins over the imports.",
                Solution = """
                    using static Healing;
                    using static Repairs;

                    Console.WriteLine(Bandage(15));
                    Console.WriteLine(Whetstone(3));
                    Console.WriteLine(Healing.Restore(20));
                    Console.WriteLine(Repairs.Restore(5));

                    static class Healing
                    {
                        public static string Bandage(int amount) => $"Bandage: +{amount} health";

                        public static string Restore(int amount) => $"Rest: +{amount} health";
                    }

                    static class Repairs
                    {
                        public static string Whetstone(int amount) => $"Whetstone: +{amount} sharpness";

                        public static string Restore(int amount) => $"Mend: +{amount} durability";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A compass",
                Prompt = """
                    The program already imports `Direction` and `Compass`. Write `static class Compass` with two methods:

                    - `Opposite(Direction facing)` returns the opposite direction.
                    - `TurnRight(Direction facing)` returns the direction a quarter turn clockwise.

                    The directions go clockwise, North, East, South, West, so their numbers are 0 to 3. The program should print `South`, `West` and `North`.
                    """,
                StarterCode = """
                    using static Direction;
                    using static Compass;

                    Console.WriteLine(Opposite(North));
                    Console.WriteLine(Opposite(East));
                    Console.WriteLine(TurnRight(West));

                    // Add the Compass class here.

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
                ExpectedOutput = "South\nWest\nNorth",
                MustContain = ["static class Compass", "static Direction Opposite(Direction facing)", "static Direction TurnRight(Direction facing)"],
                Hint = "Convert the direction to an int, add 2 for the opposite or 1 for a right turn, wrap around with % 4, and convert back: (Direction)(((int)facing + 2) % 4).",
                Solution = """
                    using static Direction;
                    using static Compass;

                    Console.WriteLine(Opposite(North));
                    Console.WriteLine(Opposite(East));
                    Console.WriteLine(TurnRight(West));

                    static class Compass
                    {
                        private const int Directions = 4;

                        public static Direction Opposite(Direction facing) => Turn(facing, 2);

                        public static Direction TurnRight(Direction facing) => Turn(facing, 1);

                        private static Direction Turn(Direction facing, int quarterTurns) =>
                            (Direction)(((int)facing + quarterTurns) % Directions);
                    }

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Combat formulas, imported",
                Prompt = """
                    Write `static class Combat` with two methods:

                    - `HitChance(int attackerLevel, int defenderLevel)`: 75, plus 5 for each level the attacker is above the defender (or minus 5 for each level below), kept between 5 and 95.
                    - `Damage(int hit, int armour)`: the hit minus the armour, but never less than 1.

                    Use `Clamp` and `Max` without writing `Math.` anywhere, and let the top-level code call `HitChance` and `Damage` without writing `Combat.`. The program should print:

                    ```
                    Even fight: 75% to hit
                    Three levels up: 60% to hit
                    Far beneath you: 95% to hit
                    34 against 14 armour: 20 damage
                    5 against 14 armour: 1 damage
                    ```
                    """,
                StarterCode = """
                    // Add the using static directives here.

                    Console.WriteLine($"Even fight: {HitChance(10, 10)}% to hit");
                    Console.WriteLine($"Three levels up: {HitChance(10, 13)}% to hit");
                    Console.WriteLine($"Far beneath you: {HitChance(30, 5)}% to hit");
                    Console.WriteLine($"34 against 14 armour: {Damage(34, 14)} damage");
                    Console.WriteLine($"5 against 14 armour: {Damage(5, 14)} damage");

                    // Add the Combat class here.
                    """,
                ExpectedOutput = "Even fight: 75% to hit\nThree levels up: 60% to hit\nFar beneath you: 95% to hit\n34 against 14 armour: 20 damage\n5 against 14 armour: 1 damage",
                MustContain = ["using static System.Math;", "using static Combat;", "static class Combat", "Clamp(", "Max("],
                MustNotContain = ["Math.", "Combat.", "75%", "60%", "95%"],
                Hint = "Two using static lines go at the top: one for System.Math and one for your own class. A using directive covers the whole file, so Combat's methods can use Clamp and Max too. Give 75 and 5 names with const.",
                Solution = """
                    using static System.Math;
                    using static Combat;

                    Console.WriteLine($"Even fight: {HitChance(10, 10)}% to hit");
                    Console.WriteLine($"Three levels up: {HitChance(10, 13)}% to hit");
                    Console.WriteLine($"Far beneath you: {HitChance(30, 5)}% to hit");
                    Console.WriteLine($"34 against 14 armour: {Damage(34, 14)} damage");
                    Console.WriteLine($"5 against 14 armour: {Damage(5, 14)} damage");

                    static class Combat
                    {
                        private const int EvenChance = 75;
                        private const int ChancePerLevel = 5;
                        private const int MinChance = 5;
                        private const int MaxChance = 95;

                        public static int HitChance(int attackerLevel, int defenderLevel) =>
                            Clamp(EvenChance + (attackerLevel - defenderLevel) * ChancePerLevel, MinChance, MaxChance);

                        public static int Damage(int hit, int armour) => Max(1, hit - armour);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.6.d1",
                Prompt = "This should sort the drops into `Salvage` and keepers. The compiler says **CS0138**: A 'using namespace' directive can only be applied to namespaces; 'Rarity' is a type not a namespace. Consider a 'using static' directive instead.",
                BrokenCode = """
                    using Rarity;

                    Rarity[] drops = [Common, Rare, Common, Epic];
                    foreach (Rarity drop in drops)
                    {
                        Console.WriteLine(drop == Common ? "Salvage" : $"Keep the {drop} item");
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Salvage\nKeep the Rare item\nSalvage\nKeep the Epic item",
                Hint = "Rarity is a type, not a namespace. One word turns the directive into the kind that brings in a type's members.",
                Solution = """
                    using static Rarity;

                    Rarity[] drops = [Common, Rare, Common, Epic];
                    foreach (Rarity drop in drops)
                    {
                        Console.WriteLine(drop == Common ? "Salvage" : $"Keep the {drop} item");
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.6.d2",
                Prompt = "Tonight the party camps out, so this should print `A room costs 1 gold` and then `You sleep 8 hours under the stars`. The compiler says **CS0121**: the call is ambiguous between `Inn.Rest(int)` and `Camp.Rest(int)`.",
                BrokenCode = """
                    using static Inn;
                    using static Camp;

                    Console.WriteLine($"A room costs {RoomPrice} gold");
                    Console.WriteLine(Rest(8));

                    static class Inn
                    {
                        public const int RoomPrice = 1;

                        public static string Rest(int hours) => $"You sleep {hours} hours in a warm bed";
                    }

                    static class Camp
                    {
                        public static string Rest(int hours) => $"You sleep {hours} hours under the stars";
                    }
                    """,
                ExpectedOutput = "A room costs 1 gold\nYou sleep 8 hours under the stars",
                Hint = "Both classes offer Rest(int), and the compiler won't guess. Say which one you mean on that call.",
                Solution = """
                    using static Inn;
                    using static Camp;

                    Console.WriteLine($"A room costs {RoomPrice} gold");
                    Console.WriteLine(Camp.Rest(8));

                    static class Inn
                    {
                        public const int RoomPrice = 1;

                        public static string Rest(int hours) => $"You sleep {hours} hours in a warm bed";
                    }

                    static class Camp
                    {
                        public static string Rest(int hours) => $"You sleep {hours} hours under the stars";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `using static Formulas;` do?",
                null,
                ["Lets the file use Formulas' static members without writing Formulas. in front", "Makes every member of Formulas static", "Creates a Formulas object for the file to use", "Copies Formulas' code into the file"],
                0,
                "It's a compile-time shortcut for names. The compiled program is the same as if every call said Formulas."),
            new QuizQuestion(
                "A file imports two classes with `using static`, and both have `Restore(int)`. What happens at `Restore(5)`?",
                null,
                ["Error CS0121: the call is ambiguous", "The first using directive wins", "The last using directive wins", "Both methods run"],
                0,
                "Neither fits better than the other, and the order of the directives doesn't matter. Write the class name on the call to settle it."),
            new QuizQuestion(
                "A file has `using static System.Math;`. Inside a class that declares its own `Max(int, int)`, what does `Max(1, 2)` call?",
                null,
                ["The class's own Max", "Math.Max", "It's ambiguous: error CS0121", "Whichever was declared first"],
                0,
                "Members of the class you're in are found before anything a using directive brings in, and the search stops there."),
            new QuizQuestion(
                "Which of these does `using static Hero;` bring into view?",
                null,
                ["Hero's static methods and constants", "Hero's instance methods", "Hero's private fields from outside the class", "Every Hero object that's been created"],
                0,
                "Only static members (and nested types) come in. Instance members still need an object, and access rules still apply."),
            new QuizQuestion(
                "Why is `using System.Math;` an error?",
                null,
                ["Math is a type, so it needs using static (CS0138)", "System.Math doesn't exist", "Using directives can't name System", "It must come after the other usings"],
                0,
                "A plain using names a namespace. Naming a type needs the word static."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.6.c1", "What does using static do?", "It names a type and brings its static members, constants, enum members and nested types into view for the file, so they can be used without the type name."),
            new RecapCard("2.5.6.c2", "Can using static bring in an enum's members?", "Yes. After using static Rarity; you can write Rare instead of Rarity.Rare, even as a case label or switch pattern."),
            new RecapCard("2.5.6.c3", "What wins when names clash with using static?", "Closer names: locals, parameters and the class's own members come first. Two imported methods that match equally well are CS0121."),
            new RecapCard("2.5.6.c4", "When should you avoid using static?", "When the bare name doesn't explain itself, like Create(...). If a reader would have to hunt for where a name comes from, keep the type name."),
        ],
    };
}
