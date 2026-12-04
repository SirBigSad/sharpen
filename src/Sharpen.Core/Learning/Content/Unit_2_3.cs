namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.3, Constructors: how objects are born ready to use, and how they're taken apart again.</summary>
internal static class Unit_2_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        Constructors(),
        OverloadedConstructors(),
        ChainingWithThis(),
        PrimaryConstructors(),
        ObjectInitializers(),
        StaticConstructors(),
        DeconstructMethods(),
        ChoosingHowObjectsGetCreated(),
    ];

    private static LessonContent Constructors() => new()
    {
        LessonId = "2.3.1",
        Concept = """
            A **constructor** is a special method that runs when `new` creates an object. Its job is to give the object everything it needs to be ready to use, in one step.

            Without one, you create an object and then set its properties one by one:

            ```
            var hero = new Hero();
            hero.Name = "Ayla";
            hero.Level = 3;
            ```

            That works until someone forgets a line. Then there's a hero with no name wandering the world. A constructor makes the must-have values part of creating the object, so they can't be forgotten:

            ```
            var hero = new Hero("Ayla", 3);
            ```

            **An everyday analogy.** Think of the character-creation screen at the start of an RPG. The game won't let you into the world until you've chosen a name. The constructor is that screen: no hero leaves it half-made.

            **Writing one.** A constructor looks like a method with two differences: its name is exactly the class name, and it has **no return type**, not even `void`.

            ```
            class Hero
            {
                public string Name { get; }
                public int Level { get; }

                public Hero(string name, int level)
                {
                    Name = name;
                    Level = level;
                }
            }
            ```

            **The rules:**

            - `new Hero("Ayla", 3)` passes the arguments to the constructor's parameters, runs its body, then hands you the finished object.
            - It runs **once per object**, when the object is created. You can't call it again on an object that already exists.
            - Parameters are camelCase (`name`) and properties PascalCase (`Name`), so `Name = name;` reads clearly. If they ever share a name, `this.` means the member (lesson 2.1.6).
            - A get-only property like `Name { get; }` can be set in a constructor, and nowhere else after creation. That's how you make values that stay fixed for the object's whole life.
            - If you write **no** constructor, C# gives the class the hidden parameterless constructor you met in lesson 2.1.3, also called the **default constructor**. That's what `new Hero()` has been calling all along. As soon as you write a constructor of your own, the free one disappears.

            A constructor is also the place to keep an object **valid**. Work out values that depend on the others, such as health from level, and fix values that make no sense, such as a level of 0. (Unit 4.1 shows how to refuse bad values outright with exceptions.)

            **The errors to know:**

            - **CS7036**: no argument was given for a required parameter. You called `new Hero()`, but the constructor needs a name.
            - **CS1729**: the class has no constructor that takes that many arguments.
            - **CS0542**: you wrote `void` before the constructor, so C# sees a method with the same name as its class, which isn't allowed.
            - **CS1520: Method must have a return type**: the constructor's name doesn't exactly match the class name, so C# thinks it's a method that's missing its return type.
            - **CS0200**: you tried to change a get-only property after the object was created.
            - Warning **CS8618**: a non-nullable property, such as a `string`, is still null when the constructor finishes.
            """,
        UnderTheHood = """
            In the compiled program, every constructor becomes a method with the special name `.ctor`. You can't call it like a normal method: `new` calls it for you.

            When the program reaches `new Hero("Ayla", 3)`, the runtime does three things:

            1. **Allocates** memory for a new `Hero` on the heap, big enough for all its fields.
            2. **Clears** that memory to zeros. That's why every field starts at its default value: `0`, `false` or `null`. This happens before any of your code runs.
            3. **Calls `.ctor`**, passing the new object as `this`, along with your arguments. When the constructor returns, `new` gives back the reference to the object.

            Inside `.ctor`, the compiler puts things in a set order. First come your **property and field initializers**, such as `= "Unknown"`. Then a call to the constructor of the class this one is built on. For now that's `object`, the class every other class comes from (unit 2.6 shows how to build on others). Last comes the body you wrote.

            A get-only auto-property keeps its value in a hidden **readonly** field. C# only lets a readonly field be written while the object is being created, by code in its own class such as an initializer or a constructor. That's why `Name = name;` compiles in the constructor and gives CS0200 in an ordinary method or outside the class.

            The default constructor is real code too. When a class declares no constructors, the compiler writes a public `.ctor` with no parameters that runs the initializers and calls `object`'s constructor, and nothing more.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero who starts ready",
                """
                var ayla = new Hero("Ayla", 3);
                var bram = new Hero("Bram", 5);

                Console.WriteLine($"{ayla.Name} is level {ayla.Level}");
                Console.WriteLine($"{bram.Name} is level {bram.Level}");

                class Hero
                {
                    public string Name { get; }
                    public int Level { get; }

                    public Hero(string name, int level)
                    {
                        Name = name;
                        Level = level;
                    }
                }
                """,
                """
                - `public Hero(string name, int level)` is the constructor: the class's name, no return type, two parameters.
                - `new Hero("Ayla", 3)` creates an object and runs the constructor with `name` set to `"Ayla"` and `level` set to `3`. The body copies them into the properties.
                - `bram` gets its own constructor call and its own values. Each `new` makes a separate object.

                It prints `Ayla is level 3`, then `Bram is level 5`.

                Both properties are get-only, so nothing can change a hero's name once it exists. Try adding `ayla.Name = "Cass";` after line 2 and read the CS0200 error.
                """),
            new WorkedExample(
                "When the constructor runs",
                """
                Console.WriteLine("Before new");
                var hero = new Hero("Ayla", 2, 3);
                Console.WriteLine("After new");
                Console.WriteLine($"{hero.Name} has {hero.Health} health");

                class Hero
                {
                    public string Name { get; }
                    public int Health { get; }

                    public Hero(string name, int level, int vigour)
                    {
                        Console.WriteLine("The constructor is running");
                        Name = name;
                        Health = 50 + level * 14 + vigour * 10;
                    }
                }
                """,
                """
                The output shows exactly when the constructor runs:

                ```
                Before new
                The constructor is running
                After new
                Ayla has 108 health
                ```

                - The constructor runs in the middle of line 2, as part of `new`.
                - It doesn't just copy values. It works out `Health` from the level and vigour: `50 + 2 × 14 + 3 × 10` is 108. The hero never exists without its health.
                - `level` and `vigour` aren't stored anywhere. They're only used to work out `Health`, and they disappear when the constructor finishes.

                Printing from a constructor is just to show you the order. Real constructors stay quiet. Try changing the vigour to 5 and predict the new health first.
                """),
            new WorkedExample(
                "The default constructor",
                """
                var potion = new Potion();
                Console.WriteLine($"Name: '{potion.Name}', heals: {potion.Heal}");

                potion.Name = "Minor potion";
                potion.Heal = 25;
                Console.WriteLine($"Name: '{potion.Name}', heals: {potion.Heal}");

                class Potion
                {
                    public string Name { get; set; } = "";
                    public int Heal { get; set; }
                }
                """,
                """
                `Potion` has no constructor, so C# gives it a hidden, parameterless default one. That's what `new Potion()` calls.

                - Line 2 prints `Name: '', heals: 0`. `Name` has its initializer, `""`. `Heal` has none, so it's still `0`, the value the memory was cleared to.
                - Lines 4 and 5 fill in the real values afterwards, and line 6 prints `Name: 'Minor potion', heals: 25`.

                This style works, but nothing forces anyone to write lines 4 and 5. Try adding a constructor, `public Potion(string name, int heal)`, and watch line 1 fail with CS7036: the free constructor is gone.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var sword = new Sword(12);
                Console.WriteLine($"Damage: {sword.Damage}");

                class Sword
                {
                    public int Damage { get; }

                    public Sword(int damage)
                    {
                        Damage = damage;
                        Console.WriteLine("Forged");
                    }
                }
                """,
                "What does this print?",
                ["Forged, then Damage: 12", "Damage: 12, then Forged", "Only Damage: 12", "Forged, then Damage: 0"],
                0,
                "The constructor runs during new on line 1, so Forged comes first. By the time line 2 runs, Damage has been set to 12."),
            new PredictQuestion(
                """
                var hero = new Hero();

                class Hero
                {
                    public string Name { get; }

                    public Hero(string name)
                    {
                        Name = name;
                    }
                }
                """,
                "What happens?",
                ["Error CS7036: there's no argument for the required parameter name", "It makes a hero whose Name is null", "It makes a hero whose Name is an empty string", "It compiles, then crashes when it runs"],
                0,
                "Once a class declares a constructor, the free parameterless one is gone. The only constructor needs a name, and none was given."),
            new PredictQuestion(
                """
                var wolf = new Monster("Wolf", 40);
                Console.WriteLine($"{wolf.Name} has {wolf.Health} HP");

                class Monster
                {
                    public string Name { get; } = "Unknown";
                    public int Health { get; }

                    public Monster(string name, int health)
                    {
                        Health = health;
                    }
                }
                """,
                "What does this print?",
                ["Unknown has 40 HP", "Wolf has 40 HP", " has 40 HP", "Error: name is never used"],
                0,
                "The initializer sets Name to Unknown, then the constructor runs. It only sets Health, so the name it was given is ignored. C# doesn't complain about an unused constructor parameter."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Write the constructor",
                Prompt = "`Hero` has two get-only properties but no constructor, so `new Hero(\"Ayla\", 3)` fails with **CS1729**: `Hero` does not contain a constructor that takes 2 arguments. Add a constructor that takes a name and a level and stores them, so the program prints `Ayla is level 3`.",
                StarterCode = """
                    var hero = new Hero("Ayla", 3);
                    Console.WriteLine($"{hero.Name} is level {hero.Level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        // Add the constructor here.
                    }
                    """,
                ExpectedOutput = "Ayla is level 3",
                MustContain = ["public Hero("],
                Hint = "Write public Hero(string name, int level), and in its body copy each parameter into its property.",
                Solution = """
                    var hero = new Hero("Ayla", 3);
                    Console.WriteLine($"{hero.Name} is level {hero.Level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Born ready",
                Prompt = "Every monster needs a name and health, so they belong in a constructor. Give `Monster` a constructor that takes both, make the properties get-only (`{ get; }`), and create each monster in one line. The output stays `Goblin: 30 HP`, then `Cave bat: 12 HP`.",
                StarterCode = """
                    var goblin = new Monster();
                    goblin.Name = "Goblin";
                    goblin.Health = 30;

                    var bat = new Monster();
                    bat.Name = "Cave bat";
                    bat.Health = 12;

                    Console.WriteLine($"{goblin.Name}: {goblin.Health} HP");
                    Console.WriteLine($"{bat.Name}: {bat.Health} HP");

                    class Monster
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "Goblin: 30 HP\nCave bat: 12 HP",
                MustContain = ["public Monster("],
                MustNotContain = ["set;"],
                Hint = "Once the properties are get-only, the lines that set them afterwards won't compile. Pass the values to new instead: new Monster(\"Goblin\", 30).",
                Solution = """
                    var goblin = new Monster("Goblin", 30);
                    var bat = new Monster("Cave bat", 12);

                    Console.WriteLine($"{goblin.Name}: {goblin.Health} HP");
                    Console.WriteLine($"{bat.Name}: {bat.Health} HP");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "No return type",
                Prompt = "The compiler reports **CS0542**: member names cannot be the same as their enclosing type, plus a couple of errors that follow from it. The constructor has something it shouldn't. Fix it so the program prints `The chest holds 25 gold`.",
                StarterCode = """
                    var chest = new Chest(25);
                    Console.WriteLine($"The chest holds {chest.Gold} gold");

                    class Chest
                    {
                        public int Gold { get; }

                        public void Chest(int gold)
                        {
                            Gold = gold;
                        }
                    }
                    """,
                ExpectedOutput = "The chest holds 25 gold",
                Hint = "A constructor has no return type, not even void. With void, C# reads it as an ordinary method called Chest.",
                Solution = """
                    var chest = new Chest(25);
                    Console.WriteLine($"The chest holds {chest.Gold} gold");

                    class Chest
                    {
                        public int Gold { get; }

                        public Chest(int gold)
                        {
                            Gold = gold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Work it out once",
                Prompt = "A hero's health is `50 + level × 14 + vigour × 10`. Finish the constructor so it works out `Health` from its parameters. The program should print `Ayla has 126 health`.",
                StarterCode = """
                    var hero = new Hero("Ayla", 4, 2);
                    Console.WriteLine($"{hero.Name} has {hero.Health} health");

                    class Hero
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla has 126 health",
                MustNotContain = ["126"],
                Hint = "Add one line to the constructor: Health = followed by the formula, written with level and vigour.",
                Solution = """
                    var hero = new Hero("Ayla", 4, 2);
                    Console.WriteLine($"{hero.Name} has {hero.Health} health");

                    class Hero
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                            Health = 50 + level * 14 + vigour * 10;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Names are set once",
                Prompt = "Line 3 fails with **CS0200**: `Name` is read only. That's the design working: a hero's name is fixed when the hero is created. Keep `Name` get-only, and create a second hero called Bram instead of renaming the first. The program should print `Ayla`, then `Bram`.",
                StarterCode = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero.Name);
                    hero.Name = "Bram";
                    Console.WriteLine(hero.Name);

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla\nBram",
                MustContain = ["{ get; }"],
                MustNotContain = [".Name ="],
                Hint = "A new name means a new hero: var bram = new Hero(\"Bram\");",
                Solution = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine(ayla.Name);
                    var bram = new Hero("Bram");
                    Console.WriteLine(bram.Name);

                    class Hero
                    {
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
                Id = "2.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Keep it in range",
                Prompt = "A potion must heal at least 1 and at most 100, whatever it's given. Change the constructor so it keeps `Heal` in that range with `Math.Clamp`.",
                StarterCode = """
                    var weak = new Potion("Weak tonic", 0);
                    var huge = new Potion("Ember elixir", 250);
                    var normal = new Potion("Draught", 40);

                    Console.WriteLine($"{weak.Name} heals {weak.Heal}");
                    Console.WriteLine($"{huge.Name} heals {huge.Heal}");
                    Console.WriteLine($"{normal.Name} heals {normal.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
                ExpectedOutput = "Weak tonic heals 1\nEmber elixir heals 100\nDraught heals 40",
                MustContain = ["Math.Clamp"],
                Hint = "Math.Clamp(value, min, max) gives back value, pulled into the range from min to max.",
                Solution = """
                    var weak = new Potion("Weak tonic", 0);
                    var huge = new Potion("Ember elixir", 250);
                    var normal = new Potion("Draught", 40);

                    Console.WriteLine($"{weak.Name} heals {weak.Heal}");
                    Console.WriteLine($"{huge.Name} heals {huge.Heal}");
                    Console.WriteLine($"{normal.Name} heals {normal.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = Math.Clamp(heal, 1, 100);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fill the private fields",
                Prompt = "`Vendor` keeps its name and gold in private readonly fields, which only a constructor can fill. Add one, so the program prints `Mira's purse: 120 gold`.",
                StarterCode = """
                    var vendor = new Vendor("Mira", 120);
                    Console.WriteLine(vendor.Describe());

                    class Vendor
                    {
                        private readonly string _name;
                        private readonly int _gold;

                        public string Describe() => $"{_name}'s purse: {_gold} gold";
                    }
                    """,
                ExpectedOutput = "Mira's purse: 120 gold",
                MustContain = ["public Vendor("],
                Hint = "Fields are set the same way as properties: _name = name; inside a constructor that takes a name and an amount of gold.",
                Solution = """
                    var vendor = new Vendor("Mira", 120);
                    Console.WriteLine(vendor.Describe());

                    class Vendor
                    {
                        private readonly string _name;
                        private readonly int _gold;

                        public Vendor(string name, int gold)
                        {
                            _name = name;
                            _gold = gold;
                        }

                        public string Describe() => $"{_name}'s purse: {_gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Build the hero class",
                Prompt = """
                    Write a `Hero` class from scratch so this program works.

                    - Its constructor takes a name, a level, a might score and a vigour score.
                    - It works out two get-only properties: `Health` is `50 + level × 14 + vigour × 10`, and `Attack` is `4 + might × 2`.
                    - A `Describe()` method returns text like `Ayla: 112 HP, 14 attack`.
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 3, 5, 2);
                    var bram = new Hero("Bram", 1, 7, 4);

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    // Write the Hero class here.
                    """,
                ExpectedOutput = "Ayla: 112 HP, 14 attack\nBram: 104 HP, 18 attack",
                MustNotContain = ["112", "104"],
                Hint = "Three get-only properties (Name, Health and Attack), a constructor with four parameters that sets all three, and an expression-bodied Describe method using string interpolation.",
                Solution = """
                    var ayla = new Hero("Ayla", 3, 5, 2);
                    var bram = new Hero("Bram", 1, 7, 4);

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Attack { get; }

                        public Hero(string name, int level, int might, int vigour)
                        {
                            Name = name;
                            Health = 50 + level * 14 + vigour * 10;
                            Attack = 4 + might * 2;
                        }

                        public string Describe() => $"{Name}: {Health} HP, {Attack} attack";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.1.d1",
                Prompt = "This should print `Wolf: 40 HP`. The compiler says **CS7036**: there is no argument given that corresponds to the required parameter `health`.",
                BrokenCode = """
                    var wolf = new Monster("Wolf");
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }
                    }
                    """,
                ExpectedOutput = "Wolf: 40 HP",
                Hint = "The constructor asks for two things, but line 1 only gives one.",
                Solution = """
                    var wolf = new Monster("Wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} HP");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.1.d2",
                Prompt = "This should print `Hero: Ayla`, but it prints `Hero: ` with nothing after it. The compiler gives warning **CS1717**: assignment made to same variable; did you mean to assign something else?",
                BrokenCode = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string Name)
                        {
                            Name = Name;
                        }
                    }
                    """,
                ExpectedOutput = "Hero: Ayla",
                Hint = "Inside the constructor, Name means the parameter, not the property, so the line copies the parameter into itself. Rename the parameter to name.",
                Solution = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What return type does a constructor have?",
                null,
                ["None, not even void", "void", "The class it belongs to", "object"],
                0,
                "A constructor is named after its class and has no return type. Adding void turns it into an ordinary method with the class's name, which C# rejects with CS0542."),
            new QuizQuestion(
                "When does a constructor run?",
                null,
                ["Once, when new creates the object", "Every time you read one of the object's properties", "When the program starts, for every class", "Whenever you call it by name on an object"],
                0,
                "new creates the object and runs the constructor as part of the same step. It never runs again for that object."),
            new QuizQuestion(
                "A class declares only `public Hero(string name)`. What does `new Hero()` do?",
                null,
                ["Fails to compile, because the free parameterless constructor is gone", "Creates a hero with a null name", "Creates a hero with an empty name", "Compiles, then crashes when it runs"],
                0,
                "C# only adds the default constructor to a class with no constructors at all. This one has a constructor that needs a name, so the call is error CS7036."),
            new QuizQuestion(
                "Where can a get-only auto-property such as `Name { get; }` be given its value?",
                null,
                ["In its initializer or in a constructor of its class", "Anywhere in the program", "Only in its initializer", "In any method of its class"],
                0,
                "Its value lives in a hidden readonly field, which can only be written while the object is being created. Assigning it in an ordinary method, or from outside the class, is error CS0200."),
            new QuizQuestion(
                "What value does an `int` property hold before any of your code sets it?",
                null,
                ["0", "null", "1", "Nothing: reading it is an error"],
                0,
                "The runtime clears a new object's memory to zeros before the constructor runs, so numbers start at 0, bools at false and references at null."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.1.c1", "What is a constructor?", "A special method that runs once when new creates an object, to give the object everything it needs to be ready to use."),
            new RecapCard("2.3.1.c2", "How do you recognise a constructor?", "Its name is exactly the class name and it has no return type, not even void."),
            new RecapCard("2.3.1.c3", "When does a class get a free default constructor?", "Only when it declares no constructors at all. Write one of your own and the free parameterless one disappears."),
            new RecapCard("2.3.1.c4", "Where can a { get; } property be set?", "In its initializer or in a constructor of its own class. Assigning it in an ordinary method or from outside the class gives CS0200."),
        ],
    };

    private static LessonContent OverloadedConstructors() => new()
    {
        LessonId = "2.3.2",
        Concept = """
            A class can have more than one constructor. Each one offers a different way to create the object. They're called **overloaded constructors**, just like the overloaded methods in lesson 1.13.2.

            ```
            class Weapon
            {
                public Weapon(string name) { ... }
                public Weapon(string name, int damage) { ... }
            }
            ```

            Now `new Weapon("Stick")` and `new Weapon("Iron axe", 9)` both work. Callers who know more can say more, and callers who don't get sensible defaults.

            **An everyday analogy.** At an inn, you can order "the usual" or spell out exactly what you want. The kitchen understands both, because it knows what "the usual" means. Each constructor is one way of placing the order.

            **How C# picks one.** The compiler looks at the arguments you pass, their number, types and order, and chooses the constructor that matches best. This happens when the code compiles, not when it runs.

            - `new Weapon("Stick")` passes one `string`, so it matches `Weapon(string name)`.
            - An `int` argument can go to a `double` parameter when nothing takes an `int`, because `int` converts to `double` automatically (lesson 1.11.3).
            - If two constructors fit equally well, the call is **ambiguous**: error **CS0121**.

            **Signatures must differ.** Two constructors need a different number of parameters, different types, or the types in a different order. Parameter names don't count. `Quest(string title)` and `Quest(string giver)` look different to you, but to C# they're both "a constructor that takes one string": error **CS0111**.

            **Optional parameters are often simpler.** One constructor with default values (lesson 1.7.10) can cover several cases at once:

            ```
            public Monster(string name, int health = 20, int level = 1)
            ```

            That allows `new Monster("Rat")`, `new Monster("Boar", 60)` and, with a named argument, `new Monster("Imp", level: 3)`. Reach for overloads when the ways of creating an object really differ, such as from an amount of gold or from an item's name. Reach for optional parameters when it's the same thing with a few defaults.

            **Keep the parameterless one if you need it.** Once you write any constructor, the free default one is gone. If you still want `new Torch()` to work, write `public Torch()` yourself.

            **The errors to know:**

            - **CS1729**: no constructor takes that many arguments.
            - **CS7036**: a required argument is missing.
            - **CS1503**: an argument has the wrong type, such as text where a number belongs.
            - **CS0111**: two constructors have the same parameter types.
            - **CS0121**: the call fits two constructors equally well.

            You'll notice that overloads tend to repeat the same assignments. The next lesson gets rid of that repetition.
            """,
        UnderTheHood = """
            Each constructor compiles to its own `.ctor` method. They all share that name, and the runtime tells them apart by their parameter types, which are recorded in the compiled program as each constructor's **signature**.

            **Overload resolution** happens in the compiler. For each `new`, it collects the constructors that could accept the arguments, ranks them by how good each argument's conversion is, and writes a call to one exact `.ctor` into the compiled code. An exact type match beats a conversion, so with `Lantern(int)` and `Lantern(double)`, the argument `3` picks the `int` one and `3.0` picks the `double` one. At run time there's no choosing left to do.

            Parameter names aren't part of the signature, which is why they can't tell two overloads apart. They do matter for **named arguments**: `level: 3` is matched to the parameter called `level` while compiling.

            Optional parameters are a compiler feature too. The default value is stored with the constructor, and when you leave an argument out, the compiler copies the default into **your** call. `new Monster("Rat")` compiles exactly as if you had written `new Monster("Rat", 20, 1)`.
            """,
        Examples =
        [
            new WorkedExample(
                "Two ways to make a weapon",
                """
                var stick = new Weapon("Stick");
                var axe = new Weapon("Iron axe", 9);

                Console.WriteLine($"{stick.Name}: {stick.Damage} damage");
                Console.WriteLine($"{axe.Name}: {axe.Damage} damage");

                class Weapon
                {
                    public string Name { get; }
                    public int Damage { get; }

                    public Weapon(string name)
                    {
                        Name = name;
                        Damage = 1;
                    }

                    public Weapon(string name, int damage)
                    {
                        Name = name;
                        Damage = damage;
                    }
                }
                """,
                """
                `Weapon` has two constructors with different parameter lists.

                - `new Weapon("Stick")` has one argument, so C# picks `Weapon(string name)`, which gives a default damage of 1.
                - `new Weapon("Iron axe", 9)` has two, so C# picks `Weapon(string name, int damage)`.

                It prints `Stick: 1 damage`, then `Iron axe: 9 damage`.

                Notice that both constructors set `Name` the same way. If you later decide every name should be trimmed of spaces, you'd have to change it twice. Lesson 2.3.3 fixes that. Try calling `new Weapon("Club", 4, 2)` and read the CS1729 error.
                """),
            new WorkedExample(
                "Overloads by type",
                """
                var coins = new Reward(15);
                var relic = new Reward("Ember shard");

                Console.WriteLine(coins.Describe());
                Console.WriteLine(relic.Describe());

                class Reward
                {
                    public int Gold { get; }
                    public string Item { get; } = "";

                    public Reward(int gold)
                    {
                        Gold = gold;
                    }

                    public Reward(string item)
                    {
                        Item = item;
                    }

                    public string Describe() => Item == "" ? $"{Gold} gold" : $"Item: {Item}";
                }
                """,
                """
                Both constructors take one argument, but of different types, so their signatures differ.

                - `new Reward(15)` passes an `int`, which matches `Reward(int gold)`.
                - `new Reward("Ember shard")` passes a `string`, which matches `Reward(string item)`.

                Each constructor sets the property it cares about. The other keeps its starting value: `Gold` stays 0 and `Item` keeps its initializer, `""`. `Describe` uses that to tell the two kinds apart, so it prints `15 gold`, then `Item: Ember shard`.

                Here overloads are the right tool, because a gold reward and an item reward really are made in different ways. Try `new Reward(2.5)` and see why it fails: a `double` can't convert to `int` or `string` automatically.
                """),
            new WorkedExample(
                "One constructor with optional parameters",
                """
                var rat = new Monster("Rat");
                var boar = new Monster("Boar", 60);
                var imp = new Monster("Imp", level: 3);

                Console.WriteLine(rat.Describe());
                Console.WriteLine(boar.Describe());
                Console.WriteLine(imp.Describe());

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }
                    public int Level { get; }

                    public Monster(string name, int health = 20, int level = 1)
                    {
                        Name = name;
                        Health = health;
                        Level = level;
                    }

                    public string Describe() => $"{Name} (level {Level}): {Health} HP";
                }
                """,
                """
                One constructor, three ways to call it:

                - `new Monster("Rat")` leaves out both optional arguments, so it gets 20 health and level 1.
                - `new Monster("Boar", 60)` gives the health and leaves the level at 1.
                - `new Monster("Imp", level: 3)` uses a **named argument** to skip `health` and set `level` directly.

                It prints `Rat (level 1): 20 HP`, `Boar (level 1): 60 HP` and `Imp (level 3): 20 HP`.

                When the only difference between "constructors" is a few default values, this is shorter than writing overloads. Try `new Monster("Ogre", level: 9, health: 300)`: named arguments can come in any order.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new Lantern(3);

                class Lantern
                {
                    public Lantern(double brightness)
                    {
                        Console.WriteLine("double");
                    }

                    public Lantern(string colour)
                    {
                        Console.WriteLine("string");
                    }
                }
                """,
                "What does this print?",
                ["double", "string", "Nothing, because no constructor takes an int", "Error CS0121: the call is ambiguous"],
                0,
                "No constructor takes an int, but an int converts to double automatically, and it can't convert to string. So Lantern(double) is the only one that fits."),
            new PredictQuestion(
                """
                class Quest
                {
                    public Quest(string title)
                    {
                    }

                    public Quest(string giver)
                    {
                    }
                }
                """,
                "What happens when this compiles?",
                ["Error CS0111: both constructors take one string", "It compiles, and C# picks one by the parameter name", "It compiles, and the first constructor always wins", "It compiles, but every call is error CS0121"],
                0,
                "Parameter names aren't part of a signature. Both constructors take exactly one string, so the class defines the same constructor twice."),
            new PredictQuestion(
                """
                var imp = new Monster("Imp", level: 4);
                Console.WriteLine($"{imp.Name}: level {imp.Level}, {imp.Health} HP");

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }
                    public int Level { get; }

                    public Monster(string name, int health = 20, int level = 1)
                    {
                        Name = name;
                        Health = health;
                        Level = level;
                    }
                }
                """,
                "What does this print?",
                ["Imp: level 4, 20 HP", "Imp: level 1, 4 HP", "Imp: level 4, 0 HP", "Error: you can't skip health"],
                0,
                "The named argument goes straight to level. health is left out, so it gets its default of 20."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A shorter way to make a potion",
                Prompt = "Line 1 fails with **CS7036**, because the only constructor needs a heal amount too. Add a second constructor that takes just a name and heals 25.",
                StarterCode = """
                    var minor = new Potion("Minor potion");
                    var greater = new Potion("Greater potion", 60);

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
                ExpectedOutput = "Minor potion heals 25\nGreater potion heals 60",
                MustContain = ["public Potion(string name)"],
                Hint = "Write public Potion(string name) with a body that sets Name from the parameter and Heal to 25.",
                Solution = """
                    var minor = new Potion("Minor potion");
                    var greater = new Potion("Greater potion", 60);

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name)
                        {
                            Name = name;
                            Heal = 25;
                        }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Same types, same signature",
                Prompt = "The compiler says **CS0111**: `Quest` already defines a member with the same parameter types. Different parameter names don't help. Replace the second constructor with one that takes a title **and** a giver, so the program prints `Rat problem, from the notice board`, then `Lost ring, from Old Hesk`.",
                StarterCode = """
                    var rats = new Quest("Rat problem");
                    var ring = new Quest("Lost ring", "Old Hesk");

                    Console.WriteLine($"{rats.Title}, from {rats.Giver}");
                    Console.WriteLine($"{ring.Title}, from {ring.Giver}");

                    class Quest
                    {
                        public string Title { get; }
                        public string Giver { get; } = "the notice board";

                        public Quest(string title)
                        {
                            Title = title;
                        }

                        public Quest(string giver)
                        {
                            Giver = giver;
                        }
                    }
                    """,
                ExpectedOutput = "Rat problem, from the notice board\nLost ring, from Old Hesk",
                MustContain = ["public Quest(string title, string giver)"],
                Hint = "Give the second constructor two string parameters, title and giver, and set both properties in it.",
                Solution = """
                    var rats = new Quest("Rat problem");
                    var ring = new Quest("Lost ring", "Old Hesk");

                    Console.WriteLine($"{rats.Title}, from {rats.Giver}");
                    Console.WriteLine($"{ring.Title}, from {ring.Giver}");

                    class Quest
                    {
                        public string Title { get; }
                        public string Giver { get; } = "the notice board";

                        public Quest(string title)
                        {
                            Title = title;
                        }

                        public Quest(string title, string giver)
                        {
                            Title = title;
                            Giver = giver;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Bring back new Torch()",
                Prompt = "`new Torch()` used to work, until someone added a constructor and the free one disappeared. Now line 1 fails with **CS7036**. Add a parameterless constructor that sets `Hours` to 4.",
                StarterCode = """
                    var torch = new Torch();
                    var lamp = new Torch(10);

                    Console.WriteLine($"Torch burns for {torch.Hours} hours");
                    Console.WriteLine($"Torch burns for {lamp.Hours} hours");

                    class Torch
                    {
                        public int Hours { get; }

                        public Torch(int hours)
                        {
                            Hours = hours;
                        }
                    }
                    """,
                ExpectedOutput = "Torch burns for 4 hours\nTorch burns for 10 hours",
                MustContain = ["public Torch()"],
                Hint = "A parameterless constructor has empty brackets: public Torch() { Hours = 4; }, laid out over several lines.",
                Solution = """
                    var torch = new Torch();
                    var lamp = new Torch(10);

                    Console.WriteLine($"Torch burns for {torch.Hours} hours");
                    Console.WriteLine($"Torch burns for {lamp.Hours} hours");

                    class Torch
                    {
                        public int Hours { get; }

                        public Torch()
                        {
                            Hours = 4;
                        }

                        public Torch(int hours)
                        {
                            Hours = hours;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A third way to build",
                Prompt = "Line 3 fails with **CS1729**: `Shield` does not contain a constructor that takes 3 arguments. Add one that takes a name, an armour value and a weight.",
                StarterCode = """
                    var buckler = new Shield("Buckler");
                    var oak = new Shield("Oak shield", 4);
                    var tower = new Shield("Tower shield", 9, 8);

                    Console.WriteLine(buckler.Describe());
                    Console.WriteLine(oak.Describe());
                    Console.WriteLine(tower.Describe());

                    class Shield
                    {
                        public string Name { get; }
                        public int Armour { get; }
                        public int Weight { get; }

                        public Shield(string name)
                        {
                            Name = name;
                            Armour = 1;
                            Weight = 2;
                        }

                        public Shield(string name, int armour)
                        {
                            Name = name;
                            Armour = armour;
                            Weight = 2;
                        }

                        public string Describe() => $"{Name}: {Armour} armour, {Weight} kg";
                    }
                    """,
                ExpectedOutput = "Buckler: 1 armour, 2 kg\nOak shield: 4 armour, 2 kg\nTower shield: 9 armour, 8 kg",
                MustContain = ["int weight)"],
                Hint = "Copy the shape of the two-parameter constructor, add an int weight parameter, and set Weight from it.",
                Solution = """
                    var buckler = new Shield("Buckler");
                    var oak = new Shield("Oak shield", 4);
                    var tower = new Shield("Tower shield", 9, 8);

                    Console.WriteLine(buckler.Describe());
                    Console.WriteLine(oak.Describe());
                    Console.WriteLine(tower.Describe());

                    class Shield
                    {
                        public string Name { get; }
                        public int Armour { get; }
                        public int Weight { get; }

                        public Shield(string name)
                        {
                            Name = name;
                            Armour = 1;
                            Weight = 2;
                        }

                        public Shield(string name, int armour)
                        {
                            Name = name;
                            Armour = armour;
                            Weight = 2;
                        }

                        public Shield(string name, int armour, int weight)
                        {
                            Name = name;
                            Armour = armour;
                            Weight = weight;
                        }

                        public string Describe() => $"{Name}: {Armour} armour, {Weight} kg";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One constructor instead of three",
                Prompt = "These three constructors only differ in their defaults. Replace them with **one** constructor whose `health` parameter defaults to 20 and whose `level` parameter defaults to 1. The output shouldn't change.",
                StarterCode = """
                    var slime = new Monster("Slime");
                    var wolf = new Monster("Wolf", 45);
                    var troll = new Monster("Troll", 220, 8);

                    Console.WriteLine(slime.Describe());
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name)
                        {
                            Name = name;
                            Health = 20;
                            Level = 1;
                        }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                            Level = 1;
                        }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Slime (level 1): 20 HP\nWolf (level 1): 45 HP\nTroll (level 8): 220 HP",
                MustContain = ["int health = 20", "int level = 1"],
                Hint = "Keep the three-parameter constructor, give its last two parameters default values with =, and delete the other two.",
                Solution = """
                    var slime = new Monster("Slime");
                    var wolf = new Monster("Wolf", 45);
                    var troll = new Monster("Troll", 220, 8);

                    Console.WriteLine(slime.Describe());
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health = 20, int level = 1)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Skip to the level",
                Prompt = "Create a monster called `Imp` at level 3 with the default health, and print its `Describe()`. Don't type the default health yourself: use a **named argument** to jump straight to `level`.",
                StarterCode = """
                    // Create the imp here and print it.

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health = 20, int level = 1)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Imp (level 3): 20 HP",
                MustContain = ["level: 3"],
                MustNotContain = ["20, 3"],
                Hint = "A named argument is the parameter's name, a colon and the value: new Monster(\"Imp\", level: 3).",
                Solution = """
                    var imp = new Monster("Imp", level: 3);
                    Console.WriteLine(imp.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health = 20, int level = 1)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gold or goods",
                Prompt = "Wolves don't carry coins, they drop pelts. Line 2 fails with **CS1503**: cannot convert from `string` to `int`. Add a second constructor that takes the item's name and uses it as the description.",
                StarterCode = """
                    var coins = new Loot(12);
                    var pelt = new Loot("Wolf pelt");

                    Console.WriteLine(coins.Description);
                    Console.WriteLine(pelt.Description);

                    class Loot
                    {
                        public string Description { get; }

                        public Loot(int gold)
                        {
                            Description = $"{gold} gold";
                        }
                    }
                    """,
                ExpectedOutput = "12 gold\nWolf pelt",
                MustContain = ["public Loot(string"],
                Hint = "The new constructor takes a string, which is enough to make its signature different from Loot(int gold).",
                Solution = """
                    var coins = new Loot(12);
                    var pelt = new Loot("Wolf pelt");

                    Console.WriteLine(coins.Description);
                    Console.WriteLine(pelt.Description);

                    class Loot
                    {
                        public string Description { get; }

                        public Loot(int gold)
                        {
                            Description = $"{gold} gold";
                        }

                        public Loot(string item)
                        {
                            Description = item;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three ways to cast",
                Prompt = """
                    Write a `Spell` class so this program works.

                    - Three constructors: a name only (5 damage to 1 target), a name and damage (1 target), and a name, damage and number of targets.
                    - A `Describe()` method that returns text like `Ember nova hits 3 for 30`.
                    - A computed `Total` property: damage times targets.
                    """,
                StarterCode = """
                    var spark = new Spell("Spark");
                    var firebolt = new Spell("Firebolt", 18);
                    var nova = new Spell("Ember nova", 30, 3);

                    Console.WriteLine(spark.Describe());
                    Console.WriteLine(firebolt.Describe());
                    Console.WriteLine(nova.Describe());
                    Console.WriteLine($"Total: {spark.Total + firebolt.Total + nova.Total}");

                    // Write the Spell class here.
                    """,
                ExpectedOutput = "Spark hits 1 for 5\nFirebolt hits 1 for 18\nEmber nova hits 3 for 30\nTotal: 113",
                MustNotContain = ["113"],
                Hint = "Three get-only properties (Name, Damage, Targets), three constructors that each set all three, Total => Damage * Targets, and Describe built with interpolation.",
                Solution = """
                    var spark = new Spell("Spark");
                    var firebolt = new Spell("Firebolt", 18);
                    var nova = new Spell("Ember nova", 30, 3);

                    Console.WriteLine(spark.Describe());
                    Console.WriteLine(firebolt.Describe());
                    Console.WriteLine(nova.Describe());
                    Console.WriteLine($"Total: {spark.Total + firebolt.Total + nova.Total}");

                    class Spell
                    {
                        public string Name { get; }
                        public int Damage { get; }
                        public int Targets { get; }
                        public int Total => Damage * Targets;

                        public Spell(string name)
                        {
                            Name = name;
                            Damage = 5;
                            Targets = 1;
                        }

                        public Spell(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                            Targets = 1;
                        }

                        public Spell(string name, int damage, int targets)
                        {
                            Name = name;
                            Damage = damage;
                            Targets = targets;
                        }

                        public string Describe() => $"{Name} hits {Targets} for {Damage}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.2.d1",
                Prompt = "This should print `Chest: 30 gold, 0 gems`. The compiler says **CS0111**: `Chest` already defines a member with the same parameter types.",
                BrokenCode = """
                    var coins = new Chest(30);
                    Console.WriteLine($"Chest: {coins.Gold} gold, {coins.Gems} gems");

                    class Chest
                    {
                        public int Gold { get; }
                        public int Gems { get; }

                        public Chest(int gold)
                        {
                            Gold = gold;
                        }

                        public Chest(int gems)
                        {
                            Gems = gems;
                        }
                    }
                    """,
                ExpectedOutput = "Chest: 30 gold, 0 gems",
                Hint = "Both constructors take one int, so C# can't tell them apart. This program only needs the one for gold.",
                Solution = """
                    var coins = new Chest(30);
                    Console.WriteLine($"Chest: {coins.Gold} gold, {coins.Gems} gems");

                    class Chest
                    {
                        public int Gold { get; }
                        public int Gems { get; }

                        public Chest(int gold)
                        {
                            Gold = gold;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.2.d2",
                Prompt = "This should print `Troll (level 8): 220 HP`, but the troll comes out at level 220 with 8 HP. It compiles, so the compiler can't help.",
                BrokenCode = """
                    var troll = new Monster("Troll", 8, 220);
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Troll (level 8): 220 HP",
                Hint = "Arguments are matched to parameters by position. Check the order the constructor expects, or use named arguments so the order can't go wrong.",
                Solution = """
                    var troll = new Monster("Troll", health: 220, level: 8);
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What has to differ between two constructors in the same class?",
                null,
                ["The number, types or order of their parameters", "The names of their parameters", "Their return types", "Nothing: the last one wins"],
                0,
                "A constructor's signature is its parameter types in order. Names aren't part of it, and constructors have no return type."),
            new QuizQuestion(
                "When does C# decide which overloaded constructor a `new` calls?",
                null,
                ["While compiling, from the number and types of the arguments", "While running, by trying each one in turn", "At random", "From the name of the variable"],
                0,
                "Overload resolution happens in the compiler, which writes a call to one exact constructor into the program."),
            new QuizQuestion(
                "A class has only `Hero(string name, int level = 1)`. Which call fails to compile?",
                null,
                ["new Hero()", "new Hero(\"Ayla\")", "new Hero(\"Ayla\", 4)", "new Hero(\"Ayla\", level: 4)"],
                0,
                "name has no default value, so every call must give one. level is optional and can be passed by position or by name."),
            new QuizQuestion(
                "What does CS0121 mean?",
                null,
                ["The call fits two constructors equally well", "No constructor takes that many arguments", "Two constructors have the same parameter types", "An argument has the wrong type"],
                0,
                "The call is ambiguous. Make the arguments' types clearer, or rethink the overloads so they can't overlap."),
            new QuizQuestion(
                "When are optional parameters a better choice than overloads?",
                null,
                ["When it's the same kind of creation with a few default values", "When the ways of creating are completely different", "Never: overloads are always better", "Only for parameterless constructors"],
                0,
                "One constructor with defaults avoids writing near-identical overloads. Overloads suit genuinely different inputs, such as gold or an item name."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.2.c1", "What are overloaded constructors?", "Several constructors in one class, each with a different parameter list, so there's more than one way to create the object."),
            new RecapCard("2.3.2.c2", "What makes two constructor signatures different?", "The number, types or order of the parameters. Names don't count, so two constructors that each take one string clash with CS0111."),
            new RecapCard("2.3.2.c3", "How does an optional parameter compile?", "The default value is stored with the constructor, and the compiler copies it into every call that leaves the argument out."),
            new RecapCard("2.3.2.c4", "Overloads or optional parameters?", "Optional parameters for the same thing with a few defaults. Overloads when the ways of creating really differ, such as from gold or from an item's name."),
        ],
    };

    private static LessonContent ChainingWithThis() => new()
    {
        LessonId = "2.3.3",
        Concept = """
            Overloaded constructors tend to repeat themselves. Each one sets every property, and when you add a rule, such as "damage is at least 1", you have to remember to add it to all of them. Forget one, and that way of creating the object skips the rule.

            **Constructor chaining** fixes this. A constructor can hand its work to another constructor of the same class by writing `: this(...)` after its parameter list:

            ```
            public Weapon(string name)
                : this(name, 1)
            {
            }

            public Weapon(string name, int damage)
            {
                Name = name;
                Damage = Math.Max(1, damage);
            }
            ```

            `new Weapon("Stick")` runs the two-parameter constructor with `name` and `1`, and that's where the real work happens. The short one only supplies a default.

            **An everyday analogy.** At the forge, "the usual sword" isn't a separate recipe. The smith fills in the standard choices, then follows the full recipe like any other order. Every sword goes through the same steps, so every sword gets the same checks.

            **The pattern.** Make one constructor the **main** one: usually the one with the most parameters, where every property is set and every rule is applied. The others chain to it, directly or through each other, passing along defaults. Then there's exactly one place to change.

            **The order things run in:**

            1. The arguments inside `this(...)` are worked out.
            2. The chained constructor runs completely, body and all.
            3. Then the body of the constructor you called runs.

            So a short constructor's body runs last, and can adjust things after the main one has finished. Most of the time it's empty.

            **The rules:**

            - A constructor can chain to **one** other constructor, and the call goes before its body, never inside it.
            - The arguments can be any expressions made from the parameters, such as `this(name, level, 50 + level * 14)`. They can't use the object's own properties, because the object isn't set up yet.
            - A constructor can't call itself, either directly (error **CS0516**) or in a loop through others (error **CS0768**).
            - A `this(...)` call is matched like any other call, so the wrong arguments give the usual **CS1729** or **CS7036**.

            **Chaining or optional parameters?** Both remove repetition. Optional parameters are shorter when the defaults are plain values. Chaining shines when a short constructor needs to work something out before passing it on, or when the overloads have different shapes but should all end up in the same place.

            You'll meet a close cousin, `: base(...)`, in unit 2.6. It chains to a constructor of a parent class instead.
            """,
        UnderTheHood = """
            `: this(...)` is called a **constructor initializer**. The compiler turns it into a call to the other `.ctor`, placed at the very start of this constructor's compiled code and made on the same object. No extra object is created: one `new` makes one object, however many constructors take part.

            Every chain ends at a constructor without `: this(...)`. That constructor, and only that one, calls the constructor of the class it's built on (`object`, for now). It's also where the compiler puts your **property and field initializers**. A constructor that chains with `this` doesn't get a copy, so initializers run exactly once per object, not once per constructor in the chain.

            The arguments of `this(...)` are worked out before the object is set up, so the compiler doesn't let them use `this` or any of the object's members. Static methods are fine, which is a handy way to do a bigger calculation:

            ```
            public Hero(string name, int level)
                : this(name, level, HealthFor(level))
            {
            }

            private static int HealthFor(int level) => 50 + level * 14;
            ```

            The compiler also checks the chain for loops. A direct loop is CS0516 and a longer one is CS0768, so a chain that never ends can't even compile.
            """,
        Examples =
        [
            new WorkedExample(
                "Every way leads to the main constructor",
                """
                var stick = new Weapon("Stick");
                var axe = new Weapon("Iron axe", 9);
                var bow = new Weapon("Ash bow", 7, "far");

                Console.WriteLine(stick.Describe());
                Console.WriteLine(axe.Describe());
                Console.WriteLine(bow.Describe());

                class Weapon
                {
                    public string Name { get; }
                    public int Damage { get; }
                    public string Range { get; }

                    public Weapon(string name)
                        : this(name, 1)
                    {
                    }

                    public Weapon(string name, int damage)
                        : this(name, damage, "engaged")
                    {
                    }

                    public Weapon(string name, int damage, string range)
                    {
                        Name = name;
                        Damage = Math.Max(1, damage);
                        Range = range;
                    }

                    public string Describe() => $"{Name}: {Damage} damage at {Range} range";
                }
                """,
                """
                The three-parameter constructor is the main one. It's the only place that sets properties, and the only place with the rule that damage is at least 1.

                - `new Weapon("Stick")` chains to `Weapon(name, 1)`, which chains to `Weapon(name, 1, "engaged")`.
                - `new Weapon("Iron axe", 9)` chains straight to `Weapon(name, 9, "engaged")`.
                - `new Weapon("Ash bow", 7, "far")` calls the main constructor directly.

                It prints:

                ```
                Stick: 1 damage at engaged range
                Iron axe: 9 damage at engaged range
                Ash bow: 7 damage at far range
                ```

                Try `new Weapon("Twig", 0)`. It still gets 1 damage, because every path goes through the same check.
                """),
            new WorkedExample(
                "Which body runs first",
                """
                var guard = new Companion("Brannoc");
                Console.WriteLine($"{guard.Name} will {guard.Stance}");

                class Companion
                {
                    public string Name { get; }
                    public string Stance { get; }

                    public Companion(string name)
                        : this(name, "protect")
                    {
                        Console.WriteLine("2. The short constructor's body");
                    }

                    public Companion(string name, string stance)
                    {
                        Console.WriteLine("1. The main constructor's body");
                        Name = name;
                        Stance = stance;
                    }
                }
                """,
                """
                `new Companion("Brannoc")` calls the one-parameter constructor, but its body doesn't run first:

                ```
                1. The main constructor's body
                2. The short constructor's body
                Brannoc will protect
                ```

                The chained constructor runs completely before the caller's body starts. By the time line 2 of the output prints, `Name` and `Stance` are already set, so a short constructor's body could safely use them.

                Try making the main constructor chain to the short one as well. The compiler stops you with CS0768.
                """),
            new WorkedExample(
                "Working out a default",
                """
                var ayla = new Hero("Ayla");
                var bram = new Hero("Bram", 5);
                var cass = new Hero("Cass", 5, 200);

                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());
                Console.WriteLine(cass.Describe());

                class Hero
                {
                    public string Name { get; }
                    public int Level { get; }
                    public int Health { get; }

                    public Hero(string name)
                        : this(name, 1)
                    {
                    }

                    public Hero(string name, int level)
                        : this(name, level, 50 + level * 14)
                    {
                    }

                    public Hero(string name, int level, int health)
                    {
                        Name = name;
                        Level = level;
                        Health = health;
                    }

                    public string Describe() => $"{Name}, level {Level}: {Health} HP";
                }
                """,
                """
                The two-parameter constructor doesn't pass a fixed default. It works one out from its own parameter: `50 + level * 14`. That's something optional parameters can't do, because a default value has to be a constant.

                - Ayla: level 1, so 50 + 14 = 64 HP.
                - Bram: level 5, so 50 + 70 = 120 HP.
                - Cass: the health is given, 200, so no formula is used.

                It prints `Ayla, level 1: 64 HP`, `Bram, level 5: 120 HP` and `Cass, level 5: 200 HP`.

                Try changing the formula to `60 + level * 14`. Both Ayla and Bram change, because the formula lives in one place.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new Camp();

                class Camp
                {
                    public Camp()
                        : this(3)
                    {
                        Console.WriteLine("C");
                    }

                    public Camp(int tents)
                        : this(tents, "pine")
                    {
                        Console.WriteLine("B");
                    }

                    public Camp(int tents, string wood)
                    {
                        Console.WriteLine("A");
                    }
                }
                """,
                "What does this print?",
                ["A, B, C", "C, B, A", "Only C", "Only A"],
                0,
                "Camp() chains to Camp(3), which chains to Camp(3, \"pine\"). The end of the chain finishes first, then each caller's body runs on the way back."),
            new PredictQuestion(
                """
                class Lantern
                {
                    public int Hours { get; }

                    public Lantern()
                        : this()
                    {
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0516: the constructor can't call itself", "Nothing, it compiles", "Nothing, but it loops forever when it runs", "Error CS0111"],
                0,
                "this() with no arguments means the parameterless constructor, which is the one doing the calling. The compiler catches the loop."),
            new PredictQuestion(
                """
                var cat = new Pet("Soot");
                Console.WriteLine($"{cat.Name}, mood {cat.Mood}");

                class Pet
                {
                    public string Name { get; }
                    public string Mood { get; set; }

                    public Pet(string name)
                        : this(name, "calm")
                    {
                        Mood = "curious";
                    }

                    public Pet(string name, string mood)
                    {
                        Name = name;
                        Mood = mood;
                    }
                }
                """,
                "What does this print?",
                ["Soot, mood curious", "Soot, mood calm", "Error: Mood is set twice", ", mood curious"],
                0,
                "The main constructor sets Mood to calm first. Then the short constructor's body runs and changes it to curious."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Remove the copy",
                Prompt = "Both constructors set both properties. Make the one-parameter constructor chain to the other with `: this(...)`, passing 25, and empty its body. The output stays the same.",
                StarterCode = """
                    var minor = new Potion("Minor potion");
                    var greater = new Potion("Greater potion", 60);

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name)
                        {
                            Name = name;
                            Heal = 25;
                        }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
                ExpectedOutput = "Minor potion heals 25\nGreater potion heals 60",
                MustContain = [": this("],
                Hint = "Put : this(name, 25) on the line after public Potion(string name), and delete the two lines inside its body.",
                Solution = """
                    var minor = new Potion("Minor potion");
                    var greater = new Potion("Greater potion", 60);

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name)
                            : this(name, 25)
                        {
                        }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Finish the chain",
                Prompt = "The two short constructors are empty, so the slime and the wolf come out with no name and 0 HP. Chain each one as its comment says.",
                StarterCode = """
                    var slime = new Monster("Slime");
                    var wolf = new Monster("Wolf", 45);
                    var troll = new Monster("Troll", 220, 8);

                    Console.WriteLine(slime.Describe());
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name)
                        {
                            // Chain to the two-parameter constructor with 20 health.
                        }

                        public Monster(string name, int health)
                        {
                            // Chain to the main constructor at level 1.
                        }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Slime (level 1): 20 HP\nWolf (level 1): 45 HP\nTroll (level 8): 220 HP",
                MustContain = [": this("],
                Hint = "The first one chains with : this(name, 20). The second passes its own name and health along, plus 1 for the level.",
                Solution = """
                    var slime = new Monster("Slime");
                    var wolf = new Monster("Wolf", 45);
                    var troll = new Monster("Troll", 220, 8);

                    Console.WriteLine(slime.Describe());
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(troll.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name)
                            : this(name, 20)
                        {
                        }

                        public Monster(string name, int health)
                            : this(name, health, 1)
                        {
                        }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A parameterless one that chains",
                Prompt = "Line 1 fails with **CS7036**, because the only constructor needs a number of hours. Add a parameterless constructor that chains to `Torch(int hours)` with 4 hours. Its own body stays empty.",
                StarterCode = """
                    var torch = new Torch();
                    var lamp = new Torch(10);

                    Console.WriteLine($"Torch: {torch.Hours} hours");
                    Console.WriteLine($"Torch: {lamp.Hours} hours");

                    class Torch
                    {
                        public int Hours { get; }

                        public Torch(int hours)
                        {
                            Hours = hours;
                        }
                    }
                    """,
                ExpectedOutput = "Torch: 4 hours\nTorch: 10 hours",
                MustContain = [": this("],
                Hint = "public Torch(), then : this(4) on the next line, then an empty pair of braces.",
                Solution = """
                    var torch = new Torch();
                    var lamp = new Torch(10);

                    Console.WriteLine($"Torch: {torch.Hours} hours");
                    Console.WriteLine($"Torch: {lamp.Hours} hours");

                    class Torch
                    {
                        public int Hours { get; }

                        public Torch()
                            : this(4)
                        {
                        }

                        public Torch(int hours)
                        {
                            Hours = hours;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Work out the default",
                Prompt = "The two-parameter constructor works out health as `50 + level × 14` and sets every property itself. Make it chain to the three-parameter constructor instead, working out the health inside `this(...)`, and empty its body.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 3);
                    var bram = new Hero("Bram", 1);
                    var cass = new Hero("Cass", 2, 150);

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(cass.Describe());

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Health { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                            Health = 50 + level * 14;
                        }

                        public Hero(string name, int level, int health)
                        {
                            Name = name;
                            Level = level;
                            Health = health;
                        }

                        public string Describe() => $"{Name}, level {Level}: {Health} HP";
                    }
                    """,
                ExpectedOutput = "Ayla, level 3: 92 HP\nBram, level 1: 64 HP\nCass, level 2: 150 HP",
                MustContain = [": this("],
                Hint = "The arguments of this(...) can be expressions: : this(name, level, 50 + level * 14).",
                Solution = """
                    var ayla = new Hero("Ayla", 3);
                    var bram = new Hero("Bram", 1);
                    var cass = new Hero("Cass", 2, 150);

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(cass.Describe());

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Health { get; }

                        public Hero(string name, int level)
                            : this(name, level, 50 + level * 14)
                        {
                        }

                        public Hero(string name, int level, int health)
                        {
                            Name = name;
                            Level = level;
                            Health = health;
                        }

                        public string Describe() => $"{Name}, level {Level}: {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Break the loop",
                Prompt = "The compiler says **CS0768**: a constructor cannot call itself through another constructor. Each one chains to the other, so the chain could never end. Make `Ration(int meals)` the main constructor, the one that doesn't chain.",
                StarterCode = """
                    var pack = new Ration();
                    var feast = new Ration(3);

                    Console.WriteLine($"Ration: {pack.Meals} meals");
                    Console.WriteLine($"Ration: {feast.Meals} meals");

                    class Ration
                    {
                        public int Meals { get; }

                        public Ration()
                            : this(5)
                        {
                        }

                        public Ration(int meals)
                            : this()
                        {
                            Meals = meals;
                        }
                    }
                    """,
                ExpectedOutput = "Ration: 5 meals\nRation: 3 meals",
                MustContain = [": this(5)"],
                Hint = "The main constructor is where the chain stops. Delete : this() from Ration(int meals).",
                Solution = """
                    var pack = new Ration();
                    var feast = new Ration(3);

                    Console.WriteLine($"Ration: {pack.Meals} meals");
                    Console.WriteLine($"Ration: {feast.Meals} meals");

                    class Ration
                    {
                        public int Meals { get; }

                        public Ration()
                            : this(5)
                        {
                        }

                        public Ration(int meals)
                        {
                            Meals = meals;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Defaults all the way down",
                Prompt = "Add two constructors that chain. `Quest(string title)` is given by `the notice board`. `Quest(string title, string giver)` pays 10 gold. Neither should set a property itself.",
                StarterCode = """
                    var rats = new Quest("Rat problem");
                    var ring = new Quest("Lost ring", "Old Hesk");
                    var bell = new Quest("The drowned bell", "Sister Wren", 45);

                    Console.WriteLine(rats.Describe());
                    Console.WriteLine(ring.Describe());
                    Console.WriteLine(bell.Describe());

                    class Quest
                    {
                        public string Title { get; }
                        public string Giver { get; }
                        public int Gold { get; }

                        public Quest(string title, string giver, int gold)
                        {
                            Title = title;
                            Giver = giver;
                            Gold = gold;
                        }

                        public string Describe() => $"{Title} ({Giver}): {Gold} gold";
                    }
                    """,
                ExpectedOutput = "Rat problem (the notice board): 10 gold\nLost ring (Old Hesk): 10 gold\nThe drowned bell (Sister Wren): 45 gold",
                MustContain = [": this("],
                Hint = "Quest(string title) can chain to the two-parameter one, which chains to the main one. Each link adds one default.",
                Solution = """
                    var rats = new Quest("Rat problem");
                    var ring = new Quest("Lost ring", "Old Hesk");
                    var bell = new Quest("The drowned bell", "Sister Wren", 45);

                    Console.WriteLine(rats.Describe());
                    Console.WriteLine(ring.Describe());
                    Console.WriteLine(bell.Describe());

                    class Quest
                    {
                        public string Title { get; }
                        public string Giver { get; }
                        public int Gold { get; }

                        public Quest(string title)
                            : this(title, "the notice board")
                        {
                        }

                        public Quest(string title, string giver)
                            : this(title, giver, 10)
                        {
                        }

                        public Quest(string title, string giver, int gold)
                        {
                            Title = title;
                            Giver = giver;
                            Gold = gold;
                        }

                        public string Describe() => $"{Title} ({Giver}): {Gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Light the forge",
                Prompt = """
                    Give `Forge` three chained constructors, so that `new Forge()` prints exactly:

                    ```
                    Lighting the coals
                    Heating to 900
                    Ready to smith
                    ```

                    - `Forge(int heat, string fuel)` is the main one. It stores the heat in a get-only `Heat` property and prints `Lighting the` and the fuel.
                    - `Forge(int heat)` chains to it with `"coals"`, then prints `Heating to` and the heat.
                    - `Forge()` chains with 900, then prints `Ready to smith`.

                    Each constructor prints only its own line, using its parameters rather than typing the values out.
                    """,
                StarterCode = """
                    new Forge();

                    class Forge
                    {
                    }
                    """,
                ExpectedOutput = "Lighting the coals\nHeating to 900\nReady to smith",
                MustContain = [": this("],
                MustNotContain = ["Heating to 900", "Lighting the coals"],
                Hint = "Write the main constructor first. The body that prints last belongs to the constructor that was called first.",
                Solution = """
                    new Forge();

                    class Forge
                    {
                        public int Heat { get; }

                        public Forge()
                            : this(900)
                        {
                            Console.WriteLine("Ready to smith");
                        }

                        public Forge(int heat)
                            : this(heat, "coals")
                        {
                            Console.WriteLine($"Heating to {heat}");
                        }

                        public Forge(int heat, string fuel)
                        {
                            Heat = heat;
                            Console.WriteLine($"Lighting the {fuel}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Budgets in one place",
                Prompt = """
                    An item's stat budget is `level × rarity multiplier × slot weight`, rounded down. Multipliers: `Common` 1.0, `Uncommon` 1.35, `Rare` 1.8. Slot weights: `weapon` 1.6, `chest` 1.2.

                    1. In the main constructor, work out the multiplier and the weight with switch expressions (lesson 1.12.2), and store the budget as an `int`.
                    2. Add `Item(string name, int level, string rarity)`, which chains with the slot `chest`.
                    3. Add `Item(string name, int level)`, which chains with the rarity `Common`.
                    """,
                StarterCode = """
                    var staff = new Item("Ashwood staff", 15, "Rare", "weapon");
                    var vest = new Item("Padded vest", 10, "Uncommon");
                    var tunic = new Item("Rough tunic", 7);

                    Console.WriteLine(staff.Describe());
                    Console.WriteLine(vest.Describe());
                    Console.WriteLine(tunic.Describe());

                    class Item
                    {
                        public string Name { get; }
                        public int Budget { get; }

                        public Item(string name, int level, string rarity, string slot)
                        {
                            Name = name;
                            // Work out Budget here.
                        }

                        public string Describe() => $"{Name}: {Budget} stat points";
                    }
                    """,
                ExpectedOutput = "Ashwood staff: 43 stat points\nPadded vest: 16 stat points\nRough tunic: 8 stat points",
                MustContain = [": this("],
                MustNotContain = ["43"],
                Hint = "rarity switch { \"Uncommon\" => 1.35, \"Rare\" => 1.8, _ => 1.0 } gives the multiplier. Multiply everything as doubles, then cast with (int), which rounds down for positive numbers.",
                Solution = """
                    var staff = new Item("Ashwood staff", 15, "Rare", "weapon");
                    var vest = new Item("Padded vest", 10, "Uncommon");
                    var tunic = new Item("Rough tunic", 7);

                    Console.WriteLine(staff.Describe());
                    Console.WriteLine(vest.Describe());
                    Console.WriteLine(tunic.Describe());

                    class Item
                    {
                        public string Name { get; }
                        public int Budget { get; }

                        public Item(string name, int level)
                            : this(name, level, "Common")
                        {
                        }

                        public Item(string name, int level, string rarity)
                            : this(name, level, rarity, "chest")
                        {
                        }

                        public Item(string name, int level, string rarity, string slot)
                        {
                            Name = name;

                            double multiplier = rarity switch
                            {
                                "Uncommon" => 1.35,
                                "Rare" => 1.8,
                                _ => 1.0,
                            };
                            double weight = slot switch
                            {
                                "weapon" => 1.6,
                                _ => 1.2,
                            };

                            Budget = (int)(level * multiplier * weight);
                        }

                        public string Describe() => $"{Name}: {Budget} stat points";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.3.d1",
                Prompt = "This should print `Camp with 2 tents`. The compiler says **CS0516**: constructor `Camp.Camp()` cannot call itself.",
                BrokenCode = """
                    var camp = new Camp();
                    Console.WriteLine($"Camp with {camp.Tents} tents");

                    class Camp
                    {
                        public int Tents { get; }

                        public Camp()
                            : this()
                        {
                        }

                        public Camp(int tents)
                        {
                            Tents = tents;
                        }
                    }
                    """,
                ExpectedOutput = "Camp with 2 tents",
                Hint = "this() with no arguments means the parameterless constructor, the one doing the calling. Pass a number of tents to reach the other one.",
                Solution = """
                    var camp = new Camp();
                    Console.WriteLine($"Camp with {camp.Tents} tents");

                    class Camp
                    {
                        public int Tents { get; }

                        public Camp()
                            : this(2)
                        {
                        }

                        public Camp(int tents)
                        {
                            Tents = tents;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.3.d2",
                Prompt = "This should print `Wolf (level 1): 45 HP`, but the wolf comes out at level 45 with 1 HP.",
                BrokenCode = """
                    var wolf = new Monster("Wolf", 45);
                    Console.WriteLine(wolf.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health)
                            : this(name, 1, health)
                        {
                        }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Wolf (level 1): 45 HP",
                Hint = "this(...) matches arguments to parameters by position, just like new. Compare the order in the chain with the main constructor's parameters.",
                Solution = """
                    var wolf = new Monster("Wolf", 45);
                    Console.WriteLine(wolf.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health)
                            : this(name, health, 1)
                        {
                        }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `: this(name, 1)` after a constructor's parameter list do?",
                null,
                ["Runs another constructor of the same class first, with those arguments", "Creates a second object", "Calls a method named this", "Sets the property called name to 1"],
                0,
                "It's a constructor initializer. The other constructor runs on the same object before this constructor's body."),
            new QuizQuestion(
                "`Hero(string name)` chains to `Hero(string name, int level)`. When you call `new Hero(\"Ayla\")`, whose body runs first?",
                null,
                ["Hero(string name, int level)'s body, then Hero(string name)'s", "Hero(string name)'s body, then the other one's", "Only Hero(string name)'s body", "Only Hero(string name, int level)'s body"],
                0,
                "The chained constructor runs completely first. The caller's body runs after it."),
            new QuizQuestion(
                "Three constructors chain together. How many objects does one `new` create?",
                null,
                ["One", "Three", "Two", "One per this(...) call, plus one"],
                0,
                "Chaining calls other constructors on the same object. One new always makes exactly one object."),
            new QuizQuestion(
                "Why chain constructors instead of copying the assignments into each one?",
                null,
                ["Setup and rules live in one place, so no way of creating the object can skip them", "Chained constructors run faster", "C# doesn't allow the same assignment in two constructors", "It lets each constructor make its own object"],
                0,
                "With one main constructor, a rule like \"damage is at least 1\" is written once and applies to every way of creating the object."),
            new QuizQuestion(
                "What does CS0768 mean?",
                null,
                ["Constructors call each other in a loop", "A constructor calls itself directly", "A constructor chains to two others", "A chained call has too many arguments"],
                0,
                "CS0768 is a loop through other constructors. A constructor that calls itself directly is CS0516."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.3.c1", "What does : this(...) do?", "It makes a constructor run another constructor of the same class first, on the same object, before its own body."),
            new RecapCard("2.3.3.c2", "In a chain, which body runs first?", "The one at the end of the chain. Each caller's body runs after the constructor it chained to has finished."),
            new RecapCard("2.3.3.c3", "Where do initializers run when constructors chain?", "Once, in the constructor that doesn't chain with this(...). The others don't get a copy."),
            new RecapCard("2.3.3.c4", "CS0516 vs CS0768", "CS0516: a constructor chains to itself. CS0768: constructors chain to each other in a loop."),
        ],
    };

    private static LessonContent PrimaryConstructors() => new()
    {
        LessonId = "2.3.4",
        Concept = """
            Many classes have a constructor that does nothing but copy its parameters into properties. A **primary constructor** lets you write those parameters once, straight after the class name:

            ```
            class Hero(string name, int level)
            {
                public string Name { get; } = name;
                public int Level { get; } = level;
            }
            ```

            `new Hero("Ayla", 3)` works exactly as before. There's no separate constructor to write, and the first line of the class tells you what it needs to exist.

            **An everyday analogy.** A recipe card lists its ingredients at the top. Every step below can use them by name, without first saying "take the flour you were given and put it in a bowl".

            **The parameters are in scope across the whole class.** You can use them in two ways:

            - **To initialise members**, as above, or with a calculation: `public int Health { get; } = 50 + level * 14;`. The value is copied once, when the object is created.
            - **Directly inside methods and properties**: `public string Describe() => $"{name} is level {level}";`. Then C# keeps the parameter for the object's whole life.

            **They're parameters, not properties.** Code outside the class can't see them: `hero.name` is error **CS1061**. To expose a value, declare a property initialised from the parameter, as `Name` is above. Inside the class, they're written in camelCase like any parameter.

            **They can change.** A method can assign to a parameter it uses, and later calls see the new value. That's handy for state like health. If a value shouldn't change, copy it into a get-only property instead.

            **Other constructors must chain to it.** A class with a primary constructor can have more constructors, but every one of them must call it with `: this(...)`, directly or through another. Leave that out and you get error **CS8862**. There's no free parameterless constructor either.

            **One job per parameter.** If a parameter both initialises a property and is used inside a method, you end up with two copies that can drift apart: the property keeps its first value while the other copy changes. C# warns you with **CS9124**.

            **When to use them.** Primary constructors suit small classes that mostly keep what they're given, and classes that receive helpers to work with, which you'll see in unit 10.6. When creating an object takes several steps of checking and working out, a normal constructor body is often clearer.

            Primary constructors came to classes in C# 12. You'll meet them again on records in unit 2.9, where they behave differently: there, each parameter automatically becomes a public property.

            **The errors to know:** **CS1061** (using a parameter from outside the class), **CS8862** (another constructor that doesn't chain), **CS7036** (calling `new` without the primary constructor's arguments) and warning **CS9124** (a parameter with two copies).
            """,
        UnderTheHood = """
            The compiler turns a primary constructor into an ordinary constructor with the same parameters. What it does with each parameter depends on how you used it.

            - **Used only in initializers:** nothing extra. The initializers run inside the constructor, where the parameter is available, exactly like a normal constructor's parameter.
            - **Used in a method, property or other member:** the compiler adds a hidden private field to the class, with a name you can't type, and copies the parameter into it when the object is created. Every use of the parameter in a member reads or writes that field. This is called **capturing** the parameter.

            That's why a captured parameter can change and remember the change: it's really a field. It's also why CS9124 exists. A parameter that's captured **and** used in an initializer is copied twice, once into the hidden field and once into the property, and from then on the two copies are separate.

            Compare these two classes. Both compile to a class with a constructor, but only the second gets a hidden field:

            ```
            class Torch(int hours)
            {
                public int Hours { get; } = hours;
            }

            class Lantern(int hours)
            {
                public string Describe() => $"{hours} hours";
            }
            ```

            Any other constructor must chain to the primary one because the primary constructor is where the hidden fields are filled and the initializers run. Making every path go through it guarantees that setup always happens.
            """,
        Examples =
        [
            new WorkedExample(
                "Parameters that initialise properties",
                """
                var ayla = new Hero("Ayla", 3);
                Console.WriteLine($"{ayla.Name}, level {ayla.Level}, {ayla.Health} HP");

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                    public int Health { get; } = 50 + level * 14;
                }
                """,
                """
                - `class Hero(string name, int level)` declares the class and its primary constructor in one line.
                - Each property's initializer uses the parameters. `Health` is worked out: `50 + 3 × 14` is 92.
                - `new Hero("Ayla", 3)` passes the arguments exactly as it would to a normal constructor.

                It prints `Ayla, level 3, 92 HP`.

                Compare it with lesson 2.3.1's version: the same class in about half the lines. Try adding `Console.WriteLine(ayla.name);` and read the CS1061 error: `name` is a parameter, not a member.
                """),
            new WorkedExample(
                "A parameter that lives as long as the object",
                """
                var wolf = new Monster("Grey wolf", 40);
                wolf.TakeHit(15);
                wolf.TakeHit(30);

                class Monster(string name, int health)
                {
                    public void TakeHit(int damage)
                    {
                        health = Math.Max(0, health - damage);
                        Console.WriteLine($"{name} takes {damage} damage, {health} HP left");
                    }
                }
                """,
                """
                `TakeHit` uses `name` and `health` directly, so C# captures both: they're kept with the object.

                - The first hit takes `health` from 40 to 25.
                - The second call sees 25, not 40, because the change was stored. 25 − 30 is below zero, so `Math.Max` keeps it at 0.

                It prints `Grey wolf takes 15 damage, 25 HP left`, then `Grey wolf takes 30 damage, 0 HP left`.

                Notice there are no properties at all. Nothing outside can read the wolf's health, which is fine for a class that only needs to report it. Try adding a third hit and check the health stays at 0.
                """),
            new WorkedExample(
                "Another constructor chains to the primary one",
                """
                var torch = new Torch();
                var lamp = new Torch(10);

                Console.WriteLine(torch.Describe());
                Console.WriteLine(lamp.Describe());

                class Torch(int hours)
                {
                    public Torch()
                        : this(4)
                    {
                    }

                    public string Describe() => $"Burns for {hours} hours";
                }
                """,
                """
                A class with a primary constructor has no free parameterless constructor, so `new Torch()` only works because one is written here.

                - `public Torch()` must chain to the primary constructor, and does: `: this(4)`.
                - `new Torch(10)` calls the primary constructor directly.

                It prints `Burns for 4 hours`, then `Burns for 10 hours`.

                Try deleting the line `: this(4)`. The compiler stops you with CS8862, because the primary constructor would never run.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quiver = new Quiver(10);
                quiver.Shoot();
                quiver.Shoot();
                quiver.Shoot();
                Console.WriteLine(quiver.Show());

                class Quiver(int arrows)
                {
                    public void Shoot() => arrows--;
                    public string Show() => $"Arrows left: {arrows}";
                }
                """,
                "What does this print?",
                ["Arrows left: 7", "Arrows left: 10", "Error: parameters can't be changed", "Arrows left: 9"],
                0,
                "arrows is captured, so it's stored with the object. Each Shoot takes one away, and Show sees the result of all three."),
            new PredictQuestion(
                """
                var hero = new Hero(5);
                hero.LevelUp();
                Console.WriteLine($"Level {hero.Level}, {hero.Health} HP");

                class Hero(int level)
                {
                    public int Level { get; private set; } = level;
                    public int Health { get; } = 50 + level * 14;

                    public void LevelUp() => Level++;
                }
                """,
                "What does this print?",
                ["Level 6, 120 HP", "Level 6, 134 HP", "Level 5, 120 HP", "Error: level is used twice"],
                0,
                "Both initializers ran once, when the hero was created at level 5. LevelUp changes the Level property, but Health was already worked out."),
            new PredictQuestion(
                """
                var chest = new Chest(30);
                Console.WriteLine(chest.gold);

                class Chest(int gold)
                {
                    public int Gold { get; } = gold;
                }
                """,
                "What happens?",
                ["Error CS1061: Chest has no member called gold", "It prints 30", "It prints 0", "Error CS0103: the name gold doesn't exist"],
                0,
                "gold is a constructor parameter, not a member, so outside code can't see it. chest.Gold, with a capital G, is the property."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it primary",
                Prompt = "Rewrite `Potion` with a primary constructor: put the parameters after the class name, initialise the two properties from them, and delete the old constructor. The output stays `Minor potion heals 25`.",
                StarterCode = """
                    var potion = new Potion("Minor potion", 25);
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
                ExpectedOutput = "Minor potion heals 25",
                MustContain = ["class Potion("],
                MustNotContain = ["public Potion("],
                Hint = "class Potion(string name, int heal), then public string Name { get; } = name; and the same for Heal.",
                Solution = """
                    var potion = new Potion("Minor potion", 25);
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}");

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Use them in a method",
                Prompt = "Add an `Introduce()` method that returns text like `Tamsin the Fighter`, using the primary constructor's parameters directly.",
                StarterCode = """
                    var tamsin = new Companion("Tamsin", "Fighter");
                    var orrin = new Companion("Orrin", "Healer");

                    Console.WriteLine(tamsin.Introduce());
                    Console.WriteLine(orrin.Introduce());

                    class Companion(string name, string role)
                    {
                        // Add an Introduce method that uses name and role.
                    }
                    """,
                ExpectedOutput = "Tamsin the Fighter\nOrrin the Healer",
                MustContain = ["class Companion(string name, string role)"],
                Hint = "public string Introduce() => an interpolated string with name and role in it.",
                Solution = """
                    var tamsin = new Companion("Tamsin", "Fighter");
                    var orrin = new Companion("Orrin", "Healer");

                    Console.WriteLine(tamsin.Introduce());
                    Console.WriteLine(orrin.Introduce());

                    class Companion(string name, string role)
                    {
                        public string Introduce() => $"{name} the {role}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Check on the way in",
                Prompt = "Levels run from 1 to 60. Change the `Level` initializer so it keeps the level in that range with `Math.Clamp`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 0);
                    var bram = new Hero("Bram", 75);
                    var cass = new Hero("Cass", 12);

                    Console.WriteLine($"{ayla.Name}: level {ayla.Level}");
                    Console.WriteLine($"{bram.Name}: level {bram.Level}");
                    Console.WriteLine($"{cass.Name}: level {cass.Level}");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Ayla: level 1\nBram: level 60\nCass: level 12",
                MustContain = ["Math.Clamp"],
                Hint = "An initializer can be any expression that uses the parameters: = Math.Clamp(level, 1, 60);",
                Solution = """
                    var ayla = new Hero("Ayla", 0);
                    var bram = new Hero("Bram", 75);
                    var cass = new Hero("Cass", 12);

                    Console.WriteLine($"{ayla.Name}: level {ayla.Level}");
                    Console.WriteLine($"{bram.Name}: level {bram.Level}");
                    Console.WriteLine($"{cass.Name}: level {cass.Level}");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = Math.Clamp(level, 1, 60);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "A stranger at the gate",
                Prompt = "Line 1 fails with **CS7036**: a class with a primary constructor has no free parameterless one. Add a parameterless constructor that chains to the primary one, making a level 1 hero called `Stranger`.",
                StarterCode = """
                    var stranger = new Hero();
                    var ayla = new Hero("Ayla", 4);

                    Console.WriteLine(stranger.Describe());
                    Console.WriteLine(ayla.Describe());

                    class Hero(string name, int level)
                    {
                        public string Describe() => $"{name}: level {level}";
                    }
                    """,
                ExpectedOutput = "Stranger: level 1\nAyla: level 4",
                MustContain = [": this("],
                Hint = "public Hero(), then : this(\"Stranger\", 1) on the next line, then an empty body.",
                Solution = """
                    var stranger = new Hero();
                    var ayla = new Hero("Ayla", 4);

                    Console.WriteLine(stranger.Describe());
                    Console.WriteLine(ayla.Describe());

                    class Hero(string name, int level)
                    {
                        public Hero()
                            : this("Stranger", 1)
                        {
                        }

                        public string Describe() => $"{name}: level {level}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Arrows that run out",
                Prompt = "Add a `Shoot()` method. If there are arrows left, it takes one away and prints `Twang! Arrows left:` and the number. If there are none, it prints `The quiver is empty`. Change the `arrows` parameter itself: it remembers its value between calls.",
                StarterCode = """
                    var quiver = new Quiver(2);
                    quiver.Shoot();
                    quiver.Shoot();
                    quiver.Shoot();

                    class Quiver(int arrows)
                    {
                        // Add a Shoot method.
                    }
                    """,
                ExpectedOutput = "Twang! Arrows left: 1\nTwang! Arrows left: 0\nThe quiver is empty",
                MustContain = ["class Quiver(int arrows)"],
                Hint = "Check arrows == 0 first and return early (a guard clause, lesson 1.12.5). Otherwise arrows--, then print.",
                Solution = """
                    var quiver = new Quiver(2);
                    quiver.Shoot();
                    quiver.Shoot();
                    quiver.Shoot();

                    class Quiver(int arrows)
                    {
                        public void Shoot()
                        {
                            if (arrows == 0)
                            {
                                Console.WriteLine("The quiver is empty");
                                return;
                            }

                            arrows--;
                            Console.WriteLine($"Twang! Arrows left: {arrows}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e6",
                Tier = ExerciseTier.Core,
                Title = "Read it from outside",
                Prompt = "Line 2 fails with **CS1061**: `Chest` does not contain a definition for `gold`. A primary constructor's parameters aren't visible outside the class. Add a get-only `Gold` property initialised from the parameter, and use it on line 2.",
                StarterCode = """
                    var chest = new Chest(30);
                    Console.WriteLine($"The chest holds {chest.gold} gold");

                    class Chest(int gold)
                    {
                    }
                    """,
                ExpectedOutput = "The chest holds 30 gold",
                MustContain = ["public int Gold"],
                Hint = "public int Gold { get; } = gold; inside the class, then chest.Gold with a capital G.",
                Solution = """
                    var chest = new Chest(30);
                    Console.WriteLine($"The chest holds {chest.Gold} gold");

                    class Chest(int gold)
                    {
                        public int Gold { get; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Health that starts full",
                Prompt = """
                    Fill in `Monster` so the program prints `Grey wolf: 25/40 HP`, then `Grey wolf: 0/40 HP`.

                    - `MaxHealth` is a get-only property initialised from `maxHealth`.
                    - `Health` has a private setter and also starts at `maxHealth`.
                    - `TakeHit(damage)` lowers `Health`, never below 0, and prints the name, `Health` and `MaxHealth`.

                    Use `maxHealth` only in initializers and `name` only in the method, so no parameter has two copies.
                    """,
                StarterCode = """
                    var wolf = new Monster("Grey wolf", 40);
                    wolf.TakeHit(15);
                    wolf.TakeHit(30);

                    class Monster(string name, int maxHealth)
                    {
                        // Add MaxHealth, Health and TakeHit.
                    }
                    """,
                ExpectedOutput = "Grey wolf: 25/40 HP\nGrey wolf: 0/40 HP",
                MustContain = ["class Monster(string name, int maxHealth)"],
                Hint = "Two properties can both be initialised from the same parameter. In TakeHit, Health = Math.Max(0, Health - damage);",
                Solution = """
                    var wolf = new Monster("Grey wolf", 40);
                    wolf.TakeHit(15);
                    wolf.TakeHit(30);

                    class Monster(string name, int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"{name}: {Health}/{MaxHealth} HP");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Trim the ceremony",
                Prompt = """
                    Rewrite `Hero` with a primary constructor that takes `name`, `level` and `vigour`, and delete the old constructor and the `_name` field.

                    - Keep `_health` as a field, initialised from `level` and `vigour`.
                    - Use `name` directly in `Status()`.

                    The output stays `Ayla: 47 HP`. Each parameter should either initialise something or be captured, never both, so there's no CS9124 warning.
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 3, 2);
                    ayla.TakeHit(40);
                    ayla.TakeHit(25);
                    Console.WriteLine(ayla.Status());

                    class Hero
                    {
                        private readonly string _name;
                        private int _health;

                        public Hero(string name, int level, int vigour)
                        {
                            _name = name;
                            _health = 50 + level * 14 + vigour * 10;
                        }

                        public void TakeHit(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                        }

                        public string Status() => $"{_name}: {_health} HP";
                    }
                    """,
                ExpectedOutput = "Ayla: 47 HP",
                MustContain = ["class Hero(string name, int level, int vigour)"],
                MustNotContain = ["public Hero(", "_name"],
                Hint = "A field can have an initializer that uses the parameters: private int _health = 50 + level * 14 + vigour * 10;",
                Solution = """
                    var ayla = new Hero("Ayla", 3, 2);
                    ayla.TakeHit(40);
                    ayla.TakeHit(25);
                    Console.WriteLine(ayla.Status());

                    class Hero(string name, int level, int vigour)
                    {
                        private int _health = 50 + level * 14 + vigour * 10;

                        public void TakeHit(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                        }

                        public string Status() => $"{name}: {_health} HP";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.4.d1",
                Prompt = "This should print `Ayla`. The compiler says **CS0236**: a field initializer cannot reference the non-static field, method, or property `Hero.Name`.",
                BrokenCode = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero.Name);

                    class Hero(string name)
                    {
                        public string Name { get; } = Name;
                    }
                    """,
                ExpectedOutput = "Ayla",
                Hint = "C# is case-sensitive. Name is the property being declared; the parameter is name.",
                Solution = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero.Name);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.4.d2",
                Prompt = "This should print `Gold: 70`, but it prints `Gold: 100`. The compiler warns **CS9124**: parameter `gold` is captured into the state of the enclosing type and its value is also used to initialize a field, property, or event.",
                BrokenCode = """
                    var purse = new Purse(100);
                    purse.Spend(30);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; } = gold;

                        public void Spend(int amount)
                        {
                            gold -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 70",
                Hint = "There are two copies of the gold: the Gold property, set once, and the captured parameter, which Spend changes. Keep one: give Gold a private setter and spend from it.",
                Solution = """
                    var purse = new Purse(100);
                    purse.Spend(30);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount)
                        {
                            Gold -= amount;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.4.d3",
                Prompt = "This should print `Oil: 3`, then `Oil: 8`. The compiler says **CS8862**: a constructor declared in a type with parameter list must have 'this' constructor initializer.",
                BrokenCode = """
                    var lantern = new Lantern();
                    var lamp = new Lantern(8);

                    Console.WriteLine(lantern.Describe());
                    Console.WriteLine(lamp.Describe());

                    class Lantern(int oil)
                    {
                        public Lantern()
                        {
                        }

                        public string Describe() => $"Oil: {oil}";
                    }
                    """,
                ExpectedOutput = "Oil: 3\nOil: 8",
                Hint = "Every other constructor must go through the primary one. Chain to it with 3 oil.",
                Solution = """
                    var lantern = new Lantern();
                    var lamp = new Lantern(8);

                    Console.WriteLine(lantern.Describe());
                    Console.WriteLine(lamp.Describe());

                    class Lantern(int oil)
                    {
                        public Lantern()
                            : this(3)
                        {
                        }

                        public string Describe() => $"Oil: {oil}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `class Hero(string name)`, what is `name`?",
                null,
                ["A constructor parameter that the whole class body can use", "A public property", "A public field", "A local variable in the top-level statements"],
                0,
                "It's a parameter of the primary constructor. It's in scope inside the class, but it isn't a member, so outside code can't see it."),
            new QuizQuestion(
                "A class has a primary constructor. What must every other constructor in it do?",
                null,
                ["Chain to it with : this(...)", "Take no parameters", "Be private", "Repeat the primary constructor's parameters"],
                0,
                "The primary constructor does the setup, so every path must go through it. Leaving out the chain is error CS8862."),
            new QuizQuestion(
                "How do you let code outside the class read a primary constructor parameter?",
                null,
                ["Declare a property initialised from it", "Write hero.name", "Put public in front of the parameter", "You can't, ever"],
                0,
                "public int Gold { get; } = gold; exposes the value as a property."),
            new QuizQuestion(
                "A method changes a captured primary constructor parameter. What do later calls see?",
                null,
                ["The changed value, because it's stored in a hidden field", "The original value every time", "Nothing: parameters can't be changed, so it doesn't compile", "Zero"],
                0,
                "A captured parameter lives in a hidden field for as long as the object, so changes stick."),
            new QuizQuestion(
                "What does warning CS9124 tell you?",
                null,
                ["A parameter is both captured and used in an initializer, so two copies can drift apart", "A parameter is never used", "The class needs a parameterless constructor", "A property has no setter"],
                0,
                "Give each parameter one job: initialise a member, or be used directly in members, not both."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.4.c1", "What is a primary constructor?", "A parameter list straight after the class name, as in class Hero(string name). The parameters are in scope across the whole class body."),
            new RecapCard("2.3.4.c2", "Are primary constructor parameters properties?", "No. They're parameters, invisible outside the class. Expose one with a property such as public string Name { get; } = name;"),
            new RecapCard("2.3.4.c3", "Other constructors in a class with a primary constructor?", "Each must chain to it with : this(...), or you get CS8862. There's no free parameterless constructor."),
            new RecapCard("2.3.4.c4", "What is capturing a parameter?", "Using a primary constructor parameter inside a member. C# keeps it in a hidden field, so it lasts as long as the object and can change."),
        ],
    };

    private static LessonContent ObjectInitializers() => new()
    {
        LessonId = "2.3.5",
        Concept = """
            An **object initializer** sets properties as part of the `new` expression, in braces after it:

            ```
            var potion = new Potion { Name = "Ember elixir", Heal = 80 };
            ```

            It's shorthand for creating the object and then assigning each property, but it reads as one step and keeps everything about the new object in one place.

            **An everyday analogy.** Ordering a cloak from a tailor: it's cut from the same pattern every time (the constructor), then you say "dark green, with silver clasps" for the choices you care about. Anything you don't mention stays standard.

            **How it works with constructors.** The constructor runs first. Then the initializer assigns its properties, in the order you wrote them. You can pass constructor arguments and use an initializer together:

            ```
            var wolf = new Monster("Grey wolf") { Health = 55 };
            ```

            With a parameterless constructor the brackets are optional: `new Potion { ... }` and `new Potion() { ... }` mean the same.

            **What an initializer can set.** Any property or field that the code creating the object is allowed to assign:

            - Properties with `set`.
            - Properties with `init` (lesson 2.2.4). An `init` property can be set by an initializer or a constructor, then never again. That gives you objects that are easy to create and can't be changed afterwards.
            - **Not** get-only properties (`{ get; }`): error **CS0200**. Only the class's own initializers and constructors can set those.
            - **Not** properties whose setter is private: error **CS0272**.

            **Required members.** Mark a property `required` (lesson 2.2.7) and every object initializer must set it, or you get error **CS9035**. That's a way to say "this must be given" without a constructor parameter.

            **Handy details:**

            - A comma after the last assignment is allowed, which keeps longer initializers tidy.
            - An array property can be set with a collection expression: `Loot = ["Wolf pelt", "Fang"]`.
            - An initializer can create an object inside an object: `Stats = new Stats { Might = 5 }`.
            - Target-typed `new` (lesson 2.1.8) works too: `Potion potion = new() { Heal = 25 };`.

            **Constructor or initializer?** Use constructor parameters for what an object can't exist without, and for values that need checking. A constructor can't check what an initializer sets, because the initializer runs after it. Use an initializer for optional extras that have a sensible default. Lesson 2.3.8 brings these choices together.

            **The errors to know:** **CS0200** (a get-only property), **CS0272** (a private setter), **CS8852** (an `init` property assigned after the object was created) and **CS9035** (a required member left out).
            """,
        UnderTheHood = """
            The compiler rewrites an object initializer into ordinary statements. This line:

            ```
            var potion = new Potion("Tonic") { Heal = 30, Price = 4 };
            ```

            becomes something like this:

            ```
            var temp = new Potion("Tonic");
            temp.Heal = 30;
            temp.Price = 4;
            var potion = temp;
            ```

            The hidden `temp` matters: your variable only receives the object after every assignment has run, so it never holds a half-set object.

            An `init` accessor is a real setter in the compiled code. What makes it special is a marker the compiler attaches to it (the type `IsExternalInit`). That marker tells C# to allow calls only while the object is being created: in an object initializer, in a constructor, or in another `init` accessor. Anywhere else, the compiler refuses with CS8852. The rule is checked when compiling, not when running.

            `required` is also a compile-time check. The compiler records which members are required, and checks every `new` against that list. A constructor that sets them itself can say so with the `[SetsRequiredMembers]` attribute, which you'll use in lesson 2.3.8.

            One subtle form: a nested initializer **without** `new`, such as `Stats = { Might = 5 }`, doesn't create anything. It sets properties on the object that `Stats` already holds. With `new Stats { ... }` you get a fresh object.
            """,
        Examples =
        [
            new WorkedExample(
                "Defaults, and only what's different",
                """
                var potion = new Potion { Name = "Minor potion", Heal = 25 };
                var elixir = new Potion { Name = "Ember elixir", Heal = 80, Price = 40 };

                Console.WriteLine($"{potion.Name}: heals {potion.Heal}, costs {potion.Price} gold");
                Console.WriteLine($"{elixir.Name}: heals {elixir.Heal}, costs {elixir.Price} gold");

                class Potion
                {
                    public string Name { get; init; } = "Potion";
                    public int Heal { get; init; } = 10;
                    public int Price { get; init; } = 5;
                }
                """,
                """
                `Potion` has no constructor, so C# gives it the default one. Every property has a default value from its initializer.

                - The first potion sets `Name` and `Heal`. `Price` keeps its default, 5.
                - The second sets all three.

                It prints `Minor potion: heals 25, costs 5 gold`, then `Ember elixir: heals 80, costs 40 gold`.

                Each object initializer says only what's different about that potion. The properties are `init`, so once created, a potion can't be changed. Try adding `potion.Heal = 50;` at the end and read the CS8852 error.
                """),
            new WorkedExample(
                "Constructor first, initializer second",
                """
                var wolf = new Monster("Grey wolf") { Health = 55, Family = "beast" };
                Console.WriteLine($"{wolf.Name} ({wolf.Family}): {wolf.Health} HP");

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; init; }
                    public string Family { get; init; } = "unknown";

                    public Monster(string name)
                    {
                        Name = name;
                        Health = 20;
                        Console.WriteLine($"The constructor sets {Name} to {Health} HP");
                    }
                }
                """,
                """
                This creates the wolf with a constructor argument **and** an object initializer.

                1. The constructor runs: `Name` becomes `Grey wolf`, `Health` becomes 20, and it prints `The constructor sets Grey wolf to 20 HP`.
                2. The initializer runs: `Health` becomes 55 and `Family` becomes `beast`.
                3. Line 2 prints `Grey wolf (beast): 55 HP`.

                `Name` is get-only, so only the constructor can set it. `Health` and `Family` are `init`, so the initializer can. Try adding `Name = "Wolf"` to the initializer and read the CS0200 error.
                """),
            new WorkedExample(
                "Required members",
                """
                var rats = new Quest { Id = "Z01-Q004", Title = "Rats in the cellar" };
                var pack = new Quest { Id = "Z01-Q009", Title = "The grey pack", Gold = 25 };

                Console.WriteLine($"{rats.Id} {rats.Title}: {rats.Gold} gold");
                Console.WriteLine($"{pack.Id} {pack.Title}: {pack.Gold} gold");

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                    public int Gold { get; init; } = 10;
                }
                """,
                """
                `Id` and `Title` are `required`, so every initializer must set them. `Gold` isn't, so it can be left at 10.

                It prints `Z01-Q004 Rats in the cellar: 10 gold`, then `Z01-Q009 The grey pack: 25 gold`.

                The ids tell the truth: `Z01-Q004` is zone 1, quest 4. Try removing `Id = "Z01-Q004", ` from the first line. The compiler refuses with CS9035, long before anyone plays the game.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var cat = new Pet("Soot") { Mood = "wary" };
                Console.WriteLine($"{cat.Name} is {cat.Mood}");

                class Pet
                {
                    public string Name { get; }
                    public string Mood { get; init; }

                    public Pet(string name)
                    {
                        Name = name;
                        Mood = "calm";
                    }
                }
                """,
                "What does this print?",
                ["Soot is wary", "Soot is calm", "Error: Mood is set twice", "Error CS8852"],
                0,
                "The constructor sets Mood to calm, then the initializer runs and sets it to wary. An init property can be set by both while the object is being created."),
            new PredictQuestion(
                """
                var hero = new Hero { Name = "Ayla" };

                class Hero
                {
                    public string Name { get; } = "Nobody";
                }
                """,
                "What happens?",
                ["Error CS0200: Name is read only", "It makes a hero called Ayla", "It makes a hero called Nobody", "Error CS9035"],
                0,
                "A get-only property can only be set by its initializer or a constructor. An object initializer runs outside the class, so it can't."),
            new PredictQuestion(
                """
                var potion = new Potion { Heal = 25 };
                potion.Heal = 50;
                Console.WriteLine(potion.Heal);

                class Potion
                {
                    public int Heal { get; init; }
                }
                """,
                "What happens?",
                ["Error CS8852 on line 2", "It prints 50", "It prints 25", "Error CS0200 on line 1"],
                0,
                "init allows the assignment in the object initializer on line 1, but not afterwards."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "All at once",
                Prompt = "Replace the three lines that create and fill `sword` with a single `new` that uses an object initializer.",
                StarterCode = """
                    var sword = new Weapon();
                    sword.Name = "Iron sword";
                    sword.Damage = 9;

                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");

                    class Weapon
                    {
                        public string Name { get; set; } = "";
                        public int Damage { get; set; }
                    }
                    """,
                ExpectedOutput = "Iron sword: 9 damage",
                MustNotContain = ["sword.Name =", "sword.Damage ="],
                Hint = "new Weapon { Name = ..., Damage = ... } sets both properties as part of creating the object.",
                Solution = """
                    var sword = new Weapon { Name = "Iron sword", Damage = 9 };

                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");

                    class Weapon
                    {
                        public string Name { get; set; } = "";
                        public int Damage { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Set once",
                Prompt = "A hero's name and title should be set when the hero is created and never change after. Swap both `set` accessors for `init`. The object initializer keeps working.",
                StarterCode = """
                    var hero = new Hero { Name = "Ayla", Title = "the Bold" };
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public string Title { get; set; } = "";
                    }
                    """,
                ExpectedOutput = "Ayla the Bold",
                MustContain = ["init;"],
                MustNotContain = ["set;"],
                Hint = "Change { get; set; } to { get; init; } on both properties.",
                Solution = """
                    var hero = new Hero { Name = "Ayla", Title = "the Bold" };
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Constructor first, extras after",
                Prompt = "Create `boar` where the comment says: a `Monster` called `Boar`, with its health set to 60 by an object initializer.",
                StarterCode = """
                    var rat = new Monster("Rat");
                    // Create boar here.

                    Console.WriteLine(boar.Describe());
                    Console.WriteLine(rat.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; init; } = 20;

                        public Monster(string name)
                        {
                            Name = name;
                        }

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
                ExpectedOutput = "Boar: 60 HP\nRat: 20 HP",
                MustContain = ["Health = 60"],
                Hint = "Pass the name to the constructor in brackets, then add { Health = 60 } after them.",
                Solution = """
                    var rat = new Monster("Rat");
                    var boar = new Monster("Boar") { Health = 60 };

                    Console.WriteLine(boar.Describe());
                    Console.WriteLine(rat.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; init; } = 20;

                        public Monster(string name)
                        {
                            Name = name;
                        }

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold comes from earning",
                Prompt = "The compiler says **CS0272**: the property `Hero.Gold` cannot be used in this context because the set accessor is inaccessible. That's on purpose: gold should only change through `Earn`. Leave the private setter alone. Take `Gold` out of the initializer and call `Earn(50)` instead.",
                StarterCode = """
                    var hero = new Hero { Name = "Ayla", Gold = 50 };
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Gold { get; private set; }

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla has 50 gold",
                MustContain = ["private set;", "Earn(50)"],
                MustNotContain = ["Gold = 50"],
                Hint = "The initializer keeps Name = \"Ayla\". On the next line, call hero.Earn(50);",
                Solution = """
                    var hero = new Hero { Name = "Ayla" };
                    hero.Earn(50);
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Gold { get; private set; }

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Required means required",
                Prompt = "The compiler says **CS9035**: required member `Quest.Id` must be set in the object initializer or attribute constructor. Give the quest the id `Z02-Q001`.",
                StarterCode = """
                    var quest = new Quest { Title = "Wolves at the mill" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
                ExpectedOutput = "Z02-Q001: Wolves at the mill",
                MustContain = ["required string Id"],
                Hint = "Add Id = \"Z02-Q001\" to the object initializer, separated from Title by a comma.",
                Solution = """
                    var quest = new Quest { Id = "Z02-Q001", Title = "Wolves at the mill" };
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
                Id = "2.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A bag of drops",
                Prompt = "The wolf drops nothing yet. Add its loot to the object initializer with a collection expression: `Wolf pelt` and `Fang`.",
                StarterCode = """
                    var wolf = new Monster { Name = "Grey wolf" };
                    Console.WriteLine($"{wolf.Name} drops: {string.Join(", ", wolf.Loot)}");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string[] Loot { get; init; } = [];
                    }
                    """,
                ExpectedOutput = "Grey wolf drops: Wolf pelt, Fang",
                MustContain = ["Loot = ["],
                Hint = "A collection expression is a list in square brackets: Loot = [\"Wolf pelt\", \"Fang\"].",
                Solution = """
                    var wolf = new Monster { Name = "Grey wolf", Loot = ["Wolf pelt", "Fang"] };
                    Console.WriteLine($"{wolf.Name} drops: {string.Join(", ", wolf.Loot)}");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public string[] Loot { get; init; } = [];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Objects inside objects",
                Prompt = "Create a hero called `Ayla` whose `Stats` has Might 5 and Vigour 3, all in one object initializer with a nested `new Stats { ... }`, then print her `Describe()`.",
                StarterCode = """
                    // Create Ayla here, then print her.

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public Stats Stats { get; init; } = new Stats();

                        public string Describe() => $"{Name}: Might {Stats.Might}, Vigour {Stats.Vigour}";
                    }

                    class Stats
                    {
                        public int Might { get; init; }
                        public int Vigour { get; init; }
                    }
                    """,
                ExpectedOutput = "Ayla: Might 5, Vigour 3",
                MustContain = ["new Stats {"],
                Hint = "The value of Stats in the hero's initializer is itself a new with an initializer: Stats = new Stats { Might = 5, Vigour = 3 }.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Stats = new Stats { Might = 5, Vigour = 3 } };
                    Console.WriteLine(ayla.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public Stats Stats { get; init; } = new Stats();

                        public string Describe() => $"{Name}: Might {Stats.Might}, Vigour {Stats.Vigour}";
                    }

                    class Stats
                    {
                        public int Might { get; init; }
                        public int Vigour { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Supplies for the road",
                Prompt = """
                    Write an `Item` class with three init-only properties: `Name` (default empty), `Price` (default 1) and `Count` (default 1), plus a computed `Cost` property: price times count.

                    Fill an `Item[]` array with three items, setting only what differs from the defaults:

                    - `Inn night`: nothing else.
                    - `Rope`: price 2, count 3.
                    - `Lantern oil`: price 4, count 2.

                    Loop through the array, print each item as `Rope x3: 6 gold`, then print `Total: 15 gold`.
                    """,
                StarterCode = "// Write the Item class, fill the bag and print the bill.\n",
                ExpectedOutput = "Inn night x1: 1 gold\nRope x3: 6 gold\nLantern oil x2: 8 gold\nTotal: 15 gold",
                MustNotContain = ["15"],
                Hint = "Item[] bag = [new Item { Name = \"Inn night\" }, ...]; then a foreach that prints each line and adds item.Cost to a running total.",
                Solution = """
                    Item[] bag =
                    [
                        new Item { Name = "Inn night" },
                        new Item { Name = "Rope", Price = 2, Count = 3 },
                        new Item { Name = "Lantern oil", Price = 4, Count = 2 }
                    ];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        Console.WriteLine($"{item.Name} x{item.Count}: {item.Cost} gold");
                        total += item.Cost;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; } = 1;
                        public int Count { get; init; } = 1;
                        public int Cost => Price * Count;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.5.d1",
                Prompt = "This should print `Ayla Wolfbane`. The compiler says **CS8852**: init-only property or indexer `Hero.Title` can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.",
                BrokenCode = """
                    var hero = new Hero { Name = "Ayla" };
                    hero.Title = "Wolfbane";
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Ayla Wolfbane",
                Hint = "Title can only be set while the hero is being created. Move it into the object initializer.",
                Solution = """
                    var hero = new Hero { Name = "Ayla", Title = "Wolfbane" };
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.5.d2",
                Prompt = "Potions heal at most 100, and the constructor clamps `Heal` to make sure. Yet this prints `Heals 500` instead of `Heals 100`.",
                BrokenCode = """
                    var potion = new Potion { Heal = 500 };
                    Console.WriteLine($"Heals {potion.Heal}");

                    class Potion
                    {
                        public int Heal { get; init; } = 10;

                        public Potion()
                        {
                            Heal = Math.Clamp(Heal, 1, 100);
                        }
                    }
                    """,
                ExpectedOutput = "Heals 100",
                Hint = "The constructor runs before the initializer, so it clamps the default 10, and then the initializer sets 500. A value that must be checked belongs in a constructor parameter.",
                Solution = """
                    var potion = new Potion(500);
                    Console.WriteLine($"Heals {potion.Heal}");

                    class Potion
                    {
                        public int Heal { get; }

                        public Potion(int heal)
                        {
                            Heal = Math.Clamp(heal, 1, 100);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `new Monster(\"Wolf\") { Health = 55 }`, what runs first?",
                null,
                ["The constructor, then the Health assignment", "The Health assignment, then the constructor", "Both at the same time", "Only the initializer: the constructor is skipped"],
                0,
                "new always runs a constructor first. The object initializer's assignments follow, in the order written."),
            new QuizQuestion(
                "Which property can an object initializer not set?",
                null,
                ["public int Level { get; }", "public int Level { get; set; }", "public int Level { get; init; }", "public required int Level { get; init; }"],
                0,
                "A get-only property can only be set by its initializer or a constructor. Trying it in an object initializer is error CS0200."),
            new QuizQuestion(
                "What does `init` allow?",
                null,
                ["Setting the property while the object is being created, and never after", "Setting the property at any time", "Setting it only from inside the class", "Reading it only once"],
                0,
                "init accessors work in object initializers and constructors. Afterwards, assigning is error CS8852."),
            new QuizQuestion(
                "What does CS9035 mean?",
                null,
                ["A required member wasn't set in the object initializer", "An init property was changed after creation", "A property is read only", "A setter is private"],
                0,
                "Members marked required must be set by every object initializer, unless the constructor promises to set them."),
            new QuizQuestion(
                "Why put a value that needs checking in a constructor parameter rather than an initializer?",
                null,
                ["The constructor runs before the initializer, so it can't check values the initializer sets", "Initializers can't set numbers", "Constructors run faster than initializers", "Initializers skip init accessors"],
                0,
                "By the time an initializer sets a value, the constructor has already finished. A constructor parameter arrives in time to be checked."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.5.c1", "What is an object initializer?", "Braces after new that set properties as part of creating the object, such as new Potion { Heal = 25 }."),
            new RecapCard("2.3.5.c2", "When does an object initializer run?", "After the constructor has finished. Its assignments run in the order they're written."),
            new RecapCard("2.3.5.c3", "init vs set", "init: settable only while the object is being created, by an initializer or constructor. set: settable any time by code that has access."),
            new RecapCard("2.3.5.c4", "Constructor parameter or initializer?", "Parameters for must-haves and values that need checking. Initializers for optional extras with sensible defaults."),
        ],
    };

    private static LessonContent StaticConstructors() => new()
    {
        LessonId = "2.3.6",
        Concept = """
            Everything so far has set up **one object**. Some setup belongs to the class as a whole: a table of the XP needed for each level, a pool of names, a counter shared by every monster. You want it done once, before anything needs it, and never again.

            That's what a **static constructor** is for:

            ```
            class Bestiary
            {
                static Bestiary()
                {
                    Console.WriteLine("Loading the bestiary");
                }
            }
            ```

            **A quick word on static.** You've written `static` methods since unit 1.7. A **static** member belongs to the class itself, not to any one object, so there's a single copy shared by everything. You reach it through the class name, as in `XpTable.ToReach(5)`. Unit 2.5 covers static members properly. A static constructor is the setup code for them.

            **An everyday analogy.** Before an inn takes its first guest, someone lights the fire in the common room. That happens once, not once per guest. Each guest still gets their own room made up (the instance constructor), but the fire is shared.

            **When it runs.** You never call a static constructor. The runtime calls it for you, **automatically and at most once**, just before the class is first used: before the first object is created or a static member is first used, whichever comes first. If the class is never used, it never runs.

            **The rules:**

            - It's written `static ClassName()`, with **no access modifier**. Adding `public` gives error **CS0515**.
            - It takes **no parameters**, because nobody calls it to pass any (error **CS0132**).
            - A class has at most one.
            - It can only use static members directly. Touching an instance property gives error **CS0120**, because there's no object for it to belong to.
            - Static field and property initializers, such as `= 165`, run first, in the order they're written. Then the static constructor's body runs.

            **When you don't need one.** If a value fits in an initializer, like `private static int _nextId = 100;`, use the initializer. Reach for a static constructor when setup takes statements: a loop that fills a table, or several steps that depend on each other.

            **When it fails.** If a static constructor crashes, the class can't be used for the rest of the run. Every later use throws a **TypeInitializationException** (unit 4.1 covers exceptions). So keep static constructors short, simple and safe.

            **The errors to know:** **CS0515** (an access modifier), **CS0132** (parameters) and **CS0120** (using an instance member).
            """,
        UnderTheHood = """
            A static constructor compiles to a special method called `.cctor`, the **type initializer**. Static field and property initializers are placed at the start of it, before your code.

            The runtime runs a type initializer before the type's first use, and only once. It takes a lock while doing so, so even if several threads reach the class at the same moment, one runs it and the others wait. You'll care about that in unit 8.6.

            **Exact timing needs an explicit static constructor.** If a class has static field initializers but **no** static constructor, the compiler marks it `beforefieldinit`. That tells the runtime it may run the initializers at any time before the first static field is used, possibly earlier than you'd expect. Writing a static constructor, even an empty one, removes the mark, and the timing becomes exact: just before first use. That's why every class in this lesson that prints from its setup has a static constructor.

            **Failures stick.** If the type initializer throws, the runtime remembers. The first use reports a `TypeInitializationException` with the original error inside it, and every later use of the class reports the same, without trying again.

            **One run, one setup.** Sharpen loads your program fresh for every run, so each run starts with no types initialized, and every static constructor gets its one chance again.
            """,
        Examples =
        [
            new WorkedExample(
                "Once for the class, once per object",
                """
                Console.WriteLine("The program starts");
                new Goblin();
                new Goblin();
                Console.WriteLine($"Goblins made: {Goblin.Count}");

                class Goblin
                {
                    public static int Count { get; private set; }

                    static Goblin()
                    {
                        Console.WriteLine("Static constructor: the goblin camp is set up");
                    }

                    public Goblin()
                    {
                        Count++;
                        Console.WriteLine($"Goblin {Count} appears");
                    }
                }
                """,
                """
                The output shows both kinds of constructor at work:

                ```
                The program starts
                Static constructor: the goblin camp is set up
                Goblin 1 appears
                Goblin 2 appears
                Goblins made: 2
                ```

                - The static constructor runs just before the first `new Goblin()`, after the first line has printed. It never runs again.
                - The instance constructor runs once per goblin.
                - `Count` is static: one counter shared by all goblins, reached through the class name, `Goblin.Count`.

                Try deleting both `new Goblin();` lines. The static constructor still runs, just before `Goblin.Count` is first read, and the count is 0.
                """),
            new WorkedExample(
                "A lookup table built once",
                """
                Console.WriteLine($"Level 2 needs {XpTable.ToReach(2)} XP");
                Console.WriteLine($"Level 5 needs {XpTable.ToReach(5)} XP");

                static class XpTable
                {
                    private static readonly int[] Needed = new int[11];

                    static XpTable()
                    {
                        Needed[2] = 165;
                        for (int level = 3; level <= 10; level++)
                        {
                            Needed[level] = Needed[level - 1] * 110 / 100;
                        }
                    }

                    public static int ToReach(int level) => Needed[level];
                }
                """,
                """
                XP to reach each level grows by about 10% a level, starting from 165 for level 2. Working that out every time would be wasteful, so the static constructor fills a table once.

                - `static class XpTable` can only hold static members (unit 2.5 covers static classes).
                - `Needed` is created by its initializer, which runs before the static constructor's body.
                - The loop multiplies by 110 and divides by 100 in whole numbers, so each step rounds down: 165, 181, 199, 218 and so on.

                It prints `Level 2 needs 165 XP`, then `Level 5 needs 218 XP`. The table is built once, before the first call to `ToReach`, however many times it's called after.

                Try printing `XpTable.ToReach(10)` and work out by hand whether you agree.
                """),
            new WorkedExample(
                "Initializers come first",
                """
                Console.WriteLine("Start");
                Console.WriteLine($"An inn night costs {Prices.InnNight} gold");

                class Prices
                {
                    public static int InnNight { get; } = Announce("inn night", 1);

                    static Prices()
                    {
                        Console.WriteLine("The static constructor's body");
                    }

                    private static int Announce(string item, int gold)
                    {
                        Console.WriteLine($"Initializer: {item} costs {gold}");
                        return gold;
                    }
                }
                """,
                """
                This prints:

                ```
                Start
                Initializer: inn night costs 1
                The static constructor's body
                An inn night costs 1 gold
                ```

                - Nothing about `Prices` runs until line 2 reaches `Prices.InnNight`.
                - Then the type is set up: first the static property initializer, which calls `Announce`, then the static constructor's body.
                - Only then is `InnNight` read and printed.

                Small prices that never move, like a night at the inn, are good static values. Try deleting the static constructor: the output may still look the same, but the exact timing is no longer guaranteed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new Inn();
                new Inn();

                class Inn
                {
                    static Inn()
                    {
                        Console.WriteLine("The fire is lit");
                    }

                    public Inn()
                    {
                        Console.WriteLine("A guest arrives");
                    }
                }
                """,
                "What does this print?",
                ["The fire is lit, then A guest arrives twice", "The fire is lit and A guest arrives, each twice", "A guest arrives twice, then The fire is lit", "A guest arrives twice"],
                0,
                "The static constructor runs once, just before the first Inn is created. The instance constructor runs for each Inn."),
            new PredictQuestion(
                """
                Console.WriteLine("Start");
                Console.WriteLine(Dragon.Roar);

                class Dragon
                {
                    public static string Roar { get; } = "ROAR";

                    static Dragon()
                    {
                        Console.WriteLine("The dragon wakes");
                    }
                }
                """,
                "What does this print, in order?",
                ["Start, The dragon wakes, ROAR", "The dragon wakes, Start, ROAR", "Start, ROAR", "Start, ROAR, The dragon wakes"],
                0,
                "Dragon isn't touched until line 2 reads Dragon.Roar. Its static constructor runs just before that read."),
            new PredictQuestion(
                """
                class Tavern
                {
                    public static Tavern()
                    {
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0515: access modifiers aren't allowed on static constructors", "Nothing, it compiles", "Error CS0132: a static constructor needs a parameter", "A warning that the constructor is empty"],
                0,
                "Nobody calls a static constructor, so public or private would mean nothing. C# doesn't allow either."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Set up the bestiary",
                Prompt = "Add a static constructor to `Monster` that prints `Loading the bestiary`. It should appear once, before the first monster is added.",
                StarterCode = """
                    new Monster("Wolf");
                    new Monster("Boar");

                    class Monster
                    {
                        // Add a static constructor here.

                        public Monster(string name)
                        {
                            Console.WriteLine($"{name} added");
                        }
                    }
                    """,
                ExpectedOutput = "Loading the bestiary\nWolf added\nBoar added",
                MustContain = ["static Monster()"],
                Hint = "static Monster() with no access modifier and no parameters, and a Console.WriteLine in its body.",
                Solution = """
                    new Monster("Wolf");
                    new Monster("Boar");

                    class Monster
                    {
                        static Monster()
                        {
                            Console.WriteLine("Loading the bestiary");
                        }

                        public Monster(string name)
                        {
                            Console.WriteLine($"{name} added");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "No modifiers",
                Prompt = "The compiler says **CS0515**: access modifiers are not allowed on static constructors. Fix it so the program prints `The tavern opens`, then `A guest arrives`.",
                StarterCode = """
                    new Tavern();

                    class Tavern
                    {
                        public static Tavern()
                        {
                            Console.WriteLine("The tavern opens");
                        }

                        public Tavern()
                        {
                            Console.WriteLine("A guest arrives");
                        }
                    }
                    """,
                ExpectedOutput = "The tavern opens\nA guest arrives",
                Hint = "The instance constructor keeps its public. The static one can't have any access modifier.",
                Solution = """
                    new Tavern();

                    class Tavern
                    {
                        static Tavern()
                        {
                            Console.WriteLine("The tavern opens");
                        }

                        public Tavern()
                        {
                            Console.WriteLine("A guest arrives");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "No parameters",
                Prompt = "The compiler says **CS0132**: a static constructor must be parameterless. Nobody calls it, so nobody could pass a value. Remove the parameter and set `Heat` to 900 inside the static constructor.",
                StarterCode = """
                    Console.WriteLine($"The forge is heated to {Forge.Heat}");

                    class Forge
                    {
                        public static int Heat { get; }

                        static Forge(int heat)
                        {
                            Heat = heat;
                        }
                    }
                    """,
                ExpectedOutput = "The forge is heated to 900",
                Hint = "Empty the brackets of static Forge(), and assign the number directly: Heat = 900;",
                Solution = """
                    Console.WriteLine($"The forge is heated to {Forge.Heat}");

                    class Forge
                    {
                        public static int Heat { get; }

                        static Forge()
                        {
                            Heat = 900;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "The XP table",
                Prompt = "Fill in the static constructor. Level 2 needs 165 XP. Each level after that needs 10% more than the one before, rounded down: multiply by 110 and divide by 100, in whole numbers.",
                StarterCode = """
                    for (int level = 2; level <= 6; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                    }

                    static class XpTable
                    {
                        private static readonly int[] Needed = new int[7];

                        static XpTable()
                        {
                            // Fill Needed for levels 2 to 6.
                        }

                        public static int ToReach(int level) => Needed[level];
                    }
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 181 XP\nLevel 4: 199 XP\nLevel 5: 218 XP\nLevel 6: 239 XP",
                MustNotContain = ["181", "199", "218", "239"],
                Hint = "Set Needed[2] = 165; then loop from 3 to 6, working each entry out from the one before it.",
                Solution = """
                    for (int level = 2; level <= 6; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                    }

                    static class XpTable
                    {
                        private static readonly int[] Needed = new int[7];

                        static XpTable()
                        {
                            Needed[2] = 165;
                            for (int level = 3; level <= 6; level++)
                            {
                                Needed[level] = Needed[level - 1] * 110 / 100;
                            }
                        }

                        public static int ToReach(int level) => Needed[level];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Shared or per vendor?",
                Prompt = "The compiler says **CS0120**: an object reference is required for the non-static field, method, or property `Vendor.Name`. The static constructor runs once for the whole class, so there's no vendor for it to name. Keep the static constructor for the shared purse, and set `Name` where each vendor is made.",
                StarterCode = """
                    var mira = new Vendor("Mira");
                    Console.WriteLine($"{mira.Name} opens with {Vendor.DailyPurse} gold");

                    class Vendor
                    {
                        public static int DailyPurse { get; }
                        public string Name { get; }

                        static Vendor()
                        {
                            DailyPurse = 200;
                            Name = "Mira";
                        }

                        public Vendor(string name)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Mira opens with 200 gold",
                MustContain = ["static Vendor()"],
                MustNotContain = ["Name = \"Mira\""],
                Hint = "Move the Name assignment into the instance constructor, and use its name parameter instead of a fixed value.",
                Solution = """
                    var mira = new Vendor("Mira");
                    Console.WriteLine($"{mira.Name} opens with {Vendor.DailyPurse} gold");

                    class Vendor
                    {
                        public static int DailyPurse { get; }
                        public string Name { get; }

                        static Vendor()
                        {
                            DailyPurse = 200;
                        }

                        public Vendor(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e6",
                Tier = ExerciseTier.Core,
                Title = "You don't need one",
                Prompt = "This static constructor only sets one value, which an initializer can do on its own. Give `_nextId` an initializer of 100 and delete the static constructor. The output stays the same.",
                StarterCode = """
                    var wolf = new Monster("Wolf");
                    var boar = new Monster("Boar");
                    var rat = new Monster("Rat");

                    Console.WriteLine($"{wolf.Name} #{wolf.Id}");
                    Console.WriteLine($"{boar.Name} #{boar.Id}");
                    Console.WriteLine($"{rat.Name} #{rat.Id}");

                    class Monster
                    {
                        private static int _nextId;

                        static Monster()
                        {
                            _nextId = 100;
                        }

                        public string Name { get; }
                        public int Id { get; }

                        public Monster(string name)
                        {
                            Name = name;
                            Id = _nextId++;
                        }
                    }
                    """,
                ExpectedOutput = "Wolf #100\nBoar #101\nRat #102",
                MustContain = ["_nextId = 100"],
                MustNotContain = ["static Monster()"],
                Hint = "private static int _nextId = 100; does the same job in one line.",
                Solution = """
                    var wolf = new Monster("Wolf");
                    var boar = new Monster("Boar");
                    var rat = new Monster("Rat");

                    Console.WriteLine($"{wolf.Name} #{wolf.Id}");
                    Console.WriteLine($"{boar.Name} #{boar.Id}");
                    Console.WriteLine($"{rat.Name} #{rat.Id}");

                    class Monster
                    {
                        private static int _nextId = 100;

                        public string Name { get; }
                        public int Id { get; }

                        public Monster(string name)
                        {
                            Name = name;
                            Id = _nextId++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e7",
                Tier = ExerciseTier.Challenge,
                Title = "A pool of names",
                Prompt = "Add a static constructor that fills `Names` with every prefix joined to every material by a space: `Ashen blade`, `Ashen helm` and so on, with all the `Ashen` names first.",
                StarterCode = """
                    Console.WriteLine($"{NameTable.Count} names");
                    for (int i = 0; i < NameTable.Count; i++)
                    {
                        Console.WriteLine(NameTable.Get(i));
                    }

                    static class NameTable
                    {
                        private static readonly string[] Prefixes = ["Ashen", "Grim"];
                        private static readonly string[] Materials = ["blade", "helm", "ring"];
                        private static readonly string[] Names = new string[Prefixes.Length * Materials.Length];

                        public static int Count => Names.Length;

                        public static string Get(int index) => Names[index];
                    }
                    """,
                ExpectedOutput = "6 names\nAshen blade\nAshen helm\nAshen ring\nGrim blade\nGrim helm\nGrim ring",
                MustContain = ["static NameTable()"],
                Hint = "Two nested foreach loops, prefixes on the outside, with an index variable that goes up by one each time a name is stored.",
                Solution = """
                    Console.WriteLine($"{NameTable.Count} names");
                    for (int i = 0; i < NameTable.Count; i++)
                    {
                        Console.WriteLine(NameTable.Get(i));
                    }

                    static class NameTable
                    {
                        private static readonly string[] Prefixes = ["Ashen", "Grim"];
                        private static readonly string[] Materials = ["blade", "helm", "ring"];
                        private static readonly string[] Names = new string[Prefixes.Length * Materials.Length];

                        static NameTable()
                        {
                            int index = 0;
                            foreach (string prefix in Prefixes)
                            {
                                foreach (string material in Materials)
                                {
                                    Names[index] = $"{prefix} {material}";
                                    index++;
                                }
                            }
                        }

                        public static int Count => Names.Length;

                        public static string Get(int index) => Names[index];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.6.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Instances use the table",
                Prompt = "`HealthByLevel` is never filled, so every hero has 0 HP. Add a static constructor that fills it for levels 1 to 10 with `50 + level × 14`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 1);
                    var bram = new Hero("Bram", 5);

                    Console.WriteLine($"{ayla.Name}: {ayla.MaxHealth} HP");
                    Console.WriteLine($"{bram.Name}: {bram.MaxHealth} HP");

                    class Hero
                    {
                        private static readonly int[] HealthByLevel = new int[11];

                        public string Name { get; }
                        public int MaxHealth { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            MaxHealth = HealthByLevel[level];
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 64 HP\nBram: 120 HP",
                MustContain = ["static Hero()"],
                MustNotContain = ["64", "120"],
                Hint = "A for loop from 1 to 10 inside static Hero(). The static constructor runs before the first hero is made, so the table is ready when the instance constructor reads it.",
                Solution = """
                    var ayla = new Hero("Ayla", 1);
                    var bram = new Hero("Bram", 5);

                    Console.WriteLine($"{ayla.Name}: {ayla.MaxHealth} HP");
                    Console.WriteLine($"{bram.Name}: {bram.MaxHealth} HP");

                    class Hero
                    {
                        private static readonly int[] HealthByLevel = new int[11];

                        static Hero()
                        {
                            for (int level = 1; level <= 10; level++)
                            {
                                HealthByLevel[level] = 50 + level * 14;
                            }
                        }

                        public string Name { get; }
                        public int MaxHealth { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            MaxHealth = HealthByLevel[level];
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
                Prompt = "The watch bell should ring once, before the first guard takes a post. Instead it rings for every guard.",
                BrokenCode = """
                    new Guard("Brannoc");
                    new Guard("Tamsin");
                    new Guard("Orrin");

                    class Guard
                    {
                        public Guard(string name)
                        {
                            Console.WriteLine("The watch bell rings");
                            Console.WriteLine($"{name} takes a post");
                        }
                    }
                    """,
                ExpectedOutput = "The watch bell rings\nBrannoc takes a post\nTamsin takes a post\nOrrin takes a post",
                Hint = "Code that should run once for the whole class, before the first object, belongs in a static constructor.",
                Solution = """
                    new Guard("Brannoc");
                    new Guard("Tamsin");
                    new Guard("Orrin");

                    class Guard
                    {
                        static Guard()
                        {
                            Console.WriteLine("The watch bell rings");
                        }

                        public Guard(string name)
                        {
                            Console.WriteLine($"{name} takes a post");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.6.d2",
                Prompt = "This should print `Level 3: 92 HP`, but it crashes with a **TypeInitializationException**: the type initializer for `HealthTable` threw an exception. Inside it is a **NullReferenceException**.",
                BrokenCode = """
                    Console.WriteLine($"Level 3: {HealthTable.For(3)} HP");

                    static class HealthTable
                    {
                        private static readonly int[] Health;

                        static HealthTable()
                        {
                            for (int level = 1; level <= 10; level++)
                            {
                                Health[level] = 50 + level * 14;
                            }

                            Health = new int[11];
                        }

                        public static int For(int level) => Health[level];
                    }
                    """,
                ExpectedOutput = "Level 3: 92 HP",
                Hint = "Read the static constructor from the top. What is Health when the loop first uses it?",
                Solution = """
                    Console.WriteLine($"Level 3: {HealthTable.For(3)} HP");

                    static class HealthTable
                    {
                        private static readonly int[] Health;

                        static HealthTable()
                        {
                            Health = new int[11];
                            for (int level = 1; level <= 10; level++)
                            {
                                Health[level] = 50 + level * 14;
                            }
                        }

                        public static int For(int level) => Health[level];
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How many times does a static constructor run in one run of a program?",
                null,
                ["At most once", "Once per object", "Every time a static member is used", "Once per method call"],
                0,
                "The runtime runs it once, just before the class is first used, and never again. If the class is never used, it doesn't run at all."),
            new QuizQuestion(
                "Which of these is a valid static constructor for `class Inn`?",
                null,
                ["static Inn() { }", "public static Inn() { }", "static Inn(int guests) { }", "static void Inn() { }"],
                0,
                "No access modifier (CS0515), no parameters (CS0132) and no return type."),
            new QuizQuestion(
                "Who calls a static constructor?",
                null,
                ["The runtime, automatically, just before the class is first used", "You, by writing Inn.Inn()", "The first instance constructor, explicitly", "Nobody: it runs when the program ends"],
                0,
                "You can't call a static constructor yourself. The runtime decides when, based on the first use of the class."),
            new QuizQuestion(
                "Inside a static constructor, what can you use directly?",
                null,
                ["The class's static members", "The class's instance properties", "this", "The arguments passed to new"],
                0,
                "A static constructor belongs to the class, not to an object, so there's no this and no instance members. Trying is error CS0120."),
            new QuizQuestion(
                "What happens if a static constructor crashes?",
                null,
                ["Every use of the class throws a TypeInitializationException for the rest of the run", "The runtime tries again the next time the class is used", "The class carries on with default values", "Only the first object is affected"],
                0,
                "The failure is remembered. That's why static constructors should be short and safe."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.6.c1", "What is a static constructor for?", "One-time setup for the class as a whole, such as filling a lookup table, done automatically before the class is first used."),
            new RecapCard("2.3.6.c2", "The rules for a static constructor", "Written static Name() with no access modifier and no parameters. At most one per class. It can only use static members directly."),
            new RecapCard("2.3.6.c3", "When does a static constructor run?", "At most once, just before the first object is created or a static member is first used."),
            new RecapCard("2.3.6.c4", "Static constructor or static initializer?", "An initializer for a single value. A static constructor when setup needs statements, such as a loop."),
        ],
    };

    private static LessonContent DeconstructMethods() => new()
    {
        LessonId = "2.3.7",
        Concept = """
            A constructor takes separate values and builds one object. A **Deconstruct method** does the opposite: it takes an object apart into separate variables.

            You've already deconstructed tuples (lesson 1.16.6):

            ```
            var (name, level) = ("Ayla", 3);
            ```

            Give a class a `Deconstruct` method and the same syntax works on its objects:

            ```
            var (name, level) = hero;
            ```

            **An everyday analogy.** Home from a dungeon, you tip your pack out onto the table: coins in one pile, potions in another, the strange key on its own. Deconstructing unpacks an object into labelled piles in one move.

            **Writing one.** The method must be called `Deconstruct`, return `void`, and hand back each piece through an `out` parameter (lesson 1.13.4):

            ```
            public void Deconstruct(out string name, out int level)
            {
                name = Name;
                level = Level;
            }
            ```

            The compiler finds it by its name and shape. There's nothing else to declare.

            **The rules:**

            - Pieces are matched by **position**, not by name. The first variable gets the first `out` parameter, whatever either is called.
            - Use `_`, a **discard**, for pieces you don't want: `var (_, level) = hero;`.
            - A class can have several `Deconstruct` methods with **different numbers** of `out` parameters. The number of variables you write picks one.
            - You can deconstruct into variables that already exist, `(name, level) = hero;`, or give each variable its type, `(string name, int level) = hero;`.
            - It works in `foreach` too: `foreach (var (name, health) in monsters)` unpacks each object in turn.
            - Many classes write it in one line with a tuple: `public void Deconstruct(out string name, out int level) => (name, level) = (Name, Level);`

            **Why bother?** When you need several values from an object, one line beats a stack of `var name = hero.Name;` lines. It also pairs naturally with a constructor: the order you build in can be the order you unpack in. Keep those orders the same to avoid surprises.

            **Coming later:** positional records (unit 2.9) get a `Deconstruct` written for them, extension methods (unit 2.12) can add one to a type you didn't write, and positional patterns (unit 2.15) use it to match objects.

            **The errors to know:**

            - **CS8129**: no suitable `Deconstruct` was found, for example when there isn't one with that many `out` parameters.
            - **CS0177**: a `Deconstruct` method finished without assigning one of its `out` parameters.
            """,
        UnderTheHood = """
            Deconstruction is **pattern-based**: the compiler doesn't need an interface or a special keyword, only a method with the right name and shape. When it sees `var (name, level) = hero;`, it looks for a `Deconstruct` that can be called with two `out` arguments, and compiles the line as if you'd written:

            ```
            hero.Deconstruct(out var name, out var level);
            ```

            The number of variables is what it uses to choose between overloads. That's why two `Deconstruct` methods with the same number of `out` parameters are trouble: `var (a, b) = hero;` couldn't tell which one you meant.

            Deconstructing into existing variables, `(name, level) = hero;`, calls `Deconstruct` into hidden temporary variables first and then assigns them, so it behaves sensibly even when the same variable appears on both sides.

            Nesting works too. If a piece can itself be deconstructed, such as a tuple or another object with a `Deconstruct` method, you can unpack it in the same line:

            ```
            var (name, (might, vigour)) = hero;
            ```

            The compiler calls `hero.Deconstruct`, then `Deconstruct` on the second piece.

            There's no hidden cost at run time: it's an ordinary method call with `out` arguments.
            """,
        Examples =
        [
            new WorkedExample(
                "Unpacking a hero",
                """
                var hero = new Hero("Ayla", 3);
                var (name, level) = hero;
                Console.WriteLine($"{name} is level {level}");

                class Hero
                {
                    public string Name { get; }
                    public int Level { get; }

                    public Hero(string name, int level)
                    {
                        Name = name;
                        Level = level;
                    }

                    public void Deconstruct(out string name, out int level)
                    {
                        name = Name;
                        level = Level;
                    }
                }
                """,
                """
                - The constructor takes a name and a level, and `Deconstruct` gives them back in the same order.
                - `var (name, level) = hero;` calls `Deconstruct`, which fills two new variables.
                - Line 3 uses the variables, not the properties.

                It prints `Ayla is level 3`.

                The constructor and `Deconstruct` mirror each other: one packs, the other unpacks. Try writing `var (who, rank) = hero;` instead. It works just the same, because pieces are matched by position, not name.
                """),
            new WorkedExample(
                "Two shapes, discards and foreach",
                """
                Monster[] pack = [new Monster("Grey wolf", 40, 3), new Monster("Pack leader", 75, 5)];

                foreach (var (name, health) in pack)
                {
                    Console.WriteLine($"{name}: {health} HP");
                }

                var (leaderName, _, leaderLevel) = pack[1];
                Console.WriteLine($"{leaderName} is level {leaderLevel}");

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }
                    public int Level { get; }

                    public Monster(string name, int health, int level)
                    {
                        Name = name;
                        Health = health;
                        Level = level;
                    }

                    public void Deconstruct(out string name, out int health) => (name, health) = (Name, Health);

                    public void Deconstruct(out string name, out int health, out int level) =>
                        (name, health, level) = (Name, Health, Level);
                }
                """,
                """
                `Monster` has two `Deconstruct` methods, one with two pieces and one with three.

                - The `foreach` unpacks each monster into two variables, so it uses the two-piece version.
                - `var (leaderName, _, leaderLevel)` has three, so it uses the three-piece version. The `_` discards the health.

                It prints:

                ```
                Grey wolf: 40 HP
                Pack leader: 75 HP
                Pack leader is level 5
                ```

                Both methods are written in one line, assigning a tuple to the `out` parameters. Try adding a third monster to the array; the loop picks it up with no other change.
                """),
            new WorkedExample(
                "Into variables that already exist",
                """
                var potion = new Potion("Ember draught", 40);

                string label;
                int heal;
                (label, heal) = potion;
                Console.WriteLine($"{label} restores {heal} health");

                var (name, _) = potion;
                Console.WriteLine($"Name only: {name}");

                class Potion
                {
                    public string Name { get; }
                    public int Heal { get; }

                    public Potion(string name, int heal)
                    {
                        Name = name;
                        Heal = heal;
                    }

                    public void Deconstruct(out string name, out int heal) => (name, heal) = (Name, Heal);
                }
                """,
                """
                - `label` and `heal` are declared first, with no values. `(label, heal) = potion;` has no `var`, so it assigns to them instead of declaring new variables.
                - `var (name, _) = potion;` declares only `name` and discards the healing amount.

                It prints `Ember draught restores 40 health`, then `Name only: Ember draught`.

                Assigning to existing variables is handy inside loops, where you reuse the same variables each time round. Try `(string n, int h) = potion;` to give each new variable its type.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero("Ayla", 3);
                var (name, level) = hero;
                Console.WriteLine($"{name} / {level}");

                class Hero
                {
                    public string Name { get; }
                    public int Level { get; }

                    public Hero(string name, int level)
                    {
                        Name = name;
                        Level = level;
                    }

                    public void Deconstruct(out int level, out string name)
                    {
                        level = Level;
                        name = Name;
                    }
                }
                """,
                "What does this print?",
                ["3 / Ayla", "Ayla / 3", "Error: the variable names don't match the parameters", "Error CS8129"],
                0,
                "Pieces go by position. The first out parameter is the level, so the first variable, called name, gets 3."),
            new PredictQuestion(
                """
                var chest = new Chest(30, 2);
                var (gold, gems) = chest;

                class Chest
                {
                    public int Gold { get; }
                    public int Gems { get; }

                    public Chest(int gold, int gems)
                    {
                        Gold = gold;
                        Gems = gems;
                    }
                }
                """,
                "What happens?",
                ["Error CS8129: Chest has no suitable Deconstruct", "gold is 30 and gems is 2", "gold and gems are both 0", "It compiles, then crashes"],
                0,
                "C# doesn't guess from the properties or the constructor. Without a Deconstruct method, an object can't be deconstructed."),
            new PredictQuestion(
                """
                var troll = new Monster("Troll", 220, 8);
                var (_, health) = troll;
                var (name, _, level) = troll;
                Console.WriteLine($"{name}, level {level}, {health} HP");

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }
                    public int Level { get; }

                    public Monster(string name, int health, int level)
                    {
                        Name = name;
                        Health = health;
                        Level = level;
                    }

                    public void Deconstruct(out string name, out int health) => (name, health) = (Name, Health);

                    public void Deconstruct(out string name, out int health, out int level) =>
                        (name, health, level) = (Name, Health, Level);
                }
                """,
                "What does this print?",
                ["Troll, level 8, 220 HP", "Error: Deconstruct can't be overloaded", "Troll, level 220, 8 HP", "Error: _ can't be used twice"],
                0,
                "Line 2 has two pieces, so it uses the two-piece Deconstruct. Line 3 has three. Each _ simply throws its piece away."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Make the hero unpackable",
                Prompt = "Line 2 fails with **CS8129**: no suitable `Deconstruct` was found. Add a `Deconstruct` method that gives back the name and then the level.",
                StarterCode = """
                    var hero = new Hero("Ayla", 3);
                    var (name, level) = hero;
                    Console.WriteLine($"{name}, level {level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, level 3",
                MustContain = ["public void Deconstruct("],
                Hint = "public void Deconstruct(out string name, out int level), with a body that assigns both out parameters from the properties.",
                Solution = """
                    var hero = new Hero("Ayla", 3);
                    var (name, level) = hero;
                    Console.WriteLine($"{name}, level {level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public void Deconstruct(out string name, out int level)
                        {
                            name = Name;
                            level = Level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Unpack it",
                Prompt = "`Monster` can already be deconstructed. Unpack `boar` into `name` and `health` with one `var (...)` line, then print those variables instead of the properties.",
                StarterCode = """
                    var boar = new Monster("Boar", 60);
                    Console.WriteLine($"{boar.Name}: {boar.Health} HP");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public void Deconstruct(out string name, out int health) => (name, health) = (Name, Health);
                    }
                    """,
                ExpectedOutput = "Boar: 60 HP",
                MustContain = ["= boar;"],
                MustNotContain = ["boar.Name", "boar.Health"],
                Hint = "var (name, health) = boar; then use {name} and {health} in the interpolated string.",
                Solution = """
                    var boar = new Monster("Boar", 60);
                    var (name, health) = boar;
                    Console.WriteLine($"{name}: {health} HP");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public void Deconstruct(out string name, out int health) => (name, health) = (Name, Health);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Just the level",
                Prompt = "Print `Level 8` by deconstructing `troll` into three pieces, with a discard `_` for the name and another for the health.",
                StarterCode = """
                    var troll = new Monster("Troll", 220, 8);
                    // Deconstruct troll here and print its level.

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public void Deconstruct(out string name, out int health, out int level) =>
                            (name, health, level) = (Name, Health, Level);
                    }
                    """,
                ExpectedOutput = "Level 8",
                MustContain = ["(_, _, "],
                MustNotContain = ["troll.Level"],
                Hint = "var (_, _, level) = troll; keeps only the third piece.",
                Solution = """
                    var troll = new Monster("Troll", 220, 8);
                    var (_, _, level) = troll;
                    Console.WriteLine($"Level {level}");

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Level { get; }

                        public Monster(string name, int health, int level)
                        {
                            Name = name;
                            Health = health;
                            Level = level;
                        }

                        public void Deconstruct(out string name, out int health, out int level) =>
                            (name, health, level) = (Name, Health, Level);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Count the loot",
                Prompt = "Change the loop so it deconstructs each item as it goes, with `foreach (var (name, price) in loot)`, and use `name` and `price` in its body. The output stays the same.",
                StarterCode = """
                    Item[] loot = [new Item("Wolf pelt", 3), new Item("Fang", 1), new Item("Silver ring", 12)];

                    int total = 0;
                    foreach (Item item in loot)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                        total += item.Price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    class Item
                    {
                        public string Name { get; }
                        public int Price { get; }

                        public Item(string name, int price)
                        {
                            Name = name;
                            Price = price;
                        }

                        public void Deconstruct(out string name, out int price) => (name, price) = (Name, Price);
                    }
                    """,
                ExpectedOutput = "Wolf pelt: 3 gold\nFang: 1 gold\nSilver ring: 12 gold\nTotal: 16 gold",
                MustContain = ["foreach (var (name, price) in loot)"],
                MustNotContain = ["item."],
                Hint = "Replace foreach (Item item in loot) with the deconstructing form, then swap item.Name for name and item.Price for price.",
                Solution = """
                    Item[] loot = [new Item("Wolf pelt", 3), new Item("Fang", 1), new Item("Silver ring", 12)];

                    int total = 0;
                    foreach (var (name, price) in loot)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                        total += price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    class Item
                    {
                        public string Name { get; }
                        public int Price { get; }

                        public Item(string name, int price)
                        {
                            Name = name;
                            Price = price;
                        }

                        public void Deconstruct(out string name, out int price) => (name, price) = (Name, Price);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two ways to unpack",
                Prompt = "The second deconstruction works, but the first fails with **CS8129**: there's no `Deconstruct` with two `out` parameters. Add one that gives back the id and then the title.",
                StarterCode = """
                    var quest = new Quest("Z03-Q007", "The drowned bell", 45);

                    var (id, title) = quest;
                    Console.WriteLine($"{id}: {title}");

                    var (_, _, gold) = quest;
                    Console.WriteLine($"Reward: {gold} gold");

                    class Quest
                    {
                        public string Id { get; }
                        public string Title { get; }
                        public int Gold { get; }

                        public Quest(string id, string title, int gold)
                        {
                            Id = id;
                            Title = title;
                            Gold = gold;
                        }

                        public void Deconstruct(out string id, out string title, out int gold)
                        {
                            id = Id;
                            title = Title;
                            gold = Gold;
                        }
                    }
                    """,
                ExpectedOutput = "Z03-Q007: The drowned bell\nReward: 45 gold",
                MustContain = ["out string id, out string title)"],
                Hint = "A second Deconstruct with two out parameters is a different overload, because the number of parameters differs.",
                Solution = """
                    var quest = new Quest("Z03-Q007", "The drowned bell", 45);

                    var (id, title) = quest;
                    Console.WriteLine($"{id}: {title}");

                    var (_, _, gold) = quest;
                    Console.WriteLine($"Reward: {gold} gold");

                    class Quest
                    {
                        public string Id { get; }
                        public string Title { get; }
                        public int Gold { get; }

                        public Quest(string id, string title, int gold)
                        {
                            Id = id;
                            Title = title;
                            Gold = gold;
                        }

                        public void Deconstruct(out string id, out string title)
                        {
                            id = Id;
                            title = Title;
                        }

                        public void Deconstruct(out string id, out string title, out int gold)
                        {
                            id = Id;
                            title = Title;
                            gold = Gold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count your coins",
                Prompt = "Write a `Purse` class. Its constructor takes gold and silver, and turns every 100 silver into 1 gold, so `new Purse(3, 250)` holds 5 gold and 50 silver. Give it a `Deconstruct` method that gives back the gold, then the silver.",
                StarterCode = """
                    var (gold, silver) = new Purse(3, 250);
                    Console.WriteLine($"{gold} gold, {silver} silver");

                    (gold, silver) = new Purse(0, 99);
                    Console.WriteLine($"{gold} gold, {silver} silver");

                    // Write the Purse class here.
                    """,
                ExpectedOutput = "5 gold, 50 silver\n0 gold, 99 silver",
                MustContain = ["Deconstruct"],
                Hint = "In the constructor, silver / 100 is the whole gold coins hidden in the silver, and silver % 100 is what's left over (lesson 1.10.1).",
                Solution = """
                    var (gold, silver) = new Purse(3, 250);
                    Console.WriteLine($"{gold} gold, {silver} silver");

                    (gold, silver) = new Purse(0, 99);
                    Console.WriteLine($"{gold} gold, {silver} silver");

                    class Purse
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Purse(int gold, int silver)
                        {
                            Gold = gold + silver / 100;
                            Silver = silver % 100;
                        }

                        public void Deconstruct(out int gold, out int silver) => (gold, silver) = (Gold, Silver);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Unpack the party",
                Prompt = """
                    The loop unpacks each hero **and** their stats in one go, but neither class has a `Deconstruct` yet.

                    1. Give `Hero` a `Deconstruct` that hands back its name and its `Stats`.
                    2. Give `Stats` one that hands back might and vigour.
                    3. Add each hero's health, `50 + vigour × 10`, to the end of the line, like `Ayla: Might 5, Vigour 3, 80 HP`.
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Stats(5, 3)), new Hero("Bram", new Stats(7, 2))];

                    foreach (var (name, (might, vigour)) in party)
                    {
                        Console.WriteLine($"{name}: Might {might}, Vigour {vigour}");
                    }

                    class Hero
                    {
                        public string Name { get; }
                        public Stats Stats { get; }

                        public Hero(string name, Stats stats)
                        {
                            Name = name;
                            Stats = stats;
                        }
                    }

                    class Stats
                    {
                        public int Might { get; }
                        public int Vigour { get; }

                        public Stats(int might, int vigour)
                        {
                            Might = might;
                            Vigour = vigour;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: Might 5, Vigour 3, 80 HP\nBram: Might 7, Vigour 2, 70 HP",
                MustNotContain = ["80", "70"],
                Hint = "Hero's Deconstruct has out string name and out Stats stats. The nested (might, vigour) then calls Stats's own Deconstruct on that second piece.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Stats(5, 3)), new Hero("Bram", new Stats(7, 2))];

                    foreach (var (name, (might, vigour)) in party)
                    {
                        Console.WriteLine($"{name}: Might {might}, Vigour {vigour}, {50 + vigour * 10} HP");
                    }

                    class Hero
                    {
                        public string Name { get; }
                        public Stats Stats { get; }

                        public Hero(string name, Stats stats)
                        {
                            Name = name;
                            Stats = stats;
                        }

                        public void Deconstruct(out string name, out Stats stats) => (name, stats) = (Name, Stats);
                    }

                    class Stats
                    {
                        public int Might { get; }
                        public int Vigour { get; }

                        public Stats(int might, int vigour)
                        {
                            Might = might;
                            Vigour = vigour;
                        }

                        public void Deconstruct(out int might, out int vigour) => (might, vigour) = (Might, Vigour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.7.e8",
                Tier = ExerciseTier.Core,
                Title = "Same order as the constructor",
                Prompt = "This prints `3 is level Ayla`. Pieces are matched by position, and `Deconstruct` hands them back in a different order from the constructor. Reorder its parameters so the name comes first, like the constructor's.",
                StarterCode = """
                    var hero = new Hero("Ayla", 3);
                    var (name, level) = hero;
                    Console.WriteLine($"{name} is level {level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public void Deconstruct(out int level, out string name)
                        {
                            level = Level;
                            name = Name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla is level 3",
                MustContain = ["Deconstruct(out string name, out int level)"],
                Hint = "Swap the two out parameters in the method's parameter list. The body can stay as it is.",
                Solution = """
                    var hero = new Hero("Ayla", 3);
                    var (name, level) = hero;
                    Console.WriteLine($"{name} is level {level}");

                    class Hero
                    {
                        public string Name { get; }
                        public int Level { get; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public void Deconstruct(out string name, out int level)
                        {
                            name = Name;
                            level = Level;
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
                Prompt = "This should print `Mira sells 12 items`. The compiler reports **CS8129**: no suitable 'Deconstruct' instance or extension method was found for type 'Vendor', with 2 out parameters and a void return type.",
                BrokenCode = """
                    var mira = new Vendor("Mira", 12);
                    var (name, items) = mira;
                    Console.WriteLine($"{name} sells {items} items");

                    class Vendor
                    {
                        public string Name { get; }
                        public int Items { get; }

                        public Vendor(string name, int items)
                        {
                            Name = name;
                            Items = items;
                        }

                        public void Deconstruct(string name, int items)
                        {
                            name = Name;
                            items = Items;
                        }
                    }
                    """,
                ExpectedOutput = "Mira sells 12 items",
                Hint = "A Deconstruct method hands values back through out parameters. Look at how its parameters are declared.",
                Solution = """
                    var mira = new Vendor("Mira", 12);
                    var (name, items) = mira;
                    Console.WriteLine($"{name} sells {items} items");

                    class Vendor
                    {
                        public string Name { get; }
                        public int Items { get; }

                        public Vendor(string name, int items)
                        {
                            Name = name;
                            Items = items;
                        }

                        public void Deconstruct(out string name, out int items)
                        {
                            name = Name;
                            items = Items;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.7.d2",
                Prompt = "This should print `Pine torch: 4 hours`. The compiler says **CS0177**: the out parameter 'hours' must be assigned to before control leaves the current method.",
                BrokenCode = """
                    var torch = new Torch("Pine torch", 4);
                    var (name, hours) = torch;
                    Console.WriteLine($"{name}: {hours} hours");

                    class Torch
                    {
                        public string Name { get; }
                        public int Hours { get; }

                        public Torch(string name, int hours)
                        {
                            Name = name;
                            Hours = hours;
                        }

                        public void Deconstruct(out string name, out int hours)
                        {
                            name = Name;
                        }
                    }
                    """,
                ExpectedOutput = "Pine torch: 4 hours",
                Hint = "Every out parameter needs a value before the method ends. One of them never gets one.",
                Solution = """
                    var torch = new Torch("Pine torch", 4);
                    var (name, hours) = torch;
                    Console.WriteLine($"{name}: {hours} hours");

                    class Torch
                    {
                        public string Name { get; }
                        public int Hours { get; }

                        public Torch(string name, int hours)
                        {
                            Name = name;
                            Hours = hours;
                        }

                        public void Deconstruct(out string name, out int hours)
                        {
                            name = Name;
                            hours = Hours;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When you write `var (a, b) = hero;`, what does C# look for?",
                null,
                ["A method called Deconstruct with two out parameters that returns void", "Two properties called a and b", "A constructor with two parameters", "An interface that marks the class as deconstructable"],
                0,
                "Deconstruction is pattern-based: a void method called Deconstruct with the right number of out parameters is all it needs."),
            new QuizQuestion(
                "How are the pieces matched to your variables?",
                null,
                ["By position: the first out parameter goes to the first variable", "By name: name goes to name", "By type: strings first, then numbers", "Alphabetically"],
                0,
                "Names don't matter, only order. That's why Deconstruct should use the same order as the constructor."),
            new QuizQuestion(
                "What does `_` do in `var (_, level) = hero;`?",
                null,
                ["Discards the first piece", "Stores the first piece in a variable called _", "Skips calling Deconstruct", "Makes level optional"],
                0,
                "A discard says you don't need that piece. Deconstruct still hands it back; it's just thrown away."),
            new QuizQuestion(
                "Can a class have two Deconstruct methods?",
                null,
                ["Yes, if they have different numbers of out parameters", "No, only one is allowed", "Yes, if their parameter names differ", "Only if one of them is static"],
                0,
                "The number of variables you write picks the overload, so the counts must differ."),
            new QuizQuestion(
                "What does CS0177 mean in a Deconstruct method?",
                null,
                ["One of its out parameters isn't assigned before it finishes", "It returns a value", "It has no parameters", "It has the wrong name"],
                0,
                "Every out parameter must be given a value on every path through the method."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.7.c1", "What does a Deconstruct method do?", "It takes an object apart into separate variables, so var (name, level) = hero; works. It's the mirror image of a constructor."),
            new RecapCard("2.3.7.c2", "The shape of a Deconstruct method", "public void Deconstruct(out T1 a, out T2 b): named Deconstruct, returns void, and every piece is an out parameter."),
            new RecapCard("2.3.7.c3", "How are deconstructed pieces matched?", "By position. Keep Deconstruct's order the same as the constructor's to avoid surprises."),
            new RecapCard("2.3.7.c4", "How do you skip a piece when deconstructing?", "Use the discard _, as in var (_, level) = hero;"),
        ],
    };

    private static LessonContent ChoosingHowObjectsGetCreated() => new()
    {
        LessonId = "2.3.8",
        Concept = """
            You now have a whole toolbox for creating objects. This lesson is about choosing, because the way a class gets created is part of its design. It decides what callers must say, what they can leave out, and what they can never get wrong.

            **Start with one question: what can this object not exist without?** Those values go in **constructor parameters**. A hero needs a name. A quest needs an id. The compiler then makes every caller supply them, and the constructor can check them before anyone sees the object.

            **Then ask what has a sensible default.** Those can be **optional parameters**, extra **overloads** that chain to a main constructor, or `init` properties set by an **object initializer**. Initializers shine when there are several optional extras: `new Item("Oak bow", 9) { Rarity = "Uncommon" }` says exactly what's special and nothing more. A call like `new Lantern("Brass lantern", 6, true, false)` is hard to read; named properties aren't.

            **Need a name for a way of creating?** Use a **static factory method**: a static method that builds an object and returns it.

            ```
            var wolf = Monster.Normal("Grey wolf", 40);
            var alpha = Monster.Elite("Grey wolf", 40);
            ```

            Constructors all share the class's name, so two that take the same parameter types clash (**CS0111**). Factory methods each have their own name, and the name says what you get. Make the constructor `private` and the factories become the only way in: code outside the class that tries `new` gets error **CS0122**, because the constructor is inaccessible. (Unit 2.4 covers access modifiers in full.)

            **A short class that just keeps what it's given?** A **primary constructor** says it in one line.

            **Setup shared by the whole class?** A **static constructor**, or simply a static initializer when one value will do.

            **Required members and constructors together.** If you mark properties `required` and also offer a constructor that sets them, callers using that constructor still get **CS9035**, because the compiler doesn't look inside constructors to see what they set. Mark the constructor with `[SetsRequiredMembers]`, from `using System.Diagnostics.CodeAnalysis;`, to promise that it sets them all.

            **An everyday analogy.** A blacksmith's shop has a counter for custom orders (the constructor: tell me exactly what you need), a rack of ready-made pieces with names like "Militia sword" (factory methods), and a list of extras you can ask for, such as engraving (initializers). Each way of ordering suits a different customer.

            **What a constructor shouldn't do.** Keep constructors quick and predictable. They set up a valid object and nothing else: no long calculations, no reading files, and no printing in real code (the printing in this unit was there to show you the order). Work like loading a save game belongs in a method you call on purpose.

            **Bigger tools, later:** the builder pattern (unit 10.2) for objects with many optional parts, and dependency injection (unit 10.6), where constructor parameters are how a class asks for the helpers it needs.
            """,
        UnderTheHood = """
            A static factory method is ordinary code. `Monster.Elite("Wolf", 40)` is a call to a static method that happens to contain `new`. The compiler treats it like any other method, and the cost is one extra method call, which is tiny.

            Because it's just a method, a factory can do things a constructor can't:

            - It has a name of its own, so `Normal` and `Elite` can take the same parameters.
            - It can decide **which** object to return: one it made earlier and kept, or (from unit 2.6) an object of a more specific class.
            - It can work things out before calling `new`, with no rules about what may run first.

            A `private` constructor is checked when compiling. Every `new Monster(...)` is checked against the constructor's access level. Inside the class, including its static factory methods, private members are allowed. Outside, the compiler stops you with CS0122. Nothing is checked at run time.

            `[SetsRequiredMembers]` is an **attribute**: a label stored with the constructor in the compiled program. When the compiler checks a `new` for missing required members, it skips the check for a constructor with that label. It takes your word for it and doesn't verify that the constructor really sets them, so only use it when it does.
            """,
        Examples =
        [
            new WorkedExample(
                "Factory methods with names",
                """
                var wolf = Monster.Normal("Grey wolf", 40);
                var alpha = Monster.Elite("Grey wolf", 40);

                Console.WriteLine(wolf.Describe());
                Console.WriteLine(alpha.Describe());

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }

                    private Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public static Monster Normal(string name, int health) => new(name, health);

                    public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                    public string Describe() => $"{Name}: {Health} HP";
                }
                """,
                """
                - The constructor is `private`, so the only way to get a `Monster` from outside is through `Normal` or `Elite`.
                - Both factories take the same parameters, a name and health. Two constructors couldn't do that, but two named methods can.
                - `Elite` adjusts the values before calling the constructor: it marks the name and triples the health.
                - `new(name, health)` is target-typed `new`: the method returns a `Monster`, so C# knows what to create.

                It prints `Grey wolf: 40 HP`, then `Grey wolf (elite): 120 HP`.

                Try `new Monster("Rat", 10)` on line 3 and read the CS0122 error.
                """),
            new WorkedExample(
                "Required members with a constructor",
                """
                using System.Diagnostics.CodeAnalysis;

                var rats = new Quest { Id = "Z01-Q004", Title = "Rats in the cellar" };
                var bell = new Quest("Z03-Q007", "The drowned bell") { Gold = 45 };

                Console.WriteLine(rats.Describe());
                Console.WriteLine(bell.Describe());

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                    public int Gold { get; init; } = 10;

                    public Quest()
                    {
                    }

                    [SetsRequiredMembers]
                    public Quest(string id, string title)
                    {
                        Id = id;
                        Title = title;
                    }

                    public string Describe() => $"{Id} {Title}: {Gold} gold";
                }
                """,
                """
                `Quest` offers two ways in, and both guarantee an id and a title.

                - `new Quest { ... }` uses the parameterless constructor, so the compiler checks that the initializer sets both required members.
                - `new Quest("Z03-Q007", "The drowned bell")` uses the constructor marked `[SetsRequiredMembers]`, so the compiler trusts it to set them. The initializer only adds the gold.
                - The `using` line at the top makes the attribute's name available (lesson 1.18.5).

                It prints `Z01-Q004 Rats in the cellar: 10 gold`, then `Z03-Q007 The drowned bell: 45 gold`.

                Try deleting `[SetsRequiredMembers]`. The line that creates `bell` fails with CS9035, even though the constructor plainly sets both.
                """),
            new WorkedExample(
                "Must-haves in the constructor, extras in the initializer",
                """
                var staff = new Item("Ashwood staff", 15) { Rarity = "Rare", Flavour = "Still warm from the fire." };
                var tunic = new Item("Rough tunic", 70);

                Console.WriteLine(staff.Describe());
                Console.WriteLine(tunic.Describe());

                class Item
                {
                    public string Name { get; }
                    public int Level { get; }
                    public string Rarity { get; init; } = "Common";
                    public string Flavour { get; init; } = "";

                    public Item(string name, int level)
                    {
                        Name = name;
                        Level = Math.Clamp(level, 1, 60);
                    }

                    public string Describe() =>
                        Flavour == "" ? $"{Name} (level {Level}, {Rarity})" : $"{Name} (level {Level}, {Rarity}): {Flavour}";
                }
                """,
                """
                Every item must have a name and a level, so they're constructor parameters, and the level is checked there. Rarity and flavour text are optional, with sensible defaults, so they're `init` properties.

                - The staff sets both extras in its initializer.
                - The tunic sets neither, and asks for level 70, which the constructor clamps to 60, the level cap.

                It prints `Ashwood staff (level 15, Rare): Still warm from the fire.`, then `Rough tunic (level 60, Common)`.

                Each line of code says only what's special about that item. Try giving the tunic `{ Rarity = "Uncommon" }`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var rat = new Monster("Rat", 10);

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }

                    private Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public static Monster Normal(string name, int health) => new(name, health);
                }
                """,
                "What happens?",
                ["Error CS0122: the constructor is inaccessible due to its protection level", "It makes a rat with 10 HP", "Error CS7036: an argument is missing", "It compiles, and Normal is called instead"],
                0,
                "The constructor is private, so only code inside Monster can call it. Outside code has to use Monster.Normal."),
            new PredictQuestion(
                """
                var quest = new Quest("Z01-Q004", "Rats in the cellar");

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }

                    public Quest(string id, string title)
                    {
                        Id = id;
                        Title = title;
                    }
                }
                """,
                "What happens?",
                ["Error CS9035: the required members must be set in the object initializer", "It compiles, because the constructor sets both", "Error CS0200: Id is read only", "A warning, and then it runs"],
                0,
                "The compiler doesn't look inside the constructor. Without [SetsRequiredMembers], it still expects the initializer to set Id and Title."),
            new PredictQuestion(
                """
                var king = Monster.Elite("Rat king", 50);
                Console.WriteLine(king.Describe());

                class Monster
                {
                    public string Name { get; }
                    public int Health { get; }

                    private Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                    public string Describe() => $"{Name}: {Health} HP";
                }
                """,
                "What does this print?",
                ["Rat king (elite): 150 HP", "Rat king: 50 HP", "Rat king (elite): 50 HP", "Error CS0122"],
                0,
                "Elite is inside the class, so it may use the private constructor. It changes both values before passing them on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the recipes",
                Prompt = "Add two static factory methods: `Minor()` returns a `Minor potion` that heals 25, and `Greater()` returns a `Greater potion` that heals 60.",
                StarterCode = """
                    var minor = Potion.Minor();
                    var greater = Potion.Greater();

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }
                    }
                    """,
                ExpectedOutput = "Minor potion heals 25\nGreater potion heals 60",
                MustContain = ["public static Potion Minor()", "public static Potion Greater()"],
                Hint = "public static Potion Minor() => new(\"Minor potion\", 25); and the same shape for Greater.",
                Solution = """
                    var minor = Potion.Minor();
                    var greater = Potion.Greater();

                    Console.WriteLine($"{minor.Name} heals {minor.Heal}");
                    Console.WriteLine($"{greater.Name} heals {greater.Heal}");

                    class Potion
                    {
                        public string Name { get; }
                        public int Heal { get; }

                        public Potion(string name, int heal)
                        {
                            Name = name;
                            Heal = heal;
                        }

                        public static Potion Minor() => new("Minor potion", 25);

                        public static Potion Greater() => new("Greater potion", 60);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Only through the front door",
                Prompt = "Every monster should come from `Normal` or `Elite`, never from a bare `new` outside the class. Make the constructor `private`. Nothing else needs to change.",
                StarterCode = """
                    var wolf = Monster.Normal("Grey wolf", 40);
                    var alpha = Monster.Elite("Grey wolf", 40);

                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(alpha.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public static Monster Normal(string name, int health) => new(name, health);

                        public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40 HP\nGrey wolf (elite): 120 HP",
                MustContain = ["private Monster("],
                Hint = "Change the word public in front of the constructor to private. The factories are inside the class, so they can still use it.",
                Solution = """
                    var wolf = Monster.Normal("Grey wolf", 40);
                    var alpha = Monster.Elite("Grey wolf", 40);

                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(alpha.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        private Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public static Monster Normal(string name, int health) => new(name, health);

                        public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep your promise",
                Prompt = "Line 1 fails with **CS9035**: the required members must be set in the object initializer. The constructor does set them, so mark it with `[SetsRequiredMembers]`. You'll also need `using System.Diagnostics.CodeAnalysis;` at the very top.",
                StarterCode = """
                    var quest = new Quest("Z02-Q003", "Wolves at the mill");
                    Console.WriteLine($"{quest.Id} {quest.Title}: {quest.Gold} gold");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                        public int Gold { get; init; } = 10;

                        public Quest(string id, string title)
                        {
                            Id = id;
                            Title = title;
                        }
                    }
                    """,
                ExpectedOutput = "Z02-Q003 Wolves at the mill: 10 gold",
                MustContain = ["[SetsRequiredMembers]"],
                Hint = "The attribute goes on its own line, directly above public Quest(string id, string title). using directives come before every other line.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var quest = new Quest("Z02-Q003", "Wolves at the mill");
                    Console.WriteLine($"{quest.Id} {quest.Title}: {quest.Gold} gold");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                        public int Gold { get; init; } = 10;

                        [SetsRequiredMembers]
                        public Quest(string id, string title)
                        {
                            Id = id;
                            Title = title;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Readable settings",
                Prompt = "What does `true` mean in `new Lantern(\"Brass lantern\", 6, true)`? Nobody can tell without looking. Keep the name and hours in the constructor, but make `IsLit` an `init` property and set it with an object initializer, so the call reads `{ IsLit = true }`.",
                StarterCode = """
                    var lantern = new Lantern("Brass lantern", 6, true);
                    Console.WriteLine(lantern.Describe());

                    class Lantern
                    {
                        public string Name { get; }
                        public int Hours { get; }
                        public bool IsLit { get; }

                        public Lantern(string name, int hours, bool isLit)
                        {
                            Name = name;
                            Hours = hours;
                            IsLit = isLit;
                        }

                        public string Describe() => $"{Name}: {Hours} hours, {(IsLit ? "lit" : "dark")}";
                    }
                    """,
                ExpectedOutput = "Brass lantern: 6 hours, lit",
                MustContain = ["IsLit = true"],
                MustNotContain = [", true)"],
                Hint = "Remove the isLit parameter and its assignment, change IsLit to { get; init; }, and add { IsLit = true } after new Lantern(\"Brass lantern\", 6).",
                Solution = """
                    var lantern = new Lantern("Brass lantern", 6) { IsLit = true };
                    Console.WriteLine(lantern.Describe());

                    class Lantern
                    {
                        public string Name { get; }
                        public int Hours { get; }
                        public bool IsLit { get; init; }

                        public Lantern(string name, int hours)
                        {
                            Name = name;
                            Hours = hours;
                        }

                        public string Describe() => $"{Name}: {Hours} hours, {(IsLit ? "lit" : "dark")}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Warrior or mage?",
                Prompt = """
                    Ayla should be a warrior and Bram a mage, but the two constructors clash with **CS0111**: they have the same parameter types.

                    Replace them with one `private` constructor that takes a name, a calling and health, plus two static factory methods: `Warrior(name)` makes a warrior with 140 health, and `Mage(name)` a mage with 90. Use them to create the heroes.
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }
                        public string Calling { get; }
                        public int Health { get; }

                        public Hero(string name)
                        {
                            Name = name;
                            Calling = "warrior";
                            Health = 140;
                        }

                        public Hero(string name)
                        {
                            Name = name;
                            Calling = "mage";
                            Health = 90;
                        }

                        public string Describe() => $"{Name} the {Calling}: {Health} HP";
                    }
                    """,
                ExpectedOutput = "Ayla the warrior: 140 HP\nBram the mage: 90 HP",
                MustContain = ["private Hero(", "public static Hero Warrior(", "public static Hero Mage("],
                Hint = "Each factory is one line, such as public static Hero Warrior(string name) => new(name, \"warrior\", 140); Then create the heroes with Hero.Warrior(\"Ayla\") and Hero.Mage(\"Bram\").",
                Solution = """
                    var ayla = Hero.Warrior("Ayla");
                    var bram = Hero.Mage("Bram");

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }
                        public string Calling { get; }
                        public int Health { get; }

                        private Hero(string name, string calling, int health)
                        {
                            Name = name;
                            Calling = calling;
                            Health = health;
                        }

                        public static Hero Warrior(string name) => new(name, "warrior", 140);

                        public static Hero Mage(string name) => new(name, "mage", 90);

                        public string Describe() => $"{Name} the {Calling}: {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Spawns and bosses",
                Prompt = """
                    Fill in `Monster`:

                    - A private constructor that takes a name, a level and health.
                    - `Spawn(name, level)` gives `20 + level × 12` health.
                    - `Boss(name, level)` gives five times that.

                    Keep the health formula in one place, such as a private static method both factories call.
                    """,
                StarterCode = """
                    var rat = Monster.Spawn("Rat", 1);
                    var king = Monster.Boss("Rat king", 4);

                    Console.WriteLine(rat.Describe());
                    Console.WriteLine(king.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Health { get; }

                        // Add a private constructor and the two factory methods.

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
                ExpectedOutput = "Rat (level 1): 32 HP\nRat king (level 4): 340 HP",
                MustContain = ["private Monster(", "public static Monster Spawn(", "public static Monster Boss("],
                MustNotContain = ["340"],
                Hint = "private static int BaseHealth(int level) => 20 + level * 12; then Boss passes BaseHealth(level) * 5 to the constructor.",
                Solution = """
                    var rat = Monster.Spawn("Rat", 1);
                    var king = Monster.Boss("Rat king", 4);

                    Console.WriteLine(rat.Describe());
                    Console.WriteLine(king.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Health { get; }

                        private Monster(string name, int level, int health)
                        {
                            Name = name;
                            Level = level;
                            Health = health;
                        }

                        public static Monster Spawn(string name, int level) => new(name, level, BaseHealth(level));

                        public static Monster Boss(string name, int level) => new(name, level, BaseHealth(level) * 5);

                        private static int BaseHealth(int level) => 20 + level * 12;

                        public string Describe() => $"{Name} (level {Level}): {Health} HP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e7",
                Tier = ExerciseTier.Challenge,
                Title = "The company",
                Prompt = """
                    Write a `Companion` class so this program works:

                    - A constructor takes a name, a role and a loyalty that defaults to 50. Loyalty is kept between 0 and 100.
                    - A static factory, `Stranger(name)`, makes a `Scout` with loyalty 10.
                    - A `Deconstruct` method hands back the name, the role and the loyalty.
                    """,
                StarterCode = """
                    Companion[] company = [new Companion("Tamsin", "Fighter"), new Companion("Orrin", "Healer", 130), Companion.Stranger("Wren")];

                    foreach (var (name, role, loyalty) in company)
                    {
                        Console.WriteLine($"{name} the {role}: loyalty {loyalty}");
                    }

                    // Write the Companion class here.
                    """,
                ExpectedOutput = "Tamsin the Fighter: loyalty 50\nOrrin the Healer: loyalty 100\nWren the Scout: loyalty 10",
                MustContain = ["public static Companion Stranger(", "Deconstruct"],
                Hint = "Use an optional parameter for loyalty and Math.Clamp in the constructor. The factory is one line that calls the constructor with \"Scout\" and 10.",
                Solution = """
                    Companion[] company = [new Companion("Tamsin", "Fighter"), new Companion("Orrin", "Healer", 130), Companion.Stranger("Wren")];

                    foreach (var (name, role, loyalty) in company)
                    {
                        Console.WriteLine($"{name} the {role}: loyalty {loyalty}");
                    }

                    class Companion
                    {
                        public string Name { get; }
                        public string Role { get; }
                        public int Loyalty { get; }

                        public Companion(string name, string role, int loyalty = 50)
                        {
                            Name = name;
                            Role = role;
                            Loyalty = Math.Clamp(loyalty, 0, 100);
                        }

                        public static Companion Stranger(string name) => new(name, "Scout", 10);

                        public void Deconstruct(out string name, out string role, out int loyalty) =>
                            (name, role, loyalty) = (Name, Role, Loyalty);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.3.8.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Must-haves and extras",
                Prompt = "Write `Item` so that every item must be given a name and a level by its constructor, while `Rarity` (default `Common`) and `Flavour` (default empty) are optional `init` properties. `Describe()` returns text like `Cloth cap (level 2, Common)`, adding `: ` and the flavour when there is one.",
                StarterCode = """
                    var bow = new Item("Oak bow", 9) { Rarity = "Uncommon", Flavour = "Strung with wolf gut." };
                    var cap = new Item("Cloth cap", 2);

                    Console.WriteLine(bow.Describe());
                    Console.WriteLine(cap.Describe());

                    // Write the Item class here.
                    """,
                ExpectedOutput = "Oak bow (level 9, Uncommon): Strung with wolf gut.\nCloth cap (level 2, Common)",
                MustContain = ["init;"],
                Hint = "Name and Level are get-only and set by the constructor. Rarity and Flavour are { get; init; } with initializers. In Describe, check whether Flavour is empty.",
                Solution = """
                    var bow = new Item("Oak bow", 9) { Rarity = "Uncommon", Flavour = "Strung with wolf gut." };
                    var cap = new Item("Cloth cap", 2);

                    Console.WriteLine(bow.Describe());
                    Console.WriteLine(cap.Describe());

                    class Item
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public string Rarity { get; init; } = "Common";
                        public string Flavour { get; init; } = "";

                        public Item(string name, int level)
                        {
                            Name = name;
                            Level = level;
                        }

                        public string Describe() =>
                            Flavour == "" ? $"{Name} (level {Level}, {Rarity})" : $"{Name} (level {Level}, {Rarity}): {Flavour}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.3.8.d1",
                Prompt = "This should print `Rat: 10 HP`. The compiler says **CS0122**: 'Monster.Monster(string, int)' is inaccessible due to its protection level.",
                BrokenCode = """
                    var rat = new Monster("Rat", 10);
                    Console.WriteLine(rat.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        private Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public static Monster Normal(string name, int health) => new(name, health);

                        public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
                ExpectedOutput = "Rat: 10 HP",
                Hint = "The constructor is private on purpose. Create the rat through one of the class's factory methods instead.",
                Solution = """
                    var rat = Monster.Normal("Rat", 10);
                    Console.WriteLine(rat.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        private Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public static Monster Normal(string name, int health) => new(name, health);

                        public static Monster Elite(string name, int health) => new($"{name} (elite)", health * 3);

                        public string Describe() => $"{Name}: {Health} HP";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.3.8.d2",
                Prompt = "This should print `Z01-Q004: Rats in the cellar`. The compiler says **CS0246**: it can't find the type or namespace name `SetsRequiredMembers`.",
                BrokenCode = """
                    var quest = new Quest("Z01-Q004", "Rats in the cellar");
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }

                        [SetsRequiredMembers]
                        public Quest(string id, string title)
                        {
                            Id = id;
                            Title = title;
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q004: Rats in the cellar",
                Hint = "SetsRequiredMembers lives in the System.Diagnostics.CodeAnalysis namespace, which isn't one of the implicit usings.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var quest = new Quest("Z01-Q004", "Rats in the cellar");
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }

                        [SetsRequiredMembers]
                        public Quest(string id, string title)
                        {
                            Id = id;
                            Title = title;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A value every object must have, such as a hero's name, belongs...",
                null,
                ["In a constructor parameter", "In an optional init property", "In a static constructor", "In a Deconstruct method"],
                0,
                "A constructor parameter makes every caller supply it, and lets the constructor check it before anyone sees the object."),
            new QuizQuestion(
                "Why choose a static factory method, such as `Monster.Elite(...)`, over another constructor?",
                null,
                ["It has its own name, so two ways of creating with the same parameter types can both exist", "Factory methods create objects without calling a constructor", "Constructors can't adjust their arguments", "Factory methods can change get-only properties after creation"],
                0,
                "Constructors all share the class's name, so two with the same parameter types clash with CS0111. Named methods don't."),
            new QuizQuestion(
                "What does making a constructor `private` do?",
                null,
                ["Only code inside the class can use it, so outside code must go through the factories", "It stops the class being used at all", "It makes the constructor run only once", "It hides the object's properties"],
                0,
                "new from outside the class gives CS0122. Static factory methods inside the class can still call it."),
            new QuizQuestion(
                "What does `[SetsRequiredMembers]` on a constructor tell the compiler?",
                null,
                ["This constructor sets every required member, so callers using it don't have to", "Every property is now required", "The constructor must be called with named arguments", "Required members can be changed after creation"],
                0,
                "The compiler takes the attribute on trust, so only use it on a constructor that really sets them all."),
            new QuizQuestion(
                "Which of these belongs in a constructor?",
                null,
                ["Checking the values it's given and setting up a valid object", "Loading a save game from a file", "Printing a welcome message for the player", "Running the whole game loop"],
                0,
                "Constructors should be quick and predictable. Bigger work belongs in methods you call on purpose."),
        ],
        RecapCards =
        [
            new RecapCard("2.3.8.c1", "Constructor parameter, initializer or factory?", "Parameters for must-haves. Initializers for optional extras with defaults. A named factory method when there are different kinds of creation."),
            new RecapCard("2.3.8.c2", "What is a static factory method?", "A static method that creates and returns an object, such as Monster.Elite(name, health). Its name says what you get."),
            new RecapCard("2.3.8.c3", "Why make a constructor private?", "So objects can only be created inside the class, usually through its factory methods. new from outside gives CS0122."),
            new RecapCard("2.3.8.c4", "What is [SetsRequiredMembers] for?", "Marking a constructor that sets every required member, so callers using it don't get CS9035. It needs using System.Diagnostics.CodeAnalysis;"),
        ],
    };
}
