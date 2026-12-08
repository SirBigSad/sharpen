namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.8, Inheritance: families of classes, from the is-a test through base and derived classes, protected,
/// constructors and base(...), virtual and override, calling the base version, abstract and sealed classes, object and
/// ToString, to when not to inherit, ending with a bestiary, for someone who has just met objects working together in
/// unit 2.7. Objects are kept in variables of their own class: unit 2.9 shows a base-class variable holding any kind,
/// so overrides here are seen through the base class's own methods, such as a monster's turn calling its attack.
/// </summary>
internal static class Unit_2_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        IsAFamilyOfClasses(),
        BaseAndDerivedClasses(),
        ProtectedForTheFamily(),
        ConstructorsInAFamily(),
        VirtualAndOverride(),
        CallingTheBaseVersion(),
        AbstractClasses(),
        SealedClasses(),
        ObjectEveryClassesBase(),
        WhenNotToInherit(),
        ProjectTheBestiary(),
    ];

    private static LessonContent IsAFamilyOfClasses() => new()
    {
        LessonId = "2.8.1",
        Concept = """
            Your bestiary is filling up. A goblin has a name and health, takes damage and can describe itself. So does a wolf, and so does a troll. Write a class for each, and you write the same name, the same health and the same TakeDamage three times. Then you find a bug in TakeDamage: health can drop below 0. You fix it in the goblin, forget the troll, and in the middle of a fight the troll shows -6 health.

            **Inheritance** is making a class from an existing one, so it gets all of that class's members and can add its own. You write what every monster has once, in a Monster class. Goblin, Wolf and Troll each inherit from it, and only add what's special about them.

            It fits when one kind of thing is a kind of another: a goblin is a monster. That's called an **is-a relationship**, and saying the sentence out loud is the test. "A wolf is a monster" sounds right, so Wolf can inherit from Monster. "A hero is a sword" sounds wrong: a hero has a sword, which is a has-a relationship, made with a field, as in unit 2.7.

            Think of a field guide to birds. Its first chapter says what's true of every bird: feathers, a beak, eggs. The robin's page doesn't repeat any of that. It only adds what's special about robins, like the red breast. Everything the guide says about birds is still true of robins, because a robin is a bird.

            **A goblin is a monster:**

            ```
            var snag = new Goblin { Name = "Snag" };
            snag.TakeDamage(12);
            snag.Describe();
            snag.StealGold();

            class Monster
            {
                public string Name { get; init; } = "";
                public int Health { get; private set; } = 40;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(Health - amount, 0);
                }

                public void Describe()
                {
                    Console.WriteLine($"{Name}: {Health} health");
                }
            }

            class Goblin : Monster
            {
                public void StealGold()
                {
                    Console.WriteLine($"{Name} snatches 3 gold and cackles.");
                }
            }
            ```

            ```text
            Snag: 28 health
            Snag snatches 3 gold and cackles.
            ```

            **Piece by piece:**

            - `class Monster` is an ordinary class, like the ones since unit 2.1. It holds what every monster has.
            - `class Goblin : Monster` makes Goblin from Monster. Read the colon as "is a": a Goblin is a Monster.
            - Goblin's braces only hold what's new: StealGold. Yet `snag` has a Name, a Health, TakeDamage and Describe, because Goblin got them all from Monster.
            - Inside StealGold, `Name` is the goblin's own name. Inherited members belong to a goblin just as fully as the ones written in its own braces.
            - `new Goblin { Name = "Snag" }` sets the inherited Name with an object initializer, as in lesson 2.4.5.

            **It only goes one way.** A goblin has everything a monster has, but a plain monster doesn't have what a goblin adds. Not every monster steals, so a Monster has no StealGold.

            **The rules:**

            1. Write the new class's name, a colon and the existing class: `class Goblin : Monster`.
            2. The new class gets every member of the existing one, without writing them again.
            3. Put only what's new inside its braces.
            4. Inherit only when "every X is a Y" is true.

            **Common mistakes:**

            - Using a goblin's member on a plain monster: `new Monster().StealGold()` is **CS1061**, 'Monster' does not contain a definition for 'StealGold'. Make a Goblin instead, or, if every monster should have the member, move it up into Monster.
            - Inheriting just to borrow code when the sentence fails, as in `class Hero : Sword` to get the sword's Damage. It compiles, but now a hero is a sword: it can be sharpened and sold at the smithy. Lesson 2.8.10 looks at when not to inherit.
            """,
        UnderTheHood = """
            When new makes a goblin, it sets aside room for every field the goblin has: the ones Monster declares, such as the backing fields of Name and Health, and any that Goblin adds. One object holds them all. There's no separate monster object hidden inside; a goblin is one object that also has Monster's fields.

            Methods aren't copied. There's one TakeDamage in the compiled program, written in Monster, and it runs for monsters and goblins alike. That's the real win: fix a bug in TakeDamage once, and every kind of monster has the fix.

            Inheritance is everywhere in .NET. Every class you've written already inherits from one class, even without a colon; lesson 2.8.9 says which. And in Part 5, most of the scripts you write for Unity will be classes that inherit from one of Unity's own classes, which is how a dozen lines of yours become something Unity knows how to run.
            """,
        Examples =
        [
            new WorkedExample(
                "A goblin is a monster",
                """
                var snag = new Goblin { Name = "Snag" };
                snag.TakeDamage(12);
                snag.Describe();
                snag.StealGold();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Goblin : Monster
                {
                    public void StealGold()
                    {
                        Console.WriteLine($"{Name} snatches 3 gold and cackles.");
                    }
                }
                """,
                """
                This prints `Snag: 28 health` and then `Snag snatches 3 gold and cackles.`

                Line 1 makes a Goblin and sets its Name. Goblin doesn't declare Name, but it inherits it from Monster, so the object initializer can set it. Line 2 calls TakeDamage, which is also Monster's: 40 - 12 leaves 28. Line 3 calls Monster's Describe. Only line 4 uses something Goblin wrote itself.

                Read the class line as a sentence: `class Goblin : Monster`, a goblin is a monster.

                **Try this:** add a line that makes a plain monster, `var blob = new Monster { Name = "Blob" };`, and call `blob.StealGold();`. Read the error, then take the line out again.
                """),
            new WorkedExample(
                "Two kinds, one set of rules",
                """
                var grey = new Wolf { Name = "Grey" };
                var snag = new Goblin { Name = "Snag" };
                grey.Howl();
                snag.StealGold();
                grey.TakeDamage(15);
                snag.TakeDamage(50);
                grey.Describe();
                snag.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Wolf : Monster
                {
                    public void Howl()
                    {
                        Console.WriteLine($"{Name} howls, and the forest goes quiet.");
                    }
                }

                class Goblin : Monster
                {
                    public void StealGold()
                    {
                        Console.WriteLine($"{Name} snatches 3 gold and cackles.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey howls, and the forest goes quiet.
                Snag snatches 3 gold and cackles.
                Grey: 25 health
                Snag: 0 health
                ```

                Wolf and Goblin both inherit from Monster, so both have a Name, a Health, TakeDamage and Describe, written once. Each adds one thing of its own: wolves howl and goblins steal.

                The goblin takes 50 damage from 40 health. The rule in TakeDamage keeps its health at 0 instead of -10, and that one rule protects wolves and goblins alike, and every kind of monster you add later.

                **Try this:** add a third kind, `class Rat : Monster`, with a method Squeak, and make a rat that squeaks and takes 5 damage. You only write the squeak.
                """),
            new WorkedExample(
                "What a goblin adds",
                """
                var snag = new Goblin { Name = "Snag" };
                snag.StealGold(3);
                snag.StealGold(4);
                snag.Describe();
                Console.WriteLine($"{snag.Name} carries {snag.Gold} gold.");

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Goblin : Monster
                {
                    public int Gold { get; private set; }

                    public void StealGold(int amount)
                    {
                        Gold += amount;
                        Console.WriteLine($"{Name} steals {amount} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Snag steals 3 gold.
                Snag steals 4 gold.
                Snag: 40 health
                Snag carries 7 gold.
                ```

                A goblin can add state as well as behaviour. Gold is a property only goblins have, and StealGold changes it. The last line reads two properties through the same object: Name, which came from Monster, and Gold, which Goblin added. From outside, you can't tell which class wrote which.

                **Try this:** make a plain `Monster` and try to read its Gold. It doesn't have one: CS1061.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var flit = new Bat { Name = "Flit" };
                flit.TakeDamage(15);
                flit.Screech();
                flit.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Bat : Monster
                {
                    public void Screech()
                    {
                        Console.WriteLine($"{Name} screeches!");
                    }
                }
                """,
                "What does this print?",
                ["Flit screeches! / Flit: 25 health", "Error CS1061: Bat has no TakeDamage", "Flit screeches! / Flit: 40 health", "Error: Bat can't use Name, because Monster declares it"],
                0,
                "Bat inherits Name, Health, TakeDamage and Describe from Monster. TakeDamage takes 15 from 40, so Describe shows 25 after the screech."),
            new PredictQuestion(
                """
                var blob = new Monster { Name = "Blob" };
                blob.Screech();

                class Monster
                {
                    public string Name { get; init; } = "";
                }

                class Bat : Monster
                {
                    public void Screech()
                    {
                        Console.WriteLine($"{Name} screeches!");
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS1061: a Monster has no Screech; only bats do", "It prints Blob screeches!", "It prints nothing", "Error: Bat must be made before Monster"],
                0,
                "Inheritance goes one way. A bat has everything a monster has, but a plain monster doesn't get what Bat adds."),
            new PredictQuestion(
                """
                var grey = new Wolf { Name = "Grey" };
                var ash = new Wolf { Name = "Ash" };
                grey.TakeDamage(30);
                ash.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Wolf : Monster
                {
                }
                """,
                "What does this print?",
                ["Ash: 40 health", "Ash: 10 health", "Grey: 10 health", "Error: Wolf's braces are empty"],
                0,
                "Health is declared in Monster, but every object still has its own. Hurting Grey changes Grey's Health and leaves Ash's alone. An empty class body is fine: Wolf has everything Monster has."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Join the family",
                Prompt = """
                    This program won't run: Spider has no Name and no Describe. A spider is a monster, so make Spider inherit from Monster. Then it prints:

                    ```text
                    Weaver: 40 health
                    Weaver spins a web across the path.
                    ```
                    """,
                StarterCode = """
                    var weaver = new Spider { Name = "Weaver" };
                    weaver.Describe();
                    weaver.SpinWeb();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Spider
                    {
                        public void SpinWeb()
                        {
                            Console.WriteLine($"{Name} spins a web across the path.");
                        }
                    }
                    """,
                ExpectedOutput = "Weaver: 40 health\nWeaver spins a web across the path.",
                MustContain = ["class Spider : Monster"],
                Hint = "It's one change, on the line that starts the Spider class: a colon and the class to inherit from.",
                Solution = """
                    var weaver = new Spider { Name = "Weaver" };
                    weaver.Describe();
                    weaver.SpinWeb();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Spider : Monster
                    {
                        public void SpinWeb()
                        {
                            Console.WriteLine($"{Name} spins a web across the path.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A rat is a monster",
                Prompt = """
                    Write a class `Monster` with a `Name` property, set with init and starting as `""`, and a method `Describe` that prints the name followed by `lurks in the dark.`. Then write `class Rat : Monster`, with a method `Squeak` that prints the name followed by `squeaks.`. Make a rat called Nibbles, describe it and make it squeak:

                    ```text
                    Nibbles lurks in the dark.
                    Nibbles squeaks.
                    ```
                    """,
                ExpectedOutput = "Nibbles lurks in the dark.\nNibbles squeaks.",
                MustContain = ["class Rat : Monster", "Name = \"Nibbles\""],
                MustNotContain = ["Nibbles lurks", "Nibbles squeaks"],
                Hint = "Monster gets Name and Describe; Rat only gets Squeak. Make the rat with new Rat { Name = \"Nibbles\" }, then call both methods on it.",
                Solution = """
                    var nibbles = new Rat { Name = "Nibbles" };
                    nibbles.Describe();
                    nibbles.Squeak();

                    class Monster
                    {
                        public string Name { get; init; } = "";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} lurks in the dark.");
                        }
                    }

                    class Rat : Monster
                    {
                        public void Squeak()
                        {
                            Console.WriteLine($"{Name} squeaks.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The slime splits",
                Prompt = """
                    Write a class `Monster` with an init `Name`, a `Health` that other code can read but only Monster can change, starting at 30, a method `TakeDamage` that never lets health go below 0, and a method `Describe` that prints the name and health. Then write `class Slime : Monster` with a method `Split` that prints the name followed by `splits in two!`. Make a slime called Ooze, hit it for 12, make it split, and describe it:

                    ```text
                    Ooze splits in two!
                    Ooze: 18 health
                    ```
                    """,
                ExpectedOutput = "Ooze splits in two!\nOoze: 18 health",
                MustContain = ["class Slime : Monster", "TakeDamage(12)"],
                MustNotContain = ["18 health"],
                Hint = "Copy the shape of Monster from the first example, with 30 instead of 40. Slime only needs Split.",
                Solution = """
                    var ooze = new Slime { Name = "Ooze" };
                    ooze.TakeDamage(12);
                    ooze.Split();
                    ooze.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 30;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Slime : Monster
                    {
                        public void Split()
                        {
                            Console.WriteLine($"{Name} splits in two!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Fix it once",
                Prompt = """
                    Wolf and Bear were written by copying one class into the other, and Bear's copy of TakeDamage lost its rule, so Bruno ends on -10 health. Write a class `Monster` that holds `Name`, `Health`, `TakeDamage` (with the rule) and `Describe` once. Make Wolf and Bear inherit from it, and delete their copies, so each keeps only its own Howl or Roar. Then it prints:

                    ```text
                    Grey howls.
                    Bruno roars.
                    Grey: 0 health
                    Bruno: 0 health
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf { Name = "Grey" };
                    var bruno = new Bear { Name = "Bruno" };
                    grey.Howl();
                    bruno.Roar();
                    grey.TakeDamage(50);
                    bruno.TakeDamage(50);
                    grey.Describe();
                    bruno.Describe();

                    class Wolf
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }

                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls.");
                        }
                    }

                    class Bear
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }

                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey howls.\nBruno roars.\nGrey: 0 health\nBruno: 0 health",
                MustContain = ["class Monster", "class Wolf : Monster", "class Bear : Monster"],
                MustNotContain = ["Health -= amount"],
                Hint = "Move Wolf's Name, Health, TakeDamage and Describe into a new class Monster: Wolf's copy is the one with the rule. Then delete those members from both Wolf and Bear.",
                Solution = """
                    var grey = new Wolf { Name = "Grey" };
                    var bruno = new Bear { Name = "Bruno" };
                    grey.Howl();
                    bruno.Roar();
                    grey.TakeDamage(50);
                    bruno.TakeDamage(50);
                    grey.Describe();
                    bruno.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls.");
                        }
                    }

                    class Bear : Monster
                    {
                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the haunted crypt",
                Prompt = """
                    Without looking back, write a class `Monster` with an init `Name` and a method `Describe` that prints the name followed by `blocks the way.`. Then write two classes that inherit from it: `Ghost`, with a method `Wail` that prints the name followed by `wails.`, and `Skeleton`, with a method `Rattle` that prints the name followed by `rattles its bones.`. Make a ghost called Mournful and a skeleton called Clatter, and call each one's two methods:

                    ```text
                    Mournful blocks the way.
                    Mournful wails.
                    Clatter blocks the way.
                    Clatter rattles its bones.
                    ```
                    """,
                ExpectedOutput = "Mournful blocks the way.\nMournful wails.\nClatter blocks the way.\nClatter rattles its bones.",
                MustContain = ["class Ghost : Monster", "class Skeleton : Monster"],
                MustNotContain = ["Mournful wails", "Clatter rattles"],
                Hint = "Describe goes in Monster, once. Each of the other two classes holds one method, and inherits the rest.",
                Solution = """
                    var mournful = new Ghost { Name = "Mournful" };
                    var clatter = new Skeleton { Name = "Clatter" };
                    mournful.Describe();
                    mournful.Wail();
                    clatter.Describe();
                    clatter.Rattle();

                    class Monster
                    {
                        public string Name { get; init; } = "";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} blocks the way.");
                        }
                    }

                    class Ghost : Monster
                    {
                        public void Wail()
                        {
                            Console.WriteLine($"{Name} wails.");
                        }
                    }

                    class Skeleton : Monster
                    {
                        public void Rattle()
                        {
                            Console.WriteLine($"{Name} rattles its bones.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A potion is an item",
                Prompt = """
                    Inheritance isn't only for monsters. Write a class `Item` with two init properties, `Name` (starting as `""`) and `Price`, and a method `Describe` that prints the name and price. Then write `class Potion : Item`, which adds an init property `Healing` and a method `Drink`. Make a potion with one object initializer that sets all three properties, then describe it and drink it:

                    ```text
                    Red tonic: 12 gold
                    You drink: Red tonic. +25 health.
                    ```
                    """,
                ExpectedOutput = "Red tonic: 12 gold\nYou drink: Red tonic. +25 health.",
                MustContain = ["class Potion : Item", "Healing = 25"],
                MustNotContain = ["Red tonic: 12", "+25 health"],
                Hint = "One initializer can set inherited properties and new ones together: new Potion { Name = ..., Price = ..., Healing = ... }.",
                Solution = """
                    var tonic = new Potion { Name = "Red tonic", Price = 12, Healing = 25 };
                    tonic.Describe();
                    tonic.Drink();

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold");
                        }
                    }

                    class Potion : Item
                    {
                        public int Healing { get; init; }

                        public void Drink()
                        {
                            Console.WriteLine($"You drink: {Name}. +{Healing} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The ranger's arrows",
                Prompt = """
                    The code at the top makes a Ranger, but there's no such class yet. Add `class Ranger : Hero`, with a property `Arrows` that other code can read but only Ranger can change, starting at 3, and a method `Shoot`. When there's an arrow left, Shoot uses it up and prints the name, `looses an arrow.` and how many are left; when there isn't, it prints the name followed by `is out of arrows!`. Then the program prints:

                    ```text
                    Wren, ready for adventure.
                    Wren looses an arrow. 2 left.
                    Wren looses an arrow. 1 left.
                    Wren looses an arrow. 0 left.
                    Wren is out of arrows!
                    ```
                    """,
                StarterCode = """
                    var wren = new Ranger { Name = "Wren" };
                    wren.Describe();
                    wren.Shoot();
                    wren.Shoot();
                    wren.Shoot();
                    wren.Shoot();

                    class Hero
                    {
                        public string Name { get; init; } = "";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, ready for adventure.");
                        }
                    }
                    """,
                ExpectedOutput = "Wren, ready for adventure.\nWren looses an arrow. 2 left.\nWren looses an arrow. 1 left.\nWren looses an arrow. 0 left.\nWren is out of arrows!",
                MustContain = ["class Ranger : Hero", "Arrows"],
                MustNotContain = ["2 left"],
                Hint = "Arrows is { get; private set; } = 3. In Shoot, a guard clause (lesson 1.12.5) handles the empty quiver first.",
                Solution = """
                    var wren = new Ranger { Name = "Wren" };
                    wren.Describe();
                    wren.Shoot();
                    wren.Shoot();
                    wren.Shoot();
                    wren.Shoot();

                    class Hero
                    {
                        public string Name { get; init; } = "";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, ready for adventure.");
                        }
                    }

                    class Ranger : Hero
                    {
                        public int Arrows { get; private set; } = 3;

                        public void Shoot()
                        {
                            if (Arrows == 0)
                            {
                                Console.WriteLine($"{Name} is out of arrows!");
                                return;
                            }

                            Arrows--;
                            Console.WriteLine($"{Name} looses an arrow. {Arrows} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The goblin raid",
                Prompt = """
                    Write a class `Monster` with an init `Name`, a `Health` starting at 30 that only Monster can change, a `TakeDamage` that never goes below 0, a computed property `IsDefeated` that's true at 0 health, and a `Describe` that prints the name and health.

                    Then write `class Goblin : Monster` with a `Gold` property, starting at 0, that only Goblin can change, and a method `Steal` that takes an amount. A defeated goblin prints the name followed by `can't steal anything now.`; otherwise it adds the gold and prints how much it stole and how much is in its pouch.

                    Make a goblin called Snag. It steals 4 gold, then 6. Then hit it for 12 and describe it, again and again with a while loop, until it's defeated. Then it tries to steal 5, and you take its gold:

                    ```text
                    Snag steals 4 gold (4 in its pouch).
                    Snag steals 6 gold (10 in its pouch).
                    Snag: 18 health
                    Snag: 6 health
                    Snag: 0 health
                    Snag can't steal anything now.
                    You take 10 gold from Snag.
                    ```
                    """,
                ExpectedOutput = "Snag steals 4 gold (4 in its pouch).\nSnag steals 6 gold (10 in its pouch).\nSnag: 18 health\nSnag: 6 health\nSnag: 0 health\nSnag can't steal anything now.\nYou take 10 gold from Snag.",
                MustContain = ["class Goblin : Monster", "while", "IsDefeated"],
                MustNotContain = ["18 health", "10 gold from"],
                Hint = "Goblin's Steal can use IsDefeated, because Goblin inherits it. The loop's condition is !snag.IsDefeated, and the last line reads snag.Gold.",
                Solution = """
                    var snag = new Goblin { Name = "Snag" };
                    snag.Steal(4);
                    snag.Steal(6);

                    while (!snag.IsDefeated)
                    {
                        snag.TakeDamage(12);
                        snag.Describe();
                    }

                    snag.Steal(5);
                    Console.WriteLine($"You take {snag.Gold} gold from {snag.Name}.");

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 30;
                        public bool IsDefeated => Health == 0;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Goblin : Monster
                    {
                        public int Gold { get; private set; }

                        public void Steal(int amount)
                        {
                            if (IsDefeated)
                            {
                                Console.WriteLine($"{Name} can't steal anything now.");
                                return;
                            }

                            Gold += amount;
                            Console.WriteLine($"{Name} steals {amount} gold ({Gold} in its pouch).");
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
                Prompt = "This should print `Grey howls at the moon.`, but Sharpen reports **CS1061**: 'Monster' does not contain a definition for 'Howl'. Grey was made from the wrong class. Fix it.",
                BrokenCode = """
                    var grey = new Monster { Name = "Grey" };
                    grey.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey howls at the moon.",
                Hint = "Howl is written in Wolf. A wolf is a monster, but a plain monster isn't a wolf.",
                Solution = """
                    var grey = new Wolf { Name = "Grey" };
                    grey.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does class Goblin : Monster mean?",
                null,
                ["Goblin gets every member of Monster and can add its own", "Monster gets every member of Goblin", "Goblin and Monster are two names for the same class", "Every goblin holds a monster in a field"],
                0,
                "The colon makes Goblin from Monster. A goblin is a monster: it has all of Monster's members, plus whatever Goblin adds."),
            new QuizQuestion(
                "Which of these is an is-a relationship, where inheritance could fit?",
                null,
                ["A wolf is a beast", "A hero is a sword", "A backpack is a potion", "An inn is a bed"],
                0,
                "Every wolf really is a beast. A hero has a sword, a backpack holds potions and an inn has beds: those are has-a relationships, made with fields."),
            new QuizQuestion(
                "Which call doesn't compile?",
                """
                var blob = new Monster();
                var flit = new Bat();

                class Monster
                {
                    public void Describe() => Console.WriteLine("A monster.");
                }

                class Bat : Monster
                {
                    public void Screech() => Console.WriteLine("Screech!");
                }
                """,
                ["blob.Screech();", "flit.Screech();", "flit.Describe();", "blob.Describe();"],
                0,
                "A bat has Describe, inherited, and Screech, its own. A plain monster only has Describe, so blob.Screech() is CS1061."),
            new QuizQuestion(
                "Why write the members every monster shares once, in a class the others inherit from, instead of copying them?",
                null,
                ["A fix or change is made in one place, and every kind of monster gets it", "The program runs twice as fast", "Copied members don't compile in C#", "The objects then need no memory for those fields"],
                0,
                "Copies drift apart: fix one, and the others keep the bug. Inherited members are written once, so every kind shares the same code."),
            new QuizQuestion(
                "Two wolves are made from class Wolf : Monster, and Monster declares Health. How many Health values are there?",
                null,
                ["Two: each wolf has its own", "One, shared by both, because it's declared in Monster", "None: Wolf can't have Monster's properties", "Three: one in Monster and one in each wolf"],
                0,
                "Inherited fields and properties belong to each object, just like the class's own. Every wolf has room for its own Health."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.1.c1", "What is inheritance?", "Making a class from an existing one, as in class Goblin : Monster, so it gets all of that class's members and can add its own."),
            new RecapCard("2.8.1.c2", "What test tells you inheritance might fit?", "The is-a sentence. If \"every goblin is a monster\" is true, Goblin can inherit from Monster."),
            new RecapCard("2.8.1.c3", "Can a plain Monster use a member that only Goblin adds?", "No. Inheritance goes one way: a goblin has everything a monster has, but not the other way round. It's CS1061."),
        ],
    };

    private static LessonContent BaseAndDerivedClasses() => new()
    {
        LessonId = "2.8.2",
        Concept = """
            A family of classes has two roles, and each has a name.

            The **base class** is the class another one inherits from: the one after the colon. The **derived class** is the one that inherits. In `class Goblin : Monster`, Monster is the base class and Goblin is a derived class: Goblin is derived from Monster. You'll also meet other names for the same two roles: parent and child class, or superclass and subclass.

            Names matter because families grow. Emberfall groups its enemies into families that share rules: beasts leave pelts, never gold, and the undead never flee. A wolf is a beast, and a beast is a monster. So Beast can be derived from Monster, and Wolf derived from Beast. Beast is then both at once: a derived class of Monster, and the base class of Wolf.

            Think of the way living things are sorted. A wolf is a mammal, and a mammal is an animal. Everything true of every animal is true of mammals, and everything true of mammals is true of wolves.

            **A family three levels deep:**

            ```
            var grey = new Wolf { Name = "Grey" };
            grey.Describe();
            grey.ShowLoot();
            grey.Howl();

            class Monster
            {
                public string Name { get; init; } = "";

                public void Describe()
                {
                    Console.WriteLine($"{Name} watches you from the trees.");
                }
            }

            class Beast : Monster
            {
                public void ShowLoot()
                {
                    Console.WriteLine($"{Name} can be skinned for a pelt.");
                }
            }

            class Wolf : Beast
            {
                public void Howl()
                {
                    Console.WriteLine($"{Name} howls at the moon.");
                }
            }
            ```

            ```text
            Grey watches you from the trees.
            Grey can be skinned for a pelt.
            Grey howls at the moon.
            ```

            **Piece by piece:**

            - Monster is Beast's base class, and Beast is derived from Monster.
            - `class Wolf : Beast` makes Beast the base class of Wolf. Beast plays both roles.
            - Wolf gets everything Beast has, and Beast has everything Monster has. So a wolf has Name and Describe from Monster, ShowLoot from Beast, and Howl of its own.

            **Families are trees.** One base class can have many derived classes: Bear can be derived from Beast too, and Skeleton from an Undead class beside Beast. Drawn out, the family is a **class hierarchy**: a tree with the base class at the top and the classes derived from it below.

            ```text
            Monster
              Beast
                Wolf
                Bear
              Undead
                Skeleton
            ```

            **The rules:**

            1. The class after the colon is the base class; the class being written is the derived class.
            2. A class has one base class, never two.
            3. A base class can have as many derived classes as you like.
            4. A derived class can be the base of another, and each level gets everything above it.
            5. Members flow down the tree, never up or sideways. A bear has no Howl: Howl is in Wolf, which is beside Bear, not above it.

            **Common mistakes:**

            - Two base classes, as in `class Werewolf : Wolf, Hero`: **CS1721**, Class 'Werewolf' cannot have multiple base classes: 'Wolf' and 'Hero'. Pick the one that passes the is-a test. Unit 2.10 shows how a class can promise the abilities of several families.
            - A circle, as in `class Beast : Wolf` while Wolf is derived from Beast: **CS0146**. A class can't be above itself in its own tree.
            - Using a sibling's member: `bruno.Howl()` on a Bear is **CS1061**, 'Bear' does not contain a definition for 'Howl'. If every beast should howl, move Howl up into Beast.
            """,
        UnderTheHood = """
            When you write `grey.Describe()`, the compiler looks for Describe in Wolf. It isn't there, so it looks in Wolf's base class, Beast. Not there either, so it looks in Monster, and finds it. The search goes up the tree, one base class at a time, and never down. That's why a wolf can use Monster's members, but a plain monster can't use Wolf's.

            Why only one base class? If Werewolf could inherit from both Wolf and Hero, and both had a Describe, which one would a werewolf get? Some languages allow two base classes and need extra rules for that clash. C# keeps it simple: one base class, so every member has exactly one place it came from.

            A family can be as deep as you like, but every level is one more class a reader must keep in their head to know what an object can do. Good families are usually two or three levels deep. Lesson 2.8.10 looks at families that have grown too big.
            """,
        Examples =
        [
            new WorkedExample(
                "A family three levels deep",
                """
                var grey = new Wolf { Name = "Grey" };
                grey.Describe();
                grey.ShowLoot();
                grey.Howl();

                class Monster
                {
                    public string Name { get; init; } = "";

                    public void Describe()
                    {
                        Console.WriteLine($"{Name} watches you from the trees.");
                    }
                }

                class Beast : Monster
                {
                    public void ShowLoot()
                    {
                        Console.WriteLine($"{Name} can be skinned for a pelt.");
                    }
                }

                class Wolf : Beast
                {
                    public void Howl()
                    {
                        Console.WriteLine($"{Name} howls at the moon.");
                    }
                }
                """,
                """
                This prints `Grey watches you from the trees.`, `Grey can be skinned for a pelt.` and `Grey howls at the moon.`

                Each method comes from a different level. Describe is Monster's, two levels up. ShowLoot is Beast's, one level up. Howl is Wolf's own. The wolf has all three, because each class gets everything its base class has, including what that class inherited.

                **Try this:** add a method Prowl to Monster, and call it on Grey. You didn't touch Beast or Wolf, yet the wolf can prowl.
                """),
            new WorkedExample(
                "Two branches",
                """
                var grey = new Wolf { Name = "Grey" };
                var bruno = new Bear { Name = "Bruno" };
                var clatter = new Skeleton { Name = "Clatter" };

                grey.Howl();
                grey.ShowLoot();
                bruno.Maul();
                bruno.ShowLoot();
                clatter.Rattle();
                clatter.Rise();

                class Monster
                {
                    public string Name { get; init; } = "";
                }

                class Beast : Monster
                {
                    public void ShowLoot()
                    {
                        Console.WriteLine($"{Name} can be skinned for a pelt.");
                    }
                }

                class Undead : Monster
                {
                    public void Rise()
                    {
                        Console.WriteLine($"{Name} rises again. The undead never flee.");
                    }
                }

                class Wolf : Beast
                {
                    public void Howl()
                    {
                        Console.WriteLine($"{Name} howls at the moon.");
                    }
                }

                class Bear : Beast
                {
                    public void Maul()
                    {
                        Console.WriteLine($"{Name} swipes with heavy claws.");
                    }
                }

                class Skeleton : Undead
                {
                    public void Rattle()
                    {
                        Console.WriteLine($"{Name} rattles its bones.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey howls at the moon.
                Grey can be skinned for a pelt.
                Bruno swipes with heavy claws.
                Bruno can be skinned for a pelt.
                Clatter rattles its bones.
                Clatter rises again. The undead never flee.
                ```

                This is the tree from the Concept. Monster has two derived classes, Beast and Undead, and each of those has its own. The family rule lives in the family's class: every beast can be skinned, written once in Beast, and every undead can rise, written once in Undead.

                The skeleton has no ShowLoot. It's a monster, but it isn't a beast, so nothing it inherits from includes ShowLoot.

                **Try this:** add `class Ghoul : Undead` with a method of its own, and make a ghoul rise.
                """),
            new WorkedExample(
                "Every level adds a property",
                """
                var bow = new Longbow { Name = "Ash longbow", Price = 40, Damage = 9 };
                bow.Describe();
                bow.ShowDamage();
                bow.Draw();

                class Item
                {
                    public string Name { get; init; } = "";
                    public int Price { get; init; }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Price} gold");
                    }
                }

                class Weapon : Item
                {
                    public int Damage { get; init; }

                    public void ShowDamage()
                    {
                        Console.WriteLine($"Hits for {Damage}.");
                    }
                }

                class Longbow : Weapon
                {
                    public void Draw()
                    {
                        Console.WriteLine($"You draw the {Name}. Range: far.");
                    }
                }
                """,
                """
                This prints `Ash longbow: 40 gold`, `Hits for 9.` and `You draw the Ash longbow. Range: far.`

                Item is the base class of Weapon, and Weapon is the base class of Longbow. Name and Price come from Item, Damage from Weapon. One object initializer sets all three, because a longbow has every property of every level above it.

                **Try this:** add `class Dagger : Weapon` beside Longbow, and make a dagger worth 8 gold that hits for 4. Dagger needs no code of its own to be described.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bruno = new Bear { Name = "Bruno" };
                bruno.ShowLoot();
                bruno.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";

                    public void Describe()
                    {
                        Console.WriteLine($"{Name} blocks the path.");
                    }
                }

                class Beast : Monster
                {
                    public void ShowLoot()
                    {
                        Console.WriteLine($"{Name} can be skinned for a pelt.");
                    }
                }

                class Bear : Beast
                {
                }
                """,
                "What does this print?",
                ["Bruno can be skinned for a pelt. / Bruno blocks the path.", "Error CS1061: Bear has no ShowLoot", "Bruno blocks the path. / Bruno can be skinned for a pelt.", "Error: Bear's braces are empty"],
                0,
                "Bear gets ShowLoot from Beast and Describe from Monster, two levels up. The calls run in the order they're written."),
            new PredictQuestion(
                """
                var bruno = new Bear { Name = "Bruno" };
                bruno.Howl();

                class Monster
                {
                    public string Name { get; init; } = "";
                }

                class Beast : Monster
                {
                }

                class Wolf : Beast
                {
                    public void Howl() => Console.WriteLine($"{Name} howls.");
                }

                class Bear : Beast
                {
                }
                """,
                "What happens when you run this?",
                ["Error CS1061: Bear has no Howl, because Howl is in Wolf, beside Bear, not above it", "It prints Bruno howls.", "It prints nothing", "Error CS1721: Bear and Wolf share a base class"],
                0,
                "Members flow down the tree. Bear inherits from Beast and Monster, and neither has Howl. Sharing a base class with Wolf gives Bear nothing of Wolf's."),
            new PredictQuestion(
                """
                class Fighter
                {
                }

                class Caster
                {
                }

                class Spellblade : Fighter, Caster
                {
                }
                """,
                "What does the compiler say?",
                ["Error CS1721: a class can't have two base classes", "Nothing: Spellblade gets both classes' members", "Warning CS1721, and Caster is ignored", "Error CS0146: the classes form a circle"],
                0,
                "C# allows one base class. Writing two classes after the colon is CS1721."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Another beast",
                Prompt = """
                    The code at the top makes a Boar, but there's no Boar class. A boar is a beast. Add `class Boar`, derived from Beast, with a method `Charge` that prints the name followed by `charges, head down!`, so the program prints:

                    ```text
                    Tusk can be skinned for a pelt.
                    Tusk charges, head down!
                    ```
                    """,
                StarterCode = """
                    var tusk = new Boar { Name = "Tusk" };
                    tusk.ShowLoot();
                    tusk.Charge();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }
                    """,
                ExpectedOutput = "Tusk can be skinned for a pelt.\nTusk charges, head down!",
                MustContain = ["class Boar : Beast"],
                MustNotContain = ["Tusk charges"],
                Hint = "Beast is the base class you want, so it goes after the colon. Boar only needs Charge.",
                Solution = """
                    var tusk = new Boar { Name = "Tusk" };
                    tusk.ShowLoot();
                    tusk.Charge();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Boar : Beast
                    {
                        public void Charge()
                        {
                            Console.WriteLine($"{Name} charges, head down!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Three levels of undead",
                Prompt = """
                    Write three classes. `Monster` has an init `Name` and a method `Describe` that prints the name followed by `blocks the way.`. `Undead`, derived from Monster, has a method `Rise` that prints the name followed by `rises again.`. `Ghost`, derived from Undead, has a method `Wail` that prints the name followed by `wails.`. Make a ghost called Mournful and call all three methods:

                    ```text
                    Mournful blocks the way.
                    Mournful rises again.
                    Mournful wails.
                    ```
                    """,
                ExpectedOutput = "Mournful blocks the way.\nMournful rises again.\nMournful wails.",
                MustContain = ["class Undead : Monster", "class Ghost : Undead"],
                MustNotContain = ["Mournful wails", "Mournful rises"],
                Hint = "Each class holds one method. Ghost's base class is Undead, and Undead's is Monster, so a ghost has all three.",
                Solution = """
                    var mournful = new Ghost { Name = "Mournful" };
                    mournful.Describe();
                    mournful.Rise();
                    mournful.Wail();

                    class Monster
                    {
                        public string Name { get; init; } = "";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} blocks the way.");
                        }
                    }

                    class Undead : Monster
                    {
                        public void Rise()
                        {
                            Console.WriteLine($"{Name} rises again.");
                        }
                    }

                    class Ghost : Undead
                    {
                        public void Wail()
                        {
                            Console.WriteLine($"{Name} wails.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The right family",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**: 'Wolf' does not contain a definition for 'ShowLoot'. A wolf is a beast, but its class says it's only a monster. Give Wolf the right base class, so it prints:

                    ```text
                    Grey can be skinned for a pelt.
                    Grey howls at the moon.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf { Name = "Grey" };
                    grey.ShowLoot();
                    grey.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey can be skinned for a pelt.\nGrey howls at the moon.",
                MustContain = ["class Wolf : Beast"],
                Hint = "ShowLoot is in Beast. For a wolf to have it, Beast must be above Wolf in the tree.",
                Solution = """
                    var grey = new Wolf { Name = "Grey" };
                    grey.ShowLoot();
                    grey.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Wolf : Beast
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Character, hero, guardian",
                Prompt = """
                    Write three classes. `Character` has an init `Name` and a method `Introduce` that prints `I am` and the name. `Hero`, derived from Character, has an init `Level` and a method `ShowLevel`. `Guardian`, derived from Hero, has a method `Taunt`. Make a guardian called Bram at level 4, and call all three methods:

                    ```text
                    I am Bram.
                    Bram is level 4.
                    Bram bangs a shield: "Face me!"
                    ```
                    """,
                ExpectedOutput = "I am Bram.\nBram is level 4.\nBram bangs a shield: \"Face me!\"",
                MustContain = ["class Hero : Character", "class Guardian : Hero", "Level = 4"],
                MustNotContain = ["Bram is level", "I am Bram"],
                Hint = "One initializer sets Name, from Character, and Level, from Hero. The quotes inside Taunt's string need escape sequences, \\\" (lesson 1.9.9).",
                Solution = """
                    var bram = new Guardian { Name = "Bram", Level = 4 };
                    bram.Introduce();
                    bram.ShowLevel();
                    bram.Taunt();

                    class Character
                    {
                        public string Name { get; init; } = "";

                        public void Introduce()
                        {
                            Console.WriteLine($"I am {Name}.");
                        }
                    }

                    class Hero : Character
                    {
                        public int Level { get; init; }

                        public void ShowLevel()
                        {
                            Console.WriteLine($"{Name} is level {Level}.");
                        }
                    }

                    class Guardian : Hero
                    {
                        public void Taunt()
                        {
                            Console.WriteLine($"{Name} bangs a shield: \"Face me!\"");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two branches",
                Prompt = """
                    Without looking back, write a class `Monster` with an init `Name`, and two classes derived from it: `Beast`, with a method `ShowLoot` that prints the name followed by `can be skinned for a pelt.`, and `Undead`, with a method `Rise` that prints the name followed by `rises again.`. Then derive `Wolf` from Beast, with a method `Howl`, and `Skeleton` from Undead, with a method `Rattle`. Make Grey the wolf and Clatter the skeleton:

                    ```text
                    Grey howls.
                    Grey can be skinned for a pelt.
                    Clatter rattles its bones.
                    Clatter rises again.
                    ```
                    """,
                ExpectedOutput = "Grey howls.\nGrey can be skinned for a pelt.\nClatter rattles its bones.\nClatter rises again.",
                MustContain = ["class Beast : Monster", "class Undead : Monster", "class Wolf : Beast", "class Skeleton : Undead"],
                MustNotContain = ["Grey howls", "Clatter rises"],
                Hint = "Draw the tree first: Monster at the top, Beast and Undead under it, Wolf under Beast and Skeleton under Undead. Each class holds one method.",
                Solution = """
                    var grey = new Wolf { Name = "Grey" };
                    var clatter = new Skeleton { Name = "Clatter" };
                    grey.Howl();
                    grey.ShowLoot();
                    clatter.Rattle();
                    clatter.Rise();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Undead : Monster
                    {
                        public void Rise()
                        {
                            Console.WriteLine($"{Name} rises again.");
                        }
                    }

                    class Wolf : Beast
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls.");
                        }
                    }

                    class Skeleton : Undead
                    {
                        public void Rattle()
                        {
                            Console.WriteLine($"{Name} rattles its bones.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The armoury",
                Prompt = """
                    Write a family of items. `Item` has init properties `Name` and `Price`, and a method `Describe` that prints the name and price. Two classes are derived from it: `Weapon`, with an init `Damage` and a method `ShowDamage`, and `Armour`, with an init `Block` and a method `ShowBlock`. `Sword` is derived from Weapon, with a method `Parry`. Make an iron sword (30 gold, 9 damage) and a leather coat (18 gold, 3 block), and call every method each one has:

                    ```text
                    Iron sword: 30 gold
                    Hits for 9.
                    You parry with the Iron sword.
                    Leather coat: 18 gold
                    Blocks 3.
                    ```
                    """,
                ExpectedOutput = "Iron sword: 30 gold\nHits for 9.\nYou parry with the Iron sword.\nLeather coat: 18 gold\nBlocks 3.",
                MustContain = ["class Weapon : Item", "class Armour : Item", "class Sword : Weapon"],
                MustNotContain = ["Hits for 9", "Blocks 3"],
                Hint = "The leather coat is a plain Armour; the sword is a Sword. The sword has three methods to call, and the coat two.",
                Solution = """
                    var sword = new Sword { Name = "Iron sword", Price = 30, Damage = 9 };
                    var coat = new Armour { Name = "Leather coat", Price = 18, Block = 3 };
                    sword.Describe();
                    sword.ShowDamage();
                    sword.Parry();
                    coat.Describe();
                    coat.ShowBlock();

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold");
                        }
                    }

                    class Weapon : Item
                    {
                        public int Damage { get; init; }

                        public void ShowDamage()
                        {
                            Console.WriteLine($"Hits for {Damage}.");
                        }
                    }

                    class Armour : Item
                    {
                        public int Block { get; init; }

                        public void ShowBlock()
                        {
                            Console.WriteLine($"Blocks {Block}.");
                        }
                    }

                    class Sword : Weapon
                    {
                        public void Parry()
                        {
                            Console.WriteLine($"You parry with the {Name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Up the tree",
                Prompt = """
                    This program won't run: Sharpen reports **CS1061**, 'Bear' does not contain a definition for 'ShowLoot'. ShowLoot was written in Wolf, but every beast can be skinned. Move ShowLoot up into Beast, so wolves and bears share one copy, and the program prints:

                    ```text
                    Grey can be skinned for a pelt.
                    Bruno can be skinned for a pelt.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf { Name = "Grey" };
                    var bruno = new Bear { Name = "Bruno" };
                    grey.ShowLoot();
                    bruno.ShowLoot();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                    }

                    class Wolf : Beast
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Bear : Beast
                    {
                    }
                    """,
                ExpectedOutput = "Grey can be skinned for a pelt.\nBruno can be skinned for a pelt.",
                Hint = "Cut the whole method out of Wolf and paste it inside Beast's braces. Wolf and Bear are both derived from Beast, so both get it.",
                Solution = """
                    var grey = new Wolf { Name = "Grey" };
                    var bruno = new Bear { Name = "Bruno" };
                    grey.ShowLoot();
                    bruno.ShowLoot();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Beast : Monster
                    {
                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} can be skinned for a pelt.");
                        }
                    }

                    class Wolf : Beast
                    {
                    }

                    class Bear : Beast
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunting lodge",
                Prompt = """
                    Write a three-level family. `Monster` has an init `Name`, a `Health` starting at 40 that only Monster can change, a `TakeDamage` that never goes below 0, a computed `IsDefeated`, and a `Describe` that prints the name and health. `Beast`, derived from Monster, has an init `PeltValue` and a method `Skin`: a beast that isn't defeated prints the name followed by `is still alive!`; a defeated one prints what you get. `Wolf`, derived from Beast, has a method `Howl`.

                    Make Grey, a wolf whose pelt is worth 6 gold. It howls and you try to skin it. Then hit it for 15 and describe it, with a while loop, until it's defeated, and skin it again:

                    ```text
                    Grey howls at the moon.
                    Grey is still alive!
                    Grey: 25 health
                    Grey: 10 health
                    Grey: 0 health
                    You skin Grey: a pelt worth 6 gold.
                    ```
                    """,
                ExpectedOutput = "Grey howls at the moon.\nGrey is still alive!\nGrey: 25 health\nGrey: 10 health\nGrey: 0 health\nYou skin Grey: a pelt worth 6 gold.",
                MustContain = ["class Beast : Monster", "class Wolf : Beast", "PeltValue = 6", "while"],
                MustNotContain = ["25 health", "worth 6"],
                Hint = "Skin is in Beast, and it can use IsDefeated and Name, because Beast inherits them from Monster. The wolf's initializer sets Name and PeltValue.",
                Solution = """
                    var grey = new Wolf { Name = "Grey", PeltValue = 6 };
                    grey.Howl();
                    grey.Skin();

                    while (!grey.IsDefeated)
                    {
                        grey.TakeDamage(15);
                        grey.Describe();
                    }

                    grey.Skin();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 40;
                        public bool IsDefeated => Health == 0;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Beast : Monster
                    {
                        public int PeltValue { get; init; }

                        public void Skin()
                        {
                            if (!IsDefeated)
                            {
                                Console.WriteLine($"{Name} is still alive!");
                                return;
                            }

                            Console.WriteLine($"You skin {Name}: a pelt worth {PeltValue} gold.");
                        }
                    }

                    class Wolf : Beast
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.2.d1",
                Prompt = """
                    This should print the lines below, but Sharpen reports **CS1721**: Class 'Werewolf' cannot have multiple base classes: 'Wolf' and 'Hero'. A werewolf is a wolf; it doesn't need Hero for anything it does here. Fix it so it prints:

                    ```text
                    Fenris's bones crack as the moon rises.
                    Fenris howls at the moon.
                    ```
                    """,
                BrokenCode = """
                    var fenris = new Werewolf { Name = "Fenris" };
                    fenris.Transform();
                    fenris.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }

                    class Hero
                    {
                        public int Level { get; init; } = 1;
                    }

                    class Werewolf : Wolf, Hero
                    {
                        public void Transform()
                        {
                            Console.WriteLine($"{Name}'s bones crack as the moon rises.");
                        }
                    }
                    """,
                ExpectedOutput = "Fenris's bones crack as the moon rises.\nFenris howls at the moon.",
                Hint = "A class has one base class. Which one passes the is-a test, and gives Fenris everything the top of the program uses?",
                Solution = """
                    var fenris = new Werewolf { Name = "Fenris" };
                    fenris.Transform();
                    fenris.Howl();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                    }

                    class Wolf : Monster
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }

                    class Hero
                    {
                        public int Level { get; init; } = 1;
                    }

                    class Werewolf : Wolf
                    {
                        public void Transform()
                        {
                            Console.WriteLine($"{Name}'s bones crack as the moon rises.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In class Bear : Beast, which is the base class?",
                null,
                ["Beast", "Bear", "Both of them", "Neither: a base class needs its own keyword"],
                0,
                "The class after the colon is the base class. Bear is the derived class: it inherits from Beast."),
            new QuizQuestion(
                "Fighter and Caster are both classes. What does the compiler say about class Spellblade : Fighter, Caster?",
                null,
                ["Error CS1721: a class can't have two base classes", "Nothing: Spellblade gets both classes' members", "Warning CS1721, and Caster is ignored", "Error CS0146: the classes form a circle"],
                0,
                "C# allows one base class. If both had a member with the same name, there'd be no way to say which one Spellblade gets."),
            new QuizQuestion(
                "Wolf is derived from Beast, and Beast from Monster. Which members does a wolf have?",
                null,
                ["Its own, Beast's and Monster's", "Only its own", "Its own and Beast's, but not Monster's", "Only Monster's"],
                0,
                "Each class gets everything its base class has, and that includes what the base class inherited. So a wolf has every level above it."),
            new QuizQuestion(
                "Wolf and Bear are both derived from Beast, and only Wolf has Howl. Can a bear howl?",
                null,
                ["No: members flow down from base classes, never sideways between classes", "Yes: they're in the same family", "Yes, if Bear is written below Wolf", "Only if Beast is written first in the file"],
                0,
                "Bear gets what's above it: Beast's members and Monster's. Wolf is beside it, so nothing of Wolf's reaches Bear."),
            new QuizQuestion(
                "Beast is derived from Monster, and Wolf is derived from Beast. What is Beast?",
                null,
                ["Both: a derived class of Monster and the base class of Wolf", "Only a base class", "Only a derived class", "Neither, because it's in the middle"],
                0,
                "Base and derived are roles in one relationship. In the middle of a tree, a class plays both."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.2.c1", "What are a base class and a derived class?", "The base class is the one inherited from, after the colon; the derived class is the one that inherits. In class Wolf : Beast, Beast is the base class and Wolf is derived."),
            new RecapCard("2.8.2.c2", "Can a class inherit from two classes at once?", "No. A class has one base class; two classes after the colon is CS1721."),
            new RecapCard("2.8.2.c3", "In Monster, then Beast, then Wolf, which members does a wolf get?", "Everything from every level above it, Beast's and Monster's, plus its own. Nothing comes down from a class beside it."),
        ],
        Words =
        [
            new GlossaryWord("class hierarchy", "A family of classes drawn as a tree: the base class at the top, and the classes derived from it below."),
        ],
    };

    private static LessonContent ProtectedForTheFamily() => new()
    {
        LessonId = "2.8.3",
        Concept = """
            Trolls heal. In the middle of a fight, a troll's wounds close up and its health climbs back. So a Troll class needs a method that raises its Health. But Monster's Health has a private set, so only Monster's own code can change it. Troll is derived from Monster, but it's still a different class, and the compiler refuses:

            ```
            class Troll : Monster
            {
                public void Regenerate()
                {
                    Health += 10;
                }
            }
            ```

            Making the set public would fix the troll and break everything else: any code anywhere could set any monster's health to 9999.

            **protected** is an access modifier in between. A protected member can be used by its own class and by classes derived from it, and by nothing else. It's for the family only.

            Think of an inn. Guests come in through the front door: that's public. The innkeeper's office is private: only the innkeeper goes in. The kitchen door is protected: the innkeeper's whole family can use it, but no guest ever does.

            **A troll that heals:**

            ```
            var gnarl = new Troll { Name = "Gnarl" };
            gnarl.TakeDamage(30);
            gnarl.Regenerate();
            gnarl.Describe();

            class Monster
            {
                public string Name { get; init; } = "";
                public int Health { get; protected set; } = 80;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(Health - amount, 0);
                }

                public void Describe()
                {
                    Console.WriteLine($"{Name}: {Health} health");
                }
            }

            class Troll : Monster
            {
                public void Regenerate()
                {
                    Health += 10;
                    Console.WriteLine($"{Name}'s wounds close up.");
                }
            }
            ```

            ```text
            Gnarl's wounds close up.
            Gnarl: 60 health
            ```

            **Piece by piece:**

            - `{ get; protected set; }`: the get has no modifier of its own, so it's public, like the property. Anyone can read a monster's health. The set is protected, so only Monster and the classes derived from it can change it.
            - In Regenerate, `Health += 10` compiles, because Troll is derived from Monster.
            - The top of the program is outside the family. `gnarl.Health = 9999;` there is still refused.

            **Methods can be protected too.** Often that's better than a protected set. A protected method can keep the base class's rules, so the family can heal a monster but never past its maximum:

            ```
            protected void Heal(int amount)
            {
                Health = Math.Min(Health + amount, MaxHealth);
            }
            ```

            With that, Health can keep its private set, and Troll's Regenerate calls `Heal(10)`. Fields can be protected as well, but keep them private, as in unit 2.2, and give the family a protected property or method instead.

            **The rules:**

            1. public: any code can use it. protected: the class, and every class derived from it, at every level. private: the class only.
            2. Mark a member protected when derived classes need it and other code doesn't.
            3. Code outside the family can't use a protected member, not even through a troll.
            4. Prefer a protected method that keeps the rules over a protected field or set.

            **Common mistakes:**

            - Setting a property whose set is private from a derived class: **CS0272**, The property or indexer 'Monster.Health' cannot be used in this context because the set accessor is inaccessible.
            - Using a private member from a derived class: **CS0122**, 'Monster._rage' is inaccessible due to its protection level. Private means that class only, and a derived class is a different class.
            - Using a protected member from outside the family, as in `gnarl.Heal(10)` at the top of the program: **CS0122** again. Protected members aren't public.
            """,
        UnderTheHood = """
            The compiled program has a name for protected that fits this lesson's title: in the IL (lesson 1.18.1), protected access is called family.

            C# also has two rarer access levels, protected internal and private protected. They only matter once a game's code is split across several projects, which unit 2.16 explains.

            Lesson 2.2.5 said every public member is a promise to the code that uses it. A protected member is a promise too, to every derived class, including ones written later, perhaps by someone else. Change it, and they can all break. So a good base class hands its derived classes only what they need, and prefers methods that keep its rules, such as Heal, to its raw data.

            Protected only opens the door for code written inside the family's classes. The rest of the program sees the same public members it always did. That's why the top of the program can't call `gnarl.Heal(10)`, even though Gnarl is a troll and Troll's own code can.
            """,
        Examples =
        [
            new WorkedExample(
                "A troll that heals",
                """
                var gnarl = new Troll { Name = "Gnarl" };
                gnarl.TakeDamage(30);
                gnarl.Regenerate();
                gnarl.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; protected set; } = 80;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Troll : Monster
                {
                    public void Regenerate()
                    {
                        Health += 10;
                        Console.WriteLine($"{Name}'s wounds close up.");
                    }
                }
                """,
                """
                This prints `Gnarl's wounds close up.` and then `Gnarl: 60 health`.

                The troll starts on 80, takes 30, and regenerates 10. Regenerate can change Health because its set is protected and Troll is in the family.

                **Try this:** change `protected set` back to `private set` and read the error, CS0272. Then try `gnarl.Health = 9999;` at the top with `protected set`: it's refused, because the top of the program isn't in the family.
                """),
            new WorkedExample(
                "A protected method that keeps the rule",
                """
                var gnarl = new Troll { Name = "Gnarl" };
                gnarl.TakeDamage(15);
                gnarl.Regenerate();
                gnarl.Regenerate();
                gnarl.Describe();

                class Monster
                {
                    private const int MaxHealth = 80;

                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = MaxHealth;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health}/{MaxHealth} health");
                    }

                    protected void Heal(int amount)
                    {
                        Health = Math.Min(Health + amount, MaxHealth);
                    }
                }

                class Troll : Monster
                {
                    public void Regenerate()
                    {
                        Heal(10);
                        Console.WriteLine($"{Name} regenerates: {Health}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Gnarl regenerates: 75
                Gnarl regenerates: 80
                Gnarl: 80/80 health
                ```

                Health keeps its private set, so not even a troll can set it directly. Instead, Monster gives its family a protected Heal, which never goes past the maximum. The second Regenerate would have taken Gnarl to 85; Heal stops it at 80.

                Every kind of monster that heals goes through the same rule, written once. That's the invariant from lesson 2.2.3, kept for the whole family.

                **Try this:** at the top, add `gnarl.Heal(50);`. It's CS0122: Heal is for the family, not for the rest of the program.
                """),
            new WorkedExample(
                "A helper for the family",
                """
                var snag = new Goblin { Name = "Snag" };
                var gnarl = new Troll { Name = "Gnarl" };
                snag.Taunt();
                gnarl.Taunt();

                class Monster
                {
                    public string Name { get; init; } = "";

                    protected void Say(string line)
                    {
                        Console.WriteLine($"{Name}: \"{line}\"");
                    }
                }

                class Goblin : Monster
                {
                    public void Taunt()
                    {
                        Say("Shiny things! Give them!");
                    }
                }

                class Troll : Monster
                {
                    public void Taunt()
                    {
                        Say("Troll smash small thing.");
                    }
                }
                """,
                """
                This prints `Snag: "Shiny things! Give them!"` and then `Gnarl: "Troll smash small thing."`

                Say is a helper every monster's code can use, so speech looks the same for the whole family: the name, a colon and the line in quotes. It's protected, because the rest of the program has no business making a monster talk; it asks for a taunt instead.

                Goblin and Troll each have a Taunt. They're beside each other in the tree, so the two never meet.

                **Try this:** change Say to put the line between stars, `*{line}*`, instead of quotes. Every monster's speech changes at once.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var vex = new Vampire { Name = "Vex" };
                vex.TakeDamage(25);
                vex.Bite();
                vex.Bite();
                vex.Describe();

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; protected set; } = 50;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Vampire : Monster
                {
                    public void Bite()
                    {
                        Health += 5;
                    }
                }
                """,
                "What does this print?",
                ["Vex: 35 health", "Vex: 25 health", "Vex: 60 health", "Error CS0272: Vampire can't set Health"],
                0,
                "The set is protected, so Vampire's own code can change Health. 50 - 25 is 25, and two bites add 10."),
            new PredictQuestion(
                """
                var gnarl = new Troll { Name = "Gnarl" };
                gnarl.Heal(20);

                class Monster
                {
                    public string Name { get; init; } = "";
                    public int Health { get; private set; } = 40;

                    protected void Heal(int amount)
                    {
                        Health += amount;
                    }
                }

                class Troll : Monster
                {
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: Heal is protected, and the top of the program isn't in the family", "Gnarl heals to 60", "Error CS1061: Troll has no Heal", "It runs, but nothing happens"],
                0,
                "A troll does have Heal, inherited, but it's protected. Only code inside Monster or a class derived from it can call it."),
            new PredictQuestion(
                """
                class Hero
                {
                    private int _rage;
                }

                class Guardian : Hero
                {
                    public void Roar()
                    {
                        _rage += 20;
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0122: _rage is private, so only Hero's own code can use it", "Nothing: a derived class can use everything", "Error CS0272: _rage has no set", "Warning: _rage should be protected"],
                0,
                "A Guardian object does have a _rage field, but private means only Hero's code may touch it. To share it with the family, Hero would make a protected property or method."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Let the vampire drink",
                Prompt = """
                    This program won't run. Sharpen reports **CS0272**: The property or indexer 'Monster.Health' cannot be used in this context because the set accessor is inaccessible. Let Monster's family set Health, while everyone else can still only read it, so it prints:

                    ```text
                    Vex drains 8 health.
                    Vex: 38 health
                    ```
                    """,
                StarterCode = """
                    var vex = new Vampire { Name = "Vex" };
                    vex.TakeDamage(20);
                    vex.Drain(8);
                    vex.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 50;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Vampire : Monster
                    {
                        public void Drain(int amount)
                        {
                            Health += amount;
                            Console.WriteLine($"{Name} drains {amount} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Vex drains 8 health.\nVex: 38 health",
                MustContain = ["protected set"],
                MustNotContain = ["public int Health { get; set; }"],
                Hint = "The change is one word, in Health's set.",
                Solution = """
                    var vex = new Vampire { Name = "Vex" };
                    vex.TakeDamage(20);
                    vex.Drain(8);
                    vex.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; protected set; } = 50;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Vampire : Monster
                    {
                        public void Drain(int amount)
                        {
                            Health += amount;
                            Console.WriteLine($"{Name} drains {amount} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The ghoul feeds",
                Prompt = """
                    Write a class `Monster` with an init `Name`, a `Health` of 40 that anyone can read but only the family can set, and a `Describe` that prints the name and health. Write `class Ghoul : Monster` with a method `Feed` that adds 6 to its health and prints it. Make a ghoul called Grisk, feed it twice and describe it:

                    ```text
                    Grisk feeds. Health: 46
                    Grisk feeds. Health: 52
                    Grisk: 52 health
                    ```
                    """,
                ExpectedOutput = "Grisk feeds. Health: 46\nGrisk feeds. Health: 52\nGrisk: 52 health",
                MustContain = ["protected set", "class Ghoul : Monster"],
                MustNotContain = ["46", "52"],
                Hint = "Health is { get; protected set; } = 40. Feed uses += and then prints with a $ string.",
                Solution = """
                    var grisk = new Ghoul { Name = "Grisk" };
                    grisk.Feed();
                    grisk.Feed();
                    grisk.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; protected set; } = 40;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Ghoul : Monster
                    {
                        public void Feed()
                        {
                            Health += 6;
                            Console.WriteLine($"{Name} feeds. Health: {Health}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Monsters that talk",
                Prompt = """
                    Write a class `Monster` with an init `Name` and a protected method `Say` that takes a line and prints the name, `says:` and the line. Derive two classes from it, `Goblin` and `Ogre`, each with a public method `Greet` that uses Say: the goblin says `Shiny!` and the ogre says `Hungry.`. Make Snag the goblin and Grum the ogre, and have each greet you:

                    ```text
                    Snag says: Shiny!
                    Grum says: Hungry.
                    ```
                    """,
                ExpectedOutput = "Snag says: Shiny!\nGrum says: Hungry.",
                MustContain = ["protected void Say(string line)", "class Goblin : Monster", "class Ogre : Monster"],
                MustNotContain = ["says: Shiny", "says: Hungry"],
                Hint = "Say prints with a $ string that uses Name and line. Each Greet is one line: a call to Say.",
                Solution = """
                    var snag = new Goblin { Name = "Snag" };
                    var grum = new Ogre { Name = "Grum" };
                    snag.Greet();
                    grum.Greet();

                    class Monster
                    {
                        public string Name { get; init; } = "";

                        protected void Say(string line)
                        {
                            Console.WriteLine($"{Name} says: {line}");
                        }
                    }

                    class Goblin : Monster
                    {
                        public void Greet()
                        {
                            Say("Shiny!");
                        }
                    }

                    class Ogre : Monster
                    {
                        public void Greet()
                        {
                            Say("Hungry.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Rage for the family",
                Prompt = """
                    This program won't run. Sharpen reports **CS0122**: 'Hero._rage' is inaccessible due to its protection level. Guardian builds rage, but the field is private to Hero. Replace the private field with a protected auto-property, `protected int Rage { get; set; }`, and use it in both classes, so it prints:

                    ```text
                    Bram roars!
                    Bram roars!
                    Bram's rage: 40
                    ```
                    """,
                StarterCode = """
                    var bram = new Guardian { Name = "Bram" };
                    bram.Roar();
                    bram.Roar();
                    bram.ShowRage();

                    class Hero
                    {
                        private int _rage;

                        public string Name { get; init; } = "";

                        public void ShowRage()
                        {
                            Console.WriteLine($"{Name}'s rage: {_rage}");
                        }
                    }

                    class Guardian : Hero
                    {
                        public void Roar()
                        {
                            _rage += 20;
                            Console.WriteLine($"{Name} roars!");
                        }
                    }
                    """,
                ExpectedOutput = "Bram roars!\nBram roars!\nBram's rage: 40",
                MustContain = ["protected int Rage { get; set; }"],
                MustNotContain = ["_rage"],
                Hint = "Delete the field, add the property, and change both uses of _rage to Rage.",
                Solution = """
                    var bram = new Guardian { Name = "Bram" };
                    bram.Roar();
                    bram.Roar();
                    bram.ShowRage();

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        protected int Rage { get; set; }

                        public void ShowRage()
                        {
                            Console.WriteLine($"{Name}'s rage: {Rage}");
                        }
                    }

                    class Guardian : Hero
                    {
                        public void Roar()
                        {
                            Rage += 20;
                            Console.WriteLine($"{Name} roars!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the troll",
                Prompt = """
                    Without looking back, write a class `Monster` with an init `Name`, a `Health` of 60 that anyone can read but only the family can set, a `TakeDamage` that never goes below 0, and a `Describe`. Write `class Troll : Monster` with a method `Regenerate` that adds 12 health and prints the name followed by `regenerates.`. Make Gnarl the troll. Hit it for 25, let it regenerate and describe it; then hit it for 50 and describe it again:

                    ```text
                    Gnarl regenerates.
                    Gnarl: 47 health
                    Gnarl: 0 health
                    ```
                    """,
                ExpectedOutput = "Gnarl regenerates.\nGnarl: 47 health\nGnarl: 0 health",
                MustContain = ["protected set", "class Troll : Monster"],
                MustNotContain = ["47"],
                Hint = "60 - 25 + 12 is 47. Then 47 - 50 would be -3, but TakeDamage's rule keeps it at 0.",
                Solution = """
                    var gnarl = new Troll { Name = "Gnarl" };
                    gnarl.TakeDamage(25);
                    gnarl.Regenerate();
                    gnarl.Describe();
                    gnarl.TakeDamage(50);
                    gnarl.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; protected set; } = 60;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Troll : Monster
                    {
                        public void Regenerate()
                        {
                            Health += 12;
                            Console.WriteLine($"{Name} regenerates.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Never past the maximum",
                Prompt = """
                    Write a class `Monster` with a protected const `MaxHealth` of 50, an init `Name`, a `Health` that starts at MaxHealth and has a private set, a `TakeDamage` that never goes below 0, and a protected method `Heal` that never goes above MaxHealth. Write `class Troll : Monster` with a method `Regenerate` that heals 15 through Heal and prints the health out of the maximum. Health keeps its private set: the troll must go through Heal.

                    Make Gnarl the troll. Hit it for 20, regenerate twice, hit it for 35 and regenerate once more:

                    ```text
                    Gnarl regenerates: 45/50
                    Gnarl regenerates: 50/50
                    Gnarl regenerates: 30/50
                    ```
                    """,
                ExpectedOutput = "Gnarl regenerates: 45/50\nGnarl regenerates: 50/50\nGnarl regenerates: 30/50",
                MustContain = ["protected void Heal(int amount)", "Math.Min", "private set"],
                MustNotContain = ["protected set", "45/50"],
                Hint = "Heal is the Math.Min twin of TakeDamage's Math.Max. MaxHealth is protected, so Troll's Regenerate can print it too.",
                Solution = """
                    var gnarl = new Troll { Name = "Gnarl" };
                    gnarl.TakeDamage(20);
                    gnarl.Regenerate();
                    gnarl.Regenerate();
                    gnarl.TakeDamage(35);
                    gnarl.Regenerate();

                    class Monster
                    {
                        protected const int MaxHealth = 50;

                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = MaxHealth;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        protected void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, MaxHealth);
                        }
                    }

                    class Troll : Monster
                    {
                        public void Regenerate()
                        {
                            Heal(15);
                            Console.WriteLine($"{Name} regenerates: {Health}/{MaxHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rage built by danger",
                Prompt = """
                    In Emberfall, a guardian's rage is built by danger. Write a class `Hero` with an init `Name` and a `Health` of 100 that anyone can read but only the family can set. Write `class Guardian : Hero` with a private field `_rage`, and three methods:

                    - `TakeHit(int damage)` takes the damage from Health, adds half of it (in whole numbers) to the rage, and prints the damage and the rage;
                    - `Slam()` prints the name followed by `isn't angry enough.` when the rage is under 10, and otherwise spends 10 rage and prints that the guardian slams for 18;
                    - `ShowStatus()` prints the health and the rage.

                    Make Bram the guardian. He tries to slam, takes hits of 12 and 9, slams, and shows his status:

                    ```text
                    Bram isn't angry enough.
                    Bram takes 12 damage. Rage: 6
                    Bram takes 9 damage. Rage: 10
                    Bram slams for 18!
                    Bram: 79 health, 0 rage
                    ```
                    """,
                ExpectedOutput = "Bram isn't angry enough.\nBram takes 12 damage. Rage: 6\nBram takes 9 damage. Rage: 10\nBram slams for 18!\nBram: 79 health, 0 rage",
                MustContain = ["protected set", "class Guardian : Hero", "private int _rage"],
                MustNotContain = ["Rage: 6", "79 health"],
                Hint = "Rage belongs to guardians only, so it's a private field in Guardian. Health belongs to every hero, so its set is protected in Hero. Half of 9 in whole numbers is 4.",
                Solution = """
                    var bram = new Guardian { Name = "Bram" };
                    bram.Slam();
                    bram.TakeHit(12);
                    bram.TakeHit(9);
                    bram.Slam();
                    bram.ShowStatus();

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; protected set; } = 100;
                    }

                    class Guardian : Hero
                    {
                        private int _rage;

                        public void TakeHit(int damage)
                        {
                            Health -= damage;
                            _rage += damage / 2;
                            Console.WriteLine($"{Name} takes {damage} damage. Rage: {_rage}");
                        }

                        public void Slam()
                        {
                            if (_rage < 10)
                            {
                                Console.WriteLine($"{Name} isn't angry enough.");
                                return;
                            }

                            _rage -= 10;
                            Console.WriteLine($"{Name} slams for 18!");
                        }

                        public void ShowStatus()
                        {
                            Console.WriteLine($"{Name}: {Health} health, {_rage} rage");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fighting a troll",
                Prompt = """
                    Write a class `Monster` with a private const `MaxHealth` of 60, an init `Name`, a `Health` starting at MaxHealth with a private set, a `TakeDamage` that never goes below 0, a computed `IsDefeated`, a computed string property `Status` that gives the health out of the maximum, such as `35/60`, and a protected `Heal` that never goes above the maximum.

                    Write `class Troll : Monster` with a method `Regenerate`. A defeated troll doesn't regenerate, so it does nothing; otherwise it heals 10 and prints its status.

                    Make Gnarl the troll, and fight it with a while loop: each round, count the round, hit Gnarl for 25, print the round and its status, and let it regenerate. When it's defeated, print how many rounds it took:

                    ```text
                    Round 1: you hit Gnarl. (35/60)
                    Gnarl regenerates. (45/60)
                    Round 2: you hit Gnarl. (20/60)
                    Gnarl regenerates. (30/60)
                    Round 3: you hit Gnarl. (5/60)
                    Gnarl regenerates. (15/60)
                    Round 4: you hit Gnarl. (0/60)
                    Gnarl falls after 4 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: you hit Gnarl. (35/60)\nGnarl regenerates. (45/60)\nRound 2: you hit Gnarl. (20/60)\nGnarl regenerates. (30/60)\nRound 3: you hit Gnarl. (5/60)\nGnarl regenerates. (15/60)\nRound 4: you hit Gnarl. (0/60)\nGnarl falls after 4 rounds.",
                MustContain = ["protected void Heal", "class Troll : Monster", "while"],
                MustNotContain = ["protected set", "35/60"],
                Hint = "Status is => $\"{Health}/{MaxHealth}\". Regenerate starts with a guard clause: if the troll is defeated, return. The loop runs while !gnarl.IsDefeated.",
                Solution = """
                    var gnarl = new Troll { Name = "Gnarl" };
                    int round = 0;

                    while (!gnarl.IsDefeated)
                    {
                        round++;
                        gnarl.TakeDamage(25);
                        Console.WriteLine($"Round {round}: you hit {gnarl.Name}. ({gnarl.Status})");
                        gnarl.Regenerate();
                    }

                    Console.WriteLine($"{gnarl.Name} falls after {round} rounds.");

                    class Monster
                    {
                        private const int MaxHealth = 60;

                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = MaxHealth;
                        public bool IsDefeated => Health == 0;
                        public string Status => $"{Health}/{MaxHealth}";

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        protected void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, MaxHealth);
                        }
                    }

                    class Troll : Monster
                    {
                        public void Regenerate()
                        {
                            if (IsDefeated)
                            {
                                return;
                            }

                            Heal(10);
                            Console.WriteLine($"{Name} regenerates. ({Status})");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.3.d1",
                Prompt = """
                    This should print the lines below, but Sharpen reports **CS0122**: 'Monster.Heal(int)' is inaccessible due to its protection level. The top of the program reaches past the troll to its family's helper. Use the troll's own public method instead, so it prints:

                    ```text
                    Gnarl regenerates.
                    Gnarl: 50 health
                    ```
                    """,
                BrokenCode = """
                    var gnarl = new Troll { Name = "Gnarl" };
                    gnarl.TakeDamage(30);
                    gnarl.Heal(10);
                    gnarl.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 70;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }

                        protected void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 70);
                        }
                    }

                    class Troll : Monster
                    {
                        public void Regenerate()
                        {
                            Heal(10);
                            Console.WriteLine($"{Name} regenerates.");
                        }
                    }
                    """,
                ExpectedOutput = "Gnarl regenerates.\nGnarl: 50 health",
                Hint = "Heal is protected: only Monster's family can call it. Which public method does Troll have that calls Heal for you?",
                Solution = """
                    var gnarl = new Troll { Name = "Gnarl" };
                    gnarl.TakeDamage(30);
                    gnarl.Regenerate();
                    gnarl.Describe();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 70;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }

                        protected void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, 70);
                        }
                    }

                    class Troll : Monster
                    {
                        public void Regenerate()
                        {
                            Heal(10);
                            Console.WriteLine($"{Name} regenerates.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.3.d2",
                Prompt = "This should print `Clatter pulls itself together: 30 health`, but Sharpen reports **CS0272**: The property or indexer 'Monster.Health' cannot be used in this context because the set accessor is inaccessible. Let the family set Health, and nobody else. Fix it.",
                BrokenCode = """
                    var clatter = new Skeleton { Name = "Clatter" };
                    clatter.TakeDamage(45);
                    clatter.Reassemble();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; private set; } = 45;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }

                    class Skeleton : Monster
                    {
                        public void Reassemble()
                        {
                            Health = 30;
                            Console.WriteLine($"{Name} pulls itself together: {Health} health");
                        }
                    }
                    """,
                ExpectedOutput = "Clatter pulls itself together: 30 health",
                Hint = "Skeleton is in Monster's family, but private shuts out the family too. Which access modifier is for the class and its derived classes?",
                Solution = """
                    var clatter = new Skeleton { Name = "Clatter" };
                    clatter.TakeDamage(45);
                    clatter.Reassemble();

                    class Monster
                    {
                        public string Name { get; init; } = "";
                        public int Health { get; protected set; } = 45;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }

                    class Skeleton : Monster
                    {
                        public void Reassemble()
                        {
                            Health = 30;
                            Console.WriteLine($"{Name} pulls itself together: {Health} health");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which code can use a protected member of Monster?",
                null,
                ["Monster's own code, and the code of every class derived from it", "Any code at all", "Only Monster's own code", "Only the code at the top of the program"],
                0,
                "protected is for the family: the class and every class below it in the tree. Code outside the family can't use it."),
            new QuizQuestion(
                "What happens when you run this?",
                """
                var gnarl = new Troll();
                gnarl.Heal(5);

                class Monster
                {
                    public int Health { get; private set; } = 40;

                    protected void Heal(int amount)
                    {
                        Health += amount;
                    }
                }

                class Troll : Monster
                {
                }
                """,
                ["Error CS0122: Heal is protected, so the top of the program can't call it", "Gnarl heals to 45", "Error CS1061: Troll has no Heal", "Error CS0272: Health has a private set"],
                0,
                "Gnarl has Heal, but the call comes from outside the family. Monster's own Heal can set Health, because it's inside Monster."),
            new QuizQuestion(
                "What does public int Health { get; protected set; } mean?",
                null,
                ["Anyone can read Health, but only Monster and classes derived from it can set it", "Only the family can read or set Health", "Anyone can read or set Health", "Health can be set once, when the object is made"],
                0,
                "The get takes the property's public; the set is narrowed to protected."),
            new QuizQuestion(
                "Why is a protected method such as Heal often better than a protected set?",
                null,
                ["The method can keep the base class's rules, such as never going above the maximum", "Methods are faster than properties", "protected set doesn't compile", "Derived classes can't call methods"],
                0,
                "With a protected set, any derived class can put any value in Health. A protected method decides how it changes, so the rule holds for the whole family."),
            new QuizQuestion(
                "A derived class uses a field that its base class marks private. What happens?",
                null,
                ["Error CS0122: private means that class only, and a derived class is a different class", "It works: derived classes can see everything", "It works, with a warning", "The field is copied into the derived class, so it can use its copy"],
                0,
                "The derived object does have the field, but only the base class's own code can touch it. protected is how a base class shares with its family."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.3.c1", "What does protected mean?", "The member can be used by its own class and by every class derived from it, but by no other code."),
            new RecapCard("2.8.3.c2", "Who can use a public, a protected and a private member?", "public: any code. protected: the class and its derived classes. private: the class only."),
            new RecapCard("2.8.3.c3", "Why prefer a protected method to a protected field or set?", "A method can keep the base class's rules, such as a health cap, so no derived class can break them."),
        ],
    };

    private static LessonContent ConstructorsInAFamily() => new()
    {
        LessonId = "2.8.4",
        Concept = """
            Since unit 2.4, a constructor makes sure an object starts out valid. So give Monster one, and every monster gets a name and its health as it's made:

            ```
            class Monster
            {
                public Monster(string name, int health)
                {
                    Name = name;
                    Health = health;
                }

                public string Name { get; }
                public int Health { get; private set; }
            }
            ```

            Now `class Goblin : Monster` with nothing in it stops compiling, with **CS7036**: There is no argument given that corresponds to the required parameter 'name' of 'Monster.Monster(string, int)'.

            Here's why. A goblin is a monster, so making a goblin means making a monster too: the Monster part of the goblin must be set up by Monster's constructor. Until now, Monster had the empty constructor C# adds to a class with none, and C# called it for you. Now Monster's only constructor needs a name and health, and C# can't guess them. The derived class has to say.

            **base** is how it says. Inside a derived class, base means the base class's part of the object, and `: base(...)` after a constructor's brackets calls the base class's constructor with those arguments.

            Think of a house with a new upper floor. The ground floor is built first, then the new floor on top of it. The builder of the upper floor tells the ground-floor builder what's needed, and waits until it's done before starting.

            **A goblin's constructor:**

            ```
            var snag = new Goblin("Snag");
            snag.Describe();

            class Monster
            {
                public Monster(string name, int health)
                {
                    Name = name;
                    Health = health;
                }

                public string Name { get; }
                public int Health { get; private set; }

                public void Describe()
                {
                    Console.WriteLine($"{Name}: {Health} health");
                }
            }

            class Goblin : Monster
            {
                public Goblin(string name) : base(name, 30)
                {
                }
            }
            ```

            ```text
            Snag: 30 health
            ```

            **Piece by piece:**

            - `public Goblin(string name)` is Goblin's own constructor. It only takes a name, because every goblin starts with 30 health.
            - `: base(name, 30)` calls Monster's constructor with the goblin's name and 30. It goes after the brackets and before the body, just like `: this(...)` in lesson 2.4.4.
            - The body is empty, because Monster's constructor did all the work. Empty braces are fine.

            **The base part comes first.** `new Goblin("Snag")` runs Monster's constructor body first, then Goblin's. So by the time Goblin's body runs, Name and Health are already set, and it can use them.

            **A derived class can take more.** A bandit is a monster with a purse: `public Bandit(string name, int gold) : base(name, 50)`, with `Gold = gold;` in its body. Monster gets what it needs; Bandit keeps the rest.

            **Primary constructors too.** With a primary constructor (lesson 2.4.7), the arguments go straight after the base class's name: `class Goblin(string name) : Monster(name, 30)`.

            **The rules:**

            1. Making a derived object makes its base part first, with one of the base class's constructors.
            2. If the base class has a constructor with no parameters, including the one C# adds, C# calls it for you.
            3. Otherwise, every constructor in the derived class must choose one, with `: base(arguments)`.
            4. The base constructor's body runs before the derived constructor's body.
            5. With a primary constructor, write the arguments after the base class's name.

            **Common mistakes:**

            - Leaving out base(...) when the base class needs arguments: **CS7036**, as above.
            - Arguments in the wrong order: `base(30, name)` is **CS1503**, Argument 1: cannot convert from 'int' to 'string'. They must match a base constructor's parameters, in order.
            - Setting the base class's private-set property in the derived constructor, as in `Health = 30;` in Goblin's body: **CS0272**. Pass the value to base(...), and let Monster's constructor set it.
            """,
        UnderTheHood = """
            Every constructor calls a base class constructor, always. If you don't write `: base(...)`, the compiler writes `: base()` for you. That's why the classes in lessons 2.8.1 to 2.8.3 worked: their base classes had C#'s empty constructor, and it was called without a word from you.

            The calls go all the way up. A wolf's constructor calls Beast's, Beast's calls Monster's, and Monster's calls the constructor of the class every class inherits from, which lesson 2.8.9 names. Each one calls up before its own body runs, so the bodies run from the top of the family down: Monster's, then Beast's, then Wolf's.

            One detail can surprise you: fields' starting values aren't part of the body. A derived class's starting values are set before it calls up to its base class, so they come first of all. It only matters when a starting value prints something or calls a method, which is a good reason not to do that.

            A constructor can begin with `: this(...)` or with `: base(...)`, never both. A chained constructor reaches the base class through the one it chains to, so the base part is still built exactly once.
            """,
        Examples =
        [
            new WorkedExample(
                "A goblin's constructor",
                """
                var snag = new Goblin("Snag");
                snag.Describe();

                class Monster
                {
                    public Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public string Name { get; }
                    public int Health { get; private set; }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Goblin : Monster
                {
                    public Goblin(string name) : base(name, 30)
                    {
                    }
                }
                """,
                """
                This prints `Snag: 30 health`.

                `new Goblin("Snag")` runs Goblin's constructor, which first calls Monster's with "Snag" and 30. Monster's body sets Name and Health. Then Goblin's empty body runs, and the goblin is ready.

                The 30 is written in Goblin, because it's a fact about goblins. The code at the top only gives the name.

                **Try this:** delete `: base(name, 30)` and read the error, CS7036. Then put it back.
                """),
            new WorkedExample(
                "Who goes first",
                """
                var grey = new Wolf("Grey");
                Console.WriteLine($"{grey.Name} is ready.");

                class Monster
                {
                    public Monster(string name)
                    {
                        Name = name;
                        Console.WriteLine($"Monster: {Name} is made.");
                    }

                    public string Name { get; }
                }

                class Beast : Monster
                {
                    public Beast(string name) : base(name)
                    {
                        Console.WriteLine($"Beast: {Name} grows a thick pelt.");
                    }
                }

                class Wolf : Beast
                {
                    public Wolf(string name) : base(name)
                    {
                        Console.WriteLine($"Wolf: {Name} joins the pack.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Monster: Grey is made.
                Beast: Grey grows a thick pelt.
                Wolf: Grey joins the pack.
                Grey is ready.
                ```

                Wolf's constructor calls Beast's, which calls Monster's. Each calls up before its body runs, so the bodies run from the top down: Monster's sets the name first, which is why Beast's and Wolf's bodies can already print it.

                Each base(...) passes the name one level up. Wolf's base is Beast, so Wolf's base(name) calls Beast's constructor, not Monster's.

                **Try this:** make a plain beast too, with `var bear = new Beast("Bruno");`. Only two lines print for it: there's no wolf part.
                """),
            new WorkedExample(
                "A bandit with a purse",
                """
                var dusk = new Bandit("Dusk", 12);
                dusk.Describe();
                dusk.Boast();

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Bandit(string name, int gold) : Monster(name, 50)
                {
                    public int Gold { get; } = gold;

                    public void Boast()
                    {
                        Console.WriteLine($"{Name} jingles a purse of {Gold} gold.");
                    }
                }
                """,
                """
                This prints `Dusk: 50 health` and then `Dusk jingles a purse of 12 gold.`

                Both classes use primary constructors. `class Bandit(string name, int gold) : Monster(name, 50)` takes a name and some gold, hands the name and 50 up to Monster, and keeps the gold in its own property.

                Inside Bandit, Boast uses Name, the property Monster made, rather than the parameter name. The parameter's job was only to be passed up.

                **Try this:** add a second bandit with 30 gold. Both have 50 health, because every bandit passes 50 up.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var snag = new Goblin("Snag");

                class Monster
                {
                    public Monster(string name)
                    {
                        Console.WriteLine($"A monster called {name}.");
                    }
                }

                class Goblin : Monster
                {
                    public Goblin(string name) : base(name)
                    {
                        Console.WriteLine("It's a goblin.");
                    }
                }
                """,
                "What does this print?",
                ["A monster called Snag. / It's a goblin.", "It's a goblin. / A monster called Snag.", "It's a goblin.", "A monster called Snag."],
                0,
                "Goblin's constructor calls Monster's before its own body runs, so Monster's line comes first. Both bodies run, once each."),
            new PredictQuestion(
                """
                class Monster
                {
                    public Monster(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public string Name { get; }
                    public int Health { get; }
                }

                class Skeleton : Monster
                {
                }
                """,
                "What does the compiler say?",
                ["Error CS7036: Skeleton must pass a name and health to Monster's constructor", "Nothing: C# gives Skeleton an empty constructor", "Error CS0272: Skeleton can't set Health", "Error CS1503: the arguments are the wrong type"],
                0,
                "Skeleton gets C#'s empty constructor, which calls base(). But Monster has no constructor without parameters, so there's nothing for it to call."),
            new PredictQuestion(
                """
                var ash = new Wolf("Ash", true);
                Console.WriteLine($"{ash.Name}: {ash.Health} health");

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Wolf(string name, bool alpha) : Monster(name, alpha ? 70 : 45)
                {
                }
                """,
                "What does this print?",
                ["Ash: 70 health", "Ash: 45 health", "Ash: 115 health", "Error: base arguments can't be worked out"],
                0,
                "The arguments to a base constructor can be any expressions. alpha is true, so ?: gives 70."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Pass it up",
                Prompt = """
                    This program won't run. Sharpen reports **CS7036**: There is no argument given that corresponds to the required parameter 'name' of 'Monster.Monster(string, int)'. Give Goblin a constructor that takes a name and calls Monster's with the name and 30, `public Goblin(string name) : base(name, 30)`, so it prints:

                    ```text
                    Snag: 30 health
                    ```
                    """,
                StarterCode = """
                    var snag = new Goblin("Snag");
                    snag.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; private set; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Goblin : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Snag: 30 health",
                MustContain = ["public Goblin(string name) : base(name, 30)"],
                Hint = "The constructor goes inside Goblin's braces. Its body can be empty: Monster's constructor does the work.",
                Solution = """
                    var snag = new Goblin("Snag");
                    snag.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; private set; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Goblin : Monster
                    {
                        public Goblin(string name) : base(name, 30)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A pack of wolves",
                Prompt = """
                    Write a class `Monster` with a constructor that takes a name and health, read-only properties `Name` and `Health`, and a `Describe` that prints them. Write `class Wolf : Monster` with a constructor that takes only a name and passes 45 health up with base(...). Make two wolves, Grey and Ash, and describe both:

                    ```text
                    Grey: 45 health
                    Ash: 45 health
                    ```
                    """,
                ExpectedOutput = "Grey: 45 health\nAsh: 45 health",
                MustContain = ["class Wolf : Monster", ": base(name, 45)"],
                MustNotContain = ["45 health"],
                Hint = "Copy the shape of the goblin: Monster's constructor sets both properties, and Wolf's constructor body is empty.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var ash = new Wolf("Ash");
                    grey.Describe();
                    ash.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Wolf : Monster
                    {
                        public Wolf(string name) : base(name, 45)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A bandit with a purse",
                Prompt = """
                    Write a class `Monster` with a constructor that takes a name and health, read-only `Name` and `Health`, and a `Describe`. Write `class Bandit : Monster` with a read-only `Gold` property and a constructor that takes a name and some gold: it passes the name and 50 health up, and keeps the gold itself. Give Bandit a method `Boast`. Make Dusk, a bandit with 12 gold, then describe Dusk and boast:

                    ```text
                    Dusk: 50 health
                    Dusk jingles a purse of 12 gold.
                    ```
                    """,
                ExpectedOutput = "Dusk: 50 health\nDusk jingles a purse of 12 gold.",
                MustContain = ["class Bandit : Monster", ": base(name, 50)", "Gold = gold;"],
                MustNotContain = ["50 health", "12 gold"],
                Hint = "Bandit's constructor has two parameters. base(name, 50) sends Monster what it needs, and the body sets Gold.",
                Solution = """
                    var dusk = new Bandit("Dusk", 12);
                    dusk.Describe();
                    dusk.Boast();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Bandit : Monster
                    {
                        public Bandit(string name, int gold) : base(name, 50)
                        {
                            Gold = gold;
                        }

                        public int Gold { get; }

                        public void Boast()
                        {
                            Console.WriteLine($"{Name} jingles a purse of {Gold} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Arguments in order",
                Prompt = """
                    This program won't run. Sharpen reports **CS1503**: Argument 1: cannot convert from 'int' to 'string'. The spider passes its arguments up in the wrong order. Fix it so it prints:

                    ```text
                    Weaver: 35 health
                    ```
                    """,
                StarterCode = """
                    var weaver = new Spider("Weaver");
                    weaver.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Spider : Monster
                    {
                        public Spider(string name) : base(35, name)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Weaver: 35 health",
                MustContain = ["base(name, 35)"],
                Hint = "Read Monster's constructor: which parameter comes first? base(...) must pass its arguments in that order.",
                Solution = """
                    var weaver = new Spider("Weaver");
                    weaver.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Spider : Monster
                    {
                        public Spider(string name) : base(name, 35)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a potion's constructor",
                Prompt = """
                    Without looking back, write a class `Item` with a constructor that takes a name and a price, read-only `Name` and `Price`, and a `Describe` that prints them. Write `class Potion : Item` with a read-only `Healing` and a constructor that takes a name, a price and the healing: it passes the first two up and keeps the healing. Give Potion a method `Drink`. Make a red tonic worth 12 gold that heals 25, describe it and drink it:

                    ```text
                    Red tonic: 12 gold
                    You drink: Red tonic. +25 health.
                    ```
                    """,
                ExpectedOutput = "Red tonic: 12 gold\nYou drink: Red tonic. +25 health.",
                MustContain = ["class Potion : Item", ": base(name, price)"],
                MustNotContain = ["Red tonic: 12", "+25 health"],
                Hint = "Potion's constructor has three parameters, and base(...) passes two of them to Item. The third goes into Healing in the body.",
                Solution = """
                    var tonic = new Potion("Red tonic", 12, 25);
                    tonic.Describe();
                    tonic.Drink();

                    class Item
                    {
                        public Item(string name, int price)
                        {
                            Name = name;
                            Price = price;
                        }

                        public string Name { get; }
                        public int Price { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold");
                        }
                    }

                    class Potion : Item
                    {
                        public Potion(string name, int price, int healing) : base(name, price)
                        {
                            Healing = healing;
                        }

                        public int Healing { get; }

                        public void Drink()
                        {
                            Console.WriteLine($"You drink: {Name}. +{Healing} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Primary constructors in a family",
                Prompt = """
                    Write both classes with primary constructors. `Monster` takes a name and health, and makes read-only `Name` and `Health` properties from them; it has a `Describe`. `Spider` takes a name and passes it up with 35 health, as in `class Spider(string name) : Monster(name, 35)`, and has a method `Spin`. Make Weaver the spider, describe it and spin:

                    ```text
                    Weaver: 35 health
                    Weaver spins a web across the path.
                    ```
                    """,
                ExpectedOutput = "Weaver: 35 health\nWeaver spins a web across the path.",
                MustContain = ["class Monster(string name, int health)", "class Spider(string name) : Monster(name, 35)"],
                MustNotContain = ["35 health", "Weaver spins"],
                Hint = "Monster's properties take their starting values from its parameters. In Spin, use Name, the property, not name, the parameter.",
                Solution = """
                    var weaver = new Spider("Weaver");
                    weaver.Describe();
                    weaver.Spin();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Spider(string name) : Monster(name, 35)
                    {
                        public void Spin()
                        {
                            Console.WriteLine($"{Name} spins a web across the path.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Out of the grave",
                Prompt = """
                    Write three classes, each with a constructor that takes a name. `Monster`'s sets a read-only `Name` and prints `A shape stirs:` and the name. `Undead`, derived from Monster, passes the name up and prints the name followed by `rises from the grave.`. `Skeleton`, derived from Undead, passes the name up and prints the name followed by `pulls its bones together.`. Make Clatter the skeleton, then print that it's ready:

                    ```text
                    A shape stirs: Clatter.
                    Clatter rises from the grave.
                    Clatter pulls its bones together.
                    Clatter is ready to fight.
                    ```
                    """,
                ExpectedOutput = "A shape stirs: Clatter.\nClatter rises from the grave.\nClatter pulls its bones together.\nClatter is ready to fight.",
                MustContain = ["class Undead : Monster", "class Skeleton : Undead", ": base(name)"],
                MustNotContain = ["Clatter rises", "Clatter pulls"],
                Hint = "Skeleton's base(name) calls Undead's constructor, and Undead's calls Monster's. The bodies run from the top down.",
                Solution = """
                    var clatter = new Skeleton("Clatter");
                    Console.WriteLine($"{clatter.Name} is ready to fight.");

                    class Monster
                    {
                        public Monster(string name)
                        {
                            Name = name;
                            Console.WriteLine($"A shape stirs: {Name}.");
                        }

                        public string Name { get; }
                    }

                    class Undead : Monster
                    {
                        public Undead(string name) : base(name)
                        {
                            Console.WriteLine($"{Name} rises from the grave.");
                        }
                    }

                    class Skeleton : Undead
                    {
                        public Skeleton(string name) : base(name)
                        {
                            Console.WriteLine($"{Name} pulls its bones together.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Elite variants",
                Prompt = """
                    Emberfall's elite enemies are tougher versions of ordinary ones. Write a class `Monster` with a constructor that takes a name, health and damage, read-only properties for all three, a `Describe`, and a method `HitsToDefeat(int yourHit)` that gives how many of your hits it takes to bring the health to 0. Round up: 45 health at 14 a hit takes 4 hits.

                    Write `class Elite : Monster` whose constructor takes the same three values but passes up `Elite` and the name in lower case, twice the health, and 3 more damage, all worked out inside base(...).

                    Make a wolf (45 health, 7 damage) and an elite wolf made from the same three values, describe both, and compare them with your hit of 14:

                    ```text
                    Wolf: 45 health, hits for 7
                    Elite wolf: 90 health, hits for 10
                    A wolf takes 4 of your hits; an elite wolf takes 7.
                    ```
                    """,
                ExpectedOutput = "Wolf: 45 health, hits for 7\nElite wolf: 90 health, hits for 10\nA wolf takes 4 of your hits; an elite wolf takes 7.",
                MustContain = ["class Elite : Monster", ": base($\"Elite {name.ToLower()}\", health * 2, damage + 3)"],
                MustNotContain = ["Elite wolf", "90"],
                Hint = "To round up with integer division (lesson 1.10.1), add yourHit - 1 before dividing. The elite wolf is new Elite(\"Wolf\", 45, 7).",
                Solution = """
                    var wolf = new Monster("Wolf", 45, 7);
                    var eliteWolf = new Elite("Wolf", 45, 7);
                    wolf.Describe();
                    eliteWolf.Describe();
                    Console.WriteLine($"A wolf takes {wolf.HitsToDefeat(14)} of your hits; an elite wolf takes {eliteWolf.HitsToDefeat(14)}.");

                    class Monster
                    {
                        public Monster(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public int HitsToDefeat(int yourHit) => (Health + yourHit - 1) / yourHit;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health, hits for {Damage}");
                        }
                    }

                    class Elite : Monster
                    {
                        public Elite(string name, int health, int damage) : base($"Elite {name.ToLower()}", health * 2, damage + 3)
                        {
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.4.d1",
                Prompt = "This should print `Clatter: 40 health`, but Sharpen reports **CS7036**: There is no argument given that corresponds to the required parameter 'name' of 'Monster.Monster(string, int)'. Skeleton has no constructor of its own. Give it one that takes a name and passes 40 health up.",
                BrokenCode = """
                    var clatter = new Skeleton("Clatter");
                    clatter.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Skeleton : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Clatter: 40 health",
                Hint = "A constructor in Skeleton, taking a string, with : base(name, 40) after its brackets.",
                Solution = """
                    var clatter = new Skeleton("Clatter");
                    clatter.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Skeleton : Monster
                    {
                        public Skeleton(string name) : base(name, 40)
                        {
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.4.d2",
                Prompt = "This should print `Gnarl: 90 health`, but Sharpen reports **CS0272**: The property or indexer 'Monster.Health' cannot be used in this context because the set accessor is inaccessible. Troll's constructor tries to set the health itself. Let Monster's constructor do it.",
                BrokenCode = """
                    var gnarl = new Troll("Gnarl");
                    gnarl.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; private set; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Troll : Monster
                    {
                        public Troll(string name) : base(name, 0)
                        {
                            Health = 90;
                        }
                    }
                    """,
                ExpectedOutput = "Gnarl: 90 health",
                Hint = "Monster's constructor already sets Health from its second argument. Pass 90 there, and Troll's body can be empty.",
                Solution = """
                    var gnarl = new Troll("Gnarl");
                    gnarl.Describe();

                    class Monster
                    {
                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; private set; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Troll : Monster
                    {
                        public Troll(string name) : base(name, 90)
                        {
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Goblin's constructor is public Goblin(string name) : base(name, 30). What does base(name, 30) do?",
                null,
                ["It calls Monster's constructor with the name and 30, before Goblin's body runs", "It calls Goblin's other constructor", "It makes a separate Monster object and stores it in the goblin", "It sets a field called base"],
                0,
                "base(...) chooses which base class constructor sets up the Monster part of the goblin, and with what."),
            new QuizQuestion(
                "Wolf is derived from Beast, and Beast from Monster. Each constructor prints a line. In what order do they print for new Wolf(\"Grey\")?",
                null,
                ["Monster, Beast, Wolf", "Wolf, Beast, Monster", "Wolf only", "Monster, Wolf, Beast"],
                0,
                "Each constructor calls up before its own body runs, so the bodies run from the top of the family down."),
            new QuizQuestion(
                "Why did the classes in lessons 2.8.1 to 2.8.3 need no base(...)?",
                null,
                ["Their base classes had only C#'s empty constructor, which C# calls for you", "Classes with properties never need constructors", "base(...) only works with primary constructors", "Because they used init"],
                0,
                "With no base(...) written, C# calls base(). That works whenever the base class has a constructor with no parameters."),
            new QuizQuestion(
                "How much health does a new Spider(\"Weaver\") have?",
                """
                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Spider(string name) : Monster(name, 35)
                {
                }
                """,
                ["35", "0", "It doesn't compile: Spider never sets Health", "It depends on the name"],
                0,
                "With primary constructors, the base class's arguments go after its name. Every spider passes 35 up."),
            new QuizQuestion(
                "Monster's only constructor takes a name and health, and class Bat : Monster has no constructor. What happens?",
                null,
                ["Error CS7036: C# tries to call base() for Bat, and Monster has no such constructor", "Bats get no name and 0 health", "Bat borrows Monster's constructor", "It's a warning, and bats can't be made"],
                0,
                "A derived class must build its base part. When the base class needs arguments, the derived class must pass them with base(...)."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.4.c1", "What does : base(...) after a constructor do?", "It calls the base class's constructor with those arguments, so the base part of the object is set up first."),
            new RecapCard("2.8.4.c2", "When must a derived class write base(...)?", "When its base class has no constructor without parameters. Otherwise C# calls base() for you."),
            new RecapCard("2.8.4.c3", "Which constructor body runs first?", "The base class's, then the derived class's: the top of the family first."),
            new RecapCard("2.8.4.c4", "How do you pass arguments to a base class with a primary constructor?", "After the base class's name: class Goblin(string name) : Monster(name, 30)."),
        ],
    };

    private static LessonContent VirtualAndOverride() => new()
    {
        LessonId = "2.8.5",
        Concept = """
            Every monster attacks, but not in the same way. A wolf bites, a ghost's touch chills you, a slime swallows your boots. A monster's turn always goes the same way: say whose turn it is, then attack. Only the attack differs. So Monster can write the turn once, and each kind of monster should be able to replace just the attack.

            A method marked **virtual** can be replaced by a derived class. **override** is the keyword the derived class uses to replace it with its own version. Monster says "here's how monsters usually attack, but a derived class may do it its own way", and Wolf says "here's how wolves do it".

            Think of a guild's rule book for greeting visitors: offer a seat, then greet them with a bow, unless your chapter has its own greeting. The northern chapter writes "we greet with a handshake". A northern member still follows the guild's steps, but at the greeting step, they shake hands.

            **A wolf's own attack:**

            ```
            var rat = new Monster("Rat");
            var grey = new Wolf("Grey");
            rat.TakeTurn();
            grey.TakeTurn();

            class Monster(string name)
            {
                public string Name { get; } = name;

                public void TakeTurn()
                {
                    Console.WriteLine($"-- {Name}'s turn --");
                    Attack();
                }

                public virtual void Attack()
                {
                    Console.WriteLine($"{Name} lunges at you.");
                }
            }

            class Wolf(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine($"{Name} bites at your leg.");
                }
            }
            ```

            ```text
            -- Rat's turn --
            Rat lunges at you.
            -- Grey's turn --
            Grey bites at your leg.
            ```

            **Piece by piece:**

            - `public virtual void Attack()` lets derived classes replace Attack. Its body is the usual version, used by every monster whose class doesn't replace it, like the rat.
            - `public override void Attack()` in Wolf replaces it. It has the same name, parameters, return type and access as the virtual method.
            - TakeTurn is written once, in Monster, and never mentions wolves. Yet for Grey, its call to Attack() runs Wolf's version. An override replaces the method for that object everywhere, even inside the base class's own code. Monster's code stays general, and each kind of monster fills in its own part.

            **Properties too.** A property can be virtual: Monster can have `public virtual int Armour => 0;`, a golem `public override int Armour => 6;`, and Monster's TakeDamage subtracts Armour. A golem's hits are then softened by its own armour.

            **Method hiding.** If Wolf writes `public void Attack()` without override, it still compiles, with warning **CS0114**: 'Wolf.Attack()' hides inherited member 'Monster.Attack()'. That's **method hiding**: declaring a member with the same name as one in the base class, without override. It doesn't replace the original, it only hides it. Call `grey.Attack()` and you get the wolf's version, but Monster's TakeTurn still calls Monster's, so Grey's turn says he lunges. When the base method isn't virtual, the warning is **CS0108**. Writing `new` before the return type, as in `public new void Attack()`, says you meant to hide it: the warning goes, but nothing else changes. You'll almost never want hiding. If you see either warning, the fix is nearly always virtual and override.

            **The rules:**

            1. Mark the base class's method virtual to let derived classes replace it.
            2. Replace it with override, keeping the name, parameters, return type and access the same.
            3. Once a class overrides a method, its objects use that version everywhere, even when the base class's own methods call it.
            4. A class that doesn't override keeps the version above it.
            5. Properties can be virtual and overridden too.

            **Common mistakes:**

            - override when the base method isn't virtual: **CS0506**, 'Wolf.Attack()': cannot override inherited member 'Monster.Attack()' because it is not marked virtual, abstract, or override.
            - A typo, so there's nothing to replace: `public override void Atack()` is **CS0115**, 'Wolf.Atack()': no suitable method found to override.
            - Changing the access, as in `protected override` for a public method: **CS0507**, cannot change access modifiers when overriding 'public' inherited member.
            - Changing the return type: **CS0508**, return type must be 'void' to match overridden member 'Monster.Attack()'.
            - Forgetting override: warning CS0114, and the base class's code keeps running the old version.
            """,
        UnderTheHood = """
            Every object remembers which class it was made from. For an ordinary method, the compiler decides which method runs, when it builds the program. For a virtual method, the decision waits until the call happens: the runtime looks at the object's real class and runs that class's newest version. In .NET, each class has a table of its virtual methods, and an override replaces that class's entry. Unit 2.9 shows exactly how C# picks the method, and what that makes possible.

            That's why TakeTurn works for wolves. Monster's TakeTurn was compiled once, long before anyone thinks about wolves, but its Attack() call is looked up each time, on whichever object TakeTurn is running for.

            C# makes you opt in with virtual on purpose. Some languages, such as Java, let derived classes replace almost any method. In C#, a virtual method is a choice the base class's author makes: a promise that derived classes may replace it, and that the base class's own code still makes sense when they do.

            Static methods belong to the class, not to an object, so there's no object whose class could choose a version: `public static virtual` in a class is error CS0112.
            """,
        Examples =
        [
            new WorkedExample(
                "A wolf's own attack",
                """
                var rat = new Monster("Rat");
                var grey = new Wolf("Grey");
                rat.TakeTurn();
                grey.TakeTurn();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"-- {Name}'s turn --");
                        Attack();
                    }

                    public virtual void Attack()
                    {
                        Console.WriteLine($"{Name} lunges at you.");
                    }
                }

                class Wolf(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites at your leg.");
                    }
                }
                """,
                """
                This prints the rat's turn, where it lunges, then Grey's turn, where he bites at your leg.

                Both monsters run the same TakeTurn, written in Monster. When TakeTurn calls Attack(), the rat, a plain Monster, gets Monster's version. Grey is a Wolf, and Wolf overrides Attack, so he gets Wolf's.

                **Try this:** add `class Slime(string name) : Monster(name)` with an override of Attack that prints `{Name} swallows your boots.`, and give a slime a turn.
                """),
            new WorkedExample(
                "A virtual property: armour",
                """
                var grey = new Wolf("Grey");
                var granite = new Golem("Granite");
                grey.TakeDamage(10);
                granite.TakeDamage(10);
                grey.Describe();
                granite.Describe();

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;
                    public virtual int Armour => 0;

                    public void TakeDamage(int amount)
                    {
                        int taken = Math.Max(amount - Armour, 0);
                        Health = Math.Max(Health - taken, 0);
                        Console.WriteLine($"{Name} takes {taken} damage.");
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Wolf(string name) : Monster(name, 45)
                {
                }

                class Golem(string name) : Monster(name, 60)
                {
                    public override int Armour => 6;
                }
                """,
                """
                This prints:

                ```text
                Grey takes 10 damage.
                Granite takes 4 damage.
                Grey: 35 health
                Granite: 56 health
                ```

                Armour is a virtual computed property. Wolf doesn't override it, so a wolf's armour is Monster's 0. Golem overrides it with 6. TakeDamage, written once in Monster, reads Armour, and for the golem that's the golem's 6, so 10 damage becomes 4.

                **Try this:** give Wolf an override of Armour of 2, and run it again. Only the wolf's lines change.
                """),
            new WorkedExample(
                "Hiding is not overriding",
                """
                var wisp = new Ghost("Wisp");
                var groan = new Zombie("Groan");
                wisp.TakeTurn();
                groan.TakeTurn();
                groan.Attack();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"-- {Name}'s turn --");
                        Attack();
                    }

                    public virtual void Attack()
                    {
                        Console.WriteLine($"{Name} lunges at you.");
                    }
                }

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name}'s touch chills you to the bone.");
                    }
                }

                class Zombie(string name) : Monster(name)
                {
                    public new void Attack()
                    {
                        Console.WriteLine($"{Name} claws at you.");
                    }
                }
                """,
                """
                This prints:

                ```text
                -- Wisp's turn --
                Wisp's touch chills you to the bone.
                -- Groan's turn --
                Groan lunges at you.
                Groan claws at you.
                ```

                Ghost overrides Attack, so the ghost's turn uses the ghost's attack. Zombie only hides it: `new` says so on purpose, so there's no warning. Monster's TakeTurn still calls Monster's Attack, so the zombie lunges. Only the last line, which calls Attack on the zombie directly, finds the zombie's version.

                A monster that attacks one way in its turn and another way when you ask it directly is a bug waiting to happen. That's why hiding is almost never what you want.

                **Try this:** change Zombie's `new` to `override`. Now the zombie claws in its turn too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ooze = new Slime("Ooze");
                ooze.TakeTurn();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"{Name} moves.");
                        Attack();
                    }

                    public virtual void Attack()
                    {
                        Console.WriteLine($"{Name} lunges.");
                    }
                }

                class Slime(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} swallows your boots.");
                    }
                }
                """,
                "What does this print?",
                ["Ooze moves. / Ooze swallows your boots.", "Ooze moves. / Ooze lunges.", "Ooze swallows your boots.", "Ooze moves. / Ooze lunges. / Ooze swallows your boots."],
                0,
                "TakeTurn is Monster's, but its call to Attack() runs the override, because the object is a Slime. The override replaces the method; it doesn't add to it."),
            new PredictQuestion(
                """
                var ooze = new Slime("Ooze");
                ooze.TakeTurn();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"{Name} moves.");
                        Attack();
                    }

                    public virtual void Attack()
                    {
                        Console.WriteLine($"{Name} lunges.");
                    }
                }

                class Slime(string name) : Monster(name)
                {
                    public new void Attack()
                    {
                        Console.WriteLine($"{Name} swallows your boots.");
                    }
                }
                """,
                "What does this print?",
                ["Ooze moves. / Ooze lunges.", "Ooze moves. / Ooze swallows your boots.", "Error: new can't be used on a method", "Ooze swallows your boots."],
                0,
                "With new, Slime's Attack only hides Monster's. Monster's TakeTurn still calls Monster's own Attack, so the slime lunges."),
            new PredictQuestion(
                """
                class Monster
                {
                    public void Attack()
                    {
                        Console.WriteLine("The monster lunges.");
                    }
                }

                class Wolf : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The wolf bites.");
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0506: Monster's Attack isn't virtual, so it can't be overridden", "Nothing: override works on any method", "Warning CS0114, and the wolf bites", "Error CS0115: there's no Attack in Monster"],
                0,
                "A derived class can only override what the base class has marked virtual. Add virtual to Monster's Attack."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The wolf bites",
                Prompt = """
                    Right now Grey's turn says he lunges, because Wolf has no attack of its own. Override Attack in Wolf, so it prints the name followed by `bites at your leg.`, and the program prints:

                    ```text
                    -- Grey's turn --
                    Grey bites at your leg.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "-- Grey's turn --\nGrey bites at your leg.",
                MustContain = ["public override void Attack()"],
                Hint = "Inside Wolf's braces, write a method with the same name, parameters and return type as Monster's, with override instead of virtual.",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Every monster has a sound",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name`, a virtual method `Sound` that returns `a low growl`, and a method `Describe` that prints the name, `makes` and the sound. Derive `Wolf` from it, overriding Sound to return `a long howl`. Make a plain monster called Shade and a wolf called Grey, and describe both:

                    ```text
                    Shade makes a low growl.
                    Grey makes a long howl.
                    ```
                    """,
                ExpectedOutput = "Shade makes a low growl.\nGrey makes a long howl.",
                MustContain = ["public virtual string Sound()", "public override string Sound()"],
                MustNotContain = ["Grey makes", "Shade makes"],
                Hint = "Describe is written once, in Monster, and calls Sound(). Each Sound can be one line with =>.",
                Solution = """
                    var shade = new Monster("Shade");
                    var grey = new Wolf("Grey");
                    shade.Describe();
                    grey.Describe();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Sound() => "a low growl";

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} makes {Sound()}.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Sound() => "a long howl";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Behind the shield",
                Prompt = """
                    Write `class Hero(string name, int health)` with a read-only `Name`, a `Health` with a private set, a virtual computed property `Block` of 0, a `TakeHit(int damage)` that takes the damage minus Block (never less than 0) and prints it, and a `Describe`. Derive `Guardian(string name)`, which passes 100 health up and overrides Block with 5, and `Ranger(string name)`, which passes 80 up and doesn't override anything. Hit Wren the ranger and Bram the guardian for 12 each, then describe both:

                    ```text
                    Wren takes 12.
                    Bram takes 7.
                    Wren: 68 health
                    Bram: 93 health
                    ```
                    """,
                ExpectedOutput = "Wren takes 12.\nBram takes 7.\nWren: 68 health\nBram: 93 health",
                MustContain = ["public virtual int Block", "public override int Block"],
                MustNotContain = ["takes 7", "93"],
                Hint = "TakeHit works out taken = Math.Max(damage - Block, 0). The guardian's Block is 5, so a 12 hit becomes 7.",
                Solution = """
                    var wren = new Ranger("Wren");
                    var bram = new Guardian("Bram");
                    wren.TakeHit(12);
                    bram.TakeHit(12);
                    wren.Describe();
                    bram.Describe();

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public virtual int Block => 0;

                        public void TakeHit(int damage)
                        {
                            int taken = Math.Max(damage - Block, 0);
                            Health -= taken;
                            Console.WriteLine($"{Name} takes {taken}.");
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Guardian(string name) : Hero(name, 100)
                    {
                        public override int Block => 5;
                    }

                    class Ranger(string name) : Hero(name, 80)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A ghost that forgot",
                Prompt = """
                    This program runs, but Sharpen shows warning **CS0114**: 'Ghost.Attack()' hides inherited member 'Monster.Attack()'. To make the current member override that implementation, add the override keyword. In the ghost's turn, it lunges like any monster. Fix it so the ghost's own attack replaces Monster's, and it prints:

                    ```text
                    -- Wisp's turn --
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                StarterCode = """
                    var wisp = new Ghost("Wisp");
                    wisp.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "-- Wisp's turn --\nWisp's touch chills you to the bone.",
                MustContain = ["public override void Attack()"],
                Hint = "Without override, the ghost's Attack only hides Monster's, so TakeTurn never finds it. One word fixes it.",
                Solution = """
                    var wisp = new Ghost("Wisp");
                    wisp.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the scroll",
                Prompt = """
                    Without looking back, write `class Item(string name, int price)` with read-only `Name` and `Price` and a virtual method `Describe` that prints the name and price. Derive `Scroll(string name, int price)` from it, passing both up, and override Describe to add a warning. Make a rope worth 3 gold as a plain Item, and a scroll of light worth 15, and describe both:

                    ```text
                    Rope: 3 gold
                    Scroll of light: 15 gold (read once, then it crumbles)
                    ```
                    """,
                ExpectedOutput = "Rope: 3 gold\nScroll of light: 15 gold (read once, then it crumbles)",
                MustContain = ["public virtual void Describe()", "public override void Describe()", "class Scroll(string name, int price) : Item(name, price)"],
                MustNotContain = ["Rope: 3", "light: 15"],
                Hint = "The scroll's override prints the whole line itself, with the warning on the end. The next lesson shows how it could reuse Item's line instead.",
                Solution = """
                    var rope = new Item("Rope", 3);
                    var scroll = new Scroll("Scroll of light", 15);
                    rope.Describe();
                    scroll.Describe();

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold");
                        }
                    }

                    class Scroll(string name, int price) : Item(name, price)
                    {
                        public override void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold (read once, then it crumbles)");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Each calling's resource",
                Prompt = """
                    Every Emberfall calling has its own resource. Write `class Hero(string name)` with a read-only `Name`, a virtual computed property `Resource` of `stamina`, and a method `ShowSheet` that prints the name, `fights with` and the resource. Derive `Guardian` and `LeyMage`, each passing the name up and overriding Resource with `rage` and `mana`. Make Pip, a plain hero, Bram the guardian and Isolde the ley-mage, and show each sheet:

                    ```text
                    Pip fights with stamina.
                    Bram fights with rage.
                    Isolde fights with mana.
                    ```
                    """,
                ExpectedOutput = "Pip fights with stamina.\nBram fights with rage.\nIsolde fights with mana.",
                MustContain = ["public virtual string Resource", "public override string Resource"],
                MustNotContain = ["Bram fights", "with rage", "with mana"],
                Hint = "Resource is a property written with =>: public virtual string Resource => \"stamina\";. ShowSheet lives in Hero and reads Resource.",
                Solution = """
                    var pip = new Hero("Pip");
                    var bram = new Guardian("Bram");
                    var isolde = new LeyMage("Isolde");
                    pip.ShowSheet();
                    bram.ShowSheet();
                    isolde.ShowSheet();

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public virtual string Resource => "stamina";

                        public void ShowSheet()
                        {
                            Console.WriteLine($"{Name} fights with {Resource}.");
                        }
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Resource => "rage";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Resource => "mana";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Override or hide?",
                Prompt = """
                    See the difference for yourself. Write `class Monster(string name)` with a read-only `Name`, a method `TakeTurn` that prints `--`, the name and `--`, then calls `Taunt()`, and a virtual `Taunt` that prints `...silence...`. Derive `Imp`, which overrides Taunt to print `Catch me if you can!`, and `Gremlin`, which hides it with `public new void Taunt()` to print `Gnash, gnash!`. Make Flick the imp and Gnash the gremlin. Give each a turn, then call the gremlin's Taunt directly:

                    ```text
                    -- Flick --
                    Catch me if you can!
                    -- Gnash --
                    ...silence...
                    Gnash, gnash!
                    ```
                    """,
                ExpectedOutput = "-- Flick --\nCatch me if you can!\n-- Gnash --\n...silence...\nGnash, gnash!",
                MustContain = ["public override void Taunt()", "public new void Taunt()"],
                MustNotContain = ["-- Flick", "-- Gnash"],
                Hint = "The gremlin's turn goes through Monster's TakeTurn, which only knows Monster's Taunt. The direct call, gnash.Taunt(), finds the gremlin's.",
                Solution = """
                    var flick = new Imp("Flick");
                    var gnash = new Gremlin("Gnash");
                    flick.TakeTurn();
                    gnash.TakeTurn();
                    gnash.Taunt();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name} --");
                            Taunt();
                        }

                        public virtual void Taunt()
                        {
                            Console.WriteLine("...silence...");
                        }
                    }

                    class Imp(string name) : Monster(name)
                    {
                        public override void Taunt()
                        {
                            Console.WriteLine("Catch me if you can!");
                        }
                    }

                    class Gremlin(string name) : Monster(name)
                    {
                        public new void Taunt()
                        {
                            Console.WriteLine("Gnash, gnash!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three rounds",
                Prompt = """
                    Write `class Monster(string name, int damage)` with read-only `Name` and `Damage`, a virtual computed property `Verb` of `hits`, a virtual method `int Strike(int round)` that returns Damage, and a method `TakeTurn(int round)` that prints the round, the name, the verb and the strike's damage.

                    Derive `Wolf(string name)`, passing 7 damage up and overriding Verb with `bites`, and `Ogre(string name)`, passing 10 up, overriding Verb with `smashes`, and overriding Strike: every third round the ogre's big swing lands for three times its damage.

                    Make Grey the wolf and Grum the ogre. With a for loop over rounds 1 to 3, give each a turn every round:

                    ```text
                    Round 1: Grey bites you for 7.
                    Round 1: Grum smashes you for 10.
                    Round 2: Grey bites you for 7.
                    Round 2: Grum smashes you for 10.
                    Round 3: Grey bites you for 7.
                    Round 3: Grum smashes you for 30.
                    ```
                    """,
                ExpectedOutput = "Round 1: Grey bites you for 7.\nRound 1: Grum smashes you for 10.\nRound 2: Grey bites you for 7.\nRound 2: Grum smashes you for 10.\nRound 3: Grey bites you for 7.\nRound 3: Grum smashes you for 30.",
                MustContain = ["public virtual int Strike(int round)", "public override int Strike(int round)", "public override string Verb", "for ("],
                MustNotContain = ["for 30", "for 7."],
                Hint = "The ogre's Strike uses % (lesson 1.10.1): round % 3 == 0 means a third round. TakeTurn, in Monster, uses Verb and Strike(round), so each class's overrides fill it in.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var grum = new Ogre("Grum");

                    for (int round = 1; round <= 3; round++)
                    {
                        grey.TakeTurn(round);
                        grum.TakeTurn(round);
                    }

                    class Monster(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                        public virtual string Verb => "hits";

                        public virtual int Strike(int round) => Damage;

                        public void TakeTurn(int round)
                        {
                            Console.WriteLine($"Round {round}: {Name} {Verb} you for {Strike(round)}.");
                        }
                    }

                    class Wolf(string name) : Monster(name, 7)
                    {
                        public override string Verb => "bites";
                    }

                    class Ogre(string name) : Monster(name, 10)
                    {
                        public override string Verb => "smashes";

                        public override int Strike(int round) => round % 3 == 0 ? Damage * 3 : Damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.5.d1",
                Prompt = "This should print `Grey bites at your leg.`, but Sharpen reports **CS0506**: 'Wolf.Attack()': cannot override inherited member 'Monster.Attack()' because it is not marked virtual, abstract, or override. Fix Monster, so wolves may replace its attack.",
                BrokenCode = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Attack();
                        }

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.",
                Hint = "A derived class can only override a method its base class has marked as replaceable. Which word does that?",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.5.d2",
                Prompt = "This should print `Ooze swallows your boots.`, but Sharpen reports **CS0115**: 'Slime.Atack()': no suitable method found to override. Fix it.",
                BrokenCode = """
                    var ooze = new Slime("Ooze");
                    ooze.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Slime(string name) : Monster(name)
                    {
                        public override void Atack()
                        {
                            Console.WriteLine($"{Name} swallows your boots.");
                        }
                    }
                    """,
                ExpectedOutput = "Ooze swallows your boots.",
                Hint = "An override must match a virtual method's name exactly. Compare the two names letter by letter.",
                Solution = """
                    var ooze = new Slime("Ooze");
                    ooze.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} lunges at you.");
                        }
                    }

                    class Slime(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} swallows your boots.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does virtual on a method allow?",
                null,
                ["Derived classes may replace it with their own version, using override", "The method runs faster", "Code outside the class may call it", "The method can be called without an object"],
                0,
                "virtual is the base class's permission to replace the method. Without it, override is CS0506."),
            new QuizQuestion(
                "Monster's TakeTurn calls Attack(). Wolf overrides Attack. Which Attack runs when you call grey.TakeTurn() on a wolf?",
                null,
                ["Wolf's: an override replaces the method for that object everywhere", "Monster's, because TakeTurn is written in Monster", "Both, Monster's first", "Neither: TakeTurn must be overridden too"],
                0,
                "Which version of a virtual method runs depends on the object's class, not on where the call is written."),
            new QuizQuestion(
                "What does CS0115 mean on public override void Atack()?",
                null,
                ["There's no virtual method called Atack in the base class to override", "Atack must be marked virtual", "The method must return a value", "Overrides can't be public"],
                0,
                "override needs something to replace. A misspelled name doesn't match the virtual method, so there's nothing to override."),
            new QuizQuestion(
                "A derived class writes public new void Attack(), and Monster's Attack is virtual. What happens in Monster's own code that calls Attack()?",
                null,
                ["It still runs Monster's Attack: new only hides it", "It runs the derived class's Attack", "It doesn't compile", "It runs both"],
                0,
                "new means method hiding, not overriding. Only code that calls Attack directly on the derived class finds the hiding version."),
            new QuizQuestion(
                "Can a property be virtual?",
                null,
                ["Yes, as in public virtual int Armour => 0;, overridden with public override int Armour => 6;", "No, only methods can be virtual", "Only if it has a set", "Only in a static class"],
                0,
                "Properties are made of methods underneath, their get and set, so they can be virtual and overridden just the same."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.5.c1", "What do virtual and override do?", "virtual lets a derived class replace a method or property; override is how the derived class writes its own version."),
            new RecapCard("2.8.5.c2", "A base class's method calls a virtual method. Which version runs?", "The one for the object's own class. A wolf's TakeTurn, written in Monster, still uses Wolf's override of Attack."),
            new RecapCard("2.8.5.c3", "What is method hiding, and why avoid it?", "A same-named member without override (warning CS0108 or CS0114). It doesn't replace the original, so the base class's code keeps using the old version."),
        ],
    };

    private static LessonContent CallingTheBaseVersion() => new()
    {
        LessonId = "2.8.6",
        Concept = """
            An override replaces. But often you don't want to replace the base class's work: you want to add to it. Monster's Describe prints a monster's name and health. A wolf's description should say all that, then add its pack. You could copy Monster's line into Wolf's override, and it would work today. The day Monster's Describe changes, the copy is out of date, and wolves describe themselves the old way.

            Inside a derived class, `base.Describe()` runs the base class's version of Describe. Lesson 2.8.4 said base means the base class's part of the object, so `base.Describe()` means "describe me the way my base class would". An override can do that, then add its own lines.

            Think of a recipe that says "make the plain loaf on page 12, then knead in a handful of cheese". It doesn't copy page 12. If the plain loaf gets better, so does the cheese loaf.

            **A wolf adds to Monster's description:**

            ```
            var grey = new Wolf("Grey", 4);
            grey.Describe();

            class Monster(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;

                public virtual void Describe()
                {
                    Console.WriteLine($"{Name}: {Health} health");
                }
            }

            class Wolf(string name, int packSize) : Monster(name, 45)
            {
                public int PackSize { get; } = packSize;

                public override void Describe()
                {
                    base.Describe();
                    Console.WriteLine($"Runs with a pack of {PackSize}.");
                }
            }
            ```

            ```text
            Grey: 45 health
            Runs with a pack of 4.
            ```

            **Piece by piece:**

            - `base.Describe();` runs Monster's Describe, for this wolf. It prints Grey's name and health.
            - The next line adds what's special about wolves.
            - Change Monster's Describe, say to show a level, and wolves pick up the change without a single edit to Wolf.

            **You choose where.** Call the base version first, last, or in the middle of your own lines, wherever its part belongs.

            **Keeping the base class's rules.** The most important use is a method that keeps a rule. Undead shrug off half of every blow, but Monster's TakeDamage is where health is kept at 0 or more. So a skeleton's override halves the damage and hands the rest to Monster:

            ```
            public override void TakeDamage(int amount)
            {
                base.TakeDamage(amount / 2);
            }
            ```

            The skeleton never touches Health itself, and Monster's rule still applies to it.

            **Values too.** base works with anything that gives back a value: `public override string Title() => $"Elite {base.Title()}";` puts a word in front of whatever the base class's Title gives.

            **The rules:**

            1. Inside a derived class, `base.Name(...)` runs the base class's version, even when this class overrides it.
            2. Use it in an override to add to the base class's work instead of copying it.
            3. Call it wherever its part belongs: before, after or between your own lines.
            4. It runs the nearest version above. In a longer family, that may be an override in the class just above.
            5. When the base version keeps a rule, call it rather than doing its job again.

            **Common mistakes:**

            - Leaving out `base.`: `Describe();` inside the override of Describe calls the override itself, which calls itself again, and again, until the program crashes with a stack overflow (lesson 1.14.4).
            - Using base in a static method: **CS1511**, Keyword 'base' is not available in a static method. A static method has no object, so it has no base part either.
            - Calling something the base class doesn't have: `base.Roar()` when Monster has no Roar is **CS0117**, 'Monster' does not contain a definition for 'Roar'.
            - Forgetting to call the base version when it keeps a rule. It compiles, but the rule is skipped: a skeleton whose override never calls `base.TakeDamage` can't be hurt at all.
            """,
        UnderTheHood = """
            Lesson 2.8.5 said a call to a virtual method is looked up on the object's class each time it runs. A call through base isn't. The compiler fixes it to exactly the base class's version, there and then. That's why `base.Describe()` inside Wolf's Describe can't loop back to Wolf's: it was never going to look at Wolf. In the IL, an ordinary call to a virtual method uses an instruction called callvirt, which does the lookup; a base call uses call, which runs exactly the method it names.

            In a longer family, base means one level up. If Beast overrides Describe and Wolf overrides it again, Wolf's `base.Describe()` runs Beast's. If Beast's calls `base.Describe()` too, that runs Monster's. Each level adds its piece and passes the rest up, much as constructors did in lesson 2.8.4.

            You'll meet this pattern well beyond your own classes. The custom inspector tools of unit 12.9 work exactly this way: you override one of Unity's methods, call base to keep everything Unity already does, and add your own part.
            """,
        Examples =
        [
            new WorkedExample(
                "A wolf adds to Monster's description",
                """
                var grey = new Wolf("Grey", 4);
                grey.Describe();

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public virtual void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Wolf(string name, int packSize) : Monster(name, 45)
                {
                    public int PackSize { get; } = packSize;

                    public override void Describe()
                    {
                        base.Describe();
                        Console.WriteLine($"Runs with a pack of {PackSize}.");
                    }
                }
                """,
                """
                This prints `Grey: 45 health` and then `Runs with a pack of 4.`

                Wolf overrides Describe, so `grey.Describe()` runs Wolf's version. Its first line, `base.Describe()`, runs Monster's, which prints the name and health. Then Wolf prints its own line.

                **Try this:** move `base.Describe();` below the pack line. The two lines swap, because you chose where the base version runs.
                """),
            new WorkedExample(
                "Bones that turn the blow",
                """
                var grey = new Wolf("Grey");
                var clatter = new Skeleton("Clatter");
                grey.TakeDamage(20);
                clatter.TakeDamage(20);
                clatter.TakeDamage(60);
                grey.Describe();
                clatter.Describe();

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public virtual void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name} takes {amount} damage.");
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}: {Health} health");
                    }
                }

                class Wolf(string name) : Monster(name, 45)
                {
                }

                class Skeleton(string name) : Monster(name, 40)
                {
                    public override void TakeDamage(int amount)
                    {
                        Console.WriteLine($"{Name}'s bones turn half the blow.");
                        base.TakeDamage(amount / 2);
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey takes 20 damage.
                Clatter's bones turn half the blow.
                Clatter takes 10 damage.
                Clatter's bones turn half the blow.
                Clatter takes 30 damage.
                Grey: 25 health
                Clatter: 0 health
                ```

                The skeleton's override says what's special about skeletons, then passes half the damage to Monster's TakeDamage. Monster's version does the rest: it keeps Health at 0 or more and prints the line. The second blow takes 30 from 30, and the rule holds.

                Health still has a private set. The skeleton couldn't change it if it tried, and it doesn't need to.

                **Try this:** take out the `base.TakeDamage(amount / 2);` line. The skeleton announces every blow and never loses a point of health.
                """),
            new WorkedExample(
                "Three levels of title",
                """
                var rat = new Monster("Rat");
                var morrow = new Champion("Morrow");
                Console.WriteLine(rat.Title());
                Console.WriteLine(morrow.Title());

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual string Title() => Name;
                }

                class Elite(string name) : Monster(name)
                {
                    public override string Title() => $"Elite {base.Title()}";
                }

                class Champion(string name) : Elite(name)
                {
                    public override string Title() => $"{base.Title()}, Champion of the Barrow";
                }
                """,
                """
                This prints `Rat` and then `Elite Morrow, Champion of the Barrow`.

                Champion's Title calls `base.Title()`, which is Elite's. Elite's calls `base.Title()` too, which is Monster's, and that gives the name. Each level wraps the answer from the level above: Monster gives `Morrow`, Elite makes it `Elite Morrow`, and Champion adds the rest.

                **Try this:** make an Elite called Ash and print its title. It stops at `Elite Ash`, because only champions add the last part.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bruno = new Bear("Bruno");
                bruno.Describe();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual void Describe()
                    {
                        Console.WriteLine($"Name: {Name}");
                    }
                }

                class Bear(string name) : Monster(name)
                {
                    public override void Describe()
                    {
                        Console.WriteLine("== Beast ==");
                        base.Describe();
                        Console.WriteLine("Loot: a pelt");
                    }
                }
                """,
                "What does this print?",
                ["== Beast == / Name: Bruno / Loot: a pelt", "Name: Bruno / == Beast == / Loot: a pelt", "== Beast == / Loot: a pelt", "Name: Bruno"],
                0,
                "The override runs its lines in order, and base.Describe() runs Monster's version right where it's written: in the middle."),
            new PredictQuestion(
                """
                var ash = new Champion("Ash");
                Console.WriteLine(ash.Title());

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual string Title() => Name;
                }

                class Elite(string name) : Monster(name)
                {
                    public override string Title() => $"Elite {base.Title()}";
                }

                class Champion(string name) : Elite(name)
                {
                    public override string Title() => $"{base.Title()} the Bold";
                }
                """,
                "What does this print?",
                ["Elite Ash the Bold", "Ash the Bold", "Elite Ash", "Elite Elite Ash the Bold"],
                0,
                "Champion's base.Title() runs Elite's, and Elite's base.Title() runs Monster's. So Monster gives Ash, Elite adds Elite in front, and Champion adds the Bold."),
            new PredictQuestion(
                """
                var clatter = new Skeleton("Clatter");
                clatter.TakeDamage(20);
                Console.WriteLine($"{clatter.Name}: {clatter.Health} health");

                class Monster(string name)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = 40;

                    public virtual void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }

                class Skeleton(string name) : Monster(name)
                {
                    public override void TakeDamage(int amount)
                    {
                        Console.WriteLine("Bones rattle.");
                    }
                }
                """,
                "What does this print?",
                ["Bones rattle. / Clatter: 40 health", "Bones rattle. / Clatter: 20 health", "Clatter: 20 health", "Error: an override must call base"],
                0,
                "The override replaces Monster's TakeDamage completely, and never calls base.TakeDamage, so the health never changes. C# doesn't make you call base; it's up to you."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Name first, then the pack",
                Prompt = """
                    Wolf's Describe only prints its pack. Make it run Monster's Describe first, with base, so it prints:

                    ```text
                    Grey: 45 health
                    Runs with a pack of 4.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey", 4);
                    grey.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Wolf(string name, int packSize) : Monster(name, 45)
                    {
                        public int PackSize { get; } = packSize;

                        public override void Describe()
                        {
                            Console.WriteLine($"Runs with a pack of {PackSize}.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey: 45 health\nRuns with a pack of 4.",
                MustContain = ["base.Describe();"],
                MustNotContain = ["45 health"],
                Hint = "One new line, at the top of Wolf's override: base, a dot and the method's name.",
                Solution = """
                    var grey = new Wolf("Grey", 4);
                    grey.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Wolf(string name, int packSize) : Monster(name, 45)
                    {
                        public int PackSize { get; } = packSize;

                        public override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine($"Runs with a pack of {PackSize}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A weapon's description",
                Prompt = """
                    Write `class Item(string name, int price)` with read-only `Name` and `Price` and a virtual `Describe` that prints them. Derive `Weapon(string name, int price, int damage)`, passing the name and price up, with a read-only `Damage`. Its override of Describe runs Item's version, then prints the damage on a line of its own, indented two spaces. Make an iron sword worth 30 gold that hits for 9, and describe it:

                    ```text
                    Iron sword: 30 gold
                      Hits for 9.
                    ```
                    """,
                ExpectedOutput = "Iron sword: 30 gold\n  Hits for 9.",
                MustContain = ["base.Describe();", "public override void Describe()"],
                MustNotContain = ["Iron sword: 30", "Hits for 9"],
                Hint = "Weapon's override is two lines: base.Describe(); and then its own WriteLine, with two spaces at the start of the string.",
                Solution = """
                    var sword = new Weapon("Iron sword", 30, 9);
                    sword.Describe();

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name}: {Price} gold");
                        }
                    }

                    class Weapon(string name, int price, int damage) : Item(name, price)
                    {
                        public int Damage { get; } = damage;

                        public override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine($"  Hits for {Damage}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Half the blow",
                Prompt = """
                    Write `class Monster(string name, int health)` with a read-only `Name`, a `Health` with a private set, a virtual `TakeDamage` that keeps health at 0 or more and prints the damage taken, and a `Describe`. Derive `Skeleton(string name)`, passing 40 health up. Its override of TakeDamage prints that its bones turn half the blow, then passes half the damage to Monster's version. Hit Clatter the skeleton for 30 and describe it:

                    ```text
                    Clatter's bones turn half the blow.
                    Clatter takes 15 damage.
                    Clatter: 25 health
                    ```
                    """,
                ExpectedOutput = "Clatter's bones turn half the blow.\nClatter takes 15 damage.\nClatter: 25 health",
                MustContain = ["base.TakeDamage(amount / 2);", "public virtual void TakeDamage(int amount)"],
                MustNotContain = ["15 damage", "25 health"],
                Hint = "The skeleton can't set Health, and doesn't need to: Monster's TakeDamage does that, rule and all.",
                Solution = """
                    var clatter = new Skeleton("Clatter");
                    clatter.TakeDamage(30);
                    clatter.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public virtual void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Skeleton(string name) : Monster(name, 40)
                    {
                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s bones turn half the blow.");
                            base.TakeDamage(amount / 2);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A stale copy",
                Prompt = """
                    Monster's Describe was changed to a new layout, but Bear's override copied the old one, so bears still describe themselves the old way. Replace the copied line with a call to the base version, so it prints:

                    ```text
                    == Bruno ==
                    Health: 80
                    Loot: a pelt
                    ```
                    """,
                StarterCode = """
                    var bruno = new Bear("Bruno");
                    bruno.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Console.WriteLine($"Health: {Health}");
                        }
                    }

                    class Bear(string name) : Monster(name, 80)
                    {
                        public override void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                            Console.WriteLine("Loot: a pelt");
                        }
                    }
                    """,
                ExpectedOutput = "== Bruno ==\nHealth: 80\nLoot: a pelt",
                MustContain = ["base.Describe();"],
                MustNotContain = ["{Name}: {Health} health"],
                Hint = "The first line of Bear's override is the stale copy. base.Describe() prints whatever Monster's layout is now, and always will.",
                Solution = """
                    var bruno = new Bear("Bruno");
                    bruno.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Console.WriteLine($"Health: {Health}");
                        }
                    }

                    class Bear(string name) : Monster(name, 80)
                    {
                        public override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine("Loot: a pelt");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the guardian's sheet",
                Prompt = """
                    Without looking back, write `class Hero(string name, int level)` with read-only `Name` and `Level` and a virtual `Describe` that prints the name and level. Derive `Guardian(string name, int level)`, passing both up, whose override of Describe runs Hero's version and then prints its resource. Make Bram, a level 4 guardian, and describe him:

                    ```text
                    Bram, level 4
                    Resource: rage
                    ```
                    """,
                ExpectedOutput = "Bram, level 4\nResource: rage",
                MustContain = ["base.Describe();", "class Guardian(string name, int level) : Hero(name, level)"],
                MustNotContain = ["Bram, level"],
                Hint = "Hero's Describe prints $\"{Name}, level {Level}\". Guardian's override calls it, then prints the resource line.",
                Solution = """
                    var bram = new Guardian("Bram", 4);
                    bram.Describe();

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name}, level {Level}");
                        }
                    }

                    class Guardian(string name, int level) : Hero(name, level)
                    {
                        public override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine("Resource: rage");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Champion of the pit",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name` and a virtual method `Title` that returns the name. Derive `Elite` from Monster, whose Title puts `Elite` in front of the base version's, and `Champion` from Elite, whose Title adds `, Champion of the Pit` after the base version's. Make a plain monster called Rat, an elite called Wolf, and a champion called Grum, and print each one's title:

                    ```text
                    Rat
                    Elite Wolf
                    Elite Grum, Champion of the Pit
                    ```
                    """,
                ExpectedOutput = "Rat\nElite Wolf\nElite Grum, Champion of the Pit",
                MustContain = ["class Elite(string name) : Monster(name)", "class Champion(string name) : Elite(name)", "base.Title()"],
                MustNotContain = ["Elite Wolf", "Elite Grum"],
                Hint = "Each Title can be one line with => and a $ string that has base.Title() inside its braces.",
                Solution = """
                    var rat = new Monster("Rat");
                    var wolf = new Elite("Wolf");
                    var grum = new Champion("Grum");
                    Console.WriteLine(rat.Title());
                    Console.WriteLine(wolf.Title());
                    Console.WriteLine(grum.Title());

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Title() => Name;
                    }

                    class Elite(string name) : Monster(name)
                    {
                        public override string Title() => $"Elite {base.Title()}";
                    }

                    class Champion(string name) : Elite(name)
                    {
                        public override string Title() => $"{base.Title()}, Champion of the Pit";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Armour on armour",
                Prompt = """
                    Write `class Monster(string name, int health)` with a read-only `Name`, a `Health` with a private set, a virtual computed property `Armour` of 1, a `TakeDamage` that subtracts Armour from the damage (never below 0), takes it from health (never below 0) and prints it, and a `Describe`. Derive `Goblin(string name)`, passing 30 health up, and `ArmouredGoblin(string name)` from Goblin, whose Armour is the base version's plus 4. Hit Snag the goblin and Krag the armoured goblin for 10 each, then describe both:

                    ```text
                    Snag takes 9 damage.
                    Krag takes 5 damage.
                    Snag: 21 health
                    Krag: 25 health
                    ```
                    """,
                ExpectedOutput = "Snag takes 9 damage.\nKrag takes 5 damage.\nSnag: 21 health\nKrag: 25 health",
                MustContain = ["public virtual int Armour", "base.Armour + 4", "class ArmouredGoblin(string name) : Goblin(name)"],
                MustNotContain = ["=> 5", "takes 9"],
                Hint = "base works on properties too: public override int Armour => base.Armour + 4;. Goblin itself needs no code in its braces.",
                Solution = """
                    var snag = new Goblin("Snag");
                    var krag = new ArmouredGoblin("Krag");
                    snag.TakeDamage(10);
                    krag.TakeDamage(10);
                    snag.Describe();
                    krag.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public virtual int Armour => 1;

                        public void TakeDamage(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            Console.WriteLine($"{Name} takes {taken} damage.");
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Goblin(string name) : Monster(name, 30)
                    {
                    }

                    class ArmouredGoblin(string name) : Goblin(name)
                    {
                        public override int Armour => base.Armour + 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rage turns the blow",
                Prompt = """
                    Write `class Hero(string name, int health)` with a read-only `Name`, a `Health` with a private set, and a virtual `TakeHit(int damage)` that takes the damage from health (never below 0) and prints the damage and health.

                    Derive `Guardian(string name)`, passing 100 health up, with a private field `_rage`. Its override of TakeHit adds the damage to its rage. If the rage has reached 20, it spends 20, prints that the guardian roars and turns the blow aside, and halves the damage. Either way, it then hands the damage to Hero's version.

                    Make Wren, a plain hero with 80 health, and Bram the guardian. Wren takes a hit of 15. Bram takes hits of 12, 10, 8 and 14, from an array, with a foreach loop:

                    ```text
                    Wren takes 15. Health: 65
                    Bram takes 12. Health: 88
                    Bram roars and turns the blow aside!
                    Bram takes 5. Health: 83
                    Bram takes 8. Health: 75
                    Bram roars and turns the blow aside!
                    Bram takes 7. Health: 68
                    ```
                    """,
                ExpectedOutput = "Wren takes 15. Health: 65\nBram takes 12. Health: 88\nBram roars and turns the blow aside!\nBram takes 5. Health: 83\nBram takes 8. Health: 75\nBram roars and turns the blow aside!\nBram takes 7. Health: 68",
                MustContain = ["public override void TakeHit(int damage)", "base.TakeHit(", "foreach"],
                MustNotContain = ["Health: 88", "83"],
                Hint = "Inside the override, work out the damage to pass on in a local variable: the full damage, or half of it after a roar. Then call base.TakeHit with it, once.",
                Solution = """
                    var wren = new Hero("Wren", 80);
                    var bram = new Guardian("Bram");
                    wren.TakeHit(15);

                    int[] hits = [12, 10, 8, 14];
                    foreach (int hit in hits)
                    {
                        bram.TakeHit(hit);
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public virtual void TakeHit(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                            Console.WriteLine($"{Name} takes {damage}. Health: {Health}");
                        }
                    }

                    class Guardian(string name) : Hero(name, 100)
                    {
                        private int _rage;

                        public override void TakeHit(int damage)
                        {
                            _rage += damage;
                            int taken = damage;
                            if (_rage >= 20)
                            {
                                _rage -= 20;
                                Console.WriteLine($"{Name} roars and turns the blow aside!");
                                taken = damage / 2;
                            }

                            base.TakeHit(taken);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.6.d1",
                Prompt = """
                    The skeleton should take half of each blow, but it never loses any health at all. Fix it so it prints:

                    ```text
                    Clatter's bones turn half the blow.
                    Clatter's bones turn half the blow.
                    Clatter: 20 health
                    ```
                    """,
                BrokenCode = """
                    var clatter = new Skeleton("Clatter");
                    clatter.TakeDamage(16);
                    clatter.TakeDamage(24);
                    clatter.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public virtual void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Skeleton(string name) : Monster(name, 40)
                    {
                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s bones turn half the blow.");
                        }
                    }
                    """,
                ExpectedOutput = "Clatter's bones turn half the blow.\nClatter's bones turn half the blow.\nClatter: 20 health",
                Hint = "The override replaces Monster's TakeDamage completely. Which call would hand half the damage on to the version that changes Health?",
                Solution = """
                    var clatter = new Skeleton("Clatter");
                    clatter.TakeDamage(16);
                    clatter.TakeDamage(24);
                    clatter.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public virtual void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class Skeleton(string name) : Monster(name, 40)
                    {
                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s bones turn half the blow.");
                            base.TakeDamage(amount / 2);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.6.d2",
                Prompt = """
                    A bear's description should start with Monster's heading, but the heading comes last. Fix it so it prints:

                    ```text
                    == Bruno ==
                    Health: 80
                    Loot: a pelt
                    ```
                    """,
                BrokenCode = """
                    var bruno = new Bear("Bruno");
                    bruno.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Console.WriteLine($"Health: {Health}");
                        }
                    }

                    class Bear(string name) : Monster(name, 80)
                    {
                        public override void Describe()
                        {
                            Console.WriteLine("Loot: a pelt");
                            base.Describe();
                        }
                    }
                    """,
                ExpectedOutput = "== Bruno ==\nHealth: 80\nLoot: a pelt",
                Hint = "base.Describe() runs Monster's lines exactly where it's written in the override.",
                Solution = """
                    var bruno = new Bear("Bruno");
                    bruno.Describe();

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Console.WriteLine($"Health: {Health}");
                        }
                    }

                    class Bear(string name) : Monster(name, 80)
                    {
                        public override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine("Loot: a pelt");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside Wolf's override of Describe, what does base.Describe() do?",
                null,
                ["It runs Monster's Describe for this wolf", "It runs Wolf's Describe again", "It makes a new Monster and describes it", "It describes every monster in the game"],
                0,
                "base means the base class's part of this object, so base.Describe() runs the base class's version, for the same wolf."),
            new QuizQuestion(
                "What does new Champion(\"Ash\").Title() give?",
                """
                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual string Title() => Name;
                }

                class Elite(string name) : Monster(name)
                {
                    public override string Title() => $"Elite {base.Title()}";
                }

                class Champion(string name) : Elite(name)
                {
                    public override string Title() => $"{base.Title()} the Bold";
                }
                """,
                ["Elite Ash the Bold", "Ash the Bold", "Elite Ash", "Ash"],
                0,
                "Each base.Title() runs the version one level up, and each level wraps what it gets back."),
            new QuizQuestion(
                "Why call base.TakeDamage(...) in an override, instead of copying Monster's lines into it?",
                null,
                ["Monster's rules, such as never going below 0, stay in one place and still apply", "Copied lines run slower", "Overrides can't set properties", "C# requires every override to call base"],
                0,
                "The base version keeps the rule. Calling it means any change to the rule reaches every kind of monster, and a private set on Health stays private."),
            new QuizQuestion(
                "An override of Describe calls Describe() instead of base.Describe(). What happens?",
                null,
                ["It calls itself again and again, until the program crashes with a stack overflow", "It runs the base version", "It doesn't compile", "It runs once and stops"],
                0,
                "Without base, the call means this object's Describe: the override itself. It never stops calling itself."),
            new QuizQuestion(
                "Beast overrides Describe, and Wolf, derived from Beast, overrides it again. Which version does base.Describe() in Wolf run?",
                null,
                ["Beast's", "Monster's", "Wolf's", "All of them, from the top"],
                0,
                "base means one level up: the nearest version above. If Beast's version calls base too, Monster's runs as well."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.6.c1", "What does base.Method() do inside an override?", "It runs the base class's version, so the override can add to it instead of copying it."),
            new RecapCard("2.8.6.c2", "Why call base.TakeDamage(...) in an override?", "So the base class's rules, such as keeping health at 0 or more, still apply to the derived class."),
            new RecapCard("2.8.6.c3", "In a chain of overrides, which version does base.X() run?", "The nearest one above: the base class's version, which may itself be an override that calls base."),
        ],
    };

    private static LessonContent AbstractClasses() => new()
    {
        LessonId = "2.8.7",
        Concept = """
            Look at Monster from the last two lessons. `new Monster("Rat")` makes a plain monster, but Emberfall has no such thing. Every creature is some kind of monster: a wolf, a skeleton, a troll. And Monster's virtual Attack had to invent a vague body, "lunges at you", only so that something was there.

            An **abstract class** is a class that can't be made with new. It's a plan that derived classes finish. An **abstract method** is a method with no body, in an abstract class: it says the method exists, and every derived class must override it to say what it does.

            Think of the bounty form at the guild hall. It has every heading printed: the creature, the reward, where it was last seen. Nobody pins a blank form on the board. Each bounty is a filled-in copy, and a copy with an empty box isn't accepted.

            **A plan for every monster:**

            ```
            var grey = new Wolf("Grey");
            grey.TakeTurn();

            abstract class Monster(string name)
            {
                public string Name { get; } = name;

                public void TakeTurn()
                {
                    Console.WriteLine($"-- {Name}'s turn --");
                    Attack();
                }

                public abstract void Attack();
            }

            class Wolf(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine($"{Name} bites at your leg.");
                }
            }
            ```

            ```text
            -- Grey's turn --
            Grey bites at your leg.
            ```

            **Piece by piece:**

            - `abstract class Monster` means `new Monster("Rat")` is now an error. Only classes derived from it can be made.
            - `public abstract void Attack();` has no body: a semicolon where the braces would be. Every monster can attack, but Monster doesn't say how.
            - Wolf overrides Attack, with override, exactly as for a virtual method. If it didn't, Wolf wouldn't compile.
            - The rest of Monster is ordinary: the name, its primary constructor and TakeTurn, which calls Attack knowing every monster you can actually make has one.

            **Properties too.** `public abstract string Family { get; }` says every monster belongs to a family, and each derived class answers with `public override string Family => "Beast";`.

            **abstract or virtual?** A virtual method has a usual version that derived classes may replace. An abstract one has none, and they must. Use virtual when there's a sensible default, and abstract when each kind must decide for itself.

            **The rules:**

            1. Write abstract before class to stop it being made with new.
            2. An abstract method has no body: just its signature and a semicolon.
            3. Only an abstract class can have abstract members.
            4. A derived class that can be made must override every abstract member it inherits.
            5. An abstract class can still have everything else a class has: fields, properties, constructors, and ordinary and virtual methods.
            6. A derived class can be abstract too, filling in some jobs and leaving the rest to its own derived classes.

            **Common mistakes:**

            - Making one with new: `new Monster("Rat")` is **CS0144**, Cannot create an instance of the abstract type or interface 'Monster'.
            - A missing override: **CS0534**, 'Wolf' does not implement inherited abstract member 'Monster.Attack()'.
            - Giving an abstract method a body: **CS0500**, 'Monster.Attack()' cannot declare a body because it is marked abstract.
            - An abstract method in a class that isn't abstract: **CS0513**, 'Monster.Attack()' is abstract but it is contained in non-abstract type 'Monster'.
            - Calling `base.Attack()` when Attack is abstract: **CS0205**, Cannot call an abstract base member: 'Monster.Attack()'. There's no base version to run.
            """,
        UnderTheHood = """
            An abstract method is a virtual method with an empty slot in the class's table of virtual methods from lesson 2.8.5. A class you can make with new must have every slot filled, so the compiler checks that each one is overridden somewhere on the way down. That's what CS0534 is telling you.

            An abstract class still has constructors, and they still run: when you make a wolf, Monster's constructor builds the Monster part, as in lesson 2.8.4. Only derived classes can ever call it, so many programmers write an abstract class's constructor as protected, as in `protected Monster(string name)`, to say exactly that.

            Unit 2.10 shows interfaces: another kind of plan, with no fields or constructors, but a class can follow many of them at once. Lesson 2.10.5 compares the two and helps you choose.

            Don't make everything abstract. If most monsters flee when they're badly hurt, a virtual property with true as its usual answer, overridden by the undead, says that better than making every class answer the same question.
            """,
        Examples =
        [
            new WorkedExample(
                "A plan for every monster",
                """
                var grey = new Wolf("Grey");
                grey.TakeTurn();

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"-- {Name}'s turn --");
                        Attack();
                    }

                    public abstract void Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites at your leg.");
                    }
                }
                """,
                """
                This prints `-- Grey's turn --` and then `Grey bites at your leg.`

                Monster is a plan: it says every monster has a name, takes turns the same way, and can attack. It leaves the attack itself to each kind. Wolf fills it in, so wolves can be made.

                **Try this:** add `var rat = new Monster("Rat");` at the top and read the error, CS0144. Then take it out, and delete Wolf's override instead to see CS0534.
                """),
            new WorkedExample(
                "Every monster has a family",
                """
                var grey = new Wolf("Grey");
                var clatter = new Skeleton("Clatter");
                grey.Describe();
                clatter.Describe();

                abstract class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                    public abstract string Family { get; }

                    public void Describe()
                    {
                        Console.WriteLine($"{Name} ({Family}): {Health} health");
                    }
                }

                class Wolf(string name) : Monster(name, 45)
                {
                    public override string Family => "Beast";
                }

                class Skeleton(string name) : Monster(name, 40)
                {
                    public override string Family => "Undead";
                }
                """,
                """
                This prints `Grey (Beast): 45 health` and then `Clatter (Undead): 40 health`.

                Family is an abstract property: Monster says every monster has one, and Describe uses it, but only the derived classes know the answer. Each overrides it with one line.

                **Try this:** add `class Troll(string name) : Monster(name, 90)` with no body. The compiler won't accept it until you give it a family.
                """),
            new WorkedExample(
                "Abstract in the middle",
                """
                var grey = new Wolf("Grey");
                grey.TakeTurn();
                grey.ShowLoot();

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract void Attack();
                    public abstract string Loot();

                    public void TakeTurn()
                    {
                        Console.WriteLine($"-- {Name}'s turn --");
                        Attack();
                    }

                    public void ShowLoot()
                    {
                        Console.WriteLine($"{Name} leaves {Loot()}.");
                    }
                }

                abstract class Beast(string name) : Monster(name)
                {
                    public override string Loot() => "a pelt";
                }

                class Wolf(string name) : Beast(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites at your leg.");
                    }
                }
                """,
                """
                This prints:

                ```text
                -- Grey's turn --
                Grey bites at your leg.
                Grey leaves a pelt.
                ```

                Monster has two abstract methods. Beast fills in one of them, Loot, for every beast, because beasts always leave pelts. It leaves Attack alone, so Beast must be abstract too: you can't make a plain beast. Wolf fills in the last one, and wolves can be made.

                **Try this:** add `class Bear(string name) : Beast(name)` with its own Attack. It gets the pelt without writing a word about loot.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var grey = new Wolf("Grey");
                var clatter = new Skeleton("Clatter");
                grey.TakeTurn();
                clatter.TakeTurn();

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.Write($"{Name}: ");
                        Attack();
                    }

                    public abstract void Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override void Attack() => Console.WriteLine("bite!");
                }

                class Skeleton(string name) : Monster(name)
                {
                    public override void Attack() => Console.WriteLine("slash!");
                }
                """,
                "What does this print?",
                ["Grey: bite! / Clatter: slash!", "Grey: / Clatter:", "Error CS0144: Monster is abstract", "Grey: bite! / Clatter: bite!"],
                0,
                "Nothing makes a plain Monster, so there's no CS0144. Each object's TakeTurn calls its own class's Attack. Write leaves the line open, so the attack finishes it."),
            new PredictQuestion(
                """
                var thing = new Monster("Thing");

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                    public abstract void Attack();
                }
                """,
                "What happens when you run this?",
                ["Error CS0144: an abstract class can't be made with new", "It makes a monster whose Attack does nothing", "Error CS0534: Attack isn't overridden", "It runs, but calling Attack crashes"],
                0,
                "An abstract class is only a plan. You make objects of classes derived from it, which fill in what it leaves out."),
            new PredictQuestion(
                """
                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                    public abstract void Attack();
                    public abstract string Family { get; }
                }

                class Bat(string name) : Monster(name)
                {
                    public override void Attack() => Console.WriteLine("The bat bites.");
                }
                """,
                "What does the compiler say?",
                ["Error CS0534: Bat doesn't override Family", "Nothing: one override is enough", "Error CS0144: Bat can't be made", "Warning: Family is never used"],
                0,
                "A class that can be made must override every abstract member it inherits, properties included. Bat overrides Attack but not Family."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "No plain monsters",
                Prompt = """
                    Emberfall has no plain monsters, and Monster's Attack is only a placeholder. Make Monster an abstract class and Attack an abstract method with no body. Then delete the lines that make Thing and give it a turn, which no longer compile, so the program prints:

                    ```text
                    -- Grey's turn --
                    Grey bites at your leg.
                    ```
                    """,
                StarterCode = """
                    var thing = new Monster("Thing");
                    var grey = new Wolf("Grey");
                    thing.TakeTurn();
                    grey.TakeTurn();

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} does something vague.");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
                ExpectedOutput = "-- Grey's turn --\nGrey bites at your leg.",
                MustContain = ["abstract class Monster", "public abstract void Attack();"],
                MustNotContain = ["vague", "Thing"],
                Hint = "abstract goes in front of class, and in place of virtual on Attack. The abstract method ends with a semicolon instead of a body.",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A book of spells",
                Prompt = """
                    Write `abstract class Spell(string name)` with a read-only `Name`, an abstract method `Cast`, and a method `Use` that prints `You speak the words of` and the name, then calls Cast. Derive `Firebolt` and `Frost`, each with a constructor that takes no parameters and passes its own name up with base(...), and an override of Cast. Make one of each and use them:

                    ```text
                    You speak the words of Firebolt.
                    A bolt of fire streaks out.
                    You speak the words of Frost.
                    Ice creeps across the ground.
                    ```
                    """,
                ExpectedOutput = "You speak the words of Firebolt.\nA bolt of fire streaks out.\nYou speak the words of Frost.\nIce creeps across the ground.",
                MustContain = ["abstract class Spell", "public abstract void Cast();", ": base(\"Firebolt\")"],
                MustNotContain = ["words of Firebolt", "words of Frost"],
                Hint = "Firebolt's constructor is public Firebolt() : base(\"Firebolt\") { }. Use lives in Spell and is written once.",
                Solution = """
                    var firebolt = new Firebolt();
                    var frost = new Frost();
                    firebolt.Use();
                    frost.Use();

                    abstract class Spell(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Cast();

                        public void Use()
                        {
                            Console.WriteLine($"You speak the words of {Name}.");
                            Cast();
                        }
                    }

                    class Firebolt : Spell
                    {
                        public Firebolt() : base("Firebolt")
                        {
                        }

                        public override void Cast()
                        {
                            Console.WriteLine("A bolt of fire streaks out.");
                        }
                    }

                    class Frost : Spell
                    {
                        public Frost() : base("Frost")
                        {
                        }

                        public override void Cast()
                        {
                            Console.WriteLine("Ice creeps across the ground.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "How hard they hit",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, an abstract read-only int property `Damage`, and a method `Attack` that prints the name and how hard it hits. Derive `Rat`, whose Damage is 3, and `Ogre`, whose Damage is 14, each passing its name up. Make Nibbles the rat and Grum the ogre, and have both attack:

                    ```text
                    Nibbles hits you for 3.
                    Grum hits you for 14.
                    ```
                    """,
                ExpectedOutput = "Nibbles hits you for 3.\nGrum hits you for 14.",
                MustContain = ["public abstract int Damage { get; }", "public override int Damage"],
                MustNotContain = ["for 3", "for 14"],
                Hint = "Each derived class overrides Damage in one line, as in public override int Damage => 3;.",
                Solution = """
                    var nibbles = new Rat("Nibbles");
                    var grum = new Ogre("Grum");
                    nibbles.Attack();
                    grum.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public abstract int Damage { get; }

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} hits you for {Damage}.");
                        }
                    }

                    class Rat(string name) : Monster(name)
                    {
                        public override int Damage => 3;
                    }

                    class Ogre(string name) : Monster(name)
                    {
                        public override int Damage => 14;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Fill in the form",
                Prompt = """
                    This program won't run. Sharpen reports **CS0534**: 'Bat' does not implement inherited abstract member 'Monster.Attack()'. Give Bat its attack, printing the name followed by `dives at your face.`, so it prints:

                    ```text
                    -- Flit's turn --
                    Flit dives at your face.
                    ```
                    """,
                StarterCode = """
                    var flit = new Bat("Flit");
                    flit.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    class Bat(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "-- Flit's turn --\nFlit dives at your face.",
                MustContain = ["public override void Attack()"],
                Hint = "An abstract method is overridden just like a virtual one.",
                Solution = """
                    var flit = new Bat("Flit");
                    flit.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    class Bat(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} dives at your face.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: things you use",
                Prompt = """
                    Without looking back, write `abstract class Item(string name)` with a read-only `Name` and an abstract method `Use`. Derive `Potion` and `Scroll`, each passing its name up and overriding Use. Make a red tonic and a scroll of light, and use both:

                    ```text
                    You drink the red tonic. +20 health.
                    You read the scroll of light. It crumbles to dust.
                    ```
                    """,
                ExpectedOutput = "You drink the red tonic. +20 health.\nYou read the scroll of light. It crumbles to dust.",
                MustContain = ["abstract class Item", "public abstract void Use();", "public override void Use()"],
                MustNotContain = ["drink the red", "read the scroll"],
                Hint = "The potion is new Potion(\"red tonic\"). Each override prints its line with $ and Name.",
                Solution = """
                    var tonic = new Potion("red tonic");
                    var scroll = new Scroll("scroll of light");
                    tonic.Use();
                    scroll.Use();

                    abstract class Item(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Use();
                    }

                    class Potion(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine($"You drink the {Name}. +20 health.");
                        }
                    }

                    class Scroll(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine($"You read the {Name}. It crumbles to dust.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The undead never flee",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, an abstract method `Attack`, an abstract read-only bool property `FleesWhenHurt`, and a method `Describe` that prints the name and `flees when hurt? yes` or `no`. Then:

                    - `Wolf`, derived from Monster: it flees when hurt, and bites at your leg;
                    - `abstract class Undead`, derived from Monster: it answers FleesWhenHurt with false for every undead, and leaves Attack alone;
                    - `Skeleton`, derived from Undead: it swings a rusty blade.

                    Make Grey the wolf and Clatter the skeleton, and describe each one and have it attack:

                    ```text
                    Grey: flees when hurt? yes
                    Grey bites at your leg.
                    Clatter: flees when hurt? no
                    Clatter swings a rusty blade.
                    ```
                    """,
                ExpectedOutput = "Grey: flees when hurt? yes\nGrey bites at your leg.\nClatter: flees when hurt? no\nClatter swings a rusty blade.",
                MustContain = ["public abstract bool FleesWhenHurt { get; }", "abstract class Undead", "class Skeleton(string name) : Undead(name)"],
                MustNotContain = ["? yes", "? no"],
                Hint = "Undead overrides FleesWhenHurt with false, but not Attack, so it must be abstract. In Describe, ?: turns the bool into yes or no.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var clatter = new Skeleton("Clatter");
                    grey.Describe();
                    grey.Attack();
                    clatter.Describe();
                    clatter.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public abstract bool FleesWhenHurt { get; }

                        public abstract void Attack();

                        public void Describe()
                        {
                            string answer = FleesWhenHurt ? "yes" : "no";
                            Console.WriteLine($"{Name}: flees when hurt? {answer}");
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override bool FleesWhenHurt => true;

                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public override bool FleesWhenHurt => false;
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} swings a rusty blade.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every calling has a weakness",
                Prompt = """
                    In Emberfall, every calling has a resource and a designed weakness. Write `abstract class Calling` with three abstract read-only string properties, `Name`, `Resource` and `Weakness`, and a method `Describe`. Derive `Guardian` (rage, slow to start), `Ranger` (focus, fragile up close) and `LeyMage` (Ley-mage, mana, overheats), each overriding all three. Make one of each and describe them:

                    ```text
                    Guardian: fights with rage. Weakness: slow to start.
                    Ranger: fights with focus. Weakness: fragile up close.
                    Ley-mage: fights with mana. Weakness: overheats.
                    ```
                    """,
                ExpectedOutput = "Guardian: fights with rage. Weakness: slow to start.\nRanger: fights with focus. Weakness: fragile up close.\nLey-mage: fights with mana. Weakness: overheats.",
                MustContain = ["abstract class Calling", "public abstract string Weakness { get; }", "public override string Weakness"],
                MustNotContain = ["with rage", "with focus", "with mana"],
                Hint = "With Name abstract too, the classes need no constructors. Each derived class overrides three properties, one line each.",
                Solution = """
                    var guardian = new Guardian();
                    var ranger = new Ranger();
                    var leyMage = new LeyMage();
                    guardian.Describe();
                    ranger.Describe();
                    leyMage.Describe();

                    abstract class Calling
                    {
                        public abstract string Name { get; }
                        public abstract string Resource { get; }
                        public abstract string Weakness { get; }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: fights with {Resource}. Weakness: {Weakness}.");
                        }
                    }

                    class Guardian : Calling
                    {
                        public override string Name => "Guardian";
                        public override string Resource => "rage";
                        public override string Weakness => "slow to start";
                    }

                    class Ranger : Calling
                    {
                        public override string Name => "Ranger";
                        public override string Resource => "focus";
                        public override string Weakness => "fragile up close";
                    }

                    class LeyMage : Calling
                    {
                        public override string Name => "Ley-mage";
                        public override string Resource => "mana";
                        public override string Weakness => "overheats";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Read the tell",
                Prompt = """
                    In Emberfall, every enemy has a tell: the same words every time, warning you what's coming. Write `abstract class Monster(string name)` with a read-only `Name`; two abstract read-only string properties, `Tell` and `Verb`; an abstract method `int Strike(int round)`; and a method `int TakeTurn(int round)` that works out the strike, prints the tell, prints the attack, and returns the damage.

                    Derive `Wolf`, whose tell is its name followed by `'s ears flatten.`, whose verb is `bites` and whose strike is always 7, and `Ogre`, whose tell is its name followed by `raises its club high.`, whose verb is `smashes`, and whose strike is 10, or 20 on even rounds.

                    Make Grey the wolf and Grum the ogre. You start with 100 health. With a for loop over two rounds, print the round, give each monster its turn, take the damage it returns from your health, and print what you have left:

                    ```text
                    Round 1
                    Grey's ears flatten.
                    Grey bites you for 7.
                    Grum raises its club high.
                    Grum smashes you for 10.
                    You have 83 health.
                    Round 2
                    Grey's ears flatten.
                    Grey bites you for 7.
                    Grum raises its club high.
                    Grum smashes you for 20.
                    You have 56 health.
                    ```
                    """,
                ExpectedOutput = "Round 1\nGrey's ears flatten.\nGrey bites you for 7.\nGrum raises its club high.\nGrum smashes you for 10.\nYou have 83 health.\nRound 2\nGrey's ears flatten.\nGrey bites you for 7.\nGrum raises its club high.\nGrum smashes you for 20.\nYou have 56 health.",
                MustContain = ["abstract class Monster", "public abstract int Strike(int round);", "public abstract string Tell { get; }", "for ("],
                MustNotContain = ["83", "56"],
                Hint = "Tell can use Name: public override string Tell => $\"{Name}'s ears flatten.\";. In the loop, health -= grey.TakeTurn(round); takes the damage it returns.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var grum = new Ogre("Grum");
                    int health = 100;

                    for (int round = 1; round <= 2; round++)
                    {
                        Console.WriteLine($"Round {round}");
                        health -= grey.TakeTurn(round);
                        health -= grum.TakeTurn(round);
                        Console.WriteLine($"You have {health} health.");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Tell { get; }
                        public abstract string Verb { get; }

                        public abstract int Strike(int round);

                        public int TakeTurn(int round)
                        {
                            int damage = Strike(round);
                            Console.WriteLine(Tell);
                            Console.WriteLine($"{Name} {Verb} you for {damage}.");
                            return damage;
                        }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Tell => $"{Name}'s ears flatten.";
                        public override string Verb => "bites";

                        public override int Strike(int round) => 7;
                    }

                    class Ogre(string name) : Monster(name)
                    {
                        public override string Tell => $"{Name} raises its club high.";
                        public override string Verb => "smashes";

                        public override int Strike(int round) => round % 2 == 0 ? 20 : 10;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.7.d1",
                Prompt = "This should print `Grey bites at your leg.`, but Sharpen reports **CS0144**: Cannot create an instance of the abstract type or interface 'Monster'. Someone tried to test Monster on its own. Make a wolf called Grey instead.",
                BrokenCode = """
                    var grey = new Monster("Grey");
                    grey.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.",
                Hint = "An abstract class can't be made with new. Which class derived from it can?",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.7.d2",
                Prompt = "This should print `Wisp's touch chills you to the bone.`, but Sharpen reports **CS0500**: 'Monster.Attack()' cannot declare a body because it is marked abstract. Fix it.",
                BrokenCode = """
                    var wisp = new Ghost("Wisp");
                    wisp.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack()
                        {
                        }
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Wisp's touch chills you to the bone.",
                Hint = "An abstract method has no body at all, not even empty braces. It ends with a semicolon.",
                Solution = """
                    var wisp = new Ghost("Wisp");
                    wisp.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can't you do with an abstract class?",
                null,
                ["Make an object of it with new", "Give it a constructor", "Give it ordinary methods with bodies", "Derive other classes from it"],
                0,
                "An abstract class is a plan. It can have constructors, fields and methods, but you only make objects of classes derived from it."),
            new QuizQuestion(
                "What's the difference between a virtual method and an abstract one?",
                null,
                ["A virtual method has a usual body derived classes may replace; an abstract one has none, and they must override it", "There's no difference", "An abstract method runs faster", "Virtual methods can only be in abstract classes"],
                0,
                "virtual offers a default and allows a change. abstract offers nothing and requires one."),
            new QuizQuestion(
                "What does CS0534 mean?",
                null,
                ["A class that can be made doesn't override one of the abstract members it inherits", "An abstract class was made with new", "An abstract method has a body", "A class has two base classes"],
                0,
                "Every abstract member must be filled in somewhere on the way down to a class you can make. The message names the one that's missing."),
            new QuizQuestion(
                "Can an abstract class have a constructor?",
                null,
                ["Yes: it runs when a derived object is made, called through base(...)", "No: abstract classes can't be made, so constructors are an error", "Only a static one", "Only if all its methods are abstract"],
                0,
                "The Monster part of a wolf still has to be set up. Only derived classes can call the constructor, so it's often marked protected."),
            new QuizQuestion(
                "Beast is derived from abstract Monster, which has an abstract Attack. Beast doesn't override Attack. What must be true?",
                null,
                ["Beast must be abstract too, or it won't compile", "Beast gets an empty Attack", "Beast's objects crash when they attack", "Nothing: Attack is optional"],
                0,
                "A class that leaves an abstract member unfilled can't be made, so it must be marked abstract (or it's CS0534). Its own derived classes then fill it in."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.7.c1", "What is an abstract class?", "A class marked abstract that can't be made with new: a plan that derived classes finish."),
            new RecapCard("2.8.7.c2", "What is an abstract method?", "A method with no body, just its signature and a semicolon, in an abstract class. Every derived class that can be made must override it."),
            new RecapCard("2.8.7.c3", "When do you choose abstract over virtual?", "abstract when every kind must decide for itself; virtual when there's a sensible usual version they may replace."),
        ],
    };

    private static LessonContent SealedClasses() => new()
    {
        LessonId = "2.8.8",
        Concept = """
            Some classes are finished. A wolf in Emberfall is a wolf, and nothing in the design needs a special kind of wolf class. If someone later derives AlphaWolf from Wolf and overrides its attack, wolves' rules can change in ways Wolf's author never planned for.

            A class marked **sealed** can't be inherited from. It's the end of its line. You can make it, use it and call its methods as normal, but no class can be derived from it.

            Think of the wax seal on a king's decree. Anyone can read it and follow it, but nobody can open it up and add a clause of their own.

            **A finished wolf:**

            ```
            var grey = new Wolf("Grey");
            grey.TakeTurn();

            abstract class Monster(string name)
            {
                public string Name { get; } = name;

                public void TakeTurn()
                {
                    Console.WriteLine($"-- {Name}'s turn --");
                    Attack();
                }

                public abstract void Attack();
            }

            sealed class Wolf(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine($"{Name} bites at your leg.");
                }
            }
            ```

            ```text
            -- Grey's turn --
            Grey bites at your leg.
            ```

            **Piece by piece:**

            - `sealed class Wolf` works exactly like before: wolves are made, take turns and bite. Sealing changes nothing about what a wolf does.
            - It only changes what other classes can do. `class AlphaWolf : Wolf` is now an error.
            - Wolf can still be derived from Monster, and still overrides Attack. Sealed is about what comes after Wolf, not before it.

            **Sealing one override.** Sometimes a family has a rule that must never change further down. Every beast leaves a pelt, so Beast can seal its override of Loot:

            ```
            public sealed override string Loot() => "a pelt";
            ```

            A wolf, derived from Beast, can still override everything else, but not Loot.

            **Why seal?** A class built for inheritance is a promise: which methods are virtual, what its protected members do. A sealed class promises nothing to derived classes, so you can change its insides freely. Unsealing a class later is easy and breaks nothing; sealing one that others already derive from breaks them all. So many professional teams seal every class that isn't designed to be inherited from. .NET does too: string is sealed.

            **The rules:**

            1. `sealed class`: the class can be made and used, but not inherited from.
            2. `sealed override`: this override is the last; classes further down can't override it again.
            3. sealed on a method only goes with override. A method that isn't virtual already can't be overridden.
            4. A class can't be both abstract and sealed.
            5. Sealing changes nothing about what objects do, only what other classes can do.

            **Common mistakes:**

            - Deriving from a sealed class: **CS0509**, 'AlphaWolf': cannot derive from sealed type 'Wolf'.
            - Overriding a sealed override: **CS0239**, 'Wolf.Loot()': cannot override inherited member 'Beast.Loot()' because it is sealed.
            - sealed on a method that isn't an override: **CS0238**, 'Monster.TakeTurn()' cannot be sealed because it is not an override.
            - abstract and sealed together: **CS0418**. An abstract class needs derived classes before anything can be made, and sealed forbids them.
            - A new virtual method in a sealed class: **CS0549**. Nothing could ever override it. A new protected member in a sealed class gets warning **CS0628** for the same reason: no derived class will ever use it.
            """,
        UnderTheHood = """
            When the runtime knows a class is sealed, it knows no derived class can replace its methods. So for a call on a variable of a sealed class, it can sometimes skip the virtual lookup from lesson 2.8.5 and jump straight to the method. It's a small gain, but it's free.

            The bigger reason is design. Lesson 2.8.3 said protected members are promises to derived classes, including ones not yet written. Every virtual method is a promise too: derived classes may replace it, and the base class's own code must still work when they do. A sealed class has no derived classes to keep promises to.

            string is sealed, which is why you can't write a class derived from string. Unit 2.16 shows extension methods, the way to add methods of your own to types you can't inherit from. And unit 2.11's structs can never be inherited from at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A finished wolf",
                """
                var grey = new Wolf("Grey");
                grey.TakeTurn();

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public void TakeTurn()
                    {
                        Console.WriteLine($"-- {Name}'s turn --");
                        Attack();
                    }

                    public abstract void Attack();
                }

                sealed class Wolf(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites at your leg.");
                    }
                }
                """,
                """
                This prints `-- Grey's turn --` and then `Grey bites at your leg.`, exactly as it would without sealed.

                Monster is abstract, a plan to be finished. Wolf finishes it and is sealed, the end of the line. That pairing is common: abstract at the top of a family, sealed at the bottom.

                **Try this:** add `class AlphaWolf(string name) : Wolf(name)` below and read the error, CS0509.
                """),
            new WorkedExample(
                "A family rule that can't be changed",
                """
                var grey = new Wolf("Grey");
                var bruno = new Bear("Bruno");
                grey.Attack();
                grey.ShowLoot();
                bruno.Attack();
                bruno.ShowLoot();

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract void Attack();
                    public abstract string Loot();

                    public void ShowLoot()
                    {
                        Console.WriteLine($"{Name} leaves {Loot()}.");
                    }
                }

                abstract class Beast(string name) : Monster(name)
                {
                    public sealed override string Loot() => "a pelt";
                }

                sealed class Wolf(string name) : Beast(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites at your leg.");
                    }
                }

                sealed class Bear(string name) : Beast(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} swipes with heavy claws.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey bites at your leg.
                Grey leaves a pelt.
                Bruno swipes with heavy claws.
                Bruno leaves a pelt.
                ```

                Emberfall's design says loot must make sense: pelts from beasts, never gold from wolves. Beast's sealed override makes that a rule nobody below it can break. Wolf and Bear still choose their own attacks, because Attack isn't sealed.

                **Try this:** add `public override string Loot() => "gold";` to Wolf, and read CS0239.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ember = new Dragon("Ember");
                ember.Roar();

                sealed class Dragon(string name)
                {
                    public string Name { get; } = name;

                    public void Roar()
                    {
                        Console.WriteLine($"{Name} roars, and the hills shake.");
                    }
                }
                """,
                "What does this print?",
                ["Ember roars, and the hills shake.", "Error: a sealed class can't be made with new", "Nothing: a sealed class's methods can't be called", "Error CS0509"],
                0,
                "Sealing only stops other classes inheriting from Dragon. Making dragons and calling their methods works as normal."),
            new PredictQuestion(
                """
                sealed class Dragon
                {
                }

                class AncientDragon : Dragon
                {
                }
                """,
                "What does the compiler say?",
                ["Error CS0509: AncientDragon can't derive from Dragon, because it's sealed", "Nothing: AncientDragon gets Dragon's members", "Warning CS0509, and it works", "Error CS0418"],
                0,
                "A sealed class is the end of its line. No class can name it after a colon."),
            new PredictQuestion(
                """
                abstract class Monster
                {
                    public abstract string Loot();
                }

                abstract class Beast : Monster
                {
                    public sealed override string Loot() => "a pelt";
                }

                sealed class Wolf : Beast
                {
                    public override string Loot() => "a fang";
                }
                """,
                "What does the compiler say?",
                ["Error CS0239: Beast's Loot is sealed, so Wolf can't override it", "Nothing: wolves leave a fang", "Error CS0509: Beast is sealed", "Warning CS0114: Wolf's Loot hides Beast's"],
                0,
                "Beast is abstract, not sealed, so Wolf can derive from it. But its override of Loot is sealed: the last word on loot for every beast."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Seal the dragon",
                Prompt = """
                    Nothing in Emberfall should be derived from Dragon. Seal the class. The program still prints:

                    ```text
                    Ember roars, and the hills shake.
                    ```
                    """,
                StarterCode = """
                    var ember = new Dragon("Ember");
                    ember.Roar();

                    class Dragon(string name)
                    {
                        public string Name { get; } = name;

                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars, and the hills shake.");
                        }
                    }
                    """,
                ExpectedOutput = "Ember roars, and the hills shake.",
                MustContain = ["sealed class Dragon"],
                Hint = "One word, in front of class.",
                Solution = """
                    var ember = new Dragon("Ember");
                    ember.Roar();

                    sealed class Dragon(string name)
                    {
                        public string Name { get; } = name;

                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars, and the hills shake.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Abstract at the top, sealed at the bottom",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, an abstract `Attack`, and a `TakeTurn` that prints whose turn it is and calls Attack. Derive two sealed classes from it, `Wolf` and `Bat`, each with its own attack. Make Grey the wolf and Flit the bat, and give each a turn:

                    ```text
                    -- Grey's turn --
                    Grey bites at your leg.
                    -- Flit's turn --
                    Flit dives at your face.
                    ```
                    """,
                ExpectedOutput = "-- Grey's turn --\nGrey bites at your leg.\n-- Flit's turn --\nFlit dives at your face.",
                MustContain = ["abstract class Monster", "sealed class Wolf(string name) : Monster(name)", "sealed class Bat(string name) : Monster(name)"],
                MustNotContain = ["Grey's turn", "Flit dives"],
                Hint = "sealed goes in front of class, just as abstract does. Everything else is the same as in lesson 2.8.7.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var flit = new Bat("Flit");
                    grey.TakeTurn();
                    flit.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }

                    sealed class Bat(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} dives at your face.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Its own kind of beast",
                Prompt = """
                    This program won't run. Sharpen reports **CS0509**: 'AlphaWolf': cannot derive from sealed type 'Wolf'. Wolf was sealed on purpose. The alpha should be its own kind of beast: derive it from Beast instead, and seal it too, so the program prints:

                    ```text
                    Fang leaps for your throat.
                    Fang leaves a pelt.
                    ```
                    """,
                StarterCode = """
                    var fang = new AlphaWolf("Fang");
                    fang.Attack();
                    fang.ShowLoot();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                        public abstract string Loot();

                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} leaves {Loot()}.");
                        }
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot() => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }

                    class AlphaWolf(string name) : Wolf(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} leaps for your throat.");
                        }
                    }
                    """,
                ExpectedOutput = "Fang leaps for your throat.\nFang leaves a pelt.",
                MustContain = ["sealed class AlphaWolf(string name) : Beast(name)", "sealed class Wolf"],
                Hint = "Change what comes after AlphaWolf's colon, and put sealed in front of its class. Its Attack now fills in Beast's abstract one.",
                Solution = """
                    var fang = new AlphaWolf("Fang");
                    fang.Attack();
                    fang.ShowLoot();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                        public abstract string Loot();

                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} leaves {Loot()}.");
                        }
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot() => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }

                    sealed class AlphaWolf(string name) : Beast(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} leaps for your throat.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Pelts, never gold",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, an abstract method `Loot` that returns a string, and a method `ShowLoot` that prints the name, `leaves` and the loot. Write `abstract class Beast`, derived from Monster, whose sealed override of Loot returns `a pelt`. Derive two sealed classes from Beast, `Wolf` and `Boar`, with nothing in their braces. Make Grey the wolf and Tusk the boar, and show their loot:

                    ```text
                    Grey leaves a pelt.
                    Tusk leaves a pelt.
                    ```
                    """,
                ExpectedOutput = "Grey leaves a pelt.\nTusk leaves a pelt.",
                MustContain = ["public sealed override string Loot()", "sealed class Wolf(string name) : Beast(name)", "sealed class Boar(string name) : Beast(name)"],
                MustNotContain = ["Grey leaves", "Tusk leaves"],
                Hint = "Beast is abstract, so it can be derived from; only its Loot is sealed. Wolf and Boar have no abstract members left to fill in.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var tusk = new Boar("Tusk");
                    grey.ShowLoot();
                    tusk.ShowLoot();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Loot();

                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} leaves {Loot()}.");
                        }
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot() => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                    }

                    sealed class Boar(string name) : Beast(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: sealed items",
                Prompt = """
                    Without looking back, write `abstract class Item(string name)` with a read-only `Name` and an abstract method `Use`. Derive two sealed classes, `Potion` and `Key`, each passing its name up and overriding Use. Make a red tonic and an iron key, and use both:

                    ```text
                    You drink the red tonic.
                    You turn the iron key. Something clicks.
                    ```
                    """,
                ExpectedOutput = "You drink the red tonic.\nYou turn the iron key. Something clicks.",
                MustContain = ["abstract class Item", "sealed class Potion", "sealed class Key"],
                MustNotContain = ["drink the red", "turn the iron"],
                Hint = "Abstract at the top, sealed at the bottom: Item is the plan, and Potion and Key are the finished kinds.",
                Solution = """
                    var tonic = new Potion("red tonic");
                    var key = new Key("iron key");
                    tonic.Use();
                    key.Use();

                    abstract class Item(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Use();
                    }

                    sealed class Potion(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine($"You drink the {Name}.");
                        }
                    }

                    sealed class Key(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine($"You turn the {Name}. Something clicks.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A rule for every undead",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, a virtual read-only property `FleesWhenHurt` that is true, an abstract `Attack`, and a `Describe` that prints the name and whether it flees. Write `abstract class Undead`, derived from Monster, whose sealed override of FleesWhenHurt is false. Then seal three classes: `Wolf`, derived from Monster, and `Skeleton` and `Ghost`, derived from Undead, each with its own attack. Describe Grey, Clatter and Wisp, and have each attack:

                    ```text
                    Grey flees when badly hurt.
                    Grey bites at your leg.
                    Clatter never flees.
                    Clatter swings a rusty blade.
                    Wisp never flees.
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                ExpectedOutput = "Grey flees when badly hurt.\nGrey bites at your leg.\nClatter never flees.\nClatter swings a rusty blade.\nWisp never flees.\nWisp's touch chills you to the bone.",
                MustContain = ["public virtual bool FleesWhenHurt", "public sealed override bool FleesWhenHurt", "sealed class Ghost(string name) : Undead(name)"],
                MustNotContain = ["Clatter never", "Grey flees"],
                Hint = "Wolf doesn't touch FleesWhenHurt: Monster's true is right for it. Describe picks its line with if or ?: on FleesWhenHurt.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var clatter = new Skeleton("Clatter");
                    var wisp = new Ghost("Wisp");
                    grey.Describe();
                    grey.Attack();
                    clatter.Describe();
                    clatter.Attack();
                    wisp.Describe();
                    wisp.Attack();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public virtual bool FleesWhenHurt => true;

                        public abstract void Attack();

                        public void Describe()
                        {
                            string habit = FleesWhenHurt ? "flees when badly hurt" : "never flees";
                            Console.WriteLine($"{Name} {habit}.");
                        }
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }

                    sealed class Skeleton(string name) : Undead(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} swings a rusty blade.");
                        }
                    }

                    sealed class Ghost(string name) : Undead(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A trophy, not loot",
                Prompt = """
                    This program won't run. Sharpen reports **CS0239**: 'Wolf.Loot()': cannot override inherited member 'Beast.Loot()' because it is sealed. Beasts always leave pelts, so that rule stays. The wolf's fang is a trophy instead: change Wolf's method into a new public method called `Trophy`, which isn't an override, and print the trophy after the loot:

                    ```text
                    Grey leaves a pelt.
                    Trophy: a wolf fang
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey");
                    grey.ShowLoot();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Loot();

                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} leaves {Loot()}.");
                        }
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot() => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                        public override string Loot() => "a wolf fang";
                    }
                    """,
                ExpectedOutput = "Grey leaves a pelt.\nTrophy: a wolf fang",
                MustContain = ["public string Trophy()"],
                MustNotContain = ["public override string Loot() => \"a wolf fang\""],
                Hint = "Trophy is a brand-new method, so it needs no override. Print it at the top with $\"Trophy: {grey.Trophy()}\".",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.ShowLoot();
                    Console.WriteLine($"Trophy: {grey.Trophy()}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Loot();

                        public void ShowLoot()
                        {
                            Console.WriteLine($"{Name} leaves {Loot()}.");
                        }
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot() => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                        public string Trophy() => "a wolf fang";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Entries for the bestiary",
                Prompt = """
                    Write `abstract class Monster(string name, int health)` with read-only `Name` and `Health`, an abstract string property `Family`, and a virtual `Describe` that prints the name, family and health.

                    Write `abstract class Beast(string name, int health)`, derived from Monster, with two sealed overrides: Family is `Beast`, and Describe runs Monster's version, then prints `  Loot: a pelt` (two spaces first). Then seal three classes: `Wolf` (45 health) and `Bear` (80) from Beast, with empty braces, and `Ghost` (30) from Monster, whose Family is `Undead`.

                    Describe Grey the wolf, Bruno the bear and Wisp the ghost:

                    ```text
                    Grey (Beast): 45 health
                      Loot: a pelt
                    Bruno (Beast): 80 health
                      Loot: a pelt
                    Wisp (Undead): 30 health
                    ```
                    """,
                ExpectedOutput = "Grey (Beast): 45 health\n  Loot: a pelt\nBruno (Beast): 80 health\n  Loot: a pelt\nWisp (Undead): 30 health",
                MustContain = ["public sealed override string Family", "public sealed override void Describe()", "base.Describe();", "sealed class Ghost"],
                MustNotContain = ["Grey (Beast)", "Wisp (Undead)"],
                Hint = "Beast passes its name and health straight up: abstract class Beast(string name, int health) : Monster(name, health). Wolf passes a name and 45 to Beast.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var bruno = new Bear("Bruno");
                    var wisp = new Ghost("Wisp");
                    grey.Describe();
                    bruno.Describe();
                    wisp.Describe();

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                        public abstract string Family { get; }

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name} ({Family}): {Health} health");
                        }
                    }

                    abstract class Beast(string name, int health) : Monster(name, health)
                    {
                        public sealed override string Family => "Beast";

                        public sealed override void Describe()
                        {
                            base.Describe();
                            Console.WriteLine("  Loot: a pelt");
                        }
                    }

                    sealed class Wolf(string name) : Beast(name, 45)
                    {
                    }

                    sealed class Bear(string name) : Beast(name, 80)
                    {
                    }

                    sealed class Ghost(string name) : Monster(name, 30)
                    {
                        public override string Family => "Undead";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.8.d1",
                Prompt = "This should print `-- Grey's turn --` and `Grey bites at your leg.`, but Sharpen reports **CS0238**: 'Monster.TakeTurn()' cannot be sealed because it is not an override. TakeTurn isn't virtual, so it can't be overridden anyway. Fix it.",
                BrokenCode = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public sealed void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
                ExpectedOutput = "-- Grey's turn --\nGrey bites at your leg.",
                Hint = "sealed on a method only goes with override. An ordinary method is already the last word.",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.TakeTurn();

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public void TakeTurn()
                        {
                            Console.WriteLine($"-- {Name}'s turn --");
                            Attack();
                        }

                        public abstract void Attack();
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} bites at your leg.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.8.d2",
                Prompt = "The design has changed: ancient dragons are now a kind of dragon. This should print `Ember roars, and the hills shake.` and `Ember is older than the mountains.`, but Sharpen reports **CS0509**: 'AncientDragon': cannot derive from sealed type 'Dragon'. Unseal Dragon so AncientDragon can derive from it.",
                BrokenCode = """
                    var ember = new AncientDragon("Ember");
                    ember.Roar();
                    ember.Boast();

                    sealed class Dragon(string name)
                    {
                        public string Name { get; } = name;

                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars, and the hills shake.");
                        }
                    }

                    sealed class AncientDragon(string name) : Dragon(name)
                    {
                        public void Boast()
                        {
                            Console.WriteLine($"{Name} is older than the mountains.");
                        }
                    }
                    """,
                ExpectedOutput = "Ember roars, and the hills shake.\nEmber is older than the mountains.",
                Hint = "Unsealing is easy and breaks nothing: take sealed off the class that now needs derived classes. AncientDragon itself can stay sealed.",
                Solution = """
                    var ember = new AncientDragon("Ember");
                    ember.Roar();
                    ember.Boast();

                    class Dragon(string name)
                    {
                        public string Name { get; } = name;

                        public void Roar()
                        {
                            Console.WriteLine($"{Name} roars, and the hills shake.");
                        }
                    }

                    sealed class AncientDragon(string name) : Dragon(name)
                    {
                        public void Boast()
                        {
                            Console.WriteLine($"{Name} is older than the mountains.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does sealed do on a class?",
                null,
                ["No class can be derived from it", "It can't be made with new", "Its methods can't be called from outside", "Its fields can't change"],
                0,
                "A sealed class is used as normal; it just can't be inherited from. Deriving from it is CS0509."),
            new QuizQuestion(
                "Beast writes public sealed override string Loot() => \"a pelt\";. What can Wolf, derived from Beast, do?",
                null,
                ["Override Beast's other virtual or abstract members, but not Loot", "Nothing: Beast is now sealed", "Override Loot with sealed override", "Hide Loot by overriding it"],
                0,
                "A sealed override seals one member, not the class. Wolf can still derive from Beast and override anything else."),
            new QuizQuestion(
                "You add sealed to class Wolf. What changes for code that makes wolves and calls their methods?",
                null,
                ["Nothing: sealing only stops other classes deriving from Wolf", "Wolves can no longer be made", "Wolf's overrides stop working", "Wolf's methods must all be sealed"],
                0,
                "Sealing is about the family tree, not about what objects do."),
            new QuizQuestion(
                "Why can't a class be both abstract and sealed?",
                null,
                ["An abstract class needs derived classes before anything can be made, and sealed forbids them", "C# has run out of words for it", "Sealed classes can't have methods", "It can: that's what static means"],
                0,
                "Together they'd make a class nothing could ever be made from. The compiler refuses it with CS0418."),
            new QuizQuestion(
                "Why do many teams seal every class that isn't designed to be inherited from?",
                null,
                ["A sealed class makes no promises to derived classes, so its insides can change freely, and unsealing later breaks nothing", "Sealed classes use no memory", "Unsealed classes don't compile in .NET 10", "It hides the class from other code"],
                0,
                "Sealing one that's already been derived from breaks those classes; unsealing breaks nothing. So start sealed and open up when there's a reason."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.8.c1", "What does sealed do on a class?", "Nothing can be derived from it (CS0509). It can still be made and used as normal."),
            new RecapCard("2.8.8.c2", "What does sealed override do?", "It makes that override the last: classes further down can't override it again (CS0239), though they can override other members."),
            new RecapCard("2.8.8.c3", "Why seal a class?", "It promises nothing to derived classes, so its insides can change freely. Unsealing later is easy; sealing later breaks whoever derived from it."),
        ],
    };

    private static LessonContent ObjectEveryClassesBase() => new()
    {
        LessonId = "2.8.9",
        Concept = """
            Every class you've ever written has had a base class, even the ones with no colon. When a class doesn't name one, C# derives it from `object`, the class at the top of every family in .NET. `class Goblin` means exactly the same as `class Goblin : object`. The keyword object is C#'s short name for the System.Object class, just as string is for System.String.

            So every object has a few members it inherited from object: ToString, Equals, GetHashCode and GetType. The one you'll use most is ToString.

            **ToString** is the method every object has that gives it as text. Console.WriteLine and string interpolation call it whenever you hand them an object. object's version gives the name of the object's class, which is rarely what you want to show a player. But it's virtual, so override it to choose how your objects print.

            Think of the name badges at a guild feast. Everyone is handed one that says "Guest". You can wear it, or write your own name on it, and from then on that's what people read.

            **A goblin that prints itself:**

            ```
            var snag = new Goblin("Snag", 30);
            Console.WriteLine(snag);

            class Goblin(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;

                public override string ToString() => $"{Name} the goblin ({Health} health)";
            }
            ```

            ```text
            Snag the goblin (30 health)
            ```

            Without the override, the same program prints `Goblin`.

            **Piece by piece:**

            - `Console.WriteLine(snag)`: WriteLine has a version that takes any object at all, which works because every class inherits from object. It calls the object's ToString and prints what comes back.
            - object's own ToString gives the class's full name. A class with no namespace, like this one, prints just `Goblin`.
            - `public override string ToString()` replaces it. It must be public, return string and take no parameters, exactly like object's.
            - String interpolation does the same: `$"You face {snag}."` calls ToString too.

            **The other members, briefly.** `snag.GetType().Name` gives the name of the class the object was made from, here `Goblin`. GetType isn't virtual, so it always tells the truth. Equals and GetHashCode decide when two objects count as equal; unit 2.15 explains them, so leave them alone until then.

            **The rules:**

            1. Every class you write has a base class. If you don't name one, it's object.
            2. So every object has ToString, Equals, GetHashCode and GetType.
            3. ToString is virtual: override it with `public override string ToString()`.
            4. WriteLine and string interpolation call ToString for you.
            5. ToString gives text back. Keep it short, and never print or change anything inside it.

            **Common mistakes:**

            - Forgetting override: `public string ToString()` gets warning CS0114, 'Goblin.ToString()' hides inherited member 'object.ToString()', and WriteLine still prints `Goblin`. WriteLine calls object's virtual ToString, which only an override replaces.
            - void instead of string, as in `public override void ToString()`: **CS0508**. The return type must be string, to match object's ToString.
            - Leaving out public: **CS0507**, cannot change access modifiers when overriding 'public' inherited member 'object.ToString()'.
            - Printing inside ToString instead of returning the text. The caller decides what to do with it: print it, put it in a sentence, or save it.
            """,
        UnderTheHood = """
            object is the root of every family: your classes, string, arrays and the rest, even int, by a route unit 2.11 explains. That's why WriteLine can take any value at all.

            object's ToString gives the full name of the object's class, with its namespace (lesson 1.18.4) in front: a Goblin declared in a namespace called Emberfall.Monsters would print as Emberfall.Monsters.Goblin. Because ToString is virtual and object's version asks the object for its class, a wolf made from class Wolf prints Wolf, even if Wolf is derived from Monster.

            Many of .NET's own types override ToString. An int's gives its digits. An enum's gives the value's name, which is why printing Season.Autumn shows Autumn. A StringBuilder's (lesson 1.9.12) gives the text built so far. Unit 2.12's records write a ToString for you.

            A good ToString is quick and has no side effects: it's called whenever the object is printed or put in a string, sometimes when you don't expect it, so it must never change the object or print anything itself.
            """,
        Examples =
        [
            new WorkedExample(
                "Before and after",
                """
                var nibbles = new Rat("Nibbles");
                var snag = new Goblin("Snag", 30);
                Console.WriteLine(nibbles);
                Console.WriteLine(snag);

                class Rat(string name)
                {
                    public string Name { get; } = name;
                }

                class Goblin(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public override string ToString() => $"{Name} the goblin ({Health} health)";
                }
                """,
                """
                This prints `Rat` and then `Snag the goblin (30 health)`.

                Rat doesn't override ToString, so it gets object's, which gives the class's name. Goblin overrides it, so WriteLine gets the goblin's own text.

                Neither class has a colon, yet both have a ToString: they inherited it from object.

                **Try this:** give Rat its own ToString that returns `{Name} the rat`.
                """),
            new WorkedExample(
                "ToString in a family",
                """
                var grey = new Wolf("Grey");
                var morrow = new EliteWolf("Morrow");
                Console.WriteLine($"A wolf blocks the path: {grey}.");
                Console.WriteLine($"Its leader follows: {morrow}.");

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public override string ToString() => $"{Name} ({Health} health)";
                }

                class Wolf(string name) : Monster(name, 45)
                {
                }

                class EliteWolf(string name) : Monster(name, 90)
                {
                    public override string ToString() => $"{base.ToString()} [elite]";
                }
                """,
                """
                This prints `A wolf blocks the path: Grey (45 health).` and then `Its leader follows: Morrow (90 health) [elite].`

                Monster overrides object's ToString, and Wolf inherits Monster's. EliteWolf overrides it again and calls `base.ToString()`, which is Monster's, as in lesson 2.8.6. The braces in each $ string call ToString for you.

                **Try this:** take the override out of Monster. The wolf prints as `Wolf`, and the elite as `EliteWolf [elite]`, because base.ToString() is then object's.
                """),
            new WorkedExample(
                "Asking an object its class",
                """
                var grey = new Wolf("Grey");
                var clatter = new Skeleton("Clatter");
                Console.WriteLine(grey);
                Console.WriteLine(clatter);

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public override string ToString() => $"{Name} the {GetType().Name.ToLower()}";
                }

                sealed class Wolf(string name) : Monster(name)
                {
                }

                sealed class Skeleton(string name) : Monster(name)
                {
                }
                """,
                """
                This prints `Grey the wolf` and then `Clatter the skeleton`.

                Monster's ToString is written once, but it asks the object which class it was made from. GetType is another member inherited from object, and `.Name` gives the class's name, which ToLower makes lower case. So every kind of monster prints its own kind without writing a ToString of its own.

                **Try this:** add `sealed class Troll(string name) : Monster(name)` with empty braces, and print a troll.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var chest = new Chest(25);
                Console.WriteLine(chest);

                class Chest(int gold)
                {
                    public int Gold { get; } = gold;
                }
                """,
                "What does this print?",
                ["Chest", "25", "Gold: 25", "Nothing: a chest isn't text"],
                0,
                "Chest doesn't override ToString, so WriteLine gets object's version, which gives the class's name."),
            new PredictQuestion(
                """
                var bram = new Hero("Bram", 4);
                Console.WriteLine($"Leader: {bram}!");

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public override string ToString() => $"{Name}, level {Level}";
                }
                """,
                "What does this print?",
                ["Leader: Bram, level 4!", "Leader: Hero!", "Leader: {bram}!", "Leader: Bram!"],
                0,
                "The braces in a $ string call ToString on the object, and Hero's override gives the name and level."),
            new PredictQuestion(
                """
                var ring = new Ring();
                Console.WriteLine(ring);

                class Ring
                {
                    public string ToString() => "Silver ring";
                }
                """,
                "What does this print?",
                ["Ring, with warning CS0114", "Silver ring", "Error: ToString already exists", "Nothing"],
                0,
                "Without override, Ring's ToString only hides object's. WriteLine calls the virtual ToString, which Ring never replaced, so it gets the class's name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "A potion that prints itself",
                Prompt = """
                    This program prints `Potion`, the class's name. Override ToString in Potion, so it prints:

                    ```text
                    Red tonic (heals 25)
                    ```
                    """,
                StarterCode = """
                    var tonic = new Potion("Red tonic", 25);
                    Console.WriteLine(tonic);

                    class Potion(string name, int healing)
                    {
                        public string Name { get; } = name;
                        public int Healing { get; } = healing;
                    }
                    """,
                ExpectedOutput = "Red tonic (heals 25)",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["heals 25"],
                Hint = "One line inside Potion: public override string ToString() => a $ string with Name and Healing.",
                Solution = """
                    var tonic = new Potion("Red tonic", 25);
                    Console.WriteLine(tonic);

                    class Potion(string name, int healing)
                    {
                        public string Name { get; } = name;
                        public int Healing { get; } = healing;

                        public override string ToString() => $"{Name} (heals {Healing})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The quest board",
                Prompt = """
                    Write `class Quest(string title, int reward)` with read-only `Title` and `Reward`, and override ToString to give the title and the reward. Make two quests and print each by passing it straight to Console.WriteLine:

                    ```text
                    Wolves at the mill: 20 gold
                    The missing ring: 35 gold
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill: 20 gold\nThe missing ring: 35 gold",
                MustContain = ["public override string ToString()", "Console.WriteLine(wolves);"],
                MustNotContain = ["mill: 20", "ring: 35"],
                Hint = "Call the first quest's variable wolves. Console.WriteLine(wolves) calls your ToString for you.",
                Solution = """
                    var wolves = new Quest("Wolves at the mill", 20);
                    var ring = new Quest("The missing ring", 35);
                    Console.WriteLine(wolves);
                    Console.WriteLine(ring);

                    class Quest(string title, int reward)
                    {
                        public string Title { get; } = title;
                        public int Reward { get; } = reward;

                        public override string ToString() => $"{Title}: {Reward} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The party",
                Prompt = """
                    Write `class Hero(string name, int level)` with read-only `Name` and `Level`, and override ToString to give the name and level. Make Ayla at level 5 and Bram at level 4, then print them inside $ strings, letting the braces call ToString:

                    ```text
                    Party leader: Ayla (level 5)
                    Companion: Bram (level 4)
                    ```
                    """,
                ExpectedOutput = "Party leader: Ayla (level 5)\nCompanion: Bram (level 4)",
                MustContain = ["public override string ToString()", "{ayla}", "{bram}"],
                MustNotContain = ["level 5", "level 4", "ayla.Name", "bram.Name"],
                Hint = "Inside a $ string, {ayla} calls ayla.ToString(). The override is $\"{Name} (level {Level})\".",
                Solution = """
                    var ayla = new Hero("Ayla", 5);
                    var bram = new Hero("Bram", 4);
                    Console.WriteLine($"Party leader: {ayla}");
                    Console.WriteLine($"Companion: {bram}");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public override string ToString() => $"{Name} (level {Level})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The ring that hid",
                Prompt = """
                    This program prints `Ring`, and Sharpen shows warning **CS0114**: 'Ring.ToString()' hides inherited member 'object.ToString()'. Fix it so WriteLine uses the ring's own text:

                    ```text
                    Silver ring: 40 gold
                    ```
                    """,
                StarterCode = """
                    var ring = new Ring("Silver ring", 40);
                    Console.WriteLine(ring);

                    class Ring(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public string ToString() => $"{Name}: {Price} gold";
                    }
                    """,
                ExpectedOutput = "Silver ring: 40 gold",
                MustContain = ["public override string ToString()"],
                Hint = "Without override, Ring's ToString only hides object's, and WriteLine never sees it.",
                Solution = """
                    var ring = new Ring("Silver ring", 40);
                    Console.WriteLine(ring);

                    class Ring(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public override string ToString() => $"{Name}: {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the elite tag",
                Prompt = """
                    Without looking back, write `class Monster(string name, int health)` with read-only `Name` and `Health` and a ToString override that gives the name and health. Derive `Elite(string name, int health)`, which passes the name and twice the health up, and overrides ToString to add ` [elite]` after Monster's version. Make a wolf with 45 health and an elite wolf made from the same values, and print both:

                    ```text
                    Wolf (45 health)
                    Wolf (90 health) [elite]
                    ```
                    """,
                ExpectedOutput = "Wolf (45 health)\nWolf (90 health) [elite]",
                MustContain = ["base.ToString()", "class Elite(string name, int health) : Monster(name, health * 2)"],
                MustNotContain = ["45 health", "90"],
                Hint = "Elite's override is $\"{base.ToString()} [elite]\": Monster's text, then the tag.",
                Solution = """
                    var wolf = new Monster("Wolf", 45);
                    var eliteWolf = new Elite("Wolf", 45);
                    Console.WriteLine(wolf);
                    Console.WriteLine(eliteWolf);

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Elite(string name, int health) : Monster(name, health * 2)
                    {
                        public override string ToString() => $"{base.ToString()} [elite]";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The market stall",
                Prompt = """
                    Write `class Item(string name, int price)` with read-only `Name` and `Price` and a ToString override. Make an array of three items, a rope for 3, a lantern for 12 and a red tonic for 15, then print a heading and each item with a foreach loop, passing each one to Console.WriteLine:

                    ```text
                    The stall sells:
                    Rope: 3 gold
                    Lantern: 12 gold
                    Red tonic: 15 gold
                    ```
                    """,
                ExpectedOutput = "The stall sells:\nRope: 3 gold\nLantern: 12 gold\nRed tonic: 15 gold",
                MustContain = ["public override string ToString()", "foreach", "Console.WriteLine(item);"],
                MustNotContain = ["Rope: 3", "Lantern: 12"],
                Hint = "Item[] stall = [new Item(\"Rope\", 3), ...]; then foreach (Item item in stall) prints each one.",
                Solution = """
                    Item[] stall = [new Item("Rope", 3), new Item("Lantern", 12), new Item("Red tonic", 15)];

                    Console.WriteLine("The stall sells:");
                    foreach (Item item in stall)
                    {
                        Console.WriteLine(item);
                    }

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public override string ToString() => $"{Name}: {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every kind names itself",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name`, and one ToString override that gives the name, `the` and the object's class name in lower case, using GetType. Derive three sealed classes with empty braces: `Wolf`, `Bat` and `Skeleton`. Make Grey, Flit and Clatter, and print each:

                    ```text
                    Grey the wolf
                    Flit the bat
                    Clatter the skeleton
                    ```
                    """,
                ExpectedOutput = "Grey the wolf\nFlit the bat\nClatter the skeleton",
                MustContain = ["GetType().Name", "public override string ToString()"],
                MustNotContain = ["the wolf", "the bat", "the skeleton"],
                Hint = "GetType().Name gives the class's name, and ToLower makes it lower case. Only Monster needs a ToString.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var flit = new Bat("Flit");
                    var clatter = new Skeleton("Clatter");
                    Console.WriteLine(grey);
                    Console.WriteLine(flit);
                    Console.WriteLine(clatter);

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}";
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                    }

                    sealed class Bat(string name) : Monster(name)
                    {
                    }

                    sealed class Skeleton(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log",
                Prompt = """
                    Write `class Quest(string title, int goal)` with read-only `Title` and `Goal`, a `Progress` that starts at 0 with a private set, a computed `IsDone`, and a method `Advance(int amount)` that adds to Progress but never past Goal. Its ToString gives `[x]` for a finished quest or `[ ]` for an unfinished one, then the title and the progress out of the goal.

                    Make an array of three quests: Wolf pelts (goal 5), Lost letters (3) and Grave dust (2). Advance them by 2, 3 and 5. Then print a heading, every quest, and how many are done, counted with a loop:

                    ```text
                    QUEST LOG
                    [ ] Wolf pelts (2/5)
                    [x] Lost letters (3/3)
                    [x] Grave dust (2/2)
                    2 of 3 quests done.
                    ```
                    """,
                ExpectedOutput = "QUEST LOG\n[ ] Wolf pelts (2/5)\n[x] Lost letters (3/3)\n[x] Grave dust (2/2)\n2 of 3 quests done.",
                MustContain = ["public override string ToString()", "foreach", "Math.Min"],
                MustNotContain = ["[x] Lost", "2 of 3"],
                Hint = "In ToString, pick the mark first with ?:, then return a $ string with it. Count finished quests in the same loop that prints them.",
                Solution = """
                    Quest[] log = [new Quest("Wolf pelts", 5), new Quest("Lost letters", 3), new Quest("Grave dust", 2)];
                    log[0].Advance(2);
                    log[1].Advance(3);
                    log[2].Advance(5);

                    Console.WriteLine("QUEST LOG");
                    int done = 0;
                    foreach (Quest quest in log)
                    {
                        Console.WriteLine(quest);
                        if (quest.IsDone)
                        {
                            done++;
                        }
                    }

                    Console.WriteLine($"{done} of {log.Length} quests done.");

                    class Quest(string title, int goal)
                    {
                        public string Title { get; } = title;
                        public int Goal { get; } = goal;
                        public int Progress { get; private set; }
                        public bool IsDone => Progress == Goal;

                        public void Advance(int amount)
                        {
                            Progress = Math.Min(Progress + amount, Goal);
                        }

                        public override string ToString()
                        {
                            string mark = IsDone ? "x" : " ";
                            return $"[{mark}] {Title} ({Progress}/{Goal})";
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
                Prompt = "This should print `Lantern: 12 gold`, but it prints `Lantern`, the class's name, and Sharpen shows warning **CS0114**. Fix it.",
                BrokenCode = """
                    var lantern = new Item("Lantern", 12);
                    Console.WriteLine(lantern);

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public string ToString() => $"{Name}: {Price} gold";
                    }
                    """,
                ExpectedOutput = "Lantern: 12 gold",
                Hint = "WriteLine calls object's virtual ToString. Only an override replaces it.",
                Solution = """
                    var lantern = new Item("Lantern", 12);
                    Console.WriteLine(lantern);

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public override string ToString() => $"{Name}: {Price} gold";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.9.d2",
                Prompt = "This should print `Clatter (40 health)`, but Sharpen reports **CS0508**: an override's return type must match the method it overrides, and object's ToString returns a string. This ToString prints instead of giving its text back. Fix it.",
                BrokenCode = """
                    var clatter = new Skeleton("Clatter", 40);
                    Console.WriteLine(clatter);

                    class Skeleton(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override void ToString()
                        {
                            Console.WriteLine($"{Name} ({Health} health)");
                        }
                    }
                    """,
                ExpectedOutput = "Clatter (40 health)",
                Hint = "ToString returns a string and prints nothing. WriteLine at the top does the printing.",
                Solution = """
                    var clatter = new Skeleton("Clatter", 40);
                    Console.WriteLine(clatter);

                    class Skeleton(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "class Goblin { } names no base class. What is its base class?",
                null,
                ["object", "None: it has no base class", "Goblin itself", "Monster"],
                0,
                "Every class you write has a base class. If you don't name one, it's object, at the top of every family."),
            new QuizQuestion(
                "Goblin doesn't override ToString. What does Console.WriteLine(snag) print for a goblin called Snag?",
                null,
                ["Goblin", "Snag", "Nothing", "Error: Goblin has no ToString"],
                0,
                "Goblin inherits object's ToString, which gives the name of the object's class."),
            new QuizQuestion(
                "Which of these calls an object's ToString for you?",
                null,
                ["Both Console.WriteLine(snag) and $\"{snag}\"", "Only Console.WriteLine(snag)", "Only $\"{snag}\"", "Neither: you must call it yourself"],
                0,
                "WriteLine and string interpolation both turn objects into text by calling ToString."),
            new QuizQuestion(
                "Why should ToString return text, rather than print it?",
                null,
                ["The caller decides what to do with the text, and ToString is called at times you may not expect", "Printing inside a method is an error", "Returning text is faster", "WriteLine can't print strings from methods"],
                0,
                "ToString is called by WriteLine, by $ strings and by others. If it printed, text would appear in surprising places, and it couldn't be used inside a sentence."),
            new QuizQuestion(
                "Which of these isn't a member every object inherits from object?",
                null,
                ["Describe", "ToString", "GetType", "Equals"],
                0,
                "object gives every object ToString, Equals, GetHashCode and GetType. Describe is a method you write yourself."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.9.c1", "If a class names no base class, what is its base class?", "object, also written System.Object: the class at the top of every family."),
            new RecapCard("2.8.9.c2", "What is ToString?", "The method every object has that gives it as text. WriteLine and string interpolation call it; override it to choose how your objects print."),
            new RecapCard("2.8.9.c3", "How is a ToString override written?", "public override string ToString() => ...; public, returning string, no parameters, and marked override."),
        ],
    };

    private static LessonContent WhenNotToInherit() => new()
    {
        LessonId = "2.8.10",
        Concept = """
            Inheritance is powerful, which makes it tempting. A hero needs a Damage, and the Sword class has one, so why not `class Hero : Sword`? It compiles, and the hero has Damage. It's also wrong, and it gets worse: now a hero can be sharpened at the smithy, sold for 30 gold and packed in a backpack, because everything a sword can do, a hero can now do.

            This lesson is about choosing. Inheritance says one thing is a kind of another, for good. Most of the time, objects are better built from parts they hold: the **composition** of unit 2.7. A hero has a sword, kept in a field, and can swap it for another.

            Think of a knight. A knight is a kind of soldier, so she's trained as one. A knight has a horse, so she's given one. Nobody trains a knight to be a horse because she needs to travel fast.

            **Four questions to ask before you write a colon:**

            1. Is "every X is a Y" true? That's an **is-a relationship**. Every goblin is a monster: yes. Every hero is a sword: no, a hero has a sword, which is a **has-a relationship**.
            2. Does every member of Y make sense for an X? If Sword has Sharpen and Price, a hero would get them. If any member is nonsense for X, don't inherit.
            3. Will it change while the game runs? new fixes an object's class when it's made, and it never changes. A hero who swaps weapons, or an ogre who flies into a rage, needs a field that changes, not a class.
            4. Are you mixing features? Fire wolves, ice wolves, fire bears and ice bears: one class per mix multiplies fast. Four creatures and three elements make twelve classes. One class with a field for its element makes one.

            **A hero who holds a weapon:**

            ```
            var ayla = new Hero("Ayla", new Weapon("Iron sword", 9));
            ayla.Attack();
            ayla.Equip(new Weapon("Ash bow", 7));
            ayla.Attack();

            class Weapon(string name, int damage)
            {
                public string Name { get; } = name;
                public int Damage { get; } = damage;
            }

            class Hero
            {
                public Hero(string name, Weapon weapon)
                {
                    Name = name;
                    Equipped = weapon;
                }

                public string Name { get; }
                public Weapon Equipped { get; private set; }

                public void Equip(Weapon weapon)
                {
                    Equipped = weapon;
                    Console.WriteLine($"{Name} equips the {weapon.Name}.");
                }

                public void Attack()
                {
                    Console.WriteLine($"{Name} attacks with the {Equipped.Name} for {Equipped.Damage}.");
                }
            }
            ```

            ```text
            Ayla attacks with the Iron sword for 9.
            Ayla equips the Ash bow.
            Ayla attacks with the Ash bow for 7.
            ```

            **Piece by piece:**

            - Hero doesn't inherit from Weapon. It holds one, in Equipped: has-a.
            - Equip swaps the weapon while the game runs. If Hero were derived from Sword, Ayla would be a sword for ever.
            - Hero's public members are only things that make sense for a hero.

            **Both at once.** The two work together. A goblin is a monster, so Goblin is derived from Monster; a goblin has a dagger, so it holds a Weapon. Goblin passes all four questions for Monster, and none of them for Weapon.

            **Keep families shallow.** Two or three levels is plenty. With Creature, Animal, Beast, Canine, Wolf and GreyWolf, finding out what a grey wolf can do means reading six classes, and a change at the top ripples through all of them.

            **The rules:**

            1. Inherit only for a true, lasting is-a relationship, where every inherited member makes sense.
            2. Use composition, a field holding a part, for has-a, and a field for anything that changes while the game runs.
            3. Use fields, such as an enum, for features that combine, instead of a class for each mix.
            4. Don't inherit just to borrow code. Put shared code where both classes can use it, in a part they hold or a static class.
            5. Keep families shallow.

            **Common mistakes.** None of these is an error. The compiler is happy with all of them; they're design mistakes, which turn into bugs later.

            - `class Hero : Sword` to borrow Damage: the hero gets every sword member, sensible or not.
            - A class for a state, such as `class EnragedOgre : Ogre`. To enrage an ogre you'd have to make a new object, and the new one starts with full health.
            - A class for every mix: FireWolf, IceWolf, FireBear, IceBear, and twelve more when you add storms and serpents.
            - A family six levels deep.
            """,
        UnderTheHood = """
            "Favour composition over inheritance" is one of the best-known rules of thumb in object design. It comes from Design Patterns, a famous book about designing objects, published in 1994. Unit 2.19 comes back to it with the design principles that grew around it.

            Why are parts so much more flexible? Inheritance is decided when the program is compiled: Hero is derived from Sword, and that's that. A part is decided while it runs: whatever weapon is in Equipped right now. Swapping a field's value takes one line; changing an object's class can't be done at all.

            Inheritance is also the tightest link between two classes. A derived class depends on its base class's protected members, its virtual methods and the order its code runs in, so a change to the base class can break every class below it. A class that holds a part only depends on that part's public members.

            Unity is built on composition. In Part 5, a thing in a Unity scene is mostly a holder for components: parts you attach, such as one for health and one for movement, rather than a deep family of classes. Plain C# classes, like the ones in this unit, still use inheritance where a real is-a relationship calls for it.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero who holds a weapon",
                """
                var ayla = new Hero("Ayla", new Weapon("Iron sword", 9));
                ayla.Attack();
                ayla.Equip(new Weapon("Ash bow", 7));
                ayla.Attack();

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero
                {
                    public Hero(string name, Weapon weapon)
                    {
                        Name = name;
                        Equipped = weapon;
                    }

                    public string Name { get; }
                    public Weapon Equipped { get; private set; }

                    public void Equip(Weapon weapon)
                    {
                        Equipped = weapon;
                        Console.WriteLine($"{Name} equips the {weapon.Name}.");
                    }

                    public void Attack()
                    {
                        Console.WriteLine($"{Name} attacks with the {Equipped.Name} for {Equipped.Damage}.");
                    }
                }
                """,
                """
                This prints Ayla's attack with the iron sword, her swap, and her attack with the bow.

                The hero and her weapon are two objects. Hero keeps a reference to one weapon in Equipped (unit 2.5), and Attack reads that weapon's name and damage. Equip points Equipped at a different weapon, and from then on her attacks use it.

                **Try this:** make a second hero holding the same bow. Two heroes, one weapon object: a has-a relationship lets objects share parts, which inheritance never could.
                """),
            new WorkedExample(
                "A rage, not a class",
                """
                var grum = new Ogre("Grum");
                grum.Attack();
                grum.TakeDamage(50);
                grum.Attack();

                class Ogre(string name)
                {
                    private const int MaxHealth = 80;
                    private bool _enraged;

                    public string Name { get; } = name;
                    public int Health { get; private set; } = MaxHealth;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"{Name} takes {amount} damage.");
                        if (!_enraged && Health <= MaxHealth / 2)
                        {
                            _enraged = true;
                            Console.WriteLine($"{Name} bellows with rage!");
                        }
                    }

                    public void Attack()
                    {
                        int damage = _enraged ? 20 : 10;
                        Console.WriteLine($"{Name} hits you for {damage}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grum hits you for 10.
                Grum takes 50 damage.
                Grum bellows with rage!
                Grum hits you for 20.
                ```

                An enraged ogre is still the same ogre, with the same wounds. So the rage is a field, `_enraged`, that TakeDamage sets once Grum's health falls to half. Attack reads it. An EnragedOgre class couldn't do this: Grum would have to be replaced by a new object, with full health and none of his wounds.

                **Try this:** hit Grum for 30 instead of 50. He's at 50 of 80, more than half, so he stays calm.
                """),
            new WorkedExample(
                "One class, many mixes",
                """
                var cinder = new Creature("Cinder", "wolf", Element.Fire);
                var rime = new Creature("Rime", "bear", Element.Ice);
                cinder.Describe();
                rime.Describe();

                class Creature(string name, string kind, Element aura)
                {
                    public string Name { get; } = name;
                    public string Kind { get; } = kind;
                    public Element Aura { get; } = aura;

                    public string Weakness => Aura switch
                    {
                        Element.Fire => "ice",
                        Element.Ice => "fire",
                        _ => "stone",
                    };

                    public void Describe()
                    {
                        Console.WriteLine($"{Name}, a {Kind} wreathed in {Aura.ToString().ToLower()}. Weak to {Weakness}.");
                    }
                }

                enum Element
                {
                    Fire,
                    Ice,
                    Storm,
                }
                """,
                """
                This prints `Cinder, a wolf wreathed in fire. Weak to ice.` and then `Rime, a bear wreathed in ice. Weak to fire.`

                The element is a field, not a class. Any creature can have any element, and adding Storm to the enum gives every kind of creature a storm version without a single new class. Each creature's weakness is worked out from its element by a switch expression, written once.

                **Try this:** make a storm serpent. You add one line at the top, not a class.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", new Weapon("Iron sword", 9));
                var bow = new Weapon("Ash bow", 7);
                ayla.Equip(bow);
                Console.WriteLine($"{ayla.Name}: {ayla.Equipped.Name}, {ayla.Equipped.Damage}");

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;
                    public Weapon Equipped { get; private set; } = weapon;

                    public void Equip(Weapon newWeapon)
                    {
                        Equipped = newWeapon;
                    }
                }
                """,
                "What does this print?",
                ["Ayla: Ash bow, 7", "Ayla: Iron sword, 9", "Ayla: Iron sword, 7", "Error: a hero can't hold a weapon"],
                0,
                "Equipped is a part the hero holds, and Equip swaps it for the bow. The hero is the same object throughout."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla");
                ayla.Sharpen();

                class Weapon(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; private set; } = damage;

                    public void Sharpen()
                    {
                        Damage++;
                        Console.WriteLine($"The smith sharpens {Name}: {Damage} damage.");
                    }
                }

                class Hero(string name) : Weapon(name, 9)
                {
                }
                """,
                "What does this print?",
                ["The smith sharpens Ayla: 10 damage.", "Error: a hero can't be sharpened", "The smith sharpens Weapon: 10 damage.", "Nothing: Hero has no methods"],
                0,
                "It compiles and runs, which is the problem. Hero is derived from Weapon, so Ayla is a weapon, and the smith happily sharpens her."),
            new PredictQuestion(
                """
                var grum = new Ogre("Grum");
                grum.TakeDamage(50);
                var angry = new EnragedOgre("Grum");
                Console.WriteLine(angry.Health);

                class Ogre(string name)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = 80;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }

                class EnragedOgre(string name) : Ogre(name)
                {
                }
                """,
                "What does this print?",
                ["80", "30", "50", "0"],
                0,
                "angry is a brand-new object with its own Health, starting at 80. The 50 damage went to grum. A class can't change, so a state change made with a new class loses everything the old object knew."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.10.e1",
                Tier = ExerciseTier.Core,
                Title = "A hero is not a sword",
                Prompt = """
                    Hero is derived from Weapon, just to borrow its Damage, so the hero's name is the weapon's name. Make Hero hold a weapon instead: `class Hero(string name, Weapon weapon)` with a read-only `Name` and a read-only `Equipped`, and give the hero an iron sword with 9 damage at the top. Then it prints:

                    ```text
                    Ayla attacks with the Iron sword for 9.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name) : Weapon(name, 9)
                    {
                        public void Attack()
                        {
                            Console.WriteLine($"{Name} attacks for {Damage}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla attacks with the Iron sword for 9.",
                MustContain = ["class Hero(string name, Weapon weapon)", "new Weapon(\"Iron sword\", 9)"],
                MustNotContain = [": Weapon("],
                Hint = "Hero's properties take their starting values from its parameters. Attack reads the weapon through Equipped: Equipped.Name and Equipped.Damage.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Iron sword", 9));
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Equipped { get; } = weapon;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} attacks with the {Equipped.Name} for {Equipped.Damage}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e2",
                Tier = ExerciseTier.Core,
                Title = "The ranger's beast",
                Prompt = """
                    An Emberfall ranger fights alongside a beast. A ranger isn't a beast; she has one. Write `class Pet(string name, string kind)` with read-only `Name` and `Kind`, and `class Ranger(string name, Pet companion)` with read-only `Name` and `Companion`, and a method `Command`. Make Wren with Ash the hawk, and command it:

                    ```text
                    Wren whistles, and Ash the hawk dives in.
                    ```
                    """,
                ExpectedOutput = "Wren whistles, and Ash the hawk dives in.",
                MustContain = ["class Ranger(string name, Pet companion)", "new Pet(\"Ash\", \"hawk\")"],
                MustNotContain = [": Pet(", "Ash the hawk"],
                Hint = "Command reads the pet through the ranger's property: Companion.Name and Companion.Kind.",
                Solution = """
                    var wren = new Ranger("Wren", new Pet("Ash", "hawk"));
                    wren.Command();

                    class Pet(string name, string kind)
                    {
                        public string Name { get; } = name;
                        public string Kind { get; } = kind;
                    }

                    class Ranger(string name, Pet companion)
                    {
                        public string Name { get; } = name;
                        public Pet Companion { get; } = companion;

                        public void Command()
                        {
                            Console.WriteLine($"{Name} whistles, and {Companion.Name} the {Companion.Kind} dives in.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Elements, not classes",
                Prompt = """
                    Write an enum `Element` with `Fire`, `Ice` and `Storm`, and `class Creature(string name, string kind, Element aura)` with read-only `Name`, `Kind` and `Aura`, a computed `Weakness` (fire creatures are weak to ice, ice creatures to fire, and storm creatures to stone), and a `Describe`. Make three creatures, with one class:

                    ```text
                    Cinder, a wolf wreathed in fire. Weak to ice.
                    Rime, a bear wreathed in ice. Weak to fire.
                    Squall, a serpent wreathed in storm. Weak to stone.
                    ```
                    """,
                ExpectedOutput = "Cinder, a wolf wreathed in fire. Weak to ice.\nRime, a bear wreathed in ice. Weak to fire.\nSquall, a serpent wreathed in storm. Weak to stone.",
                MustContain = ["enum Element", "Element.Storm", "switch"],
                MustNotContain = ["Weak to ice", "class Wolf", "class FireWolf"],
                Hint = "Weakness is a switch expression on Aura. Describe shows the aura in lower case with Aura.ToString().ToLower().",
                Solution = """
                    var cinder = new Creature("Cinder", "wolf", Element.Fire);
                    var rime = new Creature("Rime", "bear", Element.Ice);
                    var squall = new Creature("Squall", "serpent", Element.Storm);
                    cinder.Describe();
                    rime.Describe();
                    squall.Describe();

                    class Creature(string name, string kind, Element aura)
                    {
                        public string Name { get; } = name;
                        public string Kind { get; } = kind;
                        public Element Aura { get; } = aura;

                        public string Weakness => Aura switch
                        {
                            Element.Fire => "ice",
                            Element.Ice => "fire",
                            _ => "stone",
                        };

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}, a {Kind} wreathed in {Aura.ToString().ToLower()}. Weak to {Weakness}.");
                        }
                    }

                    enum Element
                    {
                        Fire,
                        Ice,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Same ogre, new mood",
                Prompt = """
                    This program enrages Grum by making a new EnragedOgre, and the new object starts on full health, so his wounds vanish. Delete EnragedOgre. Give Ogre a private bool field `_enraged`: TakeDamage sets it, and prints the name followed by `bellows with rage!`, the first time health falls to half of 80 or less, and Attack hits for 20 instead of 10 when it's set. Use grum for everything at the top, so it prints:

                    ```text
                    Grum bellows with rage!
                    Grum hits you for 20.
                    Grum: 30 health
                    ```
                    """,
                StarterCode = """
                    var grum = new Ogre("Grum");
                    grum.TakeDamage(50);
                    var enraged = new EnragedOgre("Grum");
                    enraged.Attack();
                    enraged.Describe();

                    class Ogre(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 80;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public virtual void Attack()
                        {
                            Console.WriteLine($"{Name} hits you for 10.");
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }

                    class EnragedOgre(string name) : Ogre(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} hits you for 20.");
                        }
                    }
                    """,
                ExpectedOutput = "Grum bellows with rage!\nGrum hits you for 20.\nGrum: 30 health",
                MustContain = ["private bool _enraged"],
                MustNotContain = ["EnragedOgre", "virtual"],
                Hint = "The rage belongs to the ogre's state, like its health. Check it in TakeDamage with if (!_enraged && Health <= 40), and in Attack pick the damage with ?:.",
                Solution = """
                    var grum = new Ogre("Grum");
                    grum.TakeDamage(50);
                    grum.Attack();
                    grum.Describe();

                    class Ogre(string name)
                    {
                        private bool _enraged;

                        public string Name { get; } = name;
                        public int Health { get; private set; } = 80;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            if (!_enraged && Health <= 40)
                            {
                                _enraged = true;
                                Console.WriteLine($"{Name} bellows with rage!");
                            }
                        }

                        public void Attack()
                        {
                            int damage = _enraged ? 20 : 10;
                            Console.WriteLine($"{Name} hits you for {damage}.");
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name}: {Health} health");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: armour you wear",
                Prompt = """
                    Without looking back, write `class Armour(string name, int block)` with read-only `Name` and `Block`, and a class `Hero` with a constructor that takes a name and an armour, a read-only `Name`, a `Worn` property with a private set, a method `Wear` that swaps the armour and says so, and a method `TakeHit(int damage)` that prints how much the armour turns and how much gets through. Make Bram in a chain coat (block 4); he takes a hit of 12, puts on iron plate (block 7) and takes another 12:

                    ```text
                    Bram's chain coat turns 4 of the blow. Bram takes 8.
                    Bram puts on the iron plate.
                    Bram's iron plate turns 7 of the blow. Bram takes 5.
                    ```
                    """,
                ExpectedOutput = "Bram's chain coat turns 4 of the blow. Bram takes 8.\nBram puts on the iron plate.\nBram's iron plate turns 7 of the blow. Bram takes 5.",
                MustContain = ["public Armour Worn { get; private set; }", "public void Wear(Armour armour)"],
                MustNotContain = [": Armour(", "takes 8"],
                Hint = "TakeHit works out what gets through as Math.Max(damage - Worn.Block, 0). Wear sets Worn and prints.",
                Solution = """
                    var bram = new Hero("Bram", new Armour("chain coat", 4));
                    bram.TakeHit(12);
                    bram.Wear(new Armour("iron plate", 7));
                    bram.TakeHit(12);

                    class Armour(string name, int block)
                    {
                        public string Name { get; } = name;
                        public int Block { get; } = block;
                    }

                    class Hero
                    {
                        public Hero(string name, Armour armour)
                        {
                            Name = name;
                            Worn = armour;
                        }

                        public string Name { get; }
                        public Armour Worn { get; private set; }

                        public void Wear(Armour armour)
                        {
                            Worn = armour;
                            Console.WriteLine($"{Name} puts on the {armour.Name}.");
                        }

                        public void TakeHit(int damage)
                        {
                            int taken = Math.Max(damage - Worn.Block, 0);
                            Console.WriteLine($"{Name}'s {Worn.Name} turns {Worn.Block} of the blow. {Name} takes {taken}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Is a monster, has a dagger",
                Prompt = """
                    Use both kinds of relationship. Write `class Weapon(string name, int damage)` with read-only `Name` and `Damage`. Write `abstract class Monster(string name, Weapon weapon)` with a read-only `Name`, a `Wielded` property with a private set, a method `Attack`, and a method `Disarm` that knocks the weapon away and leaves the monster with its fists, a new Weapon called `fists` with 2 damage. Derive `sealed class Goblin` from Monster, with empty braces. Snag the goblin attacks with a rusty dagger (5 damage), is disarmed, and attacks again:

                    ```text
                    Snag swings its rusty dagger for 5.
                    You knock the rusty dagger from Snag's hand!
                    Snag swings its fists for 2.
                    ```
                    """,
                ExpectedOutput = "Snag swings its rusty dagger for 5.\nYou knock the rusty dagger from Snag's hand!\nSnag swings its fists for 2.",
                MustContain = ["sealed class Goblin(string name, Weapon weapon) : Monster(name, weapon)", "public Weapon Wielded { get; private set; }"],
                MustNotContain = [": Weapon(", "dagger for 5"],
                Hint = "Disarm prints first, while Wielded is still the dagger, then sets Wielded to new Weapon(\"fists\", 2).",
                Solution = """
                    var snag = new Goblin("Snag", new Weapon("rusty dagger", 5));
                    snag.Attack();
                    snag.Disarm();
                    snag.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    abstract class Monster(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Wielded { get; private set; } = weapon;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} swings its {Wielded.Name} for {Wielded.Damage}.");
                        }

                        public void Disarm()
                        {
                            Console.WriteLine($"You knock the {Wielded.Name} from {Name}'s hand!");
                            Wielded = new Weapon("fists", 2);
                        }
                    }

                    sealed class Goblin(string name, Weapon weapon) : Monster(name, weapon)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A pack holds items",
                Prompt = """
                    A backpack isn't an item list; it holds items. Write `class Item(string name, int weight)` with read-only `Name` and `Weight`, and `class Backpack(Item[] items)` with a private readonly field `_items` made from the parameter, a method `TotalWeight` that adds up the weights with a loop, and a method `Show`. Make a pack holding rope (3), a lantern (2) and rations (4), and show it:

                    ```text
                    In your pack:
                    - Rope (3)
                    - Lantern (2)
                    - Rations (4)
                    Total weight: 9
                    ```
                    """,
                ExpectedOutput = "In your pack:\n- Rope (3)\n- Lantern (2)\n- Rations (4)\nTotal weight: 9",
                MustContain = ["class Backpack(Item[] items)", "private readonly Item[] _items = items;", "foreach"],
                MustNotContain = [": Item(", "weight: 9"],
                Hint = "Pass the items in a collection expression: new Backpack([new Item(\"Rope\", 3), ...]). TotalWeight is a running total (lesson 1.5.5).",
                Solution = """
                    var pack = new Backpack([new Item("Rope", 3), new Item("Lantern", 2), new Item("Rations", 4)]);
                    pack.Show();

                    class Item(string name, int weight)
                    {
                        public string Name { get; } = name;
                        public int Weight { get; } = weight;
                    }

                    class Backpack(Item[] items)
                    {
                        private readonly Item[] _items = items;

                        public int TotalWeight()
                        {
                            int total = 0;
                            foreach (Item item in _items)
                            {
                                total += item.Weight;
                            }

                            return total;
                        }

                        public void Show()
                        {
                            Console.WriteLine("In your pack:");
                            foreach (Item item in _items)
                            {
                                Console.WriteLine($"- {item.Name} ({item.Weight})");
                            }

                            Console.WriteLine($"Total weight: {TotalWeight()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Variants without the class explosion",
                Prompt = """
                    Emberfall's enemies come in variants: any creature can have an elemental aura, and any can be elite. A class for every mix would mean dozens. Write an enum `Element` with `None`, `Fire` and `Ice`, and one class, `Creature(string kind, int baseHealth, Element aura, bool elite)`, with:

                    - read-only `Kind`, `Aura` and `IsElite`;
                    - a read-only `Health`: twice the base health for an elite, the base health otherwise;
                    - a computed `Name`: the kind, with the aura in front unless it's None, and `Elite` in front of that for an elite;
                    - a computed `Weakness`: `ice` for fire, `fire` for ice, and `anything sharp` otherwise;
                    - a ToString override.

                    Print a fire wolf, an elite ice wolf and an elite bear, all with one class:

                    ```text
                    Fire Wolf: 45 health. Weak to ice.
                    Elite Ice Wolf: 90 health. Weak to fire.
                    Elite Bear: 160 health. Weak to anything sharp.
                    ```
                    """,
                ExpectedOutput = "Fire Wolf: 45 health. Weak to ice.\nElite Ice Wolf: 90 health. Weak to fire.\nElite Bear: 160 health. Weak to anything sharp.",
                MustContain = ["enum Element", "public override string ToString()", "Element.None"],
                MustNotContain = ["class FireWolf", "class Elite", "Elite Ice", "90", "160"],
                Hint = "Build Name step by step in a get with a block: start with the kind, then add the aura and Elite in front with $ strings. Health's starting value can use ?: on the parameters.",
                Solution = """
                    var fireWolf = new Creature("Wolf", 45, Element.Fire, elite: false);
                    var iceWolf = new Creature("Wolf", 45, Element.Ice, elite: true);
                    var bear = new Creature("Bear", 80, Element.None, elite: true);
                    Console.WriteLine(fireWolf);
                    Console.WriteLine(iceWolf);
                    Console.WriteLine(bear);

                    class Creature(string kind, int baseHealth, Element aura, bool elite)
                    {
                        public string Kind { get; } = kind;
                        public Element Aura { get; } = aura;
                        public bool IsElite { get; } = elite;
                        public int Health { get; } = elite ? baseHealth * 2 : baseHealth;

                        public string Name
                        {
                            get
                            {
                                string name = Kind;
                                if (Aura != Element.None)
                                {
                                    name = $"{Aura} {name}";
                                }

                                if (IsElite)
                                {
                                    name = $"Elite {name}";
                                }

                                return name;
                            }
                        }

                        public string Weakness => Aura switch
                        {
                            Element.Fire => "ice",
                            Element.Ice => "fire",
                            _ => "anything sharp",
                        };

                        public override string ToString() => $"{Name}: {Health} health. Weak to {Weakness}.";
                    }

                    enum Element
                    {
                        None,
                        Fire,
                        Ice,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.10.d1",
                Prompt = "This should print `Ayla swings the Iron sword for 9.`, but it prints `Ayla swings the Ayla for 9.` Hero was derived from Weapon to borrow its Damage, so a hero and her sword share one Name. Give Hero a weapon to hold instead, an iron sword with 9 damage, with `class Hero(string name, Weapon weapon)` and a read-only `Equipped`.",
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name) : Weapon(name, 9)
                    {
                        public void Attack()
                        {
                            Console.WriteLine($"{Name} swings the {Name} for {Damage}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla swings the Iron sword for 9.",
                Hint = "A hero has a sword: give Hero its own Name and an Equipped weapon, and read the sword's name through Equipped.",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Iron sword", 9));
                    ayla.Attack();

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class Hero(string name, Weapon weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon Equipped { get; } = weapon;

                        public void Attack()
                        {
                            Console.WriteLine($"{Name} swings the {Equipped.Name} for {Equipped.Damage}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these should be inheritance rather than composition?",
                null,
                ["A troll and Monster: every troll is a monster, for good", "A hero and her sword", "A backpack and the items in it", "An ogre and its rage"],
                0,
                "Only the troll is truly a kind of monster. A hero has a sword, a backpack has items, and rage is a state that comes and goes: all fields."),
            new QuizQuestion(
                "Why is class EnragedOgre : Ogre a poor way to show an ogre losing its temper?",
                null,
                ["An object's class never changes, so you'd need a new object, which loses the old one's state", "Ogres can't have derived classes", "It doesn't compile", "Enraged is too long for a class name"],
                0,
                "new fixes an object's class for good. A state that changes belongs in a field the object keeps."),
            new QuizQuestion(
                "Four kinds of creature can each have one of three elements. With a class for every mix, how many classes is that, and what's better?",
                null,
                ["Twelve; better, one class per kind with a field for the element", "Seven; better, one class per element", "Three; that's already fine", "Four; elements don't need anything"],
                0,
                "Mixes multiply: 4 × 3 = 12, and every new element adds four more. A field for the element keeps it to the classes you really need."),
            new QuizQuestion(
                "class Hero : Sword compiles. What's the problem?",
                null,
                ["The hero gets every member of Sword, such as Sharpen and Price, whether they make sense or not", "Heroes can't have Damage", "It's slower than composition", "There's no problem"],
                0,
                "Inheritance hands over everything, and a hero isn't a sword. Holding a Sword in a field gives the hero what she needs and nothing else."),
            new QuizQuestion(
                "Why keep families of classes shallow?",
                null,
                ["To know what an object does, you read every class above it, and a change at the top reaches all of them", "C# allows at most three levels", "Deep families use more memory per object", "Derived classes can't call base more than once"],
                0,
                "Depth costs reading and makes changes risky. Two or three levels is usually plenty."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.10.c1", "When should a class inherit from another?", "Only for a true, lasting is-a relationship, where every inherited member makes sense for the derived class."),
            new RecapCard("2.8.10.c2", "What do you use for a has-a relationship, or for a state that changes?", "Composition: a field holding the part, or a field for the state, which can change while the game runs."),
            new RecapCard("2.8.10.c3", "How do you avoid a class for every mix, like FireWolf and IceBear?", "Give one class a field for each feature, such as an enum for the element, instead of a class per combination."),
        ],
    };

    private static LessonContent ProjectTheBestiary() => new()
    {
        LessonId = "2.8.11",
        Concept = """
            **What you'll build:** Emberfall's bestiary, the book a hunter keeps on every creature they've met. The player types a creature's name, and the bestiary shows its entry: its family, health and damage, its tell, what it leaves behind, and whether it flees. Put elite in front of a name, and it shows the tougher variant.

            It uses the whole unit, and no new C#: an abstract Creature at the top with a protected constructor, families that seal their rules, sealed creatures at the bottom, base(...) all the way up, abstract and virtual members that each kind fills in, a ToString for every heading, a wraith whose entry adds a line with base.Describe(), and elite variants made from data, not classes.

            **A sample run.** The questions are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `wolf`, `Elite Bear`, `dragon`, `wraith` and `close`, it prints:

            ```text
            THE BESTIARY
            Entries: wolf, bear, skeleton, wraith. Put elite in front for a tougher one.
            Look up a creature (or close):
            == Wolf (Beast): 45 health, hits for 7 ==
              Tell: its ears flatten against its skull
              Loot: a pelt
              Flees when hurt: yes
            Look up a creature (or close):
            == Elite bear (Beast): 160 health, hits for 15 ==
              Tell: it rises onto its back legs
              Loot: a pelt
              Flees when hurt: yes
            Look up a creature (or close):
            No entry for "dragon" yet.
            Look up a creature (or close):
            == Wraith (Undead): 35 health, hits for 9 ==
              Tell: the air turns cold
              Loot: a wisp of grave mist
              Flees when hurt: no
              Warning: only silver harms it fully
            Look up a creature (or close):
            You close the bestiary after reading 3 entries.
            ```

            **The family:**

            ```text
            Creature: a name, health, damage, a family and a tell
              Beast: always leaves a pelt
                Wolf: 45 health, hits for 7
                Bear: 80 health, hits for 12
              Undead: never flees
                Skeleton: 40 health, hits for 6, leaves bone dust
                Wraith: 35 health, hits for 9, leaves a wisp of grave mist
            ```

            Every other creature leaves a few coins and flees when it's hurt. An elite creature is called `Elite` and its name in lower case, has twice the health, and hits for 3 more.

            **The plan:**

            1. Creature and the wolf: an abstract base class with a protected constructor and a ToString.
            2. The families, Beast and Undead, each sealing its name.
            3. Family rules for loot and fleeing, and an entry printed by Describe.
            4. A tell for every creature, and the bear and the wraith.
            5. Elite variants, passed up through base(...).
            6. The wraith's warning, added with base.Describe().
            7. Looking creatures up by name.
            8. Elite look-ups, and a count of the entries read.

            Steps 1 to 6 test the classes with a few calls written at the top of the program. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Draw the tree first.** Before any code, sketch the family, as in the brief: what's at the top, what each family shares, what each creature adds. Then, for every member, ask where it belongs. If every creature has it the same way, it goes in Creature. If every member of one family shares it, it goes in that family. If each creature answers differently, it's abstract, and filled in at the bottom.

            **Choose each keyword on purpose.** Creature is abstract, because there's no such thing as a plain creature. Family and Tell are abstract, because every creature must answer. Loot and FleesWhenHurt are virtual, because most creatures share an answer that a few change. Each family's rule is a sealed override, so no creature below can break it. The creatures are sealed, because nothing is derived from them. Line is protected: a helper for the family's entries, not for the rest of the program.

            **Test before the player arrives.** Steps 1 to 6 describe fixed creatures. Work each line out by hand before you run it: an elite wraith has 35 × 2 = 70 health and hits for 9 + 3 = 12. If the program disagrees with your sum, one of you is wrong, and finding out which is how bugs get caught.

            **Then the player.** Step 7 only reads words and hands them to Bestiary.Show. Every rule stays in the classes, which is why step 8 can add elite look-ups by changing a few lines at the top and none in the creatures.
            """,
        Examples =
        [
            new WorkedExample(
                "A small armoury",
                """
                Console.WriteLine(new Sword());
                Console.WriteLine(new Bow());

                abstract class Item
                {
                    protected Item(string name, int price)
                    {
                        Name = name;
                        Price = price;
                    }

                    public string Name { get; }
                    public int Price { get; }
                    public abstract string Kind { get; }

                    public override string ToString() => $"{Name} ({Kind}): {Price} gold";
                }

                abstract class Weapon(string name, int price) : Item(name, price)
                {
                    public sealed override string Kind => "Weapon";
                }

                sealed class Sword : Weapon
                {
                    public Sword() : base("Iron sword", 30)
                    {
                    }
                }

                sealed class Bow : Weapon
                {
                    public Bow() : base("Ash bow", 25)
                    {
                    }
                }
                """,
                """
                This prints `Iron sword (Weapon): 30 gold` and then `Ash bow (Weapon): 25 gold`.

                It's the same shape as the bestiary's first two steps, for items. Item is abstract, with a protected constructor only derived classes can call. Weapon is a family, sealing its Kind. Sword and Bow are sealed, and each passes its own name and price up.

                **Try this:** add an abstract `Armour` family beside Weapon, and a sealed `Shield` in it.
                """),
            new WorkedExample(
                "Looking things up",
                """
                Console.WriteLine("THE APOTHECARY");

                while (true)
                {
                    Console.WriteLine("Ask for a potion (or leave):");
                    string word = (Console.ReadLine() ?? "leave").Trim().ToLower();
                    if (word == "leave")
                    {
                        break;
                    }

                    if (!Shelf.Show(word))
                    {
                        Console.WriteLine($"\"{word}\"? Never heard of it.");
                    }
                }

                Console.WriteLine("The bell rings as you leave.");

                static class Shelf
                {
                    public static bool Show(string name)
                    {
                        switch (name)
                        {
                            case "red":
                                Console.WriteLine("Red tonic: heals 25. 12 gold.");
                                return true;
                            case "blue":
                                Console.WriteLine("Blue draught: restores 20 mana. 15 gold.");
                                return true;
                            default:
                                return false;
                        }
                    }
                }
                """,
                """
                If you type `Red`, `green` and `leave`, it prints:

                ```text
                THE APOTHECARY
                Ask for a potion (or leave):
                Red tonic: heals 25. 12 gold.
                Ask for a potion (or leave):
                "green"? Never heard of it.
                Ask for a potion (or leave):
                The bell rings as you leave.
                ```

                `while (true)` asks for ever, and `break` leaves the loop when the player says leave, or when there's nothing more to read, since `?? "leave"` turns that into leave too. Show returns true when it knew the word, so the loop knows whether to apologise. Each case returns, so it needs no break of its own.

                **Try this:** add a green potion to the shelf, and run it again with the same words.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string word = "elite bear";
                bool elite = word.StartsWith("elite ", StringComparison.Ordinal);
                string kind = elite ? word[6..] : word;
                Console.WriteLine($"{kind}, elite: {elite}");
                """,
                "What does this print?",
                ["bear, elite: True", "elite bear, elite: True", " bear, elite: True", "bear, elite: False"],
                0,
                "The word starts with elite and a space, six characters, so word[6..] is everything from position 6 on: bear. A bool prints as True or False."),
            new PredictQuestion(
                """
                new Ghost().Describe();

                abstract class Creature
                {
                    public abstract string Tell { get; }

                    public virtual void Describe()
                    {
                        Console.WriteLine($"Tell: {Tell}");
                    }
                }

                sealed class Ghost : Creature
                {
                    public override string Tell => "candles gutter";

                    public override void Describe()
                    {
                        Console.WriteLine("== Ghost ==");
                        base.Describe();
                    }
                }
                """,
                "What does this print?",
                ["== Ghost == / Tell: candles gutter", "Tell: candles gutter / == Ghost ==", "== Ghost ==", "Error: an abstract class can't have a virtual method"],
                0,
                "Ghost's Describe prints its heading, then runs Creature's version, which reads Ghost's own Tell."),
            new PredictQuestion(
                """
                var troll = new Troll(elite: true);
                Console.WriteLine($"{troll.Name}: {troll.Health} health");

                class Troll
                {
                    public Troll(bool elite = false)
                    {
                        Name = elite ? "Elite troll" : "Troll";
                        Health = elite ? 90 * 2 : 90;
                    }

                    public string Name { get; }
                    public int Health { get; }
                }
                """,
                "What does this print?",
                ["Elite troll: 180 health", "Troll: 90 health", "Elite troll: 90 health", "Error: elite has a default, so it can't be named"],
                0,
                "The named argument sets elite to true, so both ?: expressions pick their first value."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.8.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Creature and the wolf",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The bestiary`. Write `abstract class Creature` with a protected constructor that takes a name, health and damage, read-only properties `Name`, `Health` and `Damage`, and a ToString override that gives the line below. Then write `sealed class Wolf : Creature`, whose constructor takes no parameters and passes `Wolf`, 45 and 7 up with base(...). Print a new wolf:

                    ```text
                    Wolf: 45 health, hits for 7
                    ```
                    """,
                ExpectedOutput = "Wolf: 45 health, hits for 7",
                MustContain = ["// The bestiary", "abstract class Creature", "protected Creature(string name, int health, int damage)", "public override string ToString()", "sealed class Wolf : Creature"],
                MustNotContain = ["45 health"],
                Hint = "Console.WriteLine(new Wolf()) calls your ToString. The wolf's constructor has an empty body: Creature's constructor does the work.",
                Solution = """
                    // The bestiary
                    Console.WriteLine(new Wolf());

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public override string ToString() => $"{Name}: {Health} health, hits for {Damage}";
                    }

                    sealed class Wolf : Creature
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the families",
                Prompt = """
                    Give Creature an abstract string property `Family`, and put it in brackets after the name in ToString. Add two abstract classes whose primary constructors pass the name, health and damage up: `Beast`, whose sealed override of Family is `Beast`, and `Undead`, whose is `Undead`. Derive Wolf from Beast now, and add `sealed class Skeleton : Undead` with 40 health and 6 damage. Print a new wolf and a new skeleton:

                    ```text
                    Wolf (Beast): 45 health, hits for 7
                    Skeleton (Undead): 40 health, hits for 6
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    Console.WriteLine(new Wolf());

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public override string ToString() => $"{Name}: {Health} health, hits for {Damage}";
                    }

                    sealed class Wolf : Creature
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Wolf (Beast): 45 health, hits for 7\nSkeleton (Undead): 40 health, hits for 6",
                MustContain = ["public abstract string Family { get; }", "abstract class Beast", "abstract class Undead", "public sealed override string Family", "sealed class Skeleton : Undead"],
                MustNotContain = ["(Beast): 45", "(Undead): 40"],
                Hint = "abstract class Beast(string name, int health, int damage) : Creature(name, health, damage). Wolf's constructor doesn't change: its base(...) now calls Beast's.",
                Solution = """
                    // The bestiary
                    Console.WriteLine(new Wolf());
                    Console.WriteLine(new Skeleton());

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: family rules",
                Prompt = """
                    Give Creature two virtual properties: `Loot`, which is `a few coins`, and `FleesWhenHurt`, which is true. Add a method `Describe` that prints a heading, `== ` then the creature's ToString then ` ==`, and then a line each for its loot and whether it flees. Print those lines with a protected helper, `Line(string label, string text)`, which prints two spaces, the label, a colon and the text.

                    Beasts always leave a pelt and the undead never flee: make those sealed overrides in Beast and Undead. Skeletons leave bone dust. Replace the top with Describe on a new wolf and a new skeleton:

                    ```text
                    == Wolf (Beast): 45 health, hits for 7 ==
                      Loot: a pelt
                      Flees when hurt: yes
                    == Skeleton (Undead): 40 health, hits for 6 ==
                      Loot: bone dust
                      Flees when hurt: no
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    Console.WriteLine(new Wolf());
                    Console.WriteLine(new Skeleton());

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "== Wolf (Beast): 45 health, hits for 7 ==\n  Loot: a pelt\n  Flees when hurt: yes\n== Skeleton (Undead): 40 health, hits for 6 ==\n  Loot: bone dust\n  Flees when hurt: no",
                MustContain = ["public virtual string Loot", "public virtual bool FleesWhenHurt", "public sealed override string Loot", "public sealed override bool FleesWhenHurt", "protected void Line(string label, string text)"],
                MustNotContain = ["Loot: a pelt", "hurt: no"],
                Hint = "Inside Describe, $\"== {this} ==\" puts the creature's own ToString in the heading. FleesWhenHurt ? \"yes\" : \"no\" turns the bool into a word for Line.",
                Solution = """
                    // The bestiary
                    new Wolf().Describe();
                    new Skeleton().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }

                        public override string Loot => "bone dust";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: tells, a bear and a wraith",
                Prompt = """
                    Every creature has a tell. Give Creature an abstract string property `Tell`, and print it first in Describe, just under the heading. Give the wolf and the skeleton their tells, then add `sealed class Bear : Beast` (80 health, 12 damage) and `sealed class Wraith : Undead` (35 health, 9 damage), which leaves a wisp of grave mist. Describe a wolf, a bear, a skeleton and a wraith:

                    ```text
                    == Wolf (Beast): 45 health, hits for 7 ==
                      Tell: its ears flatten against its skull
                      Loot: a pelt
                      Flees when hurt: yes
                    == Bear (Beast): 80 health, hits for 12 ==
                      Tell: it rises onto its back legs
                      Loot: a pelt
                      Flees when hurt: yes
                    == Skeleton (Undead): 40 health, hits for 6 ==
                      Tell: its bones grind as it turns
                      Loot: bone dust
                      Flees when hurt: no
                    == Wraith (Undead): 35 health, hits for 9 ==
                      Tell: the air turns cold
                      Loot: a wisp of grave mist
                      Flees when hurt: no
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    new Wolf().Describe();
                    new Skeleton().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }

                        public override string Loot => "bone dust";
                    }
                    """,
                ExpectedOutput = "== Wolf (Beast): 45 health, hits for 7 ==\n  Tell: its ears flatten against its skull\n  Loot: a pelt\n  Flees when hurt: yes\n== Bear (Beast): 80 health, hits for 12 ==\n  Tell: it rises onto its back legs\n  Loot: a pelt\n  Flees when hurt: yes\n== Skeleton (Undead): 40 health, hits for 6 ==\n  Tell: its bones grind as it turns\n  Loot: bone dust\n  Flees when hurt: no\n== Wraith (Undead): 35 health, hits for 9 ==\n  Tell: the air turns cold\n  Loot: a wisp of grave mist\n  Flees when hurt: no",
                MustContain = ["public abstract string Tell { get; }", "Line(\"Tell\", Tell);", "sealed class Bear : Beast", "sealed class Wraith : Undead"],
                MustNotContain = ["Tell: its", "Tell: the"],
                Hint = "Each creature overrides Tell in one line. The bear needs nothing about loot: Beast's sealed override already covers every beast.",
                Solution = """
                    // The bestiary
                    new Wolf().Describe();
                    new Bear().Describe();
                    new Skeleton().Describe();
                    new Wraith().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear() : base("Bear", 80, 12)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith() : base("Wraith", 35, 9)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: elite variants",
                Prompt = """
                    Any creature can be elite: its name becomes `Elite` and the name in lower case, its health doubles, and it hits for 3 more. That's data, not a new class (lesson 2.8.10). Add a bool `elite` parameter to Creature's constructor and work out all three there. Pass it up through Beast and Undead, and give each creature's constructor a parameter `bool elite = false`, so `new Wolf()` still makes an ordinary wolf. Describe a wolf, an elite wolf and an elite wraith:

                    ```text
                    == Wolf (Beast): 45 health, hits for 7 ==
                      Tell: its ears flatten against its skull
                      Loot: a pelt
                      Flees when hurt: yes
                    == Elite wolf (Beast): 90 health, hits for 10 ==
                      Tell: its ears flatten against its skull
                      Loot: a pelt
                      Flees when hurt: yes
                    == Elite wraith (Undead): 70 health, hits for 12 ==
                      Tell: the air turns cold
                      Loot: a wisp of grave mist
                      Flees when hurt: no
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    new Wolf().Describe();
                    new Bear().Describe();
                    new Skeleton().Describe();
                    new Wraith().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage) : Creature(name, health, damage)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf() : base("Wolf", 45, 7)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear() : base("Bear", 80, 12)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton() : base("Skeleton", 40, 6)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith() : base("Wraith", 35, 9)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";
                    }
                    """,
                ExpectedOutput = "== Wolf (Beast): 45 health, hits for 7 ==\n  Tell: its ears flatten against its skull\n  Loot: a pelt\n  Flees when hurt: yes\n== Elite wolf (Beast): 90 health, hits for 10 ==\n  Tell: its ears flatten against its skull\n  Loot: a pelt\n  Flees when hurt: yes\n== Elite wraith (Undead): 70 health, hits for 12 ==\n  Tell: the air turns cold\n  Loot: a wisp of grave mist\n  Flees when hurt: no",
                MustContain = ["protected Creature(string name, int health, int damage, bool elite)", "public Wolf(bool elite = false) : base(\"Wolf\", 45, 7, elite)", "elite: true"],
                MustNotContain = ["Elite wolf", "Elite wraith", "90 health"],
                Hint = "In Creature's constructor: Name = elite ? $\"Elite {name.ToLower()}\" : name;, and the same shape for Health and Damage. Make the elite ones with new Wolf(elite: true).",
                Solution = """
                    // The bestiary
                    new Wolf().Describe();
                    new Wolf(elite: true).Describe();
                    new Wraith(elite: true).Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the wraith's warning",
                Prompt = """
                    Wraiths need one more line in their entry. Make Describe virtual, and override it in Wraith: run Creature's version with base, then add a line with the label `Warning` and the text `only silver harms it fully`. Describe a skeleton and a wraith, to check that only the wraith gets the warning:

                    ```text
                    == Skeleton (Undead): 40 health, hits for 6 ==
                      Tell: its bones grind as it turns
                      Loot: bone dust
                      Flees when hurt: no
                    == Wraith (Undead): 35 health, hits for 9 ==
                      Tell: the air turns cold
                      Loot: a wisp of grave mist
                      Flees when hurt: no
                      Warning: only silver harms it fully
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    new Wolf().Describe();
                    new Wolf(elite: true).Describe();
                    new Wraith(elite: true).Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";
                    }
                    """,
                ExpectedOutput = "== Skeleton (Undead): 40 health, hits for 6 ==\n  Tell: its bones grind as it turns\n  Loot: bone dust\n  Flees when hurt: no\n== Wraith (Undead): 35 health, hits for 9 ==\n  Tell: the air turns cold\n  Loot: a wisp of grave mist\n  Flees when hurt: no\n  Warning: only silver harms it fully",
                MustContain = ["public virtual void Describe()", "public override void Describe()", "base.Describe();", "Line(\"Warning\", \"only silver harms it fully\");"],
                MustNotContain = ["Warning: only"],
                Hint = "Wraith's override is two lines: base.Describe(); and a call to Line. Wraith can call Line because it's protected and Wraith is in the family.",
                Solution = """
                    // The bestiary
                    new Skeleton().Describe();
                    new Wraith().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: looking creatures up",
                Prompt = """
                    Now the player chooses. Add `static class Bestiary` with a method `public static bool Show(string kind)`: for `wolf`, `bear`, `skeleton` or `wraith` it describes a new creature of that kind and returns true, and for any other word it returns false.

                    Replace the top with a heading, the list of entries, and a loop. Each time round, ask, then read a word, trimmed and in lower case, or `close` if there's nothing left to read. Stop at `close`; otherwise show the entry, or say there isn't one. If the player types `Wolf`, `dragon` and `close`, it prints:

                    ```text
                    THE BESTIARY
                    Entries: wolf, bear, skeleton, wraith
                    Look up a creature (or close):
                    == Wolf (Beast): 45 health, hits for 7 ==
                      Tell: its ears flatten against its skull
                      Loot: a pelt
                      Flees when hurt: yes
                    Look up a creature (or close):
                    No entry for "dragon" yet.
                    Look up a creature (or close):
                    You close the bestiary.
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    new Skeleton().Describe();
                    new Wraith().Describe();

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
                ExpectedOutput = "THE BESTIARY\nEntries: wolf, bear, skeleton, wraith\nLook up a creature (or close):\n== Wolf (Beast): 45 health, hits for 7 ==\n  Tell: its ears flatten against its skull\n  Loot: a pelt\n  Flees when hurt: yes\nLook up a creature (or close):\nNo entry for \"dragon\" yet.\nLook up a creature (or close):\nYou close the bestiary.",
                Input = ["Wolf", "dragon", "close"],
                MustContain = ["static class Bestiary", "public static bool Show(string kind)", "Console.ReadLine()"],
                MustNotContain = ["== Wolf"],
                Hint = "while (true), with break when the word is close, keeps the asking in one place. In Show's switch, each case describes and then returns true, so it needs no break of its own.",
                Solution = """
                    // The bestiary
                    Console.WriteLine("THE BESTIARY");
                    Console.WriteLine("Entries: wolf, bear, skeleton, wraith");

                    while (true)
                    {
                        Console.WriteLine("Look up a creature (or close):");
                        string word = (Console.ReadLine() ?? "close").Trim().ToLower();
                        if (word == "close")
                        {
                            break;
                        }

                        if (!Bestiary.Show(word))
                        {
                            Console.WriteLine($"No entry for \"{word}\" yet.");
                        }
                    }

                    Console.WriteLine("You close the bestiary.");

                    static class Bestiary
                    {
                        public static bool Show(string kind)
                        {
                            switch (kind)
                            {
                                case "wolf":
                                    new Wolf().Describe();
                                    return true;
                                case "bear":
                                    new Bear().Describe();
                                    return true;
                                case "skeleton":
                                    new Skeleton().Describe();
                                    return true;
                                case "wraith":
                                    new Wraith().Describe();
                                    return true;
                                default:
                                    return false;
                            }
                        }
                    }

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.8.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished bestiary",
                Prompt = """
                    Finish it. Change the list of entries to mention elite, and let any creature be looked up as elite: if the word starts with `elite ` (with the space), cut that part off with a range, and pass elite on to Show, which passes it to the creature's constructor. Count the entries that were really shown, and say how many at the end. If the player types `wolf`, `Elite Bear`, `dragon`, `wraith` and `close`, it prints:

                    ```text
                    THE BESTIARY
                    Entries: wolf, bear, skeleton, wraith. Put elite in front for a tougher one.
                    Look up a creature (or close):
                    == Wolf (Beast): 45 health, hits for 7 ==
                      Tell: its ears flatten against its skull
                      Loot: a pelt
                      Flees when hurt: yes
                    Look up a creature (or close):
                    == Elite bear (Beast): 160 health, hits for 15 ==
                      Tell: it rises onto its back legs
                      Loot: a pelt
                      Flees when hurt: yes
                    Look up a creature (or close):
                    No entry for "dragon" yet.
                    Look up a creature (or close):
                    == Wraith (Undead): 35 health, hits for 9 ==
                      Tell: the air turns cold
                      Loot: a wisp of grave mist
                      Flees when hurt: no
                      Warning: only silver harms it fully
                    Look up a creature (or close):
                    You close the bestiary after reading 3 entries.
                    ```
                    """,
                StarterCode = """
                    // The bestiary
                    Console.WriteLine("THE BESTIARY");
                    Console.WriteLine("Entries: wolf, bear, skeleton, wraith");

                    while (true)
                    {
                        Console.WriteLine("Look up a creature (or close):");
                        string word = (Console.ReadLine() ?? "close").Trim().ToLower();
                        if (word == "close")
                        {
                            break;
                        }

                        if (!Bestiary.Show(word))
                        {
                            Console.WriteLine($"No entry for \"{word}\" yet.");
                        }
                    }

                    Console.WriteLine("You close the bestiary.");

                    static class Bestiary
                    {
                        public static bool Show(string kind)
                        {
                            switch (kind)
                            {
                                case "wolf":
                                    new Wolf().Describe();
                                    return true;
                                case "bear":
                                    new Bear().Describe();
                                    return true;
                                case "skeleton":
                                    new Skeleton().Describe();
                                    return true;
                                case "wraith":
                                    new Wraith().Describe();
                                    return true;
                                default:
                                    return false;
                            }
                        }
                    }

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
                ExpectedOutput = "THE BESTIARY\nEntries: wolf, bear, skeleton, wraith. Put elite in front for a tougher one.\nLook up a creature (or close):\n== Wolf (Beast): 45 health, hits for 7 ==\n  Tell: its ears flatten against its skull\n  Loot: a pelt\n  Flees when hurt: yes\nLook up a creature (or close):\n== Elite bear (Beast): 160 health, hits for 15 ==\n  Tell: it rises onto its back legs\n  Loot: a pelt\n  Flees when hurt: yes\nLook up a creature (or close):\nNo entry for \"dragon\" yet.\nLook up a creature (or close):\n== Wraith (Undead): 35 health, hits for 9 ==\n  Tell: the air turns cold\n  Loot: a wisp of grave mist\n  Flees when hurt: no\n  Warning: only silver harms it fully\nLook up a creature (or close):\nYou close the bestiary after reading 3 entries.",
                Input = ["wolf", "Elite Bear", "dragon", "wraith", "close"],
                MustContain = ["StartsWith(\"elite \", StringComparison.Ordinal)", "word[6..]", "entriesRead++", "public static bool Show(string kind, bool elite)"],
                MustNotContain = ["== Wolf", "reading 3"],
                Hint = "word.StartsWith(\"elite \", StringComparison.Ordinal) checks the start (lesson 1.9.7), and word[6..] is everything after it (lesson 1.15.2). Show's true or false says whether to count the entry.",
                Solution = """
                    // The bestiary
                    Console.WriteLine("THE BESTIARY");
                    Console.WriteLine("Entries: wolf, bear, skeleton, wraith. Put elite in front for a tougher one.");
                    int entriesRead = 0;

                    while (true)
                    {
                        Console.WriteLine("Look up a creature (or close):");
                        string word = (Console.ReadLine() ?? "close").Trim().ToLower();
                        if (word == "close")
                        {
                            break;
                        }

                        bool elite = word.StartsWith("elite ", StringComparison.Ordinal);
                        string kind = elite ? word[6..] : word;
                        if (Bestiary.Show(kind, elite))
                        {
                            entriesRead++;
                        }
                        else
                        {
                            Console.WriteLine($"No entry for \"{word}\" yet.");
                        }
                    }

                    Console.WriteLine($"You close the bestiary after reading {entriesRead} entries.");

                    static class Bestiary
                    {
                        public static bool Show(string kind, bool elite)
                        {
                            switch (kind)
                            {
                                case "wolf":
                                    new Wolf(elite).Describe();
                                    return true;
                                case "bear":
                                    new Bear(elite).Describe();
                                    return true;
                                case "skeleton":
                                    new Skeleton(elite).Describe();
                                    return true;
                                case "wraith":
                                    new Wraith(elite).Describe();
                                    return true;
                                default:
                                    return false;
                            }
                        }
                    }

                    abstract class Creature
                    {
                        protected Creature(string name, int health, int damage, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                            Damage = elite ? damage + 3 : damage;
                        }

                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }
                        public abstract string Family { get; }
                        public abstract string Tell { get; }
                        public virtual string Loot => "a few coins";
                        public virtual bool FleesWhenHurt => true;

                        public override string ToString() => $"{Name} ({Family}): {Health} health, hits for {Damage}";

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {this} ==");
                            Line("Tell", Tell);
                            Line("Loot", Loot);
                            Line("Flees when hurt", FleesWhenHurt ? "yes" : "no");
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    abstract class Beast(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Beast";
                        public sealed override string Loot => "a pelt";
                    }

                    abstract class Undead(string name, int health, int damage, bool elite) : Creature(name, health, damage, elite)
                    {
                        public sealed override string Family => "Undead";
                        public sealed override bool FleesWhenHurt => false;
                    }

                    sealed class Wolf : Beast
                    {
                        public Wolf(bool elite = false) : base("Wolf", 45, 7, elite)
                        {
                        }

                        public override string Tell => "its ears flatten against its skull";
                    }

                    sealed class Bear : Beast
                    {
                        public Bear(bool elite = false) : base("Bear", 80, 12, elite)
                        {
                        }

                        public override string Tell => "it rises onto its back legs";
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, 6, elite)
                        {
                        }

                        public override string Tell => "its bones grind as it turns";
                        public override string Loot => "bone dust";
                    }

                    sealed class Wraith : Undead
                    {
                        public Wraith(bool elite = false) : base("Wraith", 35, 9, elite)
                        {
                        }

                        public override string Tell => "the air turns cold";
                        public override string Loot => "a wisp of grave mist";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.8.11.d1",
                Prompt = """
                    The wraith's entry should keep everything Creature prints and add its warning, but only the warning appears. Fix Wraith's Describe so it prints:

                    ```text
                    == Wraith ==
                      Tell: the air turns cold
                      Warning: only silver harms it fully
                    ```
                    """,
                BrokenCode = """
                    new Wraith().Describe();

                    abstract class Creature(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Tell { get; }

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Line("Tell", Tell);
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    sealed class Wraith : Creature
                    {
                        public Wraith() : base("Wraith")
                        {
                        }

                        public override string Tell => "the air turns cold";

                        public override void Describe()
                        {
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
                ExpectedOutput = "== Wraith ==\n  Tell: the air turns cold\n  Warning: only silver harms it fully",
                Hint = "An override replaces Creature's Describe completely, unless it runs the base version itself.",
                Solution = """
                    new Wraith().Describe();

                    abstract class Creature(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Tell { get; }

                        public virtual void Describe()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Line("Tell", Tell);
                        }

                        protected void Line(string label, string text)
                        {
                            Console.WriteLine($"  {label}: {text}");
                        }
                    }

                    sealed class Wraith : Creature
                    {
                        public Wraith() : base("Wraith")
                        {
                        }

                        public override string Tell => "the air turns cold";

                        public override void Describe()
                        {
                            base.Describe();
                            Line("Warning", "only silver harms it fully");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.8.11.d2",
                Prompt = "This should print `Elite skeleton: 80 health`, but Sharpen reports **CS7036**: There is no argument given that corresponds to the required parameter 'elite' of 'Creature.Creature(string, int, bool)'. When elite variants were added, one family was missed. Make Undead take elite and pass it up.",
                BrokenCode = """
                    Console.WriteLine(new Skeleton(elite: true));

                    abstract class Creature
                    {
                        protected Creature(string name, int health, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public override string ToString() => $"{Name}: {Health} health";
                    }

                    abstract class Undead(string name, int health) : Creature(name, health)
                    {
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, elite)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Elite skeleton: 80 health",
                Hint = "Undead sits between Skeleton and Creature, so elite has to pass through it: one more parameter in its brackets, and one more argument to Creature.",
                Solution = """
                    Console.WriteLine(new Skeleton(elite: true));

                    abstract class Creature
                    {
                        protected Creature(string name, int health, bool elite)
                        {
                            Name = elite ? $"Elite {name.ToLower()}" : name;
                            Health = elite ? health * 2 : health;
                        }

                        public string Name { get; }
                        public int Health { get; }

                        public override string ToString() => $"{Name}: {Health} health";
                    }

                    abstract class Undead(string name, int health, bool elite) : Creature(name, health, elite)
                    {
                    }

                    sealed class Skeleton : Undead
                    {
                        public Skeleton(bool elite = false) : base("Skeleton", 40, elite)
                        {
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is Creature an abstract class?",
                null,
                ["There's no such thing as a plain creature, and every kind must give its own family and tell", "Abstract classes run faster", "So that nothing can be derived from it", "Because it has a constructor"],
                0,
                "Creature is the plan. Only finished kinds, like wolves and wraiths, are ever made."),
            new QuizQuestion(
                "Why does Beast seal its override of Loot?",
                null,
                ["Every beast leaves a pelt, and no class below Beast may change that rule", "So that Beast can't be derived from", "Sealed properties use less memory", "Because Loot is abstract in Creature"],
                0,
                "A sealed override is the last word for its member: wolves and bears get the pelt, and can't override it."),
            new QuizQuestion(
                "Why is elite a constructor parameter instead of classes like EliteWolf and EliteBear?",
                null,
                ["Any creature can be elite, and a class for every mix would double the classes, as lesson 2.8.10 showed", "Constructors can't be overridden", "Elite creatures need no tell", "C# doesn't allow a class name to start with Elite"],
                0,
                "Elite is data about a creature, worked out once in Creature's constructor, so every kind, including ones added later, can be elite for free."),
            new QuizQuestion(
                "Why is Line protected rather than public?",
                null,
                ["It's a helper for the family's own entries, not something the rest of the program should call", "Protected methods are faster", "Wraith couldn't call it if it were public", "Public methods can't take two parameters"],
                0,
                "Creature and its derived classes, like Wraith, use Line to keep every entry's lines the same. Nothing outside the family needs it."),
            new QuizQuestion(
                "Wraith's Describe calls base.Describe() before adding its warning. What would happen without that call?",
                null,
                ["A wraith's entry would show only the warning: the override replaces Creature's Describe completely", "The warning would appear twice", "It wouldn't compile", "Nothing would change"],
                0,
                "An override replaces. base.Describe() is how it keeps Creature's lines and adds one of its own."),
        ],
        RecapCards =
        [
            new RecapCard("2.8.11.c1", "How was the bestiary's family laid out?", "An abstract Creature at the top, abstract families in the middle that seal their rules, and sealed creatures at the bottom."),
            new RecapCard("2.8.11.c2", "Where did each family's rule live?", "In the family's class, as a sealed override: Beast's Loot and Undead's FleesWhenHurt."),
            new RecapCard("2.8.11.c3", "How did one switch handle elite bear?", "The top of the program split elite off with StartsWith and a range, then Show passed elite to the bear's constructor, which passed it up to Creature."),
        ],
    };
}
