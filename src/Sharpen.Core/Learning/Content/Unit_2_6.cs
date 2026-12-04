namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.6, Inheritance: building classes on top of other classes, and knowing when not to.</summary>
internal static class Unit_2_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        BaseAndDerivedClasses(),
        TheBaseKeyword(),
        ConstructorsInInheritance(),
        VirtualAndOverride(),
        HidingWithNew(),
        AbstractClassesAndMembers(),
        SealedClassesAndMembers(),
        CovariantReturnTypes(),
        TheObjectBaseClass(),
        InheritancePitfalls(),
    ];

    private static LessonContent BaseAndDerivedClasses() => new()
    {
        LessonId = "2.6.1",
        Concept = """
            **Inheritance** lets you build a new class on top of an existing one. The new class gets everything the old one has, then adds whatever makes it special.

            Why does that matter? Picture three hero classes: a guardian, a ley-mage and a ranger. Each needs a name, a level and a way to describe itself. Without inheritance you'd copy those members into all three classes, and every bug fix would have to be made three times. With inheritance you write them once, in a class called `Hero`, and the three classes build on it.

            ```
            class Hero
            {
                public string Name { get; init; } = "Nobody";
                public int Level { get; init; } = 1;

                public string Describe() => $"{Name}, level {Level}";
            }

            class Guardian : Hero
            {
                public int Rage { get; private set; }
            }
            ```

            The colon in `class Guardian : Hero` means `Guardian` **derives from** `Hero`. `Hero` is the **base class** and `Guardian` is the **derived class**. You'll also hear parent and child, or superclass and subclass. They mean the same thing.

            **What the derived class gets.** A `Guardian` **inherits** every member of `Hero`. So `new Guardian { Name = "Bram" }.Describe()` works, even though `Guardian` never mentions `Name` or `Describe`. A derived class can add members, but it can't remove any it inherits.

            **An everyday picture.** A recipe box has a card for plain bread dough. The cheese bread card doesn't copy out the dough steps. It says "make the plain dough, then fold in cheese". If the dough recipe improves, every bread built on it improves too.

            **The "is a" test.** Inheritance says every derived object *is a* base object. A guardian is a hero, a wolf is a monster, a potion is an item: all good. If the sentence sounds wrong, like "a backpack is a hero", inheritance is the wrong tool, even if the two classes share a few members. Lesson 2.6.10 comes back to this.

            **Base-class variables.** Because every guardian is a hero, a `Hero` variable can hold a `Guardian`:

            ```
            Hero hero = new Guardian { Name = "Bram" };
            ```

            Through that variable you can only use what `Hero` has. `hero.Rage` is error **CS1061**, even though the object really has rage. The other direction fails too: `Guardian guardian = new Hero();` is error **CS0266**, because not every hero is a guardian. Unit 2.7 shows how much you can do with base-class variables.

            **The rules.**

            - A class has exactly **one** base class. A base class can have any number of derived classes.
            - Chains are fine: if `LeyMage : Caster` and `Caster : Hero`, a ley-mage gets everything from both.
            - Private members are inherited, but only the base class's own code can name them (lesson 2.4.4). `protected` shares a member with the family.
            - Constructors are not inherited. Lesson 2.6.3 shows how derived classes handle that.

            **The errors to know:**

            - **CS1061**: 'Hero' does not contain a definition for 'Rage'. The variable's type decides which members you can use.
            - **CS0266**: Cannot implicitly convert type 'Hero' to 'Guardian'. A base object can't go into a derived variable.
            - **CS0122**: a private member of the base class is inaccessible from the derived class.
            """,
        UnderTheHood = """
            **One object, not two.** `new Guardian()` makes a single object on the heap. Its memory holds every field `Hero` declares, including private ones and the hidden fields behind auto-properties, followed by the fields `Guardian` adds. There's no separate hero object tucked inside.

            **The base class is in the metadata.** The compiled class records its base class. Every class has exactly one. When you don't write one, the compiler uses `object`, the root of every class (lesson 2.6.9).

            **Finding members.** When you write `bram.Describe()`, the compiler looks for `Describe` in `Guardian`. Not there? It looks in `Hero`, then in `object`. The call it emits goes to `Hero.Describe`, with the guardian passed in as `this`. Inherited methods aren't copied into the derived class: there's one `Describe`, shared by the whole family.

            **Converting up is free.** Storing a `Guardian` in a `Hero` variable copies the reference and nothing else. The object doesn't change; only the compiler's view of it does. That's why the compiler allows it without a cast, and why it refuses the other direction: a `Hero` variable might hold a plain hero, which has no rage at all.

            **Objects know their real type.** Every object carries a pointer to its type information, set by `new` and never changed. So a guardian stored in a `Hero` variable is still a guardian at run time. Lesson 2.6.4 shows why that matters so much.
            """,
        Examples =
        [
            new WorkedExample(
                "Shared members, written once",
                """
                var bram = new Guardian { Name = "Bram", Level = 3 };
                bram.BuildRage(15);
                Console.WriteLine(bram.Describe());
                Console.WriteLine($"Rage: {bram.Rage}");

                var ilsa = new LeyMage { Name = "Ilsa", Level = 4 };
                ilsa.Channel(30);
                Console.WriteLine(ilsa.Describe());
                Console.WriteLine($"Heat: {ilsa.Heat}");

                class Hero
                {
                    public string Name { get; init; } = "Nobody";
                    public int Level { get; init; } = 1;

                    public string Describe() => $"{Name}, level {Level}";
                }

                class Guardian : Hero
                {
                    public int Rage { get; private set; }

                    public void BuildRage(int amount) => Rage += amount;
                }

                class LeyMage : Hero
                {
                    public int Heat { get; private set; }

                    public void Channel(int amount) => Heat += amount;
                }
                """,
                """
                This prints `Bram, level 3`, `Rage: 15`, `Ilsa, level 4` and `Heat: 30`.

                - `Hero` holds what every hero shares: `Name`, `Level` and `Describe`.
                - `Guardian : Hero` and `LeyMage : Hero` each add one property and one method of their own.
                - The object initializers set `Name` and `Level` on a guardian and a ley-mage. Those properties live in `Hero`, but both objects inherited them, so the initializers work.
                - `bram.Describe()` runs the one `Describe` in `Hero`, with Bram as `this`.

                Try calling `bram.Channel(5)`. You'll get CS1061: guardians inherit from `Hero`, not from `LeyMage`, so they don't have `Channel`.
                """),
            new WorkedExample(
                "A hero variable, a guardian object",
                """
                var tova = new Guardian { Name = "Tova", Level = 2 };
                tova.BuildRage(10);

                Hero hero = tova;
                Console.WriteLine(hero.Describe());
                Console.WriteLine($"Rage: {tova.Rage}");

                Announce(tova);
                Announce(new Hero { Name = "Pell" });

                static void Announce(Hero newcomer) => Console.WriteLine($"{newcomer.Name} joins the party.");

                class Hero
                {
                    public string Name { get; init; } = "Nobody";
                    public int Level { get; init; } = 1;

                    public string Describe() => $"{Name}, level {Level}";
                }

                class Guardian : Hero
                {
                    public int Rage { get; private set; }

                    public void BuildRage(int amount) => Rage += amount;
                }
                """,
                """
                This prints `Tova, level 2`, `Rage: 10`, `Tova joins the party.` and `Pell joins the party.`

                - `Hero hero = tova;` stores the same guardian in a `Hero` variable. No copy is made: `hero` and `tova` point at one object.
                - Through `hero` you can call `Describe`, because heroes have it. You couldn't write `hero.Rage`, because not every hero has rage.
                - `Announce` takes a `Hero`, so it accepts a guardian and a plain hero alike. Any class derived from `Hero` would work too.

                Try adding `Guardian back = hero;` at the end. You'll get CS0266: the compiler only knows `hero` is *some* hero, not that it's a guardian.
                """),
            new WorkedExample(
                "A chain of three classes",
                """
                var ilsa = new LeyMage { Name = "Ilsa", Level = 4 };
                ilsa.Cast(20);
                ilsa.Cast(30);
                Console.WriteLine(ilsa.Describe());
                Console.WriteLine($"Mana: {ilsa.Mana}, heat: {ilsa.Heat}");

                class Hero
                {
                    public string Name { get; init; } = "Nobody";
                    public int Level { get; init; } = 1;

                    public string Describe() => $"{Name}, level {Level}";
                }

                class Caster : Hero
                {
                    public int Mana { get; private set; } = 100;

                    protected void Spend(int cost) => Mana -= cost;
                }

                class LeyMage : Caster
                {
                    public int Heat { get; private set; }

                    public void Cast(int cost)
                    {
                        Spend(cost);
                        Heat += cost / 2;
                    }
                }
                """,
                """
                This prints `Ilsa, level 4` and `Mana: 50, heat: 25`.

                `LeyMage` derives from `Caster`, which derives from `Hero`. So a ley-mage has `Name`, `Level` and `Describe` from `Hero`, `Mana` and `Spend` from `Caster`, and `Heat` and `Cast` of its own.

                - `Spend` is protected, so `Cast` may call it, but the top-level code can't.
                - `Mana` has a private setter in `Caster`. `LeyMage` can't set it directly; it has to go through `Spend`, which keeps the rules in one place.
                - Two casts spend 20 and 30 mana (100 down to 50) and add 10 and 15 heat.

                Try adding a `Cleric : Caster` class with a `Heal` method that spends 40. It gets mana for free.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Wolf { Name = "Grey wolf" };
                Console.WriteLine(wolf.Name);
                Console.WriteLine(wolf.Pelts);

                class Monster
                {
                    public string Name { get; init; } = "Monster";
                }

                class Wolf : Monster
                {
                    public int Pelts { get; init; } = 2;
                }
                """,
                "What does this print?",
                ["Grey wolf, then 2", "Monster, then 2", "An error, because Wolf doesn't declare Name", "Grey wolf, then 0"],
                0,
                "Wolf inherits Name from Monster, so the initializer can set it. Pelts keeps its starting value of 2."),
            new PredictQuestion(
                """
                Monster monster = new Wolf { Name = "Grey wolf" };
                Console.WriteLine(monster.Pelts);

                class Monster
                {
                    public string Name { get; init; } = "Monster";
                }

                class Wolf : Monster
                {
                    public int Pelts { get; init; } = 2;
                }
                """,
                "What happens?",
                ["Error CS1061, because a Monster variable doesn't know about Pelts", "It prints 2", "It prints 0", "It crashes when it runs"],
                0,
                "The object is a wolf, but the compiler only uses the variable's type. Monster has no Pelts, so the code doesn't compile."),
            new PredictQuestion(
                """
                Wolf wolf = new Monster { Name = "Shade" };
                Console.WriteLine(wolf.Name);

                class Monster
                {
                    public string Name { get; init; } = "Monster";
                }

                class Wolf : Monster
                {
                    public int Pelts { get; init; } = 2;
                }
                """,
                "What happens?",
                ["Error CS0266, because a monster isn't necessarily a wolf", "It prints Shade", "It prints Monster", "It crashes when it runs, because the object isn't a wolf"],
                0,
                "Every wolf is a monster, but not every monster is a wolf. A base object can't go into a derived variable, so the compiler stops it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Write the colon",
                Prompt = "`Ranger` is meant to build on `Hero`, but the compiler can't find `Name`, `Level` or `Describe` on a ranger. Make `Ranger` derive from `Hero`. The program should print `Wren, level 5` and then `Focus: 40`.",
                StarterCode = """
                    var wren = new Ranger { Name = "Wren", Level = 5 };
                    Console.WriteLine(wren.Describe());
                    Console.WriteLine($"Focus: {wren.Focus}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Level { get; init; } = 1;

                        public string Describe() => $"{Name}, level {Level}";
                    }

                    class Ranger
                    {
                        public int Focus { get; init; } = 40;
                    }
                    """,
                ExpectedOutput = "Wren, level 5\nFocus: 40",
                MustContain = ["class Ranger : Hero"],
                Hint = "A colon after the class name, followed by the class to build on.",
                Solution = """
                    var wren = new Ranger { Name = "Wren", Level = 5 };
                    Console.WriteLine(wren.Describe());
                    Console.WriteLine($"Focus: {wren.Focus}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Level { get; init; } = 1;

                        public string Describe() => $"{Name}, level {Level}";
                    }

                    class Ranger : Hero
                    {
                        public int Focus { get; init; } = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Pull the shared part up",
                Prompt = "`Guardian` and `Cleric` carry identical copies of `Name` and `Describe`. Move them into a new base class called `Hero`, and make both classes derive from it, leaving each with empty braces. The output stays `Bram the hero` and `Sefa the hero`.",
                StarterCode = """
                    var bram = new Guardian { Name = "Bram" };
                    var sefa = new Cleric { Name = "Sefa" };
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(sefa.Describe());

                    class Guardian
                    {
                        public string Name { get; init; } = "Nobody";

                        public string Describe() => $"{Name} the hero";
                    }

                    class Cleric
                    {
                        public string Name { get; init; } = "Nobody";

                        public string Describe() => $"{Name} the hero";
                    }
                    """,
                ExpectedOutput = "Bram the hero\nSefa the hero",
                MustContain = ["class Hero", "class Guardian : Hero", "class Cleric : Hero"],
                Hint = "Cut the two members out of Guardian, paste them into a new class Hero, delete the copy in Cleric, then add : Hero to both.",
                Solution = """
                    var bram = new Guardian { Name = "Bram" };
                    var sefa = new Cleric { Name = "Sefa" };
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(sefa.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                    }

                    class Cleric : Hero
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Write a derived class",
                Prompt = "Write a class `Potion` that derives from `Item` and adds an `int` property `Heals` with `get; init;`. The program should print `Red potion (2 gold)` and then `Heals 30`.",
                StarterCode = """
                    var potion = new Potion { Name = "Red potion", Price = 2, Heals = 30 };
                    Console.WriteLine(potion.Label());
                    Console.WriteLine($"Heals {potion.Heals}");

                    class Item
                    {
                        public string Name { get; init; } = "Thing";
                        public int Price { get; init; }

                        public string Label() => $"{Name} ({Price} gold)";
                    }

                    // Write the Potion class here.
                    """,
                ExpectedOutput = "Red potion (2 gold)\nHeals 30",
                MustContain = ["class Potion : Item"],
                Hint = "class Potion : Item, then braces holding one auto-property. Name, Price and Label come from Item.",
                Solution = """
                    var potion = new Potion { Name = "Red potion", Price = 2, Heals = 30 };
                    Console.WriteLine(potion.Label());
                    Console.WriteLine($"Heals {potion.Heals}");

                    class Item
                    {
                        public string Name { get; init; } = "Thing";
                        public int Price { get; init; }

                        public string Label() => $"{Name} ({Price} gold)";
                    }

                    class Potion : Item
                    {
                        public int Heals { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Any hero will do",
                Prompt = "`Announce` only accepts a `Guardian`, so passing the ley-mage fails with **CS1503**. Change its parameter to `Hero newcomer`, so it accepts every kind of hero. The program should print `Bram joins the party.` and then `Ilsa joins the party.`",
                StarterCode = """
                    var bram = new Guardian { Name = "Bram" };
                    var ilsa = new LeyMage { Name = "Ilsa" };
                    Announce(bram);
                    Announce(ilsa);

                    static void Announce(Guardian newcomer) => Console.WriteLine($"{newcomer.Name} joins the party.");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Guardian : Hero
                    {
                    }

                    class LeyMage : Hero
                    {
                    }
                    """,
                ExpectedOutput = "Bram joins the party.\nIlsa joins the party.",
                MustContain = ["Announce(Hero newcomer)"],
                Hint = "A Hero parameter accepts any object whose class derives from Hero. Announce only uses Name, which every hero has.",
                Solution = """
                    var bram = new Guardian { Name = "Bram" };
                    var ilsa = new LeyMage { Name = "Ilsa" };
                    Announce(bram);
                    Announce(ilsa);

                    static void Announce(Hero newcomer) => Console.WriteLine($"{newcomer.Name} joins the party.");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Guardian : Hero
                    {
                    }

                    class LeyMage : Hero
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A class in the middle",
                Prompt = "`Cleric` and `LeyMage` both copy the mana code. Add a class `Caster` that derives from `Hero` and holds `Mana` and `Spend`. Then make `Cleric` and `LeyMage` derive from `Caster`, keeping only their own spell methods. The program should still print `Sefa: 60 mana` and `Ilsa: 50 mana`.",
                StarterCode = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Heal();
                    Console.WriteLine($"{sefa.Name}: {sefa.Mana} mana");

                    var ilsa = new LeyMage { Name = "Ilsa" };
                    ilsa.Fireball();
                    ilsa.Fireball();
                    Console.WriteLine($"{ilsa.Name}: {ilsa.Mana} mana");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Cleric : Hero
                    {
                        public int Mana { get; private set; } = 100;

                        public void Spend(int cost) => Mana -= cost;

                        public void Heal() => Spend(40);
                    }

                    class LeyMage : Hero
                    {
                        public int Mana { get; private set; } = 100;

                        public void Spend(int cost) => Mana -= cost;

                        public void Fireball() => Spend(25);
                    }
                    """,
                ExpectedOutput = "Sefa: 60 mana\nIlsa: 50 mana",
                MustContain = ["class Caster : Hero", "class Cleric : Caster", "class LeyMage : Caster"],
                Hint = "Caster sits between Hero and the two spellcasters. Once Mana and Spend live in Caster, delete the copies. Spend can become protected, since only the family calls it.",
                Solution = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Heal();
                    Console.WriteLine($"{sefa.Name}: {sefa.Mana} mana");

                    var ilsa = new LeyMage { Name = "Ilsa" };
                    ilsa.Fireball();
                    ilsa.Fireball();
                    Console.WriteLine($"{ilsa.Name}: {ilsa.Mana} mana");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Caster : Hero
                    {
                        public int Mana { get; private set; } = 100;

                        protected void Spend(int cost) => Mana -= cost;
                    }

                    class Cleric : Caster
                    {
                        public void Heal() => Spend(40);
                    }

                    class LeyMage : Caster
                    {
                        public void Fireball() => Spend(25);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Point the right way",
                Prompt = "Line 2 is **CS0266**: a plain hero can't go into a `Guardian` variable. Create the object as a `Guardian` instead, then store it in the `Hero` variable with `Hero hero = guardian;`. The program should print `Bram has 25 rage`.",
                StarterCode = """
                    Hero hero = new Hero { Name = "Bram" };
                    Guardian guardian = hero;
                    guardian.BuildRage(25);
                    Console.WriteLine($"{hero.Name} has {guardian.Rage} rage");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; private set; }

                        public void BuildRage(int amount) => Rage += amount;
                    }
                    """,
                ExpectedOutput = "Bram has 25 rage",
                MustContain = ["Hero hero = guardian;"],
                Hint = "Swap the first two lines around: make the guardian with new first, then copy it into the Hero variable. Derived to base is always allowed.",
                Solution = """
                    var guardian = new Guardian { Name = "Bram" };
                    Hero hero = guardian;
                    guardian.BuildRage(25);
                    Console.WriteLine($"{hero.Name} has {guardian.Rage} rage");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; private set; }

                        public void BuildRage(int amount) => Rage += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Roll call",
                Prompt = "Replace the three `WriteLine` lines with a `Hero[]` array called `party` holding all three heroes, and a `foreach` loop that prints each hero's `Describe()`. The output stays the same.",
                StarterCode = """
                    var bram = new Guardian { Name = "Bram", Level = 3 };
                    var ilsa = new LeyMage { Name = "Ilsa", Level = 4 };
                    var wren = new Ranger { Name = "Wren", Level = 5 };

                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(ilsa.Describe());
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Level { get; init; } = 1;

                        public string Describe() => $"{Name}, level {Level}";
                    }

                    class Guardian : Hero
                    {
                    }

                    class LeyMage : Hero
                    {
                    }

                    class Ranger : Hero
                    {
                    }
                    """,
                ExpectedOutput = "Bram, level 3\nIlsa, level 4\nWren, level 5",
                MustContain = ["Hero[]", "foreach"],
                MustNotContain = ["bram.Describe()"],
                Hint = "Hero[] party = [bram, ilsa, wren]; is allowed, because each of them is a hero. Then loop over party.",
                Solution = """
                    var bram = new Guardian { Name = "Bram", Level = 3 };
                    var ilsa = new LeyMage { Name = "Ilsa", Level = 4 };
                    var wren = new Ranger { Name = "Wren", Level = 5 };

                    Hero[] party = [bram, ilsa, wren];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Level { get; init; } = 1;

                        public string Describe() => $"{Name}, level {Level}";
                    }

                    class Guardian : Hero
                    {
                    }

                    class LeyMage : Hero
                    {
                    }

                    class Ranger : Hero
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An item family",
                Prompt = """
                    Write three classes so this program runs, without changing the top-level code:

                    - `Item` has `string Name` and `int Value`, both with `get; init;`, and a method `Label()` that returns text like `Iron sword (12 gold)`.
                    - `Weapon` derives from `Item` and adds `int Damage`.
                    - `Armour` derives from `Item` and adds `int Defence`.

                    The program should print `Iron sword (12 gold)`, `Damage: 7`, `Leather coat (9 gold)`, `Defence: 4` and `Total value: 21 gold`.
                    """,
                StarterCode = """
                    var sword = new Weapon { Name = "Iron sword", Value = 12, Damage = 7 };
                    var coat = new Armour { Name = "Leather coat", Value = 9, Defence = 4 };
                    Console.WriteLine(sword.Label());
                    Console.WriteLine($"Damage: {sword.Damage}");
                    Console.WriteLine(coat.Label());
                    Console.WriteLine($"Defence: {coat.Defence}");
                    Console.WriteLine($"Total value: {TotalValue(sword, coat)} gold");

                    static int TotalValue(Item first, Item second) => first.Value + second.Value;

                    // Write Item, Weapon and Armour here.
                    """,
                ExpectedOutput = "Iron sword (12 gold)\nDamage: 7\nLeather coat (9 gold)\nDefence: 4\nTotal value: 21 gold",
                MustContain = ["class Weapon : Item", "class Armour : Item"],
                Hint = "Start with Item, since the other two build on it. TotalValue takes two Items, so it accepts a weapon and a piece of armour.",
                Solution = """
                    var sword = new Weapon { Name = "Iron sword", Value = 12, Damage = 7 };
                    var coat = new Armour { Name = "Leather coat", Value = 9, Defence = 4 };
                    Console.WriteLine(sword.Label());
                    Console.WriteLine($"Damage: {sword.Damage}");
                    Console.WriteLine(coat.Label());
                    Console.WriteLine($"Defence: {coat.Defence}");
                    Console.WriteLine($"Total value: {TotalValue(sword, coat)} gold");

                    static int TotalValue(Item first, Item second) => first.Value + second.Value;

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Value { get; init; }

                        public string Label() => $"{Name} ({Value} gold)";
                    }

                    class Weapon : Item
                    {
                        public int Damage { get; init; }
                    }

                    class Armour : Item
                    {
                        public int Defence { get; init; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.1.d1",
                Prompt = "This should print `Wren` and then `Focus: 40`. The compiler says **CS1061**: 'Hero' does not contain a definition for 'Focus'.",
                BrokenCode = """
                    Hero wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(wren.Name);
                    Console.WriteLine($"Focus: {wren.Focus}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Ranger : Hero
                    {
                        public int Focus { get; init; } = 40;
                    }
                    """,
                ExpectedOutput = "Wren\nFocus: 40",
                Hint = "The object is a ranger, but the variable is declared as a Hero. Which members does a Hero variable let you use?",
                Solution = """
                    var wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(wren.Name);
                    Console.WriteLine($"Focus: {wren.Focus}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                    }

                    class Ranger : Hero
                    {
                        public int Focus { get; init; } = 40;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.1.d2",
                Prompt = "This should print `Pell picks a lock: 15 gold`. The compiler says **CS0122**: 'Hero._gold' is inaccessible due to its protection level.",
                BrokenCode = """
                    var pell = new Shade { Name = "Pell" };
                    pell.PickLock();
                    Console.WriteLine($"{pell.Name} picks a lock: {pell.Gold} gold");

                    class Hero
                    {
                        private int _gold = 5;

                        public string Name { get; init; } = "Nobody";
                        public int Gold => _gold;
                    }

                    class Shade : Hero
                    {
                        public void PickLock() => _gold += 10;
                    }
                    """,
                ExpectedOutput = "Pell picks a lock: 15 gold",
                Hint = "Every shade contains _gold, but only Hero's own code can name a private member. Let Hero offer the family a protected way to add gold.",
                Solution = """
                    var pell = new Shade { Name = "Pell" };
                    pell.PickLock();
                    Console.WriteLine($"{pell.Name} picks a lock: {pell.Gold} gold");

                    class Hero
                    {
                        private int _gold = 5;

                        public string Name { get; init; } = "Nobody";
                        public int Gold => _gold;

                        protected void Earn(int amount) => _gold += amount;
                    }

                    class Shade : Hero
                    {
                        public void PickLock() => Earn(10);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `class Wolf : Monster` mean?",
                null,
                ["Wolf derives from Monster, so it inherits Monster's members", "Monster derives from Wolf", "Wolf has a field that holds a Monster", "Wolf and Monster become the same class"],
                0,
                "The class before the colon is the derived class; the one after it is the base class."),
            new QuizQuestion(
                "How many base classes can one class have?",
                null,
                ["Exactly one", "As many as it likes", "Up to two", "None, unless you write one"],
                0,
                "C# allows a single base class. If you don't write one, the base class is object (lesson 2.6.9)."),
            new QuizQuestion(
                "Wolf declares Pelts; Monster doesn't. What happens?",
                "Monster monster = new Wolf();\nConsole.WriteLine(monster.Pelts);",
                ["Error CS1061, because the variable's type is Monster", "It prints the wolf's pelts", "It prints 0", "It crashes when it runs"],
                0,
                "The compiler decides which members you can use from the variable's type, not from the object inside it."),
            new QuizQuestion(
                "Which of these passes the is-a test?",
                null,
                ["class Cleric : Hero", "class Backpack : Hero", "class Hero : Sword", "class Gold : Wolf"],
                0,
                "A cleric is a hero. A backpack isn't a hero, a hero isn't a sword and gold isn't a wolf, even if they share a member or two."),
            new QuizQuestion(
                "Does a Shade object contain the private fields declared in its base class Hero?",
                null,
                ["Yes, but only Hero's own code can name them", "No, private members aren't inherited", "Yes, and Shade's code can use them freely", "Only if Shade declares them again"],
                0,
                "The object holds every field from the whole chain. Access modifiers only decide which code may use each one by name."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.1.c1", "What does class Ranger : Hero mean?", "Ranger derives from Hero: it inherits all of Hero's members and can add its own. Hero is the base class, Ranger the derived class."),
            new RecapCard("2.6.1.c2", "What is the is-a test?", "Inheritance only fits when every derived object really is a base object, like a wolf is a monster. If the sentence sounds wrong, don't inherit."),
            new RecapCard("2.6.1.c3", "Which way can you assign between base and derived variables?", "Derived into base is fine: Hero hero = ranger; Base into derived is CS0266, because not every hero is a ranger."),
            new RecapCard("2.6.1.c4", "Through a Hero variable holding a ranger, which members can you use?", "Only Hero's. The variable's type decides what you can call (CS1061 otherwise), even though the object is still a ranger."),
        ],
    };

    private static LessonContent TheBaseKeyword() => new()
    {
        LessonId = "2.6.2",
        Concept = """
            The **`base`** keyword lets code in a derived class reach the base class's version of a member. You'll use it most when a derived class wants to *extend* what the base class does, rather than throw it away.

            **A first look at override.** To use `base` well, you need one idea from lesson 2.6.4. A base class can mark a method **`virtual`**, meaning "derived classes may supply their own version". A derived class then writes the same method with **`override`**:

            ```
            class Hero
            {
                public string Name { get; init; } = "Nobody";

                public virtual string Describe() => $"{Name} the hero";
            }

            class Guardian : Hero
            {
                public int Rage { get; private set; }

                public override string Describe() => base.Describe() + $", rage {Rage}";
            }
            ```

            Now a guardian has its own `Describe`. Lesson 2.6.4 explains exactly how `virtual` and `override` work. For this lesson, those two words are enough.

            **Extend, don't copy.** Inside `Guardian.Describe`, the guardian still wants the hero's description, with rage added on the end. `base.Describe()` calls `Hero`'s version, and the guardian adds to it. If `Hero` later shows the level too, guardians pick that up for free. Copying the hero's code into the guardian would leave two copies to keep in step.

            **An everyday picture.** A new cook takes over an inn's kitchen. On her menu she writes "the house stew, with extra pepper". She doesn't rewrite the recipe; she points at it and says what's different. `base.` is that pointing.

            **Why not just call `Describe()`?** Inside the override, `Describe()` on its own means the guardian's version: the very method you're in. It would call itself forever, and the program would crash with a stack overflow (lesson 1.14.4). `base.` means "the version from the class I derive from".

            **Where `base` works.** You can use `base.` with methods and properties, in any instance member of a derived class:

            - `base.Describe()` calls the base class's method.
            - `base.MaxHealth` reads the base class's version of a property.
            - You can call the base version first, last or in the middle, depending on whether you're adding after it, adding before it, or wrapping it.

            There's a second use, `: base(...)`, which calls a base class's constructor. That's the whole of the next lesson.

            **The rules.**

            - `base` only works in instance members. A static method belongs to no object, so there's no base to reach (**CS1511**).
            - `base` means the class you derive from. You can't skip a level: `base.base.Describe()` isn't valid C#.
            - If the class you derive from didn't write its own version, `base.Describe()` finds the nearest one further up the chain.
            - `base` isn't a value on its own. You can't store it in a variable or pass it to a method.

            **The errors to know:**

            - **CS1511**: Keyword 'base' is not available in a static method.
            - **CS0117**: 'Hero' does not contain a definition for 'Shout'. The base class has no member with that name.
            """,
        UnderTheHood = """
            **A fixed call instead of a looked-up one.** When you call a virtual method the ordinary way, the runtime checks the object's real type to pick the version (lesson 2.6.4 shows how). `base.Describe()` switches that off. The compiler emits a direct call to one exact method, `Hero.Describe`, and the runtime runs it with the same `this`. In the compiled IL, that's the difference between the `callvirt` and `call` instructions.

            **Same object, different code.** `base` doesn't refer to a separate hero hidden inside the guardian. There's only one object (lesson 2.6.1). `base.Describe()` runs `Hero`'s code on *this* guardian, so when `Hero.Describe` reads `Name`, it reads the guardian's name.

            **Which version is "base"?** The compiler starts looking in the class you derive from and walks up. Suppose `Paladin : Knight` and `Knight : Hero`, and only `Hero` writes `Describe`. Inside `Paladin`, `base.Describe()` calls `Hero.Describe`, because that's the version `Knight` has. The choice is made at compile time and baked into the call.

            **Why no `base.base`?** Skipping a level would let a class reach around its parent and undo whatever the parent decided to change. C# doesn't allow it: each class only talks to the one directly above it.
            """,
        Examples =
        [
            new WorkedExample(
                "Adding to the base description",
                """
                var bram = new Guardian { Name = "Bram" };
                bram.TakeHit(20);
                Console.WriteLine(bram.Describe());

                var pell = new Hero { Name = "Pell" };
                Console.WriteLine(pell.Describe());

                class Hero
                {
                    public string Name { get; init; } = "Nobody";

                    public virtual string Describe() => $"{Name} the hero";
                }

                class Guardian : Hero
                {
                    public int Rage { get; private set; }

                    public void TakeHit(int damage) => Rage += damage / 2;

                    public override string Describe() => base.Describe() + $" (rage {Rage})";
                }
                """,
                """
                This prints `Bram the hero (rage 10)` and then `Pell the hero`.

                - `Hero.Describe` is `virtual`, so derived classes may replace it.
                - `Guardian.Describe` is an `override`. It calls `base.Describe()`, which runs `Hero`'s version on Bram and gives `Bram the hero`. Then it adds the rage.
                - Pell is a plain hero, so `pell.Describe()` runs `Hero`'s version directly.

                Try changing `Hero.Describe` to return `$"{Name} the brave"`. Both lines change, because the guardian builds on the hero's text instead of copying it.
                """),
            new WorkedExample(
                "Base first, or base last",
                """
                var sefa = new Cleric { Name = "Sefa" };
                var pell = new Shade { Name = "Pell" };
                sefa.Rest();
                pell.Rest();

                class Hero
                {
                    public string Name { get; init; } = "Nobody";

                    public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                }

                class Cleric : Hero
                {
                    public override void Rest()
                    {
                        base.Rest();
                        Console.WriteLine($"{Name} prays until dawn.");
                    }
                }

                class Shade : Hero
                {
                    public override void Rest()
                    {
                        Console.WriteLine($"{Name} checks the shadows first.");
                        base.Rest();
                    }
                }
                """,
                """
                This prints four lines:

                ```
                Sefa rests by the fire.
                Sefa prays until dawn.
                Pell checks the shadows first.
                Pell rests by the fire.
                ```

                Both classes keep the hero's rest and add something. Where the `base.Rest()` call goes decides the order:

                - The cleric calls `base.Rest()` first, then adds her prayer *after* it.
                - The shade does his own thing first, then calls `base.Rest()`, adding *before* it.

                Try putting `base.Rest();` both before and after the shade's line. Pell rests twice, because `base.Rest()` is an ordinary call that runs every time you make it.
                """),
            new WorkedExample(
                "base with a property",
                """
                var ilsa = new Hero { Level = 2, Vigour = 3 };
                var bram = new Guardian { Level = 2, Vigour = 3 };
                Console.WriteLine($"Hero: {ilsa.MaxHealth}");
                Console.WriteLine($"Guardian: {bram.MaxHealth}");

                class Hero
                {
                    public int Level { get; init; } = 1;
                    public int Vigour { get; init; }

                    public virtual int MaxHealth => 80 + Level * 14 + Vigour * 10;
                }

                class Guardian : Hero
                {
                    public override int MaxHealth => base.MaxHealth + 30;
                }
                """,
                """
                This prints `Hero: 138` and `Guardian: 168`.

                Properties can be `virtual` and `override` too. A hero's maximum health is 80, plus 14 per level, plus 10 per point of Vigour: 80 + 28 + 30 = 138. A guardian is tougher, so its property takes the hero's figure with `base.MaxHealth` and adds 30.

                If the health formula changes in `Hero`, the guardian's health follows it automatically. Try changing 80 to 100 and watch both numbers move.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wren = new Ranger { Name = "Wren" };
                Console.WriteLine(wren.Describe());

                class Hero
                {
                    public string Name { get; init; } = "Nobody";

                    public virtual string Describe() => $"{Name} the hero";
                }

                class Ranger : Hero
                {
                    public override string Describe() => "Archer: " + base.Describe();
                }
                """,
                "What does this print?",
                ["Archer: Wren the hero", "Wren the hero", "Archer: ", "Archer: Nobody the hero"],
                0,
                "base.Describe() runs Hero's version on Wren herself, so it reads her name. The ranger puts its own text in front."),
            new PredictQuestion(
                """
                Console.WriteLine(Ranger.Motto());

                class Hero
                {
                    public virtual string Describe() => "A hero";
                }

                class Ranger : Hero
                {
                    public static string Motto() => base.Describe() + "!";
                }
                """,
                "What happens?",
                ["Error CS1511, because a static method has no object and so no base", "It prints A hero!", "Error CS0117, because Hero has no Describe", "It prints just !"],
                0,
                "base means this object, seen as its base class. A static method has no object, so there's nothing to reach."),
            new PredictQuestion(
                """
                var tova = new Paladin { Name = "Tova" };
                Console.WriteLine(tova.Describe());

                class Hero
                {
                    public string Name { get; init; } = "Nobody";

                    public virtual string Describe() => $"{Name} the hero";
                }

                class Knight : Hero
                {
                }

                class Paladin : Knight
                {
                    public override string Describe() => base.Describe() + ", sworn to the dawn";
                }
                """,
                "What does this print?",
                ["Tova the hero, sworn to the dawn", "An error, because Knight doesn't write Describe", "Tova, sworn to the dawn", "The program crashes with a stack overflow"],
                0,
                "Knight inherits Describe from Hero without changing it, so base.Describe() inside Paladin finds Hero's version."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Call the base version",
                Prompt = "The guardian's `Describe` forgets the hero part and prints only `rage 30`. Use `base.Describe()` so it prints `Bram the hero, rage 30`.",
                StarterCode = """
                    var bram = new Guardian { Name = "Bram" };
                    bram.BuildRage(30);
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; private set; }

                        public void BuildRage(int amount) => Rage += amount;

                        public override string Describe() => $"rage {Rage}";
                    }
                    """,
                ExpectedOutput = "Bram the hero, rage 30",
                MustContain = ["base.Describe()"],
                Hint = "Put base.Describe() at the start of the text, followed by a comma and the rage. It works inside an interpolation hole too.",
                Solution = """
                    var bram = new Guardian { Name = "Bram" };
                    bram.BuildRage(30);
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; private set; }

                        public void BuildRage(int amount) => Rage += amount;

                        public override string Describe() => $"{base.Describe()}, rage {Rage}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Rest, then pray",
                Prompt = "A cleric should rest like any hero, then pray. Her `Rest` only prays. Call the base version first, so the program prints `Sefa rests by the fire.` and then `Sefa prays until dawn.`",
                StarterCode = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Cleric : Hero
                    {
                        public override void Rest()
                        {
                            Console.WriteLine($"{Name} prays until dawn.");
                        }
                    }
                    """,
                ExpectedOutput = "Sefa rests by the fire.\nSefa prays until dawn.",
                MustContain = ["base.Rest();"],
                Hint = "One new line, as the first statement in the cleric's Rest.",
                Solution = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Cleric : Hero
                    {
                        public override void Rest()
                        {
                            base.Rest();
                            Console.WriteLine($"{Name} prays until dawn.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Thirty more than a hero",
                Prompt = "Guardians should have 30 more health than other heroes, but the override returns just `30`. Use `base.MaxHealth` so the program prints `Hero: 138` and then `Guardian: 168`.",
                StarterCode = """
                    var ilsa = new Hero { Level = 2, Vigour = 3 };
                    var bram = new Guardian { Level = 2, Vigour = 3 };
                    Console.WriteLine($"Hero: {ilsa.MaxHealth}");
                    Console.WriteLine($"Guardian: {bram.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; init; } = 1;
                        public int Vigour { get; init; }

                        public virtual int MaxHealth => 80 + Level * 14 + Vigour * 10;
                    }

                    class Guardian : Hero
                    {
                        public override int MaxHealth => 30;
                    }
                    """,
                ExpectedOutput = "Hero: 138\nGuardian: 168",
                MustContain = ["base.MaxHealth"],
                MustNotContain = ["168"],
                Hint = "base.MaxHealth is the hero's figure for this guardian. Add 30 to it.",
                Solution = """
                    var ilsa = new Hero { Level = 2, Vigour = 3 };
                    var bram = new Guardian { Level = 2, Vigour = 3 };
                    Console.WriteLine($"Hero: {ilsa.MaxHealth}");
                    Console.WriteLine($"Guardian: {bram.MaxHealth}");

                    class Hero
                    {
                        public int Level { get; init; } = 1;
                        public int Vigour { get; init; }

                        public virtual int MaxHealth => 80 + Level * 14 + Vigour * 10;
                    }

                    class Guardian : Hero
                    {
                        public override int MaxHealth => base.MaxHealth + 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "No base in a static method",
                Prompt = "The compiler says **CS1511**: Keyword 'base' is not available in a static method. Make `Introduce` an instance method with no parameters, and call it as `wren.Introduce()`. The program should print `Wren the hero, with a bow`.",
                StarterCode = """
                    var wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(Ranger.Introduce(wren));

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Ranger : Hero
                    {
                        public static string Introduce(Ranger ranger) => base.Describe() + ", with a bow";
                    }
                    """,
                ExpectedOutput = "Wren the hero, with a bow",
                MustContain = ["wren.Introduce()"],
                MustNotContain = ["static string Introduce"],
                Hint = "Remove static and the parameter. An instance method runs on one ranger, so base has an object to work with.",
                Solution = """
                    var wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(wren.Introduce());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Ranger : Hero
                    {
                        public string Introduce() => base.Describe() + ", with a bow";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Wrap the base",
                Prompt = "A shade checks the shadows before resting and sleeps lightly after it. His `Rest` has both lines but skips the rest itself. Call the base version in the middle, so the program prints `Pell checks the shadows first.`, `Pell rests by the fire.` and `Pell sleeps with one eye open.`",
                StarterCode = """
                    var pell = new Shade { Name = "Pell" };
                    pell.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Shade : Hero
                    {
                        public override void Rest()
                        {
                            Console.WriteLine($"{Name} checks the shadows first.");
                            Console.WriteLine($"{Name} sleeps with one eye open.");
                        }
                    }
                    """,
                ExpectedOutput = "Pell checks the shadows first.\nPell rests by the fire.\nPell sleeps with one eye open.",
                MustContain = ["base.Rest();"],
                Hint = "base.Rest() is an ordinary call, so it can go between the two lines that are already there.",
                Solution = """
                    var pell = new Shade { Name = "Pell" };
                    pell.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Shade : Hero
                    {
                        public override void Rest()
                        {
                            Console.WriteLine($"{Name} checks the shadows first.");
                            base.Rest();
                            Console.WriteLine($"{Name} sleeps with one eye open.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One more layer",
                Prompt = "`Knight` adds `, sworn knight` to the hero's description. Give `Paladin` its own override of `Describe` that adds `, oath of dawn` to the knight's, using `base`. The program should print `Tova the hero, sworn knight, oath of dawn`.",
                StarterCode = """
                    var tova = new Paladin { Name = "Tova" };
                    Console.WriteLine(tova.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Knight : Hero
                    {
                        public override string Describe() => base.Describe() + ", sworn knight";
                    }

                    class Paladin : Knight
                    {
                    }
                    """,
                ExpectedOutput = "Tova the hero, sworn knight, oath of dawn",
                MustContain = ["class Paladin : Knight"],
                MustNotContain = ["the hero, sworn knight"],
                Hint = "Inside Paladin, base means Knight. Knight's version already includes the hero's text.",
                Solution = """
                    var tova = new Paladin { Name = "Tova" };
                    Console.WriteLine(tova.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Knight : Hero
                    {
                        public override string Describe() => base.Describe() + ", sworn knight";
                    }

                    class Paladin : Knight
                    {
                        public override string Describe() => base.Describe() + ", oath of dawn";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Armour turns the blow",
                Prompt = "A guardian's armour turns 6 of every blow. `Health` has a private setter in `Hero`, so the guardian can't change it directly. Write the override so it prints `Bram's armour turns 6 of the blow.` and then passes the reduced damage (never below 0) to the base version. The program should then print `Ilsa: 80` and `Bram: 86`.",
                StarterCode = """
                    var ilsa = new Hero { Name = "Ilsa" };
                    var bram = new Guardian { Name = "Bram" };
                    ilsa.TakeDamage(20);
                    bram.TakeDamage(20);
                    Console.WriteLine($"{ilsa.Name}: {ilsa.Health}");
                    Console.WriteLine($"{bram.Name}: {bram.Health}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Health { get; private set; } = 100;

                        public virtual void TakeDamage(int amount) => Health -= amount;
                    }

                    class Guardian : Hero
                    {
                        private const int Armour = 6;

                        public override void TakeDamage(int amount)
                        {
                            // Print the armour line, then let the base version take the rest.
                        }
                    }
                    """,
                ExpectedOutput = "Bram's armour turns 6 of the blow.\nIlsa: 80\nBram: 86",
                MustContain = ["base.TakeDamage("],
                Hint = "Use the Armour constant in the message. Math.Max(0, amount - Armour) is the damage that gets through.",
                Solution = """
                    var ilsa = new Hero { Name = "Ilsa" };
                    var bram = new Guardian { Name = "Bram" };
                    ilsa.TakeDamage(20);
                    bram.TakeDamage(20);
                    Console.WriteLine($"{ilsa.Name}: {ilsa.Health}");
                    Console.WriteLine($"{bram.Name}: {bram.Health}");

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Health { get; private set; } = 100;

                        public virtual void TakeDamage(int amount) => Health -= amount;
                    }

                    class Guardian : Hero
                    {
                        private const int Armour = 6;

                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s armour turns {Armour} of the blow.");
                            base.TakeDamage(Math.Max(0, amount - Armour));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Build on everything",
                Prompt = """
                    `Hero` is finished. Fill in the two derived classes, using `base` every time:

                    - A `Guardian` has 25 more `MaxHealth` than a hero, and its `Describe` adds `, shield raised` to the hero's.
                    - A `Cleric` rests like a hero, then prints `Sefa prays: devotion restored.` (with her own name).

                    The program should print `Bram: 145 health, shield raised`, `Sefa: 120 health`, `Sefa rests and recovers 120 health.` and `Sefa prays: devotion restored.`
                    """,
                StarterCode = """
                    var bram = new Guardian { Name = "Bram", Vigour = 2 };
                    var sefa = new Cleric { Name = "Sefa", Vigour = 2 };
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(sefa.Describe());
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Vigour { get; init; }

                        public virtual int MaxHealth => 100 + Vigour * 10;

                        public virtual string Describe() => $"{Name}: {MaxHealth} health";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests and recovers {MaxHealth} health.");
                    }

                    class Guardian : Hero
                    {
                    }

                    class Cleric : Hero
                    {
                    }
                    """,
                ExpectedOutput = "Bram: 145 health, shield raised\nSefa: 120 health\nSefa rests and recovers 120 health.\nSefa prays: devotion restored.",
                MustContain = ["base.MaxHealth", "base.Describe()", "base.Rest()"],
                MustNotContain = ["145"],
                Hint = "Guardian needs two overrides and Cleric one. Notice that Hero's Describe reads MaxHealth, so once the guardian overrides MaxHealth, base.Describe() already shows 145.",
                Solution = """
                    var bram = new Guardian { Name = "Bram", Vigour = 2 };
                    var sefa = new Cleric { Name = "Sefa", Vigour = 2 };
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(sefa.Describe());
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";
                        public int Vigour { get; init; }

                        public virtual int MaxHealth => 100 + Vigour * 10;

                        public virtual string Describe() => $"{Name}: {MaxHealth} health";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests and recovers {MaxHealth} health.");
                    }

                    class Guardian : Hero
                    {
                        public override int MaxHealth => base.MaxHealth + 25;

                        public override string Describe() => base.Describe() + ", shield raised";
                    }

                    class Cleric : Hero
                    {
                        public override void Rest()
                        {
                            base.Rest();
                            Console.WriteLine($"{Name} prays: devotion restored.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.2.d1",
                Prompt = "This should print `Archer: Wren the hero`. The compiler says **CS0117**: 'Hero' does not contain a definition for 'Description'.",
                BrokenCode = """
                    var wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Ranger : Hero
                    {
                        public override string Describe() => "Archer: " + base.Description();
                    }
                    """,
                ExpectedOutput = "Archer: Wren the hero",
                Hint = "base.Something only finds members the base class really has. Check the exact name of Hero's method.",
                Solution = """
                    var wren = new Ranger { Name = "Wren" };
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Ranger : Hero
                    {
                        public override string Describe() => "Archer: " + base.Describe();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.2.d2",
                Prompt = "This should print `Sefa rests by the fire.` and then `Sefa prays until dawn.`, but the two lines come out the wrong way round.",
                BrokenCode = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Cleric : Hero
                    {
                        public override void Rest()
                        {
                            Console.WriteLine($"{Name} prays until dawn.");
                            base.Rest();
                        }
                    }
                    """,
                ExpectedOutput = "Sefa rests by the fire.\nSefa prays until dawn.",
                Hint = "base.Rest() runs exactly where you call it. Where should it go to come first?",
                Solution = """
                    var sefa = new Cleric { Name = "Sefa" };
                    sefa.Rest();

                    class Hero
                    {
                        public string Name { get; init; } = "Nobody";

                        public virtual void Rest() => Console.WriteLine($"{Name} rests by the fire.");
                    }

                    class Cleric : Hero
                    {
                        public override void Rest()
                        {
                            base.Rest();
                            Console.WriteLine($"{Name} prays until dawn.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside Guardian's override of Describe, what does base.Describe() call?",
                null,
                ["Hero's version of Describe, on the same guardian", "Guardian's own Describe again", "Describe on a separate hero object inside the guardian", "The most derived version of Describe"],
                0,
                "base runs the base class's code on this same object. There's no hidden second object."),
            new QuizQuestion(
                "Why can't an override of Describe call plain Describe() to get the hero's text?",
                null,
                ["It would call itself forever and overflow the stack", "Describe isn't visible inside the class", "It's a compile error to call a method from itself", "It would return an empty string"],
                0,
                "Inside the override, Describe() means the override itself. Only base.Describe() reaches the version above."),
            new QuizQuestion(
                "Where can't you use base?",
                null,
                ["In a static method", "In an override", "In a property's getter", "In a method that isn't an override"],
                0,
                "base needs an object to work on. Static methods have none, so the compiler reports CS1511."),
            new QuizQuestion(
                "Only Hero writes Describe. What does base.Describe() inside Paladin call?",
                "class Hero { public virtual string Describe() => \"hero\"; }\nclass Knight : Hero { }\nclass Paladin : Knight\n{\n    public override string Describe() => base.Describe() + \"!\";\n}",
                ["Hero's Describe, because that's the version Knight has", "Nothing: it's an error because Knight has no Describe", "Paladin's own Describe", "Object's Describe"],
                0,
                "The compiler walks up from the class you derive from and finds the nearest version."),
            new QuizQuestion(
                "How do you call the version of Describe from two levels up, skipping your parent's?",
                null,
                ["You can't: C# only lets you reach the class directly above", "base.base.Describe()", "super.Describe()", "base(2).Describe()"],
                0,
                "Each class only talks to its direct base. That stops a class undoing what its parent decided."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.2.c1", "What does base.Describe() do?", "Calls the base class's version of Describe on the same object, skipping the derived class's own version."),
            new RecapCard("2.6.2.c2", "Why call base instead of copying the base code?", "So the derived class extends the base behaviour. When the base version changes, every derived class picks the change up."),
            new RecapCard("2.6.2.c3", "Where is base not allowed?", "In static members, which have no object (CS1511). And base.base isn't valid: you only reach the class directly above."),
            new RecapCard("2.6.2.c4", "What happens if an override calls itself instead of base?", "It calls itself forever, and the program crashes with a stack overflow."),
        ],
    };

    private static LessonContent ConstructorsInInheritance() => new()
    {
        LessonId = "2.6.3",
        Concept = """
            A derived object is built in layers: the base part first, then the derived part on top. Constructors are how each layer gets built, and this lesson shows how they work together.

            **Constructors are not inherited.** A `Guardian` gets `Hero`'s properties and methods, but not its constructors. That makes sense: a hero's constructor only knows how to set up the hero part. It knows nothing about rage.

            **Every derived constructor calls a base constructor first.** You choose which one with **`: base(...)`**, written after the parameter list:

            ```
            class Hero
            {
                public string Name { get; }

                public Hero(string name) => Name = name;
            }

            class Guardian : Hero
            {
                public int Rage { get; }

                public Guardian(string name, int rage) : base(name)
                {
                    Rage = rage;
                }
            }
            ```

            `new Guardian("Bram", 10)` runs `Hero`'s constructor with `"Bram"` first, so the name is set. Then the guardian's own body sets the rage.

            **An everyday picture.** A tower is built floor by floor. The builders of the second floor can't start until the ground floor stands, and they tell the ground-floor crew what they need: "stone, three rooms". `: base(...)` is that message, and the floors always go up from the bottom.

            **When you don't write `: base(...)`**, the compiler calls the base class's parameterless constructor for you, as if you'd written `: base()`. That's fine when one exists. When it doesn't, you must choose a base constructor yourself: if `Hero`'s only constructor needs a name, leaving out `: base(name)` gives **CS7036**. The same happens to a derived class with no constructor at all, because the compiler gives it an automatic one that calls `base()`.

            **What can go in the brackets?** The derived constructor's parameters, constants, maths, and calls to static methods: `: base(name, 30 + level * 5)`. You can't use the object being built, such as its properties or instance methods, because it isn't ready yet.

            **this or base, not both.** Lesson 2.3.3 showed `: this(...)`, which chains to another constructor in the same class. A constructor has one or the other. A chain of `this` calls always ends at a constructor that calls `base`, written or automatic.

            **Primary constructors** (lesson 2.3.4) pass arguments in the class header:

            ```
            class Wolf(string name) : Monster(name, 40)
            {
            }
            ```

            **protected constructors.** A base class can make its constructor `protected`. Then only derived classes can call it, through `: base(...)`, and outside code can't create a plain base object with `new`.

            **The errors to know:**

            - **CS7036**: There is no argument given that corresponds to the required parameter 'name' of 'Hero.Hero(string)'. The base needs arguments, but nothing passes them.
            - **CS0122**: the base constructor you're calling is private.
            """,
        UnderTheHood = """
            Lesson 2.3.1 showed that a compiled constructor runs three things in order: your field and property initializers, a call to the base constructor, and then your body. Inheritance stacks those layers. Here's what `new Guardian("Bram", 10)` really does:

            1. Allocate one object, big enough for every field in `Hero` and `Guardian`, with all fields zeroed.
            2. Run `Guardian`'s initializers.
            3. Call `Hero`'s constructor, which runs `Hero`'s initializers, calls `object`'s constructor, then runs `Hero`'s body.
            4. Run `Guardian`'s body.

            So constructor **bodies** run from the base down, while **initializers** run from the derived class up. That surprises people, but it's safe: initializers can't read the object (CS0236, lesson 2.2.6), so it doesn't matter that the base isn't ready when they run. Bodies can read anything, so the base body must finish first.

            The arguments to `: base(...)` are worked out just before step 3, before any constructor body has run. That's why the compiler won't let them touch the object's instance members: they would see half-built data.

            Calling a base constructor isn't optional. In C#, every class constructor except `object`'s runs another constructor before its body: one of its own class's, through `: this(...)`, or one of its base class's. When you write neither, the compiler inserts `base()`, which is exactly why a missing parameterless base constructor is a compile error rather than a crash.
            """,
        Examples =
        [
            new WorkedExample(
                "Passing values to the base constructor",
                """
                var bram = new Guardian("Bram", 4);
                Console.WriteLine(bram.Describe());

                class Hero
                {
                    public string Name { get; }
                    public int Level { get; }

                    public Hero(string name, int level)
                    {
                        Name = name;
                        Level = level;
                    }

                    public virtual string Describe() => $"{Name}, level {Level}";
                }

                class Guardian : Hero
                {
                    public int Rage { get; }

                    public Guardian(string name, int level) : base(name, level)
                    {
                        Rage = Level * 5;
                    }

                    public override string Describe() => base.Describe() + $", rage {Rage}";
                }
                """,
                """
                This prints `Bram, level 4, rage 20`.

                - `Hero` has only one constructor, and it needs a name and a level. So every derived constructor must pass them along.
                - `: base(name, level)` hands the guardian's two parameters straight to `Hero`'s constructor, which sets `Name` and `Level`.
                - Then the guardian's body runs. By now `Level` is already set, so the body can use it to work out the starting rage.

                Try deleting `: base(name, level)`. You'll get CS7036: without it, the compiler calls `base()`, and `Hero` has no constructor without parameters.
                """),
            new WorkedExample(
                "Who runs first?",
                """
                var tova = new Paladin("Tova");
                Console.WriteLine($"{tova.Name} is ready.");

                class Hero
                {
                    public string Name { get; }

                    public Hero(string name)
                    {
                        Name = name;
                        Console.WriteLine($"Hero part built for {name}");
                    }
                }

                class Knight : Hero
                {
                    public Knight(string name) : base(name)
                    {
                        Console.WriteLine("Knight part built");
                    }
                }

                class Paladin : Knight
                {
                    public Paladin(string name) : base(name)
                    {
                        Console.WriteLine("Paladin part built");
                    }
                }
                """,
                """
                This prints:

                ```
                Hero part built for Tova
                Knight part built
                Paladin part built
                Tova is ready.
                ```

                `new Paladin("Tova")` calls `Paladin`'s constructor, but its body waits. First `: base(name)` calls `Knight`'s constructor, whose body also waits while it calls `Hero`'s. So `Hero`'s body runs first, then `Knight`'s, then `Paladin`'s: from the bottom floor up.

                Try adding a fourth class, `Champion : Paladin`, and create one of those instead. Its line comes last.
                """),
            new WorkedExample(
                "Primary constructors pass values along too",
                """
                var wolf = new Wolf("Grey wolf");
                var bear = new Bear("Cave bear");
                Console.WriteLine(wolf.Describe());
                Console.WriteLine(bear.Describe());

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public string Describe() => $"{Name} ({Health} health)";
                }

                class Wolf(string name) : Monster(name, 40)
                {
                }

                class Bear(string name) : Monster(name, 110)
                {
                }
                """,
                """
                This prints `Grey wolf (40 health)` and `Cave bear (110 health)`.

                With primary constructors, the base call moves into the class header. `Wolf(string name) : Monster(name, 40)` means: a wolf takes a name, and builds its monster part with that name and 40 health.

                Every wolf starts at 40 health, so the caller only passes a name. The number lives in one place, the wolf's class, where it belongs.

                Try adding `class Skeleton(string name) : Monster(name, 30)` and printing one. One line of header is the whole class.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Wolf();
                Console.WriteLine(wolf.Name);

                class Monster
                {
                    public string Name { get; }

                    public Monster(string name) => Name = name;
                }

                class Wolf : Monster
                {
                }
                """,
                "What happens?",
                ["Error CS7036, because Wolf's automatic constructor calls base() and Monster needs a name", "It prints an empty line", "It prints Wolf", "It crashes, because Name is null"],
                0,
                "A class with no constructor gets one that calls the base class's parameterless constructor. Monster doesn't have one, so the code doesn't compile."),
            new PredictQuestion(
                """
                var pup = new Wolf(2);
                Console.WriteLine(pup.Health);

                class Monster
                {
                    public int Health { get; }

                    public Monster(int health) => Health = health;
                }

                class Wolf : Monster
                {
                    public Wolf(int level) : base(30 + level * 5)
                    {
                    }
                }
                """,
                "What does this print?",
                ["40", "30", "2", "An error, because base arguments can't contain maths"],
                0,
                "The base arguments can be any expression that doesn't use the object being built. 30 + 2 * 5 is 40."),
            new PredictQuestion(
                """
                var bram = new Guardian();

                class Hero
                {
                    public Hero() => Console.WriteLine("Hero constructor");
                }

                class Guardian : Hero
                {
                    private readonly int _rage = StartingRage();

                    public Guardian() => Console.WriteLine($"Guardian constructor, rage {_rage}");

                    private static int StartingRage()
                    {
                        Console.WriteLine("Guardian initializer");
                        return 10;
                    }
                }
                """,
                "In what order are the lines printed?",
                ["Guardian initializer, Hero constructor, Guardian constructor", "Hero constructor, Guardian initializer, Guardian constructor", "Guardian constructor, Hero constructor, Guardian initializer", "Hero constructor, Guardian constructor, Guardian initializer"],
                0,
                "Initializers run first, even before the base constructor. Then the bodies run from the base down."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Pass the name up",
                Prompt = "The compiler says **CS7036**: there's no argument for the required parameter `name` of `Hero.Hero(string)`. Make the guardian's constructor pass its name to `Hero`'s with `: base(name)`. The program should print `Bram the hero`.",
                StarterCode = """
                    var bram = new Guardian("Bram");
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name) => Name = name;

                        public string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public Guardian(string name)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Bram the hero",
                MustContain = [": base(name)"],
                Hint = "It goes after the closing bracket of the parameter list, before the opening brace.",
                Solution = """
                    var bram = new Guardian("Bram");
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name) => Name = name;

                        public string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public Guardian(string name) : base(name)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Every skeleton has 30 health",
                Prompt = "Give `Skeleton` a constructor that takes just a name and passes it to `Monster`'s constructor along with 30 health. The program should print `Old bones (30 health)`.",
                StarterCode = """
                    var skeleton = new Skeleton("Old bones");
                    Console.WriteLine(skeleton.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Describe() => $"{Name} ({Health} health)";
                    }

                    class Skeleton : Monster
                    {
                        // Write the constructor here.
                    }
                    """,
                ExpectedOutput = "Old bones (30 health)",
                MustContain = [": base(name, 30)"],
                Hint = "public Skeleton(string name) : base(...), with two arguments in the brackets. The body can stay empty.",
                Solution = """
                    var skeleton = new Skeleton("Old bones");
                    Console.WriteLine(skeleton.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }

                        public Monster(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Describe() => $"{Name} ({Health} health)";
                    }

                    class Skeleton : Monster
                    {
                        public Skeleton(string name) : base(name, 30)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Move it into the header",
                Prompt = "Rewrite `Wolf` with a primary constructor, so the base call sits in the class header: `class Wolf(string name) : Monster(name, 40)`. Remove the old constructor. The output stays `Grey wolf (40 health)`.",
                StarterCode = """
                    var wolf = new Wolf("Grey wolf");
                    Console.WriteLine(wolf.Describe());

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public string Describe() => $"{Name} ({Health} health)";
                    }

                    class Wolf : Monster
                    {
                        public Wolf(string name) : base(name, 40)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf (40 health)",
                MustContain = ["class Wolf(string name) : Monster(name, 40)"],
                MustNotContain = ["public Wolf("],
                Hint = "The parameter list moves up next to the class name, and the base arguments go straight after the base class's name.",
                Solution = """
                    var wolf = new Wolf("Grey wolf");
                    Console.WriteLine(wolf.Describe());

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public string Describe() => $"{Name} ({Health} health)";
                    }

                    class Wolf(string name) : Monster(name, 40)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Only the family may build one",
                Prompt = "Plain heroes shouldn't be created directly: every hero should be a guardian, a cleric or another kind. Make `Hero`'s constructor `protected`, so only derived classes can call it. Then delete the two lines about `nobody`, which no longer compile. The program should print `Bram the hero`.",
                StarterCode = """
                    var bram = new Guardian("Bram");
                    var nobody = new Hero("Nobody");
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(nobody.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name) => Name = name;

                        public string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public Guardian(string name) : base(name)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Bram the hero",
                MustContain = ["protected Hero(string name)"],
                MustNotContain = ["new Hero("],
                Hint = "Swap public for protected on the constructor. The guardian can still call it with : base(name), but the top-level code gets CS0122.",
                Solution = """
                    var bram = new Guardian("Bram");
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        protected Hero(string name) => Name = name;

                        public string Describe() => $"{Name} the hero";
                    }

                    class Guardian : Hero
                    {
                        public Guardian(string name) : base(name)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "this first, then base",
                Prompt = "Most guardians start with 10 rage. Add a second constructor, `Guardian(string name)`, that chains to the two-parameter one with `: this(name, 10)`. The program should print `Bram: rage 10` and then `Tova: rage 25`.",
                StarterCode = """
                    var bram = new Guardian("Bram");
                    var tova = new Guardian("Tova", 25);
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(tova.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        protected Hero(string name) => Name = name;
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; }

                        public Guardian(string name, int rage) : base(name)
                        {
                            Rage = rage;
                        }

                        public string Describe() => $"{Name}: rage {Rage}";
                    }
                    """,
                ExpectedOutput = "Bram: rage 10\nTova: rage 25",
                MustContain = [": this(name, 10)", ": base(name)"],
                Hint = "The new constructor doesn't call base itself. It chains to the other constructor, and that one calls base.",
                Solution = """
                    var bram = new Guardian("Bram");
                    var tova = new Guardian("Tova", 25);
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(tova.Describe());

                    class Hero
                    {
                        public string Name { get; }

                        protected Hero(string name) => Name = name;
                    }

                    class Guardian : Hero
                    {
                        public int Rage { get; }

                        public Guardian(string name) : this(name, 10)
                        {
                        }

                        public Guardian(string name, int rage) : base(name)
                        {
                            Rage = rage;
                        }

                        public string Describe() => $"{Name}: rage {Rage}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Health that grows with level",
                Prompt = "Every wolf gets 40 health and the plain name `Wolf`, whatever its level. Add `private static int HealthFor(int level)` to `Wolf`, returning `30 + level * 5`, and pass `HealthFor(level)` to the base constructor. Name each wolf like `Wolf (level 2)`. The program should print `Wolf (level 2): 40 health` and `Wolf (level 6): 60 health`.",
                StarterCode = """
                    var pup = new Wolf(2);
                    var alpha = new Wolf(6);
                    Console.WriteLine(pup.Describe());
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

                        public string Describe() => $"{Name}: {Health} health";
                    }

                    class Wolf : Monster
                    {
                        public Wolf(int level) : base("Wolf", 40)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Wolf (level 2): 40 health\nWolf (level 6): 60 health",
                MustContain = ["static int HealthFor(int level)", "HealthFor(level))"],
                Hint = "Base arguments may call static methods, because a static method doesn't need the half-built wolf. The name can be an interpolated string using level.",
                Solution = """
                    var pup = new Wolf(2);
                    var alpha = new Wolf(6);
                    Console.WriteLine(pup.Describe());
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

                        public string Describe() => $"{Name}: {Health} health";
                    }

                    class Wolf : Monster
                    {
                        public Wolf(int level) : base($"Wolf (level {level})", HealthFor(level))
                        {
                        }

                        private static int HealthFor(int level) => 30 + level * 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Primary on both sides",
                Prompt = "Both classes use primary constructors, but `Ranger` never passes a name to `Hero`, so the compiler reports **CS7036**. Fix the header so the program prints `Wren: focus 60`.",
                StarterCode = """
                    var wren = new Ranger("Wren", 60);
                    Console.WriteLine(wren.Describe());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Ranger(string name, int focus) : Hero
                    {
                        public int Focus { get; } = focus;

                        public string Describe() => $"{Name}: focus {Focus}";
                    }
                    """,
                ExpectedOutput = "Wren: focus 60",
                MustContain = [": Hero(name)"],
                Hint = "With primary constructors, base arguments go in brackets straight after the base class's name in the header.",
                Solution = """
                    var wren = new Ranger("Wren", 60);
                    Console.WriteLine(wren.Describe());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Ranger(string name, int focus) : Hero(name)
                    {
                        public int Focus { get; } = focus;

                        public string Describe() => $"{Name}: focus {Focus}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An item family, built properly",
                Prompt = """
                    Write three classes so this program runs unchanged:

                    - `Item` has get-only `string Name` and `int Value`, set by a **protected** constructor `Item(string name, int value)`, and a method `Label()` that returns text like `Iron sword (12 gold)`.
                    - `Weapon` derives from `Item`, adds a get-only `int Damage`, and has a constructor `Weapon(string name, int value, int damage)`.
                    - `Potion` derives from `Item` and adds a get-only `int Heals`. Every potion is worth 2 gold, so its constructor is `Potion(string name, int heals)`.

                    The program should print `Iron sword (12 gold), 7 damage` and then `Red potion (2 gold), heals 30`.
                    """,
                StarterCode = """
                    var sword = new Weapon("Iron sword", 12, 7);
                    var potion = new Potion("Red potion", 30);
                    Console.WriteLine($"{sword.Label()}, {sword.Damage} damage");
                    Console.WriteLine($"{potion.Label()}, heals {potion.Heals}");

                    // Write Item, Weapon and Potion here.
                    """,
                ExpectedOutput = "Iron sword (12 gold), 7 damage\nRed potion (2 gold), heals 30",
                MustContain = ["protected Item("],
                Hint = "Write Item first. Each derived constructor passes the name, and a value, up with : base(...), then sets its own property. A const in Potion keeps the 2 from being a magic number.",
                Solution = """
                    var sword = new Weapon("Iron sword", 12, 7);
                    var potion = new Potion("Red potion", 30);
                    Console.WriteLine($"{sword.Label()}, {sword.Damage} damage");
                    Console.WriteLine($"{potion.Label()}, heals {potion.Heals}");

                    class Item
                    {
                        public string Name { get; }
                        public int Value { get; }

                        protected Item(string name, int value)
                        {
                            Name = name;
                            Value = value;
                        }

                        public string Label() => $"{Name} ({Value} gold)";
                    }

                    class Weapon : Item
                    {
                        public int Damage { get; }

                        public Weapon(string name, int value, int damage) : base(name, value)
                        {
                            Damage = damage;
                        }
                    }

                    class Potion : Item
                    {
                        private const int PotionValue = 2;

                        public int Heals { get; }

                        public Potion(string name, int heals) : base(name, PotionValue)
                        {
                            Heals = heals;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.3.d1",
                Prompt = "This should print `Grey wolf`. The compiler says **CS7036**: There is no argument given that corresponds to the required parameter 'name' of 'Monster.Monster(string)'.",
                BrokenCode = """
                    var wolf = new Wolf();
                    Console.WriteLine(wolf.Name);

                    class Monster
                    {
                        public string Name { get; }

                        public Monster(string name) => Name = name;
                    }

                    class Wolf : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf",
                Hint = "Wolf has no constructor, so it gets an automatic one that calls base(). Write a parameterless Wolf constructor that calls base with the name instead.",
                Solution = """
                    var wolf = new Wolf();
                    Console.WriteLine(wolf.Name);

                    class Monster
                    {
                        public string Name { get; }

                        public Monster(string name) => Name = name;
                    }

                    class Wolf : Monster
                    {
                        public Wolf() : base("Grey wolf")
                        {
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.3.d2",
                Prompt = "A wolf should have 40 health and hit for 8, but this prints `Grey wolf: 8 health, hits for 40`. It compiles, so the bug is in the logic.",
                BrokenCode = """
                    var wolf = new Wolf("Grey wolf");
                    Console.WriteLine(wolf.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public Monster(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Describe() => $"{Name}: {Health} health, hits for {Damage}";
                    }

                    class Wolf : Monster
                    {
                        public Wolf(string name) : base(name, 8, 40)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40 health, hits for 8",
                Hint = "Base arguments match the base constructor's parameters by position. Compare the order in : base(...) with the order in Monster's constructor.",
                Solution = """
                    var wolf = new Wolf("Grey wolf");
                    Console.WriteLine(wolf.Describe());

                    class Monster
                    {
                        public string Name { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public Monster(string name, int health, int damage)
                        {
                            Name = name;
                            Health = health;
                            Damage = damage;
                        }

                        public string Describe() => $"{Name}: {Health} health, hits for {Damage}";
                    }

                    class Wolf : Monster
                    {
                        public Wolf(string name) : base(name, health: 40, damage: 8)
                        {
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Paladin derives from Knight, which derives from Hero. In what order do the constructor bodies run for new Paladin()?",
                null,
                ["Hero, then Knight, then Paladin", "Paladin, then Knight, then Hero", "Only Paladin's runs", "Knight, then Hero, then Paladin"],
                0,
                "Each constructor calls its base constructor before its own body, so the bodies run from the bottom of the chain up."),
            new QuizQuestion(
                "Hero's only constructor is Hero(string name). What happens with class Guardian : Hero { }?",
                null,
                ["Error CS7036, because Guardian's automatic constructor calls base() with no name", "Guardian inherits Hero(string name)", "Guardian gets a constructor that passes null", "It compiles, but crashes when a guardian is created"],
                0,
                "Constructors aren't inherited. The automatic constructor calls the base's parameterless constructor, which doesn't exist."),
            new QuizQuestion(
                "Which constructor passes the name to Hero's constructor correctly?",
                null,
                ["public Guardian(string name) : base(name) { }", "public Guardian(string name) { base(name); }", "public Guardian(string name) : super(name) { }", "public Guardian(string name) => base(name);"],
                0,
                "The base call goes after the parameter list, before the body, with a colon. It can't be a statement inside the body."),
            new QuizQuestion(
                "Which of these can't go inside : base(...)?",
                null,
                ["One of the new object's own instance methods", "A parameter of the constructor", "A call to a static method", "Arithmetic such as 30 + level * 5"],
                0,
                "The base arguments are worked out before the object is ready, so they can't use its instance members."),
            new QuizQuestion(
                "What does making a base class's constructor protected do?",
                null,
                ["Only derived classes can call it, so outside code can't create the base class with new", "Derived classes can't call it", "The class can never be created at all", "It makes the constructor run first"],
                0,
                "Derived classes reach it through : base(...). Code outside the family gets CS0122 if it tries new."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.3.c1", "How does a derived constructor call a base constructor?", "With : base(arguments) after its parameter list. Without it, the compiler calls base() for you."),
            new RecapCard("2.6.3.c2", "In what order do constructor bodies run in a chain of classes?", "From the base down: the base class's body first, the most derived class's body last."),
            new RecapCard("2.6.3.c3", "Why does class Wolf : Monster { } fail when Monster only has Monster(string name)?", "Wolf's automatic constructor calls base(), and Monster has no parameterless constructor: CS7036."),
            new RecapCard("2.6.3.c4", "How does a primary constructor pass values to the base?", "In the class header: class Wolf(string name) : Monster(name, 40)."),
        ],
    };

    private static LessonContent VirtualAndOverride() => new()
    {
        LessonId = "2.6.4",
        Concept = """
            A base class can let derived classes replace one of its members with their own version. It marks the member **`virtual`**, and a derived class writes its version with **`override`**. You met the two words in lesson 2.6.2. This lesson shows what they really do.

            **The big idea: the object decides.** When you call a virtual member, the version that runs is chosen by the object's real type, not by the type of the variable you call it through:

            ```
            Hero[] party = [new Guardian("Bram"), new LeyMage("Ilsa")];

            foreach (var hero in party)
            {
                Console.WriteLine(hero.Attack());
            }
            ```

            `hero` is a `Hero` variable both times. But the first object is a guardian, so the guardian's `Attack` runs, and the second runs the ley-mage's. The loop doesn't need to know who's who. This is the heart of object-oriented programming, and unit 2.7 builds on it.

            **An everyday picture.** A bandleader calls, "Everyone, play the tune!" The fiddle plays it as a fiddle, the drum as a drum. The bandleader doesn't check who's holding what. Each player knows how to do their own part.

            **How to write it.**

            ```
            class Hero(string name)
            {
                public string Name { get; } = name;

                public virtual string Attack() => $"{Name} swings a stick.";
            }

            class Guardian(string name) : Hero(name)
            {
                public override string Attack() => $"{Name} cleaves with an axe.";
            }
            ```

            **The rules.**

            - Only members marked `virtual`, `abstract` (lesson 2.6.6) or `override` can be overridden. Otherwise it's **CS0506**.
            - The override must match: same name, same parameter types, same return type and same access level. A mismatch in the name or parameters gives **CS0115**; a different access level gives **CS0507**.
            - Properties can be virtual too: `public virtual int Damage => 3;`
            - Overriding is optional. A derived class that doesn't override simply inherits the base version.
            - An override can itself be overridden further down the chain, and it can call the version above with `base`.
            - Virtual members can't be private, because nothing outside the class could override them (**CS0621**). Static members can't be virtual either.

            **Base code calls down.** If `Hero` has a method `TakeTurn()` that calls `Attack()`, a guardian's `TakeTurn` runs the guardian's `Attack`. The base class can write the outline and leave the details to each derived class.

            **Why isn't everything virtual?** Because a virtual member is a promise. It says "derived classes may change this, and my other code will still work". C# makes the base class choose which members to promise, and everything else stays fixed.

            **The errors to know:**

            - **CS0506**: cannot override inherited member 'Hero.Attack()' because it is not marked virtual, abstract, or override.
            - **CS0115**: 'Guardian.Atack()': no suitable method found to override. Usually a typo in the name or a parameter type.
            - **CS0507**: cannot change access modifiers when overriding 'public' inherited member.
            - **CS0114** (a warning): you wrote a member with the same name as a virtual one but forgot `override`. Yours hides the base version instead of replacing it (lesson 2.6.5).
            """,
        UnderTheHood = """
            **Method tables.** At run time, every class has a table of its virtual methods, with one slot per method. A derived class starts with a copy of its base class's table. Each `override` puts the derived method into the slot the base method had. A new `virtual` method adds a new slot at the end.

            **A virtual call is a lookup.** Every object carries a pointer to its class's information, including that table (lesson 2.6.1). To call a virtual method, the runtime follows the object's pointer to its table, reads the right slot, and calls whatever method is there. The variable's type only told the compiler which slot number to use. The object supplies the table, so the object's real type decides.

            **The IL.** The compiler emits a `callvirt` instruction for virtual calls. (It also uses `callvirt` for most ordinary instance calls, because the instruction checks for null first.) A `base.Attack()` call uses `call`, which skips the table and runs one exact method (lesson 2.6.2).

            **The cost.** Following the pointer costs a couple of extra memory reads, which is tiny. Sometimes the JIT compiler can prove the exact type, for example when the class is `sealed` (lesson 2.6.7), and then calls the method directly. The real reason C# makes you opt in is design, not speed: Java makes every method virtual by default, and C#'s designers chose to make overriding something a base class has to allow.
            """,
        Examples =
        [
            new WorkedExample(
                "Each hero attacks its own way",
                """
                Hero[] party = [new Hero("Pell"), new Guardian("Bram"), new LeyMage("Ilsa")];

                foreach (var hero in party)
                {
                    Console.WriteLine(hero.Attack());
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public virtual string Attack() => $"{Name} swings a stick.";
                }

                class Guardian(string name) : Hero(name)
                {
                    public override string Attack() => $"{Name} cleaves with an axe.";
                }

                class LeyMage(string name) : Hero(name)
                {
                    public override string Attack() => $"{Name} hurls a firebolt.";
                }
                """,
                """
                This prints:

                ```
                Pell swings a stick.
                Bram cleaves with an axe.
                Ilsa hurls a firebolt.
                ```

                - The array's type is `Hero[]`, and the loop variable is a `Hero`. As far as the compiler knows, every call is `Hero.Attack`.
                - At run time, each object brings its own version. Pell is a plain hero, so he gets the base version. Bram and Ilsa get their overrides.

                Try deleting the word `override` from the ley-mage's method. It still compiles, with warning CS0114, but Ilsa now swings a stick: without `override`, her method no longer replaces the hero's.
                """),
            new WorkedExample(
                "Virtual properties and longer chains",
                """
                Monster[] foes = [new Monster("Rat"), new Wolf("Grey wolf"), new Alpha("Old Grim")];

                foreach (var foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: {foe.Damage} damage");
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual int Damage => 3;
                }

                class Wolf(string name) : Monster(name)
                {
                    public override int Damage => 8;
                }

                class Alpha(string name) : Wolf(name)
                {
                    public override int Damage => base.Damage + 4;
                }
                """,
                """
                This prints `Rat: 3 damage`, `Grey wolf: 8 damage` and `Old Grim: 12 damage`.

                - `Damage` is a virtual property. Properties work exactly like methods here.
                - `Wolf` overrides it with 8. `Alpha` derives from `Wolf` and overrides it again: an override can be overridden.
                - Inside `Alpha`, `base.Damage` is the wolf's 8, so the alpha hits for 12.

                Try adding `class Pup(string name) : Wolf(name)` with no body, and put a pup in the array. It inherits the wolf's 8.
                """),
            new WorkedExample(
                "Base code calls the derived version",
                """
                var bram = new Guardian("Bram");
                Hero hero = bram;

                Console.WriteLine(hero.Attack());
                Console.WriteLine(bram.TakeTurn());

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public virtual string Attack() => $"{Name} swings a stick.";

                    public string TakeTurn() => $"{Name}'s turn. {Attack()}";
                }

                class Guardian(string name) : Hero(name)
                {
                    public override string Attack() => $"{Name} cleaves with an axe.";
                }
                """,
                """
                This prints `Bram cleaves with an axe.` and then `Bram's turn. Bram cleaves with an axe.`

                - `hero.Attack()` goes through a `Hero` variable, but the object is a guardian, so the guardian's version runs.
                - `TakeTurn` is an ordinary method written in `Hero`, and it isn't overridden. But inside it, `Attack()` is a virtual call on `this`, and `this` is Bram. So `Hero`'s own code ends up running the guardian's attack.

                This is how a base class writes the shape of something, like a combat turn, and lets each derived class fill in its part. Try adding a `LeyMage` and calling `TakeTurn` on one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster foe = new Wolf();
                Console.WriteLine(foe.Sound());

                class Monster
                {
                    public virtual string Sound() => "Growl.";
                }

                class Wolf : Monster
                {
                    public override string Sound() => "Howl!";
                }
                """,
                "What does this print?",
                ["Howl!", "Growl.", "An error, because foe is a Monster variable", "Growl. and then Howl!"],
                0,
                "Sound is virtual and the object is a wolf. The object's real type picks the version, not the variable's type."),
            new PredictQuestion(
                """
                Monster foe = new Wolf();
                Console.WriteLine(foe.Sound());

                class Monster
                {
                    public string Sound() => "Growl.";
                }

                class Wolf : Monster
                {
                    public override string Sound() => "Howl!";
                }
                """,
                "What happens?",
                ["Error CS0506, because Monster.Sound isn't virtual", "It prints Howl!", "It prints Growl.", "Error CS0115, because Wolf has no Sound"],
                0,
                "You can only override what the base class allows. Without virtual, the override is rejected."),
            new PredictQuestion(
                """
                Hero sefa = new Cleric();
                Console.WriteLine(sefa.Heal(20));

                class Hero
                {
                    public virtual int Heal(int amount) => amount;
                }

                class Cleric : Hero
                {
                    public override int Heal(double amount) => (int)(amount * 1.5);
                }
                """,
                "What happens?",
                ["Error CS0115, because no Heal(double) exists to override", "It prints 30", "It prints 20", "Error CS0506, because Heal isn't virtual"],
                0,
                "An override must have exactly the same parameter types. Heal(double) doesn't match Heal(int), so there's nothing for it to override."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Allow it",
                Prompt = "The compiler says **CS0506**: `Guardian.Attack()` cannot override `Hero.Attack()` because it is not marked virtual. Let derived classes override `Attack`. The program should print `Pell swings a stick.` and then `Bram cleaves with an axe.`",
                StarterCode = """
                    Hero[] party = [new Hero("Pell"), new Guardian("Bram")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }
                    """,
                ExpectedOutput = "Pell swings a stick.\nBram cleaves with an axe.",
                MustContain = ["public virtual string Attack()"],
                Hint = "The base class has to give permission. One word, in Hero.",
                Solution = """
                    Hero[] party = [new Hero("Pell"), new Guardian("Bram")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Replace, don't hide",
                Prompt = "Ilsa swings a stick instead of hurling a firebolt, and the compiler shows warning **CS0114**. Make the ley-mage's `Attack` replace the hero's. The program should print `Pell swings a stick.` and then `Ilsa hurls a firebolt.`",
                StarterCode = """
                    Hero[] party = [new Hero("Pell"), new LeyMage("Ilsa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public string Attack() => $"{Name} hurls a firebolt.";
                    }
                    """,
                ExpectedOutput = "Pell swings a stick.\nIlsa hurls a firebolt.",
                MustContain = ["public override string Attack()"],
                Hint = "The base side is already virtual. Which word is missing on the derived side?",
                Solution = """
                    Hero[] party = [new Hero("Pell"), new LeyMage("Ilsa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} hurls a firebolt.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A skeleton's sound",
                Prompt = "Give `Skeleton` an override of `Sound()` that returns `Rattle!`. The program should print `Shape in the dark: Growl.`, `Grey wolf: Howl!` and `Old bones: Rattle!`.",
                StarterCode = """
                    Monster[] foes = [new Monster("Shape in the dark"), new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Sound()}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Sound() => "Howl!";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Shape in the dark: Growl.\nGrey wolf: Howl!\nOld bones: Rattle!",
                Hint = "Copy the shape of the wolf's override into Skeleton and change the text.",
                Solution = """
                    Monster[] foes = [new Monster("Shape in the dark"), new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Sound()}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Sound() => "Howl!";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override string Sound() => "Rattle!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Gems sell at full value",
                Prompt = "Most loot sells for half its value, but gems sell for their full value. Make `SellPrice` virtual in `Item`, and override it in `Gem` to return `Value`. The program should print `Wolf pelt sells for 3 gold` and then `Ruby sells for 40 gold`.",
                StarterCode = """
                    Item[] bag = [new Item("Wolf pelt", 6), new Gem("Ruby", 40)];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.Name} sells for {item.SellPrice} gold");
                    }

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public int SellPrice => Value / 2;
                    }

                    class Gem(string name, int value) : Item(name, value)
                    {
                    }
                    """,
                ExpectedOutput = "Wolf pelt sells for 3 gold\nRuby sells for 40 gold",
                MustContain = ["public virtual int SellPrice", "public override int SellPrice"],
                Hint = "Properties take virtual and override just like methods. The override can be one short line: => Value;",
                Solution = """
                    Item[] bag = [new Item("Wolf pelt", 6), new Gem("Ruby", 40)];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.Name} sells for {item.SellPrice} gold");
                    }

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public virtual int SellPrice => Value / 2;
                    }

                    class Gem(string name, int value) : Item(name, value)
                    {
                        public override int SellPrice => Value;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Match the parameters",
                Prompt = "The compiler says **CS0115**: `Cleric.Heal(double)`: no suitable method found to override. A cleric's heal should be half as strong again, rounded down. Fix the override so it matches the base method. The program should print `Pell heals 20` and then `Sefa heals 30`.",
                StarterCode = """
                    Hero[] party = [new Hero("Pell"), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} heals {hero.Heal(20)}");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Heal(int amount) => amount;
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public override int Heal(double amount) => (int)(amount * 1.5);
                    }
                    """,
                ExpectedOutput = "Pell heals 20\nSefa heals 30",
                MustContain = ["public override int Heal(int amount)"],
                Hint = "Compare the parameter type in the override with the one in Hero. With an int you can stay in whole numbers: half of amount is amount / 2.",
                Solution = """
                    Hero[] party = [new Hero("Pell"), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name} heals {hero.Heal(20)}");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Heal(int amount) => amount;
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public override int Heal(int amount) => amount + amount / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Leader of the pack",
                Prompt = "An alpha hits 4 harder than an ordinary wolf. Override `Damage` in `Alpha` using `base.Damage`, without typing the total. The program should print `Rat: 3 damage`, `Grey wolf: 8 damage` and `Old Grim: 12 damage`.",
                StarterCode = """
                    Monster[] foes = [new Monster("Rat"), new Wolf("Grey wolf"), new Alpha("Old Grim")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Damage} damage");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Damage => 3;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Damage => 8;
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                    }
                    """,
                ExpectedOutput = "Rat: 3 damage\nGrey wolf: 8 damage\nOld Grim: 12 damage",
                MustContain = ["base.Damage"],
                MustNotContain = ["12"],
                Hint = "Wolf's Damage is an override, and an override can be overridden again. Inside Alpha, base.Damage is the wolf's figure.",
                Solution = """
                    Monster[] foes = [new Monster("Rat"), new Wolf("Grey wolf"), new Alpha("Old Grim")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Damage} damage");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Damage => 3;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Damage => 8;
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public override int Damage => base.Damage + 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Read the enemy's intent",
                Prompt = "A combat state line shows each enemy's intent in plain words. `StateLine` is finished; only `Intent` changes. Override `Intent` in `Wolf` to return `circles, ready to pounce` and in `Skeleton` to return `raises a rusty blade`. The program should print `Grey wolf (40 health) circles, ready to pounce.` and `Old bones (30 health) raises a rusty blade.`",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf", 40), new Skeleton("Old bones", 30)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(foe.StateLine());
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual string Intent => "attacks";

                        public string StateLine() => $"{Name} ({Health} health) {Intent}.";
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                    }

                    class Skeleton(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf (40 health) circles, ready to pounce.\nOld bones (30 health) raises a rusty blade.",
                MustContain = ["override string Intent"],
                Hint = "StateLine reads Intent, and Intent is virtual, so each monster's own override is used even though StateLine lives in Monster.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf", 40), new Skeleton("Old bones", 30)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(foe.StateLine());
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public virtual string Intent => "attacks";

                        public string StateLine() => $"{Name} ({Health} health) {Intent}.";
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                        public override string Intent => "circles, ready to pounce";
                    }

                    class Skeleton(string name, int health) : Monster(name, health)
                    {
                        public override string Intent => "raises a rusty blade";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party's turn",
                Prompt = """
                    `Hero` and the top-level code are finished. Give each derived class the overrides it needs, using `base.Damage` rather than typing totals:

                    - A guardian `cleaves`, for 6 more damage than a hero.
                    - A ley-mage `burns`, for double a hero's damage.
                    - A ranger `shoots`, for a hero's damage.

                    The program should print `Bram cleaves the wolf for 16 damage.`, `Ilsa burns the wolf for 20 damage.`, `Wren shoots the wolf for 10 damage.` and `Total: 46 damage`.
                    """,
                StarterCode = """
                    Hero[] party = [new Guardian("Bram"), new LeyMage("Ilsa"), new Ranger("Wren")];
                    var total = 0;
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Act("wolf"));
                        total += hero.Damage;
                    }
                    Console.WriteLine($"Total: {total} damage");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Damage => 10;

                        public virtual string Verb => "strikes";

                        public string Act(string target) => $"{Name} {Verb} the {target} for {Damage} damage.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                    }

                    class Ranger(string name) : Hero(name)
                    {
                    }
                    """,
                ExpectedOutput = "Bram cleaves the wolf for 16 damage.\nIlsa burns the wolf for 20 damage.\nWren shoots the wolf for 10 damage.\nTotal: 46 damage",
                MustContain = ["base.Damage"],
                MustNotContain = ["16", "20", "46"],
                Hint = "Two members are virtual: Damage and Verb. The ranger only needs one override, because a hero's damage is already right for it.",
                Solution = """
                    Hero[] party = [new Guardian("Bram"), new LeyMage("Ilsa"), new Ranger("Wren")];
                    var total = 0;
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Act("wolf"));
                        total += hero.Damage;
                    }
                    Console.WriteLine($"Total: {total} damage");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Damage => 10;

                        public virtual string Verb => "strikes";

                        public string Act(string target) => $"{Name} {Verb} the {target} for {Damage} damage.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override int Damage => base.Damage + 6;

                        public override string Verb => "cleaves";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override int Damage => base.Damage * 2;

                        public override string Verb => "burns";
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        public override string Verb => "shoots";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.4.d1",
                Prompt = "This should print `Bram cleaves with an axe.` The compiler says **CS0115**: 'Guardian.Atack()': no suitable method found to override.",
                BrokenCode = """
                    Hero bram = new Guardian("Bram");
                    Console.WriteLine(bram.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Atack() => $"{Name} cleaves with an axe.";
                    }
                    """,
                ExpectedOutput = "Bram cleaves with an axe.",
                Hint = "override only works when the base class has a virtual member with exactly the same name. Compare the spelling.",
                Solution = """
                    Hero bram = new Guardian("Bram");
                    Console.WriteLine(bram.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.4.d2",
                Prompt = "This should print `Wren looses an arrow.` The compiler says **CS0507**: 'Ranger.Attack()': cannot change access modifiers when overriding 'public' inherited member 'Hero.Attack()'.",
                BrokenCode = """
                    Hero wren = new Ranger("Wren");
                    Console.WriteLine(wren.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        protected override string Attack() => $"{Name} looses an arrow.";
                    }
                    """,
                ExpectedOutput = "Wren looses an arrow.",
                Hint = "An override must be exactly as visible as the member it replaces. What is Hero.Attack's access level?",
                Solution = """
                    Hero wren = new Ranger("Wren");
                    Console.WriteLine(wren.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} looses an arrow.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does virtual on a base class method mean?",
                null,
                ["Derived classes may replace it with override", "Derived classes must replace it", "The method has no body", "The method can't be called through a base variable"],
                0,
                "virtual gives permission. Overriding stays optional, and a derived class that doesn't override inherits the base version."),
            new QuizQuestion(
                "Guardian overrides Attack. Which version runs?",
                "Hero hero = new Guardian(\"Bram\");\nConsole.WriteLine(hero.Attack());",
                ["Guardian's, because the object is a guardian", "Hero's, because the variable is a Hero", "Both, Hero's first", "Neither: it's a compile error"],
                0,
                "For virtual members, the object's real type picks the version. The variable's type only matters to the compiler."),
            new QuizQuestion(
                "You write override on a method whose base version isn't virtual. Which error do you get?",
                null,
                ["CS0506", "CS0115", "CS0507", "CS0114"],
                0,
                "CS0506 means the base member isn't virtual, abstract or override, so it can't be overridden. CS0115 is when there's no matching member at all."),
            new QuizQuestion(
                "What must an override share with the virtual member it replaces?",
                null,
                ["Its name, parameter types, return type and access level", "Only its name", "Its name and body", "Only its parameter types"],
                0,
                "A different name or parameter list gives CS0115, and a different access level gives CS0507."),
            new QuizQuestion(
                "Ranger derives from Hero but doesn't override the virtual Attack. What does ranger.Attack() run?",
                null,
                ["Hero's version", "Nothing: it's a compile error", "An empty method", "The version from whichever class was written last"],
                0,
                "Overriding is optional. Without an override, the derived class inherits the base version unchanged."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.4.c1", "What do virtual and override do?", "virtual lets derived classes replace a member; override is how a derived class supplies its replacement."),
            new RecapCard("2.6.4.c2", "Calling a virtual method through a Hero variable, which version runs?", "The one for the object's real type. A guardian in a Hero variable still runs the guardian's override."),
            new RecapCard("2.6.4.c3", "What's the difference between CS0506 and CS0115?", "CS0506: the base member exists but isn't virtual. CS0115: there's no matching member to override at all, often a typo."),
            new RecapCard("2.6.4.c4", "Can an override be overridden again?", "Yes. An override is itself virtual, so classes further down can override it again, unless it's sealed (lesson 2.6.7)."),
        ],
    };

    private static LessonContent HidingWithNew() => new()
    {
        LessonId = "2.6.5",
        Concept = """
            When a derived class declares a member with the same name as one it inherits, and doesn't override it, the new member **hides** the inherited one. The **`new` modifier** says you meant to do that.

            ```
            class Hero
            {
                public string Title => "Wanderer";
            }

            class Guardian : Hero
            {
                public new string Title => "Shieldbearer";
            }
            ```

            This `new` has nothing to do with creating objects. It's the same word doing a different job: a modifier on a member, like `public` or `static`.

            **The catch: the variable decides.** With `override`, the object's real type picks the version (lesson 2.6.4). With hiding, the **variable's type** picks it, at compile time:

            ```
            var bram = new Guardian();
            Hero hero = bram;

            Console.WriteLine(bram.Title); // Shieldbearer
            Console.WriteLine(hero.Title); // Wanderer
            ```

            One object, two answers, depending on how you look at it. That's why hiding is usually a mistake. Code that takes a `Hero`, like a loop over a party, never sees the hidden member.

            **An everyday picture.** Hiding is like sticking a note over a word in your own copy of a book. Read your copy and you see the note. Read the library's copy and the original word is still there. Overriding is a new edition: every copy says the new thing.

            **When hiding is reasonable.** Rarely, but it happens:

            - A base class you don't control, from a library, adds a member whose name clashes with one you already had. `new` keeps your code meaning what it always meant, and makes the warning go away.
            - The base member isn't virtual, you can't change it, and code that uses your derived class directly needs a different version.

            If you control the base class and want derived classes to have their own version, use `virtual` and `override` instead.

            **The warnings to know.** Hiding problems are **warnings**, not errors. The program still runs, which is exactly what makes them dangerous. Read them:

            - **CS0108**: 'Guardian.Title' hides inherited member 'Hero.Title'. Use the new keyword if hiding was intended. You hid a non-virtual member without saying so.
            - **CS0114**: 'Guardian.Attack()' hides inherited member 'Hero.Attack()'. The base version is virtual, so you probably meant `override`. If not, add `new`.
            - **CS0109**: you wrote `new` on a member that doesn't hide anything. Delete it.

            Inside the derived class, `base.Title` still reaches the hidden version (lesson 2.6.2).
            """,
        UnderTheHood = """
            **Two members, side by side.** A hiding member is a completely separate member that happens to share a name. `Guardian` has its own `Title`, and the one from `Hero` is still there, untouched. Every guardian object can answer both; the question is which one a call reaches.

            **Bound at compile time.** For a non-virtual member, the compiler picks the target while compiling, from the variable's type. `hero.Title` compiles into a call to `Hero`'s getter, and `bram.Title` into a call to `Guardian`'s. Nothing is looked up at run time, so the object's real type never gets a say.

            **Hiding a virtual member.** If `Hero.Attack` is virtual and `Guardian` declares `new string Attack()`, the guardian's method does **not** go into `Hero`'s slot in the method table (lesson 2.6.4). Calls through a `Hero` variable still use that slot and still find `Hero`'s version. If the guardian's version is itself marked `new virtual`, it gets a fresh slot, and classes derived from `Guardian` can override *that* one. In IL this is the `newslot` flag.

            **The modifier changes nothing at run time.** A member with the same name hides the inherited one whether or not you write `new`. The compiled program is identical. The keyword exists for people: it tells the compiler, and anyone reading, that the hiding is deliberate, and the compiler stops warning.
            """,
        Examples =
        [
            new WorkedExample(
                "One object, two answers",
                """
                var bram = new Guardian();
                Hero hero = bram;

                Console.WriteLine(bram.Title);
                Console.WriteLine(hero.Title);

                class Hero
                {
                    public string Title => "Wanderer";
                }

                class Guardian : Hero
                {
                    public new string Title => "Shieldbearer";
                }
                """,
                """
                This prints `Shieldbearer` and then `Wanderer`.

                - `bram` and `hero` hold the same guardian.
                - `bram` is a `Guardian` variable, so `bram.Title` finds `Guardian`'s `Title`.
                - `hero` is a `Hero` variable, so `hero.Title` finds `Hero`'s. The hidden member is still there, and this variable reaches it.

                Try deleting `new`. The output doesn't change, but warning CS0108 appears: the compiler wants you to confirm you meant it.
                """),
            new WorkedExample(
                "Override and hide, side by side",
                """
                Hero hero = new Guardian();
                Console.WriteLine(hero.Greeting());
                Console.WriteLine(hero.Farewell());

                class Hero
                {
                    public virtual string Greeting() => "Hero says hello.";

                    public virtual string Farewell() => "Hero says goodbye.";
                }

                class Guardian : Hero
                {
                    public override string Greeting() => "Guardian says hello.";

                    public new string Farewell() => "Guardian says goodbye.";
                }
                """,
                """
                This prints `Guardian says hello.` and then `Hero says goodbye.`

                Both base methods are virtual, and the guardian writes its own version of each. The only difference is one word:

                - `Greeting` is overridden, so the guardian's version replaces the hero's everywhere. Through a `Hero` variable, the object decides, and the object is a guardian.
                - `Farewell` is hidden, so the hero's version is untouched. Through a `Hero` variable, `Hero`'s method runs.

                Try changing `hero`'s type to `var`. Now the variable is a `Guardian`, and both lines come from the guardian.
                """),
            new WorkedExample(
                "A name clash you didn't choose",
                """
                var wren = new Ranger();
                Companion companion = wren;

                Console.WriteLine(wren.Mood);
                Console.WriteLine(companion.Mood);
                Console.WriteLine(wren.Report());

                // Imagine Companion comes from a library you don't control.
                class Companion
                {
                    public string Mood => "content";
                }

                class Ranger : Companion
                {
                    public new string Mood => "restless";

                    public string Report() => $"Ranger: {Mood}. Library: {base.Mood}.";
                }
                """,
                """
                This prints `restless`, `content` and `Ranger: restless. Library: content.`

                Picture the history. Your `Ranger` had a `Mood` property for years. Then a new version of the companion library added its own `Mood`, which isn't virtual, so you can't override it. Your code suddenly shows CS0108.

                - Writing `new` says "yes, I know, mine is separate". Your code keeps working exactly as before.
                - Code that treats the ranger as a `Companion` sees the library's mood, which is what the library's own code expects.
                - Inside `Ranger`, `base.Mood` still reaches the library's version.

                Try renaming your property to `RangerMood` instead. Renaming is often the cleaner fix, when you're free to make it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Wolf();
                Monster monster = wolf;
                Console.WriteLine(monster.Name);
                Console.WriteLine(wolf.Name);

                class Monster
                {
                    public string Name => "Monster";
                }

                class Wolf : Monster
                {
                    public new string Name => "Wolf";
                }
                """,
                "What does this print?",
                ["Monster, then Wolf", "Wolf, then Wolf", "Monster, then Monster", "Wolf, then Monster"],
                0,
                "With hiding, the variable's type decides. monster is a Monster variable and wolf is a Wolf variable, even though they hold the same object."),
            new PredictQuestion(
                """
                Monster monster = new Wolf();
                Console.WriteLine(monster.Sound());

                class Monster
                {
                    public virtual string Sound() => "Growl.";
                }

                class Wolf : Monster
                {
                    public new string Sound() => "Howl!";
                }
                """,
                "What does this print?",
                ["Growl.", "Howl!", "Growl. and then Howl!", "An error, because Sound is virtual"],
                0,
                "new hides instead of overriding, so the wolf's method never goes into Monster's slot. Through a Monster variable, Monster's version runs."),
            new PredictQuestion(
                """
                Monster monster = new Wolf();
                Console.WriteLine(monster.Name);

                class Monster
                {
                    public string Name => "Monster";
                }

                class Wolf : Monster
                {
                    public string Name => "Wolf";
                }
                """,
                "What happens?",
                ["It prints Monster, with warning CS0108", "It prints Wolf", "Error CS0108: the program doesn't compile", "It prints Wolf, with warning CS0108"],
                0,
                "Leaving out new doesn't stop the hiding. It only adds a warning, and the program runs exactly as if new were there."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Say you mean it",
                Prompt = "This hiding is deliberate, but the compiler warns **CS0108**: 'Guardian.Title' hides inherited member 'Hero.Title'. Use the `new` modifier to confirm it. The output stays `Shieldbearer` and then `Wanderer`.",
                StarterCode = """
                    var bram = new Guardian();
                    Hero hero = bram;
                    Console.WriteLine(bram.Title);
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public string Title => "Shieldbearer";
                    }
                    """,
                ExpectedOutput = "Shieldbearer\nWanderer",
                MustContain = ["public new string Title"],
                Hint = "new goes with the other modifiers, after public and before the type.",
                Solution = """
                    var bram = new Guardian();
                    Hero hero = bram;
                    Console.WriteLine(bram.Title);
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public new string Title => "Shieldbearer";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Hidden by mistake",
                Prompt = "Bram should cleave with his axe in the party loop, but he swings a stick, because his `Attack` hides the hero's instead of replacing it. Fix it so the program prints `Pell swings a stick.` and then `Bram cleaves with an axe.`",
                StarterCode = """
                    Hero[] party = [new Hero("Pell"), new Guardian("Bram")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public new string Attack() => $"{Name} cleaves with an axe.";
                    }
                    """,
                ExpectedOutput = "Pell swings a stick.\nBram cleaves with an axe.",
                MustContain = ["public override string Attack()"],
                MustNotContain = ["new string Attack"],
                Hint = "The loop uses Hero variables. Which keyword makes the object's real type decide?",
                Solution = """
                    Hero[] party = [new Hero("Pell"), new Guardian("Bram")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Attack() => $"{Name} swings a stick.";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Let the object decide",
                Prompt = "The guild roll uses a `Hero` variable, so it shows `Wanderer`. You own both classes, so stop hiding: make `Title` virtual in `Hero` and override it in `Guardian`. The program should print `Shieldbearer`.",
                StarterCode = """
                    Hero hero = new Guardian();
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public new string Title => "Shieldbearer";
                    }
                    """,
                ExpectedOutput = "Shieldbearer",
                MustContain = ["public virtual string Title", "public override string Title"],
                Hint = "Two changes: one word in Hero, and new swapped for another word in Guardian.",
                Solution = """
                    Hero hero = new Guardian();
                    Console.WriteLine(hero.Title);

                    class Hero
                    {
                        public virtual string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public override string Title => "Shieldbearer";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Reach the hidden one",
                Prompt = "`Report` should show the ranger's own mood and the library's, but it shows the ranger's twice. Use `base` to reach the hidden one. The program should print `Ranger: restless. Library: content.`",
                StarterCode = """
                    var wren = new Ranger();
                    Console.WriteLine(wren.Report());

                    class Companion
                    {
                        public string Mood => "content";
                    }

                    class Ranger : Companion
                    {
                        public new string Mood => "restless";

                        public string Report() => $"Ranger: {Mood}. Library: {Mood}.";
                    }
                    """,
                ExpectedOutput = "Ranger: restless. Library: content.",
                MustContain = ["base.Mood"],
                Hint = "Inside Ranger, plain Mood means the ranger's. base.Mood means the one it hides.",
                Solution = """
                    var wren = new Ranger();
                    Console.WriteLine(wren.Report());

                    class Companion
                    {
                        public string Mood => "content";
                    }

                    class Ranger : Companion
                    {
                        public new string Mood => "restless";

                        public string Report() => $"Ranger: {Mood}. Library: {base.Mood}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing to hide",
                Prompt = "The compiler warns **CS0109**: `Guardian.Battlecry` doesn't hide an inherited member, so `new` isn't needed. Remove the needless modifier. The output stays `For the hold!`.",
                StarterCode = """
                    var bram = new Guardian();
                    Console.WriteLine(bram.Battlecry);

                    class Hero
                    {
                        public string Name => "Bram";
                    }

                    class Guardian : Hero
                    {
                        public new string Battlecry => "For the hold!";
                    }
                    """,
                ExpectedOutput = "For the hold!",
                MustContain = ["public string Battlecry"],
                MustNotContain = ["new string Battlecry"],
                Hint = "Hero has no Battlecry, so there's nothing for the guardian's to hide.",
                Solution = """
                    var bram = new Guardian();
                    Console.WriteLine(bram.Battlecry);

                    class Hero
                    {
                        public string Name => "Bram";
                    }

                    class Guardian : Hero
                    {
                        public string Battlecry => "For the hold!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The shop's books don't add up",
                Prompt = "Relics sell for three times their value, but the shop loop uses `Item` variables, so it never sees the relic's hidden `Price`. Make `Price` virtual and override it in `Relic`. The program should print `Torch: 2 gold`, `Old crown: 90 gold`, `Rope: 3 gold` and `Stock is worth 95 gold`.",
                StarterCode = """
                    Item[] stock = [new Item("Torch", 2), new Relic("Old crown", 30), new Item("Rope", 3)];
                    var total = 0;
                    foreach (var item in stock)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                        total += item.Price;
                    }
                    Console.WriteLine($"Stock is worth {total} gold");

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public int Price => Value;
                    }

                    class Relic(string name, int value) : Item(name, value)
                    {
                        public new int Price => Value * 3;
                    }
                    """,
                ExpectedOutput = "Torch: 2 gold\nOld crown: 90 gold\nRope: 3 gold\nStock is worth 95 gold",
                MustContain = ["public virtual int Price", "public override int Price"],
                Hint = "Hiding answers by the variable's type, and every variable in the loop is an Item. Overriding answers by the object's type.",
                Solution = """
                    Item[] stock = [new Item("Torch", 2), new Relic("Old crown", 30), new Item("Rope", 3)];
                    var total = 0;
                    foreach (var item in stock)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                        total += item.Price;
                    }
                    Console.WriteLine($"Stock is worth {total} gold");

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public virtual int Price => Value;
                    }

                    class Relic(string name, int value) : Item(name, value)
                    {
                        public override int Price => Value * 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Look through both doors",
                Prompt = "The classes are written: `Name` is hidden and `Sound` is overridden. Write the top-level code. Create one wolf in a variable `wolf`, store it in a `Monster` variable `monster` too, then print `monster.Name`, `wolf.Name`, `monster.Sound()` and `wolf.Sound()`, in that order. The program should print `Monster`, `Wolf`, `Howl!` and `Howl!`.",
                StarterCode = """
                    // Write the top-level code here.

                    class Monster
                    {
                        public string Name => "Monster";

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf : Monster
                    {
                        public new string Name => "Wolf";

                        public override string Sound() => "Howl!";
                    }
                    """,
                ExpectedOutput = "Monster\nWolf\nHowl!\nHowl!",
                MustContain = ["monster.Name", "wolf.Name", "monster.Sound()", "wolf.Sound()"],
                Hint = "var wolf = new Wolf(); then Monster monster = wolf; then four WriteLine calls. Notice which pairs agree and which don't.",
                Solution = """
                    var wolf = new Wolf();
                    Monster monster = wolf;
                    Console.WriteLine(monster.Name);
                    Console.WriteLine(wolf.Name);
                    Console.WriteLine(monster.Sound());
                    Console.WriteLine(wolf.Sound());

                    class Monster
                    {
                        public string Name => "Monster";

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf : Monster
                    {
                        public new string Name => "Wolf";

                        public override string Sound() => "Howl!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Hide one, override the other",
                Prompt = """
                    This program compiles with three warnings. Decide, for each member, whether it should override or hide, so the program prints exactly this with no warnings:

                    ```
                    Roll: Bram the guardian, rank Hero
                    Roll: Sefa the cleric, rank Hero
                    Sheet: Bram the guardian, rank Shieldbearer
                    ```

                    The roll goes through `Hero` variables; the sheet uses a `Guardian` variable. Don't change `Hero` or the top-level code.
                    """,
                StarterCode = """
                    Hero[] party = [new Guardian("Bram"), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"Roll: {hero.Describe()}, rank {hero.Rank}");
                    }

                    var bram = new Guardian("Bram");
                    Console.WriteLine($"Sheet: {bram.Describe()}, rank {bram.Rank}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string Rank => "Hero";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public string Rank => "Shieldbearer";

                        public string Describe() => $"{Name} the guardian";
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public string Describe() => $"{Name} the cleric";
                    }
                    """,
                ExpectedOutput = "Roll: Bram the guardian, rank Hero\nRoll: Sefa the cleric, rank Hero\nSheet: Bram the guardian, rank Shieldbearer",
                MustContain = ["public new string Rank"],
                Hint = "Look at the roll lines. Describe must answer by the object's type, even through a Hero variable. Rank must answer by the variable's type: Hero on the roll, Shieldbearer on the sheet.",
                Solution = """
                    Hero[] party = [new Guardian("Bram"), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"Roll: {hero.Describe()}, rank {hero.Rank}");
                    }

                    var bram = new Guardian("Bram");
                    Console.WriteLine($"Sheet: {bram.Describe()}, rank {bram.Rank}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string Rank => "Hero";

                        public virtual string Describe() => $"{Name} the hero";
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public new string Rank => "Shieldbearer";

                        public override string Describe() => $"{Name} the guardian";
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public override string Describe() => $"{Name} the cleric";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.5.d1",
                Prompt = "Every monster in the loop says `Growl.`, though the wolf and the skeleton have their own sounds. The compiler shows warning CS0114 on the wolf. The program should print `Grey wolf: Howl!` and then `Old bones: Rattle!`.",
                BrokenCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Sound()}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public string Sound() => "Howl!";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public new string Sound() => "Rattle!";
                    }
                    """,
                ExpectedOutput = "Grey wolf: Howl!\nOld bones: Rattle!",
                Hint = "Both derived methods hide Monster's Sound: one by accident, one on purpose. The loop uses Monster variables. Which keyword makes each object's own Sound run?",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Sound()}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Sound() => "Growl.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Sound() => "Howl!";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override string Sound() => "Rattle!";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.5.d2",
                Prompt = "The guardian's `Title` is hidden on purpose, and this guardian's sheet should print `Shieldbearer`. It prints `Wanderer`. Fix the top-level code, not the classes.",
                BrokenCode = """
                    Hero bram = new Guardian();
                    Console.WriteLine(bram.Title);

                    class Hero
                    {
                        public string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public new string Title => "Shieldbearer";
                    }
                    """,
                ExpectedOutput = "Shieldbearer",
                Hint = "With hiding, the variable's type decides which Title you get. What type is bram declared as?",
                Solution = """
                    var bram = new Guardian();
                    Console.WriteLine(bram.Title);

                    class Hero
                    {
                        public string Title => "Wanderer";
                    }

                    class Guardian : Hero
                    {
                        public new string Title => "Shieldbearer";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A derived class hides a member with new. Which version does a call reach?",
                null,
                ["The one belonging to the variable's type", "The one belonging to the object's real type", "Always the base class's", "Always the derived class's"],
                0,
                "Hidden members are chosen at compile time from the variable's type. Only override lets the object decide."),
            new QuizQuestion(
                "What does the new modifier change in public new string Title?",
                null,
                ["Nothing at run time: it confirms the hiding is deliberate and silences the warning", "It makes Title replace the base version everywhere", "It creates a new object", "It makes Title virtual"],
                0,
                "The member hides the base one with or without new. The modifier is a note to the compiler and to readers."),
            new QuizQuestion(
                "What does this print?",
                "Monster m = new Wolf();\nConsole.WriteLine(m.Sound());\n\nclass Monster { public virtual string Sound() => \"Growl.\"; }\nclass Wolf : Monster { public new string Sound() => \"Howl!\"; }",
                ["Growl.", "Howl!", "Nothing: it doesn't compile", "Growl.Howl!"],
                0,
                "The wolf's method hides instead of overriding, so a Monster variable still reaches Monster's Sound."),
            new QuizQuestion(
                "When does the compiler warn CS0109?",
                null,
                ["When new is written on a member that doesn't hide anything", "When a member hides another without new", "When override is used on a non-virtual member", "When a class has no base class"],
                0,
                "new only makes sense when there's something to hide. CS0108 and CS0114 are the warnings for hiding without saying so."),
            new QuizQuestion(
                "You own both classes, and derived classes need their own version of a member. What should you usually do?",
                null,
                ["Make it virtual in the base class and override it", "Hide it with new in each derived class", "Give each derived class a differently named member", "Make it static"],
                0,
                "Overriding means every caller, including code that only knows the base class, gets the right version. Hiding is for name clashes you can't avoid."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.5.c1", "What does hiding a member with new mean?", "The derived class declares a separate member with the same name. The inherited one still exists, and the variable's type decides which one a call reaches."),
            new RecapCard("2.6.5.c2", "Override versus hide: who decides which version runs?", "Override: the object's real type, at run time. Hide: the variable's type, at compile time."),
            new RecapCard("2.6.5.c3", "What do warnings CS0108 and CS0114 mean?", "A member hides an inherited one without new. CS0114 means the base member is virtual, so you probably meant override."),
            new RecapCard("2.6.5.c4", "When is hiding with new reasonable?", "Mainly when a base class you don't control gains a member whose name clashes with yours. If you own the base, use virtual and override."),
        ],
    };

    private static LessonContent AbstractClassesAndMembers() => new()
    {
        LessonId = "2.6.6",
        Concept = """
            Some base classes describe an idea, not a thing. Nobody meets "a monster" in the wilds: they meet a wolf, a skeleton or a bear. `Monster` exists to hold what they share. A class like that should never be created on its own, and C# lets you say so with **`abstract`**.

            ```
            abstract class Monster(string name)
            {
                public string Name { get; } = name;

                public abstract int Attack();
            }

            class Wolf(string name) : Monster(name)
            {
                public override int Attack() => 8;
            }
            ```

            **An abstract class** can't be created with `new`. `new Monster("Shade")` is error **CS0144**. You can still use it as a variable or array type: `Monster foe = new Wolf("Grey wolf");` is fine, and so is `Monster[]`.

            **An abstract member** has no body, just a semicolon. It's a promise that every real monster will have an `Attack`, without saying what it does. Each derived class must supply it with `override`.

            **An everyday picture.** A quest board has a printed form: "Quest: ____. Reward: ____." You can't post the blank form; you have to fill in the gaps first. An abstract class is the form, its abstract members are the gaps, and each derived class is a filled-in copy.

            **Abstract or virtual?** Both can be overridden, but:

            - A `virtual` member has a body: a sensible default that derived classes *may* replace.
            - An `abstract` member has no body, because there is no sensible default. Derived classes *must* supply one.

            **The rules.**

            - Only an abstract class can contain abstract members (**CS0513**).
            - Abstract members have no body (**CS0500** if you give them one).
            - A **concrete** derived class, one that isn't abstract itself, must override every abstract member it inherits (**CS0534**). The compiler won't let you forget.
            - An abstract class can derive from another and leave some members abstract, for its own children to fill in.
            - Abstract classes can have everything else: fields, properties, constructors, ordinary and virtual methods. Their constructors run when a derived object is made, through `: base(...)`.
            - An override can't call `base.Attack()` when the base version is abstract, because there's nothing there (**CS0205**).
            - A class can't be both `abstract` and `sealed` or `static` (**CS0418**).

            **The template pattern.** An abstract class often writes the outline of a job in an ordinary method, and leaves the steps that differ as abstract members. A hero's `TakeTurn` prints the state line and calls the abstract `Ability()`; each class fills in its own ability. You'll use this shape constantly.

            **The errors to know:**

            - **CS0144**: Cannot create an instance of the abstract type or interface 'Monster'.
            - **CS0534**: 'Bear' does not implement inherited abstract member 'Monster.Attack()'.
            - **CS0500**: 'Monster.Attack()' cannot declare a body because it is marked abstract.
            - **CS0513**: 'Monster.Attack()' is abstract but it is contained in non-abstract type 'Monster'.
            - **CS0205**: Cannot call an abstract base member.
            """,
        UnderTheHood = """
            **A flag on the class.** In the compiled metadata, an abstract class carries an `abstract` flag. The compiler refuses `new` on it with CS0144, and the runtime would refuse too, so there's no way to end up with a plain `Monster`.

            **An empty slot.** An abstract method is a virtual method with a slot in the method table (lesson 2.6.4) but no code behind it: no IL body at all. Each concrete derived class puts its override into that slot. A call like `foe.Attack()` is an ordinary virtual call: follow the object to its class's table, read the slot, run what's there.

            **Why CS0534 exists.** If a concrete class could leave a slot empty, someone could create that object and call the missing method, with nothing to run. So the compiler makes a promise: every object that can exist has every abstract slot filled. Abstract classes are exempt, because nobody can create one.

            **Constructors still run.** Creating a `Wolf` runs `Monster`'s constructor first (lesson 2.6.3), so the abstract class's fields and properties are set up properly. Because nobody outside the family can call an abstract class's constructor anyway, a constructor you write in one is usually marked `protected`.

            **Abstract classes and interfaces.** Unit 2.8 introduces interfaces, which also describe members without (usually) providing them. The short version: an abstract class can hold shared state and code, but a class can only have one base class. Lesson 2.8.7 compares them properly.
            """,
        Examples =
        [
            new WorkedExample(
                "A monster you can't create",
                """
                Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                foreach (var foe in foes)
                {
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract int Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override int Attack() => 8;
                }

                class Skeleton(string name) : Monster(name)
                {
                    public override int Attack() => 6;
                }
                """,
                """
                This prints `Grey wolf hits for 8.` and `Old bones hits for 6.`

                - `Monster` is abstract, so it can't be created, but `Monster[]` is a perfectly good array type.
                - `Attack` is abstract: no body, just `;`. Every concrete monster must provide one.
                - The loop calls `foe.Attack()` through a `Monster` variable, and each object runs its own override.

                Try adding `new Monster("Shade")` to the array. That's CS0144. Then try adding a `class Bear(string name) : Monster(name)` with an empty body: CS0534, because the bear doesn't say how it attacks.
                """),
            new WorkedExample(
                "The base writes the turn, the classes fill the gaps",
                """
                Hero[] party = [new Guardian("Bram"), new LeyMage("Ilsa")];
                foreach (var hero in party)
                {
                    hero.TakeTurn();
                }

                abstract class Hero(string name)
                {
                    public string Name { get; } = name;

                    protected abstract string Resource { get; }

                    protected abstract string Ability();

                    public void TakeTurn()
                    {
                        Console.WriteLine($"{Name} ({Resource})");
                        Console.WriteLine($"  {Ability()}");
                    }
                }

                class Guardian(string name) : Hero(name)
                {
                    protected override string Resource => "rage 20";

                    protected override string Ability() => "Shield bash: 14 damage";
                }

                class LeyMage(string name) : Hero(name)
                {
                    protected override string Resource => "mana 80";

                    protected override string Ability() => "Firebolt: 22 damage";
                }
                """,
                """
                This prints:

                ```
                Bram (rage 20)
                  Shield bash: 14 damage
                Ilsa (mana 80)
                  Firebolt: 22 damage
                ```

                `TakeTurn` is an ordinary method that lives in the abstract class. It decides the shape of every turn: the name and resource first, then the ability, indented. The parts that differ are abstract, so each class must fill them in.

                - Abstract members can be properties too, like `Resource`.
                - They're `protected`, because only the turn needs them. The overrides keep the same access level.

                Try adding a `Ranger` with focus and an arrow. You only write the two gaps; the turn's shape comes for free.
                """),
            new WorkedExample(
                "Abstract and virtual together",
                """
                Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                foreach (var foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: drops {foe.Loot()}, can flee: {foe.CanFlee}");
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract string Loot();

                    public virtual bool CanFlee => true;
                }

                class Wolf(string name) : Monster(name)
                {
                    public override string Loot() => "a wolf pelt";
                }

                class Skeleton(string name) : Monster(name)
                {
                    public override string Loot() => "bone dust";

                    public override bool CanFlee => false;
                }
                """,
                """
                This prints `Grey wolf: drops a wolf pelt, can flee: True` and `Old bones: drops bone dust, can flee: False`.

                - `Loot` is abstract: there's no sensible default, since beasts drop pelts and undead drop dust, so every monster must say.
                - `CanFlee` is virtual: most monsters can flee, so `true` is a good default. The wolf keeps it.
                - The skeleton overrides both, because the undead never flee.

                Try deleting the wolf's `Loot` override: CS0534 appears straight away. Then put it back and delete the skeleton's `CanFlee` override instead. That compiles, and the skeleton quietly falls back to the default, so it can flee.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var foe = new Monster("Shade");
                Console.WriteLine(foe.Name);

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What happens?",
                ["Error CS0144, because an abstract class can't be created", "It prints Shade", "It prints an empty line", "Error CS0534, because Monster has no abstract members"],
                0,
                "abstract on a class means new can't be used on it, even when it has no abstract members at all."),
            new PredictQuestion(
                """
                Monster foe = new Bear("Cave bear");
                Console.WriteLine(foe.Name);

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract int Attack();
                }

                class Bear(string name) : Monster(name)
                {
                }
                """,
                "What happens?",
                ["Error CS0534, because Bear doesn't implement Attack", "It prints Cave bear", "It prints Cave bear, and crashes only if Attack is called", "Error CS0144, because Monster is abstract"],
                0,
                "A concrete class must fill in every abstract member it inherits, even if the program never calls it. Bear is concrete, so it needs an Attack override."),
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey wolf");
                Console.WriteLine(foe.Attack());

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract int Attack();
                }

                abstract class Beast(string name) : Monster(name)
                {
                    public string Loot => "pelt";
                }

                class Wolf(string name) : Beast(name)
                {
                    public override int Attack() => 8;
                }
                """,
                "What happens?",
                ["It prints 8", "Error CS0534, because Beast doesn't implement Attack", "Error CS0144, because foe is a Monster", "It prints 0"],
                0,
                "Beast is abstract too, so it may leave Attack for its children. Wolf is concrete and fills it in."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "No plain monsters",
                Prompt = "Nobody should be able to create a plain `Monster`. Make the class abstract, then delete the line that puts `new Monster(\"Shape\")` into the array, which no longer compiles. The program should print `Grey wolf hits for 8.` and `Old bones hits for 6.`",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foes[0] = new Monster("Shape");
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Attack() => 0;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override int Attack() => 6;
                    }
                    """,
                ExpectedOutput = "Grey wolf hits for 8.\nOld bones hits for 6.",
                MustContain = ["abstract class Monster"],
                MustNotContain = ["new Monster("],
                Hint = "abstract goes in front of class. Once it's there, the compiler reports CS0144 on the line that needs deleting.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Attack() => 0;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override int Attack() => 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Make it a rule",
                Prompt = "The skeleton forgot to say what it drops, so it quietly drops `nothing`. Make `Loot` an abstract method with no body, so the compiler insists every monster says. Then give `Skeleton` the override it needs, returning `bone dust`. The program should print `Grey wolf drops a wolf pelt` and `Old bones drops bone dust`.",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} drops {foe.Loot()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Loot() => "nothing";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Loot() => "a wolf pelt";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf drops a wolf pelt\nOld bones drops bone dust",
                MustContain = ["public abstract string Loot();"],
                Hint = "Swap virtual for abstract and replace => \"nothing\" with a semicolon. The compiler then reports CS0534 on Skeleton until you add its override.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Skeleton("Old bones")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} drops {foe.Loot()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Loot();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Loot() => "a wolf pelt";
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override string Loot() => "bone dust";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep the promise",
                Prompt = "The compiler says **CS0534**: 'Bear' does not implement inherited abstract member 'Monster.Attack()'. A bear hits for 12. Add the missing override, so the program prints `Grey wolf hits for 8.` and `Cave bear hits for 12.`",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Bear(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf hits for 8.\nCave bear hits for 12.",
                Hint = "Abstract members are filled in with override, exactly like virtual ones. The wolf shows the shape.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Bear(string name) : Monster(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Just a semicolon",
                Prompt = "The compiler says **CS0500**: 'Monster.Attack()' cannot declare a body because it is marked abstract. Fix the declaration. The program should print `Grey wolf hits for 8.`",
                StarterCode = """
                    Monster foe = new Wolf("Grey wolf");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack() => 0;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }
                    """,
                ExpectedOutput = "Grey wolf hits for 8.",
                MustContain = ["public abstract int Attack();"],
                Hint = "An abstract member is a promise with no code. End it straight after the parameter list.",
                Solution = """
                    Monster foe = new Wolf("Grey wolf");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Beasts drop pelts",
                Prompt = "Wolves and bears both drop a pelt, and both copy the same `Loot` override. Add an abstract class `Beast` between `Monster` and them: it overrides `Loot` once and leaves `Attack` abstract. Then make `Wolf` and `Bear` derive from `Beast`, keeping only their `Attack`. The program should print `Grey wolf: 8 damage, drops a pelt` and `Cave bear: 12 damage, drops a pelt`.",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage, drops {foe.Loot()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();

                        public abstract string Loot();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;

                        public override string Loot() => "a pelt";
                    }

                    class Bear(string name) : Monster(name)
                    {
                        public override int Attack() => 12;

                        public override string Loot() => "a pelt";
                    }
                    """,
                ExpectedOutput = "Grey wolf: 8 damage, drops a pelt\nCave bear: 12 damage, drops a pelt",
                MustContain = ["abstract class Beast", "class Wolf(string name) : Beast(name)", "class Bear(string name) : Beast(name)"],
                Hint = "abstract class Beast(string name) : Monster(name) can override Loot without overriding Attack, because it's abstract itself.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage, drops {foe.Loot()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();

                        public abstract string Loot();
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public override string Loot() => "a pelt";
                    }

                    class Wolf(string name) : Beast(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Bear(string name) : Beast(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two kinds of quest",
                Prompt = """
                    `Quest` is finished. Write two classes that derive from it:

                    - `KillQuest(string title, string target, int count)`: its goal is `Defeat 5 wolves` (using the target and count), and its reward is 8 gold per kill.
                    - `DeliveryQuest(string title, string item, string place)`: its goal is `Take the sealed letter to Millbrook`, and its reward is always 25 gold.

                    The program should print `Wolves at the gate: Defeat 5 wolves (40 gold)` and `A letter home: Take the sealed letter to Millbrook (25 gold)`.
                    """,
                StarterCode = """
                    Quest[] journal = [new KillQuest("Wolves at the gate", "wolves", 5), new DeliveryQuest("A letter home", "sealed letter", "Millbrook")];
                    foreach (var quest in journal)
                    {
                        Console.WriteLine(quest.Summary());
                    }

                    abstract class Quest(string title)
                    {
                        public string Title { get; } = title;

                        public abstract int Reward { get; }

                        public abstract string Goal();

                        public string Summary() => $"{Title}: {Goal()} ({Reward} gold)";
                    }

                    // Write KillQuest and DeliveryQuest here.
                    """,
                ExpectedOutput = "Wolves at the gate: Defeat 5 wolves (40 gold)\nA letter home: Take the sealed letter to Millbrook (25 gold)",
                MustContain = ["override string Goal()", "override int Reward"],
                MustNotContain = ["40"],
                Hint = "Use primary constructors: class KillQuest(string title, string target, int count) : Quest(title). Each class needs two overrides: Goal() and Reward.",
                Solution = """
                    Quest[] journal = [new KillQuest("Wolves at the gate", "wolves", 5), new DeliveryQuest("A letter home", "sealed letter", "Millbrook")];
                    foreach (var quest in journal)
                    {
                        Console.WriteLine(quest.Summary());
                    }

                    abstract class Quest(string title)
                    {
                        public string Title { get; } = title;

                        public abstract int Reward { get; }

                        public abstract string Goal();

                        public string Summary() => $"{Title}: {Goal()} ({Reward} gold)";
                    }

                    class KillQuest(string title, string target, int count) : Quest(title)
                    {
                        private const int GoldPerKill = 8;

                        public override int Reward => count * GoldPerKill;

                        public override string Goal() => $"Defeat {count} {target}";
                    }

                    class DeliveryQuest(string title, string item, string place) : Quest(title)
                    {
                        public override int Reward => 25;

                        public override string Goal() => $"Take the {item} to {place}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing up there",
                Prompt = "The wolf's `Attack` calls `base.Attack()`, but `Monster.Attack` is abstract, so there's nothing to call: **CS0205**. A wolf hits for 8, so return that directly. The alpha's `base.Attack()` is fine, because `Wolf`'s version has a body. The program should print `Grey wolf: 8` and `Old Grim: 12`.",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Alpha("Old Grim")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => base.Attack() + 8;
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }
                    """,
                ExpectedOutput = "Grey wolf: 8\nOld Grim: 12",
                MustNotContain = ["12"],
                Hint = "Only one base call is the problem: the one whose base version has no body.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Alpha("Old Grim")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A spellbook",
                Prompt = """
                    Write three classes so this program runs unchanged:

                    - `Ability` is abstract. It has get-only `string Name` and `int Cost`, set by a protected constructor; an abstract method `Effect(int level)` that returns a string; and an ordinary method `Describe(int level)` that returns text like `Fireball (12 mana): deals 35 damage`, using `Effect`.
                    - `Fireball` costs 12 mana. Its effect is `deals N damage`, where N is 20 + 3 × level.
                    - `Mend` costs 8 mana. Its effect is `heals N health`, where N is 15 + 2 × level.

                    The program should print `Fireball (12 mana): deals 35 damage` and `Mend (8 mana): heals 25 health`.
                    """,
                StarterCode = """
                    Ability[] spellbook = [new Fireball(), new Mend()];
                    var level = 5;
                    foreach (var ability in spellbook)
                    {
                        Console.WriteLine(ability.Describe(level));
                    }

                    // Write Ability, Fireball and Mend here.
                    """,
                ExpectedOutput = "Fireball (12 mana): deals 35 damage\nMend (8 mana): heals 25 health",
                MustContain = ["abstract class Ability", "abstract string Effect(int level);"],
                MustNotContain = ["35", "25"],
                Hint = "Fireball and Mend have parameterless constructors that call : base(\"Fireball\", 12) and so on. Effect can be protected, since only Describe calls it.",
                Solution = """
                    Ability[] spellbook = [new Fireball(), new Mend()];
                    var level = 5;
                    foreach (var ability in spellbook)
                    {
                        Console.WriteLine(ability.Describe(level));
                    }

                    abstract class Ability
                    {
                        public string Name { get; }
                        public int Cost { get; }

                        protected Ability(string name, int cost)
                        {
                            Name = name;
                            Cost = cost;
                        }

                        public string Describe(int level) => $"{Name} ({Cost} mana): {Effect(level)}";

                        protected abstract string Effect(int level);
                    }

                    class Fireball : Ability
                    {
                        public Fireball() : base("Fireball", 12)
                        {
                        }

                        protected override string Effect(int level) => $"deals {20 + level * 3} damage";
                    }

                    class Mend : Ability
                    {
                        public Mend() : base("Mend", 8)
                        {
                        }

                        protected override string Effect(int level) => $"heals {15 + level * 2} health";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.6.d1",
                Prompt = "This should print `Grey wolf hits for 8.` The compiler says **CS0144**: Cannot create an instance of the abstract type or interface 'Monster'.",
                BrokenCode = """
                    Monster foe = new Monster("Grey wolf");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }
                    """,
                ExpectedOutput = "Grey wolf hits for 8.",
                Hint = "The variable can stay a Monster. What kind of object should actually be created?",
                Solution = """
                    Monster foe = new Wolf("Grey wolf");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.6.d2",
                Prompt = "This should print `Old bones hits for 6.` The compiler says **CS0513**: 'Monster.Attack()' is abstract but it is contained in non-abstract type 'Monster'.",
                BrokenCode = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override int Attack() => 6;
                    }
                    """,
                ExpectedOutput = "Old bones hits for 6.",
                Hint = "A class that could be created can't have a member with no body. Should Monster be creatable?",
                Solution = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name} hits for {foe.Attack()}.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override int Attack() => 6;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does abstract on a class mean?",
                null,
                ["It can't be created with new; only classes derived from it can be", "It has no members", "It can't be used as a variable's type", "It can't have a constructor"],
                0,
                "An abstract class is a shared base, not a finished thing. You can still declare Monster variables and arrays."),
            new QuizQuestion(
                "Which line declares an abstract method correctly?",
                null,
                ["public abstract int Attack();", "public abstract int Attack() { }", "public abstract int Attack() => 0;", "abstract public int Attack;"],
                0,
                "An abstract method has a signature and a semicolon, with no body. A body gives CS0500."),
            new QuizQuestion(
                "A concrete class derives from an abstract one but doesn't override one of its abstract members. What happens?",
                null,
                ["Error CS0534", "It compiles, and the member returns a default value", "It compiles, but crashes when the member is called", "Warning CS0114"],
                0,
                "Every object that can exist must have every abstract member filled in, so the compiler checks it."),
            new QuizQuestion(
                "What's the difference between a virtual member and an abstract one?",
                null,
                ["A virtual member has a default body that may be overridden; an abstract one has none and must be", "There's no difference", "Abstract members can't be overridden", "Virtual members must be overridden; abstract ones may be"],
                0,
                "Use virtual when there's a sensible default and abstract when there isn't."),
            new QuizQuestion(
                "Can an abstract class have a constructor?",
                null,
                ["Yes, and it runs when a derived object is created", "No, because it can't be created", "Only a private one", "Only if it has no abstract members"],
                0,
                "Derived constructors call it through : base(...). It's usually protected, since only the family can use it anyway."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.6.c1", "What is an abstract class?", "A class that can't be created with new (CS0144). It exists to be derived from, and can still be used as a variable or array type."),
            new RecapCard("2.6.6.c2", "What is an abstract member?", "A member with no body, like public abstract int Attack(); Every concrete derived class must override it (CS0534)."),
            new RecapCard("2.6.6.c3", "When do you choose abstract over virtual?", "When there's no sensible default. Virtual members have a body that derived classes may replace; abstract ones make them supply their own."),
            new RecapCard("2.6.6.c4", "Why can't an override call base.Attack() when Attack is abstract?", "Because the base version has no body, so there's nothing to call: CS0205."),
        ],
    };

    private static LessonContent SealedClassesAndMembers() => new()
    {
        LessonId = "2.6.7",
        Concept = """
            Inheritance lets other classes build on yours. Sometimes you need to say "no further". The **`sealed`** keyword does that, for a whole class or for a single override.

            **A sealed class** can't be derived from:

            ```
            sealed class Potion(string name) : Item(name)
            {
            }

            class GreaterPotion(string name) : Potion(name)   // CS0509
            {
            }
            ```

            Everything else about a sealed class is normal. You can create it, store it in a base-class variable and call its overrides. It can derive from another class itself. It's just the end of its branch.

            **A sealed override** stops one member being overridden any further down, while the class stays open:

            ```
            abstract class Undead(string name) : Monster(name)
            {
                public sealed override bool CanFlee => false;
            }
            ```

            Skeletons and liches can still derive from `Undead` and override anything else, but the rule "the undead never flee" can't be undone by any of them (**CS0239**). Only overrides can be sealed: `sealed` on any other member is error **CS0238**.

            **An everyday picture.** A guild's charter is sealed with wax: anyone may read it and act on it, but nobody adds clauses. A sealed override is one clause stamped "no branch may change this", while the rest of the charter stays open for local rules.

            **Why seal?**

            - **Inheritance is a promise.** If others may derive from your class, every protected member and every virtual call becomes part of a contract you have to keep (lesson 2.6.10 shows how that goes wrong). A class not designed for inheritance should say so.
            - **Rules stay rules.** A sealed override guarantees a design rule, like undead never fleeing, holds for every class below it.
            - **A small speed bonus.** When the runtime knows a class can't have subclasses, it can sometimes call its methods directly instead of looking them up.

            **Seal by default.** Many professional teams seal every class unless it's meant to be a base class. Removing `sealed` later breaks nobody. Adding it later breaks everyone who derived from you. The .NET library follows the same idea: `string` is sealed, so code that receives a string knows exactly how it behaves.

            **One more rule.** A sealed class can't declare a brand-new `virtual` member, because nothing could ever override it (**CS0549**). Overrides of inherited members are fine.

            **The errors to know:**

            - **CS0509**: 'GreaterPotion': cannot derive from sealed type 'Potion'.
            - **CS0239**: cannot override inherited member 'Undead.CanFlee' because it is sealed.
            - **CS0238**: 'Hero.Describe()' cannot be sealed because it is not an override.
            - **CS0549**: 'Potion.Effect()' is a new virtual member in sealed type 'Potion'.
            """,
        UnderTheHood = """
            **Flags in the metadata.** A sealed class carries a `sealed` flag. The compiler refuses to derive from it, and the runtime would refuse to load a class that tried. A sealed override is marked `final` in IL: it still sits in its slot in the method table (lesson 2.6.4), but no class below may put another method there.

            **Devirtualisation.** A virtual call normally means a lookup at run time. But if the variable's type is a sealed class, the JIT compiler knows the object can't be anything more derived, so it knows exactly which method will run. It can then call that method directly, and often inline it, copying its body into the caller. The saving is small, but it's free.

            **Static classes are sealed too.** A `static class` (lesson 2.5.2) compiles to a class marked both `abstract` and `sealed`: it can't be created and can't be derived from. That's how the runtime enforces "only static members". You can't write `abstract sealed` yourself in C# (CS0418); `static` is the way to say it.

            **Why `string` is sealed.** Strings are used everywhere: as dictionary keys, file paths, passwords. If you could derive from `string`, someone could pass in a "string" whose methods lied, for example one that changed after you checked it. Sealing it means every string behaves exactly like every other, and the runtime can optimise it heavily.
            """,
        Examples =
        [
            new WorkedExample(
                "A sealed class is still a normal class",
                """
                Item[] bag = [new Potion("Red potion", 2), new Item("Torch", 1)];
                foreach (var item in bag)
                {
                    Console.WriteLine(item.Describe());
                }

                class Item(string name, int value)
                {
                    public string Name { get; } = name;
                    public int Value { get; } = value;

                    public virtual string Describe() => $"{Name}, worth {Value} gold";
                }

                sealed class Potion(string name, int value) : Item(name, value)
                {
                    public override string Describe() => base.Describe() + ", drink to heal";
                }
                """,
                """
                This prints `Red potion, worth 2 gold, drink to heal` and `Torch, worth 1 gold`.

                - `Potion` is sealed, but it derives from `Item`, overrides `Describe`, calls `base`, and sits in an `Item[]` like any other item.
                - The only thing you can't do is derive from it.

                Try adding `class GreaterPotion(string name, int value) : Potion(name, value)` with an empty body. You'll get CS0509.
                """),
            new WorkedExample(
                "Sealing one rule",
                """
                Monster[] foes = [new Skeleton("Old bones"), new Lich("The Pale King")];
                foreach (var foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: can flee: {foe.CanFlee}, {foe.Describe()}");
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual bool CanFlee => true;

                    public virtual string Describe() => "a monster";
                }

                abstract class Undead(string name) : Monster(name)
                {
                    public sealed override bool CanFlee => false;
                }

                class Skeleton(string name) : Undead(name)
                {
                    public override string Describe() => "rattling bones";
                }

                class Lich(string name) : Undead(name)
                {
                    public override string Describe() => "a crowned corpse";
                }
                """,
                """
                This prints `Old bones: can flee: False, rattling bones` and `The Pale King: can flee: False, a crowned corpse`.

                - `Undead` overrides `CanFlee` and seals it in the same declaration: `sealed override`.
                - `Skeleton` and `Lich` are free to override `Describe`, because that wasn't sealed.
                - Neither can make the undead flee. That rule is decided once, in one place.

                Try adding `public override bool CanFlee => true;` to `Lich`. That's CS0239.
                """),
            new WorkedExample(
                "Seal the leaves of the tree",
                """
                Monster[] foes = [new Wolf("Grey wolf"), new Alpha("Old Grim"), new Bear("Cave bear")];
                foreach (var foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: {foe.Attack()} damage");
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract int Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override int Attack() => 8;
                }

                sealed class Alpha(string name) : Wolf(name)
                {
                    public override int Attack() => base.Attack() + 4;
                }

                sealed class Bear(string name) : Monster(name)
                {
                    public override int Attack() => 12;
                }
                """,
                """
                This prints `Grey wolf: 8 damage`, `Old Grim: 12 damage` and `Cave bear: 12 damage`.

                Picture the classes as a tree. `Monster` is the trunk, abstract because it's an idea. `Wolf` is a branch, because `Alpha` grows from it. `Alpha` and `Bear` are leaves: nothing derives from them, so they're sealed.

                - `Wolf` can't be sealed while `Alpha` derives from it.
                - If one day you need a `CaveBearCub`, you'd remove `sealed` from `Bear` on purpose. That breaks nobody.

                Try sealing `Wolf`. The compiler reports CS0509 on `Alpha`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var cub = new Cub("Small bear");
                Console.WriteLine(cub.Name);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                sealed class Bear(string name) : Monster(name)
                {
                }

                class Cub(string name) : Bear(name)
                {
                }
                """,
                "What happens?",
                ["Error CS0509, because Bear is sealed", "It prints Small bear", "Error CS0239, because Name is sealed", "It compiles, but crashes when the cub is created"],
                0,
                "A sealed class is the end of its branch. Nothing can derive from it."),
            new PredictQuestion(
                """
                Monster foe = new Lich("The Pale King");
                Console.WriteLine(foe.CanFlee);

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual bool CanFlee => true;
                }

                abstract class Undead(string name) : Monster(name)
                {
                    public sealed override bool CanFlee => false;
                }

                class Lich(string name) : Undead(name)
                {
                    public override bool CanFlee => true;
                }
                """,
                "What happens?",
                ["Error CS0239, because Undead sealed CanFlee", "It prints True", "It prints False", "Error CS0509, because Undead is sealed"],
                0,
                "Undead itself isn't sealed, so Lich may derive from it. But the CanFlee override is sealed, so Lich can't override it again."),
            new PredictQuestion(
                """
                Console.WriteLine(new Hero().Describe());

                class Hero
                {
                    public sealed string Describe() => "A hero";
                }
                """,
                "What happens?",
                ["Error CS0238, because only an override can be sealed", "It prints A hero", "Warning CS0109, and it prints A hero", "Error CS0509, because Hero is sealed"],
                0,
                "A non-virtual member already can't be overridden, so sealed has nothing to stop. The compiler rejects it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Seal the potion",
                Prompt = "Nothing derives from `Potion`, and it wasn't designed to be a base class. Seal it. The output stays `Red potion, worth 2 gold, drink to heal`.",
                StarterCode = """
                    Item potion = new Potion("Red potion", 2);
                    Console.WriteLine(potion.Describe());

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public virtual string Describe() => $"{Name}, worth {Value} gold";
                    }

                    class Potion(string name, int value) : Item(name, value)
                    {
                        public override string Describe() => base.Describe() + ", drink to heal";
                    }
                    """,
                ExpectedOutput = "Red potion, worth 2 gold, drink to heal",
                MustContain = ["sealed class Potion"],
                Hint = "sealed goes in front of class, just like abstract.",
                Solution = """
                    Item potion = new Potion("Red potion", 2);
                    Console.WriteLine(potion.Describe());

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public virtual string Describe() => $"{Name}, worth {Value} gold";
                    }

                    sealed class Potion(string name, int value) : Item(name, value)
                    {
                        public override string Describe() => base.Describe() + ", drink to heal";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The undead never flee",
                Prompt = "Someone made skeletons flee, breaking the rule that the undead never do. Seal the override of `CanFlee` in `Undead` so no undead class can change it, then delete the skeleton's override, which no longer compiles. The program should print `Old bones: can flee: False`.",
                StarterCode = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name}: can flee: {foe.CanFlee}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public override bool CanFlee => false;
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                        public override bool CanFlee => true;
                    }
                    """,
                ExpectedOutput = "Old bones: can flee: False",
                MustContain = ["public sealed override bool CanFlee"],
                MustNotContain = ["override bool CanFlee => true"],
                Hint = "sealed goes before override in Undead. The compiler then reports CS0239 on the skeleton's override.",
                Solution = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name}: can flee: {foe.CanFlee}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public sealed override bool CanFlee => false;
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Find another branch",
                Prompt = "The compiler says **CS0509**: 'Juggernaut': cannot derive from sealed type 'Guardian'. `Guardian` is sealed on purpose, so leave it. Make `Juggernaut` derive from `Hero` instead. The program should print `Bram the guardian` and `Hulda the juggernaut`.",
                StarterCode = """
                    Hero[] party = [new Guardian("Bram"), new Juggernaut("Hulda")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Describe();
                    }

                    sealed class Guardian(string name) : Hero(name)
                    {
                        public override string Describe() => $"{Name} the guardian";
                    }

                    class Juggernaut(string name) : Guardian(name)
                    {
                        public override string Describe() => $"{Name} the juggernaut";
                    }
                    """,
                ExpectedOutput = "Bram the guardian\nHulda the juggernaut",
                MustContain = ["sealed class Guardian", "class Juggernaut(string name) : Hero(name)"],
                Hint = "Only the base class in Juggernaut's header needs to change.",
                Solution = """
                    Hero[] party = [new Guardian("Bram"), new Juggernaut("Hulda")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Describe();
                    }

                    sealed class Guardian(string name) : Hero(name)
                    {
                        public override string Describe() => $"{Name} the guardian";
                    }

                    sealed class Juggernaut(string name) : Hero(name)
                    {
                        public override string Describe() => $"{Name} the juggernaut";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Unseal for a reason",
                Prompt = "You now need a greater potion that heals twice as much as a potion. Remove `sealed` from `Potion`, make `Heals` virtual, and write a sealed `GreaterPotion` that derives from `Potion` and overrides `Heals` using `base.Heals`. The program should print `Red potion heals 30` and `Crimson draught heals 60`.",
                StarterCode = """
                    Potion[] belt = [new Potion("Red potion"), new GreaterPotion("Crimson draught")];
                    foreach (var potion in belt)
                    {
                        Console.WriteLine($"{potion.Name} heals {potion.Heals}");
                    }

                    sealed class Potion(string name)
                    {
                        public string Name { get; } = name;

                        public int Heals => 30;
                    }

                    // Write GreaterPotion here.
                    """,
                ExpectedOutput = "Red potion heals 30\nCrimson draught heals 60",
                MustContain = ["class GreaterPotion", "base.Heals"],
                MustNotContain = ["sealed class Potion", "60"],
                Hint = "Three small changes: delete sealed, add virtual, then write the new class with an override that doubles base.Heals.",
                Solution = """
                    Potion[] belt = [new Potion("Red potion"), new GreaterPotion("Crimson draught")];
                    foreach (var potion in belt)
                    {
                        Console.WriteLine($"{potion.Name} heals {potion.Heals}");
                    }

                    class Potion(string name)
                    {
                        public string Name { get; } = name;

                        public virtual int Heals => 30;
                    }

                    sealed class GreaterPotion(string name) : Potion(name)
                    {
                        public override int Heals => base.Heals * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The oath is sealed",
                Prompt = "The compiler says **CS0239**: `Paladin.Oath` cannot override `Knight.Oath` because it is sealed. Every knight's oath is to the crown, so leave `Knight` alone. Delete the paladin's `Oath` override and override `Title` instead, returning `Paladin`. The program should print `Tova the Paladin, sworn to the crown`.",
                StarterCode = """
                    Hero tova = new Paladin("Tova");
                    Console.WriteLine(tova.Describe());

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Title => "Hero";

                        public virtual string Oath => "no one";

                        public string Describe() => $"{Name} the {Title}, sworn to {Oath}";
                    }

                    class Knight(string name) : Hero(name)
                    {
                        public override string Title => "Knight";

                        public sealed override string Oath => "the crown";
                    }

                    class Paladin(string name) : Knight(name)
                    {
                        public override string Oath => "the dawn";
                    }
                    """,
                ExpectedOutput = "Tova the Paladin, sworn to the crown",
                MustContain = ["public sealed override string Oath"],
                MustNotContain = ["the dawn"],
                Hint = "Knight overrides Title but didn't seal it, so Paladin may override it again.",
                Solution = """
                    Hero tova = new Paladin("Tova");
                    Console.WriteLine(tova.Describe());

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Title => "Hero";

                        public virtual string Oath => "no one";

                        public string Describe() => $"{Name} the {Title}, sworn to {Oath}";
                    }

                    class Knight(string name) : Hero(name)
                    {
                        public override string Title => "Knight";

                        public sealed override string Oath => "the crown";
                    }

                    class Paladin(string name) : Knight(name)
                    {
                        public override string Title => "Paladin";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Seal every leaf",
                Prompt = "Seal every class that nothing derives from, and only those. Abstract classes can't be sealed, and a class with children can't be either. The output stays the same: `Grey wolf: 8 damage`, `Old Grim: 12 damage` and `Cave bear: 12 damage`.",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Alpha("Old Grim"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                        public override int Attack() => 8;
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }

                    class Bear(string name) : Beast(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
                ExpectedOutput = "Grey wolf: 8 damage\nOld Grim: 12 damage\nCave bear: 12 damage",
                MustContain = ["sealed class Alpha", "sealed class Bear"],
                MustNotContain = ["sealed class Wolf"],
                Hint = "Draw the tree: which classes have nothing hanging below them? If you seal one too many, the compiler tells you with CS0509 or CS0418.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Alpha("Old Grim"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                        public override int Attack() => 8;
                    }

                    sealed class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }

                    sealed class Bear(string name) : Beast(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Virtual for nobody",
                Prompt = "The compiler says **CS0549**: 'Potion.Effect()' is a new virtual member in sealed type 'Potion'. Nothing can ever override it, so make `Effect` an ordinary method and keep the class sealed. The program should print `Red potion: restores 30 health`.",
                StarterCode = """
                    var potion = new Potion("Red potion");
                    Console.WriteLine($"{potion.Name}: {potion.Effect()}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Potion(string name) : Item(name)
                    {
                        public virtual string Effect() => "restores 30 health";
                    }
                    """,
                ExpectedOutput = "Red potion: restores 30 health",
                MustContain = ["sealed class Potion", "public string Effect()"],
                Hint = "virtual invites derived classes to override, but a sealed class can't have any.",
                Solution = """
                    var potion = new Potion("Red potion");
                    Console.WriteLine($"{potion.Name}: {potion.Effect()}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Potion(string name) : Item(name)
                    {
                        public string Effect() => "restores 30 health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Lock the rules, keep the flavour",
                Prompt = """
                    `Monster` and the top-level code are finished. Write four classes:

                    - `Undead`, abstract, derives from `Monster` and seals `CanFlee` as `false`: the undead never flee.
                    - `Beast`, abstract, derives from `Monster` and seals `Loot` as `a pelt`: beasts never drop coins.
                    - `Skeleton`, sealed, derives from `Undead` and drops `bone dust`.
                    - `Wolf`, sealed, derives from `Beast` and changes nothing else.

                    The program should print `Old bones: flees False, drops bone dust` and `Grey wolf: flees True, drops a pelt`.
                    """,
                StarterCode = """
                    Monster[] foes = [new Skeleton("Old bones"), new Wolf("Grey wolf")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: flees {foe.CanFlee}, drops {foe.Loot}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;

                        public virtual string Loot => "a few coins";
                    }

                    // Write Undead, Beast, Skeleton and Wolf here.
                    """,
                ExpectedOutput = "Old bones: flees False, drops bone dust\nGrey wolf: flees True, drops a pelt",
                MustContain = ["sealed override bool CanFlee", "sealed override string Loot", "sealed class Skeleton", "sealed class Wolf"],
                Hint = "Each middle class has one sealed override. The skeleton overrides Loot, which Undead left open; the wolf needs no members at all.",
                Solution = """
                    Monster[] foes = [new Skeleton("Old bones"), new Wolf("Grey wolf")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: flees {foe.CanFlee}, drops {foe.Loot}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;

                        public virtual string Loot => "a few coins";
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public sealed override bool CanFlee => false;
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public sealed override string Loot => "a pelt";
                    }

                    sealed class Skeleton(string name) : Undead(name)
                    {
                        public override string Loot => "bone dust";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.7.d1",
                Prompt = "This should print `Old bones: can flee: False`. The compiler says **CS0238**: 'Undead.CanFlee' cannot be sealed because it is not an override.",
                BrokenCode = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name}: can flee: {foe.CanFlee}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public sealed bool CanFlee => false;
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }
                    """,
                ExpectedOutput = "Old bones: can flee: False",
                Hint = "sealed only works together with another keyword that replaces the inherited member.",
                Solution = """
                    Monster foe = new Skeleton("Old bones");
                    Console.WriteLine($"{foe.Name}: can flee: {foe.CanFlee}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool CanFlee => true;
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public sealed override bool CanFlee => false;
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.7.d2",
                Prompt = "Packs now have alphas, which build on wolves. This should print `Old Grim: 12 damage`, but the compiler says **CS0509**: 'Alpha': cannot derive from sealed type 'Wolf'.",
                BrokenCode = """
                    Monster foe = new Alpha("Old Grim");
                    Console.WriteLine($"{foe.Name}: {foe.Attack()} damage");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    sealed class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    sealed class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }
                    """,
                ExpectedOutput = "Old Grim: 12 damage",
                Hint = "Wolf was a leaf when it was sealed. Now something grows from it. Which class should stay sealed?",
                Solution = """
                    Monster foe = new Alpha("Old Grim");
                    Console.WriteLine($"{foe.Name}: {foe.Attack()} damage");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override int Attack() => 8;
                    }

                    sealed class Alpha(string name) : Wolf(name)
                    {
                        public override int Attack() => base.Attack() + 4;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does sealed on a class do?",
                null,
                ["No class can derive from it", "It can't be created with new", "Its members can't be called", "It can't derive from another class"],
                0,
                "A sealed class is the end of its branch. It can still be created, derive from a base class and override members."),
            new QuizQuestion(
                "What does this line in Undead do?",
                "public sealed override bool CanFlee => false;",
                ["Overrides CanFlee and stops classes below Undead overriding it again", "Seals the whole Undead class", "Hides CanFlee from Monster", "Makes CanFlee impossible to read"],
                0,
                "A sealed override replaces the member and locks it for every class further down. The class itself stays open."),
            new QuizQuestion(
                "Which members can be marked sealed?",
                null,
                ["Only overrides", "Any public member", "Only virtual members", "Only abstract members"],
                0,
                "sealed stops further overriding, so it only makes sense on an override. On any other member it's CS0238."),
            new QuizQuestion(
                "Why do many teams seal classes by default?",
                null,
                ["Removing sealed later breaks nobody, but adding it later breaks every class that derived", "Sealed classes use less memory", "Sealed classes can't contain bugs", "The compiler requires it"],
                0,
                "Being a base class is a commitment. Sealing keeps that commitment off until you decide to make it."),
            new QuizQuestion(
                "Which of these .NET types is sealed?",
                null,
                ["string", "object", "Exception", "Attribute"],
                0,
                "string is sealed, so every string behaves the same. object and Exception are designed to be derived from, and Attribute is abstract."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.7.c1", "What does a sealed class prevent?", "Any class deriving from it (CS0509). It can still be created, derive from another class and override members."),
            new RecapCard("2.6.7.c2", "What does a sealed override do?", "Replaces an inherited member and stops classes further down overriding it again (CS0239), while the class stays open."),
            new RecapCard("2.6.7.c3", "Why seal classes by default?", "Being a base class is a promise. Unsealing later breaks nobody; sealing later breaks every derived class."),
            new RecapCard("2.6.7.c4", "What does CS0238 mean?", "You wrote sealed on a member that isn't an override. Only overrides can be sealed."),
        ],
    };

    private static LessonContent CovariantReturnTypes() => new()
    {
        LessonId = "2.6.8",
        Concept = """
            An override normally has exactly the same signature as the member it replaces. There's one useful exception: an override may return a **more specific type** than the base member does. That's called a **covariant return type**, and C# has allowed it since C# 9.

            **The problem it solves.** Say every monster can be cloned, so an encounter can spawn a second one:

            ```
            class Monster(string name)
            {
                public string Name { get; } = name;

                public virtual Monster Clone() => new Monster(Name);
            }
            ```

            A wolf's clone is obviously a wolf. But if the override had to return `Monster`, code holding a wolf would get back a plain `Monster` variable, and `twin.Pelts` would be CS1061. With a covariant return, the wolf says so:

            ```
            class Wolf(string name, int pelts) : Monster(name)
            {
                public int Pelts { get; } = pelts;

                public override Wolf Clone() => new Wolf(Name, Pelts);
            }
            ```

            Now `Wolf twin = wolf.Clone();` compiles, and `twin.Pelts` works.

            **Why it's safe.** The base class promised "Clone returns a monster". A wolf *is* a monster, so returning a wolf keeps that promise, and adds a stronger one for anyone who knows they have a wolf. "Covariant" means the return type varies in the same direction as the class: a more specific class gives a more specific result.

            **An everyday picture.** A guild of smiths promises: "bring us a job and we'll return a weapon". The swordsmith down the road is a member of the guild, so she keeps that promise, but she goes further: "you'll get a sword". Customers who only know the guild get a weapon. Customers who know they're at the swordsmith can count on a sword.

            **The variable still decides what the compiler knows.** Call `Clone()` through a `Monster` variable, and the result is typed `Monster`, even though the object made is a wolf. Only a call through a `Wolf` variable sees the `Wolf` return type.

            **The rules.**

            - It works for overriding methods and **read-only** properties (a getter with no setter).
            - The new return type must be a class derived from the original one: a wolf for a monster, a weapon for an item. Anything else is **CS0508**.
            - Value types don't count. An override can't turn `object` into `int`.
            - Further overrides must return the same type again or something more specific still.

            Before C# 9, the override had to return exactly the base type, and callers had to convert the result themselves with a cast (unit 2.7). You'll still see that in older code.

            **The error to know:**

            - **CS0508**: 'Wolf.Clone()': return type must be 'Monster' to match overridden member 'Monster.Clone()'. The type you return isn't derived from the original.
            """,
        UnderTheHood = """
            **Same slot, new signature.** An override normally reuses the base method's slot in the method table (lesson 2.6.4), and before C# 9 that required an identical signature. For a covariant override, the compiler emits a method with the more specific return type, plus an explicit note in the metadata saying "this method overrides `Monster.Clone`". The runtime reads that note and puts the method into the base method's slot. Support for this was added to the runtime in .NET 5, so the feature isn't available on the older .NET Framework.

            **Why only reference types.** A reference to a wolf is already a perfectly good reference to a monster: same bits, same object. So a caller that expects a `Monster` can use the returned wolf without any conversion. An `int` is different: turning it into an `object` means boxing it, which creates a new object (unit 2.9). The runtime can't do that silently inside a virtual call, so value types are excluded.

            **Why only read-only properties.** A setter takes a value *in*. If `Quest.Reward` had a setter typed `Item`, callers could set any item. Narrowing it to `Weapon` in a derived class would break callers who set a potion. Inputs can't safely get more specific, only outputs can. (The idea of types varying in different directions comes back with generics, in lesson 2.14.7.)

            **The call site.** The compiler picks the return type from the member it binds to, and that depends on the variable's type. Through a `Wolf` variable it binds to `Wolf.Clone` and knows the result is a wolf. Through a `Monster` variable it binds to `Monster.Clone`, and at run time the virtual call still reaches the wolf's code: the object made is a wolf either way.
            """,
        Examples =
        [
            new WorkedExample(
                "Cloning a monster",
                """
                var wolf = new Wolf("Grey wolf", pelts: 2);
                Wolf twin = wolf.Clone();
                Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                Monster foe = wolf;
                Monster copy = foe.Clone();
                Console.WriteLine(copy.Name);

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual Monster Clone() => new Monster(Name);
                }

                class Wolf(string name, int pelts) : Monster(name)
                {
                    public int Pelts { get; } = pelts;

                    public override Wolf Clone() => new Wolf(Name, Pelts);
                }
                """,
                """
                This prints `Grey wolf with 2 pelts` and then `Grey wolf`.

                - `Monster.Clone` returns a `Monster`. `Wolf.Clone` overrides it but returns a `Wolf`, which is allowed because a wolf is a monster.
                - `wolf.Clone()` is called through a `Wolf` variable, so the compiler knows the result is a wolf, and `twin.Pelts` works.
                - `foe.Clone()` is called through a `Monster` variable, so the result is typed `Monster`. The object really is a wolf, made by the wolf's override, but this variable only lets you use monster members.

                Try writing `Console.WriteLine(copy.Pelts);`. That's CS1061: the object has pelts, but the variable doesn't know.
                """),
            new WorkedExample(
                "A quest with a more specific reward",
                """
                var hunt = new HuntQuest();
                Weapon prize = hunt.Reward;
                Console.WriteLine($"{hunt.Title}: {prize.Name}, {prize.Damage} damage");

                Quest quest = hunt;
                Console.WriteLine($"Journal: {quest.Title} pays {quest.Reward.Name}");

                class Item(string name)
                {
                    public string Name { get; } = name;
                }

                class Weapon(string name, int damage) : Item(name)
                {
                    public int Damage { get; } = damage;
                }

                abstract class Quest
                {
                    public abstract string Title { get; }

                    public abstract Item Reward { get; }
                }

                class HuntQuest : Quest
                {
                    private static readonly Weapon Bow = new("Hunter's bow", 11);

                    public override string Title => "The red stag";

                    public override Weapon Reward => Bow;
                }
                """,
                """
                This prints `The red stag: Hunter's bow, 11 damage` and `Journal: The red stag pays Hunter's bow`.

                - Every quest has a reward, and in general a reward is just an `Item`.
                - A hunting quest always pays out a weapon, so its override of the read-only `Reward` property says `Weapon`.
                - Code that knows it has a hunt can read `prize.Damage`. The journal, which works with any `Quest`, still sees an `Item`, and that's all it needs.

                Try adding `{ get; set; }` to the base property instead of `{ get; }`. The covariant override stops compiling, because a setter would have to accept any item.
                """),
            new WorkedExample(
                "Chaining upgrades",
                """
                var bolt = new Firebolt(rank: 1);
                Firebolt stronger = bolt.Upgrade().Upgrade();
                Console.WriteLine($"{stronger.Name} rank {stronger.Rank}: {stronger.Damage} damage");

                abstract class Ability(string name, int rank)
                {
                    public string Name { get; } = name;
                    public int Rank { get; } = rank;

                    public abstract Ability Upgrade();
                }

                class Firebolt(int rank) : Ability("Firebolt", rank)
                {
                    public int Damage => 18 + Rank * 6;

                    public override Firebolt Upgrade() => new Firebolt(Rank + 1);
                }
                """,
                """
                This prints `Firebolt rank 3: 36 damage`.

                - Every ability can be upgraded to the next rank, so `Ability` declares an abstract `Upgrade`.
                - `Firebolt` overrides an *abstract* member here, and covariance works the same way: it returns a `Firebolt`.
                - Because `bolt.Upgrade()` is typed `Firebolt`, you can call `.Upgrade()` on the result again, and then read `Damage`, which only firebolts have.

                Rank 3 deals 18 + 3 × 6 = 36. Try changing the override's return type back to `Ability`. Then `bolt.Upgrade().Upgrade()` is only known to be an `Ability`, and storing it in a `Firebolt` variable fails with CS0266.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey wolf", 2);
                var copy = foe.Clone();
                Console.WriteLine(copy.Pelts);

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual Monster Clone() => new Monster(Name);
                }

                class Wolf(string name, int pelts) : Monster(name)
                {
                    public int Pelts { get; } = pelts;

                    public override Wolf Clone() => new Wolf(Name, Pelts);
                }
                """,
                "What happens?",
                ["Error CS1061, because through a Monster variable Clone returns a Monster", "It prints 2", "It prints 0", "It crashes, because the copy isn't a wolf"],
                0,
                "The compiler uses the variable's type to decide which Clone it's calling, and Monster's Clone returns a Monster. var copies that type."),
            new PredictQuestion(
                """
                var wolf = new Wolf("Grey wolf", 2);
                Console.WriteLine(wolf.Clone().Pelts);

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual Monster Clone() => new Monster(Name);
                }

                class Wolf(string name, int pelts) : Monster(name)
                {
                    public int Pelts { get; } = pelts;

                    public override Wolf Clone() => new Wolf(Name, Pelts);
                }
                """,
                "What does this print?",
                ["2", "Error CS1061, because Clone returns a Monster", "0", "Error CS0508, because the return types differ"],
                0,
                "wolf is a Wolf variable, so the call binds to Wolf.Clone, whose return type is Wolf. The copy has the same 2 pelts."),
            new PredictQuestion(
                """
                Treasure chest = new GoldPile();
                Console.WriteLine(chest.Value());

                class Treasure
                {
                    public virtual object Value() => "nothing";
                }

                class GoldPile : Treasure
                {
                    public override int Value() => 50;
                }
                """,
                "What happens?",
                ["Error CS0508, because int is a value type, not a class derived from object", "It prints 50", "It prints nothing", "Warning CS0114, and it prints nothing"],
                0,
                "Covariant returns only work with reference types. Turning an int into an object needs boxing, so the override must keep returning object."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Return the real thing",
                Prompt = "`Wolf twin = wolf.Clone();` fails with **CS0266**, because the wolf's override returns a `Monster`. Change the override's return type so it returns a `Wolf`. The program should print `Grey wolf with 2 pelts`.",
                StarterCode = """
                    var wolf = new Wolf("Grey wolf", 2);
                    Wolf twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Monster Clone() => new Wolf(Name, Pelts);
                    }
                    """,
                ExpectedOutput = "Grey wolf with 2 pelts",
                MustContain = ["public override Wolf Clone()"],
                Hint = "One word changes, in the wolf's override. The body already makes a wolf.",
                Solution = """
                    var wolf = new Wolf("Grey wolf", 2);
                    Wolf twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, Pelts);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A weapon, not just an item",
                Prompt = "A hunt always pays out a weapon, but `hunt.Reward.Damage` is **CS1061**, because the override says `Item`. Make the override's type `Weapon`. The program should print `The red stag pays Hunter's bow (11 damage)`.",
                StarterCode = """
                    var hunt = new HuntQuest();
                    Console.WriteLine($"{hunt.Title} pays {hunt.Reward.Name} ({hunt.Reward.Damage} damage)");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;
                    }

                    abstract class Quest
                    {
                        public abstract string Title { get; }

                        public abstract Item Reward { get; }
                    }

                    class HuntQuest : Quest
                    {
                        private static readonly Weapon Bow = new("Hunter's bow", 11);

                        public override string Title => "The red stag";

                        public override Item Reward => Bow;
                    }
                    """,
                ExpectedOutput = "The red stag pays Hunter's bow (11 damage)",
                MustContain = ["public override Weapon Reward"],
                Hint = "Read-only properties can have covariant types too. The base stays as it is.",
                Solution = """
                    var hunt = new HuntQuest();
                    Console.WriteLine($"{hunt.Title} pays {hunt.Reward.Name} ({hunt.Reward.Damage} damage)");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;
                    }

                    abstract class Quest
                    {
                        public abstract string Title { get; }

                        public abstract Item Reward { get; }
                    }

                    class HuntQuest : Quest
                    {
                        private static readonly Weapon Bow = new("Hunter's bow", 11);

                        public override string Title => "The red stag";

                        public override Weapon Reward => Bow;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Upgrade, then upgrade again",
                Prompt = "After two upgrades the program wants the firebolt's `Damage`, but `Upgrade` returns an `Ability`, which has none (**CS1061**). Make the override return a `Firebolt`. The program should print `Firebolt rank 3: 36 damage`.",
                StarterCode = """
                    var bolt = new Firebolt(1);
                    var stronger = bolt.Upgrade().Upgrade();
                    Console.WriteLine($"{stronger.Name} rank {stronger.Rank}: {stronger.Damage} damage");

                    abstract class Ability(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;

                        public abstract Ability Upgrade();
                    }

                    class Firebolt(int rank) : Ability("Firebolt", rank)
                    {
                        public int Damage => 18 + Rank * 6;

                        public override Ability Upgrade() => new Firebolt(Rank + 1);
                    }
                    """,
                ExpectedOutput = "Firebolt rank 3: 36 damage",
                MustContain = ["public override Firebolt Upgrade()"],
                Hint = "Overrides of abstract members can be covariant too. Once Upgrade returns a Firebolt, the second Upgrade() and Damage both work.",
                Solution = """
                    var bolt = new Firebolt(1);
                    var stronger = bolt.Upgrade().Upgrade();
                    Console.WriteLine($"{stronger.Name} rank {stronger.Rank}: {stronger.Damage} damage");

                    abstract class Ability(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;

                        public abstract Ability Upgrade();
                    }

                    class Firebolt(int rank) : Ability("Firebolt", rank)
                    {
                        public int Damage => 18 + Rank * 6;

                        public override Firebolt Upgrade() => new Firebolt(Rank + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Coins are items too",
                Prompt = "The compiler says **CS0508**: 'GoldChest.Open()': return type must be 'Item' to match overridden member 'Chest.Open()'. A `string` isn't an item. Make the override return `Coins`, a class that derives from `Item`, with 50 gold. The program should print `You find: 50 gold`.",
                StarterCode = """
                    Chest chest = new GoldChest();
                    Console.WriteLine($"You find: {chest.Open().Name}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Coins(int amount) : Item($"{amount} gold")
                    {
                        public int Amount { get; } = amount;
                    }

                    class Chest
                    {
                        public virtual Item Open() => new Item("a rusty key");
                    }

                    class GoldChest : Chest
                    {
                        public override string Open() => "50 gold";
                    }
                    """,
                ExpectedOutput = "You find: 50 gold",
                MustContain = ["public override Coins Open()", "new Coins(50)"],
                Hint = "The return type can become Coins, because Coins derives from Item. The body creates the coins.",
                Solution = """
                    Chest chest = new GoldChest();
                    Console.WriteLine($"You find: {chest.Open().Name}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Coins(int amount) : Item($"{amount} gold")
                    {
                        public int Amount { get; } = amount;
                    }

                    class Chest
                    {
                        public virtual Item Open() => new Item("a rusty key");
                    }

                    class GoldChest : Chest
                    {
                        public override Coins Open() => new Coins(50);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Clones all the way down",
                Prompt = "`Wolf.Clone` returns a `Wolf`, but cloning an alpha should give an `Alpha`, which can rally the pack. Give `Alpha` its own override of `Clone` that returns an `Alpha`. The program should print `Old Grim rallies the pack`.",
                StarterCode = """
                    var grim = new Alpha("Old Grim");
                    Alpha copy = grim.Clone();
                    Console.WriteLine(copy.Rally());

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override Wolf Clone() => new Wolf(Name);
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public string Rally() => $"{Name} rallies the pack";
                    }
                    """,
                ExpectedOutput = "Old Grim rallies the pack",
                MustContain = ["public override Alpha Clone()"],
                Hint = "Each override in the chain may return something more specific than the one above it. Alpha is more specific than Wolf.",
                Solution = """
                    var grim = new Alpha("Old Grim");
                    Alpha copy = grim.Clone();
                    Console.WriteLine(copy.Rally());

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override Wolf Clone() => new Wolf(Name);
                    }

                    class Alpha(string name) : Wolf(name)
                    {
                        public override Alpha Clone() => new Alpha(Name);

                        public string Rally() => $"{Name} rallies the pack";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Salvage a weapon",
                Prompt = "Salvaging an item gives a scrap item, but salvaging a weapon should give a `Weapon`: named `Broken ` plus its name, with half its damage, rounded down. Write the override in `Weapon`. The program should print `Broken Iron sword: 4 damage` and then `Scrap of Torch`.",
                StarterCode = """
                    var sword = new Weapon("Iron sword", 8);
                    Weapon broken = sword.Salvage();
                    Console.WriteLine($"{broken.Name}: {broken.Damage} damage");

                    var torch = new Item("Torch");
                    Console.WriteLine(torch.Salvage().Name);

                    class Item(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Item Salvage() => new Item($"Scrap of {Name}");
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;

                        // Write the override of Salvage here.
                    }
                    """,
                ExpectedOutput = "Broken Iron sword: 4 damage\nScrap of Torch",
                MustContain = ["public override Weapon Salvage()"],
                MustNotContain = ["Broken Iron sword"],
                Hint = "new Weapon(...) with an interpolated name and Damage / 2. Integer division rounds down for you.",
                Solution = """
                    var sword = new Weapon("Iron sword", 8);
                    Weapon broken = sword.Salvage();
                    Console.WriteLine($"{broken.Name}: {broken.Damage} damage");

                    var torch = new Item("Torch");
                    Console.WriteLine(torch.Salvage().Name);

                    class Item(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Item Salvage() => new Item($"Scrap of {Name}");
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;

                        public override Weapon Salvage() => new Weapon($"Broken {Name}", Damage / 2);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The variable decides what you see",
                Prompt = "`Wolf.Clone` already returns a `Wolf`, yet `copy.Pelts` is **CS1061**. The classes are fine: the problem is the type of `template`. Fix the top-level code so the program prints `Grey wolf with 2 pelts`.",
                StarterCode = """
                    Monster template = new Wolf("Grey wolf", 2);
                    var copy = template.Clone();
                    Console.WriteLine($"{copy.Name} with {copy.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, Pelts);
                    }
                    """,
                ExpectedOutput = "Grey wolf with 2 pelts",
                MustNotContain = ["Monster template"],
                Hint = "Through a Monster variable, the compiler binds to Monster.Clone, which returns a Monster. Through a Wolf variable, it binds to Wolf.Clone.",
                Solution = """
                    var template = new Wolf("Grey wolf", 2);
                    var copy = template.Clone();
                    Console.WriteLine($"{copy.Name} with {copy.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, Pelts);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Chests that know their contents",
                Prompt = """
                    Write six classes so this program runs unchanged:

                    - `Item` has a get-only `Name`. `Potion` derives from it and adds a get-only `int Heals`; `Weapon` derives from it and adds a get-only `int Damage`.
                    - `Chest` is abstract, with an abstract read-only `string Label` and an abstract method `Item Open()`.
                    - `PotionCrate` is labelled `Crate`, and `Open` returns a `Potion`: a `Red potion` that heals 30.
                    - `WeaponRack` is labelled `Rack`, and `Open` returns a `Weapon`: an `Iron sword` that hits for 8.

                    The program should print `Red potion heals 30`, `Iron sword hits for 8`, `Crate: Red potion` and `Rack: Iron sword`.
                    """,
                StarterCode = """
                    var crate = new PotionCrate();
                    var rack = new WeaponRack();
                    Potion potion = crate.Open();
                    Weapon sword = rack.Open();
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}");
                    Console.WriteLine($"{sword.Name} hits for {sword.Damage}");

                    Chest[] chests = [crate, rack];
                    foreach (var chest in chests)
                    {
                        Console.WriteLine($"{chest.Label}: {chest.Open().Name}");
                    }

                    // Write Item, Potion, Weapon, Chest, PotionCrate and WeaponRack here.
                    """,
                ExpectedOutput = "Red potion heals 30\nIron sword hits for 8\nCrate: Red potion\nRack: Iron sword",
                MustContain = ["abstract Item Open();", "override Potion Open()", "override Weapon Open()"],
                Hint = "Primary constructors keep the item classes short. Each chest needs two overrides: Label and Open, with Open returning its own kind of item.",
                Solution = """
                    var crate = new PotionCrate();
                    var rack = new WeaponRack();
                    Potion potion = crate.Open();
                    Weapon sword = rack.Open();
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}");
                    Console.WriteLine($"{sword.Name} hits for {sword.Damage}");

                    Chest[] chests = [crate, rack];
                    foreach (var chest in chests)
                    {
                        Console.WriteLine($"{chest.Label}: {chest.Open().Name}");
                    }

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    sealed class Potion(string name, int heals) : Item(name)
                    {
                        public int Heals { get; } = heals;
                    }

                    sealed class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;
                    }

                    abstract class Chest
                    {
                        public abstract string Label { get; }

                        public abstract Item Open();
                    }

                    sealed class PotionCrate : Chest
                    {
                        public override string Label => "Crate";

                        public override Potion Open() => new("Red potion", 30);
                    }

                    sealed class WeaponRack : Chest
                    {
                        public override string Label => "Rack";

                        public override Weapon Open() => new("Iron sword", 8);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.8.d1",
                Prompt = "This should print `Grey wolf with 2 pelts`. The compiler says **CS0508**: 'Wolf.Clone()': return type must be 'Monster' to match overridden member 'Monster.Clone()'.",
                BrokenCode = """
                    var wolf = new Wolf("Grey wolf", 2);
                    var twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Item Clone() => new Wolf(Name, Pelts);
                    }
                    """,
                ExpectedOutput = "Grey wolf with 2 pelts",
                Hint = "A covariant return type must be a class derived from the original return type. Is an Item a Monster? What does the body actually make?",
                Solution = """
                    var wolf = new Wolf("Grey wolf", 2);
                    var twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, Pelts);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.8.d2",
                Prompt = "The twin should have 2 pelts like the original, but this prints `Grey wolf with 0 pelts`. It compiles, so the bug is in the logic.",
                BrokenCode = """
                    var wolf = new Wolf("Grey wolf", 2);
                    Wolf twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, 0);
                    }
                    """,
                ExpectedOutput = "Grey wolf with 2 pelts",
                Hint = "A clone should copy everything the original has. Look at what the override passes for pelts.",
                Solution = """
                    var wolf = new Wolf("Grey wolf", 2);
                    Wolf twin = wolf.Clone();
                    Console.WriteLine($"{twin.Name} with {twin.Pelts} pelts");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual Monster Clone() => new Monster(Name);
                    }

                    class Wolf(string name, int pelts) : Monster(name)
                    {
                        public int Pelts { get; } = pelts;

                        public override Wolf Clone() => new Wolf(Name, Pelts);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a covariant return type?",
                null,
                ["An override that returns a more specific type than the member it overrides", "A method that returns two types at once", "A return type that changes at run time", "A method that returns its own class"],
                0,
                "Monster.Clone returns Monster; Wolf's override may return Wolf, because a wolf is a monster."),
            new QuizQuestion(
                "The base member is public virtual Monster Clone(), and Wolf derives from Monster. Which override compiles?",
                null,
                ["public override Wolf Clone()", "public override object Clone()", "public override string Clone()", "public override int Clone()"],
                0,
                "The return type may only get more specific, and only to a class derived from the original. object is less specific, and string and int aren't monsters."),
            new QuizQuestion(
                "Wolf overrides Clone to return a Wolf. What type does the compiler give foe.Clone() here?",
                "Monster foe = new Wolf(\"Grey wolf\", 2);\nvar copy = foe.Clone();",
                ["Monster, because foe is a Monster variable", "Wolf, because the object is a wolf", "object", "It depends on the run"],
                0,
                "The compiler binds to the Clone of the variable's type. The object made is still a wolf, but the variable can't tell the compiler that."),
            new QuizQuestion(
                "Which members can have covariant return types?",
                null,
                ["Overriding methods and read-only properties", "Any method, even if it doesn't override", "Properties with setters", "Only static methods"],
                0,
                "A setter takes a value in, and an input can't safely get more specific. Outputs can."),
            new QuizQuestion(
                "Before C# 9, what did code holding a wolf have to do with the Monster that Clone returned?",
                null,
                ["Convert it to Wolf with a cast", "Nothing: it already had the wolf's members", "Call Clone twice", "Use a static method instead"],
                0,
                "Overrides had to return exactly the base type, so callers cast the result. Covariant returns removed that step."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.8.c1", "What is a covariant return type?", "An override returning a more specific type than the base member, like public override Wolf Clone() for virtual Monster Clone(). Allowed since C# 9."),
            new RecapCard("2.6.8.c2", "Which types can a covariant override return?", "Only a class derived from the original return type. Value types and unrelated types give CS0508."),
            new RecapCard("2.6.8.c3", "Through a Monster variable, what does a covariant Clone return?", "A Monster, as far as the compiler knows. Only a call through a Wolf variable sees the Wolf return type."),
            new RecapCard("2.6.8.c4", "Why can't a property with a setter be covariant?", "A setter takes values in. Narrowing its type would break callers who set any value the base type allows."),
        ],
    };

    private static LessonContent TheObjectBaseClass() => new()
    {
        LessonId = "2.6.9",
        Concept = """
            Every class you've written has had a base class, even the ones with no colon. When you don't name a base class, C# uses **`object`**. So `class Hero { }` really means `class Hero : object { }`.

            `object` is the root of the whole family tree. Every class derives from it, directly or through its base classes. Strings, arrays and numbers do too: `int` derives from a class called `ValueType`, which derives from `object`. The keyword `object` is short for `System.Object`, just as `string` is short for `System.String`.

            **What every object inherits.** Because everything derives from `object`, everything has its members:

            - **`ToString()`** returns a description of the object as text. It's virtual. By default it returns the type's full name, which is why printing a hero has shown `Hero` so far.
            - **`Equals(object? obj)`** says whether two objects are equal. It's virtual. By default, for classes, it means "the very same object". Unit 2.10 shows how to compare by value.
            - **`GetHashCode()`** returns a number used by dictionaries. It's virtual, and it goes hand in hand with `Equals` (unit 2.10).
            - **`GetType()`** returns the object's real type. It is **not** virtual, so no class can change it: an object can't lie about what it is.

            **An everyday picture.** Every item in a game, from a sword to a quest scroll, answers a few questions the inventory screen can always ask: "what do you call yourself?" (`ToString`), "are you the same as this?" (`Equals`) and "what kind of thing are you?" (`GetType`). Each kind of item can answer the first two in its own way. The third answer is set by the game, not by the item.

            **Override ToString.** This is one of the most useful overrides you'll ever write:

            ```
            class Hero(string name, int level)
            {
                public string Name { get; } = name;
                public int Level { get; } = level;

                public override string ToString() => $"{Name} (level {Level})";
            }
            ```

            Now `Console.WriteLine(bram)` prints `Bram (level 3)`, and so does `$"{bram}"`. `WriteLine`, interpolation and joining with `+` all call `ToString()`, and because it's virtual, they get your override even though they only know they have an `object`.

            **GetType and typeof.** `bram.GetType()` gives the real type of an object at run time. `typeof(Hero)` gives a type you name in the code. Both return a `Type` object, whose `Name` is the class name and whose `BaseType` is the class it derives from.

            **object variables.** An `object` variable can hold anything at all, but like any base-class variable, it only lets you use `object`'s members.

            **The mistakes to know:**

            - **CS0114** (a warning): you wrote `public string ToString()` without `override`. It hides `object`'s version instead of replacing it, so `Console.WriteLine` still prints the type name.
            - **CS0506**: cannot override inherited member 'object.GetType()' because it is not marked virtual, abstract, or override.
            """,
        UnderTheHood = """
            **The automatic base.** When a class has no base class written, the compiler records `System.Object` as its base in the metadata. Every chain of constructors ends with `object`'s constructor, which does nothing (lesson 2.6.3).

            **Default ToString.** `object.ToString()` returns the full name of the object's type, including its namespace. Your lesson programs declare classes outside any namespace, so you see just `Hero`. Inside `namespace Emberfall.Combat;` it would be `Emberfall.Combat.Hero`.

            **Who calls ToString.** `Console.WriteLine(bram)` picks the overload that takes an `object`, and that overload calls `ToString()` on it. Interpolation and `+` with a string do the same. Each call goes through the `ToString` slot in the method table (lesson 2.6.4), so an override is found and a hiding method isn't. That's the whole difference between `override` and a forgotten one.

            **ToString's signature.** In .NET it's declared as `public virtual string? ToString()`, because in theory a class could return null. Your override can promise more by returning `string`. A return type that's more definite about null is allowed in an override, and it's kinder to callers.

            **GetType can't be faked.** Every object carries a pointer to its type (lesson 2.6.1), set when it's created. `GetType()` simply reads that pointer, and since it isn't virtual, no class can replace it. That's what makes type checks trustworthy, and unit 2.7 builds on them.

            **Value types.** Storing an `int` in an `object` variable copies it into a new object on the heap, called **boxing**. Unit 2.9 explains it, and why it matters for speed.
            """,
        Examples =
        [
            new WorkedExample(
                "Members you never wrote",
                """
                var bram = new Hero("Bram", 3);
                var twin = new Hero("Bram", 3);

                Console.WriteLine(bram.ToString());
                Console.WriteLine(bram);
                Console.WriteLine(bram.GetType().Name);
                Console.WriteLine(bram.Equals(bram));
                Console.WriteLine(bram.Equals(twin));

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }
                """,
                """
                This prints `Hero`, `Hero`, `Hero`, `True` and `False`.

                `Hero` declares only two properties, yet it has `ToString`, `GetType` and `Equals`. They're inherited from `object`.

                - `ToString()` hasn't been overridden, so it returns the type's name.
                - `Console.WriteLine(bram)` calls `ToString()` for you.
                - `GetType().Name` is the name of the object's real type.
                - `Equals`, by default, asks "is this the very same object?". `bram` is itself, but `twin` is a different object with the same data, so that's `False`.

                Try adding a `ToString` override that returns the name and level, and run it again. The first two lines change; the rest don't.
                """),
            new WorkedExample(
                "ToString everywhere",
                """
                var bram = new Hero("Bram", 3);
                var wolf = new Monster("Grey wolf", 40);

                Console.WriteLine(bram);
                Console.WriteLine($"A fight: {bram} against {wolf}");
                Console.WriteLine("Winner: " + bram);

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public override string ToString() => $"{Name} (level {Level})";
                }

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public override string ToString() => $"{Name} ({Health} health)";
                }
                """,
                """
                This prints:

                ```
                Bram (level 3)
                A fight: Bram (level 3) against Grey wolf (40 health)
                Winner: Bram (level 3)
                ```

                Each class overrides `ToString` with a description that suits it. After that, every way of turning an object into text uses it: `WriteLine`, interpolation and `+`.

                Notice that you don't call `ToString()` yourself. Writing `{bram}` is enough. Try removing the word `override` from the hero's method: warning CS0114 appears, and the hero prints as `Hero` again.
                """),
            new WorkedExample(
                "Climbing the family tree",
                """
                Type? type = typeof(Alpha);
                while (type is not null)
                {
                    Console.WriteLine(type.Name);
                    type = type.BaseType;
                }

                Monster foe = new Alpha("Old Grim");
                Console.WriteLine($"{foe.Name}'s real type: {foe.GetType().Name}");

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                sealed class Alpha(string name) : Wolf(name)
                {
                }
                """,
                """
                This prints `Alpha`, `Wolf`, `Monster`, `Object` and then `Old Grim's real type: Alpha`.

                - `typeof(Alpha)` gives the `Type` object for a class you name in the code.
                - Each `Type` knows its `BaseType`. The loop climbs from `Alpha` to `Wolf` to `Monster`, then to `Object`, which `Monster` derives from automatically.
                - `object` is the root, so its `BaseType` is null and the loop stops. That's why `type` is declared `Type?`: it might be null (lesson 2.1.7).
                - `foe` is a `Monster` variable, but `GetType()` reports the object's real type.

                Try starting the loop from `typeof(int)`. You'll see `Int32`, `ValueType` and `Object`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bram = new Hero("Bram");
                Console.WriteLine(bram);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["Hero", "Bram", "An empty line", "An error, because Hero has no ToString"],
                0,
                "Hero inherits ToString from object, and object's version returns the type's name."),
            new PredictQuestion(
                """
                var bram = new Hero("Bram");
                Console.WriteLine(bram);

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public string ToString() => $"{Name} the hero";
                }
                """,
                "What does this print?",
                ["Hero, with warning CS0114", "Bram the hero", "Bram the hero, with warning CS0114", "An error, because ToString already exists"],
                0,
                "Without override, the method hides object's ToString instead of replacing it. WriteLine calls ToString through object's slot, so it never finds the hiding method."),
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey wolf");
                Console.WriteLine(foe.GetType().Name);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }
                """,
                "What does this print?",
                ["Wolf", "Monster", "Object", "Grey wolf"],
                0,
                "GetType reports the type the object was created as. The variable's type doesn't change it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Describe yourself",
                Prompt = "Printing a hero shows only `Hero`. Override `ToString` so the program prints `Bram (level 3)`.",
                StarterCode = """
                    var bram = new Hero("Bram", 3);
                    Console.WriteLine(bram);

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Bram (level 3)",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["\"Bram (level 3)\""],
                Hint = "public override string ToString() => an interpolated string using Name and Level.",
                Solution = """
                    var bram = new Hero("Bram", 3);
                    Console.WriteLine(bram);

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
                Id = "2.6.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The missing word",
                Prompt = "The wolf has a `ToString`, but the program prints `You face Monster.` and the compiler warns **CS0114**. Fix it so the program prints `You face Grey wolf (40 health).`",
                StarterCode = """
                    var wolf = new Monster("Grey wolf", 40);
                    Console.WriteLine($"You face {wolf}.");

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public string ToString() => $"{Name} ({Health} health)";
                    }
                    """,
                ExpectedOutput = "You face Grey wolf (40 health).",
                MustContain = ["public override string ToString()"],
                Hint = "object.ToString is virtual. Interpolation calls it through object's slot, so only a real override is found.",
                Solution = """
                    var wolf = new Monster("Grey wolf", 40);
                    Console.WriteLine($"You face {wolf}.");

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e3",
                Tier = ExerciseTier.Core,
                Title = "What are you, really?",
                Prompt = "The bag is an `Item[]`, but each item knows its real type. Use `GetType().Name` so the loop prints `Iron sword is a Weapon` and `Red potion is a Potion`.",
                StarterCode = """
                    Item[] bag = [new Weapon("Iron sword"), new Potion("Red potion")];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.Name} is a mystery");
                    }

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Weapon(string name) : Item(name)
                    {
                    }

                    class Potion(string name) : Item(name)
                    {
                    }
                    """,
                ExpectedOutput = "Iron sword is a Weapon\nRed potion is a Potion",
                MustContain = ["GetType().Name"],
                Hint = "Replace the word mystery with an interpolation hole holding item.GetType().Name.",
                Solution = """
                    Item[] bag = [new Weapon("Iron sword"), new Potion("Red potion")];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.Name} is a {item.GetType().Name}");
                    }

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Weapon(string name) : Item(name)
                    {
                    }

                    class Potion(string name) : Item(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The same hero, or just alike?",
                Prompt = "`leader` refers to the same object as `bram`; `twin` is a separate hero with the same name. Use `Equals` to print whether `bram` equals `leader`, then whether `bram` equals `twin`. The program should print `True` and then `False`.",
                StarterCode = """
                    var bram = new Hero("Bram");
                    var leader = bram;
                    var twin = new Hero("Bram");

                    // Print whether bram equals leader, then whether bram equals twin.

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["bram.Equals(leader)", "bram.Equals(twin)"],
                MustNotContain = ["Console.WriteLine(true)", "Console.WriteLine(false)"],
                Hint = "Pass each call to Console.WriteLine. A class that doesn't override Equals compares references: is it the very same object?",
                Solution = """
                    var bram = new Hero("Bram");
                    var leader = bram;
                    var twin = new Hero("Bram");

                    Console.WriteLine(bram.Equals(leader));
                    Console.WriteLine(bram.Equals(twin));

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Build on the base description",
                Prompt = "`Monster` already describes itself. Override `ToString` in `Wolf` too, adding `, 2 pelts` (using `Pelts`) to the monster's description with `base.ToString()`. The program should print `Old bones (30 health)` and `Grey wolf (40 health), 2 pelts`.",
                StarterCode = """
                    Monster[] foes = [new Monster("Old bones", 30), new Wolf("Grey wolf", 40, 2)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(foe);
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Wolf(string name, int health, int pelts) : Monster(name, health)
                    {
                        public int Pelts { get; } = pelts;
                    }
                    """,
                ExpectedOutput = "Old bones (30 health)\nGrey wolf (40 health), 2 pelts",
                MustContain = ["base.ToString()"],
                Hint = "An override of an override works like any other. base.ToString() is the monster's description of this wolf.",
                Solution = """
                    Monster[] foes = [new Monster("Old bones", 30), new Wolf("Grey wolf", 40, 2)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(foe);
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Wolf(string name, int health, int pelts) : Monster(name, health)
                    {
                        public int Pelts { get; } = pelts;

                        public override string ToString() => $"{base.ToString()}, {Pelts} pelts";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Climb the tree",
                Prompt = "Write a loop that starts at `typeof(Alpha)` and prints each type's `Name`, moving to its `BaseType` until there are none left. The program should print `Alpha`, `Wolf`, `Monster` and `Object`.",
                StarterCode = """
                    // Climb from Alpha to the root here.

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    sealed class Alpha : Wolf
                    {
                    }
                    """,
                ExpectedOutput = "Alpha\nWolf\nMonster\nObject",
                MustContain = ["typeof(Alpha)", "BaseType"],
                MustNotContain = ["\"Object\""],
                Hint = "Type? type = typeof(Alpha); then a while loop that runs while type is not null, printing type.Name and moving to type.BaseType.",
                Solution = """
                    Type? type = typeof(Alpha);
                    while (type is not null)
                    {
                        Console.WriteLine(type.Name);
                        type = type.BaseType;
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    sealed class Alpha : Wolf
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No disguises",
                Prompt = "A shade tries to disguise itself by overriding `GetType`, but the compiler says **CS0506**: `GetType` isn't virtual. An object can't lie about its type, but it can choose how it describes itself. Delete the `GetType` override and override `ToString` instead, returning `A plain traveller`. The program should print `A plain traveller` and then `Shade`.",
                StarterCode = """
                    Hero pell = new Shade();
                    Console.WriteLine(pell);
                    Console.WriteLine(pell.GetType().Name);

                    class Hero
                    {
                    }

                    class Shade : Hero
                    {
                        public override Type GetType() => typeof(Hero);
                    }
                    """,
                ExpectedOutput = "A plain traveller\nShade",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["Type GetType"],
                Hint = "ToString is virtual and GetType isn't. Only one of them can be overridden.",
                Solution = """
                    Hero pell = new Shade();
                    Console.WriteLine(pell);
                    Console.WriteLine(pell.GetType().Name);

                    class Hero
                    {
                    }

                    class Shade : Hero
                    {
                        public override string ToString() => "A plain traveller";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An inventory screen",
                Prompt = """
                    Write three classes so this program runs unchanged. Every class overrides `ToString`:

                    - `Item(string name, int value)` describes itself as `Torch (1 gold)`.
                    - `Weapon(string name, int value, int damage)` derives from `Item` and adds `, 7 damage` to the item's description.
                    - `Potion(string name, int value, int heals)` derives from `Item` and adds `, heals 30`.

                    The program should print `Weapon: Iron sword (12 gold), 7 damage`, `Potion: Red potion (2 gold), heals 30` and `Item: Torch (1 gold)`.
                    """,
                StarterCode = """
                    Item[] bag = [new Weapon("Iron sword", 12, 7), new Potion("Red potion", 2, 30), new Item("Torch", 1)];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.GetType().Name}: {item}");
                    }

                    // Write Item, Weapon and Potion here.
                    """,
                ExpectedOutput = "Weapon: Iron sword (12 gold), 7 damage\nPotion: Red potion (2 gold), heals 30\nItem: Torch (1 gold)",
                MustContain = ["override string ToString()", "base.ToString()"],
                Hint = "Item's override uses Name and Value. The other two build on it with base.ToString(), so the gold part is written only once.",
                Solution = """
                    Item[] bag = [new Weapon("Iron sword", 12, 7), new Potion("Red potion", 2, 30), new Item("Torch", 1)];
                    foreach (var item in bag)
                    {
                        Console.WriteLine($"{item.GetType().Name}: {item}");
                    }

                    class Item(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public override string ToString() => $"{Name} ({Value} gold)";
                    }

                    sealed class Weapon(string name, int value, int damage) : Item(name, value)
                    {
                        public int Damage { get; } = damage;

                        public override string ToString() => $"{base.ToString()}, {Damage} damage";
                    }

                    sealed class Potion(string name, int value, int heals) : Item(name, value)
                    {
                        public int Heals { get; } = heals;

                        public override string ToString() => $"{base.ToString()}, heals {Heals}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.9.d1",
                Prompt = "This should print `Bram (level 3) enters the inn.`, but it prints `Hero enters the inn.` There are no errors or warnings, because `new` told the compiler the hiding was deliberate.",
                BrokenCode = """
                    var bram = new Hero("Bram", 3);
                    Console.WriteLine($"{bram} enters the inn.");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public new string ToString() => $"{Name} (level {Level})";
                    }
                    """,
                ExpectedOutput = "Bram (level 3) enters the inn.",
                Hint = "new hides object's ToString, and interpolation calls the hidden one. Which keyword replaces it instead?",
                Solution = """
                    var bram = new Hero("Bram", 3);
                    Console.WriteLine($"{bram} enters the inn.");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public override string ToString() => $"{Name} (level {Level})";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.9.d2",
                Prompt = "This should print `Grey wolf (40 health), 2 pelts`, but it prints only `, 2 pelts`. It compiles, so the bug is in the logic.",
                BrokenCode = """
                    Monster foe = new Wolf("Grey wolf", 40, 2);
                    Console.WriteLine(foe);

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Wolf(string name, int health, int pelts) : Monster(name, health)
                    {
                        public int Pelts { get; } = pelts;

                        public override string ToString() => $", {Pelts} pelts";
                    }
                    """,
                ExpectedOutput = "Grey wolf (40 health), 2 pelts",
                Hint = "The wolf's override replaces the monster's description completely. How can it include the monster's part?",
                Solution = """
                    Monster foe = new Wolf("Grey wolf", 40, 2);
                    Console.WriteLine(foe);

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Wolf(string name, int health, int pelts) : Monster(name, health)
                    {
                        public int Pelts { get; } = pelts;

                        public override string ToString() => $"{base.ToString()}, {Pelts} pelts";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which class does class Hero { } derive from?",
                null,
                ["object", "None", "Hero", "ValueType"],
                0,
                "When no base class is written, the compiler uses object, the root of every class."),
            new QuizQuestion(
                "What does object's ToString return when a class doesn't override it?",
                null,
                ["The full name of the object's type", "An empty string", "The values of all its properties", "null"],
                0,
                "That's why printing an object without an override shows its class name."),
            new QuizQuestion(
                "Why can't a class override GetType?",
                null,
                ["It isn't virtual, so objects can't lie about their type", "It's private", "It's static", "It can be overridden; it just isn't useful"],
                0,
                "Trying gives CS0506. GetType reads the type pointer every object carries."),
            new QuizQuestion(
                "For two objects of a class that doesn't override Equals, when does a.Equals(b) return true?",
                null,
                ["When a and b are the very same object", "When all their properties match", "When they're the same type", "Never"],
                0,
                "The default compares references. Unit 2.10 shows how to compare by value instead."),
            new QuizQuestion(
                "Hero overrides ToString. Which of these use the override?",
                "Console.WriteLine(bram);\nvar a = $\"{bram}\";\nvar b = \"Hero: \" + bram;",
                ["All three", "Only the first", "Only the second", "None: you must call ToString() yourself"],
                0,
                "WriteLine, interpolation and + with a string all call the virtual ToString, so they all find the override."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.9.c1", "What is object?", "The root of every type in C# (System.Object). A class with no base class written derives from it automatically."),
            new RecapCard("2.6.9.c2", "Which members does every class inherit from object?", "ToString, Equals and GetHashCode, which are virtual, and GetType, which isn't."),
            new RecapCard("2.6.9.c3", "What happens if you write ToString without override?", "It hides object's version (warning CS0114), so WriteLine and interpolation still print the type name."),
            new RecapCard("2.6.9.c4", "What's the difference between GetType() and typeof?", "obj.GetType() gives an object's real type at run time; typeof(Hero) gives the type you name in code. Both return a Type."),
        ],
    };

    private static LessonContent InheritancePitfalls() => new()
    {
        LessonId = "2.6.10",
        Concept = """
            Inheritance is powerful, and that makes it easy to overuse. This lesson collects the mistakes that experienced programmers have learned to avoid, so you can skip learning them the hard way.

            **An everyday picture.** Inheritance is like welding two parts together; holding one object inside another is like bolting them. A weld is strong and neat, but you can't swap a part out later. Bolts are a little more work, and much easier to change. Weld only what truly belongs together.

            **1. Inheriting just to borrow code.** A shop needs gold, and `Hero` already has gold, so `class Shop : Hero`? No: a shop isn't a hero. It would inherit health, levels and everything else heroes ever gain. Use the is-a test (lesson 2.6.1). When the honest sentence is "a shop *has* gold", give it a member instead: a `Purse` property that both shops and heroes have. That's called **composition**, and lesson 2.17.6 explores it.

            **2. A class for every combination.** Fire mages, frost mages, fire rangers, frost rangers... Every new element needs a class for every hero type, and every new hero type a class for every element. When two ideas vary independently, only one of them should be inheritance. Make the other one data, such as an `Element` property.

            **3. Towers of classes.** `Creature` → `Monster` → `Beast` → `Canine` → `Wolf`. To find out what a wolf's attack does, you read five classes. Layers that add nothing just cost reading time. Two or three levels are plenty for most families.

            **4. The fragile base class.** Every `protected` and `virtual` member is a promise to every derived class, including ones you've never seen. Change the base, and they can break. That's why lesson 2.6.7 suggested sealing classes that weren't designed as bases.

            **5. Virtual calls from a constructor.** A base constructor runs before the derived constructor's body (lesson 2.6.3). If it calls a virtual member, the derived override runs on an object that isn't finished: fields set in the derived constructor are still zero or null. Don't call virtual or abstract members from a constructor.

            **6. Forgetting `override` or `base`.** A missing `override` hides instead of replacing (warning CS0114, lesson 2.6.5). A missing `base.TakeDamage(...)` call silently skips the work the base class does, such as actually lowering health.

            **7. Breaking the base class's promise.** Code written for a `Monster` trusts that `TakeDamage` lowers health. An override that does something different, like healing, compiles fine and breaks every caller. Overrides should keep the promise and only change *how*. Lesson 2.17.3 names this rule.

            **The errors to know:**

            - **CS1721**: Class 'Spellblade' cannot have multiple base classes: 'Guardian' and 'LeyMage'. C# allows one base class; unit 2.8 shows interfaces, which a class can have many of.
            - **CS0146**: Circular base type dependency involving 'Wolf' and 'Beast'. Two classes derive from each other.
            - **CS0060**: Inconsistent accessibility: base class 'Hero' is less accessible than class 'Guardian'. A `public` class can't derive from an `internal` one.
            """,
        UnderTheHood = """
            **Why constructors can call down.** Lesson 2.6.3 showed that `new` allocates the whole object first and only then runs the constructors. From that very first moment, the object's type pointer says `Wolf`, so a virtual call made inside `Monster`'s constructor already reaches the wolf's override. Fields the wolf sets with initializers are ready, because initializers run before the base constructor. Fields it sets in its constructor body aren't: they're still zero or null. C++ behaves differently, treating the object as a `Monster` until `Monster`'s constructor finishes, which is one reason this surprises people coming from other languages.

            **Why only one base class.** Suppose `Spellblade` could derive from both `Guardian` and `LeyMage`, and both override `Attack`. Which one does a spellblade use? And if both derive from `Hero`, does a spellblade hold one copy of `Hero`'s fields or two? This is called the **diamond problem**. C# avoids it by allowing one base class, plus any number of interfaces (unit 2.8), which describe what a class can do without bringing their own fields.

            **The tightest link in the language.** A derived object contains its base's fields, depends on its protected members and constructors, and is called back by its virtual methods. No other relationship between two classes is that close. Composition is looser: the outer class holds a reference to the inner object and uses only its public members, so either side can change its insides freely.

            **Accessibility must line up.** A public class is visible to other assemblies. Its base class's members are part of what it offers, so the base must be at least as visible as the class itself. An internal base would show up in a public class's surface, so the compiler refuses with CS0060. In a single-file program, classes without a modifier are internal, so the easy fix is to leave `public` off.
            """,
        Examples =
        [
            new WorkedExample(
                "A virtual call too early",
                """
                new Wolf("Ash");

                class Monster
                {
                    public Monster()
                    {
                        Console.WriteLine($"Spawned: {Describe()}");
                    }

                    public virtual string Describe() => "a monster";
                }

                class Wolf : Monster
                {
                    private readonly string _name;

                    public Wolf(string name)
                    {
                        _name = name;
                        Console.WriteLine($"Ready: {Describe()}");
                    }

                    public override string Describe() => $"a wolf called '{_name}'";
                }
                """,
                """
                This prints `Spawned: a wolf called ''` and then `Ready: a wolf called 'Ash'`.

                1. `new Wolf("Ash")` creates a wolf, whose `_name` starts as null.
                2. `Monster`'s constructor runs first. It calls `Describe()`, which is virtual, and the object is already a wolf, so the wolf's override runs. `_name` hasn't been set yet, and a null in an interpolated string comes out as nothing.
                3. Only then does the wolf's constructor body set `_name`, and the second call sees it.

                The compiler doesn't warn about this, and nullable checking can't see it either. The rule is simply: don't call virtual members from constructors.
                """),
            new WorkedExample(
                "Has a, not is a",
                """
                var shop = new Shop("The Lantern Market");
                shop.Purse.Earn(40);
                shop.Purse.Spend(15);
                Console.WriteLine($"{shop.Name}: {shop.Purse.Gold} gold");

                var bram = new Hero("Bram");
                bram.Purse.Earn(12);
                Console.WriteLine($"{bram.Name}: {bram.Purse.Gold} gold");

                class Purse
                {
                    public int Gold { get; private set; }

                    public void Earn(int amount) => Gold += amount;

                    public void Spend(int amount) => Gold -= amount;
                }

                class Shop(string name)
                {
                    public string Name { get; } = name;
                    public Purse Purse { get; } = new();
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public Purse Purse { get; } = new();
                }
                """,
                """
                This prints `The Lantern Market: 25 gold` and `Bram: 12 gold`.

                The tempting shortcut was `class Shop : Hero`, just to reuse the gold code. Instead, the gold code lives in its own small class, `Purse`, and both shops and heroes *have* one.

                - Neither class pretends to be the other. A shop gets gold and nothing else it doesn't need.
                - Any change to how gold works happens once, in `Purse`.
                - A property named after its own type, like `Purse Purse`, is normal in C#.

                Try giving `Purse` a rule that gold can't go below zero. Shops and heroes both get it immediately.
                """),
            new WorkedExample(
                "Two ideas, one of them data",
                """
                Hero[] party = [new LeyMage("Ilsa", Element.Fire), new LeyMage("Oren", Element.Frost), new Ranger("Wren", Element.Frost)];
                foreach (var hero in party)
                {
                    Console.WriteLine(hero.Attack());
                }

                enum Element
                {
                    Fire,
                    Frost,
                }

                abstract class Hero(string name, Element element)
                {
                    public string Name { get; } = name;
                    public Element Element { get; } = element;

                    protected abstract string Verb { get; }

                    public string Attack() => $"{Name} {Verb}, wreathed in {Element.ToString().ToLowerInvariant()}.";
                }

                sealed class LeyMage(string name, Element element) : Hero(name, element)
                {
                    protected override string Verb => "casts a bolt";
                }

                sealed class Ranger(string name, Element element) : Hero(name, element)
                {
                    protected override string Verb => "looses an arrow";
                }
                """,
                """
                This prints:

                ```
                Ilsa casts a bolt, wreathed in fire.
                Oren casts a bolt, wreathed in frost.
                Wren looses an arrow, wreathed in frost.
                ```

                Hero types and elements vary independently. Inheritance handles one of them, the hero type, and the element is just a property.

                - Two classes cover every combination. With a class per combination, you'd need four, and adding a third element would make six.
                - Adding a `Storm` element now means one new line in the enum, and no new classes.

                Try adding `Storm` to `Element` and a stormy ranger to the party.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new KillQuest(5);

                abstract class Quest
                {
                    protected Quest()
                    {
                        Console.WriteLine($"New quest: {Goal()}");
                    }

                    protected abstract string Goal();
                }

                class KillQuest : Quest
                {
                    private readonly int _count;

                    public KillQuest(int count) => _count = count;

                    protected override string Goal() => $"defeat {_count} wolves";
                }
                """,
                "What does this print?",
                ["New quest: defeat 0 wolves", "New quest: defeat 5 wolves", "An error, because a constructor can't call an abstract method", "Nothing, because the quest is never stored"],
                0,
                "Quest's constructor runs before KillQuest's body sets _count, but the call already reaches KillQuest's override. An int field that hasn't been set is 0."),
            new PredictQuestion(
                """
                class Hero
                {
                }

                class Guardian : Hero
                {
                }

                class LeyMage : Hero
                {
                }

                class Spellblade : Guardian, LeyMage
                {
                }
                """,
                "What happens?",
                ["Error CS1721, because a class can have only one base class", "Spellblade gets the members of both", "Spellblade gets only LeyMage's members", "It compiles, with a warning"],
                0,
                "C# allows exactly one base class. Mixing abilities from several sources is a job for interfaces (unit 2.8) or composition."),
            new PredictQuestion(
                """
                var sefa = new Cleric();
                sefa.TakeDamage(40);
                sefa.Rest();
                Console.WriteLine(sefa.Health);

                class Hero
                {
                    public int Health { get; private set; } = 100;

                    public void TakeDamage(int amount) => Health -= amount;

                    public virtual void Rest() => Health = 100;
                }

                class Cleric : Hero
                {
                    public override void Rest()
                    {
                        Console.WriteLine("Sefa prays.");
                    }
                }
                """,
                "What does this print?",
                ["Sefa prays. and then 60", "Sefa prays. and then 100", "Just 100", "Just 60"],
                0,
                "The override replaces Hero's Rest completely. Without base.Rest(), the health is never restored."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Has a purse, isn't a hero",
                Prompt = "A shop isn't a hero; it only derived from `Hero` to borrow its gold. Move `Gold` and `Earn` into a new class `Purse`. Give `Hero` and `Shop` each a get-only `Purse` property set to `new()`, stop `Shop` deriving from `Hero`, and change the top-level code to use `shop.Purse`. The program should print `The shop holds 40 gold`.",
                StarterCode = """
                    var shop = new Shop();
                    shop.Earn(40);
                    Console.WriteLine($"The shop holds {shop.Gold} gold");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public void Earn(int amount) => Gold += amount;
                    }

                    class Shop : Hero
                    {
                    }
                    """,
                ExpectedOutput = "The shop holds 40 gold",
                MustContain = ["class Purse", "shop.Purse.Earn(40)"],
                MustNotContain = [": Hero"],
                Hint = "Purse gets the two members from Hero. Then Hero and Shop each hold one: public Purse Purse { get; } = new();",
                Solution = """
                    var shop = new Shop();
                    shop.Purse.Earn(40);
                    Console.WriteLine($"The shop holds {shop.Purse.Gold} gold");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public void Earn(int amount) => Gold += amount;
                    }

                    class Hero
                    {
                        public Purse Purse { get; } = new();
                    }

                    class Shop
                    {
                        public Purse Purse { get; } = new();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Not in the constructor",
                Prompt = "The wolf is announced before its name is set, so the program prints `Spawned: a wolf called ''`. Move the announcement out of `Monster`'s constructor into a public method `Announce()`, delete the constructor, and call `wolf.Announce()` after creating the wolf. The program should print `Spawned: a wolf called 'Ash'`.",
                StarterCode = """
                    var wolf = new Wolf("Ash");

                    class Monster
                    {
                        public Monster()
                        {
                            Console.WriteLine($"Spawned: {Describe()}");
                        }

                        public virtual string Describe() => "a monster";
                    }

                    class Wolf : Monster
                    {
                        private readonly string _name;

                        public Wolf(string name) => _name = name;

                        public override string Describe() => $"a wolf called '{_name}'";
                    }
                    """,
                ExpectedOutput = "Spawned: a wolf called 'Ash'",
                MustContain = ["wolf.Announce()"],
                MustNotContain = ["public Monster()"],
                Hint = "Once the wolf is fully built, a virtual call sees every field. public void Announce() => Console.WriteLine(...); in Monster does it.",
                Solution = """
                    var wolf = new Wolf("Ash");
                    wolf.Announce();

                    class Monster
                    {
                        public void Announce() => Console.WriteLine($"Spawned: {Describe()}");

                        public virtual string Describe() => "a monster";
                    }

                    class Wolf : Monster
                    {
                        private readonly string _name;

                        public Wolf(string name) => _name = name;

                        public override string Describe() => $"a wolf called '{_name}'";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e3",
                Tier = ExerciseTier.Core,
                Title = "The rest that didn't heal",
                Prompt = "After resting, Sefa's devotion is restored but her health isn't, because her override skips the hero's rest. Fix the override so the program prints `Sefa: 100 health, 100 devotion`.",
                StarterCode = """
                    var sefa = new Cleric("Sefa");
                    sefa.TakeDamage(50);
                    sefa.Rest();
                    Console.WriteLine($"{sefa.Name}: {sefa.Health} health, {sefa.Devotion} devotion");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount) => Health -= amount;

                        public virtual void Rest() => Health = 100;
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public int Devotion { get; private set; } = 20;

                        public override void Rest()
                        {
                            Devotion = 100;
                        }
                    }
                    """,
                ExpectedOutput = "Sefa: 100 health, 100 devotion",
                MustContain = ["base.Rest();"],
                Hint = "Health has a private setter, so only Hero's own code can restore it. Call it.",
                Solution = """
                    var sefa = new Cleric("Sefa");
                    sefa.TakeDamage(50);
                    sefa.Rest();
                    Console.WriteLine($"{sefa.Name}: {sefa.Health} health, {sefa.Devotion} devotion");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount) => Health -= amount;

                        public virtual void Rest() => Health = 100;
                    }

                    class Cleric(string name) : Hero(name)
                    {
                        public int Devotion { get; private set; } = 20;

                        public override void Rest()
                        {
                            base.Rest();
                            Devotion = 100;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e4",
                Tier = ExerciseTier.Core,
                Title = "One base class",
                Prompt = "The compiler says **CS1721**: Class 'Spellblade' cannot have multiple base classes. A spellblade is its own kind of hero. Make it derive from `Hero` only, and override `Attack` to return `Ilsa slashes with a burning blade.` (using `Name`). The program should print exactly that.",
                StarterCode = """
                    Hero ilsa = new Spellblade("Ilsa");
                    Console.WriteLine(ilsa.Attack());

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Attack();
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} hurls a firebolt.";
                    }

                    class Spellblade(string name) : Guardian(name), LeyMage
                    {
                    }
                    """,
                ExpectedOutput = "Ilsa slashes with a burning blade.",
                MustContain = ["class Spellblade(string name) : Hero(name)"],
                MustNotContain = ["\"Ilsa slashes"],
                Hint = "Hero is abstract, so once Spellblade derives from it, the compiler insists on an Attack override (CS0534).",
                Solution = """
                    Hero ilsa = new Spellblade("Ilsa");
                    Console.WriteLine(ilsa.Attack());

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Attack();
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} cleaves with an axe.";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} hurls a firebolt.";
                    }

                    sealed class Spellblade(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} slashes with a burning blade.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Too many classes",
                Prompt = """
                    Every new element would need a class for every kind of hero. Replace the four classes with two, `LeyMage` and `Ranger`, that take an `Element` in their constructors, where `Element` is an enum with `Fire` and `Frost`. Change the top-level code to match, for example `new LeyMage("Ilsa", Element.Fire)`.

                    The program should print the same three lines: `Ilsa casts a bolt, wreathed in fire.`, `Oren casts a bolt, wreathed in frost.` and `Wren looses an arrow, wreathed in frost.`
                    """,
                StarterCode = """
                    Hero[] party = [new FireMage("Ilsa"), new FrostMage("Oren"), new FrostRanger("Wren")];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public abstract string Attack();
                    }

                    class FireMage(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} casts a bolt, wreathed in fire.";
                    }

                    class FrostMage(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} casts a bolt, wreathed in frost.";
                    }

                    class FireRanger(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} looses an arrow, wreathed in fire.";
                    }

                    class FrostRanger(string name) : Hero(name)
                    {
                        public override string Attack() => $"{Name} looses an arrow, wreathed in frost.";
                    }
                    """,
                ExpectedOutput = "Ilsa casts a bolt, wreathed in fire.\nOren casts a bolt, wreathed in frost.\nWren looses an arrow, wreathed in frost.",
                MustContain = ["enum Element", "new LeyMage(\"Ilsa\", Element.Fire)"],
                MustNotContain = ["class FireMage", "class FrostMage", "class FireRanger", "class FrostRanger"],
                Hint = "Hero can take the element too and store it in a property. Element.ToString().ToLowerInvariant() turns Fire into fire.",
                Solution = """
                    Hero[] party = [new LeyMage("Ilsa", Element.Fire), new LeyMage("Oren", Element.Frost), new Ranger("Wren", Element.Frost)];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Attack());
                    }

                    enum Element
                    {
                        Fire,
                        Frost,
                    }

                    abstract class Hero(string name, Element element)
                    {
                        public string Name { get; } = name;
                        public Element Element { get; } = element;

                        protected string Aura => $"wreathed in {Element.ToString().ToLowerInvariant()}";

                        public abstract string Attack();
                    }

                    sealed class LeyMage(string name, Element element) : Hero(name, element)
                    {
                        public override string Attack() => $"{Name} casts a bolt, {Aura}.";
                    }

                    sealed class Ranger(string name, Element element) : Hero(name, element)
                    {
                        public override string Attack() => $"{Name} looses an arrow, {Aura}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Line up the access",
                Prompt = "The compiler says **CS0060**: Inconsistent accessibility: base class 'Hero' is less accessible than class 'Guardian'. In a single-file program, there's no need for `public` on a class. Fix it so the program prints `Bram the guardian`.",
                StarterCode = """
                    var bram = new Guardian("Bram");
                    Console.WriteLine(bram.Describe());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    public class Guardian(string name) : Hero(name)
                    {
                        public string Describe() => $"{Name} the guardian";
                    }
                    """,
                ExpectedOutput = "Bram the guardian",
                MustNotContain = ["public class Guardian"],
                Hint = "A class with no access modifier is internal. A public class can't be built on an internal one.",
                Solution = """
                    var bram = new Guardian("Bram");
                    Console.WriteLine(bram.Describe());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public string Describe() => $"{Name} the guardian";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Flatten the tower",
                Prompt = "This family has two layers that add nothing: `Creature` only holds a name, and `Canine` is empty. Move `Name` into `Monster`, delete both layers, and make `Wolf` derive from `Beast`. The output stays `Grey wolf: 8 damage, drops a pelt` and `Cave bear: 12 damage, drops a pelt`.",
                StarterCode = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage, drops {foe.Loot}");
                    }

                    abstract class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    abstract class Monster(string name) : Creature(name)
                    {
                        public abstract int Attack();

                        public virtual string Loot => "a few coins";
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public override string Loot => "a pelt";
                    }

                    abstract class Canine(string name) : Beast(name)
                    {
                    }

                    sealed class Wolf(string name) : Canine(name)
                    {
                        public override int Attack() => 8;
                    }

                    sealed class Bear(string name) : Beast(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
                ExpectedOutput = "Grey wolf: 8 damage, drops a pelt\nCave bear: 12 damage, drops a pelt",
                MustContain = ["class Wolf(string name) : Beast(name)"],
                MustNotContain = ["class Creature", "class Canine"],
                Hint = "Monster becomes the top of the tree: abstract class Monster(string name), with the Name property inside it.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey wolf"), new Bear("Cave bear")];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Attack()} damage, drops {foe.Loot}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract int Attack();

                        public virtual string Loot => "a few coins";
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public override string Loot => "a pelt";
                    }

                    sealed class Wolf(string name) : Beast(name)
                    {
                        public override int Attack() => 8;
                    }

                    sealed class Bear(string name) : Beast(name)
                    {
                        public override int Attack() => 12;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three bugs in the party",
                Prompt = """
                    This party has three of the bugs from this lesson: a virtual call from a constructor, an override that forgets `base`, and a method that hides instead of overriding. Fix all three, without changing the top-level code, so the program prints exactly:

                    ```
                    Bram joins: a guardian with 6 armour
                    Bram's armour turns 6 of the blow.
                    Bram: 96 health
                    Sefa joins: a cleric
                    Sefa prays.
                    Sefa: 90 health
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Guardian("Bram", 6), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        hero.Introduce();
                        hero.TakeDamage(30);
                        hero.Rest();
                        Console.WriteLine($"{hero.Name}: {hero.Health} health");
                    }

                    abstract class Hero
                    {
                        public string Name { get; }
                        public int Health { get; private set; } = 100;

                        protected Hero(string name)
                        {
                            Name = name;
                            Introduce();
                        }

                        public void Introduce() => Console.WriteLine($"{Name} joins: {Describe()}");

                        public abstract string Describe();

                        public virtual void TakeDamage(int amount) => Health -= amount;

                        public virtual void Rest() => Health = Math.Min(100, Health + 20);
                    }

                    sealed class Guardian : Hero
                    {
                        private readonly int _armour;

                        public Guardian(string name, int armour) : base(name) => _armour = armour;

                        public override string Describe() => $"a guardian with {_armour} armour";

                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s armour turns {_armour} of the blow.");
                        }
                    }

                    sealed class Cleric : Hero
                    {
                        public Cleric(string name) : base(name)
                        {
                        }

                        public override string Describe() => "a cleric";

                        public void Rest()
                        {
                            Console.WriteLine($"{Name} prays.");
                        }
                    }
                    """,
                ExpectedOutput = "Bram joins: a guardian with 6 armour\nBram's armour turns 6 of the blow.\nBram: 96 health\nSefa joins: a cleric\nSefa prays.\nSefa: 90 health",
                MustContain = ["base.TakeDamage(", "public override void Rest()", "base.Rest();"],
                Hint = "Run it and compare: the extra joins line with 0 armour comes from the constructor; Bram never loses health; Sefa never prays because the loop uses Hero variables. The damage that gets through is Math.Max(0, amount - _armour).",
                Solution = """
                    Hero[] party = [new Guardian("Bram", 6), new Cleric("Sefa")];
                    foreach (var hero in party)
                    {
                        hero.Introduce();
                        hero.TakeDamage(30);
                        hero.Rest();
                        Console.WriteLine($"{hero.Name}: {hero.Health} health");
                    }

                    abstract class Hero
                    {
                        public string Name { get; }
                        public int Health { get; private set; } = 100;

                        protected Hero(string name) => Name = name;

                        public void Introduce() => Console.WriteLine($"{Name} joins: {Describe()}");

                        public abstract string Describe();

                        public virtual void TakeDamage(int amount) => Health -= amount;

                        public virtual void Rest() => Health = Math.Min(100, Health + 20);
                    }

                    sealed class Guardian : Hero
                    {
                        private readonly int _armour;

                        public Guardian(string name, int armour) : base(name) => _armour = armour;

                        public override string Describe() => $"a guardian with {_armour} armour";

                        public override void TakeDamage(int amount)
                        {
                            Console.WriteLine($"{Name}'s armour turns {_armour} of the blow.");
                            base.TakeDamage(Math.Max(0, amount - _armour));
                        }
                    }

                    sealed class Cleric : Hero
                    {
                        public Cleric(string name) : base(name)
                        {
                        }

                        public override string Describe() => "a cleric";

                        public override void Rest()
                        {
                            base.Rest();
                            Console.WriteLine($"{Name} prays.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.10.d1",
                Prompt = "This should print `Grey wolf: drops a pelt`. The compiler says **CS0146**: Circular base type dependency involving 'Wolf' and 'Beast'.",
                BrokenCode = """
                    Monster foe = new Wolf("Grey wolf");
                    Console.WriteLine($"{foe.Name}: drops {foe.Loot}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Loot => "a few coins";
                    }

                    abstract class Beast(string name) : Wolf(name)
                    {
                        public override string Loot => "a pelt";
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf: drops a pelt",
                Hint = "Each class says the other is its base, so neither can be built first. Which class should Beast build on?",
                Solution = """
                    Monster foe = new Wolf("Grey wolf");
                    Console.WriteLine($"{foe.Name}: drops {foe.Loot}");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual string Loot => "a few coins";
                    }

                    abstract class Beast(string name) : Monster(name)
                    {
                        public override string Loot => "a pelt";
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.10.d2",
                Prompt = "This should print `Wolves at the gate: defeat 5 wolves`, but it prints `defeat 0 wolves`. The summary is worked out in `Quest`'s constructor, before `KillQuest` has set its count. Work it out when it's read instead.",
                BrokenCode = """
                    var hunt = new KillQuest("Wolves at the gate", 5);
                    Console.WriteLine(hunt.Summary);

                    abstract class Quest
                    {
                        public string Summary { get; }

                        protected Quest(string title)
                        {
                            Summary = $"{title}: {Goal()}";
                        }

                        protected abstract string Goal();
                    }

                    sealed class KillQuest : Quest
                    {
                        private readonly int _count;

                        public KillQuest(string title, int count) : base(title) => _count = count;

                        protected override string Goal() => $"defeat {_count} wolves";
                    }
                    """,
                ExpectedOutput = "Wolves at the gate: defeat 5 wolves",
                Hint = "Keep the title in a field, and make Summary a computed property with =>. By the time anyone reads it, the quest is fully built.",
                Solution = """
                    var hunt = new KillQuest("Wolves at the gate", 5);
                    Console.WriteLine(hunt.Summary);

                    abstract class Quest
                    {
                        private readonly string _title;

                        protected Quest(string title) => _title = title;

                        public string Summary => $"{_title}: {Goal()}";

                        protected abstract string Goal();
                    }

                    sealed class KillQuest : Quest
                    {
                        private readonly int _count;

                        public KillQuest(string title, int count) : base(title) => _count = count;

                        protected override string Goal() => $"defeat {_count} wolves";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Shop derives from Hero only so it can reuse Hero's gold code. What's the problem?",
                null,
                ["A shop isn't a hero, so it inherits members that make no sense; it should have a purse instead", "Nothing: reusing code is what inheritance is for", "Shop should derive from object explicitly", "Shop should be abstract"],
                0,
                "Inheritance means is-a. When the honest sentence is has-a, use a member, which is composition."),
            new QuizQuestion(
                "A base constructor calls a virtual method that a derived class overrides. What happens?",
                null,
                ["The derived override runs before the derived constructor's body has set its fields", "The base version runs, because the object isn't a derived one yet", "It's a compile error", "The call is skipped until the object is finished"],
                0,
                "The object is its derived type from the start, so the override runs, but it sees fields that haven't been set yet."),
            new QuizQuestion(
                "Which declaration gives error CS1721?",
                null,
                ["class Spellblade : Guardian, LeyMage", "class Spellblade : Hero", "sealed class Spellblade : Guardian", "abstract class Spellblade : Hero"],
                0,
                "A class can have only one base class. The others are all fine, as long as Guardian isn't sealed."),
            new QuizQuestion(
                "Hero types and elements both vary. What's usually better than a class for every combination?",
                null,
                ["Inherit for one idea and make the other data, such as an Element property", "A class for every combination", "One giant Hero class with no derived classes", "Deriving each class from two bases"],
                0,
                "With a class per combination, each new element or hero type multiplies the number of classes."),
            new QuizQuestion(
                "Why is a tall tower of classes, like Creature, Monster, Beast, Canine and Wolf, a problem?",
                null,
                ["To understand one class you have to read every layer above it, and changes ripple down", "C# limits inheritance to three levels", "It makes programs run much slower", "Derived classes can't call base in tall towers"],
                0,
                "There's no limit in the language, but every layer is more to read and more to break. Keep families shallow."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.10.c1", "Inheritance or a member: how do you choose?", "Use the is-a test. If the honest sentence is has-a, like a shop has gold, give the class a member instead of a base class."),
            new RecapCard("2.6.10.c2", "Why not call virtual members from a constructor?", "The derived override runs before the derived constructor's body, so it sees fields that are still zero or null."),
            new RecapCard("2.6.10.c3", "How do you avoid a class for every combination?", "Use inheritance for one idea that varies and make the other one data, such as an Element property."),
            new RecapCard("2.6.10.c4", "What does CS1721 mean, and why does C# have that rule?", "A class listed two base classes. C# allows one, which avoids the diamond problem; interfaces (unit 2.8) cover the rest."),
        ],
    };
}
