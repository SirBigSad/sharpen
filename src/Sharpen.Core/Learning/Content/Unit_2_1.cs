namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.1, Classes and objects: bundling data and behaviour into objects of your own.</summary>
internal static class Unit_2_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatOopSolves(),
        ClassesAsBlueprints(),
        CreatingObjectsWithNew(),
        Fields(),
        MethodsOnObjects(),
        TheThisKeyword(),
        ReferencesAndNull(),
        TargetTypedNew(),
        ObjectsInMemory(),
    ];

    private static LessonContent WhatOopSolves() => new()
    {
        LessonId = "2.1.1",
        Concept = """
            So far your programs have been made of variables and methods. That works well for small things, but as a program grows, the data about one thing ends up scattered. **Object-oriented programming (OOP)** is the style C# was built around to fix that.

            **The problem.** Picture a hero with a name, health and gold. That's three variables. Three heroes is nine variables, or three **parallel arrays**, where `names[0]`, `healths[0]` and `golds[0]` all describe the same hero:

            ```
            string[] names = ["Ayla", "Borin", "Cara"];
            int[] healths = [120, 95, 80];
            int[] golds = [15, 40, 5];
            ```

            Nothing ties those arrays together except your memory. Sort one, or add a hero to one and forget another, and every hero after that gets the wrong numbers. Methods suffer too: a method that prints a hero needs every piece passed in separately, and a method that changes a hero's health has to hand the new value back.

            **The idea.** OOP bundles the **data** about a thing and the **behaviour** that works on that data into one unit, called an **object**. You describe the shape once, in a **class**, and then make as many objects from it as you need:

            ```
            class Hero
            {
                public string Name = "";
                public int Health;

                public void TakeDamage(int amount)
                {
                    Health -= amount;
                }
            }
            ```

            Now one variable holds a whole hero, and the hero knows how to take damage:

            ```
            var ayla = new Hero();
            ayla.Name = "Ayla";
            ayla.Health = 120;
            ayla.TakeDamage(15);
            ```

            **An analogy.** Think of a character sheet. The blank printed sheet is the class: it says every character has a name, health and gold. Each filled-in sheet is an object. Everything about one character is on one sheet, and the rules for changing it travel with it.

            **You've used objects already.** A string is an object: it holds its characters, it has data like `name.Length`, and it has behaviour like `name.ToUpper()`. Arrays are objects with a `Length`. A `StringBuilder` is an object you made with `new`. This unit teaches you to write classes of your own.

            **What OOP gives you:**

            - One variable per thing, instead of one per piece of data.
            - Methods with fewer parameters, because they take whole objects.
            - Rules in one place: `TakeDamage` is the only code that needs to know how damage works.
            - A path to bigger ideas, often called the four pillars: **encapsulation** (unit 2.4), **abstraction** (units 2.6 and 2.8), **inheritance** (unit 2.6) and **polymorphism** (unit 2.7).

            OOP isn't the answer to everything. A quick calculation is still best as a plain method, and a throwaway pair of values can be a tuple (unit 1.16). Reach for a class when something has data that belongs together and behaviour that goes with it, like a hero, a monster or a quest.

            **Errors you'll meet:** **CS0246** means the compiler can't find a class with the name you typed, and **CS1061** means a type doesn't have the member you asked for. Both are usually spelling or capital letters.
            """,
        UnderTheHood = """
            C# has been object-oriented since its first version, and .NET is built the same way. Every type, from `int` to `string` to the classes you write, belongs to one family tree whose root is a type called `object`. Lesson 2.6.9 looks at that root closely.

            Even your top-level statements live inside a class. As lesson 1.18.3 showed, the compiler wraps them in a hidden class called `Program`, and the local functions you write among them become methods of that class. In compiled .NET code, every method belongs to a type.

            When you declare a class, the compiler writes a description of it into the assembly's **metadata**: its name, the name and type of each field, and each method with its IL code. When your program first needs the class, the runtime reads that description and works out how much memory one object takes.

            Each object gets its own copy of the fields, but the methods' code exists only once, shared by every object. So how does `ayla.TakeDamage(15)` know to change Ayla's health and not Borin's? The call quietly passes the object along with the arguments, and the method works on whichever object it was given. Lesson 2.1.6 shows that hidden argument, `this`.
            """,
        Examples =
        [
            new WorkedExample(
                "The old way: parallel arrays",
                """
                string[] names = ["Ayla", "Borin"];
                int[] healths = [120, 95];
                int[] golds = [15, 40];

                for (var i = 0; i < names.Length; i++)
                {
                    PrintHero(names[i], healths[i], golds[i]);
                }

                void PrintHero(string name, int health, int gold)
                {
                    Console.WriteLine($"{name}: {health} HP, {gold} gold");
                }
                """,
                """
                This is how you'd store two heroes with only what Part 1 taught you.

                - Each array holds one kind of data. Index 0 in every array is Ayla, and index 1 is Borin.
                - The loop uses the same `i` in all three arrays. That shared index is the only thing keeping each hero's data together.
                - `PrintHero` needs three parameters, one per piece of data. A hero with ten pieces of data would need ten.

                It prints `Ayla: 120 HP, 15 gold` and `Borin: 95 HP, 40 gold`. Now try adding a third name to `names` without touching the other arrays, and run it: the loop crashes with an `IndexOutOfRangeException`, because the arrays no longer line up.
                """),
            new WorkedExample(
                "The same heroes as objects",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                ayla.Health = 120;
                ayla.Gold = 15;

                var borin = new Hero();
                borin.Name = "Borin";
                borin.Health = 95;
                borin.Gold = 40;

                ayla.Print();
                borin.Print();

                class Hero
                {
                    public string Name = "";
                    public int Health;
                    public int Gold;

                    public void Print()
                    {
                        Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                    }
                }
                """,
                """
                The same output, organised around heroes instead of around kinds of data.

                - `class Hero` at the bottom describes what every hero has: a `Name`, `Health` and `Gold`, plus a `Print` method. The `public` keyword lets the code at the top use them.
                - `new Hero()` makes one hero object. The dot reaches inside it: `ayla.Name = "Ayla";` sets that hero's name.
                - `ayla.Print()` runs `Print` for Ayla. Inside `Print`, `Name` means the name of the hero it was called on, so the same method prints Borin's details when it's called as `borin.Print()`.

                Each hero's data now lives together, so nothing can drift out of step. Try adding a third hero: one `new Hero()`, three lines to fill it in, and one call to `Print`.
                """),
            new WorkedExample(
                "Objects you already know",
                """
                using System.Text;

                var zone = "Ashen Vale";
                Console.WriteLine(zone.Length);
                Console.WriteLine(zone.ToUpper());

                var log = new StringBuilder();
                log.Append("You enter the ");
                log.Append(zone);
                Console.WriteLine(log.ToString());
                """,
                """
                You've been using objects since Part 1.

                - `zone` holds a string object. `zone.Length` reads its data, and `zone.ToUpper()` asks it to do something. It's the same dot you'll use on your own objects.
                - `new StringBuilder()` creates an object, exactly the way `new Hero()` does. `log.Append` changes that object, and `log.ToString()` asks it for the finished text.

                It prints `10`, `ASHEN VALE` and `You enter the Ashen Vale`. Try typing `zone.` in the editor and look through the suggestions: they're the members every string has.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] names = ["Cara", "Ayla", "Borin"];
                int[] healths = [80, 120, 95];
                Array.Sort(names);
                Console.WriteLine($"{names[0]} has {healths[0]} HP");
                """,
                "What does this print?",
                ["Ayla has 80 HP", "Ayla has 120 HP", "Cara has 80 HP", "An error, because the arrays no longer match"],
                0,
                "Sort reorders names only. Ayla moves to index 0, but healths still starts with Cara's 80. Parallel arrays drift apart the moment one changes without the others."),
            new PredictQuestion(
                """
                var a = new Hero();
                var b = new Hero();
                a.Health = 50;
                b.Health = 70;
                a.TakeDamage(10);
                Console.WriteLine($"{a.Health} {b.Health}");

                class Hero
                {
                    public int Health;

                    public void TakeDamage(int amount)
                    {
                        Health -= amount;
                    }
                }
                """,
                "What does this print?",
                ["40 70", "40 60", "50 70", "40 40"],
                0,
                "Each object has its own Health. a.TakeDamage(10) works on a, so only a's health changes."),
            new PredictQuestion(
                """
                var name = "ayla";
                var loud = name.ToUpper();
                Console.WriteLine(name + " " + loud);
                """,
                "What does this print?",
                ["ayla AYLA", "AYLA AYLA", "ayla ayla", "An error, because strings aren't objects"],
                0,
                "ToUpper is behaviour that every string object has. It hands back a new string and leaves the original alone, because strings never change (lesson 1.9.6)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask a string",
                Prompt = "A string is an object. Print the length of `zone`, then `zone` in capitals, using the string's own members. Don't type the answers yourself.",
                StarterCode = """
                    var zone = "Ashen Vale";
                    // Print zone's length, then zone in capitals.
                    """,
                ExpectedOutput = "10\nASHEN VALE",
                MustContain = [".Length", ".ToUpper()"],
                MustNotContain = ["10", "ASHEN"],
                Hint = "zone.Length is the string's data and zone.ToUpper() is its behaviour. Put each one inside Console.WriteLine.",
                Solution = """
                    var zone = "Ashen Vale";
                    Console.WriteLine(zone.Length);
                    Console.WriteLine(zone.ToUpper());
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill in the sheet",
                Prompt = "`borin` is a new, empty hero. Set his `Name` to `Borin`, his `Health` to `95` and his `Gold` to `40`, then call `borin.Print()`. It should print `Borin: 95 HP, 40 gold`.",
                StarterCode = """
                    var borin = new Hero();
                    // Set Borin's name, health and gold here, then call Print.

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Borin: 95 HP, 40 gold",
                MustContain = ["borin.Name", "borin.Print()"],
                Hint = "Use the dot to reach each field, as in borin.Name = \"Borin\";. Then call the method the same way.",
                Solution = """
                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 95;
                    borin.Gold = 40;
                    borin.Print();

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A second hero",
                Prompt = "Ayla is ready. Add a second hero in a variable called `cara`, with the name `Cara`, `80` health and `5` gold, and print her with `Print` after Ayla.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;
                    ayla.Print();

                    // Add Cara here.

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP, 15 gold\nCara: 80 HP, 5 gold",
                MustContain = ["cara.Print()"],
                Hint = "Copy Ayla's pattern: var cara = new Hero(); then set her three fields and call cara.Print().",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;
                    ayla.Print();

                    var cara = new Hero();
                    cara.Name = "Cara";
                    cara.Health = 80;
                    cara.Gold = 5;
                    cara.Print();

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Loose variables into one object",
                Prompt = "These three variables all describe one hero. Rewrite the program to use the `Hero` class instead: make one `Hero`, fill in its fields, and print it in the same format. Remove the three loose variables.",
                StarterCode = """
                    var heroName = "Ayla";
                    var heroHealth = 120;
                    var heroGold = 15;
                    Console.WriteLine($"{heroName}: {heroHealth} HP, {heroGold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP, 15 gold",
                MustContain = ["new Hero()"],
                MustNotContain = ["heroName", "heroHealth", "heroGold"],
                Hint = "Start with var ayla = new Hero(); and set ayla.Name, ayla.Health and ayla.Gold. In the WriteLine, swap heroName for ayla.Name, and so on.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP, {ayla.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Teach the hero to heal",
                Prompt = "The code at the top calls `ayla.Heal(30)`, but `Hero` has no `Heal` method yet. Add a `public void Heal(int amount)` method that adds `amount` to `Health`, so the program prints `Ayla: 100 HP`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 70;
                    ayla.Heal(30);
                    ayla.Print();

                    class Hero
                    {
                        public string Name = "";
                        public int Health;

                        // Add a public Heal method here.

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 100 HP",
                MustContain = ["void Heal("],
                Hint = "Write it like TakeDamage in the lesson, but add instead of subtract. Inside the class you can use Health directly.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 70;
                    ayla.Heal(30);
                    ayla.Print();

                    class Hero
                    {
                        public string Name = "";
                        public int Health;

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A party in an array",
                Prompt = "Put `ayla` and `borin` into an array of heroes called `party`, then use a `foreach` loop to call `Print` on each one.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 95;
                    borin.Gold = 40;

                    // Make the party array and loop through it here.

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP, 15 gold\nBorin: 95 HP, 40 gold",
                MustContain = ["Hero[] party", "foreach"],
                Hint = "An array's element type can be your own class: Hero[] party = [ayla, borin]; Then loop with foreach (var hero in party) and call hero.Print().",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 95;
                    borin.Gold = 40;

                    Hero[] party = [ayla, borin];
                    foreach (var hero in party)
                    {
                        hero.Print();
                    }

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;

                        public void Print()
                        {
                            Console.WriteLine($"{Name}: {Health} HP, {Gold} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One parameter instead of three",
                Prompt = "`PrintHero` takes three separate values. Change it to take the whole hero, as `void PrintHero(Hero hero)`, and update the two calls to pass `ayla` and `borin`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 95;
                    borin.Gold = 40;

                    PrintHero(ayla.Name, ayla.Health, ayla.Gold);
                    PrintHero(borin.Name, borin.Health, borin.Gold);

                    void PrintHero(string name, int health, int gold)
                    {
                        Console.WriteLine($"{name}: {health} HP, {gold} gold");
                    }

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP, 15 gold\nBorin: 95 HP, 40 gold",
                MustContain = ["void PrintHero(Hero hero)", "PrintHero(ayla)", "PrintHero(borin)"],
                Hint = "Inside the method, read the data through the parameter: hero.Name, hero.Health and hero.Gold.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 95;
                    borin.Gold = 40;

                    PrintHero(ayla);
                    PrintHero(borin);

                    void PrintHero(Hero hero)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Health} HP, {hero.Gold} gold");
                    }

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Your own monster class",
                Prompt = "Write a class `Monster` with a `Name` (a string) and `Health` (an int), and a method `Describe()` that prints the name and health like `Grey Wolf (40 HP)`. Then create a Grey Wolf with `40` health and a Tusked Boar with `55`, and call `Describe()` on each.",
                StarterCode = """
                    // Create two monsters and describe them here.

                    // Write the Monster class below.
                    """,
                ExpectedOutput = "Grey Wolf (40 HP)\nTusked Boar (55 HP)",
                MustContain = ["class Monster", "Describe()"],
                MustNotContain = ["(40 HP)", "(55 HP)"],
                Hint = "Model it on the Hero class: two public fields with starting values, and a public void method that uses them in Console.WriteLine. The statements go at the top of the file and the class at the bottom.",
                Solution = """
                    var wolf = new Monster();
                    wolf.Name = "Grey Wolf";
                    wolf.Health = 40;

                    var boar = new Monster();
                    boar.Name = "Tusked Boar";
                    boar.Health = 55;

                    wolf.Describe();
                    boar.Describe();

                    class Monster
                    {
                        public string Name = "";
                        public int Health;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} ({Health} HP)");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.1.d1",
                Prompt = "This should print `Ayla: 120 HP`. The compiler says **CS0246: The type or namespace name 'Heroe' could not be found**.",
                BrokenCode = """
                    var ayla = new Heroe();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP",
                Hint = "Compare the name after new with the name after class.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.1.d2",
                Prompt = "This should print `Borin has 40 gold`. The compiler says **CS1061: 'Hero' does not contain a definition for 'gold'**.",
                BrokenCode = """
                    var borin = new Hero();
                    borin.gold = 40;
                    Console.WriteLine($"Borin has {borin.Gold} gold");

                    class Hero
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Borin has 40 gold",
                Hint = "C# is case-sensitive. Check the capital letter on the field's name.",
                Solution = """
                    var borin = new Hero();
                    borin.Gold = 40;
                    Console.WriteLine($"Borin has {borin.Gold} gold");

                    class Hero
                    {
                        public int Gold;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does object-oriented programming bundle together?",
                null,
                ["Data and the behaviour that works on it", "Variables and comments", "Classes and namespaces", "Methods and loops"],
                0,
                "An object holds its own data in fields, and the methods that work on that data travel with it."),
            new QuizQuestion(
                "What's the difference between a class and an object?",
                null,
                ["A class describes a kind of thing; an object is one particular thing made from it", "They're two words for exactly the same thing", "An object describes a kind of thing; a class is made from it", "A class holds data; an object holds methods"],
                0,
                "The class is the blank character sheet. Each object is one filled-in sheet with its own data."),
            new QuizQuestion(
                "Why do parallel arrays cause bugs?",
                null,
                ["Each thing's data is spread across arrays that must be kept in step by hand", "Arrays can't hold strings", "C# only allows one array per program", "They make the program too slow to run"],
                0,
                "Index 0 means the same hero only while every array is changed in exactly the same way. Sorting or adding to one breaks the link."),
            new QuizQuestion(
                "Is `name` an object here?",
                "string name = \"Ayla\";\nConsole.WriteLine(name.Length);",
                ["Yes: a string is an object with data and behaviour", "No, only classes you write make objects", "No, objects always need new", "Only after you call a method on it"],
                0,
                "Strings are objects of the built-in string class. Length is their data and methods like ToUpper are their behaviour."),
            new QuizQuestion(
                "Which pillar of OOP is about a class hiding its data and guarding its own rules?",
                null,
                ["Encapsulation", "Inheritance", "Polymorphism", "Compilation"],
                0,
                "Encapsulation keeps an object's data behind its methods. Unit 2.4 covers it."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.1.c1", "What problem does OOP solve?", "It keeps each thing's data and the code that works on it together in one object, instead of scattered variables and parallel arrays."),
            new RecapCard("2.1.1.c2", "Class vs object", "A class describes a kind of thing. An object is one instance made from it, with its own data."),
            new RecapCard("2.1.1.c3", "Name some objects you used before this unit.", "Strings (name.Length, name.ToUpper()), arrays (scores.Length) and StringBuilder."),
            new RecapCard("2.1.1.c4", "The four pillars of OOP", "Encapsulation, abstraction, inheritance and polymorphism."),
        ],
    };

    private static LessonContent ClassesAsBlueprints() => new()
    {
        LessonId = "2.1.2",
        Concept = """
            A **class** is a blueprint for a kind of object. It describes what every object of that kind holds and what it can do. Declaring a class creates a brand-new **type**, just like `int` or `string`, so you can make variables, parameters and arrays of it.

            ```
            class Potion
            {
                public string Name = "Minor Healing Potion";
                public int HealAmount = 25;

                public void Describe()
                {
                    Console.WriteLine($"{Name}: restores {HealAmount} health");
                }
            }
            ```

            **The parts:** the keyword `class`, the class's name, then braces holding its **members**. The members here are two **fields**, which hold data, and one **method**, which is behaviour. You'll meet fields and methods properly in this unit, and **properties** and **constructors** in units 2.2 and 2.3.

            **An analogy.** An architect's blueprint says where the doors and windows go, but you can't live in a blueprint. From one blueprint you can build a whole street of houses, each with its own furniture inside. The class is the blueprint, and objects are the houses.

            **A blueprint builds nothing on its own.** Declaring a class doesn't create any objects or run any of its code. The `Describe` method above only runs when you call it on a potion. The next lesson shows how to make objects with `new`.

            **Rules and conventions:**

            - Name classes with **PascalCase** singular nouns: `Hero`, `Potion`, `QuestLog`. Not `heroes` or `potion_class`.
            - In a file with top-level statements, classes go **after** the statements (error **CS8803** otherwise). Between classes, order doesn't matter: a class can use one declared below it.
            - Two classes can't share a name in the same namespace (error **CS0101**).
            - A class body holds declarations, not loose statements. A line like `Console.WriteLine("Hi");` belongs inside a method.
            - Larger projects usually put each class in its own file named after it, such as `Potion.cs`. Unit 2.12 covers organising code across files.

            **public, for now.** Members of a class are **private** unless you say otherwise: only code inside the class can use them. Code outside, like your top-level statements, gets error **CS0122**, which says the member "is inaccessible due to its protection level". In this unit, mark fields and methods `public` so you can use them from outside. Unit 2.4 explains access properly, and why private is often exactly what you want.

            **A class is a type.** Once `Potion` exists, you can write `Potion` anywhere a type goes: `Potion[] belt`, `void Drink(Potion potion)`, `Potion Brew()`.
            """,
        UnderTheHood = """
            The compiler turns each class into a **type definition** in the assembly's metadata. It records the class's name, each field's name and type, and each method's signature and IL code. Nothing about individual objects is stored there: it's purely a description.

            Classes you declare after top-level statements belong to the **global namespace**, the unnamed outermost namespace, so their full name is just `Potion`. In a file that starts with `namespace Emberfall;`, the full name would be `Emberfall.Potion`.

            A class with no access modifier is **internal**: any code in the same assembly (your program) can use it, but other assemblies can't. Its members default to **private**. Both defaults lean towards hiding, because it's easy to make something more visible later and hard to hide it again once other code depends on it.

            Every class you write automatically inherits from `object`. That's why every object already has a few members you never wrote, such as `ToString()` and `GetType()`. When you pass an object to `Console.WriteLine`, it calls `ToString()`, which by default returns the class's full name. Unit 2.10 shows how to make `ToString()` describe your objects properly.
            """,
        Examples =
        [
            new WorkedExample(
                "A class on its own does nothing",
                """
                Console.WriteLine("The blueprint is ready.");

                class Potion
                {
                    public string Name = "Minor Healing Potion";
                    public int HealAmount = 25;

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: restores {HealAmount} health");
                    }
                }
                """,
                """
                The program prints only `The blueprint is ready.`

                - The class declares two fields and a method, but no potion is ever made, so `Describe` never runs.
                - The class sits after the top-level statement, which is where classes go in a file like this.

                Try moving the `Console.WriteLine` line below the class. The compiler reports CS8803, because top-level statements must come first.
                """),
            new WorkedExample(
                "One blueprint, two potions",
                """
                var small = new Potion();
                var large = new Potion();
                large.Name = "Greater Healing Potion";
                large.HealAmount = 60;

                small.Describe();
                large.Describe();

                class Potion
                {
                    public string Name = "Minor Healing Potion";
                    public int HealAmount = 25;

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: restores {HealAmount} health");
                    }
                }
                """,
                """
                - `new Potion()` builds a potion from the blueprint. Each one starts with the values written in the class: `Minor Healing Potion` and `25`.
                - The second potion's fields are then changed. Only `large` changes, because each potion has fields of its own.
                - `small.Describe()` and `large.Describe()` run the same method, but each prints its own potion's data.

                It prints `Minor Healing Potion: restores 25 health`, then `Greater Healing Potion: restores 60 health`. Try making a third potion and describing it without changing any of its fields.
                """),
            new WorkedExample(
                "A class is a type",
                """
                Quest[] board = [new Quest(), new Quest()];
                board[0].Title = "Clear the cellar";
                board[0].RewardGold = 12;
                board[1].Title = "Find the lost ring";
                board[1].RewardGold = 30;

                foreach (var quest in board)
                {
                    PrintQuest(quest);
                }

                void PrintQuest(Quest posted)
                {
                    Console.WriteLine($"{posted.Title}: {posted.RewardGold} gold");
                }

                class Quest
                {
                    public string Title = "";
                    public int RewardGold;
                }
                """,
                """
                `Quest` is used as a type in three places:

                1. `Quest[] board` is an array whose elements are quests. The collection expression fills it with two new quests.
                2. `foreach (var quest in board)` gives you each quest in turn.
                3. `void PrintQuest(Quest posted)` takes a quest as its parameter, just as a method can take an `int`.

                `board[0].Title` reaches into the first quest. It prints `Clear the cellar: 12 gold` and `Find the lost ring: 30 gold`. Try adding a third `new Quest()` to the board and filling it in.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Start");

                class Bell
                {
                    public void Ring()
                    {
                        Console.WriteLine("Ding!");
                    }
                }
                """,
                "What does this print?",
                ["Start", "Start, then Ding!", "Ding!, then Start", "Nothing"],
                0,
                "Declaring a class doesn't run its methods. Ring only runs when it's called on a Bell object, and this program never makes one."),
            new PredictQuestion(
                """
                var potion = new Potion();
                Console.WriteLine(potion.Name);

                class Potion
                {
                    string Name = "Elixir";
                }
                """,
                "What happens?",
                ["Error CS0122: Name is inaccessible due to its protection level", "It prints Elixir", "It prints Potion", "It prints an empty line"],
                0,
                "With no access modifier, Name is private, so only code inside Potion can use it. Mark it public to read it from outside."),
            new PredictQuestion(
                """
                Console.WriteLine(new Lantern());

                class Lantern
                {
                    public int Oil = 10;
                }
                """,
                "What does this print?",
                ["Lantern", "10", "Oil = 10", "An empty line"],
                0,
                "WriteLine calls the object's ToString method, which by default returns the class's full name. Unit 2.10 shows how to change that."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first class",
                Prompt = "The top-level code uses a `Sword` class that doesn't exist yet (CS0246). Declare it below the statements, with a public string field `Name` set to `Iron Sword` and a public int field `Damage` set to `12`.",
                StarterCode = """
                    var sword = new Sword();
                    Console.WriteLine($"{sword.Name} deals {sword.Damage} damage");

                    // Declare the Sword class here.
                    """,
                ExpectedOutput = "Iron Sword deals 12 damage",
                MustContain = ["class Sword"],
                Hint = "Write class Sword followed by braces, with two field lines inside, such as public int Damage = 12;",
                Solution = """
                    var sword = new Sword();
                    Console.WriteLine($"{sword.Name} deals {sword.Damage} damage");

                    class Sword
                    {
                        public string Name = "Iron Sword";
                        public int Damage = 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Make them public",
                Prompt = "The compiler says **CS0122**: `Shield.Name` is inaccessible due to its protection level. Make both fields public so the program prints `Oak Shield blocks 6`.",
                StarterCode = """
                    var shield = new Shield();
                    Console.WriteLine($"{shield.Name} blocks {shield.Block}");

                    class Shield
                    {
                        string Name = "Oak Shield";
                        int Block = 6;
                    }
                    """,
                ExpectedOutput = "Oak Shield blocks 6",
                MustContain = ["public string Name", "public int Block"],
                Hint = "Members are private unless you say otherwise. Put public at the start of each field.",
                Solution = """
                    var shield = new Shield();
                    Console.WriteLine($"{shield.Name} blocks {shield.Block}");

                    class Shield
                    {
                        public string Name = "Oak Shield";
                        public int Block = 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Statements first",
                Prompt = "The compiler says **CS8803: Top-level statements must precede namespace and type declarations**. Reorder the file so it prints `The torch burns for 30 turns.`",
                StarterCode = """
                    class Torch
                    {
                        public int Turns = 30;
                    }

                    var torch = new Torch();
                    Console.WriteLine($"The torch burns for {torch.Turns} turns.");
                    """,
                ExpectedOutput = "The torch burns for 30 turns.",
                Hint = "Move the two statements above the class.",
                Solution = """
                    var torch = new Torch();
                    Console.WriteLine($"The torch burns for {torch.Turns} turns.");

                    class Torch
                    {
                        public int Turns = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A class as a parameter",
                Prompt = "Write a local function `void Show(Ring ring)` that prints a ring's name and bonus like `Ring of Quiet: +3 Will`, using the ring's fields. The call is already there.",
                StarterCode = """
                    var found = new Ring();
                    Show(found);

                    // Write Show here.

                    class Ring
                    {
                        public string Name = "Ring of Quiet";
                        public int Will = 3;
                    }
                    """,
                ExpectedOutput = "Ring of Quiet: +3 Will",
                MustContain = ["void Show(Ring ring)"],
                MustNotContain = ["\"Ring of Quiet:"],
                Hint = "Inside Show, the parameter ring is a whole Ring, so ring.Name and ring.Will reach its fields.",
                Solution = """
                    var found = new Ring();
                    Show(found);

                    void Show(Ring ring)
                    {
                        Console.WriteLine($"{ring.Name}: +{ring.Will} Will");
                    }

                    class Ring
                    {
                        public string Name = "Ring of Quiet";
                        public int Will = 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two classes, one program",
                Prompt = "Declare two classes, `Wolf` and `Bandit`, each with a public `Name` and a public `Health`. A new wolf should start as `Grey Wolf` with `40` health, and a new bandit as `Road Bandit` with `65`. The statements that use them are already written.",
                StarterCode = """
                    var wolf = new Wolf();
                    var bandit = new Bandit();
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                    Console.WriteLine($"{bandit.Name}: {bandit.Health} HP");

                    // Declare Wolf and Bandit here.
                    """,
                ExpectedOutput = "Grey Wolf: 40 HP\nRoad Bandit: 65 HP",
                MustContain = ["class Wolf", "class Bandit"],
                Hint = "Two class declarations, one after the other, each with a string field and an int field that have starting values.",
                Solution = """
                    var wolf = new Wolf();
                    var bandit = new Bandit();
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                    Console.WriteLine($"{bandit.Name}: {bandit.Health} HP");

                    class Wolf
                    {
                        public string Name = "Grey Wolf";
                        public int Health = 40;
                    }

                    class Bandit
                    {
                        public string Name = "Road Bandit";
                        public int Health = 65;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Name it well",
                Prompt = "This works, but the class name breaks two conventions: it isn't PascalCase, and it's plural even though each object is one hero. Rename the class to `Hero` and update the code that uses it.",
                StarterCode = """
                    var first = new heroes();
                    first.Name = "Ayla";
                    Console.WriteLine(first.Name);

                    class heroes
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Ayla",
                MustContain = ["class Hero", "new Hero()"],
                MustNotContain = ["heroes", "Heroes"],
                Hint = "Change the name in two places: after class, and after new.",
                Solution = """
                    var first = new Hero();
                    first.Name = "Ayla";
                    Console.WriteLine(first.Name);

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Behaviour in the blueprint",
                Prompt = "Give `Lantern` a public method `Describe()` that prints `Lantern with 10 oil`, using the `Oil` field rather than typing the number.",
                StarterCode = """
                    var lantern = new Lantern();
                    lantern.Describe();

                    class Lantern
                    {
                        public int Oil = 10;

                        // Add Describe here.
                    }
                    """,
                ExpectedOutput = "Lantern with 10 oil",
                MustContain = ["void Describe()", "{Oil}"],
                MustNotContain = ["with 10"],
                Hint = "Write public void Describe() with braces inside the class. Inside it, Oil means this lantern's oil, so put {Oil} in an interpolated string.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Describe();

                    class Lantern
                    {
                        public int Oil = 10;

                        public void Describe()
                        {
                            Console.WriteLine($"Lantern with {Oil} oil");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Design a companion",
                Prompt = "Design a `Companion` class with public fields `Name`, `Role` and `Loyalty`, and a public method `Describe()` that prints them like `Wren, healer, loyalty 40`. Then make two companions, Wren (`healer`, `40`) and Tamsin (`guardian`, `25`), and describe both.",
                StarterCode = """
                    // Make two companions and describe them here.

                    // Declare the Companion class below.
                    """,
                ExpectedOutput = "Wren, healer, loyalty 40\nTamsin, guardian, loyalty 25",
                MustContain = ["class Companion", "Describe()"],
                MustNotContain = ["loyalty 40", "loyalty 25"],
                Hint = "Two string fields that start as \"\" and an int field. Describe prints all three with one interpolated string. Then make each companion with new and fill in their fields.",
                Solution = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    wren.Role = "healer";
                    wren.Loyalty = 40;

                    var tamsin = new Companion();
                    tamsin.Name = "Tamsin";
                    tamsin.Role = "guardian";
                    tamsin.Loyalty = 25;

                    wren.Describe();
                    tamsin.Describe();

                    class Companion
                    {
                        public string Name = "";
                        public string Role = "";
                        public int Loyalty;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, {Role}, loyalty {Loyalty}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.2.d1",
                Prompt = "This should print `Minor Healing Potion costs 5 gold`. The compiler says **CS0101**: the namespace already contains a definition for `Potion`. Someone wrote the class twice. Merge them into one class.",
                BrokenCode = """
                    var potion = new Potion();
                    Console.WriteLine($"{potion.Name} costs {potion.Price} gold");

                    class Potion
                    {
                        public string Name = "Minor Healing Potion";
                    }

                    class Potion
                    {
                        public int Price = 5;
                    }
                    """,
                ExpectedOutput = "Minor Healing Potion costs 5 gold",
                Hint = "One class can hold both fields. Move Price into the first Potion and delete the second class.",
                Solution = """
                    var potion = new Potion();
                    Console.WriteLine($"{potion.Name} costs {potion.Price} gold");

                    class Potion
                    {
                        public string Name = "Minor Healing Potion";
                        public int Price = 5;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.2.d2",
                Prompt = "This should print `Grey Wolf`. The compiler says **CS0246: The type or namespace name 'monster' could not be found**.",
                BrokenCode = """
                    var wolf = new monster();
                    Console.WriteLine(wolf.Name);

                    class Monster
                    {
                        public string Name = "Grey Wolf";
                    }
                    """,
                ExpectedOutput = "Grey Wolf",
                Hint = "Class names are case-sensitive, like every other name in C#.",
                Solution = """
                    var wolf = new Monster();
                    Console.WriteLine(wolf.Name);

                    class Monster
                    {
                        public string Name = "Grey Wolf";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does declaring a class do on its own?",
                null,
                ["It describes a new type; no objects exist until you create them", "It creates one object of that class", "It runs the methods inside it", "It prints the class's fields"],
                0,
                "A class is a blueprint. Objects only appear when you build them with new."),
            new QuizQuestion(
                "Which is the best name for a class?",
                null,
                ["Potion", "potion", "Potions", "POTION"],
                0,
                "Classes are PascalCase singular nouns, because each object is one potion."),
            new QuizQuestion(
                "A field is declared as `int Gold;` with no access modifier. What code can use it?",
                null,
                ["Only code inside the class", "Any code in the program", "Only the top-level statements", "Nothing; it's an error"],
                0,
                "Members are private by default. Code outside the class gets CS0122."),
            new QuizQuestion(
                "In a file with top-level statements, where do classes go?",
                null,
                ["After the statements", "Before the statements", "In between the statements", "Only in a different file"],
                0,
                "Top-level statements come first, then classes. Otherwise you get CS8803."),
            new QuizQuestion(
                "You pass an object of your own class to Console.WriteLine. What prints?",
                null,
                ["The class's name", "All of its fields", "Nothing", "Its position in memory"],
                0,
                "WriteLine calls ToString, which by default returns the type's full name. Unit 2.10 shows how to override it."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.2.c1", "What is a class?", "A blueprint for a kind of object: it declares the data each object holds and what it can do. Declaring one creates a new type."),
            new RecapCard("2.1.2.c2", "What can a class body contain?", "Members: fields, methods, and later properties and constructors. Not loose statements: those belong inside methods."),
            new RecapCard("2.1.2.c3", "Default access of a class member", "private: only the class itself can use it. Mark members public to use them from outside, or you get CS0122."),
            new RecapCard("2.1.2.c4", "How should classes be named?", "With PascalCase singular nouns, like Hero, Potion or QuestLog."),
        ],
    };

    private static LessonContent CreatingObjectsWithNew() => new()
    {
        LessonId = "2.1.3",
        Concept = """
            A class is only a blueprint. To get something you can use, you create an **object** from it with the **new** operator:

            ```
            var ayla = new Hero();
            ```

            The object is also called an **instance** of the class, and making one is called **instantiation**. Three things happen on that line:

            1. `new` asks the runtime for a fresh piece of memory big enough for one `Hero`.
            2. Every field gets its starting value, and the class's **constructor** runs. The brackets after `Hero` are the call to that constructor.
            3. `new` hands back a **reference** to the object, a way of finding it, and the reference is stored in `ayla`.

            You haven't written a constructor yet. When a class doesn't have one, C# gives it an empty one that takes no arguments, called the **parameterless constructor**. In unit 2.3 you'll write your own, so objects can start with values, like `new Hero("Ayla")`.

            **Each new is a separate object.** Every time `new` runs, you get another object with its own fields. Change one wolf's health and every other wolf stays exactly as it was. A loop that runs `new` ten times makes ten objects.

            **Starting values.** A field with an initialiser, like `public int Health = 100;`, starts with that value in every new object. A field without one starts at its type's **default value**: `0` for numbers, `false` for `bool`, and `null` for strings and other classes. `null` means "no object at all", and lesson 2.1.7 is all about it. That's why string fields in these lessons start as `""`.

            **Three ways to write it:**

            - `var ayla = new Hero();` is the usual style for local variables, because the type is right there on the right.
            - `Hero ayla = new Hero();` says the type twice. You'll see it in older code.
            - `Hero ayla = new();` leaves the type off the right. Lesson 2.1.8 covers when that reads well.

            **Declaring isn't creating.** `Hero ayla;` makes a variable that can refer to a hero, but no hero exists yet. Use it before giving it one, and the compiler reports **CS0165: Use of unassigned local variable 'ayla'**. Leave out `new` itself, as in `Hero()`, and the compiler reports an error too: a class name on its own isn't something you can call.

            **Copying a variable doesn't copy the object.** `var twin = ayla;` gives you a second name for the same hero, not a second hero. If you want two heroes, use `new` twice. Lesson 2.1.7 explores this.
            """,
        UnderTheHood = """
            `new Hero()` compiles to a single IL instruction, `newobj`, which names the constructor to call. At run time it does three jobs:

            1. It allocates memory for the object on the **managed heap**, the area of memory where objects live (lesson 2.1.9).
            2. That memory is cleared to zeros before anything else touches it. All-zero bits mean `0`, `false` and `null`, which is exactly why fields without an initialiser start at their defaults.
            3. It calls the constructor, then leaves a reference to the new object for your code to store.

            Field initialisers aren't magic either. The compiler copies them into the start of the constructor, in the order they appear in the class. So `public int Health = 100;` really means "set Health to 100 each time a Hero is built".

            Allocating small objects is very fast in .NET, so don't be afraid of `new`. You never free objects yourself: when nothing refers to an object any more, the **garbage collector** reclaims its memory automatically. Lesson 2.1.9 and unit 13.2 cover how.

            Local variables are treated differently. C# won't let you read a local until it has definitely been assigned, which is what CS0165 is about. Fields can rely on their zeroed memory; locals must be given a value first.
            """,
        Examples =
        [
            new WorkedExample(
                "Every new is a new object",
                """
                var wolf = new Monster();
                wolf.Name = "Grey Wolf";
                wolf.Health = 40;

                var bear = new Monster();
                bear.Name = "Cave Bear";
                bear.Health = 90;

                wolf.Health -= 15;

                Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                Console.WriteLine($"{bear.Name}: {bear.Health} HP");

                class Monster
                {
                    public string Name = "";
                    public int Health;
                }
                """,
                """
                - Two `new Monster()` calls make two separate monsters. `wolf` refers to one and `bear` to the other.
                - `wolf.Health -= 15;` changes only the wolf's own `Health` field.

                It prints `Grey Wolf: 25 HP` and `Cave Bear: 90 HP`. The bear is untouched, because it has fields of its own. Try writing `var bear = wolf;` instead of `var bear = new Monster();` and see what happens to the wolf's name.
                """),
            new WorkedExample(
                "Fields start at their defaults",
                """
                var recruit = new Recruit();
                Console.WriteLine($"Level {recruit.Level}");
                Console.WriteLine($"Gold {recruit.Gold}");
                Console.WriteLine($"Resting {recruit.IsResting}");
                Console.WriteLine($"Name '{recruit.Name}'");

                class Recruit
                {
                    public int Level;
                    public double Gold;
                    public bool IsResting;
                    public string Name = "";
                }
                """,
                """
                None of the recruit's fields are set after `new`, so each shows its starting value:

                - `Level` is an `int` with no initialiser, so it's `0`.
                - `Gold` is a `double`, also `0`.
                - `IsResting` is a `bool`, so it's `False`.
                - `Name` has the initialiser `= ""`, so it's an empty string, shown between the quotes as `''`.

                Try removing `= ""` from `Name`. The program still runs, but the compiler warns you, because `Name` would start as `null`. Lessons 2.1.4 and 2.1.7 explain that warning.
                """),
            new WorkedExample(
                "Objects made in a loop",
                """
                var pack = new Monster[3];
                for (var i = 0; i < pack.Length; i++)
                {
                    pack[i] = new Monster();
                    pack[i].Name = $"Wolf {i + 1}";
                    pack[i].Health = 30 + i * 5;
                }

                foreach (var wolf in pack)
                {
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                }

                class Monster
                {
                    public string Name = "";
                    public int Health;
                }
                """,
                """
                - `new Monster[3]` makes an array with room for three monsters, but no monsters yet. Each slot starts as `null`.
                - Inside the loop, `pack[i] = new Monster();` makes a fresh monster for each slot. The loop runs three times, so three separate objects are made.
                - Each monster's name and health are worked out from `i`, so they all differ.

                It prints `Wolf 1: 30 HP`, `Wolf 2: 35 HP` and `Wolf 3: 40 HP`. Try deleting the `new Monster()` line: the program crashes with a `NullReferenceException`, because the slots are still empty. Lesson 2.1.7 explains why.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Coin();
                var b = new Coin();
                a.Value = 5;
                Console.WriteLine(b.Value);

                class Coin
                {
                    public int Value = 1;
                }
                """,
                "What does this print?",
                ["1", "5", "0", "An error, because b was never changed"],
                0,
                "a and b are two separate coins. Changing a's Value leaves b at its starting value, 1."),
            new PredictQuestion(
                """
                var first = new Lantern();
                var second = first;
                second.Oil = 3;
                Console.WriteLine(first.Oil);

                class Lantern
                {
                    public int Oil = 10;
                }
                """,
                "What does this print?",
                ["3", "10", "13", "0"],
                0,
                "new only runs once, so there's only one lantern. first and second are two names for it."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero.Level + 1);

                class Hero
                {
                    public int Level;
                }
                """,
                "What does this print?",
                ["1", "An error, because Level has no value", "0", "Level1"],
                0,
                "Fields always start with a value. Level has no initialiser, so it starts at 0, and 0 + 1 is 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Make a monster",
                Prompt = "Create a `Monster` in a variable called `slime`. Set its name to `Ember Slime` and its health to `30`, then print it from its fields as `Ember Slime: 30 HP`.",
                StarterCode = """
                    // Create the slime and print it here.

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Ember Slime: 30 HP",
                MustContain = ["new Monster()", "slime.Name", "slime.Health"],
                MustNotContain = ["\"Ember Slime:"],
                Hint = "var slime = new Monster(); then two assignments, then an interpolated string that reads slime.Name and slime.Health.",
                Solution = """
                    var slime = new Monster();
                    slime.Name = "Ember Slime";
                    slime.Health = 30;
                    Console.WriteLine($"{slime.Name}: {slime.Health} HP");

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Three chests",
                Prompt = "Make three `Chest` objects holding `5`, `12` and `30` gold, then print `Total: ` followed by the sum of their `Gold` fields. Let C# do the adding.",
                StarterCode = """
                    // Make three chests and print the total.

                    class Chest
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Total: 47",
                MustContain = ["new Chest()"],
                MustNotContain = ["47"],
                Hint = "Each chest needs its own new Chest() and its own variable. Then add first.Gold + second.Gold + third.Gold inside the interpolated string.",
                Solution = """
                    var first = new Chest();
                    first.Gold = 5;
                    var second = new Chest();
                    second.Gold = 12;
                    var third = new Chest();
                    third.Gold = 30;

                    Console.WriteLine($"Total: {first.Gold + second.Gold + third.Gold}");

                    class Chest
                    {
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Fresh from new",
                Prompt = "Make a new `Bag` and, without setting anything, print its three fields on one line separated by spaces: `Slots`, `Weight`, then `IsFull`.",
                StarterCode = """
                    // Make a bag and print its fields.

                    class Bag
                    {
                        public int Slots;
                        public double Weight;
                        public bool IsFull;
                    }
                    """,
                ExpectedOutput = "0 0 False",
                MustContain = ["new Bag()"],
                MustNotContain = ["\"0", "False"],
                Hint = "Fields without an initialiser start at their type's default. Read them straight after new.",
                Solution = """
                    var bag = new Bag();
                    Console.WriteLine($"{bag.Slots} {bag.Weight} {bag.IsFull}");

                    class Bag
                    {
                        public int Slots;
                        public double Weight;
                        public bool IsFull;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A night at the inn",
                Prompt = "Ayla and Borin each pay `1` gold for a night at the inn. Take 1 from each hero's `Gold` before the two lines are printed, so they read `Ayla: 9 gold` and `Borin: 24 gold`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Gold = 10;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Gold = 25;

                    // Each hero pays 1 gold here.

                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold");
                    Console.WriteLine($"{borin.Name}: {borin.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 9 gold\nBorin: 24 gold",
                MustNotContain = ["= 9", "= 24"],
                Hint = "Each hero has a Gold field of their own. Use -= 1 on each one.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Gold = 10;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Gold = 25;

                    ayla.Gold -= 1;
                    borin.Gold -= 1;

                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold");
                    Console.WriteLine($"{borin.Name}: {borin.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Fill the pack",
                Prompt = "`pack` has room for four monsters but holds none yet. Use a `for` loop to put a new `Monster` in every slot, named `Rat 1` to `Rat 4`, each with `8` health. The printing loop is already written.",
                StarterCode = """
                    var pack = new Monster[4];

                    // Fill the pack here.

                    foreach (var rat in pack)
                    {
                        Console.WriteLine($"{rat.Name}: {rat.Health} HP");
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Rat 1: 8 HP\nRat 2: 8 HP\nRat 3: 8 HP\nRat 4: 8 HP",
                MustContain = ["new Monster()"],
                MustNotContain = ["\"Rat 1"],
                Hint = "Loop i from 0 while i < pack.Length. In each pass, store a new Monster in pack[i], then set its name with $\"Rat {i + 1}\" and its health.",
                Solution = """
                    var pack = new Monster[4];

                    for (var i = 0; i < pack.Length; i++)
                    {
                        pack[i] = new Monster();
                        pack[i].Name = $"Rat {i + 1}";
                        pack[i].Health = 8;
                    }

                    foreach (var rat in pack)
                    {
                        Console.WriteLine($"{rat.Name}: {rat.Health} HP");
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A wolf factory",
                Prompt = "Write a local function `Monster MakeWolf()` that creates a monster named `Grey Wolf` with `40` health and returns it. Call it twice to make `first` and `second`, wound the first by `10`, then print both as `Grey Wolf: 30 HP` and `Grey Wolf: 40 HP`.",
                StarterCode = """
                    // Make two wolves with MakeWolf, wound the first by 10, then print both.

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Grey Wolf: 30 HP\nGrey Wolf: 40 HP",
                MustContain = ["Monster MakeWolf()", "new Monster()"],
                Hint = "Inside MakeWolf, make a monster with new, set its two fields, then return it. Each call runs new again, so each call makes a different wolf.",
                Solution = """
                    var first = MakeWolf();
                    var second = MakeWolf();
                    first.Health -= 10;

                    Console.WriteLine($"{first.Name}: {first.Health} HP");
                    Console.WriteLine($"{second.Name}: {second.Health} HP");

                    Monster MakeWolf()
                    {
                        var wolf = new Monster();
                        wolf.Name = "Grey Wolf";
                        wolf.Health = 40;
                        return wolf;
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A real copy",
                Prompt = "The smith is meant to copy the sword and sharpen the copy by `3`. Instead, both lines print `15`, because `copy` is just a second name for the original. Make `copy` a new `Sword` with the same name and damage as `original`, then sharpen it, so the program prints `Iron Sword: 12` and `Iron Sword: 15`.",
                StarterCode = """
                    var original = new Sword();
                    original.Name = "Iron Sword";
                    original.Damage = 12;

                    var copy = original;
                    copy.Damage += 3;

                    Console.WriteLine($"{original.Name}: {original.Damage}");
                    Console.WriteLine($"{copy.Name}: {copy.Damage}");

                    class Sword
                    {
                        public string Name = "";
                        public int Damage;
                    }
                    """,
                ExpectedOutput = "Iron Sword: 12\nIron Sword: 15",
                MustContain = ["copy.Name = original.Name", "copy.Damage = original.Damage"],
                Hint = "Start the copy with var copy = new Sword(); then copy each field across from original, one at a time.",
                Solution = """
                    var original = new Sword();
                    original.Name = "Iron Sword";
                    original.Damage = 12;

                    var copy = new Sword();
                    copy.Name = original.Name;
                    copy.Damage = original.Damage;
                    copy.Damage += 3;

                    Console.WriteLine($"{original.Name}: {original.Damage}");
                    Console.WriteLine($"{copy.Name}: {copy.Damage}");

                    class Sword
                    {
                        public string Name = "";
                        public int Damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Bandit camp",
                Prompt = "Turn the parallel arrays into objects. Use a loop to make an array `camp` of three `Bandit`s, taking each name and health from `names` and `healths`. Then hit every bandit for `30` damage, print each one like `Scout: 0 HP`, and finish with `Standing: ` followed by the number of bandits whose health is above 0.",
                StarterCode = """
                    string[] names = ["Scout", "Brute", "Archer"];
                    int[] healths = [30, 60, 35];

                    // Build the camp, hit every bandit for 30, print them, then count who's standing.

                    class Bandit
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Scout: 0 HP\nBrute: 30 HP\nArcher: 5 HP\nStanding: 2",
                MustContain = ["new Bandit()"],
                MustNotContain = ["Standing: 2"],
                Hint = "new Bandit[names.Length] makes the empty array. In a for loop, fill slot i from names[i] and healths[i]. A second loop can hit, print and count.",
                Solution = """
                    string[] names = ["Scout", "Brute", "Archer"];
                    int[] healths = [30, 60, 35];

                    var camp = new Bandit[names.Length];
                    for (var i = 0; i < camp.Length; i++)
                    {
                        camp[i] = new Bandit();
                        camp[i].Name = names[i];
                        camp[i].Health = healths[i];
                    }

                    var standing = 0;
                    foreach (var bandit in camp)
                    {
                        bandit.Health -= 30;
                        Console.WriteLine($"{bandit.Name}: {bandit.Health} HP");
                        if (bandit.Health > 0)
                        {
                            standing++;
                        }
                    }

                    Console.WriteLine($"Standing: {standing}");

                    class Bandit
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.3.d1",
                Prompt = "This should print `Torch: 30 turns`. The compiler says **CS0165: Use of unassigned local variable 'torch'**.",
                BrokenCode = """
                    Torch torch;
                    torch.Turns = 30;
                    Console.WriteLine($"Torch: {torch.Turns} turns");

                    class Torch
                    {
                        public int Turns;
                    }
                    """,
                ExpectedOutput = "Torch: 30 turns",
                Hint = "Torch torch; only makes a variable that could refer to a torch. Nothing has built a torch yet.",
                Solution = """
                    var torch = new Torch();
                    torch.Turns = 30;
                    Console.WriteLine($"Torch: {torch.Turns} turns");

                    class Torch
                    {
                        public int Turns;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.3.d2",
                Prompt = "This should print `Ayla` and then `Borin`, but it prints `Borin` twice. There's no error message: the bug is in how the second hero is made.",
                BrokenCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var borin = ayla;
                    borin.Name = "Borin";

                    Console.WriteLine(ayla.Name);
                    Console.WriteLine(borin.Name);

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Ayla\nBorin",
                Hint = "Count how many times new runs, then count how many heroes you want.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var borin = new Hero();
                    borin.Name = "Borin";

                    Console.WriteLine(ayla.Name);
                    Console.WriteLine(borin.Name);

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `new Hero()` give back?",
                null,
                ["A reference to a brand-new Hero object", "A copy of the Hero class", "The Hero class itself", "Nothing; it only reserves a name"],
                0,
                "new builds an object and hands back a reference to it, which you usually store in a variable."),
            new QuizQuestion(
                "Two variables are each set to `new Chest()`. You change the first chest's Gold. What happens to the second?",
                null,
                ["Nothing; it's a separate object", "It changes too", "Its Gold resets to 0", "The program crashes"],
                0,
                "Every new makes a separate object with its own fields."),
            new QuizQuestion(
                "A class declares `public int Level;` with no starting value. What is Level in a new object?",
                null,
                ["0", "It's unassigned, so reading it is an error", "1", "null"],
                0,
                "Fields start at their type's default, and the default for int is 0. Only local variables must be assigned first."),
            new QuizQuestion(
                "What do the brackets in `new Hero()` do?",
                null,
                ["Call the class's constructor, which builds the object", "Pass the class to Console", "Nothing; they're decoration", "Call a method named Hero"],
                0,
                "The brackets call a constructor. With no constructor written, C# supplies a parameterless one. Unit 2.3 shows how to write your own."),
            new QuizQuestion(
                "Which line creates an object?",
                null,
                ["var hero = new Hero();", "Hero hero;", "var copy = hero;", "class Hero { }"],
                0,
                "Only new creates an object. Declaring a variable or copying one doesn't, and a class declaration is just the blueprint."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.3.c1", "What does new do?", "Allocates a fresh object, gives its fields their starting values, runs the constructor, and returns a reference to it."),
            new RecapCard("2.1.3.c2", "Starting values of fields", "Fields without an initialiser start at their default: 0, false, or null for strings and other classes."),
            new RecapCard("2.1.3.c3", "Does `var b = a;` make a new object?", "No. Both variables refer to the same object. Only new creates one."),
            new RecapCard("2.1.3.c4", "CS0165 with an object variable", "You declared a variable like Hero hero; but never gave it an object. Assign one with new before using it."),
        ],
    };

    private static LessonContent Fields() => new()
    {
        LessonId = "2.1.4",
        Concept = """
            A **field** is a variable that belongs to an object. You declare it in the class body, and every object made from the class gets its own copy. Together, an object's fields hold its **state**: everything it currently knows about itself.

            ```
            class Hero
            {
                public string Name = "";
                public int Health = 100;
                public int Gold;
            }
            ```

            Each field declaration has an access modifier (`public`, for now), a type, a name, and optionally an **initialiser**: the `= 100` that gives every new object its starting value.

            **Fields vs local variables.** A local variable lives inside one method call and disappears when the method returns. A field lives as long as its object does, so a hero's `Gold` is still there between battles. Locals must be assigned before you read them (CS0165), but fields always start with a value: their initialiser, or their type's default.

            **Naming.** Public fields use PascalCase, like `Health`. Private fields, which you'll meet in unit 2.4, are usually written `_health`.

            **Strings and nullable warnings.** Sharpen turns on **nullable reference types**, so `string` means "always a real string, never null". A field declared as `public string Name;` would start as `null`, which breaks that promise, so the compiler warns with **CS8618**. Give it a starting value, such as `= ""`. If "no value" genuinely makes sense, declare it as `string?` instead (lesson 2.1.7).

            **Objects inside objects.** A field's type can be another class. A hero can hold a weapon:

            ```
            class Hero
            {
                public Weapon Weapon = new Weapon();
            }
            ```

            Every new hero gets its own new weapon, and you reach it with two dots: `hero.Weapon.Damage`. Building objects out of other objects like this is called **composition**, and it's how big games are put together. Arrays work as field types too: `public string[] Bag = ["Rope", "Torch"];`.

            **readonly fields.** Add `readonly` to a field that must never change once the object is made. It can be set by its initialiser or by a constructor, and nowhere else. Assigning it anywhere else is error **CS0191**. A hero's maximum health from their class, or a quest's ID, are good candidates.

            **Rules to remember:**

            - Two members of a class can't share a name (error **CS0102**: the type already contains a definition for it).
            - An initialiser can't read another field of the same object (error **CS0236**), because the object isn't finished yet. Constructors, in unit 2.3, solve that.

            **A word on style.** Professional C# rarely makes fields public. It keeps them private and exposes data through **properties** (unit 2.2), which can check values and change their insides without breaking other code. Public fields are the simplest way to start, so this unit uses them.
            """,
        UnderTheHood = """
            Fields define an object's **layout**. When the runtime loads a class, it gives every field a fixed spot inside the object, so each object is a small block of memory: a hidden header the runtime uses for bookkeeping, then the fields. Reading `ayla.Health` compiles to the IL instruction `ldfld` (load field), which takes the object's reference and reads the value at the field's spot. Writing compiles to `stfld` (store field).

            Because each object is its own block, `ayla.Health` and `borin.Health` are different memory, which is why changing one never touches the other.

            The runtime is free to arrange a class's fields in whatever order packs them most tightly, so the order you write them in is for people, not for memory. Their initialisers, though, run in the order you write them.

            A field whose type is a class doesn't hold that object inside it. It holds a **reference**, and the weapon is a separate block of memory elsewhere. That's why two heroes could, in principle, share one weapon object: lesson 2.1.7 shows how that happens and why it matters.

            `readonly` is checked by the compiler, and it's also recorded in the field's metadata, marked `initonly`, so other tools can see the promise too.
            """,
        Examples =
        [
            new WorkedExample(
                "Each hero has its own fields",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                var borin = new Hero();
                borin.Name = "Borin";

                ayla.Health -= 30;
                borin.Gold += 12;

                Console.WriteLine($"{ayla.Name}: {ayla.Health} HP, {ayla.Gold} gold");
                Console.WriteLine($"{borin.Name}: {borin.Health} HP, {borin.Gold} gold");

                class Hero
                {
                    public string Name = "";
                    public int Health = 100;
                    public int Gold = 5;
                }
                """,
                """
                - Every new hero starts with `Health` 100 and `Gold` 5, from the initialisers.
                - `ayla.Health -= 30;` changes Ayla's own `Health` field. `borin.Gold += 12;` changes Borin's own `Gold`.

                It prints `Ayla: 70 HP, 5 gold` and `Borin: 100 HP, 17 gold`. Try changing the initialiser to `public int Gold = 50;` and run it again: both heroes start richer, because every new object uses the initialiser.
                """),
            new WorkedExample(
                "An object inside an object",
                """
                var hero = new Hero();
                hero.Name = "Ayla";
                Console.WriteLine($"{hero.Name} wields a {hero.Weapon.Name} ({hero.Weapon.Damage} damage)");

                hero.Weapon.Damage += 4;
                Console.WriteLine($"After sharpening: {hero.Weapon.Damage} damage");

                class Hero
                {
                    public string Name = "";
                    public Weapon Weapon = new Weapon();
                }

                class Weapon
                {
                    public string Name = "Rusty Sword";
                    public int Damage = 8;
                }
                """,
                """
                - `public Weapon Weapon = new Weapon();` gives every hero a weapon of their own when the hero is made. Naming a field after its type, `Weapon Weapon`, is common and allowed.
                - `hero.Weapon.Name` reads in two steps: `hero.Weapon` is the hero's weapon object, then `.Name` is that weapon's name.
                - `hero.Weapon.Damage += 4;` changes the weapon itself.

                It prints `Ayla wields a Rusty Sword (8 damage)` and then `After sharpening: 12 damage`. Try adding a `public int Durability = 40;` field to `Weapon` and printing `hero.Weapon.Durability`.
                """),
            new WorkedExample(
                "readonly keeps a value fixed",
                """
                var wolf = new Monster();
                wolf.Health -= 25;
                Console.WriteLine($"{wolf.Name}: {wolf.Health}/{wolf.MaxHealth}");

                class Monster
                {
                    public string Name = "Grey Wolf";
                    public readonly int MaxHealth = 40;
                    public int Health = 40;
                }
                """,
                """
                - `MaxHealth` is `readonly`, so once the wolf is built it can be read but never changed.
                - `Health` is an ordinary field, so the wolf can take damage.

                It prints `Grey Wolf: 15/40`. Try adding `wolf.MaxHealth = 99;` and read the error: CS0191, a readonly field cannot be assigned to.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Torch();
                var b = new Torch();
                a.Turns -= 10;
                b.Turns -= 3;
                Console.WriteLine(a.Turns + b.Turns);

                class Torch
                {
                    public int Turns = 30;
                }
                """,
                "What does this print?",
                ["47", "17", "60", "57"],
                0,
                "Each torch starts with its own 30 turns. a ends on 20 and b on 27, which add up to 47."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int MaxHealth = 100;
                    public int Health = MaxHealth;
                }
                """,
                "Does this compile?",
                ["No: CS0236, a field initialiser can't read another instance field", "Yes, and Health starts at 100", "Yes, and Health starts at 0", "No, because Health needs readonly"],
                0,
                "While initialisers run, the object is still being built, so they can't read other instance fields. A constructor (unit 2.3) can."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Purse.Gold += 7;
                Console.WriteLine(hero.Purse.Gold);

                class Hero
                {
                    public Purse Purse = new Purse();
                }

                class Purse
                {
                    public int Gold = 3;
                }
                """,
                "What does this print?",
                ["10", "7", "3", "An error, because you can't use two dots"],
                0,
                "hero.Purse is the hero's purse object, which starts with 3 gold. Adding 7 gives 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a field",
                Prompt = "The program reads `hero.Level`, but `Hero` has no such field (CS1061). Add a public int field called `Level` that starts at `1`, so it prints `Ayla is level 1`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} is level {hero.Level}");

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Ayla is level 1",
                MustContain = ["int Level"],
                MustNotContain = ["hero.Level ="],
                Hint = "Fields go inside the class body: an access modifier, a type, a name, then = 1 and a semicolon.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} is level {hero.Level}");

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Hit one, not both",
                Prompt = "Make a monster named `Bat` and one named `Rat`. Both start with `12` health from the class. Hit only the bat for `6`, then print `Bat: 6 HP` and `Rat: 12 HP` from their fields.",
                StarterCode = """
                    // Make the bat and the rat, hit the bat, then print both.

                    class Monster
                    {
                        public string Name = "";
                        public int Health = 12;
                    }
                    """,
                ExpectedOutput = "Bat: 6 HP\nRat: 12 HP",
                MustContain = ["new Monster()"],
                MustNotContain = ["\"Bat: 6", "Health = 6"],
                Hint = "Make two monsters and name them. Then bat.Health -= 6; changes only the bat's own field.",
                Solution = """
                    var bat = new Monster();
                    bat.Name = "Bat";
                    var rat = new Monster();
                    rat.Name = "Rat";

                    bat.Health -= 6;

                    Console.WriteLine($"{bat.Name}: {bat.Health} HP");
                    Console.WriteLine($"{rat.Name}: {rat.Health} HP");

                    class Monster
                    {
                        public string Name = "";
                        public int Health = 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Starting values",
                Prompt = "A new lantern should start with `10` oil and be lit. Give the two fields initialisers so the program prints `Oil: 10, lit: True`, without setting them after `new`.",
                StarterCode = """
                    var lantern = new Lantern();
                    Console.WriteLine($"Oil: {lantern.Oil}, lit: {lantern.IsLit}");

                    class Lantern
                    {
                        public int Oil;
                        public bool IsLit;
                    }
                    """,
                ExpectedOutput = "Oil: 10, lit: True",
                MustNotContain = ["lantern.Oil =", "lantern.IsLit ="],
                Hint = "An initialiser goes after the field's name and before the semicolon: = 10 and = true.",
                Solution = """
                    var lantern = new Lantern();
                    Console.WriteLine($"Oil: {lantern.Oil}, lit: {lantern.IsLit}");

                    class Lantern
                    {
                        public int Oil = 10;
                        public bool IsLit = true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Weapon in hand",
                Prompt = "Every hero comes with a weapon. Set Ayla's weapon's name to `Oak Staff` and its damage to `9` through `hero.Weapon`, then print `Ayla's Oak Staff deals 9 damage` from the fields.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Ayla";

                    // Set the weapon's name and damage, then print the line.

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon = new Weapon();
                    }

                    class Weapon
                    {
                        public string Name = "";
                        public int Damage;
                    }
                    """,
                ExpectedOutput = "Ayla's Oak Staff deals 9 damage",
                MustContain = ["hero.Weapon.Name", "hero.Weapon.Damage"],
                MustNotContain = ["deals 9"],
                Hint = "hero.Weapon is the weapon object, so hero.Weapon.Name = \"Oak Staff\"; sets its name. Read the fields the same way in the WriteLine.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Ayla";

                    hero.Weapon.Name = "Oak Staff";
                    hero.Weapon.Damage = 9;
                    Console.WriteLine($"{hero.Name}'s {hero.Weapon.Name} deals {hero.Weapon.Damage} damage");

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon = new Weapon();
                    }

                    class Weapon
                    {
                        public string Name = "";
                        public int Damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the maximum fixed",
                Prompt = "A hero's maximum health should never change once they're made, but one line raises it by mistake. Make `MaxHealth` readonly. The compiler will then point at the bad line with CS0191: delete that line so the program prints `Health: 80/120`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 40;
                    hero.MaxHealth += 50;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth = 120;
                        public int Health = 120;
                    }
                    """,
                ExpectedOutput = "Health: 80/120",
                MustContain = ["readonly int MaxHealth"],
                Hint = "Write readonly between public and int. Then remove the line the compiler complains about.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 40;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public readonly int MaxHealth = 120;
                        public int Health = 120;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What's in the bag?",
                Prompt = "`Bag` has an array field, `Items`. Print how many items the bag holds as `3 items`, then each item on its own line, using `bag.Items` and a `foreach` loop.",
                StarterCode = """
                    var bag = new Bag();

                    // Print the count, then every item.

                    class Bag
                    {
                        public string[] Items = ["Rope", "Torch", "Bread"];
                    }
                    """,
                ExpectedOutput = "3 items\nRope\nTorch\nBread",
                MustContain = ["bag.Items", "foreach"],
                MustNotContain = ["3 items", "\"Rope\");"],
                Hint = "bag.Items is an ordinary array, so bag.Items.Length counts it and foreach (var item in bag.Items) walks through it.",
                Solution = """
                    var bag = new Bag();

                    Console.WriteLine($"{bag.Items.Length} items");
                    foreach (var item in bag.Items)
                    {
                        Console.WriteLine(item);
                    }

                    class Bag
                    {
                        public string[] Items = ["Rope", "Torch", "Bread"];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A title, not a warning",
                Prompt = "`Title` has no starting value, so the compiler warns with CS8618 and the title prints as nothing. Give the field the initialiser `the Untested` so the program prints `Ayla the Untested`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name = "";
                        public string Title;
                    }
                    """,
                ExpectedOutput = "Ayla the Untested",
                MustNotContain = ["hero.Title ="],
                Hint = "Put = \"the Untested\" after the field's name, inside the class.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name = "";
                        public string Title = "the Untested";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Character sheet",
                Prompt = "Write two classes. `Stats` has public int fields `Might` and `Vigour`. `Character` has a public `Name`, a public `Level` that starts at `1`, and a public `Stats` field that starts as a new `Stats`. Make Ayla, level `5`, with Might `6` and Vigour `4`. Print `Ayla, level 5`, then `Max health: ` followed by `60 + Level × 14 + Vigour × 10`, worked out from her fields.",
                StarterCode = """
                    // Make Ayla and print her sheet.

                    // Declare Character and Stats below.
                    """,
                ExpectedOutput = "Ayla, level 5\nMax health: 170",
                MustContain = ["class Stats", "class Character", ".Stats.Vigour"],
                MustNotContain = ["170"],
                Hint = "Character's Stats field works like the Weapon field in the lesson: = new Stats(). Reach Vigour with ayla.Stats.Vigour, and multiply with *.",
                Solution = """
                    var ayla = new Character();
                    ayla.Name = "Ayla";
                    ayla.Level = 5;
                    ayla.Stats.Might = 6;
                    ayla.Stats.Vigour = 4;

                    var maxHealth = 60 + ayla.Level * 14 + ayla.Stats.Vigour * 10;
                    Console.WriteLine($"{ayla.Name}, level {ayla.Level}");
                    Console.WriteLine($"Max health: {maxHealth}");

                    class Character
                    {
                        public string Name = "";
                        public int Level = 1;
                        public Stats Stats = new Stats();
                    }

                    class Stats
                    {
                        public int Might;
                        public int Vigour;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.4.d1",
                Prompt = "This should print `12 gold, 30 silver`. The compiler says **CS0102: The type 'Chest' already contains a definition for 'Gold'**. The second field was meant to be `Silver`.",
                BrokenCode = """
                    var chest = new Chest();
                    Console.WriteLine($"{chest.Gold} gold, {chest.Silver} silver");

                    class Chest
                    {
                        public int Gold = 12;
                        public int Gold = 30;
                    }
                    """,
                ExpectedOutput = "12 gold, 30 silver",
                Hint = "Every member of a class needs a name of its own. Rename the second field.",
                Solution = """
                    var chest = new Chest();
                    Console.WriteLine($"{chest.Gold} gold, {chest.Silver} silver");

                    class Chest
                    {
                        public int Gold = 12;
                        public int Silver = 30;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.4.d2",
                Prompt = "This should print `120/120`. The compiler says **CS0236: A field initializer cannot reference the non-static field, method, or property 'Hero.MaxHealth'**.",
                BrokenCode = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth = 120;
                        public int Health = MaxHealth;
                    }
                    """,
                ExpectedOutput = "120/120",
                Hint = "An initialiser can't read another field, because the object is still being built. For now, give Health its own number. Unit 2.3 shows a constructor doing this properly.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth = 120;
                        public int Health = 120;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a field?",
                null,
                ["A variable declared in a class, so each object has its own copy", "A local variable inside a method", "A method that returns data", "A comment that describes a class"],
                0,
                "Fields live in the class body. Every object gets its own set, which makes up the object's state."),
            new QuizQuestion(
                "How long does a field's value last?",
                null,
                ["As long as the object does", "Until the method that set it returns", "Until the end of the line", "Until the program next reads it"],
                0,
                "A field belongs to its object, so it keeps its value between method calls for the object's whole life."),
            new QuizQuestion(
                "Why does `public string Name;` give warning CS8618?",
                null,
                ["Name would start as null, but its type says it's never null", "Strings can't be fields", "Name should be private", "Fields can't start empty"],
                0,
                "With nullable reference types on, string promises a real string. Give the field a starting value, or make it string?."),
            new QuizQuestion(
                "What does readonly do to a field?",
                null,
                ["It can only be set by its initialiser or a constructor", "Nobody outside the class can read it", "It becomes shared by every object", "It can't have a starting value"],
                0,
                "Once the object is built, a readonly field can be read but not assigned. Trying is error CS0191."),
            new QuizQuestion(
                "What does each new Hero hold here?",
                "class Hero\n{\n    public Weapon Weapon = new Weapon();\n}",
                ["Its own new Weapon object, made when the hero is made", "No weapon until you set one", "The Weapon class itself", "One weapon shared by every hero"],
                0,
                "The initialiser runs for every new hero, so each hero gets a separate weapon."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.4.c1", "What is a field?", "A variable declared in a class body. Every object has its own copy, which lasts as long as the object."),
            new RecapCard("2.1.4.c2", "Fields vs locals: starting values", "Fields start at their default (0, false, null) if not initialised. Locals must be assigned before use (CS0165)."),
            new RecapCard("2.1.4.c3", "The fix for CS8618 on a string field", "Give it a starting value, like = \"\", or make it string? if having no value makes sense."),
            new RecapCard("2.1.4.c4", "What is a readonly field?", "One that can only be set by its initialiser or a constructor. Assigning it anywhere else is CS0191."),
        ],
    };

    private static LessonContent MethodsOnObjects() => new()
    {
        LessonId = "2.1.5",
        Concept = """
            Fields give an object its data. **Instance methods** give it behaviour. An instance method is declared in a class without the `static` keyword, and it's always called on a particular object:

            ```
            class Hero
            {
                public int Health = 120;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(0, Health - amount);
                }
            }
            ```

            ```
            ayla.TakeDamage(15);
            ```

            **The key idea:** inside an instance method, a field's name means that field **of the object the method was called on**. `ayla.TakeDamage(15)` changes Ayla's `Health`, and `borin.TakeDamage(15)` changes Borin's. There's one method, and it works on whichever object you call it through.

            **An analogy.** A vending machine's buttons belong to that machine. Press B2 on the machine in the hall and the hall machine drops a snack, not the one in the library. The button does the same job on every machine, but it always acts on its own machine's stock.

            **Everything from unit 1.7 still applies.** Instance methods take parameters, return values, can be overloaded and can be expression-bodied. Three common kinds:

            - Methods that **change state**: `TakeDamage`, `Heal`, `Spend`.
            - Methods that **answer questions**: `public bool IsAlive() => Health > 0;`
            - Methods that **describe**: `public string Describe() => $"{Name}: {Health} HP";`

            A method can use other members of the same object directly, so `Heal` could call `IsAlive()` without a dot. It can also take other objects as parameters: `ayla.Attack(wolf)` lets the hero change the wolf's health.

            **Why behaviour belongs in methods.** If every piece of code that damages a hero writes `hero.Health -= amount;` itself, the rule "health never drops below 0" has to be remembered everywhere. Put the rule in `TakeDamage`, and every caller follows it automatically. Name methods with verbs that say what happens: `TakeDamage`, `CanAfford`, `Describe`. (Code can still change public fields directly. Unit 2.4 shows how to stop that.)

            **You've met static methods** in lesson 1.18.3's classes and in `Main`. A static method belongs to the class itself, not to any one object, and unit 2.5 covers them. For now, what matters is that an instance method needs an object to be called on.

            **Errors you'll meet:**

            - **CS0120**: an object reference is required. You called an instance method on the class, like `Hero.Heal(10)`. Call it on an object instead: `ayla.Heal(10)`.
            - **CS1061**: the type doesn't contain a definition for the member. Usually a spelling mistake, a wrong capital, or a method that belongs to a different class.
            """,
        UnderTheHood = """
            However many heroes you make, `TakeDamage`'s code exists exactly once, in the class. Objects hold only their fields.

            So when you write `ayla.TakeDamage(15)`, the method receives two things: the reference in `ayla`, passed as a hidden extra argument, and `15`. Inside the method, `Health` is shorthand for "the Health field of the object in that hidden argument". Lesson 2.1.6 shows that the hidden argument has a name you can use: `this`.

            The compiler decides which method you mean at compile time. It looks at the type of the variable before the dot, searches that type's members, and picks the method whose name and parameters match. That's why a typo gives CS1061 straight away, before the program ever runs.

            For calls on objects, the C# compiler usually emits the IL instruction `callvirt`. As well as calling the method, it checks that the reference isn't null first, so calling a method through `null` fails immediately with a `NullReferenceException` (lesson 2.1.7) instead of running with no object.

            Static methods have no hidden argument at all. That's why they can't read instance fields, and why calling an instance method without an object gives CS0120.
            """,
        Examples =
        [
            new WorkedExample(
                "Behaviour that changes state",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";

                ayla.TakeDamage(35);
                ayla.TakeDamage(20);
                ayla.Heal(30);

                Console.WriteLine(ayla.Describe());

                class Hero
                {
                    public string Name = "";
                    public int Health = 120;
                    public int MaxHealth = 120;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(0, Health - amount);
                    }

                    public void Heal(int amount)
                    {
                        Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public string Describe()
                    {
                        return $"{Name}: {Health}/{MaxHealth} HP";
                    }
                }
                """,
                """
                - `TakeDamage` subtracts, but `Math.Max` stops `Health` from going below 0.
                - `Heal` adds, but `Math.Min` stops `Health` from going above `MaxHealth`.
                - `Describe` doesn't print anything itself. It returns a string, and the caller decides what to do with it.

                Health goes 120, 85, 65, then 95, so it prints `Ayla: 95/120 HP`. Try `ayla.Heal(500);` before `Describe`: thanks to the rule inside `Heal`, health stops at 120.
                """),
            new WorkedExample(
                "Methods that answer questions",
                """
                var hero = new Hero();
                hero.Gold = 7;

                Console.WriteLine(hero.CanAfford(5));
                Console.WriteLine(hero.CanAfford(12));
                Console.WriteLine(hero.IsAlive());

                class Hero
                {
                    public int Health = 50;
                    public int Gold;

                    public bool CanAfford(int price) => Gold >= price;

                    public bool IsAlive() => Health > 0;
                }
                """,
                """
                - `CanAfford` takes a price and compares it with this hero's `Gold`. With 7 gold, it's `True` for 5 and `False` for 12.
                - `IsAlive` needs no parameters, because everything it needs is in the object's own fields.
                - Both are expression-bodied (lesson 1.7.9): the `=>` returns the value on its right.

                It prints `True`, `False` and `True`. Methods like these read well in conditions: `if (hero.CanAfford(price))` almost says itself out loud.
                """),
            new WorkedExample(
                "One object acting on another",
                """
                var ayla = new Hero();
                var wolf = new Monster();

                ayla.Attack(wolf);
                ayla.Attack(wolf);

                Console.WriteLine($"{wolf.Name} has {wolf.Health} HP left");

                class Hero
                {
                    public int Might = 6;

                    public void Attack(Monster target)
                    {
                        var damage = 8 + Might;
                        target.Health -= damage;
                        Console.WriteLine($"You strike the {target.Name} for {damage} damage.");
                    }
                }

                class Monster
                {
                    public string Name = "Grey Wolf";
                    public int Health = 40;
                }
                """,
                """
                - `Attack` belongs to the hero, but it takes a `Monster` as its parameter, so it can read and change that monster.
                - Inside `Attack`, `Might` is the hero's own field, while `target.Health` is the monster's.
                - Each attack deals `8 + 6 = 14` damage, so the wolf goes from 40 to 26 to 12.

                It prints the two strikes, then `Grey Wolf has 12 HP left`. Try giving `Monster` an `IsAlive()` method, and attacking in a `while` loop until it returns false.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Tally();
                var borin = new Tally();
                ayla.Record();
                ayla.Record();
                borin.Record();
                Console.WriteLine($"{ayla.Kills} {borin.Kills}");

                class Tally
                {
                    public int Kills;

                    public void Record() => Kills++;
                }
                """,
                "What does this print?",
                ["2 1", "3 3", "2 0", "1 1"],
                0,
                "Record changes the Kills of the tally it's called on. Ayla's tally is recorded twice and Borin's once."),
            new PredictQuestion(
                """
                var potion = new Potion();
                Console.WriteLine(Potion.Drink());

                class Potion
                {
                    public int Heal = 25;

                    public int Drink() => Heal;
                }
                """,
                "What happens?",
                ["Error CS0120: an object reference is required", "It prints 25", "It prints 0", "It prints Potion"],
                0,
                "Drink is an instance method, so it needs an object. The code calls it on the class Potion instead of the object potion."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.TakeDamage(80);
                hero.TakeDamage(80);
                Console.WriteLine(hero.Health);

                class Hero
                {
                    public int Health = 100;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(0, Health - amount);
                    }
                }
                """,
                "What does this print?",
                ["0", "-60", "20", "100"],
                0,
                "The first hit leaves 20. The second would leave -60, but Math.Max(0, -60) is 0, so the rule in the method holds."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Heal, up to the maximum",
                Prompt = "Write `public void Heal(int amount)` in `Hero`. It adds `amount` to `Health`, but never lets `Health` go above `MaxHealth`. The program heals 30, then 50, and should print `70` and then `100`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Heal(30);
                    Console.WriteLine(hero.Health);
                    hero.Heal(50);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 40;
                        public int MaxHealth = 100;

                        // Write Heal here.
                    }
                    """,
                ExpectedOutput = "70\n100",
                MustContain = ["void Heal("],
                Hint = "Math.Min(MaxHealth, Health + amount) picks whichever is smaller. Store it back in Health.",
                Solution = """
                    var hero = new Hero();
                    hero.Heal(30);
                    Console.WriteLine(hero.Health);
                    hero.Heal(50);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 40;
                        public int MaxHealth = 100;

                        public void Heal(int amount)
                        {
                            Health = Math.Min(MaxHealth, Health + amount);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Still standing?",
                Prompt = "Write `public bool IsAlive()` in `Monster`. It returns true while `Health` is above 0. The program should print `Grey Wolf alive: True` and `Cave Bat alive: False`.",
                StarterCode = """
                    var wolf = new Monster();
                    wolf.Name = "Grey Wolf";
                    wolf.Health = 40;

                    var bat = new Monster();
                    bat.Name = "Cave Bat";
                    bat.Health = 0;

                    Console.WriteLine($"{wolf.Name} alive: {wolf.IsAlive()}");
                    Console.WriteLine($"{bat.Name} alive: {bat.IsAlive()}");

                    class Monster
                    {
                        public string Name = "";
                        public int Health;

                        // Write IsAlive here.
                    }
                    """,
                ExpectedOutput = "Grey Wolf alive: True\nCave Bat alive: False",
                MustContain = ["bool IsAlive()"],
                Hint = "The method only needs to return the result of comparing Health with 0. An expression body with => keeps it to one line.",
                Solution = """
                    var wolf = new Monster();
                    wolf.Name = "Grey Wolf";
                    wolf.Health = 40;

                    var bat = new Monster();
                    bat.Name = "Cave Bat";
                    bat.Health = 0;

                    Console.WriteLine($"{wolf.Name} alive: {wolf.IsAlive()}");
                    Console.WriteLine($"{bat.Name} alive: {bat.IsAlive()}");

                    class Monster
                    {
                        public string Name = "";
                        public int Health;

                        public bool IsAlive() => Health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Describe yourself",
                Prompt = "Write `public string Describe()` in `Hero`. It returns the hero's name and level like `Ayla (level 3)`. Return the text rather than printing it: the top-level code prints it.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    hero.Level = 3;
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;

                        // Write Describe here.
                    }
                    """,
                ExpectedOutput = "Ayla (level 3)",
                MustContain = ["string Describe()"],
                MustNotContain = ["(level 3)"],
                Hint = "Return an interpolated string built from Name and Level.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    hero.Level = 3;
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;

                        public string Describe() => $"{Name} (level {Level})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Earn and spend",
                Prompt = "Give `Purse` two methods: `Earn(int amount)` adds to `Gold`, and `Spend(int amount)` takes from it. The program earns 25, pays 1 for the inn and 10 for a shield, and should print `Gold: 14`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Earn(25);
                    purse.Spend(1);
                    purse.Spend(10);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Gold: 14",
                MustContain = ["void Earn(", "void Spend("],
                Hint = "Two public void methods, each with an int parameter. One uses += and the other -=.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(25);
                    purse.Spend(1);
                    purse.Spend(10);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }

                        public void Spend(int amount)
                        {
                            Gold -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Only if you can afford it",
                Prompt = "Write `public bool Buy(int price)` in `Hero`. If the hero has at least `price` gold, it takes the gold and returns true. Otherwise it changes nothing and returns false. With 20 gold, buying for 12 twice should print `True`, `False`, then `Gold left: 8`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Gold = 20;
                    Console.WriteLine(hero.Buy(12));
                    Console.WriteLine(hero.Buy(12));
                    Console.WriteLine($"Gold left: {hero.Gold}");

                    class Hero
                    {
                        public int Gold;

                        // Write Buy here.
                    }
                    """,
                ExpectedOutput = "True\nFalse\nGold left: 8",
                MustContain = ["bool Buy("],
                Hint = "Check Gold < price first and return false straight away. After that check, take the gold and return true.",
                Solution = """
                    var hero = new Hero();
                    hero.Gold = 20;
                    Console.WriteLine(hero.Buy(12));
                    Console.WriteLine(hero.Buy(12));
                    Console.WriteLine($"Gold left: {hero.Gold}");

                    class Hero
                    {
                        public int Gold;

                        public bool Buy(int price)
                        {
                            if (Gold < price)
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
                Id = "2.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Strike the boar",
                Prompt = "Write `public void Attack(Monster target)` in `Hero`. It takes the hero's `Might` from the target's `Health` and prints `Ayla hits the Boar for 7.` using the fields. After two attacks the program should print both hits and then `Boar: 41 HP`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var boar = new Monster();
                    boar.Name = "Boar";

                    ayla.Attack(boar);
                    ayla.Attack(boar);
                    Console.WriteLine($"{boar.Name}: {boar.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Might = 7;

                        // Write Attack here.
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health = 55;
                    }
                    """,
                ExpectedOutput = "Ayla hits the Boar for 7.\nAyla hits the Boar for 7.\nBoar: 41 HP",
                MustContain = ["void Attack(Monster target)"],
                MustNotContain = ["for 7"],
                Hint = "Inside Attack, Name and Might are the hero's, and target.Name and target.Health are the monster's.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var boar = new Monster();
                    boar.Name = "Boar";

                    ayla.Attack(boar);
                    ayla.Attack(boar);
                    Console.WriteLine($"{boar.Name}: {boar.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Might = 7;

                        public void Attack(Monster target)
                        {
                            target.Health -= Might;
                            Console.WriteLine($"{Name} hits the {target.Name} for {Might}.");
                        }
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health = 55;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Level up",
                Prompt = "Write `public void LevelUp()` in `Hero`. Each level-up adds 1 to `Level`, adds 14 to `MaxHealth`, and fills `Health` back up to the new maximum. After two level-ups from level 1, the program should print `Level 3, 128/128 HP`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Health = 35;
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}, {hero.Health}/{hero.MaxHealth} HP");

                    class Hero
                    {
                        public int Level = 1;
                        public int MaxHealth = 100;
                        public int Health = 100;

                        // Write LevelUp here.
                    }
                    """,
                ExpectedOutput = "Level 3, 128/128 HP",
                MustContain = ["void LevelUp()"],
                Hint = "Three statements: one for Level, one for MaxHealth, then set Health to MaxHealth.",
                Solution = """
                    var hero = new Hero();
                    hero.Health = 35;
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}, {hero.Health}/{hero.MaxHealth} HP");

                    class Hero
                    {
                        public int Level = 1;
                        public int MaxHealth = 100;
                        public int Health = 100;

                        public void LevelUp()
                        {
                            Level++;
                            MaxHealth += 14;
                            Health = MaxHealth;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A whole fight",
                Prompt = "Make the fight work. Give both classes `public bool IsAlive()` (health above 0) and an `Attack` method: `Hero` gets `Attack(Monster target)`, which deals the hero's `Might`, and `Monster` gets `Attack(Hero target)`, which deals the monster's `Damage`. Each attack lowers the target's health and prints a line like `Ayla hits Tusked Boar for 12.` The loop and the last line are already written.",
                StarterCode = """
                    var ayla = new Hero();
                    var boar = new Monster();

                    while (ayla.IsAlive() && boar.IsAlive())
                    {
                        ayla.Attack(boar);
                        if (boar.IsAlive())
                        {
                            boar.Attack(ayla);
                        }
                    }

                    Console.WriteLine($"{boar.Name} is defeated. {ayla.Name} has {ayla.Health} HP left.");

                    class Hero
                    {
                        public string Name = "Ayla";
                        public int Health = 100;
                        public int Might = 12;

                        // Write IsAlive and Attack(Monster target) here.
                    }

                    class Monster
                    {
                        public string Name = "Tusked Boar";
                        public int Health = 40;
                        public int Damage = 9;

                        // Write IsAlive and Attack(Hero target) here.
                    }
                    """,
                ExpectedOutput = """
                    Ayla hits Tusked Boar for 12.
                    Tusked Boar hits Ayla for 9.
                    Ayla hits Tusked Boar for 12.
                    Tusked Boar hits Ayla for 9.
                    Ayla hits Tusked Boar for 12.
                    Tusked Boar hits Ayla for 9.
                    Ayla hits Tusked Boar for 12.
                    Tusked Boar is defeated. Ayla has 73 HP left.
                    """,
                MustContain = ["void Attack(Monster target)", "void Attack(Hero target)"],
                MustNotContain = ["for 12", "for 9"],
                Hint = "Write IsAlive first: it's the same one line in both classes. Each Attack lowers target.Health, then prints the attacker's Name, the target's Name and the damage.",
                Solution = """
                    var ayla = new Hero();
                    var boar = new Monster();

                    while (ayla.IsAlive() && boar.IsAlive())
                    {
                        ayla.Attack(boar);
                        if (boar.IsAlive())
                        {
                            boar.Attack(ayla);
                        }
                    }

                    Console.WriteLine($"{boar.Name} is defeated. {ayla.Name} has {ayla.Health} HP left.");

                    class Hero
                    {
                        public string Name = "Ayla";
                        public int Health = 100;
                        public int Might = 12;

                        public bool IsAlive() => Health > 0;

                        public void Attack(Monster target)
                        {
                            target.Health -= Might;
                            Console.WriteLine($"{Name} hits {target.Name} for {Might}.");
                        }
                    }

                    class Monster
                    {
                        public string Name = "Tusked Boar";
                        public int Health = 40;
                        public int Damage = 9;

                        public bool IsAlive() => Health > 0;

                        public void Attack(Hero target)
                        {
                            target.Health -= Damage;
                            Console.WriteLine($"{Name} hits {target.Name} for {Damage}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.5.d1",
                Prompt = "This should print `80`. The compiler says **CS0120: An object reference is required for the non-static field, method, or property 'Hero.Rest()'**.",
                BrokenCode = """
                    var hero = new Hero();
                    Hero.Rest();
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 60;

                        public void Rest() => Health += 20;
                    }
                    """,
                ExpectedOutput = "80",
                Hint = "Rest works on one particular hero. Which variable holds the hero?",
                Solution = """
                    var hero = new Hero();
                    hero.Rest();
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 60;

                        public void Rest() => Health += 20;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.5.d2",
                Prompt = "This should print `Health: 70`. The compiler says **CS1061: 'Hero' does not contain a definition for 'Heel'**.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Heel(20);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 50;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
                ExpectedOutput = "Health: 70",
                Hint = "Compare the method name in the call with the one in the class, letter by letter.",
                Solution = """
                    var hero = new Hero();
                    hero.Heal(20);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 50;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.5.d3",
                Prompt = "This should print `75`, but it prints `100`. There's no error: `TakeDamage` runs, yet the hero's health never changes.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 100;

                        public void TakeDamage(int amount)
                        {
                            var health = Health - amount;
                        }
                    }
                    """,
                ExpectedOutput = "75",
                Hint = "The method works out the new value, then stores it in a local variable that disappears when the method returns. Store it in the field instead.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health = 100;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside an instance method, what does a field name like Health refer to?",
                null,
                ["The Health of the object the method was called on", "The Health of every object at once", "A new local variable", "A Health value shared by the whole class"],
                0,
                "The method works on whichever object it was called through, so ayla.Heal changes Ayla's Health."),
            new QuizQuestion(
                "Why does `Hero.Heal(10);` fail with CS0120?",
                null,
                ["Heal belongs to each hero, so it needs a particular hero to work on", "Heal is private", "Heal needs two arguments", "Classes can't have methods"],
                0,
                "An instance method needs an object. Call it on one, like ayla.Heal(10)."),
            new QuizQuestion(
                "What does CS1061 mean?",
                null,
                ["The type doesn't have a member with that name", "The method is missing a return statement", "The object is null", "A semicolon is missing"],
                0,
                "The compiler searched the type's members and found nothing with that name. Check spelling and capitals."),
            new QuizQuestion(
                "You make 100 heroes. How many copies of the TakeDamage method's code exist?",
                null,
                ["One, shared by every hero", "100, one per hero", "101", "None until the method is called"],
                0,
                "Objects hold only their fields. The method's code lives once in the class, and each call is told which object to work on."),
            new QuizQuestion(
                "Hero has a TakeDamage method that never lets Health go below 0. Which line should code outside the class use?",
                null,
                ["hero.TakeDamage(12);", "hero.Health -= 12;", "Hero.TakeDamage(12);", "TakeDamage(hero.Health, 12);"],
                0,
                "Going through the method means the rule is always applied. Changing the field directly skips it."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.5.c1", "What is an instance method?", "A method in a class without static. It's called on an object, like hero.Heal(10), and works with that object's fields."),
            new RecapCard("2.1.5.c2", "What does CS0120 mean?", "An object reference is required: you called an instance member on the class. Call it on an object instead, like hero.Rest()."),
            new RecapCard("2.1.5.c3", "What does CS1061 mean?", "The type has no member with that name. Check the spelling, the capitals, and that you're using the right type."),
            new RecapCard("2.1.5.c4", "Why put behaviour in methods?", "Rules like \"health never drops below 0\" live in one place, so every caller follows them."),
        ],
    };

    private static LessonContent TheThisKeyword() => new()
    {
        LessonId = "2.1.6",
        Concept = """
            Inside an instance method, the keyword **this** is a reference to the object the method was called on. When `ayla.Heal(10)` runs, `this` is Ayla. When `borin.Heal(10)` runs, `this` is Borin.

            You've been using it all along without writing it. In a method, `Health += amount;` is short for `this.Health += amount;`. C# fills in the `this.` for you whenever a name belongs to the object.

            **An analogy.** When someone says "my bag", the word "my" means whoever is speaking. Ayla's "my bag" and Borin's "my bag" are different bags. `this` is the object's way of saying "my".

            **When you need to write it.** Most of the time you don't. These are the four times you do.

            **A parameter hides a field.** If a parameter or local variable has the same name as a field, the plain name means the parameter. Write `this.` to reach the field:

            ```
            class Hero
            {
                string name = "Nameless";

                public void Rename(string name)
                {
                    this.name = name;
                }
            }
            ```

            Leave out `this.`, and `name = name;` copies the parameter onto itself, so the field never changes. The compiler warns with **CS1717: Assignment made to same variable**.

            **Handing yourself to another object.** An object can pass itself to another object's method: `companion.Follow(this);`.

            **Returning yourself.** A method that returns `this` lets calls be **chained**, one after another on the same object: `hero.EarnGold(12).EarnGold(30)`. You may have seen `StringBuilder` do this with `Append`.

            **Checking whether something is you.** `if (target == this)` asks whether the target is this very object, such as a healer tending their own wounds.

            **About that field's name.** `name` above is a **private** field (no `public`), so only the class itself uses it. Many C# teams, following Microsoft's naming guidelines, start private field names with an underscore, `_name`, so they never clash with parameters. Others use plain `name` and write `this.name`. You'll meet both styles in real code. Public fields are PascalCase, so they rarely clash with camelCase parameters.

            **Rules:**

            - `this` only exists inside instance members. Top-level statements and static methods have no current object, so using `this` there is an error.
            - In a class, you can't assign to `this`. It always refers to the object the method was called on.
            - Most C# style guides leave `this.` out unless it's needed, because it adds noise.
            """,
        UnderTheHood = """
            `this` is the hidden argument from lesson 2.1.5, made visible. Every instance method receives the object it was called on as an extra first argument. In IL it's argument number 0, loaded with the instruction `ldarg.0`, and your own parameters come after it.

            So `Health += amount;` inside a method compiles to: load argument 0 (`this`), read its `Health` field, add `amount`, and store the result back in the same object's field. Writing `this.Health` produces exactly the same IL. The keyword is for you, not for the runtime.

            When the compiler meets a plain name like `name`, it searches outwards: first the method's local variables and parameters, then the members of the class. The first match wins. That's why a parameter called `name` hides a field called `name`, and why `this.name` fixes it: it looks only among the object's members.

            `return this;` doesn't copy anything. It returns the same reference the method received, so the next call in a chain works on the same object.

            Top-level statements compile into a static method, as lesson 1.18.3 showed. Static methods don't receive an object at all, so there's no `this` to use.
            """,
        Examples =
        [
            new WorkedExample(
                "this reaches past a parameter",
                """
                var hero = new Hero();
                hero.Rename("Ayla the Bold");
                Console.WriteLine(hero.Describe());

                class Hero
                {
                    string name = "Nameless";

                    public void Rename(string name)
                    {
                        this.name = name;
                    }

                    public string Describe() => $"Hero: {name}";
                }
                """,
                """
                - `name` is a private field: no `public`, so only `Hero`'s own methods use it. It starts as `Nameless`.
                - Inside `Rename`, the parameter is also called `name`, so plain `name` means the parameter. `this.name` means the field of the hero being renamed.
                - `Describe` has no parameter called `name`, so plain `name` there means the field.

                It prints `Hero: Ayla the Bold`. Try deleting `this.` from `Rename`: you get warning CS1717, and the program prints `Hero: Nameless`.
                """),
            new WorkedExample(
                "Handing yourself to another object",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                var wren = new Companion();
                wren.Name = "Wren";

                ayla.Recruit(wren);

                class Hero
                {
                    public string Name = "";

                    public void Recruit(Companion companion)
                    {
                        Console.WriteLine($"{Name} offers {companion.Name} a place in the company.");
                        companion.Follow(this);
                    }
                }

                class Companion
                {
                    public string Name = "";

                    public void Follow(Hero leader)
                    {
                        Console.WriteLine($"{Name} now follows {leader.Name}.");
                    }
                }
                """,
                """
                - `ayla.Recruit(wren)` runs `Recruit` with `this` set to Ayla.
                - Inside `Recruit`, `companion.Follow(this);` passes Ayla herself to Wren's `Follow` method.
                - Inside `Follow`, `leader` is Ayla, and plain `Name` is Wren's name, because `Follow` was called on Wren.

                It prints `Ayla offers Wren a place in the company.` and then `Wren now follows Ayla.`. Try making a second hero, Borin, and calling `borin.Recruit(wren)` as well.
                """),
            new WorkedExample(
                "Returning this to chain calls",
                """
                var hero = new Hero();
                hero.EarnGold(12).EarnGold(30).SpendGold(5);
                Console.WriteLine($"Gold: {hero.Gold}");

                class Hero
                {
                    public int Gold;

                    public Hero EarnGold(int amount)
                    {
                        Gold += amount;
                        return this;
                    }

                    public Hero SpendGold(int amount)
                    {
                        Gold -= amount;
                        return this;
                    }
                }
                """,
                """
                - `EarnGold` and `SpendGold` change `Gold`, then `return this;` hands back the same hero.
                - `hero.EarnGold(12)` therefore evaluates to `hero`, so `.EarnGold(30)` runs on the same hero, and then `.SpendGold(5)`.
                - The return type is `Hero`, because each method returns a hero.

                Gold goes 0, 12, 42, 37, so it prints `Gold: 37`. Try changing `EarnGold` to return `void` and deleting its `return this;`: the chain breaks with error CS0023, because there's nothing left to put a dot after.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.SetLevel(5);
                Console.WriteLine(hero.Describe());

                class Hero
                {
                    int level = 1;

                    public void SetLevel(int level)
                    {
                        level = level;
                    }

                    public string Describe() => $"Level {level}";
                }
                """,
                "What does this print?",
                ["Level 1, with warning CS1717", "Level 5", "An error, because level is declared twice", "Level 0"],
                0,
                "Inside SetLevel, both levels mean the parameter, so the field is never touched. this.level = level; would fix it."),
            new PredictQuestion(
                """
                var a = new Hero();
                a.Name = "Ayla";
                var b = new Hero();
                b.Name = "Borin";
                a.Greet(b);

                class Hero
                {
                    public string Name = "";

                    public void Greet(Hero other)
                    {
                        Console.WriteLine($"{this.Name} greets {other.Name}");
                    }
                }
                """,
                "What does this print?",
                ["Ayla greets Borin", "Borin greets Ayla", "Ayla greets Ayla", "An error, because this can't be used with public fields"],
                0,
                "Greet was called on a, so this is Ayla. other is the hero passed in, Borin."),
            new PredictQuestion(
                """
                var hero = new Hero();
                var same = hero.Self();
                same.Gold = 9;
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    public int Gold;

                    public Hero Self() => this;
                }
                """,
                "What does this print?",
                ["9", "0", "An error, because a method can't return this", "An empty line"],
                0,
                "Returning this hands back a reference to the same object, not a copy. same and hero are one hero."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Store the parameter",
                Prompt = "`SetTitle` is empty, so the title never changes. Make it store its parameter in the field, using `this`, so the program prints `Ayla the Lamplighter`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.SetTitle("the Lamplighter");
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        string title = "the Untested";

                        public void SetTitle(string title)
                        {
                            // Store the parameter in the field.
                        }

                        public string Describe() => $"Ayla {title}";
                    }
                    """,
                ExpectedOutput = "Ayla the Lamplighter",
                MustContain = ["this.title = title;"],
                Hint = "The parameter and the field are both called title. this.title is the field.",
                Solution = """
                    var hero = new Hero();
                    hero.SetTitle("the Lamplighter");
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        string title = "the Untested";

                        public void SetTitle(string title)
                        {
                            this.title = title;
                        }

                        public string Describe() => $"Ayla {title}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Chain the calls",
                Prompt = "The top-level code chains three calls to `AddXp`, but `AddXp` returns nothing, so the chain doesn't compile (CS0023). Make it return the hero, so the program prints `XP: 165`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.AddXp(40).AddXp(55).AddXp(70);
                    Console.WriteLine($"XP: {hero.Xp}");

                    class Hero
                    {
                        public int Xp;

                        public void AddXp(int amount)
                        {
                            Xp += amount;
                        }
                    }
                    """,
                ExpectedOutput = "XP: 165",
                MustContain = ["return this;"],
                MustNotContain = ["165"],
                Hint = "Change the return type from void to Hero, and finish the method with return this;.",
                Solution = """
                    var hero = new Hero();
                    hero.AddXp(40).AddXp(55).AddXp(70);
                    Console.WriteLine($"XP: {hero.Xp}");

                    class Hero
                    {
                        public int Xp;

                        public Hero AddXp(int amount)
                        {
                            Xp += amount;
                            return this;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Hand yourself over",
                Prompt = "`JoinGuild` should hand the hero to the guild's `Enrol` method. Pass the hero itself, using `this`, so the program prints `Ayla joins the Lamplighters.`",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var guild = new Guild();
                    ayla.JoinGuild(guild);

                    class Hero
                    {
                        public string Name = "";

                        public void JoinGuild(Guild guild)
                        {
                            // Hand this hero to the guild.
                        }
                    }

                    class Guild
                    {
                        public string Name = "Lamplighters";

                        public void Enrol(Hero member)
                        {
                            Console.WriteLine($"{member.Name} joins the {Name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla joins the Lamplighters.",
                MustContain = ["Enrol(this)"],
                Hint = "Call guild.Enrol, and pass the hero that JoinGuild is running on.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var guild = new Guild();
                    ayla.JoinGuild(guild);

                    class Hero
                    {
                        public string Name = "";

                        public void JoinGuild(Guild guild)
                        {
                            guild.Enrol(this);
                        }
                    }

                    class Guild
                    {
                        public string Name = "Lamplighters";

                        public void Enrol(Hero member)
                        {
                            Console.WriteLine($"{member.Name} joins the {Name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Spell it out",
                Prompt = "Rewrite `Describe` so every field is written with `this.` in front, as `this.Name` and `this.Level`. The output stays `Wren, level 4`.",
                StarterCode = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Level = 4;
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;

                        public string Describe() => $"{Name}, level {Level}";
                    }
                    """,
                ExpectedOutput = "Wren, level 4",
                MustContain = ["this.Name", "this.Level"],
                Hint = "{Name} becomes {this.Name}. It means exactly the same thing, just spelled out.",
                Solution = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Level = 4;
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;

                        public string Describe() => $"{this.Name}, level {this.Level}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Tending wounds",
                Prompt = "Write `public void Tend(Hero target, int amount)`. It adds `amount` to the target's `Health`. If the target is the healer themselves (`target == this`), it prints `Wren tends their own wounds: +15 HP`. Otherwise it prints `Wren tends Borin's wounds: +20 HP`.",
                StarterCode = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Health = 60;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 50;

                    wren.Tend(wren, 15);
                    wren.Tend(borin, 20);
                    Console.WriteLine($"{wren.Name}: {wren.Health} HP, {borin.Name}: {borin.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;

                        // Write Tend here.
                    }
                    """,
                ExpectedOutput = "Wren tends their own wounds: +15 HP\nWren tends Borin's wounds: +20 HP\nWren: 75 HP, Borin: 70 HP",
                MustContain = ["== this"],
                Hint = "Add to target.Health first. Then if (target == this) prints one message, and else prints the other.",
                Solution = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Health = 60;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Health = 50;

                    wren.Tend(wren, 15);
                    wren.Tend(borin, 20);
                    Console.WriteLine($"{wren.Name}: {wren.Health} HP, {borin.Name}: {borin.Health} HP");

                    class Hero
                    {
                        public string Name = "";
                        public int Health;

                        public void Tend(Hero target, int amount)
                        {
                            target.Health += amount;
                            if (target == this)
                            {
                                Console.WriteLine($"{Name} tends their own wounds: +{amount} HP");
                            }
                            else
                            {
                                Console.WriteLine($"{Name} tends {target.Name}'s wounds: +{amount} HP");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The stronger one",
                Prompt = "Write `public Hero Stronger(Hero other)`. It returns `this` if this hero's `Might` is at least as high as the other's, and `other` otherwise. The program should print `Borin is stronger`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Might = 6;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Might = 9;

                    var winner = ayla.Stronger(borin);
                    Console.WriteLine($"{winner.Name} is stronger");

                    class Hero
                    {
                        public string Name = "";
                        public int Might;

                        // Write Stronger here.
                    }
                    """,
                ExpectedOutput = "Borin is stronger",
                MustContain = ["Hero Stronger(Hero other)", "this"],
                Hint = "Compare Might with other.Might. The conditional operator ?: can pick between this and other in one line.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Might = 6;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Might = 9;

                    var winner = ayla.Stronger(borin);
                    Console.WriteLine($"{winner.Name} is stronger");

                    class Hero
                    {
                        public string Name = "";
                        public int Might;

                        public Hero Stronger(Hero other) => Might >= other.Might ? this : other;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hidden by a parameter",
                Prompt = "Depositing `25` should take the vault from `50` to `75`, but it stays at `50`, because the parameter `gold` hides the field `gold`. Fix `Deposit` with `this` so the program prints `Vault: 75`.",
                StarterCode = """
                    var vault = new Vault();
                    vault.Deposit(25);
                    Console.WriteLine($"Vault: {vault.Balance()}");

                    class Vault
                    {
                        int gold = 50;

                        public void Deposit(int gold)
                        {
                            gold += gold;
                        }

                        public int Balance() => gold;
                    }
                    """,
                ExpectedOutput = "Vault: 75",
                MustContain = ["this.gold"],
                Hint = "Right now the method doubles its own parameter. Which of the two golds should change?",
                Solution = """
                    var vault = new Vault();
                    vault.Deposit(25);
                    Console.WriteLine($"Vault: {vault.Balance()}");

                    class Vault
                    {
                        int gold = 50;

                        public void Deposit(int gold)
                        {
                            this.gold += gold;
                        }

                        public int Balance() => gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A quest note, built in a chain",
                Prompt = "Finish `QuestNote` so the chain at the top works. Write four methods, `WithId`, `WithTitle`, `WithGiver` and `WithReward`. Each stores its parameter in the private field of the same name (so you'll need `this`) and returns the note itself. The program should print `Z01-Q003 Rats in the Cellar (from Old Peg): 12 gold`.",
                StarterCode = """
                    new QuestNote()
                        .WithId("Z01-Q003")
                        .WithTitle("Rats in the Cellar")
                        .WithGiver("Old Peg")
                        .WithReward(12)
                        .Print();

                    class QuestNote
                    {
                        string id = "";
                        string title = "";
                        string giver = "";
                        int reward;

                        // Write WithId, WithTitle, WithGiver and WithReward here.

                        public void Print()
                        {
                            Console.WriteLine($"{id} {title} (from {giver}): {reward} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q003 Rats in the Cellar (from Old Peg): 12 gold",
                MustContain = ["return this;", "this.title = title;"],
                Hint = "Every method has the same shape: a return type of QuestNote, one line like this.id = id;, then return this;.",
                Solution = """
                    new QuestNote()
                        .WithId("Z01-Q003")
                        .WithTitle("Rats in the Cellar")
                        .WithGiver("Old Peg")
                        .WithReward(12)
                        .Print();

                    class QuestNote
                    {
                        string id = "";
                        string title = "";
                        string giver = "";
                        int reward;

                        public QuestNote WithId(string id)
                        {
                            this.id = id;
                            return this;
                        }

                        public QuestNote WithTitle(string title)
                        {
                            this.title = title;
                            return this;
                        }

                        public QuestNote WithGiver(string giver)
                        {
                            this.giver = giver;
                            return this;
                        }

                        public QuestNote WithReward(int reward)
                        {
                            this.reward = reward;
                            return this;
                        }

                        public void Print()
                        {
                            Console.WriteLine($"{id} {title} (from {giver}): {reward} gold");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.6.d1",
                Prompt = "This should print `Borin the Steady`, but it prints `Borin the Green`. The compiler warns **CS1717: Assignment made to same variable; did you mean to assign something else?**",
                BrokenCode = """
                    var hero = new Hero();
                    hero.SetEpithet("the Steady");
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        string epithet = "the Green";

                        public void SetEpithet(string epithet)
                        {
                            epithet = epithet;
                        }

                        public string Describe() => $"Borin {epithet}";
                    }
                    """,
                ExpectedOutput = "Borin the Steady",
                Hint = "Inside SetEpithet, both sides of the = are the parameter. Point the left side at the field.",
                Solution = """
                    var hero = new Hero();
                    hero.SetEpithet("the Steady");
                    Console.WriteLine(hero.Describe());

                    class Hero
                    {
                        string epithet = "the Green";

                        public void SetEpithet(string epithet)
                        {
                            this.epithet = epithet;
                        }

                        public string Describe() => $"Borin {epithet}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.6.d2",
                Prompt = "This should print `Gold: 15`. The compiler says **CS0023: Operator '.' cannot be applied to operand of type 'void'**.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Earn(5).Earn(10);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 15",
                Hint = "Earn(5) returns nothing, so there's no object for .Earn(10) to run on. Make Earn return the hero it was called on.",
                Solution = """
                    var hero = new Hero();
                    hero.Earn(5).Earn(10);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold;

                        public Hero Earn(int amount)
                        {
                            Gold += amount;
                            return this;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.6.d3",
                Prompt = "This should print `Wren now follows Ayla.`, but it prints `Wren now follows Wren.`. There's no error: the wrong object is passed as the leader.",
                BrokenCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var wren = new Companion();
                    wren.Name = "Wren";
                    ayla.Recruit(wren);

                    class Hero
                    {
                        public string Name = "";

                        public void Recruit(Companion companion)
                        {
                            companion.Follow(companion);
                        }
                    }

                    class Companion
                    {
                        public string Name = "";

                        public void Follow(Companion leader)
                        {
                            Console.WriteLine($"{Name} now follows {leader.Name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Wren now follows Ayla.",
                Hint = "The leader is the hero who's recruiting. Make Follow take a Hero, then let Recruit pass the hero it's running on.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    var wren = new Companion();
                    wren.Name = "Wren";
                    ayla.Recruit(wren);

                    class Hero
                    {
                        public string Name = "";

                        public void Recruit(Companion companion)
                        {
                            companion.Follow(this);
                        }
                    }

                    class Companion
                    {
                        public string Name = "";

                        public void Follow(Hero leader)
                        {
                            Console.WriteLine($"{Name} now follows {leader.Name}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "While `ayla.Heal(10)` runs, what does this refer to?",
                null,
                ["The object in ayla", "The Hero class", "The Heal method", "The number 10"],
                0,
                "this is the object the method was called on."),
            new QuizQuestion(
                "A method has a parameter called name, and the class has a field called name. Inside the method, what does plain name mean?",
                null,
                ["The parameter", "The field", "Both at once", "Nothing; it's always an error"],
                0,
                "The compiler checks locals and parameters before the class's members. Write this.name to reach the field."),
            new QuizQuestion(
                "Why might a method end with `return this;`?",
                null,
                ["So calls can be chained, like hero.Earn(5).Earn(10)", "To make a copy of the object", "To delete the object", "Every instance method must end that way"],
                0,
                "Returning this hands back the same object, so the next call in the chain works on it."),
            new QuizQuestion(
                "Can you use this in top-level statements?",
                null,
                ["No, there's no current object there", "Yes, it means the Program class", "Yes, it means the most recent object made", "Only after calling new"],
                0,
                "Top-level statements run inside a static method, and static methods aren't called on an object."),
            new QuizQuestion(
                "How does an instance method get this?",
                null,
                ["As a hidden first argument passed with every call", "From a global variable", "By searching memory at run time", "It's copied into every field"],
                0,
                "The object before the dot is passed as argument 0. Writing this simply names it."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.6.c1", "What is this?", "Inside an instance method, a reference to the object the method was called on."),
            new RecapCard("2.1.6.c2", "When do you need to write this.?", "When a parameter or local has the same name as a field: this.name = name; reaches the field."),
            new RecapCard("2.1.6.c3", "What does `return this;` allow?", "Method chaining: each call returns the same object, so the next call can follow it."),
            new RecapCard("2.1.6.c4", "What does CS1717 mean?", "Assignment made to same variable. name = name; assigns a parameter to itself. You probably meant this.name = name;"),
        ],
    };

    private static LessonContent ReferencesAndNull() => new()
    {
        LessonId = "2.1.7",
        Concept = """
            A variable of a class type doesn't hold the object itself. It holds a **reference**: a way of finding the object, like a pin on a map that marks where something is. That one fact explains most of the surprises in this unit.

            **Copying a variable copies the pin, not the place.** After `var leader = ayla;`, both variables refer to the same hero. Change the hero through either name and both see the change. Two variables that refer to one object are called **aliases**. You saw the same thing with arrays in lesson 1.15.5.

            **Methods get a copy of the reference.** Pass a hero to a method, and the method can change that hero's fields. The caller sees the change, because there's only one hero. But if the method assigns a new object to its parameter, it only moves its own copy of the pin. The caller's variable still refers to the original.

            **== asks "the same object?"** For classes, `a == b` is true only when both refer to the very same object. Two separate wolves with identical fields are still two wolves, so `==` says false. Strings are the big exception: `string` changes `==` to compare the text. Unit 2.10 shows how your own types can do that.

            **null: a reference to nothing.** A reference can also point nowhere. That's **null**. You've already met it:

            - `new Monster[3]` gives an array of three nulls: room for three monsters, but no monsters yet.
            - A field of a class type with no initialiser starts as null.
            - You can set a variable to null on purpose, to mean "no target" or "nothing equipped".

            **Using null crashes.** Reach through null with a dot, as in `target.Name` when `target` is null, and the program stops with a **NullReferenceException**: "Object reference not set to an instance of an object." It's one of the most common crashes in C#.

            **Check before you use.** Ask whether a reference is null before you use it:

            ```
            if (target is null)
            {
                Console.WriteLine("No target.");
            }
            else
            {
                Console.WriteLine(target.Name);
            }
            ```

            `is null` and `is not null` are the modern way to check. `== null` and `!= null` work too, and you'll see them in older code.

            **Nullable reference types.** Sharpen turns on a compiler feature that helps you avoid these crashes. A plain type like `Monster` promises "never null", and `Monster?` says "might be null". The compiler tracks which is which and warns you when you might break the promise. The most common warning is **CS8602: Dereference of a possibly null reference**, which means you used `.` on something that might be null. These are warnings, not errors: the program still runs, and it may still crash. Treat them as bugs waiting to happen. Unit 2.13 covers the whole feature, including the `?.` and `??` operators.
            """,
        UnderTheHood = """
            In practice a reference is the object's memory address, held in a variable the size of a pointer: 8 bytes on a 64-bit phone. Safe C# never lets you see or change the number itself, which is what lets the runtime move objects around safely (lesson 2.1.9).

            `null` is simply a reference whose value is zero. Freshly allocated memory is all zeros, which is why reference fields and array slots start as null.

            When code reads a field or calls a method through null, the runtime notices and throws a `NullReferenceException` instead of letting the program read memory that doesn't belong to it. As lesson 2.1.5 mentioned, method calls on objects compile to `callvirt`, which checks for null before the method runs.

            `==` between two class references compares the two addresses, so it's very fast and says nothing about the objects' contents.

            Nullable reference types exist only at compile time. `Monster` and `Monster?` are the same type at run time: the compiler records the `?` as extra metadata, then uses **flow analysis** to follow each variable through your code. After `if (target is null) return;`, it knows `target` can't be null for the rest of the method, so it stops warning. Assigning null, or a value that might be null, makes it start warning again.
            """,
        Examples =
        [
            new WorkedExample(
                "Two names, one object",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";

                var leader = ayla;
                leader.Gold += 50;

                Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold");
                Console.WriteLine(ayla == leader);

                var twin = new Hero();
                twin.Name = "Ayla";
                twin.Gold = 50;
                Console.WriteLine(ayla == twin);

                class Hero
                {
                    public string Name = "";
                    public int Gold;
                }
                """,
                """
                - `var leader = ayla;` copies the reference, so `leader` and `ayla` are two names for one hero.
                - `leader.Gold += 50;` changes that hero, so `ayla.Gold` is 50 as well.
                - `ayla == leader` is `True`: they're the same object.
                - `twin` is a separate hero with the same name and gold, so `ayla == twin` is `False`.

                It prints `Ayla has 50 gold`, `True` and `False`. Try `Console.WriteLine(ayla.Name == twin.Name);`: that compares two strings by their text, so it's `True`.
                """),
            new WorkedExample(
                "Methods receive the reference",
                """
                var wolf = new Monster();
                Wound(wolf, 15);
                Console.WriteLine(wolf.Health);

                Replace(wolf);
                Console.WriteLine(wolf.Health);

                void Wound(Monster target, int damage)
                {
                    target.Health -= damage;
                }

                void Replace(Monster target)
                {
                    target = new Monster();
                    target.Health = 999;
                }

                class Monster
                {
                    public int Health = 40;
                }
                """,
                """
                - `Wound(wolf, 15)` gives the method a copy of the reference. Through it, the method changes the one and only wolf, so `wolf.Health` is 25 afterwards.
                - `Replace(wolf)` also gets a copy of the reference, then points that copy at a brand-new monster. The new monster gets 999 health, but the caller's `wolf` still refers to the original.

                It prints `25` and then `25`. The second monster is never seen outside `Replace`. To give the caller a new object, a method should return it, as you'll do in the exercises.
                """),
            new WorkedExample(
                "Empty slots are null",
                """
                var wolf = new Monster();
                wolf.Name = "Grey Wolf";

                var den = new Monster?[3];
                den[0] = wolf;

                foreach (var monster in den)
                {
                    if (monster is null)
                    {
                        Console.WriteLine("(empty)");
                    }
                    else
                    {
                        Console.WriteLine(monster.Name);
                    }
                }

                class Monster
                {
                    public string Name = "";
                }
                """,
                """
                - `new Monster?[3]` makes three empty slots, all null. The `?` says that empty slots are part of the plan, so the compiler will insist you check them.
                - Only slot 0 gets a monster.
                - The loop checks each slot with `is null` before using it. In the `else` branch the compiler knows `monster` isn't null, so `monster.Name` is safe.

                It prints `Grey Wolf`, then `(empty)` twice. Try printing `monster.Name` without the `if`: you get warning CS8602, and running it crashes with a `NullReferenceException` on the second slot. With a plain `Monster[]` you'd get the same crash but no warning, because the compiler can't see which slots of an array are filled.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Chest();
                var b = a;
                b.Gold = 20;
                a = new Chest();
                Console.WriteLine($"{a.Gold} {b.Gold}");

                class Chest
                {
                    public int Gold = 5;
                }
                """,
                "What does this print?",
                ["5 20", "20 20", "5 5", "20 5"],
                0,
                "b and a share the first chest while its Gold becomes 20. Then a moves to a brand-new chest with 5 gold, but b still refers to the first one."),
            new PredictQuestion(
                """
                var slots = new Potion[2];
                Console.WriteLine(slots[0].Heal);

                class Potion
                {
                    public int Heal = 25;
                }
                """,
                "What happens?",
                ["It crashes with a NullReferenceException", "It prints 25", "It prints 0", "Error CS0165: slots[0] is unassigned"],
                0,
                "new Potion[2] makes two empty slots, not two potions. slots[0] is null, so reading .Heal crashes. The compiler can't see inside arrays, so it doesn't warn."),
            new PredictQuestion(
                """
                var x = new Monster();
                var y = new Monster();
                Console.WriteLine(x == y);

                class Monster
                {
                    public int Health = 40;
                }
                """,
                "What does this print?",
                ["False", "True", "An error, because objects can't be compared", "40"],
                0,
                "For classes, == asks whether two references point to the same object. These are two separate monsters, even though their fields match."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Same hero, two names",
                Prompt = "Make `leader` refer to the same hero as `ayla`, instead of a new one. Then the 10 gold given to the leader belongs to Ayla, and the program prints `Ayla has 10 gold`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var leader = new Hero();
                    leader.Gold += 10;

                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla has 10 gold",
                MustContain = ["leader = ayla"],
                MustNotContain = ["ayla.Gold +=", "ayla.Gold ="],
                Hint = "Copying a variable copies the reference. Set leader from ayla instead of from new.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var leader = ayla;
                    leader.Gold += 10;

                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold");

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Check before you swing",
                Prompt = "`Attack` crashes when there's no target. Make it print `No target.` when `target` is null, and `You hit the Boar.` otherwise. Warning CS8602 points at the risky line.",
                StarterCode = """
                    var boar = new Monster();
                    boar.Name = "Boar";

                    Attack(null);
                    Attack(boar);

                    void Attack(Monster? target)
                    {
                        Console.WriteLine($"You hit the {target.Name}.");
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "No target.\nYou hit the Boar.",
                Hint = "Start the method with if (target is null). Print the message there and return, so the line after it only runs when there's a target.",
                Solution = """
                    var boar = new Monster();
                    boar.Name = "Boar";

                    Attack(null);
                    Attack(boar);

                    void Attack(Monster? target)
                    {
                        if (target is null)
                        {
                            Console.WriteLine("No target.");
                            return;
                        }

                        Console.WriteLine($"You hit the {target.Name}.");
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Fill the empty slots",
                Prompt = "The program crashes with a `NullReferenceException`, because `new Hero[3]` makes three empty slots, not three heroes. Put a new hero in each slot before naming it, so it prints `Ayla`, `Borin` and `Wren`.",
                StarterCode = """
                    string[] names = ["Ayla", "Borin", "Wren"];
                    var party = new Hero[3];

                    for (var i = 0; i < party.Length; i++)
                    {
                        party[i].Name = names[i];
                    }

                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Name);
                    }

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Ayla\nBorin\nWren",
                MustContain = ["new Hero()"],
                Hint = "Inside the for loop, before party[i].Name = ..., add party[i] = new Hero();.",
                Solution = """
                    string[] names = ["Ayla", "Borin", "Wren"];
                    var party = new Hero[3];

                    for (var i = 0; i < party.Length; i++)
                    {
                        party[i] = new Hero();
                        party[i].Name = names[i];
                    }

                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Name);
                    }

                    class Hero
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Count the empty slots",
                Prompt = "The bag has five slots, holding a rope and a torch. Count the slots that are null and print `Empty slots: ` followed by the count. Let the program do the counting.",
                StarterCode = """
                    var rope = new Item();
                    rope.Name = "Rope";
                    var torch = new Item();
                    torch.Name = "Torch";

                    var bag = new Item?[5];
                    bag[0] = rope;
                    bag[2] = torch;

                    // Count the empty slots and print the result.

                    class Item
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Empty slots: 3",
                MustContain = ["null"],
                MustNotContain = ["3"],
                Hint = "Start a counter at 0, loop through bag with foreach, and add 1 whenever a slot is null.",
                Solution = """
                    var rope = new Item();
                    rope.Name = "Rope";
                    var torch = new Item();
                    torch.Name = "Torch";

                    var bag = new Item?[5];
                    bag[0] = rope;
                    bag[2] = torch;

                    var empty = 0;
                    foreach (var slot in bag)
                    {
                        if (slot is null)
                        {
                            empty++;
                        }
                    }

                    Console.WriteLine($"Empty slots: {empty}");

                    class Item
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Swap the weapons",
                Prompt = "Ayla has the axe and Borin has the bow. Swap the weapon objects themselves, not their names: use a temporary variable to hold Ayla's weapon while you move Borin's across. It should print `Ayla: Bow` and `Borin: Axe`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Weapon.Name = "Axe";

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Weapon.Name = "Bow";

                    // Swap the two heroes' weapons here.

                    Console.WriteLine($"{ayla.Name}: {ayla.Weapon.Name}");
                    Console.WriteLine($"{borin.Name}: {borin.Weapon.Name}");

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon = new Weapon();
                    }

                    class Weapon
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Ayla: Bow\nBorin: Axe",
                MustContain = ["ayla.Weapon = borin.Weapon"],
                Hint = "var held = ayla.Weapon; keeps a reference to the axe. Then point Ayla's field at Borin's weapon, and Borin's field at the held one.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Weapon.Name = "Axe";

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Weapon.Name = "Bow";

                    var held = ayla.Weapon;
                    ayla.Weapon = borin.Weapon;
                    borin.Weapon = held;

                    Console.WriteLine($"{ayla.Name}: {ayla.Weapon.Name}");
                    Console.WriteLine($"{borin.Name}: {borin.Weapon.Name}");

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon = new Weapon();
                    }

                    class Weapon
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Find a target",
                Prompt = "Finish two local functions. `FindAlive` returns the first monster with health above 0, or `null` if there isn't one. `Announce` prints `Target: ` and the monster's name, or `All foes are down.` when it's given null. The program should print `Target: Cave Bat` and then `All foes are down.`",
                StarterCode = """
                    var wolf = new Monster();
                    wolf.Name = "Grey Wolf";
                    wolf.Health = 0;
                    var bat = new Monster();
                    bat.Name = "Cave Bat";
                    bat.Health = 12;

                    Monster[] cave = [wolf, bat];
                    Monster[] cleared = [wolf];

                    Announce(FindAlive(cave));
                    Announce(FindAlive(cleared));

                    void Announce(Monster? target)
                    {
                        // Print the target's name, or say that all foes are down.
                    }

                    Monster? FindAlive(Monster[] monsters)
                    {
                        // Return the first monster with Health above 0, or null.
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Target: Cave Bat\nAll foes are down.",
                MustContain = ["Monster? FindAlive(", "return null;"],
                Hint = "In FindAlive, loop with foreach and return a monster as soon as its Health is above 0. If the loop finishes, return null. In Announce, check target is null first.",
                Solution = """
                    var wolf = new Monster();
                    wolf.Name = "Grey Wolf";
                    wolf.Health = 0;
                    var bat = new Monster();
                    bat.Name = "Cave Bat";
                    bat.Health = 12;

                    Monster[] cave = [wolf, bat];
                    Monster[] cleared = [wolf];

                    Announce(FindAlive(cave));
                    Announce(FindAlive(cleared));

                    void Announce(Monster? target)
                    {
                        if (target is null)
                        {
                            Console.WriteLine("All foes are down.");
                        }
                        else
                        {
                            Console.WriteLine($"Target: {target.Name}");
                        }
                    }

                    Monster? FindAlive(Monster[] monsters)
                    {
                        foreach (var monster in monsters)
                        {
                            if (monster.Health > 0)
                            {
                                return monster;
                            }
                        }

                        return null;
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Nobody to follow",
                Prompt = "`Describe` crashes while Wren has no leader, because `Leader` is null (warning CS8602 points at it). Make it return `Wren follows nobody.` when `Leader` is null, and `Wren follows Ayla.` once a leader is set.",
                StarterCode = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    Console.WriteLine(wren.Describe());

                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    wren.Leader = ayla;
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                    }

                    class Companion
                    {
                        public string Name = "";
                        public Hero? Leader;

                        public string Describe() => $"{Name} follows {Leader.Name}.";
                    }
                    """,
                ExpectedOutput = "Wren follows nobody.\nWren follows Ayla.",
                MustContain = ["null"],
                Hint = "Give Describe a block body. If Leader is null, return the \"nobody\" sentence. Otherwise return the sentence with Leader.Name.",
                Solution = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    Console.WriteLine(wren.Describe());

                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    wren.Leader = ayla;
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                    }

                    class Companion
                    {
                        public string Name = "";
                        public Hero? Leader;

                        public string Describe()
                        {
                            if (Leader is null)
                            {
                                return $"{Name} follows nobody.";
                            }

                            return $"{Name} follows {Leader.Name}.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The right key",
                Prompt = "Write the body of `TryOpen` in `Hero`. If the door needs no key (its `RequiredKey` is null), print `The door swings open.`. If the hero holds the very same key object the door needs, print `The key turns.`. Otherwise print `Locked.`. The lookalike key has the same name, but it isn't the same object.",
                StarterCode = """
                    var cellarKey = new Key();
                    cellarKey.Name = "Iron Key";
                    var lookalike = new Key();
                    lookalike.Name = "Iron Key";

                    var gate = new Door();
                    var cellar = new Door();
                    cellar.RequiredKey = cellarKey;

                    var hero = new Hero();
                    hero.TryOpen(gate);

                    hero.Held = lookalike;
                    hero.TryOpen(cellar);

                    hero.Held = cellarKey;
                    hero.TryOpen(cellar);

                    class Key
                    {
                        public string Name = "";
                    }

                    class Door
                    {
                        public Key? RequiredKey;
                    }

                    class Hero
                    {
                        public Key? Held;

                        public void TryOpen(Door door)
                        {
                            // Open the door, or report that it's locked.
                        }
                    }
                    """,
                ExpectedOutput = "The door swings open.\nLocked.\nThe key turns.",
                Hint = "Check door.RequiredKey is null first. Then compare Held == door.RequiredKey: for classes, == asks whether they're the same object, which is exactly the question here.",
                Solution = """
                    var cellarKey = new Key();
                    cellarKey.Name = "Iron Key";
                    var lookalike = new Key();
                    lookalike.Name = "Iron Key";

                    var gate = new Door();
                    var cellar = new Door();
                    cellar.RequiredKey = cellarKey;

                    var hero = new Hero();
                    hero.TryOpen(gate);

                    hero.Held = lookalike;
                    hero.TryOpen(cellar);

                    hero.Held = cellarKey;
                    hero.TryOpen(cellar);

                    class Key
                    {
                        public string Name = "";
                    }

                    class Door
                    {
                        public Key? RequiredKey;
                    }

                    class Hero
                    {
                        public Key? Held;

                        public void TryOpen(Door door)
                        {
                            if (door.RequiredKey is null)
                            {
                                Console.WriteLine("The door swings open.");
                            }
                            else if (Held == door.RequiredKey)
                            {
                                Console.WriteLine("The key turns.");
                            }
                            else
                            {
                                Console.WriteLine("Locked.");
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
                Id = "2.1.7.d1",
                Prompt = "This should print `Ayla carries a Short Sword`, but it crashes with **NullReferenceException: Object reference not set to an instance of an object.** The `Weapon` field never got a weapon (warning CS8618 hints at it).",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} carries a {hero.Weapon.Name}");

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon;
                    }

                    class Weapon
                    {
                        public string Name = "Short Sword";
                    }
                    """,
                ExpectedOutput = "Ayla carries a Short Sword",
                Hint = "A field of a class type starts as null unless you give it an object. Add an initialiser that makes one.",
                Solution = """
                    var hero = new Hero();
                    hero.Name = "Ayla";
                    Console.WriteLine($"{hero.Name} carries a {hero.Weapon.Name}");

                    class Hero
                    {
                        public string Name = "";
                        public Weapon Weapon = new Weapon();
                    }

                    class Weapon
                    {
                        public string Name = "Short Sword";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.7.d2",
                Prompt = "This should print `Template: 10 gold` and `Reward: 25 gold`, but both lines say 25. The reward was meant to start from the template's gold, not to be the template.",
                BrokenCode = """
                    var template = new Loot();
                    template.Gold = 10;

                    var reward = template;
                    reward.Gold += 15;

                    Console.WriteLine($"Template: {template.Gold} gold");
                    Console.WriteLine($"Reward: {reward.Gold} gold");

                    class Loot
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Template: 10 gold\nReward: 25 gold",
                Hint = "var reward = template; doesn't make a new Loot. Make one with new, and copy the gold across.",
                Solution = """
                    var template = new Loot();
                    template.Gold = 10;

                    var reward = new Loot();
                    reward.Gold = template.Gold + 15;

                    Console.WriteLine($"Template: {template.Gold} gold");
                    Console.WriteLine($"Reward: {reward.Gold} gold");

                    class Loot
                    {
                        public int Gold;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a variable of a class type hold?",
                null,
                ["A reference to an object", "The whole object", "A copy of the class", "The object's first field"],
                0,
                "The object lives elsewhere. The variable holds a way of finding it."),
            new QuizQuestion(
                "What happens when code reads a field through a null reference?",
                null,
                ["The program throws a NullReferenceException", "The field reads as 0", "A new object is made automatically", "The line is skipped"],
                0,
                "There's no object to read from, so the runtime throws. Check with is null first."),
            new QuizQuestion(
                "Two separately created monsters have identical fields. What is `a == b`?",
                null,
                ["False, because they're different objects", "True, because their fields match", "An error, because objects can't be compared", "It depends on the order of the fields"],
                0,
                "For classes, == asks whether both references point to the same object."),
            new QuizQuestion(
                "With nullable reference types on, what does `Monster?` mean?",
                null,
                ["The variable may hold null", "The variable holds a copy of a monster", "The monster is created later automatically", "The type isn't known yet"],
                0,
                "The ? says null is allowed, so the compiler makes sure you check before using it."),
            new QuizQuestion(
                "A method runs `target = new Monster();` on its parameter. What happens to the caller's variable?",
                null,
                ["Nothing; only the method's copy of the reference changes", "It now refers to the new monster", "It becomes null", "The program crashes"],
                0,
                "The method received a copy of the reference. Pointing that copy somewhere else doesn't move the caller's."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.7.c1", "What does `var b = a;` copy when a is a class?", "The reference. a and b now refer to the same object."),
            new RecapCard("2.1.7.c2", "What is null?", "A reference to no object. Using a member through it throws a NullReferenceException."),
            new RecapCard("2.1.7.c3", "How do you check for null?", "if (x is null) or if (x is not null). After the check, the compiler knows which case you're in."),
            new RecapCard("2.1.7.c4", "Monster vs Monster?", "With nullable reference types on, Monster promises never null and Monster? allows null. The compiler warns (CS8602) when you use a maybe-null value."),
            new RecapCard("2.1.7.c5", "What does == compare for two class objects?", "Whether they're the same object, not whether their fields match (unless the class changes ==, as string does)."),
        ],
    };

    private static LessonContent TargetTypedNew() => new()
    {
        LessonId = "2.1.8",
        Concept = """
            When C# already knows what type an object will be, you can leave the type's name out after `new`:

            ```
            Hero ayla = new();
            ```

            This is **target-typed new**, added in C# 9. The **target type** is the type of wherever the new object is going: here, the variable `ayla`, which is declared as `Hero`. The compiler reads the type from there and makes a `Hero`.

            **An analogy.** Hand a shopkeeper an empty quiver and say "fill it, please". Nobody asks "with what?", because the quiver already says arrows. `new()` works when the place the object is going already says what it should be.

            **Where it shines:**

            - **Fields.** `var` isn't allowed for fields, so without `new()` you write the type twice: `public Weapon Weapon = new Weapon();`. With it: `public Weapon Weapon = new();`.
            - **Assigning to something that already has a type**, such as a field: `hero.Weapon = new();` gives the hero a fresh weapon.
            - **Locals that a method returns**, where the type is declared on the left: `Monster monster = new();`.
            - **Collection expressions** with a known element type: `Monster[] pack = [new(), new(), new()];`.

            **Where it doesn't work.** Something has to supply the type. `var potion = new();` gives neither side a type, so the compiler reports **CS8754: There is no target type for 'new()'**. `var` takes its type from the right, `new()` takes its type from the left, and one of them has to actually say it.

            **Where it works but hurts.** `Equip(new());` compiles if `Equip` takes a `Weapon`, but a reader can't tell what's being made without looking `Equip` up. When the type isn't visible nearby, name it: `Equip(new Weapon());`.

            **Locals: pick a style.** For local variables, `var hero = new Hero();` and `Hero hero = new();` are equally clear, because each names the type once. Teams pick one and stick to it. These lessons use `var` for locals and `new()` for fields, which is a common professional choice.

            **It's still a constructor call.** The brackets in `new()` call the constructor, just as in `new Hero()`. When a constructor takes arguments (unit 2.3), they go in the brackets. For example, with `using System.Text;` at the top, `StringBuilder log = new("Day 1: ");` makes a builder that starts with that text.

            Nothing changes at run time. `Hero ayla = new();` and `var ayla = new Hero();` compile to exactly the same thing.
            """,
        UnderTheHood = """
            Target-typed new is purely a compiler convenience. When the compiler sees `new()`, it takes the target type from the surrounding code: the declared type of the variable or field, the type of the parameter it's passed to, or the element type of an array. It then binds the expression exactly as if you'd written `new Hero()`, choosing a constructor in the usual way, and emits the same `newobj` instruction. There's no difference in speed or behaviour.

            An expression like `new()` has no type of its own, which the compiler calls having no **natural type**. It only gets a type from where it's used. `var` works the opposite way: it needs the expression on the right to have a natural type. Put them together and neither can help the other, which is why `var x = new();` is CS8754.

            Overloads can also get in the way. If a method has two versions, one taking a `Weapon` and one taking an `Armour`, then `Equip(new())` doesn't tell the compiler which one you mean, so it reports an error rather than guessing.
            """,
        Examples =
        [
            new WorkedExample(
                "Fields without repeating yourself",
                """
                var hero = new Hero();
                hero.Name = "Ayla";
                hero.Weapon.Name = "Ashwood Bow";
                hero.Stats.Finesse = 7;

                Console.WriteLine($"{hero.Name}: {hero.Weapon.Name}, Finesse {hero.Stats.Finesse}");

                class Hero
                {
                    public string Name = "";
                    public Weapon Weapon = new();
                    public Stats Stats = new();
                }

                class Weapon
                {
                    public string Name = "Fists";
                }

                class Stats
                {
                    public int Might = 3;
                    public int Finesse = 3;
                }
                """,
                """
                - `public Weapon Weapon = new();` and `public Stats Stats = new();` read the type from the field's declaration, so every hero still gets a weapon and stats of their own.
                - Fields can't use `var`, so this is where target-typed new saves the most typing.
                - `hero.Stats.Finesse = 7;` reaches through the hero to its stats, exactly as it would with `new Stats()`.

                It prints `Ayla: Ashwood Bow, Finesse 7`. Try changing a field back to `new Weapon()`: the program behaves exactly the same.
                """),
            new WorkedExample(
                "Three ways to write the same thing",
                """
                Monster first = new Monster();
                var second = new Monster();
                Monster third = new();

                first.Name = "Wolf";
                second.Name = "Boar";
                third.Name = "Bat";

                Monster[] pack = [first, second, third];
                foreach (var monster in pack)
                {
                    Console.WriteLine(monster.Name);
                }

                class Monster
                {
                    public string Name = "";
                }
                """,
                """
                - `Monster first = new Monster();` names the type twice. It's correct, just wordy.
                - `var second = new Monster();` takes the type from the right.
                - `Monster third = new();` takes the type from the left.

                All three make an ordinary `Monster`, so the loop prints `Wolf`, `Boar` and `Bat`. Try adding `var fourth = new();` and read error CS8754: neither side says what to make.
                """),
            new WorkedExample(
                "new() in assignments and returns",
                """
                var hero = new Hero();
                Console.WriteLine(hero.Weapon.Name);

                hero.Weapon = new();
                hero.Weapon.Name = "Ember Blade";
                Console.WriteLine(hero.Weapon.Name);

                var reward = MakeReward();
                Console.WriteLine($"{reward.Name} ({reward.Damage} damage)");

                Weapon MakeReward()
                {
                    Weapon blade = new();
                    blade.Name = "Cinder Axe";
                    blade.Damage = 18;
                    return blade;
                }

                class Hero
                {
                    public Weapon Weapon = new();
                }

                class Weapon
                {
                    public string Name = "Rusty Dagger";
                    public int Damage = 4;
                }
                """,
                """
                - `hero.Weapon = new();` replaces the hero's weapon with a fresh one. The field's type, `Weapon`, is the target. The new weapon starts as a `Rusty Dagger` from its initialiser, and is then renamed.
                - Inside `MakeReward`, `Weapon blade = new();` makes the weapon the method will return.

                It prints `Rusty Dagger`, `Ember Blade`, then `Cinder Axe (18 damage)`. Try giving `Hero` a second field, `public Weapon Spare = new();`, and printing its name.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Potion potion = new();
                Console.WriteLine(potion.Heal);

                class Potion
                {
                    public int Heal = 25;
                }
                """,
                "What does this print?",
                ["25", "0", "An error, because new() needs a type name", "Potion"],
                0,
                "The variable's type, Potion, is the target, so new() makes an ordinary Potion with its usual starting values."),
            new PredictQuestion(
                """
                var potion = new();
                """,
                "What happens?",
                ["Error CS8754: there is no target type for new()", "It makes an object of type object", "It makes a Potion", "potion is set to null"],
                0,
                "var needs the right side to say the type, and new() needs the left side to say it. Neither does."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Pet = new();
                Console.WriteLine(hero.Pet.Sound);

                class Hero
                {
                    public Pet Pet = new();
                }

                class Pet
                {
                    public string Sound = "Chirp";
                }
                """,
                "What does this print?",
                ["Chirp", "An empty line", "An error, because Pet already has a value", "Pet"],
                0,
                "hero.Pet = new(); gives the hero a fresh Pet, whose Sound starts as Chirp. Replacing a field's object is allowed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Shorter fields",
                Prompt = "Shorten both field declarations with target-typed new, so neither repeats its type. The output stays `Short Sword, Padded Coat`.",
                StarterCode = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Weapon.Name}, {hero.Armour.Name}");

                    class Hero
                    {
                        public Weapon Weapon = new Weapon();
                        public Armour Armour = new Armour();
                    }

                    class Weapon
                    {
                        public string Name = "Short Sword";
                    }

                    class Armour
                    {
                        public string Name = "Padded Coat";
                    }
                    """,
                ExpectedOutput = "Short Sword, Padded Coat",
                MustContain = ["Weapon Weapon = new();", "Armour Armour = new();"],
                MustNotContain = ["new Weapon()", "new Armour()"],
                Hint = "The field's type is already on the left, so the right side only needs new().",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"{hero.Weapon.Name}, {hero.Armour.Name}");

                    class Hero
                    {
                        public Weapon Weapon = new();
                        public Armour Armour = new();
                    }

                    class Weapon
                    {
                        public string Name = "Short Sword";
                    }

                    class Armour
                    {
                        public string Name = "Padded Coat";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Type on the left",
                Prompt = "Rewrite the three declarations so each names `Monster` on the left and uses `new()` on the right, like `Monster wolf = new();`.",
                StarterCode = """
                    var wolf = new Monster();
                    var bat = new Monster();
                    var boar = new Monster();
                    wolf.Name = "Grey Wolf";
                    bat.Name = "Cave Bat";
                    boar.Name = "Tusked Boar";
                    Console.WriteLine($"{wolf.Name}, {bat.Name}, {boar.Name}");

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Grey Wolf, Cave Bat, Tusked Boar",
                MustContain = ["Monster wolf = new();", "Monster bat = new();", "Monster boar = new();"],
                MustNotContain = ["new Monster()"],
                Hint = "Swap var for Monster, and new Monster() for new().",
                Solution = """
                    Monster wolf = new();
                    Monster bat = new();
                    Monster boar = new();
                    wolf.Name = "Grey Wolf";
                    bat.Name = "Cave Bat";
                    boar.Name = "Tusked Boar";
                    Console.WriteLine($"{wolf.Name}, {bat.Name}, {boar.Name}");

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A fresh weapon",
                Prompt = "Ayla's weapon has worn out: its `Durability` is 0. Replace it with a brand-new weapon using `hero.Weapon = new();`, so the program prints `Durability: 40`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Weapon.Durability = 0;

                    // Replace the worn-out weapon here.

                    Console.WriteLine($"Durability: {hero.Weapon.Durability}");

                    class Hero
                    {
                        public Weapon Weapon = new();
                    }

                    class Weapon
                    {
                        public int Durability = 40;
                    }
                    """,
                ExpectedOutput = "Durability: 40",
                MustContain = ["hero.Weapon = new();"],
                MustNotContain = ["hero.Weapon.Durability = 4"],
                Hint = "Assigning new() to hero.Weapon makes a new Weapon, because that's the field's type. A new weapon starts with full durability.",
                Solution = """
                    var hero = new Hero();
                    hero.Weapon.Durability = 0;

                    hero.Weapon = new();

                    Console.WriteLine($"Durability: {hero.Weapon.Durability}");

                    class Hero
                    {
                        public Weapon Weapon = new();
                    }

                    class Weapon
                    {
                        public int Durability = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Spawn with new()",
                Prompt = "Finish `Spawn`: make the monster with `Monster monster = new();`, set its name and health from the parameters, and return it. The program should print `Grey Wolf: 40 HP` and `Cave Bat: 12 HP`.",
                StarterCode = """
                    var wolf = Spawn("Grey Wolf", 40);
                    var bat = Spawn("Cave Bat", 12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                    Console.WriteLine($"{bat.Name}: {bat.Health} HP");

                    Monster Spawn(string name, int health)
                    {
                        // Make, fill in and return the monster.
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Grey Wolf: 40 HP\nCave Bat: 12 HP",
                MustContain = ["Monster monster = new();"],
                Hint = "Three steps: make it, copy name and health into its fields, then return monster;.",
                Solution = """
                    var wolf = Spawn("Grey Wolf", 40);
                    var bat = Spawn("Cave Bat", 12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                    Console.WriteLine($"{bat.Name}: {bat.Health} HP");

                    Monster Spawn(string name, int health)
                    {
                        Monster monster = new();
                        monster.Name = name;
                        monster.Health = health;
                        return monster;
                    }

                    class Monster
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A pack in one line",
                Prompt = "Make `pack` an array of three new monsters in one line, using a collection expression with `new()` for each element. Then name them `Rat 1`, `Rat 2` and `Rat 3` in a loop. The printing is already written.",
                StarterCode = """
                    // Make the pack and name the rats here.

                    foreach (var rat in pack)
                    {
                        Console.WriteLine(rat.Name);
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Rat 1\nRat 2\nRat 3",
                MustContain = ["[new(), new(), new()]"],
                MustNotContain = ["\"Rat 1"],
                Hint = "Monster[] pack = [new(), new(), new()]; gives each new() the array's element type. Then a for loop can set pack[i].Name with $\"Rat {i + 1}\".",
                Solution = """
                    Monster[] pack = [new(), new(), new()];
                    for (var i = 0; i < pack.Length; i++)
                    {
                        pack[i].Name = $"Rat {i + 1}";
                    }

                    foreach (var rat in pack)
                    {
                        Console.WriteLine(rat.Name);
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Say what you're making",
                Prompt = "`Equip(new());` compiles, but nobody reading it can tell what's being equipped. Name the type in the call, so it reads `Equip(new Shield());`.",
                StarterCode = """
                    Equip(new());

                    void Equip(Shield shield)
                    {
                        Console.WriteLine($"Equipped: {shield.Name} (block {shield.Block})");
                    }

                    class Shield
                    {
                        public string Name = "Oak Shield";
                        public int Block = 6;
                    }
                    """,
                ExpectedOutput = "Equipped: Oak Shield (block 6)",
                MustContain = ["Equip(new Shield());"],
                MustNotContain = ["Equip(new());"],
                Hint = "Put the class name between new and the brackets.",
                Solution = """
                    Equip(new Shield());

                    void Equip(Shield shield)
                    {
                        Console.WriteLine($"Equipped: {shield.Name} (block {shield.Block})");
                    }

                    class Shield
                    {
                        public string Name = "Oak Shield";
                        public int Block = 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not on a field",
                Prompt = "Fields can't use `var`, so this class doesn't compile. Declare the field with its type instead, keeping the name `Lantern` and using target-typed new for its starting value.",
                StarterCode = """
                    var camp = new Camp();
                    Console.WriteLine($"The camp lantern holds {camp.Lantern.Oil} oil.");

                    class Camp
                    {
                        public var Lantern = new Lantern();
                    }

                    class Lantern
                    {
                        public int Oil = 10;
                    }
                    """,
                ExpectedOutput = "The camp lantern holds 10 oil.",
                MustContain = ["Lantern Lantern = new();"],
                Hint = "Replace var with the field's type, Lantern. Then the right side only needs new().",
                Solution = """
                    var camp = new Camp();
                    Console.WriteLine($"The camp lantern holds {camp.Lantern.Oil} oil.");

                    class Camp
                    {
                        public Lantern Lantern = new();
                    }

                    class Lantern
                    {
                        public int Oil = 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A starter kit",
                Prompt = "Write four classes. `Weapon`, `Armour` and `Potion` each have a public `Name` that starts as `Oak Staff`, `Padded Coat` and `Minor Healing Potion`. `Kit` has a field of each, all made with `new()`, and a method `Describe()` that returns `Weapon: Oak Staff, Armour: Padded Coat, Potion: Minor Healing Potion`. Then write a local function `Kit MakeKit(string weaponName)` that makes a kit with `Kit kit = new();`, renames its weapon, and returns it. Print `MakeKit(\"Oak Staff\").Describe()`, then `MakeKit(\"Iron Axe\").Describe()`.",
                StarterCode = """
                    // Print two kits here.

                    // Write MakeKit here.

                    // Write Kit, Weapon, Armour and Potion below.
                    """,
                ExpectedOutput = "Weapon: Oak Staff, Armour: Padded Coat, Potion: Minor Healing Potion\nWeapon: Iron Axe, Armour: Padded Coat, Potion: Minor Healing Potion",
                MustContain = ["Kit kit = new();", "Weapon Weapon = new();", "Armour Armour = new();", "Potion Potion = new();"],
                MustNotContain = ["new Weapon()", "new Kit()"],
                Hint = "Kit's fields follow the lesson's pattern: public Weapon Weapon = new(); and so on. Inside Describe, Weapon.Name is the kit's own weapon's name.",
                Solution = """
                    Console.WriteLine(MakeKit("Oak Staff").Describe());
                    Console.WriteLine(MakeKit("Iron Axe").Describe());

                    Kit MakeKit(string weaponName)
                    {
                        Kit kit = new();
                        kit.Weapon.Name = weaponName;
                        return kit;
                    }

                    class Kit
                    {
                        public Weapon Weapon = new();
                        public Armour Armour = new();
                        public Potion Potion = new();

                        public string Describe() => $"Weapon: {Weapon.Name}, Armour: {Armour.Name}, Potion: {Potion.Name}";
                    }

                    class Weapon
                    {
                        public string Name = "Oak Staff";
                    }

                    class Armour
                    {
                        public string Name = "Padded Coat";
                    }

                    class Potion
                    {
                        public string Name = "Minor Healing Potion";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.8.d1",
                Prompt = "This should print `Oil: 10`. The compiler says **CS8754: There is no target type for 'new()'**.",
                BrokenCode = """
                    var lantern = new();
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern
                    {
                        public int Oil = 10;
                    }
                    """,
                ExpectedOutput = "Oil: 10",
                Hint = "var needs the right side to say the type, and new() needs the left side to say it. Name Lantern on one side.",
                Solution = """
                    Lantern lantern = new();
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern
                    {
                        public int Oil = 10;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.8.d2",
                Prompt = "This should print `Ember Blade`, but it prints `Fists`. There's no error: the weapon is named, and then replaced.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Weapon.Name = "Ember Blade";
                    hero.Weapon = new();
                    Console.WriteLine(hero.Weapon.Name);

                    class Hero
                    {
                        public Weapon Weapon = new();
                    }

                    class Weapon
                    {
                        public string Name = "Fists";
                    }
                    """,
                ExpectedOutput = "Ember Blade",
                Hint = "hero.Weapon = new(); throws the named weapon away and gives the hero a fresh one. Give the hero the new weapon first, then name it.",
                Solution = """
                    var hero = new Hero();
                    hero.Weapon = new();
                    hero.Weapon.Name = "Ember Blade";
                    Console.WriteLine(hero.Weapon.Name);

                    class Hero
                    {
                        public Weapon Weapon = new();
                    }

                    class Weapon
                    {
                        public string Name = "Fists";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `Hero hero = new();` create?",
                null,
                ["A new Hero, because the variable's type is Hero", "A new object of type object", "Nothing; new() gives null", "An error: new always needs a type name"],
                0,
                "The variable's declared type is the target, so the compiler makes a Hero."),
            new QuizQuestion(
                "Why can't you write `var hero = new();`?",
                null,
                ["Neither side says what type to make", "var only works with numbers", "new() only works in fields", "Hero has no constructor"],
                0,
                "var needs a type from the right, and new() needs one from the left. That's CS8754."),
            new QuizQuestion(
                "Where does target-typed new help most?",
                null,
                ["Field declarations, where var isn't allowed", "Every method argument", "Inside interpolated strings", "Only with arrays"],
                0,
                "Without it, a field like public Weapon Weapon = new Weapon(); says the type twice."),
            new QuizQuestion(
                "Is `Hero h = new();` any different at run time from `var h = new Hero();`?",
                null,
                ["No, the compiler produces the same code", "Yes, new() is slower", "Yes, new() skips the field initialisers", "Yes, new() makes one object shared by everyone"],
                0,
                "Target-typed new is only a shorter way to write the same thing. The compiled program is identical."),
            new QuizQuestion(
                "Which use of new() is hardest to read?",
                null,
                ["Equip(new());", "public Weapon Weapon = new();", "Hero hero = new();", "hero.Weapon = new();"],
                0,
                "In the others the type is right there. In Equip(new()) you'd have to look Equip up to know what's being made."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.8.c1", "What is target-typed new?", "new() with the type left out, taken from where the value is going: Hero hero = new();"),
            new RecapCard("2.1.8.c2", "When can't you use new()?", "When nothing supplies a target type, as in var x = new(); (CS8754)."),
            new RecapCard("2.1.8.c3", "Where does new() read best?", "Fields (public Weapon Weapon = new();), and assignments or declarations where the type is right there."),
            new RecapCard("2.1.8.c4", "var vs new()", "var takes the type from the right; new() takes it from the left. Use one or the other, never both."),
        ],
    };

    private static LessonContent ObjectsInMemory() => new()
    {
        LessonId = "2.1.9",
        Concept = """
            Every object has to live somewhere in memory. .NET uses two main areas, the **stack** and the **heap**, and knowing which holds what explains everything you've seen about references.

            **The stack** holds method calls. Each time a method is called, it gets a **stack frame**: a small block holding its parameters and local variables. When the method returns, its frame is thrown away, all at once. You met the call stack in unit 1.14, along with what happens when it grows too deep.

            **The heap**, or **managed heap**, holds objects. Everything made with `new`, from heroes to arrays, lives there, and so do strings. An object on the heap doesn't belong to the method that created it. It stays for as long as something still refers to it.

            **An analogy.** The stack is the notepad on your desk: each task gets a fresh page of notes, and you tear the page off when the task is done. The heap is the warehouse out back. A note on your desk can say "crate 214", but the crate itself is in the warehouse, and it stays there after you tear the note off, as long as someone else still has its number.

            **What happens on `var ayla = new Hero();`:**

            - The local variable `ayla` is a slot in the current stack frame.
            - `new` creates the hero on the heap.
            - The slot `ayla` holds a reference to that hero.

            **Value types and reference types.** Types like `int`, `double`, `bool`, `char` and enums are **value types**: a variable of one holds the value itself, and copying it copies the value. Classes, strings and arrays are **reference types**: a variable holds a reference, and copying it copies the reference. That's the difference between `var copy = gold;` (two separate numbers) and `var copy = hero;` (one hero, two names). Unit 2.9 shows how to make value types of your own, called structs.

            **A common myth.** "Value types live on the stack" is only half true. A value lives wherever its variable lives. An `int` local is in a stack frame, but the `int` field `Gold` inside a hero is on the heap, inside the hero. Locals captured by lambdas (unit 3.6) or used across an `await` (unit 8.2) can end up on the heap too.

            **The garbage collector.** You never delete objects. When nothing can reach an object any more, it's **unreachable**, and the **garbage collector** (the **GC**) reclaims its memory automatically. Setting a variable to `null`, or pointing it at a different object, can leave the old object unreachable.

            **What this means for your code:**

            - An object outlives the method that made it, as long as the method hands back a reference.
            - A method that receives an object can change it, because both sides share one object on the heap.
            - Reassigning a parameter only changes the method's own copy of the reference, in its own stack frame.
            """,
        UnderTheHood = """
            A stack frame is cheap because the stack only ever grows and shrinks at one end. Calling a method moves the stack pointer to make room for its frame, and returning moves it back. Nothing is cleaned up one variable at a time. In practice the JIT compiler keeps many locals in CPU registers rather than in memory at all, so treat "on the stack" as the model, not a promise about exact addresses.

            Heap objects carry a small hidden header, including a pointer to their type, so the runtime always knows what each object is. That's how `GetType()` works, and how the garbage collector knows where each object's references are.

            The garbage collector **traces**. It starts from the **roots**: references in the local variables of methods that are still running, static fields (unit 2.5), and a few others the runtime keeps. It follows every reference from those, then every reference from what it found, marking everything reachable. Anything left unmarked is garbage, and its memory can be reused.

            It's also **generational**. New objects start in the youngest generation, which is collected often, because most objects die young: a string built for one message is garbage a moment later. Objects that survive are promoted to older generations, which are checked less often. When the GC frees space it can move surviving objects together, updating every reference to them. That's why safe C# never shows you raw addresses: they can change.

            Unit 13.2 goes much deeper: generations, pauses, and how to find memory leaks.
            """,
        Examples =
        [
            new WorkedExample(
                "Objects outlive the method that made them",
                """
                var wolf = Spawn("Grey Wolf", 40);
                var bear = Spawn("Cave Bear", 90);
                Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");
                Console.WriteLine($"{bear.Name}: {bear.Health} HP");

                Monster Spawn(string name, int health)
                {
                    var monster = new Monster();
                    monster.Name = name;
                    monster.Health = health;
                    return monster;
                }

                class Monster
                {
                    public string Name = "";
                    public int Health;
                }
                """,
                """
                - Each call to `Spawn` gets its own stack frame, holding `name`, `health` and the local `monster`.
                - `new Monster()` makes the monster on the heap, and `return monster;` hands its reference back.
                - When `Spawn` returns, its frame and the local `monster` are gone, but the monster object isn't, because `wolf` (or `bear`) now refers to it.

                It prints `Grey Wolf: 40 HP` and `Cave Bear: 90 HP`. Two calls made two frames, one after the other, and two separate objects that are still alive.
                """),
            new WorkedExample(
                "Values copy, references share",
                """
                var gold = 10;
                var savedGold = gold;
                savedGold += 5;
                Console.WriteLine($"gold {gold}, savedGold {savedGold}");

                var purse = new Purse();
                purse.Gold = 10;
                var samePurse = purse;
                samePurse.Gold += 5;
                Console.WriteLine($"purse {purse.Gold}, samePurse {samePurse.Gold}");

                class Purse
                {
                    public int Gold;
                }
                """,
                """
                - `gold` is an `int`, a value type. `var savedGold = gold;` copies the number 10 into a second variable, so adding to `savedGold` leaves `gold` alone.
                - `purse` refers to a `Purse` on the heap. `var samePurse = purse;` copies the reference, so both names reach the same purse.

                It prints `gold 10, savedGold 15`, then `purse 15, samePurse 15`. The purse's `Gold` is an `int` too, but it lives inside the purse on the heap, so everything that refers to the purse sees the same number.
                """),
            new WorkedExample(
                "When an object becomes unreachable",
                """
                var hero = new Hero();
                hero.Weapon.Name = "Rusty Sword";

                var oldWeapon = hero.Weapon;
                hero.Weapon = new Weapon();
                hero.Weapon.Name = "Ember Blade";

                Console.WriteLine($"Equipped: {hero.Weapon.Name}");
                Console.WriteLine($"Still held by oldWeapon: {oldWeapon.Name}");

                oldWeapon = null;
                Console.WriteLine("Nothing refers to the Rusty Sword now.");

                class Hero
                {
                    public Weapon Weapon = new();
                }

                class Weapon
                {
                    public string Name = "Fists";
                }
                """,
                """
                - At first the hero's weapon is named `Rusty Sword`, and `oldWeapon` keeps a second reference to it.
                - `hero.Weapon = new Weapon();` points the hero at a different weapon. The sword still exists, because `oldWeapon` refers to it.
                - `oldWeapon = null;` drops the last reference. Nothing can reach the sword any more, so the garbage collector is free to reclaim it whenever it next runs.

                It prints `Equipped: Ember Blade`, `Still held by oldWeapon: Rusty Sword`, then the last line. You can't see the collector run, and you don't need to: it works in the background, and your code never frees memory by hand.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var level = 3;
                var copy = level;
                copy++;

                var hero = new Hero();
                var same = hero;
                same.Level++;

                Console.WriteLine($"{level} {hero.Level}");

                class Hero
                {
                    public int Level = 3;
                }
                """,
                "What does this print?",
                ["3 4", "4 4", "3 3", "4 3"],
                0,
                "copy is a separate int, so level stays 3. same and hero are one hero, so its Level becomes 4."),
            new PredictQuestion(
                """
                Console.WriteLine(MakeHero().Name);

                Hero MakeHero()
                {
                    var hero = new Hero();
                    hero.Name = "Wren";
                    return hero;
                }

                class Hero
                {
                    public string Name = "";
                }
                """,
                "MakeHero's stack frame is gone by the time .Name is read. What happens?",
                ["It prints Wren", "It crashes, because the hero was destroyed with the frame", "It prints an empty line", "Error CS0165: hero is out of scope"],
                0,
                "Only the local variable lived in the frame. The hero lives on the heap, and the returned reference still reaches it."),
            new PredictQuestion(
                """
                int[] scores = [1, 2, 3];
                var other = scores;
                other[0] = 99;
                Console.WriteLine(scores[0]);
                """,
                "What does this print?",
                ["99", "1", "0", "An error, because arrays can't be copied"],
                0,
                "Arrays are reference types, so other is a second name for the same array on the heap."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Hand it back",
                Prompt = "`Brew` makes a potion and then throws it away. Make it return the potion, as `Potion Brew(int heal)`, so the program prints `Brewed a potion that heals 40`.",
                StarterCode = """
                    var brewed = Brew(40);
                    Console.WriteLine($"Brewed a potion that heals {brewed.Heal}");

                    void Brew(int heal)
                    {
                        var potion = new Potion();
                        potion.Heal = heal;
                    }

                    class Potion
                    {
                        public int Heal;
                    }
                    """,
                ExpectedOutput = "Brewed a potion that heals 40",
                MustContain = ["Potion Brew(int heal)", "return potion;"],
                Hint = "Change void to Potion, and end the method with return potion;. The local disappears, but the potion lives on the heap.",
                Solution = """
                    var brewed = Brew(40);
                    Console.WriteLine($"Brewed a potion that heals {brewed.Heal}");

                    Potion Brew(int heal)
                    {
                        var potion = new Potion();
                        potion.Heal = heal;
                        return potion;
                    }

                    class Potion
                    {
                        public int Heal;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Copy the number",
                Prompt = "Before shopping, save the hero's gold in a local `int` called `startingGold`. An `int` is a value type, so it keeps its own copy when the hero spends 12, and the program prints `Started with 30, now 18`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Gold = 30;

                    // Save the starting gold here.

                    hero.Gold -= 12;
                    Console.WriteLine($"Started with {startingGold}, now {hero.Gold}");

                    class Hero
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Started with 30, now 18",
                MustContain = ["startingGold = hero.Gold"],
                Hint = "Declare the local and copy the field into it before the gold is spent.",
                Solution = """
                    var hero = new Hero();
                    hero.Gold = 30;

                    var startingGold = hero.Gold;

                    hero.Gold -= 12;
                    Console.WriteLine($"Started with {startingGold}, now {hero.Gold}");

                    class Hero
                    {
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e3",
                Tier = ExerciseTier.Core,
                Title = "How many objects?",
                Prompt = """
                    How many `Hero` objects are on the heap after this code runs? Print the number.

                    ```
                    var a = new Hero();
                    var b = a;
                    var c = new Hero();
                    var d = c;
                    var e = b;
                    ```
                    """,
                StarterCode = "// Print how many Hero objects the code in the prompt creates.\n",
                ExpectedOutput = "2",
                Hint = "Count the times new runs. Every other line only copies a reference.",
                Solution = "Console.WriteLine(2);",
            },
            new Exercise
            {
                Id = "2.1.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Heal the whole party",
                Prompt = "`party` holds references to the same companion objects as `wren` and `odo`. Heal every companion in `party` by `15` with a `foreach` loop. The two lines read through `wren` and `odo`, and should print `Wren: 45 HP` and `Odo: 35 HP`.",
                StarterCode = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    wren.Health = 30;

                    var odo = new Companion();
                    odo.Name = "Odo";
                    odo.Health = 20;

                    Companion[] party = [wren, odo];

                    // Heal everyone in the party here.

                    Console.WriteLine($"{wren.Name}: {wren.Health} HP");
                    Console.WriteLine($"{odo.Name}: {odo.Health} HP");

                    class Companion
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Wren: 45 HP\nOdo: 35 HP",
                MustContain = ["foreach"],
                MustNotContain = ["wren.Health +=", "odo.Health +="],
                Hint = "foreach (var companion in party) gives you each companion in turn. Changing companion.Health changes the object that wren or odo refers to.",
                Solution = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    wren.Health = 30;

                    var odo = new Companion();
                    odo.Name = "Odo";
                    odo.Health = 20;

                    Companion[] party = [wren, odo];

                    foreach (var companion in party)
                    {
                        companion.Health += 15;
                    }

                    Console.WriteLine($"{wren.Name}: {wren.Health} HP");
                    Console.WriteLine($"{odo.Name}: {odo.Health} HP");

                    class Companion
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Swap their gold",
                Prompt = "Write a local function `void SwapGold(Hero first, Hero second)` that swaps the two heroes' `Gold`. It receives references, so the swap shows up in the caller, and the program prints `Ayla: 40, Borin: 15`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Gold = 40;

                    SwapGold(ayla, borin);
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold}, {borin.Name}: {borin.Gold}");

                    // Write SwapGold here.

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 40, Borin: 15",
                MustContain = ["void SwapGold(Hero first, Hero second)"],
                Hint = "Hold first.Gold in a local int, copy second.Gold into first.Gold, then put the held value into second.Gold.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Gold = 15;

                    var borin = new Hero();
                    borin.Name = "Borin";
                    borin.Gold = 40;

                    SwapGold(ayla, borin);
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold}, {borin.Name}: {borin.Gold}");

                    void SwapGold(Hero first, Hero second)
                    {
                        var held = first.Gold;
                        first.Gold = second.Gold;
                        second.Gold = held;
                    }

                    class Hero
                    {
                        public string Name = "";
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "An echo, not an alias",
                Prompt = "Write a local function `Hero Echo(Hero original)` that makes a new hero named after the original plus ` (echo)`, with half the original's health, and returns it. Because the echo is a separate object, the program prints `Ayla: 120 HP` and `Ayla (echo): 60 HP`.",
                StarterCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;

                    var echo = Echo(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");
                    Console.WriteLine($"{echo.Name}: {echo.Health} HP");

                    // Write Echo here.

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Ayla: 120 HP\nAyla (echo): 60 HP",
                MustContain = ["Hero Echo(Hero original)"],
                MustNotContain = ["original.Name +=", "original.Health ="],
                Hint = "Make the new hero with new, fill its fields from original (original.Health / 2 halves it), and return it. Don't change the original.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 120;

                    var echo = Echo(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} HP");
                    Console.WriteLine($"{echo.Name}: {echo.Health} HP");

                    Hero Echo(Hero original)
                    {
                        var copy = new Hero();
                        copy.Name = original.Name + " (echo)";
                        copy.Health = original.Health / 2;
                        return copy;
                    }

                    class Hero
                    {
                        public string Name = "";
                        public int Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sell the ring",
                Prompt = "Sell the ring by emptying its slot: set `bag[1]` to `null`. Then print every slot: the item's name, or `(empty)` for a null slot. The ring object still exists while `ring` refers to it, but the bag no longer does.",
                StarterCode = """
                    var sword = new Item();
                    sword.Name = "Iron Sword";
                    var ring = new Item();
                    ring.Name = "Copper Ring";
                    var bread = new Item();
                    bread.Name = "Bread";

                    Item?[] bag = [sword, ring, bread];

                    // Empty the ring's slot, then print every slot.

                    class Item
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Iron Sword\n(empty)\nBread",
                MustContain = ["bag[1] = null;"],
                MustNotContain = ["\"Bread\");"],
                Hint = "After bag[1] = null;, loop with foreach and check each slot with is null before reading its Name.",
                Solution = """
                    var sword = new Item();
                    sword.Name = "Iron Sword";
                    var ring = new Item();
                    ring.Name = "Copper Ring";
                    var bread = new Item();
                    bread.Name = "Bread";

                    Item?[] bag = [sword, ring, bread];

                    bag[1] = null;
                    foreach (var item in bag)
                    {
                        if (item is null)
                        {
                            Console.WriteLine("(empty)");
                        }
                        else
                        {
                            Console.WriteLine(item.Name);
                        }
                    }

                    class Item
                    {
                        public string Name = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Loot that moves",
                Prompt = "Write `public void TakeFrom(Chest chest)` in `Hero`. If the chest is empty (its `Content` is null), it prints `Nothing left in the chest.` and changes nothing. Otherwise it moves the chest's item into the hero's `Hand` and leaves the chest empty. Nothing is copied: the hero ends up holding the very same object, so renaming `blade` afterwards shows in the hero's hand. The program should print `Nothing left in the chest.`, `Chest: empty`, `Ayla holds: Ember Blade +1` and `True`.",
                StarterCode = """
                    var blade = new Item();
                    blade.Name = "Ember Blade";

                    var chest = new Chest();
                    chest.Content = blade;

                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.TakeFrom(chest);
                    blade.Name += " +1";
                    ayla.TakeFrom(chest);

                    if (chest.Content is null)
                    {
                        Console.WriteLine("Chest: empty");
                    }

                    if (ayla.Hand is not null)
                    {
                        Console.WriteLine($"{ayla.Name} holds: {ayla.Hand.Name}");
                    }

                    Console.WriteLine(ayla.Hand == blade);

                    class Item
                    {
                        public string Name = "";
                    }

                    class Chest
                    {
                        public Item? Content;
                    }

                    class Hero
                    {
                        public string Name = "";
                        public Item? Hand;

                        // Write TakeFrom here.
                    }
                    """,
                ExpectedOutput = "Nothing left in the chest.\nChest: empty\nAyla holds: Ember Blade +1\nTrue",
                MustContain = ["void TakeFrom(Chest chest)"],
                Hint = "Check chest.Content is null first, print the message and return. Otherwise copy the reference into Hand, then set chest.Content to null.",
                Solution = """
                    var blade = new Item();
                    blade.Name = "Ember Blade";

                    var chest = new Chest();
                    chest.Content = blade;

                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.TakeFrom(chest);
                    blade.Name += " +1";
                    ayla.TakeFrom(chest);

                    if (chest.Content is null)
                    {
                        Console.WriteLine("Chest: empty");
                    }

                    if (ayla.Hand is not null)
                    {
                        Console.WriteLine($"{ayla.Name} holds: {ayla.Hand.Name}");
                    }

                    Console.WriteLine(ayla.Hand == blade);

                    class Item
                    {
                        public string Name = "";
                    }

                    class Chest
                    {
                        public Item? Content;
                    }

                    class Hero
                    {
                        public string Name = "";
                        public Item? Hand;

                        public void TakeFrom(Chest chest)
                        {
                            if (chest.Content is null)
                            {
                                Console.WriteLine("Nothing left in the chest.");
                                return;
                            }

                            Hand = chest.Content;
                            chest.Content = null;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.9.d1",
                Prompt = "This should print `The Hollow King rises.`, but it crashes with **NullReferenceException: Object reference not set to an instance of an object.** `Summon` makes the boss, but only its own parameter ever refers to it.",
                BrokenCode = """
                    Monster? boss = null;
                    Summon(boss);
                    Console.WriteLine($"{boss.Name} rises.");

                    void Summon(Monster? target)
                    {
                        target = new Monster();
                        target.Name = "The Hollow King";
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "The Hollow King rises.",
                Hint = "Assigning to a parameter only changes the method's own copy of the reference. Make Summon return the new monster, and store what it returns.",
                Solution = """
                    var boss = Summon();
                    Console.WriteLine($"{boss.Name} rises.");

                    Monster Summon()
                    {
                        var monster = new Monster();
                        monster.Name = "The Hollow King";
                        return monster;
                    }

                    class Monster
                    {
                        public string Name = "";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.9.d2",
                Prompt = "This should print `Healed for 25`, but it prints `Healed for 0`. There's no error: `before` was meant to remember the old health, not the hero.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health = 40;

                    var before = hero;
                    hero.Health += 25;

                    Console.WriteLine($"Healed for {hero.Health - before.Health}");

                    class Hero
                    {
                        public int Health;
                    }
                    """,
                ExpectedOutput = "Healed for 25",
                Hint = "Copying hero copies a reference to the same hero. Copy the int instead: an int variable keeps its own value.",
                Solution = """
                    var hero = new Hero();
                    hero.Health = 40;

                    var healthBefore = hero.Health;
                    hero.Health += 25;

                    Console.WriteLine($"Healed for {hero.Health - healthBefore}");

                    class Hero
                    {
                        public int Health;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where do objects created with new live?",
                null,
                ["On the heap", "On the stack", "Inside the variable", "Inside the class declaration"],
                0,
                "new always creates the object on the managed heap. Variables hold references to it."),
            new QuizQuestion(
                "What happens to a method's local variables when it returns?",
                null,
                ["Its stack frame is thrown away, so they're gone", "They move to the heap", "They keep their values for the next call", "The garbage collector waits a minute, then removes them"],
                0,
                "A frame lasts exactly as long as its method call. Objects those locals referred to can live on, if something else still refers to them."),
            new QuizQuestion(
                "When can the garbage collector reclaim an object?",
                null,
                ["When nothing can reach it any more", "As soon as the method that created it returns", "When you call Delete on it", "After a fixed amount of time"],
                0,
                "The GC traces references from the roots. Anything it can't reach is garbage."),
            new QuizQuestion(
                "A Purse object has an int field, Gold. Where is that int stored?",
                null,
                ["On the heap, inside the Purse object", "On the stack, because int is a value type", "In its own stack frame", "Nowhere until it's read"],
                0,
                "A value lives wherever its variable lives. A field is part of its object, and the object is on the heap."),
            new QuizQuestion(
                "Which of these is a reference type?",
                null,
                ["string", "int", "bool", "double"],
                0,
                "Strings are objects on the heap. int, bool and double are value types."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.9.c1", "What is the stack?", "Memory for method calls: each call's frame holds its parameters and locals, and is thrown away when the method returns."),
            new RecapCard("2.1.9.c2", "What is the heap?", "Memory for objects made with new. They live as long as something refers to them, then the garbage collector reclaims them."),
            new RecapCard("2.1.9.c3", "Value type vs reference type variable", "A value type variable holds the value itself (int, bool). A reference type variable holds a reference to an object (classes, strings, arrays)."),
            new RecapCard("2.1.9.c4", "Do value types always live on the stack?", "No. A value lives wherever its variable lives: an int field inside an object is on the heap with the object."),
        ],
    };
}
