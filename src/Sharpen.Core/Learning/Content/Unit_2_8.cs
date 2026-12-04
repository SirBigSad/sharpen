namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.8, Interfaces: contracts that let unrelated types share a capability.</summary>
internal static class Unit_2_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatInterfacesAre(),
        ImplementingInterfaces(),
        MultipleInterfaces(),
        ExplicitImplementation(),
        DefaultInterfaceMethods(),
        StaticAbstractMembers(),
        InterfacesVsAbstractClasses(),
        CommonDotNetInterfaces(),
        ProgrammingToAnInterface(),
        InterfaceSegregation(),
    ];

    private static LessonContent WhatInterfacesAre() => new()
    {
        LessonId = "2.8.1",
        Concept = """
            An **interface** is a contract: a named list of members that a type promises to have, with no code saying how they work.

            ```
            interface IDamageable
            {
                void TakeDamage(int amount);
            }
            ```

            **Why interfaces exist.** In units 2.6 and 2.7, classes shared behaviour through a base class: a wolf and a bandit are both kinds of `Enemy`. But plenty of things in a game can take damage without being enemies: a barrel, a locked door, a training dummy. They share a *capability*, not a family. Making `Barrel` derive from `Enemy` would be a lie, and a class only gets one base class anyway. An interface lets completely unrelated classes promise the same capability, so one piece of code can work with all of them.

            **An everyday picture.** A notice pinned up at the inn: "Wanted: anyone who can carry a letter to Thornwick." The notice doesn't care whether you're a courier, a ranger or the miller's son. It only cares that you can carry a letter. The notice is the interface. Everyone who takes the job is a class that **implements** it.

            **The rules:**

            - Declare one with the `interface` keyword. By convention the name starts with a capital `I`, usually followed by a capability: `IDamageable`, `IHealable`, `IDescribable`. .NET's own interfaces follow the same pattern, like `IDisposable`.
            - A method in an interface has no body, just a semicolon. (Lesson 2.8.5 shows that interfaces can supply bodies too.)
            - Members are **public** automatically, so you don't write `public`.
            - A class signs the contract with a colon, `class Barrel : IDamageable`, and must then supply every member, as a public member. Lesson 2.8.2 covers the exact rules.
            - An interface is a **type**. Use it for variables, parameters, return types and arrays: `IDamageable[] targets = [wolf, barrel];`. Any object whose class implements the interface fits.
            - Through an interface variable, you can only use the interface's members (plus the few every object has, like `ToString`), even when the object has more.
            - An interface has no code to run, so you can't create one: `new IDamageable()` is an error.
            - An interface holds no data for its objects. It can't declare instance fields, but it can promise a property, like `int Health { get; }`.

            **The errors to know:**

            - **CS0535**: a class says it implements an interface but is missing one of its members.
            - **CS0144**: Cannot create an instance of the abstract type or interface. Create an object of a class that implements it instead.
            - **CS0525**: Interfaces cannot contain instance fields. Promise a property instead.
            - **CS1061**: the type doesn't contain a definition for that member. Through an interface variable, that means the interface doesn't declare it.
            """,
        UnderTheHood = """
            In the compiled assembly, an interface is a type, just like a class. Its metadata marks it as an interface and as abstract, and each of its methods is recorded as abstract and virtual: a name and a signature with no code.

            When a class lists an interface, the compiler checks that every member has a match, then records the interface in the class's metadata. When the runtime loads the class, it works out which of the class's methods fulfils each interface member.

            A call through an interface variable, like `target.TakeDamage(12)`, compiles to "call `IDamageable.TakeDamage` on this object". The compiled code doesn't know whether the object is a wolf or a barrel. At run time, the runtime looks at the object's real class, finds the method that fulfils `TakeDamage`, and calls it. It's built to make repeated calls quick, so the extra step costs very little.

            **The variable decides what you may ask. The object decides what happens.** An interface variable holds a reference, exactly like a class variable. `IDamageable target = wolf;` doesn't copy the wolf or change it: both variables point at the same object on the heap (lesson 2.1.9). The variable's type only decides which members the compiler lets you use. It's the same idea as a base-class variable in unit 2.7, applied to a capability instead of a family.

            **Why not let a class have several base classes?** Some languages allow that, and it causes real trouble when two base classes both bring fields for the same thing. C# gives each class one base class and lets it implement as many interfaces as it likes (lesson 2.8.3). Interfaces bring no fields, so there's no data for them to fight over.
            """,
        Examples =
        [
            new WorkedExample(
                "Two unrelated things that can be hit",
                """
                IDamageable[] targets = [new Wolf(), new Barrel()];
                foreach (IDamageable target in targets)
                {
                    target.TakeDamage(12);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Wolf : IDamageable
                {
                    private int _health = 40;

                    public void TakeDamage(int amount)
                    {
                        _health -= amount;
                        Console.WriteLine($"The wolf yelps. Health: {_health}");
                    }
                }

                class Barrel : IDamageable
                {
                    private int _durability = 10;

                    public void TakeDamage(int amount)
                    {
                        _durability -= amount;
                        Console.WriteLine(_durability <= 0 ? "The barrel bursts. Apples roll everywhere." : "The barrel cracks.");
                    }
                }
                """,
                """
                This prints `The wolf yelps. Health: 28`, then `The barrel bursts. Apples roll everywhere.`

                - `interface IDamageable` declares the contract: anything damageable has a `TakeDamage` method that takes an `int`. There's no body, just a semicolon.
                - `class Wolf : IDamageable` and `class Barrel : IDamageable` both sign it. Each supplies its own public `TakeDamage`, with its own idea of what damage means.
                - The array's element type is the interface, so it can hold a wolf and a barrel side by side, even though the two classes have nothing else in common.
                - The loop doesn't know or care what each target really is. It calls `TakeDamage`, and each object runs its own code.

                Try adding a third class, such as a `TrainingDummy` that prints `Thwack!`, and put one in the array. The loop doesn't change at all.
                """),
            new WorkedExample(
                "An interface as a parameter",
                """
                var bandit = new Bandit();
                var door = new OakDoor();

                Strike(bandit, 15);
                Strike(door, 15);
                Strike(door, 15);

                static void Strike(IDamageable target, int amount)
                {
                    Console.WriteLine($"You strike for {amount}.");
                    target.TakeDamage(amount);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Bandit : IDamageable
                {
                    public int Health { get; private set; } = 60;

                    public void TakeDamage(int amount)
                    {
                        Health -= amount;
                        Console.WriteLine($"The bandit staggers. Health: {Health}");
                    }
                }

                class OakDoor : IDamageable
                {
                    public int Toughness { get; private set; } = 25;

                    public void TakeDamage(int amount)
                    {
                        Toughness -= amount;
                        Console.WriteLine(Toughness > 0 ? $"The door holds. Toughness: {Toughness}" : "The door gives way.");
                    }
                }
                """,
                """
                This prints:

                ```
                You strike for 15.
                The bandit staggers. Health: 45
                You strike for 15.
                The door holds. Toughness: 10
                You strike for 15.
                The door gives way.
                ```

                - `Strike` takes an `IDamageable`, not a `Bandit` or an `OakDoor`. One method works for both, and for any class written later that signs the same contract.
                - Passing `bandit` to `Strike` converts the reference to `IDamageable` automatically, because `Bandit` implements it. Nothing is copied: `target` points at the same bandit.
                - Inside `Strike`, only `TakeDamage` is available. Try writing `Console.WriteLine(target.Health);` there: that's CS1061, because the interface promises nothing about health, and a door doesn't even have any.
                """),
            new WorkedExample(
                "An interface can promise a property",
                """
                INamed[] party = [new Hero("Ayla"), new Companion("Bram", "wolfhound")];
                foreach (INamed member in party)
                {
                    Console.WriteLine(member.Name);
                }

                interface INamed
                {
                    string Name { get; }
                }

                class Hero(string name) : INamed
                {
                    public string Name { get; } = name;
                }

                class Companion(string name, string kind) : INamed
                {
                    public string Name => $"{name} the {kind}";
                }
                """,
                """
                This prints `Ayla`, then `Bram the wolfhound`.

                - `string Name { get; }` in an interface isn't a field and isn't an auto-property. It's a promise: "you'll be able to read a `Name`".
                - `Hero` keeps the promise with an auto-property that stores the name.
                - `Companion` keeps it with a computed property that builds the name every time it's read. The interface doesn't care how, as long as there's a public getter.

                Try adding `int age;` inside the interface. You'll get CS0525: an interface can promise things, but it can't hold data.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IDamageable target = new Wolf();
                target.TakeDamage(5);
                target.TakeDamage(5);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Wolf : IDamageable
                {
                    private int _health = 30;

                    public void TakeDamage(int amount)
                    {
                        _health -= amount;
                        Console.WriteLine(_health);
                    }
                }
                """,
                "What does this print?",
                ["25, then 20", "30, then 30, because an interface variable can't change the object", "Nothing, because IDamageable has no code", "Error CS0144, because an interface can't be a variable's type"],
                0,
                "The variable's type is the interface, but the object is a real Wolf. Both calls run Wolf's TakeDamage on the same object, so its health goes down twice."),
            new PredictQuestion(
                """
                IDamageable target = new IDamageable();
                target.TakeDamage(5);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }
                """,
                "What happens?",
                ["Error CS0144: you can't create an instance of an interface", "It makes an empty object that ignores the damage", "It prints nothing and ends normally", "Error CS0535, because nothing implements IDamageable"],
                0,
                "An interface is only a promise. It has no code to run, so there's nothing to create. You need an object of a class that implements it."),
            new PredictQuestion(
                """
                IDamageable target = new Slime();
                Console.WriteLine(target.Name);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Slime : IDamageable
                {
                    public string Name { get; } = "Green slime";

                    public void TakeDamage(int amount) => Console.WriteLine("Squelch!");
                }
                """,
                "What happens?",
                ["Error CS1061, because IDamageable has no Name", "It prints Green slime", "It prints Slime", "It prints Squelch!"],
                0,
                "Through an IDamageable variable you can only use what IDamageable promises. The object really has a Name, but the variable's type doesn't mention one, so the compiler won't let you ask."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Declare the contract",
                Prompt = "The compiler says **CS0246: The type or namespace name 'IDamageable' could not be found**. Both classes sign a contract that doesn't exist yet. Declare the interface `IDamageable` with one method, `void TakeDamage(int amount);`, so the program prints `Goblin health: 22` and `The crate splits open.`",
                StarterCode = """
                    IDamageable[] targets = [new Goblin(), new Crate()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(8);
                    }

                    // Declare the IDamageable interface here.

                    class Goblin : IDamageable
                    {
                        private int _health = 30;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Goblin health: {_health}");
                        }
                    }

                    class Crate : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The crate splits open.");
                    }
                    """,
                ExpectedOutput = "Goblin health: 22\nThe crate splits open.",
                MustContain = ["interface IDamageable"],
                Hint = "Write interface IDamageable, then braces. Inside, the method's signature ends with a semicolon instead of a body.",
                Solution = """
                    IDamageable[] targets = [new Goblin(), new Crate()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(8);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Goblin : IDamageable
                    {
                        private int _health = 30;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Goblin health: {_health}");
                        }
                    }

                    class Crate : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The crate splits open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Sign the contract",
                Prompt = "The compiler won't put a `Chest` in the array: `Chest` has a `TakeDamage` method, but it never promised to be `IDamageable`. Add the promise to the class, so the program prints `Bones rattle. Health: 25` and `The lock snaps. Inside: 12 gold.`",
                StarterCode = """
                    IDamageable[] targets = [new Skeleton(), new Chest()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(20);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Skeleton : IDamageable
                    {
                        private int _health = 45;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Bones rattle. Health: {_health}");
                        }
                    }

                    class Chest
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The lock snaps. Inside: 12 gold.");
                    }
                    """,
                ExpectedOutput = "Bones rattle. Health: 25\nThe lock snaps. Inside: 12 gold.",
                MustContain = ["class Chest : IDamageable"],
                Hint = "Having a method with the right name isn't enough. A class has to say which interfaces it implements, after a colon, just like Skeleton does.",
                Solution = """
                    IDamageable[] targets = [new Skeleton(), new Chest()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(20);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Skeleton : IDamageable
                    {
                        private int _health = 45;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Bones rattle. Health: {_health}");
                        }
                    }

                    class Chest : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The lock snaps. Inside: 12 gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "One method for every target",
                Prompt = "Write a method `Hit` that takes any `IDamageable` and deals it 10 damage, so the program prints `Wolf health: 30` and `Barrel durability: 5`. Put it straight after the two calls, as a local function: `static void Hit(IDamageable target)`.",
                StarterCode = """
                    Hit(new Wolf());
                    Hit(new Barrel());

                    // Write the Hit method here.

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wolf : IDamageable
                    {
                        private int _health = 40;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Wolf health: {_health}");
                        }
                    }

                    class Barrel : IDamageable
                    {
                        private int _durability = 15;

                        public void TakeDamage(int amount)
                        {
                            _durability -= amount;
                            Console.WriteLine($"Barrel durability: {_durability}");
                        }
                    }
                    """,
                ExpectedOutput = "Wolf health: 30\nBarrel durability: 5",
                MustContain = ["Hit(IDamageable target)"],
                Hint = "The parameter's type is the interface, so a wolf and a barrel both fit. Inside, call TakeDamage(10) on it.",
                Solution = """
                    Hit(new Wolf());
                    Hit(new Barrel());

                    static void Hit(IDamageable target)
                    {
                        target.TakeDamage(10);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wolf : IDamageable
                    {
                        private int _health = 40;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Wolf health: {_health}");
                        }
                    }

                    class Barrel : IDamageable
                    {
                        private int _durability = 15;

                        public void TakeDamage(int amount)
                        {
                            _durability -= amount;
                            Console.WriteLine($"Barrel durability: {_durability}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Fireball",
                Prompt = "A fireball hits a rat, a scarecrow and a bandit, in that order, for 6 damage each. Put one of each in an `IDamageable[]` array, then use `foreach` to call `TakeDamage(6)` on every target. It should print `Rat health: 4`, `Straw flies everywhere.` and `Bandit health: 44`.",
                StarterCode = """
                    // Make the array and the loop here.

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Rat : IDamageable
                    {
                        private int _health = 10;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Rat health: {_health}");
                        }
                    }

                    class Scarecrow : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Straw flies everywhere.");
                    }

                    class Bandit : IDamageable
                    {
                        private int _health = 50;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Bandit health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "Rat health: 4\nStraw flies everywhere.\nBandit health: 44",
                MustContain = ["IDamageable[]", "foreach"],
                Hint = "A collection expression builds the array: IDamageable[] targets = [new Rat(), ...];. Then loop with foreach (IDamageable target in targets).",
                Solution = """
                    IDamageable[] targets = [new Rat(), new Scarecrow(), new Bandit()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(6);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Rat : IDamageable
                    {
                        private int _health = 10;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Rat health: {_health}");
                        }
                    }

                    class Scarecrow : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Straw flies everywhere.");
                    }

                    class Bandit : IDamageable
                    {
                        private int _health = 50;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Bandit health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Only ogres roar",
                Prompt = "The compiler says **CS1061: 'IDamageable' does not contain a definition for 'Roar'**. Barrels can't roar, so `Roar` doesn't belong in the interface. Inside the loop, make only ogres roar, using a pattern like `target is Ogre ogre` (lesson 2.7.4). It should print `The ogre roars!`, `Ogre health: 90` and `The barrel bursts.`",
                StarterCode = """
                    IDamageable[] targets = [new Ogre(), new Barrel()];
                    foreach (IDamageable target in targets)
                    {
                        target.Roar();
                        target.TakeDamage(30);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Ogre : IDamageable
                    {
                        private int _health = 120;

                        public void Roar() => Console.WriteLine("The ogre roars!");

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Ogre health: {_health}");
                        }
                    }

                    class Barrel : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The barrel bursts.");
                    }
                    """,
                ExpectedOutput = "The ogre roars!\nOgre health: 90\nThe barrel bursts.",
                MustContain = ["is Ogre ogre"],
                MustNotContain = ["void Roar();"],
                Hint = "Wrap the Roar call in if (target is Ogre ogre) and call it on ogre, which is an Ogre variable. TakeDamage stays outside the if, because everything takes damage.",
                Solution = """
                    IDamageable[] targets = [new Ogre(), new Barrel()];
                    foreach (IDamageable target in targets)
                    {
                        if (target is Ogre ogre)
                        {
                            ogre.Roar();
                        }

                        target.TakeDamage(30);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Ogre : IDamageable
                    {
                        private int _health = 120;

                        public void Roar() => Console.WriteLine("The ogre roars!");

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Ogre health: {_health}");
                        }
                    }

                    class Barrel : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The barrel bursts.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A promise to read",
                Prompt = "The loop can't print `item.Description` (**CS1061**), because the interface is empty. Add a read-only property `string Description { get; }` to `IDescribable`, so the program prints `A notched iron sword. Damage 12.` and `A red potion. Restores 30 health.`",
                StarterCode = """
                    IDescribable[] loot = [new Sword(), new Potion()];
                    foreach (IDescribable item in loot)
                    {
                        Console.WriteLine(item.Description);
                    }

                    interface IDescribable
                    {
                        // Promise a Description that can be read.
                    }

                    class Sword : IDescribable
                    {
                        public string Description => "A notched iron sword. Damage 12.";
                    }

                    class Potion : IDescribable
                    {
                        public string Description => "A red potion. Restores 30 health.";
                    }
                    """,
                ExpectedOutput = "A notched iron sword. Damage 12.\nA red potion. Restores 30 health.",
                MustContain = ["string Description { get; }"],
                Hint = "In an interface, a property is written like an auto-property with no access modifier and no value: just the type, the name and { get; }.",
                Solution = """
                    IDescribable[] loot = [new Sword(), new Potion()];
                    foreach (IDescribable item in loot)
                    {
                        Console.WriteLine(item.Description);
                    }

                    interface IDescribable
                    {
                        string Description { get; }
                    }

                    class Sword : IDescribable
                    {
                        public string Description => "A notched iron sword. Damage 12.";
                    }

                    class Potion : IDescribable
                    {
                        public string Description => "A red potion. Restores 30 health.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No data in a contract",
                Prompt = "The compiler says **CS0525: Interfaces cannot contain instance fields**. An interface can't hold data, but it can promise a property. Turn `Health` into a read-only property, so the program prints `Health: 180` and `Health: 140`.",
                StarterCode = """
                    IHasHealth[] party = [new Hero(), new Companion()];
                    foreach (IHasHealth member in party)
                    {
                        Console.WriteLine($"Health: {member.Health}");
                    }

                    interface IHasHealth
                    {
                        int Health;
                    }

                    class Hero : IHasHealth
                    {
                        public int Health { get; private set; } = 180;
                    }

                    class Companion : IHasHealth
                    {
                        public int Health { get; private set; } = 140;
                    }
                    """,
                ExpectedOutput = "Health: 180\nHealth: 140",
                MustContain = ["int Health { get; }"],
                Hint = "Replace the semicolon after Health with { get; }. The classes already keep that promise: each has a public getter.",
                Solution = """
                    IHasHealth[] party = [new Hero(), new Companion()];
                    foreach (IHasHealth member in party)
                    {
                        Console.WriteLine($"Health: {member.Health}");
                    }

                    interface IHasHealth
                    {
                        int Health { get; }
                    }

                    class Hero : IHasHealth
                    {
                        public int Health { get; private set; } = 180;
                    }

                    class Companion : IHasHealth
                    {
                        public int Health { get; private set; } = 140;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A prayer for everything that grows",
                Prompt = """
                    A cleric's prayer heals everything nearby: heroes and the grove's saplings alike. Write:

                    - an interface `IHealable` with a method `void Heal(int amount);`
                    - `class Hero : IHealable`. A hero starts at 90 health, with a maximum of 150. `Heal` adds the amount, never going above the maximum, then prints the health like `Hero health: 130`.
                    - `class Sapling : IHealable`. A sapling starts 2 hands tall. `Heal` makes it grow 1 hand for every 20 healing (`amount / 20`), then prints its height like `Sapling: 4 hands tall`.
                    - a local function `Pray(IHealable[] targets, int amount)` that prints `Prayer heals 40.` (with the real amount) and then heals every target.

                    The program should print:

                    ```
                    Prayer heals 40.
                    Hero health: 130
                    Sapling: 4 hands tall
                    Prayer heals 40.
                    Hero health: 150
                    Sapling: 6 hands tall
                    ```
                    """,
                StarterCode = """
                    IHealable[] nearby = [new Hero(), new Sapling()];
                    Pray(nearby, 40);
                    Pray(nearby, 40);

                    // Write Pray, the IHealable interface, and the Hero and Sapling classes.
                    """,
                ExpectedOutput = "Prayer heals 40.\nHero health: 130\nSapling: 4 hands tall\nPrayer heals 40.\nHero health: 150\nSapling: 6 hands tall",
                MustContain = ["interface IHealable", "class Hero : IHealable", "class Sapling : IHealable", "IHealable[] targets"],
                Hint = "Pray goes straight after the top-level statements, then the interface, then the classes. In Hero, Math.Min(150, health + amount) keeps the health under the maximum.",
                Solution = """
                    IHealable[] nearby = [new Hero(), new Sapling()];
                    Pray(nearby, 40);
                    Pray(nearby, 40);

                    static void Pray(IHealable[] targets, int amount)
                    {
                        Console.WriteLine($"Prayer heals {amount}.");
                        foreach (IHealable target in targets)
                        {
                            target.Heal(amount);
                        }
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero : IHealable
                    {
                        private const int MaxHealth = 150;
                        private int _health = 90;

                        public void Heal(int amount)
                        {
                            _health = Math.Min(MaxHealth, _health + amount);
                            Console.WriteLine($"Hero health: {_health}");
                        }
                    }

                    class Sapling : IHealable
                    {
                        private int _height = 2;

                        public void Heal(int amount)
                        {
                            _height += amount / 20;
                            Console.WriteLine($"Sapling: {_height} hands tall");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.1.d1",
                Prompt = "This should print `Golem health: 185`. The compiler says **CS0144: Cannot create an instance of the abstract type or interface 'IDamageable'**. An interface is only a promise: create the real thing that keeps it.",
                BrokenCode = """
                    IDamageable target = new IDamageable();
                    target.TakeDamage(15);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Golem : IDamageable
                    {
                        private int _health = 200;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Golem health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "Golem health: 185",
                Hint = "The variable can stay an IDamageable. It's the object after new that has to be a real class.",
                Solution = """
                    IDamageable target = new Golem();
                    target.TakeDamage(15);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Golem : IDamageable
                    {
                        private int _health = 200;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"Golem health: {_health}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.1.d2",
                Prompt = "This should print `The scarecrow sheds straw.` The compiler says **CS0535: 'Scarecrow' does not implement interface member 'IDamageable.TakeDamage(int)'**. The class promised something it didn't deliver. Look closely at its method's name.",
                BrokenCode = """
                    IDamageable target = new Scarecrow();
                    target.TakeDamage(5);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Scarecrow : IDamageable
                    {
                        public void TakeHit(int amount) => Console.WriteLine("The scarecrow sheds straw.");
                    }
                    """,
                ExpectedOutput = "The scarecrow sheds straw.",
                Hint = "The interface asks for TakeDamage. A method with a different name, however similar, doesn't count.",
                Solution = """
                    IDamageable target = new Scarecrow();
                    target.TakeDamage(5);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Scarecrow : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("The scarecrow sheds straw.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an interface?",
                null,
                ["A contract: a list of members a class promises to have, without the code for them", "A class whose members are all static", "A base class that every class must derive from", "The part of a program the player sees, like its menus"],
                0,
                "An interface names a capability. Classes that implement it supply the code."),
            new QuizQuestion(
                "`Wolf` implements `IDamageable`. Which line compiles?",
                null,
                ["IDamageable target = new Wolf();", "IDamageable target = new IDamageable();", "Wolf target = new IDamageable();", "IDamageable target = IDamageable.Wolf;"],
                0,
                "An interface variable can hold any object whose class implements it. You can never create the interface itself."),
            new QuizQuestion(
                "Why give a wolf and a barrel the same interface instead of the same base class?",
                null,
                ["They share a capability, taking damage, but aren't the same kind of thing", "Interfaces always run faster than base classes", "Objects in an array can't have a base class", "Barrels aren't allowed to have methods"],
                0,
                "A base class says what something is. An interface says what it can do, so unrelated classes can share one."),
            new QuizQuestion(
                "What's wrong with this?",
                "interface ILootable\n{\n    int gold;\n}",
                ["Interfaces can't hold instance fields (CS0525); promise a property like int Gold { get; } instead", "Fields in an interface must be marked public", "The field's name must start with a capital letter", "Nothing, it compiles"],
                0,
                "An interface describes what a type can do. It never stores data itself."),
            new QuizQuestion(
                "Through a variable of type `IDamageable`, which members can you use?",
                null,
                ["The members IDamageable declares, plus the few every object has, like ToString", "Every public member of the object", "Every member of the object, public or private", "None, until you assign it to a var"],
                0,
                "The variable's type decides what you may ask. Anything else the object has, like a wolf's own Health, is CS1061."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.1.c1", "What is an interface?", "A named contract: the members a type promises to have, with no code saying how they work. A class implements it with : IName."),
            new RecapCard("2.8.1.c2", "How are interfaces usually named?", "With a capital I, then usually a capability: IDamageable, IHealable, IDescribable."),
            new RecapCard("2.8.1.c3", "Can you write new IDamageable()?", "No, that's CS0144. An interface has no code to run. Create an object of a class that implements it."),
            new RecapCard("2.8.1.c4", "What can you do with an interface type?", "Use it for variables, parameters, return types and arrays. Any object whose class implements it fits, and through it you can use the interface's members, not the class's extras."),
        ],
    };

    private static LessonContent ImplementingInterfaces() => new()
    {
        LessonId = "2.8.2",
        Concept = """
            In lesson 2.8.1, a class signed a contract with `: IDamageable`. This lesson is about the small print: exactly what the compiler checks.

            For every member of the interface, the class needs a member that:

            1. is **public**,
            2. has the **same name**,
            3. has the **same parameter types**, in the same order (the parameter names can differ),
            4. has the **same return type**.

            An ordinary public member that matches like this is called an **implicit implementation**. It's the usual way to implement an interface. (Lesson 2.8.4 shows the other way, explicit implementation.)

            **An everyday picture.** A key and a lock. The lock doesn't care what the key is made of or who cut it, but every tooth has to match. A key that's nearly right doesn't turn. In the same way, "nearly matching" doesn't implement an interface member: a `double` parameter where the interface says `int` makes a different method.

            **Properties.** An interface property lists the accessors it promises. `int Health { get; }` promises that health can be read, so the class needs a public getter. It may add more: `public int Health { get; private set; }` keeps the promise, because nobody was promised they could set it. A computed property, `public int Health => _hp;`, keeps it too. If the interface says `{ get; set; }`, both accessors must be public. A field can never implement a property, even a public field with the right name.

            **No override.** Implementing an interface member isn't overriding: there's no base-class method to replace. Writing `override` gives **CS0115**.

            **Inheritance.** A derived class inherits its base class's implementation. If `Hero` implements `IHealable`, then a `Paladin : Hero` is an `IHealable` too, without writing anything. When the derived class needs different behaviour, make the base class's method `virtual` and override it. Calls through the interface reach the override, because they always go to the object's real class.

            **Abstract classes.** An abstract class can implement an interface member as `public abstract`, and leave the code to its derived classes.

            **The errors to know:**

            - **CS0535**: 'Rat' does not implement interface member 'IDamageable.TakeDamage(int)'. There's no member with that name and those parameter types.
            - **CS0737**: a matching member exists, but it isn't public. Remember that class members are private unless you say otherwise.
            - **CS0738**: a matching member exists, but it returns the wrong type.
            - **CS0277**: a matching property exists, but an accessor the interface promises, such as its `set`, isn't public.
            - **CS0115**: no suitable method found to override. Drop the `override`.
            """,
        UnderTheHood = """
            For each interface a class lists, the compiler works out an **interface mapping**: for every interface member, the class member that fulfils it. It looks at the class's own members first, then at the members it inherits from its base classes. That's why a public method in a base class can fulfil an interface that only the derived class lists. If no match turns up, you get CS0535, CS0737, CS0738 or CS0277, and no program.

            In compiled code, a method that implements an interface member has to be virtual, so the runtime can find it through the interface. When you write an ordinary public method, the compiler quietly marks it `virtual` and `final` in the compiled code. Interface calls can reach it, but derived classes still can't override it, so it behaves exactly as you wrote it.

            When you write `virtual` yourself, the interface's entry points at that virtual method. An override in a derived class replaces what that entry leads to, so `IHealable` calls on a paladin reach the paladin's code.

            When a derived class only **hides** the method (lesson 2.6.5) and doesn't list the interface again, the interface's entry still leads to the base class's version. Calls through the class variable run the new method, and calls through the interface run the old one. That's a classic source of bugs, and the hiding warning, **CS0108**, is your clue.

            You can see the mapping for yourself with reflection: `typeof(Hero).GetInterfaceMap(typeof(IHealable))` reports which methods fulfil which interface members. You'll rarely need it, but it shows that the mapping is real data the runtime keeps for every class.
            """,
        Examples =
        [
            new WorkedExample(
                "Every rule kept",
                """
                IDamageable target = new Troll();
                target.TakeDamage(25);
                Console.WriteLine($"Still standing: {target.IsAlive}");
                target.TakeDamage(80);
                Console.WriteLine($"Still standing: {target.IsAlive}");

                interface IDamageable
                {
                    bool IsAlive { get; }
                    void TakeDamage(int amount);
                }

                class Troll : IDamageable
                {
                    public int Health { get; private set; } = 90;

                    public bool IsAlive => Health > 0;

                    public void TakeDamage(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        Console.WriteLine($"The troll takes {damage}. Health: {Health}");
                    }
                }
                """,
                """
                This prints:

                ```
                The troll takes 25. Health: 65
                Still standing: True
                The troll takes 80. Health: 0
                Still standing: False
                ```

                - `IsAlive` is promised as `bool IsAlive { get; }`. The troll keeps the promise with a computed property, worked out from its health every time it's read.
                - `TakeDamage` calls its parameter `damage`, not `amount`. That's fine: only the parameter's type has to match.
                - `Health` isn't in the interface at all. A class can have as many extra members as it likes, but code holding an `IDamageable` can't see them.

                Try removing `public` from `TakeDamage`. You'll get CS0737: the method matches, but a private method can't keep a public promise.
                """),
            new WorkedExample(
                "Inherited, then overridden",
                """
                IHealable[] party = [new Hero(), new Paladin()];
                foreach (IHealable member in party)
                {
                    member.Heal(20);
                }

                interface IHealable
                {
                    void Heal(int amount);
                }

                class Hero : IHealable
                {
                    protected int Health { get; set; } = 100;

                    public virtual void Heal(int amount)
                    {
                        Health += amount;
                        Console.WriteLine($"Hero heals to {Health}.");
                    }
                }

                class Paladin : Hero
                {
                    public override void Heal(int amount)
                    {
                        Health += amount * 2;
                        Console.WriteLine($"The paladin's faith doubles it: {Health}.");
                    }
                }
                """,
                """
                This prints `Hero heals to 120.`, then `The paladin's faith doubles it: 140.`

                - Only `Hero` lists `IHealable`. `Paladin` derives from `Hero`, so it's an `IHealable` too, and fits in the array.
                - `Hero.Heal` is `virtual`, so `Paladin` can override it. Notice where `override` belongs: on the paladin's method, which replaces a base-class method. `Hero.Heal` itself has no `override`, because it implements an interface member rather than replacing anything.
                - The loop calls `Heal` through the interface. For the paladin, that reaches the override, because interface calls go to the object's real class.

                Try removing `virtual` and `override`. The program still compiles (with warning CS0108), but the paladin heals like an ordinary hero, because the interface still leads to `Hero.Heal`.
                """),
            new WorkedExample(
                "An abstract class passes the job on",
                """
                IDescribable[] things = [new Wolf(), new Shrine()];
                foreach (IDescribable thing in things)
                {
                    Console.WriteLine(thing.Describe());
                }

                interface IDescribable
                {
                    string Describe();
                }

                abstract class Creature : IDescribable
                {
                    public abstract string Describe();
                }

                class Wolf : Creature
                {
                    public override string Describe() => "A grey wolf, ribs showing, watching your pack.";
                }

                class Shrine : IDescribable
                {
                    public string Describe() => "A mossy shrine. Someone left fresh flowers.";
                }
                """,
                """
                This prints `A grey wolf, ribs showing, watching your pack.`, then `A mossy shrine. Someone left fresh flowers.`

                - `Creature` signs the contract but doesn't know how each creature looks, so it implements `Describe` as `public abstract`. That keeps the promise on paper and hands the work to derived classes.
                - `Wolf` must supply the code, as an `override` of the abstract method.
                - `Shrine` isn't a creature at all. It implements the interface directly, and the loop treats both the same way.

                Try deleting Wolf's `Describe`. You'll get CS0534, the abstract-class error from lesson 2.6.6: Wolf no longer supplies what Creature left abstract.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IDamageable target = new Imp();
                target.TakeDamage(7);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Imp : IDamageable
                {
                    public void TakeDamage(int hurt) => Console.WriteLine($"The imp cackles and takes {hurt}.");
                }
                """,
                "What happens?",
                ["It prints The imp cackles and takes 7.", "Error CS0535, because the parameter is called hurt, not amount", "Error CS0738, because the parameter names differ", "It prints nothing, because the names don't match"],
                0,
                "Only the name of the method, the parameter types and the return type have to match. Parameter names are the class's own business."),
            new PredictQuestion(
                """
                IDamageable target = new Imp();
                target.TakeDamage(7);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Imp : IDamageable
                {
                    void TakeDamage(int amount) => Console.WriteLine("Ouch.");
                }
                """,
                "What happens?",
                ["Error CS0737, because TakeDamage isn't public", "It prints Ouch.", "Error CS0535, because Imp has no TakeDamage at all", "Error CS0144"],
                0,
                "Class members are private unless you say otherwise (lesson 2.4.2). The method matches in every other way, so the compiler tells you exactly what's missing: public."),
            new PredictQuestion(
                """
                IGreeter greeter = new Innkeeper();
                greeter.Greet();

                interface IGreeter
                {
                    void Greet();
                }

                class Villager : IGreeter
                {
                    public virtual void Greet() => Console.WriteLine("Morning.");
                }

                class Innkeeper : Villager
                {
                    public override void Greet() => Console.WriteLine("Welcome! A bed is 1 gold.");
                }
                """,
                "What does this print?",
                ["Welcome! A bed is 1 gold.", "Morning.", "Nothing: error CS0535, because Innkeeper doesn't list IGreeter", "Morning., then Welcome! A bed is 1 gold."],
                0,
                "Innkeeper inherits Villager's promise. Greet is virtual and overridden, so the call through the interface reaches the innkeeper's version."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it public",
                Prompt = "The compiler says **CS0737: 'Mimic' does not implement interface member 'IDamageable.TakeDamage(int)'. 'Mimic.TakeDamage(int)' cannot implement an interface member because it is not public.** Fix it so the program prints `The chest bites back! Health: 35`.",
                StarterCode = """
                    IDamageable chest = new Mimic();
                    chest.TakeDamage(15);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Mimic : IDamageable
                    {
                        private int _health = 50;

                        void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"The chest bites back! Health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "The chest bites back! Health: 35",
                MustContain = ["public void TakeDamage"],
                Hint = "A method with no access modifier is private. One word fixes it.",
                Solution = """
                    IDamageable chest = new Mimic();
                    chest.TakeDamage(15);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Mimic : IDamageable
                    {
                        private int _health = 50;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"The chest bites back! Health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Return what was promised",
                Prompt = "The compiler says **CS0738**: `Boar.DropLoot()` can't implement `ILootable.DropLoot()` because it doesn't return a `string`. The boar prints its loot instead of returning it. Fix `Boar` so the program prints `Loot: a boar pelt and 2 tusks` and `Loot: 7 gold`.",
                StarterCode = """
                    ILootable[] fallen = [new Boar(), new Bandit()];
                    foreach (ILootable body in fallen)
                    {
                        Console.WriteLine($"Loot: {body.DropLoot()}");
                    }

                    interface ILootable
                    {
                        string DropLoot();
                    }

                    class Boar : ILootable
                    {
                        public void DropLoot() => Console.WriteLine("a boar pelt and 2 tusks");
                    }

                    class Bandit : ILootable
                    {
                        public string DropLoot() => "7 gold";
                    }
                    """,
                ExpectedOutput = "Loot: a boar pelt and 2 tusks\nLoot: 7 gold",
                Hint = "Look at how Bandit does it: the method returns the text, and the loop does the printing.",
                Solution = """
                    ILootable[] fallen = [new Boar(), new Bandit()];
                    foreach (ILootable body in fallen)
                    {
                        Console.WriteLine($"Loot: {body.DropLoot()}");
                    }

                    interface ILootable
                    {
                        string DropLoot();
                    }

                    class Boar : ILootable
                    {
                        public string DropLoot() => "a boar pelt and 2 tusks";
                    }

                    class Bandit : ILootable
                    {
                        public string DropLoot() => "7 gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A field can't keep the promise",
                Prompt = "The compiler says **CS0535: 'Merchant' does not implement interface member 'IHasGold.Gold'**. `Merchant.Gold` is a public field, and a field can't keep a property's promise. Turn it into a get-only auto-property that starts at 250, so the program prints `Total gold: 290`.",
                StarterCode = """
                    IHasGold[] purses = [new Merchant(), new Hero()];
                    int total = 0;
                    foreach (IHasGold purse in purses)
                    {
                        total += purse.Gold;
                    }
                    Console.WriteLine($"Total gold: {total}");

                    interface IHasGold
                    {
                        int Gold { get; }
                    }

                    class Merchant : IHasGold
                    {
                        public int Gold = 250;
                    }

                    class Hero : IHasGold
                    {
                        public int Gold { get; private set; } = 40;
                    }
                    """,
                ExpectedOutput = "Total gold: 290",
                MustContain = ["Gold { get; } = 250"],
                Hint = "An auto-property can have a starting value after its braces, just like a field: { get; } = 250;",
                Solution = """
                    IHasGold[] purses = [new Merchant(), new Hero()];
                    int total = 0;
                    foreach (IHasGold purse in purses)
                    {
                        total += purse.Gold;
                    }
                    Console.WriteLine($"Total gold: {total}");

                    interface IHasGold
                    {
                        int Gold { get; }
                    }

                    class Merchant : IHasGold
                    {
                        public int Gold { get; } = 250;
                    }

                    class Hero : IHasGold
                    {
                        public int Gold { get; private set; } = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep the whole promise",
                Prompt = "The compiler gives two **CS0535** errors: `Lever` promised to be `IInteractable` but has neither member. Implement both: `Name` should be `rusty lever`, and `Interact` should return `A gate grinds open below.` The program should print `You use the oak door. It creaks open.` and `You use the rusty lever. A gate grinds open below.`",
                StarterCode = """
                    IInteractable[] room = [new Door(), new Lever()];
                    foreach (IInteractable thing in room)
                    {
                        Console.WriteLine($"You use the {thing.Name}. {thing.Interact()}");
                    }

                    interface IInteractable
                    {
                        string Name { get; }
                        string Interact();
                    }

                    class Door : IInteractable
                    {
                        public string Name => "oak door";

                        public string Interact() => "It creaks open.";
                    }

                    class Lever : IInteractable
                    {
                        // Keep both promises here.
                    }
                    """,
                ExpectedOutput = "You use the oak door. It creaks open.\nYou use the rusty lever. A gate grinds open below.",
                MustContain = ["class Lever : IInteractable"],
                Hint = "Door shows the shape: a public read-only property called Name and a public method called Interact that returns a string.",
                Solution = """
                    IInteractable[] room = [new Door(), new Lever()];
                    foreach (IInteractable thing in room)
                    {
                        Console.WriteLine($"You use the {thing.Name}. {thing.Interact()}");
                    }

                    interface IInteractable
                    {
                        string Name { get; }
                        string Interact();
                    }

                    class Door : IInteractable
                    {
                        public string Name => "oak door";

                        public string Interact() => "It creaks open.";
                    }

                    class Lever : IInteractable
                    {
                        public string Name => "rusty lever";

                        public string Interact() => "A gate grinds open below.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing to override",
                Prompt = "The compiler says **CS0115: 'Ranger.Heal(int)': no suitable method found to override**. Implementing an interface member isn't overriding anything. Fix it so the program prints `Ranger health: 90`.",
                StarterCode = """
                    IHealable hero = new Ranger();
                    hero.Heal(30);

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Ranger : IHealable
                    {
                        private int _health = 60;

                        public override void Heal(int amount)
                        {
                            _health += amount;
                            Console.WriteLine($"Ranger health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "Ranger health: 90",
                MustNotContain = ["override"],
                Hint = "override is only for replacing a virtual or abstract method from a base class. Ranger has no base class with a Heal method.",
                Solution = """
                    IHealable hero = new Ranger();
                    hero.Heal(30);

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Ranger : IHealable
                    {
                        private int _health = 60;

                        public void Heal(int amount)
                        {
                            _health += amount;
                            Console.WriteLine($"Ranger health: {_health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Let the paladin decide",
                Prompt = "Through the interface, the paladin heals like any hero, so the program prints `Healed for 10.` twice. `Paladin.Heal` only hides `Hero.Heal` (warning **CS0108**), and interface calls still reach `Hero`'s version. Make `Hero.Heal` virtual and `Paladin.Heal` an override, so the program prints `Healed for 10.` and then `Blessed! Healed for 15.`",
                StarterCode = """
                    IHealable[] party = [new Hero(), new Paladin()];
                    foreach (IHealable member in party)
                    {
                        member.Heal(10);
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero : IHealable
                    {
                        public void Heal(int amount) => Console.WriteLine($"Healed for {amount}.");
                    }

                    class Paladin : Hero
                    {
                        public void Heal(int amount) => Console.WriteLine($"Blessed! Healed for {amount + 5}.");
                    }
                    """,
                ExpectedOutput = "Healed for 10.\nBlessed! Healed for 15.",
                MustContain = ["public virtual void Heal", "public override void Heal"],
                Hint = "Two words: virtual on the base class's method, override on the derived class's. Then the interface's entry leads to whichever version the object really has.",
                Solution = """
                    IHealable[] party = [new Hero(), new Paladin()];
                    foreach (IHealable member in party)
                    {
                        member.Heal(10);
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero : IHealable
                    {
                        public virtual void Heal(int amount) => Console.WriteLine($"Healed for {amount}.");
                    }

                    class Paladin : Hero
                    {
                        public override void Heal(int amount) => Console.WriteLine($"Blessed! Healed for {amount + 5}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A method can't keep a property's promise",
                Prompt = "The compiler says **CS0535**: the interface promises a property called `Armour`, but `Knight` has a method called `GetArmour`. Replace the method with a computed, read-only property `Armour` that adds the plate and the shield, so the program prints `Armour: 45` and `Armour: 20`.",
                StarterCode = """
                    IArmoured[] line = [new Knight(), new Guard()];
                    foreach (IArmoured soldier in line)
                    {
                        Console.WriteLine($"Armour: {soldier.Armour}");
                    }

                    interface IArmoured
                    {
                        int Armour { get; }
                    }

                    class Knight : IArmoured
                    {
                        private int _plate = 30;
                        private int _shield = 15;

                        public int GetArmour() => _plate + _shield;
                    }

                    class Guard : IArmoured
                    {
                        public int Armour { get; private set; } = 20;
                    }
                    """,
                ExpectedOutput = "Armour: 45\nArmour: 20",
                MustContain = ["public int Armour =>"],
                MustNotContain = ["GetArmour"],
                Hint = "A computed property looks like an expression-bodied method without the brackets: public int Armour => ...;",
                Solution = """
                    IArmoured[] line = [new Knight(), new Guard()];
                    foreach (IArmoured soldier in line)
                    {
                        Console.WriteLine($"Armour: {soldier.Armour}");
                    }

                    interface IArmoured
                    {
                        int Armour { get; }
                    }

                    class Knight : IArmoured
                    {
                        private int _plate = 30;
                        private int _shield = 15;

                        public int Armour => _plate + _shield;
                    }

                    class Guard : IArmoured
                    {
                        public int Armour { get; private set; } = 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pass the job down",
                Prompt = """
                    Every beast has a name, but each attacks in its own way. Write three classes below the interface:

                    - `abstract class Beast : IAttacker`, with a primary constructor `(string name)`. It implements `Name` itself, as a get-only property set from `name`, and leaves `Attack` as `public abstract int Attack();`.
                    - `class Wolf`, derived from `Beast`, named `Wolf`, attacking for 9.
                    - `class Bear`, derived from `Beast`, named `Bear`, attacking for 16.

                    The program should print:

                    ```
                    Wolf attacks for 9.
                    Bear attacks for 16.
                    Total: 25
                    ```
                    """,
                StarterCode = """
                    IAttacker[] pack = [new Wolf(), new Bear()];
                    int total = 0;
                    foreach (IAttacker beast in pack)
                    {
                        int damage = beast.Attack();
                        Console.WriteLine($"{beast.Name} attacks for {damage}.");
                        total += damage;
                    }
                    Console.WriteLine($"Total: {total}");

                    interface IAttacker
                    {
                        string Name { get; }
                        int Attack();
                    }

                    // Write Beast, Wolf and Bear here.
                    """,
                ExpectedOutput = "Wolf attacks for 9.\nBear attacks for 16.\nTotal: 25",
                MustContain = ["abstract class Beast", "public abstract int Attack();", ": Beast"],
                Hint = "A derived class can pass the name up to Beast's primary constructor in its own declaration: class Wolf() : Beast(\"Wolf\"). Its Attack is then an override.",
                Solution = """
                    IAttacker[] pack = [new Wolf(), new Bear()];
                    int total = 0;
                    foreach (IAttacker beast in pack)
                    {
                        int damage = beast.Attack();
                        Console.WriteLine($"{beast.Name} attacks for {damage}.");
                        total += damage;
                    }
                    Console.WriteLine($"Total: {total}");

                    interface IAttacker
                    {
                        string Name { get; }
                        int Attack();
                    }

                    abstract class Beast(string name) : IAttacker
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf() : Beast("Wolf")
                    {
                        public override int Attack() => 9;
                    }

                    class Bear() : Beast("Bear")
                    {
                        public override int Attack() => 16;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.2.d1",
                Prompt = "This should print `The wraith fades a little. Health: 52`. The compiler says **CS0535: 'Wraith' does not implement interface member 'IDamageable.TakeDamage(int)'**, even though `Wraith` has a `TakeDamage` method. Compare the parameter types.",
                BrokenCode = """
                    IDamageable target = new Wraith();
                    target.TakeDamage(18);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wraith : IDamageable
                    {
                        private int _health = 70;

                        public void TakeDamage(double amount)
                        {
                            _health -= (int)amount;
                            Console.WriteLine($"The wraith fades a little. Health: {_health}");
                        }
                    }
                    """,
                ExpectedOutput = "The wraith fades a little. Health: 52",
                Hint = "TakeDamage(double) and TakeDamage(int) are different methods, so the one the interface asked for is missing. Match the interface's parameter type, and the cast is no longer needed.",
                Solution = """
                    IDamageable target = new Wraith();
                    target.TakeDamage(18);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wraith : IDamageable
                    {
                        private int _health = 70;

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                            Console.WriteLine($"The wraith fades a little. Health: {_health}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.2.d2",
                Prompt = "This should print `Mana: 70`. The interface promises that mana can be read **and** set, but `Mage` keeps its setter private, so the compiler says **CS0277: 'Mage' does not implement interface member 'IHasMana.Mana.set'. 'Mage.Mana.set' is not public.** Keep the promise.",
                BrokenCode = """
                    IHasMana caster = new Mage();
                    caster.Mana -= 30;
                    Console.WriteLine($"Mana: {caster.Mana}");

                    interface IHasMana
                    {
                        int Mana { get; set; }
                    }

                    class Mage : IHasMana
                    {
                        public int Mana { get; private set; } = 100;
                    }
                    """,
                ExpectedOutput = "Mana: 70",
                Hint = "{ get; set; } in an interface means both accessors are public. The class's setter has to be public too.",
                Solution = """
                    IHasMana caster = new Mage();
                    caster.Mana -= 30;
                    Console.WriteLine($"Mana: {caster.Mana}");

                    interface IHasMana
                    {
                        int Mana { get; set; }
                    }

                    class Mage : IHasMana
                    {
                        public int Mana { get; set; } = 100;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What has to match between an interface method and the class method that implements it?",
                null,
                ["The name, the parameter types and the return type", "The name and the parameter names", "Only the name", "The name, the parameter names and the comments"],
                0,
                "The method must also be public. Parameter names can differ."),
            new QuizQuestion(
                "A class has a private method with exactly the right name, parameters and return type. Does it implement the interface member?",
                null,
                ["No: implementing members must be public, so it's CS0737", "Yes, private is fine inside the class", "Yes, but only when called from inside the class", "No: it's CS0738, because the return type is wrong"],
                0,
                "An interface promises public members. A private method can't keep that promise."),
            new QuizQuestion(
                "Which member can implement this property?",
                "interface IHasHealth\n{\n    int Health { get; }\n}",
                ["public int Health { get; private set; }", "public int Health;", "private int Health { get; set; }", "public int GetHealth() => 100;"],
                0,
                "The interface only promises a public getter. Adding a private setter is fine. A field or a method can't implement a property."),
            new QuizQuestion(
                "What happens if you write `public override void TakeDamage(int amount)` to implement an interface method?",
                null,
                ["Error CS0115: there's no base-class method to override", "It works, and override is the recommended style", "It replaces code that the interface already had", "It hides the interface member, with warning CS0108"],
                0,
                "Implementing isn't overriding. override is only for virtual or abstract methods in a base class."),
            new QuizQuestion(
                "`Hero` implements `IHealable`, and `Paladin` derives from `Hero` without listing `IHealable`. Is a `Paladin` an `IHealable`?",
                null,
                ["Yes, it inherits Hero's implementation", "No, every class must list the interface itself", "Only if Paladin overrides every member", "Only if Hero is abstract"],
                0,
                "Interfaces are inherited along with everything else. A Paladin can go anywhere an IHealable is needed."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.2.c1", "What must an implementing member match?", "It must be public, with the interface member's name, parameter types and return type. Parameter names can differ."),
            new RecapCard("2.8.2.c2", "CS0535 vs CS0737 vs CS0738", "CS0535: no matching member. CS0737: a match exists but isn't public. CS0738: a match exists but returns the wrong type."),
            new RecapCard("2.8.2.c3", "Can a field implement an interface property?", "No, it needs a property. { get; } in the interface needs a public getter; the class may add a private setter."),
            new RecapCard("2.8.2.c4", "How does a derived class change an inherited implementation?", "Make the base class's method virtual and override it. Interface calls then reach the override, because they go to the object's real class."),
        ],
    };

    private static LessonContent MultipleInterfaces() => new()
    {
        LessonId = "2.8.3",
        Concept = """
            A class can have only **one base class**, but it can implement as many interfaces as it needs. List them all after the colon, separated by commas:

            ```
            class Paladin : Hero, IDamageable, IHealable
            {
            }
            ```

            A paladin *is a* hero: that's its one base class. It also *can* take damage and *can* be healed: those are its two interfaces. Each interface adds members the class promises to provide, so `Paladin` must implement every member of both, or the compiler reports **CS0535** for each one that's missing.

            **An everyday picture.** You're born into one family, but you can earn as many licences as you like: a driving licence, a fishing permit, a first-aid certificate. Each one says what you're allowed to do. Nobody asks a lifeguard which family she comes from before letting her help. The certificate is enough.

            **The order rules.**

            - The base class, if there is one, comes **first**. `class Paladin : IHealable, Hero` is error **CS1722**.
            - Only **one** base class. `class Spellblade : Warrior, Mage` is error **CS1721** when both are classes.
            - Each interface once. Listing the same one twice is error **CS0528**.

            **Interfaces can inherit interfaces.** An interface can list other interfaces after a colon, as many as it likes:

            ```
            interface ICombatant : IDamageable, IAttacker
            {
            }
            ```

            This doesn't share any code. It bundles requirements: a class that implements `ICombatant` must implement every member of `IDamageable` and `IAttacker` too, and it counts as all three. `ICombatant` can still add members of its own. Bundle interfaces like this when the same group keeps turning up together.

            **One method can answer two interfaces.** If `IQuestGiver` and `IMerchant` both declare `string Greet();`, a single public `Greet` method satisfies both. Lesson 2.8.4 shows what to do when the two should behave differently.

            **Many faces, one object.** A variable of an interface type shows only that interface's members. Through an `IDamageable` variable you can call `TakeDamage`, but not `Heal`, even when the object behind it can be healed (**CS1061**). The object hasn't changed. You're just looking at it through a different window.

            **Asking what an object can do.** The `is` patterns from lesson 2.7.4 work with interfaces too:

            ```
            if (target is IHealable patient)
            {
                patient.Heal(10);
            }
            ```

            That's how a fire trap can damage every target while a healing spell only touches the ones that can be healed, whatever their classes are.

            **The errors to know:**

            - **CS1721**: the class lists two base classes. Turn one of them into an interface.
            - **CS1722**: the base class isn't first in the list.
            - **CS0528**: the same interface is listed twice.
            - **CS0535**: a member is missing, including members an interface brings in from the interfaces it inherits.
            - **CS1061**: the member exists on the object, but not on the type of the variable you're using.
            """,
        UnderTheHood = """
            **Why only one base class?** An object's memory holds its base class's fields followed by its own. With a single chain of base classes, every field has exactly one place. Languages that allow two base classes, like C++, have to answer awkward questions. If both bases inherit the same field from a shared ancestor, does the object hold one copy or two? If both have a method with the same name, which one runs? This is known as the **diamond problem**. C# avoids it by allowing one base class, and gives you interfaces for everything else.

            **Why interfaces don't have that problem.** Interfaces can't hold instance fields, so implementing ten of them adds nothing to an object's size or layout. And when the class writes the implementation itself, there's no question of whose code runs: if two interfaces ask for the same method, the class's one method answers both. (Lesson 2.8.5 adds interfaces with default bodies, and shows how C# keeps even those from clashing.)

            **How the runtime knows.** Each class's type information records the interfaces it implements and, for each one, which of the class's methods implements each member. When you call `patient.Heal(10)` through an `IHealable` variable, the runtime looks at the object's real class, finds its record for `IHealable`, and runs the method listed there. An `is IHealable` check asks the same question: does the object's class, or any of its base classes, implement `IHealable`?

            **Inherited interfaces are requirements, not code.** When `ICombatant` lists `IDamageable`, the compiler treats every implementer of `ICombatant` as an implementer of `IDamageable` too, so `IDamageable target = combatant;` needs no cast. Nothing is copied into `ICombatant`. It simply promises that whoever implements it has `IDamageable`'s members as well.

            **A base class's interfaces come along.** If `Hero` implements `IDamageable`, every class derived from `Hero` does too, using the implementation it inherited. You don't need to list `IDamageable` again on `Paladin`.
            """,
        Examples =
        [
            new WorkedExample(
                "A base class and two interfaces",
                """
                var brenna = new Paladin("Brenna");
                IDamageable target = brenna;
                IHealable patient = brenna;

                target.TakeDamage(40);
                Console.WriteLine(brenna.Status());
                patient.Heal(15);
                Console.WriteLine(brenna.Status());

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public int Health { get; protected set; } = 100;

                    public string Status() => $"{Name}: {Health}/100";
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                interface IHealable
                {
                    void Heal(int amount);
                }

                class Paladin(string name) : Hero(name), IDamageable, IHealable
                {
                    public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                    public void Heal(int amount) => Health = Math.Min(100, Health + amount);
                }
                """,
                """
                This prints `Brenna: 60/100`, then `Brenna: 75/100`.

                - `class Paladin(string name) : Hero(name), IDamageable, IHealable` names the base class first, passing `name` on to its constructor, then the two interfaces.
                - `Paladin` inherits `Name`, `Health` and `Status` from `Hero`, and adds the two methods its interfaces ask for. They can change `Health` because its setter is protected.
                - `target` and `patient` are two variables pointing at the **same** object. `target` only shows `TakeDamage`; `patient` only shows `Heal`. Both change Brenna's one `Health`.

                Try calling `target.Heal(5);`. You'll get CS1061: an `IDamageable` variable doesn't know about healing.
                """),
            new WorkedExample(
                "An interface that inherits two others",
                """
                ICombatant wolf = new Wolf();
                wolf.TakeDamage(12);
                Console.WriteLine(wolf.Attack());
                Console.WriteLine($"Wolf health: {wolf.Health}");

                IDamageable target = wolf;
                Console.WriteLine(target is IAttacker);

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                interface IAttacker
                {
                    string Attack();
                }

                interface ICombatant : IDamageable, IAttacker
                {
                }

                class Wolf : ICombatant
                {
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount) => Health -= amount;

                    public string Attack() => "The wolf bites for 8 damage.";
                }
                """,
                """
                This prints `The wolf bites for 8 damage.`, `Wolf health: 28` and `True`.

                - `ICombatant` has an empty body, but it inherits from `IDamageable` and `IAttacker`. So `Wolf`, which lists only `ICombatant`, must implement `Health`, `TakeDamage` and `Attack`.
                - Through an `ICombatant` variable you can use all three members, because they all belong to `ICombatant` by inheritance.
                - `IDamageable target = wolf;` needs no cast: every combatant is damageable. And the object is still a whole wolf, so `target is IAttacker` is `True`.

                Try deleting the `Attack` method from `Wolf`. CS0535 names `IAttacker.Attack()`, even though `Wolf` never mentions `IAttacker`.
                """),
            new WorkedExample(
                "Checking what each target can do",
                """
                IDamageable[] targets = [new Wolf(), new Crate(), new Bandit()];

                foreach (IDamageable target in targets)
                {
                    target.TakeDamage(5);
                    if (target is IAttacker attacker)
                    {
                        Console.WriteLine($"{target.Name} ({target.Health}) strikes back and {attacker.Attack()}.");
                    }
                    else
                    {
                        Console.WriteLine($"{target.Name} ({target.Health}) can't fight back.");
                    }
                }

                interface IDamageable
                {
                    string Name { get; }
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                interface IAttacker
                {
                    string Attack();
                }

                class Wolf : IDamageable, IAttacker
                {
                    public string Name => "Wolf";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount) => Health -= amount;

                    public string Attack() => "bites for 8 damage";
                }

                class Crate : IDamageable
                {
                    public string Name => "Crate";
                    public int Health { get; private set; } = 10;

                    public void TakeDamage(int amount) => Health -= amount;
                }

                class Bandit : IDamageable, IAttacker
                {
                    public string Name => "Bandit";
                    public int Health { get; private set; } = 45;

                    public void TakeDamage(int amount) => Health -= amount;

                    public string Attack() => "slashes for 11 damage";
                }
                """,
                """
                A fire trap goes off and hits everything in the room for 5. It prints:

                ```
                Wolf (35) strikes back and bites for 8 damage.
                Crate (5) can't fight back.
                Bandit (40) strikes back and slashes for 11 damage.
                ```

                - The array holds three unrelated classes. None of them derives from another class (apart from `object`). All they share is the `IDamageable` interface.
                - `target is IAttacker attacker` asks each object whether it can also attack. For the wolf and the bandit it can, and `attacker` is the same object seen as an `IAttacker`. The crate can't.

                This loop never mentions `Wolf`, `Crate` or `Bandit`. Add a `Skeleton : IDamageable, IAttacker` class to the array and the loop handles it without a single change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ranger = new Ranger();
                Console.WriteLine(ranger.Attack());

                class Hero
                {
                    public string Name { get; } = "Wren";
                }

                interface IAttacker
                {
                    string Attack();
                }

                class Ranger : IAttacker, Hero
                {
                    public string Attack() => $"{Name} looses an arrow.";
                }
                """,
                "What happens?",
                ["Error CS1722: the base class Hero must come before any interfaces", "It prints Wren looses an arrow.", "Error CS1721: Ranger can't have two base classes", "It compiles, but Ranger isn't a Hero"],
                0,
                "The order matters: the base class comes first, then the interfaces. class Ranger : Hero, IAttacker compiles and prints Wren looses an arrow."),
            new PredictQuestion(
                """
                IDamageable mira = new Companion();
                mira.TakeDamage(10);
                mira.Heal(5);
                Console.WriteLine("Done");

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                interface IHealable
                {
                    void Heal(int amount);
                }

                class Companion : IDamageable, IHealable
                {
                    public int Health { get; private set; } = 30;

                    public void TakeDamage(int amount) => Health -= amount;

                    public void Heal(int amount) => Health += amount;
                }
                """,
                "What happens?",
                ["Error CS1061, because an IDamageable variable only shows IDamageable's members", "It prints Done", "Error CS0535, because Companion doesn't implement Heal", "It crashes when it reaches Heal"],
                0,
                "The object can be healed, but the variable's type decides which members you can use. Use an IHealable variable, or check with is IHealable, to reach Heal."),
            new PredictQuestion(
                """
                var bard = new Bard();
                IPerformer performer = bard;
                IStoryteller storyteller = bard;
                Console.WriteLine(performer.Speak());
                Console.WriteLine(storyteller.Speak());

                interface IPerformer
                {
                    string Speak();
                }

                interface IStoryteller
                {
                    string Speak();
                }

                class Bard : IPerformer, IStoryteller
                {
                    public string Speak() => "Gather round!";
                }
                """,
                "What does this print?",
                ["Gather round! twice", "Error CS0535: Bard needs a separate Speak for each interface", "Gather round! once", "An error, because the two Speak methods are ambiguous"],
                0,
                "Both interfaces ask for string Speak(), and one public method matches both. Each call runs the same method."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Sign the second contract",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'Companion' to 'IHealable'**. `Companion` has a `Heal` method, but having the method isn't enough: a class must list the interface. Add `IHealable` to `Companion`'s list so the program prints `Mira: 23`.",
                StarterCode = """
                    var mira = new Companion();
                    IDamageable target = mira;
                    IHealable patient = mira;
                    target.TakeDamage(12);
                    patient.Heal(5);
                    Console.WriteLine($"Mira: {mira.Health}");

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Companion : IDamageable
                    {
                        public int Health { get; private set; } = 30;

                        public void TakeDamage(int amount) => Health -= amount;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
                ExpectedOutput = "Mira: 23",
                MustContain = ["class Companion : IDamageable, IHealable"],
                Hint = "Interfaces in the list are separated by commas.",
                Solution = """
                    var mira = new Companion();
                    IDamageable target = mira;
                    IHealable patient = mira;
                    target.TakeDamage(12);
                    patient.Heal(5);
                    Console.WriteLine($"Mira: {mira.Health}");

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Companion : IDamageable, IHealable
                    {
                        public int Health { get; private set; } = 30;

                        public void TakeDamage(int amount) => Health -= amount;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Base class first",
                Prompt = "The compiler says **CS1722: Base class 'Hero' must come before any interfaces**. Fix the order in `Knight`'s list so the program prints `Osric: 95/120`.",
                StarterCode = """
                    var knight = new Knight();
                    knight.TakeDamage(25);
                    Console.WriteLine(knight.Status());

                    class Hero
                    {
                        public string Name { get; init; } = "Osric";
                        public int Health { get; protected set; } = 120;

                        public string Status() => $"{Name}: {Health}/120";
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Knight : IDamageable, Hero
                    {
                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
                ExpectedOutput = "Osric: 95/120",
                MustContain = ["class Knight : Hero, IDamageable"],
                Hint = "Swap the two names: one base class first, then the interfaces.",
                Solution = """
                    var knight = new Knight();
                    knight.TakeDamage(25);
                    Console.WriteLine(knight.Status());

                    class Hero
                    {
                        public string Name { get; init; } = "Osric";
                        public int Health { get; protected set; } = 120;

                        public string Status() => $"{Name}: {Health}/120";
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Knight : Hero, IDamageable
                    {
                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A chest with two jobs",
                Prompt = "Write a class `Chest` that implements both `IOpenable` and `ILootable`. `Open()` returns `The lid creaks open.` and `Loot()` returns `You find 12 gold and a coil of rope.`",
                StarterCode = """
                    var chest = new Chest();
                    IOpenable lid = chest;
                    ILootable loot = chest;
                    Console.WriteLine(lid.Open());
                    Console.WriteLine(loot.Loot());

                    interface IOpenable
                    {
                        string Open();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    // Write the Chest class here.
                    """,
                ExpectedOutput = "The lid creaks open.\nYou find 12 gold and a coil of rope.",
                MustContain = ["class Chest : IOpenable, ILootable"],
                Hint = "List both interfaces after a colon, then write one public method for each.",
                Solution = """
                    var chest = new Chest();
                    IOpenable lid = chest;
                    ILootable loot = chest;
                    Console.WriteLine(lid.Open());
                    Console.WriteLine(loot.Loot());

                    interface IOpenable
                    {
                        string Open();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    class Chest : IOpenable, ILootable
                    {
                        public string Open() => "The lid creaks open.";

                        public string Loot() => "You find 12 gold and a coil of rope.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Healing rain",
                Prompt = """
                    A fire trap hits every target for 10. Then a healing rain falls: it heals by 6 every target that can be healed. Inside the loop, after the damage, use `is IHealable` to heal the targets that can be healed. The program should print:

                    ```
                    Mira: 26/30
                    Dummy: 40/50
                    Tobin: 26/30
                    ```
                    """,
                StarterCode = """
                    IDamageable[] targets = [new Companion("Mira"), new TrainingDummy(), new Companion("Tobin")];

                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(10);
                        // Heal the target by 6 if it can be healed.
                        Console.WriteLine(target.Report());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Report();
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Companion(string name) : IDamageable, IHealable
                    {
                        private int _health = 30;

                        public void TakeDamage(int amount) => _health -= amount;

                        public void Heal(int amount) => _health = Math.Min(30, _health + amount);

                        public string Report() => $"{name}: {_health}/30";
                    }

                    class TrainingDummy : IDamageable
                    {
                        private int _straw = 50;

                        public void TakeDamage(int amount) => _straw -= amount;

                        public string Report() => $"Dummy: {_straw}/50";
                    }
                    """,
                ExpectedOutput = "Mira: 26/30\nDummy: 40/50\nTobin: 26/30",
                MustContain = ["is IHealable"],
                Hint = "if (target is IHealable patient) gives you a variable you can call Heal on, but only when the object really is healable.",
                Solution = """
                    IDamageable[] targets = [new Companion("Mira"), new TrainingDummy(), new Companion("Tobin")];

                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(10);
                        if (target is IHealable patient)
                        {
                            patient.Heal(6);
                        }
                        Console.WriteLine(target.Report());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Report();
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Companion(string name) : IDamageable, IHealable
                    {
                        private int _health = 30;

                        public void TakeDamage(int amount) => _health -= amount;

                        public void Heal(int amount) => _health = Math.Min(30, _health + amount);

                        public string Report() => $"{name}: {_health}/30";
                    }

                    class TrainingDummy : IDamageable
                    {
                        private int _straw = 50;

                        public void TakeDamage(int amount) => _straw -= amount;

                        public string Report() => $"Dummy: {_straw}/50";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Bundle the contracts",
                Prompt = "Fighting things can always take damage and attack. Declare `interface ICombatant` that inherits from `IDamageable` and `IAttacker`, with no members of its own, and make `Bandit` implement `ICombatant` instead of listing the other two. The program should print `The bandit slashes for 11 damage.` and then `Bandit health: 30`.",
                StarterCode = """
                    ICombatant bandit = new Bandit();
                    bandit.TakeDamage(15);
                    Console.WriteLine(bandit.Attack());
                    Console.WriteLine($"Bandit health: {bandit.Health}");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    // Declare ICombatant here.

                    class Bandit : IDamageable, IAttacker
                    {
                        public int Health { get; private set; } = 45;

                        public void TakeDamage(int amount) => Health -= amount;

                        public string Attack() => "The bandit slashes for 11 damage.";
                    }
                    """,
                ExpectedOutput = "The bandit slashes for 11 damage.\nBandit health: 30",
                MustContain = ["interface ICombatant : IDamageable, IAttacker", "class Bandit : ICombatant"],
                Hint = "An interface lists the interfaces it inherits after a colon, just like a class. Its body can be an empty pair of braces.",
                Solution = """
                    ICombatant bandit = new Bandit();
                    bandit.TakeDamage(15);
                    Console.WriteLine(bandit.Attack());
                    Console.WriteLine($"Bandit health: {bandit.Health}");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface ICombatant : IDamageable, IAttacker
                    {
                    }

                    class Bandit : ICombatant
                    {
                        public int Health { get; private set; } = 45;

                        public void TakeDamage(int amount) => Health -= amount;

                        public string Attack() => "The bandit slashes for 11 damage.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One greeting for both",
                Prompt = """
                    The compiler says **CS0111: Type 'Innkeeper' already defines a member called 'Greet' with the same parameter types**. Both interfaces ask for `string Greet()`, and one public method can answer both. Fix the class so the program prints:

                    ```
                    Welcome to the Gilded Kettle!
                    Rats in the cellar. 5 gold if you clear them.
                    Welcome to the Gilded Kettle!
                    A room is 1 gold a night.
                    ```
                    """,
                StarterCode = """
                    var hilde = new Innkeeper();
                    IQuestGiver questGiver = hilde;
                    IMerchant merchant = hilde;
                    Console.WriteLine(questGiver.Greet());
                    Console.WriteLine(questGiver.OfferQuest());
                    Console.WriteLine(merchant.Greet());
                    Console.WriteLine(merchant.PriceOf("room"));

                    interface IQuestGiver
                    {
                        string Greet();
                        string OfferQuest();
                    }

                    interface IMerchant
                    {
                        string Greet();
                        string PriceOf(string item);
                    }

                    class Innkeeper : IQuestGiver, IMerchant
                    {
                        public string Greet() => "Welcome to the Gilded Kettle!";

                        public string Greet() => "Welcome to the Gilded Kettle!";

                        public string OfferQuest() => "Rats in the cellar. 5 gold if you clear them.";

                        public string PriceOf(string item) => $"A {item} is 1 gold a night.";
                    }
                    """,
                ExpectedOutput = "Welcome to the Gilded Kettle!\nRats in the cellar. 5 gold if you clear them.\nWelcome to the Gilded Kettle!\nA room is 1 gold a night.",
                Hint = "A class can't have two methods with the same name and parameters. You don't need two: delete one Greet.",
                Solution = """
                    var hilde = new Innkeeper();
                    IQuestGiver questGiver = hilde;
                    IMerchant merchant = hilde;
                    Console.WriteLine(questGiver.Greet());
                    Console.WriteLine(questGiver.OfferQuest());
                    Console.WriteLine(merchant.Greet());
                    Console.WriteLine(merchant.PriceOf("room"));

                    interface IQuestGiver
                    {
                        string Greet();
                        string OfferQuest();
                    }

                    interface IMerchant
                    {
                        string Greet();
                        string PriceOf(string item);
                    }

                    class Innkeeper : IQuestGiver, IMerchant
                    {
                        public string Greet() => "Welcome to the Gilded Kettle!";

                        public string OfferQuest() => "Rats in the cellar. 5 gold if you clear them.";

                        public string PriceOf(string item) => $"A {item} is 1 gold a night.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One trap for all",
                Prompt = "Write a local function `SpringTrap` that takes any `IDamageable` as a parameter called `victim` and deals 7 damage to it. The hero is an `ICombatant`, which inherits `IDamageable`, so the same function works for the hero and the crate. The program should print `Hero: 93` and then `Crate: 3`.",
                StarterCode = """
                    var hero = new Hero();
                    var crate = new Crate();
                    SpringTrap(hero);
                    SpringTrap(crate);
                    Console.WriteLine(hero.Report());
                    Console.WriteLine(crate.Report());

                    // Write SpringTrap here.

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Report();
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface ICombatant : IDamageable, IAttacker
                    {
                    }

                    class Hero : ICombatant
                    {
                        private int _health = 100;

                        public void TakeDamage(int amount) => _health -= amount;

                        public string Attack() => "You swing your sword.";

                        public string Report() => $"Hero: {_health}";
                    }

                    class Crate : IDamageable
                    {
                        private int _planks = 10;

                        public void TakeDamage(int amount) => _planks -= amount;

                        public string Report() => $"Crate: {_planks}";
                    }
                    """,
                ExpectedOutput = "Hero: 93\nCrate: 3",
                MustContain = ["SpringTrap(IDamageable victim)"],
                Hint = "A one-line local function does it: static void SpringTrap(IDamageable victim) => ... Local functions can be called before the line that declares them.",
                Solution = """
                    var hero = new Hero();
                    var crate = new Crate();
                    SpringTrap(hero);
                    SpringTrap(crate);
                    Console.WriteLine(hero.Report());
                    Console.WriteLine(crate.Report());

                    static void SpringTrap(IDamageable victim) => victim.TakeDamage(7);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Report();
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface ICombatant : IDamageable, IAttacker
                    {
                    }

                    class Hero : ICombatant
                    {
                        private int _health = 100;

                        public void TakeDamage(int amount) => _health -= amount;

                        public string Attack() => "You swing your sword.";

                        public string Report() => $"Hero: {_health}";
                    }

                    class Crate : IDamageable
                    {
                        private int _planks = 10;

                        public void TakeDamage(int amount) => _planks -= amount;

                        public string Report() => $"Crate: {_planks}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The paladin",
                Prompt = """
                    `Hero` already implements `IDamageable`. Write `class Paladin : Hero, IAttacker, IHealable` so the program prints:

                    ```
                    Brenna: 70/120
                    Brenna smites for 18 damage.
                    Brenna: 100/120
                    Brenna: 120/120
                    ```

                    - `Attack()` returns the hero's name followed by ` smites for 18 damage.`
                    - `Heal(int amount)` raises `Health` by `amount`, but never above `MaxHealth`.
                    """,
                StarterCode = """
                    var brenna = new Paladin { Name = "Brenna" };
                    IDamageable target = brenna;
                    IAttacker attacker = brenna;
                    IHealable patient = brenna;

                    target.TakeDamage(50);
                    Console.WriteLine(brenna.Status());
                    Console.WriteLine(attacker.Attack());
                    patient.Heal(30);
                    Console.WriteLine(brenna.Status());
                    patient.Heal(30);
                    Console.WriteLine(brenna.Status());

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero : IDamageable
                    {
                        public required string Name { get; init; }
                        public int Health { get; protected set; } = 120;
                        protected int MaxHealth { get; } = 120;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health}/{MaxHealth}";
                    }

                    // Write the Paladin class here.
                    """,
                ExpectedOutput = "Brenna: 70/120\nBrenna smites for 18 damage.\nBrenna: 100/120\nBrenna: 120/120",
                MustContain = ["class Paladin : Hero, IAttacker, IHealable"],
                Hint = "Paladin is already an IDamageable through Hero, so it only needs the two new methods. Heal can set Health to Math.Min(MaxHealth, Health + amount), because Health has a protected setter.",
                Solution = """
                    var brenna = new Paladin { Name = "Brenna" };
                    IDamageable target = brenna;
                    IAttacker attacker = brenna;
                    IHealable patient = brenna;

                    target.TakeDamage(50);
                    Console.WriteLine(brenna.Status());
                    Console.WriteLine(attacker.Attack());
                    patient.Heal(30);
                    Console.WriteLine(brenna.Status());
                    patient.Heal(30);
                    Console.WriteLine(brenna.Status());

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero : IDamageable
                    {
                        public required string Name { get; init; }
                        public int Health { get; protected set; } = 120;
                        protected int MaxHealth { get; } = 120;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health}/{MaxHealth}";
                    }

                    class Paladin : Hero, IAttacker, IHealable
                    {
                        public string Attack() => $"{Name} smites for 18 damage.";

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.3.d1",
                Prompt = "A spellblade both fights and casts. The compiler says **CS1721: Class 'Spellblade' cannot have multiple base classes: 'Warrior' and 'Caster'**. `Caster` holds no data, only a skill. Turn it into an interface `ICaster` with a `string Cast()` member, and move the method into `Spellblade`, so the program prints `Kael strikes with his blade.` and `Kael hurls a spark.`",
                BrokenCode = """
                    var kael = new Spellblade();
                    Console.WriteLine(kael.Strike());
                    Console.WriteLine(kael.Cast());

                    class Warrior
                    {
                        public string Strike() => "Kael strikes with his blade.";
                    }

                    class Caster
                    {
                        public string Cast() => "Kael hurls a spark.";
                    }

                    class Spellblade : Warrior, Caster
                    {
                    }
                    """,
                ExpectedOutput = "Kael strikes with his blade.\nKael hurls a spark.",
                Hint = "Keep Warrior as the one base class. An interface declares string Cast(); with no body, and Spellblade provides the body.",
                Solution = """
                    var kael = new Spellblade();
                    Console.WriteLine(kael.Strike());
                    Console.WriteLine(kael.Cast());

                    class Warrior
                    {
                        public string Strike() => "Kael strikes with his blade.";
                    }

                    interface ICaster
                    {
                        string Cast();
                    }

                    class Spellblade : Warrior, ICaster
                    {
                        public string Cast() => "Kael hurls a spark.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.3.d2",
                Prompt = "The compiler says **CS0535: 'Skeleton' does not implement interface member 'IDamageable.Health'**. `Skeleton` only lists `ICombatant`, but `ICombatant` brings `IDamageable`'s members with it. Add the missing property, reading from `_bones`, so the program prints `The skeleton rattles and claws for 9 damage.` and `Skeleton health: 40`.",
                BrokenCode = """
                    ICombatant skeleton = new Skeleton();
                    skeleton.TakeDamage(20);
                    Console.WriteLine(skeleton.Attack());
                    Console.WriteLine($"Skeleton health: {skeleton.Health}");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface ICombatant : IDamageable, IAttacker
                    {
                    }

                    class Skeleton : ICombatant
                    {
                        private int _bones = 60;

                        public void TakeDamage(int amount) => _bones -= amount;

                        public string Attack() => "The skeleton rattles and claws for 9 damage.";
                    }
                    """,
                ExpectedOutput = "The skeleton rattles and claws for 9 damage.\nSkeleton health: 40",
                Hint = "The interface asks for int Health { get; }. A read-only property can do it in one line: public int Health => _bones;",
                Solution = """
                    ICombatant skeleton = new Skeleton();
                    skeleton.TakeDamage(20);
                    Console.WriteLine(skeleton.Attack());
                    Console.WriteLine($"Skeleton health: {skeleton.Health}");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        string Attack();
                    }

                    interface ICombatant : IDamageable, IAttacker
                    {
                    }

                    class Skeleton : ICombatant
                    {
                        private int _bones = 60;

                        public int Health => _bones;

                        public void TakeDamage(int amount) => _bones -= amount;

                        public string Attack() => "The skeleton rattles and claws for 9 damage.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How many base classes and interfaces can a class have?",
                null,
                ["One base class and any number of interfaces", "Any number of both", "One of each", "Any number of base classes, but only one interface"],
                0,
                "C# allows a single base class. Interfaces carry no instance fields, so a class can implement as many as it needs."),
            new QuizQuestion(
                "Which declaration compiles? Hero and Knight are classes; IHealable and IDamageable are interfaces.",
                null,
                ["class Paladin : Hero, IHealable, IDamageable", "class Paladin : IHealable, Hero", "class Paladin : Hero, Knight", "class Paladin : IHealable, IHealable"],
                0,
                "The others are CS1722 (the base class must come first), CS1721 (two base classes) and CS0528 (an interface listed twice)."),
            new QuizQuestion(
                "What must a class that implements ICombatant provide?",
                "interface ICombatant : IDamageable, IAttacker\n{\n}",
                ["Every member of IDamageable and IAttacker", "Nothing, because ICombatant's body is empty", "Only IAttacker's members", "Only the members it chooses to"],
                0,
                "An interface's base interfaces are part of its contract. A class implementing ICombatant counts as an IDamageable and an IAttacker too, so it must have all their members."),
            new QuizQuestion(
                "Two interfaces both declare `string Greet();`. A class implements both with one public `Greet` method. What happens?",
                null,
                ["It compiles: one method satisfies both", "Error CS0535: it needs a second Greet", "Error: the call is ambiguous", "Only the first interface in the list gets the method"],
                0,
                "Matching name, parameters and return type is all an interface asks for. Lesson 2.8.4 shows how to give each interface its own version when they should differ."),
            new QuizQuestion(
                "What does `target is IHealable patient` do?",
                null,
                ["Checks whether the object implements IHealable and, if it does, gives you a variable of that type", "Creates a new IHealable object from target", "Makes target implement IHealable", "Is always true when target's class has a Heal method"],
                0,
                "It's the same kind of pattern as in lesson 2.7.4. Having a Heal method isn't enough: the class must list IHealable."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.3.c1", "How many interfaces can a class implement?", "As many as it likes, but only one base class, which comes first: class Paladin : Hero, IHealable, IAttacker."),
            new RecapCard("2.8.3.c2", "What does interface ICombatant : IDamageable, IAttacker mean?", "ICombatant includes every member of both. A class implementing it must provide them all, and counts as an IDamageable and an IAttacker too."),
            new RecapCard("2.8.3.c3", "CS1721 vs CS1722", "CS1721: two base classes are listed. CS1722: the base class isn't first in the list."),
            new RecapCard("2.8.3.c4", "How do you check whether an object can do something?", "With an is pattern on the interface: if (target is IHealable patient) { patient.Heal(5); }"),
        ],
    };

    private static LessonContent ExplicitImplementation() => new()
    {
        LessonId = "2.8.4",
        Concept = """
            So far, a class has implemented an interface member by having a public member with the same name. That's called **implicit implementation**. There's a second way, **explicit implementation**, where you write the interface's name in front of the member:

            ```
            class Moonblade : IQuestItem
            {
                string IQuestItem.Describe() => "Return it to the shrine at Hollow Tor.";
            }
            ```

            An explicit implementation has **no access modifier**, and it can **only be called through the interface**:

            ```
            var blade = new Moonblade();
            IQuestItem relic = blade;
            Console.WriteLine(relic.Describe()); // works
            Console.WriteLine(blade.Describe()); // error CS1061
            ```

            To a `Moonblade` variable, the method doesn't seem to exist. It only appears when you look at the object as an `IQuestItem`.

            **An everyday picture.** Imagine someone who is both the village doctor and the village mayor. Ask "what do you think of the new well?" in the surgery, and you get a doctor's answer about clean water. Ask the same question at the council meeting, and you get a mayor's answer about the cost. Same person, same question: the role you ask through decides the answer.

            **When to use it:**

            - **Two interfaces, one signature, two meanings.** A sword that's both an `IWeapon` and an `IQuestItem` might need `Describe()` to show damage on the character sheet and a reminder in the quest log. One public method would give both the same text. Two explicit implementations give each interface its own.
            - **Same name, different return types.** If `IWeapon` wants `int Damage()` and `ITooltip` wants `string Damage()`, a class can't have two methods that differ only in their return type. Implement at least one of them explicitly. Many .NET collections use this trick (unit 3.4 covers collection interfaces).
            - **Keeping the public face clean.** Some members only make sense in one role. A hero's `ToSaveLine()` matters to the save system, not to the rest of the game. Implemented explicitly, it stays out of the way: code that uses a `Hero` never sees it, while the save system, which works with `ISaveable`, does.

            **Calling it from inside the class.** Even inside its own class, an explicit implementation has no plain name. Cast `this` to the interface first: `((ISaveable)this).ToSaveLine()`.

            **Mixing both.** A class can have a public `Describe()` and an explicit `IQuestItem.Describe()`. Code using the class gets the public one. Code using `IQuestItem` gets the explicit one.

            **Use it on purpose.** Hidden members can surprise people reading your code. Reach for explicit implementation when you have one of the reasons above, not by default.

            **The errors to know:**

            - **CS0106**: The modifier 'public' is not valid for this item. Explicit implementations take no access modifier.
            - **CS1061**: you called an explicit member through a variable of the class's type. Go through the interface instead.
            - **CS0540**: containing type does not implement interface. The class has an explicit implementation for an interface it doesn't list.
            - **CS0738**: a public member has the right name but the wrong return type for one of the interfaces. Implement that interface's member explicitly.
            """,
        UnderTheHood = """
            An explicit implementation compiles to a **private** method of the class. Its name includes the interface's name, something like `IQuestItem.Describe`, which isn't a name you could ever write as a C# method, so it can never clash with your other members. The class's type information then records that this private method implements `IQuestItem.Describe`.

            That explains the rules:

            - Through a `Moonblade` variable, the method is private and has a name you can't write, so the compiler finds nothing called `Describe` (CS1061).
            - Through an `IQuestItem` variable, the call goes to the interface's member, and the runtime follows the class's record to the private method. Private only limits who can **name** a method. The runtime can still call it on the interface's behalf.
            - The method is reached through the interface, so its accessibility isn't yours to choose. `public`, `private` and every other access modifier are CS0106.

            **No virtual either.** An explicit implementation can't be marked `virtual` or `abstract`, so a derived class can't override it. If derived classes need to change the behaviour, the usual pattern is to have the explicit implementation call a `protected virtual` method, which they can override.

            **.NET does this too.** `int` implements an interface called `IConvertible`, with methods like `ToBoolean` and `ToDouble`. They're implemented explicitly, so they don't clutter every `int` variable: `5.ToBoolean(null)` doesn't even compile. Most code uses the `Convert` class (lesson 1.11.6) instead.
            """,
        Examples =
        [
            new WorkedExample(
                "One sword, two descriptions",
                """
                var blade = new Moonblade();
                IWeapon weapon = blade;
                IQuestItem relic = blade;
                Console.WriteLine(weapon.Describe());
                Console.WriteLine(relic.Describe());

                interface IWeapon
                {
                    string Describe();
                }

                interface IQuestItem
                {
                    string Describe();
                }

                class Moonblade : IWeapon, IQuestItem
                {
                    string IWeapon.Describe() => "Moonblade: 24 damage, sword.";

                    string IQuestItem.Describe() => "Return it to the shrine at Hollow Tor.";
                }
                """,
                """
                This prints `Moonblade: 24 damage, sword.` and then `Return it to the shrine at Hollow Tor.`

                - Both interfaces ask for `string Describe()`. A single public method would answer both with the same text.
                - `string IWeapon.Describe()` and `string IQuestItem.Describe()` are two separate explicit implementations. Neither has an access modifier.
                - `weapon` and `relic` point at the same sword. The interface type of the variable decides which `Describe` runs.

                Try adding `Console.WriteLine(blade.Describe());`. You'll get CS1061: both versions are explicit, so through a `Moonblade` variable there's no `Describe` at all.
                """),
            new WorkedExample(
                "Keeping a member off the public face",
                """
                var hero = new Hero("Ayla", 7);
                Console.WriteLine(hero.Greeting());

                ISaveable saveable = hero;
                Console.WriteLine(saveable.ToSaveLine());

                interface ISaveable
                {
                    string ToSaveLine();
                }

                class Hero(string name, int level) : ISaveable
                {
                    public string Greeting() => $"{name}, level {level}, ready.";

                    string ISaveable.ToSaveLine() => $"hero|{name}|{level}";
                }
                """,
                """
                This prints `Ayla, level 7, ready.` and then `hero|Ayla|7`.

                Most of the game works with `Hero` variables. They see `Greeting`, and nothing about saving, because `ToSaveLine` is explicit. The save system works with `ISaveable` variables, and to them `ToSaveLine` is right there.

                The `|` characters separate the fields of a save line. You'll write real save files with JSON in unit 4.8. For now, notice how the explicit implementation keeps a detail that only the save system needs away from everything else.
                """),
            new WorkedExample(
                "A public method and an explicit one together",
                """
                var lantern = new Lantern();
                IQuestItem quest = lantern;
                Console.WriteLine(lantern.Describe());
                Console.WriteLine(quest.Describe());
                Console.WriteLine(lantern.Inspect());

                interface IQuestItem
                {
                    string Describe();
                }

                class Lantern : IQuestItem
                {
                    public string Describe() => "A brass lantern. It lights dark rooms.";

                    string IQuestItem.Describe() => "The keeper's lantern. Bring it back to her.";

                    public string Inspect() => $"{Describe()} {((IQuestItem)this).Describe()}";
                }
                """,
                """
                This prints three lines:

                ```
                A brass lantern. It lights dark rooms.
                The keeper's lantern. Bring it back to her.
                A brass lantern. It lights dark rooms. The keeper's lantern. Bring it back to her.
                ```

                - Through the `Lantern` variable, `Describe()` is the public method.
                - Through the `IQuestItem` variable, it's the explicit one. When a class has both, the explicit implementation is the one the interface uses.
                - Inside `Inspect`, plain `Describe()` is the public method. To reach the explicit one, the code casts `this` to `IQuestItem` first.

                Try deleting the explicit implementation. The program still compiles, and now the public method answers for the interface too, so the second and third lines change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var blade = new Moonblade();
                Console.WriteLine(blade.Describe());

                interface IQuestItem
                {
                    string Describe();
                }

                class Moonblade : IQuestItem
                {
                    string IQuestItem.Describe() => "Return it to the shrine.";
                }
                """,
                "What happens?",
                ["Error CS1061: there's no Describe you can call through a Moonblade variable", "It prints Return it to the shrine.", "It prints Moonblade", "Error CS0535: Moonblade doesn't implement Describe"],
                0,
                "An explicit implementation can only be called through the interface. IQuestItem item = blade; then item.Describe() would print the text."),
            new PredictQuestion(
                """
                var axe = new Axe();
                IWeapon weapon = axe;
                Console.WriteLine(weapon.Describe());

                interface IWeapon
                {
                    string Describe();
                }

                class Axe : IWeapon
                {
                    public string IWeapon.Describe() => "Axe: 14 damage.";
                }
                """,
                "What happens?",
                ["Error CS0106: public isn't allowed on an explicit implementation", "It prints Axe: 14 damage.", "Error CS0737: the implementation isn't public", "It compiles, and axe.Describe() works too"],
                0,
                "Explicit implementations take no access modifier at all. Delete public and it prints Axe: 14 damage."),
            new PredictQuestion(
                """
                var lantern = new Lantern();
                IQuestItem quest = lantern;
                Console.WriteLine(quest.Describe());

                interface IQuestItem
                {
                    string Describe();
                }

                class Lantern : IQuestItem
                {
                    public string Describe() => "A brass lantern.";

                    string IQuestItem.Describe() => "The keeper's lantern.";
                }
                """,
                "What does this print?",
                ["The keeper's lantern.", "A brass lantern.", "Both lines, one after the other", "Nothing: it's error CS0111, because Describe is declared twice"],
                0,
                "The two methods have different names in the compiled class, so there's no clash. Through IQuestItem, the explicit implementation wins."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it explicit",
                Prompt = "Change `Describe` into an explicit implementation of `IQuestItem.Describe()`. The output stays `Give it to the hermit of Saltmere.`",
                StarterCode = """
                    var amulet = new Amulet();
                    IQuestItem item = amulet;
                    Console.WriteLine(item.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class Amulet : IQuestItem
                    {
                        public string Describe() => "Give it to the hermit of Saltmere.";
                    }
                    """,
                ExpectedOutput = "Give it to the hermit of Saltmere.",
                MustContain = ["string IQuestItem.Describe()"],
                MustNotContain = ["public string Describe"],
                Hint = "Remove the access modifier and put the interface's name and a dot in front of the method name.",
                Solution = """
                    var amulet = new Amulet();
                    IQuestItem item = amulet;
                    Console.WriteLine(item.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class Amulet : IQuestItem
                    {
                        string IQuestItem.Describe() => "Give it to the hermit of Saltmere.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "No modifier allowed",
                Prompt = "The compiler says **CS0106: The modifier 'public' is not valid for this item**. Fix the explicit implementation so the program prints `Woodcutter's axe: 14 damage.`",
                StarterCode = """
                    var axe = new Axe();
                    IWeapon weapon = axe;
                    Console.WriteLine(weapon.Describe());

                    interface IWeapon
                    {
                        string Describe();
                    }

                    class Axe : IWeapon
                    {
                        public string IWeapon.Describe() => "Woodcutter's axe: 14 damage.";
                    }
                    """,
                ExpectedOutput = "Woodcutter's axe: 14 damage.",
                MustContain = ["string IWeapon.Describe()"],
                MustNotContain = ["public string IWeapon"],
                Hint = "Keep it explicit. Just delete the one word the compiler complains about.",
                Solution = """
                    var axe = new Axe();
                    IWeapon weapon = axe;
                    Console.WriteLine(weapon.Describe());

                    interface IWeapon
                    {
                        string Describe();
                    }

                    class Axe : IWeapon
                    {
                        string IWeapon.Describe() => "Woodcutter's axe: 14 damage.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Through the interface",
                Prompt = "The compiler says **CS1061: 'SignetRing' does not contain a definition for 'Describe'**. `Describe` is implemented explicitly, which is what the ring wants. Keep the class as it is, and change the top-level code to call it through an `IQuestItem` variable, so the program prints `Show it to the gate captain.`",
                StarterCode = """
                    var ring = new SignetRing();
                    Console.WriteLine(ring.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class SignetRing : IQuestItem
                    {
                        string IQuestItem.Describe() => "Show it to the gate captain.";
                    }
                    """,
                ExpectedOutput = "Show it to the gate captain.",
                MustNotContain = ["public string Describe"],
                Hint = "Store the ring in a variable of type IQuestItem, then call Describe on that variable.",
                Solution = """
                    var ring = new SignetRing();
                    IQuestItem item = ring;
                    Console.WriteLine(item.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class SignetRing : IQuestItem
                    {
                        string IQuestItem.Describe() => "Show it to the gate captain.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Shop or quest?",
                Prompt = "The shop and the quest log both show `A dragon scale.`, because one public method answers both interfaces. Replace it with two explicit implementations, so the shop says `Dragon scale: 40 gold.` and the quest log says `The armourer in Emberhold needs this.`",
                StarterCode = """
                    var scale = new DragonScale();
                    ISellable forSale = scale;
                    IQuestItem forQuest = scale;
                    Console.WriteLine(forSale.Describe());
                    Console.WriteLine(forQuest.Describe());

                    interface ISellable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class DragonScale : ISellable, IQuestItem
                    {
                        public string Describe() => "A dragon scale.";
                    }
                    """,
                ExpectedOutput = "Dragon scale: 40 gold.\nThe armourer in Emberhold needs this.",
                MustContain = ["string ISellable.Describe()", "string IQuestItem.Describe()"],
                Hint = "Write one method per interface, each with the interface's name in front of Describe and no access modifier.",
                Solution = """
                    var scale = new DragonScale();
                    ISellable forSale = scale;
                    IQuestItem forQuest = scale;
                    Console.WriteLine(forSale.Describe());
                    Console.WriteLine(forQuest.Describe());

                    interface ISellable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class DragonScale : ISellable, IQuestItem
                    {
                        string ISellable.Describe() => "Dragon scale: 40 gold.";

                        string IQuestItem.Describe() => "The armourer in Emberhold needs this.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two faces of one map",
                Prompt = "Everywhere else in the game, the map should still describe itself as `A torn map of the Ashen Marsh.` Keep the public `Describe` method, and add an explicit `IQuestItem.Describe()` so the quest log says `Find the other half before the frost comes.`",
                StarterCode = """
                    var map = new TornMap();
                    IQuestItem quest = map;
                    Console.WriteLine(map.Describe());
                    Console.WriteLine(quest.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class TornMap : IQuestItem
                    {
                        public string Describe() => "A torn map of the Ashen Marsh.";
                    }
                    """,
                ExpectedOutput = "A torn map of the Ashen Marsh.\nFind the other half before the frost comes.",
                MustContain = ["public string Describe()", "string IQuestItem.Describe()"],
                Hint = "A class can have both. The interface uses the explicit one, and everything else uses the public one.",
                Solution = """
                    var map = new TornMap();
                    IQuestItem quest = map;
                    Console.WriteLine(map.Describe());
                    Console.WriteLine(quest.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class TornMap : IQuestItem
                    {
                        public string Describe() => "A torn map of the Ashen Marsh.";

                        string IQuestItem.Describe() => "Find the other half before the frost comes.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A number and a label",
                Prompt = "Combat needs damage as a number, but the tooltip wants text. The compiler says **CS0738**: `FlameSword.Damage()` can't implement `ITooltip.Damage()` because it doesn't return `string`. Keep the public `int Damage()`, and implement `ITooltip`'s version explicitly so the program prints `Two hits: 36` and `Tooltip: 18 fire damage`.",
                StarterCode = """
                    var sword = new FlameSword();
                    ITooltip tooltip = sword;
                    int total = sword.Damage() * 2;
                    Console.WriteLine($"Two hits: {total}");
                    Console.WriteLine($"Tooltip: {tooltip.Damage()}");

                    interface IWeapon
                    {
                        int Damage();
                    }

                    interface ITooltip
                    {
                        string Damage();
                    }

                    class FlameSword : IWeapon, ITooltip
                    {
                        public int Damage() => 18;
                    }
                    """,
                ExpectedOutput = "Two hits: 36\nTooltip: 18 fire damage",
                MustContain = ["string ITooltip.Damage()"],
                Hint = "Two methods can't differ only in their return type, unless one of them is an explicit implementation. Its name then includes the interface.",
                Solution = """
                    var sword = new FlameSword();
                    ITooltip tooltip = sword;
                    int total = sword.Damage() * 2;
                    Console.WriteLine($"Two hits: {total}");
                    Console.WriteLine($"Tooltip: {tooltip.Damage()}");

                    interface IWeapon
                    {
                        int Damage();
                    }

                    interface ITooltip
                    {
                        string Damage();
                    }

                    class FlameSword : IWeapon, ITooltip
                    {
                        public int Damage() => 18;

                        string ITooltip.Damage() => "18 fire damage";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Call yourself through the interface",
                Prompt = "`Backup` doesn't compile: inside the class, an explicit implementation has no plain name either. Make it call the explicit `ToSaveLine` by casting `this` to `ISaveable`, so the program prints `Backup: hero|Ayla|7`.",
                StarterCode = """
                    var hero = new Hero("Ayla", 7);
                    Console.WriteLine(hero.Backup());

                    interface ISaveable
                    {
                        string ToSaveLine();
                    }

                    class Hero(string name, int level) : ISaveable
                    {
                        string ISaveable.ToSaveLine() => $"hero|{name}|{level}";

                        public string Backup() => $"Backup: {ToSaveLine()}";
                    }
                    """,
                ExpectedOutput = "Backup: hero|Ayla|7",
                MustContain = ["((ISaveable)this)"],
                Hint = "Wrap the cast in its own brackets before the dot: ((ISaveable)this).ToSaveLine()",
                Solution = """
                    var hero = new Hero("Ayla", 7);
                    Console.WriteLine(hero.Backup());

                    interface ISaveable
                    {
                        string ToSaveLine();
                    }

                    class Hero(string name, int level) : ISaveable
                    {
                        string ISaveable.ToSaveLine() => $"hero|{name}|{level}";

                        public string Backup() => $"Backup: {((ISaveable)this).ToSaveLine()}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The soul-bound blade",
                Prompt = """
                    A soul-bound sword is both a weapon and a companion. Write `class SoulBlade(string name) : IWeapon, ICompanion` so the program prints:

                    ```
                    Vesper: 26 damage
                    Vesper hums. Loyalty 3/10
                    Vesper: 30 damage
                    Vesper hums. Loyalty 5/10
                    Loyalty: 5
                    ```

                    - A private `_loyalty` field starts at 3. A public `Bond()` method raises it by 1, but never above 10.
                    - `Name` and `Damage` are public properties. `Damage` is 20 plus 2 for each point of loyalty.
                    - Only the companion screen cares about loyalty, so implement `Loyalty` explicitly.
                    - Implement both `Describe()` methods explicitly: the weapon's shows the damage, the companion's shows the loyalty, as above.
                    """,
                StarterCode = """
                    var blade = new SoulBlade("Vesper");
                    IWeapon weapon = blade;
                    ICompanion companion = blade;

                    Console.WriteLine(weapon.Describe());
                    Console.WriteLine(companion.Describe());
                    blade.Bond();
                    blade.Bond();
                    Console.WriteLine(weapon.Describe());
                    Console.WriteLine(companion.Describe());
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    interface IWeapon
                    {
                        int Damage { get; }
                        string Describe();
                    }

                    interface ICompanion
                    {
                        string Name { get; }
                        int Loyalty { get; }
                        string Describe();
                    }

                    // Write the SoulBlade class here.
                    """,
                ExpectedOutput = "Vesper: 26 damage\nVesper hums. Loyalty 3/10\nVesper: 30 damage\nVesper hums. Loyalty 5/10\nLoyalty: 5",
                MustContain = ["string IWeapon.Describe()", "string ICompanion.Describe()", "int ICompanion.Loyalty"],
                Hint = "Name and Damage are ordinary public properties, and they implement their interfaces implicitly. Loyalty can be int ICompanion.Loyalty => _loyalty; and each Describe gets the interface's name in front.",
                Solution = """
                    var blade = new SoulBlade("Vesper");
                    IWeapon weapon = blade;
                    ICompanion companion = blade;

                    Console.WriteLine(weapon.Describe());
                    Console.WriteLine(companion.Describe());
                    blade.Bond();
                    blade.Bond();
                    Console.WriteLine(weapon.Describe());
                    Console.WriteLine(companion.Describe());
                    Console.WriteLine($"Loyalty: {companion.Loyalty}");

                    interface IWeapon
                    {
                        int Damage { get; }
                        string Describe();
                    }

                    interface ICompanion
                    {
                        string Name { get; }
                        int Loyalty { get; }
                        string Describe();
                    }

                    class SoulBlade(string name) : IWeapon, ICompanion
                    {
                        private int _loyalty = 3;

                        public string Name { get; } = name;

                        public int Damage => 20 + _loyalty * 2;

                        int ICompanion.Loyalty => _loyalty;

                        public void Bond() => _loyalty = Math.Min(10, _loyalty + 1);

                        string IWeapon.Describe() => $"{Name}: {Damage} damage";

                        string ICompanion.Describe() => $"{Name} hums. Loyalty {_loyalty}/10";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.4.d1",
                Prompt = "The compiler says **CS0540: 'IronKey.IQuestItem.Describe()': containing type does not implement interface 'IQuestItem'**. The explicit implementation is fine, but the class never signed up. Fix it so the program prints `It opens the crypt under the chapel.`",
                BrokenCode = """
                    var key = new IronKey();
                    IQuestItem item = key;
                    Console.WriteLine(item.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class IronKey
                    {
                        string IQuestItem.Describe() => "It opens the crypt under the chapel.";
                    }
                    """,
                ExpectedOutput = "It opens the crypt under the chapel.",
                Hint = "An explicit implementation only makes sense in a class that lists that interface after a colon.",
                Solution = """
                    var key = new IronKey();
                    IQuestItem item = key;
                    Console.WriteLine(item.Describe());

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class IronKey : IQuestItem
                    {
                        string IQuestItem.Describe() => "It opens the crypt under the chapel.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.4.d2",
                Prompt = "The shop shows quest text, and the quest log shows a price. It should print `Shop: Moonstone: 15 gold.` and then `Quest log: Bring it to the shrine at Hollow Tor.` Everything compiles, so read each explicit implementation's interface name carefully.",
                BrokenCode = """
                    var stone = new Moonstone();
                    ISellable shopItem = stone;
                    IQuestItem questItem = stone;
                    Console.WriteLine($"Shop: {shopItem.Describe()}");
                    Console.WriteLine($"Quest log: {questItem.Describe()}");

                    interface ISellable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class Moonstone : ISellable, IQuestItem
                    {
                        string ISellable.Describe() => "Bring it to the shrine at Hollow Tor.";

                        string IQuestItem.Describe() => "Moonstone: 15 gold.";
                    }
                    """,
                ExpectedOutput = "Shop: Moonstone: 15 gold.\nQuest log: Bring it to the shrine at Hollow Tor.",
                Hint = "The interface name in front of each method decides which variable reaches it. The texts are fine; they're attached to the wrong interfaces.",
                Solution = """
                    var stone = new Moonstone();
                    ISellable shopItem = stone;
                    IQuestItem questItem = stone;
                    Console.WriteLine($"Shop: {shopItem.Describe()}");
                    Console.WriteLine($"Quest log: {questItem.Describe()}");

                    interface ISellable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class Moonstone : ISellable, IQuestItem
                    {
                        string ISellable.Describe() => "Moonstone: 15 gold.";

                        string IQuestItem.Describe() => "Bring it to the shrine at Hollow Tor.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you write an explicit implementation of `IQuestItem.Describe()`?",
                null,
                ["string IQuestItem.Describe() => ...;", "public string IQuestItem.Describe() => ...;", "explicit string Describe() => ...;", "public override string Describe() => ...;"],
                0,
                "The interface's name and a dot go in front of the member's name, and there's no access modifier."),
            new QuizQuestion(
                "How can code call an explicitly implemented member?",
                null,
                ["Only through a variable or cast of the interface type", "Through any variable of the class", "Only from inside the class, by its plain name", "It can't be called, because it's private"],
                0,
                "Through the class it seems not to exist (CS1061). Through the interface, the runtime finds it."),
            new QuizQuestion(
                "When do you need explicit implementation?",
                null,
                ["When two interfaces have same-signature members that should do different things", "Whenever a class implements two interfaces", "Whenever an interface has a property", "Whenever the class also has a base class"],
                0,
                "One public method answers every interface that asks for its signature. Explicit implementations let each interface have its own."),
            new QuizQuestion(
                "Inside `Hero`, how do you call its own explicit `ISaveable.ToSaveLine()`?",
                null,
                ["((ISaveable)this).ToSaveLine()", "ToSaveLine()", "this.ToSaveLine()", "base.ToSaveLine()"],
                0,
                "Even inside the class, an explicit implementation has no plain name. Cast this to the interface first."),
            new QuizQuestion(
                "A class has a public `Describe()` and an explicit `IQuestItem.Describe()`. Which runs here?",
                "IQuestItem item = lantern;\nConsole.WriteLine(item.Describe());",
                ["The explicit one", "The public one", "Both, one after the other", "Neither: it's error CS0111"],
                0,
                "When both exist, the interface uses the explicit implementation. Calls through the class's own type use the public method."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.4.c1", "What is an explicit interface implementation?", "A member written with the interface's name in front, like string IQuestItem.Describe(). It has no access modifier and can only be called through the interface."),
            new RecapCard("2.8.4.c2", "Why use explicit implementation?", "To give same-signature members of two interfaces different behaviour, to implement members that differ only by return type, or to keep role-only members off the class's public face."),
            new RecapCard("2.8.4.c3", "What does CS0106 mean on an explicit implementation?", "An access modifier like public isn't allowed there. Delete it: an explicit implementation is reached through the interface, never by its name."),
            new RecapCard("2.8.4.c4", "How do you call an explicit implementation from inside its own class?", "Cast this to the interface first: ((IQuestItem)this).Describe()."),
        ],
    };

    private static LessonContent DefaultInterfaceMethods() => new()
    {
        LessonId = "2.8.5",
        Concept = """
            So far an interface has been a list of promises with no code: every class that signs up writes every member itself. Since C# 8, an interface member can also have a body. That body is a **default implementation**, and the member is a **default interface method** (or default member). A class that implements the interface gets the default automatically, unless it writes its own.

            ```
            interface ILootable
            {
                string Drops();

                int Gold => 0;   // a default: classes don't have to write it
            }
            ```

            **Why defaults exist.** Two reasons.

            - **Growing an interface safely.** Imagine 40 enemy classes implement `ILootable`. Add `int Gold { get; }` to it and all 40 break with **CS0535**. Add `int Gold => 0;` instead and every one of them still compiles. Only the enemies that carry coin need to say so.
            - **Behaviour built from other members.** If an interface has `Health` and `MaxHealth`, then `IsWounded => Health < MaxHealth` is true for every class that implements it. Write it once, in the interface.

            **An everyday picture.** A guild charter lists the duties of every member. For some duties it also writes down the guild's standard way: "if you haven't got a greeting of your own, use this one." Members with their own greeting use theirs. Everyone else uses the charter's.

            **The rules.**

            - **Defaults are reached through the interface.** The class doesn't inherit them. With `Rat rat = new Rat();`, `rat.Gold` is error **CS1061**. With `ILootable loot = rat;`, `loot.Gold` works. Inside the class, plain `Gold` is **CS0103**; use `((ILootable)this).Gold`, as in lesson 2.8.4.
            - **The class's own version wins.** If the class has a matching public member, that's what runs, even through the interface. The default is only a fallback.
            - **Still no state.** An interface can't have instance fields (**CS0525**), so a default can only use the interface's other members.
            - **Other things an interface may now hold:** static methods, static fields, constants, and **private** helper methods with bodies. A private method can only be called from inside the interface, which makes it a neat way to share code between defaults.

            **Don't overdo it.** Defaults are for small, sensible fallbacks. If you want shared data, constructors and lots of shared code, you want an abstract class. Lesson 2.8.7 compares the two.

            **The errors to know:**

            - **CS1061**: you called a default member through a variable of the class's type. Use a variable of the interface's type.
            - **CS0103**: inside the class, you called a default by its plain name. Cast `this` to the interface first.
            - **CS0525**: Interfaces cannot contain instance fields. Use a property that each class implements.
            - **CS0535**: a member with no body must still be written by every class. Give it a default, or implement it.
            """,
        UnderTheHood = """
            **A change to the runtime, not just the compiler.** Before C# 8, every method in an interface was compiled as abstract, and the .NET runtime didn't allow instance methods with bodies in interfaces. .NET Core 3.0 changed the runtime to accept them, and C# 8 started using that. That's why default interface methods need .NET Core 3.0 or later: the older .NET Framework can't run them. Sharpen runs on .NET 10, so you're fine.

            **Where the body lives.** A default is compiled once, into the interface itself. Nothing is copied into the classes. When code calls `loot.Gold`, the runtime uses the choice made for the class that implements `ILootable`. If that class has a matching public member, its own or one it inherited, that runs. If not, the interface's own body runs. A derived class that adds its own `Gold` later doesn't change this unless it lists `ILootable` again.

            **Why the class doesn't inherit defaults.** A class can implement several interfaces, and two of them might each have a default called `Describe`. If defaults became members of the class, `chest.Describe()` would be ambiguous. Through an interface variable there's only ever one candidate, so the question never comes up.

            **`this` inside a default.** In a default body, `this` has the interface's type. As far as the interface knows, the object could be any class at all, so a default can only use the interface's own members.

            **Interfaces can replace each other's defaults.** An interface that inherits another can supply its own body for an inherited member, written like an explicit implementation: `int ILootable.Gold => 5;`. The runtime uses the **most specific** body, the one from the interface furthest down the chain. If a class picks up two interfaces that both replace the same member, and neither inherits the other, there's no single most specific body. The compiler then makes the class write its own.

            **Why C# added them.** Java has had default methods since Java 8, and Swift has a similar feature. Microsoft gave working with Android (Java) and iOS (Swift) APIs as one of the reasons C# 8 added them, which matters for apps like Sharpen that run on Android.
            """,
        Examples =
        [
            new WorkedExample(
                "Defaults built from other members",
                """
                IHasHealth[] beings = [new Hero(70), new Wolf(40)];
                foreach (IHasHealth being in beings)
                {
                    Console.WriteLine($"{being.HealthBar()} wounded: {being.IsWounded}");
                }

                interface IHasHealth
                {
                    int Health { get; }
                    int MaxHealth { get; }

                    string HealthBar() => $"{Health}/{MaxHealth}";
                    bool IsWounded => Health < MaxHealth;
                }

                class Hero(int health) : IHasHealth
                {
                    public int Health { get; } = health;
                    public int MaxHealth => 120;
                }

                class Wolf(int health) : IHasHealth
                {
                    public int Health { get; } = health;
                    public int MaxHealth => 40;
                }
                """,
                """
                This prints `70/120 wounded: True`, then `40/40 wounded: False`.

                - `Health` and `MaxHealth` have no bodies, so every class must write them.
                - `HealthBar` and `IsWounded` have bodies. They're defaults, built only from the interface's other members.
                - `Hero` and `Wolf` write just the two properties, and get `HealthBar` and `IsWounded` for free.

                The loop calls the defaults through `being`, a variable of the interface's type. That's how defaults are reached.

                Try adding `public bool IsWounded => false;` to `Hero`. The first line then ends in `False`, because a class's own version beats the default.
                """),
            new WorkedExample(
                "Adding a member without breaking anyone",
                """
                ILootable[] remains = [new Rat(), new Bandit()];
                foreach (ILootable loot in remains)
                {
                    Console.WriteLine($"{loot.Drops()}, {loot.Gold} gold");
                }

                interface ILootable
                {
                    string Drops();

                    // Added later. Every older class still compiles.
                    int Gold => 0;
                }

                class Rat : ILootable
                {
                    public string Drops() => "a rat tail";
                }

                class Bandit : ILootable
                {
                    public string Drops() => "a rusty dagger";

                    public int Gold => 12;
                }
                """,
                """
                This prints `a rat tail, 0 gold`, then `a rusty dagger, 12 gold`.

                Imagine `ILootable` started life with only `Drops`, and dozens of classes implement it. Later you add `Gold`. Without a body, every one of those classes would stop compiling. With `=> 0`, they all keep working, and `Rat` says nothing about gold, because beasts don't carry coin.

                `Bandit` has its own public `Gold`, so that's the one the loop gets.

                Try changing the interface's line to `int Gold { get; }`, with no body. `Rat` now fails with CS0535, and `Bandit` still compiles.
                """),
            new WorkedExample(
                "Only through the interface",
                """
                var keeper = new Innkeeper();
                IGreeter greeter = keeper;
                Console.WriteLine(greeter.Greet("Ayla"));
                Console.WriteLine(IGreeter.Farewell());

                interface IGreeter
                {
                    string Name { get; }

                    string Greet(string visitor) => $"{Name}: {Welcome()}, {visitor}!";

                    static string Farewell() => "Safe roads.";

                    private string Welcome() => "Well met";
                }

                class Innkeeper : IGreeter
                {
                    public string Name => "Marta";
                }
                """,
                """
                This prints `Marta: Well met, Ayla!` and then `Safe roads.`

                - `Innkeeper` only writes `Name`. `Greet` comes from the interface.
                - `keeper` has the type `Innkeeper` and `greeter` has the type `IGreeter`, but they hold the same object. Only `greeter` can call `Greet`, because the class doesn't inherit defaults.
                - `Welcome` is a private helper. Only code inside the interface can call it.
                - `Farewell` is static, so it's called on the interface itself, with no object at all.

                Try adding `Console.WriteLine(keeper.Greet("Ayla"));` and read the CS1061 error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var rat = new Rat();
                Console.WriteLine(rat.Gold);

                interface ILootable
                {
                    int Gold => 0;
                }

                class Rat : ILootable
                {
                }
                """,
                "What happens?",
                ["Error CS1061, because Rat doesn't inherit the default Gold", "It prints 0", "It prints nothing", "Error CS0535, because Rat doesn't implement Gold"],
                0,
                "Rat is a perfectly good ILootable, because Gold has a default. But rat has the type Rat, and defaults are only reached through the interface. ILootable loot = rat; then loot.Gold would print 0."),
            new PredictQuestion(
                """
                ILootable chest = new Chest();
                Console.WriteLine(chest.Gold);

                interface ILootable
                {
                    int Gold => 0;
                }

                class Chest : ILootable
                {
                    public int Gold => 25;
                }
                """,
                "What does this print?",
                ["25", "0", "An error, because Gold is defined twice", "0, then 25"],
                0,
                "Chest's own public Gold implements the interface member, so it wins, even through a variable of the interface's type. The default is only used when a class has nothing of its own."),
            new PredictQuestion(
                """
                IDescribable[] gear = [new Sword(), new Shield()];
                foreach (IDescribable item in gear)
                {
                    Console.WriteLine(item.Describe());
                }

                interface IDescribable
                {
                    string Name { get; }

                    string Describe() => $"A {Name}.";
                }

                class Sword : IDescribable
                {
                    public string Name => "sword";
                }

                class Shield : IDescribable
                {
                    public string Name => "shield";

                    public string Describe() => "A battered shield.";
                }
                """,
                "What does this print?",
                ["A sword. then A battered shield.", "A sword. then A shield.", "A battered shield. twice", "An error, because Shield breaks the interface"],
                0,
                "Sword uses the default, which builds the text from Name. Shield writes its own Describe, so its version runs instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Write it once",
                Prompt = "`Wolf` and `Skeleton` don't implement `IsDefeated`, so the compiler reports **CS0535** for each of them. Rather than writing the same method twice, give `IsDefeated` a default body in the interface: a foe is defeated when its `Health` is 0 or less. The program should print `True`, then `False`.",
                StarterCode = """
                    IHasHealth[] foes = [new Wolf(0), new Skeleton(15)];
                    foreach (IHasHealth foe in foes)
                    {
                        Console.WriteLine(foe.IsDefeated());
                    }

                    interface IHasHealth
                    {
                        int Health { get; }

                        bool IsDefeated();
                    }

                    class Wolf(int health) : IHasHealth
                    {
                        public int Health { get; } = health;
                    }

                    class Skeleton(int health) : IHasHealth
                    {
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                MustNotContain = ["public bool IsDefeated"],
                Hint = "Replace the ; after bool IsDefeated() with => and the condition. The interface can use its own Health property.",
                Solution = """
                    IHasHealth[] foes = [new Wolf(0), new Skeleton(15)];
                    foreach (IHasHealth foe in foes)
                    {
                        Console.WriteLine(foe.IsDefeated());
                    }

                    interface IHasHealth
                    {
                        int Health { get; }

                        bool IsDefeated() => Health <= 0;
                    }

                    class Wolf(int health) : IHasHealth
                    {
                        public int Health { get; } = health;
                    }

                    class Skeleton(int health) : IHasHealth
                    {
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask the interface",
                Prompt = "The compiler says **CS1061: 'Torch' does not contain a definition for 'Describe'**. A class doesn't inherit its interfaces' defaults. Change the type of the `torch` variable so the program prints `A torch: 3 hours of light.`",
                StarterCode = """
                    Torch torch = new Torch();
                    Console.WriteLine(torch.Describe());

                    interface IItem
                    {
                        string Name { get; }
                        string Detail { get; }

                        string Describe() => $"A {Name}: {Detail}.";
                    }

                    class Torch : IItem
                    {
                        public string Name => "torch";
                        public string Detail => "3 hours of light";
                    }
                    """,
                ExpectedOutput = "A torch: 3 hours of light.",
                MustContain = ["IItem torch"],
                Hint = "Which type has a Describe member? Declare the variable with that type. The object stays a Torch.",
                Solution = """
                    IItem torch = new Torch();
                    Console.WriteLine(torch.Describe());

                    interface IItem
                    {
                        string Name { get; }
                        string Detail { get; }

                        string Describe() => $"A {Name}: {Detail}.";
                    }

                    class Torch : IItem
                    {
                        public string Name => "torch";
                        public string Detail => "3 hours of light";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A reward for every quest",
                Prompt = """
                    The quest board wants to show rewards, but `IQuestGiver` has no `Reward`, so `giver.Reward` is **CS1061**. Add `int Reward => 10;` to the interface as a default. Don't change the classes: the farmer gets the default, and the mayor's own `Reward` takes over. It should print:

                    ```
                    Clear the rats from my barn. Reward: 10 gold.
                    Find the stolen town seal. Reward: 50 gold.
                    ```
                    """,
                StarterCode = """
                    IQuestGiver[] board = [new Farmer(), new Mayor()];
                    foreach (IQuestGiver giver in board)
                    {
                        Console.WriteLine($"{giver.Quest()} Reward: {giver.Reward} gold.");
                    }

                    interface IQuestGiver
                    {
                        string Quest();
                    }

                    class Farmer : IQuestGiver
                    {
                        public string Quest() => "Clear the rats from my barn.";
                    }

                    class Mayor : IQuestGiver
                    {
                        public string Quest() => "Find the stolen town seal.";

                        public int Reward => 50;
                    }
                    """,
                ExpectedOutput = "Clear the rats from my barn. Reward: 10 gold.\nFind the stolen town seal. Reward: 50 gold.",
                MustContain = ["int Reward => 10;"],
                MustNotContain = ["public int Reward => 10"],
                Hint = "Add one line inside the interface, under Quest. Mayor's public Reward already matches it, so it implements the new member.",
                Solution = """
                    IQuestGiver[] board = [new Farmer(), new Mayor()];
                    foreach (IQuestGiver giver in board)
                    {
                        Console.WriteLine($"{giver.Quest()} Reward: {giver.Reward} gold.");
                    }

                    interface IQuestGiver
                    {
                        string Quest();

                        int Reward => 10;
                    }

                    class Farmer : IQuestGiver
                    {
                        public string Quest() => "Clear the rats from my barn.";
                    }

                    class Mayor : IQuestGiver
                    {
                        public string Quest() => "Find the stolen town seal.";

                        public int Reward => 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Bram has his own way",
                Prompt = "Bram doesn't do cheering. Give `Bram` his own public `Cheer` method that returns `Bram bangs his shield twice.`, so the program prints `Ilsa cheers you on.` and then `Bram bangs his shield twice.` Leave the interface's default alone.",
                StarterCode = """
                    ICompanion[] party = [new Ilsa(), new Bram()];
                    foreach (ICompanion companion in party)
                    {
                        Console.WriteLine(companion.Cheer());
                    }

                    interface ICompanion
                    {
                        string Name { get; }

                        string Cheer() => $"{Name} cheers you on.";
                    }

                    class Ilsa : ICompanion
                    {
                        public string Name => "Ilsa";
                    }

                    class Bram : ICompanion
                    {
                        public string Name => "Bram";
                    }
                    """,
                ExpectedOutput = "Ilsa cheers you on.\nBram bangs his shield twice.",
                MustContain = ["public string Cheer()"],
                Hint = "A public method in Bram with the same name, parameters and return type as the interface's Cheer replaces the default for Bram only.",
                Solution = """
                    ICompanion[] party = [new Ilsa(), new Bram()];
                    foreach (ICompanion companion in party)
                    {
                        Console.WriteLine(companion.Cheer());
                    }

                    interface ICompanion
                    {
                        string Name { get; }

                        string Cheer() => $"{Name} cheers you on.";
                    }

                    class Ilsa : ICompanion
                    {
                        public string Name => "Ilsa";
                    }

                    class Bram : ICompanion
                    {
                        public string Name => "Bram";

                        public string Cheer() => "Bram bangs his shield twice.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A private helper",
                Prompt = """
                    Add a default `BuyBack(string item, int price)` method to `IMerchant`: merchants buy items back for a quarter of the price. Both methods should use the same wording, so move it into a private helper, `Deal(string verb, string item, int gold)`, and have `Offer` and `BuyBack` both call it. It should print:

                    ```
                    Hilde sells the iron sword for 40 gold.
                    Hilde buys the iron sword for 10 gold.
                    ```
                    """,
                StarterCode = """
                    IMerchant smith = new Blacksmith();
                    Console.WriteLine(smith.Offer("iron sword", 40));
                    Console.WriteLine(smith.BuyBack("iron sword", 40));

                    interface IMerchant
                    {
                        string Name { get; }

                        string Offer(string item, int price) => $"{Name} sells the {item} for {price} gold.";

                        // Add BuyBack and a private Deal helper here.
                    }

                    class Blacksmith : IMerchant
                    {
                        public string Name => "Hilde";
                    }
                    """,
                ExpectedOutput = "Hilde sells the iron sword for 40 gold.\nHilde buys the iron sword for 10 gold.",
                MustContain = ["private string Deal(string verb, string item, int gold)"],
                Hint = "Deal builds the whole sentence from its three parameters and Name. Offer passes \"sells\" and the price; BuyBack passes \"buys\" and price / 4.",
                Solution = """
                    IMerchant smith = new Blacksmith();
                    Console.WriteLine(smith.Offer("iron sword", 40));
                    Console.WriteLine(smith.BuyBack("iron sword", 40));

                    interface IMerchant
                    {
                        string Name { get; }

                        string Offer(string item, int price) => Deal("sells", item, price);

                        string BuyBack(string item, int price) => Deal("buys", item, price / 4);

                        private string Deal(string verb, string item, int gold) => $"{Name} {verb} the {item} for {gold} gold.";
                    }

                    class Blacksmith : IMerchant
                    {
                        public string Name => "Hilde";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Health from level",
                Prompt = "A hero's maximum health is `BaseHealth`, plus `HealthPerLevel` for every level. Add a default `MaxHealth` property to `IHasLevel` that works it out from the two constants, so the program prints `Level 1: 90 health` and `Level 5: 146 health`.",
                StarterCode = """
                    IHasLevel[] rangers = [new Ranger(1), new Ranger(5)];
                    foreach (IHasLevel ranger in rangers)
                    {
                        Console.WriteLine($"Level {ranger.Level}: {ranger.MaxHealth} health");
                    }

                    interface IHasLevel
                    {
                        const int BaseHealth = 76;
                        const int HealthPerLevel = 14;

                        int Level { get; }

                        // Add a default MaxHealth here.
                    }

                    class Ranger(int level) : IHasLevel
                    {
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Level 1: 90 health\nLevel 5: 146 health",
                MustContain = ["int MaxHealth =>", "HealthPerLevel"],
                MustNotContain = ["90", "146"],
                Hint = "An expression-bodied property: int MaxHealth => followed by the sum. Inside the interface, the constants and Level can be used by their plain names.",
                Solution = """
                    IHasLevel[] rangers = [new Ranger(1), new Ranger(5)];
                    foreach (IHasLevel ranger in rangers)
                    {
                        Console.WriteLine($"Level {ranger.Level}: {ranger.MaxHealth} health");
                    }

                    interface IHasLevel
                    {
                        const int BaseHealth = 76;
                        const int HealthPerLevel = 14;

                        int Level { get; }

                        int MaxHealth => BaseHealth + Level * HealthPerLevel;
                    }

                    class Ranger(int level) : IHasLevel
                    {
                        public int Level { get; } = level;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Greeting from inside",
                Prompt = "`Report` fails with **CS0103: The name 'Greet' does not exist in the current context**, because the class doesn't inherit the interface's default. Call it through the interface instead, so the program prints `The gate guard nods at you. The road north is closed.`",
                StarterCode = """
                    var guard = new Guard();
                    Console.WriteLine(guard.Report());

                    interface IGreeter
                    {
                        string Name { get; }

                        string Greet() => $"{Name} nods at you.";
                    }

                    class Guard : IGreeter
                    {
                        public string Name => "The gate guard";

                        public string Report() => Greet() + " The road north is closed.";
                    }
                    """,
                ExpectedOutput = "The gate guard nods at you. The road north is closed.",
                MustContain = ["((IGreeter)this)"],
                Hint = "Cast this to the interface, wrapped in brackets, then call Greet on the result. Lesson 2.8.4 did the same for explicit members.",
                Solution = """
                    var guard = new Guard();
                    Console.WriteLine(guard.Report());

                    interface IGreeter
                    {
                        string Name { get; }

                        string Greet() => $"{Name} nods at you.";
                    }

                    class Guard : IGreeter
                    {
                        public string Name => "The gate guard";

                        public string Report() => ((IGreeter)this).Greet() + " The road north is closed.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "How's it holding up?",
                Prompt = """
                    Give `IHasHealth` two defaults, so every foe can report how it's doing:

                    - `Percent`: a property holding health as a whole-number percentage of `MaxHealth` (`Health * 100 / MaxHealth`).
                    - `Condition()`: a method that returns `unhurt` at 100, `wounded` at 50 or more, `badly hurt` above 0, and `down` otherwise.

                    Bosses give nothing away, so give `Boss` its own `Condition()` that returns `watches you coldly`. The program should print:

                    ```
                    Wolf: 100% unhurt
                    Wolf: 62% wounded
                    Wolf: 10% badly hurt
                    Wolf: 0% down
                    Ashmaw: 75% watches you coldly
                    ```
                    """,
                StarterCode = """
                    IHasHealth[] foes = [new Wolf(40), new Wolf(25), new Wolf(4), new Wolf(0), new Boss(300)];
                    foreach (IHasHealth foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Percent}% {foe.Condition()}");
                    }

                    interface IHasHealth
                    {
                        string Name { get; }
                        int Health { get; }
                        int MaxHealth { get; }

                        // Add Percent and Condition here.
                    }

                    class Wolf(int health) : IHasHealth
                    {
                        public string Name => "Wolf";
                        public int Health { get; } = health;
                        public int MaxHealth => 40;
                    }

                    class Boss(int health) : IHasHealth
                    {
                        public string Name => "Ashmaw";
                        public int Health { get; } = health;
                        public int MaxHealth => 400;
                    }
                    """,
                ExpectedOutput = "Wolf: 100% unhurt\nWolf: 62% wounded\nWolf: 10% badly hurt\nWolf: 0% down\nAshmaw: 75% watches you coldly",
                MustContain = ["int Percent =>", "string Condition()"],
                MustNotContain = ["62"],
                Hint = "Percent is one line: int Percent => Health * 100 / MaxHealth;. Condition needs a block body with if statements that check Percent from the top down. The boss's version is a public method in the Boss class.",
                Solution = """
                    IHasHealth[] foes = [new Wolf(40), new Wolf(25), new Wolf(4), new Wolf(0), new Boss(300)];
                    foreach (IHasHealth foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Percent}% {foe.Condition()}");
                    }

                    interface IHasHealth
                    {
                        string Name { get; }
                        int Health { get; }
                        int MaxHealth { get; }

                        int Percent => Health * 100 / MaxHealth;

                        string Condition()
                        {
                            if (Percent == 100)
                            {
                                return "unhurt";
                            }

                            if (Percent >= 50)
                            {
                                return "wounded";
                            }

                            return Percent > 0 ? "badly hurt" : "down";
                        }
                    }

                    class Wolf(int health) : IHasHealth
                    {
                        public string Name => "Wolf";
                        public int Health { get; } = health;
                        public int MaxHealth => 40;
                    }

                    class Boss(int health) : IHasHealth
                    {
                        public string Name => "Ashmaw";
                        public int Health { get; } = health;
                        public int MaxHealth => 400;

                        public string Condition() => "watches you coldly";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.5.d1",
                Prompt = "This should print `It holds 30 gold.` The compiler says **CS1061: 'Chest' does not contain a definition for 'Describe'**. The chest is an `ILootable`, and `Describe` has a default, so why can't the program call it?",
                BrokenCode = """
                    var chest = new Chest();
                    Console.WriteLine(chest.Describe());

                    interface ILootable
                    {
                        int Gold { get; }

                        string Describe() => $"It holds {Gold} gold.";
                    }

                    class Chest : ILootable
                    {
                        public int Gold => 30;
                    }
                    """,
                ExpectedOutput = "It holds 30 gold.",
                Hint = "var makes chest a Chest, and classes don't inherit defaults. Give the variable the interface's type instead.",
                Solution = """
                    ILootable chest = new Chest();
                    Console.WriteLine(chest.Describe());

                    interface ILootable
                    {
                        int Gold { get; }

                        string Describe() => $"It holds {Gold} gold.";
                    }

                    class Chest : ILootable
                    {
                        public int Gold => 30;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.5.d2",
                Prompt = "This should print `Mana: 100`. The compiler says **CS0525: Interfaces cannot contain instance fields**. An interface can't store anything for each object, even now that it can have method bodies.",
                BrokenCode = """
                    IHasMana caster = new Mage();
                    Console.WriteLine(caster.Status());

                    interface IHasMana
                    {
                        int mana = 100;

                        string Status() => $"Mana: {mana}";
                    }

                    class Mage : IHasMana
                    {
                    }
                    """,
                ExpectedOutput = "Mana: 100",
                Hint = "Turn the field into a property with no body, int Mana { get; }, use it in Status, and let Mage supply the value with a public property.",
                Solution = """
                    IHasMana caster = new Mage();
                    Console.WriteLine(caster.Status());

                    interface IHasMana
                    {
                        int Mana { get; }

                        string Status() => $"Mana: {Mana}";
                    }

                    class Mage : IHasMana
                    {
                        public int Mana => 100;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Since C# 8, what can an interface member have?",
                null,
                ["A body, used as a default when a class doesn't write its own", "A field holding a value for each object", "An instance constructor", "A base class"],
                0,
                "That body is a default implementation. Interfaces still can't hold instance fields or instance constructors."),
            new QuizQuestion(
                "A class implements an interface with a default `Describe()` and doesn't write its own. How can you call `Describe`?",
                null,
                ["Through a variable of the interface's type", "Through a variable of the class's type", "Only from inside the class, as Describe()", "You can't until the class implements it"],
                0,
                "Defaults belong to the interface, not the class. A class-typed variable gives CS1061, and a plain Describe() inside the class gives CS0103."),
            new QuizQuestion(
                "A class writes a public member that matches a default member. Which one runs when you call it through the interface?",
                null,
                ["The class's own member", "The interface's default", "Both, default first", "Neither: it's an error to have both"],
                0,
                "The default is only a fallback for classes that have nothing of their own."),
            new QuizQuestion(
                "Why were default interface methods added to C#?",
                null,
                ["So an interface can gain members without breaking the classes that already implement it", "So interfaces can store data for each object", "To replace abstract classes", "So a class can derive from several classes"],
                0,
                "Adding a member with a body doesn't force anyone to change. Adding one without a body breaks every implementer with CS0535."),
            new QuizQuestion(
                "Which of these can an interface NOT contain?",
                null,
                ["An instance field", "A static method", "A private method with a body", "A property with a default body"],
                0,
                "Instance fields would be state, and interfaces have none. That's CS0525. The other three are all allowed since C# 8."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.5.c1", "What is a default interface method?", "An interface member with a body (C# 8 and later). Classes that don't write their own version use it."),
            new RecapCard("2.8.5.c2", "How do you call a default member?", "Through a variable of the interface's type. The class doesn't inherit it, so classVariable.Member() is CS1061."),
            new RecapCard("2.8.5.c3", "Default or the class's own member: which wins?", "The class's own public member. The default is only a fallback."),
            new RecapCard("2.8.5.c4", "What can interfaces hold besides members without bodies?", "Default bodies, static members, constants and private helper methods. Never instance fields (CS0525)."),
        ],
    };

    private static LessonContent StaticAbstractMembers() => new()
    {
        LessonId = "2.8.6",
        Concept = """
            Every interface member so far has been about **objects**: you need a wolf before you can ask for its health. Some questions are about a **type** instead. What family do wolves belong to? What's a skeleton's base health? How do you make a new one? The answer is the same for every wolf, so it belongs to the `Wolf` class itself, as a **static** member (unit 2.5).

            Since C# 11, an interface can demand static members too. Mark them `static abstract`:

            ```
            interface IMonsterKind
            {
                static abstract string Family { get; }
                static abstract int BaseHealth { get; }
            }

            class Wolf : IMonsterKind
            {
                public static string Family => "Beast";
                public static int BaseHealth => 40;
            }
            ```

            The class usually implements each one with a `public static` member. Leave one out and you get **CS0535**, just as with instance members.

            **An everyday picture.** A bestiary. You don't need to meet a wolf to look up "Wolf: beast, 40 health". The entry describes the kind of creature, not any one animal.

            **A first look at generics.** How do you use these members without naming `Wolf`? Not through the interface: `IMonsterKind.Family` has no answer, because the interface isn't any particular monster. That's error **CS8926**. Instead, you write a method that works for *some* type, called `T`, and promise that `T` implements the interface:

            ```
            static string Describe<T>() where T : IMonsterKind =>
                $"{T.Family}, {T.BaseHealth} health";
            ```

            - `<T>` makes `T` a **type parameter**: a stand-in for a type, which the caller chooses.
            - `where T : IMonsterKind` is a **constraint**: only types that implement `IMonsterKind` are allowed.
            - `T.Family` asks that type for its static member.

            You call it by naming the type in angle brackets: `Describe<Wolf>()`. Unit 2.14 teaches generics properly; this one pattern is all you need for now. When you know the class, `Wolf.Family` works too.

            **Defaults with static virtual.** Write `static virtual` with a body to give a default, such as `static virtual string Rank => "Normal";`. A type that writes its own `public static string Rank` replaces it. The others get the default through `T`.

            **Factories.** A static abstract method can make objects: `static abstract IMonster Create(int level);`. Then `T.Create(3)` builds a level 3 monster of whichever type `T` is, without the calling code naming any class.

            **Plain static members are different.** A static method with a body and no `abstract` or `virtual`, like `IGreeter.Farewell()` in lesson 2.8.5, belongs to the interface itself, and you call it on the interface.

            **Where you'll meet this.** .NET uses static abstract members for **generic math**. `int`, `double` and the other number types implement interfaces such as `INumber<T>`, which demand operators like `+`, so one method can add any kind of number. Lesson 2.14.9 shows how.

            **The errors to know:**

            - **CS8926**: A static virtual or abstract interface member can be accessed only on a type parameter. Use `T.Member` in a generic method, or name the class.
            - **CS0535**: the class is missing one of the static members. Add it as `public static`.
            """,
        UnderTheHood = """
            **Why it took until C# 11.** An ordinary interface call starts from an object: the runtime looks at the object's class to find the method. A static member has no object, so there was nothing to look at. .NET 7 taught the runtime to find static members through interfaces, and C# 11 added the syntax. That's why static abstract members need .NET 7 or later.

            **What `T.Family` compiles to.** In the compiled IL, the call names `IMonsterKind`'s `Family` getter and carries a `constrained.` prefix that names `T`. When the method runs, `T` is a real type such as `Wolf`, so the runtime calls `Wolf`'s getter. No object is created or needed at any point.

            **Why the interface can't answer.** `IMonsterKind.Family` would have to pick one implementation, and there's nothing to pick it with. For the same reason, when an interface has static abstract members, you can't use the interface itself as `T`: `Describe<IMonsterKind>()` is rejected, because `T` must be a type that really has the members.

            **Statics aren't inherited from the interface.** Just like instance defaults, a `static virtual` default stays in the interface. Through `T` you get it; through the class name you don't. `Wolf.Rank` only compiles if `Wolf` wrote its own `Rank`.

            **The self type.** In this lesson, `Create` returns an `IMonster`, so the caller doesn't know it got a `Wolf`. .NET's own interfaces solve that by taking the implementing type as a type parameter: `int` implements `INumber<int>`, so its members can return an `int`. Unit 2.14 explains how that works.

            **Operators too.** An interface can declare static abstract operators, such as `+`. That's how generic math lets one method add `int`s, `double`s or `decimal`s: `T` promises a `+`, and each number type supplies its own.
            """,
        Examples =
        [
            new WorkedExample(
                "A bestiary entry for each type",
                """
                Console.WriteLine(Describe<Wolf>());
                Console.WriteLine(Describe<Skeleton>());

                static string Describe<T>() where T : IMonsterKind =>
                    $"{T.Name} ({T.Family}): {T.BaseHealth} health";

                interface IMonsterKind
                {
                    static abstract string Name { get; }
                    static abstract string Family { get; }
                    static abstract int BaseHealth { get; }
                }

                class Wolf : IMonsterKind
                {
                    public static string Name => "Wolf";
                    public static string Family => "Beast";
                    public static int BaseHealth => 40;
                }

                class Skeleton : IMonsterKind
                {
                    public static string Name => "Skeleton";
                    public static string Family => "Undead";
                    public static int BaseHealth => 55;
                }
                """,
                """
                This prints `Wolf (Beast): 40 health` and `Skeleton (Undead): 55 health`. Not a single wolf or skeleton object is ever created.

                - `IMonsterKind` asks every kind of monster for three static properties.
                - `Wolf` and `Skeleton` implement them with `public static` members.
                - `Describe<T>` is a generic local function. The `where` clause promises that `T` implements `IMonsterKind`, and that promise is what makes `T.Name` legal.
                - `Describe<Wolf>()` runs the method with `T` standing for `Wolf`, so `T.Family` is `Wolf.Family`.

                Try adding `Console.WriteLine(IMonsterKind.Family);` as the first line and read the CS8926 error.
                """),
            new WorkedExample(
                "A factory in the interface",
                """
                IMonster first = Spawn<Wolf>(2);
                IMonster second = Spawn<Skeleton>(3);
                Console.WriteLine(first.Describe());
                Console.WriteLine(second.Describe());

                static IMonster Spawn<T>(int level) where T : ISpawnable => T.Create(level);

                interface IMonster
                {
                    string Describe();
                }

                interface ISpawnable
                {
                    static abstract IMonster Create(int level);
                }

                class Wolf : IMonster, ISpawnable
                {
                    public required int Level { get; init; }

                    public static IMonster Create(int level) => new Wolf { Level = level };

                    public string Describe() => $"A level {Level} wolf snarls.";
                }

                class Skeleton : IMonster, ISpawnable
                {
                    public required int Level { get; init; }

                    public static IMonster Create(int level) => new Skeleton { Level = level };

                    public string Describe() => $"A level {Level} skeleton rattles.";
                }
                """,
                """
                This prints `A level 2 wolf snarls.` and `A level 3 skeleton rattles.`

                - The two interfaces have different jobs. `IMonster` is about objects: each monster can describe itself. `ISpawnable` is about types: how to make one.
                - `Create` is static because you need it *before* you have a monster to call it on.
                - `Spawn<T>` calls `T.Create(level)`. It can build any spawnable monster without naming a single class, which is exactly what a spawn table needs.

                Try writing a third monster class that implements both interfaces, and spawn one. `Spawn` doesn't change at all.
                """),
            new WorkedExample(
                "A static default with static virtual",
                """
                Console.WriteLine(Entry<Wolf>());
                Console.WriteLine(Entry<AlphaWolf>());

                static string Entry<T>() where T : IMonsterKind => $"{T.Name}: {T.Rank}";

                interface IMonsterKind
                {
                    static abstract string Name { get; }
                    static virtual string Rank => "Normal";
                }

                class Wolf : IMonsterKind
                {
                    public static string Name => "Wolf";
                }

                class AlphaWolf : IMonsterKind
                {
                    public static string Name => "Alpha wolf";
                    public static string Rank => "Elite";
                }
                """,
                """
                This prints `Wolf: Normal` and `Alpha wolf: Elite`.

                - `Name` is static abstract, so every kind of monster must write it.
                - `Rank` is static virtual with a body, so it's optional. `Wolf` doesn't write one, so `T.Rank` gives the default.
                - `AlphaWolf` writes its own `public static string Rank`, which replaces the default.

                Try adding `Console.WriteLine(Wolf.Rank);`. It doesn't compile: the default stays in the interface and is only reached through `T`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(IMonsterKind.Family);

                interface IMonsterKind
                {
                    static abstract string Family { get; }
                }

                class Wolf : IMonsterKind
                {
                    public static string Family => "Beast";
                }
                """,
                "What happens?",
                ["Error CS8926: the interface itself has no Family to give", "It prints Beast", "It prints nothing", "Error CS0144: you can't create an interface"],
                0,
                "Family is static abstract, so only the types that implement IMonsterKind have it. The interface can't choose one of them. Use T.Family in a generic method, or Wolf.Family."),
            new PredictQuestion(
                """
                Console.WriteLine(Hoard<Rat>());
                Console.WriteLine(Hoard<Dragon>());

                static int Hoard<T>() where T : IHasHoard => T.Gold;

                interface IHasHoard
                {
                    static virtual int Gold => 0;
                }

                class Rat : IHasHoard
                {
                }

                class Dragon : IHasHoard
                {
                    public static int Gold => 500;
                }
                """,
                "What does this print?",
                ["0, then 500", "500, then 500", "0, then 0", "Error CS0535: Rat doesn't implement Gold"],
                0,
                "Gold is static virtual, so it has a default. Rat doesn't write its own, so T.Gold gives 0. Dragon's own public static Gold replaces the default."),
            new PredictQuestion(
                """
                Console.WriteLine(Wolf.Family);

                interface IMonsterKind
                {
                    static abstract string Family { get; }
                }

                class Wolf : IMonsterKind
                {
                    public static string Family => "Beast";
                }
                """,
                "What does this print?",
                ["Beast", "Error CS8926", "An error, because interfaces can't have static members", "Nothing"],
                0,
                "Wolf.Family is an ordinary static property of the Wolf class. Naming the class is always fine. Only the interface itself can't answer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill in the bestiary",
                Prompt = "`Skeleton` claims to be an `IMonsterKind` but has none of its members, so the compiler reports **CS0535**. Give it a static `Name` of `Skeleton` and a static `Family` of `Undead`, so the program prints `Wolf: Beast` and `Skeleton: Undead`.",
                StarterCode = """
                    Console.WriteLine(Entry<Wolf>());
                    Console.WriteLine(Entry<Skeleton>());

                    static string Entry<T>() where T : IMonsterKind => $"{T.Name}: {T.Family}";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }

                    class Skeleton : IMonsterKind
                    {
                        // Add Name and Family here.
                    }
                    """,
                ExpectedOutput = "Wolf: Beast\nSkeleton: Undead",
                Hint = "Copy the shape of Wolf's two lines: public static, the type, the name and => with the value.",
                Solution = """
                    Console.WriteLine(Entry<Wolf>());
                    Console.WriteLine(Entry<Skeleton>());

                    static string Entry<T>() where T : IMonsterKind => $"{T.Name}: {T.Family}";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }

                    class Skeleton : IMonsterKind
                    {
                        public static string Name => "Skeleton";
                        public static string Family => "Undead";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "About the kind, not the one",
                Prompt = "`Wraith` doesn't compile: its `Name` and `BaseHealth` are instance properties, but the interface asks for static ones, which describe the kind of monster rather than one wraith. Fix the class so the program prints `Wraith: 70 health`.",
                StarterCode = """
                    Console.WriteLine(Entry<Wraith>());

                    static string Entry<T>() where T : IMonsterKind => $"{T.Name}: {T.BaseHealth} health";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract int BaseHealth { get; }
                    }

                    class Wraith : IMonsterKind
                    {
                        public string Name => "Wraith";
                        public int BaseHealth => 70;
                    }
                    """,
                ExpectedOutput = "Wraith: 70 health",
                MustContain = ["public static string Name", "public static int BaseHealth"],
                Hint = "One word is missing from each property, between public and the type.",
                Solution = """
                    Console.WriteLine(Entry<Wraith>());

                    static string Entry<T>() where T : IMonsterKind => $"{T.Name}: {T.BaseHealth} health";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract int BaseHealth { get; }
                    }

                    class Wraith : IMonsterKind
                    {
                        public static string Name => "Wraith";
                        public static int BaseHealth => 70;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask T, not the interface",
                Prompt = "The compiler says **CS8926: A static virtual or abstract interface member can be accessed only on a type parameter**. Ask `T` instead of the interface, so the program prints `Beast` and then `Undead`.",
                StarterCode = """
                    Console.WriteLine(FamilyOf<Wolf>());
                    Console.WriteLine(FamilyOf<Ghoul>());

                    static string FamilyOf<T>() where T : IMonsterKind => IMonsterKind.Family;

                    interface IMonsterKind
                    {
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Family => "Beast";
                    }

                    class Ghoul : IMonsterKind
                    {
                        public static string Family => "Undead";
                    }
                    """,
                ExpectedOutput = "Beast\nUndead",
                MustContain = ["T.Family"],
                Hint = "Inside FamilyOf, T stands for whichever type the caller named. That type has a Family; the interface doesn't.",
                Solution = """
                    Console.WriteLine(FamilyOf<Wolf>());
                    Console.WriteLine(FamilyOf<Ghoul>());

                    static string FamilyOf<T>() where T : IMonsterKind => T.Family;

                    interface IMonsterKind
                    {
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Family => "Beast";
                    }

                    class Ghoul : IMonsterKind
                    {
                        public static string Family => "Undead";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Write the generic method",
                Prompt = "Write a local function `Card<T>()` that only accepts types implementing `IMonsterKind` and returns the monster's name followed by its family in brackets. The program should print `Wolf (Beast)` and `Bog troll (Giant)`.",
                StarterCode = """
                    Console.WriteLine(Card<Wolf>());
                    Console.WriteLine(Card<BogTroll>());

                    // Write Card<T>() here.

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }

                    class BogTroll : IMonsterKind
                    {
                        public static string Name => "Bog troll";
                        public static string Family => "Giant";
                    }
                    """,
                ExpectedOutput = "Wolf (Beast)\nBog troll (Giant)",
                MustContain = ["where T : IMonsterKind"],
                MustNotContain = ["(Beast)", "(Giant)"],
                Hint = "Follow the pattern: static string Card<T>() where T : IMonsterKind => and then an interpolated string that uses T.Name and T.Family.",
                Solution = """
                    Console.WriteLine(Card<Wolf>());
                    Console.WriteLine(Card<BogTroll>());

                    static string Card<T>() where T : IMonsterKind => $"{T.Name} ({T.Family})";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }

                    class BogTroll : IMonsterKind
                    {
                        public static string Name => "Bog troll";
                        public static string Family => "Giant";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Common unless stated",
                Prompt = "Most items are common, so writing `Rarity` in every item class would be a chore. Add a `static virtual` `Rarity` property to `IItemKind` whose default is `Common`. The ring already has its own. The program should print `Bandage: Common` and `Moonsilver Ring: Rare`.",
                StarterCode = """
                    Console.WriteLine(Label<Bandage>());
                    Console.WriteLine(Label<MoonsilverRing>());

                    static string Label<T>() where T : IItemKind => $"{T.Name}: {T.Rarity}";

                    interface IItemKind
                    {
                        static abstract string Name { get; }

                        // Add Rarity here.
                    }

                    class Bandage : IItemKind
                    {
                        public static string Name => "Bandage";
                    }

                    class MoonsilverRing : IItemKind
                    {
                        public static string Name => "Moonsilver Ring";
                        public static string Rarity => "Rare";
                    }
                    """,
                ExpectedOutput = "Bandage: Common\nMoonsilver Ring: Rare",
                MustContain = ["static virtual string Rarity"],
                Hint = "static virtual, then the type and name, then => and the default value, just like an expression-bodied property.",
                Solution = """
                    Console.WriteLine(Label<Bandage>());
                    Console.WriteLine(Label<MoonsilverRing>());

                    static string Label<T>() where T : IItemKind => $"{T.Name}: {T.Rarity}";

                    interface IItemKind
                    {
                        static abstract string Name { get; }
                        static virtual string Rarity => "Common";
                    }

                    class Bandage : IItemKind
                    {
                        public static string Name => "Bandage";
                    }

                    class MoonsilverRing : IItemKind
                    {
                        public static string Name => "Moonsilver Ring";
                        public static string Rarity => "Rare";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Skeletons need a factory",
                Prompt = "`Skeleton` doesn't implement `ISpawnable.Create`, so the compiler reports **CS0535**. Add a public static `Create(int level)` method that returns a new skeleton of that level, so the program prints `A level 2 wolf snarls.` and `A level 4 skeleton rattles.`",
                StarterCode = """
                    IMonster[] wave = [Spawn<Wolf>(2), Spawn<Skeleton>(4)];
                    foreach (IMonster monster in wave)
                    {
                        Console.WriteLine(monster.Describe());
                    }

                    static IMonster Spawn<T>(int level) where T : ISpawnable => T.Create(level);

                    interface IMonster
                    {
                        string Describe();
                    }

                    interface ISpawnable
                    {
                        static abstract IMonster Create(int level);
                    }

                    class Wolf : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        public static IMonster Create(int level) => new Wolf { Level = level };

                        public string Describe() => $"A level {Level} wolf snarls.";
                    }

                    class Skeleton : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        // Add Create here.

                        public string Describe() => $"A level {Level} skeleton rattles.";
                    }
                    """,
                ExpectedOutput = "A level 2 wolf snarls.\nA level 4 skeleton rattles.",
                MustContain = ["public static IMonster Create(int level)"],
                Hint = "Wolf already has one. Skeleton's makes a new Skeleton with an object initializer that sets Level.",
                Solution = """
                    IMonster[] wave = [Spawn<Wolf>(2), Spawn<Skeleton>(4)];
                    foreach (IMonster monster in wave)
                    {
                        Console.WriteLine(monster.Describe());
                    }

                    static IMonster Spawn<T>(int level) where T : ISpawnable => T.Create(level);

                    interface IMonster
                    {
                        string Describe();
                    }

                    interface ISpawnable
                    {
                        static abstract IMonster Create(int level);
                    }

                    class Wolf : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        public static IMonster Create(int level) => new Wolf { Level = level };

                        public string Describe() => $"A level {Level} wolf snarls.";
                    }

                    class Skeleton : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        public static IMonster Create(int level) => new Skeleton { Level = level };

                        public string Describe() => $"A level {Level} skeleton rattles.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A pack with a leader",
                Prompt = """
                    Write a local function `Pack<T>(int size, int level)` that only accepts types implementing `ISpawnable`, and returns an `IMonster[]` holding `size` monsters made with `T.Create`. The first is `level`, and each one after it is a level higher. The program should print:

                    ```
                    1: A level 2 wolf snarls.
                    2: A level 3 wolf snarls.
                    3: A level 4 wolf snarls.
                    ```
                    """,
                StarterCode = """
                    IMonster[] pack = Pack<Wolf>(3, 2);
                    for (int i = 0; i < pack.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}: {pack[i].Describe()}");
                    }

                    // Write Pack<T> here.

                    interface IMonster
                    {
                        string Describe();
                    }

                    interface ISpawnable
                    {
                        static abstract IMonster Create(int level);
                    }

                    class Wolf : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        public static IMonster Create(int level) => new Wolf { Level = level };

                        public string Describe() => $"A level {Level} wolf snarls.";
                    }
                    """,
                ExpectedOutput = "1: A level 2 wolf snarls.\n2: A level 3 wolf snarls.\n3: A level 4 wolf snarls.",
                MustContain = ["where T : ISpawnable", "T.Create("],
                Hint = "Make a new IMonster[size] array, fill it in a for loop with T.Create(level + i), and return it.",
                Solution = """
                    IMonster[] pack = Pack<Wolf>(3, 2);
                    for (int i = 0; i < pack.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}: {pack[i].Describe()}");
                    }

                    static IMonster[] Pack<T>(int size, int level) where T : ISpawnable
                    {
                        var monsters = new IMonster[size];
                        for (int i = 0; i < size; i++)
                        {
                            monsters[i] = T.Create(level + i);
                        }

                        return monsters;
                    }

                    interface IMonster
                    {
                        string Describe();
                    }

                    interface ISpawnable
                    {
                        static abstract IMonster Create(int level);
                    }

                    class Wolf : IMonster, ISpawnable
                    {
                        public required int Level { get; init; }

                        public static IMonster Create(int level) => new Wolf { Level = level };

                        public string Describe() => $"A level {Level} wolf snarls.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Item budgets",
                Prompt = """
                    Every item has a stat **budget**: its level, times a rarity multiplier, times a weight for its slot. Weapons weigh 1.6, heads 1.0 and feet 0.8. Common items multiply by 1.0, uncommon by 1.35 and rare by 1.8. To keep to whole numbers, the classes store weights in tenths and rarity in percent, so the budget is `level * RarityPercent * SlotWeight / 1000`.

                    1. Write the `IItemKind` interface: static abstract `Name` (a `string`) and `SlotWeight` (an `int`), and a static virtual `RarityPercent` that is `100` unless a type says otherwise.
                    2. Write a local function `Budget<T>(int level)` that returns text like `Ashwood Staff: 43 to spend`.

                    At level 15, the program should print:

                    ```
                    Ashwood Staff: 43 to spend
                    Leather Cap: 15 to spend
                    Wanderer's Boots: 16 to spend
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Budget<AshwoodStaff>(15));
                    Console.WriteLine(Budget<LeatherCap>(15));
                    Console.WriteLine(Budget<WanderersBoots>(15));

                    // Write Budget<T> here.

                    // Write the IItemKind interface here.

                    class AshwoodStaff : IItemKind
                    {
                        public static string Name => "Ashwood Staff";
                        public static int SlotWeight => 16;
                        public static int RarityPercent => 180;
                    }

                    class LeatherCap : IItemKind
                    {
                        public static string Name => "Leather Cap";
                        public static int SlotWeight => 10;
                    }

                    class WanderersBoots : IItemKind
                    {
                        public static string Name => "Wanderer's Boots";
                        public static int SlotWeight => 8;
                        public static int RarityPercent => 135;
                    }
                    """,
                ExpectedOutput = "Ashwood Staff: 43 to spend\nLeather Cap: 15 to spend\nWanderer's Boots: 16 to spend",
                MustContain = ["static abstract string Name", "static abstract int SlotWeight", "static virtual int RarityPercent", "where T : IItemKind"],
                MustNotContain = ["43"],
                Hint = "The cap writes no RarityPercent, so it needs the static virtual default of 100. Budget multiplies level by T.RarityPercent and T.SlotWeight, then divides by 1000: all whole numbers, so the division rounds down.",
                Solution = """
                    Console.WriteLine(Budget<AshwoodStaff>(15));
                    Console.WriteLine(Budget<LeatherCap>(15));
                    Console.WriteLine(Budget<WanderersBoots>(15));

                    static string Budget<T>(int level) where T : IItemKind =>
                        $"{T.Name}: {level * T.RarityPercent * T.SlotWeight / 1000} to spend";

                    interface IItemKind
                    {
                        static abstract string Name { get; }
                        static abstract int SlotWeight { get; }
                        static virtual int RarityPercent => 100;
                    }

                    class AshwoodStaff : IItemKind
                    {
                        public static string Name => "Ashwood Staff";
                        public static int SlotWeight => 16;
                        public static int RarityPercent => 180;
                    }

                    class LeatherCap : IItemKind
                    {
                        public static string Name => "Leather Cap";
                        public static int SlotWeight => 10;
                    }

                    class WanderersBoots : IItemKind
                    {
                        public static string Name => "Wanderer's Boots";
                        public static int SlotWeight => 8;
                        public static int RarityPercent => 135;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.6.d1",
                Prompt = "This should print `Ghoul at level 3: 102 health`. The compiler says **CS8926: A static virtual or abstract interface member can be accessed only on a type parameter**.",
                BrokenCode = """
                    int health = Health<Ghoul>(3);
                    Console.WriteLine($"Ghoul at level 3: {health} health");

                    static int Health<T>(int level) where T : IMonsterKind => IMonsterKind.BaseHealth + level * 14;

                    interface IMonsterKind
                    {
                        static abstract int BaseHealth { get; }
                    }

                    class Ghoul : IMonsterKind
                    {
                        public static int BaseHealth => 60;
                    }
                    """,
                ExpectedOutput = "Ghoul at level 3: 102 health",
                Hint = "The interface can't say which BaseHealth it means. T can: inside Health, T is Ghoul.",
                Solution = """
                    int health = Health<Ghoul>(3);
                    Console.WriteLine($"Ghoul at level 3: {health} health");

                    static int Health<T>(int level) where T : IMonsterKind => T.BaseHealth + level * 14;

                    interface IMonsterKind
                    {
                        static abstract int BaseHealth { get; }
                    }

                    class Ghoul : IMonsterKind
                    {
                        public static int BaseHealth => 60;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.6.d2",
                Prompt = "This should print `Wolf (Beast)`, but the compiler won't look up `Name` or `Family` on `T`. As far as it knows, `T` could be any type at all, even `int`. Tell it what `T` must be.",
                BrokenCode = """
                    Console.WriteLine(Entry<Wolf>());

                    static string Entry<T>() => $"{T.Name} ({T.Family})";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }
                    """,
                ExpectedOutput = "Wolf (Beast)",
                Hint = "A constraint goes after the brackets and before the =>: where T : and the interface's name.",
                Solution = """
                    Console.WriteLine(Entry<Wolf>());

                    static string Entry<T>() where T : IMonsterKind => $"{T.Name} ({T.Family})";

                    interface IMonsterKind
                    {
                        static abstract string Name { get; }
                        static abstract string Family { get; }
                    }

                    class Wolf : IMonsterKind
                    {
                        public static string Name => "Wolf";
                        public static string Family => "Beast";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `static abstract` on an interface member promise?",
                null,
                ["Every implementing type has that member as a static member", "Every object has that member", "The interface writes the member itself", "The member can never be called"],
                0,
                "It's a promise about the type, not about objects. Each class implements it, usually with a public static member."),
            new QuizQuestion(
                "How can code use a static abstract member without naming a class?",
                null,
                ["Through a type parameter, like T.Family in a method with where T : IMonsterKind", "Through the interface: IMonsterKind.Family", "Through an object: wolf.Family", "With the base keyword"],
                0,
                "Using the interface itself is CS8926. A constrained type parameter stands for a real type, which has the member."),
            new QuizQuestion(
                "What does `where T : IMonsterKind` do?",
                null,
                ["Only allows types that implement IMonsterKind as T", "Turns T into a new interface", "Creates an IMonsterKind object called T", "Lets T be any type at all"],
                0,
                "It's a constraint. Because every allowed T implements IMonsterKind, the compiler lets you use T.Family."),
            new QuizQuestion(
                "How is `static virtual` different from `static abstract`?",
                null,
                ["static virtual has a default body that types may replace", "static virtual members belong to objects", "static virtual members can't be called through T", "There's no difference"],
                0,
                "static abstract has no body, so every type must write it. static virtual supplies a default for types that don't."),
            new QuizQuestion(
                "Which part of .NET is built on static abstract interface members?",
                null,
                ["Generic math, through interfaces like INumber<T>", "Default interface methods", "Explicit interface implementation", "Arrays"],
                0,
                "Number types such as int implement interfaces that demand static operators like +, so one generic method can work with any of them. Lesson 2.14.9 covers it."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.6.c1", "What is a static abstract interface member?", "A static member every implementing type must provide (C# 11), such as static abstract string Family { get; }. It describes the type, not an object."),
            new RecapCard("2.8.6.c2", "How do you call a static abstract member?", "On a constrained type parameter, as T.Family inside a method like Describe<T>() where T : IMonsterKind, or on the class itself: Wolf.Family."),
            new RecapCard("2.8.6.c3", "What does CS8926 mean?", "You used a static abstract or static virtual member through the interface itself. Use T.Member or the class's name."),
            new RecapCard("2.8.6.c4", "static abstract vs static virtual", "static abstract has no body, so every type writes it. static virtual has a default body that types may replace with their own public static member."),
        ],
    };

    private static LessonContent InterfacesVsAbstractClasses() => new()
    {
        LessonId = "2.8.7",
        Concept = """
            Abstract classes (unit 2.6) and interfaces look alike at first. Neither can be created with `new`, and both list members that other classes must provide. They solve different problems, though, and choosing well keeps a design easy to grow.

            **An abstract class is a half-built class.** It can hold fields, properties, constructors and finished methods, plus abstract members that each derived class must fill in. Derived classes inherit everything it has already built. A class can derive from **only one** class.

            **An interface is a promise.** It lists what a type can do, with no instance fields and no instance constructors. A class can implement **as many interfaces as it likes**, whatever class it derives from.

            **The one-line test: is-a or can-do?**

            - "A wolf **is an** enemy." Wolves, bandits and ghouls share a name, health and a way of taking damage. That's a family with shared state and code: an abstract class `Enemy`.
            - "A wolf **can be** looted." So can a chest, and so can a fallen hero's bag. They have nothing else in common. That's a capability that crosses families: an interface `ILootable`.

            **An everyday picture.** An abstract class is a half-built house: the walls are up and the pipes are in, and you finish the rooms. You can only build on one foundation. An interface is a licence, like a ferryman's papers. Anyone can earn one, whatever their background, and one person can hold several.

            **Side by side:**

            - **State:** an abstract class can store fields and run a constructor. An interface stores no instance state (**CS0525** if you try).
            - **Shared code:** an abstract class passes its finished methods to every derived class. An interface can only share default methods (lesson 2.8.5), which are reached through the interface.
            - **How many:** one base class, but any number of interfaces (**CS1721** for a second base class).
            - **Who can join:** only classes in that family can derive from an abstract class. Any class can implement an interface, and so can the structs you'll meet in unit 2.9, which can't derive from classes at all.
            - **Growing it later:** add an abstract member, and every derived class breaks until it fills it in. Add an interface member without a default body, and every implementing class breaks. A base-class method with a body, or a default interface method, breaks nobody.

            **Often the answer is both.** An abstract class can implement an interface. `abstract class Enemy : IDamageable` gives every enemy the shared health code and the capability, while a barrel can implement `IDamageable` on its own without pretending to be an enemy.

            **The errors to know:**

            - **CS0534**: a derived class didn't fill in an inherited abstract member. Add it, with `override`.
            - **CS0535**: a class didn't implement an interface member. Add it as a public member, without `override`.
            - **CS1721**: a class listed two base classes. Keep one, and turn the other into an interface.
            - **CS0144**: you tried to `new` an abstract class or an interface. Create a concrete class instead.
            - **CS0525**: you put an instance field in an interface. State belongs in a class.
            """,
        UnderTheHood = """
            In the compiled metadata, both are types marked **abstract**, and an interface carries an extra **interface** flag. The runtime refuses to create an object of either, and the compiler catches the attempt first, with CS0144 for both.

            **One base, many interfaces.** Every class has exactly one base type, forming a single chain up to `object`. Beside that chain, it keeps a list of the interfaces it implements. A chain can't split, which is why a second base class is CS1721, but the list can be as long as you like.

            **Why interfaces can't hold state.** When you create a `Wolf`, the runtime lays out its fields: `Enemy`'s first, then `Wolf`'s own. Each class in the chain has a constructor that sets up its own part. An interface has no part in that layout and no constructor to run, so there's nowhere for an instance field to live.

            **How calls find their method.** A call to a virtual or abstract member through an `Enemy` variable uses a numbered slot in a table the runtime builds for each class. `Enemy.Attack` has the same slot number in every derived class, so the call is a quick lookup. A call through an interface variable needs one more step, because each class lists its interfaces differently: the runtime finds which method this class uses for that interface member, and remembers the answer for next time. The difference is tiny. Choose by design, not speed.

            **Interfaces with bodies didn't erase the difference.** Default interface methods (lesson 2.8.5) let an interface share behaviour, but they still can't touch instance fields, and the class's own variable can't see them. Shared state and shared code that runs on that state still belong in a class.
            """,
        Examples =
        [
            new WorkedExample(
                "A family that shares state",
                """
                Enemy[] enemies = [new Wolf(), new Bandit()];
                foreach (var enemy in enemies)
                {
                    enemy.TakeDamage(12);
                    Console.WriteLine($"{enemy.Name}: {enemy.Health} HP. {enemy.Attack()}");
                }

                abstract class Enemy(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                    public abstract string Attack();
                }

                class Wolf : Enemy
                {
                    public Wolf()
                        : base("Grey wolf", 40)
                    {
                    }

                    public override string Attack() => "It bites for 6.";
                }

                class Bandit : Enemy
                {
                    public Bandit()
                        : base("Bandit", 55)
                    {
                    }

                    public override string Attack() => "He slashes for 9.";
                }
                """,
                """
                This prints `Grey wolf: 28 HP. It bites for 6.` and `Bandit: 43 HP. He slashes for 9.`

                - `Enemy` holds what every enemy shares: a name, health that never drops below 0, and the code to take damage. That's state and finished code, so it's a job for an abstract class.
                - `Attack` is abstract, because every enemy attacks differently. Each derived class fills it in with `override`.
                - The constructors pass each enemy's name and starting health up to `Enemy` with `: base(...)`.

                An interface couldn't do this: it has nowhere to keep `Health`. Try adding a third enemy, a `Ghoul` with 30 health that claws for 8, and notice how little code it needs.
                """),
            new WorkedExample(
                "A capability that crosses families",
                """
                ILootable[] lootables = [new Wolf(), new Chest()];
                foreach (var thing in lootables)
                {
                    Console.WriteLine(thing.Loot());
                }

                interface ILootable
                {
                    string Loot();
                }

                abstract class Enemy(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf : Enemy, ILootable
                {
                    public Wolf()
                        : base("grey wolf")
                    {
                    }

                    public string Loot() => $"The {Name} leaves a wolf pelt.";
                }

                class Chest : ILootable
                {
                    public string Loot() => "The chest holds 12 gold.";
                }
                """,
                """
                This prints `The grey wolf leaves a wolf pelt.` and `The chest holds 12 gold.`

                - A wolf **is an** enemy, so it derives from `Enemy`.
                - A wolf **can be** looted, and so can a chest. A chest is no enemy, so the shared idea is the interface `ILootable`.
                - `Wolf : Enemy, ILootable` uses both: one base class first, then the interface.

                If `ILootable` had been an abstract class, `Wolf` couldn't use it: it already has a base class, and a second one is CS1721. Try making `Chest` derive from `Enemy` instead, and ask yourself whether a chest should really have everything an enemy has.
                """),
            new WorkedExample(
                "An abstract class that implements an interface",
                """
                IDamageable[] targets = [new Skeleton(), new Barrel()];
                foreach (var target in targets)
                {
                    target.TakeDamage(20);
                    Console.WriteLine(target.Status());
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                    string Status();
                }

                abstract class Enemy(string name, int health) : IDamageable
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(0, Health - Reduce(amount));

                    public string Status() => $"{Name}: {Health} HP";

                    protected abstract int Reduce(int amount);
                }

                class Skeleton : Enemy
                {
                    public Skeleton()
                        : base("Skeleton", 50)
                    {
                    }

                    protected override int Reduce(int amount) => amount / 2;
                }

                class Barrel : IDamageable
                {
                    private int _durability = 15;

                    public void TakeDamage(int amount) => _durability = Math.Max(0, _durability - amount);

                    public string Status() => _durability == 0 ? "Barrel: smashed" : $"Barrel: {_durability} left";
                }
                """,
                """
                This prints `Skeleton: 40 HP` and `Barrel: smashed`.

                - `Enemy` implements `IDamageable` once, so every derived enemy is damageable without writing a line about it.
                - `Reduce` is the one thing each enemy does differently. The skeleton's bones shrug off half of every blow, so 20 damage becomes 10.
                - `Barrel` implements `IDamageable` directly. It gets the capability without pretending to be an enemy.

                The loop only knows about `IDamageable`, so it treats a skeleton and a barrel the same way. Try adding a `Ghost` enemy that takes no damage at all: which one method does it need?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var paladin = new Paladin();

                abstract class Hero
                {
                }

                abstract class Healer
                {
                }

                class Paladin : Hero, Healer
                {
                }
                """,
                "What happens?",
                ["Error CS1721, because a class can have only one base class", "It compiles: a Paladin is both a Hero and a Healer", "It compiles, but only Hero's members are inherited", "Error CS0535, because Paladin implements nothing"],
                0,
                "C# classes have a single chain of base classes. To make Paladin a healer too, Healer would need to be an interface, such as IHealer."),
            new PredictQuestion(
                """
                var wolf = new Wolf();
                Console.WriteLine(wolf.Describe());

                abstract class Enemy
                {
                    protected int Level { get; } = 3;

                    public string Describe() => $"Level {Level} {Kind}";

                    protected abstract string Kind { get; }
                }

                class Wolf : Enemy
                {
                    protected override string Kind => "wolf";
                }
                """,
                "What does this print?",
                ["Level 3 wolf", "Error CS0144, because Enemy is abstract", "Level 0 wolf", "Error CS0525, because Enemy stores state"],
                0,
                "An abstract class can store state and have finished methods. The program creates a Wolf, not an Enemy, so CS0144 doesn't apply. CS0525 is about fields in interfaces."),
            new PredictQuestion(
                """
                IHealable potion = new Potion();
                Console.WriteLine(potion.Heal());

                interface IHealable
                {
                    int Heal();
                    string Describe();
                }

                class Potion : IHealable
                {
                    public int Heal() => 25;
                }
                """,
                "Someone has just added Describe to the interface. What happens now?",
                ["Error CS0535, because Potion doesn't implement Describe", "It prints 25", "It prints 25, and Describe returns an empty string", "Error CS0534, because Potion doesn't implement an inherited abstract member"],
                0,
                "Adding a member without a body to an interface breaks every class that implements it. CS0534 is the abstract-class version of the same problem."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Two foundations won't fit",
                Prompt = "`Lantern` tries to derive from two classes, so the compiler says **CS1721**. `LightSource` has no state, only a promise. Turn it into an interface called `ILightSource`, so a lantern can be an `Item` and a light source. The program should print `Lantern` and `The lantern lights 3 rooms.`",
                StarterCode = """
                    var lantern = new Lantern();
                    Console.WriteLine(lantern.Name);
                    Console.WriteLine(lantern.Light());

                    abstract class Item
                    {
                        public abstract string Name { get; }
                    }

                    abstract class LightSource
                    {
                        public abstract string Light();
                    }

                    class Lantern : Item, LightSource
                    {
                        public override string Name => "Lantern";

                        public override string Light() => "The lantern lights 3 rooms.";
                    }
                    """,
                ExpectedOutput = "Lantern\nThe lantern lights 3 rooms.",
                MustContain = ["interface ILightSource", "class Lantern : Item, ILightSource"],
                Hint = "In the interface, Light needs no abstract keyword: just its return type, name and brackets. In Lantern, implement it without override, or you'll get CS0115.",
                Solution = """
                    var lantern = new Lantern();
                    Console.WriteLine(lantern.Name);
                    Console.WriteLine(lantern.Light());

                    abstract class Item
                    {
                        public abstract string Name { get; }
                    }

                    interface ILightSource
                    {
                        string Light();
                    }

                    class Lantern : Item, ILightSource
                    {
                        public override string Name => "Lantern";

                        public string Light() => "The lantern lights 3 rooms.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "One of each",
                Prompt = "`GiantRat` derives from `Enemy` and implements `ILootable`, but it's empty, so the compiler reports **CS0534** for the abstract member and **CS0535** for the interface member. Write both. The program should print `The giant rat bites for 5.` and `It drops a rat tail.`",
                StarterCode = """
                    var rat = new GiantRat();
                    Console.WriteLine(rat.Attack());
                    Console.WriteLine(rat.Loot());

                    abstract class Enemy
                    {
                        public abstract string Attack();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    class GiantRat : Enemy, ILootable
                    {
                        // Write the two missing members here.
                    }
                    """,
                ExpectedOutput = "The giant rat bites for 5.\nIt drops a rat tail.",
                MustContain = ["public override string Attack()", "public string Loot()"],
                Hint = "The abstract member needs override. The interface member needs public and no override.",
                Solution = """
                    var rat = new GiantRat();
                    Console.WriteLine(rat.Attack());
                    Console.WriteLine(rat.Loot());

                    abstract class Enemy
                    {
                        public abstract string Attack();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    class GiantRat : Enemy, ILootable
                    {
                        public override string Attack() => "The giant rat bites for 5.";

                        public string Loot() => "It drops a rat tail.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Every enemy can be hit",
                Prompt = "The first line doesn't compile: `Enemy` has a public `TakeDamage` and `Status`, but it never says it implements `IDamageable`, so a `Wolf` doesn't count. Add the interface to `Enemy`'s declaration, so every enemy is damageable. The program should print `Grey wolf: 30 HP` and `Crate: broken`.",
                StarterCode = """
                    IDamageable[] targets = [new Wolf(), new Crate()];
                    foreach (var target in targets)
                    {
                        target.TakeDamage(10);
                        Console.WriteLine(target.Status());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Status();
                    }

                    abstract class Enemy(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health} HP";
                    }

                    class Wolf : Enemy
                    {
                        public Wolf()
                            : base("Grey wolf", 40)
                        {
                        }
                    }

                    class Crate : IDamageable
                    {
                        private int _durability = 8;

                        public void TakeDamage(int amount) => _durability = Math.Max(0, _durability - amount);

                        public string Status() => _durability == 0 ? "Crate: broken" : $"Crate: {_durability} left";
                    }
                    """,
                ExpectedOutput = "Grey wolf: 30 HP\nCrate: broken",
                MustContain = ["abstract class Enemy(string name, int health) : IDamageable"],
                Hint = "The interface goes after the primary constructor's parameters, with a colon. Wolf inherits it from Enemy without any change.",
                Solution = """
                    IDamageable[] targets = [new Wolf(), new Crate()];
                    foreach (var target in targets)
                    {
                        target.TakeDamage(10);
                        Console.WriteLine(target.Status());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Status();
                    }

                    abstract class Enemy(string name, int health) : IDamageable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health} HP";
                    }

                    class Wolf : Enemy
                    {
                        public Wolf()
                            : base("Grey wolf", 40)
                        {
                        }
                    }

                    class Crate : IDamageable
                    {
                        private int _durability = 8;

                        public void TakeDamage(int amount) => _durability = Math.Max(0, _durability - amount);

                        public string Status() => _durability == 0 ? "Crate: broken" : $"Crate: {_durability} left";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Build the finished class",
                Prompt = "Line 1 fails with **CS0144: Cannot create an instance of the abstract type or interface 'Enemy'**. An abstract class is only half built. Create the finished `Ghoul` instead, so the program prints `Ghoul: 30 HP. It claws for 8.`",
                StarterCode = """
                    var enemy = new Enemy("Ghoul", 30);
                    Console.WriteLine($"{enemy.Name}: {enemy.Health} HP. {enemy.Attack()}");

                    abstract class Enemy(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public abstract string Attack();
                    }

                    class Ghoul : Enemy
                    {
                        public Ghoul()
                            : base("Ghoul", 30)
                        {
                        }

                        public override string Attack() => "It claws for 8.";
                    }
                    """,
                ExpectedOutput = "Ghoul: 30 HP. It claws for 8.",
                MustContain = ["new Ghoul()"],
                MustNotContain = ["new Enemy"],
                Hint = "Ghoul already passes its name and health to Enemy, so its constructor takes no arguments.",
                Solution = """
                    var enemy = new Ghoul();
                    Console.WriteLine($"{enemy.Name}: {enemy.Health} HP. {enemy.Attack()}");

                    abstract class Enemy(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public abstract string Attack();
                    }

                    class Ghoul : Enemy
                    {
                        public Ghoul()
                            : base("Ghoul", 30)
                        {
                        }

                        public override string Attack() => "It claws for 8.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pull the shared code up",
                Prompt = """
                    `Wolf` and `Bear` repeat the same health code. They're a family, so the shared state belongs in an abstract class.

                    Write `abstract class Beast(string name, int health) : IDamageable` with `Name`, `Health` (only the class can set it), `TakeDamage` (never below 0) and `Status`. Then make `Wolf` and `Bear` derive from `Beast`, each with only a constructor. The output stays `Wolf: 25 HP` and `Bear: 75 HP`.
                    """,
                StarterCode = """
                    IDamageable[] beasts = [new Wolf(), new Bear()];
                    foreach (var beast in beasts)
                    {
                        beast.TakeDamage(15);
                        Console.WriteLine(beast.Status());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Status();
                    }

                    class Wolf : IDamageable
                    {
                        private int _health = 40;

                        public void TakeDamage(int amount) => _health = Math.Max(0, _health - amount);

                        public string Status() => $"Wolf: {_health} HP";
                    }

                    class Bear : IDamageable
                    {
                        private int _health = 90;

                        public void TakeDamage(int amount) => _health = Math.Max(0, _health - amount);

                        public string Status() => $"Bear: {_health} HP";
                    }
                    """,
                ExpectedOutput = "Wolf: 25 HP\nBear: 75 HP",
                MustContain = ["abstract class Beast", "class Wolf : Beast", "class Bear : Beast"],
                MustNotContain = ["_health"],
                Hint = "Beast implements IDamageable, so Wolf and Bear get the capability by deriving from it. Each constructor passes a name and starting health with : base(...).",
                Solution = """
                    IDamageable[] beasts = [new Wolf(), new Bear()];
                    foreach (var beast in beasts)
                    {
                        beast.TakeDamage(15);
                        Console.WriteLine(beast.Status());
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        string Status();
                    }

                    abstract class Beast(string name, int health) : IDamageable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health} HP";
                    }

                    class Wolf : Beast
                    {
                        public Wolf()
                            : base("Wolf", 40)
                        {
                        }
                    }

                    class Bear : Beast
                    {
                        public Bear()
                            : base("Bear", 90)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Doors and merchants",
                Prompt = """
                    A door and a merchant can both be interacted with, but a door isn't a person. Write `interface IInteractable` with `string Interact()`, and implement it in `Door` and `Merchant`. `Merchant` keeps its base class.

                    The program should print `The door creaks open.` and `Tobin says: Fine wares, fair prices.`
                    """,
                StarterCode = """
                    IInteractable[] things = [new Door(), new Merchant("Tobin")];
                    foreach (var thing in things)
                    {
                        Console.WriteLine(thing.Interact());
                    }

                    abstract class Npc(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Merchant : Npc
                    {
                        public Merchant(string name)
                            : base(name)
                        {
                        }
                    }

                    class Door
                    {
                    }
                    """,
                ExpectedOutput = "The door creaks open.\nTobin says: Fine wares, fair prices.",
                MustContain = ["interface IInteractable", "class Door : IInteractable", "class Merchant : Npc, IInteractable"],
                Hint = "The base class comes first in Merchant's list, then the interface. The merchant's Interact can use Name, which it inherits from Npc.",
                Solution = """
                    IInteractable[] things = [new Door(), new Merchant("Tobin")];
                    foreach (var thing in things)
                    {
                        Console.WriteLine(thing.Interact());
                    }

                    interface IInteractable
                    {
                        string Interact();
                    }

                    abstract class Npc(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Merchant : Npc, IInteractable
                    {
                        public Merchant(string name)
                            : base(name)
                        {
                        }

                        public string Interact() => $"{Name} says: Fine wares, fair prices.";
                    }

                    class Door : IInteractable
                    {
                        public string Interact() => "The door creaks open.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "State needs a class",
                Prompt = """
                    Mana is state, and interfaces can't hold instance state, so the compiler rejects the field with **CS0525**. This is a job for an abstract class.

                    Replace `ICaster` with `abstract class Caster`, holding a protected `Mana` property that starts at 50 and an abstract `Cast()`. Make `Mage` derive from it. The program should print `Fireball! Mana: 30` and `Fireball! Mana: 10`.
                    """,
                StarterCode = """
                    var mage = new Mage();
                    Console.WriteLine(mage.Cast());
                    Console.WriteLine(mage.Cast());

                    interface ICaster
                    {
                        int Mana = 50;

                        string Cast();
                    }

                    class Mage : ICaster
                    {
                        public string Cast()
                        {
                            Mana -= 20;
                            return $"Fireball! Mana: {Mana}";
                        }
                    }
                    """,
                ExpectedOutput = "Fireball! Mana: 30\nFireball! Mana: 10",
                MustContain = ["abstract class Caster", "class Mage : Caster", "public override string Cast()"],
                MustNotContain = ["interface"],
                Hint = "Write protected int Mana { get; set; } = 50; in Caster. An abstract member is filled in with override.",
                Solution = """
                    var mage = new Mage();
                    Console.WriteLine(mage.Cast());
                    Console.WriteLine(mage.Cast());

                    abstract class Caster
                    {
                        protected int Mana { get; set; } = 50;

                        public abstract string Cast();
                    }

                    class Mage : Caster
                    {
                        public override string Cast()
                        {
                            Mana -= 20;
                            return $"Fireball! Mana: {Mana}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Enemies, chests and loot",
                Prompt = """
                    Write the types this program needs. The interfaces are done. Add:

                    - `abstract class Enemy` that implements `IDamageable`. Its constructor takes the starting health. `Health` never drops below 0, and `IsDestroyed` is true at 0 health.
                    - `Wolf`: an enemy with 30 health that can be looted for `a wolf pelt`.
                    - `Ogre`: an enemy with 120 health that can't be looted.
                    - `Chest`: not an enemy. It can be damaged, has 20 durability, and can be looted for `15 gold`.

                    It should print `Loot: a wolf pelt`, `Still standing.` and `Loot: 15 gold`.
                    """,
                StarterCode = """
                    IDamageable[] targets = [new Wolf(), new Ogre(), new Chest()];
                    foreach (var target in targets)
                    {
                        target.TakeDamage(25);
                        target.TakeDamage(25);
                        if (!target.IsDestroyed)
                        {
                            Console.WriteLine("Still standing.");
                        }
                        else if (target is ILootable lootable)
                        {
                            Console.WriteLine($"Loot: {lootable.Loot()}");
                        }
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        bool IsDestroyed { get; }
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    // Write Enemy, Wolf, Ogre and Chest here.
                    """,
                ExpectedOutput = "Loot: a wolf pelt\nStill standing.\nLoot: 15 gold",
                MustContain = ["abstract class Enemy", "class Wolf : Enemy, ILootable", "class Ogre : Enemy", "class Chest : IDamageable, ILootable"],
                Hint = "Is-a or can-do? Wolf and Ogre are enemies, so they derive from Enemy, and only the wolf adds ILootable. A chest is no enemy, so it implements both interfaces itself, with a private durability field.",
                Solution = """
                    IDamageable[] targets = [new Wolf(), new Ogre(), new Chest()];
                    foreach (var target in targets)
                    {
                        target.TakeDamage(25);
                        target.TakeDamage(25);
                        if (!target.IsDestroyed)
                        {
                            Console.WriteLine("Still standing.");
                        }
                        else if (target is ILootable lootable)
                        {
                            Console.WriteLine($"Loot: {lootable.Loot()}");
                        }
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                        bool IsDestroyed { get; }
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    abstract class Enemy(int health) : IDamageable
                    {
                        public int Health { get; private set; } = health;
                        public bool IsDestroyed => Health == 0;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }

                    class Wolf : Enemy, ILootable
                    {
                        public Wolf()
                            : base(30)
                        {
                        }

                        public string Loot() => "a wolf pelt";
                    }

                    class Ogre : Enemy
                    {
                        public Ogre()
                            : base(120)
                        {
                        }
                    }

                    class Chest : IDamageable, ILootable
                    {
                        private int _durability = 20;

                        public bool IsDestroyed => _durability == 0;

                        public void TakeDamage(int amount) => _durability = Math.Max(0, _durability - amount);

                        public string Loot() => "15 gold";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.7.d1",
                Prompt = "This should print `Grey wolf drops a wolf pelt.` The compiler says **CS1722: Base class 'Enemy' must come before any interfaces**.",
                BrokenCode = """
                    var wolf = new Wolf();
                    Console.WriteLine($"{wolf.Name} drops {wolf.Loot()}.");

                    interface ILootable
                    {
                        string Loot();
                    }

                    abstract class Enemy(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf : ILootable, Enemy
                    {
                        public Wolf()
                            : base("Grey wolf")
                        {
                        }

                        public string Loot() => "a wolf pelt";
                    }
                    """,
                ExpectedOutput = "Grey wolf drops a wolf pelt.",
                Hint = "The list after the colon has an order: the one base class first, then the interfaces.",
                Solution = """
                    var wolf = new Wolf();
                    Console.WriteLine($"{wolf.Name} drops {wolf.Loot()}.");

                    interface ILootable
                    {
                        string Loot();
                    }

                    abstract class Enemy(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf : Enemy, ILootable
                    {
                        public Wolf()
                            : base("Grey wolf")
                        {
                        }

                        public string Loot() => "a wolf pelt";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.7.d2",
                Prompt = "This should print `The wolf bites for 6.` and `It leaves a wolf pelt.` The compiler says **CS0115: 'Wolf.Loot()': no suitable method found to override**.",
                BrokenCode = """
                    var wolf = new Wolf();
                    Console.WriteLine(wolf.Attack());
                    Console.WriteLine(wolf.Loot());

                    abstract class Enemy
                    {
                        public abstract string Attack();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    class Wolf : Enemy, ILootable
                    {
                        public override string Attack() => "The wolf bites for 6.";

                        public override string Loot() => "It leaves a wolf pelt.";
                    }
                    """,
                ExpectedOutput = "The wolf bites for 6.\nIt leaves a wolf pelt.",
                Hint = "One member fills in an abstract member of the base class, and the other implements an interface member. Only one of them takes override.",
                Solution = """
                    var wolf = new Wolf();
                    Console.WriteLine(wolf.Attack());
                    Console.WriteLine(wolf.Loot());

                    abstract class Enemy
                    {
                        public abstract string Attack();
                    }

                    interface ILootable
                    {
                        string Loot();
                    }

                    class Wolf : Enemy, ILootable
                    {
                        public override string Attack() => "The wolf bites for 6.";

                        public string Loot() => "It leaves a wolf pelt.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How many abstract classes can a class derive from, and how many interfaces can it implement?",
                null,
                ["One abstract class, and any number of interfaces", "Any number of both", "One of each", "Any number of abstract classes, but only one interface"],
                0,
                "A class has a single chain of base classes, but a list of interfaces as long as it needs."),
            new QuizQuestion(
                "Which one can store instance fields and run a constructor?",
                null,
                ["An abstract class", "An interface", "Both", "Neither"],
                0,
                "Interfaces have no instance state and no instance constructors. An instance field in an interface is CS0525."),
            new QuizQuestion(
                "A chest, a wolf and a bookshelf can all be searched, and have nothing else in common. What fits best?",
                null,
                ["An interface such as ISearchable", "An abstract class Searchable they all derive from", "Copying a Search method into each class with no shared type", "A switch on each object's class name"],
                0,
                "Searching is a capability that crosses families. A wolf already derives from Enemy, so a second base class would be CS1721."),
            new QuizQuestion(
                "What's the difference between CS0534 and CS0535?",
                null,
                ["CS0534: an inherited abstract member is missing. CS0535: an interface member is missing", "They mean the same thing", "CS0534: an interface member is missing. CS0535: an abstract member is missing", "CS0534 is a warning and CS0535 is an error"],
                0,
                "Fill in an abstract member with override. Implement an interface member as a public member, without override."),
            new QuizQuestion(
                "Your abstract class Enemy has 40 derived classes. You add a new abstract method to it. What happens?",
                null,
                ["All 40 stop compiling until each one implements it", "Nothing, because abstract methods are optional", "Only classes written from now on need it", "The method does nothing in the old classes"],
                0,
                "Every derived class gets CS0534. A virtual method with a body would have broken nobody. Interfaces work the same way, unless the new member has a default body."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.7.c1", "Abstract class or interface: the one-line rule?", "Abstract class for a family that shares state and code (is-a). Interface for a capability unrelated types can share (can-do)."),
            new RecapCard("2.8.7.c2", "What can an abstract class have that an interface can't?", "Instance fields and instance constructors. But a class can derive from only one class, while it can implement many interfaces."),
            new RecapCard("2.8.7.c3", "CS0534 vs CS0535", "CS0534: an inherited abstract member is missing, so add it with override. CS0535: an interface member is missing, so add it as a public member."),
            new RecapCard("2.8.7.c4", "Can you use an abstract class and an interface together?", "Yes. An abstract base class can implement an interface, so every derived class gets the capability, and unrelated classes can still implement the interface on their own."),
        ],
    };

    private static LessonContent CommonDotNetInterfaces() => new()
    {
        LessonId = "2.8.8",
        Concept = """
            .NET's own code is written to work with interfaces. When your class implements the right one, the library knows what to do with it: `Array.Sort` can sort your heroes, `Array.IndexOf` can find an item in your bag, and a `using` statement can tidy up after you. This lesson covers four interfaces you'll meet everywhere.

            **A first look at generic interfaces.** Most of these have a type in angle brackets, like `IComparable<Hero>`. Read it as "comparable with Hero". The interface was written once with a blank for the type, and you fill in the blank. Unit 2.14 teaches you to write generic types of your own. For now, you only fill in blanks.

            **IComparable<T>: can be put in order.** One method: `int CompareTo(T? other)`. Return a negative number when this object comes before `other`, zero when they belong in the same place, and a positive number when it comes after. `Array.Sort` calls it to order your array. The easy way to write it is to let a number do the work, because `int` is comparable too: `Level.CompareTo(other.Level)`. Swap the two sides to sort highest first. By convention every object comes after `null`, so return 1 when `other` is null.

            **IEquatable<T>: can be equal by value.** One method: `bool Equals(T? other)`. Normally two separate objects are never equal, even with the same contents, because a class variable holds a reference (lesson 2.1.7). Implementing `IEquatable<Item>` says what makes two items the same, and `Array.IndexOf` uses it to find a match. In real code you'd also override `Equals(object)` and `GetHashCode`. Lesson 2.10.3 shows the full set.

            **IDisposable: must be given back.** One method: `void Dispose()`, for objects that hold something which should be released as soon as you're done, like an open file. A **using statement** calls `Dispose` for you when its block ends, even if something goes wrong inside:

            ```
            using (var torch = new Torch())
            {
                // explore by torchlight
            } // torch.Dispose() runs here
            ```

            Unit 4.6 covers resources properly.

            **IEnumerable<T>: can be walked with foreach.** One-dimensional arrays, strings and the generic collections implement it, and a string is an `IEnumerable<char>`. A parameter of type `IEnumerable<int>` accepts any sequence of numbers, so the method doesn't care what kind of sequence it gets. Lesson 3.4.1 goes deeper, and lesson 3.4.4 shows how to make your own.

            **Built-in types implement them too.** `int` and `string` both implement `IComparable<T>` and `IEquatable<T>`, which is why you can sort an `int[]` and find a string with `Array.IndexOf`. `5 is IComparable<int>` is `true`.

            **The errors to know:**

            - **InvalidOperationException: Failed to compare two elements in the array.** `Array.Sort` was given objects it can't compare. This happens while the program runs, not when it compiles.
            - **CS0535**: your class lists `IComparable<Hero>`, but its `CompareTo` takes the wrong type, so it doesn't count.
            - **CS1674**: a `using` statement was given an object that isn't `IDisposable`.
            - **CS1579**: `foreach` was given something it can't walk.
            """,
        UnderTheHood = """
            **One generic interface, many real ones.** `IComparable<T>` is written once in .NET. `IComparable<Hero>` and `IComparable<Potion>` are separate interfaces made from it, each with a `CompareTo` that takes the right type. That's how the compiler can check that a hero's `CompareTo` really takes a hero.

            **How Array.Sort finds your CompareTo.** `Array.Sort(heroes)` checks whether `Hero` implements `IComparable<Hero>`. If it does, every comparison in the sort calls your `CompareTo`. If it doesn't, .NET's default comparer falls back to the older, non-generic `IComparable`, and if the objects have neither, the comparison fails and the sort throws `InvalidOperationException`. The compiler can't catch this, because `Array.Sort` accepts an array of anything.

            **How Array.IndexOf finds a match.** `Array.IndexOf(bag, item)` compares with .NET's default equality comparer for `Item`, which calls your `IEquatable<Item>.Equals` when the class implements it. Otherwise it falls back to `object.Equals`, which for a class without its own version means "the very same object". So without the interface, a brand new `Item("Rope")` is never found, however many ropes are in the bag.

            **What using compiles to.** The compiler turns a using statement into a `try` and a `finally` block (unit 4.1):

            ```
            var torch = new Torch();
            try
            {
                // the block
            }
            finally
            {
                if (torch != null)
                {
                    ((IDisposable)torch).Dispose();
                }
            }
            ```

            A `finally` block runs whether the block finishes normally, returns early or throws an exception that something catches. The shorter **using declaration**, `using var torch = new Torch();`, does the same thing, disposing at the end of the enclosing block. Several using declarations are disposed in reverse order: last opened, first closed.

            **What foreach compiles to.** Over an array, `foreach` becomes a plain loop over the indexes. Over an `IEnumerable<T>`, it calls `GetEnumerator()` to get an **enumerator**, then calls `MoveNext()` and reads `Current` until `MoveNext` returns false, and disposes the enumerator at the end. Strictly, `foreach` doesn't need the interface: any type with a suitable public `GetEnumerator` method works. `IEnumerable<T>` is the standard promise that the method is there.
            """,
        Examples =
        [
            new WorkedExample(
                "Sorting heroes with IComparable<T>",
                """
                Hero[] party = [new Hero("Ayla", 12), new Hero("Bram", 7), new Hero("Corin", 9)];
                Array.Sort(party);
                foreach (var hero in party)
                {
                    Console.WriteLine($"{hero.Name}, level {hero.Level}");
                }

                class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other)
                    {
                        if (other is null)
                        {
                            return 1;
                        }

                        return Level.CompareTo(other.Level);
                    }
                }
                """,
                """
                This prints `Bram, level 7`, `Corin, level 9` and `Ayla, level 12`.

                - `: IComparable<Hero>` promises that heroes can be compared with other heroes.
                - `CompareTo` hands the work to `int`'s own `CompareTo`. For Bram (7) and Corin (9), `7.CompareTo(9)` is negative, so Bram comes first.
                - `Hero?` means the other hero might be null. Every hero comes after null, so that case returns 1.
                - `Array.Sort(party)` calls `CompareTo` as many times as it needs to, and rearranges the array itself.

                Try swapping the sides to `other.Level.CompareTo(Level)`. The party now sorts highest level first.
                """),
            new WorkedExample(
                "Finding by value with IEquatable<T>",
                """
                Item[] bag = [new Item("Rope"), new Item("Torch"), new Item("Healing potion")];

                var wanted = new Item("Torch");
                Console.WriteLine(Array.IndexOf(bag, wanted));
                Console.WriteLine(wanted == bag[1]);

                class Item(string name) : IEquatable<Item>
                {
                    public string Name { get; } = name;

                    public bool Equals(Item? other) => other is not null && Name == other.Name;
                }
                """,
                """
                This prints `1`, then `False`.

                - `wanted` is a brand new object. It isn't any of the objects in the bag.
                - `Array.IndexOf` uses `Equals(Item? other)`, which says two items are equal when their names match. The torch at index 1 matches, so it prints 1.
                - `==` doesn't use `IEquatable<T>`. For a class, it still asks "is this the very same object?", and it isn't. Lesson 2.10.4 shows how to change what `==` means.

                Try deleting `: IEquatable<Item>` and the `Equals` method. `Array.IndexOf` then prints -1, because no object in the bag is the same object as `wanted`.
                """),
            new WorkedExample(
                "Tidying up with IDisposable",
                """
                using (var torch = new Torch("Torch"))
                {
                    Console.WriteLine("You explore the crypt.");
                }
                Console.WriteLine("Back in daylight.");

                class Torch : IDisposable
                {
                    private readonly string _name;

                    public Torch(string name)
                    {
                        _name = name;
                        Console.WriteLine($"{_name} lit.");
                    }

                    public void Dispose() => Console.WriteLine($"{_name} put out.");
                }
                """,
                """
                This prints `Torch lit.`, `You explore the crypt.`, `Torch put out.` and `Back in daylight.`

                - The torch is created in the brackets after `using`, so the constructor runs first.
                - The block runs.
                - When the block ends, the using statement calls `Dispose`, before the next line runs.

                Here `Dispose` only prints, but in real code it would close a file or a connection. Try writing `torch.Dispose();` yourself at the end of the block, and notice it then prints twice. A using statement means you never forget, and never need to.
                """),
            new WorkedExample(
                "Anything foreach can walk",
                """
                int[] questGold = [45, 30, 25];
                Console.WriteLine($"Quest gold: {Total(questGold)}");

                IEnumerable<char> letters = "Ember";
                foreach (var letter in letters)
                {
                    Console.Write($"{letter}.");
                }
                Console.WriteLine();

                static int Total(IEnumerable<int> amounts)
                {
                    int total = 0;
                    foreach (var amount in amounts)
                    {
                        total += amount;
                    }

                    return total;
                }
                """,
                """
                This prints `Quest gold: 100`, then `E.m.b.e.r.`

                - `Total` asks for an `IEnumerable<int>`: any sequence of numbers. An `int[]` is one, so it can be passed straight in.
                - A string is a sequence of characters, so it fits in a variable of type `IEnumerable<char>`.
                - Inside, `foreach` walks each sequence one item at a time. It doesn't know or care what kind of sequence it has.

                When a method only needs to walk through items, asking for `IEnumerable<T>` lets callers pass whatever they have. You'll use this constantly once you meet lists in unit 3.1.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster[] foes = [new Monster("Rat", 5), new Monster("Ogre", 120), new Monster("Wolf", 40)];
                Array.Sort(foes);
                Console.WriteLine(foes[0].Name);

                class Monster(string name, int health) : IComparable<Monster>
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public int CompareTo(Monster? other) => other is null ? 1 : other.Health.CompareTo(Health);
                }
                """,
                "What does this print?",
                ["Ogre", "Rat", "Wolf", "Nothing: it crashes with InvalidOperationException"],
                0,
                "CompareTo compares the other monster's health with this one's, which reverses the usual order. The highest health comes first."),
            new PredictQuestion(
                """
                Potion[] shelf = [new Potion(30), new Potion(10), new Potion(20)];
                Array.Sort(shelf);
                Console.WriteLine(shelf[0].Healing);

                class Potion(int healing)
                {
                    public int Healing { get; } = healing;
                }
                """,
                "What happens?",
                ["It compiles, then crashes with InvalidOperationException", "It prints 10", "It prints 30", "Error CS0535, because Potion isn't comparable"],
                0,
                "Array.Sort accepts an array of anything, so the compiler can't object. When the sort runs, it has no way to compare two potions, and fails."),
            new PredictQuestion(
                """
                Key[] keyring = [new Key("Iron"), new Key("Bronze")];
                Console.WriteLine(Array.IndexOf(keyring, new Key("Bronze")));

                class Key(string metal)
                {
                    public string Metal { get; } = metal;
                }
                """,
                "What does this print?",
                ["-1", "1", "0", "An error, because keys can't be compared"],
                0,
                "Key doesn't implement IEquatable<Key>, so IndexOf looks for the very same object. The new bronze key is a different object from the one on the ring."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Put the party in order",
                Prompt = "`Array.Sort` crashes with **InvalidOperationException: Failed to compare two elements in the array.** Make `Hero` implement `IComparable<Hero>`, with `public int CompareTo(Hero? other)` putting lower levels first (and returning 1 when `other` is null). It should print `Odo (4)`, `Pell (8)` and `Wren (15)`.",
                StarterCode = """
                    Hero[] party = [new Hero("Wren", 15), new Hero("Odo", 4), new Hero("Pell", 8)];
                    Array.Sort(party);
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Odo (4)\nPell (8)\nWren (15)",
                MustContain = ["IComparable<Hero>", "public int CompareTo(Hero? other)"],
                Hint = "Add : IComparable<Hero> after the primary constructor. Inside CompareTo, Level.CompareTo(other.Level) does the comparing for you.",
                Solution = """
                    Hero[] party = [new Hero("Wren", 15), new Hero("Odo", 4), new Hero("Pell", 8)];
                    Array.Sort(party);
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            return Level.CompareTo(other.Level);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Most valuable first",
                Prompt = "The hoard sorts cheapest first, but the shopkeeper wants to see the best pieces first. Change `CompareTo` so the most valuable treasure comes first. It should print `Ruby: 250 gold`, `Gold idol: 120 gold`, `Silver ring: 40 gold` and `Old coin: 3 gold`. Don't use `Array.Reverse`.",
                StarterCode = """
                    Treasure[] hoard =
                    [
                        new Treasure("Silver ring", 40),
                        new Treasure("Ruby", 250),
                        new Treasure("Old coin", 3),
                        new Treasure("Gold idol", 120),
                    ];

                    Array.Sort(hoard);
                    foreach (var treasure in hoard)
                    {
                        Console.WriteLine($"{treasure.Name}: {treasure.Value} gold");
                    }

                    class Treasure(string name, int value) : IComparable<Treasure>
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public int CompareTo(Treasure? other) => other is null ? 1 : Value.CompareTo(other.Value);
                    }
                    """,
                ExpectedOutput = "Ruby: 250 gold\nGold idol: 120 gold\nSilver ring: 40 gold\nOld coin: 3 gold",
                MustNotContain = ["Array.Reverse"],
                Hint = "CompareTo decides which comes first. Compare the other treasure's value with this one's, instead of the other way round.",
                Solution = """
                    Treasure[] hoard =
                    [
                        new Treasure("Silver ring", 40),
                        new Treasure("Ruby", 250),
                        new Treasure("Old coin", 3),
                        new Treasure("Gold idol", 120),
                    ];

                    Array.Sort(hoard);
                    foreach (var treasure in hoard)
                    {
                        Console.WriteLine($"{treasure.Name}: {treasure.Value} gold");
                    }

                    class Treasure(string name, int value) : IComparable<Treasure>
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public int CompareTo(Treasure? other) => other is null ? 1 : other.Value.CompareTo(Value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Find it by name",
                Prompt = "The shop has a map, but `Array.IndexOf` can't find it, because the new `Item(\"Map\")` is a different object. Make `Item` implement `IEquatable<Item>`, with `public bool Equals(Item? other)` that says two items are equal when their names match. It should print `2`, then `-1`.",
                StarterCode = """
                    Item[] shop = [new Item("Rope"), new Item("Lantern"), new Item("Map")];
                    Console.WriteLine(Array.IndexOf(shop, new Item("Map")));
                    Console.WriteLine(Array.IndexOf(shop, new Item("Sword")));

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "2\n-1",
                MustContain = ["IEquatable<Item>", "public bool Equals(Item? other)"],
                Hint = "other might be null, so check that first: other is not null && Name == other.Name.",
                Solution = """
                    Item[] shop = [new Item("Rope"), new Item("Lantern"), new Item("Map")];
                    Console.WriteLine(Array.IndexOf(shop, new Item("Map")));
                    Console.WriteLine(Array.IndexOf(shop, new Item("Sword")));

                    class Item(string name) : IEquatable<Item>
                    {
                        public string Name { get; } = name;

                        public bool Equals(Item? other) => other is not null && Name == other.Name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Put the lantern out",
                Prompt = "The `using` line fails with **CS1674**, because `Lantern` isn't `IDisposable`. Make `Lantern` implement `IDisposable`, with a `Dispose` method that prints `The lantern goes dark.` The program should print `You light the lantern.`, `You search the cellar.`, `The lantern goes dark.` and `You climb back up.`",
                StarterCode = """
                    using (var lantern = new Lantern())
                    {
                        Console.WriteLine("You search the cellar.");
                    }
                    Console.WriteLine("You climb back up.");

                    class Lantern
                    {
                        public Lantern() => Console.WriteLine("You light the lantern.");
                    }
                    """,
                ExpectedOutput = "You light the lantern.\nYou search the cellar.\nThe lantern goes dark.\nYou climb back up.",
                MustContain = ["class Lantern : IDisposable", "public void Dispose()"],
                Hint = "IDisposable has a single method: public void Dispose(). The using statement calls it when its block ends.",
                Solution = """
                    using (var lantern = new Lantern())
                    {
                        Console.WriteLine("You search the cellar.");
                    }
                    Console.WriteLine("You climb back up.");

                    class Lantern : IDisposable
                    {
                        public Lantern() => Console.WriteLine("You light the lantern.");

                        public void Dispose() => Console.WriteLine("The lantern goes dark.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One method for any letters",
                Prompt = "These two methods are the same apart from their first parameter's type. A string and a `char[]` are both an `IEnumerable<char>`, so one method can take either. Replace them with a single `static int CountLetter(IEnumerable<char> text, char letter)` and use it on both lines. The output stays `4` and `2`.",
                StarterCode = """
                    string incantation = "ash nar zaka";
                    char[] scroll = ['m', 'a', 'n', 'a'];
                    Console.WriteLine(CountInString(incantation, 'a'));
                    Console.WriteLine(CountInArray(scroll, 'a'));

                    static int CountInString(string text, char letter)
                    {
                        int count = 0;
                        foreach (var symbol in text)
                        {
                            if (symbol == letter)
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    static int CountInArray(char[] text, char letter)
                    {
                        int count = 0;
                        foreach (var symbol in text)
                        {
                            if (symbol == letter)
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
                ExpectedOutput = "4\n2",
                MustContain = ["CountLetter(IEnumerable<char> text, char letter)"],
                MustNotContain = ["CountInString", "CountInArray"],
                Hint = "Keep one copy of the method, rename it CountLetter, and change its first parameter's type to IEnumerable<char>. foreach works on any IEnumerable<T>.",
                Solution = """
                    string incantation = "ash nar zaka";
                    char[] scroll = ['m', 'a', 'n', 'a'];
                    Console.WriteLine(CountLetter(incantation, 'a'));
                    Console.WriteLine(CountLetter(scroll, 'a'));

                    static int CountLetter(IEnumerable<char> text, char letter)
                    {
                        int count = 0;
                        foreach (var symbol in text)
                        {
                            if (symbol == letter)
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ties go to the alphabet",
                Prompt = "Bram and Wren are both level 9, so `CompareTo` returns 0 for them and the sort may put them either way round. When levels match, compare names with `string.Compare(Name, other.Name, StringComparison.Ordinal)`. It should print `Cade (4)`, `Bram (9)`, `Wren (9)` and `Ayla (12)`.",
                StarterCode = """
                    Hero[] party = [new Hero("Wren", 9), new Hero("Ayla", 12), new Hero("Bram", 9), new Hero("Cade", 4)];
                    Array.Sort(party);
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            return Level.CompareTo(other.Level);
                        }
                    }
                    """,
                ExpectedOutput = "Cade (4)\nBram (9)\nWren (9)\nAyla (12)",
                MustContain = ["StringComparison.Ordinal"],
                Hint = "Store Level.CompareTo(other.Level) in a variable. If it isn't 0, return it. Otherwise return the name comparison.",
                Solution = """
                    Hero[] party = [new Hero("Wren", 9), new Hero("Ayla", 12), new Hero("Bram", 9), new Hero("Cade", 4)];
                    Array.Sort(party);
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byLevel = Level.CompareTo(other.Level);
                            if (byLevel != 0)
                            {
                                return byLevel;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Last lit, first out",
                Prompt = "Both lights should go out when `ExploreCrypt` ends. Turn the two `var` lines into using declarations, `using var torch = ...` and `using var lantern = ...`. They're put out in reverse order, so the program prints `Torch lit.`, `Lantern lit.`, `Exploring the crypt.`, `Lantern out.`, `Torch out.` and `Done.`",
                StarterCode = """
                    ExploreCrypt();
                    Console.WriteLine("Done.");

                    static void ExploreCrypt()
                    {
                        var torch = new Light("Torch");
                        var lantern = new Light("Lantern");
                        Console.WriteLine("Exploring the crypt.");
                    }

                    class Light : IDisposable
                    {
                        private readonly string _name;

                        public Light(string name)
                        {
                            _name = name;
                            Console.WriteLine($"{_name} lit.");
                        }

                        public void Dispose() => Console.WriteLine($"{_name} out.");
                    }
                    """,
                ExpectedOutput = "Torch lit.\nLantern lit.\nExploring the crypt.\nLantern out.\nTorch out.\nDone.",
                MustContain = ["using var torch", "using var lantern"],
                Hint = "Put using in front of each var. A using declaration disposes at the end of the block it's in, which here is the end of ExploreCrypt.",
                Solution = """
                    ExploreCrypt();
                    Console.WriteLine("Done.");

                    static void ExploreCrypt()
                    {
                        using var torch = new Light("Torch");
                        using var lantern = new Light("Lantern");
                        Console.WriteLine("Exploring the crypt.");
                    }

                    class Light : IDisposable
                    {
                        private readonly string _name;

                        public Light(string name)
                        {
                            _name = name;
                            Console.WriteLine($"{_name} lit.");
                        }

                        public void Dispose() => Console.WriteLine($"{_name} out.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A ranked bestiary",
                Prompt = """
                    Make `Monster` implement both `IComparable<Monster>` and `IEquatable<Monster>`:

                    - Sort by threat, highest first. When threats tie, sort by name with `string.Compare(..., StringComparison.Ordinal)`.
                    - Two monsters are equal when their names and threats both match.

                    It should print:

                    ```
                    Wyrm: threat 9
                    Ghoul: threat 4
                    Bandit: threat 2
                    Wolf: threat 2
                    Wolf is at 3
                    Imp is at -1
                    ```
                    """,
                StarterCode = """
                    Monster[] bestiary =
                    [
                        new Monster("Wolf", 2),
                        new Monster("Wyrm", 9),
                        new Monster("Ghoul", 4),
                        new Monster("Bandit", 2),
                    ];

                    Array.Sort(bestiary);
                    foreach (var monster in bestiary)
                    {
                        Console.WriteLine($"{monster.Name}: threat {monster.Threat}");
                    }

                    Console.WriteLine($"Wolf is at {Array.IndexOf(bestiary, new Monster("Wolf", 2))}");
                    Console.WriteLine($"Imp is at {Array.IndexOf(bestiary, new Monster("Imp", 1))}");

                    class Monster(string name, int threat)
                    {
                        public string Name { get; } = name;
                        public int Threat { get; } = threat;
                    }
                    """,
                ExpectedOutput = "Wyrm: threat 9\nGhoul: threat 4\nBandit: threat 2\nWolf: threat 2\nWolf is at 3\nImp is at -1",
                MustContain = ["IComparable<Monster>", "IEquatable<Monster>", "StringComparison.Ordinal"],
                Hint = "List both interfaces after the primary constructor, separated by a comma. For highest first, compare other.Threat with Threat. Equals needs a null check, then both comparisons joined with &&.",
                Solution = """
                    Monster[] bestiary =
                    [
                        new Monster("Wolf", 2),
                        new Monster("Wyrm", 9),
                        new Monster("Ghoul", 4),
                        new Monster("Bandit", 2),
                    ];

                    Array.Sort(bestiary);
                    foreach (var monster in bestiary)
                    {
                        Console.WriteLine($"{monster.Name}: threat {monster.Threat}");
                    }

                    Console.WriteLine($"Wolf is at {Array.IndexOf(bestiary, new Monster("Wolf", 2))}");
                    Console.WriteLine($"Imp is at {Array.IndexOf(bestiary, new Monster("Imp", 1))}");

                    class Monster(string name, int threat) : IComparable<Monster>, IEquatable<Monster>
                    {
                        public string Name { get; } = name;
                        public int Threat { get; } = threat;

                        public int CompareTo(Monster? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byThreat = other.Threat.CompareTo(Threat);
                            if (byThreat != 0)
                            {
                                return byThreat;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }

                        public bool Equals(Monster? other) => other is not null && Name == other.Name && Threat == other.Threat;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.8.d1",
                Prompt = "This should print `Minor: 20`, `Lesser: 45` and `Greater: 90`. Instead it crashes with **InvalidOperationException: Failed to compare two elements in the array.**",
                BrokenCode = """
                    Potion[] shelf = [new Potion("Greater", 90), new Potion("Minor", 20), new Potion("Lesser", 45)];
                    Array.Sort(shelf);
                    foreach (var potion in shelf)
                    {
                        Console.WriteLine($"{potion.Name}: {potion.Healing}");
                    }

                    class Potion(string name, int healing)
                    {
                        public string Name { get; } = name;
                        public int Healing { get; } = healing;
                    }
                    """,
                ExpectedOutput = "Minor: 20\nLesser: 45\nGreater: 90",
                Hint = "Array.Sort has no idea how to order potions. Tell it, by implementing IComparable<Potion> with a CompareTo that compares Healing.",
                Solution = """
                    Potion[] shelf = [new Potion("Greater", 90), new Potion("Minor", 20), new Potion("Lesser", 45)];
                    Array.Sort(shelf);
                    foreach (var potion in shelf)
                    {
                        Console.WriteLine($"{potion.Name}: {potion.Healing}");
                    }

                    class Potion(string name, int healing) : IComparable<Potion>
                    {
                        public string Name { get; } = name;
                        public int Healing { get; } = healing;

                        public int CompareTo(Potion? other) => other is null ? 1 : Healing.CompareTo(other.Healing);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.8.d2",
                Prompt = "This should print the quests in order: `Step 1: Find the lost ring`, `Step 3: Clear the mill` and `Step 5: Slay the wyrm`. The compiler says **CS0535**: `Quest` doesn't implement `CompareTo` from `IComparable<Quest>`. There is a `CompareTo`, but it takes the wrong type.",
                BrokenCode = """
                    Quest[] journal = [new Quest("Clear the mill", 3), new Quest("Find the lost ring", 1), new Quest("Slay the wyrm", 5)];
                    Array.Sort(journal);
                    foreach (var quest in journal)
                    {
                        Console.WriteLine($"Step {quest.Order}: {quest.Title}");
                    }

                    class Quest(string title, int order) : IComparable<Quest>
                    {
                        public string Title { get; } = title;
                        public int Order { get; } = order;

                        public int CompareTo(int otherOrder) => Order.CompareTo(otherOrder);
                    }
                    """,
                ExpectedOutput = "Step 1: Find the lost ring\nStep 3: Clear the mill\nStep 5: Slay the wyrm",
                Hint = "IComparable<Quest> means comparable with a Quest, so CompareTo must take a Quest? and read its Order.",
                Solution = """
                    Quest[] journal = [new Quest("Clear the mill", 3), new Quest("Find the lost ring", 1), new Quest("Slay the wyrm", 5)];
                    Array.Sort(journal);
                    foreach (var quest in journal)
                    {
                        Console.WriteLine($"Step {quest.Order}: {quest.Title}");
                    }

                    class Quest(string title, int order) : IComparable<Quest>
                    {
                        public string Title { get; } = title;
                        public int Order { get; } = order;

                        public int CompareTo(Quest? other) => other is null ? 1 : Order.CompareTo(other.Order);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What should `a.CompareTo(b)` return when a should come before b?",
                null,
                ["A negative number", "A positive number", "Zero", "true"],
                0,
                "Negative means before, zero means the same place, positive means after. Array.Sort relies on exactly that."),
            new QuizQuestion(
                "What does `Array.Sort` need from the objects in a `Hero[]`?",
                null,
                ["Hero must implement IComparable<Hero> (or the older IComparable)", "Hero must implement IEquatable<Hero>", "Nothing: it sorts by the first property", "Hero must be an abstract class"],
                0,
                "Without a way to compare two heroes, the sort crashes with InvalidOperationException when it runs."),
            new QuizQuestion(
                "What does a `using` statement such as `using (var torch = new Torch()) { ... }` do?",
                null,
                ["Calls Dispose on the torch when the block ends, even if something goes wrong", "Imports the namespace the Torch class lives in", "Makes a copy of the torch for the block to use", "Stops the torch being cleaned up by the garbage collector"],
                0,
                "A using directive at the top of a file imports a namespace. A using statement around a block disposes an object. Same word, different jobs."),
            new QuizQuestion(
                "Why can a method with an `IEnumerable<char>` parameter accept both a string and a `char[]`?",
                null,
                ["Both implement IEnumerable<char>", "The compiler turns the string into a char[] first", "string and char[] are the same type", "It can't: it only accepts arrays"],
                0,
                "Any sequence of characters fits. The method only promises to walk the sequence with foreach."),
            new QuizQuestion(
                "`Item` implements `IEquatable<Item>` by comparing names. What does this print?",
                "Console.WriteLine(new Item(\"Rope\") == new Item(\"Rope\"));",
                ["False", "True", "An error, because Item can't be compared with ==", "It depends on the order of the items"],
                0,
                "IEquatable<T> changes Equals, not ==. Without its own == operator, a class compares references, and these are two different objects. Lesson 2.10.4 covers ==."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.8.c1", "IComparable<T> in one line", "int CompareTo(T? other): negative means this comes first, zero means the same place, positive means after. Array.Sort uses it."),
            new RecapCard("2.8.8.c2", "IEquatable<T> in one line", "bool Equals(T? other): says when two objects are equal by value. Array.IndexOf uses it to find a match."),
            new RecapCard("2.8.8.c3", "IDisposable and using", "IDisposable has one method, Dispose, for giving something back. A using statement calls it when the block ends, even if something goes wrong."),
            new RecapCard("2.8.8.c4", "What is IEnumerable<T>?", "Anything foreach can walk, one item at a time. One-dimensional arrays, strings and the generic collections implement it."),
        ],
    };

    private static LessonContent ProgrammingToAnInterface() => new()
    {
        LessonId = "2.8.9",
        Concept = """
            So far this unit has been about writing interfaces and the classes that implement them. This lesson is about the code on the other side: the code that *uses* them. **Programming to an interface** means writing that code against the interface it needs, not against one particular class.

            ```
            class Duel(FixedDice dice)   // works with one kind of dice
            class Duel(IDice dice)       // works with any dice
            ```

            The second `Duel` doesn't care where its numbers come from. Hand it scripted dice while you practise and real random dice in the game (unit 5.6 makes random numbers), and not one line of `Duel` changes.

            **An everyday picture.** A quest board doesn't post "Wanted: Bram the courier". It posts "Wanted: someone to carry a letter to the mill". Any courier, ranger or bored farmhand who can do the job may take it. If Bram retires, the letter still gets delivered.

            **Use the interface in three places:**

            - **Fields**: `private IWeapon _weapon;`
            - **Parameters**, including constructor parameters: `class Fight(ICombatLog log)`
            - **Return types**: `static IDice MakeDice(string mode)`

            **Constructor injection.** A class that creates its own helpers with `new` has chosen them forever. Instead, let it ask for them in its constructor:

            ```
            class Battle(IDice dice, ICombatLog log)
            {
                // uses dice.Roll() and log.Write(...)
            }
            ```

            This is **constructor injection**: the objects a class depends on are passed in from outside. The choice of which classes to use moves to one place, usually the first few lines of your program, and everything else just asks for interfaces.

            **Why it pays off:**

            - **Swapping.** A new kind of dice only has to implement `IDice`. Every class that asks for an `IDice` can use it at once.
            - **Repeatable fights.** Dice that always roll 4, 2, then 6 make a fight play out the same way every time, so you can check its output. Unit 4.5 calls stand-ins like this **test doubles**.
            - **Honest signatures.** `class Battle(IDice dice, ICombatLog log)` tells you everything `Battle` needs, in one line.

            **Ask for the smallest thing you need.** If a method only writes messages, ask for an `ICombatLog`, not a whole `Game`. The less you ask for, the more objects can be handed to you.

            **Don't peek behind the interface.** Writing `if (dice is LoadedDice loaded)` inside `Duel` ties `Duel` to one class again, and the next kind of dice slips straight past the check. If every implementation should offer something, add it to the interface.

            **The errors to know:**

            - **CS1061**: you used a member that the interface doesn't have, like `log.Count` through an `ICombatLog` variable. Where you need the extra member, keep a variable of the class type as well.
            - **CS1503**: Argument 1: cannot convert from 'LoadedDice' to 'FixedDice'. A parameter asks for one class; ask for the interface instead.
            - **CS0266**: you tried to store an interface variable in a class variable. An `IDice` isn't necessarily a `LoadedDice`, so the compiler won't do it silently.
            """,
        UnderTheHood = """
            **What "depends on" really means.** Compile `class Duel(IDice dice)` and look at what its code mentions: `IDice` and `IDice.Roll`. Not one byte of `Duel` names `FixedDice` or `LoadedDice`. A piece of code depends on the types it needs to know about to compile, and `Duel` only needs the interface. That's why you can add a new kind of dice next year without recompiling, or even opening, `Duel`.

            **At run time**, `dice.Roll()` is an interface call, just like in lesson 2.8.1. The runtime looks at the object `dice` actually refers to and runs that class's `Roll`. The cost is a small lookup, far too small to notice in a game like this. What you get for it is freedom: the same compiled `Duel` works with every kind of dice.

            **new is glue.** Every `new ConsoleLog()` written inside a class welds that class to `ConsoleLog`. Constructor injection collects all the `new`s in one spot, where the program is put together. That spot is called the **composition root**. In a small program it's the top of your top-level statements. Big apps often hand the wiring to a **dependency injection container**, which unit 10.6 teaches.

            **Inverting the arrow.** Without interfaces, `Battle` points at `ConsoleLog`: the high-level rules of combat depend on a low-level detail about printing. With `ICombatLog` in between, both point at the interface, and the interface belongs to the combat code's world. That flip is called **dependency inversion**, the "D" in SOLID. Lesson 2.17.5 returns to it.

            **Scripted stand-ins are honest code.** A `FixedDice` that cycles through `[4, 2, 6]` isn't a trick. It implements `IDice` fully and correctly, it just picks its numbers differently. Anything `Battle` does with real dice, it does with scripted dice, which is exactly why a fight you check with scripted dice tells you the truth about the real one.
            """,
        Examples =
        [
            new WorkedExample(
                "A duel that takes any dice",
                """
                IDice dice = new FixedDice([4, 6, 1]);
                var duel = new Duel(dice);
                duel.Attack("Ayla");
                duel.Attack("Ayla");
                duel.Attack("Ayla");
                duel.Attack("Ayla");

                interface IDice
                {
                    int Roll();
                }

                class FixedDice(int[] rolls) : IDice
                {
                    private int _next;

                    public int Roll()
                    {
                        int roll = rolls[_next % rolls.Length];
                        _next++;
                        return roll;
                    }
                }

                class Duel(IDice dice)
                {
                    public void Attack(string attacker)
                    {
                        int roll = dice.Roll();
                        string result = roll >= 4 ? "hits" : "misses";
                        Console.WriteLine($"{attacker} rolls {roll} and {result}.");
                    }
                }
                """,
                """
                This prints `Ayla rolls 4 and hits.`, `Ayla rolls 6 and hits.`, `Ayla rolls 1 and misses.` and `Ayla rolls 4 and hits.`

                - `Duel` asks for an `IDice` in its primary constructor. It never says which class.
                - `FixedDice` hands out its scripted rolls in order. `_next % rolls.Length` wraps back to the start, so the fourth roll is the first one again.
                - The top-level code is the only place that picks a class. It's where the program is put together.

                Run it as often as you like: the fight is the same every time, which is exactly what you want when you're checking that `Duel` works. Try changing the rolls to `[1, 2, 3]` and predict the output before you run it.
                """),
            new WorkedExample(
                "Swap the log, keep the fight",
                """
                var loud = new Fight(new ConsoleLog());
                loud.Hit("wolf", 12);

                var quiet = new QuietLog();
                var silent = new Fight(quiet);
                silent.Hit("wolf", 12);
                silent.Hit("wolf", 9);
                Console.WriteLine($"The quiet log kept {quiet.Count} messages.");

                interface ICombatLog
                {
                    void Write(string message);
                }

                class ConsoleLog : ICombatLog
                {
                    public void Write(string message) => Console.WriteLine(message);
                }

                class QuietLog : ICombatLog
                {
                    public int Count { get; private set; }

                    public void Write(string message) => Count++;
                }

                class Fight(ICombatLog log)
                {
                    public void Hit(string target, int damage) => log.Write($"You strike the {target} for {damage} damage.");
                }
                """,
                """
                This prints `You strike the wolf for 12 damage.`, then `The quiet log kept 2 messages.`

                - `Fight` is written once and knows only `ICombatLog`.
                - The first fight gets a `ConsoleLog`, so its message is printed.
                - The second gets a `QuietLog`, which just counts. Its two messages never reach the screen.

                Notice `quiet` is declared with `var`, so its type is `QuietLog` and `quiet.Count` works. `Fight` only ever sees the `ICombatLog` side of it. Try writing a third log that prints every message in capitals with `message.ToUpper()`, and pass it to a new `Fight`.
                """),
            new WorkedExample(
                "Choose the parts in one place",
                """
                IDice dice = MakeDice("practice");
                var arena = new Arena(dice);
                arena.Round();
                arena.Round();

                static IDice MakeDice(string mode) => mode switch
                {
                    "practice" => new LoadedDice(6),
                    _ => new FixedDice([3, 5]),
                };

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int value) : IDice
                {
                    public int Roll() => value;
                }

                class FixedDice(int[] rolls) : IDice
                {
                    private int _next;

                    public int Roll()
                    {
                        int roll = rolls[_next % rolls.Length];
                        _next++;
                        return roll;
                    }
                }

                class Arena(IDice dice)
                {
                    public void Round() => Console.WriteLine($"The crowd sees a {dice.Roll()}.");
                }
                """,
                """
                This prints `The crowd sees a 6.` twice.

                - `MakeDice` returns an `IDice`. Its callers learn nothing about which class they got, and they don't need to.
                - The switch expression's arms create two different classes. Both convert to `IDice`, the method's return type, so the switch is fine.
                - `Arena` asks for an `IDice` and rolls it. It would work just as well with a kind of dice nobody has written yet.

                Change `"practice"` to `"arena"`. Now the crowd sees a 3 and then a 5, and `Arena` didn't change at all.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var duel = new Duel(new FixedDice([2, 5]));
                duel.Swing();
                duel.Swing();
                duel.Swing();

                interface IDice
                {
                    int Roll();
                }

                class FixedDice(int[] rolls) : IDice
                {
                    private int _next;

                    public int Roll()
                    {
                        int roll = rolls[_next % rolls.Length];
                        _next++;
                        return roll;
                    }
                }

                class Duel(IDice dice)
                {
                    public void Swing() => Console.WriteLine(dice.Roll() >= 4 ? "Hit" : "Miss");
                }
                """,
                "What does this print?",
                ["Miss, Hit, Miss", "Miss, Hit, then a crash because the rolls ran out", "Miss, Hit, Hit", "Hit, Miss, Hit"],
                0,
                "The rolls are 2, 5, then 2 again, because _next % rolls.Length wraps back to the start. Only 5 reaches 4 or more."),
            new PredictQuestion(
                """
                ICombatLog log = new CountingLog();
                log.Write("The bat squeaks.");
                Console.WriteLine(log.Count);

                interface ICombatLog
                {
                    void Write(string message);
                }

                class CountingLog : ICombatLog
                {
                    public int Count { get; private set; }

                    public void Write(string message) => Count++;
                }
                """,
                "What happens?",
                ["Error CS1061: ICombatLog doesn't contain a definition for Count", "It prints 1", "It prints 0", "Error CS0144: you can't create an ICombatLog"],
                0,
                "The variable's type is ICombatLog, and ICombatLog only promises Write. To read Count, keep a variable of type CountingLog, for example with var."),
            new PredictQuestion(
                """
                IDice dice = new LoadedDice(6);
                LoadedDice loaded = dice;
                Console.WriteLine(loaded.Roll());

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int value) : IDice
                {
                    public int Roll() => value;
                }
                """,
                "What happens?",
                ["Error CS0266: an IDice isn't automatically a LoadedDice", "It prints 6", "Error CS0144: you can't create an IDice", "Error CS0535: LoadedDice doesn't implement IDice"],
                0,
                "Every LoadedDice is an IDice, but not every IDice is a LoadedDice. Going back from the interface to the class needs a cast or an is pattern, and usually it's a sign you should have kept working through the interface."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask for the interface",
                Prompt = "The first line fails with **CS1503: Argument 1: cannot convert from 'LoadedDice' to 'FixedDice'**, because `Duel` asks for one particular class. Change its constructor parameter so it takes any `IDice`. The program should print `Roll: 6`, `Roll: 1` and `Roll: 4`.",
                StarterCode = """
                    var duel = new Duel(new LoadedDice(6));
                    duel.Attack();
                    var practice = new Duel(new FixedDice([1, 4]));
                    practice.Attack();
                    practice.Attack();

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int value) : IDice
                    {
                        public int Roll() => value;
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }

                    class Duel(FixedDice dice)
                    {
                        public void Attack() => Console.WriteLine($"Roll: {dice.Roll()}");
                    }
                    """,
                ExpectedOutput = "Roll: 6\nRoll: 1\nRoll: 4",
                MustContain = ["class Duel(IDice dice)"],
                Hint = "One word changes, in Duel's primary constructor. Duel only calls Roll, and every IDice has that.",
                Solution = """
                    var duel = new Duel(new LoadedDice(6));
                    duel.Attack();
                    var practice = new Duel(new FixedDice([1, 4]));
                    practice.Attack();
                    practice.Attack();

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int value) : IDice
                    {
                        public int Roll() => value;
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }

                    class Duel(IDice dice)
                    {
                        public void Attack() => Console.WriteLine($"Roll: {dice.Roll()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "A log that counts",
                Prompt = "Write a class `CountingLog` that implements `ICombatLog`. Instead of printing, it adds 1 to a public `Count` property each time `Write` is called. Outside code may read `Count` but not change it. The program should print `Messages: 3`.",
                StarterCode = """
                    var log = new CountingLog();
                    var fight = new Fight(log);
                    fight.Hit("boar", 11);
                    fight.Hit("boar", 9);
                    fight.Hit("boar", 14);
                    Console.WriteLine($"Messages: {log.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"You hit the {target} for {damage}.");
                    }

                    // Write the CountingLog class here.
                    """,
                ExpectedOutput = "Messages: 3",
                MustContain = ["class CountingLog : ICombatLog"],
                Hint = "Give it public int Count { get; private set; } and a public Write(string message) that does Count++.",
                Solution = """
                    var log = new CountingLog();
                    var fight = new Fight(log);
                    fight.Hit("boar", 11);
                    fight.Hit("boar", 9);
                    fight.Hit("boar", 14);
                    Console.WriteLine($"Messages: {log.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"You hit the {target} for {damage}.");
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Pass it in",
                Prompt = "`Fight` creates its own `ConsoleLog`, so nobody can give it a different one, and the first line doesn't compile. Remove the field and give `Fight` a primary constructor that takes an `ICombatLog log`, then write through it. The program should print `[combat] The ghoul takes 15 damage.`",
                StarterCode = """
                    var fight = new Fight(new BracketLog());
                    fight.Hit("ghoul", 15);

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class BracketLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine($"[combat] {message}");
                    }

                    class Fight
                    {
                        private readonly ICombatLog _log = new ConsoleLog();

                        public void Hit(string target, int damage) => _log.Write($"The {target} takes {damage} damage.");
                    }
                    """,
                ExpectedOutput = "[combat] The ghoul takes 15 damage.",
                MustContain = ["class Fight(ICombatLog log)"],
                MustNotContain = ["new ConsoleLog()"],
                Hint = "Write class Fight(ICombatLog log), delete the _log field, and call log.Write in Hit.",
                Solution = """
                    var fight = new Fight(new BracketLog());
                    fight.Hit("ghoul", 15);

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class BracketLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine($"[combat] {message}");
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Swap the weapon",
                Prompt = "`Hero` only works with a `Sword`, so equipping the bow fails with **CS1503**. Change the field and both parameters to `IWeapon` so the hero can carry anything that's a weapon. The program should print `Ayla slashes for 8.` and then `Ayla shoots for 6.`",
                StarterCode = """
                    var hero = new Hero("Ayla", new Sword());
                    hero.Attack();
                    hero.Equip(new Bow());
                    hero.Attack();

                    interface IWeapon
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Sword : IWeapon
                    {
                        public string Verb => "slashes";
                        public int Damage => 8;
                    }

                    class Bow : IWeapon
                    {
                        public string Verb => "shoots";
                        public int Damage => 6;
                    }

                    class Hero(string name, Sword weapon)
                    {
                        private Sword _weapon = weapon;

                        public void Equip(Sword newWeapon) => _weapon = newWeapon;

                        public void Attack() => Console.WriteLine($"{name} {_weapon.Verb} for {_weapon.Damage}.");
                    }
                    """,
                ExpectedOutput = "Ayla slashes for 8.\nAyla shoots for 6.",
                MustContain = ["IWeapon _weapon", "Equip(IWeapon newWeapon)", "Hero(string name, IWeapon weapon)"],
                Hint = "Sword appears three times inside Hero: the constructor parameter, the field and Equip's parameter. Hero only uses Verb and Damage, which every IWeapon has.",
                Solution = """
                    var hero = new Hero("Ayla", new Sword());
                    hero.Attack();
                    hero.Equip(new Bow());
                    hero.Attack();

                    interface IWeapon
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Sword : IWeapon
                    {
                        public string Verb => "slashes";
                        public int Damage => 8;
                    }

                    class Bow : IWeapon
                    {
                        public string Verb => "shoots";
                        public int Damage => 6;
                    }

                    class Hero(string name, IWeapon weapon)
                    {
                        private IWeapon _weapon = weapon;

                        public void Equip(IWeapon newWeapon) => _weapon = newWeapon;

                        public void Attack() => Console.WriteLine($"{name} {_weapon.Verb} for {_weapon.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Write the scripted dice",
                Prompt = "Write a class `FixedDice` that implements `IDice`. It's built from an array of rolls and hands them out in order, starting again from the first when it runs out. The program should print `5: hit`, `1: miss`, `3: hit` and `5: hit`.",
                StarterCode = """
                    var duel = new Duel(new FixedDice([5, 1, 3]));
                    for (int i = 0; i < 4; i++)
                    {
                        duel.Swing();
                    }

                    interface IDice
                    {
                        int Roll();
                    }

                    class Duel(IDice dice)
                    {
                        public void Swing()
                        {
                            int roll = dice.Roll();
                            Console.WriteLine(roll >= 3 ? $"{roll}: hit" : $"{roll}: miss");
                        }
                    }

                    // Write FixedDice here.
                    """,
                ExpectedOutput = "5: hit\n1: miss\n3: hit\n5: hit",
                MustContain = ["class FixedDice"],
                Hint = "A primary constructor can take the int[] rolls. Keep a private int _next, return rolls[_next % rolls.Length], then add 1 to _next.",
                Solution = """
                    var duel = new Duel(new FixedDice([5, 1, 3]));
                    for (int i = 0; i < 4; i++)
                    {
                        duel.Swing();
                    }

                    interface IDice
                    {
                        int Roll();
                    }

                    class Duel(IDice dice)
                    {
                        public void Swing()
                        {
                            int roll = dice.Roll();
                            Console.WriteLine(roll >= 3 ? $"{roll}: hit" : $"{roll}: miss");
                        }
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Stop peeking",
                Prompt = """
                    `Arena.Describe` peeks behind the interface with `is`, so it doesn't recognise the scripted dice and prints `Unknown dice`. Let each kind of dice describe itself instead:

                    - Add `string Describe();` to `IDice`.
                    - Implement it in both classes. Loaded dice say `Loaded dice: always 6` (using their value) and scripted dice say `Scripted dice: 3 rolls` (using how many rolls they hold).
                    - Make `Arena.Describe` just ask the dice, with no `is` checks.

                    The program should print `Loaded dice: always 6` and `Scripted dice: 3 rolls`.
                    """,
                StarterCode = """
                    IDice[] dice = [new LoadedDice(6), new FixedDice([2, 4, 6])];
                    foreach (IDice die in dice)
                    {
                        Console.WriteLine(Arena.Describe(die));
                    }

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int value) : IDice
                    {
                        public int Value => value;

                        public int Roll() => value;
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }

                    static class Arena
                    {
                        public static string Describe(IDice dice)
                        {
                            if (dice is LoadedDice loaded)
                            {
                                return $"Loaded dice: always {loaded.Value}";
                            }

                            return "Unknown dice";
                        }
                    }
                    """,
                ExpectedOutput = "Loaded dice: always 6\nScripted dice: 3 rolls",
                MustContain = ["string Describe();"],
                MustNotContain = ["is LoadedDice", "is FixedDice"],
                Hint = "Each class knows its own details: LoadedDice has value, FixedDice has rolls.Length. Once IDice promises Describe, Arena.Describe can be one line: => dice.Describe();",
                Solution = """
                    IDice[] dice = [new LoadedDice(6), new FixedDice([2, 4, 6])];
                    foreach (IDice die in dice)
                    {
                        Console.WriteLine(Arena.Describe(die));
                    }

                    interface IDice
                    {
                        int Roll();
                        string Describe();
                    }

                    class LoadedDice(int value) : IDice
                    {
                        public int Roll() => value;

                        public string Describe() => $"Loaded dice: always {value}";
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }

                        public string Describe() => $"Scripted dice: {rolls.Length} rolls";
                    }

                    static class Arena
                    {
                        public static string Describe(IDice dice) => dice.Describe();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two logs at once",
                Prompt = "Write a class `BothLogs` that implements `ICombatLog` and is built from two other `ICombatLog`s. Its `Write` passes each message on to both of them. `Fight` doesn't change at all. The program should print `The bandit takes 10 damage.`, `The bandit takes 7 damage.` and `Counted: 2`.",
                StarterCode = """
                    var counter = new CountingLog();
                    var fight = new Fight(new BothLogs(new ConsoleLog(), counter));
                    fight.Hit("bandit", 10);
                    fight.Hit("bandit", 7);
                    Console.WriteLine($"Counted: {counter.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }

                    // Write BothLogs here.
                    """,
                ExpectedOutput = "The bandit takes 10 damage.\nThe bandit takes 7 damage.\nCounted: 2",
                MustContain = ["class BothLogs"],
                Hint = "Use a primary constructor: class BothLogs(ICombatLog first, ICombatLog second) : ICombatLog. Write calls first.Write(message), then second.Write(message).",
                Solution = """
                    var counter = new CountingLog();
                    var fight = new Fight(new BothLogs(new ConsoleLog(), counter));
                    fight.Hit("bandit", 10);
                    fight.Hit("bandit", 7);
                    Console.WriteLine($"Counted: {counter.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }

                    class BothLogs(ICombatLog first, ICombatLog second) : ICombatLog
                    {
                        public void Write(string message)
                        {
                            first.Write(message);
                            second.Write(message);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight you can replay",
                Prompt = """
                    Write `class Battle(IDice dice, ICombatLog log)` with a public method `Run(int wolfHealth)`. It fights a wolf in rounds until the wolf's health reaches 0:

                    - Each round, roll the dice. The damage is the roll times 3, and health never goes below 0.
                    - Each round, write `Round 1: you roll 4 and deal 12. Wolf health: 28` (with that round's numbers) to the log.
                    - When the wolf is down, write `The wolf falls after 4 rounds.` (with the real count) to the log.

                    Everything must go through the log, never straight to the console: the second battle uses a counting log, so nothing from it should be printed. The whole program should print:

                    ```
                    Round 1: you roll 4 and deal 12. Wolf health: 28
                    Round 2: you roll 2 and deal 6. Wolf health: 22
                    Round 3: you roll 6 and deal 18. Wolf health: 4
                    Round 4: you roll 4 and deal 12. Wolf health: 0
                    The wolf falls after 4 rounds.
                    Replay logged 3 lines.
                    ```
                    """,
                StarterCode = """
                    new Battle(new FixedDice([4, 2, 6]), new ConsoleLog()).Run(40);

                    var counter = new CountingLog();
                    new Battle(new FixedDice([6]), counter).Run(30);
                    Console.WriteLine($"Replay logged {counter.Count} lines.");

                    interface IDice
                    {
                        int Roll();
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    // Write the Battle class here.
                    """,
                ExpectedOutput = "Round 1: you roll 4 and deal 12. Wolf health: 28\nRound 2: you roll 2 and deal 6. Wolf health: 22\nRound 3: you roll 6 and deal 18. Wolf health: 4\nRound 4: you roll 4 and deal 12. Wolf health: 0\nThe wolf falls after 4 rounds.\nReplay logged 3 lines.",
                MustContain = ["class Battle(IDice dice, ICombatLog log)"],
                Hint = "Keep a round counter and loop while wolfHealth > 0. Inside: add 1 to the round, roll, work out the damage, lower the health with Math.Max(0, ...), then log.Write the line. After the loop, log.Write the closing line.",
                Solution = """
                    new Battle(new FixedDice([4, 2, 6]), new ConsoleLog()).Run(40);

                    var counter = new CountingLog();
                    new Battle(new FixedDice([6]), counter).Run(30);
                    Console.WriteLine($"Replay logged {counter.Count} lines.");

                    interface IDice
                    {
                        int Roll();
                    }

                    class FixedDice(int[] rolls) : IDice
                    {
                        private int _next;

                        public int Roll()
                        {
                            int roll = rolls[_next % rolls.Length];
                            _next++;
                            return roll;
                        }
                    }

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Battle(IDice dice, ICombatLog log)
                    {
                        public void Run(int wolfHealth)
                        {
                            int round = 0;
                            while (wolfHealth > 0)
                            {
                                round++;
                                int roll = dice.Roll();
                                int damage = roll * 3;
                                wolfHealth = Math.Max(0, wolfHealth - damage);
                                log.Write($"Round {round}: you roll {roll} and deal {damage}. Wolf health: {wolfHealth}");
                            }

                            log.Write($"The wolf falls after {round} rounds.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.9.d1",
                Prompt = "This should print `Messages: 2`. The compiler says **CS1061: 'ICombatLog' does not contain a definition for 'Count'**. `Fight` is right to ask only for an `ICombatLog`, but the top-level code needs the counting log's extra member.",
                BrokenCode = """
                    ICombatLog log = new CountingLog();
                    var fight = new Fight(log);
                    fight.Hit("spider", 6);
                    fight.Hit("spider", 8);
                    Console.WriteLine($"Messages: {log.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }
                    """,
                ExpectedOutput = "Messages: 2",
                Hint = "Change the type of the variable on the first line. A CountingLog can still be passed to Fight, because it is an ICombatLog.",
                Solution = """
                    var log = new CountingLog();
                    var fight = new Fight(log);
                    fight.Hit("spider", 6);
                    fight.Hit("spider", 8);
                    Console.WriteLine($"Messages: {log.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.9.d2",
                Prompt = "This should print only `Logged: 2`. Instead, both hits are printed and the count says 0. `Fight` is handed a log, but it isn't using it.",
                BrokenCode = """
                    var counter = new CountingLog();
                    var fight = new Fight(counter);
                    fight.Hit("rat", 3);
                    fight.Hit("rat", 4);
                    Console.WriteLine($"Logged: {counter.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => new ConsoleLog().Write($"The {target} takes {damage} damage.");
                    }
                    """,
                ExpectedOutput = "Logged: 2",
                Hint = "Look at Hit. It makes a brand-new ConsoleLog every time instead of writing to the log it was given.",
                Solution = """
                    var counter = new CountingLog();
                    var fight = new Fight(counter);
                    fight.Hit("rat", 3);
                    fight.Hit("rat", 4);
                    Console.WriteLine($"Logged: {counter.Count}");

                    interface ICombatLog
                    {
                        void Write(string message);
                    }

                    class ConsoleLog : ICombatLog
                    {
                        public void Write(string message) => Console.WriteLine(message);
                    }

                    class CountingLog : ICombatLog
                    {
                        public int Count { get; private set; }

                        public void Write(string message) => Count++;
                    }

                    class Fight(ICombatLog log)
                    {
                        public void Hit(string target, int damage) => log.Write($"The {target} takes {damage} damage.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does programming to an interface mean?",
                null,
                ["Typing fields, parameters and return values as the interface the code needs", "Writing every class as an interface", "Only ever calling methods through interfaces you wrote yourself", "Never using the new keyword anywhere"],
                0,
                "Code that asks for an interface works with any class that implements it, including ones written later."),
            new QuizQuestion(
                "`class Battle(IDice dice)` receives its dice instead of creating them. What is this called?",
                null,
                ["Constructor injection", "Inheritance", "Explicit implementation", "Downcasting"],
                0,
                "The objects a class depends on are passed in through its constructor, so the choice of class is made outside it."),
            new QuizQuestion(
                "Why test a fight with a scripted FixedDice?",
                null,
                ["The rolls are the same every run, so the output can be checked", "Scripted dice make the program faster", "Random dice can't implement IDice", "The compiler requires one for every interface"],
                0,
                "A scripted implementation keeps the real rules but removes the chance, so the fight is repeatable."),
            new QuizQuestion(
                "A method takes an `ICombatLog log`. Which of these can be passed to it?",
                null,
                ["An object of any class that implements ICombatLog", "Only a ConsoleLog", "Only objects created inside the method", "Any object at all"],
                0,
                "The parameter promises nothing more than ICombatLog, so every implementation fits."),
            new QuizQuestion(
                "What's wrong with checking `if (dice is LoadedDice loaded)` inside Arena?",
                null,
                ["It ties Arena to one class again, so new kinds of dice are missed", "is can't be used with interfaces", "It's error CS0144", "Nothing: it's the recommended way to use an interface"],
                0,
                "If every kind of dice should offer something, add it to the interface and let each class answer for itself."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.9.c1", "What does programming to an interface mean?", "Fields, parameters and return types use the interface the code needs, so any class that implements it can be plugged in."),
            new RecapCard("2.8.9.c2", "What is constructor injection?", "Passing a class the objects it depends on through its constructor, like class Duel(IDice dice), instead of creating them inside with new."),
            new RecapCard("2.8.9.c3", "Why use scripted dice in a fight?", "The same rolls come every run, so the fight is repeatable and its output can be checked."),
            new RecapCard("2.8.9.c4", "Where should the concrete classes be chosen?", "In one place, near the start of the program. Everything else asks only for interfaces."),
        ],
    };

    private static LessonContent InterfaceSegregation() => new()
    {
        LessonId = "2.8.10",
        Concept = """
            An interface is a promise, and a big interface is a big promise. Sometimes a class can't keep all of it.

            ```
            interface IWorldObject
            {
                string Talk();
                int PriceOf(string item);
                void Open();
            }
            ```

            A merchant can talk and trade, but you can't open her. A chest can be opened, but it can't talk. Each class still has to provide every member, so it fills the gaps with something false:

            ```
            public string Talk() => throw new NotImplementedException();
            ```

            That compiles. Then one day the dialogue screen calls `Talk` on a chest, and the game crashes. The compiler couldn't warn you, because the chest promised it could talk.

            **The interface segregation principle** says no class should be forced to implement members it doesn't use, and no code should depend on members it doesn't call. Instead of one big interface, write several small **role interfaces**, each describing one job:

            ```
            interface ITalker { string Talk(); }
            interface ITrader { int PriceOf(string item); }
            interface IOpenable { void Open(); }
            ```

            Now a chest is an `IOpenable` and nothing more, and a merchant is an `ITalker` and an `ITrader`. Every promise is one the class can keep.

            **An everyday picture.** A notice asking for "a cook, blacksmith, healer and bard, all in one" gets no honest applicants. Four notices, one per job, find the right person for each.

            **Signs an interface is too big:**

            - Members that throw `NotImplementedException` or `NotSupportedException`.
            - Methods left empty, quietly doing nothing.
            - Flags like `bool CanTrade { get; }` that callers must check before calling.
            - Callers that only ever use one or two of its members.

            **Split by what callers need.** The shop screen needs an `ITrader`. The dialogue screen needs an `ITalker`. Each asks for exactly that, as in lesson 2.8.9.

            **Combine roles that always go together.** An interface can inherit other interfaces, and its body can be empty:

            ```
            interface IMerchant : ITalker, ITrader
            {
            }
            ```

            A class that implements `IMerchant` must provide both roles' members, and it can be passed anywhere an `ITalker` or an `ITrader` is wanted. The class has to name the interface, though: C# never decides that a class implements an interface just because the members match.

            **Don't overdo it.** One interface per method, for everything, scatters ideas that belong together. Keep members together when callers always use them together.

            This is the "I" in SOLID. Lesson 2.17.4 comes back to it with bigger designs.

            **The errors to know:**

            - **NotImplementedException** at run time: a class was forced to promise something it can't do. Split the interface.
            - **CS0535**: a class names a role but misses one of its members. Name only the roles a class can really play: then using a chest as an `ITalker` is a compile-time error, not a crash.
            - **CS1503**: Argument 1: cannot convert from 'Merchant' to 'IMerchant'. The class has the right members but doesn't name the interface.
            """,
        UnderTheHood = """
            **Roles cost nothing per object.** An object's memory holds a small header, a pointer to its type, and its fields. Implementing five interfaces instead of one doesn't add a byte to each object. The list of interfaces, and which methods fill them, is stored once, with the type.

            **What `throw new NotImplementedException()` really does.** The method compiles to "create an exception object and throw it". The compiler is satisfied, because a method that always throws never has to return a value. That's exactly the trouble: the promise looks kept until the moment someone relies on it. Use `NotImplementedException` only for work in progress that you'll finish soon. When an object will never support an operation, .NET's convention is `NotSupportedException`.

            **A fat interface inside .NET.** Arrays implement `IList<T>`, a collection interface you'll meet properly in unit 3.4. `IList<T>` includes `Add`, but an array's length is fixed. So this compiles, then throws `NotSupportedException` when `Add` runs:

            ```
            IList<string> bag = new string[] { "rope", "torch" };
            bag.Add("map");
            ```

            .NET later added smaller interfaces, such as `IReadOnlyList<T>`, that promise only reading, which arrays can really do. It's the same lesson, learned by the people who designed the library.

            **Role checks are honest.** `thing is ITrader trader` asks the runtime whether the object's class implements `ITrader`, and the answer comes from the type itself. With a `CanTrade` flag, the type system knows nothing, and you rely on every class setting its flag correctly forever.
            """,
        Examples =
        [
            new WorkedExample(
                "A fat interface forces false promises",
                """
                var chest = new Chest();
                chest.Open();
                Console.WriteLine($"Open: {chest.IsOpen}");

                interface IWorldObject
                {
                    string Talk();
                    int PriceOf(string item);
                    void Open();
                }

                class Chest : IWorldObject
                {
                    public bool IsOpen { get; private set; }

                    public void Open() => IsOpen = true;

                    public string Talk() => throw new NotImplementedException("Chests can't talk.");

                    public int PriceOf(string item) => throw new NotImplementedException("Chests don't trade.");
                }
                """,
                """
                This prints `Open: True`. It works, for now.

                - `IWorldObject` bundles three jobs. `Chest` can only do one of them.
                - To compile, `Chest` must still write `Talk` and `PriceOf`. Both throw a `NotImplementedException`, which is a promise the chest can't keep.
                - Nothing goes wrong until someone calls one of them.

                Add `Console.WriteLine(chest.Talk());` as the last top-level line and run it. The program crashes with a `NotImplementedException` whose message is `Chests can't talk.` The compiler had no chance to stop you, because `Chest` claimed it could talk.
                """),
            new WorkedExample(
                "Small roles, honest promises",
                """
                IOpenable[] openables = [new Chest(), new Door()];
                foreach (IOpenable thing in openables)
                {
                    Console.WriteLine(thing.Open());
                }

                ITalker[] talkers = [new Merchant(), new Guard()];
                foreach (ITalker talker in talkers)
                {
                    Console.WriteLine(talker.Talk());
                }

                interface IOpenable
                {
                    string Open();
                }

                interface ITalker
                {
                    string Talk();
                }

                interface ITrader
                {
                    int PriceOf(string item);
                }

                class Chest : IOpenable
                {
                    public string Open() => "The chest creaks open.";
                }

                class Door : IOpenable
                {
                    public string Open() => "The door swings inward.";
                }

                class Merchant : ITalker, ITrader
                {
                    public string Talk() => "Fine wares, fair prices!";

                    public int PriceOf(string item) => item == "rope" ? 2 : 10;
                }

                class Guard : ITalker
                {
                    public string Talk() => "Keep your blade sheathed in town.";
                }
                """,
                """
                This prints `The chest creaks open.`, `The door swings inward.`, `Fine wares, fair prices!` and `Keep your blade sheathed in town.`

                - Each interface is one role. No class implements a member it can't honestly provide.
                - `Merchant` plays two roles, so it lists two interfaces. `Guard` plays one.
                - Each loop asks only for the role it uses. The talkers loop couldn't call `Open` even by mistake.

                Try putting `new Chest()` into the `talkers` array. The compiler refuses straight away, because a chest isn't an `ITalker`. That's the safety the fat interface took away.
                """),
            new WorkedExample(
                "Combining roles that go together",
                """
                var shop = new ShopScreen(new Merchant());
                shop.Show("rope");
                shop.Show("lantern");

                interface ITalker
                {
                    string Talk();
                }

                interface ITrader
                {
                    int PriceOf(string item);
                }

                interface IMerchant : ITalker, ITrader
                {
                }

                class Merchant : IMerchant
                {
                    public string Talk() => "Welcome, traveller.";

                    public int PriceOf(string item) => item == "rope" ? 2 : 15;
                }

                class ShopScreen(IMerchant merchant)
                {
                    public void Show(string item)
                    {
                        Console.WriteLine(merchant.Talk());
                        Console.WriteLine($"{item}: {merchant.PriceOf(item)} gold");
                    }
                }
                """,
                """
                This prints `Welcome, traveller.`, `rope: 2 gold`, `Welcome, traveller.` and `lantern: 15 gold`.

                - `IMerchant` adds no members of its own. It inherits `Talk` from `ITalker` and `PriceOf` from `ITrader`.
                - `Merchant` lists only `IMerchant`, but it is also an `ITalker` and an `ITrader`, because `IMerchant` inherits both.
                - `ShopScreen` needs both jobs, so it asks for the combined role.

                Try writing `ITrader trader = new Merchant();` and printing `trader.PriceOf("rope")`. It works, because a merchant can be used wherever just a trader is wanted.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Before");
                IWorldObject chest = new Chest();
                Console.WriteLine(chest.Talk());

                interface IWorldObject
                {
                    string Talk();
                    void Open();
                }

                class Chest : IWorldObject
                {
                    public void Open()
                    {
                    }

                    public string Talk() => throw new NotImplementedException("Chests can't talk.");
                }
                """,
                "What happens?",
                ["It prints Before, then crashes with NotImplementedException", "Error CS0535, because Chest doesn't really implement Talk", "It prints Before, then Chests can't talk.", "It prints Before and nothing else"],
                0,
                "Chest has a Talk method, so the compiler is satisfied. The broken promise only shows when Talk runs and throws."),
            new PredictQuestion(
                """
                ITrader trader = new Merchant();
                Console.WriteLine(trader.PriceOf("rope"));

                interface ITalker
                {
                    string Talk();
                }

                interface ITrader
                {
                    int PriceOf(string item);
                }

                interface IMerchant : ITalker, ITrader
                {
                }

                class Merchant : IMerchant
                {
                    public string Talk() => "Welcome!";

                    public int PriceOf(string item) => 2;
                }
                """,
                "What does this print?",
                ["2", "Error CS0266, because a Merchant isn't an ITrader", "Error CS0535, because Merchant must list ITrader too", "Welcome!"],
                0,
                "IMerchant inherits ITrader, so every Merchant is an ITrader. The variable only sees PriceOf, which returns 2."),
            new PredictQuestion(
                """
                var merchant = new Merchant();
                Console.WriteLine(merchant.Talk());

                interface ITalker
                {
                    string Talk();
                }

                interface ITrader
                {
                    int PriceOf(string item);
                }

                interface IMerchant : ITalker, ITrader
                {
                }

                class Merchant : IMerchant
                {
                    public string Talk() => "Welcome!";
                }
                """,
                "What happens?",
                ["Error CS0535: Merchant doesn't implement ITrader.PriceOf", "It prints Welcome!, because IMerchant's body is empty", "It prints Welcome!, then crashes because PriceOf is missing", "Error: an interface can't have an empty body"],
                0,
                "An empty body doesn't mean an empty promise. IMerchant inherits PriceOf from ITrader, so Merchant must implement it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Split the fat interface",
                Prompt = "`IWorldObject` forces doors to talk and guards to open. Replace it with two role interfaces, `ITalker` (with `Talk`) and `IOpenable` (with `Open`). `Door` implements only `IOpenable` and `Guard` only `ITalker`, with no `NotImplementedException` left anywhere. The program should still print `The door swings open.` and `Halt! Who goes there?`",
                StarterCode = """
                    var door = new Door();
                    Console.WriteLine(door.Open());
                    var guard = new Guard();
                    Console.WriteLine(guard.Talk());

                    interface IWorldObject
                    {
                        string Talk();
                        string Open();
                    }

                    class Door : IWorldObject
                    {
                        public string Open() => "The door swings open.";
                        public string Talk() => throw new NotImplementedException("Doors can't talk.");
                    }

                    class Guard : IWorldObject
                    {
                        public string Talk() => "Halt! Who goes there?";
                        public string Open() => throw new NotImplementedException("Guards can't be opened.");
                    }
                    """,
                ExpectedOutput = "The door swings open.\nHalt! Who goes there?",
                MustContain = ["interface ITalker", "interface IOpenable", "class Door : IOpenable", "class Guard : ITalker"],
                MustNotContain = ["NotImplementedException", "IWorldObject"],
                Hint = "Write two small interfaces, each with one member. Then each class lists only the role it really plays, and its false member can go.",
                Solution = """
                    var door = new Door();
                    Console.WriteLine(door.Open());
                    var guard = new Guard();
                    Console.WriteLine(guard.Talk());

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface IOpenable
                    {
                        string Open();
                    }

                    class Door : IOpenable
                    {
                        public string Open() => "The door swings open.";
                    }

                    class Guard : ITalker
                    {
                        public string Talk() => "Halt! Who goes there?";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask for the role",
                Prompt = "`Greet` only needs someone who can talk, but it asks for an `Innkeeper`, so greeting the guard fails with **CS1503**. Change its parameter to the role it really uses. The program should print `A bed for the night? One gold.` and `Move along.`",
                StarterCode = """
                    Greet(new Innkeeper());
                    Greet(new Guard());

                    static void Greet(Innkeeper innkeeper) => Console.WriteLine(innkeeper.Talk());

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    class Innkeeper : ITalker, ITrader
                    {
                        public string Talk() => "A bed for the night? One gold.";
                        public int PriceOf(string item) => 1;
                    }

                    class Guard : ITalker
                    {
                        public string Talk() => "Move along.";
                    }
                    """,
                ExpectedOutput = "A bed for the night? One gold.\nMove along.",
                MustContain = ["Greet(ITalker"],
                Hint = "Greet calls Talk and nothing else. Which interface promises Talk?",
                Solution = """
                    Greet(new Innkeeper());
                    Greet(new Guard());

                    static void Greet(ITalker talker) => Console.WriteLine(talker.Talk());

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    class Innkeeper : ITalker, ITrader
                    {
                        public string Talk() => "A bed for the night? One gold.";
                        public int PriceOf(string item) => 1;
                    }

                    class Guard : ITalker
                    {
                        public string Talk() => "Move along.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Combine two roles",
                Prompt = "`ShopScreen` needs an `IMerchant`, which doesn't exist yet (**CS0246**). Write `interface IMerchant` that inherits `ITalker` and `ITrader` and has an empty body, then make `Merchant` implement `IMerchant` instead of the two roles. The program should print `Light for the dark roads!` and `lantern: 6 gold`.",
                StarterCode = """
                    var screen = new ShopScreen(new Merchant());
                    screen.Show("lantern");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    // Write IMerchant here.

                    class Merchant : ITalker, ITrader
                    {
                        public string Talk() => "Light for the dark roads!";
                        public int PriceOf(string item) => item == "lantern" ? 6 : 2;
                    }

                    class ShopScreen(IMerchant merchant)
                    {
                        public void Show(string item)
                        {
                            Console.WriteLine(merchant.Talk());
                            Console.WriteLine($"{item}: {merchant.PriceOf(item)} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Light for the dark roads!\nlantern: 6 gold",
                MustContain = ["interface IMerchant : ITalker, ITrader", "class Merchant : IMerchant"],
                Hint = "interface IMerchant : ITalker, ITrader followed by { }. Then change Merchant's list to just IMerchant. Matching members aren't enough on their own: the class has to name the interface.",
                Solution = """
                    var screen = new ShopScreen(new Merchant());
                    screen.Show("lantern");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    interface IMerchant : ITalker, ITrader
                    {
                    }

                    class Merchant : IMerchant
                    {
                        public string Talk() => "Light for the dark roads!";
                        public int PriceOf(string item) => item == "lantern" ? 6 : 2;
                    }

                    class ShopScreen(IMerchant merchant)
                    {
                        public void Show(string item)
                        {
                            Console.WriteLine(merchant.Talk());
                            Console.WriteLine($"{item}: {merchant.PriceOf(item)} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Just the one role",
                Prompt = "A blacksmith trades, but she's far too busy to chat. Write `class Blacksmith` that implements only `ITrader`: a `sword` costs 25 gold and anything else costs 5. The program should print `sword: 25 gold` and `nails: 5 gold`.",
                StarterCode = """
                    var shop = new ShopScreen(new Blacksmith());
                    shop.Price("sword");
                    shop.Price("nails");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    class ShopScreen(ITrader trader)
                    {
                        public void Price(string item) => Console.WriteLine($"{item}: {trader.PriceOf(item)} gold");
                    }

                    // Write the Blacksmith class here.
                    """,
                ExpectedOutput = "sword: 25 gold\nnails: 5 gold",
                MustContain = ["class Blacksmith : ITrader"],
                MustNotContain = ["Blacksmith : ITalker", "ITrader, ITalker"],
                Hint = "One public method is all ITrader asks for: public int PriceOf(string item). The conditional operator ?: picks between 25 and 5.",
                Solution = """
                    var shop = new ShopScreen(new Blacksmith());
                    shop.Price("sword");
                    shop.Price("nails");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    class ShopScreen(ITrader trader)
                    {
                        public void Price(string item) => Console.WriteLine($"{item}: {trader.PriceOf(item)} gold");
                    }

                    class Blacksmith : ITrader
                    {
                        public int PriceOf(string item) => item == "sword" ? 25 : 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "No more CanTrade",
                Prompt = """
                    Every villager has to answer `CanTrade` and `PriceOf`, even the farmer who sells nothing. Make trading a role:

                    - Remove `CanTrade` and `PriceOf` from `IVillager`, so it only has `Name`.
                    - Write `interface ITrader` with `int PriceOf(string item);`. Only `Grocer` implements it.
                    - In the loop, check the role with `is ITrader trader` instead of the flag.

                    The program should still print `Brenna has nothing to sell.` and `Osric sells apples for 3 gold.`
                    """,
                StarterCode = """
                    IVillager[] villagers = [new Farmer(), new Grocer()];
                    foreach (IVillager villager in villagers)
                    {
                        if (villager.CanTrade)
                        {
                            Console.WriteLine($"{villager.Name} sells apples for {villager.PriceOf("apple")} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"{villager.Name} has nothing to sell.");
                        }
                    }

                    interface IVillager
                    {
                        string Name { get; }
                        bool CanTrade { get; }
                        int PriceOf(string item);
                    }

                    class Farmer : IVillager
                    {
                        public string Name => "Brenna";
                        public bool CanTrade => false;
                        public int PriceOf(string item) => 0;
                    }

                    class Grocer : IVillager
                    {
                        public string Name => "Osric";
                        public bool CanTrade => true;
                        public int PriceOf(string item) => 3;
                    }
                    """,
                ExpectedOutput = "Brenna has nothing to sell.\nOsric sells apples for 3 gold.",
                MustContain = ["interface ITrader", "is ITrader"],
                MustNotContain = ["CanTrade"],
                Hint = "Grocer becomes class Grocer : IVillager, ITrader. In the loop, if (villager is ITrader trader) gives you a trader variable to call PriceOf on.",
                Solution = """
                    IVillager[] villagers = [new Farmer(), new Grocer()];
                    foreach (IVillager villager in villagers)
                    {
                        if (villager is ITrader trader)
                        {
                            Console.WriteLine($"{villager.Name} sells apples for {trader.PriceOf("apple")} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"{villager.Name} has nothing to sell.");
                        }
                    }

                    interface IVillager
                    {
                        string Name { get; }
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    class Farmer : IVillager
                    {
                        public string Name => "Brenna";
                    }

                    class Grocer : IVillager, ITrader
                    {
                        public string Name => "Osric";
                        public int PriceOf(string item) => 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Only what the compass needs",
                Prompt = """
                    `CompassScreen` only uses a name and a zone, but it asks for a whole `Hero`, so it can't show your companion (**CS1503**).

                    - Write `interface ITraveller` with two read-only string properties, `Name` and `Zone`.
                    - Make `Hero` and `Companion` implement it.
                    - Make `CompassScreen` ask for an `ITraveller`.

                    The program should print `Ayla is in Ashfen Marsh.` and `Pip is in Ashfen Marsh.`
                    """,
                StarterCode = """
                    var compass = new CompassScreen(new Hero());
                    compass.Show();
                    var follower = new CompassScreen(new Companion());
                    follower.Show();

                    class Hero
                    {
                        public string Name => "Ayla";
                        public string Zone => "Ashfen Marsh";
                        public int Gold => 40;
                        public int Level => 7;
                    }

                    class Companion
                    {
                        public string Name => "Pip";
                        public string Zone => "Ashfen Marsh";
                        public string Mood => "Curious";
                    }

                    class CompassScreen(Hero hero)
                    {
                        public void Show() => Console.WriteLine($"{hero.Name} is in {hero.Zone}.");
                    }
                    """,
                ExpectedOutput = "Ayla is in Ashfen Marsh.\nPip is in Ashfen Marsh.",
                MustContain = ["interface ITraveller", "class Hero : ITraveller", "class Companion : ITraveller", "CompassScreen(ITraveller"],
                Hint = "Inside the interface: string Name { get; } and string Zone { get; }. Both classes already have matching properties, so listing the interface is enough. Then rename the screen's parameter to suit its new type.",
                Solution = """
                    var compass = new CompassScreen(new Hero());
                    compass.Show();
                    var follower = new CompassScreen(new Companion());
                    follower.Show();

                    interface ITraveller
                    {
                        string Name { get; }
                        string Zone { get; }
                    }

                    class Hero : ITraveller
                    {
                        public string Name => "Ayla";
                        public string Zone => "Ashfen Marsh";
                        public int Gold => 40;
                        public int Level => 7;
                    }

                    class Companion : ITraveller
                    {
                        public string Name => "Pip";
                        public string Zone => "Ashfen Marsh";
                        public string Mood => "Curious";
                    }

                    class CompassScreen(ITraveller traveller)
                    {
                        public void Show() => Console.WriteLine($"{traveller.Name} is in {traveller.Zone}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gold from what has gold",
                Prompt = """
                    Chests and bandits carry gold. Wolves drop pelts, never gold, and doors drop nothing. Make carrying gold a role:

                    - Write `interface ILootable` with a read-only `int Gold` property, and make `Chest` and `Bandit` implement it.
                    - Finish `CollectGold`: for every thing that is `ILootable`, print `Looted 25 gold from the chest.` (with its own numbers and name) and add its gold to the total.

                    The program should print `Looted 25 gold from the chest.`, `Looted 12 gold from the bandit.` and `Collected 37 gold.`
                    """,
                StarterCode = """
                    IThing[] room = [new Chest(), new Wolf(), new Bandit(), new Door()];
                    int gold = CollectGold(room);
                    Console.WriteLine($"Collected {gold} gold.");

                    static int CollectGold(IThing[] things)
                    {
                        int total = 0;
                        // Add up the gold from every thing that carries some.
                        return total;
                    }

                    interface IThing
                    {
                        string Name { get; }
                    }

                    // Write ILootable here.

                    class Chest : IThing
                    {
                        public string Name => "chest";
                        public int Gold => 25;
                    }

                    class Wolf : IThing
                    {
                        public string Name => "wolf";
                    }

                    class Bandit : IThing
                    {
                        public string Name => "bandit";
                        public int Gold => 12;
                    }

                    class Door : IThing
                    {
                        public string Name => "door";
                    }
                    """,
                ExpectedOutput = "Looted 25 gold from the chest.\nLooted 12 gold from the bandit.\nCollected 37 gold.",
                MustContain = ["interface ILootable", "is ILootable"],
                Hint = "Loop with foreach over things. if (thing is ILootable lootable) lets you read lootable.Gold, and thing.Name still works because every thing is an IThing.",
                Solution = """
                    IThing[] room = [new Chest(), new Wolf(), new Bandit(), new Door()];
                    int gold = CollectGold(room);
                    Console.WriteLine($"Collected {gold} gold.");

                    static int CollectGold(IThing[] things)
                    {
                        int total = 0;
                        foreach (IThing thing in things)
                        {
                            if (thing is ILootable lootable)
                            {
                                Console.WriteLine($"Looted {lootable.Gold} gold from the {thing.Name}.");
                                total += lootable.Gold;
                            }
                        }

                        return total;
                    }

                    interface IThing
                    {
                        string Name { get; }
                    }

                    interface ILootable
                    {
                        int Gold { get; }
                    }

                    class Chest : IThing, ILootable
                    {
                        public string Name => "chest";
                        public int Gold => 25;
                    }

                    class Wolf : IThing
                    {
                        public string Name => "wolf";
                    }

                    class Bandit : IThing, ILootable
                    {
                        public string Name => "bandit";
                        public int Gold => 12;
                    }

                    class Door : IThing
                    {
                        public string Name => "door";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Break up the do-everything interface",
                Prompt = """
                    `IEntity` makes every creature talk, trade, fight and take damage, so half the methods throw. Replace it with four role interfaces and use them:

                    - `ITalker` with `string Talk();`
                    - `ITrader` with `int PriceOf(string item);`
                    - `IDamageable` with `string Name { get; }`, `int Health { get; }` and `void TakeDamage(int amount);`
                    - `IAttacker` with `int Attack();`

                    `Merchant` talks and trades. `Wolf` takes damage and attacks. `TrainingDummy` only takes damage. Delete every member a class can't really do, and change the `targets` array to `IDamageable[] targets`. No `NotImplementedException` and no `IEntity` may be left. The output stays:

                    ```
                    Potions! Fresh potions!
                    Potion: 4 gold
                    Wolf: 45 health
                    Dummy: 85 health
                    The wolf bites for 7.
                    ```
                    """,
                StarterCode = """
                    Merchant merchant = new();
                    Wolf wolf = new();
                    TrainingDummy dummy = new();

                    Console.WriteLine(merchant.Talk());
                    Console.WriteLine($"Potion: {merchant.PriceOf("potion")} gold");

                    IEntity[] targets = [wolf, dummy];
                    foreach (IEntity target in targets)
                    {
                        target.TakeDamage(15);
                        Console.WriteLine($"{target.Name}: {target.Health} health");
                    }

                    Console.WriteLine($"The wolf bites for {wolf.Attack()}.");

                    interface IEntity
                    {
                        string Name { get; }
                        int Health { get; }
                        string Talk();
                        int PriceOf(string item);
                        void TakeDamage(int amount);
                        int Attack();
                    }

                    class Merchant : IEntity
                    {
                        public string Name => "Merchant";
                        public int Health => 50;
                        public string Talk() => "Potions! Fresh potions!";
                        public int PriceOf(string item) => item == "potion" ? 4 : 10;
                        public void TakeDamage(int amount) => throw new NotImplementedException("Merchants don't fight.");
                        public int Attack() => throw new NotImplementedException("Merchants don't fight.");
                    }

                    class Wolf : IEntity
                    {
                        public string Name => "Wolf";
                        public int Health { get; private set; } = 60;
                        public string Talk() => throw new NotImplementedException("Wolves don't talk.");
                        public int PriceOf(string item) => throw new NotImplementedException("Wolves don't trade.");
                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                        public int Attack() => 7;
                    }

                    class TrainingDummy : IEntity
                    {
                        public string Name => "Dummy";
                        public int Health { get; private set; } = 100;
                        public string Talk() => throw new NotImplementedException("Dummies don't talk.");
                        public int PriceOf(string item) => throw new NotImplementedException("Dummies don't trade.");
                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                        public int Attack() => throw new NotImplementedException("Dummies don't fight back.");
                    }
                    """,
                ExpectedOutput = "Potions! Fresh potions!\nPotion: 4 gold\nWolf: 45 health\nDummy: 85 health\nThe wolf bites for 7.",
                MustContain = ["interface ITalker", "interface ITrader", "interface IDamageable", "interface IAttacker", "IDamageable[] targets"],
                MustNotContain = ["NotImplementedException", "IEntity"],
                Hint = "Write the four interfaces first. Then give each class the list of roles it really plays, such as class Wolf : IDamageable, IAttacker, and delete the members that threw. Name and Health belong to IDamageable, so Merchant doesn't need them any more.",
                Solution = """
                    Merchant merchant = new();
                    Wolf wolf = new();
                    TrainingDummy dummy = new();

                    Console.WriteLine(merchant.Talk());
                    Console.WriteLine($"Potion: {merchant.PriceOf("potion")} gold");

                    IDamageable[] targets = [wolf, dummy];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(15);
                        Console.WriteLine($"{target.Name}: {target.Health} health");
                    }

                    Console.WriteLine($"The wolf bites for {wolf.Attack()}.");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    interface IDamageable
                    {
                        string Name { get; }
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        int Attack();
                    }

                    class Merchant : ITalker, ITrader
                    {
                        public string Talk() => "Potions! Fresh potions!";
                        public int PriceOf(string item) => item == "potion" ? 4 : 10;
                    }

                    class Wolf : IDamageable, IAttacker
                    {
                        public string Name => "Wolf";
                        public int Health { get; private set; } = 60;
                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                        public int Attack() => 7;
                    }

                    class TrainingDummy : IDamageable
                    {
                        public string Name => "Dummy";
                        public int Health { get; private set; } = 100;
                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.10.d1",
                Prompt = "This should print `Rope, sturdy rope!` and `rope: 2 gold`. The compiler says **CS1503: Argument 1: cannot convert from 'Merchant' to 'IMerchant'**. `Merchant` has every member `IMerchant` asks for. Why isn't that enough?",
                BrokenCode = """
                    var screen = new ShopScreen(new Merchant());
                    screen.Show("rope");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    interface IMerchant : ITalker, ITrader
                    {
                    }

                    class Merchant
                    {
                        public string Talk() => "Rope, sturdy rope!";
                        public int PriceOf(string item) => 2;
                    }

                    class ShopScreen(IMerchant merchant)
                    {
                        public void Show(string item)
                        {
                            Console.WriteLine(merchant.Talk());
                            Console.WriteLine($"{item}: {merchant.PriceOf(item)} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Rope, sturdy rope!\nrope: 2 gold",
                Hint = "C# never guesses that a class implements an interface from its members. The class has to say so after a colon.",
                Solution = """
                    var screen = new ShopScreen(new Merchant());
                    screen.Show("rope");

                    interface ITalker
                    {
                        string Talk();
                    }

                    interface ITrader
                    {
                        int PriceOf(string item);
                    }

                    interface IMerchant : ITalker, ITrader
                    {
                    }

                    class Merchant : IMerchant
                    {
                        public string Talk() => "Rope, sturdy rope!";
                        public int PriceOf(string item) => 2;
                    }

                    class ShopScreen(IMerchant merchant)
                    {
                        public void Show(string item)
                        {
                            Console.WriteLine(merchant.Talk());
                            Console.WriteLine($"{item}: {merchant.PriceOf(item)} gold");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.10.d2",
                Prompt = "This should print `Brakka hits for 12.` and `The mule carries 40 kg.` It prints the first line, then crashes with **NotImplementedException: A mule doesn't fight.** `ICompanion` forces every companion to fight. Split fighting and carrying into their own roles, `IFighter` with `Fight` and `ICarrier` with `Carry`, and let the loop ask each companion which roles it plays.",
                BrokenCode = """
                    ICompanion[] party = [new Warrior(), new Mule()];
                    foreach (ICompanion companion in party)
                    {
                        Console.WriteLine($"{companion.Name} hits for {companion.Fight()}.");
                    }

                    interface ICompanion
                    {
                        string Name { get; }
                        int Fight();
                    }

                    class Warrior : ICompanion
                    {
                        public string Name => "Brakka";
                        public int Fight() => 12;
                    }

                    class Mule : ICompanion
                    {
                        public string Name => "The mule";
                        public int Fight() => throw new NotImplementedException("A mule doesn't fight.");
                        public int Carry() => 40;
                    }
                    """,
                ExpectedOutput = "Brakka hits for 12.\nThe mule carries 40 kg.",
                Hint = "Keep Name in ICompanion. Warrior becomes ICompanion, IFighter and Mule becomes ICompanion, ICarrier. In the loop, use is IFighter fighter and is ICarrier carrier.",
                Solution = """
                    ICompanion[] party = [new Warrior(), new Mule()];
                    foreach (ICompanion companion in party)
                    {
                        if (companion is IFighter fighter)
                        {
                            Console.WriteLine($"{companion.Name} hits for {fighter.Fight()}.");
                        }

                        if (companion is ICarrier carrier)
                        {
                            Console.WriteLine($"{companion.Name} carries {carrier.Carry()} kg.");
                        }
                    }

                    interface ICompanion
                    {
                        string Name { get; }
                    }

                    interface IFighter
                    {
                        int Fight();
                    }

                    interface ICarrier
                    {
                        int Carry();
                    }

                    class Warrior : ICompanion, IFighter
                    {
                        public string Name => "Brakka";
                        public int Fight() => 12;
                    }

                    class Mule : ICompanion, ICarrier
                    {
                        public string Name => "The mule";
                        public int Carry() => 40;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the interface segregation principle say?",
                null,
                ["No class should be forced to implement members it doesn't use", "Every class should implement exactly one interface", "Interfaces should never inherit other interfaces", "Each interface must have exactly one member"],
                0,
                "Small role interfaces let every class make only promises it can keep, and let every caller ask for only what it uses."),
            new QuizQuestion(
                "A class contains `public void Fly() => throw new NotImplementedException();` only because its interface demands Fly. What does that suggest?",
                null,
                ["The interface is too big: split out a role the class can honestly play", "The class should be made abstract", "Fly should be marked override", "Nothing: this is the normal way to implement an interface"],
                0,
                "A member that can only throw is a promise the class can't keep. That's the clearest sign of a fat interface."),
            new QuizQuestion(
                "Why does `interface IMerchant : ITalker, ITrader { }` make sense with an empty body?",
                null,
                ["It inherits every member of ITalker and ITrader, so it still promises both", "Empty interfaces are filled in by the compiler", "It's an error: interfaces need at least one member", "It means a class can implement either ITalker or ITrader"],
                0,
                "A class implementing IMerchant must provide Talk and PriceOf, and can be used as an ITalker or an ITrader."),
            new QuizQuestion(
                "`class Merchant` has public Talk and PriceOf methods but doesn't list IMerchant. Can you pass a Merchant where an IMerchant is wanted?",
                null,
                ["No: a class has to name the interface, matching members aren't enough", "Yes, because the members match", "Yes, but only through a cast", "Only if IMerchant has an empty body"],
                0,
                "C# interfaces are opt-in. Without : IMerchant, passing one is error CS1503."),
            new QuizQuestion(
                "Arrays implement `IList<T>`. What happens when you call Add on an array through an `IList<string>` variable?",
                null,
                ["It throws NotSupportedException, because arrays can't grow", "The array grows by one", "Error CS0535 at compile time", "Error CS1061 at compile time"],
                0,
                "IList<T> promises more than arrays can do. It's a fat interface inside .NET itself."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.10.c1", "What is the interface segregation principle?", "Prefer small role interfaces, so no class is forced to implement members it doesn't use and no code depends on members it doesn't call."),
            new RecapCard("2.8.10.c2", "Signs an interface is too big", "Members that throw NotImplementedException, empty methods, CanX flags, and callers that use only a few of its members."),
            new RecapCard("2.8.10.c3", "How do you combine roles that always go together?", "Interface inheritance with an empty body: interface IMerchant : ITalker, ITrader { }"),
            new RecapCard("2.8.10.c4", "NotImplementedException vs NotSupportedException", "NotImplementedException means not written yet, and shouldn't ship. NotSupportedException means this object will never do that, like Add on an array."),
        ],
    };
}
