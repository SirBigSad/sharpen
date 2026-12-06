namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.13, Methods in depth: keeping methods in a static class, overloading, ref and out parameters, params and in,
/// local functions, and how long variables live. It builds on unit 1.7, for someone who has so far written methods only
/// at the bottom of a file.
/// </summary>
internal static class Unit_1_13
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        KeepingMethodsInAClass(),
        Overloading(),
        RefParameters(),
        OutParameters(),
        InAndParams(),
        LocalFunctions(),
        ScopeAndLifetime(),
        ProjectAdventurersToolkit(),
    ];

    private static LessonContent KeepingMethodsInAClass() => new()
    {
        LessonId = "1.13.1",
        Concept = """
            Your programs are growing. The training yard in unit 1.7 had eight methods, and a real game has hundreds: some for fighting, some for the shop, some for the inn. Piled together at the bottom of one file, they're hard to find, and nothing says which ones belong together.

            C# lets you group methods in a **class**: a named container for code. You've used classes since your first program. `Console` is a class that holds WriteLine, ReadLine and the rest, and `Math` is a class that holds Max, Min and Round. `Console.WriteLine` means "the WriteLine method in the Console class". Now you'll make classes of your own.

            Think of a workshop wall of labelled drawers. Everything for fighting goes in the drawer marked Combat, and everything for the inn in the one marked Inn. When you need a tool, the label tells you where to look.

            **A method in a class:**

            ```
            int damage = Combat.CriticalDamage(7);
            Console.WriteLine($"Critical hit: {damage} damage!");

            static class Combat
            {
                public static int CriticalDamage(int baseDamage)
                {
                    return baseDamage * 2;
                }
            }
            ```

            ```text
            Critical hit: 14 damage!
            ```

            **The class, piece by piece:**

            - `class Combat` makes a class called Combat. Name a class after what its methods are for, and start each word with a capital letter, as Console and Math do.
            - `static` in front of `class` makes it a static class: a holder for methods that you use through its name. That's the only kind of class Part 1 needs. Part 2 shows classes that describe whole new kinds of object, such as a hero with her own name and health.
            - The braces after the name hold everything in the class. Its methods go inside, indented one step.

            **The method, piece by piece.** It's the method from lesson 1.7.5, with two words in front:

            - **public** means the method can be used from anywhere, not just inside the class it belongs to. Without it, only Combat's own methods could call CriticalDamage.
            - **static** means the method belongs to the class itself, so you use it through the class's name. Every method in a static class must be static.
            - The rest is as before: the return type, the name, the parameters and the body.

            **The call.** Outside the class, write the class's name, a dot and the method's name: `Combat.CriticalDamage(7)`. That's exactly how you've always called `Math.Max(3, 9)`. Inside the class, methods call each other by name alone, because they're already in the same place.

            **Where classes go.** Statements first, then classes, at the bottom of the file. A file can have as many classes as you like, each holding one kind of job, such as Combat and Inn.

            **The rules:**

            1. Write `static class`, a name and braces, below all your statements.
            2. Start each method inside it with `public static`.
            3. Outside the class, call a method with the class's name, a dot and the method's name. Inside the class, the method's name is enough.

            **Common mistakes:**

            - Leaving out the class's name. `CriticalDamage(7)` at the top of the file is **CS0103**, The name 'CriticalDamage' does not exist in the current context. The method is in Combat, so the call must say so.
            - Leaving out `public`: **CS0122**, 'Combat.CriticalDamage(int)' is inaccessible due to its protection level. In plain words: the method is kept for its own class, so code outside can't use it.
            - Leaving out `static` on the method: **CS0708**, 'Combat.CriticalDamage(int)': cannot declare instance members in a static class. A method without static belongs to an object, which Part 2 explains. In a static class, every method needs static.
            - A statement below a class: **CS8803**, Top-level statements must precede namespace and type declarations. It means: all your statements must come before any class.
            """,
        UnderTheHood = """
            Every method in C# lives in a class. Even your top-level statements do: the compiler wraps them in a method, inside a class it writes for you, as lesson 1.18.3 shows. The methods you wrote at the bottom of the file in unit 1.7 sit inside that hidden method, which is why warning CS8321 called them local functions. Lesson 1.13.6 looks at them closely.

            The ready-made classes work exactly like yours. In .NET's own code, Math is a public static class, and Max is a public static method inside it. When you read about a method in .NET's documentation, you'll often see those same two words at the start of its line, and now you know what they mean.

            A method's full name includes its class. CriticalDamage is really `Combat.CriticalDamage`, so two classes can each have a method called Describe, and `Inn.Describe` and `Shop.Describe` never clash.

            A static class can't be used to make an object. Writing `new Combat()` is error **CS0712**, Cannot create an instance of the static class 'Combat'. Classes that do make objects, like the StringBuilder you met in lesson 1.9.12, are what Part 2 is about.
            """,
        Examples =
        [
            new WorkedExample(
                "A class with one method",
                """
                int damage = Combat.CriticalDamage(7);
                Console.WriteLine($"Critical hit: {damage} damage!");

                static class Combat
                {
                    public static int CriticalDamage(int baseDamage)
                    {
                        return baseDamage * 2;
                    }
                }
                """,
                """
                This prints `Critical hit: 14 damage!`.

                The program starts at the top, as always. Line 1 calls `Combat.CriticalDamage(7)`: the class's name, a dot, then the method. The method doubles 7 and hands back 14, which goes into `damage`. Line 2 prints it.

                The class sits below the statements. `static class Combat` opens it, and its braces hold the method. The method starts with `public static`, so the statements at the top can reach it through the class's name.

                **Try this:** add a second method to Combat, `public static int Graze(int baseDamage) => baseDamage / 2;`, and print `Combat.Graze(7)` as well. Integer division makes it 3.
                """),
            new WorkedExample(
                "Methods that call each other",
                """
                Console.WriteLine(Combat.Describe("Ayla", 7));
                Console.WriteLine(Combat.Describe("Bram", 12));

                static class Combat
                {
                    public static string Describe(string attacker, int baseDamage)
                    {
                        int damage = CriticalDamage(baseDamage);
                        return $"{attacker} lands a critical hit: {damage} damage!";
                    }

                    public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                }
                """,
                """
                This prints `Ayla lands a critical hit: 14 damage!` and then `Bram lands a critical hit: 24 damage!`.

                The statements at the top are outside the class, so they write `Combat.Describe`. Inside the class, Describe calls `CriticalDamage(baseDamage)` by name alone, because both methods live in Combat.

                CriticalDamage is written in one line with =>, as in lesson 1.7.9. The `public static` goes in front either way.

                **Try this:** change CriticalDamage to triple the damage instead. Both lines change, because both go through the one method.
                """),
            new WorkedExample(
                "A class for each job",
                """
                Inn.Welcome("Wren");
                Console.WriteLine($"Two nights and three meals: {Inn.Bill(2, 3)} gold");
                Console.WriteLine($"A rope costs {Shop.Price("rope")} gold.");

                static class Inn
                {
                    public static void Welcome(string guest)
                    {
                        Console.WriteLine($"Welcome to the Sleeping Fox, {guest}!");
                    }

                    public static int Bill(int nights, int meals) => nights + meals * 2;
                }

                static class Shop
                {
                    public static int Price(string item) => item switch
                    {
                        "rope" => 3,
                        "torch" => 1,
                        "lantern" => 12,
                        _ => 0,
                    };
                }
                """,
                """
                This prints a welcome for Wren, `Two nights and three meals: 8 gold` and `A rope costs 3 gold.`

                There are two classes, each holding one kind of job. Everything about the inn is in Inn: a room is 1 gold a night and a meal is 2, so the bill is 2 + 3 × 2. Everything about the shop is in Shop, whose Price method is a switch expression from lesson 1.12.2.

                Reading the calls at the top, you can tell where each method lives without scrolling down: `Inn.Bill` is about the inn, and `Shop.Price` about the shop.

                **Try this:** add a method to Inn called `Farewell` that prints `Safe travels, Wren!`, and call it at the end.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Potions.Heal(30));

                static class Potions
                {
                    public static int Heal(int health) => health + 25;
                }
                """,
                "What does this print?",
                ["55", "30", "Potions.Heal(30)", "Nothing: a method in a class never runs"],
                0,
                "Potions.Heal(30) calls the Heal method in the Potions class, which hands back 30 + 25. WriteLine prints that value."),
            new PredictQuestion(
                """
                Console.WriteLine(Heal(30));

                static class Potions
                {
                    public static int Heal(int health) => health + 25;
                }
                """,
                "What happens when you run this?",
                ["Error CS0103: the call needs the class's name, Potions.Heal", "It prints 55", "It prints 30", "Error CS0122: Heal isn't public"],
                0,
                "Heal lives in the Potions class, so code outside it must call it as Potions.Heal. On its own, the name Heal doesn't exist at the top of the file."),
            new PredictQuestion(
                """
                Console.WriteLine(Shop.Price("torch"));

                static class Shop
                {
                    static int Price(string item) => item == "torch" ? 1 : 5;
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: Price has no public, so only Shop's own methods can use it", "It prints 1", "It prints 5", "Error CS0708: Price isn't static"],
                0,
                "Price is static, but it isn't public. Without public, a method can only be used inside its own class, so the call from the top of the file is refused."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first class",
                Prompt = """
                    Write a static class called `Healer` with a public static method `Heal` that takes a health and hands back that health plus 20. Use it to heal 30 health, and print:

                    ```text
                    Healed to 50 health.
                    ```
                    """,
                ExpectedOutput = "Healed to 50 health.",
                MustContain = ["static class Healer", "Healer.Heal("],
                MustNotContain = ["50"],
                Hint = "Copy the shape of the first example: static class Healer, braces, and inside them public static int Heal(int health). Call it as Healer.Heal(30).",
                Solution = """
                    Console.WriteLine($"Healed to {Healer.Heal(30)} health.");

                    static class Healer
                    {
                        public static int Heal(int health) => health + 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Into the drawer",
                Prompt = """
                    Move ShowBanner into a static class called `Screens`, and change the call to match. The output stays the same:

                    ```text
                    =================
                        EMBERFALL
                    =================
                    You wake in a cold cell.
                    ```
                    """,
                StarterCode = """
                    ShowBanner();
                    Console.WriteLine("You wake in a cold cell.");

                    void ShowBanner()
                    {
                        Console.WriteLine("=================");
                        Console.WriteLine("    EMBERFALL");
                        Console.WriteLine("=================");
                    }
                    """,
                ExpectedOutput = "=================\n    EMBERFALL\n=================\nYou wake in a cold cell.",
                MustContain = ["static class Screens", "Screens.ShowBanner();"],
                Hint = "Wrap the method in static class Screens { }, put public static in front of void, and call it as Screens.ShowBanner();.",
                Solution = """
                    Screens.ShowBanner();
                    Console.WriteLine("You wake in a cold cell.");

                    static class Screens
                    {
                        public static void ShowBanner()
                        {
                            Console.WriteLine("=================");
                            Console.WriteLine("    EMBERFALL");
                            Console.WriteLine("=================");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Open the drawer",
                Prompt = """
                    This program won't run. Sharpen reports **CS0122**: 'Combat.Damage(int, int)' is inaccessible due to its protection level. Fix it so it prints:

                    ```text
                    The wolf takes 6 damage.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"The wolf takes {Combat.Damage(9, 3)} damage.");

                    static class Combat
                    {
                        static int Damage(int attack, int armour) => attack - armour;
                    }
                    """,
                ExpectedOutput = "The wolf takes 6 damage.",
                MustContain = ["public static int Damage"],
                Hint = "The call comes from outside the class. Which word lets a method be used from anywhere?",
                Solution = """
                    Console.WriteLine($"The wolf takes {Combat.Damage(9, 3)} damage.");

                    static class Combat
                    {
                        public static int Damage(int attack, int armour) => attack - armour;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Two tools in one drawer",
                Prompt = """
                    Write a static class called `Stats` with two methods:

                    - `MaxHealth`, which takes a level and a Vigour score and hands back 50 + level × 14 + Vigour × 10.
                    - `IsLow`, which takes a health and a max health and hands back true when the health is under a quarter of the max: when health × 4 is less than the max.

                    Use them for a level 3 hero with Vigour 4 and 30 health:

                    ```text
                    Max health: 132
                    Low on health: True
                    ```
                    """,
                ExpectedOutput = "Max health: 132\nLow on health: True",
                MustContain = ["static class Stats", "Stats.MaxHealth(", "Stats.IsLow("],
                MustNotContain = ["132"],
                Hint = "Both methods start with public static, and each can be one line with =>. Store Stats.MaxHealth(3, 4) in a variable, then pass it to Stats.IsLow.",
                Solution = """
                    int maxHealth = Stats.MaxHealth(3, 4);
                    Console.WriteLine($"Max health: {maxHealth}");
                    Console.WriteLine($"Low on health: {Stats.IsLow(30, maxHealth)}");

                    static class Stats
                    {
                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static bool IsLow(int health, int maxHealth) => health * 4 < maxHealth;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the inn",
                Prompt = """
                    Without looking back, write a static class called `Inn` with two methods: `Welcome`, which takes a guest's name and prints a welcome, and `Bill`, which takes a number of nights and a number of meals and hands back the cost. A night is 1 gold and a meal is 2. Welcome Bram, then print his bill for 3 nights and 4 meals:

                    ```text
                    Welcome to the Sleeping Fox, Bram!
                    Your bill: 11 gold
                    ```
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox, Bram!\nYour bill: 11 gold",
                MustContain = ["static class Inn", "Inn.Welcome(", "Inn.Bill("],
                MustNotContain = ["11", "Fox, Bram"],
                Hint = "Welcome is a void method that prints; Bill hands back nights + meals * 2. Both need public static.",
                Solution = """
                    Inn.Welcome("Bram");
                    Console.WriteLine($"Your bill: {Inn.Bill(3, 4)} gold");

                    static class Inn
                    {
                        public static void Welcome(string guest)
                        {
                            Console.WriteLine($"Welcome to the Sleeping Fox, {guest}!");
                        }

                        public static int Bill(int nights, int meals) => nights + meals * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Calling from inside",
                Prompt = """
                    Every hit should be a critical. Change Describe so it uses CriticalDamage, called by its name alone, so the program prints:

                    ```text
                    Ayla hits for 14 damage.
                    Cole hits for 20 damage.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Combat.Describe("Ayla", 7));
                    Console.WriteLine(Combat.Describe("Cole", 10));

                    static class Combat
                    {
                        public static string Describe(string attacker, int baseDamage)
                        {
                            return $"{attacker} hits for {baseDamage} damage.";
                        }

                        public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                    }
                    """,
                ExpectedOutput = "Ayla hits for 14 damage.\nCole hits for 20 damage.",
                MustContain = ["CriticalDamage(baseDamage)"],
                MustNotContain = ["Combat.CriticalDamage"],
                Hint = "Describe and CriticalDamage are in the same class, so Describe can write CriticalDamage(baseDamage) inside its braces in the $\"...\" text.",
                Solution = """
                    Console.WriteLine(Combat.Describe("Ayla", 7));
                    Console.WriteLine(Combat.Describe("Cole", 10));

                    static class Combat
                    {
                        public static string Describe(string attacker, int baseDamage)
                        {
                            return $"{attacker} hits for {CriticalDamage(baseDamage)} damage.";
                        }

                        public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two drawers",
                Prompt = """
                    Write two static classes:

                    - `Shop`, with a method `Price` that hands back the price of `rope` (3), `torch` (1) or `lantern` (12), and 0 for anything else.
                    - `Purse`, with a method `CanAfford` that takes some gold and a price, and answers true when the gold covers the price.

                    With 10 gold, check the rope and the lantern:

                    ```text
                    Rope: 3 gold. Can afford: True
                    Lantern: 12 gold. Can afford: False
                    ```
                    """,
                ExpectedOutput = "Rope: 3 gold. Can afford: True\nLantern: 12 gold. Can afford: False",
                MustContain = ["static class Shop", "static class Purse", "Purse.CanAfford("],
                MustNotContain = ["afford: True", "afford: False"],
                Hint = "A switch expression makes Price one method. CanAfford is gold >= price. Keep each price in a variable so you can print it and pass it to CanAfford.",
                Solution = """
                    int gold = 10;
                    int rope = Shop.Price("rope");
                    int lantern = Shop.Price("lantern");
                    Console.WriteLine($"Rope: {rope} gold. Can afford: {Purse.CanAfford(gold, rope)}");
                    Console.WriteLine($"Lantern: {lantern} gold. Can afford: {Purse.CanAfford(gold, lantern)}");

                    static class Shop
                    {
                        public static int Price(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            "lantern" => 12,
                            _ => 0,
                        };
                    }

                    static class Purse
                    {
                        public static bool CanAfford(int gold, int price) => gold >= price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quartermaster",
                Prompt = """
                    Write a program for the camp's quartermaster. The hero has 15 gold. Ask for an item four times, with `Item?`. For each one:

                    - if the shop doesn't sell it, say so;
                    - if the hero can afford it, take the price from the gold and say what's left;
                    - otherwise, say it's too dear.

                    At the end, say how much gold the hero leaves with. Put the prices in a static class `Shop`, with `Price` as in the last exercise and a method `Sells` that answers whether the shop sells an item by calling Price. Put `CanAfford` in a static class `Purse`.

                    If the player types `lantern`, `bread`, `rope` and `torch`:

                    ```text
                    Item?
                    You buy the lantern. Gold left: 3
                    Item?
                    The quartermaster has no bread.
                    Item?
                    You buy the rope. Gold left: 0
                    Item?
                    You can't afford the torch.
                    You leave with 0 gold.
                    ```
                    """,
                Input = ["lantern", "bread", "rope", "torch"],
                ExpectedOutput = "Item?\nYou buy the lantern. Gold left: 3\nItem?\nThe quartermaster has no bread.\nItem?\nYou buy the rope. Gold left: 0\nItem?\nYou can't afford the torch.\nYou leave with 0 gold.",
                MustContain = ["static class Shop", "static class Purse", "Shop.Sells(", "Purse.CanAfford("],
                Hint = "Sells can be one line: Price(item) > 0. In a for loop that runs four times, read the item, use continue for one the shop doesn't sell, then check CanAfford.",
                Solution = """
                    int gold = 15;
                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine("Item?");
                        string item = Console.ReadLine() ?? "";
                        if (!Shop.Sells(item))
                        {
                            Console.WriteLine($"The quartermaster has no {item}.");
                            continue;
                        }

                        int price = Shop.Price(item);
                        if (Purse.CanAfford(gold, price))
                        {
                            gold -= price;
                            Console.WriteLine($"You buy the {item}. Gold left: {gold}");
                        }
                        else
                        {
                            Console.WriteLine($"You can't afford the {item}.");
                        }
                    }
                    Console.WriteLine($"You leave with {gold} gold.");

                    static class Shop
                    {
                        public static int Price(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            "lantern" => 12,
                            _ => 0,
                        };

                        public static bool Sells(string item) => Price(item) > 0;
                    }

                    static class Purse
                    {
                        public static bool CanAfford(int gold, int price) => gold >= price;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.1.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0708**: 'Quiver.Shoot(int, int)': cannot declare instance members in a static class. Fix it so it prints:

                    ```text
                    Arrows left: 9
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Arrows left: {Quiver.Shoot(12, 3)}");

                    static class Quiver
                    {
                        public int Shoot(int arrows, int shots) => arrows - shots;
                    }
                    """,
                ExpectedOutput = "Arrows left: 9",
                Hint = "Every method in a static class needs one more word in front of its return type.",
                Solution = """
                    Console.WriteLine($"Arrows left: {Quiver.Shoot(12, 3)}");

                    static class Quiver
                    {
                        public static int Shoot(int arrows, int shots) => arrows - shots;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.1.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS8803**: Top-level statements must precede namespace and type declarations. Fix it so it prints:

                    ```text
                    *** THE ASHEN GATE ***
                    The gate is shut.
                    ```
                    """,
                BrokenCode = """
                    static class Banner
                    {
                        public static void Show()
                        {
                            Console.WriteLine("*** THE ASHEN GATE ***");
                        }
                    }

                    Banner.Show();
                    Console.WriteLine("The gate is shut.");
                    """,
                ExpectedOutput = "*** THE ASHEN GATE ***\nThe gate is shut.",
                Hint = "The class itself is fine. Where in the file do statements have to go?",
                Solution = """
                    Banner.Show();
                    Console.WriteLine("The gate is shut.");

                    static class Banner
                    {
                        public static void Show()
                        {
                            Console.WriteLine("*** THE ASHEN GATE ***");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a class, as Part 1 uses it?",
                null,
                ["A named container for methods, like Math or Console", "A single method with a long name", "A variable that holds several methods' answers", "A comment that groups methods together"],
                0,
                "A class groups code under one name. Console holds WriteLine and ReadLine; your own static classes hold your methods."),
            new QuizQuestion(
                "Why does this call start with Combat and a dot?",
                "int damage = Combat.CriticalDamage(7);",
                ["CriticalDamage lives in the Combat class, and code outside the class reaches it through the class's name", "Combat is the variable that receives the answer", "The dot multiplies Combat by CriticalDamage", "Every method call in C# needs the word Combat"],
                0,
                "Outside a class, you call its methods with the class's name, a dot and the method's name, just as with Math.Max."),
            new QuizQuestion(
                "What does public mean on a method?",
                null,
                ["The method can be used from anywhere, not just inside its own class", "The method prints to the console", "The method runs as soon as the program starts", "The method can be changed by other code"],
                0,
                "Without public, only the class's own methods can call it, and a call from outside gets CS0122."),
            new QuizQuestion(
                "Inside the Combat class, how does one method call another method of Combat called Bonus?",
                null,
                ["Bonus(...), by its name alone", "Combat.Bonus(...) is the only way", "public Bonus(...)", "It can't: methods in a class can't call each other"],
                0,
                "Methods in the same class can call each other by name alone. The class's name is only needed from outside. (Writing Combat.Bonus inside would work too, but it's longer than it needs to be.)"),
            new QuizQuestion(
                "Where do your classes go in a file of top-level statements?",
                null,
                ["Below all the statements", "Above all the statements", "Anywhere, even between two statements", "In a separate file: classes can't share a file with statements"],
                0,
                "Statements come first and classes after them. A statement below a class gets CS8803."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.1.c1", "What is a class?", "A named container for code. In Part 1, a static class holds methods, which you call through its name, like Math.Max."),
            new RecapCard("1.13.1.c2", "What do public and static mean on a method?", "public: it can be used from outside its class. static: it belongs to the class, so you call it through the class's name."),
            new RecapCard("1.13.1.c3", "How do you call CriticalDamage in the Combat class from the top of the file?", "Combat.CriticalDamage(7): the class's name, a dot, then the method. Inside the class, CriticalDamage(7) is enough."),
            new RecapCard("1.13.1.c4", "Where do classes go in a file?", "After all the statements. A statement below a class is error CS8803."),
        ],
    };

    private static LessonContent Overloading() => new()
    {
        LessonId = "1.13.2",
        Concept = """
            Some jobs come in more than one shape. A bag can describe the one thing in it, or a whole list of things. A shop works out the price of one rope, or of four. It's the same job each time, given different information, and it would be a shame to need two names for it, such as Describe and DescribeMany.

            C# lets several methods share one name, as long as their parameters are different. That's **overloading**, and each version is called an overload. When you call the method, C# looks at your arguments and picks the overload that fits them. You've relied on this since lesson 1.1.1: `Console.WriteLine` has an overload for strings, another for ints, another for doubles and many more, and C# has always picked the right one for you.

            Think of a ferryman who takes either coins or a token. Either way you're paying for the crossing: he looks at what you've handed him and deals with it.

            **Two overloads:**

            ```
            Bag.Describe("a rusty key");
            Bag.Describe(["bread", "rope", "a torch"]);

            static class Bag
            {
                public static void Describe(string item)
                {
                    Console.WriteLine($"Your bag holds {item}.");
                }

                public static void Describe(string[] items)
                {
                    Describe(string.Join(", ", items));
                }
            }
            ```

            ```text
            Your bag holds a rusty key.
            Your bag holds bread, rope, a torch.
            ```

            **Piece by piece:**

            - Both methods are called Describe. The first takes one string; the second takes an array of strings.
            - `Bag.Describe("a rusty key")` passes a string, so C# picks the first overload.
            - `Bag.Describe(["bread", "rope", "a torch"])` passes an array, so C# picks the second. It joins the items with commas (lesson 1.9.5) and hands the result to the first overload, which prints it.

            **What tells overloads apart.** A method's **signature** is its name together with its parameters' types, in order. Every overload needs a different signature: a different number of parameters, different types, or the same types in a different order. Two things don't count:

            - The return type. `int Roll(int sides)` and `double Roll(int sides)` can't both be in one class.
            - Parameter names. `Price(string item)` and `Price(string thing)` have the same signature.

            **How C# picks.** It finds the overloads whose parameters can take your arguments, then picks the best fit. An exact match on type beats one that needs a conversion: with `Show(int damage)` and `Show(double damage)`, the call `Show(7)` picks the int one and `Show(7.5)` the double one. If only the double one existed, `Show(7)` would still work, through the implicit conversion from int to double (lesson 1.11.3).

            **Overloads live in a class.** The methods at the bottom of your file can't share a name; lesson 1.13.6 explains why. That's one more reason to keep methods in a class.

            **Write the work once.** Let one overload call another, as the array Describe calls the string one, so the real work is written in one place. Make sure each overload calls a different one: a method that calls itself is recursion, which is unit 1.14.

            **Overloads or an optional parameter?** Price for one item and Price for a quantity could also be one method with an optional quantity (lesson 1.7.10). When the parameters are the same apart from one that's usually the same value, that's simpler. When the types differ, as with one item or an array of them, overloads are the way.

            **The rules:**

            1. Overloads share a name and differ in their parameters: their number, their types or the order of their types.
            2. The return type and the parameters' names don't count.
            3. C# picks the overload from the arguments in the call.
            4. Overloads should all do the same job. If two methods do different jobs, give them different names.

            **Common mistakes:**

            - Two methods with the same name at the bottom of the file: **CS0128**, A local variable or function named 'Price' is already defined in this scope. Put them in a class.
            - Two overloads with the same parameter types: **CS0111**, Type 'Shop' already defines a member called 'Price' with the same parameter types. Remember that the names and the return type don't count.
            - A call that no overload fits: **CS1501** when none takes that many arguments, and usually **CS1503** when one does but an argument's type doesn't fit.
            """,
        UnderTheHood = """
            The compiler chooses the overload, before the program runs. To it, overloads are separate methods that happen to share a name, each with its own signature, and every call is turned into a call to exactly one of them. Nothing is looked up while the program runs, so overloading costs nothing.

            Why doesn't the return type count? Because C# picks an overload from the arguments alone, and a call doesn't always use what comes back. `Shop.Price("rope");` on a line of its own throws its value away, so there would be nothing to choose by.

            Sometimes two overloads fit equally well:

            ```
            static class Tally
            {
                public static double Total(int a, double b) => a + b;

                public static double Total(double a, int b) => a + b;
            }
            ```

            The call `Tally.Total(2, 3)` is an exact match on the first argument for one overload, and on the second argument for the other. Neither is better, so the compiler refuses to guess: **CS0121**, The call is ambiguous between the following methods or properties. Changing a value, as in `Tally.Total(2, 3.0)`, settles it, but overloads that can't be confused in the first place are better.

            .NET is full of overloads. Math.Max has one for each number type, which is why it hands back an int for ints and a double for doubles, as lesson 1.10.3 said. Console.WriteLine has more than a dozen.
            """,
        Examples =
        [
            new WorkedExample(
                "One item or many",
                """
                Bag.Describe("a rusty key");
                Bag.Describe(["bread", "rope", "a torch"]);

                static class Bag
                {
                    public static void Describe(string item)
                    {
                        Console.WriteLine($"Your bag holds {item}.");
                    }

                    public static void Describe(string[] items)
                    {
                        Describe(string.Join(", ", items));
                    }
                }
                """,
                """
                This prints `Your bag holds a rusty key.` and then `Your bag holds bread, rope, a torch.`

                The first call passes a string, which fits only the first overload. The second passes a collection expression, which can only become a string array, so it fits only the second.

                The array overload doesn't print anything itself. It joins the items into one string and calls the string overload with it, so the sentence `Your bag holds ...` is written in one place.

                **Try this:** change the sentence in the string overload to `In your bag: {item}`. Both lines change.
                """),
            new WorkedExample(
                "The price of one, or of many",
                """
                Console.WriteLine(Shop.Price("rope"));
                Console.WriteLine(Shop.Price("rope", 4));
                Console.WriteLine(Shop.Price("lantern", 2));

                static class Shop
                {
                    public static int Price(string item) => item switch
                    {
                        "rope" => 3,
                        "torch" => 1,
                        "lantern" => 12,
                        _ => 0,
                    };

                    public static int Price(string item, int quantity) => Price(item) * quantity;
                }
                """,
                """
                This prints 3, 12 and 24.

                The overloads differ in how many parameters they have. One argument picks the first, two arguments pick the second.

                The second overload calls the first to find the price of one, then multiplies. The list of prices is written once, in the first overload. That's not recursion: `Price(item)` has one argument, so it calls the other overload, not itself.

                **Try this:** add `"potion" => 8,` to the list, and print the price of three potions. You only need to change the first overload.
                """),
            new WorkedExample(
                "An exact match wins",
                """
                Hit.Show(12);
                Hit.Show(7.5);

                static class Hit
                {
                    public static void Show(int damage)
                    {
                        Console.WriteLine($"You hit for {damage} damage.");
                    }

                    public static void Show(double damage)
                    {
                        Console.WriteLine($"You hit for {damage:F1} damage.");
                    }
                }
                """,
                """
                This prints `You hit for 12 damage.` and `You hit for 7.5 damage.`

                12 is an int, so the int overload is an exact match. 7.5 is a double, which can't go into an int parameter, so only the double overload fits.

                An int can go into a double parameter, through an implicit conversion, so the double overload could have taken 12 too. But an exact match beats a conversion, so C# picks the int one.

                **Try this:** delete the int overload. The program still runs, and the first line becomes `You hit for 12.0 damage.`, because 12 is now converted to a double.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hit.Show(7);

                static class Hit
                {
                    public static void Show(int damage) => Console.WriteLine("whole");

                    public static void Show(double damage) => Console.WriteLine("decimal");
                }
                """,
                "What does this print?",
                ["whole", "decimal", "whole, then decimal", "Nothing: error CS0121, because both overloads fit"],
                0,
                "Both overloads can take 7, but the int one is an exact match, and an exact match beats one that needs a conversion."),
            new PredictQuestion(
                """
                Console.WriteLine(Heal(10));
                Console.WriteLine(Heal(10, 5));

                int Heal(int health) => health + 20;

                int Heal(int health, int bonus) => health + 20 + bonus;
                """,
                "What happens when you run this?",
                ["Error CS0128: methods at the bottom of the file can't share a name", "It prints 30, then 35", "It prints 30, then 30", "Error CS0111: the two Heals have the same signature"],
                0,
                "The signatures are different, so in a class these would be fine overloads. But methods at the bottom of the file can't share a name at all, so the second Heal is CS0128."),
            new PredictQuestion(
                """
                Console.WriteLine(Dice.Roll(6));

                static class Dice
                {
                    public static int Roll(int sides) => sides;

                    public static double Roll(int faces) => faces / 2.0;
                }
                """,
                "Why won't this compile?",
                ["Both have the signature Roll(int): the return type and parameter names don't count", "Two methods in a class can never share a name", "A double method can't divide by 2.0", "Roll is missing its public"],
                0,
                "A signature is the name and the parameters' types. Both are Roll with one int, so they clash: CS0111."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Four ropes",
                Prompt = """
                    This program won't run. Sharpen reports **CS1501**: No overload for method 'Price' takes 2 arguments. Add a second overload of Price that takes an item and a quantity, and hands back the price of that many by calling the first overload. It should print:

                    ```text
                    3
                    12
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Shop.Price("rope"));
                    Console.WriteLine(Shop.Price("rope", 4));

                    static class Shop
                    {
                        public static int Price(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            _ => 0,
                        };
                    }
                    """,
                ExpectedOutput = "3\n12",
                MustContain = ["Price(item)"],
                Hint = "The new overload is public static int Price(string item, int quantity). Its body is the price of one, Price(item), times the quantity.",
                Solution = """
                    Console.WriteLine(Shop.Price("rope"));
                    Console.WriteLine(Shop.Price("rope", 4));

                    static class Shop
                    {
                        public static int Price(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            _ => 0,
                        };

                        public static int Price(string item, int quantity) => Price(item) * quantity;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Make way",
                Prompt = """
                    Write a static class called `Herald` with two overloads of `Announce`: one takes a name, and one takes a name and a title. The second builds the name and title into one string and passes it to the first. Announce Ayla, then Bram the Bold:

                    ```text
                    Make way for Ayla!
                    Make way for Bram the Bold!
                    ```
                    """,
                ExpectedOutput = "Make way for Ayla!\nMake way for Bram the Bold!",
                MustContain = ["static class Herald", "Herald.Announce("],
                MustNotContain = ["Make way for Ayla", "Make way for Bram"],
                Hint = "The first overload prints $\"Make way for {name}!\". The second calls Announce($\"{name} {title}\").",
                Solution = """
                    Herald.Announce("Ayla");
                    Herald.Announce("Bram", "the Bold");

                    static class Herald
                    {
                        public static void Announce(string name)
                        {
                            Console.WriteLine($"Make way for {name}!");
                        }

                        public static void Announce(string name, string title)
                        {
                            Announce($"{name} {title}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Say it once",
                Prompt = """
                    Both overloads of Damage work, but the rule "never less than 1" is written twice. Change the first overload so it calls the second, with 0 armour. The output stays the same:

                    ```text
                    18
                    13
                    1
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Combat.Damage(18));
                    Console.WriteLine(Combat.Damage(18, 5));
                    Console.WriteLine(Combat.Damage(4, 9));

                    static class Combat
                    {
                        public static int Damage(int attack) => Math.Max(attack, 1);

                        public static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);
                    }
                    """,
                ExpectedOutput = "18\n13\n1",
                MustContain = ["Damage(attack, 0)"],
                Hint = "The first overload's body becomes a call to the other Damage, passing attack and 0.",
                Solution = """
                    Console.WriteLine(Combat.Damage(18));
                    Console.WriteLine(Combat.Damage(18, 5));
                    Console.WriteLine(Combat.Damage(4, 9));

                    static class Combat
                    {
                        public static int Damage(int attack) => Damage(attack, 0);

                        public static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Carving runes",
                Prompt = """
                    Write a static class called `Rune` with two overloads of `Carve`: one takes a char and prints `You carve the rune A.`, and one takes a string and prints how many runes it has and what they are. Call it with `'A'` and with `"FIRE"`:

                    ```text
                    You carve the rune A.
                    You carve 4 runes: FIRE.
                    ```
                    """,
                ExpectedOutput = "You carve the rune A.\nYou carve 4 runes: FIRE.",
                MustContain = ["static class Rune", "Rune.Carve('A')", "Rune.Carve(\"FIRE\")"],
                MustNotContain = ["rune A.", "4 runes"],
                Hint = "One overload has a char parameter, the other a string parameter. A string's Length gives the number of runes.",
                Solution = """
                    Rune.Carve('A');
                    Rune.Carve("FIRE");

                    static class Rune
                    {
                        public static void Carve(char letter)
                        {
                            Console.WriteLine($"You carve the rune {letter}.");
                        }

                        public static void Carve(string word)
                        {
                            Console.WriteLine($"You carve {word.Length} runes: {word}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one item or many",
                Prompt = """
                    Without looking back, write a static class called `Bag` with two overloads of `Describe`: one for a single item, and one for an array of items, which joins them with commas and passes the result to the first. Describe a rusty key, then bread, rope and a torch:

                    ```text
                    Your bag holds a rusty key.
                    Your bag holds bread, rope, a torch.
                    ```
                    """,
                ExpectedOutput = "Your bag holds a rusty key.\nYour bag holds bread, rope, a torch.",
                MustContain = ["static class Bag", "string[]", "string.Join("],
                MustNotContain = ["holds a rusty key", "holds bread"],
                Hint = "The second overload's parameter is a string array. Its body joins the items with string.Join and hands the result to the first overload, so the sentence is written once.",
                Solution = """
                    Bag.Describe("a rusty key");
                    Bag.Describe(["bread", "rope", "a torch"]);

                    static class Bag
                    {
                        public static void Describe(string item)
                        {
                            Console.WriteLine($"Your bag holds {item}.");
                        }

                        public static void Describe(string[] items)
                        {
                            Describe(string.Join(", ", items));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Different jobs, different names",
                Prompt = """
                    This program won't run. Sharpen reports **CS0111**: Type 'Report' already defines a member called 'Show' with the same parameter types. The two methods do different jobs, so they shouldn't be overloads at all. Rename them `ShowGold` and `ShowHealth`, and change the calls, so it prints:

                    ```text
                    Gold: 30
                    Health: 45
                    ```
                    """,
                StarterCode = """
                    Report.Show(30);
                    Report.Show(45);

                    static class Report
                    {
                        public static void Show(int gold)
                        {
                            Console.WriteLine($"Gold: {gold}");
                        }

                        public static void Show(int health)
                        {
                            Console.WriteLine($"Health: {health}");
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 30\nHealth: 45",
                MustContain = ["Report.ShowGold(30)", "Report.ShowHealth(45)"],
                Hint = "The parameter names are different, but names don't count: both signatures are Show with one int. Give each method its own name.",
                Solution = """
                    Report.ShowGold(30);
                    Report.ShowHealth(45);

                    static class Report
                    {
                        public static void ShowGold(int gold)
                        {
                            Console.WriteLine($"Gold: {gold}");
                        }

                        public static void ShowHealth(int health)
                        {
                            Console.WriteLine($"Health: {health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rest a while",
                Prompt = """
                    Write a static class called `Inn` with three overloads of `Rest`:

                    - `Rest()` rests for 1 night in the common room.
                    - `Rest(int nights)` rests for that many nights in the common room.
                    - `Rest(int nights, string room)` prints the line, using `night` for 1 and `nights` for more.

                    Make the first two call another overload, so the printing is written once. Then rest with no arguments, for 3 nights, and for 2 nights in the tower room:

                    ```text
                    You rest 1 night in the common room.
                    You rest 3 nights in the common room.
                    You rest 2 nights in the tower room.
                    ```
                    """,
                ExpectedOutput = "You rest 1 night in the common room.\nYou rest 3 nights in the common room.\nYou rest 2 nights in the tower room.",
                MustContain = ["static class Inn", "Inn.Rest();", "Inn.Rest(3);"],
                MustNotContain = ["You rest 1", "You rest 3", "You rest 2"],
                Hint = "Rest() can be => Rest(1);, and Rest(int nights) can be => Rest(nights, \"common room\");. The conditional operator picks night or nights.",
                Solution = """
                    Inn.Rest();
                    Inn.Rest(3);
                    Inn.Rest(2, "tower room");

                    static class Inn
                    {
                        public static void Rest() => Rest(1);

                        public static void Rest(int nights) => Rest(nights, "common room");

                        public static void Rest(int nights, string room)
                        {
                            string word = nights == 1 ? "night" : "nights";
                            Console.WriteLine($"You rest {nights} {word} in the {room}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The receipt",
                Prompt = """
                    Write a static class called `Shop` with three overloads of `Price`:

                    - one item: rope 3, torch 1, lantern 12, bread 2, and 0 for anything else;
                    - an item and a quantity;
                    - an array of items, adding up the price of each one.

                    Each of the last two should call another overload, so the list of prices is written once. Then print a receipt for the basket `["rope", "bread", "bread", "lantern"]`: a line for each item, then the total, then the price of 10 torches:

                    ```text
                    rope: 3
                    bread: 2
                    bread: 2
                    lantern: 12
                    Total: 19
                    10 torches: 10
                    ```
                    """,
                ExpectedOutput = "rope: 3\nbread: 2\nbread: 2\nlantern: 12\nTotal: 19\n10 torches: 10",
                MustContain = ["static class Shop", "Price(string[] "],
                MustNotContain = ["19"],
                Hint = "Loop over the basket with foreach to print each line. The array overload loops too, adding Price(item) for each item to a running total.",
                Solution = """
                    string[] basket = ["rope", "bread", "bread", "lantern"];
                    foreach (string item in basket)
                    {
                        Console.WriteLine($"{item}: {Shop.Price(item)}");
                    }
                    Console.WriteLine($"Total: {Shop.Price(basket)}");
                    Console.WriteLine($"10 torches: {Shop.Price("torch", 10)}");

                    static class Shop
                    {
                        public static int Price(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            "lantern" => 12,
                            "bread" => 2,
                            _ => 0,
                        };

                        public static int Price(string item, int quantity) => Price(item) * quantity;

                        public static int Price(string[] items)
                        {
                            int total = 0;
                            foreach (string item in items)
                            {
                                total += Price(item);
                            }
                            return total;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.2.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0128**: A local variable or function named 'Heal' is already defined in this scope. Methods at the bottom of the file can't be overloads. Move both into a static class called `Potions`, and call them through it, so it prints:

                    ```text
                    40
                    45
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Heal(30));
                    Console.WriteLine(Heal(30, 15));

                    int Heal(int health) => health + 10;

                    int Heal(int health, int amount) => health + amount;
                    """,
                ExpectedOutput = "40\n45",
                Hint = "Wrap both methods in static class Potions { }, give each public static, and call them as Potions.Heal(...).",
                Solution = """
                    Console.WriteLine(Potions.Heal(30));
                    Console.WriteLine(Potions.Heal(30, 15));

                    static class Potions
                    {
                        public static int Heal(int health) => Heal(health, 10);

                        public static int Heal(int health, int amount) => health + amount;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.2.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0111**: Type 'Dice' already defines a member called 'Highest' with the same parameter types. The second method was copied from the first and meant to give a die's average roll, but it kept the old name. Rename it `Average`, and change its call, so it prints:

                    ```text
                    Highest: 6
                    Average: 3.5
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Highest: {Dice.Highest(6)}");
                    Console.WriteLine($"Average: {Dice.Highest(6)}");

                    static class Dice
                    {
                        public static int Highest(int sides) => sides;

                        public static double Highest(int sides) => (sides + 1) / 2.0;
                    }
                    """,
                ExpectedOutput = "Highest: 6\nAverage: 3.5",
                Hint = "The return types are different, but the return type isn't part of the signature. Both are Highest with one int.",
                Solution = """
                    Console.WriteLine($"Highest: {Dice.Highest(6)}");
                    Console.WriteLine($"Average: {Dice.Average(6)}");

                    static class Dice
                    {
                        public static int Highest(int sides) => sides;

                        public static double Average(int sides) => (sides + 1) / 2.0;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is overloading?",
                null,
                ["Several methods sharing one name, with different parameters", "Calling one method too many times", "Giving a method more arguments than it has parameters", "A method that hands back more than one value"],
                0,
                "Overloads share a name but differ in their parameters, and C# picks the one that fits each call's arguments."),
            new QuizQuestion(
                "Which pair can't both be in one class?",
                null,
                ["int Roll(int sides) and double Roll(int sides)", "int Roll(int sides) and int Roll(double sides)", "int Roll(int sides) and int Roll(int sides, int dice)", "int Roll(string name) and int Roll(int sides)"],
                0,
                "The return type isn't part of the signature, so both are Roll with one int. The other pairs differ in their parameters' types or number."),
            new QuizQuestion(
                "Which overload does this call use?",
                "Hit.Show(7.5);  // Hit has Show(int damage) and Show(double damage)",
                ["Show(double damage)", "Show(int damage), after rounding 7.5", "Both, one after the other", "Neither: the call is ambiguous"],
                0,
                "7.5 is a double, and a double can't go into an int parameter, so only Show(double) fits."),
            new QuizQuestion(
                "What is a method's signature?",
                null,
                ["Its name together with its parameters' types, in order", "Its name and its return type", "The comment above it", "The first line of its body"],
                0,
                "The signature is how C# tells overloads apart. Return types and parameter names aren't part of it."),
            new QuizQuestion(
                "Why do this course's overloads go in a class?",
                null,
                ["Methods at the bottom of the file can't share a name: that's CS0128", "Overloads run faster in a class", "Only classes can have methods with parameters", "C# needs public on every overload"],
                0,
                "Methods written among the top-level statements can't share a name, so overloads have to live in a class. Lesson 1.13.6 explains why."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.2.c1", "What is overloading?", "Several methods with the same name but different parameters. C# picks the one that fits the arguments in each call."),
            new RecapCard("1.13.2.c2", "What must be different between two overloads?", "Their parameters: how many there are, their types, or the order of their types. The return type and parameter names don't count."),
            new RecapCard("1.13.2.c3", "Show(int) and Show(double) both exist. Which does Show(7) use?", "Show(int). An exact match on type beats one that needs a conversion."),
            new RecapCard("1.13.2.c4", "How do you avoid writing an overload's work twice?", "Let one overload call another, as Price(item, quantity) => Price(item) * quantity does."),
        ],
    };

    private static LessonContent RefParameters() => new()
    {
        LessonId = "1.13.3",
        Concept = """
            Lesson 1.7.7 showed that a method gets a copy of each argument. Change the parameter, and the caller's variable doesn't notice:

            ```
            int gold = 50;
            Purse.Spend(gold, 15);
            Console.WriteLine(gold);

            static class Purse
            {
                public static void Spend(int gold, int cost)
                {
                    gold -= cost;
                }
            }
            ```

            That prints 50. Usually the fix is to hand the new value back with return. But sometimes a method's whole job is to change the caller's variables, often more than one at once: buying arrows takes gold away and adds arrows. For that, C# has **ref**. It hands the method the caller's own variable, so a change inside the method changes the caller's variable.

            Think of your character sheet. Passing an ordinary argument is handing someone a photocopy: whatever they scribble on it, your sheet stays as it was. Passing with ref is handing over the sheet itself, with a pencil.

            **The same method, with ref:**

            ```
            int gold = 50;
            Purse.Spend(ref gold, 15);
            Console.WriteLine(gold);

            static class Purse
            {
                public static void Spend(ref int gold, int cost)
                {
                    gold -= cost;
                }
            }
            ```

            ```text
            35
            ```

            **Piece by piece:**

            - `ref int gold` in the method's brackets makes `gold` a ref parameter. It isn't a new variable holding a copy: it's another name for the variable the caller passes in.
            - `ref gold` in the call passes the caller's variable itself. You write ref in the call too, on purpose: anyone reading `Purse.Spend(ref gold, 15)` can see that `gold` might change.
            - `gold -= cost;` inside the method changes the caller's `gold`, so the program prints 35.
            - `cost` has no ref, so it's an ordinary parameter holding a copy, as always. Each parameter decides for itself.

            **When to use it.** Most methods should take values in and hand one value back: that's the easiest code to read. Use ref when a method's job is to update the caller's variables, above all when it changes more than one. A method can only return one value, but it can have as many ref parameters as it needs. Swapping two variables, or a purchase that changes both gold and arrows, are good jobs for ref.

            **The rules:**

            1. Write ref in front of the parameter's type, and in front of the argument in every call.
            2. The argument must be a variable, not a value written in the code or a sum.
            3. The variable must already have a value before the call.

            **Common mistakes:**

            - Leaving ref out of the call: **CS1620**, Argument 1 must be passed with the 'ref' keyword.
            - Putting ref in the call when the method's parameter has none: **CS1615**, Argument 1 may not be passed with the 'ref' keyword.
            - Passing a value instead of a variable, as in `Purse.Spend(ref 50, 15)`: **CS1510**, A ref or out value must be an assignable variable. "Assignable" means something you could put a value into with =, which is a variable.
            - Passing a variable that has no value yet: **CS0165**, Use of unassigned local variable 'gold'.
            """,
        UnderTheHood = """
            An ordinary parameter is a new variable with a copy of the argument's value in it. A ref parameter holds no value of its own. It holds where the caller's variable is, and every time the method reads or changes the parameter, it reaches through to that variable. That's why the argument must be a variable: `50`, or `gold + 5`, has no place of its own for the parameter to point at.

            You've seen something like this before. In lesson 1.8.7 a method changed the elements of an array it was given, without ref. That works because an array variable doesn't hold the elements themselves, only where they are, so the method and the caller share one array. An int variable holds the number itself, so without ref a method only ever gets a copy of the number.

            Is ref faster? For an int, no: copying a whole number is about as cheap as anything a computer does. Use ref for what it means, never for speed. Lesson 1.13.5 shows in, which is about speed, for values far bigger than an int.

            ref is part of a method's signature, so `Heal(int health)` and `Heal(ref int health)` count as different overloads. Writing both is allowed, but calls that differ only by ref are easy to misread, so don't.
            """,
        Examples =
        [
            new WorkedExample(
                "A copy, then the real thing",
                """
                int gold = 50;

                Purse.SpendCopy(gold, 15);
                Console.WriteLine($"After SpendCopy: {gold}");

                Purse.Spend(ref gold, 15);
                Console.WriteLine($"After Spend: {gold}");

                static class Purse
                {
                    public static void SpendCopy(int gold, int cost)
                    {
                        gold -= cost;
                    }

                    public static void Spend(ref int gold, int cost)
                    {
                        gold -= cost;
                    }
                }
                """,
                """
                This prints `After SpendCopy: 50` and then `After Spend: 35`.

                The two methods have the same body. The only difference is ref. SpendCopy's `gold` is a new variable with a copy of 50 in it; taking 15 away changes the copy, which is thrown away when the method ends. Spend's `gold` is another name for the caller's `gold`, so taking 15 away changes the real one.

                The method's parameter and the caller's variable are both called `gold` here, but they don't have to be. The parameter could be called `purse`, and `ref gold` would still hand over the caller's `gold`.

                **Try this:** call `Purse.Spend(ref gold, 15)` a second time, and print gold again. It goes down to 20.
                """),
            new WorkedExample(
                "Swapping two heroes",
                """
                string front = "Ayla";
                string back = "Bram";
                Console.WriteLine($"Front: {front}, back: {back}");

                Party.Swap(ref front, ref back);
                Console.WriteLine($"Front: {front}, back: {back}");

                static class Party
                {
                    public static void Swap(ref string first, ref string second)
                    {
                        string held = first;
                        first = second;
                        second = held;
                    }
                }
                """,
                """
                This prints `Front: Ayla, back: Bram`, then `Front: Bram, back: Ayla`.

                Swap changes two of the caller's variables, so it can't do its job with return, which hands back only one value. With two ref parameters it changes both.

                Inside, `held` keeps the first value safe while `first` is overwritten, the way you'd put one cup down to swap two cups between your hands. Without it, both would end up "Bram".

                **Try this:** call Swap twice in a row. The heroes end up where they started.
                """),
            new WorkedExample(
                "Buying arrows",
                """
                int gold = 30;
                int arrows = 5;

                if (Fletcher.Buy(ref gold, ref arrows, 10))
                {
                    Console.WriteLine($"Bought 10. Gold: {gold}, arrows: {arrows}");
                }

                if (!Fletcher.Buy(ref gold, ref arrows, 10))
                {
                    Console.WriteLine($"Too dear. Gold: {gold}, arrows: {arrows}");
                }

                static class Fletcher
                {
                    public static bool Buy(ref int gold, ref int arrows, int count)
                    {
                        int cost = count * 2;
                        if (cost > gold)
                        {
                            return false;
                        }

                        gold -= cost;
                        arrows += count;
                        return true;
                    }
                }
                """,
                """
                This prints `Bought 10. Gold: 10, arrows: 15`, then `Too dear. Gold: 10, arrows: 15`.

                Arrows cost 2 gold each. The first purchase costs 20, which the 30 gold covers, so Buy changes both of the caller's variables and hands back true. The second also costs 20, but only 10 gold is left, so the guard clause (lesson 1.12.5) hands back false before anything changes.

                Buy uses all three ways of talking to its caller: an ordinary parameter for the count, ref parameters for the two values it changes, and a return value to say whether it worked.

                **Try this:** start with 50 gold. Both purchases go through.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 40;
                Potions.Drink(health);
                Console.WriteLine(health);

                static class Potions
                {
                    public static void Drink(int health)
                    {
                        health += 25;
                    }
                }
                """,
                "What does this print?",
                ["40", "65", "25", "Nothing: error CS1620"],
                0,
                "Without ref, Drink's health is a copy. Adding 25 to the copy leaves the caller's health at 40."),
            new PredictQuestion(
                """
                int health = 40;
                Potions.Drink(ref health);
                Console.WriteLine(health);

                static class Potions
                {
                    public static void Drink(ref int health)
                    {
                        health += 25;
                    }
                }
                """,
                "What does this print?",
                ["65", "40", "25", "Nothing: a ref method can't use +="],
                0,
                "With ref, Drink's health is another name for the caller's health, so adding 25 inside the method changes the caller's variable to 65."),
            new PredictQuestion(
                """
                int arrows = 12;
                Quiver.Shoot(arrows, 3);
                Console.WriteLine(arrows);

                static class Quiver
                {
                    public static void Shoot(ref int arrows, int shots)
                    {
                        arrows -= shots;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS1620: the call must say ref arrows", "It prints 9", "It prints 12", "Error CS1510: arrows isn't a variable"],
                0,
                "The parameter is ref, so the call must say so too: Quiver.Shoot(ref arrows, 3). Leaving it out is CS1620."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it stick",
                Prompt = """
                    This program prints `Health: 30`, because Drink only changes its copy. Use ref, in the method and in the call, so it prints:

                    ```text
                    Health: 55
                    ```
                    """,
                StarterCode = """
                    int health = 30;
                    Potions.Drink(health, 25);
                    Console.WriteLine($"Health: {health}");

                    static class Potions
                    {
                        public static void Drink(int health, int amount)
                        {
                            health += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 55",
                MustContain = ["ref int health", "ref health"],
                Hint = "Two changes: ref in front of int health in the method's brackets, and ref in front of health in the call.",
                Solution = """
                    int health = 30;
                    Potions.Drink(ref health, 25);
                    Console.WriteLine($"Health: {health}");

                    static class Potions
                    {
                        public static void Drink(ref int health, int amount)
                        {
                            health += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Take a hit",
                Prompt = """
                    Write a static class called `Combat` with a method `TakeHit` that takes the hero's health by ref and an amount of damage, and takes the damage away, never letting the health go below 0. Start at 30 health, take a hit of 12 and print the health, then take a hit of 25 and print it again:

                    ```text
                    Health: 18
                    Health: 0
                    ```
                    """,
                ExpectedOutput = "Health: 18\nHealth: 0",
                MustContain = ["static class Combat", "ref int", "ref health"],
                MustNotContain = ["18", "Health: 0"],
                Hint = "Inside TakeHit, health = Math.Max(health - damage, 0); keeps it from going below 0.",
                Solution = """
                    int health = 30;
                    Combat.TakeHit(ref health, 12);
                    Console.WriteLine($"Health: {health}");
                    Combat.TakeHit(ref health, 25);
                    Console.WriteLine($"Health: {health}");

                    static class Combat
                    {
                        public static void TakeHit(ref int health, int damage)
                        {
                            health = Math.Max(health - damage, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Level up",
                Prompt = """
                    Write a static class called `Hero` with a method `LevelUp` that takes a level and a max health, both by ref. It adds 1 to the level and 14 to the max health. Start at level 1 with 64 max health, and level up twice, printing after each:

                    ```text
                    Level 2, max health 78
                    Level 3, max health 92
                    ```
                    """,
                ExpectedOutput = "Level 2, max health 78\nLevel 3, max health 92",
                MustContain = ["static class Hero", "ref int"],
                MustNotContain = ["78", "92"],
                Hint = "LevelUp has two ref parameters, and every call passes both variables with ref in front.",
                Solution = """
                    int level = 1;
                    int maxHealth = 64;

                    Hero.LevelUp(ref level, ref maxHealth);
                    Console.WriteLine($"Level {level}, max health {maxHealth}");
                    Hero.LevelUp(ref level, ref maxHealth);
                    Console.WriteLine($"Level {level}, max health {maxHealth}");

                    static class Hero
                    {
                        public static void LevelUp(ref int level, ref int maxHealth)
                        {
                            level++;
                            maxHealth += 14;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Say it in the call",
                Prompt = """
                    This program won't run. Sharpen reports **CS1620**: Argument 1 must be passed with the 'ref' keyword. Fix the call so it prints:

                    ```text
                    Arrows left: 9
                    ```
                    """,
                StarterCode = """
                    int arrows = 12;
                    Quiver.Shoot(arrows, 3);
                    Console.WriteLine($"Arrows left: {arrows}");

                    static class Quiver
                    {
                        public static void Shoot(ref int arrows, int shots)
                        {
                            arrows -= shots;
                        }
                    }
                    """,
                ExpectedOutput = "Arrows left: 9",
                Hint = "The method is fine. ref has to be written in two places: is it in both?",
                Solution = """
                    int arrows = 12;
                    Quiver.Shoot(ref arrows, 3);
                    Console.WriteLine($"Arrows left: {arrows}");

                    static class Quiver
                    {
                        public static void Shoot(ref int arrows, int shots)
                        {
                            arrows -= shots;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: swap",
                Prompt = """
                    Without looking back, write a static class called `Party` with a method `Swap` that swaps two strings, using ref. The leader is Cole and the rear guard is Wren. Print them, swap them, and print them again:

                    ```text
                    Leader: Cole, rear: Wren
                    Leader: Wren, rear: Cole
                    ```
                    """,
                ExpectedOutput = "Leader: Cole, rear: Wren\nLeader: Wren, rear: Cole",
                MustContain = ["static class Party", "ref string"],
                MustNotContain = ["Leader: Cole", "Leader: Wren"],
                Hint = "Swap needs a local variable to hold the first value while the first is overwritten with the second.",
                Solution = """
                    string leader = "Cole";
                    string rear = "Wren";
                    Console.WriteLine($"Leader: {leader}, rear: {rear}");

                    Party.Swap(ref leader, ref rear);
                    Console.WriteLine($"Leader: {leader}, rear: {rear}");

                    static class Party
                    {
                        public static void Swap(ref string first, ref string second)
                        {
                            string held = first;
                            first = second;
                            second = held;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Selling pelts",
                Prompt = """
                    Write a static class called `Trader` with a method `Sell` that takes the hero's gold and pelts, both by ref, and how many pelts she wants to sell. She can't sell more than she has. Each pelt fetches 3 gold. Sell changes both variables and hands back how many pelts were sold. Start with 10 gold and 5 pelts, sell 3, then try to sell 4:

                    ```text
                    Sold 3 pelts. Gold: 19, pelts left: 2
                    Sold 2 pelts. Gold: 25, pelts left: 0
                    ```
                    """,
                ExpectedOutput = "Sold 3 pelts. Gold: 19, pelts left: 2\nSold 2 pelts. Gold: 25, pelts left: 0",
                MustContain = ["static class Trader", "ref int"],
                MustNotContain = ["19", "25"],
                Hint = "Math.Min(count, pelts) is how many can really be sold. Take that many from pelts, add 3 gold for each, and return it.",
                Solution = """
                    int gold = 10;
                    int pelts = 5;

                    int sold = Trader.Sell(ref gold, ref pelts, 3);
                    Console.WriteLine($"Sold {sold} pelts. Gold: {gold}, pelts left: {pelts}");

                    sold = Trader.Sell(ref gold, ref pelts, 4);
                    Console.WriteLine($"Sold {sold} pelts. Gold: {gold}, pelts left: {pelts}");

                    static class Trader
                    {
                        public static int Sell(ref int gold, ref int pelts, int count)
                        {
                            int sold = Math.Min(count, pelts);
                            pelts -= sold;
                            gold += sold * 3;
                            return sold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Return, not ref",
                Prompt = """
                    This works, but a method that changes just one value reads more clearly when it hands the new value back. Change Rest so it takes stamina without ref and returns the new stamina, and store what it hands back. It should still print:

                    ```text
                    Stamina: 30
                    ```
                    """,
                StarterCode = """
                    int stamina = 20;
                    Training.Rest(ref stamina);
                    Console.WriteLine($"Stamina: {stamina}");

                    static class Training
                    {
                        public static void Rest(ref int stamina)
                        {
                            stamina += 10;
                        }
                    }
                    """,
                ExpectedOutput = "Stamina: 30",
                MustContain = ["stamina = Training.Rest(stamina)"],
                MustNotContain = ["ref"],
                Hint = "Rest's return type becomes int, and its body can be one line: => stamina + 10;. The call becomes stamina = Training.Rest(stamina);.",
                Solution = """
                    int stamina = 20;
                    stamina = Training.Rest(stamina);
                    Console.WriteLine($"Stamina: {stamina}");

                    static class Training
                    {
                        public static int Rest(int stamina) => stamina + 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Experience",
                Prompt = """
                    Write a static class called `Hero` with a method `GainXp` that takes the hero's XP and level, both by ref, and an amount of XP to add. After adding it, the hero levels up for as long as she has enough XP: reaching the next level costs 100 × her current level, which is taken from her XP. Each level up prints a line. Start at level 1 with 0 XP, gain 150 XP and print her level and XP, then gain 460 and print them again:

                    ```text
                    Level up! Now level 2.
                    Level 2, XP 50
                    Level up! Now level 3.
                    Level up! Now level 4.
                    Level 4, XP 10
                    ```
                    """,
                ExpectedOutput = "Level up! Now level 2.\nLevel 2, XP 50\nLevel up! Now level 3.\nLevel up! Now level 4.\nLevel 4, XP 10",
                MustContain = ["static class Hero", "ref int"],
                MustNotContain = ["Now level 2", "XP 10", "XP 50"],
                Hint = "Add the amount, then use a while loop: while xp >= 100 * level, take 100 * level away, add 1 to the level and print. Take the XP away before the level goes up.",
                Solution = """
                    int xp = 0;
                    int level = 1;

                    Hero.GainXp(ref xp, ref level, 150);
                    Console.WriteLine($"Level {level}, XP {xp}");
                    Hero.GainXp(ref xp, ref level, 460);
                    Console.WriteLine($"Level {level}, XP {xp}");

                    static class Hero
                    {
                        public static void GainXp(ref int xp, ref int level, int amount)
                        {
                            xp += amount;
                            while (xp >= 100 * level)
                            {
                                xp -= 100 * level;
                                level++;
                                Console.WriteLine($"Level up! Now level {level}.");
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
                Id = "1.13.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1510**: A ref or out value must be an assignable variable. Fix the call so it prints:

                    ```text
                    Gold: 28
                    ```
                    """,
                BrokenCode = """
                    int gold = 40;
                    Purse.Spend(ref 12, gold);
                    Console.WriteLine($"Gold: {gold}");

                    static class Purse
                    {
                        public static void Spend(ref int gold, int cost)
                        {
                            gold -= cost;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 28",
                Hint = "Compare the call's arguments with Spend's parameters, in order. Which one should be the variable?",
                Solution = """
                    int gold = 40;
                    Purse.Spend(ref gold, 12);
                    Console.WriteLine($"Gold: {gold}");

                    static class Purse
                    {
                        public static void Spend(ref int gold, int cost)
                        {
                            gold -= cost;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.3.d2",
                Prompt = """
                    This program should print `Health: 30`, but it prints `Health: 50`. TakeHit works out the right answer, but nothing keeps it. Fix it without using ref:

                    ```text
                    Health: 30
                    ```
                    """,
                BrokenCode = """
                    int health = 50;
                    Combat.TakeHit(health, 20);
                    Console.WriteLine($"Health: {health}");

                    static class Combat
                    {
                        public static int TakeHit(int health, int damage)
                        {
                            return health - damage;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 30",
                Hint = "TakeHit hands back the new health, and line 2 throws it away. Store it in health.",
                Solution = """
                    int health = 50;
                    health = Combat.TakeHit(health, 20);
                    Console.WriteLine($"Health: {health}");

                    static class Combat
                    {
                        public static int TakeHit(int health, int damage)
                        {
                            return health - damage;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does ref do to a parameter?",
                null,
                ["It makes the parameter another name for the caller's variable, so changes reach the caller", "It makes a copy of the argument, as usual", "It stops the method changing the parameter", "It lets the method hand back two return values"],
                0,
                "A ref parameter isn't a copy: it's the caller's own variable under another name."),
            new QuizQuestion(
                "Where must ref be written?",
                null,
                ["In front of the parameter's type, and in front of the argument in every call", "Only in front of the parameter", "Only in the call", "In front of the method's name"],
                0,
                "Both places. Writing it in the call shows anyone reading it that the variable might change."),
            new QuizQuestion(
                "Spend is declared as Spend(ref int gold, int cost). Which call works?",
                null,
                ["Purse.Spend(ref gold, 5);", "Purse.Spend(gold, 5);", "Purse.Spend(ref 40, 5);", "Purse.Spend(ref gold + 5, 5);"],
                0,
                "The ref argument must be a variable, with ref in front. Leaving ref off is CS1620, and a value or a sum is CS1510."),
            new QuizQuestion(
                "When is ref a good choice?",
                null,
                ["When a method's job is to change the caller's variables, especially more than one", "Whenever a method has a parameter", "To make every method faster", "When a method hands back a value with return"],
                0,
                "For one new value, return is clearer. ref suits methods like Swap, or a purchase that changes gold and arrows together."),
            new QuizQuestion(
                "What does this print?",
                "int a = 1;\nCounter.Bump(ref a);\nCounter.Bump(ref a);\nConsole.WriteLine(a);\n\nstatic class Counter\n{\n    public static void Bump(ref int n) => n++;\n}",
                ["3", "1", "2", "Nothing: a => method can't use ref"],
                0,
                "Each call adds 1 to the caller's a through the ref parameter, so it goes from 1 to 2 to 3."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.3.c1", "What does ref do?", "It hands a method the caller's own variable, so a change inside the method changes the caller's variable."),
            new RecapCard("1.13.3.c2", "Where is ref written?", "In front of the parameter's type, and in front of the argument in every call."),
            new RecapCard("1.13.3.c3", "What can you pass as a ref argument?", "Only a variable that already has a value: not a value written in the code or a sum (CS1510)."),
            new RecapCard("1.13.3.c4", "Return or ref?", "Return when a method works out one new value. ref when its job is to change the caller's variables, especially several."),
        ],
    };

    private static LessonContent OutParameters() => new()
    {
        LessonId = "1.13.4",
        Concept = """
            Sometimes a method works out more than one answer. Splitting a hoard among the party gives each hero's share and the gold left over. A return statement can only hand back one value, though. You've already met the way round this, in lesson 1.4.8: `int.TryParse(text, out int number)` hands back true or false, and fills in `number` as well.

            Now you'll write methods like that. An **out parameter** is a parameter the method must fill in before it finishes. It's a way of giving back more than one value.

            Think of a form with empty boxes. You hand the clerk the blank form; she fills in every box and hands it back. You don't write anything in the boxes first, and she can't hand it back with a box left empty.

            **A method with two out parameters:**

            ```
            Loot.Split(50, 3, out int share, out int leftover);
            Console.WriteLine($"Each hero gets {share} gold, with {leftover} left over.");

            static class Loot
            {
                public static void Split(int gold, int heroes, out int share, out int leftover)
                {
                    share = gold / heroes;
                    leftover = gold % heroes;
                }
            }
            ```

            ```text
            Each hero gets 16 gold, with 2 left over.
            ```

            **Piece by piece:**

            - `out int share` in the method's brackets makes `share` an out parameter. Like a ref parameter, it's another name for one of the caller's variables, but the method can't use its value until it has given it one.
            - The body must give every out parameter a value before it finishes. Here, `share` gets each hero's share and `leftover` the remainder, as in lesson 1.10.1.
            - `out int share` in the call declares a new variable, right there in the brackets, for the method to fill in. After the call it holds 16. That's exactly how you've been calling int.TryParse.

            **The Try pattern.** A method that might fail can hand back true or false, and give its result through an out parameter, just as int.TryParse does. Start its name with Try:

            ```
            public static bool TryFindPrice(string item, out int price)
            {
                price = item switch
                {
                    "rope" => 3,
                    "lantern" => 12,
                    _ => 0,
                };
                return price > 0;
            }
            ```

            The caller asks in an if statement, `if (Shop.TryFindPrice(item, out int price))`, and uses `price` only when the answer is true. When it fails, the method still fills in `price`, with 0, because every out parameter must be filled in.

            **Ignoring an answer.** When you don't need one of the values, pass a discard (lesson 1.12.2): `Loot.Split(50, 3, out int share, out _);`. The value is filled in and thrown away.

            **The rules:**

            1. Write out in front of the parameter's type, and in front of the argument in every call.
            2. The method must give every out parameter a value before it returns, on every path through it.
            3. The method can't read an out parameter until it has given it a value.
            4. The caller's variable doesn't need a value first. Declare it in the call, as in `out int share`, or pass one you declared earlier, as in `out share`.

            **Common mistakes:**

            - A path through the method that doesn't fill in an out parameter: **CS0177**, The out parameter 'price' must be assigned to before control leaves the current method.
            - Reading an out parameter before giving it a value, such as `total += roll;` when `total` is an out parameter: **CS0269**, Use of unassigned out parameter 'total'.
            - Leaving out out in the call: **CS1620**, Argument 3 must be passed with the 'out' keyword.
            """,
        UnderTheHood = """
            Underneath, out works just like ref: the method is handed where the caller's variable is, and writes straight into it. The differences are rules the compiler checks. With ref, the caller must give the variable a value first, and the method may read it straight away. With out, the caller needn't, and the method must write to it before reading it or returning. Those rules promise that after the call, every out variable holds a value the method chose.

            That's how int.TryParse can always give you a number, even when the text isn't one: when it hands back false, it still fills in its out parameter, with 0.

            .NET uses out in many places, mostly for the Try pattern: double.TryParse and the other TryParse methods from lesson 1.11.5 all work this way. There's also `Math.DivRem(50, 3, out int remainder)`, which hands back 16 and fills in the remainder, 2, much like your Split.

            Out parameters are one way to hand back several values. Unit 1.16 shows tuples, which group several values into one and are often tidier when there's no true or false to hand back.
            """,
        Examples =
        [
            new WorkedExample(
                "Splitting the hoard",
                """
                Loot.Split(50, 3, out int share, out int leftover);
                Console.WriteLine($"Each hero gets {share} gold, with {leftover} left over.");

                static class Loot
                {
                    public static void Split(int gold, int heroes, out int share, out int leftover)
                    {
                        share = gold / heroes;
                        leftover = gold % heroes;
                    }
                }
                """,
                """
                This prints `Each hero gets 16 gold, with 2 left over.`

                Split is void: it doesn't hand back anything with return. Its two answers come back through its out parameters instead. 50 / 3 is 16 with integer division, and 50 % 3 is the 2 that's left.

                The call declares `share` and `leftover` inside its own brackets, and from the next line on they're ordinary variables holding the answers.

                **Try this:** split 50 gold among 4 heroes instead. Each gets 12, with 2 left over.
                """),
            new WorkedExample(
                "Try to find a price",
                """
                string[] wanted = ["rope", "saddle", "lantern"];
                foreach (string item in wanted)
                {
                    if (Shop.TryFindPrice(item, out int price))
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    else
                    {
                        Console.WriteLine($"{item}: not sold here");
                    }
                }

                static class Shop
                {
                    public static bool TryFindPrice(string item, out int price)
                    {
                        price = item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            "lantern" => 12,
                            _ => 0,
                        };
                        return price > 0;
                    }
                }
                """,
                """
                This prints `rope: 3 gold`, `saddle: not sold here` and `lantern: 12 gold`.

                TryFindPrice follows the Try pattern: true or false comes back through return, and the price through the out parameter. The if statement asks the question and receives the price in one go, exactly like `if (int.TryParse(text, out int number))`.

                For a saddle, the switch expression gives 0, so `price` is filled in with 0 and the method hands back false. The else part never uses the price.

                **Try this:** add `"saddle" => 40,` to the switch expression, and run it again.
                """),
            new WorkedExample(
                "Lowest and highest",
                """
                int[] rolls = [4, 11, 7, 2, 9];
                Dice.LowAndHigh(rolls, out int lowest, out int highest);
                Console.WriteLine($"Lowest: {lowest}, highest: {highest}");

                static class Dice
                {
                    public static void LowAndHigh(int[] rolls, out int lowest, out int highest)
                    {
                        lowest = rolls[0];
                        highest = rolls[0];
                        foreach (int roll in rolls)
                        {
                            lowest = Math.Min(lowest, roll);
                            highest = Math.Max(highest, roll);
                        }
                    }
                }
                """,
                """
                This prints `Lowest: 2, highest: 11`.

                The method gives both out parameters a value straight away, the first roll, before the loop reads them. Then each roll can only make `lowest` lower or `highest` higher. It's the search from lesson 1.8.6, finding two answers in one trip through the array.

                Change the first line of the body to `lowest = Math.Min(lowest, rolls[0]);` and the compiler stops you with CS0269: `lowest` would be read before it had a value.

                **Try this:** add a third out parameter, `total`, that adds up all the rolls. Remember to start it at 0 before the loop.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Loot.Split(10, 4, out int share, out int leftover);
                Console.WriteLine($"{share} {leftover}");

                static class Loot
                {
                    public static void Split(int gold, int heroes, out int share, out int leftover)
                    {
                        share = gold / heroes;
                        leftover = gold % heroes;
                    }
                }
                """,
                "What does this print?",
                ["2 2", "2.5 0", "2 0", "Nothing: a void method can't hand back answers"],
                0,
                "10 / 4 is 2 with integer division, and 10 % 4 is 2. Both come back through the out parameters."),
            new PredictQuestion(
                """
                Console.WriteLine(Dice.Judge(20, out int bonus));

                static class Dice
                {
                    public static string Judge(int roll, out int bonus)
                    {
                        if (roll == 20)
                        {
                            bonus = 10;
                            return "critical";
                        }
                        return "hit";
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0177: the path that returns \"hit\" never fills in bonus", "It prints critical", "It prints hit", "Error CS0269: bonus is read before it has a value"],
                0,
                "Every path through the method must fill in every out parameter, even a path this call wouldn't take. The compiler checks them all."),
            new PredictQuestion(
                """
                Shop.TryFindPrice("saddle", out int price);
                Console.WriteLine(price);

                static class Shop
                {
                    public static bool TryFindPrice(string item, out int price)
                    {
                        price = item == "rope" ? 3 : 0;
                        return price > 0;
                    }
                }
                """,
                "What does this print?",
                ["0", "Nothing: price has no value when the method hands back false", "3", "False"],
                0,
                "The method must fill in price on every path, so after the call it always has a value. For a saddle, that's 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill in the boxes",
                Prompt = """
                    This program won't run. Sharpen reports **CS0177**: The out parameter 'each' must be assigned to before control leaves the current method. Fill in ShareArrows's body: each archer's share of the arrows goes in `each`, and what's left over goes in `spare`. It should print:

                    ```text
                    Each archer gets 5, with 3 spare.
                    ```
                    """,
                StarterCode = """
                    Camp.ShareArrows(23, 4, out int each, out int spare);
                    Console.WriteLine($"Each archer gets {each}, with {spare} spare.");

                    static class Camp
                    {
                        public static void ShareArrows(int arrows, int archers, out int each, out int spare)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Each archer gets 5, with 3 spare.",
                MustContain = ["arrows / archers", "arrows % archers"],
                Hint = "Give each out parameter a value: integer division for each archer's share, and the remainder for the spare arrows.",
                Solution = """
                    Camp.ShareArrows(23, 4, out int each, out int spare);
                    Console.WriteLine($"Each archer gets {each}, with {spare} spare.");

                    static class Camp
                    {
                        public static void ShareArrows(int arrows, int archers, out int each, out int spare)
                        {
                            each = arrows / archers;
                            spare = arrows % archers;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Hours and minutes",
                Prompt = """
                    Write a static class called `Clock` with a method `Split` that takes a number of minutes and fills in two out parameters: the whole hours, and the minutes left over. The ride to Greywater takes 135 minutes:

                    ```text
                    The ride takes 2 hours and 15 minutes.
                    ```
                    """,
                ExpectedOutput = "The ride takes 2 hours and 15 minutes.",
                MustContain = ["static class Clock", "out int"],
                MustNotContain = ["2 hours", "15 minutes"],
                Hint = "An hour is 60 minutes: divide by 60 for the hours, and take the remainder with % for the minutes left.",
                Solution = """
                    Clock.Split(135, out int hours, out int minutes);
                    Console.WriteLine($"The ride takes {hours} hours and {minutes} minutes.");

                    static class Clock
                    {
                        public static void Split(int totalMinutes, out int hours, out int minutes)
                        {
                            hours = totalMinutes / 60;
                            minutes = totalMinutes % 60;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Try the armoury",
                Prompt = """
                    Write a static class called `Armoury` with a method `TryFindArmour` that takes an item's name. It hands back true if the armoury has it, with its armour through an out parameter: `helm` 4, `shield` 6 and `mail` 9. For anything else it hands back false, with 0. Look for a shield, then a cape:

                    ```text
                    shield: armour 6
                    cape: not in the armoury
                    ```
                    """,
                ExpectedOutput = "shield: armour 6\ncape: not in the armoury",
                MustContain = ["static class Armoury", "bool TryFindArmour(", "out int"],
                MustNotContain = ["armour 6"],
                Hint = "Fill in the armour with a switch expression, then return armour > 0. The caller asks inside an if statement, with out int armour.",
                Solution = """
                    string[] wanted = ["shield", "cape"];
                    foreach (string item in wanted)
                    {
                        if (Armoury.TryFindArmour(item, out int armour))
                        {
                            Console.WriteLine($"{item}: armour {armour}");
                        }
                        else
                        {
                            Console.WriteLine($"{item}: not in the armoury");
                        }
                    }

                    static class Armoury
                    {
                        public static bool TryFindArmour(string item, out int armour)
                        {
                            armour = item switch
                            {
                                "helm" => 4,
                                "shield" => 6,
                                "mail" => 9,
                                _ => 0,
                            };
                            return armour > 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Only the share",
                Prompt = """
                    Write a static class called `Loot` with a `Split` method like the lesson's: gold and a number of heroes in, each hero's share and the leftover out. This time the leftover goes to the temple, so the caller doesn't need it: pass a discard for it. Split 70 gold among 4 heroes:

                    ```text
                    Each hero gets 17 gold.
                    ```
                    """,
                ExpectedOutput = "Each hero gets 17 gold.",
                MustContain = ["static class Loot", "out _"],
                MustNotContain = ["17"],
                Hint = "Split still has two out parameters and must fill in both. Only the call changes: out int share, out _.",
                Solution = """
                    Loot.Split(70, 4, out int share, out _);
                    Console.WriteLine($"Each hero gets {share} gold.");

                    static class Loot
                    {
                        public static void Split(int gold, int heroes, out int share, out int leftover)
                        {
                            share = gold / heroes;
                            leftover = gold % heroes;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: reading a level",
                Prompt = """
                    Without looking back, write a static class called `Reader` with a method `TryReadLevel`. It takes some text and hands back true only if the text is a whole number from 1 to 60, giving the level through an out parameter. Use int.TryParse inside it. Then ask for a level three times, and answer each one.

                    If the player types `12`, `seventy` and `75`:

                    ```text
                    Level?
                    Level 12 it is.
                    Level?
                    That isn't a level from 1 to 60.
                    Level?
                    That isn't a level from 1 to 60.
                    ```
                    """,
                Input = ["12", "seventy", "75"],
                ExpectedOutput = "Level?\nLevel 12 it is.\nLevel?\nThat isn't a level from 1 to 60.\nLevel?\nThat isn't a level from 1 to 60.",
                MustContain = ["static class Reader", "TryReadLevel(", "int.TryParse("],
                Hint = "Pass the method's own out parameter on to int.TryParse, which fills it in for you. Then the answer is true only if the parse worked and the level is from 1 to 60: two checks joined with &&.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine("Level?");
                        string text = Console.ReadLine() ?? "";
                        if (Reader.TryReadLevel(text, out int level))
                        {
                            Console.WriteLine($"Level {level} it is.");
                        }
                        else
                        {
                            Console.WriteLine("That isn't a level from 1 to 60.");
                        }
                    }

                    static class Reader
                    {
                        public static bool TryReadLevel(string text, out int level) =>
                            int.TryParse(text, out level) && level is >= 1 and <= 60;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every path",
                Prompt = """
                    This program won't run. Sharpen reports **CS0177**: The out parameter 'bonus' must be assigned to before control leaves the current method. One path through Judge hands back its answer without filling in `bonus`. A fumble's bonus is -5. Fix it so it prints:

                    ```text
                    20: critical, bonus 10
                    12: hit, bonus 0
                    1: fumble, bonus -5
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [20, 12, 1];
                    foreach (int roll in rolls)
                    {
                        string result = Dice.Judge(roll, out int bonus);
                        Console.WriteLine($"{roll}: {result}, bonus {bonus}");
                    }

                    static class Dice
                    {
                        public static string Judge(int roll, out int bonus)
                        {
                            if (roll == 20)
                            {
                                bonus = 10;
                                return "critical";
                            }
                            if (roll == 1)
                            {
                                return "fumble";
                            }
                            bonus = 0;
                            return "hit";
                        }
                    }
                    """,
                ExpectedOutput = "20: critical, bonus 10\n12: hit, bonus 0\n1: fumble, bonus -5",
                MustContain = ["bonus = -5;"],
                Hint = "Follow each return statement back up through the method. Which one is reached without a line that gives bonus a value?",
                Solution = """
                    int[] rolls = [20, 12, 1];
                    foreach (int roll in rolls)
                    {
                        string result = Dice.Judge(roll, out int bonus);
                        Console.WriteLine($"{roll}: {result}, bonus {bonus}");
                    }

                    static class Dice
                    {
                        public static string Judge(int roll, out int bonus)
                        {
                            if (roll == 20)
                            {
                                bonus = 10;
                                return "critical";
                            }
                            if (roll == 1)
                            {
                                bonus = -5;
                                return "fumble";
                            }
                            bonus = 0;
                            return "hit";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sum up the rolls",
                Prompt = """
                    Write a static class called `Dice` with a method `Summary` that takes an array of rolls and fills in three out parameters: the lowest roll, the highest roll and the total. Use it on the rolls `[6, 2, 5, 3, 6]`:

                    ```text
                    Lowest 2, highest 6, total 22
                    ```
                    """,
                ExpectedOutput = "Lowest 2, highest 6, total 22",
                MustContain = ["static class Dice", "out int"],
                MustNotContain = ["22"],
                Hint = "Give all three a value before the loop: the first roll for lowest and highest, and 0 for the total. Then one foreach updates all three.",
                Solution = """
                    int[] rolls = [6, 2, 5, 3, 6];
                    Dice.Summary(rolls, out int lowest, out int highest, out int total);
                    Console.WriteLine($"Lowest {lowest}, highest {highest}, total {total}");

                    static class Dice
                    {
                        public static void Summary(int[] rolls, out int lowest, out int highest, out int total)
                        {
                            lowest = rolls[0];
                            highest = rolls[0];
                            total = 0;
                            foreach (int roll in rolls)
                            {
                                lowest = Math.Min(lowest, roll);
                                highest = Math.Max(highest, roll);
                                total += roll;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Reading orders",
                Prompt = """
                    At the counter, the player types orders such as `buy rope 3`. Write a static class called `Orders` with a method `TryRead` that takes the typed text and hands back true for a good order, giving the item and the quantity through two out parameters. A good order is three words with single spaces between them: `buy`, an item, and a whole number above 0. For a bad order it hands back false, with an empty item and 0. Ask for an order four times, with `Order?`, and answer each one.

                    If the player types `buy rope 3`, `buy torch`, `buy lantern two` and `buy torch 5`:

                    ```text
                    Order?
                    You order rope x3.
                    Order?
                    The clerk frowns: buy, an item, then how many.
                    Order?
                    The clerk frowns: buy, an item, then how many.
                    Order?
                    You order torch x5.
                    ```
                    """,
                Input = ["buy rope 3", "buy torch", "buy lantern two", "buy torch 5"],
                ExpectedOutput = "Order?\nYou order rope x3.\nOrder?\nThe clerk frowns: buy, an item, then how many.\nOrder?\nThe clerk frowns: buy, an item, then how many.\nOrder?\nYou order torch x5.",
                MustContain = ["static class Orders", "out string", "out int"],
                Hint = "Split the text on ' '. If there are 3 words, the first is buy, and int.TryParse can read the third as a number above 0, fill in the item and return true. Otherwise fill in \"\" and 0, and return false.",
                Solution = """
                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine("Order?");
                        string text = Console.ReadLine() ?? "";
                        if (Orders.TryRead(text, out string item, out int quantity))
                        {
                            Console.WriteLine($"You order {item} x{quantity}.");
                        }
                        else
                        {
                            Console.WriteLine("The clerk frowns: buy, an item, then how many.");
                        }
                    }

                    static class Orders
                    {
                        public static bool TryRead(string text, out string item, out int quantity)
                        {
                            string[] words = text.Split(' ');
                            if (words.Length == 3 && words[0] == "buy" && int.TryParse(words[2], out quantity) && quantity > 0)
                            {
                                item = words[1];
                                return true;
                            }

                            item = "";
                            quantity = 0;
                            return false;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0269**: Use of unassigned out parameter 'total', and CS0177 with it. Fix Tally so it prints:

                    ```text
                    Total damage: 24
                    ```
                    """,
                BrokenCode = """
                    int[] hits = [7, 12, 5];
                    Combat.Tally(hits, out int total);
                    Console.WriteLine($"Total damage: {total}");

                    static class Combat
                    {
                        public static void Tally(int[] hits, out int total)
                        {
                            foreach (int hit in hits)
                            {
                                total += hit;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Total damage: 24",
                Hint = "total += hit reads total before adding to it. What should a running total start at, before the loop?",
                Solution = """
                    int[] hits = [7, 12, 5];
                    Combat.Tally(hits, out int total);
                    Console.WriteLine($"Total damage: {total}");

                    static class Combat
                    {
                        public static void Tally(int[] hits, out int total)
                        {
                            total = 0;
                            foreach (int hit in hits)
                            {
                                total += hit;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS1620**: Argument 4 must be passed with the 'out' keyword. Fix the call so it prints:

                    ```text
                    Share 13, leftover 1
                    ```
                    """,
                BrokenCode = """
                    int share;
                    int leftover;
                    Loot.Split(40, 3, out share, leftover);
                    Console.WriteLine($"Share {share}, leftover {leftover}");

                    static class Loot
                    {
                        public static void Split(int gold, int heroes, out int share, out int leftover)
                        {
                            share = gold / heroes;
                            leftover = gold % heroes;
                        }
                    }
                    """,
                ExpectedOutput = "Share 13, leftover 1",
                Hint = "Every out parameter needs out in the call too. Count the arguments: which is the fourth?",
                Solution = """
                    int share;
                    int leftover;
                    Loot.Split(40, 3, out share, out leftover);
                    Console.WriteLine($"Share {share}, leftover {leftover}");

                    static class Loot
                    {
                        public static void Split(int gold, int heroes, out int share, out int leftover)
                        {
                            share = gold / heroes;
                            leftover = gold % heroes;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What must a method do with each of its out parameters?",
                null,
                ["Give it a value before it returns, on every path through the method", "Read it first, then change it", "Hand it back with return", "Nothing: out parameters are optional"],
                0,
                "The compiler checks every path. One that returns without filling in an out parameter is CS0177."),
            new QuizQuestion(
                "What does this print?",
                "Loot.Split(17, 5, out int share, out int leftover);\nConsole.WriteLine($\"{share} {leftover}\");\n\n// Split fills in share = gold / heroes and leftover = gold % heroes",
                ["3 2", "3.4 0", "3 0", "17 5"],
                0,
                "17 / 5 is 3 with integer division, and 17 % 5 is 2."),
            new QuizQuestion(
                "Why does int.TryParse use an out parameter?",
                null,
                ["Its return value is true or false, so the number needs another way back", "Because out makes it faster", "So that it can change the text you pass in", "Because methods can't return an int"],
                0,
                "It has two answers: whether the text was a number, and the number. return carries one; the out parameter carries the other."),
            new QuizQuestion(
                "What does out _ do in a call?",
                null,
                ["Lets the method fill in a value that the caller then throws away", "Skips the out parameter, so the method doesn't fill it in", "Declares a variable called _ to use later", "Passes 0 into the method"],
                0,
                "The method still fills in the value, as every out parameter must be. The discard just means the caller doesn't keep it."),
            new QuizQuestion(
                "For the caller, what's the difference between ref and out?",
                null,
                ["A ref variable needs a value before the call; an out variable doesn't", "An out variable needs a value before the call; a ref variable doesn't", "Only ref is written in the call", "There's no difference at all"],
                0,
                "With out, the method promises to fill the variable in, so it can even be declared in the call. With ref, the method may read it, so it must have a value first."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.4.c1", "What is an out parameter?", "A parameter the method must fill in before it finishes: a way to give back more than one value."),
            new RecapCard("1.13.4.c2", "What is the Try pattern?", "A method named Try... that hands back true or false, and its result through an out parameter, like int.TryParse."),
            new RecapCard("1.13.4.c3", "How do you ignore a value an out parameter gives back?", "Pass a discard: out _. The method fills it in, and it's thrown away."),
            new RecapCard("1.13.4.c4", "ref or out: which needs a value before the call?", "ref. An out variable can be declared in the call with no value, because the method must fill it in."),
        ],
    };

    private static LessonContent InAndParams() => new()
    {
        LessonId = "1.13.5",
        Concept = """
            Some methods are happy with any number of arguments. The total of the dice rolled this turn might add up two rolls, or five, or none at all. You could make every caller build an array first, as in `Dice.Total([4, 6])`, but C# can do that for them.

            Put **params** on the last parameter, and callers can pass any number of arguments for it, which arrive in the method as an array. Think of a herald at a feast. He doesn't need one speech for a single guest and another for ten: he announces whoever is in the line, however long it is, and if nobody comes, the line is simply empty.

            **A method that takes any number of rolls:**

            ```
            Console.WriteLine(Dice.Total(4, 6));
            Console.WriteLine(Dice.Total(5, 1, 6, 2));
            Console.WriteLine(Dice.Total());

            static class Dice
            {
                public static int Total(params int[] rolls)
                {
                    int sum = 0;
                    foreach (int roll in rolls)
                    {
                        sum += roll;
                    }
                    return sum;
                }
            }
            ```

            ```text
            10
            14
            0
            ```

            **Piece by piece:**

            - `params int[] rolls` is an ordinary int array parameter, with params in front.
            - `Dice.Total(4, 6)` lists the rolls one by one. C# gathers them into an array, `[4, 6]`, and that's what `rolls` holds.
            - Inside the method, `rolls` is just an array: foreach, Length and `rolls[0]` all work as in unit 1.8.
            - `Dice.Total()` passes nothing, so `rolls` is an empty array, with a Length of 0. The loop doesn't run, and the total is 0.

            **The rules for params:**

            1. It goes on the last parameter, and a method can have only one. Ordinary parameters come first, as in `Announce(string place, params string[] guests)`.
            2. Its type is an array, such as `int[]` or `string[]`.
            3. Callers can list values, pass none, or pass an array they already have: `Dice.Total(lastTurn)` hands over the array `lastTurn` as it is.
            4. With no arguments, the array is empty, never missing. Check its Length before reading `rolls[0]`.

            **in: read it, but don't change it.** The other word in this lesson is much rarer. An **in parameter** is passed like ref, without making a copy, but the method promises not to change it:

            ```
            public static int Armour(in int baseArmour, int bonus) => baseArmour + bonus;
            ```

            The method can read `baseArmour` but not change it. Callers don't have to write in: `Gear.Armour(plate, 3)` works. Passing without a copy only saves time for big values, far bigger than an int, which you'll make in Part 2. For now, recognise in when you meet it in other people's code; your own code won't need it yet.

            **Common mistakes:**

            - params on a parameter that isn't the last one: **CS0231**, A params parameter must be the last parameter in a parameter list.
            - params on a type that isn't an array, such as `params int count`: **CS0225**.
            - Reading `rolls[0]` when the call passed nothing. The compiler can't see that coming, so the program stops with an IndexOutOfRangeException, as in lesson 1.8.3.
            - Changing an in parameter: **CS8331**, whose message ends: because it is a readonly variable.
            """,
        UnderTheHood = """
            params is the compiler's work. When it sees `Dice.Total(5, 1, 6, 2)`, it writes the code to make a new array holding 5, 1, 6 and 2, and passes that, just as if you'd written `Dice.Total([5, 1, 6, 2])`. The method itself is an ordinary method that takes an array: params only lets callers skip building it.

            You've used params methods already. `string.Join(", ", "Ayla", "Bram", "Cole")` works because one of Join's overloads takes its values with params, and so do some of Console.WriteLine's. Since C# 13, params can also be used with some other kinds of collection, not only arrays.

            When a call fits an overload without needing params, that overload wins. So a class can have `Announce(string guest)` for the common case and `Announce(params string[] guests)` for the rest, and a call with one name picks the first.

            An in parameter, like a ref parameter, is handed where the caller's value is instead of a copy of it. For an int that saves nothing, because an int is as quick to copy as that is to pass. But some values you'll make in Part 2 are dozens of bytes long, and copying one on every call adds up. in skips the copy, and the compiler makes sure the method can't change the caller's value through it.
            """,
        Examples =
        [
            new WorkedExample(
                "Any number of rolls",
                """
                Console.WriteLine(Dice.Total(4, 6));
                Console.WriteLine(Dice.Total(5, 1, 6, 2));
                Console.WriteLine(Dice.Total());

                static class Dice
                {
                    public static int Total(params int[] rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                }
                """,
                """
                This prints 10, 14 and 0.

                Each call lists as many rolls as it likes. C# gathers them into an array for `rolls`, and the method adds them up with foreach, as in lesson 1.8.6. The last call passes nothing, so `rolls` is empty and the total stays at 0.

                **Try this:** add a call with eight rolls. The method doesn't need to change at all.
                """),
            new WorkedExample(
                "An ordinary parameter first",
                """
                Herald.Announce("the Sleeping Fox", "Ayla", "Bram");
                Herald.Announce("the Ashen Gate");

                static class Herald
                {
                    public static void Announce(string place, params string[] guests)
                    {
                        if (guests.Length == 0)
                        {
                            Console.WriteLine($"Nobody arrives at {place}.");
                            return;
                        }

                        Console.WriteLine($"Arriving at {place}: {string.Join(", ", guests)}");
                    }
                }
                """,
                """
                This prints `Arriving at the Sleeping Fox: Ayla, Bram` and `Nobody arrives at the Ashen Gate.`

                The first argument always goes into `place`. Whatever comes after it goes into the `guests` array: two names in the first call, none in the second.

                The guard clause checks Length before anything else, so an empty line of guests gets its own message.

                **Try this:** announce four guests at the Grey Goose.
                """),
            new WorkedExample(
                "An array you already have",
                """
                int[] lastTurn = [3, 5, 2];
                Console.WriteLine(Dice.Highest(lastTurn));
                Console.WriteLine(Dice.Highest(4, 9));
                Console.WriteLine(Dice.Highest());

                static class Dice
                {
                    public static int Highest(params int[] rolls)
                    {
                        if (rolls.Length == 0)
                        {
                            return 0;
                        }

                        int best = rolls[0];
                        foreach (int roll in rolls)
                        {
                            best = Math.Max(best, roll);
                        }
                        return best;
                    }
                }
                """,
                """
                This prints 5, 9 and 0.

                The first call passes an array that already exists, and params lets it go straight in. The second lists two values, which C# gathers into a new array. The third passes nothing.

                Highest reads `rolls[0]`, so it checks Length first. Without that check, the third call would stop the program with an IndexOutOfRangeException.

                **Try this:** take out the Length check, and run it to see the exception.
                """),
            new WorkedExample(
                "A parameter you can only read",
                """
                int plate = 8;
                Console.WriteLine(Gear.Armour(plate, 3));
                Console.WriteLine(plate);

                static class Gear
                {
                    public static int Armour(in int baseArmour, int bonus) => baseArmour + bonus;
                }
                """,
                """
                This prints 11 and then 8.

                `in int baseArmour` hands the method the caller's `plate` without copying it, but Armour can only read it. The call doesn't need to say in.

                **Try this:** give Armour braces and a first line `baseArmour += bonus;`. The compiler refuses with CS8331: an in parameter can't be changed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Party.Count());
                Console.WriteLine(Party.Count("Ayla", "Bram", "Cole"));

                static class Party
                {
                    public static int Count(params string[] names) => names.Length;
                }
                """,
                "What does this print?",
                ["0, then 3", "Nothing: error CS7036, because Count() has no argument", "1, then 3", "0, then 1"],
                0,
                "With no arguments, names is an empty array, so its Length is 0. Three names make an array of three."),
            new PredictQuestion(
                """
                Log.Round("Ayla strikes.", 1);

                static class Log
                {
                    public static void Round(params string[] events, int round)
                    {
                        Console.WriteLine($"Round {round}: {events.Length} events");
                    }
                }
                """,
                "Why won't this compile?",
                ["params must go on the last parameter: CS0231", "A method can't have both params and an int", "params arrays can't hold strings", "The call needs square brackets"],
                0,
                "Ordinary parameters come first and the params one last, so that C# knows where the listed values stop."),
            new PredictQuestion(
                """
                Console.WriteLine(Gear.Armour(8, 3));

                static class Gear
                {
                    public static int Armour(in int baseArmour, int bonus)
                    {
                        baseArmour += bonus;
                        return baseArmour;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS8331: an in parameter can't be changed", "It prints 11", "It prints 8", "Error CS1620: the call must say in"],
                0,
                "An in parameter is read-only inside the method. Writing in at the call is optional, so that isn't the problem."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Any number of rolls",
                Prompt = """
                    This program won't run. Sharpen reports **CS1501**: No overload for method 'Total' takes 2 arguments. Change one thing in Total so these calls work, and it prints:

                    ```text
                    7
                    13
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Dice.Total(3, 4));
                    Console.WriteLine(Dice.Total(6, 6, 1));

                    static class Dice
                    {
                        public static int Total(int[] rolls)
                        {
                            int sum = 0;
                            foreach (int roll in rolls)
                            {
                                sum += roll;
                            }
                            return sum;
                        }
                    }
                    """,
                ExpectedOutput = "7\n13",
                MustContain = ["params int[] rolls"],
                Hint = "One word in front of the parameter's type lets callers list the values one by one.",
                Solution = """
                    Console.WriteLine(Dice.Total(3, 4));
                    Console.WriteLine(Dice.Total(6, 6, 1));

                    static class Dice
                    {
                        public static int Total(params int[] rolls)
                        {
                            int sum = 0;
                            foreach (int roll in rolls)
                            {
                                sum += roll;
                            }
                            return sum;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the party",
                Prompt = """
                    Write a static class called `Party` with a method `Describe` that takes any number of names with params, and prints how many heroes there are and who they are: `hero` for one and `heroes` for more. Call it with Ayla, Bram and Cole, then with just Wren:

                    ```text
                    3 heroes: Ayla, Bram, Cole
                    1 hero: Wren
                    ```
                    """,
                ExpectedOutput = "3 heroes: Ayla, Bram, Cole\n1 hero: Wren",
                MustContain = ["static class Party", "params string[]"],
                MustNotContain = ["3 heroes", "1 hero"],
                Hint = "names.Length is how many there are, and string.Join(\", \", names) lists them. The conditional operator picks hero or heroes.",
                Solution = """
                    Party.Describe("Ayla", "Bram", "Cole");
                    Party.Describe("Wren");

                    static class Party
                    {
                        public static void Describe(params string[] names)
                        {
                            string word = names.Length == 1 ? "hero" : "heroes";
                            Console.WriteLine($"{names.Length} {word}: {string.Join(", ", names)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The best roll",
                Prompt = """
                    Write a static class called `Dice` with a method `Highest` that takes any number of rolls with params and hands back the highest, or 0 when there are none. Print the highest of 3, 11 and 7, then of just 5, then of no rolls at all:

                    ```text
                    11
                    5
                    0
                    ```
                    """,
                ExpectedOutput = "11\n5\n0",
                MustContain = ["static class Dice", "params int[]", "Dice.Highest()"],
                Hint = "Check rolls.Length first and return 0 for an empty array. Then start with rolls[0] and keep the biggest with Math.Max.",
                Solution = """
                    Console.WriteLine(Dice.Highest(3, 11, 7));
                    Console.WriteLine(Dice.Highest(5));
                    Console.WriteLine(Dice.Highest());

                    static class Dice
                    {
                        public static int Highest(params int[] rolls)
                        {
                            if (rolls.Length == 0)
                            {
                                return 0;
                            }

                            int best = rolls[0];
                            foreach (int roll in rolls)
                            {
                                best = Math.Max(best, roll);
                            }
                            return best;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The journal",
                Prompt = """
                    Write a static class called `Journal` with a method `Write` that takes a day number, then any number of events with params. It prints the day and the events on one line, with a space between events, or `Nothing happens.` when there are none. Write day 1 with two events, then day 2 with none:

                    ```text
                    Day 1: You reach Ashford. You meet the smith.
                    Day 2: Nothing happens.
                    ```
                    """,
                ExpectedOutput = "Day 1: You reach Ashford. You meet the smith.\nDay 2: Nothing happens.",
                MustContain = ["static class Journal", "params string[]", "Journal.Write(2)"],
                Hint = "The day is an ordinary int parameter, so it goes first. string.Join(\" \", events) puts the events on one line.",
                Solution = """
                    Journal.Write(1, "You reach Ashford.", "You meet the smith.");
                    Journal.Write(2);

                    static class Journal
                    {
                        public static void Write(int day, params string[] events)
                        {
                            string text = events.Length == 0 ? "Nothing happens." : string.Join(" ", events);
                            Console.WriteLine($"Day {day}: {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the total",
                Prompt = """
                    Without looking back, write a static class called `Dice` with a method `Total` that adds up any number of rolls passed with params. Print the total of 4 and 6, of 5, 1, 6 and 2, and of no rolls at all:

                    ```text
                    10
                    14
                    0
                    ```
                    """,
                ExpectedOutput = "10\n14\n0",
                MustContain = ["static class Dice", "params int[]", "Dice.Total()"],
                Hint = "Inside the method the rolls are an ordinary array: a running total and a foreach loop add them up.",
                Solution = """
                    Console.WriteLine(Dice.Total(4, 6));
                    Console.WriteLine(Dice.Total(5, 1, 6, 2));
                    Console.WriteLine(Dice.Total());

                    static class Dice
                    {
                        public static int Total(params int[] rolls)
                        {
                            int sum = 0;
                            foreach (int roll in rolls)
                            {
                                sum += roll;
                            }
                            return sum;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Last in line",
                Prompt = """
                    This program won't run. Sharpen reports **CS0231**: A params parameter must be the last parameter in a parameter list. Swap Round's parameters, without changing the call, so it prints:

                    ```text
                    Round 1:
                      Ayla strikes.
                      The wolf snarls.
                    ```
                    """,
                StarterCode = """
                    Log.Round(1, "Ayla strikes.", "The wolf snarls.");

                    static class Log
                    {
                        public static void Round(params string[] events, int round)
                        {
                            Console.WriteLine($"Round {round}:");
                            foreach (string text in events)
                            {
                                Console.WriteLine($"  {text}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1:\n  Ayla strikes.\n  The wolf snarls.",
                MustContain = ["int round, params string[] events"],
                Hint = "The ordinary parameter comes first, and the params one last. The call already passes the round first.",
                Solution = """
                    Log.Round(1, "Ayla strikes.", "The wolf snarls.");

                    static class Log
                    {
                        public static void Round(int round, params string[] events)
                        {
                            Console.WriteLine($"Round {round}:");
                            foreach (string text in events)
                            {
                                Console.WriteLine($"  {text}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Look, don't touch",
                Prompt = """
                    This program won't run. Sharpen reports **CS8331** on the line that changes `baseArmour`, ending: because it is a readonly variable. Fix Armour, keeping in on its parameter, so it hands back the base armour plus the bonus and prints:

                    ```text
                    11
                    8
                    ```
                    """,
                StarterCode = """
                    int plate = 8;
                    Console.WriteLine(Gear.Armour(plate, 3));
                    Console.WriteLine(plate);

                    static class Gear
                    {
                        public static int Armour(in int baseArmour, int bonus)
                        {
                            baseArmour += bonus;
                            return baseArmour;
                        }
                    }
                    """,
                ExpectedOutput = "11\n8",
                MustContain = ["in int baseArmour"],
                Hint = "You don't need to change baseArmour to hand back the sum: return baseArmour + bonus works out a new value and leaves it alone.",
                Solution = """
                    int plate = 8;
                    Console.WriteLine(Gear.Armour(plate, 3));
                    Console.WriteLine(plate);

                    static class Gear
                    {
                        public static int Armour(in int baseArmour, int bonus) => baseArmour + bonus;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A volley of arrows",
                Prompt = """
                    Write a static class called `Archery` with a method `Volley` that takes an archer's name, then the damage of each arrow with params, where 0 means a miss. It prints how many arrows she looses, a line for each arrow, and a summary of the hits and damage, then hands back the damage. Loose two volleys, Ayla's arrows doing 7, 0 and 9, and Wren's 0 and 0, then print the total damage of both:

                    ```text
                    Ayla looses 3 arrows.
                      Arrow 1: 7 damage
                      Arrow 2: miss
                      Arrow 3: 9 damage
                      Hits: 2, damage: 16
                    Wren looses 2 arrows.
                      Arrow 1: miss
                      Arrow 2: miss
                      Hits: 0, damage: 0
                    Total damage: 16
                    ```

                    Each line under an archer starts with two spaces.
                    """,
                ExpectedOutput = "Ayla looses 3 arrows.\n  Arrow 1: 7 damage\n  Arrow 2: miss\n  Arrow 3: 9 damage\n  Hits: 2, damage: 16\nWren looses 2 arrows.\n  Arrow 1: miss\n  Arrow 2: miss\n  Hits: 0, damage: 0\nTotal damage: 16",
                MustContain = ["static class Archery", "params int[]"],
                MustNotContain = ["16"],
                Hint = "A for loop gives you each arrow's number as i + 1. Keep a count of hits and a running total of damage, and return the damage at the end.",
                Solution = """
                    int total = Archery.Volley("Ayla", 7, 0, 9);
                    total += Archery.Volley("Wren", 0, 0);
                    Console.WriteLine($"Total damage: {total}");

                    static class Archery
                    {
                        public static int Volley(string archer, params int[] arrows)
                        {
                            Console.WriteLine($"{archer} looses {arrows.Length} arrows.");
                            int hits = 0;
                            int damage = 0;
                            for (int i = 0; i < arrows.Length; i++)
                            {
                                if (arrows[i] == 0)
                                {
                                    Console.WriteLine($"  Arrow {i + 1}: miss");
                                    continue;
                                }

                                hits++;
                                damage += arrows[i];
                                Console.WriteLine($"  Arrow {i + 1}: {arrows[i]} damage");
                            }
                            Console.WriteLine($"  Hits: {hits}, damage: {damage}");
                            return damage;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.5.d1",
                Prompt = """
                    This program prints `Ayla`, then stops with an IndexOutOfRangeException: Index was outside the bounds of the array. When nobody is in the party, Leader should hand back `nobody`. Fix it so it prints:

                    ```text
                    Ayla
                    nobody
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Party.Leader("Ayla", "Bram"));
                    Console.WriteLine(Party.Leader());

                    static class Party
                    {
                        public static string Leader(params string[] names) => names[0];
                    }
                    """,
                ExpectedOutput = "Ayla\nnobody",
                Hint = "A call with no names gives an empty array, which has no element at index 0. Check Length first: the conditional operator can do it in one line.",
                Solution = """
                    Console.WriteLine(Party.Leader("Ayla", "Bram"));
                    Console.WriteLine(Party.Leader());

                    static class Party
                    {
                        public static string Leader(params string[] names) => names.Length > 0 ? names[0] : "nobody";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does params do?",
                null,
                ["Lets callers pass any number of arguments for the last parameter, which arrive as an array", "Makes every parameter optional", "Lets a method hand back several values", "Stops a method changing its parameters"],
                0,
                "C# gathers the listed arguments into an array, which the method uses like any other array."),
            new QuizQuestion(
                "Inside Total(params int[] rolls), what is rolls when the call is Total()?",
                null,
                ["An empty array, with a Length of 0", "Missing, so the program stops", "An array holding one 0", "The call won't compile"],
                0,
                "With no arguments, the array is empty but always there. A foreach over it simply doesn't run."),
            new QuizQuestion(
                "Which method's parameters are allowed?",
                null,
                ["Round(int round, params string[] events)", "Round(params string[] events, int round)", "Round(params int[] a, params string[] b)", "Round(params int round)"],
                0,
                "params goes on the last parameter, there's only one, and its type is an array."),
            new QuizQuestion(
                "What can a method do with an in parameter?",
                null,
                ["Read it, but not change it", "Change it, and the caller's variable changes too", "Nothing until it has given it a value", "Hand it back as a second return value"],
                0,
                "An in parameter is passed without a copy, like ref, but it's read-only inside the method. Changing it is CS8331."),
            new QuizQuestion(
                "Total is declared as Total(params int[] rolls), and lastTurn is an int array. Which of these calls work?",
                "Dice.Total();\nDice.Total(4, 6);\nDice.Total(lastTurn);",
                ["All three", "Only Dice.Total(4, 6)", "Only Dice.Total(lastTurn)", "The first two, but not Dice.Total(lastTurn)"],
                0,
                "With params, callers can pass nothing, a list of values, or an array they already have."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.5.c1", "What does params do?", "It lets callers pass any number of arguments for the last parameter. They arrive in the method as an array."),
            new RecapCard("1.13.5.c2", "What does a params array hold when the call passes nothing?", "Nothing: it's an empty array with a Length of 0. Check Length before reading [0]."),
            new RecapCard("1.13.5.c3", "Where must a params parameter go?", "Last, and a method can have only one (CS0231 otherwise)."),
            new RecapCard("1.13.5.c4", "What is an in parameter?", "A parameter passed without a copy, like ref, that the method can read but not change."),
        ],
    };

    private static LessonContent LocalFunctions() => new()
    {
        LessonId = "1.13.6",
        Concept = """
            Some helpers are only needed in one place. The method that prints the forge's sign draws a border above the name and another below it, and nothing else in the game draws that border. Making the border a method of the class puts it in the list beside everything else, where other code might start using something that was never meant for it.

            C# lets you write a method inside another method. That's a **local function**: a method written inside another method, or among top-level statements, and usable only there.

            Think of a blacksmith's tongs. They hang beside her forge, not in the town square, because she's the only one who uses them. Nobody passing through the square has to wonder what they're for.

            **A method with a local function:**

            ```
            Signs.ShowForge();

            static class Signs
            {
                public static void ShowForge()
                {
                    Border();
                    Console.WriteLine("  BRAM'S FORGE");
                    Border();

                    void Border() => Console.WriteLine("~~~~~~~~~~~~~~~~");
                }
            }
            ```

            ```text
            ~~~~~~~~~~~~~~~~
              BRAM'S FORGE
            ~~~~~~~~~~~~~~~~
            ```

            **Piece by piece:**

            - `void Border() => ...` is written inside ShowForge's body, so it's a local function of ShowForge. It's written like any method, but without public: it can only ever be used inside ShowForge, so there's nobody to make it public to.
            - ShowForge calls it twice, from above where it's written. A local function can be called from anywhere in its method.
            - Outside ShowForge, Border doesn't exist. `Signs.Border()` is **CS0117**, 'Signs' does not contain a definition for 'Border'.
            - Write local functions at the end of the method, after a blank line, so the method's own steps come first.

            **You've been writing them all along.** Lesson 1.7.2 said the statements at the top of your file run inside a method that the compiler writes for you. So the methods you write at the bottom of the file are inside that method too: they're local functions. That's why warning CS8321 calls an unused one "the local function", and why they can't be overloaded. Names in one method must all be different, like the names of variables, so two local functions there with the same name are **CS0128**.

            **They can use the method's variables.** A local function can use, and change, the parameters and local variables of the method it's in:

            ```
            public static void Fight(string hero, int health)
            {
                TakeHit(12);
                TakeHit(30);

                void TakeHit(int damage)
                {
                    health -= damage;
                    Console.WriteLine($"{hero} takes {damage}. Health: {health}");
                }
            }
            ```

            `Fight("Ayla", 60)` prints `Ayla takes 12. Health: 48` and then `Ayla takes 30. Health: 18`. TakeHit uses Fight's real `health`, not a copy, so each change stays.

            That explains the puzzle from lesson 1.7.7: a method at the bottom of the file can see the variables at the top, because it's a local function of the method they belong to. It's allowed, but keep it for small helpers like TakeHit, whose whole job is about their method's own variables. For anything bigger, pass values in as arguments, so each call shows what the method uses.

            **The rules:**

            1. Write a local function inside a method's body, usually at the end.
            2. Only that method can call it, from anywhere in its body.
            3. It has no public in front.
            4. It can use and change the method's parameters and local variables.
            5. Two local functions in the same method can't share a name.

            **Common mistakes:**

            - Calling it from outside its method: **CS0103** from the top of the file, or **CS0117** through the class's name.
            - Writing public in front of it: **CS0106**, The modifier 'public' is not valid for this item.
            - Two local functions with the same name in one method: **CS0128**, A local variable or function named 'Border' is already defined in this scope.
            """,
        UnderTheHood = """
            The runtime has never heard of local functions. The compiler turns each one into an ordinary method of the class around it, with a made-up name containing characters you can't type, so nothing outside its method can call it. Calling it is like calling any other method.

            When a local function uses its method's variables, the compiler has a puzzle to solve: two methods need the same variable. So it moves those variables into a small hidden holder in the outer method's memory, and hands the local function a reference to it, much like a ref parameter (lesson 1.13.3). Both methods then read and write the same place, which is why `health -= damage` inside TakeHit changes Fight's `health`.

            C# also lets you mark a local function static, which stops it using the outer method's variables at all: everything it needs must come in through its parameters. Lesson 2.12.5 shows it.

            Local functions arrived in C# 7, in 2017. Before then, the usual way to keep a helper out of sight was a method of the class without public, and you'll often see that in older code.
            """,
        Examples =
        [
            new WorkedExample(
                "A border only one method needs",
                """
                Signs.ShowForge();

                static class Signs
                {
                    public static void ShowForge()
                    {
                        Border();
                        Console.WriteLine("  BRAM'S FORGE");
                        Border();

                        void Border() => Console.WriteLine("~~~~~~~~~~~~~~~~");
                    }
                }
                """,
                """
                This prints the forge's name between two borders of 16 tildes.

                Border is written at the end of ShowForge, after a blank line, and called twice above it. Signs has only one method a reader needs to know about, ShowForge, because Border is tucked away inside it.

                **Try this:** add a second line to the sign, `  Repairs while you wait`, between the name and the bottom border.
                """),
            new WorkedExample(
                "A helper that uses its method's variables",
                """
                Combat.Fight("Ayla", 60);

                static class Combat
                {
                    public static void Fight(string hero, int health)
                    {
                        TakeHit(12);
                        TakeHit(30);
                        Console.WriteLine(health > 0 ? $"{hero} is still standing." : $"{hero} falls.");

                        void TakeHit(int damage)
                        {
                            health -= damage;
                            Console.WriteLine($"{hero} takes {damage}. Health: {health}");
                        }
                    }
                }
                """,
                """
                This prints `Ayla takes 12. Health: 48`, `Ayla takes 30. Health: 18` and `Ayla is still standing.`

                TakeHit has one parameter of its own, `damage`, but it also uses `hero` and `health`, which belong to Fight. It changes the real `health`, so after the two hits, Fight's own line sees 18.

                Each call to TakeHit only has to say how much damage: everything else comes from Fight. That's what makes a local function handy for a small, repeated step.

                **Try this:** add a third call, `TakeHit(25);`, before the last line. Health goes below 0, and the last line changes.
                """),
            new WorkedExample(
                "A local function inside your own method",
                """
                ShowParty(["Ayla", "Bram", "Cole"], [30, 12, 25]);

                void ShowParty(string[] names, int[] health)
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        Row(names[i], health[i]);
                    }

                    void Row(string name, int hp)
                    {
                        string mark = hp < 15 ? "  (wounded)" : "";
                        Console.WriteLine($"{name,-6}{hp,3}{mark}");
                    }
                }
                """,
                """
                This prints three lined-up rows, with `(wounded)` after Bram, who has 12 health.

                ShowParty is written at the bottom of the file, so it's already a local function of the hidden method your statements run in. Row is a local function inside ShowParty: a helper inside a helper.

                Row gets everything it needs through its parameters, so a call such as `Row(names[i], health[i])` says exactly what it uses. The widths come from lesson 1.9.11: the name gets 6 characters and sits on the left, and the health gets 3 and sits on the right.

                **Try this:** change the wounded mark to appear under 26 health. Cole gets it too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Signs.ShowForge();
                Signs.Border();

                static class Signs
                {
                    public static void ShowForge()
                    {
                        Border();
                        Console.WriteLine("  BRAM'S FORGE");
                        Border();

                        void Border() => Console.WriteLine("~~~~~~~~");
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0117: Border exists only inside ShowForge", "It prints the sign, then one more border", "It prints the sign only", "Error CS0106: Border needs public"],
                0,
                "A local function can only be called from inside its own method. To the rest of the program, Signs has no Border."),
            new PredictQuestion(
                """
                Training.Practise(10, 3);

                static class Training
                {
                    public static void Practise(int stamina, int swings)
                    {
                        for (int i = 0; i < swings; i++)
                        {
                            Swing();
                        }
                        Console.WriteLine(stamina);

                        void Swing() => stamina -= 2;
                    }
                }
                """,
                "What does this print?",
                ["4", "10", "8", "Nothing: Swing can't see stamina"],
                0,
                "Swing changes Practise's own stamina, not a copy. Three swings take away 2 each, so 10 becomes 4."),
            new PredictQuestion(
                """
                Signs.ShowMenu();

                static class Signs
                {
                    public static void ShowMenu()
                    {
                        Line();
                        Console.WriteLine("1. Rest");
                        Line();

                        void Line() => Console.WriteLine("====");
                        void Line() => Console.WriteLine("----");
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0128: two local functions in one method can't share a name", "It prints ====, 1. Rest, then ----", "It prints ----, 1. Rest, then ----", "It prints ====, 1. Rest, then ===="],
                0,
                "Local functions are names inside one method, like variables, so they can't share a name, even as overloads."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Tuck it away",
                Prompt = """
                    Only ShowInn uses Border. Move Border inside ShowInn as a local function, at the end of its body. The output stays the same:

                    ```text
                    ==================
                      THE SLEEPING FOX
                    ==================
                    ```
                    """,
                StarterCode = """
                    Signs.ShowInn();

                    static class Signs
                    {
                        public static void ShowInn()
                        {
                            Border();
                            Console.WriteLine("  THE SLEEPING FOX");
                            Border();
                        }

                        public static void Border()
                        {
                            Console.WriteLine("==================");
                        }
                    }
                    """,
                ExpectedOutput = "==================\n  THE SLEEPING FOX\n==================",
                MustContain = ["void Border()"],
                MustNotContain = ["static void Border"],
                Hint = "Cut Border out of the class and paste it inside ShowInn's braces, after a blank line. A local function doesn't take public or static.",
                Solution = """
                    Signs.ShowInn();

                    static class Signs
                    {
                        public static void ShowInn()
                        {
                            Border();
                            Console.WriteLine("  THE SLEEPING FOX");
                            Border();

                            void Border() => Console.WriteLine("==================");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A receipt",
                Prompt = """
                    Write a static class called `Receipt` with a method `Print` that takes a price and a quantity. Inside it, write a local function `Row` that takes a label and a number and prints them lined up: the label 10 characters wide on the left, then the number 4 characters wide on the right. Print calls Row three times, for the price, the quantity and the total. Print a receipt for 4 items at 3 gold each:

                    ```text
                    Price        3
                    Quantity     4
                    Total       12
                    ```
                    """,
                ExpectedOutput = "Price        3\nQuantity     4\nTotal       12",
                MustContain = ["static class Receipt", "void Row("],
                MustNotContain = ["static void Row", "12"],
                Hint = "Row can be one line: Console.WriteLine($\"{label,-10}{value,4}\");. The total is price * quantity.",
                Solution = """
                    Receipt.Print(3, 4);

                    static class Receipt
                    {
                        public static void Print(int price, int quantity)
                        {
                            Row("Price", price);
                            Row("Quantity", quantity);
                            Row("Total", price * quantity);

                            void Row(string label, int value) => Console.WriteLine($"{label,-10}{value,4}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the swings",
                Prompt = """
                    Write a static class called `Training` with a method `Practise` that takes a starting stamina. Inside it, write a local function `Swing`, with no parameters, that takes 3 from Practise's stamina and prints what's left. Practise swings three times. Start with 10 stamina:

                    ```text
                    Swing! Stamina: 7
                    Swing! Stamina: 4
                    Swing! Stamina: 1
                    ```
                    """,
                ExpectedOutput = "Swing! Stamina: 7\nSwing! Stamina: 4\nSwing! Stamina: 1",
                MustContain = ["static class Training", "void Swing()"],
                MustNotContain = ["static void Swing", "Stamina: 7"],
                Hint = "Swing can change stamina directly, because it's written inside the method that stamina belongs to.",
                Solution = """
                    Training.Practise(10);

                    static class Training
                    {
                        public static void Practise(int stamina)
                        {
                            Swing();
                            Swing();
                            Swing();

                            void Swing()
                            {
                                stamina -= 3;
                                Console.WriteLine($"Swing! Stamina: {stamina}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Out of reach",
                Prompt = """
                    This program won't run. Sharpen reports **CS0117**: 'Signs' does not contain a definition for 'Border'. Border is a local function of ShowGate, so only ShowGate can call it, and the second line didn't need it anyway: ShowGate already draws both borders. Remove that line, so it prints:

                    ```text
                    ################
                      THE ASHEN GATE
                    ################
                    ```
                    """,
                StarterCode = """
                    Signs.ShowGate();
                    Signs.Border();

                    static class Signs
                    {
                        public static void ShowGate()
                        {
                            Border();
                            Console.WriteLine("  THE ASHEN GATE");
                            Border();

                            void Border() => Console.WriteLine("################");
                        }
                    }
                    """,
                ExpectedOutput = "################\n  THE ASHEN GATE\n################",
                MustContain = ["void Border()"],
                Hint = "Only the call from the top of the file is a problem. The local function itself is fine where it is.",
                Solution = """
                    Signs.ShowGate();

                    static class Signs
                    {
                        public static void ShowGate()
                        {
                            Border();
                            Console.WriteLine("  THE ASHEN GATE");
                            Border();

                            void Border() => Console.WriteLine("################");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the forge sign",
                Prompt = """
                    Without looking back, write a static class called `Signs` with a method `ShowForge` that prints this sign, drawing both borders with a local function called `Border`:

                    ```text
                    ~~~~~~~~~~~~~~~~
                      BRAM'S FORGE
                    ~~~~~~~~~~~~~~~~
                    ```

                    Each border is 16 tildes.
                    """,
                ExpectedOutput = "~~~~~~~~~~~~~~~~\n  BRAM'S FORGE\n~~~~~~~~~~~~~~~~",
                MustContain = ["static class Signs", "void Border()", "Signs.ShowForge();"],
                MustNotContain = ["static void Border"],
                Hint = "ShowForge calls Border, prints the name, and calls Border again. Border goes at the end of ShowForge's body.",
                Solution = """
                    Signs.ShowForge();

                    static class Signs
                    {
                        public static void ShowForge()
                        {
                            Border();
                            Console.WriteLine("  BRAM'S FORGE");
                            Border();

                            void Border() => Console.WriteLine("~~~~~~~~~~~~~~~~");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Say the name once",
                Prompt = """
                    Every line Show prints starts with the hero's name and a bar. Write a local function `Line` inside Show that takes the rest of the line as text, and prints it after the name and the bar, using Show's own `hero`. Use Line for all three lines. The output stays the same:

                    ```text
                    Ayla | Health: 30
                    Ayla | Potions: 4
                    Ayla | Ready: True
                    ```
                    """,
                StarterCode = """
                    Status.Show("Ayla", 30, 4);

                    static class Status
                    {
                        public static void Show(string hero, int health, int potions)
                        {
                            Console.WriteLine($"{hero} | Health: {health}");
                            Console.WriteLine($"{hero} | Potions: {potions}");
                            Console.WriteLine($"{hero} | Ready: {health > 10}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health: 30\nAyla | Potions: 4\nAyla | Ready: True",
                MustContain = ["void Line(string"],
                MustNotContain = ["Line(string hero", "Line(hero"],
                Hint = "Line takes one string, text, and prints $\"{hero} | {text}\". The three calls pass $\"Health: {health}\" and so on.",
                Solution = """
                    Status.Show("Ayla", 30, 4);

                    static class Status
                    {
                        public static void Show(string hero, int health, int potions)
                        {
                            Line($"Health: {health}");
                            Line($"Potions: {potions}");
                            Line($"Ready: {health > 10}");

                            void Line(string text) => Console.WriteLine($"{hero} | {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A helper inside a helper",
                Prompt = """
                    Write a method `ShowParty` at the bottom of the file that takes an array of names and an array of health. Inside it, write a local function `Row` that prints one hero's line: the name 6 characters wide on the left, the health 3 characters wide on the right, and then `  (wounded)` for anyone under 15 health. Show Wren with 9, Dain with 22 and Ilse with 14:

                    ```text
                    Wren    9  (wounded)
                    Dain   22
                    Ilse   14  (wounded)
                    ```
                    """,
                ExpectedOutput = "Wren    9  (wounded)\nDain   22\nIlse   14  (wounded)",
                MustContain = ["void ShowParty(", "void Row("],
                Hint = "ShowParty loops over the arrays with a for loop and calls Row(names[i], health[i]). In Row, the conditional operator picks the mark or \"\", and {name,-6}{hp,3} lines things up.",
                Solution = """
                    ShowParty(["Wren", "Dain", "Ilse"], [9, 22, 14]);

                    void ShowParty(string[] names, int[] health)
                    {
                        for (int i = 0; i < names.Length; i++)
                        {
                            Row(names[i], health[i]);
                        }

                        void Row(string name, int hp)
                        {
                            string mark = hp < 15 ? "  (wounded)" : "";
                            Console.WriteLine($"{name,-6}{hp,3}{mark}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf at the door",
                Prompt = """
                    Write a static class called `Fight` with a method `Run` that takes the hero's health, the wolf's health, the hero's hit and the wolf's bite. Inside it, write two local functions that use Run's variables:

                    - `ShowState` prints both healths.
                    - `Exchange` makes the hero hit the wolf, then, if the wolf is still standing, makes the wolf bite the hero. Health never goes below 0.

                    Run shows the state, then exchanges blows and shows the state after each exchange until one of them falls, and finally says who won. Run it with the hero on 30 health hitting for 9, and the wolf on 25 health biting for 7:

                    ```text
                    Hero 30 | Wolf 25
                    Hero 23 | Wolf 16
                    Hero 16 | Wolf 7
                    Hero 16 | Wolf 0
                    The wolf falls. You win!
                    ```

                    If the hero falls instead, the last line is `You fall. The wolf wins.`
                    """,
                ExpectedOutput = "Hero 30 | Wolf 25\nHero 23 | Wolf 16\nHero 16 | Wolf 7\nHero 16 | Wolf 0\nThe wolf falls. You win!",
                MustContain = ["static class Fight", "void ShowState()", "void Exchange()"],
                MustNotContain = ["Hero 23", "Wolf 16"],
                Hint = "Run's loop is while both are above 0: Exchange(), then ShowState(). Inside Exchange, Math.Max(wolfHealth - heroHit, 0) keeps the wolf's health from going below 0.",
                Solution = """
                    Fight.Run(30, 25, 9, 7);

                    static class Fight
                    {
                        public static void Run(int heroHealth, int wolfHealth, int heroHit, int wolfBite)
                        {
                            ShowState();
                            while (heroHealth > 0 && wolfHealth > 0)
                            {
                                Exchange();
                                ShowState();
                            }
                            Console.WriteLine(heroHealth > 0 ? "The wolf falls. You win!" : "You fall. The wolf wins.");

                            void ShowState() => Console.WriteLine($"Hero {heroHealth} | Wolf {wolfHealth}");

                            void Exchange()
                            {
                                wolfHealth = Math.Max(wolfHealth - heroHit, 0);
                                if (wolfHealth > 0)
                                {
                                    heroHealth = Math.Max(heroHealth - wolfBite, 0);
                                }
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
                Id = "1.13.6.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0106**: The modifier 'public' is not valid for this item. Fix it so it prints:

                    ```text
                    ------------------
                      THE WISHING WELL
                    ------------------
                    ```
                    """,
                BrokenCode = """
                    Signs.ShowWell();

                    static class Signs
                    {
                        public static void ShowWell()
                        {
                            Border();
                            Console.WriteLine("  THE WISHING WELL");
                            Border();

                            public void Border() => Console.WriteLine("------------------");
                        }
                    }
                    """,
                ExpectedOutput = "------------------\n  THE WISHING WELL\n------------------",
                Hint = "Border is a local function of ShowWell. Can anything outside ShowWell ever use it?",
                Solution = """
                    Signs.ShowWell();

                    static class Signs
                    {
                        public static void ShowWell()
                        {
                            Border();
                            Console.WriteLine("  THE WISHING WELL");
                            Border();

                            void Border() => Console.WriteLine("------------------");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.6.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0128**: A local variable or function named 'Line' is already defined in this scope. The menu should have a thick border on top and a thin one below. Give the two local functions different names, `Thick` and `Thin`, so it prints:

                    ```text
                    ==========
                      1. Rest
                      2. Leave
                    ----------
                    ```
                    """,
                BrokenCode = """
                    Signs.ShowMenu();

                    static class Signs
                    {
                        public static void ShowMenu()
                        {
                            Line();
                            Console.WriteLine("  1. Rest");
                            Console.WriteLine("  2. Leave");
                            Line();

                            void Line() => Console.WriteLine("==========");
                            void Line() => Console.WriteLine("----------");
                        }
                    }
                    """,
                ExpectedOutput = "==========\n  1. Rest\n  2. Leave\n----------",
                Hint = "Local functions can't be overloads, and these two don't even differ in their parameters. Rename them, and change each call to the one it means.",
                Solution = """
                    Signs.ShowMenu();

                    static class Signs
                    {
                        public static void ShowMenu()
                        {
                            Thick();
                            Console.WriteLine("  1. Rest");
                            Console.WriteLine("  2. Leave");
                            Thin();

                            void Thick() => Console.WriteLine("==========");
                            void Thin() => Console.WriteLine("----------");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a local function?",
                null,
                ["A method written inside another method, usable only there", "A method that only uses local variables", "A method in a class without public", "A method that runs as soon as it's written"],
                0,
                "A local function belongs to the method it's written in. Nothing outside that method can call it."),
            new QuizQuestion(
                "Who can call a local function?",
                null,
                ["Only the method it's written in", "Any method in the same class", "Any code in the program, through the class's name", "Only the code below it in its method"],
                0,
                "It can be called from anywhere inside its own method, even above where it's written, but nowhere else."),
            new QuizQuestion(
                "Why can the methods at the bottom of your file use the variables at the top?",
                null,
                ["They're local functions of the hidden method that the top-level statements run in", "Every method can use every variable in the program", "Because they're static", "They can't: that's always an error"],
                0,
                "The statements at the top run inside a method the compiler writes, and the methods at the bottom are written inside it too, so they can use its variables."),
            new QuizQuestion(
                "What does this print?",
                "Counter.Run();\n\nstatic class Counter\n{\n    public static void Run()\n    {\n        int count = 0;\n        Add();\n        Add();\n        Console.WriteLine(count);\n\n        void Add() => count += 5;\n    }\n}",
                ["10", "0", "5", "Nothing: Add can't change count"],
                0,
                "Add changes Run's own count, not a copy, so two calls take it from 0 to 10."),
            new QuizQuestion(
                "When should a helper be a local function rather than a method of the class?",
                null,
                ["When only one method needs it", "When several methods need it", "Whenever it has parameters", "Whenever it hands back a value"],
                0,
                "A helper that only one method uses belongs inside that method. If several methods need it, it belongs in the class, beside them."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.6.c1", "What is a local function?", "A method written inside another method, or among top-level statements, that can only be used there."),
            new RecapCard("1.13.6.c2", "Can a local function use its method's variables?", "Yes, and change them: it uses the real variables, not copies."),
            new RecapCard("1.13.6.c3", "Why can't the methods at the bottom of the file be overloaded?", "They're local functions of one hidden method, and two local functions in one method can't share a name (CS0128)."),
            new RecapCard("1.13.6.c4", "Where do you usually write a local function?", "At the end of the method it belongs to, after a blank line, so the method's own steps read first."),
        ],
    };

    private static LessonContent ScopeAndLifetime() => new()
    {
        LessonId = "1.13.7",
        Concept = """
            Every variable raises two questions. Where in the code can you use its name? That's its scope, which you met in lesson 1.4.4. And how long does it exist while the program runs? That's its **lifetime**: from when it's made until it's no longer needed.

            The two are different. Scope is about the text of your program: which lines can mention a name. The compiler checks it before anything runs. Lifetime is about time: when the variable is made while the program runs, and when it's gone.

            Think of two inns. Room 3 at the Sleeping Fox and room 3 at the Grey Goose are different rooms, and "room 3" only means something inside its own inn. That's scope. And a guest only has a room for the nights they stay: when they leave, it's cleared, and the next guest starts with an empty room. That's lifetime.

            **Lifetime in a loop.** A variable declared inside a loop's block is made again, with its starting value, on every trip round:

            ```
            for (int round = 1; round <= 3; round++)
            {
                int rage = 0;
                rage += 5;
                Console.WriteLine($"Round {round}: rage {rage}");
            }
            ```

            ```text
            Round 1: rage 5
            Round 2: rage 5
            Round 3: rage 5
            ```

            Each trip makes a new `rage` at 0, so it never builds up. Declare it before the loop instead, and one variable lives through all three trips: the rounds print 5, 10 and 15.

            **How long each kind of variable lives:**

            - A local variable lives while its block runs. Each time the block runs again, on a new call or a new trip round a loop, the variable is made fresh.
            - A parameter lives for one call.
            - A variable in your top-level statements lives for the whole program.
            - A variable that a local function uses lives as long as the method it belongs to (lesson 1.13.6).

            So a value that must last longer than one call, such as the hero's gold, belongs in a variable that lives longer: in the caller, passed in with ref or handed back with return.

            **Scope, in more detail:**

            - A name can be used from its declaration to the end of its block. A for loop's counter belongs to the loop, so it's gone after the loop's closing brace.
            - Each method has its own names. Two methods can each have a variable called `total`, and they're different variables. Two loops, one after the other, can each have a counter called `i`.
            - Inside one method, a block can't declare a name that's already in use around it.
            - The methods in a class can't use the variables in your top-level statements. Pass the value in as an argument instead.

            **Use the smallest scope that works.** Declare each variable in the smallest block that needs it, as close as you can to where it's first used. The fewer names in reach on any line, the fewer can be mixed up.

            **The rules:**

            1. A variable's scope is the block it's declared in, from its declaration to the closing brace.
            2. Its lifetime is one run of that block: one call, or one trip round a loop.
            3. A value that must last belongs in a variable whose block lasts long enough.

            **Common mistakes:**

            - Using a name outside its block: **CS0103**, The name 'rage' does not exist in the current context.
            - Declaring a name in an inner block when it's already in use around it: **CS0136**, A local variable or parameter named 'damage' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter.
            - A method in a class using a variable from the top-level statements: **CS8801**, Cannot use local variable or local function 'gold' declared in a top-level statement in this context.
            - A total declared inside the loop that should add it up. There's no error: the total just starts again on every trip.
            """,
        UnderTheHood = """
            Scope is entirely the compiler's business. When it meets a name, it looks for a declaration in the current block, then in the block around that, and so on outwards. If it finds none, the program never runs: that's CS0103. Scope costs nothing while the program runs.

            Lifetime comes from how calls work. Each call gets its own small area of memory for its parameters and local variables, made when the call starts and cleared away when it ends; lesson 1.14.3 gives it a name. A new call gets a new area, which is why nothing is left over from the last one. And because a local variable has no value until you give it one, C# refuses to let you read it before then: **CS0165**, Use of unassigned local variable.

            A variable that a local function uses is kept somewhere both methods can reach, in the outer method's memory, so it lives exactly as long as that method's call. Lambdas, in unit 3.6, can use variables in the same way, and keep them alive even after the method that made them has finished: one of the few ways a local variable can outlive its method.

            Objects, like the StringBuilder from lesson 1.9.12, live by a different rule, which Part 2 explains: they last as long as something in the program still refers to them, and then .NET clears them away for you.
            """,
        Examples =
        [
            new WorkedExample(
                "Rage that resets, fury that builds",
                """
                for (int round = 1; round <= 3; round++)
                {
                    int rage = 0;
                    rage += 5;
                    Console.WriteLine($"Inside: round {round}, rage {rage}");
                }

                int fury = 0;
                for (int round = 1; round <= 3; round++)
                {
                    fury += 5;
                    Console.WriteLine($"Outside: round {round}, fury {fury}");
                }
                """,
                """
                The first loop prints rage 5 three times. The second prints fury 5, 10 and 15.

                `rage` is declared inside the first loop's block, so its lifetime is one trip: each trip makes a new one at 0. `fury` is declared before the second loop, so one variable lives through every trip and keeps what's added to it.

                Both loops have a counter called `round`. That's fine: each counter's scope is its own loop, so the two never meet.

                **Try this:** after the second loop, add `Console.WriteLine(rage);`. The compiler reports CS0103, because `rage` only exists inside the first loop.
                """),
            new WorkedExample(
                "A value that lasts lives in the caller",
                """
                int gold = 10;
                for (int day = 1; day <= 3; day++)
                {
                    Work.Day(ref gold, day);
                }
                Console.WriteLine($"After three days: {gold} gold");

                static class Work
                {
                    public static void Day(ref int gold, int day)
                    {
                        int wage = 4 + day;
                        gold += wage;
                        Console.WriteLine($"Day {day}: earned {wage}, now {gold} gold");
                    }
                }
                """,
                """
                This prints a line for each day, earning 5, 6 and 7, and ends with `After three days: 28 gold`.

                `gold` is a top-level variable, so it lives for the whole program and keeps growing. `wage` is a local variable of Day, so it's made fresh on every call and gone when the call ends: each day's wage is worked out from scratch.

                Day is a method in a class, so it can't see the top-level `gold` on its own. The caller passes it in with ref, which lets Day change it.

                **Try this:** take `ref int gold` and its comma out of Day's brackets, and `ref gold` and its comma out of the call. Day's lines still mention `gold`, but now that can only mean the top-level variable, and the compiler refuses with CS8801.
                """),
            new WorkedExample(
                "Same name, different variables",
                """
                Console.WriteLine(Shop.Total([3, 12, 1]));
                Console.WriteLine(Inn.Total(2, 3));

                static class Shop
                {
                    public static int Total(int[] prices)
                    {
                        int total = 0;
                        foreach (int price in prices)
                        {
                            total += price;
                        }
                        return total;
                    }
                }

                static class Inn
                {
                    public static int Total(int nights, int meals)
                    {
                        int total = nights + meals * 2;
                        return total;
                    }
                }
                """,
                """
                This prints 16 and 8.

                Both methods have a local variable called `total`. They're two different variables, each living inside its own method, and neither method can see the other's. Naming them the same causes no trouble at all.

                Inside Shop.Total, `price` exists only inside the foreach loop, the smallest block that needs it.

                **Try this:** inside the foreach loop, add `int total = price;`. That's CS0136: `total` is already in use in the block around the loop.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int count = 0;
                for (int i = 0; i < 3; i++)
                {
                    int hits = 0;
                    hits++;
                    count += hits;
                }
                Console.WriteLine(count);
                """,
                "What does this print?",
                ["3", "6", "1", "0"],
                0,
                "hits is made fresh at 0 on every trip, so it's 1 each time it's added. count lives outside the loop, so it adds up to 3."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine(i);
                }
                Console.WriteLine(i);
                """,
                "What happens when you run this?",
                ["Error CS0103: i only exists inside the loop", "It prints 1, 2, 3 and then 4", "It prints 1, 2, 3 and then 3", "It prints 1, 2 and 3, then stops with an exception"],
                0,
                "A for loop's counter belongs to the loop. After the closing brace, the name i doesn't exist."),
            new PredictQuestion(
                """
                int gold = 40;
                Console.WriteLine(Shop.CanAfford(25));

                static class Shop
                {
                    public static bool CanAfford(int price) => gold >= price;
                }
                """,
                "What happens when you run this?",
                ["Error CS8801: a method in a class can't use a top-level variable", "It prints True", "It prints False", "Error CS0122: gold isn't public"],
                0,
                "Methods in a class can't see the variables in your top-level statements. Give CanAfford a gold parameter, and pass the value in."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Keep the total",
                Prompt = """
                    This program should print a running total of the hits, but every line shows just the latest hit, because `total` is made fresh on every trip. Move its declaration so it prints:

                    ```text
                    Running total: 7
                    Running total: 19
                    Running total: 24
                    ```
                    """,
                StarterCode = """
                    int[] hits = [7, 12, 5];
                    foreach (int hit in hits)
                    {
                        int total = 0;
                        total += hit;
                        Console.WriteLine($"Running total: {total}");
                    }
                    """,
                ExpectedOutput = "Running total: 7\nRunning total: 19\nRunning total: 24",
                Hint = "A variable that should last through every trip has to be declared before the loop starts.",
                Solution = """
                    int[] hits = [7, 12, 5];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                        Console.WriteLine($"Running total: {total}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Fresh each round",
                Prompt = """
                    Write a for loop for rounds 1 to 3. Inside it, declare a variable `shield` set to 10, take the round number times 3 away from it, and print it. Because `shield` is made fresh each round, every round starts again from 10:

                    ```text
                    Round 1: shield 7
                    Round 2: shield 4
                    Round 3: shield 1
                    ```
                    """,
                ExpectedOutput = "Round 1: shield 7\nRound 2: shield 4\nRound 3: shield 1",
                MustContain = ["int shield = 10;"],
                MustNotContain = ["shield 7", "shield 4"],
                Hint = "The declaration goes inside the loop's braces, then shield -= round * 3;.",
                Solution = """
                    for (int round = 1; round <= 3; round++)
                    {
                        int shield = 10;
                        shield -= round * 3;
                        Console.WriteLine($"Round {round}: shield {shield}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Pass it in",
                Prompt = """
                    This program won't run. Sharpen reports **CS8801**: Cannot use local variable or local function 'gold' declared in a top-level statement in this context. Give CanAfford a gold parameter before its price parameter, and pass gold in, so it prints:

                    ```text
                    True
                    ```
                    """,
                StarterCode = """
                    int gold = 40;
                    Console.WriteLine(Shop.CanAfford(25));

                    static class Shop
                    {
                        public static bool CanAfford(int price) => gold >= price;
                    }
                    """,
                ExpectedOutput = "True",
                MustContain = ["Shop.CanAfford(gold, 25)"],
                Hint = "CanAfford's brackets become (int gold, int price). Then the method uses its own gold parameter, and the call hands the top-level gold to it.",
                Solution = """
                    int gold = 40;
                    Console.WriteLine(Shop.CanAfford(gold, 25));

                    static class Shop
                    {
                        public static bool CanAfford(int gold, int price) => gold >= price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Two totals",
                Prompt = """
                    Write a static class called `Tally` with two methods: `Damage`, which adds up an array of hits, and `Gold`, which adds up an array of coin piles. Give each method its own local variable called `total`. Print the damage of `[7, 12, 5]` and the gold of `[3, 30]`:

                    ```text
                    Damage: 24
                    Gold: 33
                    ```
                    """,
                ExpectedOutput = "Damage: 24\nGold: 33",
                MustContain = ["static class Tally", "int total = 0;"],
                MustNotContain = ["24", "33"],
                Hint = "Each method has its own total, starting at 0, and its own foreach loop. The two totals never meet.",
                Solution = """
                    Console.WriteLine($"Damage: {Tally.Damage([7, 12, 5])}");
                    Console.WriteLine($"Gold: {Tally.Gold([3, 30])}");

                    static class Tally
                    {
                        public static int Damage(int[] hits)
                        {
                            int total = 0;
                            foreach (int hit in hits)
                            {
                                total += hit;
                            }
                            return total;
                        }

                        public static int Gold(int[] piles)
                        {
                            int total = 0;
                            foreach (int pile in piles)
                            {
                                total += pile;
                            }
                            return total;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: what lasts",
                Prompt = """
                    Without looking back, write a for loop over rounds 1 to 4 with two variables: `rage`, which lasts through the whole fight and grows by 4 each round, and `focus`, which starts again at 2 every round and is then doubled. Print both each round:

                    ```text
                    Round 1: rage 4, focus 4
                    Round 2: rage 8, focus 4
                    Round 3: rage 12, focus 4
                    Round 4: rage 16, focus 4
                    ```
                    """,
                ExpectedOutput = "Round 1: rage 4, focus 4\nRound 2: rage 8, focus 4\nRound 3: rage 12, focus 4\nRound 4: rage 16, focus 4",
                MustContain = ["int focus = 2;", "int rage = 0;"],
                MustNotContain = ["rage 4", "rage 8", "focus 4"],
                Hint = "One variable is declared before the loop and the other inside it. Which one lasts through the whole fight?",
                Solution = """
                    int rage = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        int focus = 2;
                        focus *= 2;
                        rage += 4;
                        Console.WriteLine($"Round {round}: rage {rage}, focus {focus}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Name clash",
                Prompt = """
                    This program won't run. Sharpen reports **CS0136**: A local variable or parameter named 'damage' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter. Rename the inner variable to `critical`, so it prints:

                    ```text
                    Critical! 24 damage
                    ```
                    """,
                StarterCode = """
                    int damage = 12;
                    if (damage > 10)
                    {
                        int damage = damage * 2;
                        Console.WriteLine($"Critical! {damage} damage");
                    }
                    """,
                ExpectedOutput = "Critical! 24 damage",
                MustContain = ["int critical = damage * 2;"],
                Hint = "The if block is inside the scope of the first damage, so it can't declare another. Use the new name wherever the doubled value is meant.",
                Solution = """
                    int damage = 12;
                    if (damage > 10)
                    {
                        int critical = damage * 2;
                        Console.WriteLine($"Critical! {critical} damage");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Foraging",
                Prompt = """
                    Write a static class called `Camp` with a method `Forage` that takes the party's food by ref and a day number. Each call declares a local variable `found`, which is 2 plus the day, adds it to the food and prints both. Start with 5 food and forage for days 1 to 3, then print the food:

                    ```text
                    Day 1: found 3, food 8
                    Day 2: found 4, food 12
                    Day 3: found 5, food 17
                    Food after three days: 17
                    ```
                    """,
                ExpectedOutput = "Day 1: found 3, food 8\nDay 2: found 4, food 12\nDay 3: found 5, food 17\nFood after three days: 17",
                MustContain = ["static class Camp", "ref int", "int found ="],
                MustNotContain = ["17", "food 8"],
                Hint = "food lives in the top-level statements and is passed with ref; found is made fresh inside Forage on every call.",
                Solution = """
                    int food = 5;
                    for (int day = 1; day <= 3; day++)
                    {
                        Camp.Forage(ref food, day);
                    }
                    Console.WriteLine($"Food after three days: {food}");

                    static class Camp
                    {
                        public static void Forage(ref int food, int day)
                        {
                            int found = 2 + day;
                            food += found;
                            Console.WriteLine($"Day {day}: found {found}, food {food}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ogre",
                Prompt = """
                    A hero fights an ogre with 40 health. Her rage lasts the whole fight and grows by 10 each round; each round's hit is worked out fresh, as 8 plus a tenth of her rage. Write a static class called `Combat` with a method `Damage` that takes the rage and hands back the hit. Then fight round after round until the ogre's health reaches 0, never going below it, and say how many rounds it took:

                    ```text
                    Round 1: rage 10, hit 9, ogre 31
                    Round 2: rage 20, hit 10, ogre 21
                    Round 3: rage 30, hit 11, ogre 10
                    Round 4: rage 40, hit 12, ogre 0
                    The ogre falls after 4 rounds.
                    ```

                    Declare the rage, the round count and the ogre's health where they'll last the whole fight, and the hit inside the loop.
                    """,
                ExpectedOutput = "Round 1: rage 10, hit 9, ogre 31\nRound 2: rage 20, hit 10, ogre 21\nRound 3: rage 30, hit 11, ogre 10\nRound 4: rage 40, hit 12, ogre 0\nThe ogre falls after 4 rounds.",
                MustContain = ["static class Combat", "Combat.Damage(rage)", "int hit ="],
                MustNotContain = ["Round 1:", "hit 9", "after 4"],
                Hint = "A while loop that runs while the ogre's health is above 0. Each trip: count the round, add 10 to the rage, work out the hit, and take it away with Math.Max so it stops at 0.",
                Solution = """
                    int ogre = 40;
                    int rage = 0;
                    int round = 0;
                    while (ogre > 0)
                    {
                        round++;
                        rage += 10;
                        int hit = Combat.Damage(rage);
                        ogre = Math.Max(ogre - hit, 0);
                        Console.WriteLine($"Round {round}: rage {rage}, hit {hit}, ogre {ogre}");
                    }
                    Console.WriteLine($"The ogre falls after {round} rounds.");

                    static class Combat
                    {
                        public static int Damage(int rage) => 8 + rage / 10;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.7.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0103**: The name 'arrows' does not exist in the current context, on the last line. Fix it so it prints:

                    ```text
                    Volley 1: 4 arrows
                    Volley 2: 8 arrows
                    Volley 3: 12 arrows
                    Last volley: 12 arrows
                    ```
                    """,
                BrokenCode = """
                    for (int i = 1; i <= 3; i++)
                    {
                        int arrows = i * 4;
                        Console.WriteLine($"Volley {i}: {arrows} arrows");
                    }
                    Console.WriteLine($"Last volley: {arrows} arrows");
                    """,
                ExpectedOutput = "Volley 1: 4 arrows\nVolley 2: 8 arrows\nVolley 3: 12 arrows\nLast volley: 12 arrows",
                Hint = "arrows is declared inside the loop, so it's gone after the loop. Declare it before the loop, starting at 0, and only change it inside.",
                Solution = """
                    int arrows = 0;
                    for (int i = 1; i <= 3; i++)
                    {
                        arrows = i * 4;
                        Console.WriteLine($"Volley {i}: {arrows} arrows");
                    }
                    Console.WriteLine($"Last volley: {arrows} arrows");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.7.d2",
                Prompt = """
                    This program should count the swings, but it prints `Swings so far: 1` three times, because the counter is made fresh on every call. Keep the count in the top-level statements instead, and pass it to Swing with ref, so it prints:

                    ```text
                    Swings so far: 1
                    Swings so far: 2
                    Swings so far: 3
                    ```
                    """,
                BrokenCode = """
                    Training.Swing();
                    Training.Swing();
                    Training.Swing();

                    static class Training
                    {
                        public static void Swing()
                        {
                            int swings = 0;
                            swings++;
                            Console.WriteLine($"Swings so far: {swings}");
                        }
                    }
                    """,
                ExpectedOutput = "Swings so far: 1\nSwings so far: 2\nSwings so far: 3",
                Hint = "Declare int swings = 0; at the top, give Swing a ref int parameter instead of its local variable, and pass ref swings in every call.",
                Solution = """
                    int swings = 0;
                    Training.Swing(ref swings);
                    Training.Swing(ref swings);
                    Training.Swing(ref swings);

                    static class Training
                    {
                        public static void Swing(ref int swings)
                        {
                            swings++;
                            Console.WriteLine($"Swings so far: {swings}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between a variable's scope and its lifetime?",
                null,
                ["Scope is where in the code its name can be used; lifetime is how long it exists while the program runs", "Scope is how long it exists; lifetime is where its name can be used", "They're two words for the same thing", "Scope is for variables and lifetime is for methods"],
                0,
                "Scope is about the text, and the compiler checks it. Lifetime is about time, while the program runs."),
            new QuizQuestion(
                "A variable is declared inside a loop's block. What happens to it on each trip round?",
                null,
                ["It's made again, with its starting value", "It keeps its value from the last trip", "It's made once, on the first trip only", "It can't be changed after the first trip"],
                0,
                "Its lifetime is one run of the block. That's why a total declared inside the loop never adds up."),
            new QuizQuestion(
                "Why does a method in a static class get CS8801 when it uses gold from the top-level statements?",
                null,
                ["Methods in a class can't see the top-level variables, so gold has to be passed in", "gold isn't public", "gold has no value yet", "Top-level variables can only be used once"],
                0,
                "Only local functions, written among the statements, can see the top-level variables. Class methods get what they need through their parameters."),
            new QuizQuestion(
                "How long does a variable in your top-level statements live?",
                null,
                ["For the whole program", "Until the next method call", "For one line", "Until the first loop ends"],
                0,
                "The top-level statements run from the start of the program to the end, so their variables last that long."),
            new QuizQuestion(
                "Where's the best place to declare a variable?",
                null,
                ["In the smallest block that needs it, close to where it's first used", "At the very top of the file, always", "Inside a loop, so it's fresh each time", "In a class, so every method can see it"],
                0,
                "The smaller the scope, the fewer names are in reach on any line, and the fewer can be mixed up."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.7.c1", "What is a variable's lifetime?", "How long it exists while the program runs: from when it's made until it's no longer needed."),
            new RecapCard("1.13.7.c2", "Scope or lifetime: which does the compiler check?", "Scope: which lines can use a name. Lifetime is about what happens while the program runs."),
            new RecapCard("1.13.7.c3", "What happens to a variable declared inside a loop's block?", "It's made again, with its starting value, on every trip round the loop."),
            new RecapCard("1.13.7.c4", "How do you keep a value across several calls?", "Keep it in a variable that lives longer, in the caller, and pass it in: with ref, or by storing the new value the method hands back."),
        ],
    };

    private static LessonContent ProjectAdventurersToolkit() => new()
    {
        LessonId = "1.13.8",
        Concept = """
            **What you'll build:** an adventurer's toolkit. It's a set of small methods that a game needs again and again, kept in static classes, and a short program that uses them for a stop in the town of Ashford. Ayla and her companion Wren sell three wolf pelts, split the gold with the hunter who helped them, shop for supplies and rest at the inn. Every idea in this unit has a job to do.

            **A sample run.** If the player types `arrow 5`, `saddle 1`, `potion two`, `potion 2`, `lantern 1` and then `done`, the program prints:

            ```text
            Ayla | Health [######----] 18/30 | Gold 20
            Wren | Health [###-------] 9/30
            Three pelts sell for 47 gold.
            Split three ways, your share is 15, and 2 go to the temple.
            What will you buy? Type an item and how many, such as rope 2, or done.
            You buy arrow x5 for 10 gold.
            No saddle for sale here.
            The shopkeeper squints. Try: rope 2
            You buy potion x2 for 16 gold.
            You can't afford lantern x1: it costs 12 gold, and you have 9.
            You spent 26 gold at the shop.
            Ayla rests at the inn for 1 gold.
            Wren rests at the inn for 1 gold.
            Ayla | Health [##########] 30/30 | Gold 7
            Wren | Health [##########] 30/30
            ```

            **The toolkit.** Five static classes, each holding one kind of job:

            - `Kit.Status` hands back a hero's status line. Its health bar is drawn by a local function, and an overload adds the gold.
            - `Loot.Total` adds up any number of prices, with params. `Loot.Split` shares gold out, handing back the share and the leftover through out parameters.
            - `Purse.TrySpend` takes gold by ref, but only if there's enough, and says whether it did.
            - `Inn.Rest` heals a hero by ref, if the purse can pay for the room.
            - `Shop.TryFindPrice` and `Shop.TryReadOrder` follow the Try pattern, and `Shop.Buy` puts them to work.

            The gold and both heroes' health live in the top-level statements, because they must last the whole visit. The classes can't see them, so every method gets what it needs through its parameters.

            **The plan:**

            1. The status line: `Kit.Status`, with the bar drawn by a local function.
            2. Gold in the status line: an overload of Status.
            3. Selling the pelts: `Loot.Total`, with params.
            4. Sharing the sale: `Loot.Split`, with out.
            5. A night at the inn: `Purse.TrySpend` and `Inn.Rest`, with ref.
            6. The shop: `Shop.TryFindPrice` and `Shop.Buy`.
            7. Reading orders: `Shop.TryReadOrder`, on a list of orders written in the code.
            8. The player shops: orders typed in until `done`, and what was spent.

            Each step is one exercise, and each starts from your code from the step before, so by the last one you have the whole program. Run it after every step and check the new lines against the plan.
            """,
        UnderTheHood = """
            Programmers plan a program like this from the outside in. They start with the sample run, and for each line ask: which job prints this, and what does that job need to know? Each job becomes a method, and methods that belong together share a class.

            **Choosing each method's shape.** The ideas from this unit are a checklist:

            - One answer to hand back? Return it, as Total does.
            - More than one answer? Out parameters, as Split does, or the Try pattern when the job can fail.
            - Has to change the caller's variables? ref, as TrySpend and Rest do.
            - Takes any number of the same thing? params, as Total does.
            - A helper only one method needs? A local function, as Bar is.
            - The same job for different information? An overload, as the two Status methods are.

            **Build the smallest piece first.** The status line needs nothing else, so it comes first, and it can be tested with numbers you can check by hand: 18 of 30 health is six tenths, so six # signs.

            **Keep every step runnable.** Each step adds a line or two to the output. When a step goes wrong, the mistake is almost always in what that step added.

            **Test the awkward cases on purpose.** The sample run includes an item the shop doesn't sell, an order that isn't a number, and something the hero can't afford. Each one takes a different path through Buy or TryReadOrder, so each path gets run at least once. Testing only the happy path leaves the others to surprise the player.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller toolkit: the camp",
                """
                int food = 4;
                int firewood = 2;

                Console.WriteLine(Camp.Supplies(food, firewood));
                Camp.Gather(ref food, ref firewood, 3, 5);
                Console.WriteLine(Camp.Supplies(food, firewood));

                static class Camp
                {
                    public static string Supplies(int food, int firewood)
                    {
                        return $"Food {Pips(food)} | Firewood {Pips(firewood)}";

                        string Pips(int amount) => "".PadRight(amount, '*');
                    }

                    public static void Gather(ref int food, ref int firewood, int berries, int sticks)
                    {
                        food += berries;
                        firewood += sticks;
                        Console.WriteLine($"You gather {berries} food and {sticks} firewood.");
                    }
                }
                """,
                """
                This prints the camp's supplies as rows of stars, a line about gathering, then the supplies again: 7 stars of food and 7 of firewood.

                It has the same shape as the toolkit, only smaller. The supplies live in the top-level statements. Supplies hands back a line, with its stars drawn by a local function, Pips, written after the return statement. Gather changes two of the caller's variables, so it takes both by ref.

                **Try this:** add a method `Cook` that takes food by ref, uses up 2, and prints `You cook a stew.`, and call it before the last line.
                """),
            new WorkedExample(
                "A smaller shop: the smith",
                """
                int gold = 12;
                Smithy.Repair(ref gold, "sword", "helm", "shield");
                Console.WriteLine($"Gold left: {gold}");

                static class Smithy
                {
                    public static void Repair(ref int gold, params string[] items)
                    {
                        foreach (string item in items)
                        {
                            if (!TryFindCost(item, out int cost))
                            {
                                Console.WriteLine($"The smith can't mend a {item}.");
                            }
                            else if (cost > gold)
                            {
                                Console.WriteLine($"Mending the {item} costs {cost}. Not today.");
                            }
                            else
                            {
                                gold -= cost;
                                Console.WriteLine($"The smith mends your {item} for {cost} gold.");
                            }
                        }
                    }

                    public static bool TryFindCost(string item, out int cost)
                    {
                        cost = item switch
                        {
                            "sword" => 5,
                            "helm" => 9,
                            _ => 0,
                        };
                        return cost > 0;
                    }
                }
                """,
                """
                This mends the sword for 5 gold, can't afford the helm with the 7 left, can't mend a shield at all, and ends with `Gold left: 7`.

                Repair uses three of this unit's ideas at once: ref for the gold it spends, params for the items, and the Try pattern, with out, to look up each cost. The three branches of its if statement are the three ways a repair can go, and the call at the top was chosen so that each one runs.

                **Try this:** start with 20 gold. Now the helm gets mended too, and 6 gold is left.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Kit.Status("Ayla", 24, 30));

                static class Kit
                {
                    public static string Status(string name, int health, int maxHealth)
                    {
                        return $"{name} | Health {Bar()} {health}/{maxHealth}";

                        string Bar()
                        {
                            int filled = health * 10 / maxHealth;
                            return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                        }
                    }
                }
                """,
                "What does this print?",
                ["Ayla | Health [########--] 24/30", "Ayla | Health [######----] 24/30", "Ayla | Health [########] 24/30", "Nothing: Bar is written after the return statement, so it never runs"],
                0,
                "24 × 10 / 30 is 8, so the bar has 8 # signs, padded with dashes to 10. Bar is called inside the return statement, so where it's written doesn't matter."),
            new PredictQuestion(
                """
                int gold = 10;
                Purse.TrySpend(ref gold, 12);
                Console.WriteLine(gold);

                static class Purse
                {
                    public static bool TrySpend(ref int gold, int cost)
                    {
                        if (cost > gold)
                        {
                            return false;
                        }

                        gold -= cost;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["10", "-2", "12", "Nothing: error, because the true or false isn't used"],
                0,
                "12 is more than 10, so the guard clause hands back false before the gold is touched. Ignoring a return value is allowed."),
            new PredictQuestion(
                """
                bool ok = Shop.TryReadOrder("potion two", out string item, out int quantity);
                Console.WriteLine($"{ok} [{item}] {quantity}");

                static class Shop
                {
                    public static bool TryReadOrder(string text, out string item, out int quantity)
                    {
                        string[] words = text.Split(' ');
                        if (words.Length == 2 && int.TryParse(words[1], out quantity) && quantity > 0)
                        {
                            item = words[0];
                            return true;
                        }

                        item = "";
                        quantity = 0;
                        return false;
                    }
                }
                """,
                "What does this print?",
                ["False [] 0", "False [potion] 0", "True [potion] 2", "Nothing: quantity has no value"],
                0,
                "\"two\" isn't a number, so int.TryParse fails and the method takes its last path, filling in an empty item and 0, and handing back false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the status line",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The adventurer's toolkit`, keeps Ayla's health (18), Wren's health (9) and the max health (30) in variables, and prints both heroes' status lines:

                    ```text
                    Ayla | Health [######----] 18/30
                    Wren | Health [###-------] 9/30
                    ```

                    Write a static class `Kit` with a method `Status` that takes a name, a health and a max health, and hands back the line. Status draws the bar with a local function, `Bar`: a # for each tenth of the max that the health fills, worked out as health × 10 / max, then dashes up to 10 characters, all in square brackets.
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30\nWren | Health [###-------] 9/30",
                MustContain = ["static class Kit", "string Bar()"],
                MustNotContain = ["##", "--"],
                Hint = "\"\".PadRight(filled, '#') makes filled # signs, and .PadRight(10, '-') after it fills the rest with dashes. Bar can go after Status's return statement.",
                Solution = """
                    // The adventurer's toolkit
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: gold in the status line",
                Prompt = """
                    Ayla carries the party's gold: 20 to start with. Keep it in a variable at the top, and add a second overload of Status that also takes the gold. It calls the first overload and adds ` | Gold ` and the gold after it. Use it for Ayla's line; Wren's stays as it is:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30",
                MustContain = [", gold)"],
                MustNotContain = ["##", "--"],
                Hint = "The new overload has four parameters, and its body can be one line: => $\"{Status(name, health, maxHealth)} | Gold {gold}\";.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: selling the pelts",
                Prompt = """
                    The three pelts sell for 12, 20 and 15 gold. Add a static class `Loot` with a method `Total` that adds up any number of prices passed with params. Below the status lines, work out the sale with it and print it:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.",
                MustContain = ["static class Loot", "params int[]", "Loot.Total(12, 20, 15)"],
                MustNotContain = ["47"],
                Hint = "Total is the method from lesson 1.13.5: a running total and a foreach over the params array. Keep the sale in a variable, because the next step needs it.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: sharing the sale",
                Prompt = """
                    The sale is split three ways, with the hunter who helped. Add a method `Split` to Loot that takes some gold and a number of people, and fills in two out parameters: each share, and the leftover, which goes to the temple. Add the party's share to the gold, say how it was split, and print both status lines again at the end:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    Split three ways, your share is 15, and 2 go to the temple.
                    Ayla | Health [######----] 18/30 | Gold 35
                    Wren | Health [###-------] 9/30
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.\nSplit three ways, your share is 15, and 2 go to the temple.\nAyla | Health [######----] 18/30 | Gold 35\nWren | Health [###-------] 9/30",
                MustContain = ["out int share", "out int leftover"],
                MustNotContain = ["35", "Gold 20"],
                Hint = "Split is the method from lesson 1.13.4. Call it with out int share, out int leftover, then gold += share; before printing.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: a night at the inn",
                Prompt = """
                    Before the last two status lines, both heroes rest at the inn. A room is 1 gold each, from the same purse. Add two static classes:

                    - `Purse`, with a method `TrySpend` that takes the gold by ref and a cost. If the gold covers the cost, it takes the cost away and hands back true; otherwise it changes nothing and hands back false.
                    - `Inn`, with a method `Rest` that takes a name, the gold by ref, a health by ref and the max health. It pays for the room with TrySpend; if it can, the health goes up to the max and it prints `Ayla rests at the inn for 1 gold.`, with the hero's name. If it can't, it prints `Ayla can't pay for a room and sleeps in the stable.`, and the health doesn't change.

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    Split three ways, your share is 15, and 2 go to the temple.
                    Ayla rests at the inn for 1 gold.
                    Wren rests at the inn for 1 gold.
                    Ayla | Health [##########] 30/30 | Gold 33
                    Wren | Health [##########] 30/30
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.\nSplit three ways, your share is 15, and 2 go to the temple.\nAyla rests at the inn for 1 gold.\nWren rests at the inn for 1 gold.\nAyla | Health [##########] 30/30 | Gold 33\nWren | Health [##########] 30/30",
                MustContain = ["static class Purse", "static class Inn", "ref int health", "Purse.TrySpend(ref gold, 1)"],
                MustNotContain = ["33", "Ayla rests", "Wren rests"],
                Hint = "TrySpend is a guard clause: return false if the cost is more than the gold, otherwise take it away and return true. Rest calls Purse.TrySpend(ref gold, 1), passing on its own ref gold, and returns early if that fails.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the shop",
                Prompt = """
                    Between the split and the inn, the hero goes shopping. Add a static class `Shop` with two methods:

                    - `TryFindPrice`, which takes an item and hands back true if the shop sells it, with its price through an out parameter: rope 3, torch 1, arrow 2, potion 8 and lantern 12. For anything else it hands back false, with 0.
                    - `Buy`, which takes the gold by ref, an item and a quantity. If the shop doesn't sell the item, it says so. Otherwise it works out the cost and pays with Purse.TrySpend, saying what was bought, or that the hero can't afford it.

                    Buy 5 arrows, 1 saddle, 2 potions and 1 lantern, in that order:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    Split three ways, your share is 15, and 2 go to the temple.
                    You buy arrow x5 for 10 gold.
                    No saddle for sale here.
                    You buy potion x2 for 16 gold.
                    You can't afford lantern x1: it costs 12 gold, and you have 9.
                    Ayla rests at the inn for 1 gold.
                    Wren rests at the inn for 1 gold.
                    Ayla | Health [##########] 30/30 | Gold 7
                    Wren | Health [##########] 30/30
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.\nSplit three ways, your share is 15, and 2 go to the temple.\nYou buy arrow x5 for 10 gold.\nNo saddle for sale here.\nYou buy potion x2 for 16 gold.\nYou can't afford lantern x1: it costs 12 gold, and you have 9.\nAyla rests at the inn for 1 gold.\nWren rests at the inn for 1 gold.\nAyla | Health [##########] 30/30 | Gold 7\nWren | Health [##########] 30/30",
                MustContain = ["static class Shop", "bool TryFindPrice(", "out int price", "Purse.TrySpend(ref gold, cost)"],
                MustNotContain = ["You buy arrow", "x5 for"],
                Hint = "Buy starts with if (!TryFindPrice(item, out int price)) and an early return. Then the cost is price * quantity, and a second guard clause handles if (!Purse.TrySpend(ref gold, cost)).",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Shop.Buy(ref gold, "arrow", 5);
                    Shop.Buy(ref gold, "saddle", 1);
                    Shop.Buy(ref gold, "potion", 2);
                    Shop.Buy(ref gold, "lantern", 1);

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(ref int gold, string item, int quantity)
                        {
                            if (!TryFindPrice(item, out int price))
                            {
                                Console.WriteLine($"No {item} for sale here.");
                                return;
                            }

                            int cost = price * quantity;
                            if (!Purse.TrySpend(ref gold, cost))
                            {
                                Console.WriteLine($"You can't afford {item} x{quantity}: it costs {cost} gold, and you have {gold}.");
                                return;
                            }

                            Console.WriteLine($"You buy {item} x{quantity} for {cost} gold.");
                        }

                        public static bool TryFindPrice(string item, out int price)
                        {
                            price = item switch
                            {
                                "rope" => 3,
                                "torch" => 1,
                                "arrow" => 2,
                                "potion" => 8,
                                "lantern" => 12,
                                _ => 0,
                            };
                            return price > 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: reading orders",
                Prompt = """
                    Soon the player will type the orders, as an item and a quantity, such as `arrow 5`. Add a method `TryReadOrder` to Shop. It takes the text and hands back true for a good order, giving the item and the quantity through two out parameters. A good order is two words with one space between them, the second a whole number above 0. For a bad order it hands back false, with an empty item and 0.

                    Replace the four calls to Buy with an array of orders, `["arrow 5", "saddle 1", "potion two", "potion 2", "lantern 1"]`, and a loop that reads each one and buys it, or prints `The shopkeeper squints. Try: rope 2` when it can't be read:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    Split three ways, your share is 15, and 2 go to the temple.
                    You buy arrow x5 for 10 gold.
                    No saddle for sale here.
                    The shopkeeper squints. Try: rope 2
                    You buy potion x2 for 16 gold.
                    You can't afford lantern x1: it costs 12 gold, and you have 9.
                    Ayla rests at the inn for 1 gold.
                    Wren rests at the inn for 1 gold.
                    Ayla | Health [##########] 30/30 | Gold 7
                    Wren | Health [##########] 30/30
                    ```
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    Shop.Buy(ref gold, "arrow", 5);
                    Shop.Buy(ref gold, "saddle", 1);
                    Shop.Buy(ref gold, "potion", 2);
                    Shop.Buy(ref gold, "lantern", 1);

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(ref int gold, string item, int quantity)
                        {
                            if (!TryFindPrice(item, out int price))
                            {
                                Console.WriteLine($"No {item} for sale here.");
                                return;
                            }

                            int cost = price * quantity;
                            if (!Purse.TrySpend(ref gold, cost))
                            {
                                Console.WriteLine($"You can't afford {item} x{quantity}: it costs {cost} gold, and you have {gold}.");
                                return;
                            }

                            Console.WriteLine($"You buy {item} x{quantity} for {cost} gold.");
                        }

                        public static bool TryFindPrice(string item, out int price)
                        {
                            price = item switch
                            {
                                "rope" => 3,
                                "torch" => 1,
                                "arrow" => 2,
                                "potion" => 8,
                                "lantern" => 12,
                                _ => 0,
                            };
                            return price > 0;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.\nSplit three ways, your share is 15, and 2 go to the temple.\nYou buy arrow x5 for 10 gold.\nNo saddle for sale here.\nThe shopkeeper squints. Try: rope 2\nYou buy potion x2 for 16 gold.\nYou can't afford lantern x1: it costs 12 gold, and you have 9.\nAyla rests at the inn for 1 gold.\nWren rests at the inn for 1 gold.\nAyla | Health [##########] 30/30 | Gold 7\nWren | Health [##########] 30/30",
                MustContain = ["bool TryReadOrder(", "out string", "Shop.TryReadOrder("],
                MustNotContain = ["Shop.Buy(ref gold, \""],
                Hint = "Split the text on ' '. If there are 2 words and int.TryParse can read the second as a number above 0, fill in the item and return true; otherwise fill in \"\" and 0 and return false. The loop calls Shop.Buy(ref gold, item, quantity) with what it reads.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    string[] orders = ["arrow 5", "saddle 1", "potion two", "potion 2", "lantern 1"];
                    foreach (string order in orders)
                    {
                        if (Shop.TryReadOrder(order, out string item, out int quantity))
                        {
                            Shop.Buy(ref gold, item, quantity);
                        }
                        else
                        {
                            Console.WriteLine("The shopkeeper squints. Try: rope 2");
                        }
                    }

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(ref int gold, string item, int quantity)
                        {
                            if (!TryFindPrice(item, out int price))
                            {
                                Console.WriteLine($"No {item} for sale here.");
                                return;
                            }

                            int cost = price * quantity;
                            if (!Purse.TrySpend(ref gold, cost))
                            {
                                Console.WriteLine($"You can't afford {item} x{quantity}: it costs {cost} gold, and you have {gold}.");
                                return;
                            }

                            Console.WriteLine($"You buy {item} x{quantity} for {cost} gold.");
                        }

                        public static bool TryFindPrice(string item, out int price)
                        {
                            price = item switch
                            {
                                "rope" => 3,
                                "torch" => 1,
                                "arrow" => 2,
                                "potion" => 8,
                                "lantern" => 12,
                                _ => 0,
                            };
                            return price > 0;
                        }

                        public static bool TryReadOrder(string text, out string item, out int quantity)
                        {
                            string[] words = text.Split(' ');
                            if (words.Length == 2 && int.TryParse(words[1], out quantity) && quantity > 0)
                            {
                                item = words[0];
                                return true;
                            }

                            item = "";
                            quantity = 0;
                            return false;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player shops",
                Prompt = """
                    Now the player types the orders. In place of the array and its loop, print `What will you buy? Type an item and how many, such as rope 2, or done.`, then read orders until the player types `done`, dealing with each as before. If the input runs out, treat it as `done`. After shopping, say how much gold was spent at the shop: keep the gold from before shopping in a variable that lasts until then.

                    If the player types `arrow 5`, `saddle 1`, `potion two`, `potion 2`, `lantern 1` and `done`:

                    ```text
                    Ayla | Health [######----] 18/30 | Gold 20
                    Wren | Health [###-------] 9/30
                    Three pelts sell for 47 gold.
                    Split three ways, your share is 15, and 2 go to the temple.
                    What will you buy? Type an item and how many, such as rope 2, or done.
                    You buy arrow x5 for 10 gold.
                    No saddle for sale here.
                    The shopkeeper squints. Try: rope 2
                    You buy potion x2 for 16 gold.
                    You can't afford lantern x1: it costs 12 gold, and you have 9.
                    You spent 26 gold at the shop.
                    Ayla rests at the inn for 1 gold.
                    Wren rests at the inn for 1 gold.
                    Ayla | Health [##########] 30/30 | Gold 7
                    Wren | Health [##########] 30/30
                    ```

                    That's the whole toolkit, and the finished project.
                    """,
                StarterCode = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    string[] orders = ["arrow 5", "saddle 1", "potion two", "potion 2", "lantern 1"];
                    foreach (string order in orders)
                    {
                        if (Shop.TryReadOrder(order, out string item, out int quantity))
                        {
                            Shop.Buy(ref gold, item, quantity);
                        }
                        else
                        {
                            Console.WriteLine("The shopkeeper squints. Try: rope 2");
                        }
                    }

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(ref int gold, string item, int quantity)
                        {
                            if (!TryFindPrice(item, out int price))
                            {
                                Console.WriteLine($"No {item} for sale here.");
                                return;
                            }

                            int cost = price * quantity;
                            if (!Purse.TrySpend(ref gold, cost))
                            {
                                Console.WriteLine($"You can't afford {item} x{quantity}: it costs {cost} gold, and you have {gold}.");
                                return;
                            }

                            Console.WriteLine($"You buy {item} x{quantity} for {cost} gold.");
                        }

                        public static bool TryFindPrice(string item, out int price)
                        {
                            price = item switch
                            {
                                "rope" => 3,
                                "torch" => 1,
                                "arrow" => 2,
                                "potion" => 8,
                                "lantern" => 12,
                                _ => 0,
                            };
                            return price > 0;
                        }

                        public static bool TryReadOrder(string text, out string item, out int quantity)
                        {
                            string[] words = text.Split(' ');
                            if (words.Length == 2 && int.TryParse(words[1], out quantity) && quantity > 0)
                            {
                                item = words[0];
                                return true;
                            }

                            item = "";
                            quantity = 0;
                            return false;
                        }
                    }
                    """,
                Input = ["arrow 5", "saddle 1", "potion two", "potion 2", "lantern 1", "done"],
                ExpectedOutput = "Ayla | Health [######----] 18/30 | Gold 20\nWren | Health [###-------] 9/30\nThree pelts sell for 47 gold.\nSplit three ways, your share is 15, and 2 go to the temple.\nWhat will you buy? Type an item and how many, such as rope 2, or done.\nYou buy arrow x5 for 10 gold.\nNo saddle for sale here.\nThe shopkeeper squints. Try: rope 2\nYou buy potion x2 for 16 gold.\nYou can't afford lantern x1: it costs 12 gold, and you have 9.\nYou spent 26 gold at the shop.\nAyla rests at the inn for 1 gold.\nWren rests at the inn for 1 gold.\nAyla | Health [##########] 30/30 | Gold 7\nWren | Health [##########] 30/30",
                MustContain = ["Console.ReadLine()", "\"done\""],
                MustNotContain = ["\"arrow 5\"", "You spent 26"],
                Hint = "Read the first order before a while loop whose condition is order != \"done\", and read the next one at the end of each trip. Console.ReadLine() ?? \"done\" turns running out of input into done. Store the gold in a new variable before the loop, and subtract after it.",
                Solution = """
                    // The adventurer's toolkit
                    int gold = 20;
                    int aylaHealth = 18;
                    int wrenHealth = 9;
                    int maxHealth = 30;

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    int sale = Loot.Total(12, 20, 15);
                    Console.WriteLine($"Three pelts sell for {sale} gold.");
                    Loot.Split(sale, 3, out int share, out int leftover);
                    gold += share;
                    Console.WriteLine($"Split three ways, your share is {share}, and {leftover} go to the temple.");

                    int goldBeforeShopping = gold;
                    Console.WriteLine("What will you buy? Type an item and how many, such as rope 2, or done.");
                    string order = Console.ReadLine() ?? "done";
                    while (order != "done")
                    {
                        if (Shop.TryReadOrder(order, out string item, out int quantity))
                        {
                            Shop.Buy(ref gold, item, quantity);
                        }
                        else
                        {
                            Console.WriteLine("The shopkeeper squints. Try: rope 2");
                        }
                        order = Console.ReadLine() ?? "done";
                    }
                    Console.WriteLine($"You spent {goldBeforeShopping - gold} gold at the shop.");

                    Inn.Rest("Ayla", ref gold, ref aylaHealth, maxHealth);
                    Inn.Rest("Wren", ref gold, ref wrenHealth, maxHealth);

                    Console.WriteLine(Kit.Status("Ayla", aylaHealth, maxHealth, gold));
                    Console.WriteLine(Kit.Status("Wren", wrenHealth, maxHealth));

                    static class Kit
                    {
                        public static string Status(string name, int health, int maxHealth)
                        {
                            return $"{name} | Health {Bar()} {health}/{maxHealth}";

                            string Bar()
                            {
                                int filled = health * 10 / maxHealth;
                                return "[" + "".PadRight(filled, '#').PadRight(10, '-') + "]";
                            }
                        }

                        public static string Status(string name, int health, int maxHealth, int gold) =>
                            $"{Status(name, health, maxHealth)} | Gold {gold}";
                    }

                    static class Loot
                    {
                        public static int Total(params int[] prices)
                        {
                            int total = 0;
                            foreach (int price in prices)
                            {
                                total += price;
                            }
                            return total;
                        }

                        public static void Split(int gold, int people, out int share, out int leftover)
                        {
                            share = gold / people;
                            leftover = gold % people;
                        }
                    }

                    static class Purse
                    {
                        public static bool TrySpend(ref int gold, int cost)
                        {
                            if (cost > gold)
                            {
                                return false;
                            }

                            gold -= cost;
                            return true;
                        }
                    }

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            if (!Purse.TrySpend(ref gold, 1))
                            {
                                Console.WriteLine($"{name} can't pay for a room and sleeps in the stable.");
                                return;
                            }

                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(ref int gold, string item, int quantity)
                        {
                            if (!TryFindPrice(item, out int price))
                            {
                                Console.WriteLine($"No {item} for sale here.");
                                return;
                            }

                            int cost = price * quantity;
                            if (!Purse.TrySpend(ref gold, cost))
                            {
                                Console.WriteLine($"You can't afford {item} x{quantity}: it costs {cost} gold, and you have {gold}.");
                                return;
                            }

                            Console.WriteLine($"You buy {item} x{quantity} for {cost} gold.");
                        }

                        public static bool TryFindPrice(string item, out int price)
                        {
                            price = item switch
                            {
                                "rope" => 3,
                                "torch" => 1,
                                "arrow" => 2,
                                "potion" => 8,
                                "lantern" => 12,
                                _ => 0,
                            };
                            return price > 0;
                        }

                        public static bool TryReadOrder(string text, out string item, out int quantity)
                        {
                            string[] words = text.Split(' ');
                            if (words.Length == 2 && int.TryParse(words[1], out quantity) && quantity > 0)
                            {
                                item = words[0];
                                return true;
                            }

                            item = "";
                            quantity = 0;
                            return false;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.8.d1",
                Prompt = """
                    After a night at the inn, Ayla's gold goes down, but her health doesn't go up. This should print `Health 30, gold 4`, but it prints `Health 12, gold 4`. Fix it:

                    ```text
                    Ayla rests at the inn for 1 gold.
                    Health 30, gold 4
                    ```
                    """,
                BrokenCode = """
                    int gold = 5;
                    int health = 12;
                    Inn.Rest("Ayla", ref gold, health, 30);
                    Console.WriteLine($"Health {health}, gold {gold}");

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, int health, int maxHealth)
                        {
                            gold -= 1;
                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla rests at the inn for 1 gold.\nHealth 30, gold 4",
                Hint = "Compare how gold and health are passed. Which one does Rest change for real, and which only as a copy?",
                Solution = """
                    int gold = 5;
                    int health = 12;
                    Inn.Rest("Ayla", ref gold, ref health, 30);
                    Console.WriteLine($"Health {health}, gold {gold}");

                    static class Inn
                    {
                        public static void Rest(string name, ref int gold, ref int health, int maxHealth)
                        {
                            gold -= 1;
                            health = maxHealth;
                            Console.WriteLine($"{name} rests at the inn for 1 gold.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is Bar a local function inside Status, rather than a method of Kit?",
                null,
                ["Only Status needs it, so it's kept inside Status", "Methods of a class can't draw bars", "Local functions run faster than class methods", "Kit can only have one method"],
                0,
                "A helper that only one method uses belongs inside that method, out of the class's list."),
            new QuizQuestion(
                "Why does Shop.Buy take the gold by ref?",
                null,
                ["Buying changes the hero's gold, which lives in the top-level statements", "ref makes the purchase faster", "Methods in a class can't take an int any other way", "So that Buy can hand back the price"],
                0,
                "Buy must change the caller's gold. A class method can't see the top-level gold, so it's handed over with ref."),
            new QuizQuestion(
                "Why does TryReadOrder use out parameters?",
                null,
                ["It has an item and a quantity to give back, as well as true or false", "Because it reads from the console", "Because out parameters can be left empty", "So that the order text can be changed"],
                0,
                "Its return value says whether the order made sense; the out parameters carry the two answers. That's the Try pattern."),
            new QuizQuestion(
                "Why are the gold and both heroes' health declared in the top-level statements?",
                null,
                ["They must last the whole visit, across many calls", "Variables can only be declared there", "So that the classes can see them directly", "Because ref only works on top-level variables"],
                0,
                "A value that has to last belongs in a variable whose lifetime is long enough. The classes still can't see them, so they're passed in."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.8.c1", "How do you choose between return, out and ref?", "return for one answer; out for extra answers, or with the Try pattern; ref when the method must change the caller's own variables."),
            new RecapCard("1.13.8.c2", "When does params fit a method?", "When callers naturally pass a few values of the same kind, such as prices or names, and the method treats them as one array."),
            new RecapCard("1.13.8.c3", "How do you build a program like the toolkit?", "One small piece at a time, running it after each step and checking the new lines, and testing the awkward cases on purpose."),
        ],
    };
}
