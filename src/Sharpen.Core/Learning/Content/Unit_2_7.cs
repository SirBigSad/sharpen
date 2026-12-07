namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.7, Objects working together: objects held in other objects' fields, classes built from parts, arrays of
/// objects, objects that call each other and the dependencies they're given, who owns what, and copying an object or
/// sharing it, for someone who has just met references, null and static members in units 2.5 and 2.6. Families of
/// classes are unit 2.8's subject, so every relationship here is has-a, never is-a.
/// </summary>
internal static class Unit_2_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ObjectsThatHoldObjects(),
        BuildingFromParts(),
        ArraysOfObjects(),
        ObjectsThatCallEachOther(),
        WhoOwnsWhat(),
        CopyingOrSharing(),
        ProjectTheHeroAndTheirGear(),
    ];

    private static LessonContent ObjectsThatHoldObjects() => new()
    {
        LessonId = "2.7.1",
        Concept = """
            Every field and property you've written so far holds a number, some text, a bool or an array. But a class is a type, like int or string (lesson 2.1.2), so a field or property can hold one of your own objects too. A hero can hold a weapon, a room can hold a chest, and a quest can hold the item it gives as a reward. Building an object from other objects that it holds is called **composition**.

            **Why you'd want it.** A hero's attack depends on her weapon, and a weapon has its own name, its own damage and its own rules. You could copy those into the hero as loose fields, such as WeaponName and WeaponDamage, but then Hero does a weapon's job as well as its own, and every class that fights has to do it again: guards, goblins, a statue that swings an axe. Write a Weapon class once, and anything can hold one.

            Think of a knight and her sword. The sword isn't part of the knight. A smith made it, it has its own edge, and on a rack it would still be a sword. She carries it and fights with it, and one day she can put it down and pick up a better one.

            **A hero who holds a weapon:**

            ```
            var blade = new Weapon("Emberbrand", 14);
            var ayla = new Hero("Ayla", blade);
            ayla.Attack();

            class Weapon(string name, int damage)
            {
                public string Name { get; } = name;
                public int Damage { get; } = damage;
            }

            class Hero(string name, Weapon weapon)
            {
                public string Name { get; } = name;
                public Weapon Weapon { get; private set; } = weapon;

                public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
            }
            ```

            ```text
            Ayla swings Emberbrand for 14 damage.
            ```

            **Piece by piece:**

            - Weapon is an ordinary class, with a primary constructor (lesson 2.4.7) and two read-only properties.
            - Hero's primary constructor takes `Weapon weapon`. A class of your own can be a parameter's type, just as Hero was in lesson 2.5.3.
            - `public Weapon Weapon { get; private set; } = weapon;` is a property whose type is Weapon. It's called Weapon too. When a property holds the one object of its kind, naming it after its type is normal in C#, and the compiler tells the two apart by where they're used.
            - Like any variable of a class type, the property holds a reference (lesson 2.5.1). It points at the weapon object, which lives on its own.
            - Inside Attack, `Weapon.Name` follows that reference and reads the weapon's Name. Hero can use Weapon's public members, exactly as the code at the top can.

            **Dots in a chain.** From outside, `ayla.Weapon.Damage` reads left to right: ayla, then her Weapon, then its Damage. Each dot follows one reference.

            **Changing the part.** The set is private, so only Hero decides what she holds. Give Hero a method for it:

            ```
            public void Equip(Weapon newWeapon) => Weapon = newWeapon;
            ```

            After `ayla.Equip(new Weapon("Frostbite", 18));` her attacks use Frostbite. Emberbrand isn't changed or destroyed: Ayla just points at a different weapon now, as in lesson 2.5.1.

            **The rules:**

            1. A field or property can have any class as its type, your own included.
            2. It holds a reference: the object lives on its own, and the holder points at it.
            3. Give it a real object from the start, usually through the constructor, so it's never null. If "none" is a real state, such as a guard with no shield, make it nullable: `Shield?`.
            4. Reach inside with a chain of dots, one reference at a time.
            5. The holder can only use the part's public members, so the part keeps its own rules.

            **Common mistakes:**

            - A plain Weapon property with no value: `public Weapon Weapon { get; private set; }` on its own gets warning **CS8618**, Non-nullable property 'Weapon' must contain a non-null value when exiting constructor. It starts as null, and the first Attack stops with a NullReferenceException.
            - A number where an object goes: `new Hero("Ayla", 14)` is **CS1503**, Argument 2: cannot convert from 'int' to 'Weapon'. Make the weapon first, or make it right there: `new Hero("Ayla", new Weapon("Emberbrand", 14))`.
            - A chain through a nullable part with no check: if Shield is a `Shield?`, `bram.Shield.Block` gets warning **CS8602**. Use `?.` and `??` (lesson 2.5.7).
            - Copying the part's values into loose fields, such as WeaponName and WeaponDamage. It compiles, but now the weapon's data lives in two places, and nothing keeps them in step.
            """,
        UnderTheHood = """
            When `new Hero("Ayla", blade)` runs, there are two objects in memory: the weapon, made first, and the hero. The hero doesn't contain the weapon's name and damage. It contains a reference, 8 bytes on a 64-bit device, saying where the weapon is. A hero holding a legendary sword with fifty properties takes no more room than one holding a stick.

            Because the hero only points at the weapon, the variable `blade` at the top points at the same weapon: they're aliases, as in lesson 2.5.2. If Weapon had a method that changed its damage, a change made through `blade` would show in Ayla's attacks too. Lesson 2.7.6 is about when that's what you want, and how to make a separate copy when it isn't.

            An object stays in memory for as long as something refers to it, and a field or property counts. After Equip, if nothing else points at Emberbrand, nothing can reach it any more, and .NET frees its memory later, as lesson 2.5.1 described.

            Objects can hold objects that hold objects: a hero holds a pack, the pack holds a pouch, the pouch holds a key. A class can even hold an object of its own class, such as a `Hero?` property for a hero's mentor, which is null for a hero who has none.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero and her weapon",
                """
                var blade = new Weapon("Emberbrand", 14);
                var ayla = new Hero("Ayla", blade);
                ayla.Attack();

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; private set; } = weapon;

                    public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                }
                """,
                """
                This prints `Ayla swings Emberbrand for 14 damage.`

                Line 1 makes a weapon. Line 2 makes a hero and hands her that weapon: Hero's primary constructor takes it, and the Weapon property keeps a reference to it. Line 3 tells Ayla to attack.

                Inside Attack, Name is Ayla's own name, and `Weapon.Name` and `Weapon.Damage` reach through the property to the weapon she holds. Hero doesn't know or store the number 14 anywhere; it asks the weapon every time.

                **Try this:** make Bram with a weapon of his own, `new Weapon("Iron axe", 11)`, and make him attack too. Each hero holds a different weapon.
                """),
            new WorkedExample(
                "Equipping a better weapon",
                """
                var ayla = new Hero("Ayla", new Weapon("Rusty sword", 6));
                ayla.Attack();

                var found = new Weapon("Emberbrand", 14);
                Console.WriteLine($"Ayla finds {found.Name}.");
                ayla.Equip(found);
                ayla.Attack();
                Console.WriteLine($"Her weapon now: {ayla.Weapon.Name}, {ayla.Weapon.Damage} damage");

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; private set; } = weapon;

                    public void Equip(Weapon newWeapon) => Weapon = newWeapon;

                    public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                }
                """,
                """
                This prints:

                ```text
                Ayla swings Rusty sword for 6 damage.
                Ayla finds Emberbrand.
                Ayla swings Emberbrand for 14 damage.
                Her weapon now: Emberbrand, 14 damage
                ```

                The rusty sword is made right inside the call to new Hero, with no variable of its own, so Ayla's property is the only thing that refers to it.

                Equip points the property at the weapon it's given. After that, Attack reaches the new weapon, because it always follows whatever reference the property holds right now. Nothing refers to the rusty sword any more, so .NET is free to take its memory back.

                The last line reads through two dots from outside: `ayla.Weapon.Name` is Ayla's weapon's name.

                **Try this:** make Equip print a line first, such as `Ayla drops Rusty sword.`, by giving it a block with two statements. Inside Equip, before the change, `Weapon.Name` is still the old weapon's name.
                """),
            new WorkedExample(
                "A part that might be missing",
                """
                var bram = new Guard("Bram", new Shield("Oak buckler", 5));
                var cole = new Guard("Cole", null);

                bram.Describe();
                cole.Describe();

                class Shield(string name, int block)
                {
                    public string Name { get; } = name;
                    public int Block { get; } = block;
                }

                class Guard(string name, Shield? shield)
                {
                    public string Name { get; } = name;
                    public Shield? Shield { get; } = shield;

                    public void Describe() => Console.WriteLine($"{Name} carries {Shield?.Name ?? "no shield"} and blocks {Shield?.Block ?? 0}.");
                }
                """,
                """
                This prints:

                ```text
                Bram carries Oak buckler and blocks 5.
                Cole carries no shield and blocks 0.
                ```

                Not every guard has a shield, so the property is a `Shield?`, and Cole is made with null. That's an honest type for a part that can be missing (lesson 2.5.6).

                Every use of it goes through `?.`, with `??` giving a value for a guard without one: `Shield?.Name ?? "no shield"`. `Shield?.Block` is an `int?`, because there might be no shield to ask, so `?? 0` turns it back into a plain int.

                **Try this:** take the `?` out of `Shield?.Name`. Sharpen warns with CS8602, because Shield might be null there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", new Weapon("Frostbite", 11));
                Console.WriteLine(ayla.Weapon.Damage * 2);

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; } = weapon;
                }
                """,
                "What does this print?",
                ["22", "11", "Frostbite", "Nothing: error, because Hero has no Damage"],
                0,
                "ayla.Weapon is the weapon Ayla holds, and .Damage is that weapon's damage, 11. Doubled, that's 22."),
            new PredictQuestion(
                """
                var old = new Weapon("Rusty sword", 6);
                var ayla = new Hero("Ayla", old);
                ayla.Equip(new Weapon("Emberbrand", 14));
                Console.WriteLine($"{old.Name}, {ayla.Weapon.Name}");

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; private set; } = weapon;

                    public void Equip(Weapon newWeapon) => Weapon = newWeapon;
                }
                """,
                "What does this print?",
                ["Rusty sword, Emberbrand", "Emberbrand, Emberbrand", "Rusty sword, Rusty sword", "Nothing: Equip destroyed the rusty sword, so old is null"],
                0,
                "Equip points Ayla's property at a new weapon. The rusty sword is left exactly as it was, and old still points at it."),
            new PredictQuestion(
                """
                var blade = new Weapon("Emberbrand", 14);
                var ayla = new Hero("Ayla", blade);
                blade.Sharpen();
                Console.WriteLine(ayla.Weapon.Damage);

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; private set; } = damage;

                    public void Sharpen() => Damage += 2;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; } = weapon;
                }
                """,
                "What does this print?",
                ["16", "14", "2", "Nothing: error, because only Hero can change her weapon"],
                0,
                "blade and ayla.Weapon are two references to one weapon. Sharpening it through blade changes the weapon Ayla holds."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Look inside the hero",
                Prompt = """
                    Ayla holds a weapon. Change the last line so it reads the weapon's name and damage through Ayla, with chains of dots such as `ayla.Weapon.Name`, and prints:

                    ```text
                    Ayla carries Frostbite (11 damage).
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", new Weapon("Frostbite", 11));
                    Console.WriteLine($"{ayla.Name} is ready.");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;
                    }
                    """,
                ExpectedOutput = "Ayla carries Frostbite (11 damage).",
                MustContain = ["ayla.Weapon.Name", "ayla.Weapon.Damage"],
                MustNotContain = ["Frostbite (", "11 damage"],
                Hint = "Inside the $ string, {ayla.Weapon.Name} is the weapon's name. The damage works the same way.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Frostbite", 11));
                    Console.WriteLine($"{ayla.Name} carries {ayla.Weapon.Name} ({ayla.Weapon.Damage} damage).");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A guard and his shield",
                Prompt = """
                    Write a class `Shield` with a primary constructor that takes a name and a block, and read-only properties `Name` and `Block`.

                    Write a class `Guard` with a primary constructor that takes a name and a Shield, a read-only `Name`, and a read-only property `public Shield Shield { get; }` that holds the shield. Give Guard a method `Defend()` that prints the line below, reading the shield's name and block through the Shield property.

                    Make Bram with a shield called Oak buckler that blocks 5, and call Defend:

                    ```text
                    Bram raises his Oak buckler and blocks 5.
                    ```
                    """,
                ExpectedOutput = "Bram raises his Oak buckler and blocks 5.",
                MustContain = ["class Shield", "public Shield Shield { get; }", "Shield.Block"],
                MustNotContain = ["blocks 5", "buckler and"],
                Hint = "Copy the shape of the first example: Shield plays the weapon's part, and Defend plays Attack's.",
                Solution = """
                    var bram = new Guard("Bram", new Shield("Oak buckler", 5));
                    bram.Defend();

                    class Shield(string name, int block)
                    {
                        public string Name { get; } = name;
                        public int Block { get; } = block;
                    }

                    class Guard(string name, Shield shield)
                    {
                        public string Name { get; } = name;
                        public Shield Shield { get; } = shield;

                        public void Defend() => Console.WriteLine($"{Name} raises his {Shield.Name} and blocks {Shield.Block}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Might plus the blade",
                Prompt = """
                    Write a class `Weapon` with a name and a damage, and a class `Hero` with a primary constructor that takes a name, a might and a Weapon. Give Hero read-only `Name`, `Might` and `Weapon` properties, a computed property `Power` (lesson 2.3.6) that's the hero's might plus her weapon's damage, and a method `Attack()` that prints the line below.

                    Make Ayla, with might 3 and Emberbrand (14 damage), and Bram, with might 6 and a Rusty axe (8 damage). Each attacks once:

                    ```text
                    Ayla swings Emberbrand and hits for 17.
                    Bram swings Rusty axe and hits for 14.
                    ```
                    """,
                ExpectedOutput = "Ayla swings Emberbrand and hits for 17.\nBram swings Rusty axe and hits for 14.",
                MustContain = ["class Weapon", "Weapon.Damage", "Power"],
                MustNotContain = ["17", "for 14"],
                Hint = "public int Power => Might + Weapon.Damage; works the power out from the weapon each time it's read.",
                Solution = """
                    var ayla = new Hero("Ayla", 3, new Weapon("Emberbrand", 14));
                    var bram = new Hero("Bram", 6, new Weapon("Rusty axe", 8));
                    ayla.Attack();
                    bram.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, int might, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public int Might { get; } = might;
                        public Weapon Weapon { get; } = weapon;

                        public int Power => Might + Weapon.Damage;

                        public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} and hits for {Power}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Pick up a better weapon",
                Prompt = """
                    Give Hero a method `Equip` that takes a Weapon, makes it the hero's weapon, and prints the line below. Then, at the top, make Ayla equip Frostbite, with 18 damage, and attack again:

                    ```text
                    Ayla swings Rusty sword for 6 damage.
                    Ayla equips Frostbite.
                    Ayla swings Frostbite for 18 damage.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", new Weapon("Rusty sword", 6));
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;

                        public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                    }
                    """,
                ExpectedOutput = "Ayla swings Rusty sword for 6 damage.\nAyla equips Frostbite.\nAyla swings Frostbite for 18 damage.",
                MustContain = ["public void Equip(Weapon", "ayla.Equip("],
                MustNotContain = ["equips Frostbite"],
                Hint = "Equip needs two statements, so give it a block: first set Weapon to the new weapon, then print the line with {Weapon.Name}.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Rusty sword", 6));
                    ayla.Attack();
                    ayla.Equip(new Weapon("Frostbite", 18));
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;

                        public void Equip(Weapon newWeapon)
                        {
                            Weapon = newWeapon;
                            Console.WriteLine($"{Name} equips {Weapon.Name}.");
                        }

                        public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the hero and the bow",
                Prompt = """
                    Without looking back, write a class `Weapon` with a name and a damage, and a class `Hero` that holds a Weapon in a property `public Weapon Weapon { get; private set; }`, with an `Equip` method that swaps it and an `Attack` method that prints the line below.

                    Make Cole with a Hunting bow (9 damage) and attack. Then equip an Ashwood longbow (13 damage) and attack again:

                    ```text
                    Cole attacks with Hunting bow for 9 damage.
                    Cole attacks with Ashwood longbow for 13 damage.
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Cole attacks with Hunting bow for 9 damage.\nCole attacks with Ashwood longbow for 13 damage.",
                MustContain = ["class Weapon", "public Weapon Weapon { get; private set; }", ".Equip("],
                MustNotContain = ["for 9", "for 13"],
                Hint = "Hero's primary constructor takes a name and a Weapon. The Weapon property's starting value is that parameter, and Equip sets it.",
                Solution = """
                    var cole = new Hero("Cole", new Weapon("Hunting bow", 9));
                    cole.Attack();
                    cole.Equip(new Weapon("Ashwood longbow", 13));
                    cole.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;

                        public void Equip(Weapon newWeapon) => Weapon = newWeapon;

                        public void Attack() => Console.WriteLine($"{Name} attacks with {Weapon.Name} for {Weapon.Damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three dots deep",
                Prompt = """
                    Write three classes, each holding the next:

                    - `Chest`, with a primary constructor that takes the gold inside, and a read-only `Gold`.
                    - `Room`, with a name and a Chest, and read-only `Name` and `Chest`.
                    - `Dungeon`, with a name and its deepest Room, and read-only `Name` and `Deepest`.

                    Make the dungeon Grimhollow, whose deepest room is the crypt, which holds a chest with 40 gold. Then print this line, reaching everything through one variable, `dungeon`, with chains of dots such as `dungeon.Deepest.Chest.Gold`:

                    ```text
                    In Grimhollow, the crypt holds a chest with 40 gold.
                    ```
                    """,
                ExpectedOutput = "In Grimhollow, the crypt holds a chest with 40 gold.",
                MustContain = ["dungeon.Deepest.Chest.Gold", "dungeon.Deepest.Name", "class Room"],
                MustNotContain = ["40 gold", "the crypt holds"],
                Hint = "Make all three in one line, from the inside out: new Dungeon(\"Grimhollow\", new Room(\"crypt\", new Chest(40))).",
                Solution = """
                    var dungeon = new Dungeon("Grimhollow", new Room("crypt", new Chest(40)));
                    Console.WriteLine($"In {dungeon.Name}, the {dungeon.Deepest.Name} holds a chest with {dungeon.Deepest.Chest.Gold} gold.");

                    class Chest(int gold)
                    {
                        public int Gold { get; } = gold;
                    }

                    class Room(string name, Chest chest)
                    {
                        public string Name { get; } = name;
                        public Chest Chest { get; } = chest;
                    }

                    class Dungeon(string name, Room deepest)
                    {
                        public string Name { get; } = name;
                        public Room Deepest { get; } = deepest;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No shield at all",
                Prompt = """
                    Write a class `Shield` with a name and a block, and a class `Guard` whose primary constructor takes a name and a `Shield?`, kept in `public Shield? Shield { get; }`. Give Guard a method `TakeHit(int damage)`. A guard with a shield blocks some of the damage; one without takes it all.

                    Make Bram with an Oak buckler that blocks 5, and Cole with no shield (pass null). Hit each for 12:

                    ```text
                    Bram blocks 5 and takes 7 damage.
                    Cole has no shield and takes 12 damage.
                    ```
                    """,
                ExpectedOutput = "Bram blocks 5 and takes 7 damage.\nCole has no shield and takes 12 damage.",
                MustContain = ["public Shield? Shield { get; }", "new Guard(\"Cole\", null)"],
                MustNotContain = ["takes 7", "takes 12", "Shield!"],
                Hint = "Start TakeHit with a guard clause: if Shield is null, print the second kind of line and return. Below it, the compiler knows there's a shield.",
                Solution = """
                    var bram = new Guard("Bram", new Shield("Oak buckler", 5));
                    var cole = new Guard("Cole", null);
                    bram.TakeHit(12);
                    cole.TakeHit(12);

                    class Shield(string name, int block)
                    {
                        public string Name { get; } = name;
                        public int Block { get; } = block;
                    }

                    class Guard(string name, Shield? shield)
                    {
                        public string Name { get; } = name;
                        public Shield? Shield { get; } = shield;

                        public void TakeHit(int damage)
                        {
                            if (Shield is null)
                            {
                                Console.WriteLine($"{Name} has no shield and takes {damage} damage.");
                                return;
                            }

                            Console.WriteLine($"{Name} blocks {Shield.Block} and takes {damage - Shield.Block} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armoury",
                Prompt = """
                    Write a program for a hero's gear. A `Weapon` has a name and a damage; an `Armour` has a name and a defence. A `Hero` is made with a name, a Weapon and an Armour, and holds both in read-only properties called `Weapon` and `Armour` (Weapon with a private set, so it can change).

                    Give Hero two methods:

                    - `ShowSheet()` prints the first line below.
                    - `EquipIfBetter(Weapon found)` swaps to the found weapon only if it does more damage than the one she holds. Otherwise she keeps hers. Either way it prints what happened.

                    Make Ayla with a Rusty sword (6 damage) and a Leather coat (3 defence). Show her sheet, offer her a Bent spear (5), then Emberbrand (14), and show her sheet again:

                    ```text
                    Ayla: attack 6 with Rusty sword, armour 3 from Leather coat
                    Ayla keeps Rusty sword over Bent spear.
                    Ayla equips Emberbrand.
                    Ayla: attack 14 with Emberbrand, armour 3 from Leather coat
                    ```
                    """,
                ExpectedOutput = "Ayla: attack 6 with Rusty sword, armour 3 from Leather coat\nAyla keeps Rusty sword over Bent spear.\nAyla equips Emberbrand.\nAyla: attack 14 with Emberbrand, armour 3 from Leather coat",
                MustContain = ["class Armour", "public void EquipIfBetter(Weapon found)", "found.Damage"],
                MustNotContain = ["attack 14", "attack 6", "keeps Rusty"],
                Hint = "EquipIfBetter compares found.Damage with Weapon.Damage. If the found one isn't better, print the keeps line and return early; otherwise swap and print.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Rusty sword", 6), new Armour("Leather coat", 3));
                    ayla.ShowSheet();
                    ayla.EquipIfBetter(new Weapon("Bent spear", 5));
                    ayla.EquipIfBetter(new Weapon("Emberbrand", 14));
                    ayla.ShowSheet();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Armour(string name, int defence)
                    {
                        public string Name { get; } = name;
                        public int Defence { get; } = defence;
                    }

                    class Hero(string name, Weapon weapon, Armour armour)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;
                        public Armour Armour { get; } = armour;

                        public void EquipIfBetter(Weapon found)
                        {
                            if (found.Damage <= Weapon.Damage)
                            {
                                Console.WriteLine($"{Name} keeps {Weapon.Name} over {found.Name}.");
                                return;
                            }

                            Weapon = found;
                            Console.WriteLine($"{Name} equips {Weapon.Name}.");
                        }

                        public void ShowSheet() => Console.WriteLine($"{Name}: attack {Weapon.Damage} with {Weapon.Name}, armour {Armour.Defence} from {Armour.Name}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.1.d1",
                Prompt = """
                    This program should print `Ayla swings Emberbrand for 14 damage.`, but it stops with a NullReferenceException, and Sharpen underlines the Weapon property with warning **CS8618**, Non-nullable property 'Weapon' must contain a non-null value when exiting constructor. Fix it so every hero is given her weapon when she's made, and make Ayla with Emberbrand, 14 damage.
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; }

                        public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                    }
                    """,
                ExpectedOutput = "Ayla swings Emberbrand for 14 damage.",
                Hint = "Nothing ever gives Weapon a value, so it starts as null. Add a Weapon parameter to Hero's primary constructor, and use it as the property's starting value.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Emberbrand", 14));
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; private set; } = weapon;

                        public void Attack() => Console.WriteLine($"{Name} swings {Weapon.Name} for {Weapon.Damage} damage.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is composition?",
                null,
                ["Building an object from other objects it holds in its fields or properties", "Making a class from an existing one, so it gets all of that class's members", "Writing two classes in the same file", "Joining two strings into one"],
                0,
                "A hero holding a weapon is composition: the hero is built partly from an object of another class."),
            new QuizQuestion(
                "What does this read?",
                "Console.WriteLine(ayla.Weapon.Damage);",
                ["The Damage of the weapon that ayla holds", "A Damage property of ayla herself", "A static Damage of the Weapon class", "Nothing: two dots in a row are an error"],
                0,
                "Read the chain left to right: ayla, then her Weapon, then that weapon's Damage. Each dot follows one reference."),
            new QuizQuestion(
                "A Hero has public Weapon Weapon { get; private set; }. What does the property hold?",
                null,
                ["A reference to a Weapon object, which lives on its own", "A copy of the weapon's name and damage", "The Weapon class itself", "A number saying which weapon it is"],
                0,
                "Weapon is a class, so a property of that type holds a reference, just like a variable does."),
            new QuizQuestion(
                "Why won't this compile, if Hero's constructor takes a name and a Weapon?",
                "var ayla = new Hero(\"Ayla\", 14);",
                ["CS1503: an int can't go where a Weapon is expected", "CS8618: the weapon has no name", "CS0029: Ayla isn't a Weapon", "It compiles, and Ayla holds a weapon with 14 damage"],
                0,
                "A Weapon parameter needs a Weapon object. Make one with new Weapon(...) and pass that."),
            new QuizQuestion(
                "After ayla.Equip(frostbite), what has happened to the weapon Ayla held before?",
                null,
                ["Nothing: Ayla now points at Frostbite, and the old weapon is unchanged", "It has been destroyed by Equip", "It has turned into Frostbite", "Its values have been copied into Frostbite"],
                0,
                "Setting the property only changes which object it points at. If nothing else refers to the old weapon, .NET frees its memory later."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.1.c1", "What is composition?", "Building an object from other objects it holds in its fields or properties, such as a hero holding a weapon."),
            new RecapCard("2.7.1.c2", "What does a property whose type is a class hold?", "A reference to an object that lives on its own. The holder points at it."),
            new RecapCard("2.7.1.c3", "How do you read a hero's weapon's damage from outside the hero?", "With a chain of dots, ayla.Weapon.Damage, following one reference at a time."),
            new RecapCard("2.7.1.c4", "How do you make sure a held object is never null?", "Give it one from the start, usually through the constructor. Make it nullable only when \"none\" is a real state."),
        ],
    };

    private static LessonContent BuildingFromParts() => new()
    {
        LessonId = "2.7.2",
        Concept = """
            The last lesson gave a hero one object to hold. This lesson turns that into a way of designing classes. When a class starts doing several jobs, look for the parts it's made of, and give each part a class of its own.

            The test is a sentence: "a hero has a purse". If "has a" reads true, you've found a **has-a relationship**: one object holding another as a part. A hero has a purse, a health bar and a weapon. A wolf has a health bar too. A shop has a till.

            **Why you'd want it.** A Hero class that keeps its health, its maximum health, its gold, its experience and its level in its own fields, each with its own rules, soon runs to hundreds of lines. Split it into parts, and each part is small and keeps its own rules: the health bar never lets health go below 0, and the purse never lets "earning" take gold away. The hero just uses them. And a part can be used again: wolves, bandits and dragons all have health bars, and they can all use the same class.

            Think of a lantern. It's made of a glass case, a wick and a tank of oil, each made by someone who knows that part well. The lantern maker puts them together. When the wick burns down, you replace the wick, not the lantern.

            **A hero built from parts:**

            ```
            var ayla = new Hero("Ayla");
            ayla.TakeDamage(30);
            ayla.Earn(25);
            ayla.Show();

            class HealthBar(int max)
            {
                public int Max { get; } = max;
                public int Current { get; private set; } = max;

                public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
            }

            class Purse
            {
                public int Gold { get; private set; } = 0;

                public void Earn(int amount) => Gold += Math.Max(amount, 0);
            }

            class Hero(string name)
            {
                private readonly HealthBar _health = new HealthBar(100);
                private readonly Purse _purse = new Purse();

                public string Name { get; } = name;

                public void TakeDamage(int amount) => _health.Lose(amount);

                public void Earn(int amount) => _purse.Earn(amount);

                public void Show() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health, {_purse.Gold} gold");
            }
            ```

            ```text
            Ayla: 70/100 health, 25 gold
            ```

            **Piece by piece:**

            - HealthBar and Purse are small classes, each with one job and its own rule (lesson 2.2.3): health stays at 0 or more, and earning never takes gold away.
            - `private readonly HealthBar _health = new HealthBar(100);` is the hero's health part. The field's starting value makes it, so every new Hero gets a fresh health bar of its own.
            - The parts are private, so code outside only sees the hero. They're readonly, because a hero keeps the same purse all game, even though the gold in it changes. readonly fixes which object the field points at, not what's inside that object, just as it did for arrays in lesson 2.2.4.
            - TakeDamage and Earn pass each job on to the part that knows how to do it. Hero has no rule of its own about health going below 0: its health bar keeps that rule.

            **Using a part again.** Any class can have a health bar:

            ```
            class Wolf
            {
                private readonly HealthBar _health = new HealthBar(40);

                public bool IsDown => _health.Current == 0;

                public void TakeDamage(int amount) => _health.Lose(amount);
            }
            ```

            The rule about health is written once, in HealthBar, and heroes and wolves both keep it.

            **Finding the parts:**

            1. Look at a class's fields for groups that belong together: current health and maximum health; gold and the rules for spending it.
            2. Say "a ___ has a ___". If it reads true, the group can be a part.
            3. Make the part a class, with the fields it needs and the methods that keep its rules.
            4. Give the whole a private readonly field for it, made with new.
            5. Let the whole's methods pass jobs on to the part.

            Not every value needs to be a part. A name is a string with no rules of its own. A group becomes a part when it has data and rules that go together.

            **Has-a, or is-a.** "A wolf has a health bar" names a part. "A wolf is a beast" is a different kind of sentence, about families of classes, which unit 2.8 covers. Unit 2.19 explains why programmers so often prefer parts.

            **Common mistakes:**

            - A part field with no object: `private readonly Purse _purse;` gets warning **CS8618**, Non-nullable field '_purse' must contain a non-null value when exiting constructor, and the first use stops with a NullReferenceException. Make the part with new.
            - A part made static by mistake: `private static readonly Purse _purse = new Purse();` makes one purse for the whole class (lesson 2.6.1), so every hero shares the same gold. It compiles; only the output shows it.
            - Reaching into a part's private members: if Purse kept its gold in `private int _gold`, then `_purse._gold` inside Hero is **CS0122**. Hero is a different class, so it only gets the part's public members.
            - Replacing a readonly part in a method: `_purse = new Purse();` is **CS0191**. A part that really does get swapped, such as a weapon, mustn't be readonly.
            """,
        UnderTheHood = """
            `new Hero("Ayla")` makes three objects, not one. Each field gets its starting value as the object is made (lesson 2.4.1), so `new HealthBar(100)` and `new Purse()` run then, and the hero ends up holding references to both. Make a second hero, and it makes a second health bar and a second purse. That's why each hero's gold is her own.

            Passing a job on to a part costs one extra method call. That's far too small to notice, and the JIT compiler (lesson 1.18.1) often removes it altogether, by copying a short method's body straight into the code that calls it.

            Parts are how big programs stay easy to understand. Each class is small enough to read in a minute, and when a rule goes wrong, there's one obvious place to look: a bug in how gold is spent is in Purse. Each part can be tested on its own, too, which Part 4 shows.

            Unity is built the same way. A Unity game object is little more than a holder for parts, which Unity calls components: one for where it is, others for how it looks and moves, and the scripts you write. Part 5 builds games from them, with these same ideas.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero built from parts",
                """
                var ayla = new Hero("Ayla");
                ayla.TakeDamage(30);
                ayla.Earn(25);
                ayla.Show();

                class HealthBar(int max)
                {
                    public int Max { get; } = max;
                    public int Current { get; private set; } = max;

                    public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
                }

                class Purse
                {
                    public int Gold { get; private set; } = 0;

                    public void Earn(int amount) => Gold += Math.Max(amount, 0);
                }

                class Hero(string name)
                {
                    private readonly HealthBar _health = new HealthBar(100);
                    private readonly Purse _purse = new Purse();

                    public string Name { get; } = name;

                    public void TakeDamage(int amount) => _health.Lose(amount);

                    public void Earn(int amount) => _purse.Earn(amount);

                    public void Show() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health, {_purse.Gold} gold");
                }
                """,
                """
                This prints `Ayla: 70/100 health, 25 gold`.

                `new Hero("Ayla")` makes the hero, and her two fields make her parts: a health bar of 100 and an empty purse. `ayla.TakeDamage(30)` asks the hero, who passes the job to her health bar, and the health bar takes 30 off, keeping its rule. `ayla.Earn(25)` goes to her purse the same way.

                Show reads both parts through their public properties. The code at the top never sees a HealthBar or a Purse at all, only the hero.

                **Try this:** call `ayla.TakeDamage(500);` before Show. The health bar keeps its rule, so she ends on 0, not -430.
                """),
            new WorkedExample(
                "One part, many owners",
                """
                var ayla = new Hero("Ayla");
                var wolf = new Wolf();

                wolf.TakeDamage(25);
                ayla.TakeDamage(12);
                wolf.TakeDamage(25);

                Console.WriteLine($"Ayla: {ayla.Health}");
                Console.WriteLine($"Wolf: {wolf.Health}, down: {wolf.IsDown}");

                class HealthBar(int max)
                {
                    public int Max { get; } = max;
                    public int Current { get; private set; } = max;

                    public void Lose(int amount) => Current = Math.Max(Current - amount, 0);

                    public string Show() => $"{Current}/{Max}";
                }

                class Hero(string name)
                {
                    private readonly HealthBar _health = new HealthBar(100);

                    public string Name { get; } = name;
                    public string Health => _health.Show();

                    public void TakeDamage(int amount) => _health.Lose(amount);
                }

                class Wolf
                {
                    private readonly HealthBar _health = new HealthBar(40);

                    public string Health => _health.Show();
                    public bool IsDown => _health.Current == 0;

                    public void TakeDamage(int amount) => _health.Lose(amount);
                }
                """,
                """
                This prints:

                ```text
                Ayla: 88/100
                Wolf: 0/40, down: True
                ```

                Hero and Wolf are different classes, but both have a HealthBar. The wolf starts with 40, takes 25 to reach 15, then 25 more. The health bar won't go below 0, so it stops at 0, and IsDown is true.

                Health and IsDown are computed properties (lesson 2.3.6) that ask the part. The rule about 0 lives in one place, so a fix to HealthBar fixes heroes and wolves at once.

                **Try this:** give HealthBar a `Gain(int amount)` method that never goes above Max, using Math.Min, and give Hero a Heal method that passes the job to it.
                """),
            new WorkedExample(
                "A purse that says no",
                """
                var bram = new Hero("Bram", 30);
                bram.Buy("lantern", 8);
                bram.Buy("horse", 60);
                bram.Buy("whetstone", 5);
                Console.WriteLine($"Bram has {bram.Gold} gold left.");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = Math.Max(gold, 0);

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

                class Hero(string name, int gold)
                {
                    private readonly Purse _purse = new Purse(gold);

                    public string Name { get; } = name;
                    public int Gold => _purse.Gold;

                    public void Buy(string item, int price)
                    {
                        if (_purse.Spend(price))
                        {
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram buys a lantern for 8 gold.
                Bram can't afford a horse (60 gold).
                Bram buys a whetstone for 5 gold.
                Bram has 17 gold left.
                ```

                Hero's primary constructor takes a starting gold and passes it straight to the purse it makes: `new Purse(gold)`. A primary constructor's parameters can be used in field starting values like this.

                Spend refuses a price the purse can't cover (lesson 2.2.3), and Buy decides what to say from the answer. The rule is in Purse; the hero only tells the story. Gold is a computed property that asks the purse, so other code can read the gold but can't change it.

                **Try this:** make Bram with -50 gold. The purse's starting value uses Math.Max, so he starts with 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Hero();
                var bram = new Hero();
                ayla.Earn(10);
                bram.Earn(5);
                ayla.Earn(3);
                Console.WriteLine($"{ayla.Gold} {bram.Gold}");

                class Purse
                {
                    public int Gold { get; private set; } = 0;

                    public void Earn(int amount) => Gold += amount;
                }

                class Hero
                {
                    private readonly Purse _purse = new Purse();

                    public int Gold => _purse.Gold;

                    public void Earn(int amount) => _purse.Earn(amount);
                }
                """,
                "What does this print?",
                ["13 5", "18 18", "13 13", "Nothing: a readonly field's gold can't change"],
                0,
                "Each new Hero makes its own purse, so Ayla's 10 and 3 go into hers and Bram's 5 into his. readonly only fixes which purse the field points at."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                var bram = new Hero();
                ayla.Earn(10);
                bram.Earn(5);
                ayla.Earn(3);
                Console.WriteLine($"{ayla.Gold} {bram.Gold}");

                class Purse
                {
                    public int Gold { get; private set; } = 0;

                    public void Earn(int amount) => Gold += amount;
                }

                class Hero
                {
                    private static readonly Purse _purse = new Purse();

                    public int Gold => _purse.Gold;

                    public void Earn(int amount) => _purse.Earn(amount);
                }
                """,
                "What does this print?",
                ["18 18", "13 5", "18 0", "Nothing: error CS0120"],
                0,
                "The part is static, so there's one purse for the whole class. Every hero's gold goes into it, and both heroes read the same 18."),
            new PredictQuestion(
                """
                var hound = new Hound();
                hound.TakeDamage(15);
                hound.TakeDamage(50);
                Console.WriteLine(hound.Health);

                class HealthBar(int max)
                {
                    public int Current { get; private set; } = max;

                    public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
                }

                class Hound
                {
                    private readonly HealthBar _health = new HealthBar(35);

                    public int Health => _health.Current;

                    public void TakeDamage(int amount) => _health.Lose(amount);
                }
                """,
                "What does this print?",
                ["0", "-30", "20", "35"],
                0,
                "35 - 15 is 20, and 20 - 50 would be -30. The health bar's rule keeps it at 0, and the hound only passes the job on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Heal through the part",
                Prompt = """
                    Give HealthBar a method `public void Gain(int amount)` that adds to Current but never goes above Max (use Math.Min). Give Hero a `Heal` method that passes the job to it. Then change the top so Ayla takes 40 damage, heals 25 and shows, then heals 50 and shows again:

                    ```text
                    Ayla: 85/100 health
                    Ayla: 100/100 health
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    ayla.TakeDamage(40);
                    ayla.Show();

                    class HealthBar(int max)
                    {
                        public int Max { get; } = max;
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
                    }

                    class Hero(string name)
                    {
                        private readonly HealthBar _health = new HealthBar(100);

                        public string Name { get; } = name;

                        public void TakeDamage(int amount) => _health.Lose(amount);

                        public void Show() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health");
                    }
                    """,
                ExpectedOutput = "Ayla: 85/100 health\nAyla: 100/100 health",
                MustContain = ["public void Gain(int amount)", "_health.Gain("],
                MustNotContain = ["85/100", "100/100"],
                Hint = "Gain mirrors Lose: Current = Math.Min(Current + amount, Max);. Heal is one line that calls _health.Gain(amount).",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.TakeDamage(40);
                    ayla.Heal(25);
                    ayla.Show();
                    ayla.Heal(50);
                    ayla.Show();

                    class HealthBar(int max)
                    {
                        public int Max { get; } = max;
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);

                        public void Gain(int amount) => Current = Math.Min(Current + amount, Max);
                    }

                    class Hero(string name)
                    {
                        private readonly HealthBar _health = new HealthBar(100);

                        public string Name { get; } = name;

                        public void TakeDamage(int amount) => _health.Lose(amount);

                        public void Heal(int amount) => _health.Gain(amount);

                        public void Show() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A wolf with a health bar",
                Prompt = """
                    Write a class `HealthBar` with a primary constructor that takes the maximum, read-only `Max`, a `Current` with a private set that starts at the maximum, and a `Lose(int amount)` method that never goes below 0.

                    Write a class `Wolf` with a primary constructor that takes a name, a read-only `Name`, and a private readonly HealthBar of 40 called `_health`. Give it `TakeDamage`, which passes the job to the health bar, and `Describe()`, which prints the wolf's line.

                    Describe Grey, hit him for 15 and describe him, then hit him for 30 and describe him again:

                    ```text
                    Grey: 40/40 health
                    Grey: 25/40 health
                    Grey: 0/40 health
                    ```
                    """,
                ExpectedOutput = "Grey: 40/40 health\nGrey: 25/40 health\nGrey: 0/40 health",
                MustContain = ["class HealthBar", "private readonly HealthBar _health = new HealthBar(40);", "_health.Lose("],
                MustNotContain = ["25/40", "0/40"],
                Hint = "Describe reads the part: {_health.Current}/{_health.Max}. TakeDamage is one line, => _health.Lose(amount);.",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.Describe();
                    grey.TakeDamage(15);
                    grey.Describe();
                    grey.TakeDamage(30);
                    grey.Describe();

                    class HealthBar(int max)
                    {
                        public int Max { get; } = max;
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
                    }

                    class Wolf(string name)
                    {
                        private readonly HealthBar _health = new HealthBar(40);

                        public string Name { get; } = name;

                        public void TakeDamage(int amount) => _health.Lose(amount);

                        public void Describe() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse that says no",
                Prompt = """
                    Write a class `Purse` with a primary constructor that takes the starting gold, a `Gold` with a private set, and `public bool Spend(int price)`, which refuses (returns false and changes nothing) when the price is more than the gold.

                    Write a class `Hero` whose primary constructor takes a name and a starting gold, and makes its own Purse from that gold in a private readonly field. Give Hero a read-only `Gold` that asks the purse, and a `Buy(string item, int price)` method that passes the price to the purse and prints what happened.

                    Cole has 20 gold. He buys rope for 4, tries a shield for 25, and buys a torch for 2:

                    ```text
                    Cole buys rope for 4 gold.
                    Cole can't afford shield (25 gold).
                    Cole buys torch for 2 gold.
                    Cole has 14 gold.
                    ```
                    """,
                ExpectedOutput = "Cole buys rope for 4 gold.\nCole can't afford shield (25 gold).\nCole buys torch for 2 gold.\nCole has 14 gold.",
                MustContain = ["class Purse", "public bool Spend(int price)", "_purse.Spend("],
                MustNotContain = ["has 14", "14 gold"],
                Hint = "The hero's field is private readonly Purse _purse = new Purse(gold);. Buy calls if (_purse.Spend(price)) and prints one line or the other.",
                Solution = """
                    var cole = new Hero("Cole", 20);
                    cole.Buy("rope", 4);
                    cole.Buy("shield", 25);
                    cole.Buy("torch", 2);
                    Console.WriteLine($"{cole.Name} has {cole.Gold} gold.");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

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

                    class Hero(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;

                        public void Buy(string item, int price)
                        {
                            if (_purse.Spend(price))
                            {
                                Console.WriteLine($"{Name} buys {item} for {price} gold.");
                            }
                            else
                            {
                                Console.WriteLine($"{Name} can't afford {item} ({price} gold).");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Take the gold out of Hero",
                Prompt = """
                    This Hero keeps its gold, and the rule that earning never takes gold away, in a field of its own. Move them into a part: write a class `Purse` with a `Gold` that has a private set and an `Earn` method that keeps the rule, and give Hero a field `private readonly Purse _purse = new Purse();` instead of `_gold`. Hero's Gold and Earn pass their jobs to the purse.

                    The program should print exactly what it prints now:

                    ```text
                    Wren has 42 gold.
                    ```
                    """,
                StarterCode = """
                    var wren = new Hero("Wren");
                    wren.Earn(30);
                    wren.Earn(-10);
                    wren.Earn(12);
                    Console.WriteLine($"{wren.Name} has {wren.Gold} gold.");

                    class Hero(string name)
                    {
                        private int _gold = 0;

                        public string Name { get; } = name;
                        public int Gold => _gold;

                        public void Earn(int amount) => _gold += Math.Max(amount, 0);
                    }
                    """,
                ExpectedOutput = "Wren has 42 gold.",
                MustContain = ["class Purse", "private readonly Purse _purse = new Purse();", "_purse.Earn("],
                MustNotContain = ["private int _gold"],
                Hint = "Purse gets public int Gold { get; private set; } = 0; and the Earn line from Hero, with Gold in place of _gold. Hero's Gold becomes => _purse.Gold;.",
                Solution = """
                    var wren = new Hero("Wren");
                    wren.Earn(30);
                    wren.Earn(-10);
                    wren.Earn(12);
                    Console.WriteLine($"{wren.Name} has {wren.Gold} gold.");

                    class Purse
                    {
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Hero(string name)
                    {
                        private readonly Purse _purse = new Purse();

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;

                        public void Earn(int amount) => _purse.Earn(amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two parts for a hero",
                Prompt = """
                    Without looking back, write a hero built from two parts:

                    - `HealthBar(int max)`, with `Max`, `Current`, `Lose` (never below 0) and `Gain` (never above Max).
                    - `Purse`, with `Gold` starting at 0, `Earn` and `bool Spend(int price)`.
                    - `Hero(string name)`, holding a HealthBar of 100 and a Purse in private readonly fields, with `TakeDamage`, `Heal`, `Earn`, `Buy(string item, int price)` and `Show`.

                    Show Ayla. She takes 45 damage and earns 30, and you show her again. She buys a potion for 12, heals 25, and you show her once more:

                    ```text
                    Ayla: 100/100 health, 0 gold
                    Ayla: 55/100 health, 30 gold
                    Ayla buys a potion for 12 gold.
                    Ayla: 80/100 health, 18 gold
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Ayla: 100/100 health, 0 gold\nAyla: 55/100 health, 30 gold\nAyla buys a potion for 12 gold.\nAyla: 80/100 health, 18 gold",
                MustContain = ["class HealthBar", "class Purse", "private readonly HealthBar _health", "private readonly Purse _purse"],
                MustNotContain = ["55/100", "80/100", "18 gold"],
                Hint = "Write the parts first and the hero last. Every Hero method is a line that passes the job to _health or _purse, apart from Buy, which also prints.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.Show();
                    ayla.TakeDamage(45);
                    ayla.Earn(30);
                    ayla.Show();
                    ayla.Buy("potion", 12);
                    ayla.Heal(25);
                    ayla.Show();

                    class HealthBar(int max)
                    {
                        public int Max { get; } = max;
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);

                        public void Gain(int amount) => Current = Math.Min(Current + amount, Max);
                    }

                    class Purse
                    {
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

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

                    class Hero(string name)
                    {
                        private readonly HealthBar _health = new HealthBar(100);
                        private readonly Purse _purse = new Purse();

                        public string Name { get; } = name;

                        public void TakeDamage(int amount) => _health.Lose(amount);

                        public void Heal(int amount) => _health.Gain(amount);

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void Buy(string item, int price)
                        {
                            if (_purse.Spend(price))
                            {
                                Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                            }
                            else
                            {
                                Console.WriteLine($"{Name} can't afford a {item}.");
                            }
                        }

                        public void Show() => Console.WriteLine($"{Name}: {_health.Current}/{_health.Max} health, {_purse.Gold} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Experience as a part",
                Prompt = """
                    Write a class `Experience` with a `Level` that starts at 1 and a `Points` that starts at 0, both with private sets, and a computed `ToNext` that's the level × 100. Its method `public int Gain(int amount)` adds the points, then, while Points is at least ToNext, takes ToNext off Points and adds 1 to Level. It returns how many levels were gained.

                    Write a class `Hero` with a name and a private readonly Experience called `_xp`. `GainXp(int amount)` passes the points to the part, prints that the hero earned them, and, if any levels were gained, prints the new level. `Show()` prints the level and points.

                    Show Ayla, give her 80 XP, then 150, and show her. Then give her 500 and show her again:

                    ```text
                    Ayla: level 1, 0/100 XP
                    Ayla earns 80 XP.
                    Ayla earns 150 XP.
                    Ayla reaches level 2!
                    Ayla: level 2, 130/200 XP
                    Ayla earns 500 XP.
                    Ayla reaches level 4!
                    Ayla: level 4, 130/400 XP
                    ```
                    """,
                ExpectedOutput = "Ayla: level 1, 0/100 XP\nAyla earns 80 XP.\nAyla earns 150 XP.\nAyla reaches level 2!\nAyla: level 2, 130/200 XP\nAyla earns 500 XP.\nAyla reaches level 4!\nAyla: level 4, 130/400 XP",
                MustContain = ["class Experience", "private readonly Experience _xp", "_xp.Gain("],
                MustNotContain = ["level 4", "130/"],
                Hint = "Gain needs a while loop, because 500 points can be enough for more than one level. Count the levels in a local variable and return it.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.Show();
                    ayla.GainXp(80);
                    ayla.GainXp(150);
                    ayla.Show();
                    ayla.GainXp(500);
                    ayla.Show();

                    class Experience
                    {
                        public int Level { get; private set; } = 1;
                        public int Points { get; private set; } = 0;
                        public int ToNext => Level * 100;

                        public int Gain(int amount)
                        {
                            Points += Math.Max(amount, 0);
                            int levels = 0;
                            while (Points >= ToNext)
                            {
                                Points -= ToNext;
                                Level++;
                                levels++;
                            }

                            return levels;
                        }
                    }

                    class Hero(string name)
                    {
                        private readonly Experience _xp = new Experience();

                        public string Name { get; } = name;

                        public void GainXp(int amount)
                        {
                            int levels = _xp.Gain(amount);
                            Console.WriteLine($"{Name} earns {amount} XP.");
                            if (levels > 0)
                            {
                                Console.WriteLine($"{Name} reaches level {_xp.Level}!");
                            }
                        }

                        public void Show() => Console.WriteLine($"{Name}: level {_xp.Level}, {_xp.Points}/{_xp.ToNext} XP");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The same rule, written once",
                Prompt = """
                    Hero and Boar each keep their health in an int field, with the same rule written twice. Write a class `HealthBar` with a primary constructor that takes the maximum, a `Current` with a private set, and a `Lose` method that keeps the rule. Then give Hero a `new HealthBar(120)` and Boar a `new HealthBar(60)`, in private readonly fields, and take out their int fields. Each class's Health reads its part.

                    The program should print exactly what it prints now:

                    ```text
                    Bram: 85 health
                    Boar: 0 health
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram");
                    var boar = new Boar();

                    bram.TakeDamage(35);
                    boar.TakeDamage(50);
                    boar.TakeDamage(50);

                    Console.WriteLine($"{bram.Name}: {bram.Health} health");
                    Console.WriteLine($"Boar: {boar.Health} health");

                    class Hero(string name)
                    {
                        private int _health = 120;

                        public string Name { get; } = name;
                        public int Health => _health;

                        public void TakeDamage(int amount) => _health = Math.Max(_health - amount, 0);
                    }

                    class Boar
                    {
                        private int _health = 60;

                        public int Health => _health;

                        public void TakeDamage(int amount) => _health = Math.Max(_health - amount, 0);
                    }
                    """,
                ExpectedOutput = "Bram: 85 health\nBoar: 0 health",
                MustContain = ["class HealthBar", "new HealthBar(120)", "new HealthBar(60)"],
                MustNotContain = ["private int _health"],
                Hint = "Move the Math.Max line into HealthBar.Lose, with Current in place of _health. Each TakeDamage then becomes => _health.Lose(amount);.",
                Solution = """
                    var bram = new Hero("Bram");
                    var boar = new Boar();

                    bram.TakeDamage(35);
                    boar.TakeDamage(50);
                    boar.TakeDamage(50);

                    Console.WriteLine($"{bram.Name}: {bram.Health} health");
                    Console.WriteLine($"Boar: {boar.Health} health");

                    class HealthBar(int max)
                    {
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);
                    }

                    class Hero(string name)
                    {
                        private readonly HealthBar _health = new HealthBar(120);

                        public string Name { get; } = name;
                        public int Health => _health.Current;

                        public void TakeDamage(int amount) => _health.Lose(amount);
                    }

                    class Boar
                    {
                        private readonly HealthBar _health = new HealthBar(60);

                        public int Health => _health.Current;

                        public void TakeDamage(int amount) => _health.Lose(amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A night at the inn",
                Prompt = """
                    Build a hero from two parts and make them work together. `HealthBar(int max)` has `Max`, `Current`, `Lose`, `Gain` and `Show()`, which returns text such as `30/100`. `Purse(int gold)` has `Gold` and `bool Spend(int price)`.

                    `Hero(string name, int gold)` holds a HealthBar of 100 and a Purse made from its gold, and has two constants: `NightGold` is 1 and `StableHealing` is 10. Its methods:

                    - `TakeDamage(int amount)` passes the damage on, then prints the first kind of line below.
                    - `RestAtInn()` tries to spend NightGold. If it can, the hero heals to full and prints the second kind of line. If not, the hero sleeps in the stable, heals StableHealing and prints the last kind.

                    Ayla has 2 gold. She takes 70 damage and rests, takes 90 and rests, then takes 40 and rests:

                    ```text
                    Ayla takes 70 damage: 30/100 health.
                    Ayla pays 1 gold and sleeps: 100/100 health, 1 gold left.
                    Ayla takes 90 damage: 10/100 health.
                    Ayla pays 1 gold and sleeps: 100/100 health, 0 gold left.
                    Ayla takes 40 damage: 60/100 health.
                    Ayla can't pay, so she sleeps in the stable: 70/100 health.
                    ```
                    """,
                ExpectedOutput = "Ayla takes 70 damage: 30/100 health.\nAyla pays 1 gold and sleeps: 100/100 health, 1 gold left.\nAyla takes 90 damage: 10/100 health.\nAyla pays 1 gold and sleeps: 100/100 health, 0 gold left.\nAyla takes 40 damage: 60/100 health.\nAyla can't pay, so she sleeps in the stable: 70/100 health.",
                MustContain = ["class HealthBar", "class Purse", "_purse.Spend(NightGold)", "_health.Gain("],
                MustNotContain = ["100/100", "70/100", "1 gold left"],
                Hint = "Healing to full is _health.Gain(_health.Max): Gain never goes above Max. RestAtInn is an if on _purse.Spend(NightGold), with an else for the stable.",
                Solution = """
                    var ayla = new Hero("Ayla", 2);
                    ayla.TakeDamage(70);
                    ayla.RestAtInn();
                    ayla.TakeDamage(90);
                    ayla.RestAtInn();
                    ayla.TakeDamage(40);
                    ayla.RestAtInn();

                    class HealthBar(int max)
                    {
                        public int Max { get; } = max;
                        public int Current { get; private set; } = max;

                        public void Lose(int amount) => Current = Math.Max(Current - amount, 0);

                        public void Gain(int amount) => Current = Math.Min(Current + amount, Max);

                        public string Show() => $"{Current}/{Max}";
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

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

                    class Hero(string name, int gold)
                    {
                        private const int NightGold = 1;
                        private const int StableHealing = 10;

                        private readonly HealthBar _health = new HealthBar(100);
                        private readonly Purse _purse = new Purse(gold);

                        public string Name { get; } = name;

                        public void TakeDamage(int amount)
                        {
                            _health.Lose(amount);
                            Console.WriteLine($"{Name} takes {amount} damage: {_health.Show()} health.");
                        }

                        public void RestAtInn()
                        {
                            if (_purse.Spend(NightGold))
                            {
                                _health.Gain(_health.Max);
                                Console.WriteLine($"{Name} pays {NightGold} gold and sleeps: {_health.Show()} health, {_purse.Gold} gold left.");
                            }
                            else
                            {
                                _health.Gain(StableHealing);
                                Console.WriteLine($"{Name} can't pay, so she sleeps in the stable: {_health.Show()} health.");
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
                Id = "2.7.2.d1",
                Prompt = """
                    Each hero should have a purse of her own, so this should print:

                    ```text
                    Ayla: 20 gold
                    Bram: 5 gold
                    ```

                    But both heroes say 25. There's no error or warning. Find out why, and fix it.
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.Earn(20);
                    bram.Earn(5);
                    ayla.Show();
                    bram.Show();

                    class Purse
                    {
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Hero(string name)
                    {
                        private static readonly Purse _purse = new Purse();

                        public string Name { get; } = name;

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void Show() => Console.WriteLine($"{Name}: {_purse.Gold} gold");
                    }
                    """,
                ExpectedOutput = "Ayla: 20 gold\nBram: 5 gold",
                Hint = "How many purses does this program make? Look at the words in front of the _purse field (lesson 2.6.1).",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.Earn(20);
                    bram.Earn(5);
                    ayla.Show();
                    bram.Show();

                    class Purse
                    {
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Hero(string name)
                    {
                        private readonly Purse _purse = new Purse();

                        public string Name { get; } = name;

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void Show() => Console.WriteLine($"{Name}: {_purse.Gold} gold");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which sentence describes a has-a relationship?",
                null,
                ["A hero has a purse", "A wolf is a beast", "A hero can attack", "Gold is a whole number"],
                0,
                "\"Has a\" names a part one object holds. \"Is a\" is about families of classes, which unit 2.8 covers."),
            new QuizQuestion(
                "Why is a part field usually readonly?",
                "private readonly Purse _purse = new Purse();",
                ["So the hero always keeps the same purse, though the gold inside it can still change", "So the purse's gold can never change", "So other classes can read the purse", "Because CS0191 stops parts that aren't readonly"],
                0,
                "readonly fixes which object the field points at. The object's own properties change through its methods as usual."),
            new QuizQuestion(
                "Two heroes are made from a class with private readonly Purse _purse = new Purse();. How many purses are there?",
                null,
                ["Two: each new Hero makes its own", "One, shared by both heroes", "None until Earn is first called", "Three: one for the class and one for each hero"],
                0,
                "The field's starting value runs for every new object, so each hero gets a purse of her own. Only a static field would be shared."),
            new QuizQuestion(
                "In a hero built from parts, where should the rule \"health never goes below 0\" live?",
                null,
                ["In the HealthBar part, so everything that has one keeps the rule", "In every method that hurts the hero", "In the code at the top of the program", "In the Purse part"],
                0,
                "A part keeps its own rules. Heroes, wolves and anything else with a health bar then keep the rule without writing it again."),
            new QuizQuestion(
                "Purse keeps its gold in private int _gold. Why is this line inside Hero error CS0122?",
                "Console.WriteLine(_purse._gold);",
                ["_gold is private to Purse, and Hero is a different class", "A part's fields can only be read with ref", "_purse is readonly, so nothing inside it can be read", "Hero needs to make a new Purse first"],
                0,
                "Holding an object doesn't open up its private members. Hero gets the same public members as any other code."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.2.c1", "What is a has-a relationship?", "One object holding another as a part: a hero has a purse, a wolf has a health bar."),
            new RecapCard("2.7.2.c2", "How can you tell that something should be a part?", "Say \"a ___ has a ___\". If it reads true, and the values have rules that go with them, give the part a class of its own."),
            new RecapCard("2.7.2.c3", "How does a whole hold and use its parts?", "In private readonly fields, each made with new, and its methods pass jobs on to them."),
            new RecapCard("2.7.2.c4", "Why can one HealthBar class serve heroes and wolves?", "The rule lives in the part, so every class that holds one keeps it without writing it again."),
        ],
    };

    private static LessonContent ArraysOfObjects() => new()
    {
        LessonId = "2.7.3",
        Concept = """
            Unit 1.8 kept many values under one name with an array: a party's names, a pack's health. An array's elements can be objects too. A `Wolf[]` is an array of wolves, each one a whole object with its own name, its own health and its own methods. A party, a pack, a bag of loot and a shop's shelf are all arrays of objects.

            **Why you'd want it.** Lesson 1.16.7 kept foes in parallel arrays, one for names and one for health, held in step only by their indexes. In an array of objects, each element carries everything about one wolf, so nothing can drift out of step. And a loop can tell every wolf what to do.

            Think of a kennel with a row of numbered pens. Each pen holds a whole dog, not a name tag or a weight. Walk along the row, and you can feed every dog in turn.

            **A pack under one name:**

            ```
            Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25), new Wolf("Scar", 40)];

            foreach (var wolf in pack)
            {
                wolf.TakeDamage(10);
            }

            foreach (var wolf in pack)
            {
                Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
            }

            class Wolf(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; private set; } = health;

                public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
            }
            ```

            ```text
            Grey: 20 health
            Ash: 15 health
            Scar: 30 health
            ```

            **Piece by piece:**

            - `Wolf[]` is an array whose elements are wolves. Any class can be an element type, just as int and string can.
            - The collection expression (lesson 1.8.1) holds three `new Wolf(...)`. Each one makes a wolf, and the array keeps a reference to it.
            - `foreach (var wolf in pack)` hands you each element in turn, so wolf is a Wolf.
            - `wolf.TakeDamage(10)` changes the wolf the element points at. Lesson 1.8.5 said you can't assign to a foreach loop's variable, and you still can't. But this doesn't assign to it: it calls a method on the object it points at. A volley of arrows hits the whole pack.
            - Indexing works as always: `pack[1].Name` is "Ash", and `pack.Length` is 3.

            **Unit 1.8's methods still work.** Search, count, total and best (lesson 1.8.6) read a property of each object. The strongest wolf is the one with the most Health:

            ```
            Wolf strongest = pack[0];
            foreach (var wolf in pack)
            {
                if (wolf.Health > strongest.Health)
                {
                    strongest = wolf;
                }
            }
            ```

            A search that might find nothing returns a `Wolf?`, which is null when nothing matches.

            **new with a size makes no objects.** `var pack = new Wolf[3];` makes an array with room for three wolves, and every element starts as null (lesson 2.5.4): three empty pens, and not a single wolf. Fill them before you use them. When empty slots are part of the plan, such as a bag with room for four items, say so in the type: `Item?[] slots = new Item?[4];`. Then the compiler makes you check each slot before you use it.

            **An array inside a class.** A class can keep an array of objects in a private field: a Party has its heroes, a Bag has its items. Code outside asks the class, and the class loops over its own array.

            **The rules:**

            1. An array's elements can be objects of any class: `Wolf[] pack`.
            2. Each element holds a reference to an object.
            3. A foreach loop's variable can call methods that change its object, but can't be assigned to.
            4. `new Wolf[3]` makes three empty slots, not three wolves.
            5. If slots may be empty, write `Item?[]`, and check each one before using it.

            **Common mistakes:**

            - Using a slot before filling it: after `var pack = new Wolf[3];`, the line `pack[0].TakeDamage(5);` stops with a NullReferenceException. There's no warning, because the compiler trusts a plain `Wolf[]` to hold wolves (lesson 2.5.6).
            - A value of the wrong type: `Wolf[] pack = ["Grey", "Ash"];` is **CS0029**, Cannot implicitly convert type 'string' to 'Wolf'. Make the wolves with new.
            - Using a slot that may be empty without a check: if slots is an `Item?[]`, `slots[0].Name` gets warning **CS8602**. Check it first, or use `?.`.
            - Finding a wolf with `==`. On your own objects, `==` asks whether two references point at the same object (lesson 2.5.1). To find one by name, compare names: `wolf.Name == "Ash"`.
            """,
        UnderTheHood = """
            An array of objects holds references, not objects. `new Wolf[1000]` makes 1,000 references, 8 bytes each and all null, and no wolves at all. That's why it doesn't need a wolf's constructor arguments. The wolves live elsewhere in memory, each made by its own new, and the array points at them.

            That's also why the volley works. On each trip round, the loop variable gets a copy of the element, and the element is a reference, so the variable points at the same wolf the array does. Calling TakeDamage through it changes that wolf, and the array sees the change.

            It means one wolf can be in two arrays at once. If the pack and a list of wounded foes both point at Grey, healing Grey through one shows through the other. Copying an array with a spread, `[.. pack]`, is a shallow copy (lesson 1.15.5): a new array holding the same references, pointing at the same wolves. Lesson 2.7.6 shows how to copy the wolves as well.

            `Array.IndexOf(pack, ash)` (lesson 1.8.8) looks for the element that points at that very wolf, not one with the same name. Unit 2.15 shows how a class can choose what counts as equal.

            An array's length is fixed when it's made. A party that gains and loses members, or a bag that keeps growing, needs a collection that can change size: unit 3.1's List.
            """,
        Examples =
        [
            new WorkedExample(
                "A volley of arrows",
                """
                Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25), new Wolf("Scar", 40)];

                foreach (var wolf in pack)
                {
                    wolf.TakeDamage(10);
                }

                foreach (var wolf in pack)
                {
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                }

                class Wolf(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }
                """,
                """
                This prints:

                ```text
                Grey: 20 health
                Ash: 15 health
                Scar: 30 health
                ```

                The first line makes three wolves and an array that points at them. The first loop tells each wolf to take 10 damage; each wolf changes its own health, by its own rule. The second loop reads each wolf's name and health.

                There are four objects here: three wolves and the array. The loops never copy a wolf; they only follow the array's references to them.

                **Try this:** change the first loop to hit each wolf for 30. Ash's health stops at 0, because TakeDamage keeps the rule.
                """),
            new WorkedExample(
                "Search, total and best",
                """
                Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25), new Wolf("Scar", 40)];

                int total = 0;
                Wolf strongest = pack[0];
                foreach (var wolf in pack)
                {
                    total += wolf.Health;
                    if (wolf.Health > strongest.Health)
                    {
                        strongest = wolf;
                    }
                }

                Console.WriteLine($"The pack has {total} health between them.");
                Console.WriteLine($"The strongest is {strongest.Name}.");
                Console.WriteLine(Find(pack, "Ash")?.Name ?? "No such wolf.");
                Console.WriteLine(Find(pack, "Fang")?.Name ?? "No such wolf.");

                Wolf? Find(Wolf[] wolves, string name)
                {
                    foreach (var wolf in wolves)
                    {
                        if (wolf.Name == name)
                        {
                            return wolf;
                        }
                    }

                    return null;
                }

                class Wolf(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints:

                ```text
                The pack has 95 health between them.
                The strongest is Scar.
                Ash
                No such wolf.
                ```

                One loop does two jobs from lesson 1.8.6. total is a running total of each wolf's Health. strongest starts as the first wolf, and each wolf with more health takes its place. strongest is a reference, so it points at the real Scar, not at a copy.

                Find returns a `Wolf?`: the wolf whose name matches, or null if there isn't one. At the top, `?.Name ?? "No such wolf."` turns either answer into text (lesson 2.5.7).

                **Try this:** add a count of the wolves with more than 26 health. It should be 2.
                """),
            new WorkedExample(
                "A bag with empty slots",
                """
                var bag = new Bag();
                bag.Add(new Item("Rope", 2));
                bag.Add(new Item("Lantern", 8));
                bag.Show();
                Console.WriteLine($"Worth: {bag.TotalValue()} gold");

                class Item(string name, int value)
                {
                    public string Name { get; } = name;
                    public int Value { get; } = value;
                }

                class Bag
                {
                    private readonly Item?[] _slots = new Item?[4];

                    public bool Add(Item item)
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            if (_slots[i] is null)
                            {
                                _slots[i] = item;
                                return true;
                            }
                        }

                        return false;
                    }

                    public int TotalValue()
                    {
                        int total = 0;
                        foreach (var item in _slots)
                        {
                            total += item?.Value ?? 0;
                        }

                        return total;
                    }

                    public void Show()
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            Console.WriteLine($"Slot {i + 1}: {_slots[i]?.Name ?? "(empty)"}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Slot 1: Rope
                Slot 2: Lantern
                Slot 3: (empty)
                Slot 4: (empty)
                Worth: 10 gold
                ```

                The bag keeps its items in a private `Item?[]` of four slots, all null to begin with. Add puts an item in the first empty slot and returns true, or returns false when the bag is full. A for loop, not foreach, is needed there, because Add puts something into an element, and that needs its index.

                TotalValue and Show read every slot, and each slot might be empty, so both use `?.` and `??`. The code at the top never sees the array: it asks the bag.

                **Try this:** add five more items. Add returns false for the last three, and the bag stays at four.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pack = new Wolf[3];
                Console.WriteLine(pack.Length);
                Console.WriteLine(pack[0] is null);

                class Wolf(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["3, then True", "0, then True", "3, then False", "Nothing: error, because no names were given to the wolves"],
                0,
                "new Wolf[3] makes an array with three slots. No wolves are made, so no names are needed, and every slot starts as null."),
            new PredictQuestion(
                """
                Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25)];
                foreach (var wolf in pack)
                {
                    wolf.TakeDamage(20);
                }

                Console.WriteLine(pack[1].Health);

                class Wolf(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }
                """,
                "What does this print?",
                ["5", "25", "Nothing: error CS1656, the loop variable can't be changed", "0"],
                0,
                "The loop calls a method on each wolf; it never assigns to wolf. Ash had 25, so after 20 damage he has 5."),
            new PredictQuestion(
                """
                Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25)];
                var leader = pack[0];
                leader.TakeDamage(12);
                Console.WriteLine(pack[0].Health);

                class Wolf(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }
                """,
                "What does this print?",
                ["18", "30", "12", "Nothing: leader is a copy, so this is an error"],
                0,
                "leader = pack[0] copies the reference, so leader and pack[0] are the same wolf. Grey takes 12 damage, whichever name you use."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Call the roll",
                Prompt = """
                    The party is an array of heroes. Add a foreach loop that calls each hero's Describe method and prints the answer:

                    ```text
                    Ayla the ranger
                    Bram the guardian
                    Wren the cleric
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", "ranger"), new Hero("Bram", "guardian"), new Hero("Wren", "cleric")];

                    class Hero(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;

                        public string Describe() => $"{Name} the {Role}";
                    }
                    """,
                ExpectedOutput = "Ayla the ranger\nBram the guardian\nWren the cleric",
                MustContain = ["foreach (", ".Describe()"],
                MustNotContain = ["Ayla the ranger"],
                Hint = "foreach (var hero in party) gives you each hero in turn. Inside, print hero.Describe().",
                Solution = """
                    Hero[] party = [new Hero("Ayla", "ranger"), new Hero("Bram", "guardian"), new Hero("Wren", "cleric")];

                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    class Hero(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;

                        public string Describe() => $"{Name} the {Role}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The potion shelf",
                Prompt = """
                    Write a class `Potion` with a primary constructor that takes a name and how much it heals, and read-only `Name` and `Heal`. Make a `Potion[]` called `shelf` holding a Mint draught (25), an Ember tonic (40) and Troll broth (60), and print each one with a foreach loop:

                    ```text
                    Mint draught heals 25.
                    Ember tonic heals 40.
                    Troll broth heals 60.
                    ```
                    """,
                ExpectedOutput = "Mint draught heals 25.\nEmber tonic heals 40.\nTroll broth heals 60.",
                MustContain = ["Potion[] shelf", "foreach ("],
                MustNotContain = ["heals 25", "heals 40", "heals 60"],
                Hint = "Potion[] shelf = [new Potion(\"Mint draught\", 25), ...]; then one WriteLine inside the loop, with {potion.Name} and {potion.Heal}.",
                Solution = """
                    Potion[] shelf = [new Potion("Mint draught", 25), new Potion("Ember tonic", 40), new Potion("Troll broth", 60)];

                    foreach (var potion in shelf)
                    {
                        Console.WriteLine($"{potion.Name} heals {potion.Heal}.");
                    }

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The pack's total, and its weakest",
                Prompt = """
                    Write a class `Wolf` with a name and a health. Make a `Wolf[]` of Grey (30), Ash (25), Scar (40) and Fang (35). With one foreach loop, add up their health and find the wolf with the least. Then print:

                    ```text
                    Wolves: 4, total health: 130
                    Weakest: Ash
                    ```
                    """,
                ExpectedOutput = "Wolves: 4, total health: 130\nWeakest: Ash",
                MustContain = ["Wolf[]", "foreach (", ".Health"],
                MustNotContain = ["130", "Weakest: Ash"],
                Hint = "Start with int total = 0; and Wolf weakest = pack[0];. Inside the loop, add each wolf's Health, and swap weakest for any wolf with less.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25), new Wolf("Scar", 40), new Wolf("Fang", 35)];

                    int total = 0;
                    Wolf weakest = pack[0];
                    foreach (var wolf in pack)
                    {
                        total += wolf.Health;
                        if (wolf.Health < weakest.Health)
                        {
                            weakest = wolf;
                        }
                    }

                    Console.WriteLine($"Wolves: {pack.Length}, total health: {total}");
                    Console.WriteLine($"Weakest: {weakest.Name}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Find a wolf by name",
                Prompt = """
                    Write a class `Wolf` with a name and a health, and a method `Wolf? Find(Wolf[] wolves, string name)` among your statements, which returns the wolf with that name, or null. The pack is Grey (30), Ash (25) and Scar (40). Look for Scar and for Fang, and print what you find:

                    ```text
                    Scar has 40 health.
                    There's no wolf called Fang.
                    ```
                    """,
                ExpectedOutput = "Scar has 40 health.\nThere's no wolf called Fang.",
                MustContain = ["Wolf? Find(", "return null;"],
                MustNotContain = ["40 health", "called Fang"],
                Hint = "A second method, void Report(Wolf[] wolves, string name), can call Find, check the answer with is null, and print one line or the other.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25), new Wolf("Scar", 40)];
                    Report(pack, "Scar");
                    Report(pack, "Fang");

                    void Report(Wolf[] wolves, string name)
                    {
                        Wolf? found = Find(wolves, name);
                        if (found is null)
                        {
                            Console.WriteLine($"There's no wolf called {name}.");
                            return;
                        }

                        Console.WriteLine($"{found.Name} has {found.Health} health.");
                    }

                    Wolf? Find(Wolf[] wolves, string name)
                    {
                        foreach (var wolf in wolves)
                        {
                            if (wolf.Name == name)
                            {
                                return wolf;
                            }
                        }

                        return null;
                    }

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a volley",
                Prompt = """
                    Without looking back, write a class `Wolf` with a name, a health with a private set, and `TakeDamage`, which never lets the health go below 0. Make a `Wolf[]` of Grey (30), Ash (12) and Scar (40). Hit every wolf for 15 with one loop, print them all with a second, and count the wolves that are down:

                    ```text
                    Grey: 15 health
                    Ash: 0 health
                    Scar: 25 health
                    Wolves down: 1
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Grey: 15 health\nAsh: 0 health\nScar: 25 health\nWolves down: 1",
                MustContain = ["Wolf[]", "foreach (", ".TakeDamage(15)"],
                MustNotContain = ["15 health", "down: 1"],
                Hint = "The second loop can print each wolf and add 1 to a counter when its Health is 0. Print the counter after the loop.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 12), new Wolf("Scar", 40)];

                    foreach (var wolf in pack)
                    {
                        wolf.TakeDamage(15);
                    }

                    int down = 0;
                    foreach (var wolf in pack)
                    {
                        Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                        if (wolf.Health == 0)
                        {
                            down++;
                        }
                    }

                    Console.WriteLine($"Wolves down: {down}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rest the whole party",
                Prompt = """
                    Party keeps an array of heroes in a private field. Give it two more methods: `RestAll()`, which tells every hero to rest, and `TotalHealth()`, which returns their health added up. Then, after the Show at the top, print the total, rest everyone, show the party again and print the total again:

                    ```text
                    Ayla: 70/100
                    Bram: 110/140
                    Total health: 180
                    Ayla: 100/100
                    Bram: 140/140
                    Total health: 240
                    ```
                    """,
                StarterCode = """
                    var party = new Party([new Hero("Ayla", 100), new Hero("Bram", 140)]);
                    party.HitAll(30);
                    party.Show();

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void Rest() => Health = MaxHealth;
                    }

                    class Party(Hero[] members)
                    {
                        private readonly Hero[] _members = members;

                        public void HitAll(int damage)
                        {
                            foreach (var hero in _members)
                            {
                                hero.TakeDamage(damage);
                            }
                        }

                        public void Show()
                        {
                            foreach (var hero in _members)
                            {
                                Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaxHealth}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 70/100\nBram: 110/140\nTotal health: 180\nAyla: 100/100\nBram: 140/140\nTotal health: 240",
                MustContain = ["public void RestAll()", "public int TotalHealth()"],
                MustNotContain = ["180", "240"],
                Hint = "RestAll has the same shape as HitAll, calling hero.Rest(). TotalHealth keeps a running total in a local variable and returns it.",
                Solution = """
                    var party = new Party([new Hero("Ayla", 100), new Hero("Bram", 140)]);
                    party.HitAll(30);
                    party.Show();
                    Console.WriteLine($"Total health: {party.TotalHealth()}");
                    party.RestAll();
                    party.Show();
                    Console.WriteLine($"Total health: {party.TotalHealth()}");

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void Rest() => Health = MaxHealth;
                    }

                    class Party(Hero[] members)
                    {
                        private readonly Hero[] _members = members;

                        public void HitAll(int damage)
                        {
                            foreach (var hero in _members)
                            {
                                hero.TakeDamage(damage);
                            }
                        }

                        public void RestAll()
                        {
                            foreach (var hero in _members)
                            {
                                hero.Rest();
                            }
                        }

                        public int TotalHealth()
                        {
                            int total = 0;
                            foreach (var hero in _members)
                            {
                                total += hero.Health;
                            }

                            return total;
                        }

                        public void Show()
                        {
                            foreach (var hero in _members)
                            {
                                Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaxHealth}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A bag with four slots",
                Prompt = """
                    Write a class `Item` with a name, and a class `Bag` that keeps a private `Item?[]` of 4 slots. Give Bag:

                    - `Add(Item item)`, which puts the item in the first empty slot and prints where it went, or prints that there's no room.
                    - `Count()`, which returns how many slots hold an item.
                    - `Size`, a read-only property that's the number of slots.

                    Add a rope, a lantern, a map, some bread and an anvil, in that order, then print how full the bag is:

                    ```text
                    The rope goes in slot 1.
                    The lantern goes in slot 2.
                    The map goes in slot 3.
                    The bread goes in slot 4.
                    No room for the anvil.
                    Slots used: 4/4
                    ```
                    """,
                ExpectedOutput = "The rope goes in slot 1.\nThe lantern goes in slot 2.\nThe map goes in slot 3.\nThe bread goes in slot 4.\nNo room for the anvil.\nSlots used: 4/4",
                MustContain = ["Item?[]", "is null", "public int Count()"],
                MustNotContain = ["slot 1.", "4/4"],
                Hint = "Add uses a for loop: at the first slot that is null, store the item, print, and return. After the loop, print the no-room line. Size can be => _slots.Length;.",
                Solution = """
                    var bag = new Bag();
                    bag.Add(new Item("rope"));
                    bag.Add(new Item("lantern"));
                    bag.Add(new Item("map"));
                    bag.Add(new Item("bread"));
                    bag.Add(new Item("anvil"));
                    Console.WriteLine($"Slots used: {bag.Count()}/{bag.Size}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Bag
                    {
                        private readonly Item?[] _slots = new Item?[4];

                        public int Size => _slots.Length;

                        public void Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    Console.WriteLine($"The {item.Name} goes in slot {i + 1}.");
                                    return;
                                }
                            }

                            Console.WriteLine($"No room for the {item.Name}.");
                        }

                        public int Count()
                        {
                            int count = 0;
                            foreach (var item in _slots)
                            {
                                if (item is not null)
                                {
                                    count++;
                                }
                            }

                            return count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ambush",
                Prompt = """
                    Two heroes fight a pack of three wolves. Write a class `Wolf` with a name, a health with a private set, and `TakeDamage` (never below 0), and a class `Hero` with a name, a damage, and `Strike(Wolf wolf)`, which hurts the wolf and prints the line, adding ` Grey falls!` (with the wolf's name) when it reaches 0.

                    Among your statements, write `Wolf? FirstStanding(Wolf[] wolves)`, which returns the first wolf with health left, or null. Each round, print the round's number, then each hero in turn strikes the first wolf still standing. When no wolves are left, stop, and print how many rounds it took.

                    The party is Ayla (14 damage) and Bram (10). The pack is Grey (30), Ash (20) and Scar (25):

                    ```text
                    Round 1
                    Ayla hits Grey: 16 left.
                    Bram hits Grey: 6 left.
                    Round 2
                    Ayla hits Grey: 0 left. Grey falls!
                    Bram hits Ash: 10 left.
                    Round 3
                    Ayla hits Ash: 0 left. Ash falls!
                    Bram hits Scar: 15 left.
                    Round 4
                    Ayla hits Scar: 1 left.
                    Bram hits Scar: 0 left. Scar falls!
                    The pack is beaten in 4 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1\nAyla hits Grey: 16 left.\nBram hits Grey: 6 left.\nRound 2\nAyla hits Grey: 0 left. Grey falls!\nBram hits Ash: 10 left.\nRound 3\nAyla hits Ash: 0 left. Ash falls!\nBram hits Scar: 15 left.\nRound 4\nAyla hits Scar: 1 left.\nBram hits Scar: 0 left. Scar falls!\nThe pack is beaten in 4 rounds.",
                MustContain = ["Hero[]", "Wolf[]", "Wolf? FirstStanding(Wolf[] wolves)"],
                MustNotContain = ["in 4 rounds", "16 left", "Grey falls"],
                Hint = "Loop while FirstStanding(pack) is not null. Inside, for each hero, ask FirstStanding for a target; if it's null, break, because a hero earlier in the round finished the pack.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 14), new Hero("Bram", 10)];
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 20), new Wolf("Scar", 25)];

                    int round = 0;
                    while (FirstStanding(pack) is not null)
                    {
                        round++;
                        Console.WriteLine($"Round {round}");
                        foreach (var hero in party)
                        {
                            Wolf? target = FirstStanding(pack);
                            if (target is null)
                            {
                                break;
                            }

                            hero.Strike(target);
                        }
                    }

                    Console.WriteLine($"The pack is beaten in {round} rounds.");

                    Wolf? FirstStanding(Wolf[] wolves)
                    {
                        foreach (var wolf in wolves)
                        {
                            if (wolf.Health > 0)
                            {
                                return wolf;
                            }
                        }

                        return null;
                    }

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hero(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Strike(Wolf wolf)
                        {
                            wolf.TakeDamage(Damage);
                            string falls = wolf.Health == 0 ? $" {wolf.Name} falls!" : "";
                            Console.WriteLine($"{Name} hits {wolf.Name}: {wolf.Health} left.{falls}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.3.d1",
                Prompt = """
                    This program should print:

                    ```text
                    Grey circles you.
                    Ash circles you.
                    Scar circles you.
                    ```

                    It prints the first two lines, then stops with a NullReferenceException. Find out which slot is empty, and why, and fix it.
                    """,
                BrokenCode = """
                    string[] names = ["Grey", "Ash", "Scar"];
                    var pack = new Wolf[names.Length];
                    for (int i = 0; i < names.Length - 1; i++)
                    {
                        pack[i] = new Wolf(names[i]);
                    }

                    foreach (var wolf in pack)
                    {
                        Console.WriteLine($"{wolf.Name} circles you.");
                    }

                    class Wolf(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "Grey circles you.\nAsh circles you.\nScar circles you.",
                Hint = "new Wolf[3] makes three empty slots. Trace the first loop by hand: which values does i take, and which slot is never filled?",
                Solution = """
                    string[] names = ["Grey", "Ash", "Scar"];
                    var pack = new Wolf[names.Length];
                    for (int i = 0; i < names.Length; i++)
                    {
                        pack[i] = new Wolf(names[i]);
                    }

                    foreach (var wolf in pack)
                    {
                        Console.WriteLine($"{wolf.Name} circles you.");
                    }

                    class Wolf(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does new Wolf[3] make?",
                null,
                ["An array with three empty slots, each null", "Three wolves, each with default values", "One wolf with three lives", "Nothing: it's error CS7036, because no arguments were given"],
                0,
                "An array of a class type holds references, and they all start as null. No wolf is made until you make one with new Wolf(...)."),
            new QuizQuestion(
                "Why is this allowed, when assigning to a foreach loop's variable isn't?",
                "foreach (var wolf in pack)\n{\n    wolf.TakeDamage(10);\n}",
                ["It doesn't change the variable: it calls a method on the object the variable points at", "foreach makes a copy of each wolf, so changing it is safe", "Methods are allowed to break the foreach rules", "It isn't allowed: it's error CS1656"],
                0,
                "The variable still points at the same wolf afterwards. What changed is the wolf, through its own method."),
            new QuizQuestion(
                "A bag has slots that may be empty. Which type says so?",
                null,
                ["Item?[]", "Item[]?", "Item[]", "Item??[]"],
                0,
                "The ? after Item says each element may be null. Item[]? would mean the whole array might be missing, with every element a real item."),
            new QuizQuestion(
                "Which error does this line get?",
                "Wolf[] pack = [\"Grey\", \"Ash\"];",
                ["CS0029: a string can't go where a Wolf is expected", "CS8602: the wolves might be null", "CS9176: there's no type for the collection expression", "None: C# makes wolves from the names"],
                0,
                "Every element must be a Wolf. Make each one with new Wolf(\"Grey\") and the rest."),
            new QuizQuestion(
                "You copy an array of wolves with Wolf[] copy = [.. pack]; and then call copy[0].TakeDamage(5). What happens to pack[0]?",
                null,
                ["It's hurt too: both arrays point at the same wolves", "Nothing: the copy has its own wolves", "It's removed from pack", "It's error CS0029"],
                0,
                "A spread copies the elements, and the elements are references. Two arrays, one set of wolves: a shallow copy."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.3.c1", "Can an array hold objects?", "Yes: Wolf[] pack holds wolves. Each element is a reference to a whole object."),
            new RecapCard("2.7.3.c2", "What does new Wolf[3] give you?", "Three empty slots, all null. No wolves exist until you make them with new."),
            new RecapCard("2.7.3.c3", "Why can wolf.TakeDamage(5) go inside a foreach loop over wolves?", "It calls a method on the object the loop variable points at. It doesn't assign to the variable."),
            new RecapCard("2.7.3.c4", "How do you write an array whose slots may be empty?", "Item?[] slots = new Item?[4];, and check each slot, or use ?., before using it."),
        ],
    };

    private static LessonContent ObjectsThatCallEachOther() => new()
    {
        LessonId = "2.7.4",
        Concept = """
            Objects get work done by calling each other's methods. A hunter attacks a wolf by telling the wolf to take damage. A shop sells a sword by telling the buyer's purse to pay. Each object does its own part of the job, by its own rules, and the game works because they talk to each other.

            Some of the objects a class works with change all the time: a hunter attacks a different wolf in every fight. Others are needed for every job, for as long as the object exists: the hunter writes every attack in the same battle log. Another object that a class needs to do its job is called a **dependency**. The battle log is the hunter's dependency.

            Think of a smith. She needs her forge for every job she does, so it stays in her workshop for good. The metal is different for each order, so each customer brings their own.

            **A hunter, a wolf and a log:**

            ```
            var log = new BattleLog();
            var ayla = new Hunter("Ayla", 12, log);
            var wolf = new Foe("grey wolf", 30);

            ayla.Attack(wolf);
            ayla.Attack(wolf);
            Console.WriteLine($"Lines in the log: {log.Lines}");

            class BattleLog
            {
                public int Lines { get; private set; } = 0;

                public void Write(string text)
                {
                    Lines++;
                    Console.WriteLine(text);
                }
            }

            class Foe(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; private set; } = health;

                public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
            }

            class Hunter(string name, int damage, BattleLog log)
            {
                private readonly BattleLog _log = log;

                public string Name { get; } = name;
                public int Damage { get; } = damage;

                public void Attack(Foe target)
                {
                    target.TakeDamage(Damage);
                    _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                }
            }
            ```

            ```text
            Ayla hits the grey wolf for 12. It has 18 left.
            Ayla hits the grey wolf for 12. It has 6 left.
            Lines in the log: 2
            ```

            **Piece by piece:**

            - The hunter needs the log for every attack, so its constructor takes one, and `private readonly BattleLog _log = log;` keeps it for good. Lesson 2.6.5 promised this: the log is passed in once, not with every call.
            - The target is different every time, so it comes in as a parameter of Attack, not of the constructor.
            - `target.TakeDamage(Damage)` tells the wolf to take damage, and the wolf changes its own health by its own rule. Health has a private set, so there's no other way for the hunter to change it.
            - `_log.Write(...)` tells the log to write a line. The hunter doesn't know, or need to know, how the log does it.
            - The code at the top made the log and still holds it, so `log.Lines` counts the lines the hunter wrote. It's the same log (lesson 2.5.2).

            **Constructor or method?** Ask how long the other object is needed:

            - For every job, for the object's whole life: take it in the constructor, and keep it in a private readonly field. A hunter's log, a shop's till, a game's rule book.
            - For one job: take it as a parameter of the method that does that job. The wolf being attacked, the customer at the counter.

            **Dependencies in plain sight.** A singleton (lesson 2.6.5) can be reached from anywhere, so nothing says which classes use it. A dependency taken in the constructor is written in the class's first line, `class Hunter(string name, int damage, BattleLog log)`, so anyone can see what a hunter needs. And it can be handed a different one: a practice arena can give its hunters a log of their own.

            **Tell, and let it keep its rules.** When one object needs another to change, it calls a method that says what happened, such as TakeDamage or Pay. It never reaches in to set the other object's numbers. Then every rule stays in the class it belongs to.

            **The rules:**

            1. Objects work together by calling each other's public methods.
            2. A dependency needed for every job comes in through the constructor, and is kept in a private readonly field.
            3. An object needed for one job comes in as that method's parameter.
            4. Tell the other object what happened, and let it change itself.
            5. To share one dependency, make it once and pass that same object to everything that needs it.

            **Common mistakes:**

            - Leaving the dependency out: `new Hunter("Ayla", 12)` is **CS7036**, There is no argument given that corresponds to the required parameter 'log' of 'Hunter.Hunter(string, int, BattleLog)'.
            - Making a new one inside: with `private readonly BattleLog _log = new BattleLog();`, every hunter has a log of its own, and the game's log never hears about any attack. It compiles; only the count shows the bug.
            - Reaching in instead of telling: `target.Health -= Damage;` is **CS0272**, The property or indexer 'Foe.Health' cannot be used in this context because the set accessor is inaccessible. Call `target.TakeDamage(Damage)`.
            - Arguments in the wrong order: `new Hunter("Ayla", log, 12)` is **CS1503**, Argument 2: cannot convert from 'BattleLog' to 'int'.
            """,
        UnderTheHood = """
            When `ayla.Attack(wolf)` runs, the call stack (lesson 1.14.3) grows a call at a time. Attack runs for the hunter. It calls TakeDamage, which runs for the wolf, so for that moment this is the wolf, and TakeDamage sits on top of Attack. When it returns, Attack carries on, calls Write, which runs for the log, and waits again. Each method runs for whichever object it was called through, and works with that object's own fields.

            The hunter's `_log` field and the `log` variable at the top hold the same reference, so there is only ever one log. The hunter couldn't copy it if it tried: all it was given is the reference. That's what you want from a shared dependency: everyone who uses it sees the same one.

            Passing a class what it needs, instead of letting it make or find it, is one of the most common habits in professional C#, and unit 2.19 comes back to it. It's what lets a test, which Part 4 shows you how to write, hand a hunter a log that remembers its lines instead of printing them, and then check exactly what the hunter wrote.

            Unity scripts work the same way: a script keeps the other objects it needs in fields, and calls their methods, as Part 5 shows.
            """,
        Examples =
        [
            new WorkedExample(
                "A hunter, a wolf and a log",
                """
                var log = new BattleLog();
                var ayla = new Hunter("Ayla", 12, log);
                var wolf = new Foe("grey wolf", 30);

                ayla.Attack(wolf);
                ayla.Attack(wolf);
                Console.WriteLine($"Lines in the log: {log.Lines}");

                class BattleLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine(text);
                    }
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }

                class Hunter(string name, int damage, BattleLog log)
                {
                    private readonly BattleLog _log = log;

                    public string Name { get; } = name;
                    public int Damage { get; } = damage;

                    public void Attack(Foe target)
                    {
                        target.TakeDamage(Damage);
                        _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla hits the grey wolf for 12. It has 18 left.
                Ayla hits the grey wolf for 12. It has 6 left.
                Lines in the log: 2
                ```

                Three objects work together. The top makes the log and hands it to the hunter, who keeps it. Each Attack tells the wolf to take damage, then tells the log to write what happened. The wolf keeps its rule about 0, and the log keeps its count.

                The last line reads the count through the top's own variable, and it's 2, because the hunter wrote in that very log.

                **Try this:** make a second Foe, a boar with 45 health, and have Ayla attack it once. The same hunter, the same log, a different target.
                """),
            new WorkedExample(
                "A shop with a till",
                """
                var till = new Purse(0);
                var shop = new Shop("Bram's Forge", till);
                var ayla = new Purse(30);
                var cole = new Purse(5);

                shop.Sell("iron sword", 25, ayla);
                shop.Sell("whetstone", 8, cole);
                Console.WriteLine($"Ayla has {ayla.Gold} gold, Cole has {cole.Gold}.");
                Console.WriteLine($"The till holds {till.Gold} gold.");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Earn(int amount) => Gold += Math.Max(amount, 0);

                    public bool Pay(int price)
                    {
                        if (price > Gold)
                        {
                            return false;
                        }

                        Gold -= price;
                        return true;
                    }
                }

                class Shop(string name, Purse till)
                {
                    private readonly Purse _till = till;

                    public string Name { get; } = name;

                    public void Sell(string item, int price, Purse buyer)
                    {
                        if (!buyer.Pay(price))
                        {
                            Console.WriteLine($"{Name}: you can't afford the {item}.");
                            return;
                        }

                        _till.Earn(price);
                        Console.WriteLine($"{Name}: one {item}, {price} gold. Thank you!");
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram's Forge: one iron sword, 25 gold. Thank you!
                Bram's Forge: you can't afford the whetstone.
                Ayla has 5 gold, Cole has 5.
                The till holds 25 gold.
                ```

                The shop needs its till for every sale, so the till comes in through the constructor. Each sale has a different buyer, so the buyer's purse comes in as a parameter of Sell.

                Sell tells the buyer's purse to pay. The purse keeps its own rule and answers true or false, and only then does the shop tell its till to earn. The gold moves between three purses, and no line ever sets a Gold from outside.

                **Try this:** give Cole 10 gold. Now he can afford the whetstone, and the till ends with 33.
                """),
            new WorkedExample(
                "Two hunters, one log",
                """
                var log = new BattleLog();
                var ayla = new Hunter("Ayla", 12, log);
                var cole = new Hunter("Cole", 9, log);
                var boar = new Foe("boar", 40);

                ayla.Attack(boar);
                cole.Attack(boar);
                ayla.Attack(boar);
                Console.WriteLine($"Lines in the log: {log.Lines}");

                class BattleLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine(text);
                    }
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }

                class Hunter(string name, int damage, BattleLog log)
                {
                    private readonly BattleLog _log = log;

                    public string Name { get; } = name;
                    public int Damage { get; } = damage;

                    public void Attack(Foe target)
                    {
                        target.TakeDamage(Damage);
                        _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla hits the boar for 12. It has 28 left.
                Cole hits the boar for 9. It has 19 left.
                Ayla hits the boar for 12. It has 7 left.
                Lines in the log: 3
                ```

                One log was made, and both hunters were given it, so both fields point at the same log. That's how a dependency is shared: make it once, and pass the same object to everything that needs it.

                Both hunters also attack the same boar, so each hit carries on from the last.

                **Try this:** give Cole a log of his own, `new BattleLog()`, in his line. His attack still prints, but the count at the end drops to 2, because Cole's line went into a different log.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var log = new BattleLog();
                var ayla = new Scout("Ayla", log);
                var bram = new Scout("Bram", log);
                ayla.Report("wolves to the north");
                bram.Report("smoke in the east");
                ayla.Report("a bridge is down");
                Console.WriteLine(log.Lines);

                class BattleLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string text) => Lines++;
                }

                class Scout(string name, BattleLog log)
                {
                    private readonly BattleLog _log = log;

                    public void Report(string news) => _log.Write($"{name}: {news}");
                }
                """,
                "What does this print?",
                ["3", "2", "1", "0"],
                0,
                "Both scouts were given the same log, so all three reports go into it."),
            new PredictQuestion(
                """
                var log = new BattleLog();
                var ayla = new Scout("Ayla");
                ayla.Report("wolves to the north");
                ayla.Report("a bridge is down");
                Console.WriteLine(log.Lines);

                class BattleLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string text) => Lines++;
                }

                class Scout(string name)
                {
                    private readonly BattleLog _log = new BattleLog();

                    public void Report(string news) => _log.Write($"{name}: {news}");
                }
                """,
                "What does this print?",
                ["0", "2", "1", "Nothing: error CS7036"],
                0,
                "The scout makes a log of its own and writes in that. The log at the top is a different object, and nobody ever writes in it."),
            new PredictQuestion(
                """
                class Foe
                {
                    public int Health { get; private set; } = 30;
                }

                class Hunter
                {
                    public void Attack(Foe target)
                    {
                        target.Health -= 5;
                    }
                }
                """,
                "What happens when this is compiled?",
                ["Error CS0272: only Foe's own code can set Health", "It compiles, and the foe loses 5 health", "Error CS0122: target is private", "Warning CS8602, but it runs"],
                0,
                "Health's set is private to Foe. The hunter has to tell the foe what happened, through a method such as TakeDamage."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Tell the wolf",
                Prompt = """
                    Cole's attacks are written in the log, but the wolf never gets hurt. Change Attack so it first tells the target to take Cole's damage:

                    ```text
                    Cole hits the wolf for 9. It has 21 left.
                    Cole hits the wolf for 9. It has 12 left.
                    ```
                    """,
                StarterCode = """
                    var log = new BattleLog();
                    var cole = new Hunter("Cole", 9, log);
                    var wolf = new Foe("wolf", 30);
                    cole.Attack(wolf);
                    cole.Attack(wolf);

                    class BattleLog
                    {
                        public void Write(string text) => Console.WriteLine(text);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
                ExpectedOutput = "Cole hits the wolf for 9. It has 21 left.\nCole hits the wolf for 9. It has 12 left.",
                MustContain = ["target.TakeDamage(Damage)"],
                MustNotContain = ["21 left", "Health -="],
                Hint = "The wolf has a method for this. Call it on target before the line is written, so the line shows the new health.",
                Solution = """
                    var log = new BattleLog();
                    var cole = new Hunter("Cole", 9, log);
                    var wolf = new Foe("wolf", 30);
                    cole.Attack(wolf);
                    cole.Attack(wolf);

                    class BattleLog
                    {
                        public void Write(string text) => Console.WriteLine(text);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.TakeDamage(Damage);
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The watchman's logbook",
                Prompt = """
                    Write a class `Logbook` that counts its entries and, in `Write(string text)`, prints each one with its number in square brackets. Write a class `Watchman` whose primary constructor takes a name and a Logbook, and keeps the logbook in `private readonly Logbook _log`. Its method `Patrol(string place)` writes the patrol in the logbook.

                    Make one logbook and Bram the watchman, and send him to the north wall, the gatehouse and the market:

                    ```text
                    [1] Bram walks the north wall.
                    [2] Bram walks the gatehouse.
                    [3] Bram walks the market.
                    ```
                    """,
                ExpectedOutput = "[1] Bram walks the north wall.\n[2] Bram walks the gatehouse.\n[3] Bram walks the market.",
                MustContain = ["private readonly Logbook _log", "_log.Write("],
                MustNotContain = ["[1]", "[2]", "[3]"],
                Hint = "Logbook keeps a count in a property with a private set. Write adds 1 to it, then prints $\"[{Entries}] {text}\".",
                Solution = """
                    var log = new Logbook();
                    var bram = new Watchman("Bram", log);
                    bram.Patrol("north wall");
                    bram.Patrol("gatehouse");
                    bram.Patrol("market");

                    class Logbook
                    {
                        public int Entries { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Entries++;
                            Console.WriteLine($"[{Entries}] {text}");
                        }
                    }

                    class Watchman(string name, Logbook log)
                    {
                        private readonly Logbook _log = log;

                        public string Name { get; } = name;

                        public void Patrol(string place) => _log.Write($"{Name} walks the {place}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The healer",
                Prompt = """
                    Write a class `Hero` with a name, a maximum health and a starting health, a Health with a private set, and `Restore(int amount)`, which never goes above the maximum. Write a class `Healer` with a name and a power, and a method `Heal(Hero patient)` that tells the patient to restore the healer's power, then prints the line below.

                    Bram has 140 maximum health and starts on 60. Wren the healer, with a power of 50, heals him twice:

                    ```text
                    Wren heals Bram: 110/140 health.
                    Wren heals Bram: 140/140 health.
                    ```

                    The patient is different every time, so it's a parameter of Heal, not of Healer's constructor.
                    """,
                ExpectedOutput = "Wren heals Bram: 110/140 health.\nWren heals Bram: 140/140 health.",
                MustContain = ["public void Heal(Hero patient)", "patient.Restore("],
                MustNotContain = ["110/140", "140/140", "patient.Health ="],
                Hint = "Restore uses Math.Min(Health + amount, MaxHealth). Heal calls patient.Restore(Power), then prints with patient.Health and patient.MaxHealth.",
                Solution = """
                    var bram = new Hero("Bram", 140, 60);
                    var wren = new Healer("Wren", 50);
                    wren.Heal(bram);
                    wren.Heal(bram);

                    class Hero(string name, int maxHealth, int health)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = health;

                        public void Restore(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                    }

                    class Healer(string name, int power)
                    {
                        public string Name { get; } = name;
                        public int Power { get; } = power;

                        public void Heal(Hero patient)
                        {
                            patient.Restore(Power);
                            Console.WriteLine($"{Name} heals {patient.Name}: {patient.Health}/{patient.MaxHealth} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "One log for everyone",
                Prompt = """
                    The count at the end says 0, because the hunter makes a log of its own and writes in that. Change Hunter so it's given the log through its constructor, and pass it the log made at the top:

                    ```text
                    Ayla hits the wolf for 12. It has 18 left.
                    Ayla hits the wolf for 12. It has 6 left.
                    Lines in the log: 2
                    ```
                    """,
                StarterCode = """
                    var log = new BattleLog();
                    var ayla = new Hunter("Ayla", 12);
                    var wolf = new Foe("wolf", 30);
                    ayla.Attack(wolf);
                    ayla.Attack(wolf);
                    Console.WriteLine($"Lines in the log: {log.Lines}");

                    class BattleLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage)
                    {
                        private readonly BattleLog _log = new BattleLog();

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.TakeDamage(Damage);
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla hits the wolf for 12. It has 18 left.\nAyla hits the wolf for 12. It has 6 left.\nLines in the log: 2",
                MustContain = ["BattleLog log)", "new Hunter(\"Ayla\", 12, log)"],
                MustNotContain = ["_log = new BattleLog()"],
                Hint = "Add a BattleLog parameter to Hunter's primary constructor, use it as _log's starting value, and pass log in the new Hunter line.",
                Solution = """
                    var log = new BattleLog();
                    var ayla = new Hunter("Ayla", 12, log);
                    var wolf = new Foe("wolf", 30);
                    ayla.Attack(wolf);
                    ayla.Attack(wolf);
                    Console.WriteLine($"Lines in the log: {log.Lines}");

                    class BattleLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.TakeDamage(Damage);
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two hunters, one log",
                Prompt = """
                    Without looking back, write three classes:

                    - `BattleLog`, with a `Lines` count and `Write(string text)`, which counts and prints the line.
                    - `Foe`, with a name, a health with a private set, and `TakeDamage`, which never goes below 0.
                    - `Hunter`, whose primary constructor takes a name, a damage and a BattleLog, kept in `private readonly BattleLog _log`. Its `Attack(Foe target)` tells the target to take damage, then writes the line in the log.

                    Wren (7 damage) and Bram (15) share one log. Wren, Bram and Wren attack a boar with 40 health, and then the count is printed:

                    ```text
                    Wren hits the boar for 7. It has 33 left.
                    Bram hits the boar for 15. It has 18 left.
                    Wren hits the boar for 7. It has 11 left.
                    Lines in the log: 3
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Wren hits the boar for 7. It has 33 left.\nBram hits the boar for 15. It has 18 left.\nWren hits the boar for 7. It has 11 left.\nLines in the log: 3",
                MustContain = ["private readonly BattleLog _log", "target.TakeDamage(", "_log.Write("],
                MustNotContain = ["33 left", "Lines in the log: 3"],
                Hint = "Make the log first, then pass the same log variable to both new Hunter lines.",
                Solution = """
                    var log = new BattleLog();
                    var wren = new Hunter("Wren", 7, log);
                    var bram = new Hunter("Bram", 15, log);
                    var boar = new Foe("boar", 40);

                    wren.Attack(boar);
                    bram.Attack(boar);
                    wren.Attack(boar);
                    Console.WriteLine($"Lines in the log: {log.Lines}");

                    class BattleLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.TakeDamage(Damage);
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The apothecary's till",
                Prompt = """
                    Write a class `Purse` with a starting gold, a `Gold` with a private set, `Earn`, and `bool Pay(int price)`, which refuses a price it can't cover. Write a class `Hero` with a name and a Purse of her own, made from a starting gold, a read-only `Gold` that asks it, and `bool Pay(int price)`, which passes the job on.

                    Write a class `Shop` whose primary constructor takes the keeper's name and the till, a Purse kept in `private readonly Purse _till`. Its `Sell(Hero buyer, string item, int price)` tells the buyer to pay; if they can, the till earns the price.

                    Mara keeps the shop, with an empty till. Ayla has 20 gold and Bram 10. Mara sells Ayla an ember tonic for 12, then tries to sell Bram one, then sells Bram a mint draught for 6. Pass each item with its "a" or "an", such as `"an ember tonic"`, so the lines read well:

                    ```text
                    Mara sells Ayla an ember tonic for 12 gold.
                    Bram can't afford an ember tonic.
                    Mara sells Bram a mint draught for 6 gold.
                    Till: 18 gold. Ayla: 8 gold. Bram: 4 gold.
                    ```
                    """,
                ExpectedOutput = "Mara sells Ayla an ember tonic for 12 gold.\nBram can't afford an ember tonic.\nMara sells Bram a mint draught for 6 gold.\nTill: 18 gold. Ayla: 8 gold. Bram: 4 gold.",
                MustContain = ["private readonly Purse _till", "buyer.Pay(", "_till.Earn("],
                MustNotContain = ["18 gold", "Ayla: 8"],
                Hint = "The till comes in once, through the constructor; the buyer comes in with each sale. Sell is an if on buyer.Pay(price), with an early return when it's false.",
                Solution = """
                    var till = new Purse(0);
                    var mara = new Shop("Mara", till);
                    var ayla = new Hero("Ayla", 20);
                    var bram = new Hero("Bram", 10);

                    mara.Sell(ayla, "an ember tonic", 12);
                    mara.Sell(bram, "an ember tonic", 12);
                    mara.Sell(bram, "a mint draught", 6);
                    Console.WriteLine($"Till: {till.Gold} gold. Ayla: {ayla.Gold} gold. Bram: {bram.Gold} gold.");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;

                        public bool Pay(int price) => _purse.Pay(price);
                    }

                    class Shop(string keeper, Purse till)
                    {
                        private readonly Purse _till = till;

                        public string Keeper { get; } = keeper;

                        public void Sell(Hero buyer, string item, int price)
                        {
                            if (!buyer.Pay(price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford {item}.");
                                return;
                            }

                            _till.Earn(price);
                            Console.WriteLine($"{Keeper} sells {buyer.Name} {item} for {price} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Quests that pay and remember",
                Prompt = """
                    Write a class `Journal` that counts its entries and prints each one in `Write(string text)`. Write a class `Hero` with a name, a `Gold` with a private set, and `Earn(int amount)`.

                    Write a class `Quest` whose primary constructor takes a title, a reward and the Journal, kept in `private readonly Journal _journal`. Its `Complete(Hero hero)` pays the hero the reward and writes it in the journal, the first time. After that, it only writes that the quest is already done.

                    Ayla completes "The Drowned Bell" (50 gold) and "Wolves at the Mill" (30 gold), then tries to complete "The Drowned Bell" again. Print her gold and the journal's count:

                    ```text
                    Ayla completes "The Drowned Bell" and earns 50 gold.
                    Ayla completes "Wolves at the Mill" and earns 30 gold.
                    "The Drowned Bell" is already done.
                    Ayla has 80 gold. Journal entries: 3
                    ```
                    """,
                ExpectedOutput = "Ayla completes \"The Drowned Bell\" and earns 50 gold.\nAyla completes \"Wolves at the Mill\" and earns 30 gold.\n\"The Drowned Bell\" is already done.\nAyla has 80 gold. Journal entries: 3",
                MustContain = ["private readonly Journal _journal", "public void Complete(Hero hero)", "hero.Earn("],
                MustNotContain = ["80 gold", "entries: 3"],
                Hint = "Quest keeps a bool, such as IsDone, with a private set. Complete checks it first, and writes the already-done line and returns if it's true.",
                Solution = """
                    var journal = new Journal();
                    var ayla = new Hero("Ayla");
                    var bell = new Quest("The Drowned Bell", 50, journal);
                    var mill = new Quest("Wolves at the Mill", 30, journal);

                    bell.Complete(ayla);
                    mill.Complete(ayla);
                    bell.Complete(ayla);
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold. Journal entries: {journal.Entries}");

                    class Journal
                    {
                        public int Entries { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Entries++;
                            Console.WriteLine(text);
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = 0;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Quest(string title, int reward, Journal journal)
                    {
                        private readonly Journal _journal = journal;

                        public string Title { get; } = title;
                        public int Reward { get; } = reward;
                        public bool IsDone { get; private set; } = false;

                        public void Complete(Hero hero)
                        {
                            if (IsDone)
                            {
                                _journal.Write($"\"{Title}\" is already done.");
                                return;
                            }

                            IsDone = true;
                            hero.Earn(Reward);
                            _journal.Write($"{hero.Name} completes \"{Title}\" and earns {Reward} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    Write a class `BattleLog` with a `Lines` count and `Write(string text)`, which counts and prints. Write a class `Fighter` whose primary constructor takes a name, a health, a damage and a BattleLog, kept in a private readonly field. Give Fighter a `Health` with a private set, `TakeDamage` (never below 0), a computed `IsDown`, and `Attack(Fighter other)`, which tells the other fighter to take damage and writes the line in the log.

                    Ayla (50 health, 12 damage) and Grak (60 health, 9 damage) share one log. Ayla strikes first, then Grak, turn about, until one of them is down. Then print the winner and how many lines the log has:

                    ```text
                    Ayla hits Grak for 12. Grak has 48 left.
                    Grak hits Ayla for 9. Ayla has 41 left.
                    Ayla hits Grak for 12. Grak has 36 left.
                    Grak hits Ayla for 9. Ayla has 32 left.
                    Ayla hits Grak for 12. Grak has 24 left.
                    Grak hits Ayla for 9. Ayla has 23 left.
                    Ayla hits Grak for 12. Grak has 12 left.
                    Grak hits Ayla for 9. Ayla has 14 left.
                    Ayla hits Grak for 12. Grak has 0 left.
                    Ayla wins! The log has 9 lines.
                    ```
                    """,
                ExpectedOutput = "Ayla hits Grak for 12. Grak has 48 left.\nGrak hits Ayla for 9. Ayla has 41 left.\nAyla hits Grak for 12. Grak has 36 left.\nGrak hits Ayla for 9. Ayla has 32 left.\nAyla hits Grak for 12. Grak has 24 left.\nGrak hits Ayla for 9. Ayla has 23 left.\nAyla hits Grak for 12. Grak has 12 left.\nGrak hits Ayla for 9. Ayla has 14 left.\nAyla hits Grak for 12. Grak has 0 left.\nAyla wins! The log has 9 lines.",
                MustContain = ["private readonly BattleLog _log", "public void Attack(Fighter other)", "other.TakeDamage("],
                MustNotContain = ["Ayla wins", "9 lines"],
                Hint = "A while (true) loop: Ayla attacks Grak, and if Grak is down, break; then Grak attacks Ayla, and if Ayla is down, break. After it, whoever isn't down is the winner.",
                Solution = """
                    var log = new BattleLog();
                    var ayla = new Fighter("Ayla", 50, 12, log);
                    var grak = new Fighter("Grak", 60, 9, log);

                    while (true)
                    {
                        ayla.Attack(grak);
                        if (grak.IsDown)
                        {
                            break;
                        }

                        grak.Attack(ayla);
                        if (ayla.IsDown)
                        {
                            break;
                        }
                    }

                    string winner = ayla.IsDown ? grak.Name : ayla.Name;
                    Console.WriteLine($"{winner} wins! The log has {log.Lines} lines.");

                    class BattleLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine(text);
                        }
                    }

                    class Fighter(string name, int health, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public bool IsDown => Health == 0;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void Attack(Fighter other)
                        {
                            other.TakeDamage(Damage);
                            _log.Write($"{Name} hits {other.Name} for {Damage}. {other.Name} has {other.Health} left.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.4.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0272**, The property or indexer 'Foe.Health' cannot be used in this context because the set accessor is inaccessible. Fix Attack so the hunter tells the foe what happened instead, and the program prints:

                    ```text
                    Ayla hits the boar for 12. It has 33 left.
                    ```
                    """,
                BrokenCode = """
                    var log = new BattleLog();
                    var ayla = new Hunter("Ayla", 12, log);
                    ayla.Attack(new Foe("boar", 45));

                    class BattleLog
                    {
                        public void Write(string text) => Console.WriteLine(text);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.Health -= Damage;
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla hits the boar for 12. It has 33 left.",
                Hint = "Only Foe's own code can set Health. Which of Foe's public methods changes it, keeping Foe's rule?",
                Solution = """
                    var log = new BattleLog();
                    var ayla = new Hunter("Ayla", 12, log);
                    ayla.Attack(new Foe("boar", 45));

                    class BattleLog
                    {
                        public void Write(string text) => Console.WriteLine(text);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Hunter(string name, int damage, BattleLog log)
                    {
                        private readonly BattleLog _log = log;

                        public string Name { get; } = name;
                        public int Damage { get; } = damage;

                        public void Attack(Foe target)
                        {
                            target.TakeDamage(Damage);
                            _log.Write($"{Name} hits the {target.Name} for {Damage}. It has {target.Health} left.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a dependency?",
                null,
                ["Another object a class needs to do its job, such as the log a hunter writes in", "A class made from another class", "A method that calls itself", "A field marked static"],
                0,
                "A hunter can't record its attacks without a log, so the log is the hunter's dependency."),
            new QuizQuestion(
                "A hunter writes every attack in the same log. How should the log reach the hunter?",
                null,
                ["Through the constructor, kept in a private readonly field", "As a parameter of every Attack call", "Made with new inside Hunter", "Through a public static field that any code can change"],
                0,
                "It's needed for every job, for the hunter's whole life, so it comes in once. Passing it to every Attack works, but repeats it at every call; making it inside gives each hunter its own."),
            new QuizQuestion(
                "How should the wolf being attacked reach the hunter?",
                null,
                ["As a parameter of Attack, because it's different every time", "Through the constructor, because the hunter needs it", "As a static field of Hunter", "The hunter should make it with new"],
                0,
                "An object needed for one job comes in as that method's parameter."),
            new QuizQuestion(
                "Why is this line in Hunter error CS0272?",
                "target.Health -= Damage;",
                ["Health's set is private, so only Foe's own code can change it", "target might be null", "Damage is read-only", "-= can't be used on properties"],
                0,
                "The hunter has to tell the foe what happened, with a method such as TakeDamage, and the foe changes its own health."),
            new QuizQuestion(
                "One log is made, and the same variable is passed to two hunters. How many logs are there?",
                null,
                ["One: both hunters' fields point at it", "Two: each hunter copies it", "Three: one at the top and one in each hunter", "None until a hunter writes in it"],
                0,
                "Passing an object passes a reference. Both fields, and the variable at the top, point at the one log."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.4.c1", "What is a dependency?", "Another object a class needs to do its job, such as the log a hunter writes every attack in."),
            new RecapCard("2.7.4.c2", "When should an object come in through the constructor?", "When the class needs it for every job, for its whole life. Keep it in a private readonly field."),
            new RecapCard("2.7.4.c3", "When should an object come in as a method's parameter?", "When it's needed for that one job, such as the wolf being attacked or the customer at the counter."),
            new RecapCard("2.7.4.c4", "How should one object change another?", "By calling a method that says what happened, such as TakeDamage, so the other object keeps its own rules."),
        ],
    };

    private static LessonContent WhoOwnsWhat() => new()
    {
        LessonId = "2.7.5",
        Concept = """
            Objects now hold objects, pass them around and call each other, so one object can be reached from many places. When something that can change is reachable from five places, a bug in it could have come from any of them. Lesson 2.5.2 left a question open: which object should be in charge of changing another? This lesson answers it.

            **Ownership** is which object is in charge of another: it makes it, changes it, and decides when it's no longer needed. A bag owns the potions in it. A chest owns its treasure, until someone takes it. Everyone else asks the owner.

            Think of a library book. The library owns it: it buys the book, mends its spine, and decides when it's too worn to lend. You can borrow it and read it, but you don't write in it, and when you're done, it goes back.

            **Handing an item over:**

            ```
            var chest = new Chest(new Item("silver ring", 40));
            var ayla = new Hero("Ayla");

            ayla.Loot(chest);
            ayla.Loot(chest);
            Console.WriteLine($"Ayla holds: {ayla.Holding}");

            class Item(string name, int value)
            {
                public string Name { get; } = name;
                public int Value { get; } = value;
            }

            class Chest(Item treasure)
            {
                private Item? _treasure = treasure;

                public Item? Take()
                {
                    Item? taken = _treasure;
                    _treasure = null;
                    return taken;
                }
            }

            class Hero(string name)
            {
                private Item? _held;

                public string Name { get; } = name;
                public string Holding => _held?.Name ?? "nothing";

                public void Loot(Chest chest)
                {
                    Item? found = chest.Take();
                    if (found is null)
                    {
                        Console.WriteLine($"{Name} finds the chest empty.");
                        return;
                    }

                    _held = found;
                    Console.WriteLine($"{Name} takes the {found.Name}.");
                }
            }
            ```

            ```text
            Ayla takes the silver ring.
            Ayla finds the chest empty.
            Ayla holds: silver ring
            ```

            **Piece by piece:**

            - The ring is made right inside `new Chest(...)`, so the chest's field is the only thing that refers to it. The chest owns the ring.
            - Take hands the ring over and lets go of it in the same step: it keeps the reference in `taken`, sets its own field to null, and returns `taken`.
            - Loot keeps what it's given in the hero's own field. Now that field is the only thing that refers to the ring. The ring has a new owner, and still exactly one.
            - The second Loot finds nothing. The chest can't hand the ring out twice, or change it, because it no longer refers to it.
            - `_treasure` is `Item?`, because an empty chest is a real state, and it isn't readonly, because it changes when the treasure is taken.

            **Three habits of a good owner:**

            1. Make your own parts. A hero that makes its purse with `new Purse()` is the only thing that refers to it. A hero handed a purse by the code at the top isn't: that code still holds the purse, and can change it behind the hero's back.
            2. Hand out answers, not parts. `public int Gold => _purse.Gold;` lets anyone read the gold. `public Purse Purse => _purse;` would let anyone call `ayla.Purse.Pay(50)`, and the hero would never know.
            3. Let go when you give something away. Set your field to null, or point it somewhere else, in the same method that hands the object over. Then nothing can be in two places at once.

            **Shared isn't owned.** A dependency (lesson 2.7.4), such as a battle log, belongs to whoever made it, usually the code at the top. The hunters it's given to use it, but they don't replace it or decide when it's finished.

            **No longer needed.** An owner lets go of an object by dropping its reference. When nothing refers to an object any more, nothing can reach it, and .NET frees its memory (lesson 2.5.1). For most objects, that's all there is to it.

            **The rules:**

            1. Every object that can change has one owner.
            2. The owner makes it, or is handed it by an owner that lets go.
            3. Only the owner changes it. Others ask the owner, or read the answers it gives.
            4. To hand an object over, pass the reference on and drop your own.
            5. An object shared on purpose, such as a log, belongs to whoever made it.

            **Common mistakes:**

            - Handing over without letting go. If Take returned `_treasure` and kept it, every Loot would find the same ring again. Players call that a duplication bug, and it's one of the oldest bugs in games.
            - A field that can't let go: if `_treasure` were readonly, `_treasure = null;` would be **CS0191**. A field whose object can leave mustn't be readonly.
            - A field whose type doesn't allow empty: if `_treasure` were a plain `Item`, `_treasure = null;` would get warning **CS8625**, Cannot convert null literal to non-nullable reference type. Make it `Item?`.
            - Keeping a part the caller still holds, or giving one out through a public property. Either way, code outside the owner can change it.
            """,
        UnderTheHood = """
            C# doesn't know about ownership. To the runtime, the chest's field and the hero's field are just two places that might point at the ring, and nothing stops both from pointing at it at once. Ownership is a rule of your design, and you keep it with tools you already have: private fields, so nobody else can reach a part; methods that hand things over and let go in the same step; and answers, not parts, in the public surface (lesson 2.2.5).

            Handing over an item costs almost nothing, however big it is. The ring itself never moves in memory: only which fields point at it changes.

            For most objects, dropping the last reference is the end, and the memory comes back by itself. A few kinds of object hold things outside .NET's memory, such as an open file. Their owner should close them as soon as it's finished with them, instead of waiting for .NET to clean up, which happens at a moment nobody chooses. Unit 4.6 shows how, with using.

            Thinking in owners pays off when a game saves. A save file must store every item exactly once, under its owner: the bag, the chest, the shop. If two objects both think they own the ring, the save stores it twice or loses it. Getting ownership right now makes the save systems of Part 10 much simpler.
            """,
        Examples =
        [
            new WorkedExample(
                "Taking the treasure",
                """
                var chest = new Chest(new Item("silver ring", 40));
                var ayla = new Hero("Ayla");

                ayla.Loot(chest);
                ayla.Loot(chest);
                Console.WriteLine($"Ayla holds: {ayla.Holding}");

                class Item(string name, int value)
                {
                    public string Name { get; } = name;
                    public int Value { get; } = value;
                }

                class Chest(Item treasure)
                {
                    private Item? _treasure = treasure;

                    public Item? Take()
                    {
                        Item? taken = _treasure;
                        _treasure = null;
                        return taken;
                    }
                }

                class Hero(string name)
                {
                    private Item? _held;

                    public string Name { get; } = name;
                    public string Holding => _held?.Name ?? "nothing";

                    public void Loot(Chest chest)
                    {
                        Item? found = chest.Take();
                        if (found is null)
                        {
                            Console.WriteLine($"{Name} finds the chest empty.");
                            return;
                        }

                        _held = found;
                        Console.WriteLine($"{Name} takes the {found.Name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla takes the silver ring.
                Ayla finds the chest empty.
                Ayla holds: silver ring
                ```

                The ring has exactly one owner at every moment: the chest until Take runs, and the hero after. Take is the only way out of the chest, and it lets go as it hands over, so the ring can't be in both.

                Holding is an answer, a string, not the ring itself. Code outside can find out what Ayla holds, but it can't reach the ring to change it.

                **Try this:** delete the line `_treasure = null;` in Take and run it again. Ayla takes the ring twice: one ring, found twice, which in a game means an item copied out of thin air.
                """),
            new WorkedExample(
                "Answers, not parts",
                """
                var ayla = new Hero("Ayla", 10);
                ayla.Earn(25);
                Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");
                ayla.Buy("lantern", 8);
                Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = Math.Max(gold, 0);

                    public void Earn(int amount) => Gold += Math.Max(amount, 0);

                    public bool Pay(int price)
                    {
                        if (price > Gold)
                        {
                            return false;
                        }

                        Gold -= price;
                        return true;
                    }
                }

                class Hero(string name, int gold)
                {
                    private readonly Purse _purse = new Purse(gold);

                    public string Name { get; } = name;
                    public int Gold => _purse.Gold;

                    public void Earn(int amount) => _purse.Earn(amount);

                    public void Buy(string item, int price)
                    {
                        if (_purse.Pay(price))
                        {
                            Console.WriteLine($"{Name} buys a {item}.");
                        }
                        else
                        {
                            Console.WriteLine($"{Name} can't afford a {item}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla has 35 gold.
                Ayla buys a lantern.
                Ayla has 27 gold.
                ```

                The hero is handed a number, 10, not a purse, and makes the purse herself. So nothing outside the hero refers to it, and every change to her gold goes through her own methods, Earn and Buy.

                Gold is an answer: a copy of the number, not the purse. Changing that number outside changes nothing in the purse.

                **Try this:** add `public Purse Purse => _purse;` to Hero, and at the top call `ayla.Purse.Pay(30);`. Her gold drops, and Hero's code never ran. That's what handing out a part allows; take the property out again.
                """),
            new WorkedExample(
                "Giving an item to a friend",
                """
                var ayla = new Hero("Ayla");
                var bram = new Hero("Bram");
                ayla.Receive(new Item("healing draught"));

                ayla.GiveTo(bram);
                ayla.GiveTo(bram);
                Console.WriteLine($"Ayla holds {ayla.Holding}, Bram holds {bram.Holding}.");

                class Item(string name)
                {
                    public string Name { get; } = name;
                }

                class Hero(string name)
                {
                    private Item? _held;

                    public string Name { get; } = name;
                    public string Holding => _held?.Name ?? "nothing";

                    public void Receive(Item item) => _held = item;

                    public void GiveTo(Hero friend)
                    {
                        if (_held is null)
                        {
                            Console.WriteLine($"{Name} has nothing to give.");
                            return;
                        }

                        Item gift = _held;
                        _held = null;
                        friend.Receive(gift);
                        Console.WriteLine($"{Name} gives {friend.Name} the {gift.Name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla gives Bram the healing draught.
                Ayla has nothing to give.
                Ayla holds nothing, Bram holds healing draught.
                ```

                GiveTo moves ownership from one hero to another. It keeps the item in `gift`, lets go of its own field, then tells the friend to receive it. After the guard clause, the compiler knows `_held` isn't null, so `Item gift = _held;` needs no `?`.

                The second GiveTo finds Ayla's hands empty, because she let go the first time.

                **Try this:** make Bram give the draught back to Ayla at the end. Ownership can move as often as you like, as long as it has one owner at a time.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest(new Item("ruby"));
                var first = chest.Take();
                var second = chest.Take();
                Console.WriteLine(first == second);

                class Item(string name)
                {
                    public string Name { get; } = name;
                }

                class Chest(Item treasure)
                {
                    private readonly Item _treasure = treasure;

                    public Item Take() => _treasure;
                }
                """,
                "What does this print?",
                ["True: the chest handed out the same ruby twice", "False: each Take makes a new ruby", "False: the second Take gives null", "Nothing: error, because the chest is readonly"],
                0,
                "Take returns the reference but never lets go of it, so both variables point at the one ruby. That's the duplication bug."),
            new PredictQuestion(
                """
                var purse = new Purse(10);
                var ayla = new Hero(purse);
                purse.Earn(90);
                Console.WriteLine(ayla.Gold);

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Earn(int amount) => Gold += amount;
                }

                class Hero(Purse purse)
                {
                    private readonly Purse _purse = purse;

                    public int Gold => _purse.Gold;
                }
                """,
                "What does this print?",
                ["100", "10", "90", "Nothing: error, because the purse belongs to Ayla"],
                0,
                "The top made the purse and still holds it, so it can change Ayla's gold behind her back. A hero that makes her own purse can't be cheated like that."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                var bram = new Hero();
                ayla.Receive(new Item("torch"));
                ayla.GiveTo(bram);
                Console.WriteLine($"{ayla.Holding} / {bram.Holding}");

                class Item(string name)
                {
                    public string Name { get; } = name;
                }

                class Hero
                {
                    private Item? _held;

                    public string Holding => _held?.Name ?? "nothing";

                    public void Receive(Item item) => _held = item;

                    public void GiveTo(Hero friend)
                    {
                        if (_held is null)
                        {
                            return;
                        }

                        friend.Receive(_held);
                        _held = null;
                    }
                }
                """,
                "What does this print?",
                ["nothing / torch", "torch / torch", "torch / nothing", "nothing / nothing"],
                0,
                "GiveTo passes the torch to Bram, then Ayla lets go. One torch, one owner: Bram."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Let go of the ring",
                Prompt = """
                    This chest hands out its ring but never lets go of it, so Ayla finds it twice. Fix Take so the chest lets go as it hands the ring over, and the program prints:

                    ```text
                    Ayla takes the silver ring.
                    Ayla finds the chest empty.
                    ```
                    """,
                StarterCode = """
                    var chest = new Chest(new Item("silver ring"));
                    var ayla = new Hero("Ayla");
                    ayla.Loot(chest);
                    ayla.Loot(chest);

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Chest(Item treasure)
                    {
                        private Item? _treasure = treasure;

                        public Item? Take()
                        {
                            return _treasure;
                        }
                    }

                    class Hero(string name)
                    {
                        private Item? _held;

                        public string Name { get; } = name;

                        public void Loot(Chest chest)
                        {
                            Item? found = chest.Take();
                            if (found is null)
                            {
                                Console.WriteLine($"{Name} finds the chest empty.");
                                return;
                            }

                            _held = found;
                            Console.WriteLine($"{Name} takes the {_held.Name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla takes the silver ring.\nAyla finds the chest empty.",
                MustContain = ["_treasure = null;"],
                Hint = "Keep the reference in a local variable first, then set _treasure to null, then return the local variable.",
                Solution = """
                    var chest = new Chest(new Item("silver ring"));
                    var ayla = new Hero("Ayla");
                    ayla.Loot(chest);
                    ayla.Loot(chest);

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Chest(Item treasure)
                    {
                        private Item? _treasure = treasure;

                        public Item? Take()
                        {
                            Item? taken = _treasure;
                            _treasure = null;
                            return taken;
                        }
                    }

                    class Hero(string name)
                    {
                        private Item? _held;

                        public string Name { get; } = name;

                        public void Loot(Chest chest)
                        {
                            Item? found = chest.Take();
                            if (found is null)
                            {
                                Console.WriteLine($"{Name} finds the chest empty.");
                                return;
                            }

                            _held = found;
                            Console.WriteLine($"{Name} takes the {_held.Name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A potion on the shelf",
                Prompt = """
                    Write a class `Potion` with a name and how much it heals. Write a class `Shelf` whose primary constructor takes one Potion, kept in a private `Potion?` field, and whose `public Potion? Take()` hands the potion over and lets go of it.

                    Put an ember tonic that heals 40 on a shelf. Then, in a loop that runs twice, take from the shelf and print what you got:

                    ```text
                    You take the ember tonic (heals 40).
                    The shelf is bare.
                    ```
                    """,
                ExpectedOutput = "You take the ember tonic (heals 40).\nThe shelf is bare.",
                MustContain = ["public Potion? Take()", "= null;", "shelf.Take()"],
                MustNotContain = ["(heals 40)"],
                Hint = "Take has three lines: keep the potion in a local variable, set the field to null, return the local. In the loop, check the answer with is null.",
                Solution = """
                    var shelf = new Shelf(new Potion("ember tonic", 40));
                    for (int i = 0; i < 2; i++)
                    {
                        Potion? potion = shelf.Take();
                        Console.WriteLine(potion is null ? "The shelf is bare." : $"You take the {potion.Name} (heals {potion.Heal}).");
                    }

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;
                    }

                    class Shelf(Potion potion)
                    {
                        private Potion? _potion = potion;

                        public Potion? Take()
                        {
                            Potion? taken = _potion;
                            _potion = null;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse of her own",
                Prompt = """
                    Write a class `Purse` with a starting gold, a `Gold` with a private set, `Earn`, and `bool Pay(int price)`. Write a class `Hero` whose primary constructor takes a name and a starting gold, and makes its own purse in `private readonly Purse _purse = new Purse(gold);`. Hero shares the gold only as an answer, `public int Gold => _purse.Gold;`, and has `Earn` and `Pay(int price, string item)` methods that print what happened.

                    Wren starts with 15 gold. She earns 20, pays 12 for a cloak, and you print her gold:

                    ```text
                    Wren starts with 15 gold.
                    Wren earns 20 gold.
                    Wren pays 12 gold for a cloak.
                    Wren has 23 gold.
                    ```
                    """,
                ExpectedOutput = "Wren starts with 15 gold.\nWren earns 20 gold.\nWren pays 12 gold for a cloak.\nWren has 23 gold.",
                MustContain = ["private readonly Purse _purse = new Purse(gold);", "public int Gold => _purse.Gold;"],
                MustNotContain = ["23 gold", "Purse Purse"],
                Hint = "Print the first line from the top, using wren.Gold. Earn and Pay each pass the job to _purse, then print.",
                Solution = """
                    var wren = new Hero("Wren", 15);
                    Console.WriteLine($"{wren.Name} starts with {wren.Gold} gold.");
                    wren.Earn(20);
                    wren.Pay(12, "a cloak");
                    Console.WriteLine($"{wren.Name} has {wren.Gold} gold.");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            Console.WriteLine($"{Name} earns {amount} gold.");
                        }

                        public void Pay(int price, string item)
                        {
                            if (_purse.Pay(price))
                            {
                                Console.WriteLine($"{Name} pays {price} gold for {item}.");
                            }
                            else
                            {
                                Console.WriteLine($"{Name} can't pay {price} gold for {item}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Not behind her back",
                Prompt = """
                    Ayla is handed a purse that the code at the top still holds, and the top uses it to give her 1000 gold she never earned. Change Hero so its primary constructor takes a starting gold, a number, instead of a Purse, and makes its own purse from it. Then the top can't reach the purse at all: make Ayla with 10 gold, and take out the purse variable and the cheating line. It should print:

                    ```text
                    Ayla has 10 gold.
                    ```
                    """,
                StarterCode = """
                    var purse = new Purse(10);
                    var ayla = new Hero("Ayla", purse);
                    purse.Earn(1000);
                    ayla.Show();

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Hero(string name, Purse purse)
                    {
                        private readonly Purse _purse = purse;

                        public string Name { get; } = name;

                        public void Show() => Console.WriteLine($"{Name} has {_purse.Gold} gold.");
                    }
                    """,
                ExpectedOutput = "Ayla has 10 gold.",
                MustContain = ["new Purse(gold)", "new Hero(\"Ayla\", 10)"],
                MustNotContain = ["Purse purse", "Earn(1000)"],
                Hint = "Hero(string name, int gold), with private readonly Purse _purse = new Purse(gold);. Only the hero holds the purse now.",
                Solution = """
                    var ayla = new Hero("Ayla", 10);
                    ayla.Show();

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);
                    }

                    class Hero(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);

                        public string Name { get; } = name;

                        public void Show() => Console.WriteLine($"{Name} has {_purse.Gold} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the chest and the hero",
                Prompt = """
                    Without looking back, write an `Item` with a name, a `Chest` that owns one item and hands it over with `public Item? Take()`, letting go as it does, and a `Hero` with a `Loot(Chest chest)` method and a `Holding` answer that says what the hero holds, or `nothing`.

                    Put a golden key in a chest. Bram loots it twice, and then you print what he holds:

                    ```text
                    Bram takes the golden key.
                    Bram finds the chest empty.
                    Bram holds: golden key
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Bram takes the golden key.\nBram finds the chest empty.\nBram holds: golden key",
                MustContain = ["public Item? Take()", "= null;", "chest.Take()"],
                MustNotContain = ["holds: golden key"],
                Hint = "The chest's field is a private Item?. Holding can be => _held?.Name ?? \"nothing\";.",
                Solution = """
                    var chest = new Chest(new Item("golden key"));
                    var bram = new Hero("Bram");
                    bram.Loot(chest);
                    bram.Loot(chest);
                    Console.WriteLine($"{bram.Name} holds: {bram.Holding}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Chest(Item treasure)
                    {
                        private Item? _treasure = treasure;

                        public Item? Take()
                        {
                            Item? taken = _treasure;
                            _treasure = null;
                            return taken;
                        }
                    }

                    class Hero(string name)
                    {
                        private Item? _held;

                        public string Name { get; } = name;
                        public string Holding => _held?.Name ?? "nothing";

                        public void Loot(Chest chest)
                        {
                            Item? found = chest.Take();
                            if (found is null)
                            {
                                Console.WriteLine($"{Name} finds the chest empty.");
                                return;
                            }

                            _held = found;
                            Console.WriteLine($"{Name} takes the {found.Name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Pass the torch",
                Prompt = """
                    Write an `Item` with a name, and a `Hero` with a name, a private `Item?` it holds, a `Holding` answer, `Receive(Item item)`, and `GiveTo(Hero friend)`, which hands the held item to the friend and lets go of it, or prints that there's nothing to give.

                    Ayla starts with a torch. She gives it to Bram, Bram gives it to Wren, and Ayla tries to give again. Then print what each holds:

                    ```text
                    Ayla gives Bram the torch.
                    Bram gives Wren the torch.
                    Ayla has nothing to give.
                    Ayla: nothing | Bram: nothing | Wren: torch
                    ```
                    """,
                ExpectedOutput = "Ayla gives Bram the torch.\nBram gives Wren the torch.\nAyla has nothing to give.\nAyla: nothing | Bram: nothing | Wren: torch",
                MustContain = ["public void GiveTo(Hero friend)", "_held = null;", "friend.Receive("],
                MustNotContain = ["Wren: torch", "gives Bram the torch"],
                Hint = "GiveTo starts with a guard clause for an empty hand. Then keep the item in a local variable, set _held to null, and pass the local to friend.Receive.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    var wren = new Hero("Wren");
                    ayla.Receive(new Item("torch"));

                    ayla.GiveTo(bram);
                    bram.GiveTo(wren);
                    ayla.GiveTo(bram);
                    Console.WriteLine($"Ayla: {ayla.Holding} | Bram: {bram.Holding} | Wren: {wren.Holding}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Hero(string name)
                    {
                        private Item? _held;

                        public string Name { get; } = name;
                        public string Holding => _held?.Name ?? "nothing";

                        public void Receive(Item item) => _held = item;

                        public void GiveTo(Hero friend)
                        {
                            if (_held is null)
                            {
                                Console.WriteLine($"{Name} has nothing to give.");
                                return;
                            }

                            Item gift = _held;
                            _held = null;
                            friend.Receive(gift);
                            Console.WriteLine($"{Name} gives {friend.Name} the {gift.Name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The stable",
                Prompt = """
                    A stable owns one horse, and lends it out. Write a class `Horse` with a name. Write a class `Hero` with a name, a private `Horse?` it rides, `TakeHorse(Horse horse)`, and `public Horse? HandBackHorse()`, which hands the horse back and lets go of it.

                    Write a class `Stable` whose primary constructor takes a Horse, kept in `private Horse? _horse`. `Hire(Hero rider)` hands the horse to the rider and lets go, or says none is left. `TakeBack(Hero rider)` asks the rider for the horse and keeps it again.

                    The stable has Thistle. Ayla hires, Bram tries to hire, Ayla brings Thistle back, and Bram hires:

                    ```text
                    Ayla rides out on Thistle.
                    No horses left for Bram.
                    Ayla returns Thistle to the stable.
                    Bram rides out on Thistle.
                    ```
                    """,
                ExpectedOutput = "Ayla rides out on Thistle.\nNo horses left for Bram.\nAyla returns Thistle to the stable.\nBram rides out on Thistle.",
                MustContain = ["private Horse? _horse", "public Horse? HandBackHorse()", "rider.HandBackHorse()"],
                MustNotContain = ["rides out on Thistle", "returns Thistle"],
                Hint = "Hire is a guard clause for an empty stable, then rider.TakeHorse(_horse), then _horse = null. TakeBack does the reverse, with rider.HandBackHorse().",
                Solution = """
                    var stable = new Stable(new Horse("Thistle"));
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");

                    stable.Hire(ayla);
                    stable.Hire(bram);
                    stable.TakeBack(ayla);
                    stable.Hire(bram);

                    class Horse(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Hero(string name)
                    {
                        private Horse? _horse;

                        public string Name { get; } = name;

                        public void TakeHorse(Horse horse) => _horse = horse;

                        public Horse? HandBackHorse()
                        {
                            Horse? horse = _horse;
                            _horse = null;
                            return horse;
                        }
                    }

                    class Stable(Horse horse)
                    {
                        private Horse? _horse = horse;

                        public void Hire(Hero rider)
                        {
                            if (_horse is null)
                            {
                                Console.WriteLine($"No horses left for {rider.Name}.");
                                return;
                            }

                            rider.TakeHorse(_horse);
                            Console.WriteLine($"{rider.Name} rides out on {_horse.Name}.");
                            _horse = null;
                        }

                        public void TakeBack(Hero rider)
                        {
                            Horse? returned = rider.HandBackHorse();
                            if (returned is null)
                            {
                                Console.WriteLine($"{rider.Name} has no horse to return.");
                                return;
                            }

                            _horse = returned;
                            Console.WriteLine($"{rider.Name} returns {returned.Name} to the stable.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Selling to the merchant",
                Prompt = """
                    A hero sells what she holds to a merchant. Each of them owns their own things, and only changes their own.

                    - `Item` has a name and a value.
                    - `Purse` has a starting gold, `Gold`, `Earn` and `bool Pay(int price)`.
                    - `Hero` has a name and makes her own purse from a starting gold. She holds one `Item?`, and has `Receive(Item item)`, `public Item? HandOver()`, which hands it over and lets go, `Earn(int amount)`, and the answers `Gold` and `Holding`.
                    - `Merchant` has a name, makes her own purse from a starting gold, keeps what she buys on a shelf (an `Item?`), and has the answers `Gold` and `Shelf`. Her `BuyFrom(Hero seller)` asks the seller to hand over their item and offers half its value. If she can't pay, she hands the item back.

                    Ayla has no gold and holds a wolf pelt worth 10. Mara the merchant has 20 gold. Mara buys from Ayla twice. Then Ayla receives a silver ring worth 60, and Mara tries to buy that:

                    ```text
                    Mara buys Ayla's wolf pelt for 5 gold.
                    Ayla has nothing to sell.
                    Mara can't afford the silver ring. Ayla keeps it.
                    Ayla: 5 gold, holding silver ring
                    Mara: 15 gold, shelf: wolf pelt
                    ```
                    """,
                ExpectedOutput = "Mara buys Ayla's wolf pelt for 5 gold.\nAyla has nothing to sell.\nMara can't afford the silver ring. Ayla keeps it.\nAyla: 5 gold, holding silver ring\nMara: 15 gold, shelf: wolf pelt",
                MustContain = ["public Item? HandOver()", "seller.HandOver()", "seller.Receive(item);"],
                MustNotContain = ["5 gold", "15 gold", "Mara buys Ayla"],
                Hint = "BuyFrom: take the item with seller.HandOver(), and stop if it's null. Work out the price, value / 2. If _purse.Pay(price) fails, give the item back with seller.Receive and stop. Otherwise pay the seller and put the item on the shelf.",
                Solution = """
                    var ayla = new Hero("Ayla", 0);
                    var mara = new Merchant("Mara", 20);

                    ayla.Receive(new Item("wolf pelt", 10));
                    mara.BuyFrom(ayla);
                    mara.BuyFrom(ayla);
                    ayla.Receive(new Item("silver ring", 60));
                    mara.BuyFrom(ayla);

                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, holding {ayla.Holding}");
                    Console.WriteLine($"{mara.Name}: {mara.Gold} gold, shelf: {mara.Shelf}");

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private Item? _held;

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;
                        public string Holding => _held?.Name ?? "nothing";

                        public void Receive(Item item) => _held = item;

                        public void Earn(int amount) => _purse.Earn(amount);

                        public Item? HandOver()
                        {
                            Item? item = _held;
                            _held = null;
                            return item;
                        }
                    }

                    class Merchant(string name, int gold)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private Item? _shelf;

                        public string Name { get; } = name;
                        public int Gold => _purse.Gold;
                        public string Shelf => _shelf?.Name ?? "empty";

                        public void BuyFrom(Hero seller)
                        {
                            Item? item = seller.HandOver();
                            if (item is null)
                            {
                                Console.WriteLine($"{seller.Name} has nothing to sell.");
                                return;
                            }

                            int price = item.Value / 2;
                            if (!_purse.Pay(price))
                            {
                                seller.Receive(item);
                                Console.WriteLine($"{Name} can't afford the {item.Name}. {seller.Name} keeps it.");
                                return;
                            }

                            seller.Earn(price);
                            _shelf = item;
                            Console.WriteLine($"{Name} buys {seller.Name}'s {item.Name} for {price} gold.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.5.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0191**, A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer). The chest has to be able to let go of its treasure. Fix it so the program prints:

                    ```text
                    You take the amber idol.
                    The chest is empty.
                    ```
                    """,
                BrokenCode = """
                    var chest = new Chest(new Item("amber idol"));
                    for (int i = 0; i < 2; i++)
                    {
                        Item? found = chest.Take();
                        Console.WriteLine(found is null ? "The chest is empty." : $"You take the {found.Name}.");
                    }

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Chest(Item treasure)
                    {
                        private readonly Item? _treasure = treasure;

                        public Item? Take()
                        {
                            Item? taken = _treasure;
                            _treasure = null;
                            return taken;
                        }
                    }
                    """,
                ExpectedOutput = "You take the amber idol.\nThe chest is empty.",
                Hint = "readonly means the field can never point anywhere else after the chest is made. Does this field need to change?",
                Solution = """
                    var chest = new Chest(new Item("amber idol"));
                    for (int i = 0; i < 2; i++)
                    {
                        Item? found = chest.Take();
                        Console.WriteLine(found is null ? "The chest is empty." : $"You take the {found.Name}.");
                    }

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Chest(Item treasure)
                    {
                        private Item? _treasure = treasure;

                        public Item? Take()
                        {
                            Item? taken = _treasure;
                            _treasure = null;
                            return taken;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean for one object to own another?",
                null,
                ["It's in charge of it: it makes it, changes it and decides when it's no longer needed", "It's made from it, so it has all of its members", "It holds a copy of it", "It's the only class allowed to use its type"],
                0,
                "The owner is the one place where the object is made and changed. Everything else asks the owner."),
            new QuizQuestion(
                "A chest's Take returns its treasure but never sets its field to null. What goes wrong?",
                null,
                ["The same item can be taken again and again: it ends up in two places", "The item is lost", "It's error CS0191", "Nothing: returning the item already moves it"],
                0,
                "Returning a reference copies it; the chest still points at the item. Letting go is a separate step, and the owner has to do it."),
            new QuizQuestion(
                "A hero owns a private purse. Which is the better public member?",
                null,
                ["public int Gold => _purse.Gold;", "public Purse Purse => _purse;", "public Purse Purse { get; set; }", "public static Purse Purse = new Purse();"],
                0,
                "An answer lets everyone read the gold. Handing out the purse lets anyone spend it without the hero knowing."),
            new QuizQuestion(
                "The code at the top makes a battle log and passes it to two hunters. Who owns the log?",
                null,
                ["The code that made it; the hunters only use it", "The first hunter it was given to", "Both hunters equally", "Nobody, so .NET frees it at once"],
                0,
                "A dependency is shared on purpose. Whoever made it decides what happens to it; the hunters just write in it."),
            new QuizQuestion(
                "A chest keeps its treasure in private readonly Item? _treasure. Why is this line in its Take method error CS0191?",
                "_treasure = null;",
                ["A readonly field can't be given a new value after the object is made", "null can't go into an Item?", "Take must return before it changes anything", "_treasure is private"],
                0,
                "A field whose object can leave must be able to change, so it can't be readonly."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.5.c1", "What is ownership?", "Which object is in charge of another: it makes it, changes it and decides when it's no longer needed."),
            new RecapCard("2.7.5.c2", "How does an owner hand an object over?", "It passes the reference on and drops its own, by setting its field to null, in the same method."),
            new RecapCard("2.7.5.c3", "Why should a class make its own parts?", "Then nothing else refers to them, so nothing else can change them behind its back."),
            new RecapCard("2.7.5.c4", "What should a class give out instead of a part that can change?", "An answer, such as public int Gold => _purse.Gold;, so others can read but only the owner can change."),
        ],
    };

    private static LessonContent CopyingOrSharing() => new()
    {
        LessonId = "2.7.6",
        Concept = """
            `var b = a;` never copies an object. It copies the reference, so a and b share one object (lesson 2.5.2). Sharing is often exactly right: the party's leader and Ayla are one person, so a wound to one is a wound to the other. But sometimes you need two separate objects that start the same and then go their own ways.

            **Why you'd want it.** A shop sells iron swords. Its iron sword is a pattern, and every buyer should walk away with a sword of their own: if Ayla sharpens hers, Bram's shouldn't get sharper, and nor should the shop's. Before a practice duel, you might copy a hero, so the real one isn't hurt. Both need a copy, not a share.

            Think of a recipe card. Lend someone your card, and any note they scribble on it is on your card too. Copy it out for them, and they can scribble all they like.

            **Copying a weapon:**

            ```
            var pattern = new Weapon("iron sword", 10);
            var mine = pattern.Copy();
            mine.Sharpen();

            Console.WriteLine($"Mine: {mine.Damage}");
            Console.WriteLine($"The shop's: {pattern.Damage}");

            class Weapon(string name, int damage)
            {
                public string Name { get; } = name;
                public int Damage { get; private set; } = damage;

                public void Sharpen() => Damage += 2;

                public Weapon Copy() => new Weapon(Name, Damage);
            }
            ```

            ```text
            Mine: 12
            The shop's: 10
            ```

            **Piece by piece:**

            - `public Weapon Copy()` is an ordinary method that returns a Weapon.
            - `new Weapon(Name, Damage)` makes a brand new weapon from this one's values. new is the only way to get a separate object; Copy puts it in one place, so nobody forgets a value.
            - `mine` points at the new weapon, so sharpening it leaves the pattern alone.
            - Copy is written inside Weapon, so it can read, and set, even the private parts of the new object (lesson 2.5.3). Code outside the class couldn't copy a value it can't see.

            **Objects with parts: shallow or deep.** When an object holds other objects, copying its values copies the references to its parts, so the copy and the original share the parts. That's a **shallow copy**, the same idea as for the arrays of lesson 1.15.5. A **deep copy** copies the parts too, each with its own Copy:

            ```
            class Hero(string name, Weapon weapon)
            {
                public string Name { get; } = name;
                public Weapon Weapon { get; } = weapon;

                public Hero ShallowCopy() => new Hero(Name, Weapon);

                public Hero Copy() => new Hero(Name, Weapon.Copy());
            }
            ```

            Sharpen Ayla's weapon, and a shallow copy of Ayla gets sharper too, because it holds the same Emberbrand. A deep copy holds an Emberbrand of its own, so it doesn't. The second example below shows it happening.

            **Share or copy?** Ask whether a change through one should show through the other:

            - Yes: share. The party's leader, the target of an attack, a dependency such as the battle log.
            - No: copy. An item bought from a pattern, a monster made from the bestiary's wolf, a hero before a practice duel.

            **What can't change can always be shared.** A string is immutable (lesson 1.9.6), and so is an object whose properties are all `{ get; }` and hold numbers, text or other things that can't change. Nobody can change it, so nobody can be surprised, and a copy would only waste memory. That's why Hero.Copy shares the Name string but copies the weapon, which can be sharpened.

            **The rules:**

            1. `=` shares an object; only new makes a separate one.
            2. Give a class that needs copying a Copy method, which makes a new object from its values.
            3. A shallow copy shares the parts; a deep copy copies them too, with their own Copy methods.
            4. Copy what can change, and share what can't.
            5. Copy every value that matters, private ones included.

            **Common mistakes:**

            - A backup made with `=`: `var backup = ayla;` is the same hero, so it takes every hit she does.
            - A Copy that forgets a value. A hero on 40 of 100 health, copied with only `new Hero(Name, MaxHealth)`, is copied at full health. It compiles; the copy is just wrong.
            - A Copy that shares a part that can change: a shallow copy by accident.
            - Forgetting the brackets: `new Hero(Name, Weapon.Copy)` is **CS1503**, Argument 2: cannot convert from 'method group' to 'Weapon'. A method needs `()` to run.
            """,
        UnderTheHood = """
            C# has no single built-in way to make a deep copy of your objects, because only you know which parts should be copied and which shared. A Copy method written by hand is the clearest way, and it's what most game code does.

            A deep copy goes all the way down. If a hero holds a bag that holds potions, a deep copy of the hero copies the bag, and the bag's Copy copies each potion. Each class copies its own fields and asks its parts to copy themselves, so no class needs to know how another is built.

            Deep copies cost memory and time, because every object in them is made again. That's another reason to share what can't change. A big RPG has thousands of item patterns, and an item in your bag only needs its own object if something about it can change, such as how sharp or how worn it is.

            Records, in unit 2.12, can make a copy for you, with one property or more changed on the way. That copy is shallow, so the same question about parts still applies.

            You'll also meet constructors that take an object of their own class, such as `public Weapon(Weapon other)`, and copy from it. They do the same job as a Copy method.
            """,
        Examples =
        [
            new WorkedExample(
                "A sword of your own",
                """
                var pattern = new Weapon("iron sword", 10);
                var aylas = pattern.Copy();
                var brams = pattern.Copy();

                aylas.Sharpen();
                aylas.Sharpen();
                brams.Sharpen();

                Console.WriteLine($"Ayla's: {aylas.Damage}, Bram's: {brams.Damage}, the shop's: {pattern.Damage}");

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; private set; } = damage;

                    public void Sharpen() => Damage += 2;

                    public Weapon Copy() => new Weapon(Name, Damage);
                }
                """,
                """
                This prints `Ayla's: 14, Bram's: 12, the shop's: 10`.

                Each call to Copy runs new, so there are three swords: the pattern and two copies. Each is sharpened on its own, and the pattern is never touched, so the next buyer gets a sword at 10 too.

                Copy reads the pattern's values at the moment it's called. If the shop sharpened its pattern first, every copy made afterwards would start sharper.

                **Try this:** change `var brams = pattern.Copy();` to `var brams = aylas;`. Now Bram shares Ayla's sword, and every sharpening counts for both.
                """),
            new WorkedExample(
                "Shallow and deep",
                """
                var ayla = new Hero("Ayla", new Weapon("Emberbrand", 14));
                var shallow = ayla.ShallowCopy();
                var deep = ayla.Copy();

                ayla.Weapon.Sharpen();
                Console.WriteLine($"Ayla: {ayla.Weapon.Damage}");
                Console.WriteLine($"Shallow copy: {shallow.Weapon.Damage}");
                Console.WriteLine($"Deep copy: {deep.Weapon.Damage}");
                Console.WriteLine($"Same weapon? {shallow.Weapon == ayla.Weapon}, {deep.Weapon == ayla.Weapon}");

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; private set; } = damage;

                    public void Sharpen() => Damage += 2;

                    public Weapon Copy() => new Weapon(Name, Damage);
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Weapon { get; } = weapon;

                    public Hero ShallowCopy() => new Hero(Name, Weapon);

                    public Hero Copy() => new Hero(Name, Weapon.Copy());
                }
                """,
                """
                This prints:

                ```text
                Ayla: 16
                Shallow copy: 16
                Deep copy: 14
                Same weapon? True, False
                ```

                Both copies are new heroes. The shallow one was handed Ayla's own weapon, so sharpening it shows through both. The deep one was handed `Weapon.Copy()`, a weapon of its own, which stays at 14.

                The last line checks with `==`, which asks whether two references point at the same object (lesson 2.5.1). It proves the shallow copy shares the weapon and the deep copy doesn't.

                **Try this:** sharpen `deep.Weapon` instead. Only the deep copy changes, because nothing else refers to its weapon.
                """),
            new WorkedExample(
                "A practice duel",
                """
                var ayla = new Hero("Ayla", 100);
                ayla.TakeDamage(30);

                var sparring = ayla.Copy();
                sparring.TakeDamage(50);

                Console.WriteLine($"After the practice duel: {sparring.Health}/{sparring.MaxHealth}");
                Console.WriteLine($"The real Ayla: {ayla.Health}/{ayla.MaxHealth}");

                class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                    public Hero Copy()
                    {
                        var copy = new Hero(Name, MaxHealth);
                        copy.Health = Health;
                        return copy;
                    }
                }
                """,
                """
                This prints:

                ```text
                After the practice duel: 20/100
                The real Ayla: 70/100
                ```

                Ayla has 70 health when she's copied. The constructor would give a new hero full health, so Copy sets the copy's Health afterwards. Health has a private set, but Copy is inside Hero, so it can set it on the copy. Code outside the class couldn't.

                The practice duel hurts only the copy. When it's over, the real Ayla still has 70.

                **Try this:** take out the line `copy.Health = Health;`. The copy starts at 100 instead of 70 and ends on 50: a Copy that forgot a value.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Hero(100);
                var backup = ayla;
                ayla.TakeDamage(30);
                Console.WriteLine(backup.Health);

                class Hero(int health)
                {
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health -= amount;
                }
                """,
                "What does this print?",
                ["70", "100", "30", "Nothing: backup is a copy, so this is an error"],
                0,
                "backup = ayla copies the reference, not the hero. There's one hero, and she took 30 damage."),
            new PredictQuestion(
                """
                var pattern = new Weapon(10);
                var mine = pattern.Copy();
                pattern.Sharpen();
                Console.WriteLine($"{mine.Damage} {pattern.Damage}");

                class Weapon(int damage)
                {
                    public int Damage { get; private set; } = damage;

                    public void Sharpen() => Damage += 2;

                    public Weapon Copy() => new Weapon(Damage);
                }
                """,
                "What does this print?",
                ["10 12", "12 12", "10 10", "12 10"],
                0,
                "Copy made a separate weapon at 10. Sharpening the pattern afterwards changes only the pattern."),
            new PredictQuestion(
                """
                var ayla = new Hero(new Weapon(14));
                var twin = ayla.Copy();
                twin.Weapon.Sharpen();
                Console.WriteLine(ayla.Weapon.Damage);

                class Weapon(int damage)
                {
                    public int Damage { get; private set; } = damage;

                    public void Sharpen() => Damage += 2;
                }

                class Hero(Weapon weapon)
                {
                    public Weapon Weapon { get; } = weapon;

                    public Hero Copy() => new Hero(Weapon);
                }
                """,
                "What does this print?",
                ["16", "14", "2", "Nothing: twin has no weapon"],
                0,
                "This Copy is shallow: the twin is handed Ayla's own weapon. Sharpening it through the twin sharpens Ayla's too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A flask of your own",
                Prompt = """
                    `mine` is meant to be your own flask, filled from the shop's, but it's the shop's flask itself, so your sips empty it. Give Potion a `public Potion Copy()` method, and use it to make `mine`:

                    ```text
                    Sips left in mine: 1
                    Sips left in the shop's: 3
                    ```
                    """,
                StarterCode = """
                    var shops = new Potion("ember tonic", 3);
                    var mine = shops;
                    mine.Sip();
                    mine.Sip();

                    Console.WriteLine($"Sips left in mine: {mine.Sips}");
                    Console.WriteLine($"Sips left in the shop's: {shops.Sips}");

                    class Potion(string name, int sips)
                    {
                        public string Name { get; } = name;
                        public int Sips { get; private set; } = sips;

                        public void Sip() => Sips = Math.Max(Sips - 1, 0);
                    }
                    """,
                ExpectedOutput = "Sips left in mine: 1\nSips left in the shop's: 3",
                MustContain = ["public Potion Copy()", "shops.Copy()"],
                Hint = "Copy is one line: => new Potion(Name, Sips);. Then var mine = shops.Copy();.",
                Solution = """
                    var shops = new Potion("ember tonic", 3);
                    var mine = shops.Copy();
                    mine.Sip();
                    mine.Sip();

                    Console.WriteLine($"Sips left in mine: {mine.Sips}");
                    Console.WriteLine($"Sips left in the shop's: {shops.Sips}");

                    class Potion(string name, int sips)
                    {
                        public string Name { get; } = name;
                        public int Sips { get; private set; } = sips;

                        public void Sip() => Sips = Math.Max(Sips - 1, 0);

                        public Potion Copy() => new Potion(Name, Sips);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Swords from a pattern",
                Prompt = """
                    Write a class `Weapon` with a name, a damage with a private set, `Sharpen()`, which adds 2 to the damage, and `Copy()`. Make a pattern iron sword with 10 damage, called `pattern`. Copy it for Ayla and for Cole. Sharpen Ayla's three times and Cole's once, then print all three:

                    ```text
                    Ayla's sword: 16
                    Cole's sword: 12
                    The pattern: 10
                    ```
                    """,
                ExpectedOutput = "Ayla's sword: 16\nCole's sword: 12\nThe pattern: 10",
                MustContain = ["public Weapon Copy()", "pattern.Copy()"],
                MustNotContain = ["16", "12"],
                Hint = "Copy is => new Weapon(Name, Damage);. Make each hero's sword with pattern.Copy(), then sharpen it.",
                Solution = """
                    var pattern = new Weapon("iron sword", 10);
                    var aylas = pattern.Copy();
                    var coles = pattern.Copy();

                    aylas.Sharpen();
                    aylas.Sharpen();
                    aylas.Sharpen();
                    coles.Sharpen();

                    Console.WriteLine($"Ayla's sword: {aylas.Damage}");
                    Console.WriteLine($"Cole's sword: {coles.Damage}");
                    Console.WriteLine($"The pattern: {pattern.Damage}");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; private set; } = damage;

                        public void Sharpen() => Damage += 2;

                        public Weapon Copy() => new Weapon(Name, Damage);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A backup before the trap",
                Prompt = """
                    Write a class `Hero` with a name, a maximum health, a `Health` with a private set that starts at the maximum, `TakeDamage` (never below 0), and a `Copy()` that copies the health too, not just the maximum.

                    Bram has 140 health. He takes 40 damage, and you make a backup with Copy. Then a trap hits him for 90. Print both, then load the backup by pointing `bram` at it, and print him again:

                    ```text
                    Bram: 10/140
                    Backup: 100/140
                    Loaded: 100/140
                    ```
                    """,
                ExpectedOutput = "Bram: 10/140\nBackup: 100/140\nLoaded: 100/140",
                MustContain = ["public Hero Copy()", "bram.Copy()", "bram = backup;"],
                MustNotContain = ["var backup = bram;", "100/140", "10/140"],
                Hint = "Inside Copy, make the new hero with new Hero(Name, MaxHealth), then set its Health to this hero's Health before returning it.",
                Solution = """
                    var bram = new Hero("Bram", 140);
                    bram.TakeDamage(40);
                    var backup = bram.Copy();
                    bram.TakeDamage(90);

                    Console.WriteLine($"Bram: {bram.Health}/{bram.MaxHealth}");
                    Console.WriteLine($"Backup: {backup.Health}/{backup.MaxHealth}");
                    bram = backup;
                    Console.WriteLine($"Loaded: {bram.Health}/{bram.MaxHealth}");

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public Hero Copy()
                        {
                            var copy = new Hero(Name, MaxHealth);
                            copy.Health = Health;
                            return copy;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Make it deep",
                Prompt = """
                    Hero's Copy is shallow: the copy shares Ayla's blade, so sharpening hers sharpens the copy's too. Change Hero's Copy so it makes a deep copy, and the program prints:

                    ```text
                    Ayla's blade: 16
                    The copy's blade: 14
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", new Weapon("Emberbrand", 14));
                    var copy = ayla.Copy();
                    ayla.Weapon.Sharpen();

                    Console.WriteLine($"Ayla's blade: {ayla.Weapon.Damage}");
                    Console.WriteLine($"The copy's blade: {copy.Weapon.Damage}");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; private set; } = damage;

                        public void Sharpen() => Damage += 2;

                        public Weapon Copy() => new Weapon(Name, Damage);
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; } = weapon;

                        public Hero Copy() => new Hero(Name, Weapon);
                    }
                    """,
                ExpectedOutput = "Ayla's blade: 16\nThe copy's blade: 14",
                MustContain = ["Weapon.Copy()"],
                Hint = "Weapon already knows how to copy itself. Hand the new hero a copy of the weapon instead of the weapon itself.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Emberbrand", 14));
                    var copy = ayla.Copy();
                    ayla.Weapon.Sharpen();

                    Console.WriteLine($"Ayla's blade: {ayla.Weapon.Damage}");
                    Console.WriteLine($"The copy's blade: {copy.Weapon.Damage}");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; private set; } = damage;

                        public void Sharpen() => Damage += 2;

                        public Weapon Copy() => new Weapon(Name, Damage);
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; } = weapon;

                        public Hero Copy() => new Hero(Name, Weapon.Copy());
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: shallow and deep",
                Prompt = """
                    Without looking back, write a `Weapon` with a name, a damage with a private set, `Sharpen()` (+2) and `Copy()`. Write a `Hero` with a name and a read-only `Weapon`, a `ShallowCopy()` that shares the weapon, and a `Copy()` that copies it.

                    Make Cole with an Ashwood bow (9 damage). Make a shallow copy and a deep copy of him, then sharpen Cole's own bow twice, and print all three bows' damage:

                    ```text
                    Cole: 13
                    Shallow copy: 13
                    Deep copy: 9
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Cole: 13\nShallow copy: 13\nDeep copy: 9",
                MustContain = ["public Hero ShallowCopy()", "public Hero Copy()", "Weapon.Copy()"],
                MustNotContain = ["13", "Deep copy: 9"],
                Hint = "ShallowCopy is => new Hero(Name, Weapon); and Copy is => new Hero(Name, Weapon.Copy());. Make both copies before you sharpen.",
                Solution = """
                    var cole = new Hero("Cole", new Weapon("Ashwood bow", 9));
                    var shallow = cole.ShallowCopy();
                    var deep = cole.Copy();

                    cole.Weapon.Sharpen();
                    cole.Weapon.Sharpen();

                    Console.WriteLine($"Cole: {cole.Weapon.Damage}");
                    Console.WriteLine($"Shallow copy: {shallow.Weapon.Damage}");
                    Console.WriteLine($"Deep copy: {deep.Weapon.Damage}");

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; private set; } = damage;

                        public void Sharpen() => Damage += 2;

                        public Weapon Copy() => new Weapon(Name, Damage);
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Weapon { get; } = weapon;

                        public Hero ShallowCopy() => new Hero(Name, Weapon);

                        public Hero Copy() => new Hero(Name, Weapon.Copy());
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A fresh pack from the template",
                Prompt = """
                    Write a class `Wolf` with a name, a health with a private set, `TakeDamage` (never below 0) and `Copy()`. Among your statements, write `Wolf[] Spawn(Wolf[] template)`, which returns a new array holding a copy of each wolf in the template: a deep copy, not `[.. template]`.

                    The template is Grey (30) and Ash (25). Spawn a pack from it, hit each wolf in the pack for 20, and print the pack and then the template:

                    ```text
                    Spawned Grey: 10
                    Spawned Ash: 5
                    Template Grey: 30
                    Template Ash: 25
                    ```
                    """,
                ExpectedOutput = "Spawned Grey: 10\nSpawned Ash: 5\nTemplate Grey: 30\nTemplate Ash: 25",
                MustContain = ["public Wolf Copy()", "Wolf[] Spawn(Wolf[] template)", ".Copy();"],
                MustNotContain = ["[.. template]", "Grey: 10", "Grey: 30"],
                Hint = "Spawn makes new Wolf[template.Length], then a for loop sets each element to template[i].Copy().",
                Solution = """
                    Wolf[] patterns = [new Wolf("Grey", 30), new Wolf("Ash", 25)];
                    Wolf[] pack = Spawn(patterns);

                    foreach (var wolf in pack)
                    {
                        wolf.TakeDamage(20);
                    }

                    foreach (var wolf in pack)
                    {
                        Console.WriteLine($"Spawned {wolf.Name}: {wolf.Health}");
                    }

                    foreach (var wolf in patterns)
                    {
                        Console.WriteLine($"Template {wolf.Name}: {wolf.Health}");
                    }

                    Wolf[] Spawn(Wolf[] template)
                    {
                        var wolves = new Wolf[template.Length];
                        for (int i = 0; i < template.Length; i++)
                        {
                            wolves[i] = template[i].Copy();
                        }

                        return wolves;
                    }

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public Wolf Copy() => new Wolf(Name, Health);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Copy the whole bag",
                Prompt = """
                    Write a class `Item` with a name, a `Durability` with a private set, `Use()`, which takes 1 off it (never below 0), and `Copy()`. Write a class `Bag` with a private `Item?[]` of 3 slots and these methods:

                    - `Add(Item item)` puts the item in the first empty slot.
                    - `UseAll()` uses every item in the bag once.
                    - `Describe()` returns the slots as text, as below.
                    - `Copy()` returns a new Bag holding a copy of each item, with empty slots left empty.

                    Put a rope (3) and a lantern (5) in a bag, copy the bag, then use everything in the first bag once. Print both:

                    ```text
                    Bag: rope (2), lantern (4), (empty)
                    Copy: rope (3), lantern (5), (empty)
                    ```
                    """,
                ExpectedOutput = "Bag: rope (2), lantern (4), (empty)\nCopy: rope (3), lantern (5), (empty)",
                MustContain = ["public Bag Copy()", "public Item Copy()", "Item?[]"],
                MustNotContain = ["rope (3)", "[.. _slots]"],
                Hint = "Bag.Copy makes a new Bag, then sets each of its slots to _slots[i]?.Copy(). A method inside Bag can reach another Bag's private array.",
                Solution = """
                    var bag = new Bag();
                    bag.Add(new Item("rope", 3));
                    bag.Add(new Item("lantern", 5));
                    var copy = bag.Copy();
                    bag.UseAll();

                    Console.WriteLine($"Bag: {bag.Describe()}");
                    Console.WriteLine($"Copy: {copy.Describe()}");

                    class Item(string name, int durability)
                    {
                        public string Name { get; } = name;
                        public int Durability { get; private set; } = durability;

                        public void Use() => Durability = Math.Max(Durability - 1, 0);

                        public Item Copy() => new Item(Name, Durability);
                    }

                    class Bag
                    {
                        private readonly Item?[] _slots = new Item?[3];

                        public void Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return;
                                }
                            }
                        }

                        public void UseAll()
                        {
                            foreach (var item in _slots)
                            {
                                item?.Use();
                            }
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                parts[i] = item is null ? "(empty)" : $"{item.Name} ({item.Durability})";
                            }

                            return string.Join(", ", parts);
                        }

                        public Bag Copy()
                        {
                            var copy = new Bag();
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                copy._slots[i] = _slots[i]?.Copy();
                            }

                            return copy;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary",
                Prompt = """
                    A bestiary keeps one pattern for each kind of foe, and every foe in the world is a copy of one.

                    - `Foe` has a kind, a name, a health with a private set, `TakeDamage` (never below 0), and `CopyAs(string newName)`, which returns a copy with a new name.
                    - `Bestiary` keeps a private `Foe[]` of patterns: a wolf with 30 health and a boar with 45. `Spawn(string kind, string name)` finds the pattern of that kind and returns a copy with the given name, printing that it appears, or prints that there's no such kind and returns null. `HealthOf(string kind)` returns a pattern's health.

                    Spawn Grey and Ash (wolves), Tusk (a boar) and Smoke (a dragon). Strike Grey for 25, Ash for 12 and Tusk for 25, skipping any foe that's null, then show that the patterns are untouched:

                    ```text
                    Grey the wolf appears with 30 health.
                    Ash the wolf appears with 30 health.
                    Tusk the boar appears with 45 health.
                    The bestiary has no dragon.
                    Grey takes 25: 5 left.
                    Ash takes 12: 18 left.
                    Tusk takes 25: 20 left.
                    The bestiary's wolf still has 30 health; its boar has 45.
                    ```
                    """,
                ExpectedOutput = "Grey the wolf appears with 30 health.\nAsh the wolf appears with 30 health.\nTusk the boar appears with 45 health.\nThe bestiary has no dragon.\nGrey takes 25: 5 left.\nAsh takes 12: 18 left.\nTusk takes 25: 20 left.\nThe bestiary's wolf still has 30 health; its boar has 45.",
                MustContain = ["public Foe CopyAs(string newName)", "pattern.CopyAs(", "public Foe? Spawn(string kind, string name)"],
                MustNotContain = ["5 left", "still has 30"],
                Hint = "Give Bestiary a private Foe? Find(string kind) that loops over the patterns. Spawn and HealthOf both use it. Among your statements, a Strike(Foe? foe, int damage) method can skip a null foe with a guard clause.",
                Solution = """
                    var bestiary = new Bestiary();
                    Foe? grey = bestiary.Spawn("wolf", "Grey");
                    Foe? ash = bestiary.Spawn("wolf", "Ash");
                    Foe? tusk = bestiary.Spawn("boar", "Tusk");
                    Foe? smoke = bestiary.Spawn("dragon", "Smoke");

                    Strike(grey, 25);
                    Strike(ash, 12);
                    Strike(tusk, 25);
                    Strike(smoke, 25);
                    Console.WriteLine($"The bestiary's wolf still has {bestiary.HealthOf("wolf")} health; its boar has {bestiary.HealthOf("boar")}.");

                    void Strike(Foe? foe, int damage)
                    {
                        if (foe is null)
                        {
                            return;
                        }

                        foe.TakeDamage(damage);
                        Console.WriteLine($"{foe.Name} takes {damage}: {foe.Health} left.");
                    }

                    class Foe(string kind, string name, int health)
                    {
                        public string Kind { get; } = kind;
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public Foe CopyAs(string newName) => new Foe(Kind, newName, Health);
                    }

                    class Bestiary
                    {
                        private readonly Foe[] _patterns = [new Foe("wolf", "wolf", 30), new Foe("boar", "boar", 45)];

                        public Foe? Spawn(string kind, string name)
                        {
                            Foe? pattern = Find(kind);
                            if (pattern is null)
                            {
                                Console.WriteLine($"The bestiary has no {kind}.");
                                return null;
                            }

                            Foe foe = pattern.CopyAs(name);
                            Console.WriteLine($"{foe.Name} the {foe.Kind} appears with {foe.Health} health.");
                            return foe;
                        }

                        public int HealthOf(string kind) => Find(kind)?.Health ?? 0;

                        private Foe? Find(string kind)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Kind == kind)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.6.d1",
                Prompt = """
                    The backup should keep Ayla's health from before the fight, so this should print `Ayla: 40, backup: 100`. It prints `Ayla: 40, backup: 40` instead. Fix the backup.
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 100);
                    var backup = ayla;
                    ayla.TakeDamage(60);
                    Console.WriteLine($"Ayla: {ayla.Health}, backup: {backup.Health}");

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public Hero Copy()
                        {
                            var copy = new Hero(Name, MaxHealth);
                            copy.Health = Health;
                            return copy;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 40, backup: 100",
                Hint = "How many Hero objects does this program make? = never makes a new one.",
                Solution = """
                    var ayla = new Hero("Ayla", 100);
                    var backup = ayla.Copy();
                    ayla.TakeDamage(60);
                    Console.WriteLine($"Ayla: {ayla.Health}, backup: {backup.Health}");

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public Hero Copy()
                        {
                            var copy = new Hero(Name, MaxHealth);
                            copy.Health = Health;
                            return copy;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does var b = a; do when a holds an object?",
                null,
                ["Copies the reference, so a and b share one object", "Makes a separate copy of the object", "Makes a shallow copy of the object", "Moves the object from a to b, leaving a null"],
                0,
                "= never makes an object. Only new does, which is why a Copy method uses new."),
            new QuizQuestion(
                "A hero holds a weapon. How do a shallow and a deep copy of the hero differ?",
                null,
                ["The shallow copy shares the weapon; the deep copy has a copy of its own", "The shallow copy has no weapon; the deep copy has one", "The deep copy shares the weapon; the shallow copy has its own", "There's no difference for objects, only for arrays"],
                0,
                "A shallow copy copies the references to the parts. A deep copy asks each part to copy itself too."),
            new QuizQuestion(
                "Which of these should be shared rather than copied?",
                null,
                ["The battle log every hunter writes in", "An iron sword bought from the shop's pattern", "A hero copied before a practice duel", "A wolf made from the bestiary's wolf"],
                0,
                "Every hunter should write in the same log, so it's shared. The others each need their own object that changes separately."),
            new QuizQuestion(
                "Why can Hero.Copy hand the copy the same Name string instead of a copy of it?",
                null,
                ["Strings are immutable, so nobody can change it through either hero", "Strings are always copied anyway when they're passed", "Name is private", "It can't: sharing a string is error CS1503"],
                0,
                "What can't change can always be shared. Only parts that can change need copying."),
            new QuizQuestion(
                "Why is this error CS1503?",
                "public Hero Copy() => new Hero(Name, Weapon.Copy);",
                ["Copy has no brackets, so it's a method group, not a Weapon", "A hero can't be copied inside its own class", "Weapon is read-only", "Copy must be static"],
                0,
                "Without (), the method isn't run, so there's no Weapon to pass. Write Weapon.Copy()."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.6.c1", "How do you make a separate copy of an object?", "Make a new one from the old one's values with new, usually in a Copy method in its class."),
            new RecapCard("2.7.6.c2", "What is a shallow copy of an object with parts?", "A new object that shares its parts with the original, because only the references to the parts were copied."),
            new RecapCard("2.7.6.c3", "What is a deep copy of an object with parts?", "A copy whose parts are copied too, each with its own Copy, so it shares nothing that can change."),
            new RecapCard("2.7.6.c4", "When should you share instead of copy?", "When a change through one should show through the other, or when the object can't change at all."),
        ],
    };

    private static LessonContent ProjectTheHeroAndTheirGear() => new()
    {
        LessonId = "2.7.7",
        Concept = """
            **What you'll build:** a hero who owns her gear, and a forge to trade with. Ayla has a weapon in her hand, armour on her back or none, a bag with four slots, and a purse. At Bram's Forge she can buy gear, which the smith makes from his patterns, equip it, sell what she doesn't need for scrap, and have her weapon sharpened. Every coin she spends or earns goes into Emberfall's gold ledger.

            It uses the whole unit, and no new C#: a hero built from parts, an array of items with empty slots, objects that call each other, a ledger passed in as a dependency, items that change owner without ever being in two places, and copies made from patterns, so sharpening your sword never sharpens the forge's.

            **A sample run.** The program prints `> ` before reading each command, so each answer appears after it, the way the checks see the output. If the player types `look`, `buy iron sword`, `buy chain shirt`, `buy leather coat`, `equip iron sword`, `equip leather coat`, `sharpen`, `sell rusty sword`, `sharpen`, `look`, `shop`, `sell dragon`, `equip`, `dance` and `quit`, it prints:

            ```text
            THE HERO AND THEIR GEAR
            Commands: look, shop, buy <item>, equip <item>, sell <item>, sharpen, quit
            > == Ayla: 35 gold ==
            Weapon: rusty sword (4 damage)
            Armour: none
            Bag: (empty), (empty), (empty), (empty)
            > Ayla buys the iron sword for 20 gold.
            > Ayla can't afford the chain shirt.
            > Ayla buys the leather coat for 12 gold.
            > Ayla equips the iron sword.
            > Ayla equips the leather coat.
            > Ayla can't afford sharpening.
            > Bram's Forge buys the rusty sword for scrap: 3 gold.
            > Bram's Forge sharpens Ayla's iron sword (11 damage).
            > == Ayla: 1 gold ==
            Weapon: iron sword (11 damage)
            Armour: leather coat (3 armour)
            Bag: (empty), (empty), (empty), (empty)
            > Bram's Forge sells:
              iron sword (9 damage): 20 gold
              leather coat (3 armour): 12 gold
              chain shirt (6 armour): 30 gold
              sharpening: 5 gold
            > There's no dragon in Ayla's bag.
            > Equip what?
            > Unknown command.
            > Ayla leaves the forge. Ledger: 37 gold spent, 3 gold earned.
            ```

            **The pieces:**

            - An item has a name, a kind (an enum: Weapon or Armour), a power (damage for a weapon, armour for armour) and a price. It can describe itself, be improved, and copy itself.
            - A bag has a fixed number of slots, which start empty. It adds an item to the first empty slot, hands an item over by name and lets go of it, and describes its slots.
            - A purse holds gold, and pays only what it can afford.
            - The ledger adds up all the gold the hero spends and earns. The code at the top makes it and passes it to the hero: a dependency.
            - The hero owns a purse, a bag of 4, a weapon, and armour if she has any. Equipping takes an item out of the bag, and puts whatever it replaces back in.
            - The forge owns a till and three patterns: an iron sword (9 damage, 20 gold), a leather coat (3 armour, 12 gold) and a chain shirt (6 armour, 30 gold). It sells copies of them, sharpens the hero's weapon by 2 for 5 gold, and buys items from her bag for half their price, if its till can pay.

            **The plan:**

            1. Items, and copies of them.
            2. The bag, with its empty slots.
            3. The hero, built from a purse, a bag and a weapon.
            4. Equipping weapons and armour.
            5. The gold ledger, passed in as a dependency.
            6. Bram's Forge: buying copies, and sharpening.
            7. Selling for scrap.
            8. The player's commands.

            Steps 1 to 7 test each piece with a few calls written at the top of the program, each chosen to try something on purpose, such as a full bag or a till with no gold. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Smallest first.** An item needs nothing else, so it comes first, and can be tested on its own. Then the things that hold items: the bag, and the purse for gold. Then the owners that hold those, the hero and the forge. Each piece is finished and tested before anything leans on it, so when a step goes wrong, the bug is almost always in what you just added.

            **Write down who owns what.** Before the hero and the forge, decide each object's owner. The hero owns her purse, her bag and her gear. The forge owns its till and its patterns. The code at the top owns the ledger, and lends it to the hero. Then every method that moves an item must hand it over and let go in the same step: Bag.Take empties its slot, Equip puts the old weapon back into the slot the new one left, and a sale the forge can't pay for hands the item back. At every moment, each item is in exactly one place.

            **Watch for shares that should be copies.** The forge's patterns must never leave the forge. Selling one hands over a copy, so sharpening Ayla's sword can't change what the next buyer gets. The last step's `shop` command checks that: the forge's iron sword still does 9 damage.

            **Test the awkward cases on purpose.** The happy path, where everything is affordable and there's always room, almost always works. Bugs hide at the edges: a bag that's full, a name nobody has, a till with no gold, a hero with no armour yet. The calls at the top of steps 2 to 7 try those deliberately. Work out by hand what each should print before you run it.
            """,
        Examples =
        [
            new WorkedExample(
                "A pack of torches",
                """
                var pattern = new Torch("pitch torch", 3);
                var pack = new Pack(2);
                pack.Add(pattern.Copy());
                pack.Add(pattern.Copy());
                Console.WriteLine($"A third fits: {pack.Add(pattern.Copy())}");

                Torch? lit = pack.TakeFirst();
                lit?.Burn();
                Console.WriteLine($"Burning: {lit?.Describe() ?? "nothing"}");
                Console.WriteLine($"In the pack: {pack.Count()}. The pattern: {pattern.Describe()}");

                class Torch(string name, int hours)
                {
                    public string Name { get; } = name;
                    public int Hours { get; private set; } = hours;

                    public void Burn() => Hours = Math.Max(Hours - 1, 0);

                    public string Describe() => $"{Name} ({Hours} hours)";

                    public Torch Copy() => new Torch(Name, Hours);
                }

                class Pack(int size)
                {
                    private readonly Torch?[] _slots = new Torch?[size];

                    public bool Add(Torch torch)
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            if (_slots[i] is null)
                            {
                                _slots[i] = torch;
                                return true;
                            }
                        }

                        return false;
                    }

                    public Torch? TakeFirst()
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            Torch? torch = _slots[i];
                            if (torch is not null)
                            {
                                _slots[i] = null;
                                return torch;
                            }
                        }

                        return null;
                    }

                    public int Count()
                    {
                        int count = 0;
                        foreach (var torch in _slots)
                        {
                            if (torch is not null)
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                }
                """,
                """
                This prints:

                ```text
                A third fits: False
                Burning: pitch torch (2 hours)
                In the pack: 1. The pattern: pitch torch (3 hours)
                ```

                It has the project's shape in a small space. The pack is an array with empty slots, filled from the first empty one. Each torch is a copy of a pattern, so burning one doesn't burn the pattern. TakeFirst hands a torch over and lets go of its slot, so the torch is in your hand and not in the pack.

                `lit` is a `Torch?`, because the pack might have been empty, so it's used with `?.` and `??`.

                **Try this:** take a second torch and a third. The third TakeFirst finds the pack empty and returns null, and `lit?.Burn()` quietly does nothing.
                """),
            new WorkedExample(
                "A command with a word after it",
                """
                string[] lines = ["look", "take lantern", "take", "dance"];

                foreach (var line in lines)
                {
                    int space = line.IndexOf(' ');
                    string command = space < 0 ? line : line.Substring(0, space);
                    string? target = space < 0 ? null : line.Substring(space + 1);

                    switch (command)
                    {
                        case "look":
                            Console.WriteLine("A dusty cellar.");
                            break;
                        case "take":
                            Console.WriteLine(target is null ? "Take what?" : $"You take the {target}.");
                            break;
                        default:
                            Console.WriteLine("Unknown command.");
                            break;
                    }
                }
                """,
                """
                This prints:

                ```text
                A dusty cellar.
                You take the lantern.
                Take what?
                Unknown command.
                ```

                Item names in the project have spaces in them, such as `iron sword`, so splitting a command into words would break them apart. Instead, IndexOf finds the first space (lesson 1.9.3): everything before it is the command, and everything after it is the target, spaces and all. With no space at all, IndexOf gives -1, the whole line is the command, and the target is null.

                The lines come from an array here so the example runs by itself. The project reads them with ReadLine, in a loop, until the player types `quit`.

                **Try this:** add `take old rope` to the array. The target is `old rope`, in one piece.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bag = new Bag(3);
                bag.Add(new Item("rope"));
                bag.Add(new Item("map"));
                bag.Take("rope");
                bag.Add(new Item("lamp"));
                Console.WriteLine(bag.Describe());

                class Item(string name)
                {
                    public string Name { get; } = name;
                }

                class Bag(int size)
                {
                    private readonly Item?[] _slots = new Item?[size];

                    public void Add(Item item)
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            if (_slots[i] is null)
                            {
                                _slots[i] = item;
                                return;
                            }
                        }
                    }

                    public void Take(string itemName)
                    {
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            if (_slots[i]?.Name == itemName)
                            {
                                _slots[i] = null;
                                return;
                            }
                        }
                    }

                    public string Describe()
                    {
                        string[] parts = new string[_slots.Length];
                        for (int i = 0; i < _slots.Length; i++)
                        {
                            parts[i] = _slots[i]?.Name ?? "(empty)";
                        }

                        return string.Join(", ", parts);
                    }
                }
                """,
                "What does this print?",
                ["lamp, map, (empty)", "map, lamp, (empty)", "(empty), map, lamp", "rope, map, lamp"],
                0,
                "Taking the rope empties slot 1. Add fills the first empty slot it finds, so the lamp goes there, before the empty slot 3."),
            new PredictQuestion(
                """
                string line = "buy iron sword";
                int space = line.IndexOf(' ');
                Console.WriteLine($"[{line.Substring(0, space)}] [{line.Substring(space + 1)}]");
                """,
                "What does this print?",
                ["[buy] [iron sword]", "[buy] [iron]", "[buy ] [iron sword]", "[buy iron] [sword]"],
                0,
                "IndexOf finds the first space, at index 3. The part before it is buy, and everything after it, iron sword, keeps its own space."),
            new PredictQuestion(
                """
                var pattern = new Item("iron sword", 9);
                var sold = pattern;
                sold.Improve(2);
                Console.WriteLine(pattern.Power);

                class Item(string name, int power)
                {
                    public string Name { get; } = name;
                    public int Power { get; private set; } = power;

                    public void Improve(int amount) => Power += amount;

                    public Item Copy() => new Item(Name, Power);
                }
                """,
                "What does this print?",
                ["11", "9", "2", "Nothing: error, because sold is a copy"],
                0,
                "sold = pattern shares the forge's pattern, so improving the sold sword improves the pattern. Selling pattern.Copy() would have left it at 9."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: items, and copies of them",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The hero and their gear`. Declare an enum `ItemKind` with `Weapon` and `Armour`.

                    Write a class `Item` with a primary constructor that takes a name, an ItemKind, a power and a price. Give it read-only `Name`, `Kind` and `Price`, a `Power` with a private set, and three methods:

                    - `Describe()` returns the name and the power, with `damage` for a weapon and `armour` for armour, as below.
                    - `public void Improve(int amount)` adds to the power.
                    - `public Item Copy()` returns a new item with the same values.

                    At the top, make an iron sword pattern (a weapon, power 9, price 20) called `pattern`, copy it, improve the copy by 2, and describe both. Then describe a leather coat (armour, power 3, price 12):

                    ```text
                    iron sword (9 damage)
                    iron sword (11 damage)
                    leather coat (3 armour)
                    ```
                    """,
                ExpectedOutput = "iron sword (9 damage)\niron sword (11 damage)\nleather coat (3 armour)",
                MustContain = ["// The hero and their gear", "enum ItemKind", "public Item Copy()", "public void Improve(int amount)"],
                MustNotContain = ["(9 damage)", "(11 damage)"],
                Hint = "Describe can be one line with the conditional operator: Kind == ItemKind.Weapon ? one $ string : the other.",
                Solution = """
                    // The hero and their gear
                    var pattern = new Item("iron sword", ItemKind.Weapon, 9, 20);
                    var mine = pattern.Copy();
                    mine.Improve(2);
                    Console.WriteLine(pattern.Describe());
                    Console.WriteLine(mine.Describe());
                    Console.WriteLine(new Item("leather coat", ItemKind.Armour, 3, 12).Describe());

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the bag",
                Prompt = """
                    Add a class `Bag(int size)` that keeps its items in `private readonly Item?[] _slots = new Item?[size];`, every slot empty to begin with. Give it four methods:

                    - `public bool HasRoom()` says whether any slot is empty.
                    - `public bool Add(Item item)` puts the item in the first empty slot and returns true, or returns false when the bag is full.
                    - `public Item? Take(string itemName)` finds the item with that name, empties its slot, and returns it, or returns null if there's none.
                    - `public string Describe()` returns each slot's description, or `(empty)`, joined with commas.

                    Replace the lines at the top, under the comment, with a test of a bag of 2 that tries a third item, takes the iron sword twice, and checks for room:

                    ```text
                    A third fits: False
                    iron sword (9 damage), leather coat (3 armour)
                    Took: iron sword (9 damage)
                    Took: nothing
                    (empty), leather coat (3 armour)
                    Room: True
                    ```
                    """,
                StarterCode = """
                    // The hero and their gear
                    var pattern = new Item("iron sword", ItemKind.Weapon, 9, 20);
                    var mine = pattern.Copy();
                    mine.Improve(2);
                    Console.WriteLine(pattern.Describe());
                    Console.WriteLine(mine.Describe());
                    Console.WriteLine(new Item("leather coat", ItemKind.Armour, 3, 12).Describe());

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }
                    """,
                ExpectedOutput = "A third fits: False\niron sword (9 damage), leather coat (3 armour)\nTook: iron sword (9 damage)\nTook: nothing\n(empty), leather coat (3 armour)\nRoom: True",
                MustContain = ["class Bag(int size)", "private readonly Item?[] _slots = new Item?[size];", "public Item? Take(string itemName)", "_slots[i] = null;"],
                MustNotContain = ["Took: iron sword", "(empty), leather"],
                Hint = "Take keeps the slot's item in a local Item?, checks it isn't null and has the right name, then sets the slot to null and returns the local. In the test, {bag.Take(\"iron sword\")?.Describe() ?? \"nothing\"} prints either answer.",
                Solution = """
                    // The hero and their gear
                    var bag = new Bag(2);
                    bag.Add(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    bag.Add(new Item("leather coat", ItemKind.Armour, 3, 12));
                    Console.WriteLine($"A third fits: {bag.Add(new Item("chain shirt", ItemKind.Armour, 6, 30))}");
                    Console.WriteLine(bag.Describe());
                    Console.WriteLine($"Took: {bag.Take("iron sword")?.Describe() ?? "nothing"}");
                    Console.WriteLine($"Took: {bag.Take("iron sword")?.Describe() ?? "nothing"}");
                    Console.WriteLine(bag.Describe());
                    Console.WriteLine($"Room: {bag.HasRoom()}");

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: a hero made of parts",
                Prompt = """
                    Add a class `Purse(int gold)` with a `Gold` that has a private set and starts at the gold (never below 0), `Earn(int amount)`, and `public bool Pay(int price)`, which refuses a price it can't cover.

                    Add a class `Hero(string name, int gold, Item weapon)`. It owns its parts:

                    - `private readonly Purse _purse = new Purse(gold);`
                    - `private readonly Bag _bag = new Bag(4);`
                    - `private Item _weapon = weapon;`, not readonly, because step 4 swaps it.

                    Give it a read-only `Name`, `public bool Receive(Item item)`, which puts the item in the bag, `Pay` and `Earn`, which pass the job to the purse, and `ShowSheet()`, which prints the three lines below.

                    Replace the test with one where Ayla, with 35 gold and a rusty sword (a weapon, power 4, price 6), receives an iron sword, pays 20, tries to pay 30, earns 3, and shows her sheet:

                    ```text
                    Paid 20: True
                    Paid 30: False
                    == Ayla: 18 gold ==
                    Weapon: rusty sword (4 damage)
                    Bag: iron sword (9 damage), (empty), (empty), (empty)
                    ```
                    """,
                StarterCode = """
                    // The hero and their gear
                    var bag = new Bag(2);
                    bag.Add(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    bag.Add(new Item("leather coat", ItemKind.Armour, 3, 12));
                    Console.WriteLine($"A third fits: {bag.Add(new Item("chain shirt", ItemKind.Armour, 6, 30))}");
                    Console.WriteLine(bag.Describe());
                    Console.WriteLine($"Took: {bag.Take("iron sword")?.Describe() ?? "nothing"}");
                    Console.WriteLine($"Took: {bag.Take("iron sword")?.Describe() ?? "nothing"}");
                    Console.WriteLine(bag.Describe());
                    Console.WriteLine($"Room: {bag.HasRoom()}");

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }
                    """,
                ExpectedOutput = "Paid 20: True\nPaid 30: False\n== Ayla: 18 gold ==\nWeapon: rusty sword (4 damage)\nBag: iron sword (9 damage), (empty), (empty), (empty)",
                MustContain = ["class Purse", "private readonly Purse _purse = new Purse(gold);", "private readonly Bag _bag = new Bag(4);", "private Item _weapon = weapon;"],
                MustNotContain = ["18 gold", "Paid 20: True"],
                Hint = "Every Hero method except ShowSheet is one line that passes the job to a part: Receive to _bag.Add, Pay to _purse.Pay, Earn to _purse.Earn.",
                Solution = """
                    // The hero and their gear
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6));
                    ayla.Receive(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    Console.WriteLine($"Paid 20: {ayla.Pay(20)}");
                    Console.WriteLine($"Paid 30: {ayla.Pay(30)}");
                    ayla.Earn(3);
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold, Item weapon)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price) => _purse.Pay(price);

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: equipping",
                Prompt = """
                    Give Hero a field `private Item? _armour;`, null while she wears none, and an `Armour:` line in ShowSheet, between Weapon and Bag, that says `none` when there's no armour.

                    Then write `public void Equip(string itemName)`. It takes the item out of the bag; if there isn't one, it says so and stops. A weapon swaps with `_weapon`, and the old weapon goes back into the bag. Armour swaps with `_armour`, and the old armour, if there was any, goes back into the bag. Then it prints what was equipped. The item just taken left a slot empty, so there's always room for what goes back.

                    Replace the test: Ayla receives an iron sword, a leather coat and a chain shirt (armour, power 6, price 30), equips all three in that order, tries to equip a dragon, and shows her sheet:

                    ```text
                    Ayla equips the iron sword.
                    Ayla equips the leather coat.
                    Ayla equips the chain shirt.
                    There's no dragon in Ayla's bag.
                    == Ayla: 35 gold ==
                    Weapon: iron sword (9 damage)
                    Armour: chain shirt (6 armour)
                    Bag: rusty sword (4 damage), leather coat (3 armour), (empty), (empty)
                    ```
                    """,
                StarterCode = """
                    // The hero and their gear
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6));
                    ayla.Receive(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    Console.WriteLine($"Paid 20: {ayla.Pay(20)}");
                    Console.WriteLine($"Paid 30: {ayla.Pay(30)}");
                    ayla.Earn(3);
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold, Item weapon)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price) => _purse.Pay(price);

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla equips the iron sword.\nAyla equips the leather coat.\nAyla equips the chain shirt.\nThere's no dragon in Ayla's bag.\n== Ayla: 35 gold ==\nWeapon: iron sword (9 damage)\nArmour: chain shirt (6 armour)\nBag: rusty sword (4 damage), leather coat (3 armour), (empty), (empty)",
                MustContain = ["private Item? _armour;", "public void Equip(string itemName)", "_bag.Add(_weapon);"],
                MustNotContain = ["equips the iron sword", "Armour: chain"],
                Hint = "Equip starts with Item? item = _bag.Take(itemName); and a guard clause. Then an if on item.Kind: for a weapon, _bag.Add(_weapon); then _weapon = item;.",
                Solution = """
                    // The hero and their gear
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6));
                    ayla.Receive(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    ayla.Receive(new Item("leather coat", ItemKind.Armour, 3, 12));
                    ayla.Receive(new Item("chain shirt", ItemKind.Armour, 6, 30));
                    ayla.Equip("iron sword");
                    ayla.Equip("leather coat");
                    ayla.Equip("chain shirt");
                    ayla.Equip("dragon");
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold, Item weapon)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price) => _purse.Pay(price);

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the gold ledger",
                Prompt = """
                    Emberfall keeps a gold ledger, so every coin can be checked. Add a class `Ledger` with `Spent` and `Earned` totals, each with a private set, `RecordSpent(int amount)`, `RecordEarned(int amount)`, and `Summary()`, which returns the line below.

                    The ledger is a dependency: the code at the top makes it and passes it to the hero. Add a `Ledger ledger` parameter to the end of Hero's primary constructor, and keep it in `private readonly Ledger _ledger = ledger;`. Pay records what's spent, but only when the purse really pays; Earn records what's earned.

                    Replace the test: make the ledger, then Ayla with it. She pays 20, tries to pay 30, earns 3 and pays 5. Print the ledger's summary and her sheet:

                    ```text
                    Ledger: 25 gold spent, 3 gold earned
                    == Ayla: 13 gold ==
                    Weapon: rusty sword (4 damage)
                    Armour: none
                    Bag: (empty), (empty), (empty), (empty)
                    ```
                    """,
                StarterCode = """
                    // The hero and their gear
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6));
                    ayla.Receive(new Item("iron sword", ItemKind.Weapon, 9, 20));
                    ayla.Receive(new Item("leather coat", ItemKind.Armour, 3, 12));
                    ayla.Receive(new Item("chain shirt", ItemKind.Armour, 6, 30));
                    ayla.Equip("iron sword");
                    ayla.Equip("leather coat");
                    ayla.Equip("chain shirt");
                    ayla.Equip("dragon");
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Hero(string name, int gold, Item weapon)
                    {
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price) => _purse.Pay(price);

                        public void Earn(int amount) => _purse.Earn(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
                ExpectedOutput = "Ledger: 25 gold spent, 3 gold earned\n== Ayla: 13 gold ==\nWeapon: rusty sword (4 damage)\nArmour: none\nBag: (empty), (empty), (empty), (empty)",
                MustContain = ["class Ledger", "private readonly Ledger _ledger = ledger;", "_ledger.RecordSpent(", "_ledger.RecordEarned("],
                MustNotContain = ["25 gold spent", "13 gold"],
                Hint = "Pay becomes a block: if (!_purse.Pay(price)) return false;, then record the price in the ledger and return true.",
                Solution = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    ayla.Pay(20);
                    ayla.Pay(30);
                    ayla.Earn(3);
                    ayla.Pay(5);
                    Console.WriteLine(ledger.Summary());
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: Bram's Forge",
                Prompt = """
                    Give Hero three small members the forge will need: `public string WeaponText => _weapon.Describe();`, `public bool HasRoom() => _bag.HasRoom();` and `public void ImproveWeapon(int amount) => _weapon.Improve(amount);`.

                    Add a class `Forge(string name, int gold)`. It owns a till, `private readonly Purse _till = new Purse(gold);`, and a private `Item[]` of three patterns: the iron sword (weapon, 9, 20), the leather coat (armour, 3, 12) and the chain shirt (armour, 6, 30). It has a constant `SharpenPrice` of 5, a read-only `Name`, a private `Find(string itemName)` that returns a pattern or null, and:

                    - `ShowWares()`, which prints the wares as below.
                    - `Sell(string itemName, Hero buyer)`, which checks, in order, that the forge has the item, that the buyer has room, and that the buyer can pay. Then the till earns the price, and the buyer receives `pattern.Copy()`, never the pattern itself.
                    - `public void Sharpen(Hero hero)`, which makes the hero pay SharpenPrice, then the till earns it and the hero's weapon improves by 2.

                    Replace the test: make the ledger, Ayla, and a forge called Bram's Forge with 40 gold in its till. Ayla buys an iron sword, tries a chain shirt and a dragon, equips the iron sword and has it sharpened. Then show the wares and her sheet:

                    ```text
                    Ayla buys the iron sword for 20 gold.
                    Ayla can't afford the chain shirt.
                    Bram's Forge has no dragon for sale.
                    Ayla equips the iron sword.
                    Bram's Forge sharpens Ayla's iron sword (11 damage).
                    Bram's Forge sells:
                      iron sword (9 damage): 20 gold
                      leather coat (3 armour): 12 gold
                      chain shirt (6 armour): 30 gold
                      sharpening: 5 gold
                    == Ayla: 10 gold ==
                    Weapon: iron sword (11 damage)
                    Armour: none
                    Bag: rusty sword (4 damage), (empty), (empty), (empty)
                    ```

                    The forge's iron sword still does 9 damage, because Ayla's is a copy.
                    """,
                StarterCode = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    ayla.Pay(20);
                    ayla.Pay(30);
                    ayla.Earn(3);
                    ayla.Pay(5);
                    Console.WriteLine(ledger.Summary());
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla buys the iron sword for 20 gold.\nAyla can't afford the chain shirt.\nBram's Forge has no dragon for sale.\nAyla equips the iron sword.\nBram's Forge sharpens Ayla's iron sword (11 damage).\nBram's Forge sells:\n  iron sword (9 damage): 20 gold\n  leather coat (3 armour): 12 gold\n  chain shirt (6 armour): 30 gold\n  sharpening: 5 gold\n== Ayla: 10 gold ==\nWeapon: iron sword (11 damage)\nArmour: none\nBag: rusty sword (4 damage), (empty), (empty), (empty)",
                MustContain = ["class Forge", "private readonly Purse _till", "buyer.Receive(pattern.Copy())", "public void Sharpen(Hero hero)"],
                MustNotContain = ["(11 damage)", "buys the iron sword"],
                Hint = "Write Find first; Sell and Sharpen each start with guard clauses that print and return. Sell's last three lines are _till.Earn, buyer.Receive(pattern.Copy()) and the message.",
                Solution = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    var forge = new Forge("Bram's Forge", 40);
                    forge.Sell("iron sword", ayla);
                    forge.Sell("chain shirt", ayla);
                    forge.Sell("dragon", ayla);
                    ayla.Equip("iron sword");
                    forge.Sharpen(ayla);
                    forge.ShowWares();
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;
                        public string WeaponText => _weapon.Describe();

                        public bool HasRoom() => _bag.HasRoom();

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void ImproveWeapon(int amount) => _weapon.Improve(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }

                    class Forge(string name, int gold)
                    {
                        private const int SharpenPrice = 5;

                        private readonly Purse _till = new Purse(gold);
                        private readonly Item[] _patterns =
                        [
                            new Item("iron sword", ItemKind.Weapon, 9, 20),
                            new Item("leather coat", ItemKind.Armour, 3, 12),
                            new Item("chain shirt", ItemKind.Armour, 6, 30)
                        ];

                        public string Name { get; } = name;

                        public void ShowWares()
                        {
                            Console.WriteLine($"{Name} sells:");
                            foreach (var pattern in _patterns)
                            {
                                Console.WriteLine($"  {pattern.Describe()}: {pattern.Price} gold");
                            }

                            Console.WriteLine($"  sharpening: {SharpenPrice} gold");
                        }

                        public void Sell(string itemName, Hero buyer)
                        {
                            Item? pattern = Find(itemName);
                            if (pattern is null)
                            {
                                Console.WriteLine($"{Name} has no {itemName} for sale.");
                                return;
                            }

                            if (!buyer.HasRoom())
                            {
                                Console.WriteLine($"{buyer.Name}'s bag is full.");
                                return;
                            }

                            if (!buyer.Pay(pattern.Price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford the {pattern.Name}.");
                                return;
                            }

                            _till.Earn(pattern.Price);
                            buyer.Receive(pattern.Copy());
                            Console.WriteLine($"{buyer.Name} buys the {pattern.Name} for {pattern.Price} gold.");
                        }

                        public void Sharpen(Hero hero)
                        {
                            if (!hero.Pay(SharpenPrice))
                            {
                                Console.WriteLine($"{hero.Name} can't afford sharpening.");
                                return;
                            }

                            _till.Earn(SharpenPrice);
                            hero.ImproveWeapon(2);
                            Console.WriteLine($"{Name} sharpens {hero.Name}'s {hero.WeaponText}.");
                        }

                        private Item? Find(string itemName)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Name == itemName)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: selling for scrap",
                Prompt = """
                    Give Hero `public Item? HandOver(string itemName) => _bag.Take(itemName);`. Give Forge `BuyFrom(string itemName, Hero seller)`. It asks the seller to hand the item over, and stops if there's none. The price is half the item's price, rounded down. If the till can't pay, the forge hands the item back with `seller.Receive(item);`. Otherwise the seller earns the price, and the item stays with the forge, which melts it down: nothing refers to it any more, and it's gone.

                    Replace the test. This time the forge's till starts empty. Ayla receives an old spear (a weapon, power 5, price 8) and tries to sell it. She buys a leather coat, which puts gold in the till, sells the spear, and tries to sell it again. Print the ledger's summary and her sheet:

                    ```text
                    Bram's Forge can't pay for the old spear.
                    Ayla buys the leather coat for 12 gold.
                    Bram's Forge buys the old spear for scrap: 4 gold.
                    There's no old spear in Ayla's bag.
                    Ledger: 12 gold spent, 4 gold earned
                    == Ayla: 27 gold ==
                    Weapon: rusty sword (4 damage)
                    Armour: none
                    Bag: (empty), leather coat (3 armour), (empty), (empty)
                    ```
                    """,
                StarterCode = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    var forge = new Forge("Bram's Forge", 40);
                    forge.Sell("iron sword", ayla);
                    forge.Sell("chain shirt", ayla);
                    forge.Sell("dragon", ayla);
                    ayla.Equip("iron sword");
                    forge.Sharpen(ayla);
                    forge.ShowWares();
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;
                        public string WeaponText => _weapon.Describe();

                        public bool HasRoom() => _bag.HasRoom();

                        public bool Receive(Item item) => _bag.Add(item);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void ImproveWeapon(int amount) => _weapon.Improve(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }

                    class Forge(string name, int gold)
                    {
                        private const int SharpenPrice = 5;

                        private readonly Purse _till = new Purse(gold);
                        private readonly Item[] _patterns =
                        [
                            new Item("iron sword", ItemKind.Weapon, 9, 20),
                            new Item("leather coat", ItemKind.Armour, 3, 12),
                            new Item("chain shirt", ItemKind.Armour, 6, 30)
                        ];

                        public string Name { get; } = name;

                        public void ShowWares()
                        {
                            Console.WriteLine($"{Name} sells:");
                            foreach (var pattern in _patterns)
                            {
                                Console.WriteLine($"  {pattern.Describe()}: {pattern.Price} gold");
                            }

                            Console.WriteLine($"  sharpening: {SharpenPrice} gold");
                        }

                        public void Sell(string itemName, Hero buyer)
                        {
                            Item? pattern = Find(itemName);
                            if (pattern is null)
                            {
                                Console.WriteLine($"{Name} has no {itemName} for sale.");
                                return;
                            }

                            if (!buyer.HasRoom())
                            {
                                Console.WriteLine($"{buyer.Name}'s bag is full.");
                                return;
                            }

                            if (!buyer.Pay(pattern.Price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford the {pattern.Name}.");
                                return;
                            }

                            _till.Earn(pattern.Price);
                            buyer.Receive(pattern.Copy());
                            Console.WriteLine($"{buyer.Name} buys the {pattern.Name} for {pattern.Price} gold.");
                        }

                        public void Sharpen(Hero hero)
                        {
                            if (!hero.Pay(SharpenPrice))
                            {
                                Console.WriteLine($"{hero.Name} can't afford sharpening.");
                                return;
                            }

                            _till.Earn(SharpenPrice);
                            hero.ImproveWeapon(2);
                            Console.WriteLine($"{Name} sharpens {hero.Name}'s {hero.WeaponText}.");
                        }

                        private Item? Find(string itemName)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Name == itemName)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Bram's Forge can't pay for the old spear.\nAyla buys the leather coat for 12 gold.\nBram's Forge buys the old spear for scrap: 4 gold.\nThere's no old spear in Ayla's bag.\nLedger: 12 gold spent, 4 gold earned\n== Ayla: 27 gold ==\nWeapon: rusty sword (4 damage)\nArmour: none\nBag: (empty), leather coat (3 armour), (empty), (empty)",
                MustContain = ["public Item? HandOver(string itemName)", "seller.HandOver(itemName)", "seller.Receive(item);"],
                MustNotContain = ["for scrap: 4", "27 gold"],
                Hint = "BuyFrom has the same shape as the merchant in lesson 2.7.5: hand over, guard clause, price, try to pay (handing the item back if the till can't), then pay the seller.",
                Solution = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    var forge = new Forge("Bram's Forge", 0);
                    ayla.Receive(new Item("old spear", ItemKind.Weapon, 5, 8));
                    forge.BuyFrom("old spear", ayla);
                    forge.Sell("leather coat", ayla);
                    forge.BuyFrom("old spear", ayla);
                    forge.BuyFrom("old spear", ayla);
                    Console.WriteLine(ledger.Summary());
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;
                        public string WeaponText => _weapon.Describe();

                        public bool HasRoom() => _bag.HasRoom();

                        public bool Receive(Item item) => _bag.Add(item);

                        public Item? HandOver(string itemName) => _bag.Take(itemName);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void ImproveWeapon(int amount) => _weapon.Improve(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }

                    class Forge(string name, int gold)
                    {
                        private const int SharpenPrice = 5;

                        private readonly Purse _till = new Purse(gold);
                        private readonly Item[] _patterns =
                        [
                            new Item("iron sword", ItemKind.Weapon, 9, 20),
                            new Item("leather coat", ItemKind.Armour, 3, 12),
                            new Item("chain shirt", ItemKind.Armour, 6, 30)
                        ];

                        public string Name { get; } = name;

                        public void ShowWares()
                        {
                            Console.WriteLine($"{Name} sells:");
                            foreach (var pattern in _patterns)
                            {
                                Console.WriteLine($"  {pattern.Describe()}: {pattern.Price} gold");
                            }

                            Console.WriteLine($"  sharpening: {SharpenPrice} gold");
                        }

                        public void Sell(string itemName, Hero buyer)
                        {
                            Item? pattern = Find(itemName);
                            if (pattern is null)
                            {
                                Console.WriteLine($"{Name} has no {itemName} for sale.");
                                return;
                            }

                            if (!buyer.HasRoom())
                            {
                                Console.WriteLine($"{buyer.Name}'s bag is full.");
                                return;
                            }

                            if (!buyer.Pay(pattern.Price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford the {pattern.Name}.");
                                return;
                            }

                            _till.Earn(pattern.Price);
                            buyer.Receive(pattern.Copy());
                            Console.WriteLine($"{buyer.Name} buys the {pattern.Name} for {pattern.Price} gold.");
                        }

                        public void BuyFrom(string itemName, Hero seller)
                        {
                            Item? item = seller.HandOver(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {seller.Name}'s bag.");
                                return;
                            }

                            int price = item.Price / 2;
                            if (!_till.Pay(price))
                            {
                                seller.Receive(item);
                                Console.WriteLine($"{Name} can't pay for the {item.Name}.");
                                return;
                            }

                            seller.Earn(price);
                            Console.WriteLine($"{Name} buys the {item.Name} for scrap: {price} gold.");
                        }

                        public void Sharpen(Hero hero)
                        {
                            if (!hero.Pay(SharpenPrice))
                            {
                                Console.WriteLine($"{hero.Name} can't afford sharpening.");
                                return;
                            }

                            _till.Earn(SharpenPrice);
                            hero.ImproveWeapon(2);
                            Console.WriteLine($"{Name} sharpens {hero.Name}'s {hero.WeaponText}.");
                        }

                        private Item? Find(string itemName)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Name == itemName)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: at the forge",
                Prompt = """
                    Replace the test with the player. Under the comment, make the ledger, Ayla (35 gold, the rusty sword) and Bram's Forge with 40 gold. Print the two title lines. Then, in a loop, print `> ` with Write, read a line (treat a null as `quit`), trim it and make it lower case. The command is everything before the first space, and the item, a `string?`, is everything after it, trimmed, or null if there's no space.

                    - `look` shows Ayla's sheet, and `shop` shows the forge's wares.
                    - `buy`, `equip` and `sell` need an item: without one, print `Buy what?`, `Equip what?` or `Sell what?`. With one, ask the forge to sell it, Ayla to equip it, or the forge to buy it from her.
                    - `sharpen` asks the forge to sharpen Ayla's weapon.
                    - `quit` ends the loop, and anything else prints `Unknown command.`

                    After the loop, print that Ayla leaves the forge, with the ledger's summary and a full stop. With the commands from the sample run, it prints exactly the sample run above.
                    """,
                StarterCode = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    var forge = new Forge("Bram's Forge", 0);
                    ayla.Receive(new Item("old spear", ItemKind.Weapon, 5, 8));
                    forge.BuyFrom("old spear", ayla);
                    forge.Sell("leather coat", ayla);
                    forge.BuyFrom("old spear", ayla);
                    forge.BuyFrom("old spear", ayla);
                    Console.WriteLine(ledger.Summary());
                    ayla.ShowSheet();

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;
                        public string WeaponText => _weapon.Describe();

                        public bool HasRoom() => _bag.HasRoom();

                        public bool Receive(Item item) => _bag.Add(item);

                        public Item? HandOver(string itemName) => _bag.Take(itemName);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void ImproveWeapon(int amount) => _weapon.Improve(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }

                    class Forge(string name, int gold)
                    {
                        private const int SharpenPrice = 5;

                        private readonly Purse _till = new Purse(gold);
                        private readonly Item[] _patterns =
                        [
                            new Item("iron sword", ItemKind.Weapon, 9, 20),
                            new Item("leather coat", ItemKind.Armour, 3, 12),
                            new Item("chain shirt", ItemKind.Armour, 6, 30)
                        ];

                        public string Name { get; } = name;

                        public void ShowWares()
                        {
                            Console.WriteLine($"{Name} sells:");
                            foreach (var pattern in _patterns)
                            {
                                Console.WriteLine($"  {pattern.Describe()}: {pattern.Price} gold");
                            }

                            Console.WriteLine($"  sharpening: {SharpenPrice} gold");
                        }

                        public void Sell(string itemName, Hero buyer)
                        {
                            Item? pattern = Find(itemName);
                            if (pattern is null)
                            {
                                Console.WriteLine($"{Name} has no {itemName} for sale.");
                                return;
                            }

                            if (!buyer.HasRoom())
                            {
                                Console.WriteLine($"{buyer.Name}'s bag is full.");
                                return;
                            }

                            if (!buyer.Pay(pattern.Price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford the {pattern.Name}.");
                                return;
                            }

                            _till.Earn(pattern.Price);
                            buyer.Receive(pattern.Copy());
                            Console.WriteLine($"{buyer.Name} buys the {pattern.Name} for {pattern.Price} gold.");
                        }

                        public void BuyFrom(string itemName, Hero seller)
                        {
                            Item? item = seller.HandOver(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {seller.Name}'s bag.");
                                return;
                            }

                            int price = item.Price / 2;
                            if (!_till.Pay(price))
                            {
                                seller.Receive(item);
                                Console.WriteLine($"{Name} can't pay for the {item.Name}.");
                                return;
                            }

                            seller.Earn(price);
                            Console.WriteLine($"{Name} buys the {item.Name} for scrap: {price} gold.");
                        }

                        public void Sharpen(Hero hero)
                        {
                            if (!hero.Pay(SharpenPrice))
                            {
                                Console.WriteLine($"{hero.Name} can't afford sharpening.");
                                return;
                            }

                            _till.Earn(SharpenPrice);
                            hero.ImproveWeapon(2);
                            Console.WriteLine($"{Name} sharpens {hero.Name}'s {hero.WeaponText}.");
                        }

                        private Item? Find(string itemName)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Name == itemName)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "THE HERO AND THEIR GEAR\nCommands: look, shop, buy <item>, equip <item>, sell <item>, sharpen, quit\n> == Ayla: 35 gold ==\nWeapon: rusty sword (4 damage)\nArmour: none\nBag: (empty), (empty), (empty), (empty)\n> Ayla buys the iron sword for 20 gold.\n> Ayla can't afford the chain shirt.\n> Ayla buys the leather coat for 12 gold.\n> Ayla equips the iron sword.\n> Ayla equips the leather coat.\n> Ayla can't afford sharpening.\n> Bram's Forge buys the rusty sword for scrap: 3 gold.\n> Bram's Forge sharpens Ayla's iron sword (11 damage).\n> == Ayla: 1 gold ==\nWeapon: iron sword (11 damage)\nArmour: leather coat (3 armour)\nBag: (empty), (empty), (empty), (empty)\n> Bram's Forge sells:\n  iron sword (9 damage): 20 gold\n  leather coat (3 armour): 12 gold\n  chain shirt (6 armour): 30 gold\n  sharpening: 5 gold\n> There's no dragon in Ayla's bag.\n> Equip what?\n> Unknown command.\n> Ayla leaves the forge. Ledger: 37 gold spent, 3 gold earned.",
                Input = ["look", "buy iron sword", "buy chain shirt", "buy leather coat", "equip iron sword", "equip leather coat", "sharpen", "sell rusty sword", "sharpen", "look", "shop", "sell dragon", "equip", "dance", "quit"],
                MustContain = ["Console.ReadLine()", "case \"sell\":", "forge.BuyFrom(item, ayla)"],
                MustNotContain = ["37 gold spent"],
                Hint = "int space = line.IndexOf(' '); then string command = space < 0 ? line : line.Substring(0, space);. The item is null when space < 0, or line.Substring(space + 1).Trim() when it isn't.",
                Solution = """
                    // The hero and their gear
                    var ledger = new Ledger();
                    var ayla = new Hero("Ayla", 35, new Item("rusty sword", ItemKind.Weapon, 4, 6), ledger);
                    var forge = new Forge("Bram's Forge", 40);

                    Console.WriteLine("THE HERO AND THEIR GEAR");
                    Console.WriteLine("Commands: look, shop, buy <item>, equip <item>, sell <item>, sharpen, quit");

                    bool playing = true;
                    while (playing)
                    {
                        Console.Write("> ");
                        string line = (Console.ReadLine() ?? "quit").Trim().ToLower();
                        int space = line.IndexOf(' ');
                        string command = space < 0 ? line : line.Substring(0, space);
                        string? item = space < 0 ? null : line.Substring(space + 1).Trim();

                        switch (command)
                        {
                            case "look":
                                ayla.ShowSheet();
                                break;
                            case "shop":
                                forge.ShowWares();
                                break;
                            case "buy":
                                if (item is null)
                                {
                                    Console.WriteLine("Buy what?");
                                }
                                else
                                {
                                    forge.Sell(item, ayla);
                                }

                                break;
                            case "equip":
                                if (item is null)
                                {
                                    Console.WriteLine("Equip what?");
                                }
                                else
                                {
                                    ayla.Equip(item);
                                }

                                break;
                            case "sell":
                                if (item is null)
                                {
                                    Console.WriteLine("Sell what?");
                                }
                                else
                                {
                                    forge.BuyFrom(item, ayla);
                                }

                                break;
                            case "sharpen":
                                forge.Sharpen(ayla);
                                break;
                            case "quit":
                                playing = false;
                                break;
                            default:
                                Console.WriteLine("Unknown command.");
                                break;
                        }
                    }

                    Console.WriteLine($"{ayla.Name} leaves the forge. {ledger.Summary()}.");

                    enum ItemKind
                    {
                        Weapon,
                        Armour,
                    }

                    class Item(string name, ItemKind kind, int power, int price)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;
                        public int Power { get; private set; } = power;
                        public int Price { get; } = price;

                        public string Describe() => Kind == ItemKind.Weapon ? $"{Name} ({Power} damage)" : $"{Name} ({Power} armour)";

                        public void Improve(int amount) => Power += amount;

                        public Item Copy() => new Item(Name, Kind, Power, Price);
                    }

                    class Bag(int size)
                    {
                        private readonly Item?[] _slots = new Item?[size];

                        public bool HasRoom()
                        {
                            foreach (var item in _slots)
                            {
                                if (item is null)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Add(Item item)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                if (_slots[i] is null)
                                {
                                    _slots[i] = item;
                                    return true;
                                }
                            }

                            return false;
                        }

                        public Item? Take(string itemName)
                        {
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                Item? item = _slots[i];
                                if (item is not null && item.Name == itemName)
                                {
                                    _slots[i] = null;
                                    return item;
                                }
                            }

                            return null;
                        }

                        public string Describe()
                        {
                            string[] parts = new string[_slots.Length];
                            for (int i = 0; i < _slots.Length; i++)
                            {
                                parts[i] = _slots[i]?.Describe() ?? "(empty)";
                            }

                            return string.Join(", ", parts);
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = Math.Max(gold, 0);

                        public void Earn(int amount) => Gold += Math.Max(amount, 0);

                        public bool Pay(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }

                    class Ledger
                    {
                        public int Spent { get; private set; } = 0;
                        public int Earned { get; private set; } = 0;

                        public void RecordSpent(int amount) => Spent += amount;

                        public void RecordEarned(int amount) => Earned += amount;

                        public string Summary() => $"Ledger: {Spent} gold spent, {Earned} gold earned";
                    }

                    class Hero(string name, int gold, Item weapon, Ledger ledger)
                    {
                        private readonly Ledger _ledger = ledger;
                        private readonly Purse _purse = new Purse(gold);
                        private readonly Bag _bag = new Bag(4);
                        private Item _weapon = weapon;
                        private Item? _armour;

                        public string Name { get; } = name;
                        public string WeaponText => _weapon.Describe();

                        public bool HasRoom() => _bag.HasRoom();

                        public bool Receive(Item item) => _bag.Add(item);

                        public Item? HandOver(string itemName) => _bag.Take(itemName);

                        public bool Pay(int price)
                        {
                            if (!_purse.Pay(price))
                            {
                                return false;
                            }

                            _ledger.RecordSpent(price);
                            return true;
                        }

                        public void Earn(int amount)
                        {
                            _purse.Earn(amount);
                            _ledger.RecordEarned(amount);
                        }

                        public void ImproveWeapon(int amount) => _weapon.Improve(amount);

                        public void Equip(string itemName)
                        {
                            Item? item = _bag.Take(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {Name}'s bag.");
                                return;
                            }

                            if (item.Kind == ItemKind.Weapon)
                            {
                                _bag.Add(_weapon);
                                _weapon = item;
                            }
                            else
                            {
                                if (_armour is not null)
                                {
                                    _bag.Add(_armour);
                                }

                                _armour = item;
                            }

                            Console.WriteLine($"{Name} equips the {item.Name}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}: {_purse.Gold} gold ==");
                            Console.WriteLine($"Weapon: {_weapon.Describe()}");
                            Console.WriteLine($"Armour: {_armour?.Describe() ?? "none"}");
                            Console.WriteLine($"Bag: {_bag.Describe()}");
                        }
                    }

                    class Forge(string name, int gold)
                    {
                        private const int SharpenPrice = 5;

                        private readonly Purse _till = new Purse(gold);
                        private readonly Item[] _patterns =
                        [
                            new Item("iron sword", ItemKind.Weapon, 9, 20),
                            new Item("leather coat", ItemKind.Armour, 3, 12),
                            new Item("chain shirt", ItemKind.Armour, 6, 30)
                        ];

                        public string Name { get; } = name;

                        public void ShowWares()
                        {
                            Console.WriteLine($"{Name} sells:");
                            foreach (var pattern in _patterns)
                            {
                                Console.WriteLine($"  {pattern.Describe()}: {pattern.Price} gold");
                            }

                            Console.WriteLine($"  sharpening: {SharpenPrice} gold");
                        }

                        public void Sell(string itemName, Hero buyer)
                        {
                            Item? pattern = Find(itemName);
                            if (pattern is null)
                            {
                                Console.WriteLine($"{Name} has no {itemName} for sale.");
                                return;
                            }

                            if (!buyer.HasRoom())
                            {
                                Console.WriteLine($"{buyer.Name}'s bag is full.");
                                return;
                            }

                            if (!buyer.Pay(pattern.Price))
                            {
                                Console.WriteLine($"{buyer.Name} can't afford the {pattern.Name}.");
                                return;
                            }

                            _till.Earn(pattern.Price);
                            buyer.Receive(pattern.Copy());
                            Console.WriteLine($"{buyer.Name} buys the {pattern.Name} for {pattern.Price} gold.");
                        }

                        public void BuyFrom(string itemName, Hero seller)
                        {
                            Item? item = seller.HandOver(itemName);
                            if (item is null)
                            {
                                Console.WriteLine($"There's no {itemName} in {seller.Name}'s bag.");
                                return;
                            }

                            int price = item.Price / 2;
                            if (!_till.Pay(price))
                            {
                                seller.Receive(item);
                                Console.WriteLine($"{Name} can't pay for the {item.Name}.");
                                return;
                            }

                            seller.Earn(price);
                            Console.WriteLine($"{Name} buys the {item.Name} for scrap: {price} gold.");
                        }

                        public void Sharpen(Hero hero)
                        {
                            if (!hero.Pay(SharpenPrice))
                            {
                                Console.WriteLine($"{hero.Name} can't afford sharpening.");
                                return;
                            }

                            _till.Earn(SharpenPrice);
                            hero.ImproveWeapon(2);
                            Console.WriteLine($"{Name} sharpens {hero.Name}'s {hero.WeaponText}.");
                        }

                        private Item? Find(string itemName)
                        {
                            foreach (var pattern in _patterns)
                            {
                                if (pattern.Name == itemName)
                                {
                                    return pattern;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.7.d1",
                Prompt = """
                    Sharpening your own sword should never sharpen the forge's pattern, so this should print:

                    ```text
                    Mine: iron sword (11 damage)
                    The forge's: iron sword (9 damage)
                    ```

                    But the forge's sword has 11 damage too. There's no error. Find out why, and fix the forge.
                    """,
                BrokenCode = """
                    var forge = new Forge();
                    var mine = forge.Sell();
                    mine.Improve(2);
                    Console.WriteLine($"Mine: {mine.Describe()}");
                    Console.WriteLine($"The forge's: {forge.Pattern}");

                    class Item(string name, int power)
                    {
                        public string Name { get; } = name;
                        public int Power { get; private set; } = power;

                        public void Improve(int amount) => Power += amount;

                        public string Describe() => $"{Name} ({Power} damage)";

                        public Item Copy() => new Item(Name, Power);
                    }

                    class Forge
                    {
                        private readonly Item _pattern = new Item("iron sword", 9);

                        public string Pattern => _pattern.Describe();

                        public Item Sell() => _pattern;
                    }
                    """,
                ExpectedOutput = "Mine: iron sword (11 damage)\nThe forge's: iron sword (9 damage)",
                Hint = "What does Sell hand back: the forge's own pattern, or a sword of your own? Item already knows how to copy itself.",
                Solution = """
                    var forge = new Forge();
                    var mine = forge.Sell();
                    mine.Improve(2);
                    Console.WriteLine($"Mine: {mine.Describe()}");
                    Console.WriteLine($"The forge's: {forge.Pattern}");

                    class Item(string name, int power)
                    {
                        public string Name { get; } = name;
                        public int Power { get; private set; } = power;

                        public void Improve(int amount) => Power += amount;

                        public string Describe() => $"{Name} ({Power} damage)";

                        public Item Copy() => new Item(Name, Power);
                    }

                    class Forge
                    {
                        private readonly Item _pattern = new Item("iron sword", 9);

                        public string Pattern => _pattern.Describe();

                        public Item Sell() => _pattern.Copy();
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this project, who owns the ledger?",
                null,
                ["The code at the top, which makes it and passes it to the hero", "The hero, because she writes in it", "The forge, because it takes the gold", "Every object that has gold"],
                0,
                "The ledger is a dependency. The hero uses it, but the code that made it is in charge of it."),
            new QuizQuestion(
                "Why does the forge hand the buyer pattern.Copy() rather than the pattern?",
                null,
                ["So every buyer gets a sword of their own, and sharpening one never changes the pattern", "Because the pattern is private, and private objects can't be passed on", "Because Copy is faster than passing a reference", "So the forge can sell the same item twice"],
                0,
                "The pattern is the forge's, and it must stay as it is for the next buyer. A copy can change on its own."),
            new QuizQuestion(
                "When the hero equips a new sword from her bag, where does her old one go?",
                null,
                ["Into the bag, in the slot the new sword left empty", "Nowhere: it's destroyed", "To the forge", "It stays equipped, next to the new one"],
                0,
                "Equip moves both items, and each still has exactly one place: the new sword in her hand, the old one in her bag."),
            new QuizQuestion(
                "The forge's till can't pay for the spear Ayla is selling. What should happen to the spear?",
                null,
                ["It goes back into Ayla's bag", "The forge keeps it anyway", "It's lost: it was already handed over", "Ayla gets it back, and the forge keeps a copy"],
                0,
                "HandOver took it out of the bag, so the forge must give it back. Otherwise the spear would belong to nobody, and Ayla would lose it for nothing."),
            new QuizQuestion(
                "Why are the item and the bag built and tested before the hero?",
                null,
                ["They need nothing else, so each can be tested on its own before anything leans on it", "C# needs classes declared in that order", "The hero can't hold anything until step 6", "Because the item is the biggest class"],
                0,
                "Building smallest first means each new step stands on tested pieces, so a bug is almost always in what you just added."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.7.c1", "In what order do you build a program made of several objects?", "Smallest first: objects that need nothing else, then the ones that hold them, then the owners, testing each before the next."),
            new RecapCard("2.7.7.c2", "What should you decide for every object before writing the owners?", "Who owns it: who makes it, changes it and lets it go. Every other object asks the owner."),
            new RecapCard("2.7.7.c3", "How do you test the awkward cases?", "With calls chosen on purpose, such as a full bag, a name nobody has or a till with no gold, after working out what each should print."),
        ],
    };
}
