namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.10, Interfaces: promises of what a type can do, from declaring one and implementing it, through several at
/// once, interfaces as types, choosing between an interface and an abstract class, default methods, explicit
/// implementation and small, focused interfaces, ending with a camp of things to use, equip and loot, for someone who
/// has just met polymorphism in unit 2.9. Until lesson 2.10.4, objects are kept in variables of their own class; from
/// there, interface variables, parameters and arrays carry the unit. Structs, generics and List come later, so every
/// interface here is implemented by classes, and collections are arrays.
/// </summary>
internal static class Unit_2_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        APromiseOfWhatYouCanDo(),
        ImplementingAnInterface(),
        SeveralInterfacesAtOnce(),
        InterfacesAsTypes(),
        InterfaceOrAbstractClass(),
        DefaultMethodsInInterfaces(),
        ExplicitImplementation(),
        SmallFocusedInterfaces(),
        ProjectUseEquipAndLoot(),
    ];

    private static LessonContent APromiseOfWhatYouCanDo() => new()
    {
        LessonId = "2.10.1",
        Concept = """
            In the crypt, the player types open. A door can be opened. So can a chest, a coffin and an iron gate. But they aren't one family: a chest isn't a kind of door, so the inheritance of unit 2.8 doesn't fit, and a class can only have one base class anyway. What they share isn't what they are. It's something they can do.

            An **interface** is a list of members a type promises to have. It names what the type can do, and says nothing about how. A class that makes the promise must have every member on the list, and the compiler checks that it does.

            Think of the sign in a shop window that says "Repairs done here". The smith hangs one up, and so do the tailor and the cobbler. The sign doesn't say how they repair things, or what kind of shop it is. It's a promise: bring something broken in, and it can be mended here.

            **One promise, kept by a chest:**

            ```
            var chest = new Chest();
            chest.Open();

            interface IOpenable
            {
                void Open();
            }

            class Chest : IOpenable
            {
                public void Open()
                {
                    Console.WriteLine("The chest's lid creaks open.");
                }
            }
            ```

            ```text
            The chest's lid creaks open.
            ```

            **Piece by piece:**

            - `interface IOpenable` declares an interface, much as `class` declares a class. Interface names start with a capital I, a habit every C# programmer follows, so you can tell an interface from a class at a glance. The rest of the name says what it can do: IOpenable, IUsable, ILootable.
            - `void Open();` has no body: a semicolon where the braces would be, like an abstract method in lesson 2.8.7. It says every openable thing has an Open method that takes nothing and gives nothing back. It doesn't say what Open does.
            - There's no public in front of it. Everything in an interface is public already, because a promise nobody can see is no use. You may meet code that writes public there anyway; it means the same.
            - `class Chest : IOpenable` makes the promise. The colon looks like inheritance, but here read it as "promises to be". The compiler then checks that Chest has a public Open that matches, and won't build the program until it does. Lesson 2.10.2 is all about keeping a promise like this.
            - Chest's Open has a body. That's the how, and it belongs to the class.

            **Properties too.** An interface can promise properties as well as methods. `string Name { get; }` promises a Name you can read; `int Gold { get; set; }` promises a Gold you can read and set. In an interface, `{ get; }` isn't an auto-property: it only lists the accessors every class must have.

            **Many classes, one promise.** A Door can make the same promise, with an Open of its own that swings the door inward. Each class keeps it in its own way. Lesson 2.10.4 shows the payoff: code that can open anything openable, without knowing or caring what it is.

            **The rules:**

            1. Write interface, a name that starts with I, and braces.
            2. Inside, list methods and properties with no bodies: a method ends with a semicolon, and a property lists `{ get; }` or `{ get; set; }`.
            3. Leave out public: interface members are public already.
            4. An interface holds no data for its objects: no fields, and no constructors to fill them.
            5. You can't make an interface with new. Make an object of a class that keeps its promise.
            6. A class makes the promise with a colon, as in `class Chest : IOpenable`, and must then have every member.

            **Common mistakes:**

            - A field in an interface, such as `int gold;`: **CS0525**, Interfaces cannot contain instance fields. Promise a property instead: `int Gold { get; }`.
            - Making one with new: `new IOpenable()` is **CS0144**, Cannot create an instance of the abstract type or interface 'IOpenable'. An interface is only a promise; there's nothing in it to make.
            - Leaving out the I. `interface Openable` compiles, but everyone who reads it will take it for a class.
            """,
        UnderTheHood = """
            When your program is compiled, an interface becomes a type of its own, just like a class. What's kept for it is only a list: each member's name and signature, with no code. A class that names the interface gets a note saying it keeps that promise, and the compiler checks, member by member, that it really does.

            Why not just let a class have two base classes? Some languages allow it, and it causes trouble. If a Hero class and a Priest class each had a Heal method of its own, a Paladin made from both would have two, and C# couldn't know which one you meant. An interface carries no fields and, so far, no code, so there's nothing to clash. That's why C# gives each class one base class but as many interfaces as it likes, which lesson 2.10.3 shows.

            .NET is full of interfaces, and you'll meet its best-known ones later: IComparable, which lets objects be sorted (unit 2.15), IEnumerable, which foreach works with (unit 3.4), and IDisposable, for things that must be closed when you're done with them (unit 4.6). Unity's own code is built with interfaces too, so in Part 5 you'll keep promises that Unity makes use of.
            """,
        Examples =
        [
            new WorkedExample(
                "One promise",
                """
                var chest = new Chest();
                chest.Open();

                interface IOpenable
                {
                    void Open();
                }

                class Chest : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The chest's lid creaks open.");
                    }
                }
                """,
                """
                This prints `The chest's lid creaks open.`

                IOpenable is the promise: anything openable has an Open method that takes nothing and returns nothing. `class Chest : IOpenable` makes that promise, and Chest's own Open keeps it. The top of the program makes a chest and opens it, like any other object.

                **Try this:** rename Chest's method to OpenLid and run it. The compiler refuses: Chest promised an Open and no longer has one. Change it back.
                """),
            new WorkedExample(
                "Two classes, one promise",
                """
                var chest = new Chest();
                var door = new Door();
                chest.Open();
                door.Open();
                door.Knock();

                interface IOpenable
                {
                    void Open();
                }

                class Chest : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The chest's lid creaks open.");
                    }
                }

                class Door : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The door swings inward.");
                    }

                    public void Knock()
                    {
                        Console.WriteLine("Your knock echoes down the hall.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The chest's lid creaks open.
                The door swings inward.
                Your knock echoes down the hall.
                ```

                Chest and Door aren't related. Neither inherits from the other, and they have no base class in common, yet both make the same promise. Each keeps it its own way: the chest's lid creaks, the door swings.

                Door also has Knock, which the interface never mentions. That's fine: an interface is the least a class must have, not the most.

                **Try this:** add a third class, `Coffin`, that promises to be IOpenable, and open one.
                """),
            new WorkedExample(
                "A promise with a property",
                """
                var gem = new Gem();
                var sword = new Sword();
                Console.WriteLine($"Gem: {gem.Price} gold");
                Console.WriteLine($"Sword: {sword.Price} gold");

                interface ISellable
                {
                    int Price { get; }
                }

                class Gem : ISellable
                {
                    public int Price { get; } = 40;
                }

                class Sword : ISellable
                {
                    public int Damage { get; } = 9;
                    public int Price => Damage * 3;
                }
                """,
                """
                This prints `Gem: 40 gold` and then `Sword: 27 gold`.

                ISellable promises one thing: a Price you can read. The gem keeps it with an auto-property that's always 40. The sword keeps it with a computed property from lesson 2.3.6: three gold for every point of damage, 9 × 3 = 27. The promise only says there's a Price to read; how each class works it out is its own business.

                **Try this:** give the sword 12 damage instead, and predict its price before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var gate = new Gate();
                var coffin = new Coffin();
                coffin.Open();
                gate.Open();

                interface IOpenable
                {
                    void Open();
                }

                class Gate : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The gate grinds upward.");
                    }
                }

                class Coffin : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The lid slides aside. Dust, and nothing more.");
                    }
                }
                """,
                "What does this print?",
                ["The lid slides aside. Dust, and nothing more. / The gate grinds upward.", "The gate grinds upward. / The lid slides aside. Dust, and nothing more.", "Nothing: IOpenable's Open has no body", "Error: two classes can't make the same promise"],
                0,
                "Each class keeps the promise with its own Open, and the statements run in order: the coffin first, then the gate. The interface's Open has no body, but it's never what runs: each object's own method is."),
            new PredictQuestion(
                """
                interface IWand
                {
                    int charges;
                    void Cast();
                }
                """,
                "What does the compiler say?",
                ["Error CS0525: an interface can't have a field", "Nothing: every wand starts with 0 charges", "Error CS0144: a wand can't be made", "Warning: charges is never used"],
                0,
                "An interface holds no data for its objects, so it can't have a field. To promise that every wand has charges, write a property: int Charges { get; }."),
            new PredictQuestion(
                """
                var thing = new IOpenable();
                thing.Open();

                interface IOpenable
                {
                    void Open();
                }
                """,
                "What happens?",
                ["Error CS0144: you can't make an interface with new", "It runs, but prints nothing", "It crashes when Open is called", "Error CS0525: IOpenable has no fields"],
                0,
                "An interface is only a promise, with nothing in it to make. You make objects of classes that keep the promise, such as new Chest()."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Write the promise",
                Prompt = """
                    This program won't run: Gate promises to be IOpenable, but there's no IOpenable yet. Declare the interface `IOpenable` with one method, `Open`, that takes nothing and returns nothing. Then the program prints:

                    ```text
                    The iron gate grinds upward.
                    ```
                    """,
                StarterCode = """
                    var gate = new Gate();
                    gate.Open();

                    // Declare IOpenable here.

                    class Gate : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The iron gate grinds upward.");
                        }
                    }
                    """,
                ExpectedOutput = "The iron gate grinds upward.",
                MustContain = ["interface IOpenable", "void Open();"],
                Hint = "An interface looks like a class with interface instead of class, and its method ends with a semicolon where the body would be.",
                Solution = """
                    var gate = new Gate();
                    gate.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Gate : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The iron gate grinds upward.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Light the torch",
                Prompt = """
                    Write an interface `ILightable` with a method `Light` that takes nothing and returns nothing. Then write a class `Torch` that promises to be ILightable, whose Light prints `The torch flares into life.`. Make a torch and light it:

                    ```text
                    The torch flares into life.
                    ```
                    """,
                ExpectedOutput = "The torch flares into life.",
                MustContain = ["interface ILightable", "void Light();", "class Torch : ILightable", ".Light();"],
                Hint = "Copy the shape of the first example: the interface with its one method, then the class with a colon and the interface's name.",
                Solution = """
                    var torch = new Torch();
                    torch.Light();

                    interface ILightable
                    {
                        void Light();
                    }

                    class Torch : ILightable
                    {
                        public void Light()
                        {
                            Console.WriteLine("The torch flares into life.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Doors and coffins",
                Prompt = """
                    Write an interface `IOpenable` with a method `Open`. Write two classes that promise to be IOpenable: `Door`, whose Open prints `The door swings inward.`, and `Coffin`, whose Open prints `The coffin lid grinds aside.`. Make one of each and open the door, then the coffin:

                    ```text
                    The door swings inward.
                    The coffin lid grinds aside.
                    ```
                    """,
                ExpectedOutput = "The door swings inward.\nThe coffin lid grinds aside.",
                MustContain = ["interface IOpenable", "class Door : IOpenable", "class Coffin : IOpenable"],
                Hint = "One interface, two classes. Each class has its own public Open with its own line.",
                Solution = """
                    var door = new Door();
                    var coffin = new Coffin();
                    door.Open();
                    coffin.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }
                    }

                    class Coffin : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The coffin lid grinds aside.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A price on everything",
                Prompt = """
                    Write an interface `ISellable` that promises a read-only int property, `Price`. Write two classes that promise to be ISellable: `Potion`, whose Price is 12, and `Shield`, whose Price is 30. Make one of each and print their prices, reading each from its Price:

                    ```text
                    Potion: 12 gold
                    Shield: 30 gold
                    ```
                    """,
                ExpectedOutput = "Potion: 12 gold\nShield: 30 gold",
                MustContain = ["interface ISellable", "int Price { get; }", "class Potion : ISellable", "class Shield : ISellable"],
                MustNotContain = ["12 gold", "30 gold"],
                Hint = "In the interface, a property is its type, its name and { get; }. In each class, an auto-property with a starting value keeps the promise.",
                Solution = """
                    var potion = new Potion();
                    var shield = new Shield();
                    Console.WriteLine($"Potion: {potion.Price} gold");
                    Console.WriteLine($"Shield: {shield.Price} gold");

                    interface ISellable
                    {
                        int Price { get; }
                    }

                    class Potion : ISellable
                    {
                        public int Price { get; } = 12;
                    }

                    class Shield : ISellable
                    {
                        public int Price { get; } = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write an interface `IUsable` that promises a read-only string property `Name` and a method `Use` that takes nothing and returns nothing. Write two classes that promise to be IUsable: `Scroll`, named `scroll of light`, whose Use prints `The scroll crumbles, and light fills the room.`, and `Herb`, named `healing herb`, whose Use prints `You chew the herb. It tastes of earth.`. Make one of each, then print each one's name and use it:

                    ```text
                    scroll of light
                    The scroll crumbles, and light fills the room.
                    healing herb
                    You chew the herb. It tastes of earth.
                    ```
                    """,
                ExpectedOutput = "scroll of light\nThe scroll crumbles, and light fills the room.\nhealing herb\nYou chew the herb. It tastes of earth.",
                MustContain = ["interface IUsable", "string Name { get; }", "void Use();", "class Scroll : IUsable", "class Herb : IUsable"],
                MustNotContain = ["WriteLine(\"scroll of light\")", "WriteLine(\"healing herb\")"],
                Hint = "The interface has two lines inside: the property with { get; } and the method with a semicolon. Each class needs a public Name with its own starting value, and a public Use.",
                Solution = """
                    var scroll = new Scroll();
                    var herb = new Herb();
                    Console.WriteLine(scroll.Name);
                    scroll.Use();
                    Console.WriteLine(herb.Name);
                    herb.Use();

                    interface IUsable
                    {
                        string Name { get; }
                        void Use();
                    }

                    class Scroll : IUsable
                    {
                        public string Name { get; } = "scroll of light";

                        public void Use()
                        {
                            Console.WriteLine("The scroll crumbles, and light fills the room.");
                        }
                    }

                    class Herb : IUsable
                    {
                        public string Name { get; } = "healing herb";

                        public void Use()
                        {
                            Console.WriteLine("You chew the herb. It tastes of earth.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A second promise",
                Prompt = """
                    Every openable thing in this crypt should be closable too. Add a method `Close` to the IOpenable interface. As soon as you do, the compiler won't accept Door or Chest until each has a Close of its own: that's the promise being checked. Give them one each, so the program prints:

                    ```text
                    The door swings inward.
                    The door thuds shut.
                    The chest's lid creaks open.
                    The chest's lid falls shut.
                    ```
                    """,
                StarterCode = """
                    var door = new Door();
                    var chest = new Chest();
                    door.Open();
                    door.Close();
                    chest.Open();
                    chest.Close();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }
                    }

                    class Chest : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }
                    }
                    """,
                ExpectedOutput = "The door swings inward.\nThe door thuds shut.\nThe chest's lid creaks open.\nThe chest's lid falls shut.",
                MustContain = ["void Close();"],
                Hint = "One new line in the interface, then a public Close in each class, shaped just like its Open.",
                Solution = """
                    var door = new Door();
                    var chest = new Chest();
                    door.Open();
                    door.Close();
                    chest.Open();
                    chest.Close();

                    interface IOpenable
                    {
                        void Open();
                        void Close();
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }

                        public void Close()
                        {
                            Console.WriteLine("The door thuds shut.");
                        }
                    }

                    class Chest : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }

                        public void Close()
                        {
                            Console.WriteLine("The chest's lid falls shut.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Traps",
                Prompt = """
                    Write an interface `ITrap` that promises a read-only int property `Damage` and a method `Spring`. Write two classes that promise to be ITrap: `SpikePit`, with 8 damage, and `PoisonDart`, with 5. Each Spring prints a line that reads the class's own Damage. Make one of each and spring them:

                    ```text
                    Spikes shoot up from the pit: 8 damage.
                    A dart hisses from the wall: 5 damage.
                    ```
                    """,
                ExpectedOutput = "Spikes shoot up from the pit: 8 damage.\nA dart hisses from the wall: 5 damage.",
                MustContain = ["interface ITrap", "int Damage { get; }", "void Spring();", "class SpikePit : ITrap", "class PoisonDart : ITrap"],
                MustNotContain = ["8 damage", "5 damage"],
                Hint = "Inside Spring, {Damage} in an interpolated string reads the class's own property.",
                Solution = """
                    var pit = new SpikePit();
                    var dart = new PoisonDart();
                    pit.Spring();
                    dart.Spring();

                    interface ITrap
                    {
                        int Damage { get; }
                        void Spring();
                    }

                    class SpikePit : ITrap
                    {
                        public int Damage { get; } = 8;

                        public void Spring()
                        {
                            Console.WriteLine($"Spikes shoot up from the pit: {Damage} damage.");
                        }
                    }

                    class PoisonDart : ITrap
                    {
                        public int Damage { get; } = 5;

                        public void Spring()
                        {
                            Console.WriteLine($"A dart hisses from the wall: {Damage} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The crypt door",
                Prompt = """
                    Write an interface `ILockable` that promises a read-only bool property `IsLocked` and a method `TryKey(string key)`. Write `class CryptDoor : ILockable`. It starts locked, kept in a private bool field, and IsLocked reads that field. TryKey unlocks it only for the key `ember`, and prints what happens.

                    Then give the player three tries. While the door is locked and fewer than three tries have been made, ask `Which key?`, read a word (trimmed and in lower case, or an empty string if there's nothing to read), and try it. At the end, print `The crypt door stands open.` if it's unlocked, or `The door stays shut.` if not. If the player types `iron`, `Bone` and `ember`, it prints:

                    ```text
                    Which key?
                    The iron key won't turn.
                    Which key?
                    The bone key won't turn.
                    Which key?
                    The key turns. Something clicks deep in the stone.
                    The crypt door stands open.
                    ```
                    """,
                ExpectedOutput = "Which key?\nThe iron key won't turn.\nWhich key?\nThe bone key won't turn.\nWhich key?\nThe key turns. Something clicks deep in the stone.\nThe crypt door stands open.",
                Input = ["iron", "Bone", "ember"],
                MustContain = ["interface ILockable", "bool IsLocked { get; }", "void TryKey(string key);", "class CryptDoor : ILockable", "Console.ReadLine()"],
                Hint = "IsLocked can be `public bool IsLocked => _locked;`. The loop's condition needs two checks joined with &&: the door is locked, and tries is less than 3.",
                Solution = """
                    var door = new CryptDoor();
                    int tries = 0;
                    while (door.IsLocked && tries < 3)
                    {
                        Console.WriteLine("Which key?");
                        string key = (Console.ReadLine() ?? "").Trim().ToLower();
                        door.TryKey(key);
                        tries++;
                    }

                    Console.WriteLine(door.IsLocked ? "The door stays shut." : "The crypt door stands open.");

                    interface ILockable
                    {
                        bool IsLocked { get; }
                        void TryKey(string key);
                    }

                    class CryptDoor : ILockable
                    {
                        private bool _locked = true;

                        public bool IsLocked => _locked;

                        public void TryKey(string key)
                        {
                            if (key == "ember")
                            {
                                _locked = false;
                                Console.WriteLine("The key turns. Something clicks deep in the stone.");
                            }
                            else
                            {
                                Console.WriteLine($"The {key} key won't turn.");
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
                Id = "2.10.1.d1",
                Prompt = "This should print `The wand crackles. 2 charges left.`, but Sharpen reports **CS0525**: Interfaces cannot contain instance fields. Fix the interface so it promises a property instead of holding a field.",
                BrokenCode = """
                    var wand = new Wand();
                    wand.Cast();

                    interface IWand
                    {
                        int charges;
                        void Cast();
                    }

                    class Wand : IWand
                    {
                        private int _charges = 3;

                        public int Charges => _charges;

                        public void Cast()
                        {
                            _charges--;
                            Console.WriteLine($"The wand crackles. {Charges} charges left.");
                        }
                    }
                    """,
                ExpectedOutput = "The wand crackles. 2 charges left.",
                Hint = "An interface can promise that there's something to read, but it can't hold the value. A property in an interface is its type, its name and { get; }. Wand already has the property to match.",
                Solution = """
                    var wand = new Wand();
                    wand.Cast();

                    interface IWand
                    {
                        int Charges { get; }
                        void Cast();
                    }

                    class Wand : IWand
                    {
                        private int _charges = 3;

                        public int Charges => _charges;

                        public void Cast()
                        {
                            _charges--;
                            Console.WriteLine($"The wand crackles. {Charges} charges left.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.1.d2",
                Prompt = "This should print `The coffin lid slides aside.`, but Sharpen reports **CS0144**: Cannot create an instance of the abstract type or interface 'IOpenable'. Fix the line that makes the object.",
                BrokenCode = """
                    var coffin = new IOpenable();
                    coffin.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Coffin : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The coffin lid slides aside.");
                        }
                    }
                    """,
                ExpectedOutput = "The coffin lid slides aside.",
                Hint = "An interface is only a promise. Which class in the program keeps it?",
                Solution = """
                    var coffin = new Coffin();
                    coffin.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Coffin : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The coffin lid slides aside.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an interface?",
                null,
                ["A list of members a type promises to have: what it can do, not how", "A class that can't be made with new, holding shared fields", "A method with no body", "The window a player sees the game in"],
                0,
                "An interface names what a type can do. Each class that makes the promise decides how."),
            new QuizQuestion(
                "Which of these can go in an interface?",
                null,
                ["A promise of a property, such as int Gold { get; }", "A field, such as int gold;", "A constructor that sets up its fields", "Nothing: interfaces must be empty"],
                0,
                "An interface holds no data for its objects, so no fields and no constructors. It can promise methods and properties, which each class then provides."),
            new QuizQuestion(
                "Why is there no public in front of this member?",
                "interface IOpenable\n{\n    void Open();\n}",
                ["Interface members are public already", "It's private, so only the interface can use it", "public isn't allowed in an interface, so leaving it out is required", "It's a mistake: every member needs public"],
                0,
                "Members of an interface are public unless you say otherwise. Writing public there is allowed and means the same, so most code leaves it out."),
            new QuizQuestion(
                "What does `class Chest : IOpenable` say?",
                null,
                ["Chest promises to have every member IOpenable lists, and the compiler checks it", "Chest is derived from a base class called IOpenable", "Chest copies code out of IOpenable", "IOpenable is a field inside every chest"],
                0,
                "With an interface after the colon, it's a promise rather than a family. The compiler won't accept Chest until it has every member IOpenable lists."),
            new QuizQuestion(
                "Why is it called IOpenable and not Openable?",
                null,
                ["Interface names start with I by convention, so they stand out from classes", "The compiler requires the I", "I stands for internal", "The I means it has only one member"],
                0,
                "The compiler would accept Openable, but every C# programmer expects an I in front of an interface's name, and reads a name without one as a class."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.1.c1", "What is an interface?", "A list of members a type promises to have. It says what the type can do, not how."),
            new RecapCard("2.10.1.c2", "What can't an interface have?", "Fields and constructors: it holds no data for its objects. Promise a property instead of a field."),
            new RecapCard("2.10.1.c3", "How does a class make an interface's promise?", "With a colon after its name, as in class Chest : IOpenable, and then by having every member the interface lists."),
        ],
    };

    private static LessonContent ImplementingAnInterface() => new()
    {
        LessonId = "2.10.2",
        Concept = """
            Lesson 2.10.1 wrote promises. This one is about keeping them. A barrel in the cellar should break when the hero hits it, so you make it damageable, like the monsters. If you forget its TakeDamage, or spell it TakeDammage, the compiler tells you, long before any player swings at it.

            To **implement** an interface is to give a class every member the interface lists, so it keeps the interface's promise. You name the interface after the class's name, then write each member as a public member of the class.

            Think of a guild contract for a town guard: walk the walls, light the beacons, ring the bell at dawn. How each guard does it is up to them. But a guard who skips the bell hasn't kept the contract, and the guild won't pay.

            **A barrel that keeps the promise:**

            ```
            var barrel = new Barrel();
            barrel.TakeDamage(12);
            barrel.TakeDamage(12);
            Console.WriteLine($"Barrel: {barrel.Health} health");

            interface IDamageable
            {
                int Health { get; }
                void TakeDamage(int amount);
            }

            class Barrel : IDamageable
            {
                public int Health { get; private set; } = 20;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(Health - amount, 0);
                    Console.WriteLine($"The barrel takes {amount} damage.");
                }
            }
            ```

            ```text
            The barrel takes 12 damage.
            The barrel takes 12 damage.
            Barrel: 0 health
            ```

            **Piece by piece:**

            - `class Barrel : IDamageable` says that Barrel implements IDamageable.
            - IDamageable promises a Health you can read. Barrel's Health is public and has a get, so that promise is kept. Its set is private: the promise only says other code can read Health, and a barrel may still change its own.
            - IDamageable promises a TakeDamage that takes an int and returns nothing. Barrel's TakeDamage is public, has the same name, takes an int and returns nothing, so that's kept too.
            - There's no override. Implementing isn't replacing a base class's method; it's filling in what the interface listed.
            - Health stops at 0 because of Math.Max, a rule of Barrel's own. The interface doesn't care how TakeDamage works.

            **What counts as a match.** For each member the interface lists, the class needs one with:

            1. the same name, spelt the same way, capitals included;
            2. the same parameter types, in the same order (the parameter names can differ);
            3. the same return type;
            4. public in front;
            5. for a property, every accessor the interface lists, and those public. Extra ones are fine, such as a private set on a property promised as `{ get; }`.

            A class can have as many other members as it likes. The interface is the least it must have, not the most.

            **Common mistakes:**

            - A member missing or misspelt: **CS0535**, 'Barrel' does not implement interface member 'IDamageable.TakeDamage(int)'. The message names the member to add.
            - Forgetting public: **CS0737**, 'Barrel.TakeDamage(int)' cannot implement an interface member because it is not public. A class's members are private unless you say otherwise.
            - The wrong return type, such as an int TakeDamage: **CS0738**, 'Barrel.TakeDamage(int)' cannot implement 'IDamageable.TakeDamage(int)' because it does not have the matching return type of 'void'.
            - Writing override: **CS0115**, 'Barrel.TakeDamage(int)': no suitable method found to override. There's no base version to replace.
            - A private set where the interface promised `{ get; set; }`: **CS0277**, 'Barrel.Health.set' is not public. Promised accessors must all be public.
            """,
        UnderTheHood = """
            When the compiler meets `class Barrel : IDamageable`, it goes down IDamageable's list. For each member, it looks for a public member of Barrel with the same name, the same parameter types and the same return type. When it finds one, it records the pair: this method keeps that promise. If any member has no match, there's no program, just CS0535 or one of its cousins.

            The search includes members the class inherited. If Barrel were derived from a Crate class that already had a public TakeDamage(int), Crate's method would keep the promise, and Barrel wouldn't need to write it again. Lesson 2.10.3 uses this.

            The pairs are kept with the class, so the running program knows which method keeps each promise. That's what lets lesson 2.10.4 call TakeDamage on something knowing only that it's damageable, and still reach the barrel's own version.

            Why must the members be public? Because the promise is made to the rest of the program. A private TakeDamage could only be used from inside Barrel, so nothing outside could ever damage it, and the promise would mean nothing.
            """,
        Examples =
        [
            new WorkedExample(
                "Keeping the promise",
                """
                var barrel = new Barrel();
                barrel.TakeDamage(12);
                barrel.TakeDamage(12);
                Console.WriteLine($"Barrel: {barrel.Health} health");

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                class Barrel : IDamageable
                {
                    public int Health { get; private set; } = 20;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"The barrel takes {amount} damage.");
                    }
                }
                """,
                """
                This prints `The barrel takes 12 damage.` twice, then `Barrel: 0 health`.

                Barrel implements both of IDamageable's members. Health is public with a get, which is all the interface asked for; its private set lets TakeDamage change it. TakeDamage matches by name, parameter type and return type, and it's public.

                The second hit would take Health from 8 to -4, but Math.Max keeps it at 0. That rule is Barrel's own choice, not the interface's.

                **Try this:** delete `public` from TakeDamage and read the errors: CS0737 on the class, and CS0122 where the top of the program calls it, because it's now private. Put it back.
                """),
            new WorkedExample(
                "Same promise, different ways",
                """
                var barrel = new Barrel();
                var dummy = new TrainingDummy();
                barrel.TakeDamage(15);
                dummy.TakeDamage(15);
                barrel.TakeDamage(15);
                dummy.TakeDamage(15);
                Console.WriteLine($"Barrel: {barrel.Health} health");
                Console.WriteLine($"Dummy: {dummy.Health} health, {dummy.Hits} hits taken");

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                class Barrel : IDamageable
                {
                    public int Health { get; private set; } = 20;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }

                class TrainingDummy : IDamageable
                {
                    public int Health => 100;
                    public int Hits { get; private set; }

                    public void TakeDamage(int amount)
                    {
                        Hits++;
                    }
                }
                """,
                """
                This prints `Barrel: 0 health` and then `Dummy: 100 health, 2 hits taken`.

                Both classes implement IDamageable, in very different ways. The barrel loses health: 20, then 5, then 0. The training dummy never does. Its Health is a computed property that's always 100, and its TakeDamage only counts the hits. Both keep the promise, because the promise is about which members exist, not what they do.

                The dummy's Hits isn't in the interface. It's an extra, and only code that knows it has a TrainingDummy can read it.

                **Try this:** give the dummy a Reset method that sets Hits back to 0, and call it before the last line.
                """),
            new WorkedExample(
                "Names can differ, extras are fine",
                """
                var ayla = new Hero("Ayla");
                ayla.TakeDamage(9);
                ayla.Rest();

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                class Hero(string name) : IDamageable
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = 50;

                    public void TakeDamage(int hurt)
                    {
                        Health = Math.Max(Health - hurt, 0);
                        Console.WriteLine($"{Name} takes {hurt} damage: {Health} left.");
                    }

                    public void Rest()
                    {
                        Health = 50;
                        Console.WriteLine($"{Name} rests: {Health} health.");
                    }
                }
                """,
                """
                This prints `Ayla takes 9 damage: 41 left.` and then `Ayla rests: 50 health.`

                The interface calls TakeDamage's parameter amount; Hero calls it hurt. That's fine: the parameter's type, int, is what has to match, not its name. Name and Rest are extras the interface never mentions.

                Hero also has a primary constructor (lesson 2.4.7). Implementing an interface doesn't change anything else about how a class is written.

                **Try this:** rename hurt to blow, everywhere it appears in TakeDamage, and run it again. Nothing changes, because the interface only cares about the parameter's type.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Crate : IDamageable
                {
                    void TakeDamage(int amount)
                    {
                        Console.WriteLine($"The crate splinters: {amount} damage.");
                    }
                }
                """,
                "What does the compiler say about Crate?",
                ["Error CS0737: Crate's TakeDamage isn't public", "Nothing: the names and types match", "Error CS0535: Crate has no TakeDamage", "Error CS0115: TakeDamage needs override"],
                0,
                "The name, parameter type and return type all match, but a class's members are private unless you say otherwise, and a private method can't keep a public promise."),
            new PredictQuestion(
                """
                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Crate : IDamageable
                {
                    public override void TakeDamage(int amount)
                    {
                        Console.WriteLine($"The crate splinters: {amount} damage.");
                    }
                }
                """,
                "What does the compiler say about Crate?",
                ["Error CS0115: there's no base-class method to override", "Nothing: override is how you implement", "Error CS0737: it isn't public", "Warning: override isn't needed"],
                0,
                "override replaces a virtual method from a base class. Crate's only base class is object, which has no TakeDamage. To implement an interface member, write an ordinary public method."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                ayla.TakeDamage(9);

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Hero : IDamageable
                {
                    public int Health { get; private set; } = 50;

                    public void TakeDamage(int hits)
                    {
                        Health -= hits;
                        Console.WriteLine($"Ayla takes {hits} damage: {Health} left.");
                    }
                }
                """,
                "What does this print?",
                ["Ayla takes 9 damage: 41 left.", "Error CS0535: the parameter is called hits, not amount", "Error CS0738: the names don't match", "Ayla takes 9 damage: 50 left."],
                0,
                "Only the parameter's type has to match the interface, not its name. Health is an extra the interface doesn't mention, and 50 - 9 is 41."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Keep the promise",
                Prompt = """
                    Barrel says it implements IDamageable, but it only has Health, so the program won't build. Add the missing member: a public `TakeDamage(int amount)` that takes the amount off Health, never below 0, and prints a line with the amount. Then it prints:

                    ```text
                    The barrel cracks: 8 damage.
                    Barrel: 12 health
                    ```
                    """,
                StarterCode = """
                    var barrel = new Barrel();
                    barrel.TakeDamage(8);
                    Console.WriteLine($"Barrel: {barrel.Health} health");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class Barrel : IDamageable
                    {
                        public int Health { get; private set; } = 20;

                        // Add TakeDamage here.
                    }
                    """,
                ExpectedOutput = "The barrel cracks: 8 damage.\nBarrel: 12 health",
                MustContain = ["public void TakeDamage(int"],
                MustNotContain = ["8 damage."],
                Hint = "Copy TakeDamage's line from the interface, put public in front, and swap the semicolon for a body. Math.Max(Health - amount, 0) stops at 0.",
                Solution = """
                    var barrel = new Barrel();
                    barrel.TakeDamage(8);
                    Console.WriteLine($"Barrel: {barrel.Health} health");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class Barrel : IDamageable
                    {
                        public int Health { get; private set; } = 20;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"The barrel cracks: {amount} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A companion who can be healed",
                Prompt = """
                    Write an interface `IHealable` that promises a read-only int `Health` and a method `Heal(int amount)`. Write a class `Companion` that implements it: a read-only `Name` of `Wren`, a Health that starts at 20 and that only Companion can change, and a Heal that adds the amount but never goes past 40, then prints the line below. Heal Wren by 15 twice:

                    ```text
                    Wren heals 15: 35 health.
                    Wren heals 15: 40 health.
                    ```
                    """,
                ExpectedOutput = "Wren heals 15: 35 health.\nWren heals 15: 40 health.",
                MustContain = ["interface IHealable", "class Companion : IHealable", "public void Heal(int"],
                MustNotContain = ["35 health", "40 health"],
                Hint = "Math.Min(Health + amount, 40) adds but never goes past 40. A Health promised as { get; } can be { get; private set; } in the class.",
                Solution = """
                    var wren = new Companion();
                    wren.Heal(15);
                    wren.Heal(15);

                    interface IHealable
                    {
                        int Health { get; }
                        void Heal(int amount);
                    }

                    class Companion : IHealable
                    {
                        public string Name { get; } = "Wren";
                        public int Health { get; private set; } = 20;

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 40);
                            Console.WriteLine($"{Name} heals {amount}: {Health} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Two ways to take a hit",
                Prompt = """
                    Write an interface `IDamageable` with a read-only int `Health` and a method `TakeDamage(int amount)`. Implement it twice. `Barrel` starts with 20 health, loses the amount (never below 0) and prints `The barrel takes 12 damage.` with the amount. `Scarecrow` always has 10 health, and its TakeDamage only prints `Straw flies everywhere, but the scarecrow stands.`. Hit each for 12, then print both healths:

                    ```text
                    The barrel takes 12 damage.
                    Straw flies everywhere, but the scarecrow stands.
                    Barrel: 8 health
                    Scarecrow: 10 health
                    ```
                    """,
                ExpectedOutput = "The barrel takes 12 damage.\nStraw flies everywhere, but the scarecrow stands.\nBarrel: 8 health\nScarecrow: 10 health",
                MustContain = ["interface IDamageable", "class Barrel : IDamageable", "class Scarecrow : IDamageable"],
                MustNotContain = ["8 health", "10 health"],
                Hint = "The scarecrow's Health can be `public int Health => 10;`. Its TakeDamage still takes an int, even though it doesn't use it.",
                Solution = """
                    var barrel = new Barrel();
                    var scarecrow = new Scarecrow();
                    barrel.TakeDamage(12);
                    scarecrow.TakeDamage(12);
                    Console.WriteLine($"Barrel: {barrel.Health} health");
                    Console.WriteLine($"Scarecrow: {scarecrow.Health} health");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class Barrel : IDamageable
                    {
                        public int Health { get; private set; } = 20;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"The barrel takes {amount} damage.");
                        }
                    }

                    class Scarecrow : IDamageable
                    {
                        public int Health => 10;

                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine("Straw flies everywhere, but the scarecrow stands.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Loot that comes back",
                Prompt = """
                    Write an interface `ILootable` with one method, `string DropLoot()`, which returns text. Implement it in `Wolf`, which drops `a wolf pelt`, and `Bandit`, which drops `3 gold coins`. Print what each leaves, using what DropLoot returns:

                    ```text
                    The wolf leaves a wolf pelt.
                    The bandit leaves 3 gold coins.
                    ```
                    """,
                ExpectedOutput = "The wolf leaves a wolf pelt.\nThe bandit leaves 3 gold coins.",
                MustContain = ["string DropLoot();", "class Wolf : ILootable", "class Bandit : ILootable"],
                MustNotContain = ["leaves a wolf", "leaves 3"],
                Hint = "The return type is part of the promise, so each class needs a public string DropLoot(). An expression body, `=> \"a wolf pelt\";`, is enough.",
                Solution = """
                    var wolf = new Wolf();
                    var bandit = new Bandit();
                    Console.WriteLine($"The wolf leaves {wolf.DropLoot()}.");
                    Console.WriteLine($"The bandit leaves {bandit.DropLoot()}.");

                    interface ILootable
                    {
                        string DropLoot();
                    }

                    class Wolf : ILootable
                    {
                        public string DropLoot() => "a wolf pelt";
                    }

                    class Bandit : ILootable
                    {
                        public string DropLoot() => "3 gold coins";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write an interface `IDamageable` that promises a read-only int `Health` and a method `TakeDamage(int amount)`. Then write `class TrainingDummy` that implements it. Its Health is always 100, and its TakeDamage counts the hits in a property `Hits` that other code can read but only the dummy can change. Hit it three times, then print:

                    ```text
                    The dummy has taken 3 hits and still has 100 health.
                    ```
                    """,
                ExpectedOutput = "The dummy has taken 3 hits and still has 100 health.",
                MustContain = ["interface IDamageable", "class TrainingDummy : IDamageable", "Hits"],
                MustNotContain = ["3 hits", "100 health"],
                Hint = "Hits is `{ get; private set; }`, and TakeDamage adds one to it with ++. The amount isn't used, but the parameter must still be there.",
                Solution = """
                    var dummy = new TrainingDummy();
                    dummy.TakeDamage(5);
                    dummy.TakeDamage(7);
                    dummy.TakeDamage(9);
                    Console.WriteLine($"The dummy has taken {dummy.Hits} hits and still has {dummy.Health} health.");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class TrainingDummy : IDamageable
                    {
                        public int Health => 100;
                        public int Hits { get; private set; }

                        public void TakeDamage(int amount)
                        {
                            Hits++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A chest with a lock",
                Prompt = """
                    Write an interface `ILockable` with a read-only bool `IsLocked` and a method `bool TryUnlock(string key)`. Implement it in `Chest`: it starts locked, and TryUnlock unlocks it only for the key `brass`, returning true if the chest is now unlocked. Then try the keys `iron`, `bone` and `brass` in a foreach loop, stopping with break once one works, and finish with whether the chest is open:

                    ```text
                    The iron key doesn't fit.
                    The bone key doesn't fit.
                    The brass key turns.
                    The chest is open.
                    ```
                    """,
                ExpectedOutput = "The iron key doesn't fit.\nThe bone key doesn't fit.\nThe brass key turns.\nThe chest is open.",
                MustContain = ["bool TryUnlock(string key);", "class Chest : ILockable", "public bool TryUnlock(string key)", "foreach"],
                Hint = "TryUnlock can set IsLocked to false when the key is brass, then return !IsLocked. In the loop, if TryUnlock returns true, print that the key turns and break.",
                Solution = """
                    var chest = new Chest();
                    string[] keys = ["iron", "bone", "brass"];
                    foreach (string key in keys)
                    {
                        if (chest.TryUnlock(key))
                        {
                            Console.WriteLine($"The {key} key turns.");
                            break;
                        }

                        Console.WriteLine($"The {key} key doesn't fit.");
                    }

                    Console.WriteLine(chest.IsLocked ? "Still locked." : "The chest is open.");

                    interface ILockable
                    {
                        bool IsLocked { get; }
                        bool TryUnlock(string key);
                    }

                    class Chest : ILockable
                    {
                        public bool IsLocked { get; private set; } = true;

                        public bool TryUnlock(string key)
                        {
                            if (key == "brass")
                            {
                                IsLocked = false;
                            }

                            return !IsLocked;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The smithy's prices",
                Prompt = """
                    Write an interface `IShop` with one method, `int PriceOf(string item)`. Implement it in `Smithy`: a sword costs 30, a shield 25, and anything else 0, meaning the smithy doesn't sell it. Loop over `["sword", "shield", "apple"]` and print each price, or `not sold here` for 0:

                    ```text
                    sword: 30 gold
                    shield: 25 gold
                    apple: not sold here
                    ```
                    """,
                ExpectedOutput = "sword: 30 gold\nshield: 25 gold\napple: not sold here",
                MustContain = ["int PriceOf(string item);", "class Smithy : IShop"],
                MustNotContain = ["30 gold", "25 gold"],
                Hint = "A switch expression from lesson 1.12.2 makes PriceOf short: item switch { \"sword\" => 30, ... }. In the loop, ask once and keep the answer in a variable.",
                Solution = """
                    var smithy = new Smithy();
                    string[] wanted = ["sword", "shield", "apple"];
                    foreach (string item in wanted)
                    {
                        int price = smithy.PriceOf(item);
                        Console.WriteLine(price == 0 ? $"{item}: not sold here" : $"{item}: {price} gold");
                    }

                    interface IShop
                    {
                        int PriceOf(string item);
                    }

                    class Smithy : IShop
                    {
                        public int PriceOf(string item) => item switch
                        {
                            "sword" => 30,
                            "shield" => 25,
                            _ => 0,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Break down the cellar door",
                Prompt = """
                    Write an interface `IDamageable` with a read-only int `Health` and a method `TakeDamage(int amount)`. Implement it in `CellarDoor`, which starts with 30 health and, when hit, loses the amount (never below 0) and prints how much is left.

                    Then, while the door has health left, ask `How hard do you hit?` and read a line. If there's nothing left to read, stop. If it isn't a whole number, print `Type a number.`; otherwise hit the door. At the end, print `The door bursts open.` if its health is 0, or `You leave the door for now.` if not. If the player types `8`, `hard`, `15` and `12`, it prints:

                    ```text
                    How hard do you hit?
                    The door shudders: 22 health left.
                    How hard do you hit?
                    Type a number.
                    How hard do you hit?
                    The door shudders: 7 health left.
                    How hard do you hit?
                    The door shudders: 0 health left.
                    The door bursts open.
                    ```
                    """,
                ExpectedOutput = "How hard do you hit?\nThe door shudders: 22 health left.\nHow hard do you hit?\nType a number.\nHow hard do you hit?\nThe door shudders: 7 health left.\nHow hard do you hit?\nThe door shudders: 0 health left.\nThe door bursts open.",
                Input = ["8", "hard", "15", "12"],
                MustContain = ["interface IDamageable", "class CellarDoor : IDamageable", "int.TryParse"],
                MustNotContain = ["22 health", "7 health"],
                Hint = "Read into a string? and break if it's null. int.TryParse(text, out int damage) tells you whether it's a number; continue if it isn't.",
                Solution = """
                    var door = new CellarDoor();
                    while (door.Health > 0)
                    {
                        Console.WriteLine("How hard do you hit?");
                        string? text = Console.ReadLine();
                        if (text is null)
                        {
                            break;
                        }

                        if (!int.TryParse(text, out int damage))
                        {
                            Console.WriteLine("Type a number.");
                            continue;
                        }

                        door.TakeDamage(damage);
                    }

                    Console.WriteLine(door.Health == 0 ? "The door bursts open." : "You leave the door for now.");

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class CellarDoor : IDamageable
                    {
                        public int Health { get; private set; } = 30;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"The door shudders: {Health} health left.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.2.d1",
                Prompt = "This should print `The lantern glows amber.`, but Sharpen reports two errors: **CS0737**, 'Lantern.Light()' cannot implement an interface member because it is not public, and **CS0122** where Light is called, because it's inaccessible. One word fixes both.",
                BrokenCode = """
                    var lantern = new Lantern();
                    lantern.Light();

                    interface ILightable
                    {
                        void Light();
                    }

                    class Lantern : ILightable
                    {
                        void Light()
                        {
                            Console.WriteLine("The lantern glows amber.");
                        }
                    }
                    """,
                ExpectedOutput = "The lantern glows amber.",
                Hint = "A class's members are private unless you say otherwise, and a promise made by an interface must be kept in public.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Light();

                    interface ILightable
                    {
                        void Light();
                    }

                    class Lantern : ILightable
                    {
                        public void Light()
                        {
                            Console.WriteLine("The lantern glows amber.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.2.d2",
                Prompt = "This should print `Your blade passes through the wraith: 5 damage.`, but Sharpen reports **CS0535**: 'Wraith' does not implement interface member 'IDamageable.TakeDamage(int)'. Wraith has a method that's meant to keep the promise. Find out why it doesn't, and fix it everywhere it's used.",
                BrokenCode = """
                    var wraith = new Wraith();
                    wraith.TakeDammage(10);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wraith : IDamageable
                    {
                        public void TakeDammage(int amount)
                        {
                            Console.WriteLine($"Your blade passes through the wraith: {amount / 2} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "Your blade passes through the wraith: 5 damage.",
                Hint = "Compare the method's name with the interface's, letter by letter. The call at the top uses the same spelling.",
                Solution = """
                    var wraith = new Wraith();
                    wraith.TakeDamage(10);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Wraith : IDamageable
                    {
                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"Your blade passes through the wraith: {amount / 2} damage.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to implement an interface?",
                null,
                ["To give a class every member the interface lists, so it keeps the promise", "To copy the interface's code into the class", "To make an object of the interface with new", "To write the interface's members with override"],
                0,
                "A class that implements an interface has a public member matching each one the interface lists. That's what makes the promise true."),
            new QuizQuestion(
                "An interface lists `void TakeDamage(int amount);`. Which method in a class keeps that promise?",
                null,
                ["public void TakeDamage(int hurt)", "void TakeDamage(int amount)", "public int TakeDamage(int amount)", "public void TakeDamage(double amount)"],
                0,
                "It must be public, with the same name, parameter types and return type. The parameter's name doesn't matter. The second isn't public, the third returns the wrong type, and the fourth takes the wrong type."),
            new QuizQuestion(
                "What does CS0535 mean?",
                null,
                ["A class names an interface but is missing one of its members", "A member is there but isn't public", "A member returns the wrong type", "An interface was made with new"],
                0,
                "CS0535 means no member matches at all, often because of a spelling slip. CS0737 is a match that isn't public, and CS0738 a match with the wrong return type."),
            new QuizQuestion(
                "An interface promises `int Health { get; }`. Can the class's Health have a private set?",
                null,
                ["Yes: the promise is only that other code can read it", "No: the accessors must match exactly", "Only if the class is abstract", "Only with override"],
                0,
                "The class must have every accessor the interface lists, in public. Extra accessors, such as a private set, are its own business."),
            new QuizQuestion(
                "Why don't you write override when you implement an interface member?",
                null,
                ["You're filling in a promise, not replacing a base-class method, so there's nothing to override", "override only works on properties", "The compiler writes it for you", "Because interface members are private"],
                0,
                "override replaces a virtual or abstract member inherited from a base class. An interface member is matched by an ordinary public member, and override there is CS0115."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.2.c1", "What does it mean to implement an interface?", "To give a class every member the interface lists, as public members with matching names, parameter types and return types."),
            new RecapCard("2.10.2.c2", "CS0535, CS0737 and CS0738: what's wrong?", "CS0535: a member is missing. CS0737: it's there but not public. CS0738: it's there but returns the wrong type."),
            new RecapCard("2.10.2.c3", "Do the parameter names have to match the interface's?", "No. The name, the parameter types and their order, and the return type must match; parameter names can differ."),
        ],
    };

    private static LessonContent SeveralInterfacesAtOnce() => new()
    {
        LessonId = "2.10.3",
        Concept = """
            The chest in the crypt can be opened, and it can be looted. The cellar door can be opened, locked and smashed. A troll can attack, take damage and drop loot. Most things in a game can do several things, and each of them is a separate promise.

            A class can implement as many interfaces as you like: list them after the colon, with commas between them. It can still have a base class too, but only one, and that comes first.

            Think of a ranger with three guild badges on her coat: the Hunters', the Mapmakers' and the Healers'. Each badge is a separate promise, checked by its own guild. Nobody thinks she has to be three people.

            **A chest you can open and loot:**

            ```
            var chest = new Chest();
            chest.Open();
            Console.WriteLine($"Inside: {chest.TakeLoot()}");

            interface IOpenable
            {
                void Open();
            }

            interface ILootable
            {
                string TakeLoot();
            }

            class Chest : IOpenable, ILootable
            {
                public void Open()
                {
                    Console.WriteLine("The chest's lid creaks open.");
                }

                public string TakeLoot() => "12 gold and a silver ring";
            }
            ```

            ```text
            The chest's lid creaks open.
            Inside: 12 gold and a silver ring
            ```

            **Piece by piece:**

            - `class Chest : IOpenable, ILootable` names two interfaces, with a comma between them. Their order doesn't matter.
            - Chest implements each one: Open for IOpenable, TakeLoot for ILootable. The compiler checks each interface's list separately, exactly as in lesson 2.10.2.
            - Nothing else changes. Each member is an ordinary public member of Chest.

            **A base class and interfaces.** A mimic is a monster that looks like a chest, until you open it. Being a monster is its family, so Monster is its base class; being openable is a promise. The base class comes first:

            ```
            class Mimic(string name) : Monster(name, 60), IOpenable
            {
                public void Open()
                {
                    Console.WriteLine($"The lid opens onto rows of teeth. {Name} lunges!");
                }
            }
            ```

            **Inherited members count.** Everything a class inherits counts towards its promises. If Monster already has a public Name, and an interface promises `string Name { get; }`, Mimic keeps that promise without writing a Name of its own.

            **Derived classes keep the promises too.** If Monster implements IDamageable, then Wolf, derived from Monster, implements it as well. A wolf is a monster, and every monster is damageable, so a wolf is damageable without writing a word.

            **One member, two promises.** If IOpenable and ILootable both promise `string Name { get; }`, one public Name keeps both.

            **The rules:**

            1. List interfaces after the colon, separated by commas, in any order.
            2. A base class, if there is one, comes first.
            3. Only one base class, but any number of interfaces.
            4. Implement every member of every interface. Members inherited from the base class count.
            5. A class derived from one that implements an interface implements it too.

            **Common mistakes:**

            - Two base classes, as in `class Paladin : Hero, Priest`: **CS1721**, Class 'Paladin' cannot have multiple base classes: 'Hero' and 'Priest'. Make one of them an interface, or hold it as a part.
            - The base class after an interface: **CS1722**, 'Mimic': base class 'Monster' must come before any interfaces.
            - The same interface twice: **CS0528**, 'IOpenable' is already listed in interface list.
            - A member of the second interface missing: CS0535 names the interface and the member, so read it to see which promise is broken.
            """,
        UnderTheHood = """
            Why one base class but many interfaces? A base class brings fields and code. If Paladin could inherit from both Hero and Priest, and each had its own _health field and its own Heal method, a paladin would have two of each, and C# couldn't know which Heal you meant. Some languages allow it, with rules to sort out the mess; C# avoids the mess. Interfaces bring no fields, so promises never clash over data, and a class can make as many as it needs.

            When a class names several interfaces, the compiler goes down each list in turn, matching members as lesson 2.10.2 described. One public member can be matched in more than one list, which is how a single Name keeps two promises. If two interfaces promise the same member but the class needs a different answer for each, lesson 2.10.7 shows how.

            Implementing interfaces adds nothing to an object: there are no fields to store. A chest that's openable and lootable is just a chest, and its class carries a note saying which of its methods keeps which promise.
            """,
        Examples =
        [
            new WorkedExample(
                "Open it, loot it",
                """
                var chest = new Chest();
                chest.Open();
                Console.WriteLine($"Inside: {chest.TakeLoot()}");

                interface IOpenable
                {
                    void Open();
                }

                interface ILootable
                {
                    string TakeLoot();
                }

                class Chest : IOpenable, ILootable
                {
                    public void Open()
                    {
                        Console.WriteLine("The chest's lid creaks open.");
                    }

                    public string TakeLoot() => "12 gold and a silver ring";
                }
                """,
                """
                This prints `The chest's lid creaks open.` and then `Inside: 12 gold and a silver ring`.

                Chest names two interfaces and implements both: Open keeps IOpenable's promise, TakeLoot keeps ILootable's. TakeLoot returns a string, matching the interface, and the top of the program puts what it returns into a sentence.

                **Try this:** swap the order to `class Chest : ILootable, IOpenable`. Nothing changes. Then delete TakeLoot, and read which interface CS0535 names.
                """),
            new WorkedExample(
                "A mimic: a base class and a promise",
                """
                var snapjaw = new Mimic("Snapjaw");
                snapjaw.Open();
                Console.WriteLine($"{snapjaw.Name} has {snapjaw.Health} health.");

                interface IOpenable
                {
                    void Open();
                }

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Mimic(string name) : Monster(name, 60), IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine($"The lid opens onto rows of teeth. {Name} lunges!");
                    }
                }
                """,
                """
                This prints `The lid opens onto rows of teeth. Snapjaw lunges!` and then `Snapjaw has 60 health.`

                Mimic has a family and a promise. Its base class, Monster, comes first and gives it a Name and Health, passed up with base arguments as in lesson 2.8.4. IOpenable comes after the comma, and Mimic keeps that promise with its own Open, which uses the Name it inherited.

                **Try this:** add a second interface, `ITalker` with a method `Talk`, after IOpenable, and give the mimic a Talk that whispers "Open me...".
                """),
            new WorkedExample(
                "Promises kept by inheritance",
                """
                var grey = new Wolf("Grey");
                grey.TakeDamage(15);
                Console.WriteLine($"{grey.Name}: {grey.Health} health");

                interface INamed
                {
                    string Name { get; }
                }

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                class Monster(string name, int health) : IDamageable
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name} takes {amount} damage.");
                    }
                }

                class Wolf(string name) : Monster(name, 45), INamed
                {
                }
                """,
                """
                This prints `Grey takes 15 damage.` and then `Grey: 30 health`.

                Wolf's body is empty, yet it keeps two promises. IDamageable comes from its family: Monster implements it, so every class derived from Monster does too. INamed is named by Wolf itself, and kept by the public Name it inherited from Monster.

                **Try this:** add a class `Bat(string name) : Monster(name, 20)` that names no interfaces at all. Bats are still damageable: hit one and see.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Hero
                {
                    public string Name { get; init; } = "";
                }

                class Priest
                {
                    public int Faith { get; init; } = 10;
                }

                class Paladin : Hero, Priest
                {
                }
                """,
                "What does the compiler say?",
                ["Error CS1721: a class can't have two base classes", "Nothing: a paladin is both", "Error CS1722: Priest must come first", "Error CS0535: Paladin is missing Faith"],
                0,
                "Hero and Priest are both classes, and a class has at most one base class. One of them could become an interface, but then it couldn't hold Faith's value."),
            new PredictQuestion(
                """
                class Monster
                {
                    public string Name { get; init; } = "";
                }

                interface IOpenable
                {
                    void Open();
                }

                class Mimic : IOpenable, Monster
                {
                    public void Open()
                    {
                        Console.WriteLine("Teeth!");
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS1722: the base class must come before any interfaces", "Nothing: the order doesn't matter", "Error CS1721: two base classes", "Error CS0535: Mimic doesn't implement Monster"],
                0,
                "Interfaces can come in any order, but a base class must be first in the list. Swap them: class Mimic : Monster, IOpenable."),
            new PredictQuestion(
                """
                var chest = new Chest();
                Console.WriteLine(chest.Name);
                chest.Open();
                Console.WriteLine(chest.TakeLoot());

                interface IOpenable
                {
                    string Name { get; }
                    void Open();
                }

                interface ILootable
                {
                    string Name { get; }
                    string TakeLoot();
                }

                class Chest : IOpenable, ILootable
                {
                    public string Name => "old chest";

                    public void Open()
                    {
                        Console.WriteLine($"You open the {Name}.");
                    }

                    public string TakeLoot() => "a rusty key";
                }
                """,
                "What does this print?",
                ["old chest / You open the old chest. / a rusty key", "Error CS0535: Chest needs a Name for each interface", "Error CS0528: Name is listed twice", "old chest / old chest / You open the old chest. / a rusty key"],
                0,
                "Both interfaces promise the same Name, and one public Name keeps both promises. CS0528 is about naming the same interface twice, not about two interfaces with a member in common."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a second promise",
                Prompt = """
                    The chest can be opened, but the program also loots it, and Chest doesn't implement ILootable yet. Add ILootable after IOpenable in Chest's list, and give Chest a TakeLoot that returns `a silver ring`. Then it prints:

                    ```text
                    The chest's lid creaks open.
                    Inside: a silver ring
                    ```
                    """,
                StarterCode = """
                    var chest = new Chest();
                    chest.Open();
                    Console.WriteLine($"Inside: {chest.TakeLoot()}");

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Chest : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }
                    }
                    """,
                ExpectedOutput = "The chest's lid creaks open.\nInside: a silver ring",
                MustContain = ["class Chest : IOpenable, ILootable", "public string TakeLoot()"],
                Hint = "Two changes: a comma and ILootable on the class line, and a public string TakeLoot() in the class.",
                Solution = """
                    var chest = new Chest();
                    chest.Open();
                    Console.WriteLine($"Inside: {chest.TakeLoot()}");

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Chest : IOpenable, ILootable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }

                        public string TakeLoot() => "a silver ring";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A flask of oil",
                Prompt = """
                    Write two interfaces: `ILightable`, with a method `Light`, and `IThrowable`, with a method `Throw`. Write `class OilFlask` that implements both. Make a flask, light it, then throw it:

                    ```text
                    You light the rag in the flask's neck.
                    The flask shatters in a burst of flame.
                    ```
                    """,
                ExpectedOutput = "You light the rag in the flask's neck.\nThe flask shatters in a burst of flame.",
                MustContain = ["interface ILightable", "interface IThrowable", "class OilFlask : ILightable, IThrowable"],
                Hint = "Name both interfaces after the colon, ILightable first, with a comma between them. Then write one public method for each.",
                Solution = """
                    var flask = new OilFlask();
                    flask.Light();
                    flask.Throw();

                    interface ILightable
                    {
                        void Light();
                    }

                    interface IThrowable
                    {
                        void Throw();
                    }

                    class OilFlask : ILightable, IThrowable
                    {
                        public void Light()
                        {
                            Console.WriteLine("You light the rag in the flask's neck.");
                        }

                        public void Throw()
                        {
                            Console.WriteLine("The flask shatters in a burst of flame.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A locked door",
                Prompt = """
                    Write `IOpenable`, with a method `Open`, and `ILockable`, with a read-only bool `IsLocked` and a method `Unlock`. Write `class Door : IOpenable, ILockable`. It starts locked. Unlock unlocks it and prints `You turn the key.`. Open prints `The door is locked.` while it's locked, and `The door swings inward.` once it isn't. Try to open it, unlock it, and open it again:

                    ```text
                    The door is locked.
                    You turn the key.
                    The door swings inward.
                    ```
                    """,
                ExpectedOutput = "The door is locked.\nYou turn the key.\nThe door swings inward.",
                MustContain = ["interface IOpenable", "interface ILockable", "class Door : IOpenable, ILockable", "bool IsLocked { get; }"],
                Hint = "IsLocked can be `{ get; private set; } = true`. In Open, a guard clause handles the locked case and returns early.",
                Solution = """
                    var door = new Door();
                    door.Open();
                    door.Unlock();
                    door.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILockable
                    {
                        bool IsLocked { get; }
                        void Unlock();
                    }

                    class Door : IOpenable, ILockable
                    {
                        public bool IsLocked { get; private set; } = true;

                        public void Unlock()
                        {
                            IsLocked = false;
                            Console.WriteLine("You turn the key.");
                        }

                        public void Open()
                        {
                            if (IsLocked)
                            {
                                Console.WriteLine("The door is locked.");
                                return;
                            }

                            Console.WriteLine("The door swings inward.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A goblin who talks",
                Prompt = """
                    Write `class Monster(string name, int health)` with read-only `Name` and `Health`, and an interface `ITalker` with a method `Talk`. Then write `class Goblin(string name)`, derived from Monster with 25 health, that also implements ITalker: its Talk prints the line below, using its Name. Make Grik the goblin, let him talk, and print his health:

                    ```text
                    Grik grins: shiny things for Grik!
                    Grik has 25 health.
                    ```
                    """,
                ExpectedOutput = "Grik grins: shiny things for Grik!\nGrik has 25 health.",
                MustContain = ["interface ITalker", ": Monster(name, 25), ITalker"],
                MustNotContain = ["Grik grins", "Grik has"],
                Hint = "The base class and its arguments come first, then a comma and the interface: class Goblin(string name) : Monster(name, 25), ITalker.",
                Solution = """
                    var grik = new Goblin("Grik");
                    grik.Talk();
                    Console.WriteLine($"{grik.Name} has {grik.Health} health.");

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Goblin(string name) : Monster(name, 25), ITalker
                    {
                        public void Talk()
                        {
                            Console.WriteLine($"{Name} grins: shiny things for {Name}!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write two interfaces, `IOpenable` with a method `Open`, and `ILootable` with a method `string TakeLoot()`, and a class `Coffin` that implements both, in that order. Its Open prints `The coffin lid grinds aside.` and its TakeLoot returns `a bone ring`. Open a coffin and print what's inside:

                    ```text
                    The coffin lid grinds aside.
                    Inside: a bone ring
                    ```
                    """,
                ExpectedOutput = "The coffin lid grinds aside.\nInside: a bone ring",
                MustContain = ["interface IOpenable", "interface ILootable", "class Coffin : IOpenable, ILootable"],
                MustNotContain = ["Inside: a bone ring"],
                Hint = "Two interfaces with one member each, then one class naming both after its colon. Print Inside: followed by what TakeLoot returns.",
                Solution = """
                    var coffin = new Coffin();
                    coffin.Open();
                    Console.WriteLine($"Inside: {coffin.TakeLoot()}");

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Coffin : IOpenable, ILootable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The coffin lid grinds aside.");
                        }

                        public string TakeLoot() => "a bone ring";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A troll with three promises",
                Prompt = """
                    Write three interfaces: `IAttacker` with a read-only int `Damage` and a method `Attack`; `IDamageable` with a read-only int `Health` and a method `TakeDamage(int amount)`; and `ILootable` with a method `string TakeLoot()`. Write `class Troll` that implements all three: 14 damage, 90 health that never goes below 0, and a troll hide for loot. The troll attacks, takes 50 damage twice, and then you print what it leaves:

                    ```text
                    The troll swings its club: 14 damage.
                    The troll takes 50 damage: 40 health left.
                    The troll takes 50 damage: 0 health left.
                    The troll leaves a troll hide.
                    ```
                    """,
                ExpectedOutput = "The troll swings its club: 14 damage.\nThe troll takes 50 damage: 40 health left.\nThe troll takes 50 damage: 0 health left.\nThe troll leaves a troll hide.",
                MustContain = ["interface IAttacker", "interface IDamageable", "interface ILootable", "class Troll : IAttacker, IDamageable, ILootable"],
                MustNotContain = ["14 damage", "40 health", "0 health"],
                Hint = "Name all three after the colon. Attack reads Damage, and TakeDamage reads Health after changing it, so neither line types a number.",
                Solution = """
                    var troll = new Troll();
                    troll.Attack();
                    troll.TakeDamage(50);
                    troll.TakeDamage(50);
                    Console.WriteLine($"The troll leaves {troll.TakeLoot()}.");

                    interface IAttacker
                    {
                        int Damage { get; }
                        void Attack();
                    }

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Troll : IAttacker, IDamageable, ILootable
                    {
                        public int Damage => 14;
                        public int Health { get; private set; } = 90;

                        public void Attack()
                        {
                            Console.WriteLine($"The troll swings its club: {Damage} damage.");
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"The troll takes {amount} damage: {Health} health left.");
                        }

                        public string TakeLoot() => "a troll hide";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The paladin",
                Prompt = """
                    This program won't build: Paladin tries to have two base classes, Hero and Healer (**CS1721**). A paladin is a hero, but healing is something it can do. Turn Healer into an interface called `IHealer` that promises `Heal`, and have Paladin implement it, printing the second line below with its Name:

                    ```text
                    Bram swings his mace.
                    Bram lays on hands: +20 health.
                    ```
                    """,
                StarterCode = """
                    var bram = new Paladin("Bram");
                    bram.Attack();
                    bram.Heal();

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} swings his mace.");
                        }
                    }

                    class Healer
                    {
                        public void Heal()
                        {
                            Console.WriteLine("Lays on hands: +20 health.");
                        }
                    }

                    class Paladin(string name) : Hero(name), Healer
                    {
                    }
                    """,
                ExpectedOutput = "Bram swings his mace.\nBram lays on hands: +20 health.",
                MustContain = ["interface IHealer", "Hero(name), IHealer"],
                MustNotContain = ["class Healer"],
                Hint = "An interface's Heal has no body, so the body moves into Paladin, where it can use Name.",
                Solution = """
                    var bram = new Paladin("Bram");
                    bram.Attack();
                    bram.Heal();

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} swings his mace.");
                        }
                    }

                    interface IHealer
                    {
                        void Heal();
                    }

                    class Paladin(string name) : Hero(name), IHealer
                    {
                        public void Heal()
                        {
                            Console.WriteLine($"{Name} lays on hands: +20 health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The crypt door, three ways in",
                Prompt = """
                    Write three interfaces: `IOpenable` (a read-only bool `IsOpen` and `Open`), `ILockable` (a read-only bool `IsLocked` and `Unlock(string key)`) and `IDamageable` (a read-only int `Health` and `TakeDamage(int amount)`). Write `class CryptDoor` that implements all three. It starts shut, locked and with 30 health.

                    - Open opens it if it's unlocked, or prints `The door is locked.`
                    - Unlock unlocks it for the key `ember`, or prints that the key doesn't fit.
                    - TakeDamage takes off the amount, never below 0. At 0, the lock shatters and the door is unlocked; until then, it shudders.

                    While the door isn't open, ask `Open, hit, or name a key:` and read a word, trimmed and in lower case, stopping if there's nothing to read. `open` opens it, `hit` hits it for 12, and any other word is tried as a key. If the player types `open`, `iron`, `hit`, `hit`, `hit` and `open`, it prints:

                    ```text
                    Open, hit, or name a key:
                    The door is locked.
                    Open, hit, or name a key:
                    The iron key doesn't fit.
                    Open, hit, or name a key:
                    The door shudders: 18 health left.
                    Open, hit, or name a key:
                    The door shudders: 6 health left.
                    Open, hit, or name a key:
                    The lock shatters.
                    Open, hit, or name a key:
                    The crypt door swings open.
                    ```
                    """,
                ExpectedOutput = "Open, hit, or name a key:\nThe door is locked.\nOpen, hit, or name a key:\nThe iron key doesn't fit.\nOpen, hit, or name a key:\nThe door shudders: 18 health left.\nOpen, hit, or name a key:\nThe door shudders: 6 health left.\nOpen, hit, or name a key:\nThe lock shatters.\nOpen, hit, or name a key:\nThe crypt door swings open.",
                Input = ["open", "iron", "hit", "hit", "hit", "open"],
                MustContain = ["interface IOpenable", "interface ILockable", "interface IDamageable", "class CryptDoor : IOpenable, ILockable, IDamageable"],
                MustNotContain = ["18 health", "6 health"],
                Hint = "A switch statement on the word handles open and hit, and its default case tries the word as a key. Each of the door's three properties can be { get; private set; } with a starting value.",
                Solution = """
                    var door = new CryptDoor();
                    while (!door.IsOpen)
                    {
                        Console.WriteLine("Open, hit, or name a key:");
                        string? line = Console.ReadLine();
                        if (line is null)
                        {
                            break;
                        }

                        string word = line.Trim().ToLower();
                        switch (word)
                        {
                            case "open":
                                door.Open();
                                break;
                            case "hit":
                                door.TakeDamage(12);
                                break;
                            default:
                                door.Unlock(word);
                                break;
                        }
                    }

                    interface IOpenable
                    {
                        bool IsOpen { get; }
                        void Open();
                    }

                    interface ILockable
                    {
                        bool IsLocked { get; }
                        void Unlock(string key);
                    }

                    interface IDamageable
                    {
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class CryptDoor : IOpenable, ILockable, IDamageable
                    {
                        public bool IsOpen { get; private set; } = false;
                        public bool IsLocked { get; private set; } = true;
                        public int Health { get; private set; } = 30;

                        public void Open()
                        {
                            if (IsLocked)
                            {
                                Console.WriteLine("The door is locked.");
                                return;
                            }

                            IsOpen = true;
                            Console.WriteLine("The crypt door swings open.");
                        }

                        public void Unlock(string key)
                        {
                            if (key != "ember")
                            {
                                Console.WriteLine($"The {key} key doesn't fit.");
                                return;
                            }

                            IsLocked = false;
                            Console.WriteLine("The ember key turns.");
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            if (Health == 0)
                            {
                                IsLocked = false;
                                Console.WriteLine("The lock shatters.");
                                return;
                            }

                            Console.WriteLine($"The door shudders: {Health} health left.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.3.d1",
                Prompt = "This should print `The lid opens onto rows of teeth. Snapjaw lunges!`, but Sharpen reports **CS1722**: 'Mimic': base class 'Monster' must come before any interfaces. Fix the class line.",
                BrokenCode = """
                    var snapjaw = new Mimic { Name = "Snapjaw" };
                    snapjaw.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Mimic : IOpenable, Monster
                    {
                        public void Open()
                        {
                            Console.WriteLine($"The lid opens onto rows of teeth. {Name} lunges!");
                        }
                    }
                    """,
                ExpectedOutput = "The lid opens onto rows of teeth. Snapjaw lunges!",
                Hint = "Interfaces can come in any order, but the base class must be first in the list.",
                Solution = """
                    var snapjaw = new Mimic { Name = "Snapjaw" };
                    snapjaw.Open();

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Mimic : Monster, IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine($"The lid opens onto rows of teeth. {Name} lunges!");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.3.d2",
                Prompt = "This should print `The chest's lid creaks open.` and then `Inside: 12 gold`, but Sharpen reports **CS0535**: 'Chest' does not implement interface member 'ILootable.TakeLoot()'. Chest has a method that's meant to keep ILootable's promise. Make it keep it.",
                BrokenCode = """
                    var chest = new Chest();
                    chest.Open();
                    Console.WriteLine($"Inside: {chest.Loot()}");

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Chest : IOpenable, ILootable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }

                        public string Loot() => "12 gold";
                    }
                    """,
                ExpectedOutput = "The chest's lid creaks open.\nInside: 12 gold",
                Hint = "The error names the member ILootable expects. Rename Chest's method to match, and the call at the top with it.",
                Solution = """
                    var chest = new Chest();
                    chest.Open();
                    Console.WriteLine($"Inside: {chest.TakeLoot()}");

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ILootable
                    {
                        string TakeLoot();
                    }

                    class Chest : IOpenable, ILootable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }

                        public string TakeLoot() => "12 gold";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How many interfaces can one class implement?",
                null,
                ["As many as it needs", "One", "Two at most", "As many as it has base classes"],
                0,
                "List them after the colon with commas between them. A class has at most one base class, but its interfaces are unlimited."),
            new QuizQuestion(
                "In `class Mimic : ...`, where does the base class go?",
                null,
                ["First, before any interfaces", "Last, after the interfaces", "Anywhere in the list", "On a line of its own"],
                0,
                "The base class must come first, or it's CS1722. The interfaces after it can be in any order."),
            new QuizQuestion(
                "Monster implements IDamageable. Wolf is derived from Monster and names no interfaces. Does Wolf implement IDamageable?",
                null,
                ["Yes: it inherits Monster's members and its promises", "No: it must name IDamageable itself", "Only if it overrides TakeDamage", "Only if Monster is abstract"],
                0,
                "A wolf is a monster, and every monster is damageable, so every wolf is too. The members Monster wrote keep the promise for Wolf."),
            new QuizQuestion(
                "Two interfaces both promise `string Name { get; }`. How many Name properties does a class that implements both need?",
                null,
                ["One public Name keeps both promises", "Two, one for each interface", "None: they cancel each other out", "It can't implement both"],
                0,
                "The compiler matches each interface's list separately, and one public member can be matched in both."),
            new QuizQuestion(
                "Why can a class have only one base class but many interfaces?",
                null,
                ["Base classes bring fields and code that could clash; interfaces bring no fields", "Interfaces run faster", "Base classes must be abstract", "Only sealed classes are limited to one base class"],
                0,
                "Two base classes could each bring a _health field and a Heal method, and C# couldn't tell which to use. Interfaces carry no data, so any number of them can sit side by side."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.3.c1", "How does a class implement two interfaces?", "List both after the colon with a comma, as in class Chest : IOpenable, ILootable, and implement every member of each."),
            new RecapCard("2.10.3.c2", "Where does a base class go when a class also implements interfaces?", "First: class Mimic : Monster, IOpenable. A class can have only one base class."),
            new RecapCard("2.10.3.c3", "Does a derived class implement its base class's interfaces?", "Yes. If Monster implements IDamageable, every class derived from Monster does too, through the members it inherits."),
        ],
    };

    private static LessonContent InterfacesAsTypes() => new()
    {
        LessonId = "2.10.4",
        Concept = """
            So far, every chest has lived in a Chest variable and every door in a Door variable. The player's open command needs something better: one piece of code that opens whatever the player points at, whether that's a door, a chest, a coffin, or something you haven't written yet.

            An interface is a type, just as a class is. You can use it for a variable, a parameter, an array or a method's return type, and a variable of an interface type can hold any object whose class implements it. Through that variable, you can use everything the interface promises.

            Code written like this depends on an **abstraction**: a type that says what something can do without saying how, such as an interface. The open command only needs "something openable". It never asks what the thing really is.

            Think of the sockets in a wall. A lamp, a kettle and a fan all fit, because each has the right plug. The socket doesn't know or care what it's powering; it only cares about the shape of the plug. The interface is that shape.

            **One variable, many kinds:**

            ```
            IOpenable thing = new Chest();
            thing.Open();
            thing = new Door();
            thing.Open();

            interface IOpenable
            {
                void Open();
            }

            class Chest : IOpenable
            {
                public void Open()
                {
                    Console.WriteLine("The chest's lid creaks open.");
                }
            }

            class Door : IOpenable
            {
                public void Open()
                {
                    Console.WriteLine("The door swings inward.");
                }
            }
            ```

            ```text
            The chest's lid creaks open.
            The door swings inward.
            ```

            **Piece by piece:**

            - `IOpenable thing` declares a variable whose type is the interface. It can hold a chest, a door, or any object whose class implements IOpenable.
            - `= new Chest()` stores a chest in it with no cast, just like the **upcast** of lesson 2.9.2 that kept a goblin in a Monster variable. It's always safe, because a chest keeps every promise IOpenable makes.
            - `thing.Open()` runs the Open of whatever object is in the variable right now: first the chest's, then the door's.
            - Chest and Door aren't related at all. Unit 2.9's base-class variables needed a family; an interface only needs a promise.

            **What the variable lets you use.** As in lesson 2.9.3, the **declared type** decides which members you can use, and the **runtime type** decides which code runs. Through an IOpenable variable you can call Open, and nothing else a door might have, such as Knock. That's the point: code that only needs to open things can't come to rely on anything else about them.

            **Everywhere a type goes.** An interface works as a parameter, so one method serves every openable thing: `void OpenIt(IOpenable thing)`. It works in arrays, `IOpenable[] crypt = [new Chest(), new Door()];`, and in fields and properties, such as an explorer's `ILightSource Light`. And `is`, from lesson 2.9.4, works with interfaces too: `if (thing is IOpenable openable)` asks whether an object keeps a promise, and names it if it does.

            **The rules:**

            1. An interface is a type: use it for variables, parameters, return values, fields, properties and arrays.
            2. Any object whose class implements it fits, with no cast.
            3. Through it, you can use only what the interface promises.
            4. The object's own class decides what each call does.
            5. `x is IOpenable openable` checks whether an object keeps the promise, and names it if it does.
            6. When code only needs what an interface promises, ask for the interface, not a class.

            **Common mistakes:**

            - Using a member the interface doesn't promise: `thing.Knock()` through an IOpenable is **CS1061**, 'IOpenable' does not contain a definition for 'Knock'. Add it to the interface if every openable thing should have it, or check for the class with is.
            - Putting an interface variable into a class variable: `Door door = thing;` is **CS0266**, Cannot implicitly convert type 'IOpenable' to 'Door'. The thing might be a chest. Use `if (thing is Door door)` instead.
            - Storing an object whose class doesn't implement the interface. A Rock that never promised to open won't go into an IOpenable variable: the compiler stops it.
            """,
        UnderTheHood = """
            An interface variable holds a reference, exactly like the class variables of unit 2.5. `IOpenable thing = chest;` doesn't copy the chest or change it. Both variables point at the same object; they just let you see different members of it.

            When the program runs `thing.Open()`, it can't know in advance which class's Open to run, because the object might be anything that keeps the promise. So it looks at the object's class, finds the method that keeps IOpenable's Open (the pairing from lesson 2.10.2), and runs that. It's the same kind of late decision as the virtual methods of lesson 2.8.5, found through the interface instead of through a family of classes.

            **Why it matters as programs grow.** A method that takes an IOpenable doesn't change when you add a portcullis next month: the portcullis implements IOpenable, and it just works. And because the method can only use what the interface promises, it can't come to depend on anything else about doors. That's why so many of .NET's own methods ask for interfaces. Unit 3.4's IEnumerable is one: lists, arrays and almost every other collection implement it, so code written for IEnumerable works with all of them.

            Abstractions are also how Emberfall will keep its rules in plain C#, apart from Unity, when it moves there in Part 5: the rules ask for what they need, and don't care what provides it.
            """,
        Examples =
        [
            new WorkedExample(
                "One variable, many kinds",
                """
                IOpenable thing = new Chest();
                thing.Open();
                thing = new Door();
                thing.Open();

                interface IOpenable
                {
                    void Open();
                }

                class Chest : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The chest's lid creaks open.");
                    }
                }

                class Door : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The door swings inward.");
                    }
                }
                """,
                """
                This prints `The chest's lid creaks open.` and then `The door swings inward.`

                One variable, declared as IOpenable, holds a chest and then a door. The same line, `thing.Open();`, runs Chest's Open the first time and Door's the second, because the object in the variable decides.

                **Try this:** give Door a Knock method and call `thing.Knock();` after the second Open. Read the error: the variable only promises Open.
                """),
            new WorkedExample(
                "A method for anything openable",
                """
                IOpenable[] crypt = [new Door(), new Coffin(), new Chest()];
                foreach (IOpenable thing in crypt)
                {
                    OpenWithCare(thing);
                }

                void OpenWithCare(IOpenable thing)
                {
                    Console.Write("Carefully... ");
                    thing.Open();
                }

                interface IOpenable
                {
                    void Open();
                }

                class Door : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("the door swings inward.");
                    }
                }

                class Coffin : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("the coffin lid grinds aside.");
                    }
                }

                class Chest : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("the chest's lid creaks open.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Carefully... the door swings inward.
                Carefully... the coffin lid grinds aside.
                Carefully... the chest's lid creaks open.
                ```

                The array's type is IOpenable[], so it can hold a door, a coffin and a chest side by side. The foreach hands each one to OpenWithCare, whose parameter is an IOpenable. OpenWithCare was written once, and it would work just as well for a gate or a trapdoor: it only asks for something openable.

                **Try this:** add a `Trapdoor` class that implements IOpenable, and put one at the end of the array. OpenWithCare doesn't change.
                """),
            new WorkedExample(
                "Does it keep the promise?",
                """
                Thing[] room = [new Thing("rug"), new Pot("clay pot"), new Thing("bench"), new Pot("urn")];
                foreach (Thing thing in room)
                {
                    if (thing is IBreakable breakable)
                    {
                        breakable.Break();
                    }
                    else
                    {
                        Console.WriteLine($"The {thing.Name} won't break.");
                    }
                }

                interface IBreakable
                {
                    void Break();
                }

                class Thing(string name)
                {
                    public string Name { get; } = name;
                }

                class Pot(string name) : Thing(name), IBreakable
                {
                    public void Break()
                    {
                        Console.WriteLine($"You smash the {Name} to pieces.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The rug won't break.
                You smash the clay pot to pieces.
                The bench won't break.
                You smash the urn to pieces.
                ```

                The room is an array of Things, and only some of them can break. `thing is IBreakable breakable` asks each one whether its class keeps IBreakable's promise. For the pots it does, and breakable names the same pot as an IBreakable, so Break can be called. For the rug and the bench it doesn't, and the else branch runs.

                **Try this:** add a `Rug` class derived from Thing that doesn't implement IBreakable, and use it for the rug. Nothing changes, because the check is about promises, not class names.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IOpenable thing = new Door();
                thing.Knock();

                interface IOpenable
                {
                    void Open();
                }

                class Door : IOpenable
                {
                    public void Open()
                    {
                        Console.WriteLine("The door swings inward.");
                    }

                    public void Knock()
                    {
                        Console.WriteLine("Knock, knock.");
                    }
                }
                """,
                "What happens?",
                ["Error CS1061: IOpenable doesn't promise a Knock", "It prints Knock, knock.", "It crashes when it runs, because the variable isn't a Door", "Error CS0144: IOpenable can't be made"],
                0,
                "The object really is a door, but the variable's declared type is IOpenable, and that decides what you can use. IOpenable only promises Open."),
            new PredictQuestion(
                """
                IDamageable[] targets = [new Barrel(), new Dummy(), new Barrel()];
                foreach (IDamageable target in targets)
                {
                    target.TakeDamage(10);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Barrel : IDamageable
                {
                    public void TakeDamage(int amount) => Console.WriteLine("Crack!");
                }

                class Dummy : IDamageable
                {
                    public void TakeDamage(int amount) => Console.WriteLine("Thud.");
                }
                """,
                "What does this print?",
                ["Crack! / Thud. / Crack!", "Crack! / Crack! / Crack!", "Thud. / Thud. / Thud.", "Error: an array can't hold two different classes"],
                0,
                "The array holds three objects of two classes, all damageable. Each call runs the TakeDamage of the object it's made on."),
            new PredictQuestion(
                """
                Thing[] pack = [new Thing("rope"), new Lantern("lantern"), new Thing("map")];
                int lit = 0;
                foreach (Thing thing in pack)
                {
                    if (thing is ILightSource light)
                    {
                        light.Light();
                        lit++;
                    }
                }

                Console.WriteLine($"{lit} lit");

                interface ILightSource
                {
                    void Light();
                }

                class Thing(string name)
                {
                    public string Name { get; } = name;
                }

                class Lantern(string name) : Thing(name), ILightSource
                {
                    public void Light() => Console.WriteLine("The lantern glows.");
                }
                """,
                "What does this print?",
                ["The lantern glows. / 1 lit", "The lantern glows. / 3 lit", "1 lit", "Error: a Thing can't be checked against an interface"],
                0,
                "Only the lantern's class implements ILightSource, so only it passes the is check. The rope and the map are skipped."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Open anything",
                Prompt = """
                    OpenIt only accepts chests, so passing it a door won't build. Change its parameter so it accepts anything openable. Then it prints:

                    ```text
                    Carefully... The chest's lid creaks open.
                    Carefully... The door swings inward.
                    ```
                    """,
                StarterCode = """
                    OpenIt(new Chest());
                    OpenIt(new Door());

                    void OpenIt(Chest thing)
                    {
                        Console.Write("Carefully... ");
                        thing.Open();
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Chest : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }
                    }
                    """,
                ExpectedOutput = "Carefully... The chest's lid creaks open.\nCarefully... The door swings inward.",
                MustContain = ["(IOpenable "],
                Hint = "One word changes: the parameter's type. What do a chest and a door have in common?",
                Solution = """
                    OpenIt(new Chest());
                    OpenIt(new Door());

                    void OpenIt(IOpenable thing)
                    {
                        Console.Write("Carefully... ");
                        thing.Open();
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Chest : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest's lid creaks open.");
                        }
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The crypt, in a loop",
                Prompt = """
                    Write an interface `IOpenable` with a method `Open`, and three classes that implement it: `Door`, `Coffin` and `Gate`. Put one of each in an `IOpenable[]` array and open them all with a foreach loop:

                    ```text
                    The door swings inward.
                    The coffin lid grinds aside.
                    The gate grinds upward.
                    ```
                    """,
                ExpectedOutput = "The door swings inward.\nThe coffin lid grinds aside.\nThe gate grinds upward.",
                MustContain = ["IOpenable[]", "foreach (IOpenable "],
                Hint = "IOpenable[] crypt = [new Door(), new Coffin(), new Gate()]; then a foreach whose loop variable is an IOpenable.",
                Solution = """
                    IOpenable[] crypt = [new Door(), new Coffin(), new Gate()];
                    foreach (IOpenable thing in crypt)
                    {
                        thing.Open();
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Door : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The door swings inward.");
                        }
                    }

                    class Coffin : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The coffin lid grinds aside.");
                        }
                    }

                    class Gate : IOpenable
                    {
                        public void Open()
                        {
                            Console.WriteLine("The gate grinds upward.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e3",
                Tier = ExerciseTier.Core,
                Title = "One strike, any target",
                Prompt = """
                    Write an interface `IDamageable` with a method `TakeDamage(int amount)`, and two classes that implement it: `Barrel` prints `The barrel splits: 10 damage.` and `Skeleton` prints `Bones scatter: 10 damage.`, each with the amount it's given. Then write a method `Strike` that takes any IDamageable, prints `You strike! ` with Write, and deals it 10 damage. Strike a barrel and a skeleton:

                    ```text
                    You strike! The barrel splits: 10 damage.
                    You strike! Bones scatter: 10 damage.
                    ```
                    """,
                ExpectedOutput = "You strike! The barrel splits: 10 damage.\nYou strike! Bones scatter: 10 damage.",
                MustContain = ["(IDamageable ", "class Barrel : IDamageable", "class Skeleton : IDamageable"],
                MustNotContain = ["10 damage"],
                Hint = "Strike's parameter is an IDamageable. Pass it new Barrel() and then new Skeleton().",
                Solution = """
                    Strike(new Barrel());
                    Strike(new Skeleton());

                    void Strike(IDamageable target)
                    {
                        Console.Write("You strike! ");
                        target.TakeDamage(10);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Barrel : IDamageable
                    {
                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"The barrel splits: {amount} damage.");
                        }
                    }

                    class Skeleton : IDamageable
                    {
                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"Bones scatter: {amount} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write an interface `ILightSource` with a read-only int `Brightness` and a method `Light`. Implement it in `Torch` (brightness 3), `Lantern` (5) and `Candle` (1). Put one of each in an `ILightSource[]` array, light them all in a loop, and add up their brightness as you go:

                    ```text
                    The torch flares.
                    The lantern glows amber.
                    The candle flickers.
                    Total brightness: 9
                    ```
                    """,
                ExpectedOutput = "The torch flares.\nThe lantern glows amber.\nThe candle flickers.\nTotal brightness: 9",
                MustContain = ["interface ILightSource", "ILightSource[]", "+="],
                MustNotContain = ["Total brightness: 9"],
                Hint = "Start a total at 0 before the loop. Inside it, call Light and add the light's Brightness with +=.",
                Solution = """
                    ILightSource[] lights = [new Torch(), new Lantern(), new Candle()];
                    int total = 0;
                    foreach (ILightSource light in lights)
                    {
                        light.Light();
                        total += light.Brightness;
                    }

                    Console.WriteLine($"Total brightness: {total}");

                    interface ILightSource
                    {
                        int Brightness { get; }
                        void Light();
                    }

                    class Torch : ILightSource
                    {
                        public int Brightness => 3;

                        public void Light()
                        {
                            Console.WriteLine("The torch flares.");
                        }
                    }

                    class Lantern : ILightSource
                    {
                        public int Brightness => 5;

                        public void Light()
                        {
                            Console.WriteLine("The lantern glows amber.");
                        }
                    }

                    class Candle : ILightSource
                    {
                        public int Brightness => 1;

                        public void Light()
                        {
                            Console.WriteLine("The candle flickers.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Only what can break",
                Prompt = """
                    This loop only prints each thing's name. Change it so that anything whose class implements IBreakable is broken, and everything else gets `The rug won't break.`, with its own name:

                    ```text
                    The rug won't break.
                    You smash the clay pot to pieces.
                    You smash the urn to pieces.
                    The bench won't break.
                    ```
                    """,
                StarterCode = """
                    Thing[] room = [new Thing("rug"), new Pot("clay pot"), new Pot("urn"), new Thing("bench")];
                    foreach (Thing thing in room)
                    {
                        Console.WriteLine(thing.Name);
                    }

                    interface IBreakable
                    {
                        void Break();
                    }

                    class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Pot(string name) : Thing(name), IBreakable
                    {
                        public void Break()
                        {
                            Console.WriteLine($"You smash the {Name} to pieces.");
                        }
                    }
                    """,
                ExpectedOutput = "The rug won't break.\nYou smash the clay pot to pieces.\nYou smash the urn to pieces.\nThe bench won't break.",
                MustContain = ["is IBreakable"],
                Hint = "if (thing is IBreakable breakable) gives you a name to call Break on. The else branch prints the line with thing.Name.",
                Solution = """
                    Thing[] room = [new Thing("rug"), new Pot("clay pot"), new Pot("urn"), new Thing("bench")];
                    foreach (Thing thing in room)
                    {
                        if (thing is IBreakable breakable)
                        {
                            breakable.Break();
                        }
                        else
                        {
                            Console.WriteLine($"The {thing.Name} won't break.");
                        }
                    }

                    interface IBreakable
                    {
                        void Break();
                    }

                    class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Pot(string name) : Thing(name), IBreakable
                    {
                        public void Break()
                        {
                            Console.WriteLine($"You smash the {Name} to pieces.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The toughest target",
                Prompt = """
                    Write an interface `ITarget` with a read-only string `Name` and a read-only int `Health`, and three classes that implement it: `Barrel` (barrel, 20 health), `Wolf` (wolf, 45) and `Door` (door, 30). Then write a method `ITarget Toughest(ITarget[] targets)` that returns the target with the most health. Use it on one of each, and print:

                    ```text
                    The toughest is the wolf, with 45 health.
                    ```
                    """,
                ExpectedOutput = "The toughest is the wolf, with 45 health.",
                MustContain = ["interface ITarget", "ITarget Toughest(ITarget[] "],
                MustNotContain = ["the wolf, with"],
                Hint = "Start with the first target as the best so far, then loop and keep any with more health, as in lesson 1.8.6. The method returns an ITarget, so the caller can read its Name and Health.",
                Solution = """
                    ITarget toughest = Toughest([new Barrel(), new Wolf(), new Door()]);
                    Console.WriteLine($"The toughest is the {toughest.Name}, with {toughest.Health} health.");

                    ITarget Toughest(ITarget[] targets)
                    {
                        ITarget best = targets[0];
                        foreach (ITarget target in targets)
                        {
                            if (target.Health > best.Health)
                            {
                                best = target;
                            }
                        }

                        return best;
                    }

                    interface ITarget
                    {
                        string Name { get; }
                        int Health { get; }
                    }

                    class Barrel : ITarget
                    {
                        public string Name => "barrel";
                        public int Health => 20;
                    }

                    class Wolf : ITarget
                    {
                        public string Name => "wolf";
                        public int Health => 45;
                    }

                    class Door : ITarget
                    {
                        public string Name => "door";
                        public int Health => 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An explorer's light",
                Prompt = """
                    Write an interface `ILightSource` with a read-only string `Name` and a read-only int `Range`, and two classes that implement it: `Candle` (candle, range 2) and `Lantern` (lantern, range 6). Write `class Explorer` with a property `ILightSource Light { get; set; }` that starts as a new Candle, and a method `LookAround` that prints how far its light reaches. Let the explorer look around, swap the candle for a lantern, and look again:

                    ```text
                    By the candle's light, you see 2 paces ahead.
                    By the lantern's light, you see 6 paces ahead.
                    ```
                    """,
                ExpectedOutput = "By the candle's light, you see 2 paces ahead.\nBy the lantern's light, you see 6 paces ahead.",
                MustContain = ["interface ILightSource", "ILightSource Light { get; set; }"],
                MustNotContain = ["2 paces", "6 paces"],
                Hint = "The explorer holds its light as a part, as in unit 2.7, but the part's type is the interface, so any light fits. LookAround reads Light.Name and Light.Range.",
                Solution = """
                    var mara = new Explorer();
                    mara.LookAround();
                    mara.Light = new Lantern();
                    mara.LookAround();

                    interface ILightSource
                    {
                        string Name { get; }
                        int Range { get; }
                    }

                    class Candle : ILightSource
                    {
                        public string Name => "candle";
                        public int Range => 2;
                    }

                    class Lantern : ILightSource
                    {
                        public string Name => "lantern";
                        public int Range => 6;
                    }

                    class Explorer
                    {
                        public ILightSource Light { get; set; } = new Candle();

                        public void LookAround()
                        {
                            Console.WriteLine($"By the {Light.Name}'s light, you see {Light.Range} paces ahead.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The smash command",
                Prompt = """
                    Write an interface `IBreakable` with a method `Break`, a class `Thing(string name)` with a read-only `Name`, and a class `Pot(string name)` derived from Thing that also implements IBreakable. Fill a room with a rug, a clay pot, a bench and an urn, where only the clay pot and the urn are pots.

                    Then loop: ask `What do you smash? (or done)` and read a name, trimmed and in lower case (or `done` if there's nothing to read). Stop at `done`. Otherwise find the thing with that name, using a method `Thing? Find(Thing[] things, string name)` that returns null if there isn't one, and smash it if it can break. If the player types `urn`, `bench`, `chair`, `Clay pot` and `done`, it prints:

                    ```text
                    What do you smash? (or done)
                    You smash the urn to pieces.
                    What do you smash? (or done)
                    The bench won't break.
                    What do you smash? (or done)
                    There's no chair here.
                    What do you smash? (or done)
                    You smash the clay pot to pieces.
                    What do you smash? (or done)
                    The dust settles.
                    ```
                    """,
                ExpectedOutput = "What do you smash? (or done)\nYou smash the urn to pieces.\nWhat do you smash? (or done)\nThe bench won't break.\nWhat do you smash? (or done)\nThere's no chair here.\nWhat do you smash? (or done)\nYou smash the clay pot to pieces.\nWhat do you smash? (or done)\nThe dust settles.",
                Input = ["urn", "bench", "chair", "Clay pot", "done"],
                MustContain = ["interface IBreakable", "Thing? Find(Thing[] things, string name)", "is IBreakable"],
                Hint = "Inside the loop: if Find gave null, say there's no such thing; else if it is IBreakable, break it; else say it won't break.",
                Solution = """
                    Thing[] room = [new Thing("rug"), new Pot("clay pot"), new Thing("bench"), new Pot("urn")];

                    while (true)
                    {
                        Console.WriteLine("What do you smash? (or done)");
                        string name = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (name == "done")
                        {
                            break;
                        }

                        Thing? target = Find(room, name);
                        if (target is null)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (target is IBreakable breakable)
                        {
                            breakable.Break();
                        }
                        else
                        {
                            Console.WriteLine($"The {target.Name} won't break.");
                        }
                    }

                    Console.WriteLine("The dust settles.");

                    Thing? Find(Thing[] things, string name)
                    {
                        foreach (Thing thing in things)
                        {
                            if (thing.Name == name)
                            {
                                return thing;
                            }
                        }

                        return null;
                    }

                    interface IBreakable
                    {
                        void Break();
                    }

                    class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Pot(string name) : Thing(name), IBreakable
                    {
                        public void Break()
                        {
                            Console.WriteLine($"You smash the {Name} to pieces.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.4.d1",
                Prompt = "This should print the two lines below, but Sharpen reports **CS1061**: 'IOpenable' does not contain a definition for 'Knock'. Every openable thing in this crypt can be knocked on, so make knocking part of the promise.\n\n```text\nKnock, knock. The door swings inward.\nKnock, knock. The coffin lid grinds aside.\n```",
                BrokenCode = """
                    IOpenable[] crypt = [new Door(), new Coffin()];
                    foreach (IOpenable thing in crypt)
                    {
                        thing.Knock();
                        thing.Open();
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Door : IOpenable
                    {
                        public void Knock() => Console.Write("Knock, knock. ");
                        public void Open() => Console.WriteLine("The door swings inward.");
                    }

                    class Coffin : IOpenable
                    {
                        public void Knock() => Console.Write("Knock, knock. ");
                        public void Open() => Console.WriteLine("The coffin lid grinds aside.");
                    }
                    """,
                ExpectedOutput = "Knock, knock. The door swings inward.\nKnock, knock. The coffin lid grinds aside.",
                Hint = "Through an IOpenable you can only use what IOpenable promises. Both classes already have a public Knock, so one line in the interface is enough.",
                Solution = """
                    IOpenable[] crypt = [new Door(), new Coffin()];
                    foreach (IOpenable thing in crypt)
                    {
                        thing.Knock();
                        thing.Open();
                    }

                    interface IOpenable
                    {
                        void Knock();
                        void Open();
                    }

                    class Door : IOpenable
                    {
                        public void Knock() => Console.Write("Knock, knock. ");
                        public void Open() => Console.WriteLine("The door swings inward.");
                    }

                    class Coffin : IOpenable
                    {
                        public void Knock() => Console.Write("Knock, knock. ");
                        public void Open() => Console.WriteLine("The coffin lid grinds aside.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.4.d2",
                Prompt = "This should open both things and knock on the door only, but Sharpen reports **CS0266**: Cannot implicitly convert type 'IOpenable' to 'Door'. The things aren't all doors. Check for a door before knocking. It should print:\n\n```text\nThe chest's lid creaks open.\nThe door swings inward.\nYour knock echoes down the hall.\n```",
                BrokenCode = """
                    IOpenable[] things = [new Chest(), new Door()];
                    foreach (IOpenable thing in things)
                    {
                        thing.Open();
                        Door door = thing;
                        door.Knock();
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Chest : IOpenable
                    {
                        public void Open() => Console.WriteLine("The chest's lid creaks open.");
                    }

                    class Door : IOpenable
                    {
                        public void Open() => Console.WriteLine("The door swings inward.");
                        public void Knock() => Console.WriteLine("Your knock echoes down the hall.");
                    }
                    """,
                ExpectedOutput = "The chest's lid creaks open.\nThe door swings inward.\nYour knock echoes down the hall.",
                Hint = "A cast would build, but the chest isn't a door, so it would crash. `if (thing is Door door)` checks first and names the door only when it is one.",
                Solution = """
                    IOpenable[] things = [new Chest(), new Door()];
                    foreach (IOpenable thing in things)
                    {
                        thing.Open();
                        if (thing is Door door)
                        {
                            door.Knock();
                        }
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    class Chest : IOpenable
                    {
                        public void Open() => Console.WriteLine("The chest's lid creaks open.");
                    }

                    class Door : IOpenable
                    {
                        public void Open() => Console.WriteLine("The door swings inward.");
                        public void Knock() => Console.WriteLine("Your knock echoes down the hall.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can a variable of type IOpenable hold?",
                null,
                ["Any object whose class implements IOpenable", "Only objects made with new IOpenable()", "Only objects of one class", "Only the Open method itself"],
                0,
                "An interface is a type. Any object that keeps its promise fits in a variable of that type, with no cast."),
            new QuizQuestion(
                "An IOpenable variable holds a Door. Which of the door's members can you use through it?",
                null,
                ["Only what IOpenable promises", "Everything Door has", "Nothing until you cast it", "Only Door's private members"],
                0,
                "The declared type decides what you can use. To use something only doors have, check with is Door door first."),
            new QuizQuestion(
                "What is an abstraction?",
                null,
                ["A type that says what something can do without saying how, such as an interface", "A class with no methods", "A variable that holds nothing", "A comment that explains code"],
                0,
                "Code that depends on an abstraction, such as IOpenable, works with any object that keeps the promise, including kinds written later."),
            new QuizQuestion(
                "Why write `void OpenIt(IOpenable thing)` rather than `void OpenIt(Chest thing)`?",
                null,
                ["It works for every openable thing, including ones written later", "It runs faster", "A class can't be a parameter's type", "It stops the chest being changed"],
                0,
                "Asking for the interface asks only for what the method needs. Doors, coffins and anything else openable can then be passed in."),
            new QuizQuestion(
                "How do you check whether something in a Thing variable can be broken, and use it if so?",
                null,
                ["if (thing is IBreakable breakable) { breakable.Break(); }", "if (thing == IBreakable) { thing.Break(); }", "if (IBreakable thing) { thing.Break(); }", "if (thing.IBreakable) { thing.Break(); }"],
                0,
                "is works with interfaces just as with classes: it checks whether the object's class keeps the promise and names it as an IBreakable if it does."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.4.c1", "Where can you use an interface as a type?", "For variables, parameters, return values, fields, properties and arrays. Any object whose class implements it fits."),
            new RecapCard("2.10.4.c2", "Through an interface variable, what decides what you can use, and what runs?", "The interface, the declared type, decides what you can use; the object's own class, the runtime type, decides which code runs."),
            new RecapCard("2.10.4.c3", "What is an abstraction?", "A type that says what something can do without saying how, such as an interface. Code that depends on one works with any object that keeps its promise."),
        ],
    };

    private static LessonContent InterfaceOrAbstractClass() => new()
    {
        LessonId = "2.10.5",
        Concept = """
            From a distance, an interface and an **abstract class** (lesson 2.8.7) look alike. Neither can be made with new, both list members that other classes must fill in, and both can be used as types. Choosing between them is one of the design decisions you'll make most often, and a wrong choice is painful to undo once many classes depend on it.

            The difference is what each can hold, and how many a class can have:

            - An abstract class is the top of a family. It can hold fields, constructors, protected members and finished code that every derived class shares. A class has only one base class.
            - An interface is a promise about something a type can do. It holds no fields and no constructors, its members are public, and a class can implement as many as it likes, whatever family it's in.

            Think of the difference between joining the family forge and earning a licence. Join the forge, and you inherit its tools, its workshop and its way of doing things, but you only have one family. A hunting licence or a trading licence comes with no tools at all, but anyone can earn one, and you can hold as many as you've earned.

            **Two questions to ask:**

            1. Is it "every X is a Y", with data or code they all share? Make Y an abstract class. Every wolf, bat and troll is a monster with a name, health and the same TakeDamage: that's a family.
            2. Is it "X can do Z", for classes that aren't one family? Make Z an interface. Monsters, barrels, doors and the hero can all take damage, but they aren't related: that's a promise.

            **Often, both:**

            ```
            IDamageable[] targets = [new Wolf("Grey"), new Barrel()];
            foreach (IDamageable target in targets)
            {
                target.TakeDamage(12);
            }

            interface IDamageable
            {
                void TakeDamage(int amount);
            }

            abstract class Monster(string name, int health) : IDamageable
            {
                public string Name { get; } = name;
                public int Health { get; private set; } = health;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(Health - amount, 0);
                    Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                }
            }

            class Wolf(string name) : Monster(name, 45)
            {
            }

            class Barrel : IDamageable
            {
                public void TakeDamage(int amount)
                {
                    Console.WriteLine("The barrel splits open.");
                }
            }
            ```

            ```text
            Grey takes 12 damage: 33 left.
            The barrel splits open.
            ```

            **Piece by piece:**

            - Monster is an abstract class: it holds each monster's name and health, and the one TakeDamage every monster shares. Wolf inherits all of it.
            - IDamageable is an interface: the one thing monsters and barrels have in common. Monster implements it once, for every monster; Barrel implements it its own way.
            - The array asks for the smallest thing it needs: anything damageable.
            - An abstract class can also keep a promise with an abstract member, as in `public abstract void Attack();`, leaving each derived class to fill it in.

            **The rules of thumb:**

            1. Shared data or shared code, for a true is-a family: an abstract class.
            2. A capability that unrelated classes share: an interface.
            3. A class that needs several of them: interfaces, because it can only have one base class.
            4. Both together are common: an interface for what can be done, and an abstract class that implements it for a family that does it the same way.

            **Common mistakes:**

            - A capability made into a class. If Damageable were an abstract class, a Barrel already derived from Container couldn't be damageable too: **CS1721**, Class 'Barrel' cannot have multiple base classes.
            - A family made into an interface, with the same Health and TakeDamage copied into every monster class. Copies drift apart, and one day one monster's health goes below 0.
            - Trying to keep data in an interface. A field there is **CS0525**. If the shared part needs to remember something, it's a job for a class.
            """,
        UnderTheHood = """
            Both kinds of plan become types in the compiled program, and neither can be made with new. The difference shows in the objects. A wolf made from a class derived from Monster carries Monster's fields: its name and health live inside every wolf. An interface adds nothing to the objects that implement it, because it has no fields to add.

            That's also why there's only one base class. Fields are set up by constructors that run in order down a single family, as lesson 2.8.4 showed, and that only works with one line of base classes. Promises have nothing to set up, so a class can make any number of them.

            Lesson 2.10.6 shows that interfaces can carry finished methods too, which blurs the line a little. They still can't hold fields, so anything that needs to remember a value still belongs in a class.

            .NET uses both side by side. Stream, the base of .NET's file and memory streams (unit 4.7), is an abstract class, because every stream shares a lot of code. It also implements IDisposable from unit 4.6, the promise that something can be closed when you're done with it, which plenty of things that aren't streams make too.
            """,
        Examples =
        [
            new WorkedExample(
                "Both together",
                """
                IDamageable[] targets = [new Wolf("Grey"), new Barrel()];
                foreach (IDamageable target in targets)
                {
                    target.TakeDamage(12);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                abstract class Monster(string name, int health) : IDamageable
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                    }
                }

                class Wolf(string name) : Monster(name, 45)
                {
                }

                class Barrel : IDamageable
                {
                    public void TakeDamage(int amount)
                    {
                        Console.WriteLine("The barrel splits open.");
                    }
                }
                """,
                """
                This prints `Grey takes 12 damage: 33 left.` and then `The barrel splits open.`

                Monster is the family: it holds the data and the shared code. IDamageable is the promise that crosses families. Wolf writes nothing, yet it's a monster with 45 health and it's damageable, because Monster implements IDamageable for the whole family.

                **Try this:** add `class Bat(string name) : Monster(name, 20)` and put Flit the bat in the array. Then add a `Crate` that implements IDamageable its own way.
                """),
            new WorkedExample(
                "A capability across families",
                """
                ITalker[] voices = [new Innkeeper(), new Parrot(), new Statue()];
                foreach (ITalker voice in voices)
                {
                    voice.Talk();
                }

                interface ITalker
                {
                    void Talk();
                }

                class Innkeeper : ITalker
                {
                    public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                }

                class Parrot : ITalker
                {
                    public void Talk() => Console.WriteLine("The parrot: Pretty gold! Pretty gold!");
                }

                class Statue : ITalker
                {
                    public void Talk() => Console.WriteLine("The statue whispers: turn back.");
                }
                """,
                """
                This prints:

                ```text
                Hild: A bed is one gold a night.
                The parrot: Pretty gold! Pretty gold!
                The statue whispers: turn back.
                ```

                A person, a bird and a lump of stone share nothing except that they talk, and each talks its own way. There's no data to share and no code in common, and no sensible family that holds all three. That's a promise, so it's an interface.

                **Try this:** imagine Talker as an abstract class instead. Now try to make the innkeeper a kind of Townsfolk as well. Which one has to give way?
                """),
            new WorkedExample(
                "A family with shared code",
                """
                Potion[] shelf = [new HealingPotion(25), new ManaPotion(20)];
                foreach (Potion potion in shelf)
                {
                    potion.Describe();
                }

                abstract class Potion(string name, int strength)
                {
                    public string Name { get; } = name;
                    public int Strength { get; } = strength;
                    public abstract string Effect { get; }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Effect}");
                    }
                }

                class HealingPotion(int strength) : Potion("Red tonic", strength)
                {
                    public override string Effect => $"heals {Strength}";
                }

                class ManaPotion(int strength) : Potion("Blue draught", strength)
                {
                    public override string Effect => $"restores {Strength} mana";
                }
                """,
                """
                This prints `Red tonic: heals 25` and then `Blue draught: restores 20 mana`.

                Every potion has a name and a strength, and every one describes itself the same way. That's shared data and shared code, so Potion is an abstract class. Only the effect differs, so it's abstract, and each kind fills it in. An interface couldn't hold Name and Strength's values, so each potion class would have to repeat them.

                **Try this:** add a `StaminaPotion` that `restores 15 stamina`. It's one line of its own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Container
                {
                    public void Store(string item) => Console.WriteLine($"You put the {item} in.");
                }

                abstract class Damageable
                {
                    public abstract void TakeDamage(int amount);
                }

                class Barrel : Container, Damageable
                {
                    public override void TakeDamage(int amount) => Console.WriteLine("Crack!");
                }
                """,
                "What does the compiler say?",
                ["Error CS1721: Barrel can't have two base classes", "Nothing: a barrel is both", "Error CS1722: Damageable must come first", "Error CS0525: Damageable has no fields"],
                0,
                "Container and Damageable are both classes, so Barrel would have two base classes. Being damageable is a capability, so it should be an interface."),
            new PredictQuestion(
                """
                var grey = new Wolf("Grey");
                var ash = new Wolf("Ash");
                IDamageable target = grey;
                target.TakeDamage(20);
                Console.WriteLine($"{grey.Name}: {grey.Health}, {ash.Name}: {ash.Health}");

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                abstract class Monster(string name, int health) : IDamageable
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }

                class Wolf(string name) : Monster(name, 45)
                {
                }
                """,
                "What does this print?",
                ["Grey: 25, Ash: 45", "Grey: 45, Ash: 45", "Grey: 25, Ash: 25", "Error: target is a copy of grey, so grey can't change"],
                0,
                "target and grey refer to the same wolf, so hitting target hurts Grey. Health is a field of each monster, kept in each object, so Ash is untouched."),
            new PredictQuestion(
                """
                IAttacker[] attackers = [new Goblin("Snag"), new ArrowTrap()];
                foreach (IAttacker attacker in attackers)
                {
                    attacker.Attack();
                }

                interface IAttacker
                {
                    void Attack();
                }

                abstract class Monster(string name) : IAttacker
                {
                    public string Name { get; } = name;
                    public abstract void Attack();
                }

                class Goblin(string name) : Monster(name)
                {
                    public override void Attack() => Console.WriteLine($"{Name} stabs with a rusty knife.");
                }

                class ArrowTrap : IAttacker
                {
                    public void Attack() => Console.WriteLine("Arrows hiss from the walls.");
                }
                """,
                "What does this print?",
                ["Snag stabs with a rusty knife. / Arrows hiss from the walls.", "Error CS0535: Monster doesn't implement Attack", "Arrows hiss from the walls.", "Error: an abstract method can't keep an interface's promise"],
                0,
                "Monster keeps IAttacker's promise with an abstract Attack, and Goblin fills it in with override. ArrowTrap implements IAttacker directly. Both fit in the array."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A capability: an interface",
                Prompt = """
                    An innkeeper and a parrot have nothing in common except that they talk. Write an interface `ITalker` with a method `Talk`, and two classes that implement it, `Innkeeper` and `Parrot`. Put one of each in an `ITalker[]` array and let them all talk:

                    ```text
                    Hild: A bed is one gold a night.
                    The parrot: Pretty gold! Pretty gold!
                    ```
                    """,
                ExpectedOutput = "Hild: A bed is one gold a night.\nThe parrot: Pretty gold! Pretty gold!",
                MustContain = ["interface ITalker", "class Innkeeper : ITalker", "class Parrot : ITalker", "ITalker[]"],
                Hint = "One interface with one method, two classes that each implement it their own way, and a foreach over the array.",
                Solution = """
                    ITalker[] voices = [new Innkeeper(), new Parrot()];
                    foreach (ITalker voice in voices)
                    {
                        voice.Talk();
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Innkeeper : ITalker
                    {
                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }

                    class Parrot : ITalker
                    {
                        public void Talk() => Console.WriteLine("The parrot: Pretty gold! Pretty gold!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A family: an abstract class",
                Prompt = """
                    Every weapon has a name and a damage, and describes itself the same way; only its verb differs. Write `abstract class Weapon(string name, int damage)` with read-only `Name` and `Damage`, an abstract read-only string `Verb`, and a method `Describe` that prints the line below. Derive `Sword`, an iron sword with 9 damage that slashes, and `Hammer`, a war hammer with 12 that crushes. Describe one of each:

                    ```text
                    Iron sword slashes for 9.
                    War hammer crushes for 12.
                    ```
                    """,
                ExpectedOutput = "Iron sword slashes for 9.\nWar hammer crushes for 12.",
                MustContain = ["abstract class Weapon(string name, int damage)", "public abstract string Verb { get; }", "public override string Verb"],
                MustNotContain = ["slashes for", "crushes for"],
                Hint = "Give Sword a constructor that passes its name and damage up with base(...), as in lesson 2.8.4. Describe uses Name, Verb and Damage.",
                Solution = """
                    Weapon[] rack = [new Sword(), new Hammer()];
                    foreach (Weapon weapon in rack)
                    {
                        weapon.Describe();
                    }

                    abstract class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} {Verb} for {Damage}.");
                        }
                    }

                    class Sword : Weapon
                    {
                        public Sword() : base("Iron sword", 9)
                        {
                        }

                        public override string Verb => "slashes";
                    }

                    class Hammer : Weapon
                    {
                        public Hammer() : base("War hammer", 12)
                        {
                        }

                        public override string Verb => "crushes";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A capability, not a family",
                Prompt = """
                    This won't build: Barrel is already a Container, so it can't also be derived from Damageable (**CS1721**). Being damageable is a capability, not a family. Turn Damageable into an interface called `IDamageable`, and make Barrel a Container that implements it. Then it prints:

                    ```text
                    You put the apples in.
                    The barrel splits: 10 damage. Apples everywhere.
                    ```
                    """,
                StarterCode = """
                    var barrel = new Barrel();
                    barrel.Store("apples");
                    barrel.TakeDamage(10);

                    class Container
                    {
                        public void Store(string item)
                        {
                            Console.WriteLine($"You put the {item} in.");
                        }
                    }

                    abstract class Damageable
                    {
                        public abstract void TakeDamage(int amount);
                    }

                    class Barrel : Container, Damageable
                    {
                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"The barrel splits: {amount} damage. Apples everywhere.");
                        }
                    }
                    """,
                ExpectedOutput = "You put the apples in.\nThe barrel splits: 10 damage. Apples everywhere.",
                MustContain = ["interface IDamageable", "class Barrel : Container, IDamageable"],
                MustNotContain = ["class Damageable", "override"],
                Hint = "In the interface, TakeDamage has no abstract and no public. In Barrel, it's an ordinary public method: no override, because there's no base-class method to replace.",
                Solution = """
                    var barrel = new Barrel();
                    barrel.Store("apples");
                    barrel.TakeDamage(10);

                    class Container
                    {
                        public void Store(string item)
                        {
                            Console.WriteLine($"You put the {item} in.");
                        }
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Barrel : Container, IDamageable
                    {
                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"The barrel splits: {amount} damage. Apples everywhere.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write an interface `IDamageable` with a method `TakeDamage(int amount)`, and `abstract class Monster(string name, int health)` that implements it: read-only Name, a Health only Monster can change, and a TakeDamage that never goes below 0 and prints the line below. Derive `Wolf` (45 health) and `Bat` (20 health) from Monster, and write `class Door` that implements IDamageable and prints `The door shudders.`. Put Grey the wolf, Flit the bat and a door in an `IDamageable[]` array and hit each for 10:

                    ```text
                    Grey takes 10 damage: 35 left.
                    Flit takes 10 damage: 10 left.
                    The door shudders.
                    ```
                    """,
                ExpectedOutput = "Grey takes 10 damage: 35 left.\nFlit takes 10 damage: 10 left.\nThe door shudders.",
                MustContain = ["interface IDamageable", "abstract class Monster", ": IDamageable", "IDamageable[]", "class Door : IDamageable"],
                MustNotContain = ["35 left", "10 left"],
                Hint = "abstract class Monster(string name, int health) : IDamageable. The wolf and the bat only pass their name and health up.",
                Solution = """
                    IDamageable[] targets = [new Wolf("Grey"), new Bat("Flit"), new Door()];
                    foreach (IDamageable target in targets)
                    {
                        target.TakeDamage(10);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    abstract class Monster(string name, int health) : IDamageable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                        }
                    }

                    class Wolf(string name) : Monster(name, 45)
                    {
                    }

                    class Bat(string name) : Monster(name, 20)
                    {
                    }

                    class Door : IDamageable
                    {
                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine("The door shudders.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Stop the copying",
                Prompt = """
                    Wolf and Bat each implement IMonster with their own copy of the same code, and the copies have drifted apart: the bat's health goes below 0. Monsters are a family that shares data and code, so replace IMonster with `abstract class Monster(string name, int health)` holding the one shared TakeDamage, and derive Wolf and Bat from it. Then it prints:

                    ```text
                    Grey takes 25 damage: 20 left.
                    Flit takes 25 damage: 0 left.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey");
                    var flit = new Bat("Flit");
                    grey.TakeDamage(25);
                    flit.TakeDamage(25);

                    interface IMonster
                    {
                        string Name { get; }
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class Wolf(string name) : IMonster
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 45;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                        }
                    }

                    class Bat(string name) : IMonster
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 20;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                            Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey takes 25 damage: 20 left.\nFlit takes 25 damage: 0 left.",
                MustContain = ["abstract class Monster(string name, int health)", "class Wolf(string name) : Monster(name, 45)", "class Bat(string name) : Monster(name, 20)"],
                MustNotContain = ["IMonster"],
                Hint = "Monster gets Name, Health and the TakeDamage that uses Math.Max. Wolf and Bat end up with empty bodies: they only pass their name and health up.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var flit = new Bat("Flit");
                    grey.TakeDamage(25);
                    flit.TakeDamage(25);

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                        }
                    }

                    class Wolf(string name) : Monster(name, 45)
                    {
                    }

                    class Bat(string name) : Monster(name, 20)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Townsfolk and merchants",
                Prompt = """
                    Every person in town has a name and greets you the same way: that's a family. Only some of them sell things: that's a capability. Write `abstract class Npc(string name)` with a read-only `Name` and a method `Greet` that prints `Hild nods at you.` with the name. Write an interface `IMerchant` with `int PriceOf(string item)`. Derive `Smith(string name)` from Npc, also implementing IMerchant, where a sword is 30 and anything else 0, and `Beggar(string name)`, which sells nothing.

                    Put Hild the smith and Old Tam the beggar in an `Npc[]` array. Greet each one, and if they're a merchant, say what a sword costs:

                    ```text
                    Hild nods at you.
                    Hild sells a sword for 30 gold.
                    Old Tam nods at you.
                    ```
                    """,
                ExpectedOutput = "Hild nods at you.\nHild sells a sword for 30 gold.\nOld Tam nods at you.",
                MustContain = ["abstract class Npc(string name)", "interface IMerchant", "Npc(name), IMerchant", "is IMerchant"],
                MustNotContain = ["for 30 gold"],
                Hint = "Inside the loop, `if (npc is IMerchant merchant)` gives you a name to call PriceOf on.",
                Solution = """
                    Npc[] town = [new Smith("Hild"), new Beggar("Old Tam")];
                    foreach (Npc npc in town)
                    {
                        npc.Greet();
                        if (npc is IMerchant merchant)
                        {
                            Console.WriteLine($"{npc.Name} sells a sword for {merchant.PriceOf("sword")} gold.");
                        }
                    }

                    interface IMerchant
                    {
                        int PriceOf(string item);
                    }

                    abstract class Npc(string name)
                    {
                        public string Name { get; } = name;

                        public void Greet()
                        {
                            Console.WriteLine($"{Name} nods at you.");
                        }
                    }

                    class Smith(string name) : Npc(name), IMerchant
                    {
                        public int PriceOf(string item) => item == "sword" ? 30 : 0;
                    }

                    class Beggar(string name) : Npc(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A promise passed down",
                Prompt = """
                    Write an interface `IAttacker` with a method `Attack`. Write `abstract class Monster(string name)` that implements it with a read-only `Name` and an abstract Attack, so every kind of monster must say how it attacks. Derive `Goblin(string name)`, whose Attack prints the first line below. Write `class ArrowTrap` that implements IAttacker directly. Put Snag the goblin and an arrow trap in an `IAttacker[]` array and let each attack:

                    ```text
                    Snag stabs with a rusty knife.
                    Arrows hiss from the walls.
                    ```
                    """,
                ExpectedOutput = "Snag stabs with a rusty knife.\nArrows hiss from the walls.",
                MustContain = ["abstract class Monster(string name) : IAttacker", "public abstract void Attack();", "public override void Attack()", "class ArrowTrap : IAttacker", "IAttacker[]"],
                MustNotContain = ["Snag stabs"],
                Hint = "Monster keeps IAttacker's promise with `public abstract void Attack();`. Goblin fills it in with override, as in lesson 2.8.7; ArrowTrap writes an ordinary public Attack.",
                Solution = """
                    IAttacker[] attackers = [new Goblin("Snag"), new ArrowTrap()];
                    foreach (IAttacker attacker in attackers)
                    {
                        attacker.Attack();
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    abstract class Monster(string name) : IAttacker
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Goblin(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} stabs with a rusty knife.");
                        }
                    }

                    class ArrowTrap : IAttacker
                    {
                        public void Attack()
                        {
                            Console.WriteLine("Arrows hiss from the walls.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tavern brawl",
                Prompt = """
                    A brawl breaks out at the inn. Write an interface `IDamageable` with a read-only bool `IsDown` and a method `TakeDamage(int amount)`. Write `abstract class Fighter(string name, int health)` that implements it: read-only Name, a Health only Fighter can change, IsDown when health is 0, and a TakeDamage that never goes below 0 and prints how much is left, or that the fighter goes down. Derive `Bandit(string name)` with 20 health. Write `class Table` that implements IDamageable: one hit smashes it.

                    The targets are Rook the bandit, a table and Vex the bandit, in that order. While anything is still standing, ask `Hit what? 1 to 3` and read a line, stopping if there's nothing to read. A number from 1 to 3 hits that target for 12; anything else prints `Pick one of the numbers.`. Count what's still standing with a method `int Standing(IDamageable[] things)`. At the end, print `The tavern falls quiet.`. If the player types `1`, `2`, `1`, `4`, `3` and `3`, it prints:

                    ```text
                    Hit what? 1 to 3
                    Rook takes 12: 8 left.
                    Hit what? 1 to 3
                    The table smashes into kindling.
                    Hit what? 1 to 3
                    Rook goes down.
                    Hit what? 1 to 3
                    Pick one of the numbers.
                    Hit what? 1 to 3
                    Vex takes 12: 8 left.
                    Hit what? 1 to 3
                    Vex goes down.
                    The tavern falls quiet.
                    ```
                    """,
                ExpectedOutput = "Hit what? 1 to 3\nRook takes 12: 8 left.\nHit what? 1 to 3\nThe table smashes into kindling.\nHit what? 1 to 3\nRook goes down.\nHit what? 1 to 3\nPick one of the numbers.\nHit what? 1 to 3\nVex takes 12: 8 left.\nHit what? 1 to 3\nVex goes down.\nThe tavern falls quiet.",
                Input = ["1", "2", "1", "4", "3", "3"],
                MustContain = ["interface IDamageable", "abstract class Fighter(string name, int health) : IDamageable", "class Table : IDamageable", "int Standing(IDamageable[] things)"],
                MustNotContain = ["8 left"],
                Hint = "The loop's condition is Standing(targets) > 0. targets[choice - 1] turns the player's 1 to 3 into an index from 0 to 2. A Table's IsDown can be { get; private set; }.",
                Solution = """
                    IDamageable[] targets = [new Bandit("Rook"), new Table(), new Bandit("Vex")];

                    while (Standing(targets) > 0)
                    {
                        Console.WriteLine($"Hit what? 1 to {targets.Length}");
                        string? text = Console.ReadLine();
                        if (text is null)
                        {
                            break;
                        }

                        if (!int.TryParse(text, out int choice) || choice < 1 || choice > targets.Length)
                        {
                            Console.WriteLine("Pick one of the numbers.");
                            continue;
                        }

                        targets[choice - 1].TakeDamage(12);
                    }

                    Console.WriteLine("The tavern falls quiet.");

                    int Standing(IDamageable[] things)
                    {
                        int count = 0;
                        foreach (IDamageable thing in things)
                        {
                            if (!thing.IsDown)
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    interface IDamageable
                    {
                        bool IsDown { get; }
                        void TakeDamage(int amount);
                    }

                    abstract class Fighter(string name, int health) : IDamageable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public bool IsDown => Health == 0;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine(IsDown ? $"{Name} goes down." : $"{Name} takes {amount}: {Health} left.");
                        }
                    }

                    class Bandit(string name) : Fighter(name, 20)
                    {
                    }

                    class Table : IDamageable
                    {
                        public bool IsDown { get; private set; } = false;

                        public void TakeDamage(int amount)
                        {
                            IsDown = true;
                            Console.WriteLine("The table smashes into kindling.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.5.d1",
                Prompt = "This should print `Snag stabs with a rusty knife.` and then `Arrows hiss from the walls.`, but Sharpen reports **CS0535**: 'Monster' does not implement interface member 'IAttacker.Attack()'. Goblin has an Attack, but Monster is the class that made the promise. Make Monster keep it, leaving each kind of monster to say how it attacks.",
                BrokenCode = """
                    IAttacker[] attackers = [new Goblin("Snag"), new ArrowTrap()];
                    foreach (IAttacker attacker in attackers)
                    {
                        attacker.Attack();
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    abstract class Monster(string name) : IAttacker
                    {
                        public string Name { get; } = name;
                    }

                    class Goblin(string name) : Monster(name)
                    {
                        public void Attack()
                        {
                            Console.WriteLine($"{Name} stabs with a rusty knife.");
                        }
                    }

                    class ArrowTrap : IAttacker
                    {
                        public void Attack()
                        {
                            Console.WriteLine("Arrows hiss from the walls.");
                        }
                    }
                    """,
                ExpectedOutput = "Snag stabs with a rusty knife.\nArrows hiss from the walls.",
                Hint = "An abstract class can keep a promise with an abstract member: add `public abstract void Attack();` to Monster. Goblin then overrides it.",
                Solution = """
                    IAttacker[] attackers = [new Goblin("Snag"), new ArrowTrap()];
                    foreach (IAttacker attacker in attackers)
                    {
                        attacker.Attack();
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    abstract class Monster(string name) : IAttacker
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Goblin(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} stabs with a rusty knife.");
                        }
                    }

                    class ArrowTrap : IAttacker
                    {
                        public void Attack()
                        {
                            Console.WriteLine("Arrows hiss from the walls.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.5.d2",
                Prompt = "This should print `Hild: A bed is one gold a night.` and then `The statue whispers: turn back.`, but Sharpen reports **CS1721**: Class 'Statue' cannot have multiple base classes: 'Ornament' and 'Talker'. Talking is a capability, not a family. Make Talker an interface called `ITalker`, and fix the rest to match.",
                BrokenCode = """
                    var hild = new Innkeeper();
                    var statue = new Statue();
                    hild.Talk();
                    statue.Talk();

                    abstract class Talker
                    {
                        public abstract void Talk();
                    }

                    class Ornament
                    {
                        public int Weight { get; } = 300;
                    }

                    class Innkeeper : Talker
                    {
                        public override void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }

                    class Statue : Ornament, Talker
                    {
                        public override void Talk() => Console.WriteLine("The statue whispers: turn back.");
                    }
                    """,
                ExpectedOutput = "Hild: A bed is one gold a night.\nThe statue whispers: turn back.",
                Hint = "In the interface, Talk has no abstract. In both classes, it's an ordinary public method with no override, and each class names ITalker after its base class, if it has one.",
                Solution = """
                    var hild = new Innkeeper();
                    var statue = new Statue();
                    hild.Talk();
                    statue.Talk();

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Ornament
                    {
                        public int Weight { get; } = 300;
                    }

                    class Innkeeper : ITalker
                    {
                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }

                    class Statue : Ornament, ITalker
                    {
                        public void Talk() => Console.WriteLine("The statue whispers: turn back.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which can hold fields and constructors?",
                null,
                ["An abstract class", "An interface", "Both", "Neither"],
                0,
                "An abstract class is a class: it can hold fields, constructors and shared code. An interface holds no data for its objects."),
            new QuizQuestion(
                "Wolves, bats and trolls all have a name, health and the same TakeDamage. What fits best?",
                null,
                ["An abstract class Monster that they're derived from", "An interface IMonster, with the code copied into each class", "A static class for each kind", "Three unrelated classes"],
                0,
                "Shared data and shared code for a true is-a family is what an abstract class is for. Copying it into each class lets the copies drift apart."),
            new QuizQuestion(
                "Monsters, barrels and doors can all be damaged. What fits best?",
                null,
                ["An interface IDamageable", "An abstract class Damageable", "Make Barrel and Door derived from Monster", "A bool field called damageable in each class"],
                0,
                "They aren't one family; they share a capability. That's a promise, and a barrel can make it even if it's already derived from something else."),
            new QuizQuestion(
                "Barrel is already derived from Container. Why can't Damageable be an abstract class as well?",
                null,
                ["A class can only have one base class: CS1721", "Abstract classes can't have methods", "Containers can't be damaged", "It can, as long as Damageable comes first"],
                0,
                "Barrel would need two base classes. As an interface, IDamageable can sit after Container: class Barrel : Container, IDamageable."),
            new QuizQuestion(
                "Can an abstract class implement an interface?",
                null,
                ["Yes, and it can keep a member abstract for its derived classes to fill in", "No, only ordinary classes can", "Only if it has no fields", "Only if the interface is empty"],
                0,
                "abstract class Monster : IAttacker can keep the promise with public abstract void Attack();. Every class derived from Monster then overrides Attack, and all of them are IAttackers."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.5.c1", "Abstract class or interface: which can hold data?", "An abstract class: fields, constructors and shared code. An interface holds no fields."),
            new RecapCard("2.10.5.c2", "When do you choose an interface?", "When classes that aren't one family share something they can do, or a class needs several such promises."),
            new RecapCard("2.10.5.c3", "When do you choose an abstract class?", "For a true is-a family that shares data or code, such as every monster's name, health and TakeDamage."),
        ],
    };

    private static LessonContent DefaultMethodsInInterfaces() => new()
    {
        LessonId = "2.10.6",
        Concept = """
            Emberfall is full of things to loot: bandits, chests, a wolf's den, a drowned sailor's satchel. Most of them describe themselves the same way: "The bandit carries 7 gold." Writing that same Describe in a dozen classes makes a dozen copies to keep in step. Worse, if you decide months in that every lootable thing needs a Describe, adding it to the interface breaks all twelve classes at once, each with CS0535.

            A **default interface method** is a method with a body inside an interface. Every class that implements the interface gets that version, unless the class writes its own.

            Think of a guild's standard contract. Most of it lists what you must do, but one clause says: unless agreed otherwise, you're paid at the end of the month. Nobody has to write that clause into their own contract. Anyone who wants a different arrangement writes their own, and theirs wins.

            **A Describe every lootable thing shares:**

            ```
            ILootable bandit = new Bandit();
            bandit.Describe();

            interface ILootable
            {
                string Name { get; }
                int Gold { get; }

                void Describe()
                {
                    Console.WriteLine($"The {Name} carries {Gold} gold.");
                }
            }

            class Bandit : ILootable
            {
                public string Name => "bandit";
                public int Gold => 7;
            }
            ```

            ```text
            The bandit carries 7 gold.
            ```

            **Piece by piece:**

            - Name and Gold are ordinary promises, with no bodies. Bandit keeps them.
            - `void Describe()` has a body, so it's a default. Bandit doesn't write a Describe, and still implements ILootable.
            - The body uses Name and Gold, the interface's own members. When it runs for the bandit, they're the bandit's Name and Gold.
            - `ILootable bandit` is an interface variable, as in lesson 2.10.4. That matters: the default belongs to the interface, so you call it through the interface.

            **Through the interface only.** A class doesn't get a default method as a member of its own. With `var bandit = new Bandit();`, the variable is a Bandit, and `bandit.Describe()` is **CS1061**, 'Bandit' does not contain a definition for 'Describe'. Put the object in an ILootable variable, parameter or array, and it works.

            **Writing your own version.** A class that wants something different writes a public method with the same signature, with no override. A chest might say "The chest holds 12 gold, under a mouldy cloak." Calls through ILootable then run the chest's version, and every other class still gets the default.

            **The rules:**

            1. Give an interface method a body to make it a default.
            2. The body can use the interface's other members, but never a field: an interface has none.
            3. A class gets the default without writing anything.
            4. Call it through the interface type.
            5. To change it for one class, write a public method with the same signature there, without override.
            6. Keep defaults small: the usual way of doing something, built from the interface's own promises.

            **Common mistakes:**

            - Calling it through a class variable: **CS1061**, as above.
            - Writing override on the class's own version: **CS0115**, no suitable method found to override.
            - Trying to give the interface something to remember, such as how many times it's been described. An interface can't have fields (**CS0525**), so a default can only use the interface's other members.
            """,
        UnderTheHood = """
            Default interface methods arrived in C# 8, in 2019. Before that, an interface could only list members, and adding one to an interface that many classes implemented broke every one of them. .NET's own interfaces are implemented by countless classes in other people's code, so its designers wanted a way to add a member with a sensible usual version. A default is that version.

            When the program runs a call such as `loot.Describe()`, it looks at the object's class first, as in lesson 2.10.4. If the class has its own public Describe, that runs. If not, the interface's default runs, for that object, so Name and Gold are that object's own.

            That's why it isn't inheritance. A class inherits its base class's members and can call them by their names. A default method stays in the interface: inside Bandit, a plain `Describe()` is CS0103, The name 'Describe' does not exist in the current context. The bandit can still reach it by treating itself as the interface, with a cast: `((ILootable)this).Describe()`.

            An interface property can have a body too, such as `bool IsEmpty => Gold == 0;`, and it works the same way.
            """,
        Examples =
        [
            new WorkedExample(
                "A default every class shares",
                """
                ILootable[] spoils = [new Bandit(), new Satchel()];
                foreach (ILootable loot in spoils)
                {
                    loot.Describe();
                }

                interface ILootable
                {
                    string Name { get; }
                    int Gold { get; }

                    void Describe()
                    {
                        Console.WriteLine($"The {Name} carries {Gold} gold.");
                    }
                }

                class Bandit : ILootable
                {
                    public string Name => "bandit";
                    public int Gold => 7;
                }

                class Satchel : ILootable
                {
                    public string Name => "satchel";
                    public int Gold => 3;
                }
                """,
                """
                This prints `The bandit carries 7 gold.` and then `The satchel carries 3 gold.`

                Neither class writes Describe. Both get ILootable's default, and when it runs, Name and Gold are read from whichever object it's running for. The array is ILootable[], so each call goes through the interface.

                **Try this:** add a `Den` class for a wolf's den with 0 gold. It needs only its Name and Gold.
                """),
            new WorkedExample(
                "Writing your own version",
                """
                ILootable[] spoils = [new Bandit(), new Chest(), new Satchel()];
                foreach (ILootable loot in spoils)
                {
                    loot.Describe();
                }

                interface ILootable
                {
                    string Name { get; }
                    int Gold { get; }

                    void Describe()
                    {
                        Console.WriteLine($"The {Name} carries {Gold} gold.");
                    }
                }

                class Bandit : ILootable
                {
                    public string Name => "bandit";
                    public int Gold => 7;
                }

                class Chest : ILootable
                {
                    public string Name => "chest";
                    public int Gold => 12;

                    public void Describe()
                    {
                        Console.WriteLine($"The {Name} holds {Gold} gold, under a mouldy cloak.");
                    }
                }

                class Satchel : ILootable
                {
                    public string Name => "satchel";
                    public int Gold => 3;
                }
                """,
                """
                This prints:

                ```text
                The bandit carries 7 gold.
                The chest holds 12 gold, under a mouldy cloak.
                The satchel carries 3 gold.
                ```

                Chest writes a public Describe with the same signature as the default, so calls through ILootable run the chest's own. There's no override: the chest is keeping the promise its own way, just as with any other member. The bandit and the satchel still get the default.

                **Try this:** call Describe on the chest through a Chest variable: `new Chest().Describe();`. That works, because Describe is now one of Chest's own members. Try the same with a Bandit.
                """),
            new WorkedExample(
                "Adding a member without breaking anyone",
                """
                IDamageable[] things = [new Barrel(), new Door()];
                foreach (IDamageable thing in things)
                {
                    thing.TakeDamage(20);
                    Console.WriteLine(thing.Status());
                }

                interface IDamageable
                {
                    string Name { get; }
                    int Health { get; }
                    void TakeDamage(int amount);

                    string Status() => Health == 0 ? $"The {Name} is broken." : $"The {Name} has {Health} health.";
                }

                class Barrel : IDamageable
                {
                    public string Name => "barrel";
                    public int Health { get; private set; } = 20;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }

                class Door : IDamageable
                {
                    public string Name => "door";
                    public int Health { get; private set; } = 50;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }
                """,
                """
                This prints `The barrel is broken.` and then `The door has 30 health.`

                Imagine Barrel and Door were written long ago, and Status is new. Because it has a body, adding it to IDamageable breaks neither class: both get it for free. Without the body, both would stop building until each had its own Status.

                A default can have an expression body, written with `=>`, like any other method.

                **Try this:** remove Status's body, leaving `string Status();`, and read the two errors. Then put the body back.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest();
                chest.Describe();

                interface ILootable
                {
                    int Gold { get; }

                    void Describe()
                    {
                        Console.WriteLine($"It holds {Gold} gold.");
                    }
                }

                class Chest : ILootable
                {
                    public int Gold => 12;
                }
                """,
                "What happens?",
                ["Error CS1061: a Chest variable can't see the interface's default", "It prints It holds 12 gold.", "Error CS0535: Chest doesn't implement Describe", "It prints It holds 0 gold."],
                0,
                "Chest implements ILootable without writing Describe, so the default is used, but only through the interface. Declare the variable as ILootable and it works."),
            new PredictQuestion(
                """
                IGreeter[] people = [new Innkeeper(), new Guard()];
                foreach (IGreeter person in people)
                {
                    person.Greet();
                }

                interface IGreeter
                {
                    string Name { get; }

                    void Greet() => Console.WriteLine($"{Name} nods at you.");
                }

                class Innkeeper : IGreeter
                {
                    public string Name => "Hild";
                }

                class Guard : IGreeter
                {
                    public string Name => "Bram";

                    public void Greet() => Console.WriteLine($"{Name}: Halt! State your business.");
                }
                """,
                "What does this print?",
                ["Hild nods at you. / Bram: Halt! State your business.", "Hild nods at you. / Bram nods at you.", "Hild: Halt! State your business. / Bram: Halt! State your business.", "Error CS0115: Guard's Greet needs override"],
                0,
                "Innkeeper gets the default. Guard writes its own public Greet with the same signature, and calls through the interface run the class's own version when there is one. No override is needed."),
            new PredictQuestion(
                """
                var chest = new Chest();
                ILootable loot = chest;
                chest.Describe();
                loot.Describe();

                interface ILootable
                {
                    void Describe() => Console.WriteLine("Something glints inside.");
                }

                class Chest : ILootable
                {
                    public void Describe() => Console.WriteLine("Twelve gold coins, under a mouldy cloak.");
                }
                """,
                "What does this print?",
                ["Twelve gold coins, under a mouldy cloak. / Twelve gold coins, under a mouldy cloak.", "Twelve gold coins, under a mouldy cloak. / Something glints inside.", "Something glints inside. / Something glints inside.", "Error CS1061 on chest.Describe()"],
                0,
                "Chest has its own public Describe, so the Chest variable can call it. Through the interface, the class's own version wins over the default too. The default only runs for classes that don't write one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "One body for everyone",
                Prompt = """
                    Barrel and Crate implement ISmashable, but neither has a Smash, so the program won't build. Don't add Smash to the classes: give the interface's Smash a body instead, printing `You smash the barrel to splinters.` with the thing's own Name. Then it prints:

                    ```text
                    You smash the barrel to splinters.
                    You smash the crate to splinters.
                    ```
                    """,
                StarterCode = """
                    ISmashable[] cellar = [new Barrel(), new Crate()];
                    foreach (ISmashable thing in cellar)
                    {
                        thing.Smash();
                    }

                    interface ISmashable
                    {
                        string Name { get; }
                        void Smash();
                    }

                    class Barrel : ISmashable
                    {
                        public string Name => "barrel";
                    }

                    class Crate : ISmashable
                    {
                        public string Name => "crate";
                    }
                    """,
                ExpectedOutput = "You smash the barrel to splinters.\nYou smash the crate to splinters.",
                MustContain = ["You smash the {Name} to splinters."],
                MustNotContain = ["public void Smash"],
                Hint = "Swap Smash's semicolon in the interface for a body in braces. Inside, Name is the Name of whichever thing is being smashed.",
                Solution = """
                    ISmashable[] cellar = [new Barrel(), new Crate()];
                    foreach (ISmashable thing in cellar)
                    {
                        thing.Smash();
                    }

                    interface ISmashable
                    {
                        string Name { get; }

                        void Smash()
                        {
                            Console.WriteLine($"You smash the {Name} to splinters.");
                        }
                    }

                    class Barrel : ISmashable
                    {
                        public string Name => "barrel";
                    }

                    class Crate : ISmashable
                    {
                        public string Name => "crate";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Townsfolk who nod",
                Prompt = """
                    Write an interface `IGreeter` with a read-only string `Name` and a default method `Greet` that prints the name followed by `nods at you.`. Implement it in `Innkeeper` (Hild) and `Smith` (Brann), without writing Greet in either. Put one of each in an `IGreeter[]` array and let them greet you:

                    ```text
                    Hild nods at you.
                    Brann nods at you.
                    ```
                    """,
                ExpectedOutput = "Hild nods at you.\nBrann nods at you.",
                MustContain = ["interface IGreeter", "IGreeter[]"],
                MustNotContain = ["public void Greet", "Hild nods", "Brann nods"],
                Hint = "The interface has Name with { get; } and Greet with a body. Each class only needs its Name.",
                Solution = """
                    IGreeter[] people = [new Innkeeper(), new Smith()];
                    foreach (IGreeter person in people)
                    {
                        person.Greet();
                    }

                    interface IGreeter
                    {
                        string Name { get; }

                        void Greet()
                        {
                            Console.WriteLine($"{Name} nods at you.");
                        }
                    }

                    class Innkeeper : IGreeter
                    {
                        public string Name => "Hild";
                    }

                    class Smith : IGreeter
                    {
                        public string Name => "Brann";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A guard with his own greeting",
                Prompt = """
                    Write the same `IGreeter` as before, with Name and a default Greet that prints the name followed by `nods at you.`. Implement it in `Innkeeper` (Hild), who uses the default, and `Guard` (Bram), who writes his own Greet that prints the name followed by `: Halt! State your business.`. Greet them through an `IGreeter[]` array:

                    ```text
                    Hild nods at you.
                    Bram: Halt! State your business.
                    ```
                    """,
                ExpectedOutput = "Hild nods at you.\nBram: Halt! State your business.",
                MustContain = ["interface IGreeter", "nods at you.", "public void Greet()", "IGreeter[]"],
                MustNotContain = ["override"],
                Hint = "The guard's Greet is an ordinary public method with the same signature as the default. No override.",
                Solution = """
                    IGreeter[] people = [new Innkeeper(), new Guard()];
                    foreach (IGreeter person in people)
                    {
                        person.Greet();
                    }

                    interface IGreeter
                    {
                        string Name { get; }

                        void Greet()
                        {
                            Console.WriteLine($"{Name} nods at you.");
                        }
                    }

                    class Innkeeper : IGreeter
                    {
                        public string Name => "Hild";
                    }

                    class Guard : IGreeter
                    {
                        public string Name => "Bram";

                        public void Greet()
                        {
                            Console.WriteLine($"{Name}: Halt! State your business.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Through the interface",
                Prompt = """
                    This won't build: a Satchel variable can't see ILootable's default Describe (**CS1061**). Fix it without adding a Describe to Satchel, by changing the type of the variable. Then it prints:

                    ```text
                    The satchel carries 3 gold.
                    ```
                    """,
                StarterCode = """
                    Satchel satchel = new Satchel();
                    satchel.Describe();

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Satchel : ILootable
                    {
                        public string Name => "satchel";
                        public int Gold => 3;
                    }
                    """,
                ExpectedOutput = "The satchel carries 3 gold.",
                MustContain = ["ILootable satchel"],
                MustNotContain = ["public void Describe"],
                Hint = "The default belongs to the interface, so the variable's declared type must be the interface.",
                Solution = """
                    ILootable satchel = new Satchel();
                    satchel.Describe();

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Satchel : ILootable
                    {
                        public string Name => "satchel";
                        public int Gold => 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write an interface `IQuestGiver` with a read-only string `Name`, a read-only string `Task`, and a default method `Offer` that prints the line below from them. Implement it in `Miller` (Old Ned, who needs you to find his lost goat) and `Priest` (Sister Ama, who needs you to light the shrine candles), without writing Offer in either. Let both offer their quests through an `IQuestGiver[]` array:

                    ```text
                    Old Ned needs help: find my lost goat.
                    Sister Ama needs help: light the shrine candles.
                    ```
                    """,
                ExpectedOutput = "Old Ned needs help: find my lost goat.\nSister Ama needs help: light the shrine candles.",
                MustContain = ["interface IQuestGiver", "void Offer()", "IQuestGiver[]"],
                MustNotContain = ["public void Offer", "Ned needs", "Ama needs"],
                Hint = "Offer's body prints $\"{Name} needs help: {Task}.\". Each class has two expression-bodied properties.",
                Solution = """
                    IQuestGiver[] givers = [new Miller(), new Priest()];
                    foreach (IQuestGiver giver in givers)
                    {
                        giver.Offer();
                    }

                    interface IQuestGiver
                    {
                        string Name { get; }
                        string Task { get; }

                        void Offer()
                        {
                            Console.WriteLine($"{Name} needs help: {Task}.");
                        }
                    }

                    class Miller : IQuestGiver
                    {
                        public string Name => "Old Ned";
                        public string Task => "find my lost goat";
                    }

                    class Priest : IQuestGiver
                    {
                        public string Name => "Sister Ama";
                        public string Task => "light the shrine candles";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A shopkeeper's markup",
                Prompt = """
                    Write an interface `IShopkeeper` with a read-only string `Name`, a read-only int `Markup` (a percentage), and a default method `int PriceOf(int baseValue)` that adds the markup: the base value plus baseValue × Markup / 100. Implement it in `Smith` (Brann, 20% markup) and `Trader` (Pell, 50%). A sword's base value is 30. Ask each, through an `IShopkeeper[]` array, what they want for it:

                    ```text
                    Brann asks 36 gold for the sword.
                    Pell asks 45 gold for the sword.
                    ```
                    """,
                ExpectedOutput = "Brann asks 36 gold for the sword.\nPell asks 45 gold for the sword.",
                MustContain = ["int PriceOf(int baseValue)", "IShopkeeper[]"],
                MustNotContain = ["public int PriceOf", "36 gold", "45 gold"],
                Hint = "A default can take parameters and return a value, like any method: int PriceOf(int baseValue) => baseValue + baseValue * Markup / 100;",
                Solution = """
                    IShopkeeper[] shops = [new Smith(), new Trader()];
                    foreach (IShopkeeper shop in shops)
                    {
                        Console.WriteLine($"{shop.Name} asks {shop.PriceOf(30)} gold for the sword.");
                    }

                    interface IShopkeeper
                    {
                        string Name { get; }
                        int Markup { get; }

                        int PriceOf(int baseValue) => baseValue + baseValue * Markup / 100;
                    }

                    class Smith : IShopkeeper
                    {
                        public string Name => "Brann";
                        public int Markup => 20;
                    }

                    class Trader : IShopkeeper
                    {
                        public string Name => "Pell";
                        public int Markup => 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Add a member without breaking anyone",
                Prompt = """
                    The loop asks each thing for its Status, but IDamageable has no Status yet. Add it to the interface as a default method returning text: `The barrel is broken.` when its Health is 0, and `The door has 30 health.` otherwise, with each thing's own name and health. Don't change Barrel or Door. Then it prints:

                    ```text
                    The barrel is broken.
                    The door has 30 health.
                    ```
                    """,
                StarterCode = """
                    IDamageable[] things = [new Barrel(), new Door()];
                    foreach (IDamageable thing in things)
                    {
                        thing.TakeDamage(20);
                        Console.WriteLine(thing.Status());
                    }

                    interface IDamageable
                    {
                        string Name { get; }
                        int Health { get; }
                        void TakeDamage(int amount);
                    }

                    class Barrel : IDamageable
                    {
                        public string Name => "barrel";
                        public int Health { get; private set; } = 20;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }

                    class Door : IDamageable
                    {
                        public string Name => "door";
                        public int Health { get; private set; } = 50;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
                ExpectedOutput = "The barrel is broken.\nThe door has 30 health.",
                MustContain = ["string Status()"],
                MustNotContain = ["public string Status"],
                Hint = "A ?: expression from lesson 1.12.1 picks between the two texts: Health == 0 ? ... : ....",
                Solution = """
                    IDamageable[] things = [new Barrel(), new Door()];
                    foreach (IDamageable thing in things)
                    {
                        thing.TakeDamage(20);
                        Console.WriteLine(thing.Status());
                    }

                    interface IDamageable
                    {
                        string Name { get; }
                        int Health { get; }
                        void TakeDamage(int amount);

                        string Status() => Health == 0 ? $"The {Name} is broken." : $"The {Name} has {Health} health.";
                    }

                    class Barrel : IDamageable
                    {
                        public string Name => "barrel";
                        public int Health { get; private set; } = 20;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }

                    class Door : IDamageable
                    {
                        public string Name => "door";
                        public int Health { get; private set; } = 50;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "After the ambush",
                Prompt = """
                    Write an interface `ILootable` with a read-only string `Name`, a read-only int `Gold`, a method `int TakeGold()` that empties the thing and returns what it held, and a default `Describe` that prints `The bandit carries 7 gold.` with the thing's own name and gold. Implement it in `Bandit` (7 gold), which uses the default, and `Chest` (12 gold), which writes its own Describe: `The chest holds 12 gold, under a mouldy cloak.`.

                    Describe both through an `ILootable[]` array. Then loop: ask `Loot what? (bandit, chest or leave)` and read a word, trimmed and in lower case (or `leave` if there's nothing to read). Stop at `leave`. Find the thing with that name using `ILootable? Find(ILootable[] things, string name)`, take its gold and add it to a running total. At the end, say how much gold you leave with. If the player types `chest`, `wolf`, `bandit`, `chest` and `leave`, it prints:

                    ```text
                    The bandit carries 7 gold.
                    The chest holds 12 gold, under a mouldy cloak.
                    Loot what? (bandit, chest or leave)
                    You take 12 gold.
                    Loot what? (bandit, chest or leave)
                    There's no wolf here.
                    Loot what? (bandit, chest or leave)
                    You take 7 gold.
                    Loot what? (bandit, chest or leave)
                    The chest is empty.
                    Loot what? (bandit, chest or leave)
                    You leave with 19 gold.
                    ```
                    """,
                ExpectedOutput = "The bandit carries 7 gold.\nThe chest holds 12 gold, under a mouldy cloak.\nLoot what? (bandit, chest or leave)\nYou take 12 gold.\nLoot what? (bandit, chest or leave)\nThere's no wolf here.\nLoot what? (bandit, chest or leave)\nYou take 7 gold.\nLoot what? (bandit, chest or leave)\nThe chest is empty.\nLoot what? (bandit, chest or leave)\nYou leave with 19 gold.",
                Input = ["chest", "wolf", "bandit", "chest", "leave"],
                MustContain = ["interface ILootable", "int TakeGold();", "ILootable? Find(ILootable[] things, string name)", "ILootable[]"],
                MustNotContain = ["19 gold", "carries 7", "holds 12"],
                Hint = "Gold can be { get; private set; }, so TakeGold can keep what it held in a local, set Gold to 0 and return it. TakeGold returning 0 means the thing is empty.",
                Solution = """
                    ILootable[] spoils = [new Bandit(), new Chest()];
                    foreach (ILootable item in spoils)
                    {
                        item.Describe();
                    }

                    int total = 0;
                    while (true)
                    {
                        Console.WriteLine("Loot what? (bandit, chest or leave)");
                        string word = (Console.ReadLine() ?? "leave").Trim().ToLower();
                        if (word == "leave")
                        {
                            break;
                        }

                        ILootable? loot = Find(spoils, word);
                        if (loot is null)
                        {
                            Console.WriteLine($"There's no {word} here.");
                            continue;
                        }

                        int gold = loot.TakeGold();
                        total += gold;
                        Console.WriteLine(gold > 0 ? $"You take {gold} gold." : $"The {loot.Name} is empty.");
                    }

                    Console.WriteLine($"You leave with {total} gold.");

                    ILootable? Find(ILootable[] things, string name)
                    {
                        foreach (ILootable thing in things)
                        {
                            if (thing.Name == name)
                            {
                                return thing;
                            }
                        }

                        return null;
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }
                        int TakeGold();

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Bandit : ILootable
                    {
                        public string Name => "bandit";
                        public int Gold { get; private set; } = 7;

                        public int TakeGold()
                        {
                            int taken = Gold;
                            Gold = 0;
                            return taken;
                        }
                    }

                    class Chest : ILootable
                    {
                        public string Name => "chest";
                        public int Gold { get; private set; } = 12;

                        public int TakeGold()
                        {
                            int taken = Gold;
                            Gold = 0;
                            return taken;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"The {Name} holds {Gold} gold, under a mouldy cloak.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.6.d1",
                Prompt = "This should print `The bandit carries 7 gold.` and then `The chest holds 12 gold, under a mouldy cloak.`, but Sharpen reports **CS0115**: 'Chest.Describe()': no suitable method found to override. Fix the chest's own version.",
                BrokenCode = """
                    ILootable[] spoils = [new Bandit(), new Chest()];
                    foreach (ILootable loot in spoils)
                    {
                        loot.Describe();
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Bandit : ILootable
                    {
                        public string Name => "bandit";
                        public int Gold => 7;
                    }

                    class Chest : ILootable
                    {
                        public string Name => "chest";
                        public int Gold => 12;

                        public override void Describe()
                        {
                            Console.WriteLine($"The {Name} holds {Gold} gold, under a mouldy cloak.");
                        }
                    }
                    """,
                ExpectedOutput = "The bandit carries 7 gold.\nThe chest holds 12 gold, under a mouldy cloak.",
                Hint = "A default interface method isn't a virtual method of a base class. A class's own version is just a public method with the same signature.",
                Solution = """
                    ILootable[] spoils = [new Bandit(), new Chest()];
                    foreach (ILootable loot in spoils)
                    {
                        loot.Describe();
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Bandit : ILootable
                    {
                        public string Name => "bandit";
                        public int Gold => 7;
                    }

                    class Chest : ILootable
                    {
                        public string Name => "chest";
                        public int Gold => 12;

                        public void Describe()
                        {
                            Console.WriteLine($"The {Name} holds {Gold} gold, under a mouldy cloak.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.6.d2",
                Prompt = "This should print `The satchel carries 3 gold.`, but Sharpen reports **CS1061**: 'Satchel' does not contain a definition for 'Describe'. Show's parameter is the problem: fix it so Show works for anything lootable.",
                BrokenCode = """
                    Show(new Satchel());

                    void Show(Satchel thing)
                    {
                        thing.Describe();
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Satchel : ILootable
                    {
                        public string Name => "satchel";
                        public int Gold => 3;
                    }
                    """,
                ExpectedOutput = "The satchel carries 3 gold.",
                Hint = "Satchel doesn't have a Describe of its own; the interface does. What type should the parameter be?",
                Solution = """
                    Show(new Satchel());

                    void Show(ILootable thing)
                    {
                        thing.Describe();
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int Gold { get; }

                        void Describe()
                        {
                            Console.WriteLine($"The {Name} carries {Gold} gold.");
                        }
                    }

                    class Satchel : ILootable
                    {
                        public string Name => "satchel";
                        public int Gold => 3;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a default interface method?",
                null,
                ["A method with a body inside an interface, used by classes that don't write their own", "A method every class must override", "The first method listed in an interface", "A method that runs when an object is made"],
                0,
                "Classes that implement the interface get the default without writing anything. A class that wants something different writes its own."),
            new QuizQuestion(
                "Bandit implements ILootable but doesn't write the default Describe. Which call works?",
                null,
                ["ILootable loot = new Bandit(); loot.Describe();", "var bandit = new Bandit(); bandit.Describe();", "Bandit.Describe();", "new ILootable().Describe();"],
                0,
                "The default belongs to the interface, so it's reached through the interface type. Through a Bandit variable it's CS1061."),
            new QuizQuestion(
                "How does a class use its own version instead of a default?",
                null,
                ["It writes a public method with the same signature, without override", "It writes the method with override", "It can't: defaults can't be changed", "It deletes the default from the interface"],
                0,
                "There's no base-class method to override, so override is CS0115. The class's own public method keeps the promise, and calls through the interface use it."),
            new QuizQuestion(
                "What can a default method's body use?",
                null,
                ["The interface's other members, such as its properties", "The interface's fields", "The private fields of the class it's running for", "Nothing: a default must be empty"],
                0,
                "An interface has no fields, and a default can't see a class's private members. It's built from what the interface itself promises."),
            new QuizQuestion(
                "Why were default methods added to C#?",
                null,
                ["So a member can be added to an interface without breaking every class that implements it", "So interfaces can hold data", "To make calls through interfaces faster", "So interfaces can be made with new"],
                0,
                "Without a body, a new interface member is CS0535 in every class that implements the interface. With a default, they all keep building."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.6.c1", "What is a default interface method?", "A method with a body inside an interface. Classes that implement the interface get it unless they write their own."),
            new RecapCard("2.10.6.c2", "How do you call a default method?", "Through the interface type: an interface variable, parameter or array. A class variable doesn't see it (CS1061)."),
            new RecapCard("2.10.6.c3", "How does a class use its own version of a default?", "It writes a public method with the same signature, with no override. Calls through the interface then run the class's version."),
        ],
    };

    private static LessonContent ExplicitImplementation() => new()
    {
        LessonId = "2.10.7",
        Concept = """
            A dagger can be held or thrown. Held in your hand, it hits for 6; thrown, for 4. Emberfall has an IWeapon interface for things you fight with and an IThrowable interface for things you throw, and both promise an `int Damage { get; }`. Lesson 2.10.3 showed one public member keeping the same promise for two interfaces, but here the two answers must differ. One Damage can't be 6 and 4 at once.

            An **explicit implementation** implements an interface member with the interface's name in front, as in `int IThrowable.Damage`. It keeps that interface's promise, and only that one, and it can only be reached through the interface.

            Think of the town's innkeeper, who is also its mayor. Ask her "what do you charge?" as the innkeeper, and she says one gold a night. Ask the mayor the same question, and she says the market tax is five. Same person, same question, and the answer depends on which role you're asking.

            **One dagger, two answers:**

            ```
            var dagger = new Dagger();
            IWeapon held = dagger;
            IThrowable thrown = dagger;
            Console.WriteLine($"Held: {held.Damage} damage");
            Console.WriteLine($"Thrown: {thrown.Damage} damage");

            interface IWeapon
            {
                int Damage { get; }
            }

            interface IThrowable
            {
                int Damage { get; }
            }

            class Dagger : IWeapon, IThrowable
            {
                int IWeapon.Damage => 6;
                int IThrowable.Damage => 4;
            }
            ```

            ```text
            Held: 6 damage
            Thrown: 4 damage
            ```

            **Piece by piece:**

            - `int IWeapon.Damage => 6;` is Damage for IWeapon only. The interface's name and a dot go before the member's name.
            - There's no public in front. An explicit implementation isn't one of Dagger's own members; it belongs to the interface, so it's exactly as visible as the interface is.
            - `held` and `thrown` are the same dagger, seen through two interfaces. Each shows its own Damage.
            - `dagger.Damage`, through the Dagger variable, doesn't build: Dagger has no Damage of its own.

            **One of each.** You can mix the two: keep one interface's member as an ordinary public member, and make the other explicit. With `public int Damage => 6;` and `int IThrowable.Damage => 4;`, `dagger.Damage` is 6, IWeapon uses the public one, and IThrowable uses its own. When a class has both, the explicit one wins for its interface.

            **Out of sight.** The second use is tidiness. Some members only make sense through an interface, such as the line a hero writes into a save file, which only the saving code should ever ask for. Making it explicit keeps it out of the hero's everyday members; code that really needs it reaches it through the interface.

            **The rules:**

            1. Write the interface's name and a dot before the member's name: `int IThrowable.Damage`.
            2. Don't write public, or any other access modifier.
            3. It's reachable only through the interface: an interface variable, parameter or array, or after is.
            4. The class must name the interface after its colon.
            5. Use it when two interfaces promise the same member but need different answers, or to keep a member out of the class's everyday use.

            **Common mistakes:**

            - public in front: **CS0106**, The modifier 'public' is not valid for this item.
            - Using it through the class: **CS1061**, 'Dagger' does not contain a definition for 'Damage'.
            - Forgetting to name the interface on the class: **CS0540**, 'Dagger.IThrowable.Damage': containing type does not implement interface 'IThrowable'.
            """,
        UnderTheHood = """
            For an ordinary member, the compiler matches by name, as lesson 2.10.2 described: a public Damage keeps every interface's Damage that it fits. An explicit implementation names its interface, so there's no matching to do: the compiler pairs it with that one interface's member and nothing else. That's why it can sit beside a public member with the same name, or beside another explicit one for a second interface.

            It isn't a member of the class in the usual sense, which is why it has no access modifier and can't be called by its plain name, even inside the class. Code inside Dagger that needs the thrown damage treats the object as the interface, with a cast: `((IThrowable)this).Damage`.

            Explicit implementation works for methods too, as in `string ISaveable.SaveLine()`, with the same rules.

            .NET's own classes use it to keep members that rarely matter out of sight, so the members you see on a class are the ones you'll actually want.
            """,
        Examples =
        [
            new WorkedExample(
                "One dagger, two answers",
                """
                var dagger = new Dagger();
                IWeapon held = dagger;
                IThrowable thrown = dagger;
                Console.WriteLine($"Held: {held.Damage} damage");
                Console.WriteLine($"Thrown: {thrown.Damage} damage");

                interface IWeapon
                {
                    int Damage { get; }
                }

                interface IThrowable
                {
                    int Damage { get; }
                }

                class Dagger : IWeapon, IThrowable
                {
                    int IWeapon.Damage => 6;
                    int IThrowable.Damage => 4;
                }
                """,
                """
                This prints `Held: 6 damage` and then `Thrown: 4 damage`.

                There's one dagger, and two variables refer to it: held sees it as an IWeapon, thrown sees it as an IThrowable. Each interface's Damage is implemented explicitly, with its own answer, so asking through each variable gives a different number.

                **Try this:** add `Console.WriteLine(dagger.Damage);` at the end and read the error. Through the Dagger variable, neither Damage can be seen.
                """),
            new WorkedExample(
                "One ordinary, one explicit",
                """
                var dagger = new Dagger();
                Console.WriteLine($"You stab: {dagger.Damage} damage");
                Throw(dagger);

                void Throw(IThrowable thing)
                {
                    Console.WriteLine($"You throw it: {thing.Damage} damage");
                }

                interface IWeapon
                {
                    int Damage { get; }
                }

                interface IThrowable
                {
                    int Damage { get; }
                }

                class Dagger : IWeapon, IThrowable
                {
                    public int Damage => 6;
                    int IThrowable.Damage => 4;
                }
                """,
                """
                This prints `You stab: 6 damage` and then `You throw it: 4 damage`.

                The public Damage is Dagger's own, so `dagger.Damage` works, and it also keeps IWeapon's promise. IThrowable has an explicit Damage of its own, which wins over the public one for that interface. Throw only knows it has something throwable, so it sees 4.

                **Try this:** delete the explicit line. Now the public Damage keeps both promises, and the throw does 6 too.
                """),
            new WorkedExample(
                "Out of sight",
                """
                var ayla = new Hero("Ayla", 4);
                var chest = new Chest();
                ayla.Describe();
                Save([ayla, chest]);

                void Save(ISaveable[] things)
                {
                    Console.WriteLine("SAVING");
                    foreach (ISaveable thing in things)
                    {
                        Console.WriteLine(thing.SaveLine());
                    }
                }

                interface ISaveable
                {
                    string SaveLine();
                }

                class Hero(string name, int level) : ISaveable
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}, level {Level}");
                    }

                    string ISaveable.SaveLine() => $"{Name};{Level}";
                }

                class Chest : ISaveable
                {
                    public bool IsOpen { get; } = true;

                    string ISaveable.SaveLine() => IsOpen ? "chest;open" : "chest;shut";
                }
                """,
                """
                This prints:

                ```text
                Ayla, level 4
                SAVING
                Ayla;4
                chest;open
                ```

                SaveLine is the text the save system writes for each thing. Nothing else in the game should ever ask a hero for it, so Hero and Chest implement it explicitly. Their everyday members stay Name, Level, Describe and IsOpen, and only code that holds them as ISaveable, like Save, can reach SaveLine.

                **Try this:** add `Console.WriteLine(ayla.SaveLine());` at the top. CS1061: out of sight, as intended.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var axe = new HandAxe();
                Console.WriteLine(axe.Damage);

                interface IWeapon
                {
                    int Damage { get; }
                }

                interface IThrowable
                {
                    int Damage { get; }
                }

                class HandAxe : IWeapon, IThrowable
                {
                    int IWeapon.Damage => 8;
                    int IThrowable.Damage => 5;
                }
                """,
                "What happens?",
                ["Error CS1061: HandAxe has no Damage of its own", "It prints 8", "It prints 5", "It prints 13"],
                0,
                "Both Damages are explicit, so neither is one of HandAxe's own members. Put the axe in an IWeapon or IThrowable variable to read one."),
            new PredictQuestion(
                """
                var dagger = new Dagger();
                IWeapon held = dagger;
                IThrowable thrown = dagger;
                Console.WriteLine($"{dagger.Damage} {held.Damage} {thrown.Damage}");

                interface IWeapon
                {
                    int Damage { get; }
                }

                interface IThrowable
                {
                    int Damage { get; }
                }

                class Dagger : IWeapon, IThrowable
                {
                    public int Damage => 6;
                    int IThrowable.Damage => 4;
                }
                """,
                "What does this print?",
                ["6 6 4", "6 4 4", "6 6 6", "Error: Damage is declared twice"],
                0,
                "The public Damage is Dagger's own and keeps IWeapon's promise, so the first two are 6. IThrowable has its own explicit Damage, which wins for that interface: 4."),
            new PredictQuestion(
                """
                class Dagger : IThrowable
                {
                    public int IThrowable.Damage => 4;
                }

                interface IThrowable
                {
                    int Damage { get; }
                }
                """,
                "What does the compiler say?",
                ["Error CS0106: public isn't allowed on an explicit implementation", "Nothing: it's fine", "Error CS0540: Dagger doesn't implement IThrowable", "Error CS0535: Dagger has no Damage"],
                0,
                "An explicit implementation takes no access modifier: it's exactly as visible as its interface. Delete the public."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Buying and selling",
                Prompt = """
                    A shop sells you a sword for 30 gold, but only pays 10 when you sell one back. Right now one public Price keeps both promises, so selling pays 30. Replace it with two explicit implementations, so it prints:

                    ```text
                    Buy: 30 gold
                    Sell: 10 gold
                    ```
                    """,
                StarterCode = """
                    var sword = new Sword();
                    IBuyable buying = sword;
                    ISellable selling = sword;
                    Console.WriteLine($"Buy: {buying.Price} gold");
                    Console.WriteLine($"Sell: {selling.Price} gold");

                    interface IBuyable
                    {
                        int Price { get; }
                    }

                    interface ISellable
                    {
                        int Price { get; }
                    }

                    class Sword : IBuyable, ISellable
                    {
                        public int Price => 30;
                    }
                    """,
                ExpectedOutput = "Buy: 30 gold\nSell: 10 gold",
                MustContain = ["int IBuyable.Price", "int ISellable.Price"],
                Hint = "Put the interface's name and a dot before Price, and leave out public: int IBuyable.Price => 30;",
                Solution = """
                    var sword = new Sword();
                    IBuyable buying = sword;
                    ISellable selling = sword;
                    Console.WriteLine($"Buy: {buying.Price} gold");
                    Console.WriteLine($"Sell: {selling.Price} gold");

                    interface IBuyable
                    {
                        int Price { get; }
                    }

                    interface ISellable
                    {
                        int Price { get; }
                    }

                    class Sword : IBuyable, ISellable
                    {
                        int IBuyable.Price => 30;
                        int ISellable.Price => 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The hand axe",
                Prompt = """
                    Write interfaces `IWeapon` and `IThrowable`, each promising a read-only int `Damage`. Write `class HandAxe` that implements both explicitly: 8 when held, 5 when thrown. Read each through a variable of its interface:

                    ```text
                    Held: 8 damage
                    Thrown: 5 damage
                    ```
                    """,
                ExpectedOutput = "Held: 8 damage\nThrown: 5 damage",
                MustContain = ["int IWeapon.Damage", "int IThrowable.Damage", "class HandAxe : IWeapon, IThrowable"],
                MustNotContain = ["8 damage", "5 damage"],
                Hint = "Make one axe, then IWeapon held = axe; and IThrowable thrown = axe;. Each prints its own Damage.",
                Solution = """
                    var axe = new HandAxe();
                    IWeapon held = axe;
                    IThrowable thrown = axe;
                    Console.WriteLine($"Held: {held.Damage} damage");
                    Console.WriteLine($"Thrown: {thrown.Damage} damage");

                    interface IWeapon
                    {
                        int Damage { get; }
                    }

                    interface IThrowable
                    {
                        int Damage { get; }
                    }

                    class HandAxe : IWeapon, IThrowable
                    {
                        int IWeapon.Damage => 8;
                        int IThrowable.Damage => 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A ring with two stories",
                Prompt = """
                    Write interfaces `IDescribable` and `IQuestItem`, each promising a method `string Describe()`. Write `class SilverRing` that implements both explicitly: as a describable thing it's `A plain silver ring.`, and as a quest item it's `The ring Mara asked you to find.`. Print both descriptions through variables of the two interfaces:

                    ```text
                    A plain silver ring.
                    The ring Mara asked you to find.
                    ```
                    """,
                ExpectedOutput = "A plain silver ring.\nThe ring Mara asked you to find.",
                MustContain = ["string IDescribable.Describe()", "string IQuestItem.Describe()"],
                Hint = "Methods work the same way as properties: string IDescribable.Describe() => \"A plain silver ring.\";",
                Solution = """
                    var ring = new SilverRing();
                    IDescribable look = ring;
                    IQuestItem quest = ring;
                    Console.WriteLine(look.Describe());
                    Console.WriteLine(quest.Describe());

                    interface IDescribable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class SilverRing : IDescribable, IQuestItem
                    {
                        string IDescribable.Describe() => "A plain silver ring.";
                        string IQuestItem.Describe() => "The ring Mara asked you to find.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write interfaces `ITalker` and `IPet`, each promising a method `string Speak()`. Write `class Parrot` that implements ITalker's Speak as an ordinary public method returning `Pretty gold! Pretty gold!`, and IPet's explicitly, returning `The parrot nibbles your ear.`. Print what it says through a Parrot variable, then through an IPet variable:

                    ```text
                    Pretty gold! Pretty gold!
                    The parrot nibbles your ear.
                    ```
                    """,
                ExpectedOutput = "Pretty gold! Pretty gold!\nThe parrot nibbles your ear.",
                MustContain = ["public string Speak()", "string IPet.Speak()", "class Parrot : ITalker, IPet"],
                Hint = "The public Speak keeps ITalker's promise and can be called through the Parrot. The explicit one only answers through IPet.",
                Solution = """
                    var polly = new Parrot();
                    IPet pet = polly;
                    Console.WriteLine(polly.Speak());
                    Console.WriteLine(pet.Speak());

                    interface ITalker
                    {
                        string Speak();
                    }

                    interface IPet
                    {
                        string Speak();
                    }

                    class Parrot : ITalker, IPet
                    {
                        public string Speak() => "Pretty gold! Pretty gold!";
                        string IPet.Speak() => "The parrot nibbles your ear.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keep it out of sight",
                Prompt = """
                    Only the save system should ever ask a hero for its save line, but SaveLine is one of Hero's public members, so any code can. Make it an explicit implementation of ISaveable instead. The program prints the same:

                    ```text
                    Ayla, level 4
                    SAVING
                    Ayla;4
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 4);
                    ayla.Describe();
                    Save([ayla]);

                    void Save(ISaveable[] things)
                    {
                        Console.WriteLine("SAVING");
                        foreach (ISaveable thing in things)
                        {
                            Console.WriteLine(thing.SaveLine());
                        }
                    }

                    interface ISaveable
                    {
                        string SaveLine();
                    }

                    class Hero(string name, int level) : ISaveable
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, level {Level}");
                        }

                        public string SaveLine() => $"{Name};{Level}";
                    }
                    """,
                ExpectedOutput = "Ayla, level 4\nSAVING\nAyla;4",
                MustContain = ["string ISaveable.SaveLine()"],
                MustNotContain = ["public string SaveLine"],
                Hint = "Swap public for the interface's name and a dot in front of SaveLine. Save still works, because it reaches SaveLine through ISaveable.",
                Solution = """
                    var ayla = new Hero("Ayla", 4);
                    ayla.Describe();
                    Save([ayla]);

                    void Save(ISaveable[] things)
                    {
                        Console.WriteLine("SAVING");
                        foreach (ISaveable thing in things)
                        {
                            Console.WriteLine(thing.SaveLine());
                        }
                    }

                    interface ISaveable
                    {
                        string SaveLine();
                    }

                    class Hero(string name, int level) : ISaveable
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, level {Level}");
                        }

                        string ISaveable.SaveLine() => $"{Name};{Level}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Throw anything",
                Prompt = """
                    Write `IWeapon`, promising a read-only int `Damage`, and `IThrowable`, promising a read-only string `Name` and a read-only int `Damage`. Write `class Dagger` that implements both: a public Name of `dagger`, a public Damage of 6 for IWeapon, and an explicit Damage of 4 for IThrowable. Write `class Rock` that implements only IThrowable: `rock`, 2 damage. Then write a method `void Throw(IThrowable thing)` and throw one of each:

                    ```text
                    You throw the dagger: 4 damage.
                    You throw the rock: 2 damage.
                    ```
                    """,
                ExpectedOutput = "You throw the dagger: 4 damage.\nYou throw the rock: 2 damage.",
                MustContain = ["int IThrowable.Damage", "void Throw(IThrowable ", "class Rock : IThrowable"],
                MustNotContain = ["4 damage", "2 damage"],
                Hint = "Inside Throw, thing.Damage is IThrowable's Damage: the explicit 4 for the dagger, and the rock's ordinary 2.",
                Solution = """
                    Throw(new Dagger());
                    Throw(new Rock());

                    void Throw(IThrowable thing)
                    {
                        Console.WriteLine($"You throw the {thing.Name}: {thing.Damage} damage.");
                    }

                    interface IWeapon
                    {
                        int Damage { get; }
                    }

                    interface IThrowable
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    class Dagger : IWeapon, IThrowable
                    {
                        public string Name => "dagger";
                        public int Damage => 6;
                        int IThrowable.Damage => 4;
                    }

                    class Rock : IThrowable
                    {
                        public string Name => "rock";
                        public int Damage => 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The cleric's power",
                Prompt = """
                    Write `IHealer` and `IAttacker`, each promising a read-only string `Name` and a read-only int `Power`. Write `class Cleric` that implements both: one public Name, `Sister Ama`, keeps both Name promises, and each Power is explicit: 12 for healing, 7 for attacking. Then write `void Heal(IHealer healer)` and `void Smite(IAttacker attacker)`, and call both with the same cleric:

                    ```text
                    Sister Ama heals for 12.
                    Sister Ama smites for 7.
                    ```
                    """,
                ExpectedOutput = "Sister Ama heals for 12.\nSister Ama smites for 7.",
                MustContain = ["int IHealer.Power", "int IAttacker.Power", "public string Name", "void Heal(IHealer ", "void Smite(IAttacker "],
                MustNotContain = ["for 12", "for 7"],
                Hint = "Name is the same for both roles, so it's an ordinary public property. Power differs, so it's explicit twice.",
                Solution = """
                    var ama = new Cleric();
                    Heal(ama);
                    Smite(ama);

                    void Heal(IHealer healer)
                    {
                        Console.WriteLine($"{healer.Name} heals for {healer.Power}.");
                    }

                    void Smite(IAttacker attacker)
                    {
                        Console.WriteLine($"{attacker.Name} smites for {attacker.Power}.");
                    }

                    interface IHealer
                    {
                        string Name { get; }
                        int Power { get; }
                    }

                    interface IAttacker
                    {
                        string Name { get; }
                        int Power { get; }
                    }

                    class Cleric : IHealer, IAttacker
                    {
                        public string Name => "Sister Ama";
                        int IHealer.Power => 12;
                        int IAttacker.Power => 7;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The haggling merchant",
                Prompt = """
                    Write `IBuyable` and `ISellable`, each promising a read-only int `Price`. Write `class Sword` with a public Name of `iron sword` that implements both explicitly: it costs 30 to buy and sells for 12.

                    You start with 40 gold and no sword. Loop: print `Gold: 40. buy, sell or leave?` with your gold, and read a word, trimmed and in lower case (or `leave` if there's nothing to read). Stop at `leave`. `buy` works only if you don't own the sword and can afford it; `sell` works only if you own it. Anything else, including a buy or sell that can't happen, gets `The merchant shakes her head.`. Read the prices through an IBuyable and an ISellable variable. At the end, say how much gold you leave with. If the player types `sell`, `buy`, `buy`, `sell`, `buy` and `leave`, it prints:

                    ```text
                    Gold: 40. buy, sell or leave?
                    The merchant shakes her head.
                    Gold: 40. buy, sell or leave?
                    You buy the iron sword for 30 gold.
                    Gold: 10. buy, sell or leave?
                    The merchant shakes her head.
                    Gold: 10. buy, sell or leave?
                    You sell the iron sword for 12 gold.
                    Gold: 22. buy, sell or leave?
                    The merchant shakes her head.
                    Gold: 22. buy, sell or leave?
                    You leave with 22 gold.
                    ```
                    """,
                ExpectedOutput = "Gold: 40. buy, sell or leave?\nThe merchant shakes her head.\nGold: 40. buy, sell or leave?\nYou buy the iron sword for 30 gold.\nGold: 10. buy, sell or leave?\nThe merchant shakes her head.\nGold: 10. buy, sell or leave?\nYou sell the iron sword for 12 gold.\nGold: 22. buy, sell or leave?\nThe merchant shakes her head.\nGold: 22. buy, sell or leave?\nYou leave with 22 gold.",
                Input = ["sell", "buy", "buy", "sell", "buy", "leave"],
                MustContain = ["int IBuyable.Price", "int ISellable.Price"],
                MustNotContain = ["for 30 gold", "for 12 gold", "22 gold"],
                Hint = "Keep the gold in an int and whether you own the sword in a bool. Each condition joins its checks with &&, such as word == \"buy\" && !owned && gold >= forSale.Price.",
                Solution = """
                    var sword = new Sword();
                    IBuyable forSale = sword;
                    ISellable toSell = sword;
                    int gold = 40;
                    bool owned = false;

                    while (true)
                    {
                        Console.WriteLine($"Gold: {gold}. buy, sell or leave?");
                        string word = (Console.ReadLine() ?? "leave").Trim().ToLower();
                        if (word == "leave")
                        {
                            break;
                        }

                        if (word == "buy" && !owned && gold >= forSale.Price)
                        {
                            gold -= forSale.Price;
                            owned = true;
                            Console.WriteLine($"You buy the {sword.Name} for {forSale.Price} gold.");
                        }
                        else if (word == "sell" && owned)
                        {
                            gold += toSell.Price;
                            owned = false;
                            Console.WriteLine($"You sell the {sword.Name} for {toSell.Price} gold.");
                        }
                        else
                        {
                            Console.WriteLine("The merchant shakes her head.");
                        }
                    }

                    Console.WriteLine($"You leave with {gold} gold.");

                    interface IBuyable
                    {
                        int Price { get; }
                    }

                    interface ISellable
                    {
                        int Price { get; }
                    }

                    class Sword : IBuyable, ISellable
                    {
                        public string Name => "iron sword";
                        int IBuyable.Price => 30;
                        int ISellable.Price => 12;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.7.d1",
                Prompt = "This should print `Thrown: 4 damage`, but Sharpen reports **CS0106**: The modifier 'public' is not valid for this item. Fix the explicit implementation.",
                BrokenCode = """
                    var dagger = new Dagger();
                    IThrowable thrown = dagger;
                    Console.WriteLine($"Thrown: {thrown.Damage} damage");

                    interface IThrowable
                    {
                        int Damage { get; }
                    }

                    class Dagger : IThrowable
                    {
                        public int IThrowable.Damage => 4;
                    }
                    """,
                ExpectedOutput = "Thrown: 4 damage",
                Hint = "An explicit implementation is exactly as visible as its interface, so it takes no access modifier at all.",
                Solution = """
                    var dagger = new Dagger();
                    IThrowable thrown = dagger;
                    Console.WriteLine($"Thrown: {thrown.Damage} damage");

                    interface IThrowable
                    {
                        int Damage { get; }
                    }

                    class Dagger : IThrowable
                    {
                        int IThrowable.Damage => 4;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.7.d2",
                Prompt = "This should print `A plain silver ring.`, but Sharpen reports **CS1061**: 'SilverRing' does not contain a definition for 'Describe'. Describe is implemented explicitly, and that's on purpose. Fix the top of the program instead.",
                BrokenCode = """
                    var ring = new SilverRing();
                    Console.WriteLine(ring.Describe());

                    interface IDescribable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class SilverRing : IDescribable, IQuestItem
                    {
                        string IDescribable.Describe() => "A plain silver ring.";
                        string IQuestItem.Describe() => "The ring Mara asked you to find.";
                    }
                    """,
                ExpectedOutput = "A plain silver ring.",
                Hint = "An explicit implementation is only reachable through its interface. Which interface gives the plain description?",
                Solution = """
                    IDescribable ring = new SilverRing();
                    Console.WriteLine(ring.Describe());

                    interface IDescribable
                    {
                        string Describe();
                    }

                    interface IQuestItem
                    {
                        string Describe();
                    }

                    class SilverRing : IDescribable, IQuestItem
                    {
                        string IDescribable.Describe() => "A plain silver ring.";
                        string IQuestItem.Describe() => "The ring Mara asked you to find.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an explicit implementation?",
                null,
                ["Implementing an interface member with the interface's name in front, so it's reached only through that interface", "Any implementation written with public", "An implementation with a comment explaining it", "A method that overrides one in a base class"],
                0,
                "int IThrowable.Damage => 4; keeps IThrowable's promise and no other, and it isn't one of the class's own members."),
            new QuizQuestion(
                "HandAxe implements IWeapon.Damage and IThrowable.Damage explicitly. What is `new HandAxe().Damage`?",
                null,
                ["Error CS1061: HandAxe has no Damage of its own", "The IWeapon one", "The IThrowable one", "The two added together"],
                0,
                "Explicit implementations are only reachable through their interfaces. Through the class, there's no Damage at all."),
            new QuizQuestion(
                "Why can't an explicit implementation be marked public?",
                null,
                ["It isn't one of the class's own members; it's exactly as visible as its interface", "It must be private", "Only methods can be public", "It can, it's just unusual"],
                0,
                "Writing public, or any access modifier, there is CS0106."),
            new QuizQuestion(
                "When would you reach for explicit implementation?",
                null,
                ["When two interfaces promise the same member but need different answers", "Every time a class implements an interface", "To make a member run faster", "To let a class have two base classes"],
                0,
                "The other good reason is keeping a member that only makes sense through the interface out of the class's everyday members."),
            new QuizQuestion(
                "A class has `public int Damage => 6;` and `int IThrowable.Damage => 4;`. What does an IThrowable variable holding it give for Damage?",
                null,
                ["4", "6", "10", "Error: Damage is declared twice"],
                0,
                "The explicit implementation wins for its own interface. The public Damage serves the class itself and any other interface that promises Damage."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.7.c1", "How do you write an explicit implementation?", "Put the interface's name and a dot before the member, and leave out public: int IThrowable.Damage => 4;"),
            new RecapCard("2.10.7.c2", "How do you reach an explicitly implemented member?", "Only through the interface: an interface variable, parameter or array. Through the class it's CS1061."),
            new RecapCard("2.10.7.c3", "What are the two reasons to use explicit implementation?", "Two interfaces promise the same member but need different answers, or a member that only makes sense through the interface should stay out of sight."),
        ],
    };

    private static LessonContent SmallFocusedInterfaces() => new()
    {
        LessonId = "2.10.8",
        Concept = """
            Imagine one big interface for everything in the game world:

            ```
            interface IGameThing
            {
                string Name { get; }
                void Open();
                void TakeDamage(int amount);
                void Talk();
                void Use();
            }
            ```

            Every class must implement all five members. A rock now needs Open, Talk and Use, so it gets silly bodies: "The rock doesn't open." "The rock says nothing." A method that only damages things asks for an IGameThing, so it seems to depend on talking and opening too. And every change to IGameThing touches every class in the game.

            The cure is small, focused interfaces. Each one promises one thing a type can do, with only the members that needs: IOpenable, IDamageable, ITalker, IUsable. A rock implements IDamageable and nothing else. A door implements IOpenable and IDamageable. An innkeeper implements ITalker.

            Think of the job board at the guild hall. A notice asking for "a cook who can also shoe horses, sing and row a boat" will hang there for ever. Four small notices, one for each job, each find the right person, and someone who can do two of the jobs takes two notices.

            **The same world, in small promises:**

            ```
            var door = new Door();
            var rock = new Rock();
            Smash(door);
            Smash(rock);
            door.Open();

            void Smash(IDamageable target)
            {
                target.TakeDamage(15);
            }

            interface IOpenable
            {
                void Open();
            }

            interface IDamageable
            {
                void TakeDamage(int amount);
            }

            class Door : IOpenable, IDamageable
            {
                public void Open() => Console.WriteLine("The door swings inward.");
                public void TakeDamage(int amount) => Console.WriteLine($"The door splinters: {amount} damage.");
            }

            class Rock : IDamageable
            {
                public void TakeDamage(int amount) => Console.WriteLine("Your sword rings off the rock.");
            }
            ```

            ```text
            The door splinters: 15 damage.
            Your sword rings off the rock.
            The door swings inward.
            ```

            **Piece by piece:**

            - Each interface has one job, and its name says what: openable, damageable.
            - Rock implements only IDamageable. There's no Open or Talk to fake.
            - Smash asks for an IDamageable, the smallest promise that has what it uses. It works with doors, rocks and anything damageable you add later, and it plainly has nothing to do with opening.

            **Signs an interface is too big:**

            - Classes write members that do nothing, or only say they can't.
            - Code that uses it only ever touches one or two of its members.
            - Its name is vague, such as IGameThing or IManager, because no single word says what it promises.

            **Needing more than one.** Sometimes code really needs two promises together: a duel needs things that can both attack and be damaged. An interface can name other interfaces after a colon, which builds a bigger promise out of small ones:

            ```
            interface ICombatant : IAttacker, IDamageable
            {
            }
            ```

            A class that implements ICombatant must implement every member of IAttacker and IDamageable, and it counts as all three. The small interfaces stay small; ICombatant just names the pair.

            **The rules:**

            1. One interface, one capability, named for what the type can do.
            2. Only the members that capability needs.
            3. A class implements only what it can really do.
            4. A method asks for the smallest interface that has what it uses.
            5. To need several, name them all on the class, or name the combination with an interface that lists them.

            **Common mistakes:**

            - One interface for everything, with silly members in the classes that can't really do it. The compiler won't stop you; the design will hurt you later.
            - Expecting a class that implements IAttacker and IDamageable separately to be an ICombatant. It isn't: the class must name ICombatant itself. Passing it where an ICombatant is wanted is **CS1503**, Argument 1: cannot convert from 'Wolf' to 'ICombatant'.
            """,
        UnderTheHood = """
            None of this is a rule of the compiler: C# is just as happy with one giant interface. It's a design idea, and an old one. Unit 2.19 gives it its usual name, alongside the other principles of designing objects.

            Small interfaces pay off in three places. Classes stay honest: everything a class implements, it can really do. Changes stay local: adding a member to ITalker touches only the talkers, not every rock and door. And testing gets easier: in unit 4.5 you'll write stand-ins for real objects, to test code on its own, and a stand-in for a one-member interface takes a few lines.

            .NET's best-known interfaces are tiny. IComparable has one method, CompareTo, and IDisposable has one, Dispose. That's a big part of why so many classes implement them.

            When an interface names other interfaces, nothing is copied. ICombatant is just a name for "both of these", and the compiler checks every member of each, exactly as if the class had named them itself.
            """,
        Examples =
        [
            new WorkedExample(
                "Small promises",
                """
                var door = new Door();
                var rock = new Rock();
                Smash(door);
                Smash(rock);
                door.Open();

                void Smash(IDamageable target)
                {
                    target.TakeDamage(15);
                }

                interface IOpenable
                {
                    void Open();
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Door : IOpenable, IDamageable
                {
                    public void Open() => Console.WriteLine("The door swings inward.");
                    public void TakeDamage(int amount) => Console.WriteLine($"The door splinters: {amount} damage.");
                }

                class Rock : IDamageable
                {
                    public void TakeDamage(int amount) => Console.WriteLine("Your sword rings off the rock.");
                }
                """,
                """
                This prints:

                ```text
                The door splinters: 15 damage.
                Your sword rings off the rock.
                The door swings inward.
                ```

                Each class implements exactly what it can do, and nothing more. Smash takes the smallest interface it needs, so doors and rocks both fit, and nothing about opening leaks into it.

                **Try this:** add an `ITalker` interface and an `Innkeeper` that implements only it. The door and the rock don't change at all.
                """),
            new WorkedExample(
                "Before: one big promise",
                """
                IWorldThing[] things = [new Rock(), new Innkeeper()];
                foreach (IWorldThing thing in things)
                {
                    thing.Talk();
                    thing.Open();
                }

                interface IWorldThing
                {
                    void Talk();
                    void Open();
                }

                class Rock : IWorldThing
                {
                    public void Talk() => Console.WriteLine("The rock says nothing.");
                    public void Open() => Console.WriteLine("The rock doesn't open.");
                }

                class Innkeeper : IWorldThing
                {
                    public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    public void Open() => Console.WriteLine("Hild raises an eyebrow.");
                }
                """,
                """
                This prints:

                ```text
                The rock says nothing.
                The rock doesn't open.
                Hild: A bed is one gold a night.
                Hild raises an eyebrow.
                ```

                It builds and runs, which is exactly the trouble: the compiler is happy, but three of the four lines are filler. Each class had to answer for something it can't do, because the interface asked for everything at once. That's the first sign of an interface that's too big.

                **Try this:** split IWorldThing into ITalker and IOpenable, so the rock implements neither and the innkeeper only ITalker. What does the loop have to become?
                """),
            new WorkedExample(
                "Two small promises together",
                """
                var grey = new Wolf("Grey");
                var bram = new Guard("Bram");
                Duel(grey, bram);

                void Duel(ICombatant first, ICombatant second)
                {
                    first.Attack(second);
                    second.Attack(first);
                }

                interface IAttacker
                {
                    void Attack(IDamageable target);
                }

                interface IDamageable
                {
                    string Name { get; }
                    void TakeDamage(int amount);
                }

                interface ICombatant : IAttacker, IDamageable
                {
                }

                class Wolf(string name) : ICombatant
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = 45;

                    public void Attack(IDamageable target)
                    {
                        Console.Write($"{Name} bites {target.Name}. ");
                        target.TakeDamage(7);
                    }

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name}: {Health} health.");
                    }
                }

                class Guard(string name) : ICombatant
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = 60;

                    public void Attack(IDamageable target)
                    {
                        Console.Write($"{Name} swings at {target.Name}. ");
                        target.TakeDamage(9);
                    }

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name}: {Health} health.");
                    }
                }
                """,
                """
                This prints `Grey bites Bram. Bram: 53 health.` and then `Bram swings at Grey. Grey: 36 health.`

                IAttacker and IDamageable stay small. ICombatant has an empty body: it only names the two together, so Duel can ask for things that do both. Inside Duel, `first.Attack(second)` passes an ICombatant where Attack wants an IDamageable, and that's fine, because every ICombatant is an IDamageable.

                A barrel could still implement just IDamageable and be attacked, without ever being made to attack back.

                **Try this:** add a `Barrel` that implements only IDamageable, and have Grey attack it with `grey.Attack(new Barrel());`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                interface IWorldThing
                {
                    void Open();
                    void Talk();
                    void TakeDamage(int amount);
                }

                class Rock : IWorldThing
                {
                    public void TakeDamage(int amount) => Console.WriteLine("Clang.");
                }
                """,
                "What does the compiler say?",
                ["Error CS0535, for Open and for Talk", "Nothing: a rock only needs TakeDamage", "Error CS1061: Rock has no Open", "A warning that Open is never used"],
                0,
                "A class must implement every member of every interface it names. With a big interface, that forces a rock to answer for opening and talking."),
            new PredictQuestion(
                """
                Spar(new Wolf());

                void Spar(ICombatant fighter)
                {
                    fighter.Attack();
                }

                interface IAttacker
                {
                    void Attack();
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                interface ICombatant : IAttacker, IDamageable
                {
                }

                class Wolf : IAttacker, IDamageable
                {
                    public void Attack() => Console.WriteLine("The wolf lunges.");
                    public void TakeDamage(int amount) => Console.WriteLine("The wolf yelps.");
                }
                """,
                "What happens?",
                ["Error CS1503: a Wolf isn't an ICombatant", "It prints The wolf lunges.", "It prints The wolf lunges. and then The wolf yelps.", "Error CS0535: Wolf is missing ICombatant's members"],
                0,
                "Having the right members isn't enough: a class is only an ICombatant if it names ICombatant. Change the class line to class Wolf : ICombatant."),
            new PredictQuestion(
                """
                var grey = new Wolf();
                Hit(grey);

                void Hit(IDamageable target)
                {
                    target.TakeDamage(10);
                }

                interface IAttacker
                {
                    void Attack();
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                interface ICombatant : IAttacker, IDamageable
                {
                }

                class Wolf : ICombatant
                {
                    public int Health { get; private set; } = 45;

                    public void Attack() => Console.WriteLine("The wolf lunges.");

                    public void TakeDamage(int amount)
                    {
                        Health -= amount;
                        Console.WriteLine($"Grey: {Health} health.");
                    }
                }
                """,
                "What does this print?",
                ["Grey: 35 health.", "Error CS1503: a Wolf is an ICombatant, not an IDamageable", "Grey: 45 health.", "The wolf lunges."],
                0,
                "Wolf names ICombatant, and ICombatant includes IDamageable, so a wolf is an IDamageable too and fits Hit's parameter."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Split the big promise",
                Prompt = """
                    IInteractable makes the door pretend it can talk and the innkeeper pretend she can be opened. Split it into two small interfaces, `IOpenable` with Open and `ITalker` with Talk. Door implements only IOpenable, and Innkeeper only ITalker, so the silly members go. It still prints:

                    ```text
                    The door swings inward.
                    Hild: A bed is one gold a night.
                    ```
                    """,
                StarterCode = """
                    var door = new Door();
                    var keeper = new Innkeeper();
                    door.Open();
                    keeper.Talk();

                    interface IInteractable
                    {
                        void Open();
                        void Talk();
                    }

                    class Door : IInteractable
                    {
                        public void Open() => Console.WriteLine("The door swings inward.");
                        public void Talk() => Console.WriteLine("The door says nothing.");
                    }

                    class Innkeeper : IInteractable
                    {
                        public void Open() => Console.WriteLine("You can't open the innkeeper.");
                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }
                    """,
                ExpectedOutput = "The door swings inward.\nHild: A bed is one gold a night.",
                MustContain = ["interface IOpenable", "interface ITalker", "class Door : IOpenable", "class Innkeeper : ITalker"],
                MustNotContain = ["IInteractable", "says nothing", "can't open"],
                Hint = "Two interfaces with one member each. Each class names only the one it really keeps, and loses the member it was faking.",
                Solution = """
                    var door = new Door();
                    var keeper = new Innkeeper();
                    door.Open();
                    keeper.Talk();

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Door : IOpenable
                    {
                        public void Open() => Console.WriteLine("The door swings inward.");
                    }

                    class Innkeeper : ITalker
                    {
                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Lights that break",
                Prompt = """
                    Write two small interfaces: `ILightable` with a method `Light`, and `IDamageable` with `TakeDamage(int amount)`. A lantern can be lit and broken; a candle can only be lit. Write `Lantern`, implementing both, and `Candle`, implementing only ILightable. Light both, then hit the lantern for 5:

                    ```text
                    The lantern glows amber.
                    The candle flickers.
                    The lantern's glass cracks.
                    ```
                    """,
                ExpectedOutput = "The lantern glows amber.\nThe candle flickers.\nThe lantern's glass cracks.",
                MustContain = ["interface ILightable", "interface IDamageable", "class Lantern : ILightable, IDamageable", "class Candle : ILightable"],
                MustNotContain = ["class Candle : ILightable,"],
                Hint = "Each class names only the interfaces it can really keep. The candle has no TakeDamage at all.",
                Solution = """
                    var lantern = new Lantern();
                    var candle = new Candle();
                    lantern.Light();
                    candle.Light();
                    lantern.TakeDamage(5);

                    interface ILightable
                    {
                        void Light();
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Lantern : ILightable, IDamageable
                    {
                        public void Light() => Console.WriteLine("The lantern glows amber.");
                        public void TakeDamage(int amount) => Console.WriteLine("The lantern's glass cracks.");
                    }

                    class Candle : ILightable
                    {
                        public void Light() => Console.WriteLine("The candle flickers.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask for what you use",
                Prompt = """
                    Write an interface `ITalker` with a method `Talk`, and two classes that implement it: `Innkeeper` and `Statue`. Then write a method `Listen` whose parameter is the smallest promise it needs: it prints `You listen.` and then lets the speaker talk. Listen to both:

                    ```text
                    You listen.
                    Hild: A bed is one gold a night.
                    You listen.
                    The statue whispers: turn back.
                    ```
                    """,
                ExpectedOutput = "You listen.\nHild: A bed is one gold a night.\nYou listen.\nThe statue whispers: turn back.",
                MustContain = ["interface ITalker", "void Listen(ITalker "],
                Hint = "Listen only calls Talk, so its parameter is an ITalker. Call it with new Innkeeper() and then new Statue().",
                Solution = """
                    Listen(new Innkeeper());
                    Listen(new Statue());

                    void Listen(ITalker speaker)
                    {
                        Console.WriteLine("You listen.");
                        speaker.Talk();
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Innkeeper : ITalker
                    {
                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }

                    class Statue : ITalker
                    {
                        public void Talk() => Console.WriteLine("The statue whispers: turn back.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write two small interfaces, `IOpenable` with `Open` and `IDamageable` with `TakeDamage(int amount)`, and three classes: `Chest`, which implements both; `Coffin`, which can only be opened; and `Rock`, which can only be damaged. Write a method `void Smash(IDamageable target)` that deals 10 damage. Open the chest and the coffin, then smash the chest and the rock:

                    ```text
                    The chest's lid creaks open.
                    The coffin lid grinds aside.
                    The chest splinters: 10 damage.
                    Your sword rings off the rock.
                    ```
                    """,
                ExpectedOutput = "The chest's lid creaks open.\nThe coffin lid grinds aside.\nThe chest splinters: 10 damage.\nYour sword rings off the rock.",
                MustContain = ["class Chest : IOpenable, IDamageable", "class Coffin : IOpenable", "class Rock : IDamageable", "void Smash(IDamageable "],
                MustNotContain = ["10 damage"],
                Hint = "Smash passes 10 to TakeDamage, and the chest's TakeDamage prints the amount it's given.",
                Solution = """
                    var chest = new Chest();
                    var coffin = new Coffin();
                    var rock = new Rock();
                    chest.Open();
                    coffin.Open();
                    Smash(chest);
                    Smash(rock);

                    void Smash(IDamageable target)
                    {
                        target.TakeDamage(10);
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Chest : IOpenable, IDamageable
                    {
                        public void Open() => Console.WriteLine("The chest's lid creaks open.");
                        public void TakeDamage(int amount) => Console.WriteLine($"The chest splinters: {amount} damage.");
                    }

                    class Coffin : IOpenable
                    {
                        public void Open() => Console.WriteLine("The coffin lid grinds aside.");
                    }

                    class Rock : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Your sword rings off the rock.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The scarecrow's silence",
                Prompt = """
                    ICreature makes the scarecrow pretend it can talk, and Hit asks for a whole ICreature when it only ever deals damage. Split ICreature into `IDamageable` and `ITalker`. The wolf implements both, the scarecrow only IDamageable, and Hit asks for an IDamageable. It still prints:

                    ```text
                    The wolf yelps: 10 damage.
                    Straw flies everywhere.
                    The wolf growls.
                    ```
                    """,
                StarterCode = """
                    var wolf = new Wolf();
                    var scarecrow = new Scarecrow();
                    Hit(wolf);
                    Hit(scarecrow);
                    wolf.Talk();

                    void Hit(ICreature target)
                    {
                        target.TakeDamage(10);
                    }

                    interface ICreature
                    {
                        void TakeDamage(int amount);
                        void Talk();
                    }

                    class Wolf : ICreature
                    {
                        public void TakeDamage(int amount) => Console.WriteLine($"The wolf yelps: {amount} damage.");
                        public void Talk() => Console.WriteLine("The wolf growls.");
                    }

                    class Scarecrow : ICreature
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Straw flies everywhere.");
                        public void Talk() => Console.WriteLine("The scarecrow says nothing.");
                    }
                    """,
                ExpectedOutput = "The wolf yelps: 10 damage.\nStraw flies everywhere.\nThe wolf growls.",
                MustContain = ["interface IDamageable", "interface ITalker", "void Hit(IDamageable ", "class Wolf : IDamageable, ITalker", "class Scarecrow : IDamageable"],
                MustNotContain = ["ICreature", "says nothing"],
                Hint = "Name the wolf's interfaces in the order IDamageable, ITalker. The scarecrow loses its Talk entirely.",
                Solution = """
                    var wolf = new Wolf();
                    var scarecrow = new Scarecrow();
                    Hit(wolf);
                    Hit(scarecrow);
                    wolf.Talk();

                    void Hit(IDamageable target)
                    {
                        target.TakeDamage(10);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Wolf : IDamageable, ITalker
                    {
                        public void TakeDamage(int amount) => Console.WriteLine($"The wolf yelps: {amount} damage.");
                        public void Talk() => Console.WriteLine("The wolf growls.");
                    }

                    class Scarecrow : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Straw flies everywhere.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Name the pair",
                Prompt = """
                    Write `IAttacker` with a method `Attack`, and `IDamageable` with `TakeDamage(int amount)`. Then write `ICombatant`, an interface that names both and adds nothing of its own. Write `class Bandit(string name) : ICombatant` with a read-only Name, and a method `void Spar(ICombatant fighter)` that makes the fighter attack and then deals it 5 damage. Spar with Rook the bandit:

                    ```text
                    Rook lunges with a cudgel.
                    Rook takes 5 damage.
                    ```
                    """,
                ExpectedOutput = "Rook lunges with a cudgel.\nRook takes 5 damage.",
                MustContain = ["interface ICombatant : IAttacker, IDamageable", "class Bandit(string name) : ICombatant", "void Spar(ICombatant "],
                MustNotContain = ["Rook lunges", "Rook takes"],
                Hint = "ICombatant's body is empty braces. The bandit must implement both Attack and TakeDamage, because ICombatant includes both promises.",
                Solution = """
                    Spar(new Bandit("Rook"));

                    void Spar(ICombatant fighter)
                    {
                        fighter.Attack();
                        fighter.TakeDamage(5);
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface ICombatant : IAttacker, IDamageable
                    {
                    }

                    class Bandit(string name) : ICombatant
                    {
                        public string Name { get; } = name;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} lunges with a cudgel.");
                        }

                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A room of small promises",
                Prompt = """
                    Write `abstract class Thing(string name)` with a read-only Name, and two small interfaces: `IOpenable` with Open and `ITalker` with Talk. Derive three things from Thing: `Door` (`door`, openable), `Innkeeper` (`innkeeper`, a talker) and `TalkingChest` (`talking chest`, both). Put one of each in a `Thing[]` array. For each, print `-- door --` with its name, then open it if it can be opened, and let it talk if it can talk:

                    ```text
                    -- door --
                    The door swings inward.
                    -- innkeeper --
                    Hild: A bed is one gold a night.
                    -- talking chest --
                    The lid opens.
                    The chest says: close me, please.
                    ```
                    """,
                ExpectedOutput = "-- door --\nThe door swings inward.\n-- innkeeper --\nHild: A bed is one gold a night.\n-- talking chest --\nThe lid opens.\nThe chest says: close me, please.",
                MustContain = ["abstract class Thing(string name)", "Thing[]", "is IOpenable", "is ITalker", "class TalkingChest : Thing, IOpenable, ITalker"],
                Hint = "Two separate ifs, not if and else: a talking chest passes both checks. Each class has a constructor that passes its name up with base(...), as in lesson 2.8.4.",
                Solution = """
                    Thing[] room = [new Door(), new Innkeeper(), new TalkingChest()];
                    foreach (Thing thing in room)
                    {
                        Console.WriteLine($"-- {thing.Name} --");
                        if (thing is IOpenable openable)
                        {
                            openable.Open();
                        }

                        if (thing is ITalker talker)
                        {
                            talker.Talk();
                        }
                    }

                    interface IOpenable
                    {
                        void Open();
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Door : Thing, IOpenable
                    {
                        public Door() : base("door")
                        {
                        }

                        public void Open() => Console.WriteLine("The door swings inward.");
                    }

                    class Innkeeper : Thing, ITalker
                    {
                        public Innkeeper() : base("innkeeper")
                        {
                        }

                        public void Talk() => Console.WriteLine("Hild: A bed is one gold a night.");
                    }

                    class TalkingChest : Thing, IOpenable, ITalker
                    {
                        public TalkingChest() : base("talking chest")
                        {
                        }

                        public void Open() => Console.WriteLine("The lid opens.");
                        public void Talk() => Console.WriteLine("The chest says: close me, please.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The training yard",
                Prompt = """
                    Write `IDamageable` (a read-only string `Name` and `TakeDamage(int amount)`), `IAttacker` (`Attack(IDamageable target)`) and `ICombatant`, which names both. Write three classes:

                    - `Hero(string name) : IDamageable`, with 40 health that never goes below 0, printing how much is left when hit.
                    - `Dummy : IDamageable`, named `dummy`, which spins when hit.
                    - `Sparrer(string name) : ICombatant`, who takes hits without complaint, and attacks by writing `Bram strikes back. ` with Write and dealing 4 damage.

                    Ayla the hero trains on a dummy and on Bram the sparrer, kept in an `IDamageable[]` array. Loop: ask `Hit what? 1 dummy, 2 Bram (or done)` and read a line, trimmed (or `done` if there's nothing to read). Stop at `done`. A 1 or 2 hits that target for 8, and if the target can attack, it attacks Ayla back; anything else prints `Pick 1 or 2.`. At the end, print Ayla's health. If the player types `1`, `2`, `2`, `5` and `done`, it prints:

                    ```text
                    Hit what? 1 dummy, 2 Bram (or done)
                    The dummy spins: 8 damage.
                    Hit what? 1 dummy, 2 Bram (or done)
                    Bram takes 8 damage.
                    Bram strikes back. Ayla takes 4 damage: 36 left.
                    Hit what? 1 dummy, 2 Bram (or done)
                    Bram takes 8 damage.
                    Bram strikes back. Ayla takes 4 damage: 32 left.
                    Hit what? 1 dummy, 2 Bram (or done)
                    Pick 1 or 2.
                    Hit what? 1 dummy, 2 Bram (or done)
                    Ayla leaves the yard with 32 health.
                    ```
                    """,
                ExpectedOutput = "Hit what? 1 dummy, 2 Bram (or done)\nThe dummy spins: 8 damage.\nHit what? 1 dummy, 2 Bram (or done)\nBram takes 8 damage.\nBram strikes back. Ayla takes 4 damage: 36 left.\nHit what? 1 dummy, 2 Bram (or done)\nBram takes 8 damage.\nBram strikes back. Ayla takes 4 damage: 32 left.\nHit what? 1 dummy, 2 Bram (or done)\nPick 1 or 2.\nHit what? 1 dummy, 2 Bram (or done)\nAyla leaves the yard with 32 health.",
                Input = ["1", "2", "2", "5", "done"],
                MustContain = ["interface ICombatant : IAttacker, IDamageable", "class Hero(string name) : IDamageable", "class Dummy : IDamageable", "class Sparrer(string name) : ICombatant", "IDamageable[]", "is IAttacker"],
                MustNotContain = ["36 left", "32 left", "32 health"],
                Hint = "After hitting the chosen target, `if (target is IAttacker attacker)` asks whether it can fight back. Only the sparrer can.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    IDamageable[] yard = [new Dummy(), new Sparrer("Bram")];

                    while (true)
                    {
                        Console.WriteLine("Hit what? 1 dummy, 2 Bram (or done)");
                        string text = (Console.ReadLine() ?? "done").Trim();
                        if (text == "done")
                        {
                            break;
                        }

                        if (!int.TryParse(text, out int choice) || choice < 1 || choice > yard.Length)
                        {
                            Console.WriteLine("Pick 1 or 2.");
                            continue;
                        }

                        IDamageable target = yard[choice - 1];
                        target.TakeDamage(8);
                        if (target is IAttacker attacker)
                        {
                            attacker.Attack(ayla);
                        }
                    }

                    Console.WriteLine($"{ayla.Name} leaves the yard with {ayla.Health} health.");

                    interface IDamageable
                    {
                        string Name { get; }
                        void TakeDamage(int amount);
                    }

                    interface IAttacker
                    {
                        void Attack(IDamageable target);
                    }

                    interface ICombatant : IAttacker, IDamageable
                    {
                    }

                    class Hero(string name) : IDamageable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage: {Health} left.");
                        }
                    }

                    class Dummy : IDamageable
                    {
                        public string Name => "dummy";

                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"The dummy spins: {amount} damage.");
                        }
                    }

                    class Sparrer(string name) : ICombatant
                    {
                        public string Name { get; } = name;

                        public void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Attack(IDamageable target)
                        {
                            Console.Write($"{Name} strikes back. ");
                            target.TakeDamage(4);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.8.d1",
                Prompt = "This should print `Your sword rings off the rock.`, but Sharpen reports **CS0535**: 'Rock' does not implement interface member 'IWorldThing.Talk()'. Don't give a rock a Talk: rocks can't talk. Split the interface so the rock only promises what it can do.",
                BrokenCode = """
                    var rock = new Rock();
                    rock.TakeDamage(10);

                    interface IWorldThing
                    {
                        void TakeDamage(int amount);
                        void Talk();
                    }

                    class Rock : IWorldThing
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Your sword rings off the rock.");
                    }
                    """,
                ExpectedOutput = "Your sword rings off the rock.",
                Hint = "Make two interfaces, IDamageable with TakeDamage and ITalker with Talk, and have Rock implement only IDamageable.",
                Solution = """
                    var rock = new Rock();
                    rock.TakeDamage(10);

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface ITalker
                    {
                        void Talk();
                    }

                    class Rock : IDamageable
                    {
                        public void TakeDamage(int amount) => Console.WriteLine("Your sword rings off the rock.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.8.d2",
                Prompt = "This should print `Rook lunges.` and then `Rook takes 5 damage.`, but Sharpen reports **CS1503**: Argument 1: cannot convert from 'Bandit' to 'ICombatant'. The bandit has every member ICombatant needs. Fix the class line.",
                BrokenCode = """
                    Spar(new Bandit());

                    void Spar(ICombatant fighter)
                    {
                        fighter.Attack();
                        fighter.TakeDamage(5);
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface ICombatant : IAttacker, IDamageable
                    {
                    }

                    class Bandit : IAttacker, IDamageable
                    {
                        public void Attack() => Console.WriteLine("Rook lunges.");
                        public void TakeDamage(int amount) => Console.WriteLine($"Rook takes {amount} damage.");
                    }
                    """,
                ExpectedOutput = "Rook lunges.\nRook takes 5 damage.",
                Hint = "A class is only an ICombatant if it names ICombatant. Naming ICombatant brings IAttacker and IDamageable with it.",
                Solution = """
                    Spar(new Bandit());

                    void Spar(ICombatant fighter)
                    {
                        fighter.Attack();
                        fighter.TakeDamage(5);
                    }

                    interface IAttacker
                    {
                        void Attack();
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface ICombatant : IAttacker, IDamageable
                    {
                    }

                    class Bandit : ICombatant
                    {
                        public void Attack() => Console.WriteLine("Rook lunges.");
                        public void TakeDamage(int amount) => Console.WriteLine($"Rook takes {amount} damage.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a good interface?",
                null,
                ["One capability, with only the members it needs", "Every member a class might ever want", "As many members as possible, so classes share more", "No members at all"],
                0,
                "A small, focused interface can be implemented honestly by everything that has that capability, and nothing else."),
            new QuizQuestion(
                "A Rock class has `public void Talk() => Console.WriteLine(\"The rock says nothing.\");`. What does that suggest?",
                null,
                ["The interface it implements is too big", "Rocks should be able to talk", "Talk should be private", "Rock needs a base class"],
                0,
                "A member that does nothing, or only says it can't, is the class answering for a promise it can't keep. Split the interface."),
            new QuizQuestion(
                "A method only ever calls TakeDamage on its parameter. What should the parameter's type be?",
                null,
                ["The smallest interface with TakeDamage, such as IDamageable", "The biggest interface the object implements", "The class of the first object you pass", "object"],
                0,
                "Asking for the smallest promise lets the most things fit, and makes it plain what the method uses."),
            new QuizQuestion(
                "What does `interface ICombatant : IAttacker, IDamageable { }` mean?",
                null,
                ["ICombatant includes both promises; a class that implements it must keep both", "ICombatant is derived from two classes", "It's an error: interfaces can't name other interfaces", "Any class with Attack and TakeDamage is an ICombatant automatically"],
                0,
                "An interface can name others after a colon. A class that names ICombatant must implement every member of both, and counts as all three."),
            new QuizQuestion(
                "Wolf implements IAttacker and IDamageable, but doesn't name ICombatant. Can a wolf be passed where an ICombatant is wanted?",
                null,
                ["No: the class must name ICombatant itself", "Yes: it has all the members", "Only inside an array", "Only if Wolf is sealed"],
                0,
                "Having the right members isn't the same as making the promise. It's CS1503 until the class line says ICombatant."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.8.c1", "What makes an interface small and focused?", "It promises one thing a type can do, with only the members that needs, and it's named for that thing."),
            new RecapCard("2.10.8.c2", "What are the signs that an interface is too big?", "Classes write members that do nothing or only say they can't, users touch only one or two members, and the name is vague."),
            new RecapCard("2.10.8.c3", "How do you combine two small interfaces into one?", "Declare an interface that names them: interface ICombatant : IAttacker, IDamageable { }. A class must name it to count as one."),
        ],
    };

    private static LessonContent ProjectUseEquipAndLoot() => new()
    {
        LessonId = "2.10.9",
        Concept = """
            **What you'll build:** a camp outside a crypt, where the hero gets ready before going in. A few things lie around: a tonic, a sword, a torch, a fallen bandit and an old chest. The player types what to do and to what, such as `use tonic`, and the program does it if that thing can be used, equipped or looted that way, or says it can't.

            It uses the whole unit, and no new C#: a small interface for each thing you can do, a torch that keeps two promises, an abstract class for what every thing has, a hero whose weapon is an interface, is checks to find out what a thing can do, a default method that loots everything the same way, and explicit implementations that keep gold where only looting can reach it.

            **The things:**

            ```text
            tonic:  use it to heal 15, once
            sword:  equip it for 9 damage
            torch:  use it to light the way, or equip it for 3 damage
            bandit: loot it for 7 gold
            chest:  loot it for 12 gold
            ```

            Ayla starts with 30 of her 50 health, no gold and no weapon.

            **A sample run.** The questions are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `use tonic`, `equip sword`, `loot sword`, `use torch`, `loot bandit`, `loot bandit`, `loot chest`, `use lamp`, `dance` and `leave`, it prints:

            ```text
            CAMP AT THE CRYPT DOOR
            Here: tonic, sword, torch, bandit, chest
            Ayla: 30/50 health, 0 gold, weapon: none
            What now? (use, equip or loot something, or leave)
            You drink the tonic. Ayla heals 15.
            What now? (use, equip or loot something, or leave)
            Ayla equips the sword: 9 damage.
            What now? (use, equip or loot something, or leave)
            You can't loot the sword.
            What now? (use, equip or loot something, or leave)
            You light the torch. Carvings on the door show a sleeping dragon.
            What now? (use, equip or loot something, or leave)
            You search the bandit and find 7 gold.
            What now? (use, equip or loot something, or leave)
            The bandit has nothing left.
            What now? (use, equip or loot something, or leave)
            You search the chest and find 12 gold.
            What now? (use, equip or loot something, or leave)
            There's no lamp here.
            What now? (use, equip or loot something, or leave)
            Say what to do and to what, such as use tonic.
            What now? (use, equip or loot something, or leave)
            Ayla: 45/50 health, 19 gold, weapon: sword
            Ayla steps into the crypt.
            ```

            **The plan:**

            1. The hero and the tonic: IUsable, and the first thing that keeps it.
            2. Things and weapons: an abstract Thing, IWeapon, a sword, and a hero who holds an IWeapon.
            3. Looting: ILootable, gold for the hero, and a fallen bandit.
            4. The torch: one thing, two promises.
            5. What can it do? Find a thing by name, and act on it with is checks.
            6. A default way to loot, and the chest.
            7. Gold only through looting: an explicit TakeGold.
            8. The camp, with the player.

            Steps 1 to 7 test the classes with a few lines at the top of the program. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Start with a table, not code.** Write the things down the side and the verbs across the top, and tick what each thing can do. Every column becomes a small interface; every row becomes a class that names the interfaces it ticked. The torch, ticked twice, names two. Anything every thing has, such as a name, goes in the abstract class at the top.

            **Test each thing as you add it.** Steps 1 to 4 build one interface and one or two things at a time, and try them with a few calls at the top. Work out each line before you run it: the tonic heals 15 from 30, so 45; drunk again, it's empty, and Ayla stays at 45. If the program disagrees with your sum, one of you is wrong, and finding out which is how bugs get caught.

            **Then the part that decides.** Step 5's Act is the heart of the camp, and it knows nothing about tonics or torches, only promises. That's why adding the chest in step 6 doesn't change it. Test it with a fixed list of commands before any player arrives, so a wrong line is easy to find.

            **Tidy as you go.** Steps 6 and 7 move looting into a default method and make TakeGold explicit, without changing what any command does. When a change shouldn't alter the behaviour, getting the same results afterwards is your proof that it didn't.

            **The player last.** Step 8 only swaps the fixed commands for typed ones. The rules don't change, because they never knew where the commands came from.
            """,
        Examples =
        [
            new WorkedExample(
                "The smith's bench",
                """
                Item[] bench = [new Sword(), new Apple(), new Shield()];
                foreach (Item item in bench)
                {
                    if (item is IRepairable repairable)
                    {
                        repairable.Repair();
                    }
                    else
                    {
                        Console.WriteLine($"The smith can't mend the {item.Name}.");
                    }
                }

                interface IRepairable
                {
                    void Repair();
                }

                abstract class Item(string name)
                {
                    public string Name { get; } = name;
                }

                sealed class Sword : Item, IRepairable
                {
                    public Sword() : base("sword")
                    {
                    }

                    public void Repair() => Console.WriteLine("The smith hammers the sword's notches flat.");
                }

                sealed class Apple : Item
                {
                    public Apple() : base("apple")
                    {
                    }
                }

                sealed class Shield : Item, IRepairable
                {
                    public Shield() : base("shield")
                    {
                    }

                    public void Repair() => Console.WriteLine("The smith rivets a new strap to the shield.");
                }
                """,
                """
                This prints:

                ```text
                The smith hammers the sword's notches flat.
                The smith can't mend the apple.
                The smith rivets a new strap to the shield.
                ```

                It's the camp's shape in miniature: an abstract class for what every item has, a small interface for one thing some items can do, and an is check that asks each item whether it keeps the promise. The bench never asks what an item is, only what it can do.

                **Try this:** add an `IEdible` interface with `Eat`, make the apple implement it, and give the bench a second check that eats anything edible.
                """),
            new WorkedExample(
                "A verb and a thing",
                """
                string[] lines = ["open door", "dance", "  Light LAMP "];
                foreach (string line in lines)
                {
                    string[] words = line.Trim().ToLower().Split(' ');
                    if (words.Length != 2)
                    {
                        Console.WriteLine($"\"{line}\": say what to do and to what.");
                        continue;
                    }

                    Console.WriteLine($"verb: {words[0]}, thing: {words[1]}");
                }
                """,
                """
                This prints:

                ```text
                verb: open, thing: door
                "dance": say what to do and to what.
                verb: light, thing: lamp
                ```

                Each line is tidied before it's split: Trim takes the spaces off the ends and ToLower makes `Light LAMP` into `light lamp`, so Split(' ') gives exactly two words. `dance` gives one word, so it's turned away. The fixed array stands in for the player, which is exactly how the camp's steps 5 to 7 test commands before step 8 reads them.

                **Try this:** add `"use the tonic"` to the array. Three words: what would you change to allow it?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = "use  tonic".Split(' ');
                Console.WriteLine(words.Length);
                """,
                "There are two spaces between the words. What does this print?",
                ["3", "2", "1", "4"],
                0,
                "Split cuts at every space, so between the two spaces there's an empty word: use, an empty string, and tonic. The camp's words.Length check would turn this line away."),
            new PredictQuestion(
                """
                Thing thing = new Torch();
                Console.WriteLine(thing is IUsable);
                Console.WriteLine(thing is IWeapon);
                Console.WriteLine(thing is ILootable);

                interface IUsable
                {
                    void Use();
                }

                interface IWeapon
                {
                    int Damage { get; }
                }

                interface ILootable
                {
                    int TakeGold();
                }

                abstract class Thing(string name)
                {
                    public string Name { get; } = name;
                }

                sealed class Torch : Thing, IUsable, IWeapon
                {
                    public Torch() : base("torch")
                    {
                    }

                    public int Damage => 3;
                    public void Use() => Console.WriteLine("The torch flares.");
                }
                """,
                "What does this print?",
                ["True / True / False", "False / False / False", "True / False / False", "Error: a Thing variable can't be checked against an interface"],
                0,
                "The variable is a Thing, but is checks the object's real class. Torch keeps IUsable's and IWeapon's promises, and not ILootable's."),
            new PredictQuestion(
                """
                ILootable bandit = new Corpse();
                bandit.Loot();
                bandit.Loot();

                interface ILootable
                {
                    int TakeGold();

                    void Loot()
                    {
                        int gold = TakeGold();
                        Console.WriteLine(gold == 0 ? "Nothing left." : $"You find {gold} gold.");
                    }
                }

                class Corpse : ILootable
                {
                    private int _gold = 7;

                    int ILootable.TakeGold()
                    {
                        int taken = _gold;
                        _gold = 0;
                        return taken;
                    }
                }
                """,
                "What does this print?",
                ["You find 7 gold. / Nothing left.", "You find 7 gold. / You find 7 gold.", "Error: the default can't call an explicit implementation", "Nothing left. / Nothing left."],
                0,
                "The default Loot calls TakeGold through the interface, which is exactly where the explicit implementation can be reached. The first call empties the corpse, so the second finds nothing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the hero and the tonic",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The camp`. Write an interface `IUsable` with one method, `void Use(Hero hero)`. Write `class Hero(string name)` with a read-only `Name`, a `Health` that starts at 30 and only Hero can change, a method `Heal(int amount)` that adds the amount but never goes past 50 and prints `Ayla heals 15.`, and a method `Show` that prints the hero's health out of 50.

                    Then write `sealed class Tonic : IUsable`. A tonic can be drunk once: its Use prints `You drink the tonic. ` with Write and heals the hero by 15, and after that it only prints `The bottle is empty.`. Make Ayla and a tonic, show her, use the tonic on her twice, and show her again:

                    ```text
                    Ayla: 30/50 health
                    You drink the tonic. Ayla heals 15.
                    The bottle is empty.
                    Ayla: 45/50 health
                    ```
                    """,
                ExpectedOutput = "Ayla: 30/50 health\nYou drink the tonic. Ayla heals 15.\nThe bottle is empty.\nAyla: 45/50 health",
                MustContain = ["// The camp", "interface IUsable", "void Use(Hero hero);", "sealed class Tonic : IUsable"],
                MustNotContain = ["45/50"],
                Hint = "Keep whether the tonic has been drunk in a private bool field. Use starts with a guard clause: if it's empty, say so and return.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var tonic = new Tonic();
                    ayla.Show();
                    tonic.Use(ayla);
                    tonic.Use(ayla);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health");
                        }
                    }

                    sealed class Tonic : IUsable
                    {
                        private bool _empty = false;

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: things and weapons",
                Prompt = """
                    Every thing at the camp has a name. Add `abstract class Thing(string name)` with a read-only `Name`, and make Tonic a sealed class derived from Thing that still implements IUsable: its constructor passes `tonic` up with base(...).

                    Add an interface `IWeapon` that promises a read-only string `Name` and a read-only int `Damage`, and `sealed class Sword`, derived from Thing, that implements it with 9 damage. Its Name comes from Thing, and keeps IWeapon's promise too.

                    Give Hero a property `IWeapon? Weapon` that only Hero can set, and a method `Equip(IWeapon weapon)` that holds the weapon and prints the second line below. Show adds the weapon's name, or `none`. Replace the top with: show Ayla, equip a new sword, show her again:

                    ```text
                    Ayla: 30/50 health, weapon: none
                    Ayla equips the sword: 9 damage.
                    Ayla: 30/50 health, weapon: sword
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var tonic = new Tonic();
                    ayla.Show();
                    tonic.Use(ayla);
                    tonic.Use(ayla);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health");
                        }
                    }

                    sealed class Tonic : IUsable
                    {
                        private bool _empty = false;

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 30/50 health, weapon: none\nAyla equips the sword: 9 damage.\nAyla: 30/50 health, weapon: sword",
                MustContain = ["abstract class Thing(string name)", "interface IWeapon", "IWeapon? Weapon", "public void Equip(IWeapon weapon)", "sealed class Tonic : Thing, IUsable", "sealed class Sword : Thing, IWeapon"],
                MustNotContain = ["9 damage", "weapon: sword"],
                Hint = "Weapon?.Name ?? \"none\" gives the weapon's name, or none when Weapon is null. Sword needs only a constructor and Damage: Name is inherited.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    ayla.Show();
                    ayla.Equip(new Sword());
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: looting",
                Prompt = """
                    Add an interface `ILootable` that promises a read-only string `Name` and a method `int TakeGold()`, which empties the thing and returns the gold it held. Write `sealed class Corpse(string name, int gold)`, derived from Thing, that implements it, keeping its gold in a private field.

                    Give Hero a `Gold` that only Hero can change, starting at 0, and a method `AddGold(int amount)`. Show now includes the gold. Then add `static class Camp` with a method `public static void Loot(Hero hero, ILootable lootable)`: it takes the gold and gives it to the hero, or says there's nothing left. Replace the top with: loot a fallen bandit with 7 gold twice, then show Ayla:

                    ```text
                    You search the bandit and find 7 gold.
                    The bandit has nothing left.
                    Ayla: 30/50 health, 7 gold, weapon: none
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    ayla.Show();
                    ayla.Equip(new Sword());
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }
                    """,
                ExpectedOutput = "You search the bandit and find 7 gold.\nThe bandit has nothing left.\nAyla: 30/50 health, 7 gold, weapon: none",
                MustContain = ["interface ILootable", "int TakeGold();", "static class Camp", "public static void Loot(Hero hero, ILootable lootable)", "public void AddGold(int amount)", "sealed class Corpse(string name, int gold) : Thing(name), ILootable"],
                MustNotContain = ["7 gold"],
                Hint = "TakeGold keeps the gold in a local, sets the field to 0 and returns the local. Loot checks for 0 first, with a guard clause.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var bandit = new Corpse("bandit", 7);
                    Camp.Loot(ayla, bandit);
                    Camp.Loot(ayla, bandit);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the torch",
                Prompt = """
                    A torch can be lit, and it can be held as a weapon. Add `sealed class Torch`, derived from Thing, that implements both IUsable and IWeapon: 3 damage, and a Use that prints the first line below. Replace the top with: use a torch on Ayla, equip the same torch, and show her:

                    ```text
                    You light the torch. Carvings on the door show a sleeping dragon.
                    Ayla equips the torch: 3 damage.
                    Ayla: 30/50 health, 0 gold, weapon: torch
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var bandit = new Corpse("bandit", 7);
                    Camp.Loot(ayla, bandit);
                    Camp.Loot(ayla, bandit);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
                ExpectedOutput = "You light the torch. Carvings on the door show a sleeping dragon.\nAyla equips the torch: 3 damage.\nAyla: 30/50 health, 0 gold, weapon: torch",
                MustContain = ["sealed class Torch : Thing, IUsable, IWeapon"],
                MustNotContain = ["3 damage"],
                Hint = "Name both interfaces after Thing, with commas. The torch's Use doesn't need the hero, but it must still take one, because that's the promise.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var torch = new Torch();
                    torch.Use(ayla);
                    ayla.Equip(torch);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: what can it do?",
                Prompt = """
                    Now the camp decides what a word can do. Add two methods to Camp:

                    - `public static Thing? Find(Thing[] things, string name)` returns the thing with that name, or null.
                    - `public static void Act(Hero hero, string verb, Thing thing)` uses the thing if the verb is `use` and it's IUsable, equips it if the verb is `equip` and it's an IWeapon, loots it with Camp.Loot if the verb is `loot` and it's ILootable, and otherwise prints `You can't loot the sword.`, with the verb and the thing's name.

                    Replace the top: put a tonic, a sword, a torch and a fallen bandit with 7 gold in a `Thing[] things` array. Loop over the commands `use tonic`, `loot sword`, `equip torch`, `loot bandit` and `use rope`: split each into its two words, find the thing, say `There's no rope here.` if there isn't one, and otherwise act. Then show Ayla:

                    ```text
                    You drink the tonic. Ayla heals 15.
                    You can't loot the sword.
                    Ayla equips the torch: 3 damage.
                    You search the bandit and find 7 gold.
                    There's no rope here.
                    Ayla: 45/50 health, 7 gold, weapon: torch
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    var torch = new Torch();
                    torch.Use(ayla);
                    ayla.Equip(torch);
                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
                ExpectedOutput = "You drink the tonic. Ayla heals 15.\nYou can't loot the sword.\nAyla equips the torch: 3 damage.\nYou search the bandit and find 7 gold.\nThere's no rope here.\nAyla: 45/50 health, 7 gold, weapon: torch",
                MustContain = ["public static Thing? Find(Thing[] things, string name)", "public static void Act(Hero hero, string verb, Thing thing)", "is IUsable", "is IWeapon", "is ILootable", "Thing[] things"],
                MustNotContain = ["You can't loot"],
                Hint = "In Act, each branch checks the verb and the promise together: verb == \"use\" && thing is IUsable usable. The else at the end catches everything else.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7)];
                    string[] commands = ["use tonic", "loot sword", "equip torch", "loot bandit", "use rope"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                Loot(hero, lootable);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }

                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: a default way to loot",
                Prompt = """
                    Looting works the same way for everything lootable, so it belongs with ILootable. Move Camp.Loot into the interface as a default method, `void Loot(Hero hero)`, which uses the interface's own TakeGold and Name, and delete Camp.Loot. Act now calls `lootable.Loot(hero);`.

                    Then add `sealed class Chest`, derived from Thing, that implements ILootable: the first time, TakeGold gives 12 gold, and after that, 0. Add a chest to the end of the things, and loop over the commands `loot chest`, `loot chest` and `loot bandit`:

                    ```text
                    You search the chest and find 12 gold.
                    The chest has nothing left.
                    You search the bandit and find 7 gold.
                    Ayla: 30/50 health, 19 gold, weapon: none
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7)];
                    string[] commands = ["use tonic", "loot sword", "equip torch", "loot bandit", "use rope"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                Loot(hero, lootable);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }

                        public static void Loot(Hero hero, ILootable lootable)
                        {
                            int gold = lootable.TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {lootable.Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {lootable.Name} and find {gold} gold.");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
                ExpectedOutput = "You search the chest and find 12 gold.\nThe chest has nothing left.\nYou search the bandit and find 7 gold.\nAyla: 30/50 health, 19 gold, weapon: none",
                MustContain = ["void Loot(Hero hero)", "lootable.Loot(hero);", "sealed class Chest : Thing, ILootable"],
                MustNotContain = ["public static void Loot", "12 gold"],
                Hint = "Inside the interface, the default calls TakeGold() and reads Name with no object in front: they're the members of whichever thing is being looted.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7), new Chest()];
                    string[] commands = ["loot chest", "loot chest", "loot bandit"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot(Hero hero)
                        {
                            int gold = TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {Name} and find {gold} gold.");
                        }
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                lootable.Loot(hero);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    sealed class Chest : Thing, ILootable
                    {
                        private bool _opened = false;

                        public Chest() : base("chest")
                        {
                        }

                        public int TakeGold()
                        {
                            if (_opened)
                            {
                                return 0;
                            }

                            _opened = true;
                            return 12;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: gold only through looting",
                Prompt = """
                    Right now any code holding a Corpse or a Chest can call TakeGold and empty it without the hero ever seeing the gold. Make TakeGold an explicit implementation of ILootable in both classes, so the only way to get the gold out is through ILootable, and so through looting. The default Loot still works, because it calls TakeGold through the interface. Loop over the commands `use tonic`, `equip sword`, `loot bandit`, `loot chest` and `loot chest`:

                    ```text
                    You drink the tonic. Ayla heals 15.
                    Ayla equips the sword: 9 damage.
                    You search the bandit and find 7 gold.
                    You search the chest and find 12 gold.
                    The chest has nothing left.
                    Ayla: 45/50 health, 19 gold, weapon: sword
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7), new Chest()];
                    string[] commands = ["loot chest", "loot chest", "loot bandit"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot(Hero hero)
                        {
                            int gold = TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {Name} and find {gold} gold.");
                        }
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                lootable.Loot(hero);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        public int TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    sealed class Chest : Thing, ILootable
                    {
                        private bool _opened = false;

                        public Chest() : base("chest")
                        {
                        }

                        public int TakeGold()
                        {
                            if (_opened)
                            {
                                return 0;
                            }

                            _opened = true;
                            return 12;
                        }
                    }
                    """,
                ExpectedOutput = "You drink the tonic. Ayla heals 15.\nAyla equips the sword: 9 damage.\nYou search the bandit and find 7 gold.\nYou search the chest and find 12 gold.\nThe chest has nothing left.\nAyla: 45/50 health, 19 gold, weapon: sword",
                MustContain = ["int ILootable.TakeGold()"],
                MustNotContain = ["public int TakeGold"],
                Hint = "Swap public for ILootable and a dot in front of TakeGold, in both classes. Nothing else changes.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7), new Chest()];
                    string[] commands = ["use tonic", "equip sword", "loot bandit", "loot chest", "loot chest"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot(Hero hero)
                        {
                            int gold = TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {Name} and find {gold} gold.");
                        }
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                lootable.Loot(hero);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        int ILootable.TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    sealed class Chest : Thing, ILootable
                    {
                        private bool _opened = false;

                        public Chest() : base("chest")
                        {
                        }

                        int ILootable.TakeGold()
                        {
                            if (_opened)
                            {
                                return 0;
                            }

                            _opened = true;
                            return 12;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the camp",
                Prompt = """
                    Now the player chooses. Replace the fixed commands with a loop that reads them. Print the heading `CAMP AT THE CRYPT DOOR`, then `Here:` and the things' names joined with commas, built from the array with string.Join, then Ayla. Then loop. Each time round, ask `What now? (use, equip or loot something, or leave)` and read a line, trimmed, in lower case and split into words (or `leave` if there's nothing to read). Stop at `leave`. If there aren't exactly two words, print `Say what to do and to what, such as use tonic.`; otherwise find the thing and act, as in step 5. When the player leaves, show Ayla once more and print `Ayla steps into the crypt.` with her name.

                    If the player types `use tonic`, `equip sword`, `loot sword`, `use torch`, `loot bandit`, `loot bandit`, `loot chest`, `use lamp`, `dance` and `leave`, it prints:

                    ```text
                    CAMP AT THE CRYPT DOOR
                    Here: tonic, sword, torch, bandit, chest
                    Ayla: 30/50 health, 0 gold, weapon: none
                    What now? (use, equip or loot something, or leave)
                    You drink the tonic. Ayla heals 15.
                    What now? (use, equip or loot something, or leave)
                    Ayla equips the sword: 9 damage.
                    What now? (use, equip or loot something, or leave)
                    You can't loot the sword.
                    What now? (use, equip or loot something, or leave)
                    You light the torch. Carvings on the door show a sleeping dragon.
                    What now? (use, equip or loot something, or leave)
                    You search the bandit and find 7 gold.
                    What now? (use, equip or loot something, or leave)
                    The bandit has nothing left.
                    What now? (use, equip or loot something, or leave)
                    You search the chest and find 12 gold.
                    What now? (use, equip or loot something, or leave)
                    There's no lamp here.
                    What now? (use, equip or loot something, or leave)
                    Say what to do and to what, such as use tonic.
                    What now? (use, equip or loot something, or leave)
                    Ayla: 45/50 health, 19 gold, weapon: sword
                    Ayla steps into the crypt.
                    ```
                    """,
                StarterCode = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7), new Chest()];
                    string[] commands = ["use tonic", "equip sword", "loot bandit", "loot chest", "loot chest"];
                    foreach (string command in commands)
                    {
                        string[] words = command.Split(' ');
                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot(Hero hero)
                        {
                            int gold = TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {Name} and find {gold} gold.");
                        }
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                lootable.Loot(hero);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        int ILootable.TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    sealed class Chest : Thing, ILootable
                    {
                        private bool _opened = false;

                        public Chest() : base("chest")
                        {
                        }

                        int ILootable.TakeGold()
                        {
                            if (_opened)
                            {
                                return 0;
                            }

                            _opened = true;
                            return 12;
                        }
                    }
                    """,
                ExpectedOutput = "CAMP AT THE CRYPT DOOR\nHere: tonic, sword, torch, bandit, chest\nAyla: 30/50 health, 0 gold, weapon: none\nWhat now? (use, equip or loot something, or leave)\nYou drink the tonic. Ayla heals 15.\nWhat now? (use, equip or loot something, or leave)\nAyla equips the sword: 9 damage.\nWhat now? (use, equip or loot something, or leave)\nYou can't loot the sword.\nWhat now? (use, equip or loot something, or leave)\nYou light the torch. Carvings on the door show a sleeping dragon.\nWhat now? (use, equip or loot something, or leave)\nYou search the bandit and find 7 gold.\nWhat now? (use, equip or loot something, or leave)\nThe bandit has nothing left.\nWhat now? (use, equip or loot something, or leave)\nYou search the chest and find 12 gold.\nWhat now? (use, equip or loot something, or leave)\nThere's no lamp here.\nWhat now? (use, equip or loot something, or leave)\nSay what to do and to what, such as use tonic.\nWhat now? (use, equip or loot something, or leave)\nAyla: 45/50 health, 19 gold, weapon: sword\nAyla steps into the crypt.",
                Input = ["use tonic", "equip sword", "loot sword", "use torch", "loot bandit", "loot bandit", "loot chest", "use lamp", "dance", "leave"],
                MustContain = ["Console.ReadLine()", "string.Join"],
                MustNotContain = ["Here: tonic"],
                Hint = "Fill a string[] of names with a for loop, one per thing, and join it. In the loop, check for leave before checking the number of words, since leave is one word.",
                Solution = """
                    // The camp
                    var ayla = new Hero("Ayla");
                    Thing[] things = [new Tonic(), new Sword(), new Torch(), new Corpse("bandit", 7), new Chest()];

                    string[] names = new string[things.Length];
                    for (int i = 0; i < things.Length; i++)
                    {
                        names[i] = things[i].Name;
                    }

                    Console.WriteLine("CAMP AT THE CRYPT DOOR");
                    Console.WriteLine($"Here: {string.Join(", ", names)}");
                    ayla.Show();

                    while (true)
                    {
                        Console.WriteLine("What now? (use, equip or loot something, or leave)");
                        string[] words = (Console.ReadLine() ?? "leave").Trim().ToLower().Split(' ');
                        if (words[0] == "leave")
                        {
                            break;
                        }

                        if (words.Length != 2)
                        {
                            Console.WriteLine("Say what to do and to what, such as use tonic.");
                            continue;
                        }

                        Thing? thing = Camp.Find(things, words[1]);
                        if (thing is null)
                        {
                            Console.WriteLine($"There's no {words[1]} here.");
                        }
                        else
                        {
                            Camp.Act(ayla, words[0], thing);
                        }
                    }

                    ayla.Show();
                    Console.WriteLine($"{ayla.Name} steps into the crypt.");

                    interface IUsable
                    {
                        void Use(Hero hero);
                    }

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot(Hero hero)
                        {
                            int gold = TakeGold();
                            if (gold == 0)
                            {
                                Console.WriteLine($"The {Name} has nothing left.");
                                return;
                            }

                            hero.AddGold(gold);
                            Console.WriteLine($"You search the {Name} and find {gold} gold.");
                        }
                    }

                    static class Camp
                    {
                        public static Thing? Find(Thing[] things, string name)
                        {
                            foreach (Thing thing in things)
                            {
                                if (thing.Name == name)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }

                        public static void Act(Hero hero, string verb, Thing thing)
                        {
                            if (verb == "use" && thing is IUsable usable)
                            {
                                usable.Use(hero);
                            }
                            else if (verb == "equip" && thing is IWeapon weapon)
                            {
                                hero.Equip(weapon);
                            }
                            else if (verb == "loot" && thing is ILootable lootable)
                            {
                                lootable.Loot(hero);
                            }
                            else
                            {
                                Console.WriteLine($"You can't {verb} the {thing.Name}.");
                            }
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 30;
                        public int Gold { get; private set; }
                        public IWeapon? Weapon { get; private set; }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 50);
                            Console.WriteLine($"{Name} heals {amount}.");
                        }

                        public void AddGold(int amount)
                        {
                            Gold += amount;
                        }

                        public void Equip(IWeapon weapon)
                        {
                            Weapon = weapon;
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Health}/50 health, {Gold} gold, weapon: {Weapon?.Name ?? "none"}");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Tonic : Thing, IUsable
                    {
                        private bool _empty = false;

                        public Tonic() : base("tonic")
                        {
                        }

                        public void Use(Hero hero)
                        {
                            if (_empty)
                            {
                                Console.WriteLine("The bottle is empty.");
                                return;
                            }

                            _empty = true;
                            Console.Write("You drink the tonic. ");
                            hero.Heal(15);
                        }
                    }

                    sealed class Sword : Thing, IWeapon
                    {
                        public Sword() : base("sword")
                        {
                        }

                        public int Damage => 9;
                    }

                    sealed class Torch : Thing, IUsable, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;

                        public void Use(Hero hero)
                        {
                            Console.WriteLine("You light the torch. Carvings on the door show a sleeping dragon.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : Thing(name), ILootable
                    {
                        private int _gold = gold;

                        int ILootable.TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }

                    sealed class Chest : Thing, ILootable
                    {
                        private bool _opened = false;

                        public Chest() : base("chest")
                        {
                        }

                        int ILootable.TakeGold()
                        {
                            if (_opened)
                            {
                                return 0;
                            }

                            _opened = true;
                            return 12;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.9.d1",
                Prompt = "This should print `Ayla equips the torch: 3 damage.`, but Sharpen reports **CS0535**: 'Torch' does not implement interface member 'IWeapon.Damage'. The torch's Name is fine, because it inherits one from Thing. Give it what's missing.",
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    ayla.Equip(new Torch());

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Equip(IWeapon weapon)
                        {
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Torch : Thing, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Ayla equips the torch: 3 damage.",
                Hint = "IWeapon promises two things, and Thing only supplies one of them. A torch hits for 3.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.Equip(new Torch());

                    interface IWeapon
                    {
                        string Name { get; }
                        int Damage { get; }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Equip(IWeapon weapon)
                        {
                            Console.WriteLine($"{Name} equips the {weapon.Name}: {weapon.Damage} damage.");
                        }
                    }

                    abstract class Thing(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Torch : Thing, IWeapon
                    {
                        public Torch() : base("torch")
                        {
                        }

                        public int Damage => 3;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.9.d2",
                Prompt = "This should print `You search the bandit and find 7 gold.`, but Sharpen reports **CS1061**: 'Corpse' does not contain a definition for 'TakeGold'. TakeGold is explicit on purpose, so gold only comes out by looting. Loot the bandit through ILootable instead.",
                BrokenCode = """
                    var bandit = new Corpse("bandit", 7);
                    int gold = bandit.TakeGold();
                    Console.WriteLine($"You search the {bandit.Name} and find {gold} gold.");

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot()
                        {
                            Console.WriteLine($"You search the {Name} and find {TakeGold()} gold.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : ILootable
                    {
                        private int _gold = gold;

                        public string Name { get; } = name;

                        int ILootable.TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
                ExpectedOutput = "You search the bandit and find 7 gold.",
                Hint = "ILootable already has a default Loot that does all of this. Hold the bandit in an ILootable variable and call Loot.",
                Solution = """
                    ILootable bandit = new Corpse("bandit", 7);
                    bandit.Loot();

                    interface ILootable
                    {
                        string Name { get; }
                        int TakeGold();

                        void Loot()
                        {
                            Console.WriteLine($"You search the {Name} and find {TakeGold()} gold.");
                        }
                    }

                    sealed class Corpse(string name, int gold) : ILootable
                    {
                        private int _gold = gold;

                        public string Name { get; } = name;

                        int ILootable.TakeGold()
                        {
                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are use, equip and loot three small interfaces rather than one IThing with three methods?",
                null,
                ["So each thing implements only what it can really do", "Because an interface can only have one method", "Because one interface can't promise three methods", "To make the program run faster"],
                0,
                "With one big interface, the sword would need a Use and a Loot that only say it can't. Small interfaces let each class make exactly the promises it keeps."),
            new QuizQuestion(
                "Why is Thing an abstract class rather than an interface?",
                null,
                ["Every thing shares data, its name, and there's no such thing as a plain thing", "Interfaces can't promise properties", "So that things can also implement interfaces", "Abstract classes run faster"],
                0,
                "The name is data every thing has, kept by Thing's constructor, and an interface can't hold it. Abstract stops anyone making a thing that's nothing in particular."),
            new QuizQuestion(
                "Camp.Act is given a Thing. How does it find out whether the thing can be equipped?",
                null,
                ["thing is IWeapon weapon", "thing.CanEquip", "By comparing thing.Name with a list of weapons", "By casting it to IWeapon without checking"],
                0,
                "The is check asks whether the object's class keeps IWeapon's promise, and names it as an IWeapon if so, ready to hand to Equip."),
            new QuizQuestion(
                "Why is TakeGold an explicit implementation in Corpse and Chest?",
                null,
                ["So the only way to get the gold out is through ILootable, by looting", "Because the two classes have the same name", "Because explicit members run faster", "So the hero can call it directly"],
                0,
                "Through a Corpse or Chest variable, TakeGold can't be reached at all. Looting goes through ILootable, where the default Loot calls it and hands the gold to the hero."),
            new QuizQuestion(
                "The hero's Weapon property has the type `IWeapon?`. What does that allow?",
                null,
                ["Any weapon, whatever its class, or none at all", "Only swords", "Only things derived from Thing", "Nothing: an interface can't be a property's type"],
                0,
                "The ? lets Weapon be null before anything is equipped, and IWeapon lets it hold the sword, the torch or any weapon added later."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.9.c1", "How did the camp decide what a thing could do?", "With is checks against small interfaces: thing is IUsable usable, thing is IWeapon weapon, thing is ILootable lootable."),
            new RecapCard("2.10.9.c2", "How was the torch both usable and equippable?", "It names both interfaces after Thing and implements each one's members, so both is checks pass for it."),
            new RecapCard("2.10.9.c3", "What did ILootable's default Loot save?", "Writing the same looting code in every lootable class: each one only says how its gold comes out, with TakeGold."),
        ],
    };
}
