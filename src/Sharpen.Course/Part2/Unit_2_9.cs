namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.9, Polymorphism: one call doing different things for different kinds of object, from a method that takes any
/// monster, through arrays of the base type and how C# picks the method, to checking an object's type with is, as and
/// casts, and replacing a switch with overrides, ending with a battle round, for someone who has just built families of
/// classes in unit 2.8. Type patterns, as and downcasts wait until lessons 2.9.4 and 2.9.5, so the first three lessons
/// only call members through the base class.
/// </summary>
internal static class Unit_2_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        OneCallManyBehaviours(),
        ArraysOfTheBaseType(),
        HowCSharpPicksTheMethod(),
        IsWithAType(),
        AsAndCastingObjectsSafely(),
        ReplacingASwitchWithPolymorphism(),
        ProjectTheBattleRound(),
    ];

    private static LessonContent OneCallManyBehaviours() => new()
    {
        LessonId = "2.9.1",
        Concept = """
            A fight in Emberfall can throw any kind of monster at you: a wolf, a ghost, a slime, a dragon. The code that runs a monster's turn shouldn't need a separate version for each kind. It should say "attack" once, and let each monster attack in its own way.

            You've already seen this from the inside. In lesson 2.8.5, Monster's TakeTurn called Attack(), and the rat lunged while the wolf bit. This lesson gives the idea its name, and takes it outside the family: any code at all can work with "a monster" and still get each kind's own behaviour.

            **Polymorphism** is one call doing different things depending on the object's real type. The word is Greek for "many forms". `monster.Attack()` is one line of code, but on a wolf it bites, and on a ghost it chills you to the bone.

            Think of a party leader who shouts "Attack!" The warrior swings an axe, the mage hurls fire and the ranger looses an arrow. The leader gives one order, and doesn't need to know how each of them fights. Each one knows their own way.

            **One method for every monster:**

            ```
            var grey = new Wolf("Grey");
            var wisp = new Ghost("Wisp");
            Fight(grey);
            Fight(wisp);

            void Fight(Monster monster)
            {
                Console.WriteLine($"{monster.Name} attacks!");
                monster.Attack();
            }

            abstract class Monster(string name)
            {
                public string Name { get; } = name;

                public abstract void Attack();
            }

            class Wolf(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine("It bites at your leg.");
                }
            }

            class Ghost(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine("Its touch chills you to the bone.");
                }
            }
            ```

            ```text
            Grey attacks!
            It bites at your leg.
            Wisp attacks!
            Its touch chills you to the bone.
            ```

            **Piece by piece:**

            - `void Fight(Monster monster)` is a method, written after the statements as in unit 1.7, and its parameter is a Monster.
            - `Fight(grey)` hands it a wolf. That's allowed, because a wolf is a monster: wherever C# expects a Monster, any kind of monster will do. Lesson 2.9.2 says more about that.
            - Inside Fight, `monster.Name` and `monster.Attack()` are allowed, because every monster has them: Monster declares them.
            - Which Attack runs isn't decided by Fight. It's decided by the object, each time the call happens. Grey is a Wolf, so Wolf's override runs. Wisp is a Ghost, so Ghost's does.
            - Fight never mentions wolves or ghosts. Write a Slime class with its own Attack, and Fight handles slimes without a single change.

            **What polymorphism needs.** Nothing new: it's built from pieces you already have.

            1. A base class with a virtual or abstract member, such as Attack.
            2. Derived classes that override it.
            3. Code that works with the base class, such as a method with a Monster parameter.
            4. A call to the member through the base class. Each object runs its own version.

            **Common mistakes:**

            - Using a member that only one kind has. Inside Fight, `monster.Howl()` is **CS1061**, 'Monster' does not contain a definition for 'Howl', even if wolves have a Howl. Fight can only use what every monster has.
            - Forgetting override. If Attack is abstract and Ghost writes `public void Attack()`, Ghost doesn't compile: **CS0534**, 'Ghost' does not implement inherited abstract member 'Monster.Attack()'. If Attack is virtual, it compiles with warning CS0114, and Fight quietly runs Monster's version for ghosts.
            - Handing over something that isn't a monster. `Fight(new Potion())` is **CS1503**, Argument 1: cannot convert from 'Potion' to 'Monster'.
            """,
        UnderTheHood = """
            Fight was compiled once, before the program ran, and the compiler couldn't know which monsters it would meet. A Slime class written next year still works with it. So for `monster.Attack()`, the compiler doesn't choose a method. It writes an instruction that means "run Attack, in whichever version this object has". Each time the call runs, the runtime looks at the object, finds the class it was made from, and runs that class's version, using the table of virtual methods from lesson 2.8.5.

            The compiler still checks everything it can. It knows monster is a Monster, so it checks that Monster has an Attack, and it refuses Howl, which Monster doesn't have.

            You'll sometimes hear overloading (lesson 1.13.2) called a kind of polymorphism too, because one name has several versions. But C# picks an overload while it compiles, from the types written in the code. When C# programmers say polymorphism on its own, they mean this kind: an override, chosen while the program runs, by the object.

            It's the reason inheritance is worth having. Emberfall's design calls for hundreds of kinds of foe. With polymorphism, the code for a fight is written once, and each new foe only brings its own class.
            """,
        Examples =
        [
            new WorkedExample(
                "One Fight, any monster",
                """
                Fight(new Wolf("Grey"));
                Fight(new Ghost("Wisp"));
                Fight(new Slime("Ooze"));

                void Fight(Monster monster)
                {
                    Console.WriteLine($"{monster.Name} attacks!");
                    monster.Attack();
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract void Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine("It bites at your leg.");
                    }
                }

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine("Its touch chills you to the bone.");
                    }
                }

                class Slime(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine("It swallows your boots.");
                    }
                }
                """,
                """
                This prints a pair of lines for each monster: `Grey attacks!` and the bite, `Wisp attacks!` and the chill, then `Ooze attacks!` and `It swallows your boots.`.

                Fight is the method from the Concept, unchanged. The slime is new, and all it took was a class that overrides Attack. `new Slime("Ooze")` goes straight into the call: there's no need for a variable when you only use the object once.

                **Try this:** add a Bat class whose Attack prints `It dives at your face.`, and fight a bat called Flit. Fight doesn't change.
                """),
            new WorkedExample(
                "Each kind's own number",
                """
                Hit(new Rat("Nibbles"), 10);
                Hit(new Golem("Granite"), 10);

                void Hit(Monster target, int damage)
                {
                    int taken = Math.Max(damage - target.Armour, 0);
                    Console.WriteLine($"You hit {target.Name} for {damage}. Armour {target.Armour}, so {taken} gets through.");
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                    public virtual int Armour => 0;
                }

                class Rat(string name) : Monster(name)
                {
                }

                class Golem(string name) : Monster(name)
                {
                    public override int Armour => 6;
                }
                """,
                """
                This prints:

                ```text
                You hit Nibbles for 10. Armour 0, so 10 gets through.
                You hit Granite for 10. Armour 6, so 4 gets through.
                ```

                Polymorphism works for properties too. Armour is virtual, with 0 as its usual answer. Rat doesn't override it, so a rat's armour is Monster's 0. Golem overrides it with 6. Hit reads `target.Armour` without knowing which kind it has, and each object gives its own answer.

                **Try this:** add a Skeleton class with an Armour of 2, and hit a skeleton for 10. You should see 8 get through.
                """),
            new WorkedExample(
                "Items behave too",
                """
                UseItem(new Potion("healing potion"));
                UseItem(new Torch("torch"));

                void UseItem(Item item)
                {
                    Console.Write($"You use the {item.Name}. ");
                    item.Use();
                }

                abstract class Item(string name)
                {
                    public string Name { get; } = name;

                    public abstract void Use();
                }

                class Potion(string name) : Item(name)
                {
                    public override void Use()
                    {
                        Console.WriteLine("Warmth spreads through you: +20 health.");
                    }
                }

                class Torch(string name) : Item(name)
                {
                    public override void Use()
                    {
                        Console.WriteLine("The shadows draw back.");
                    }
                }
                """,
                """
                This prints `You use the healing potion. Warmth spreads through you: +20 health.` and then `You use the torch. The shadows draw back.`.

                It's the same idea with another family. UseItem only knows it has an item. The Write prints the start of the line, and each item's own Use finishes it. A bag full of different things can all be used the same way.

                **Try this:** add a Rope item whose Use prints `You tie it to a tree and climb down.`, and use it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Fight(new Ghost("Wisp"));
                Fight(new Wolf("Grey"));

                void Fight(Monster monster)
                {
                    monster.Attack();
                }

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;

                    public abstract void Attack();
                }

                class Wolf(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} bites.");
                    }
                }

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name} chills you.");
                    }
                }
                """,
                "What does this print?",
                ["Wisp chills you. / Grey bites.", "Grey bites. / Wisp chills you.", "Nothing: Monster's Attack has no body", "Error: Fight takes a Monster, so it can't be given a Ghost"],
                0,
                "Each call runs the Attack of the object it's given: first the ghost's, then the wolf's. A ghost is a monster, so Fight takes it happily."),
            new PredictQuestion(
                """
                Shout(new Hero("Pip"));
                Shout(new Guardian("Bram"));

                void Shout(Hero hero)
                {
                    Console.WriteLine($"{hero.Name}: {hero.BattleCry}");
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public virtual string BattleCry => "For Emberfall!";
                }

                class Guardian(string name) : Hero(name)
                {
                    public override string BattleCry => "Behind me!";
                }
                """,
                "What does this print?",
                ["Pip: For Emberfall! / Bram: Behind me!", "Pip: For Emberfall! / Bram: For Emberfall!", "Error: Shout takes a Hero, so it can't take a Guardian", "Bram: Behind me!"],
                0,
                "Pip is a plain Hero, so he gets the usual cry. Bram is a Guardian, whose override replaces it, even inside Shout, which only knows it has a hero."),
            new PredictQuestion(
                """
                Fight(new Wolf());

                void Fight(Monster monster)
                {
                    monster.Howl();
                }

                abstract class Monster
                {
                    public abstract void Attack();
                }

                class Wolf : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The wolf bites.");
                    }

                    public void Howl()
                    {
                        Console.WriteLine("The wolf howls.");
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS1061: Monster has no Howl, even though wolves do", "Nothing: it prints The wolf howls.", "Error CS0534: Wolf must override Howl", "Warning CS0114, then it prints The wolf howls."],
                0,
                "Inside Fight, monster could be any kind of monster, and not every monster can howl. Fight may only use members that Monster itself has."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A slime joins the fight",
                Prompt = """
                    Add a class `Slime`, derived from Monster, whose Attack prints `It swallows your boots.`. Make a slime called Ooze, and pass it to Fight after Grey, without changing Fight, so the program prints:

                    ```text
                    Grey attacks!
                    It bites at your leg.
                    Ooze attacks!
                    It swallows your boots.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey");
                    Fight(grey);

                    void Fight(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} attacks!");
                        monster.Attack();
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("It bites at your leg.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey attacks!\nIt bites at your leg.\nOoze attacks!\nIt swallows your boots.",
                MustContain = ["class Slime(string name) : Monster(name)"],
                MustNotContain = ["Ooze attacks"],
                Hint = "Copy the shape of Wolf: class Slime(string name) : Monster(name), with an override of Attack. Then one more call to Fight.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var ooze = new Slime("Ooze");
                    Fight(grey);
                    Fight(ooze);

                    void Fight(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} attacks!");
                        monster.Attack();
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("It bites at your leg.");
                        }
                    }

                    class Slime(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("It swallows your boots.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Two monsters, one Fight",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name` and an abstract method `Attack`. Derive `Bat`, whose Attack prints `It dives at your face.`, and `Troll`, whose Attack prints `It swings a club the size of a door.`. Write a method `Fight(Monster monster)` that prints `-- `, the name and `'s turn --`, then calls Attack. Fight a bat called Flit and a troll called Gnarl:

                    ```text
                    -- Flit's turn --
                    It dives at your face.
                    -- Gnarl's turn --
                    It swings a club the size of a door.
                    ```
                    """,
                ExpectedOutput = "-- Flit's turn --\nIt dives at your face.\n-- Gnarl's turn --\nIt swings a club the size of a door.",
                MustContain = ["void Fight(Monster monster)", "monster.Attack()", "public abstract void Attack()"],
                MustNotContain = ["Flit's turn", "Gnarl's turn"],
                Hint = "Fight is written once, after the statements, and uses only what Monster has: Name and Attack. Each class's override supplies its own line.",
                Solution = """
                    Fight(new Bat("Flit"));
                    Fight(new Troll("Gnarl"));

                    void Fight(Monster monster)
                    {
                        Console.WriteLine($"-- {monster.Name}'s turn --");
                        monster.Attack();
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Bat(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("It dives at your face.");
                        }
                    }

                    class Troll(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("It swings a club the size of a door.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Use anything in the bag",
                Prompt = """
                    Write `abstract class Item(string name)` with a read-only `Name` and an abstract method `Use`. Derive `Potion`, whose Use prints `You feel stronger: +20 health.`, and `Torch`, whose Use prints `The shadows draw back.`. Write a method `UseItem(Item item)` that prints `You use the `, the name and a full stop, then calls Use. Use a healing potion and then a torch:

                    ```text
                    You use the healing potion.
                    You feel stronger: +20 health.
                    You use the torch.
                    The shadows draw back.
                    ```
                    """,
                ExpectedOutput = "You use the healing potion.\nYou feel stronger: +20 health.\nYou use the torch.\nThe shadows draw back.",
                MustContain = ["void UseItem(Item item)", "item.Use()"],
                MustNotContain = ["use the healing", "use the torch"],
                Hint = "It's the Fight pattern with items: an abstract Use in Item, an override in each derived class, and a method whose parameter is an Item.",
                Solution = """
                    UseItem(new Potion("healing potion"));
                    UseItem(new Torch("torch"));

                    void UseItem(Item item)
                    {
                        Console.WriteLine($"You use the {item.Name}.");
                        item.Use();
                    }

                    abstract class Item(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Use();
                    }

                    class Potion(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine("You feel stronger: +20 health.");
                        }
                    }

                    class Torch(string name) : Item(name)
                    {
                        public override void Use()
                        {
                            Console.WriteLine("The shadows draw back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Any monster will do",
                Prompt = """
                    This doesn't compile: **CS1503**, Argument 1: cannot convert from 'Ghost' to 'Wolf'. Fight only takes wolves. Change one word so Fight takes any kind of monster, and the program prints:

                    ```text
                    Grey attacks!
                    Grey bites at your leg.
                    Wisp attacks!
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                StarterCode = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Wolf monster)
                    {
                        Console.WriteLine($"{monster.Name} attacks!");
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey attacks!\nGrey bites at your leg.\nWisp attacks!\nWisp's touch chills you to the bone.",
                MustContain = ["void Fight(Monster monster)"],
                Hint = "A ghost isn't a wolf, but both are monsters. Which type should the parameter be?",
                Solution = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} attacks!");
                        monster.Attack();
                    }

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
                Id = "2.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: battle cries",
                Prompt = """
                    Without looking back, write `abstract class Hero(string name)` with a read-only `Name` and an abstract read-only property `BattleCry`, a string. Derive `Guardian`, whose cry is `Behind me!`, and `Ranger`, whose cry is `Eyes on the treeline.`. Write a method `Rally(Hero hero)` that prints the name, a colon and the cry. Rally Bram the guardian and Wren the ranger:

                    ```text
                    Bram: Behind me!
                    Wren: Eyes on the treeline.
                    ```
                    """,
                ExpectedOutput = "Bram: Behind me!\nWren: Eyes on the treeline.",
                MustContain = ["void Rally(Hero hero)", "public abstract string BattleCry", "public override string BattleCry"],
                MustNotContain = ["Bram:", "Wren:"],
                Hint = "An abstract property is written public abstract string BattleCry { get; }, and each override can be one line with =>.",
                Solution = """
                    Rally(new Guardian("Bram"));
                    Rally(new Ranger("Wren"));

                    void Rally(Hero hero)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.BattleCry}");
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string BattleCry { get; }
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string BattleCry => "Behind me!";
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        public override string BattleCry => "Eyes on the treeline.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Armour soaks it up",
                Prompt = """
                    Write `class Monster(string name)`, not abstract this time, with a read-only `Name` and a virtual read-only property `Armour` that is 0. Derive `Golem`, with an Armour of 6, and `Skeleton`, with an Armour of 2. Write a method `Shoot(Monster target, int damage)` that works out the damage minus the target's armour, never below 0, and prints how much the target takes. Shoot a plain monster called Rat, then Granite the golem, then Rattle the skeleton, each for 5:

                    ```text
                    Rat takes 5.
                    Granite takes 0.
                    Rattle takes 3.
                    ```
                    """,
                ExpectedOutput = "Rat takes 5.\nGranite takes 0.\nRattle takes 3.",
                MustContain = ["void Shoot(Monster target, int damage)", "public virtual int Armour", "target.Armour"],
                MustNotContain = ["takes 5", "takes 0", "takes 3"],
                Hint = "Math.Max(damage - target.Armour, 0) keeps it from going below 0. The rat has no override, so it uses Monster's 0.",
                Solution = """
                    Shoot(new Monster("Rat"), 5);
                    Shoot(new Golem("Granite"), 5);
                    Shoot(new Skeleton("Rattle"), 5);

                    void Shoot(Monster target, int damage)
                    {
                        int taken = Math.Max(damage - target.Armour, 0);
                        Console.WriteLine($"{target.Name} takes {taken}.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public virtual int Armour => 0;
                    }

                    class Golem(string name) : Monster(name)
                    {
                        public override int Armour => 6;
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override int Armour => 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two methods become one",
                Prompt = """
                    This program works, but FightWolf and FightGhost are the same method written twice, and every new kind of monster would need another. Replace them both with one method, `Fight(Monster monster)`, that works for every monster. It should still print:

                    ```text
                    Grey attacks!
                    Grey bites at your leg.
                    Wisp attacks!
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                StarterCode = """
                    FightWolf(new Wolf("Grey"));
                    FightGhost(new Ghost("Wisp"));

                    void FightWolf(Wolf wolf)
                    {
                        Console.WriteLine($"{wolf.Name} attacks!");
                        wolf.Attack();
                    }

                    void FightGhost(Ghost ghost)
                    {
                        Console.WriteLine($"{ghost.Name} attacks!");
                        ghost.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey attacks!\nGrey bites at your leg.\nWisp attacks!\nWisp's touch chills you to the bone.",
                MustContain = ["void Fight(Monster monster)"],
                MustNotContain = ["FightWolf", "FightGhost"],
                Hint = "The two methods only differ in their parameter's type. Both wolves and ghosts are monsters.",
                Solution = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} attacks!");
                        monster.Attack();
                    }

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
                Id = "2.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The enemy's turn",
                Prompt = """
                    Write `class Hero(string name, int health)` with a read-only `Name`, a `Health` with a private set, and a method `TakeHit(int damage)` that lowers Health, never below 0.

                    Write `abstract class Monster(string name, int damage)` with read-only `Name` and `Damage`, and an abstract read-only property `Verb`. Derive `Wolf`, which passes 7 damage up and whose verb is `bites`, and `Bandit`, which passes 9 up and whose verb is `stabs`. Each takes only a name.

                    Write a method `EnemyTurn(Monster monster, Hero hero)` that hits the hero for the monster's damage, then prints what happened. Ayla starts with 30 health. Grey the wolf, Vex the bandit and Grey again each take a turn:

                    ```text
                    Grey bites Ayla for 7. Ayla has 23 health left.
                    Vex stabs Ayla for 9. Ayla has 14 health left.
                    Grey bites Ayla for 7. Ayla has 7 health left.
                    ```
                    """,
                ExpectedOutput = "Grey bites Ayla for 7. Ayla has 23 health left.\nVex stabs Ayla for 9. Ayla has 14 health left.\nGrey bites Ayla for 7. Ayla has 7 health left.",
                MustContain = ["void EnemyTurn(Monster monster, Hero hero)", "public abstract string Verb", "hero.TakeHit(monster.Damage)"],
                MustNotContain = ["for 7.", "for 9.", "23 health", "14 health"],
                Hint = "Wolf passes 7 up with : Monster(name, 7). EnemyTurn calls hero.TakeHit(monster.Damage) first, so the health it prints is already lower.",
                Solution = """
                    var ayla = new Hero("Ayla", 30);
                    var grey = new Wolf("Grey");
                    var vex = new Bandit("Vex");

                    EnemyTurn(grey, ayla);
                    EnemyTurn(vex, ayla);
                    EnemyTurn(grey, ayla);

                    void EnemyTurn(Monster monster, Hero hero)
                    {
                        hero.TakeHit(monster.Damage);
                        Console.WriteLine($"{monster.Name} {monster.Verb} {hero.Name} for {monster.Damage}. {hero.Name} has {hero.Health} health left.");
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                        }
                    }

                    abstract class Monster(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }
                    }

                    class Wolf(string name) : Monster(name, 7)
                    {
                        public override string Verb => "bites";
                    }

                    class Bandit(string name) : Monster(name, 9)
                    {
                        public override string Verb => "stabs";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.1.d1",
                Prompt = """
                    Each monster should attack in its own way, but Sharpen reports **CS1061**: 'Monster' does not contain a definition for 'Bite'. Fix Fight so the program prints:

                    ```text
                    Grey bites at your leg.
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                BrokenCode = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        monster.Bite();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nWisp's touch chills you to the bone.",
                Hint = "Fight only knows it has a monster, and not every monster bites. Which member does every monster have?",
                Solution = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.1.d2",
                Prompt = """
                    Wisp should chill you to the bone, but in Fight he lunges like any monster, and Sharpen shows warning CS0114: 'Ghost.Attack()' hides inherited member 'Monster.Attack()'. Fix Ghost so the program prints:

                    ```text
                    Grey bites at your leg.
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                BrokenCode = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        monster.Attack();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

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

                    class Ghost(string name) : Monster(name)
                    {
                        public void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nWisp's touch chills you to the bone.",
                Hint = "Without override, Ghost's Attack only hides Monster's, so a call through a Monster never finds it. Compare it with Wolf's.",
                Solution = """
                    Fight(new Wolf("Grey"));
                    Fight(new Ghost("Wisp"));

                    void Fight(Monster monster)
                    {
                        monster.Attack();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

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
                "What is polymorphism?",
                null,
                ["One call doing different things depending on the object's real type", "A class with more than one constructor", "Several methods with the same name and different parameters", "Copying one object into many variables"],
                0,
                "monster.Attack() is one call, but a wolf bites and a ghost chills: the object's own class decides what happens."),
            new QuizQuestion(
                "Fight(Monster monster) calls monster.Attack(). You pass it a ghost. Whose Attack runs?",
                null,
                ["Ghost's override, because the object is a ghost", "Monster's, because the parameter is a Monster", "Both, Monster's first", "None: Fight can't take a ghost"],
                0,
                "The parameter says what Fight may use; the object decides which version runs."),
            new QuizQuestion(
                "Only Wolf has a Howl method. What happens here?",
                "void Fight(Monster monster)\n{\n    monster.Howl();\n}",
                ["Error CS1061: Fight can only use members that every Monster has", "It works whenever a wolf is passed in", "It crashes when a ghost is passed in", "Warning CS0114, and it runs"],
                0,
                "The compiler checks against Monster, and Monster has no Howl. It doesn't matter what you plan to pass in."),
            new QuizQuestion(
                "You add a Slime class that overrides Attack. What must change in Fight(Monster monster)?",
                null,
                ["Nothing: Fight already works for every kind of monster", "It needs an if for slimes", "It needs a FightSlime partner", "Fight must be marked virtual"],
                0,
                "That's the point of polymorphism: code written for the base class works for kinds that didn't exist when it was written."),
            new QuizQuestion(
                "Which of these does polymorphism not need?",
                null,
                ["A switch that checks each kind of monster", "A virtual or abstract member in the base class", "Overrides in the derived classes", "Code that works with the base class"],
                0,
                "Polymorphism replaces the checking: each object already knows how to do its own job."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.1.c1", "What is polymorphism?", "One call doing different things depending on the object's real type: monster.Attack() bites on a wolf and chills on a ghost."),
            new RecapCard("2.9.1.c2", "Can a method with a Monster parameter be given a Wolf?", "Yes. A wolf is a monster, so any kind of monster can go where a Monster is expected."),
            new RecapCard("2.9.1.c3", "Inside Fight(Monster monster), which members can you use?", "Only the ones every Monster has: the members Monster declares. Each object then runs its own override of them."),
            new RecapCard("2.9.1.c4", "What does polymorphism need?", "A virtual or abstract member, overrides in derived classes, and code that calls the member through the base class."),
        ],
    };

    private static LessonContent ArraysOfTheBaseType() => new()
    {
        LessonId = "2.9.2",
        Concept = """
            An encounter is rarely one monster. Two wolves and a ghost come out of the mist together. Lesson 2.7.3 kept objects in arrays, but every element was the same class: a `Wolf[]` holds wolves and nothing else. An encounter needs one array that can hold any kind of monster, and one loop that gives each of them its turn.

            A `Monster[]` does exactly that. Each element can be a wolf, a ghost, a slime: any kind of monster at all.

            It works because of an **upcast**: treating an object as its base type, such as keeping a Goblin in a Monster variable. You've done one already, in lesson 2.9.1: `Fight(grey)` put a wolf into a Monster parameter. Putting a wolf into a Monster array is the same thing. It's called "up" because in a drawing of a class hierarchy (lesson 2.8.2), the base class sits above the classes derived from it.

            Think of a quiver. It takes arrows, any arrows: broadheads, fire arrows, blunts. Each one is an arrow, so each one fits. And when you loose one, it flies its own way.

            **A mixed encounter:**

            ```
            Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp"), new Wolf("Ash")];

            foreach (Monster monster in encounter)
            {
                monster.Attack();
            }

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

            class Ghost(string name) : Monster(name)
            {
                public override void Attack()
                {
                    Console.WriteLine($"{Name}'s touch chills you to the bone.");
                }
            }
            ```

            ```text
            Grey bites at your leg.
            Wisp's touch chills you to the bone.
            Ash bites at your leg.
            ```

            **Piece by piece:**

            - `Monster[]` is an array whose elements are monsters. Any kind of monster fits in any element.
            - In the collection expression, each `new Wolf(...)` and `new Ghost(...)` is upcast to Monster as it goes in. You write nothing to make that happen: C# does it for you.
            - `foreach (Monster monster in encounter)` hands you each element as a Monster. `var` works too, and gives the same type.
            - `monster.Attack()` is one line, run three times on three objects: polymorphism, as in lesson 2.9.1. Each object runs its own version.
            - Put a slime in the array, and the loop needs no change at all.

            **Upcasts happen everywhere.** A derived object can go anywhere its base type is expected, and C# upcasts it for you:

            - a variable: `Monster foe = new Wolf("Grey");`
            - a parameter: `Fight(grey)`, as in lesson 2.9.1
            - an array element, as above
            - a return value: a method that returns a Monster can `return new Ghost("Wisp");`

            **The rules:**

            1. A derived object can go wherever its base type is expected. That's an upcast, and it needs no cast.
            2. An upcast never fails, because every wolf really is a monster.
            3. The object doesn't change. A wolf in a Monster array is still a whole wolf, and still attacks like one.
            4. Through the array, you can use what every Monster has. Lesson 2.9.3 explains why.
            5. Choose an element type that has everything the loop needs: usually the family's base class.

            **Common mistakes:**

            - Letting the compiler choose the type. `var encounter = new[] { new Wolf("Grey"), new Ghost("Wisp") };` is **CS0826**, No best type found for implicitly-typed array. The compiler only looks at the elements' own types, and neither Wolf nor Ghost can hold the other. Write the type yourself: `Monster[] encounter = [...]`.
            - Too narrow a type. `Wolf[] encounter = [new Wolf("Grey"), new Ghost("Wisp")];` is **CS0029**, Cannot implicitly convert type 'Ghost' to 'Wolf'. A ghost isn't a wolf.
            - Something from another family. A potion in a `Monster[]` is **CS0029** too: only monsters fit.
            """,
        UnderTheHood = """
            A `Monster[]` doesn't hold monsters. As lesson 2.7.3 said, an array of objects holds references, and every reference is the same size, whatever kind of object it points at. That's why one array can mix wolves and ghosts: each element is only a reference, and the objects themselves live elsewhere.

            So an upcast does no work at all. The reference to the wolf is copied into the element as it is. Nothing about the object is converted, copied or trimmed: it keeps every field a wolf has, even ones Monster has never heard of. That's why an upcast can't fail, and costs nothing.

            One old corner of C# is worth knowing about. It lets you treat a whole `Wolf[]` as a `Monster[]`:

            ```
            Wolf[] pack = [new Wolf("Grey"), new Wolf("Ash")];
            Monster[] monsters = pack;
            monsters[0] = new Ghost("Wisp");
            ```

            That compiles, because a ghost is a monster. But the array really is a `Wolf[]`, and a ghost isn't a wolf, so the last line stops the program with an ArrayTypeMismatchException. The runtime checks every store into an array like this, to catch exactly that. Stay clear of it by making each array with the type you mean, such as `Monster[] encounter = [...]`.

            The lists of unit 3.1 can hold a family of objects in the same way, and they don't have this corner at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A mixed encounter",
                """
                Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp"), new Wolf("Ash")];

                foreach (Monster monster in encounter)
                {
                    monster.Attack();
                }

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

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name}'s touch chills you to the bone.");
                    }
                }
                """,
                """
                This prints Grey's bite, Wisp's chill and Ash's bite, in the order they sit in the array.

                The array's type is Monster[], so it takes both kinds. The loop's variable is a Monster, and each time round, Attack runs the version for the object in that element: Wolf's, then Ghost's, then Wolf's again.

                **Try this:** add a Slime class whose Attack prints `{Name} swallows your boots.`, and put a slime called Ooze at the end of the array. The loop doesn't change.
                """),
            new WorkedExample(
                "What's the camp worth?",
                """
                Monster[] camp = [new Goblin("Snag"), new Goblin("Nix"), new Ogre("Grum")];
                int totalXp = 0;

                foreach (Monster monster in camp)
                {
                    totalXp += monster.Xp;
                }

                Console.WriteLine($"The camp is worth {totalXp} XP.");

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                    public abstract int Xp { get; }
                }

                class Goblin(string name) : Monster(name)
                {
                    public override int Xp => 20;
                }

                class Ogre(string name) : Monster(name)
                {
                    public override int Xp => 75;
                }
                """,
                """
                This prints `The camp is worth 115 XP.`: 20 for each goblin and 75 for the ogre.

                It's the running total from lesson 1.5.5, over a mixed array. Xp is abstract, so every kind of monster must say what it's worth, and `monster.Xp` gives each one's own answer. The loop never needs to know which kind it's adding.

                **Try this:** add a Wolf worth 30 XP to the camp. The total becomes 145.
                """),
            new WorkedExample(
                "A method that returns any monster",
                """
                Monster[] wave = [Spawn(1), Spawn(2), Spawn(3)];

                foreach (Monster monster in wave)
                {
                    monster.Attack();
                }

                Monster Spawn(int roll)
                {
                    if (roll % 2 == 0)
                    {
                        return new Ghost("Wisp");
                    }

                    return new Wolf("Grey");
                }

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

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name}'s touch chills you to the bone.");
                    }
                }
                """,
                """
                This prints `Grey bites at your leg.`, then `Wisp's touch chills you to the bone.`, then Grey's bite again.

                Spawn's return type is Monster, so it can return a wolf or a ghost: each `return` upcasts the new object to Monster on the way out. Whoever calls Spawn only knows they'll get a monster, which is all the array needs. An even roll makes a ghost, and an odd one makes a wolf.

                **Try this:** change the array to `[Spawn(2), Spawn(4), Spawn(5)]` and work out what it prints before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster[] encounter = [new Ghost("Wisp"), new Wolf("Grey"), new Ghost("Shade")];

                foreach (Monster monster in encounter)
                {
                    monster.Attack();
                }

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

                class Ghost(string name) : Monster(name)
                {
                    public override void Attack()
                    {
                        Console.WriteLine($"{Name}'s touch chills you to the bone.");
                    }
                }
                """,
                "What does this print?",
                ["Wisp's chill, Grey's bite, then Shade's chill", "Grey's bite, then the two chills", "Three bites: the loop's variable is a Monster", "Error: one array can't hold wolves and ghosts"],
                0,
                "Each element is a different object, and each runs its own Attack, in the order the array holds them."),
            new PredictQuestion(
                """
                Item[] bag = [new Gem("Ruby"), new Rope("Rope"), new Gem("Opal")];
                int total = 0;

                foreach (Item item in bag)
                {
                    total += item.Price;
                }

                Console.WriteLine(total);

                abstract class Item(string name)
                {
                    public string Name { get; } = name;
                    public abstract int Price { get; }
                }

                class Gem(string name) : Item(name)
                {
                    public override int Price => 40;
                }

                class Rope(string name) : Item(name)
                {
                    public override int Price => 3;
                }
                """,
                "What does this print?",
                ["83", "43", "120", "9"],
                0,
                "Two gems at 40 and a rope at 3: 40 + 3 + 40 is 83. Each item gives its own Price."),
            new PredictQuestion(
                """
                var mix = new[] { new Wolf("Grey"), new Ghost("Wisp") };
                """,
                "Wolf and Ghost are both derived from Monster. What does the compiler say?",
                ["Error CS0826: it can't find a best type for the array", "Nothing: it makes a Monster[]", "Nothing: it makes an object[]", "Error CS0029: a ghost isn't a wolf"],
                0,
                "The compiler only chooses among the elements' own types, and neither Wolf nor Ghost can hold the other. It never goes looking for a base class. Write Monster[] yourself."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the ghost",
                Prompt = """
                    Put Wisp the ghost into the encounter, between Grey and Ash, so the program prints:

                    ```text
                    Grey bites at your leg.
                    Wisp's touch chills you to the bone.
                    Ash bites at your leg.
                    ```
                    """,
                StarterCode = """
                    Monster[] encounter = [new Wolf("Grey"), new Wolf("Ash")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nWisp's touch chills you to the bone.\nAsh bites at your leg.",
                MustContain = ["new Ghost(\"Wisp\")"],
                Hint = "The array is a Monster[], so a ghost fits in it. Add new Ghost(\"Wisp\") between the two wolves.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp"), new Wolf("Ash")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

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
                Id = "2.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Three kinds, one loop",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name` and an abstract method `Attack`. Derive `Spider`, whose Attack prints the name followed by `spins a web around your feet.`, `Bat`, which prints the name followed by `dives at your face.`, and `Troll`, which prints the name followed by `swings a club the size of a door.`. Put a spider called Silk, a bat called Flit and a troll called Gnarl into one `Monster[]`, in that order, and give each its attack with one loop:

                    ```text
                    Silk spins a web around your feet.
                    Flit dives at your face.
                    Gnarl swings a club the size of a door.
                    ```
                    """,
                ExpectedOutput = "Silk spins a web around your feet.\nFlit dives at your face.\nGnarl swings a club the size of a door.",
                MustContain = ["Monster[]", "foreach (", ".Attack()"],
                MustNotContain = ["Silk spins", "Flit dives", "Gnarl swings"],
                Hint = "Monster[] encounter = [new Spider(\"Silk\"), ...]; then a foreach that calls Attack on each element.",
                Solution = """
                    Monster[] encounter = [new Spider("Silk"), new Bat("Flit"), new Troll("Gnarl")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Attack();
                    }

                    class Spider(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} spins a web around your feet.");
                        }
                    }

                    class Bat(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} dives at your face.");
                        }
                    }

                    class Troll(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} swings a club the size of a door.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "What the bag is worth",
                Prompt = """
                    Write `abstract class Item(string name)` with a read-only `Name` and an abstract read-only property `Price`, an int. Derive `Gem` (40 gold), `Rope` (3 gold) and `Potion` (15 gold). Put a gem called Ruby, a rope called Rope and two potions called Healing potion into one `Item[]`. Loop over it to print each item and its price, and add the prices up as you go:

                    ```text
                    Ruby: 40 gold
                    Rope: 3 gold
                    Healing potion: 15 gold
                    Healing potion: 15 gold
                    The bag is worth 73 gold.
                    ```
                    """,
                ExpectedOutput = "Ruby: 40 gold\nRope: 3 gold\nHealing potion: 15 gold\nHealing potion: 15 gold\nThe bag is worth 73 gold.",
                MustContain = ["Item[]", "public abstract int Price"],
                MustNotContain = ["73", "40 gold", "15 gold"],
                Hint = "Start a total at 0 before the loop, and add item.Price each time round. Each kind's Price is one line with =>.",
                Solution = """
                    Item[] bag = [new Gem("Ruby"), new Rope("Rope"), new Potion("Healing potion"), new Potion("Healing potion")];
                    int total = 0;

                    foreach (Item item in bag)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                        total += item.Price;
                    }

                    Console.WriteLine($"The bag is worth {total} gold.");

                    abstract class Item(string name)
                    {
                        public string Name { get; } = name;
                        public abstract int Price { get; }
                    }

                    class Gem(string name) : Item(name)
                    {
                        public override int Price => 40;
                    }

                    class Rope(string name) : Item(name)
                    {
                        public override int Price => 3;
                    }

                    class Potion(string name) : Item(name)
                    {
                        public override int Price => 15;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The party's sheets",
                Prompt = """
                    Every calling in Emberfall has its own resource. Write `abstract class Hero(string name)` with a read-only `Name` and an abstract read-only property `Resource`, a string. Derive `Guardian` (`rage`), `Ranger` (`focus`) and `LeyMage` (`mana`). Put Bram the guardian, Wren the ranger and Isolde the ley-mage into one `Hero[]`, and print each one's line from a loop:

                    ```text
                    Bram fights with rage.
                    Wren fights with focus.
                    Isolde fights with mana.
                    ```
                    """,
                ExpectedOutput = "Bram fights with rage.\nWren fights with focus.\nIsolde fights with mana.",
                MustContain = ["Hero[]", "public abstract string Resource"],
                MustNotContain = ["with rage", "with focus", "with mana"],
                Hint = "The array's type is the base class, Hero[]. One WriteLine inside the loop reads hero.Resource.",
                Solution = """
                    Hero[] party = [new Guardian("Bram"), new Ranger("Wren"), new LeyMage("Isolde")];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name} fights with {hero.Resource}.");
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Resource { get; }
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Resource => "rage";
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        public override string Resource => "focus";
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Resource => "mana";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the strongest foe",
                Prompt = """
                    Without looking back, write `abstract class Monster(string name, int health)` with read-only `Name` and `Health`. Derive `Wolf` (45 health), `Ogre` (90) and `Bat` (20), each taking only a name. Put Grey the wolf, Grum the ogre and Flit the bat into a `Monster[]`, and find the one with the most health, keeping the best so far in a `Monster` variable as lesson 1.8.6 did with numbers:

                    ```text
                    The strongest is Grum, with 90 health.
                    ```
                    """,
                ExpectedOutput = "The strongest is Grum, with 90 health.",
                MustContain = ["Monster[]", "Monster strongest"],
                MustNotContain = ["Grum, with", "90 health"],
                Hint = "Start with Monster strongest = encounter[0];, then swap it for any monster with more health. Each class passes its own health up: : Monster(name, 45).",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Ogre("Grum"), new Bat("Flit")];
                    Monster strongest = encounter[0];

                    foreach (Monster monster in encounter)
                    {
                        if (monster.Health > strongest.Health)
                        {
                            strongest = monster;
                        }
                    }

                    Console.WriteLine($"The strongest is {strongest.Name}, with {strongest.Health} health.");

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Wolf(string name) : Monster(name, 45)
                    {
                    }

                    class Ogre(string name) : Monster(name, 90)
                    {
                    }

                    class Bat(string name) : Monster(name, 20)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One array, not two",
                Prompt = """
                    This program keeps wolves and ghosts in two arrays, with two loops that do the same thing. Replace them with one `Monster[]`, holding all three in the same order, and one loop. It should still print:

                    ```text
                    Grey bites at your leg.
                    Ash bites at your leg.
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                StarterCode = """
                    Wolf[] wolves = [new Wolf("Grey"), new Wolf("Ash")];
                    Ghost[] ghosts = [new Ghost("Wisp")];

                    foreach (Wolf wolf in wolves)
                    {
                        wolf.Attack();
                    }

                    foreach (Ghost ghost in ghosts)
                    {
                        ghost.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nAsh bites at your leg.\nWisp's touch chills you to the bone.",
                MustContain = ["Monster[]"],
                MustNotContain = ["Wolf[]", "Ghost[]"],
                Hint = "The base class's array holds both kinds, so the two loops become one.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Wolf("Ash"), new Ghost("Wisp")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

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
                Id = "2.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who flees?",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name` and a virtual read-only property `FleesWhenHurt` that is true. Derive `Wolf` and `Bandit`, which keep it, and `Skeleton` and `Zombie`, which override it with false. Put Grey the wolf, Rattle the skeleton, Vex the bandit and Groan the zombie into a `Monster[]`. Print a line for each, then how many of them will flee:

                    ```text
                    Grey: flees when hurt
                    Rattle: fights to the end
                    Vex: flees when hurt
                    Groan: fights to the end
                    2 of 4 will flee.
                    ```
                    """,
                ExpectedOutput = "Grey: flees when hurt\nRattle: fights to the end\nVex: flees when hurt\nGroan: fights to the end\n2 of 4 will flee.",
                MustContain = ["public virtual bool FleesWhenHurt", "public override bool FleesWhenHurt", "Monster[]"],
                MustNotContain = ["2 of 4"],
                Hint = "Count with a variable that starts at 0, and use encounter.Length for the number of monsters. Wolf and Bandit have empty braces: they keep Monster's true.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex"), new Zombie("Groan")];
                    int fleeing = 0;

                    foreach (Monster monster in encounter)
                    {
                        if (monster.FleesWhenHurt)
                        {
                            fleeing++;
                            Console.WriteLine($"{monster.Name}: flees when hurt");
                        }
                        else
                        {
                            Console.WriteLine($"{monster.Name}: fights to the end");
                        }
                    }

                    Console.WriteLine($"{fleeing} of {encounter.Length} will flee.");

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public virtual bool FleesWhenHurt => true;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Bandit(string name) : Monster(name)
                    {
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                        public override bool FleesWhenHurt => false;
                    }

                    class Zombie(string name) : Monster(name)
                    {
                        public override bool FleesWhenHurt => false;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A volley of arrows",
                Prompt = """
                    Write `abstract class Monster(string name, int health)` with a read-only `Name`, a `Health` with a private set, and a virtual read-only property `Armour` that is 0. Give it a method `TakeHit(int damage)`: the monster takes the damage minus its armour (never below 0), its Health never goes below 0, and it prints what it took, then either its health left or `Down!`.

                    Derive `Wolf` (45 health), `Golem` (60 health, Armour 6) and `Imp` (10 health), each taking only a name. A volley of arrows hits Grey the wolf, Granite the golem and Flick the imp for 10 each. Then print how many are still standing:

                    ```text
                    Your arrows rain down on the camp.
                    Grey takes 10. 35 health left.
                    Granite takes 4. 56 health left.
                    Flick takes 10. Down!
                    Still standing: 2
                    ```
                    """,
                ExpectedOutput = "Your arrows rain down on the camp.\nGrey takes 10. 35 health left.\nGranite takes 4. 56 health left.\nFlick takes 10. Down!\nStill standing: 2",
                MustContain = ["Monster[]", "public virtual int Armour", "public override int Armour"],
                MustNotContain = ["Still standing: 2", "35 health", "56 health"],
                Hint = "TakeHit is written once, in Monster, and reads the virtual Armour, so the golem's 6 softens its hit. Use ?: to choose between Down! and the health left.",
                Solution = """
                    Monster[] camp = [new Wolf("Grey"), new Golem("Granite"), new Imp("Flick")];
                    int standing = 0;
                    Console.WriteLine("Your arrows rain down on the camp.");

                    foreach (Monster monster in camp)
                    {
                        monster.TakeHit(10);
                        if (monster.Health > 0)
                        {
                            standing++;
                        }
                    }

                    Console.WriteLine($"Still standing: {standing}");

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public virtual int Armour => 0;

                        public void TakeHit(int damage)
                        {
                            int taken = Math.Max(damage - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            string after = Health == 0 ? "Down!" : $"{Health} health left.";
                            Console.WriteLine($"{Name} takes {taken}. {after}");
                        }
                    }

                    class Wolf(string name) : Monster(name, 45)
                    {
                    }

                    class Golem(string name) : Monster(name, 60)
                    {
                        public override int Armour => 6;
                    }

                    class Imp(string name) : Monster(name, 10)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.2.d1",
                Prompt = """
                    This should give each monster its turn, but Sharpen reports **CS0029**: Cannot implicitly convert type 'Ghost' to 'Wolf'. Fix the array so the program prints:

                    ```text
                    Grey bites at your leg.
                    Wisp's touch chills you to the bone.
                    ```
                    """,
                BrokenCode = """
                    Wolf[] encounter = [new Wolf("Grey"), new Ghost("Wisp")];

                    foreach (var monster in encounter)
                    {
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nWisp's touch chills you to the bone.",
                Hint = "A Wolf[] only holds wolves. Which type holds wolves and ghosts?",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp")];

                    foreach (var monster in encounter)
                    {
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.2.d2",
                Prompt = """
                    Sharpen reports **CS0826**: No best type found for implicitly-typed array. Fix it so the program prints:

                    ```text
                    Wisp's touch chills you to the bone.
                    Grey bites at your leg.
                    ```
                    """,
                BrokenCode = """
                    var encounter = new[] { new Ghost("Wisp"), new Wolf("Grey") };

                    foreach (var monster in encounter)
                    {
                        monster.Attack();
                    }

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

                    class Ghost(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name}'s touch chills you to the bone.");
                        }
                    }
                    """,
                ExpectedOutput = "Wisp's touch chills you to the bone.\nGrey bites at your leg.",
                Hint = "The compiler won't look for a base class on its own. Write the array's type yourself.",
                Solution = """
                    Monster[] encounter = [new Ghost("Wisp"), new Wolf("Grey")];

                    foreach (var monster in encounter)
                    {
                        monster.Attack();
                    }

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
                "What is an upcast?",
                null,
                ["Treating an object as its base type, such as keeping a wolf in a Monster variable", "Turning a Monster into a Wolf with a cast", "Making a new, bigger copy of an object", "Moving an element to the start of an array"],
                0,
                "Up means towards the base class, at the top of the family's tree. C# does it for you wherever a base type is expected."),
            new QuizQuestion(
                "Why can an upcast never fail?",
                null,
                ["Every object of a derived class really is an object of its base class", "The compiler turns the object into a Monster", "C# copies only the Monster parts of the object", "Arrays can hold anything at all"],
                0,
                "A wolf is a monster through and through, so there's nothing to check. The object itself isn't touched."),
            new QuizQuestion(
                "A wolf is put into a Monster[]. What is it now?",
                null,
                ["Still a whole wolf: it attacks like a wolf", "A plain Monster: its wolf parts are lost", "A copy of the wolf", "Nothing until it's cast back"],
                0,
                "The array holds a reference to the same wolf. Its fields and its overrides are all still there."),
            new QuizQuestion(
                "Wolf and Ghost are both derived from Monster. Which line doesn't compile?",
                null,
                ["var mix = new[] { new Wolf(\"Grey\"), new Ghost(\"Wisp\") };", "Monster[] mix = [new Wolf(\"Grey\"), new Ghost(\"Wisp\")];", "Monster foe = new Wolf(\"Grey\");", "Monster[] mix = new Monster[2];"],
                0,
                "With new[], the compiler only considers Wolf and Ghost, and can't pick either: CS0826. The others name the type."),
            new QuizQuestion(
                "A loop over a Monster[] calls monster.Attack(). You add a Slime class and put a slime in the array. What else must change?",
                null,
                ["Nothing: the loop runs the slime's own Attack", "The loop needs an if for slimes", "The array must become a Slime[]", "Monster needs a SlimeAttack method"],
                0,
                "The loop was written for any monster, so it works for kinds added later."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.2.c1", "What is an upcast?", "Treating an object as its base type, such as a wolf in a Monster variable or array. C# does it for you, and it never fails."),
            new RecapCard("2.9.2.c2", "How do you keep different kinds of monster in one array?", "Make the base class the element type: Monster[] encounter = [new Wolf(\"Grey\"), new Ghost(\"Wisp\")];."),
            new RecapCard("2.9.2.c3", "Why is var mix = new[] { new Wolf(...), new Ghost(...) } an error?", "CS0826: the compiler only considers the elements' own types, and neither can hold the other. Write Monster[] yourself."),
            new RecapCard("2.9.2.c4", "Does an object change when it's upcast?", "No. A wolf in a Monster[] is still a whole wolf, and its overrides still run."),
        ],
    };

    private static LessonContent HowCSharpPicksTheMethod() => new()
    {
        LessonId = "2.9.3",
        Concept = """
            Look closely at a line like this one:

            ```
            Monster foe = new Wolf("Grey");
            ```

            Two types are involved. The variable says Monster; the object in it is a Wolf. Each of the two has a job, and knowing which does what explains almost everything polymorphism does, errors included.

            The **declared type** is the type a variable is declared with: here, Monster. It decides which members you can use. The compiler checks every line against it before the program runs, and it's all the compiler knows.

            The **runtime type** is the type of the object really in the variable while the program runs: here, Wolf. It decides which override runs. It's fixed when the object is made with new, and it never changes.

            Think of a notice on the guild board: "Wanted: one healer." Whoever answers can be asked to heal, and nothing more, because healing is all the notice promises. But who turns up decides how the healing is done: a cleric prays over you, and a herbalist brews a bitter tonic.

            **Two types, one wolf:**

            ```
            Monster foe = new Wolf("Grey");
            foe.Attack();
            Console.WriteLine($"Declared as Monster, really a {foe.GetType().Name}.");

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

                public void Howl()
                {
                    Console.WriteLine($"{Name} howls at the moon.");
                }
            }
            ```

            ```text
            Grey bites at your leg.
            Declared as Monster, really a Wolf.
            ```

            **Piece by piece:**

            - `foe.Attack()` compiles, because the declared type, Monster, has an Attack. It runs Wolf's version, because the runtime type is Wolf.
            - `foe.GetType().Name` gives the name of the runtime type (lesson 2.8.9): Wolf, not Monster.
            - `foe.Howl()` would be **CS1061**, 'Monster' does not contain a definition for 'Howl'. The object can howl, but the compiler only knows it has a Monster, and not every monster can.
            - With `var grey = new Wolf("Grey");`, the declared type is Wolf, the type var takes from the value (lesson 1.11.2). Then `grey.Howl()` is fine.

            Every variable has a declared type: for a parameter, it's the parameter's type, and for an element of an array, it's the array's element type. That's why, inside a loop over a `Monster[]`, you can only use what Monster has.

            **The rules:**

            1. The declared type decides which members you can use.
            2. For a virtual or abstract member, the runtime type decides which version runs: the nearest override at or above the object's own class. In a family Monster, Beast, Wolf, a wolf with no Describe of its own runs Beast's, not Monster's.
            3. For a method that isn't virtual, the declared type decides which one runs. That's why method hiding (lesson 2.8.5) acts so differently from an override: a zombie's hiding Attack is found through a Zombie variable, but never through a Monster one.
            4. Overloads (lesson 1.13.2) are picked by the declared type too. If a codex has `Entry(Monster monster)` and `Entry(Wolf wolf)`, then `Entry(foe)` runs the Monster one, even though foe holds a wolf.

            **Common mistakes:**

            - Using a derived class's member through the base type: **CS1061**, as above. If every monster should have it, add it to Monster as a virtual or abstract member. If only some do, lesson 2.9.4 shows how to check.
            - Putting the object back into a narrower variable: `Wolf grey = foe;` is **CS0266**, Cannot implicitly convert type 'Monster' to 'Wolf'. An explicit conversion exists (are you missing a cast?). The compiler can't be sure that foe holds a wolf. Lessons 2.9.4 and 2.9.5 show the safe ways.
            - Expecting an overload to look at the object. It looks at the declared type. When each kind needs its own behaviour, use an override.
            """,
        UnderTheHood = """
            The compiler only ever sees declared types. When it meets `foe.Attack()`, it looks for Attack in Monster, finds it, and sees that it's abstract. It can't know which object foe will hold, so it writes a call that means "Monster's Attack, in whichever version this object has". That's the callvirt instruction from lesson 2.8.6.

            When the call runs, the runtime follows the reference to the object. Every object remembers the class it was made from, and every class has its table of virtual methods (lesson 2.8.5), where each override has replaced the entry it inherited. The runtime reads the Attack entry from the wolf's table and runs what it finds. A class that doesn't override Attack keeps the entry it inherited, which is why the nearest version above it is the one that runs.

            Overloads never get that second look. The compiler picks one from the declared types of the arguments, and the compiled program names that exact method. Nothing about the object can change it while the program runs.

            So the two types never swap jobs. The declared type is checked by the compiler, before the program runs; the runtime type is used by the runtime, while it runs. When polymorphism surprises you, ask which of the two is deciding.
            """,
        Examples =
        [
            new WorkedExample(
                "Two types, one wolf",
                """
                Monster foe = new Wolf("Grey");
                foe.Attack();
                Console.WriteLine($"Declared as Monster, really a {foe.GetType().Name}.");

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

                    public void Howl()
                    {
                        Console.WriteLine($"{Name} howls at the moon.");
                    }
                }
                """,
                """
                This prints Grey's bite, then `Declared as Monster, really a Wolf.`.

                The declared type, Monster, is all the compiler knows, and Monster has an Attack, so the call is allowed. The runtime type, Wolf, decides which Attack runs. GetType asks the object itself, so it always gives the runtime type.

                **Try this:** add `foe.Howl();` and read the error. Then change `Monster foe` to `var foe`, and the error goes: now the declared type is Wolf.
                """),
            new WorkedExample(
                "The nearest version above",
                """
                Monster[] encounter = [new Wolf("Grey"), new Bat("Flit"), new Rat("Nibbles")];

                foreach (Monster monster in encounter)
                {
                    monster.Describe();
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual void Describe()
                    {
                        Console.WriteLine($"{Name} is a monster.");
                    }
                }

                class Beast(string name) : Monster(name)
                {
                    public override void Describe()
                    {
                        Console.WriteLine($"{Name} is a beast: it leaves a pelt.");
                    }
                }

                class Wolf(string name) : Beast(name)
                {
                }

                class Bat(string name) : Beast(name)
                {
                    public override void Describe()
                    {
                        Console.WriteLine($"{Name} is a beast that flies.");
                    }
                }

                class Rat(string name) : Monster(name)
                {
                }
                """,
                """
                This prints:

                ```text
                Grey is a beast: it leaves a pelt.
                Flit is a beast that flies.
                Nibbles is a monster.
                ```

                Wolf has no Describe of its own, so a wolf runs the nearest one above it: Beast's. Bat overrides Beast's again, so a bat runs its own. Rat is derived straight from Monster and overrides nothing, so a rat runs Monster's. The loop's declared type, Monster, is the same each time; the runtime type is what changes.

                **Try this:** give Wolf its own Describe override, and run it again. Only Grey's line changes.
                """),
            new WorkedExample(
                "Overloads look at the declared type",
                """
                Monster foe = new Wolf("Grey");
                var ash = new Wolf("Ash");

                Codex.Entry(foe);
                Codex.Entry(ash);

                static class Codex
                {
                    public static void Entry(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name}: a monster of some kind.");
                    }

                    public static void Entry(Wolf wolf)
                    {
                        Console.WriteLine($"{wolf.Name}: a wolf. It hunts in packs.");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }
                """,
                """
                This prints `Grey: a monster of some kind.` and then `Ash: a wolf. It hunts in packs.`.

                Both objects are wolves. But foe is declared as a Monster, and the compiler picks the overload from the declared type, so `Codex.Entry(foe)` runs the Monster version. ash is declared as a Wolf, by var, so its call runs the Wolf version. The choice is made before the program runs, and the objects never get a say.

                **Try this:** change `Monster foe` to `Wolf foe`. Now both lines describe wolves.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey");
                foe.Attack();
                foe.Howl();
                Console.WriteLine(foe.Name);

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

                    public void Howl()
                    {
                        Console.WriteLine($"{Name} howls at the moon.");
                    }
                }
                """,
                "Which line is an error?",
                ["foe.Howl();, because Monster has no Howl", "foe.Attack();, because Attack is the wolf's", "Console.WriteLine(foe.Name);", "None of them: foe holds a wolf"],
                0,
                "The compiler checks each line against the declared type, Monster. Monster has Attack and Name, but not Howl."),
            new PredictQuestion(
                """
                Monster foe = new Skeleton("Rattle");
                foe.Describe();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public virtual void Describe()
                    {
                        Console.WriteLine($"{Name} is a monster.");
                    }
                }

                class Undead(string name) : Monster(name)
                {
                    public override void Describe()
                    {
                        Console.WriteLine($"{Name} is undead. It never flees.");
                    }
                }

                class Skeleton(string name) : Undead(name)
                {
                }
                """,
                "What does this print?",
                ["Rattle is undead. It never flees.", "Rattle is a monster.", "Nothing: Skeleton has no Describe", "Error: foe is a Monster, so it can't hold a Skeleton"],
                0,
                "The runtime type is Skeleton, which has no Describe of its own, so the nearest override above it runs: Undead's."),
            new PredictQuestion(
                """
                Monster foe = new Dragon("Cinder");
                Codex.Entry(foe);

                static class Codex
                {
                    public static void Entry(Monster monster)
                    {
                        Console.WriteLine("Some monster.");
                    }

                    public static void Entry(Dragon dragon)
                    {
                        Console.WriteLine("A dragon!");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Dragon(string name) : Monster(name)
                {
                }
                """,
                "What does this print?",
                ["Some monster.", "A dragon!", "Both lines", "Error: the call matches two methods"],
                0,
                "Overloads are picked by the declared type, and foe is declared as a Monster. The object being a dragon doesn't change the choice."),
            new PredictQuestion(
                """
                Monster[] encounter = [new Ghost("Wisp"), new Wolf("Grey")];
                Console.WriteLine(encounter[0].GetType().Name);

                abstract class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Ghost(string name) : Monster(name)
                {
                }
                """,
                "What does this print?",
                ["Ghost", "Monster", "Monster[]", "Wisp"],
                0,
                "GetType asks the object for its class, so it gives the runtime type of the first element: Ghost."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Let him howl",
                Prompt = """
                    This doesn't compile: **CS1061**, 'Monster' does not contain a definition for 'Howl'. The program made a wolf, so there's no reason to declare it as a Monster. Change the declaration so its declared type is Wolf (writing Wolf, or var), and the program prints:

                    ```text
                    Grey bites at your leg.
                    Grey howls at the moon.
                    ```
                    """,
                StarterCode = """
                    Monster foe = new Wolf("Grey");
                    foe.Attack();
                    foe.Howl();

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

                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nGrey howls at the moon.",
                MustNotContain = ["Monster foe"],
                Hint = "The compiler only knows the declared type. Which type has a Howl?",
                Solution = """
                    Wolf foe = new Wolf("Grey");
                    foe.Attack();
                    foe.Howl();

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

                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Declared and real",
                Prompt = """
                    Write `abstract class Monster(string name)` with a read-only `Name` and an abstract method `Attack`, and derive `Ghost`, whose Attack prints the name followed by `'s touch chills you to the bone.`. Declare `Monster foe = new Ghost("Wisp");`, call its Attack, then print its declared type, written by you, and its runtime type, from GetType:

                    ```text
                    Wisp's touch chills you to the bone.
                    Declared type: Monster
                    Runtime type: Ghost
                    ```
                    """,
                ExpectedOutput = "Wisp's touch chills you to the bone.\nDeclared type: Monster\nRuntime type: Ghost",
                MustContain = ["Monster foe = new Ghost(", ".GetType().Name"],
                MustNotContain = ["Runtime type: Ghost"],
                Hint = "foe.GetType().Name gives the class the object was made from. The declared type is whatever you wrote before foe.",
                Solution = """
                    Monster foe = new Ghost("Wisp");
                    foe.Attack();
                    Console.WriteLine("Declared type: Monster");
                    Console.WriteLine($"Runtime type: {foe.GetType().Name}");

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
            new Exercise
            {
                Id = "2.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The nearest version",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name` and a virtual method `Describe` that prints the name followed by `is a monster.`. Derive `Undead`, whose override prints the name followed by `is undead. It never flees.`. Derive `Skeleton` from Undead, with no Describe of its own, and `Ghost` from Undead, whose override prints the name followed by `is undead, and drifts through walls.`. Derive `Rat` straight from Monster, with nothing in it. Describe Rattle the skeleton, Wisp the ghost and Nibbles the rat from a loop over a `Monster[]`:

                    ```text
                    Rattle is undead. It never flees.
                    Wisp is undead, and drifts through walls.
                    Nibbles is a monster.
                    ```
                    """,
                ExpectedOutput = "Rattle is undead. It never flees.\nWisp is undead, and drifts through walls.\nNibbles is a monster.",
                MustContain = ["Monster[]", "class Skeleton(string name) : Undead(name)"],
                MustNotContain = ["Rattle is", "Wisp is", "Nibbles is"],
                Hint = "Skeleton and Rat have empty braces. Each runs the nearest Describe above it: Undead's for the skeleton, Monster's for the rat.",
                Solution = """
                    Monster[] crypt = [new Skeleton("Rattle"), new Ghost("Wisp"), new Rat("Nibbles")];

                    foreach (Monster monster in crypt)
                    {
                        monster.Describe();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public virtual void Describe()
                        {
                            Console.WriteLine($"{Name} is a monster.");
                        }
                    }

                    class Undead(string name) : Monster(name)
                    {
                        public override void Describe()
                        {
                            Console.WriteLine($"{Name} is undead. It never flees.");
                        }
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }

                    class Ghost(string name) : Undead(name)
                    {
                        public override void Describe()
                        {
                            Console.WriteLine($"{Name} is undead, and drifts through walls.");
                        }
                    }

                    class Rat(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Hiding hides",
                Prompt = """
                    Groan the zombie should claw at you, but in the loop he lunges like any monster. Zombie's Attack is written with `new`, which hides Monster's on purpose, so there's no warning, and a call through a Monster never finds it. Make Zombie override Attack instead, so the program prints:

                    ```text
                    Grey bites at your leg.
                    Groan claws at you.
                    ```
                    """,
                StarterCode = """
                    Monster[] encounter = [new Wolf("Grey"), new Zombie("Groan")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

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

                    class Zombie(string name) : Monster(name)
                    {
                        public new void Attack()
                        {
                            Console.WriteLine($"{Name} claws at you.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey bites at your leg.\nGroan claws at you.",
                MustNotContain = ["new void"],
                Hint = "The loop's declared type is Monster, so only an override replaces Monster's Attack. Compare Zombie's method with Wolf's.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Zombie("Groan")];

                    foreach (Monster monster in encounter)
                    {
                        monster.Attack();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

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

                    class Zombie(string name) : Monster(name)
                    {
                        public override void Attack()
                        {
                            Console.WriteLine($"{Name} claws at you.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: names and kinds",
                Prompt = """
                    Without looking back, write `abstract class Monster(string name)` with a read-only `Name` and an abstract read-only property `Move`, a string. Derive `Wolf`, whose Move is `bites at your leg`, and `Bat`, whose Move is `dives at your face`. Loop over a `Monster[]` holding Grey the wolf, Flit the bat and Ash the wolf, and print each one's runtime type, from GetType, then its name and move:

                    ```text
                    Wolf: Grey bites at your leg.
                    Bat: Flit dives at your face.
                    Wolf: Ash bites at your leg.
                    ```
                    """,
                ExpectedOutput = "Wolf: Grey bites at your leg.\nBat: Flit dives at your face.\nWolf: Ash bites at your leg.",
                MustContain = ["GetType().Name", "Monster[]", "public abstract string Move"],
                MustNotContain = ["Wolf: ", "Bat: "],
                Hint = "monster.GetType().Name gives Wolf or Bat, whatever the loop's declared type says.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Bat("Flit"), new Wolf("Ash")];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"{monster.GetType().Name}: {monster.Name} {monster.Move}.");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Move { get; }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Move => "bites at your leg";
                    }

                    class Bat(string name) : Monster(name)
                    {
                        public override string Move => "dives at your face";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which entry?",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name`, and derive `Dragon` from it with nothing more. Write `static class Codex` with two overloads: `Entry(Monster monster)` prints the name followed by `: some kind of monster.`, and `Entry(Dragon dragon)` prints the name followed by `: a dragon. Mind the hoard.`. Make one dragon called Cinder, keep it in `Monster foe` and also in `Dragon cinder`, and call Entry with each:

                    ```text
                    Cinder: some kind of monster.
                    Cinder: a dragon. Mind the hoard.
                    ```
                    """,
                ExpectedOutput = "Cinder: some kind of monster.\nCinder: a dragon. Mind the hoard.",
                MustContain = ["public static void Entry(Monster monster)", "public static void Entry(Dragon dragon)", "Monster foe"],
                MustNotContain = ["Cinder:"],
                Hint = "Make the dragon once, in Dragon cinder, then Monster foe = cinder; is an upcast of the same object. The compiler picks each overload from the declared type of what you pass.",
                Solution = """
                    Dragon cinder = new Dragon("Cinder");
                    Monster foe = cinder;

                    Codex.Entry(foe);
                    Codex.Entry(cinder);

                    static class Codex
                    {
                        public static void Entry(Monster monster)
                        {
                            Console.WriteLine($"{monster.Name}: some kind of monster.");
                        }

                        public static void Entry(Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name}: a dragon. Mind the hoard.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every monster has a cry",
                Prompt = """
                    This doesn't compile: **CS1061**, 'Monster' does not contain a definition for 'Cry'. Both kinds have a Cry, but Monster doesn't promise one, so the loop can't use it. Give Monster an abstract `Cry` property, and make each kind's Cry override it, so the program prints:

                    ```text
                    Grey: Aroooo!
                    Wisp: Ooooh...
                    ```
                    """,
                StarterCode = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp")];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Cry}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public string Cry => "Aroooo!";
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public string Cry => "Ooooh...";
                    }
                    """,
                ExpectedOutput = "Grey: Aroooo!\nWisp: Ooooh...",
                MustContain = ["public abstract string Cry", "public override string Cry"],
                Hint = "Add public abstract string Cry { get; } to Monster, then put override in front of each kind's Cry.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp")];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Cry}");
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Cry { get; }
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Cry => "Aroooo!";
                    }

                    class Ghost(string name) : Monster(name)
                    {
                        public override string Cry => "Ooooh...";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tracker's notes",
                Prompt = """
                    A tracker reads the trail. Write `abstract class Monster` with two virtual read-only properties: `Family`, which is `Unknown`, and `Tracks`, which is `no tracks you can read`. Derive `Beast`, abstract too, overriding Family with `Beast` and Tracks with `paw prints`. Derive `Wolf` from Beast with nothing in it, and `Bear` from Beast, overriding Tracks with `huge paw prints and claw marks on the trees`. Derive `Ghost` straight from Monster, overriding only Family, with `Undead`. None of the classes needs a name or a constructor.

                    Loop over a `Monster[]` holding a wolf, a bear and a ghost. For each, print its runtime type, its family in brackets and its tracks. Then count the beasts, by comparing each Family with `Beast`:

                    ```text
                    Wolf (Beast): paw prints
                    Bear (Beast): huge paw prints and claw marks on the trees
                    Ghost (Undead): no tracks you can read
                    Beasts on this trail: 2
                    ```
                    """,
                ExpectedOutput = "Wolf (Beast): paw prints\nBear (Beast): huge paw prints and claw marks on the trees\nGhost (Undead): no tracks you can read\nBeasts on this trail: 2",
                MustContain = ["GetType().Name", "public virtual string Tracks", "class Wolf : Beast"],
                MustNotContain = ["Wolf (Beast)", "Beasts on this trail: 2"],
                Hint = "Each property runs the nearest override at or above the object's class: the wolf gets both of Beast's answers, and the ghost gets its own Family but Monster's Tracks.",
                Solution = """
                    Monster[] trail = [new Wolf(), new Bear(), new Ghost()];
                    int beasts = 0;

                    foreach (Monster monster in trail)
                    {
                        Console.WriteLine($"{monster.GetType().Name} ({monster.Family}): {monster.Tracks}");
                        if (monster.Family == "Beast")
                        {
                            beasts++;
                        }
                    }

                    Console.WriteLine($"Beasts on this trail: {beasts}");

                    abstract class Monster
                    {
                        public virtual string Family => "Unknown";
                        public virtual string Tracks => "no tracks you can read";
                    }

                    abstract class Beast : Monster
                    {
                        public override string Family => "Beast";
                        public override string Tracks => "paw prints";
                    }

                    class Wolf : Beast
                    {
                    }

                    class Bear : Beast
                    {
                        public override string Tracks => "huge paw prints and claw marks on the trees";
                    }

                    class Ghost : Monster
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
                Id = "2.9.3.d1",
                Prompt = "This should print `Grey howls at the moon.`, but Sharpen reports **CS1061**: 'Monster' does not contain a definition for 'Howl'. Grey is a wolf, made right there. Fix the declaration.",
                BrokenCode = """
                    Monster grey = new Wolf("Grey");
                    grey.Howl();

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

                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey howls at the moon.",
                Hint = "The compiler checks members against the declared type. Declare grey as a Wolf, or with var.",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.Howl();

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

                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.3.d2",
                Prompt = """
                    The codex should give each monster its own lore, but Cinder gets the plain entry, because overloads are picked by the declared type, and the loop's is Monster. Remove the Dragon overload and give Dragon an override of Lore instead, so the program prints:

                    ```text
                    Grey: It hunts in packs.
                    Cinder: It sleeps on a hoard of gold.
                    ```
                    """,
                BrokenCode = """
                    Monster[] encounter = [new Wolf("Grey"), new Dragon("Cinder")];

                    foreach (Monster monster in encounter)
                    {
                        Codex.Entry(monster);
                    }

                    static class Codex
                    {
                        public static void Entry(Monster monster)
                        {
                            Console.WriteLine($"{monster.Name}: {monster.Lore}");
                        }

                        public static void Entry(Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name}: It sleeps on a hoard of gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public virtual string Lore => "A creature of the wilds.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Lore => "It hunts in packs.";
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey: It hunts in packs.\nCinder: It sleeps on a hoard of gold.",
                Hint = "An overload is chosen from the declared type before the program runs; an override is chosen from the object while it runs. Which one can tell a dragon in a Monster[]?",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Dragon("Cinder")];

                    foreach (Monster monster in encounter)
                    {
                        Codex.Entry(monster);
                    }

                    static class Codex
                    {
                        public static void Entry(Monster monster)
                        {
                            Console.WriteLine($"{monster.Name}: {monster.Lore}");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                        public virtual string Lore => "A creature of the wilds.";
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public override string Lore => "It hunts in packs.";
                    }

                    class Dragon(string name) : Monster(name)
                    {
                        public override string Lore => "It sleeps on a hoard of gold.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a variable's declared type?",
                null,
                ["The type written in its declaration, which decides which members you can use", "The type of the object it holds right now", "Always object", "The type GetType() gives"],
                0,
                "In Monster foe = new Wolf(\"Grey\");, the declared type is Monster. The compiler checks every use of foe against it."),
            new QuizQuestion(
                "What decides which override of a virtual method runs?",
                null,
                ["The runtime type: the class the object was made from", "The declared type of the variable", "The order the classes are written in", "Whichever override was written last"],
                0,
                "The runtime looks at the object each time the call runs, and runs the version for its class."),
            new QuizQuestion(
                "What does this print?",
                "Monster foe = new Wolf(\"Grey\");\nConsole.WriteLine(foe.GetType().Name);",
                ["Wolf", "Monster", "Grey", "Monster.Wolf"],
                0,
                "GetType asks the object, so it gives the runtime type, whatever the variable is declared as."),
            new QuizQuestion(
                "Monster, Beast and Wolf form a family. Beast overrides Describe and Wolf doesn't. A wolf in a Monster variable calls Describe. Which version runs?",
                null,
                ["Beast's: the nearest override above the wolf's class", "Monster's, because of the declared type", "None: Wolf must override it", "Both, Monster's first"],
                0,
                "A class that doesn't override keeps what it inherited, and Wolf inherited Beast's version."),
            new QuizQuestion(
                "Codex has Entry(Monster) and Entry(Wolf). foe is declared as a Monster and holds a wolf. Which runs for Codex.Entry(foe)?",
                null,
                ["Entry(Monster): overloads are picked by the declared type", "Entry(Wolf): the object is a wolf", "Both", "Neither: the call is ambiguous"],
                0,
                "The compiler picks overloads before the program runs, from what it knows: foe is a Monster."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.3.c1", "What's the difference between a declared type and a runtime type?", "The declared type is the type a variable is declared with; the runtime type is the class of the object really in it while the program runs."),
            new RecapCard("2.9.3.c2", "Which type decides what members you can use?", "The declared type. Using a member it doesn't have is CS1061, even if the object has it."),
            new RecapCard("2.9.3.c3", "Which type decides which override runs?", "The runtime type: the nearest override at or above the object's own class."),
            new RecapCard("2.9.3.c4", "Are overloads picked by the declared type or the runtime type?", "The declared type. The compiler picks the overload before the program runs."),
        ],
    };

    private static LessonContent IsWithAType() => new()
    {
        LessonId = "2.9.4",
        Concept = """
            Polymorphism means you mostly don't need to know which kind of monster you have. Sometimes you do. Only dragons sleep on a hoard, and after the fight, the loot screen wants it. Through a Monster, Hoard isn't there (lesson 2.9.3), and it would make no sense to give every monster one.

            A **type pattern** is a pattern that checks a value's type, and can name it. Lesson 1.12.3 tested values against patterns such as `>= 1 and <= 6`. A type is a pattern too: `monster is Dragon` is true when the object in monster is a dragon. Add a name, as in `monster is Dragon dragon`, and when the test is true you also get a new variable, dragon: the same object, with Dragon as its declared type, so you can use its Hoard.

            Think of a guard at the city gate. "Are you with the Ember Guild?" is a yes-or-no question. "If you're with the guild, show me your badge" asks the same question, and when the answer is yes, it puts something in the guard's hand to use.

            **Only dragons have a hoard:**

            ```
            Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250), new Wolf("Ash")];
            int gold = 0;

            foreach (Monster monster in slain)
            {
                if (monster is Dragon dragon)
                {
                    Console.WriteLine($"{dragon.Name} guarded a hoard of {dragon.Hoard} gold.");
                    gold += dragon.Hoard;
                }
            }

            Console.WriteLine($"Gold looted: {gold}");

            class Monster(string name)
            {
                public string Name { get; } = name;
            }

            class Wolf(string name) : Monster(name)
            {
            }

            class Dragon(string name, int hoard) : Monster(name)
            {
                public int Hoard { get; } = hoard;
            }
            ```

            ```text
            Cinder guarded a hoard of 250 gold.
            Gold looted: 250
            ```

            **Piece by piece:**

            - `monster is Dragon dragon` asks whether the object's runtime type is Dragon. For Grey and Ash it's false, and the if is skipped.
            - For Cinder it's true, and dragon is declared, holding the same object. Its declared type is Dragon, so `dragon.Hoard` compiles.
            - dragon can only be used where the test is known to be true: here, inside the if.
            - The check happens while the program runs, every time round the loop, on whatever object is there.

            **A family counts too.** The test is true for the type itself and for any class derived from it. If Wyrm is derived from Dragon, a wyrm `is Dragon`. Test against a family's base class, such as `is Undead`, to catch every member of the family.

            **Other forms:**

            - `monster is Dragon`, with no name, is just true or false.
            - `monster is not Dragon` is the opposite, with the not of lesson 1.12.3.
            - null is never any type, so a null monster `is Dragon` is false.
            - A switch expression's arms can be type patterns, with or without a name:

            ```
            string plan = monster switch
            {
                Dragon dragon => $"Sneak past {dragon.Name}.",
                Wolf => "Throw it a bone.",
                _ => "Fight.",
            };
            ```

            **The rules:**

            1. `x is Type` is true when the object's runtime type is that type, or a class derived from it.
            2. `x is Type name` also gives you the object as that type, under that name.
            3. Use the name only where the test is known to have passed.
            4. In a switch, put a more specific type above the family it belongs to, and end with `_`.
            5. Use a type pattern when only some kinds have what you need. When every kind should do something, each its own way, use a virtual method: lesson 2.9.6 shows why.

            **Common mistakes:**

            - Using the name where the test might have failed. After the if, `dragon.Hoard` is **CS0165**, Use of unassigned local variable 'dragon'.
            - A test that can never be true. If wolf is declared as a Wolf, `wolf is Dragon dragon` is **CS8121**, An expression of type 'Wolf' cannot be handled by a pattern of type 'Dragon'. No wolf can ever be a dragon.
            - A family above one of its members in a switch. With a `Dragon =>` arm above a `Wyrm =>` arm, every wyrm is caught by the first, so the second can never run: **CS8510**.
            """,
        UnderTheHood = """
            Every type test comes down to one question that the runtime answers quickly: is this object's class the one asked about, or derived from it? The object knows its class, and each class knows its base class, so the runtime checks the object's class, then walks up the family one base class at a time. In the IL, the instruction is called isinst, short for "is instance of".

            `monster is Dragon dragon` tests once and keeps what it found: the same reference, now in a variable whose declared type is Dragon. Nothing is copied or changed. dragon and monster are two names for one object, so a change made through one shows through the other, as in lesson 2.5.2.

            C#'s own documentation gives the two forms two names: `is Dragon` alone is a type pattern, and `is Dragon dragon`, which declares a variable, is a declaration pattern. This course calls both type patterns, because both test a type.

            The compiler follows the tests, and that's where its errors come from. It knows dragon has a value only where the test passed, so using it anywhere else is CS0165. And because a class has only one base class, it can prove some tests impossible: a variable declared as Wolf can only hold a wolf, or something derived from Wolf, and none of those can be a dragon. That's CS8121. A switch's arms are tried from the top, so an arm whose every match was taken by an arm above it could never run, and the compiler refuses it with CS8510.
            """,
        Examples =
        [
            new WorkedExample(
                "Only dragons have a hoard",
                """
                Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250), new Wolf("Ash")];
                int gold = 0;

                foreach (Monster monster in slain)
                {
                    if (monster is Dragon dragon)
                    {
                        Console.WriteLine($"{dragon.Name} guarded a hoard of {dragon.Hoard} gold.");
                        gold += dragon.Hoard;
                    }
                }

                Console.WriteLine($"Gold looted: {gold}");

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                """
                This prints `Cinder guarded a hoard of 250 gold.` and then `Gold looted: 250`.

                The loop sees three monsters. The test is false for both wolves, so nothing happens for them. For Cinder it's true, and inside the if, dragon is Cinder as a Dragon, with a Hoard to read and add to gold.

                **Try this:** add another dragon, `new Dragon("Ember", 90)`, to the array. Both hoards are printed, and the total becomes 340.
                """),
            new WorkedExample(
                "A plan for each kind",
                """
                Monster[] encounter = [new Wolf("Grey"), new Skeleton("Rattle"), new Dragon("Cinder", 250), new Troll("Gnarl")];

                foreach (Monster monster in encounter)
                {
                    string plan = monster switch
                    {
                        Wolf => "throw it a bone",
                        Undead => "hold up the lantern",
                        Dragon dragon => $"sneak past, and leave its {dragon.Hoard} gold alone",
                        _ => "draw your sword",
                    };
                    Console.WriteLine($"{monster.Name}: {plan}");
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                abstract class Undead(string name) : Monster(name)
                {
                }

                class Skeleton(string name) : Undead(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }

                class Troll(string name) : Monster(name)
                {
                }
                """,
                """
                This prints:

                ```text
                Grey: throw it a bone
                Rattle: hold up the lantern
                Cinder: sneak past, and leave its 250 gold alone
                Gnarl: draw your sword
                ```

                Each arm is a type pattern. Rattle is a Skeleton, and a skeleton is Undead, so the Undead arm matches the whole family. The Dragon arm names its object, because it needs the hoard. The troll matches none of the types, so `_` catches it.

                **Try this:** add a Ghost class derived from Undead, and put a ghost in the array. The Undead arm handles it without a change.
                """),
            new WorkedExample(
                "is not, as a guard",
                """
                Tame(new Wolf("Grey"));
                Tame(new Skeleton("Rattle"));

                void Tame(Monster monster)
                {
                    if (monster is not Beast beast)
                    {
                        Console.WriteLine($"{monster.Name} can't be tamed.");
                        return;
                    }

                    Console.WriteLine($"You offer {beast.Name} some dried meat. It eats {beast.Appetite} strips.");
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                abstract class Beast(string name, int appetite) : Monster(name)
                {
                    public int Appetite { get; } = appetite;
                }

                class Wolf(string name) : Beast(name, 3)
                {
                }

                class Skeleton(string name) : Monster(name)
                {
                }
                """,
                """
                This prints `You offer Grey some dried meat. It eats 3 strips.` and then `Rattle can't be tamed.`.

                It's a guard clause, from lesson 1.12.5. `is not Beast beast` is true when the monster isn't a beast, and then Tame says so and returns early. If the method gets past the if, the test must have found a beast, so the compiler lets you use beast for the rest of the method.

                **Try this:** add a Bear derived from Beast with an appetite of 8, and tame one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster[] slain = [new Dragon("Cinder", 250), new Wolf("Grey"), new Dragon("Ember", 90)];
                int gold = 0;

                foreach (Monster monster in slain)
                {
                    if (monster is Dragon dragon)
                    {
                        gold += dragon.Hoard;
                    }
                }

                Console.WriteLine(gold);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                "What does this print?",
                ["340", "250", "0", "Error: Monster has no Hoard"],
                0,
                "The test is true for both dragons, so their hoards are added: 250 + 90. The wolf is skipped."),
            new PredictQuestion(
                """
                Monster foe = new Wyrm("Scald");
                Console.WriteLine(foe is Dragon);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Dragon(string name) : Monster(name)
                {
                }

                class Wyrm(string name) : Dragon(name)
                {
                }

                class Wolf(string name) : Monster(name)
                {
                }
                """,
                "What does this print?",
                ["True", "False", "Wyrm", "Error: foe is a Monster, not a Dragon"],
                0,
                "A wyrm is a dragon, because Wyrm is derived from Dragon. A type test is true for derived classes too."),
            new PredictQuestion(
                """
                Monster foe = new Dragon("Cinder", 250);

                if (foe is Dragon dragon)
                {
                    Console.WriteLine("A dragon!");
                }

                Console.WriteLine(dragon.Hoard);
                """,
                "What does the compiler say about the last line?",
                ["Error CS0165: dragon might not have a value there", "Nothing: dragon exists from the if onwards, and it prints 250", "Warning CS8602, then it prints 250", "Error CS1061: Dragon has no Hoard"],
                0,
                "dragon only gets a value when the test passes, and after the if, the compiler can't be sure it did. Use dragon inside the if."),
            new PredictQuestion(
                """
                string plan = foe switch
                {
                    Monster => "Fight.",
                    Dragon => "Run!",
                    _ => "Wait.",
                };
                """,
                "foe is declared as a Monster, and Dragon is derived from Monster. What does the compiler say?",
                ["Error CS8510: the Dragon arm can never be reached", "Nothing: a dragon gets Run!", "Nothing: a dragon gets Fight.", "Error: Monster can't be used as a pattern"],
                0,
                "Every dragon is a monster, so the Monster arm catches them all first. Put the more specific type above its family."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the hoard",
                Prompt = """
                    Finish the loop: for each dragon, and only dragons, print its name and hoard as below. Use a type pattern with a name, so you can read the dragon's Hoard:

                    ```text
                    Cinder guarded 250 gold.
                    Ember guarded 90 gold.
                    ```
                    """,
                StarterCode = """
                    Monster[] slain = [new Dragon("Cinder", 250), new Wolf("Grey"), new Dragon("Ember", 90)];

                    foreach (Monster monster in slain)
                    {
                        // For a dragon, print its hoard.
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder guarded 250 gold.\nEmber guarded 90 gold.",
                MustContain = ["is Dragon dragon"],
                MustNotContain = ["guarded 250", "guarded 90"],
                Hint = "Inside the loop: if (monster is Dragon dragon), then use dragon.Name and dragon.Hoard inside the if.",
                Solution = """
                    Monster[] slain = [new Dragon("Cinder", 250), new Wolf("Grey"), new Dragon("Ember", 90)];

                    foreach (Monster monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} guarded {dragon.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the undead",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name`. Derive `Wolf` from it, and an abstract `Undead`, and derive `Skeleton` and `Ghost` from Undead. None of them needs anything else. Put Rattle the skeleton, Grey the wolf, Wisp the ghost and Clatter the skeleton into a `Monster[]`, and count the undead with a type pattern that tests for the family:

                    ```text
                    Undead in the crypt: 3 of 4
                    ```
                    """,
                ExpectedOutput = "Undead in the crypt: 3 of 4",
                MustContain = ["is Undead"],
                MustNotContain = ["3 of 4"],
                Hint = "monster is Undead is true for skeletons and ghosts, because both are derived from Undead. You don't need a name, only true or false.",
                Solution = """
                    Monster[] crypt = [new Skeleton("Rattle"), new Wolf("Grey"), new Ghost("Wisp"), new Skeleton("Clatter")];
                    int undead = 0;

                    foreach (Monster monster in crypt)
                    {
                        if (monster is Undead)
                        {
                            undead++;
                        }
                    }

                    Console.WriteLine($"Undead in the crypt: {undead} of {crypt.Length}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }

                    class Ghost(string name) : Undead(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Potions only",
                Prompt = """
                    Write `class Item(string name)` with a read-only `Name`, and derive `Potion(string name, int heal)` with a read-only `Heal`, and `Rope` with nothing more. Put a small potion that heals 10, a rope and a large potion that heals 30 into an `Item[]`. Print a line for each potion, using a type pattern, and then the total healing:

                    ```text
                    Small potion heals 10.
                    Large potion heals 30.
                    Your potions can heal 40 in all.
                    ```
                    """,
                ExpectedOutput = "Small potion heals 10.\nLarge potion heals 30.\nYour potions can heal 40 in all.",
                MustContain = ["is Potion potion"],
                MustNotContain = ["heals 10", "heals 30", "40 in all"],
                Hint = "Only a Potion has Heal, so name it in the test: if (item is Potion potion).",
                Solution = """
                    Item[] bag = [new Potion("Small potion", 10), new Rope("Rope"), new Potion("Large potion", 30)];
                    int healing = 0;

                    foreach (Item item in bag)
                    {
                        if (item is Potion potion)
                        {
                            Console.WriteLine($"{potion.Name} heals {potion.Heal}.");
                            healing += potion.Heal;
                        }
                    }

                    Console.WriteLine($"Your potions can heal {healing} in all.");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Potion(string name, int heal) : Item(name)
                    {
                        public int Heal { get; } = heal;
                    }

                    class Rope(string name) : Item(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A tactic for each",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name`, and derive `Wolf`, an abstract `Undead`, `Bandit` and `Troll` from it, and `Skeleton` from Undead, all with nothing more. For each monster in a `Monster[]` holding Grey the wolf, Rattle the skeleton, Vex the bandit and Gnarl the troll, choose a tactic with a switch expression whose arms are type patterns, and print it:

                    ```text
                    Grey: throw it a bone
                    Rattle: hold up the lantern
                    Vex: offer him gold
                    Gnarl: draw your sword
                    ```
                    """,
                ExpectedOutput = "Grey: throw it a bone\nRattle: hold up the lantern\nVex: offer him gold\nGnarl: draw your sword",
                MustContain = ["monster switch", "Undead =>", "_ =>"],
                MustNotContain = ["Grey:", "Rattle:"],
                Hint = "The arms are Wolf =>, Undead => and Bandit =>, with _ => last for everything else, such as the troll.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex"), new Troll("Gnarl")];

                    foreach (Monster monster in encounter)
                    {
                        string tactic = monster switch
                        {
                            Wolf => "throw it a bone",
                            Undead => "hold up the lantern",
                            Bandit => "offer him gold",
                            _ => "draw your sword",
                        };
                        Console.WriteLine($"{monster.Name}: {tactic}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }

                    class Bandit(string name) : Monster(name)
                    {
                    }

                    class Troll(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Guard the gate",
                Prompt = """
                    This program works, but Tame wraps its real work in an if and an else. Rewrite Tame as a guard clause (lesson 1.12.5): deal with monsters that aren't beasts first, with `is not Beast beast`, and return early. The output stays the same:

                    ```text
                    You offer Grey some dried meat. It eats 3 strips.
                    Rattle can't be tamed.
                    ```
                    """,
                StarterCode = """
                    Tame(new Wolf("Grey"));
                    Tame(new Skeleton("Rattle"));

                    void Tame(Monster monster)
                    {
                        if (monster is Beast beast)
                        {
                            Console.WriteLine($"You offer {beast.Name} some dried meat. It eats {beast.Appetite} strips.");
                        }
                        else
                        {
                            Console.WriteLine($"{monster.Name} can't be tamed.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    abstract class Beast(string name, int appetite) : Monster(name)
                    {
                        public int Appetite { get; } = appetite;
                    }

                    class Wolf(string name) : Beast(name, 3)
                    {
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "You offer Grey some dried meat. It eats 3 strips.\nRattle can't be tamed.",
                MustContain = ["is not Beast beast", "return;"],
                MustNotContain = ["else"],
                Hint = "Turn the test round with is not, move the else's line into the if with a return after it, and the rest of the method can use beast.",
                Solution = """
                    Tame(new Wolf("Grey"));
                    Tame(new Skeleton("Rattle"));

                    void Tame(Monster monster)
                    {
                        if (monster is not Beast beast)
                        {
                            Console.WriteLine($"{monster.Name} can't be tamed.");
                            return;
                        }

                        Console.WriteLine($"You offer {beast.Name} some dried meat. It eats {beast.Appetite} strips.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    abstract class Beast(string name, int appetite) : Monster(name)
                    {
                        public int Appetite { get; } = appetite;
                    }

                    class Wolf(string name) : Beast(name, 3)
                    {
                    }

                    class Skeleton(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the dragons' hoards",
                Prompt = """
                    Without looking back, write `class Monster(string name)` with a read-only `Name`, `Wolf` derived from it, and `Dragon(string name, int hoard)` derived from it with a read-only `Hoard`. Loop over a `Monster[]` holding Scald the dragon with 120 gold, Grey the wolf and Cinder the dragon with 300. Print each dragon's line, then the total of their hoards:

                    ```text
                    Scald sleeps on 120 gold.
                    Cinder sleeps on 300 gold.
                    Total hoard: 420
                    ```
                    """,
                ExpectedOutput = "Scald sleeps on 120 gold.\nCinder sleeps on 300 gold.\nTotal hoard: 420",
                MustContain = ["is Dragon dragon"],
                MustNotContain = ["on 120", "on 300", "420"],
                Hint = "A type pattern with a name, inside the loop, and a running total that starts at 0.",
                Solution = """
                    Monster[] cave = [new Dragon("Scald", 120), new Wolf("Grey"), new Dragon("Cinder", 300)];
                    int total = 0;

                    foreach (Monster monster in cave)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} sleeps on {dragon.Hoard} gold.");
                            total += dragon.Hoard;
                        }
                    }

                    Console.WriteLine($"Total hoard: {total}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Most specific first",
                Prompt = """
                    This doesn't compile: **CS8510**, The pattern has already been handled by a previous arm of the switch expression. A wyrm is a dragon, so the Dragon arm catches wyrms before their own arm is reached. Put the arms in the right order, so the program prints:

                    ```text
                    Scald: beware its fire and its venom.
                    Cinder: beware its fire.
                    Grey: stay sharp.
                    ```
                    """,
                StarterCode = """
                    Monster[] foes = [new Wyrm("Scald"), new Dragon("Cinder"), new Wolf("Grey")];

                    foreach (Monster foe in foes)
                    {
                        string warning = foe switch
                        {
                            Dragon => "beware its fire",
                            Wyrm => "beware its fire and its venom",
                            _ => "stay sharp",
                        };
                        Console.WriteLine($"{foe.Name}: {warning}.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }

                    class Wyrm(string name) : Dragon(name)
                    {
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Scald: beware its fire and its venom.\nCinder: beware its fire.\nGrey: stay sharp.",
                Hint = "Arms are tried from the top. The more specific type, Wyrm, must come before the family it belongs to.",
                Solution = """
                    Monster[] foes = [new Wyrm("Scald"), new Dragon("Cinder"), new Wolf("Grey")];

                    foreach (Monster foe in foes)
                    {
                        string warning = foe switch
                        {
                            Wyrm => "beware its fire and its venom",
                            Dragon => "beware its fire",
                            _ => "stay sharp",
                        };
                        Console.WriteLine($"{foe.Name}: {warning}.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }

                    class Wyrm(string name) : Dragon(name)
                    {
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The guild's bounty board",
                Prompt = """
                    The Hunters' Guild pays 5 gold for every undead destroyed, and each bandit's own bounty. Write `class Monster(string name)` with a read-only `Name`; derive `Wolf`, an abstract `Undead`, and `Bandit(string name, int bounty)` with a read-only `Bounty`; and derive `Skeleton` and `Ghost` from Undead. Keep the 5 gold in a const.

                    Go through a `Monster[]` holding Rattle the skeleton, Grey the wolf, Vex the bandit with a 40 gold bounty, Wisp the ghost and Ash the wolf. Print a line for each one the guild pays for, then the total:

                    ```text
                    Rattle: 5 gold (undead)
                    Vex: 40 gold (bounty)
                    Wisp: 5 gold (undead)
                    The guild pays you 50 gold for 3 of the 5 you slew.
                    ```
                    """,
                ExpectedOutput = "Rattle: 5 gold (undead)\nVex: 40 gold (bounty)\nWisp: 5 gold (undead)\nThe guild pays you 50 gold for 3 of the 5 you slew.",
                MustContain = ["is Undead", "is Bandit bandit"],
                MustNotContain = ["50 gold", "40 gold", "5 gold"],
                Hint = "The undead test needs no name: is Undead. The bandit test does, to read Bounty: else if (monster is Bandit bandit). Wolves match neither, so they're skipped.",
                Solution = """
                    const int UndeadReward = 5;
                    Monster[] slain = [new Skeleton("Rattle"), new Wolf("Grey"), new Bandit("Vex", 40), new Ghost("Wisp"), new Wolf("Ash")];
                    int gold = 0;
                    int paid = 0;

                    foreach (Monster monster in slain)
                    {
                        if (monster is Undead)
                        {
                            gold += UndeadReward;
                            paid++;
                            Console.WriteLine($"{monster.Name}: {UndeadReward} gold (undead)");
                        }
                        else if (monster is Bandit bandit)
                        {
                            gold += bandit.Bounty;
                            paid++;
                            Console.WriteLine($"{bandit.Name}: {bandit.Bounty} gold (bounty)");
                        }
                    }

                    Console.WriteLine($"The guild pays you {gold} gold for {paid} of the {slain.Length} you slew.");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                    }

                    class Ghost(string name) : Undead(name)
                    {
                    }

                    class Bandit(string name, int bounty) : Monster(name)
                    {
                        public int Bounty { get; } = bounty;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.4.d1",
                Prompt = """
                    Sharpen reports **CS0165**: Use of unassigned local variable 'dragon'. Fix it so the program prints:

                    ```text
                    Cinder had a hoard.
                    Gold looted: 250
                    ```
                    """,
                BrokenCode = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];
                    int gold = 0;

                    foreach (Monster monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} had a hoard.");
                        }

                        gold += dragon.Hoard;
                    }

                    Console.WriteLine($"Gold looted: {gold}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder had a hoard.\nGold looted: 250",
                Hint = "dragon only has a value when the test passed. Which lines can be sure of that?",
                Solution = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];
                    int gold = 0;

                    foreach (Monster monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} had a hoard.");
                            gold += dragon.Hoard;
                        }
                    }

                    Console.WriteLine($"Gold looted: {gold}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.4.d2",
                Prompt = "Sharpen reports **CS8121**: An expression of type 'Wolf' cannot be handled by a pattern of type 'Dragon'. The loop's variable is declared as the wrong type. Fix it so the program prints `Cinder guarded 250 gold.`",
                BrokenCode = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Wolf monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} guarded {dragon.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder guarded 250 gold.",
                Hint = "A variable declared as Wolf can never hold a dragon, so the compiler knows the test is pointless. The array holds monsters of every kind.",
                Solution = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Monster monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name} guarded {dragon.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does monster is Dragon dragon do?",
                null,
                ["Checks whether the object is a dragon and, if it is, names it dragon, with Dragon as its declared type", "Turns any monster into a dragon", "Makes a new Dragon object", "Checks whether the variable is called dragon"],
                0,
                "It's a type pattern with a name: one test, and when it passes, a variable you can use dragon members through."),
            new QuizQuestion(
                "Wyrm is derived from Dragon. Is a wyrm is Dragon?",
                null,
                ["Yes: the test is true for derived classes too", "No: only an exact Dragon matches", "Only if Wyrm overrides something", "Only in a switch expression"],
                0,
                "A type test asks whether the object is that type or derived from it. Every wyrm is a dragon."),
            new QuizQuestion(
                "What does this print?",
                "Monster? foe = null;\nConsole.WriteLine(foe is Dragon);",
                ["False", "True", "Nothing: it doesn't compile", "It stops with a NullReferenceException"],
                0,
                "null isn't any type of object, so a type test on null is false. It never crashes."),
            new QuizQuestion(
                "Where can you use the variable that a type pattern declares?",
                null,
                ["Only where the test is known to have passed, such as inside the if", "Anywhere after the if", "Anywhere in the program", "Only inside a switch expression"],
                0,
                "Anywhere else, it might not have a value, and the compiler stops you with CS0165."),
            new QuizQuestion(
                "When should you use a virtual method instead of a type pattern?",
                null,
                ["When every kind should do the job, each its own way", "When only dragons have the member you need", "Never: type patterns are always better", "When the classes are sealed"],
                0,
                "A type pattern is for the odd case where only some kinds matter. For behaviour every kind has, let each class answer: lesson 2.9.6."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.4.c1", "What is a type pattern?", "A pattern that checks a value's type, and can name it: monster is Dragon dragon."),
            new RecapCard("2.9.4.c2", "Which objects does is Dragon match?", "Any object whose runtime type is Dragon or a class derived from it. Never null."),
            new RecapCard("2.9.4.c3", "In a switch on types, which arm goes first?", "The more specific type. A family's base class above one of its members makes that arm unreachable: CS8510."),
            new RecapCard("2.9.4.c4", "Where can you use the name from is Dragon dragon?", "Only where the test is known to have passed. Anywhere else, it's CS0165."),
        ],
    };

    private static LessonContent AsAndCastingObjectsSafely() => new()
    {
        LessonId = "2.9.5",
        Concept = """
            An upcast goes from a derived type to its base type, and it's always safe. Going the other way is a **downcast**: treating a base-type object as a more specific derived type, such as treating a Monster as a Dragon. It can fail, because not every monster is a dragon, so check first. Lesson 2.9.4's type pattern is one way to do it. This lesson shows the two others you'll meet, and when each is the right choice.

            Think of the quartermaster's crates, each one stamped "supplies". Shouting "It's a crossbow!" and reaching in for the trigger is a cast: fine if you're right, painful if you're not. Saying "if this is a crossbow, pass it over, and if not, pass me nothing" is as. Looking inside first is a type pattern.

            **A cast.** Lesson 1.11.4 cast numbers, as in `(int)roll`. A cast to a class is written the same way:

            ```
            Monster boss = new Dragon("Cinder", 250);
            Dragon cinder = (Dragon)boss;
            Console.WriteLine(cinder.Hoard);
            ```

            `(Dragon)boss` tells the compiler "this monster is a dragon". The compiler allows it, because a Monster might be a dragon, and the runtime still checks, every time. If the object isn't a dragon, the program stops with an InvalidCastException. So only cast when you know for certain.

            **The as operator.** The **as operator** tries to treat an object as another type, and gives null if it isn't that type. It never stops the program. Its answer might be null, so it goes into a nullable variable (lesson 2.5.6), and you check it before you use it:

            ```
            Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

            foreach (Monster monster in slain)
            {
                Dragon? dragon = monster as Dragon;
                if (dragon is not null)
                {
                    Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                }
                else
                {
                    Console.WriteLine($"{monster.Name} leaves no gold.");
                }
            }

            class Monster(string name)
            {
                public string Name { get; } = name;
            }

            class Wolf(string name) : Monster(name)
            {
            }

            class Dragon(string name, int hoard) : Monster(name)
            {
                public int Hoard { get; } = hoard;
            }
            ```

            ```text
            Grey leaves no gold.
            Cinder leaves 250 gold.
            ```

            **Piece by piece:**

            - `monster as Dragon` gives the same object as a Dragon when it is one, and null when it isn't.
            - `Dragon?` says the variable might hold null, so the compiler makes sure you check it.
            - `dragon is not null` is the check from lesson 2.5.4. Inside the if, dragon is safe to use.

            **Which to choose:**

            - A type pattern, `is Dragon dragon`, checks and names in one step, and the name only exists where it's safe. Make it your first choice.
            - as, then a null check, does the same job in two steps. It's older, and you'll see it in a lot of code.
            - A cast is for when you know for certain, and a wrong guess would be a bug worth stopping the program for.

            **The rules:**

            1. An upcast happens by itself. A downcast must be asked for, because it can fail.
            2. `(Dragon)monster` stops the program with an InvalidCastException if the object isn't a dragon.
            3. `monster as Dragon` gives null if it isn't one: keep the answer in a `Dragon?`, and check it.
            4. Prefer `is Dragon dragon`, which checks and names in one go.
            5. Before any downcast, ask whether a virtual method would do the job instead. Lesson 2.9.6 shows how.

            **Common mistakes:**

            - No cast at all. `Dragon dragon = monster;` is **CS0266**, Cannot implicitly convert type 'Monster' to 'Dragon'. An explicit conversion exists (are you missing a cast?). Don't add a cast just to quiet it: decide what should happen to the monsters that aren't dragons.
            - Using what as gave without checking it. `(monster as Dragon).Hoard` gets warning **CS8602**, Dereference of a possibly null reference, and stops with a NullReferenceException at the first wolf.
            - A cast that could never work. If grey is declared as a Wolf, `(Dragon)grey` is **CS0030**, Cannot convert type 'Wolf' to 'Dragon', and `grey as Dragon` is **CS0039**.
            - A foreach of the wrong type. `foreach (Dragon dragon in slain)` compiles, because foreach casts each element for you, and stops with an InvalidCastException at the first wolf.
            """,
        UnderTheHood = """
            A cast to a class and the as operator run the same check as a type pattern: is the object's class the one asked for, or derived from it? They only differ in what happens when the answer is no. In the IL, as is the isinst instruction from lesson 2.9.4, which gives null. A cast is castclass, which throws the InvalidCastException instead.

            An upcast compiles to nothing at all. The compiler already knows every dragon is a monster, so it uses the reference as it is.

            One difference catches people out. A cast lets null straight through: casting a null Monster to Dragon gives a null Dragon, without complaint, and the program only stops later, where the null is used, far from the real mistake. A type pattern never matches null, and as gives null, which the compiler makes you check. That's one more reason patterns are the safer habit.

            as only works with types that can hold null, because null is how it says no. On an int, as is error **CS0077**, because an int can never be null.

            Well-designed code needs few downcasts. A program full of them is usually deciding from outside what each kind of object should do, which is exactly what virtual methods are for. That's the next lesson.
            """,
        Examples =
        [
            new WorkedExample(
                "as, then a check",
                """
                Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                foreach (Monster monster in slain)
                {
                    Dragon? dragon = monster as Dragon;
                    if (dragon is not null)
                    {
                        Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"{monster.Name} leaves no gold.");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                """
                This prints `Grey leaves no gold.` and then `Cinder leaves 250 gold.`.

                For Grey, `monster as Dragon` is null, so the else runs. For Cinder, it's the same object as a Dragon, so the if can read its Hoard. Notice the else still uses monster: dragon is null there.

                **Try this:** remove the if and the else, leaving only the line inside the if. Sharpen warns CS8602, and running it stops at Grey with a NullReferenceException. Then put the check back.
                """),
            new WorkedExample(
                "Three ways, one answer",
                """
                Monster foe = new Dragon("Cinder", 250);

                if (foe is Dragon first)
                {
                    Console.WriteLine($"Pattern: {first.Hoard} gold");
                }

                Dragon? second = foe as Dragon;
                if (second is not null)
                {
                    Console.WriteLine($"as: {second.Hoard} gold");
                }

                if (foe is Dragon)
                {
                    Dragon third = (Dragon)foe;
                    Console.WriteLine($"Cast: {third.Hoard} gold");
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                """
                This prints `Pattern: 250 gold`, then `as: 250 gold`, then `Cast: 250 gold`.

                All three reach the same dragon. The type pattern tests and names at once. as needs a variable and a null check. The last one tests with is, then casts: that checks the type twice, and the cast is only safe because of the test above it. It's an older style you'll meet in existing code; the first is what to write.

                **Try this:** change foe to hold `new Wolf("Grey")`. Nothing is printed, and nothing crashes, because each way checks first.
                """),
            new WorkedExample(
                "Feeding time",
                """
                Feed(new Wolf("Grey"));
                Feed(new Skeleton("Rattle"));

                void Feed(Monster monster)
                {
                    Beast? beast = monster as Beast;
                    if (beast is null)
                    {
                        Console.WriteLine($"{monster.Name} has no interest in food.");
                        return;
                    }

                    Console.WriteLine($"{beast.Name} gulps down {beast.Appetite} strips of meat.");
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                abstract class Beast(string name, int appetite) : Monster(name)
                {
                    public int Appetite { get; } = appetite;
                }

                class Wolf(string name) : Beast(name, 3)
                {
                }

                class Skeleton(string name) : Monster(name)
                {
                }
                """,
                """
                This prints `Grey gulps down 3 strips of meat.` and then `Rattle has no interest in food.`.

                as gives null for the skeleton, so the guard clause deals with it and returns early. After the if, the compiler knows beast can't be null, so you can use it without a warning. It's the same shape as lesson 2.9.4's `is not` guard, written the older way.

                **Try this:** add a Bear derived from Beast with an appetite of 8, and feed one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey");
                Dragon? dragon = foe as Dragon;
                Console.WriteLine(dragon is null);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                "What does this print?",
                ["True", "False", "It stops with an InvalidCastException", "Error CS0266"],
                0,
                "Grey isn't a dragon, so as gives null, and dragon is null is True. as never stops the program."),
            new PredictQuestion(
                """
                Monster foe = new Wolf("Grey");
                Dragon dragon = (Dragon)foe;
                Console.WriteLine("Done");

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Dragon(string name, int hoard) : Monster(name)
                {
                    public int Hoard { get; } = hoard;
                }
                """,
                "What happens?",
                ["It stops with an InvalidCastException before printing anything", "It prints Done", "Error CS0030: a Monster can't be cast to a Dragon", "dragon is null, and it prints Done"],
                0,
                "The compiler allows the cast, because a Monster might be a dragon. The runtime checks, finds a wolf, and stops the program."),
            new PredictQuestion(
                """
                Monster foe = new Dragon("Cinder", 250);
                Dragon dragon = foe;
                """,
                "What does the compiler say about the second line?",
                ["Error CS0266: a downcast must be asked for", "Nothing: foe holds a dragon", "Warning CS8602", "Error CS0030: Monster and Dragon aren't related"],
                0,
                "The compiler only knows foe's declared type, Monster, and not every monster is a dragon. It won't downcast unless you ask."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask for it",
                Prompt = """
                    This doesn't compile: **CS0266**, Cannot implicitly convert type 'Monster' to 'Dragon'. An explicit conversion exists (are you missing a cast?). The program made the boss itself on the line above, so it knows for certain that it's a dragon. Add the cast, so it prints:

                    ```text
                    Cinder sleeps on 250 gold.
                    ```
                    """,
                StarterCode = """
                    Monster boss = new Dragon("Cinder", 250);
                    Dragon dragon = boss;
                    Console.WriteLine($"{dragon.Name} sleeps on {dragon.Hoard} gold.");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder sleeps on 250 gold.",
                MustContain = ["(Dragon)boss"],
                Hint = "A cast is the type in brackets, straight before the value: (Dragon)boss.",
                Solution = """
                    Monster boss = new Dragon("Cinder", 250);
                    Dragon dragon = (Dragon)boss;
                    Console.WriteLine($"{dragon.Name} sleeps on {dragon.Hoard} gold.");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "as, then check",
                Prompt = """
                    Write `class Monster(string name)` with a read-only `Name`, `Wolf` derived from it, and `Dragon(string name, int hoard)` derived from it with a read-only `Hoard`. For each monster in a `Monster[]` holding Ash the wolf and Scald the dragon with 120 gold, use as to try it as a dragon, check the answer, and print:

                    ```text
                    Ash leaves no gold.
                    Scald leaves 120 gold.
                    ```
                    """,
                ExpectedOutput = "Ash leaves no gold.\nScald leaves 120 gold.",
                MustContain = [" as Dragon"],
                MustNotContain = ["is Dragon", "120 gold"],
                Hint = "Dragon? dragon = monster as Dragon; then if (dragon is not null). In the else, dragon is null, so use monster's name.",
                Solution = """
                    Monster[] slain = [new Wolf("Ash"), new Dragon("Scald", 120)];

                    foreach (Monster monster in slain)
                    {
                        Dragon? dragon = monster as Dragon;
                        if (dragon is not null)
                        {
                            Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"{monster.Name} leaves no gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The best weapon on the rack",
                Prompt = """
                    Write `class Item(string name)` with a read-only `Name`, and derive `Weapon(string name, int damage)` with a read-only `Damage`. Go through an `Item[]` holding an iron sword (9 damage), a lantern, an ash bow (7 damage) and a rope. Use as to pick out the weapons, skipping anything else with continue. Print each weapon, then the one with the most damage, keeping the best so far in a `Weapon?` that starts as null:

                    ```text
                    Iron sword: 9 damage
                    Ash bow: 7 damage
                    Best weapon: Iron sword
                    ```
                    """,
                ExpectedOutput = "Iron sword: 9 damage\nAsh bow: 7 damage\nBest weapon: Iron sword",
                MustContain = [" as Weapon", "Weapon? best = null"],
                MustNotContain = ["9 damage", "Best weapon: Iron"],
                Hint = "Weapon? weapon = item as Weapon; then continue when it's null. The best starts as null, so the first weapon always replaces it: best is null || weapon.Damage > best.Damage.",
                Solution = """
                    Item[] rack = [new Weapon("Iron sword", 9), new Item("Lantern"), new Weapon("Ash bow", 7), new Item("Rope")];
                    Weapon? best = null;

                    foreach (Item item in rack)
                    {
                        Weapon? weapon = item as Weapon;
                        if (weapon is null)
                        {
                            continue;
                        }

                        Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                        if (best is null || weapon.Damage > best.Damage)
                        {
                            best = weapon;
                        }
                    }

                    Console.WriteLine($"Best weapon: {best?.Name ?? "none"}");

                    class Item(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The crash at the wolf",
                Prompt = """
                    This prints Cinder's line, then stops with an InvalidCastException: the loop casts every monster to Dragon, and Grey isn't one. Use a type pattern instead of the cast, so only dragons are counted, and the program prints:

                    ```text
                    Cinder: 250 gold
                    Scald: 120 gold
                    Total: 370
                    ```
                    """,
                StarterCode = """
                    Monster[] slain = [new Dragon("Cinder", 250), new Wolf("Grey"), new Dragon("Scald", 120)];
                    int total = 0;

                    foreach (Monster monster in slain)
                    {
                        Dragon dragon = (Dragon)monster;
                        Console.WriteLine($"{dragon.Name}: {dragon.Hoard} gold");
                        total += dragon.Hoard;
                    }

                    Console.WriteLine($"Total: {total}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder: 250 gold\nScald: 120 gold\nTotal: 370",
                MustContain = ["is Dragon dragon"],
                MustNotContain = ["(Dragon)"],
                Hint = "A cast assumes; a type pattern checks. Put the two lines that use dragon inside if (monster is Dragon dragon).",
                Solution = """
                    Monster[] slain = [new Dragon("Cinder", 250), new Wolf("Grey"), new Dragon("Scald", 120)];
                    int total = 0;

                    foreach (Monster monster in slain)
                    {
                        if (monster is Dragon dragon)
                        {
                            Console.WriteLine($"{dragon.Name}: {dragon.Hoard} gold");
                            total += dragon.Hoard;
                        }
                    }

                    Console.WriteLine($"Total: {total}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three ways",
                Prompt = """
                    Without looking back, write `class Monster(string name)` with a read-only `Name`, and `Dragon(string name, int hoard)` derived from it with a read-only `Hoard`. Keep a dragon called Ember with 90 gold in `Monster foe`. Then reach its hoard three ways: with a type pattern, with as and a null check, and with is followed by a cast:

                    ```text
                    Pattern: 90 gold
                    as: 90 gold
                    Cast: 90 gold
                    ```
                    """,
                ExpectedOutput = "Pattern: 90 gold\nas: 90 gold\nCast: 90 gold",
                MustContain = ["is Dragon ", " as Dragon", "(Dragon)foe"],
                MustNotContain = ["90 gold"],
                Hint = "Each way needs its own variable name, because they all live in the same block: first, second and third will do.",
                Solution = """
                    Monster foe = new Dragon("Ember", 90);

                    if (foe is Dragon first)
                    {
                        Console.WriteLine($"Pattern: {first.Hoard} gold");
                    }

                    Dragon? second = foe as Dragon;
                    if (second is not null)
                    {
                        Console.WriteLine($"as: {second.Hoard} gold");
                    }

                    if (foe is Dragon)
                    {
                        Dragon third = (Dragon)foe;
                        Console.WriteLine($"Cast: {third.Hoard} gold");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The silver blade",
                Prompt = """
                    A silver blade hits anything for 8, but it burns the undead: they take 8 times their weakness to silver. Write `class Monster(string name)` with a read-only `Name`, `Wolf` derived from it, and an abstract `Undead` derived from it with an abstract read-only property `SilverWeakness`, an int. Derive `Skeleton` (weakness 2) and `Ghost` (weakness 3) from Undead.

                    Write a method `Strike(Monster monster)` that uses as to find out whether the monster is undead, deals with the ones that aren't first and returns early, and otherwise burns. Strike Grey the wolf, Rattle the skeleton and Wisp the ghost from a loop:

                    ```text
                    Your silver blade hits Grey for 8.
                    Your silver blade burns Rattle for 16!
                    Your silver blade burns Wisp for 24!
                    ```
                    """,
                ExpectedOutput = "Your silver blade hits Grey for 8.\nYour silver blade burns Rattle for 16!\nYour silver blade burns Wisp for 24!",
                MustContain = [" as Undead", "public abstract int SilverWeakness"],
                MustNotContain = ["for 16", "for 24", "for 8"],
                Hint = "Undead? undead = monster as Undead; then a guard clause for null. After it, undead.SilverWeakness is safe to use.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Ghost("Wisp")];

                    foreach (Monster foe in foes)
                    {
                        Strike(foe);
                    }

                    void Strike(Monster monster)
                    {
                        const int Damage = 8;
                        Undead? undead = monster as Undead;
                        if (undead is null)
                        {
                            Console.WriteLine($"Your silver blade hits {monster.Name} for {Damage}.");
                            return;
                        }

                        Console.WriteLine($"Your silver blade burns {undead.Name} for {Damage * undead.SilverWeakness}!");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    abstract class Undead(string name) : Monster(name)
                    {
                        public abstract int SilverWeakness { get; }
                    }

                    class Skeleton(string name) : Undead(name)
                    {
                        public override int SilverWeakness => 2;
                    }

                    class Ghost(string name) : Undead(name)
                    {
                        public override int SilverWeakness => 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Only wolves howl",
                Prompt = """
                    This prints Grey's howl, then stops with an InvalidCastException: `foreach (Wolf wolf in encounter)` casts every element to Wolf, and Wisp is a ghost. Loop over the monsters as Monster instead, and make only the wolves howl, so the program prints:

                    ```text
                    Grey howls at the moon.
                    Ash howls at the moon.
                    ```
                    """,
                StarterCode = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp"), new Wolf("Ash")];

                    foreach (Wolf wolf in encounter)
                    {
                        wolf.Howl();
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }

                    class Ghost(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey howls at the moon.\nAsh howls at the moon.",
                MustNotContain = ["foreach (Wolf"],
                Hint = "foreach (Monster monster in encounter) never casts. Inside it, a type pattern picks out the wolves.",
                Solution = """
                    Monster[] encounter = [new Wolf("Grey"), new Ghost("Wisp"), new Wolf("Ash")];

                    foreach (Monster monster in encounter)
                    {
                        if (monster is Wolf wolf)
                        {
                            wolf.Howl();
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                        public void Howl()
                        {
                            Console.WriteLine($"{Name} howls at the moon.");
                        }
                    }

                    class Ghost(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Scouting the caves",
                Prompt = """
                    Before going in, a scout reports on each cave: how many creatures in it aren't dragons, and which dragon is the boss, the one with the biggest hoard. Write `class Monster(string name)` with a read-only `Name`, `Wolf` and `Bat` derived from it, and `Dragon(string name, int hoard)` with a read-only `Hoard`.

                    Write a method `Scout(string place, Monster[] cave)` that goes through the cave using as, counts the others, and keeps the boss in a `Dragon?` that starts as null. Then it prints one line, saying who the boss is, or that there's no dragon. Scout the east cave (Grey the wolf, Cinder the dragon with 250, Flit the bat, Scald the dragon with 120) and the west cave (Ash the wolf, Flit the bat, Nip the bat):

                    ```text
                    The east cave: 2 others, and the boss is Cinder, sleeping on 250 gold.
                    The west cave: 3 others, and no dragon.
                    ```
                    """,
                ExpectedOutput = "The east cave: 2 others, and the boss is Cinder, sleeping on 250 gold.\nThe west cave: 3 others, and no dragon.",
                MustContain = [" as Dragon", "Dragon? boss"],
                MustNotContain = ["Cinder, sleeping", "2 others", "3 others"],
                Hint = "A collection expression can go straight into the call, because the parameter says Monster[]. For each monster, as gives a dragon or null: count the nulls, and keep a dragon when boss is null or its hoard is bigger.",
                Solution = """
                    Scout("east", [new Wolf("Grey"), new Dragon("Cinder", 250), new Bat("Flit"), new Dragon("Scald", 120)]);
                    Scout("west", [new Wolf("Ash"), new Bat("Flit"), new Bat("Nip")]);

                    void Scout(string place, Monster[] cave)
                    {
                        Dragon? boss = null;
                        int others = 0;

                        foreach (Monster monster in cave)
                        {
                            Dragon? dragon = monster as Dragon;
                            if (dragon is null)
                            {
                                others++;
                            }
                            else if (boss is null || dragon.Hoard > boss.Hoard)
                            {
                                boss = dragon;
                            }
                        }

                        if (boss is null)
                        {
                            Console.WriteLine($"The {place} cave: {others} others, and no dragon.");
                        }
                        else
                        {
                            Console.WriteLine($"The {place} cave: {others} others, and the boss is {boss.Name}, sleeping on {boss.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Bat(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.5.d1",
                Prompt = "Sharpen reports **CS0266**: Cannot implicitly convert type 'Monster' to 'Dragon'. Don't just add a cast: Grey isn't a dragon, so a cast would stop the program. Use as and a null check, so it prints `Cinder leaves 250 gold.` and nothing for Grey.",
                BrokenCode = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Monster monster in slain)
                    {
                        Dragon dragon = monster;
                        Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder leaves 250 gold.",
                Hint = "monster as Dragon gives a Dragon or null. Keep it in a Dragon?, and only print when it isn't null.",
                Solution = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Monster monster in slain)
                    {
                        Dragon? dragon = monster as Dragon;
                        if (dragon is not null)
                        {
                            Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.5.d2",
                Prompt = "Sharpen warns **CS8602**, Dereference of a possibly null reference, and running this stops with a NullReferenceException at Grey. Check what as gave before using it, so the program prints `Cinder leaves 250 gold.`",
                BrokenCode = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Monster monster in slain)
                    {
                        Dragon? dragon = monster as Dragon;
                        Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder leaves 250 gold.",
                Hint = "For a wolf, as gives null, and null has no Name. Wrap the line in a check.",
                Solution = """
                    Monster[] slain = [new Wolf("Grey"), new Dragon("Cinder", 250)];

                    foreach (Monster monster in slain)
                    {
                        Dragon? dragon = monster as Dragon;
                        if (dragon is not null)
                        {
                            Console.WriteLine($"{dragon.Name} leaves {dragon.Hoard} gold.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a downcast?",
                null,
                ["Treating a base-type object as a more specific derived type, such as a Monster as a Dragon", "Treating a dragon as a monster", "Making a smaller copy of an object", "Removing a class from its family"],
                0,
                "Down means away from the base class, towards a more specific type. It's the direction that can fail."),
            new QuizQuestion(
                "What does monster as Dragon give when monster holds a wolf?",
                null,
                ["null", "The wolf, as a Dragon", "An InvalidCastException", "A new, empty Dragon"],
                0,
                "as never stops the program. When the object isn't that type, it gives null, which you then check."),
            new QuizQuestion(
                "What does (Dragon)monster do when monster holds a wolf?",
                null,
                ["Stops the program with an InvalidCastException", "Gives null", "Turns the wolf into a dragon", "Nothing: the compiler refuses it"],
                0,
                "The compiler allows it, because a Monster might be a dragon, but the runtime checks and stops the program."),
            new QuizQuestion(
                "Why doesn't Dragon dragon = monster; compile when monster is declared as a Monster?",
                null,
                ["A downcast can fail, so C# makes you ask for it: CS0266", "Dragon and Monster aren't related", "monster might be null", "You have to use new"],
                0,
                "Every dragon is a monster, but not every monster is a dragon, so C# won't do it by itself."),
            new QuizQuestion(
                "Which is usually the best way to downcast?",
                null,
                ["A type pattern, is Dragon dragon: it checks and names in one step", "A cast, because it's the shortest", "as, without a check", "GetType().Name == \"Dragon\", then a cast"],
                0,
                "The pattern can't crash, needs no null check, and its name only exists where it's safe to use."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.5.c1", "What is a downcast, and why can it fail?", "Treating a base-type object as a derived type, like a Monster as a Dragon. It fails when the object isn't really that type."),
            new RecapCard("2.9.5.c2", "What does the as operator give when the object isn't that type?", "null. Keep the answer in a nullable variable, such as Dragon?, and check it before using it."),
            new RecapCard("2.9.5.c3", "When is a cast like (Dragon)monster the right choice?", "When you know for certain the object is a dragon. If you're wrong, it stops with an InvalidCastException."),
            new RecapCard("2.9.5.c4", "Which needs no cast: an upcast or a downcast?", "An upcast. Every dragon is a monster, so it can't fail, and C# does it for you."),
        ],
    };

    private static LessonContent ReplacingASwitchWithPolymorphism() => new()
    {
        LessonId = "2.9.6",
        Concept = """
            Here's a common way to start a game's monsters: an enum (lesson 1.16.1) says what kind each one is, and every place where the kinds differ has a switch:

            ```
            string AttackText(Kind kind) => kind switch
            {
                Kind.Wolf => "bites at your leg",
                Kind.Ghost => "chills you to the bone",
                _ => "swallows your boots",
            };

            enum Kind
            {
                Wolf,
                Ghost,
                Slime,
            }
            ```

            One switch is fine. But soon there's another for the name, another for damage, another for loot and another for the tell, all the same shape. Then three problems grow:

            - Adding a kind means hunting. A new spider needs an arm in every switch, wherever they are.
            - Missing one fails quietly. Forget the spider in the loot switch, and the `_` arm hands it someone else's loot. No error, no warning.
            - Each kind is scattered. Everything about slimes is spread across five methods, mixed in with everything about wolves.

            A switch over type patterns (lesson 2.9.4) that decides how each kind behaves has exactly the same problems.

            Polymorphism is the cure. Instead of asking each monster what it is and deciding for it, tell it what to do, and let each kind answer in its own way.

            Think of an innkeeper with one big rulebook: "if the guest is a dwarf, pour ale; if an elf, pour wine; if a halfling, bring seconds." Every new kind of guest means rewriting pages all through the book. A better innkeeper asks each guest, "What'll it be?", and a new kind of guest brings their own answer.

            **The steps:**

            1. Make an abstract base class, with an abstract member for each switch.
            2. Make a derived class for each kind.
            3. Move each arm's answer into that class's override.
            4. Replace each switch with a use of the member. When nothing uses the enum any more, delete it.

            **After the steps:**

            ```
            Monster[] encounter = [new Wolf(), new Ghost(), new Slime()];

            foreach (Monster monster in encounter)
            {
                Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
            }

            abstract class Monster
            {
                public abstract string Name { get; }
                public abstract string AttackText { get; }
                public abstract int Damage { get; }
            }

            class Wolf : Monster
            {
                public override string Name => "wolf";
                public override string AttackText => "bites at your leg";
                public override int Damage => 7;
            }

            class Ghost : Monster
            {
                public override string Name => "ghost";
                public override string AttackText => "chills you to the bone";
                public override int Damage => 5;
            }

            class Slime : Monster
            {
                public override string Name => "slime";
                public override string AttackText => "swallows your boots";
                public override int Damage => 3;
            }
            ```

            ```text
            The wolf bites at your leg - 7 damage.
            The ghost chills you to the bone - 5 damage.
            The slime swallows your boots - 3 damage.
            ```

            **What you gain:**

            - A new kind is one new class. The code that uses monsters doesn't change.
            - The compiler checks your work. Forget a member in the new class, and **CS0534** names exactly which one is missing.
            - Everything about one kind lives in one class.
            - What the `_` arm gave becomes the usual answer of a virtual member, and only the kinds that differ override it.

            **When a switch is still right:**

            - Making the objects. Something has to turn the word "wolf", typed by the player or read from a save, into `new Wolf()`. A method whose job is making objects like that is called a **factory**, and its switch is fine: it's the one place a new kind is added. Its `_` arm can give null, for words that name no creature.
            - When the decision belongs to someone else. A guild paying bounties, or a blade that burns the undead, can check types, as in lessons 2.9.4 and 2.9.5. That's the guild's rule, not the monster's.
            - Plain data. An enum where nothing behaves differently, such as the four seasons, is fine as it is.
            """,
        UnderTheHood = """
            Both designs keep each monster's kind somewhere. With an enum, every monster carries a value saying its kind, and every switch reads it and compares. With classes, the kind is the object's runtime type, which every object carries anyway (lesson 2.9.3). Polymorphism uses information that's already there.

            Neither is slow. A switch on an enum is a quick jump, and a virtual call is a quick lookup in the class's table and a jump. Choose between them for the design, never for speed.

            The real difference is what the compiler can check. A switch with a `_` arm compiles however many kinds it forgets. Leave the `_` out, and a switch expression that misses a kind gets warning CS8509, but it's only a warning, and each switch has to be found and fixed on its own. An abstract member is checked for every class: a class you can make with new must override it, or it won't compile. A new kind can never be half finished.

            Why does the factory keep its switch? Picking an override needs an object, because the runtime looks the method up in the object's class. Before the object exists, there's nothing to ask, so the class is chosen another way: a switch, or, from unit 3.2, a lookup table. Once the object exists, every other decision can go through its virtual members.

            The trade-off cuts both ways. Classes make a new kind easy and a new job harder, because every class needs the new member. Switches make a new job easy and a new kind hard. Games grow by kinds of monster, item and spell far more often than by jobs, which is why this change is so common. Unit 2.19 comes back to it as the open-closed principle.
            """,
        Words =
        [
            new GlossaryWord("factory", "A method whose job is making objects, choosing which class to make from data, such as a word the player typed."),
        ],
        Examples =
        [
            new WorkedExample(
                "The switch way",
                """
                Kind[] encounter = [Kind.Wolf, Kind.Ghost, Kind.Slime];

                foreach (Kind kind in encounter)
                {
                    Console.WriteLine($"The {Name(kind)} {AttackText(kind)} - {Damage(kind)} damage.");
                }

                string Name(Kind kind) => kind switch
                {
                    Kind.Wolf => "wolf",
                    Kind.Ghost => "ghost",
                    _ => "slime",
                };

                string AttackText(Kind kind) => kind switch
                {
                    Kind.Wolf => "bites at your leg",
                    Kind.Ghost => "chills you to the bone",
                    _ => "swallows your boots",
                };

                int Damage(Kind kind) => kind switch
                {
                    Kind.Wolf => 7,
                    Kind.Ghost => 5,
                    _ => 3,
                };

                enum Kind
                {
                    Wolf,
                    Ghost,
                    Slime,
                }
                """,
                """
                This prints `The wolf bites at your leg - 7 damage.`, then the ghost's line with 5 damage, then the slime's with 3.

                It works, but look at the shape: three switches, each with an arm for every kind, and each kind spread across all three. Nothing ties the wolf's name to its damage except that both switches happen to agree.

                **Try this:** add Spider to the enum and to the array, and change nothing else. It compiles without a word, and the spider is called a slime and swallows your boots: every `_` arm caught it.
                """),
            new WorkedExample(
                "The polymorphic way",
                """
                Monster[] encounter = [new Wolf(), new Ghost(), new Slime()];

                foreach (Monster monster in encounter)
                {
                    Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                }

                abstract class Monster
                {
                    public abstract string Name { get; }
                    public abstract string AttackText { get; }
                    public abstract int Damage { get; }
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";
                    public override string AttackText => "bites at your leg";
                    public override int Damage => 7;
                }

                class Ghost : Monster
                {
                    public override string Name => "ghost";
                    public override string AttackText => "chills you to the bone";
                    public override int Damage => 5;
                }

                class Slime : Monster
                {
                    public override string Name => "slime";
                    public override string AttackText => "swallows your boots";
                    public override int Damage => 3;
                }
                """,
                """
                This prints the same three lines as the switch way.

                Each kind is now one class holding everything about it. The loop asks each monster for its own name, attack and damage. There's no enum and no switch: the object's runtime type does that job.

                **Try this:** add `class Spider : Monster` with only a Name override, and put a spider in the array. The compiler stops you with CS0534 until you give it an AttackText and a Damage too. That's the safety the switches didn't have.
                """),
            new WorkedExample(
                "A factory for the player's words",
                """
                string[] words = ["wolf", "slime", "dragon", "ghost"];

                foreach (string word in words)
                {
                    Monster? monster = Spawn(word);
                    if (monster is null)
                    {
                        Console.WriteLine($"No such creature: {word}");
                        continue;
                    }

                    monster.Attack();
                }

                Monster? Spawn(string word) => word switch
                {
                    "wolf" => new Wolf(),
                    "ghost" => new Ghost(),
                    "slime" => new Slime(),
                    _ => null,
                };

                abstract class Monster
                {
                    public abstract void Attack();
                }

                class Wolf : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The wolf bites at your leg.");
                    }
                }

                class Ghost : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The ghost chills you to the bone.");
                    }
                }

                class Slime : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The slime swallows your boots.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The wolf bites at your leg.
                The slime swallows your boots.
                No such creature: dragon
                The ghost chills you to the bone.
                ```

                Spawn is a factory: a switch that turns a word into a new object of the right class. Its return type is `Monster?`, so every arm's object is upcast to Monster, and `_` can give null for a word it doesn't know. After that, the loop never asks what kind it has: it checks for null, then calls Attack.

                **Try this:** add a Bat class, and a `"bat"` arm to Spawn. That's the only switch that changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Loot(Kind.Spider));

                string Loot(Kind kind) => kind switch
                {
                    Kind.Wolf => "a pelt",
                    Kind.Bandit => "a few coins",
                    _ => "nothing",
                };

                enum Kind
                {
                    Wolf,
                    Bandit,
                    Spider,
                }
                """,
                "Spider was added to the enum, but nobody updated Loot. What does this print?",
                ["nothing", "Error: Spider has no arm", "Warning CS8509, then nothing", "a pelt"],
                0,
                "The `_` arm catches the spider without a word from the compiler. That silence is the problem polymorphism fixes."),
            new PredictQuestion(
                """
                abstract class Monster
                {
                    public abstract string Name { get; }
                    public abstract int Damage { get; }
                }

                class Spider : Monster
                {
                    public override string Name => "spider";
                }
                """,
                "Spider forgot Damage. What happens?",
                ["Error CS0534: Spider doesn't override the abstract Damage", "Spider's Damage is 0", "It compiles, and crashes when Damage is used", "Warning CS0114"],
                0,
                "Every class you can make must override every abstract member, so the compiler catches the forgotten one before the program runs."),
            new PredictQuestion(
                """
                Monster? monster = Spawn("dragon");
                Console.WriteLine(monster is null);

                Monster? Spawn(string word) => word switch
                {
                    "wolf" => new Wolf(),
                    "ghost" => new Ghost(),
                    "slime" => new Slime(),
                    _ => null,
                };

                abstract class Monster
                {
                    public abstract void Attack();
                }

                class Wolf : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The wolf bites at your leg.");
                    }
                }

                class Ghost : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The ghost chills you to the bone.");
                    }
                }

                class Slime : Monster
                {
                    public override void Attack()
                    {
                        Console.WriteLine("The slime swallows your boots.");
                    }
                }
                """,
                "What does this print?",
                ["True", "False", "It stops with an InvalidCastException", "The dragon's attack"],
                0,
                "No arm matches dragon, so the factory's `_` arm gives null."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A spider, the polymorphic way",
                Prompt = """
                    Add a spider to this encounter: a class `Spider` derived from Monster, whose name is `spider`, whose attack text is `spins a web around your feet` and whose damage is 4. Put a spider at the end of the array. The loop doesn't change, and the program prints:

                    ```text
                    The wolf bites at your leg - 7 damage.
                    The ghost chills you to the bone - 5 damage.
                    The slime swallows your boots - 3 damage.
                    The spider spins a web around your feet - 4 damage.
                    ```
                    """,
                StarterCode = """
                    Monster[] encounter = [new Wolf(), new Ghost(), new Slime()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Ghost : Monster
                    {
                        public override string Name => "ghost";
                        public override string AttackText => "chills you to the bone";
                        public override int Damage => 5;
                    }

                    class Slime : Monster
                    {
                        public override string Name => "slime";
                        public override string AttackText => "swallows your boots";
                        public override int Damage => 3;
                    }
                    """,
                ExpectedOutput = "The wolf bites at your leg - 7 damage.\nThe ghost chills you to the bone - 5 damage.\nThe slime swallows your boots - 3 damage.\nThe spider spins a web around your feet - 4 damage.",
                MustContain = ["class Spider : Monster"],
                MustNotContain = ["switch"],
                Hint = "Copy the shape of Slime: three overrides, one for each abstract member. Then add new Spider() to the array.",
                Solution = """
                    Monster[] encounter = [new Wolf(), new Ghost(), new Slime(), new Spider()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Ghost : Monster
                    {
                        public override string Name => "ghost";
                        public override string AttackText => "chills you to the bone";
                        public override int Damage => 5;
                    }

                    class Slime : Monster
                    {
                        public override string Name => "slime";
                        public override string AttackText => "swallows your boots";
                        public override int Damage => 3;
                    }

                    class Spider : Monster
                    {
                        public override string Name => "spider";
                        public override string AttackText => "spins a web around your feet";
                        public override int Damage => 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Loot, the polymorphic way",
                Prompt = """
                    Write `abstract class Monster` with an abstract read-only property `Name` and a virtual read-only property `Loot`, whose usual answer is `a few coins`. Derive `Wolf` and `Bear`, which override Loot with `a pelt`, and `Bandit`, which keeps the usual loot. Every class overrides Name. Loop over a `Monster[]` holding a wolf, a bandit and a bear:

                    ```text
                    The wolf leaves a pelt.
                    The bandit leaves a few coins.
                    The bear leaves a pelt.
                    ```
                    """,
                ExpectedOutput = "The wolf leaves a pelt.\nThe bandit leaves a few coins.\nThe bear leaves a pelt.",
                MustContain = ["public virtual string Loot", "public override string Loot"],
                MustNotContain = ["switch", "leaves a pelt"],
                Hint = "The usual answer, the one a `_` arm would give, goes in Monster's virtual Loot. Only the kinds that differ override it.",
                Solution = """
                    Monster[] slain = [new Wolf(), new Bandit(), new Bear()];

                    foreach (Monster monster in slain)
                    {
                        Console.WriteLine($"The {monster.Name} leaves {monster.Loot}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public virtual string Loot => "a few coins";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string Loot => "a pelt";
                    }

                    class Bandit : Monster
                    {
                        public override string Name => "bandit";
                    }

                    class Bear : Monster
                    {
                        public override string Name => "bear";
                        public override string Loot => "a pelt";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A factory for items",
                Prompt = """
                    Write `abstract class Item` with an abstract method `Use`. Derive `Potion`, whose Use prints `You drink the potion: +20 health.`, and `Torch`, whose Use prints `The torch flares, and the shadows draw back.`. Write a factory, `Item? Make(string word)`, whose switch makes a potion for `potion`, a torch for `torch`, and gives null for anything else. Then go through the words `torch`, `potion` and `shovel`, and use what Make gives, or say there's no such item:

                    ```text
                    The torch flares, and the shadows draw back.
                    You drink the potion: +20 health.
                    You have no shovel.
                    ```
                    """,
                ExpectedOutput = "The torch flares, and the shadows draw back.\nYou drink the potion: +20 health.\nYou have no shovel.",
                MustContain = ["Item? Make(string word)", "_ => null"],
                MustNotContain = ["no shovel"],
                Hint = "Item? Make(string word) => word switch { ... }; with _ => null last. In the loop, check for null before calling Use.",
                Solution = """
                    string[] words = ["torch", "potion", "shovel"];

                    foreach (string word in words)
                    {
                        Item? item = Make(word);
                        if (item is null)
                        {
                            Console.WriteLine($"You have no {word}.");
                            continue;
                        }

                        item.Use();
                    }

                    Item? Make(string word) => word switch
                    {
                        "potion" => new Potion(),
                        "torch" => new Torch(),
                        _ => null,
                    };

                    abstract class Item
                    {
                        public abstract void Use();
                    }

                    class Potion : Item
                    {
                        public override void Use()
                        {
                            Console.WriteLine("You drink the potion: +20 health.");
                        }
                    }

                    class Torch : Item
                    {
                        public override void Use()
                        {
                            Console.WriteLine("The torch flares, and the shadows draw back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Refactor the switches",
                Prompt = """
                    This program works, with an enum and two switches. Change it to the polymorphic way: an abstract class `Monster` with abstract `Name`, `AttackText` and `Damage` properties, a `Wolf` and a `Ghost` that override them, and a `Monster[]` in place of the `Kind[]`. Delete the switches and the enum. It should print the same as before:

                    ```text
                    The wolf bites at your leg - 7 damage.
                    The ghost chills you to the bone - 5 damage.
                    ```
                    """,
                StarterCode = """
                    Kind[] encounter = [Kind.Wolf, Kind.Ghost];

                    foreach (Kind kind in encounter)
                    {
                        Console.WriteLine($"The {Name(kind)} {AttackText(kind)} - {Damage(kind)} damage.");
                    }

                    string Name(Kind kind) => kind switch
                    {
                        Kind.Wolf => "wolf",
                        _ => "ghost",
                    };

                    string AttackText(Kind kind) => kind switch
                    {
                        Kind.Wolf => "bites at your leg",
                        _ => "chills you to the bone",
                    };

                    int Damage(Kind kind) => kind switch
                    {
                        Kind.Wolf => 7,
                        _ => 5,
                    };

                    enum Kind
                    {
                        Wolf,
                        Ghost,
                    }
                    """,
                ExpectedOutput = "The wolf bites at your leg - 7 damage.\nThe ghost chills you to the bone - 5 damage.",
                MustContain = ["abstract class Monster", "Monster[]"],
                MustNotContain = ["switch", "enum"],
                Hint = "Follow the steps: one abstract member per switch, one class per kind, each arm's answer in an override, then the loop uses the members.",
                Solution = """
                    Monster[] encounter = [new Wolf(), new Ghost()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Ghost : Monster
                    {
                        public override string Name => "ghost";
                        public override string AttackText => "chills you to the bone";
                        public override int Damage => 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: each calling's resource",
                Prompt = """
                    Without looking back, write the callings the polymorphic way, with no switch. `abstract class Hero(string name)` has a read-only `Name`, and abstract read-only properties `Resource`, a string, and `MaxResource`, an int. Derive `Guardian` (rage, up to 100), `Ranger` (focus, up to 5) and `LeyMage` (mana, up to 120). Print the party from a loop over a `Hero[]` holding Bram, Wren and Isolde:

                    ```text
                    Bram: rage, up to 100
                    Wren: focus, up to 5
                    Isolde: mana, up to 120
                    ```
                    """,
                ExpectedOutput = "Bram: rage, up to 100\nWren: focus, up to 5\nIsolde: mana, up to 120",
                MustContain = ["public abstract string Resource", "public abstract int MaxResource", "Hero[]"],
                MustNotContain = ["switch", "rage, up", "focus, up", "mana, up"],
                Hint = "Two abstract properties in Hero, and each calling overrides both. The loop asks each hero; nothing asks what kind it is.",
                Solution = """
                    Hero[] party = [new Guardian("Bram"), new Ranger("Wren"), new LeyMage("Isolde")];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Resource}, up to {hero.MaxResource}");
                    }

                    abstract class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public abstract string Resource { get; }
                        public abstract int MaxResource { get; }
                    }

                    class Guardian(string name) : Hero(name)
                    {
                        public override string Resource => "rage";
                        public override int MaxResource => 100;
                    }

                    class Ranger(string name) : Hero(name)
                    {
                        public override string Resource => "focus";
                        public override int MaxResource => 5;
                    }

                    class LeyMage(string name) : Hero(name)
                    {
                        public override string Resource => "mana";
                        public override int MaxResource => 120;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The usual answer",
                Prompt = """
                    In this program, Loot is abstract, so every kind overrides it, and three of them give the same answer. That's a `_` arm in disguise. Make Loot a virtual property whose usual answer is `a few coins`, and delete the overrides that only repeat it. Wolf keeps its own. The output stays the same:

                    ```text
                    The wolf leaves a pelt.
                    The bandit leaves a few coins.
                    The goblin leaves a few coins.
                    The cultist leaves a few coins.
                    ```
                    """,
                StarterCode = """
                    Monster[] slain = [new Wolf(), new Bandit(), new Goblin(), new Cultist()];

                    foreach (Monster monster in slain)
                    {
                        Console.WriteLine($"The {monster.Name} leaves {monster.Loot}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string Loot { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string Loot => "a pelt";
                    }

                    class Bandit : Monster
                    {
                        public override string Name => "bandit";
                        public override string Loot => "a few coins";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                        public override string Loot => "a few coins";
                    }

                    class Cultist : Monster
                    {
                        public override string Name => "cultist";
                        public override string Loot => "a few coins";
                    }
                    """,
                ExpectedOutput = "The wolf leaves a pelt.\nThe bandit leaves a few coins.\nThe goblin leaves a few coins.\nThe cultist leaves a few coins.",
                MustContain = ["public virtual string Loot"],
                MustNotContain = ["abstract string Loot"],
                Hint = "public virtual string Loot => \"a few coins\"; in Monster. Then Bandit, Goblin and Cultist only need their Name.",
                Solution = """
                    Monster[] slain = [new Wolf(), new Bandit(), new Goblin(), new Cultist()];

                    foreach (Monster monster in slain)
                    {
                        Console.WriteLine($"The {monster.Name} leaves {monster.Loot}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public virtual string Loot => "a few coins";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string Loot => "a pelt";
                    }

                    class Bandit : Monster
                    {
                        public override string Name => "bandit";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }

                    class Cultist : Monster
                    {
                        public override string Name => "cultist";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The merchant's prices",
                Prompt = """
                    A merchant pays half price for most things, and full price for gems. Someone wrote it as a switch on types:

                    ```
                    int Offer(Item item) => item switch
                    {
                        Gem => item.Price,
                        _ => item.Price / 2,
                    };
                    ```

                    Write it the polymorphic way instead. `class Item(string name, int price)` has read-only `Name` and `Price`, and a virtual read-only property `SellPrice` that is half the price. `Gem` overrides it with the full price. Sell an iron sword worth 30, a ruby gem worth 40 and a rope worth 4, then print the total:

                    ```text
                    Iron sword: 15 gold
                    Ruby: 40 gold
                    Rope: 2 gold
                    The merchant offers 57 gold in all.
                    ```
                    """,
                ExpectedOutput = "Iron sword: 15 gold\nRuby: 40 gold\nRope: 2 gold\nThe merchant offers 57 gold in all.",
                MustContain = ["public virtual int SellPrice", "public override int SellPrice"],
                MustNotContain = ["switch", "57", "15 gold"],
                Hint = "SellPrice is computed from Price: Price / 2 in Item, and just Price in Gem. Integer division makes the rope's 4 into 2.",
                Solution = """
                    Item[] sack = [new Item("Iron sword", 30), new Gem("Ruby", 40), new Item("Rope", 4)];
                    int total = 0;

                    foreach (Item item in sack)
                    {
                        Console.WriteLine($"{item.Name}: {item.SellPrice} gold");
                        total += item.SellPrice;
                    }

                    Console.WriteLine($"The merchant offers {total} gold in all.");

                    class Item(string name, int price)
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;
                        public virtual int SellPrice => Price / 2;
                    }

                    class Gem(string name, int price) : Item(name, price)
                    {
                        public override int SellPrice => Price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The spell book",
                Prompt = """
                    Write a caster's spell book. `abstract class Spell` has abstract read-only properties `Name`, `Cost` (an int) and `Effect`. Derive `Spark` (cost 8, `8 damage`) and `Mend` (cost 10, `+15 health`). A static class `SpellBook` has a factory, `Spell? Learn(string word)`, that makes a spark for `spark`, a mend for `mend`, and gives null for anything else.

                    `class Caster(int mana)` has a `Mana` with a private set, and `Cast(Spell spell)`: if the spell costs more than the mana left, it says so; otherwise it pays the cost and prints the spell's effect and the mana left.

                    Read words until the player types `rest`, asking `Cast (or rest):` each time, lower-casing what they type. The caster starts with 25 mana. If the player types `spark`, `Mend`, `blizzard`, `spark` and `rest`, it prints:

                    ```text
                    Cast (or rest):
                    You cast Spark: 8 damage. (Mana: 17)
                    Cast (or rest):
                    You cast Mend: +15 health. (Mana: 7)
                    Cast (or rest):
                    You don't know "blizzard".
                    Cast (or rest):
                    Not enough mana for Spark.
                    Cast (or rest):
                    You rest with 7 mana left.
                    ```
                    """,
                ExpectedOutput = "Cast (or rest):\nYou cast Spark: 8 damage. (Mana: 17)\nCast (or rest):\nYou cast Mend: +15 health. (Mana: 7)\nCast (or rest):\nYou don't know \"blizzard\".\nCast (or rest):\nNot enough mana for Spark.\nCast (or rest):\nYou rest with 7 mana left.",
                Input = ["spark", "Mend", "blizzard", "spark", "rest"],
                MustContain = ["Spell? Learn(string word)", "abstract class Spell", "_ => null"],
                MustNotContain = ["Mana: 17", "Mana: 7"],
                Hint = "The factory is the only switch. Cast works for any spell, because it only uses what Spell has: Name, Cost and Effect.",
                Solution = """
                    var caster = new Caster(25);

                    while (true)
                    {
                        Console.WriteLine("Cast (or rest):");
                        string word = (Console.ReadLine() ?? "rest").Trim().ToLower();
                        if (word == "rest")
                        {
                            break;
                        }

                        Spell? spell = SpellBook.Learn(word);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know \"{word}\".");
                            continue;
                        }

                        caster.Cast(spell);
                    }

                    Console.WriteLine($"You rest with {caster.Mana} mana left.");

                    static class SpellBook
                    {
                        public static Spell? Learn(string word) => word switch
                        {
                            "spark" => new Spark(),
                            "mend" => new Mend(),
                            _ => null,
                        };
                    }

                    class Caster(int mana)
                    {
                        public int Mana { get; private set; } = mana;

                        public void Cast(Spell spell)
                        {
                            if (spell.Cost > Mana)
                            {
                                Console.WriteLine($"Not enough mana for {spell.Name}.");
                                return;
                            }

                            Mana -= spell.Cost;
                            Console.WriteLine($"You cast {spell.Name}: {spell.Effect}. (Mana: {Mana})");
                        }
                    }

                    abstract class Spell
                    {
                        public abstract string Name { get; }
                        public abstract int Cost { get; }
                        public abstract string Effect { get; }
                    }

                    class Spark : Spell
                    {
                        public override string Name => "Spark";
                        public override int Cost => 8;
                        public override string Effect => "8 damage";
                    }

                    class Mend : Spell
                    {
                        public override string Name => "Mend";
                        public override int Cost => 10;
                        public override string Effect => "+15 health";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.6.d1",
                Prompt = """
                    A spider was added, but Sharpen reports **CS0534**: 'Spider' does not implement inherited abstract member, naming Monster's Damage. That's the compiler catching what a switch's `_` arm would have hidden. Give the spider 4 damage, so the program prints:

                    ```text
                    The wolf bites at your leg - 7 damage.
                    The spider spins a web around your feet - 4 damage.
                    ```
                    """,
                BrokenCode = """
                    Monster[] encounter = [new Wolf(), new Spider()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Spider : Monster
                    {
                        public override string Name => "spider";
                        public override string AttackText => "spins a web around your feet";
                    }
                    """,
                ExpectedOutput = "The wolf bites at your leg - 7 damage.\nThe spider spins a web around your feet - 4 damage.",
                Hint = "Every class you can make must override every abstract member. Which of Monster's three is Spider missing?",
                Solution = """
                    Monster[] encounter = [new Wolf(), new Spider()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.AttackText} - {monster.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Spider : Monster
                    {
                        public override string Name => "spider";
                        public override string AttackText => "spins a web around your feet";
                        public override int Damage => 4;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.6.d2",
                Prompt = """
                    The Ghost class is written, but the player can never meet one: typing ghost says there's no such creature. The factory is the one place a new kind must be added. Fix it so the program prints:

                    ```text
                    The wolf bites at your leg.
                    The ghost chills you to the bone.
                    ```
                    """,
                BrokenCode = """
                    string[] words = ["wolf", "ghost"];

                    foreach (string word in words)
                    {
                        Monster? monster = Spawn(word);
                        if (monster is null)
                        {
                            Console.WriteLine($"No such creature: {word}");
                            continue;
                        }

                        monster.Attack();
                    }

                    Monster? Spawn(string word) => word switch
                    {
                        "wolf" => new Wolf(),
                        "slime" => new Slime(),
                        _ => null,
                    };

                    abstract class Monster
                    {
                        public abstract void Attack();
                    }

                    class Wolf : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The wolf bites at your leg.");
                        }
                    }

                    class Ghost : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The ghost chills you to the bone.");
                        }
                    }

                    class Slime : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The slime swallows your boots.");
                        }
                    }
                    """,
                ExpectedOutput = "The wolf bites at your leg.\nThe ghost chills you to the bone.",
                Hint = "Spawn turns words into objects. Which word has no arm?",
                Solution = """
                    string[] words = ["wolf", "ghost"];

                    foreach (string word in words)
                    {
                        Monster? monster = Spawn(word);
                        if (monster is null)
                        {
                            Console.WriteLine($"No such creature: {word}");
                            continue;
                        }

                        monster.Attack();
                    }

                    Monster? Spawn(string word) => word switch
                    {
                        "wolf" => new Wolf(),
                        "ghost" => new Ghost(),
                        "slime" => new Slime(),
                        _ => null,
                    };

                    abstract class Monster
                    {
                        public abstract void Attack();
                    }

                    class Wolf : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The wolf bites at your leg.");
                        }
                    }

                    class Ghost : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The ghost chills you to the bone.");
                        }
                    }

                    class Slime : Monster
                    {
                        public override void Attack()
                        {
                            Console.WriteLine("The slime swallows your boots.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the main problem with the same switch on a monster's kind in many places?",
                null,
                ["A new kind needs an arm in every switch, and a missed one fails quietly", "Switches are slow", "Switches can't use enums", "C# only allows one switch per program"],
                0,
                "Each switch is a separate place to update, and a `_` arm swallows any kind you forget, with no error."),
            new QuizQuestion(
                "After replacing the switches with polymorphism, what does adding a new kind of monster take?",
                null,
                ["One new class that overrides the members", "A new arm in every switch", "A new value in the enum", "A change to every loop that uses monsters"],
                0,
                "The code that uses monsters stays the same. Everything about the new kind goes in its own class."),
            new QuizQuestion(
                "Which switch is fine to keep?",
                null,
                ["The factory that turns a word like \"wolf\" into new Wolf()", "The switch that picks each kind's attack text", "The switch that picks each kind's damage", "The switch that picks each kind's loot"],
                0,
                "Before an object exists, there's no override to ask, so something must choose its class. That one switch is the factory."),
            new QuizQuestion(
                "In the switch version, what does the _ arm's answer become after the change?",
                null,
                ["The usual answer of a virtual member, which only the kinds that differ override", "An abstract member", "A new class called Default", "Nothing: polymorphism needs no usual answers"],
                0,
                "A virtual member with a body gives most kinds the shared answer, and the special ones override it."),
            new QuizQuestion(
                "A new class forgets to override one of the base class's abstract members. What happens?",
                null,
                ["Error CS0534 names the missing member", "The class quietly uses 0 or an empty string", "It crashes when the member is used", "Warning CS0114"],
                0,
                "The compiler checks every class you can make, which is how polymorphism stops a kind being half finished."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.6.c1", "Why replace a switch on kinds with polymorphism?", "So a new kind is one new class, the compiler catches anything it forgets, and everything about one kind lives in one place."),
            new RecapCard("2.9.6.c2", "What are the steps of the change?", "An abstract base class with a member for each switch, a derived class for each kind, each arm's answer moved into an override, then each switch replaced by the member."),
            new RecapCard("2.9.6.c3", "What is a factory?", "A method whose job is making objects, choosing the class from data such as a typed word. Its switch is the one place a new kind is added."),
            new RecapCard("2.9.6.c4", "When is a switch on types still fine?", "In a factory, which makes the objects, and when the decision belongs to someone else, such as a guild paying bounties."),
        ],
    };

    private static LessonContent ProjectTheBattleRound() => new()
    {
        LessonId = "2.9.7",
        Concept = """
            **What you'll build:** a battle round in Emberfall's style. Every round opens with the state line: your health and potions, then each foe still standing, with its intent in plain words. You choose to strike, guard or drink a potion. Your move resolves as a verb, a number and a consequence, and then each foe takes its turn. Watch the bandit: his intent tells you when the stab is coming.

            It uses the whole unit, and no new C#: three kinds of foe in one `Monster[]`, turns, strikes and armour that each kind fills in its own way, a state line that names each foe's runtime type, your moves as classes made by a factory instead of a switch that does each move, the bandit's pattern as an override that calls base, and a type pattern for the road warden's bounty.

            **A sample run.** The question is printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `strike`, `guard`, `Strike`, `strike` and `strike`, it prints:

            ```text
            Three shapes step onto the forest road.
            == Round 1 ==
            Ayla: 60/60 health | potions 1
              Grey the wolf, 15 health: lowers its head, ready to lunge
              Rattle the skeleton, 15 health: raises a rusted blade
              Vex the bandit, 15 health: shifts his weight, watching you
            Strike, guard or potion?
            You strike Grey - 15 damage - it falls.
            Rattle slashes you - 5 damage.
            Vex feints, testing your guard.
            == Round 2 ==
            Ayla: 55/60 health | potions 1
              Rattle the skeleton, 15 health: raises a rusted blade
              Vex the bandit, 15 health: grips his knife, ready to stab
            Strike, guard or potion?
            You raise your guard. Blows land at half strength this round.
            Rattle slashes you - 2 damage.
            Vex stabs you - 4 damage.
            == Round 3 ==
            Ayla: 49/60 health | potions 1
              Rattle the skeleton, 15 health: raises a rusted blade
              Vex the bandit, 15 health: shifts his weight, watching you
            Strike, guard or potion?
            You strike Rattle - 12 damage - 3 health left.
            Rattle slashes you - 5 damage.
            Vex feints, testing your guard.
            == Round 4 ==
            Ayla: 44/60 health | potions 1
              Rattle the skeleton, 3 health: raises a rusted blade
              Vex the bandit, 15 health: grips his knife, ready to stab
            Strike, guard or potion?
            You strike Rattle - 12 damage - it falls.
            Vex stabs you - 8 damage.
            == Round 5 ==
            Ayla: 36/60 health | potions 1
              Vex the bandit, 15 health: shifts his weight, watching you
            Strike, guard or potion?
            You strike Vex - 15 damage - it falls.
            The road is clear after 5 rounds.
              Grey leaves a pelt.
              Rattle leaves a handful of bone dust.
              Vex leaves a few coins.
            The road warden pays 15 gold in bounties.
            ```

            **The families:**

            ```text
            Monster: a name, health, damage, armour, a verb, an intent and loot
              Wolf: 15 health, hits for 6, leaves a pelt
              Skeleton: 15 health, hits for 5, armour 3, leaves bone dust
              Bandit: 15 health, hits for 8, has a bounty, feints every other turn
            Move: what you do in a round
              StrikeMove: hit the first foe still standing for 15
              GuardMove: blows land at half strength this round
              PotionMove: heal 20, up to your most health
            ```

            **The plan:**

            1. The foes: an abstract Monster, three kinds, one array.
            2. The enemies' turn: a hero, and each foe's attack.
            3. Armour and your strike.
            4. The state line.
            5. Your moves as classes, made by a factory.
            6. The bandit's pattern.
            7. The round loop, with the player's choices.
            8. The ending: what the foes leave, and the warden's bounty.

            Steps 1 to 6 test the classes with a few calls written at the top of the program. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Start with the nouns and verbs.** Read the brief and underline the things: foes, a hero, moves. Those become classes. Then the actions: attack, strike, guard, drink. Those become methods. Ask of each one who knows how to do it. A wolf knows how it bites, so its verb belongs in Wolf. The hero knows what guarding does to a blow, so that belongs in Hero.

            **Draw the families.** Wherever several kinds do the same job in different ways, there's a base class with abstract or virtual members: every foe takes a turn, every move is performed. Use abstract when each kind must answer, and virtual when most kinds share an answer that a few change, like Armour and TakeTurn.

            **Keep the top of the program short.** In the finished game, the loop at the top never asks what kind of foe or move it has. It calls ShowState, Perform and EnemyTurns, and each object does the rest. That's how a new foe, or a new move, can be added later without touching the loop.

            **Test before the player arrives.** Steps 1 to 6 use fixed calls, so you can work each line out by hand before you run it. Guarding halves Rattle's 5 to 2, because integer division drops the half. If the program disagrees with your sum, one of you is wrong, and finding out which is how bugs get caught.

            **Then test the design.** Once it works, imagine adding a troll, or a dodge move. If that means one new class and one line in the factory, polymorphism is doing its job. If it means editing the loop, something that belongs to the objects has leaked into it.
            """,
        Examples =
        [
            new WorkedExample(
                "Rounds against practice dummies",
                """
                Dummy[] yard = [new StrawDummy(), new IronDummy()];
                int round = 0;

                while (Standing(yard) > 0)
                {
                    round++;
                    foreach (Dummy dummy in yard)
                    {
                        if (dummy.Health > 0)
                        {
                            int taken = dummy.TakeHit(10);
                            Console.WriteLine($"Round {round}: the {dummy.Name} takes {taken} - {dummy.Health} left.");
                            break;
                        }
                    }
                }

                Console.WriteLine($"The yard is clear after {round} rounds.");

                int Standing(Dummy[] dummies)
                {
                    int standing = 0;
                    foreach (Dummy dummy in dummies)
                    {
                        if (dummy.Health > 0)
                        {
                            standing++;
                        }
                    }

                    return standing;
                }

                abstract class Dummy(int health)
                {
                    public int Health { get; private set; } = health;
                    public abstract string Name { get; }
                    public virtual int Armour => 0;

                    public int TakeHit(int amount)
                    {
                        int taken = Math.Max(amount - Armour, 0);
                        Health = Math.Max(Health - taken, 0);
                        return taken;
                    }
                }

                sealed class StrawDummy : Dummy
                {
                    public StrawDummy() : base(20)
                    {
                    }

                    public override string Name => "straw dummy";
                }

                sealed class IronDummy : Dummy
                {
                    public IronDummy() : base(12)
                    {
                    }

                    public override string Name => "iron dummy";
                    public override int Armour => 4;
                }
                """,
                """
                This prints:

                ```text
                Round 1: the straw dummy takes 10 - 10 left.
                Round 2: the straw dummy takes 10 - 0 left.
                Round 3: the iron dummy takes 6 - 6 left.
                Round 4: the iron dummy takes 6 - 0 left.
                The yard is clear after 4 rounds.
                ```

                It's the shape of the round loop, without a player or foes that hit back. The while loop runs rounds until nothing is standing. Inside, the foreach finds the first dummy with health left, hits it, and breaks out, so each round strikes exactly one. The iron dummy's armour turns 10 into 6.

                **Try this:** add a third dummy class, a training golem with 30 health and an Armour of 5, and put one at the end of the yard. Count the rounds by hand first.
                """),
            new WorkedExample(
                "Orders for a companion",
                """
                string[] orders = ["focus", "hold", "unleash", "protect"];

                foreach (string word in orders)
                {
                    Order? order = ReadOrder(word);
                    if (order is null)
                    {
                        Console.WriteLine($"Wren doesn't know the order \"{word}\".");
                        continue;
                    }

                    order.Carry("Wren");
                }

                Order? ReadOrder(string word) => word switch
                {
                    "focus" => new Focus(),
                    "hold" => new Hold(),
                    "protect" => new Protect(),
                    _ => null,
                };

                abstract class Order
                {
                    public abstract void Carry(string companion);
                }

                sealed class Focus : Order
                {
                    public override void Carry(string companion)
                    {
                        Console.WriteLine($"{companion} fixes her eyes on your target.");
                    }
                }

                sealed class Hold : Order
                {
                    public override void Carry(string companion)
                    {
                        Console.WriteLine($"{companion} stays where she is, bow drawn.");
                    }
                }

                sealed class Protect : Order
                {
                    public override void Carry(string companion)
                    {
                        Console.WriteLine($"{companion} steps in front of you.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Wren fixes her eyes on your target.
                Wren stays where she is, bow drawn.
                Wren doesn't know the order "unleash".
                Wren steps in front of you.
                ```

                Companions in Emberfall take orders between rounds. Each order is a class with its own Carry, and ReadOrder is the factory that turns a word into one, or null. The loop never asks which order it has: it checks for null and calls Carry. Your moves in the project work the same way.

                **Try this:** write an Unleash order that prints `Wren looses arrow after arrow.`, and add its arm to the factory. Nothing else changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Hero(60);
                Monster vex = new Bandit("Vex");

                for (int turn = 1; turn <= 3; turn++)
                {
                    vex.TakeTurn(ayla);
                }

                class Hero(int health)
                {
                    public int Health { get; private set; } = health;

                    public int TakeHit(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        return amount;
                    }
                }

                abstract class Monster(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;

                    public virtual void TakeTurn(Hero hero)
                    {
                        int taken = hero.TakeHit(Damage);
                        Console.WriteLine($"{Name} stabs you - {taken} damage.");
                    }
                }

                sealed class Bandit(string name) : Monster(name, 8)
                {
                    private bool _feinted;

                    public override void TakeTurn(Hero hero)
                    {
                        if (_feinted)
                        {
                            base.TakeTurn(hero);
                        }
                        else
                        {
                            Console.WriteLine($"{Name} feints.");
                        }

                        _feinted = !_feinted;
                    }
                }
                """,
                "What does Vex do on his three turns?",
                ["Feints, stabs, then feints", "Stabs, feints, then stabs", "Stabs three times, because vex is declared as a Monster", "Feints three times"],
                0,
                "_feinted starts as false, so his first turn is a feint, and each turn flips it. The override runs even through a Monster variable, because the runtime type is Bandit."),
            new PredictQuestion(
                """
                Move? move = ReadMove("Strike");
                Console.WriteLine(move is null);

                Move? ReadMove(string word) => word switch
                {
                    "strike" => new StrikeMove(),
                    "guard" => new GuardMove(),
                    _ => null,
                };

                abstract class Move
                {
                }

                sealed class StrikeMove : Move
                {
                }

                sealed class GuardMove : Move
                {
                }
                """,
                "What does this print?",
                ["True", "False", "Nothing: it doesn't compile", "StrikeMove"],
                0,
                "Switch arms match exactly, and Strike with a capital S isn't strike. That's why the round loop puts the player's word in lower case before it asks the factory."),
            new PredictQuestion(
                """
                bool guarding = true;
                int damage = 5;
                int taken = guarding ? damage / 2 : damage;
                Console.WriteLine(taken);
                """,
                "What does this print?",
                ["2", "2.5", "3", "5"],
                0,
                "5 / 2 is integer division, so the half is dropped: guarding turns Rattle's 5 into 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the foes",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The battle round`. Write `abstract class Monster(string name, int health, int damage)` with read-only `Name` and `Damage`, a `Health` with a private set, and an abstract read-only property `Intent`, a string: what the foe looks ready to do. Override ToString to give the name, ` the `, the runtime type's name in lower case, a comma and the health, as below.

                    Derive three sealed kinds, each passing its numbers up: `Wolf(string name)` with 15 health and 6 damage, `Skeleton(string name)` with 15 and 5, and `Bandit(string name, int bounty)` with 15 and 8, which also has a read-only `Bounty`. Their intents are below. Put Grey the wolf, Rattle the skeleton and Vex the bandit, with a bounty of 15, into a `Monster[]`, and print each one with its intent:

                    ```text
                    Grey the wolf, 15 health: lowers its head, ready to lunge
                    Rattle the skeleton, 15 health: raises a rusted blade
                    Vex the bandit, 15 health: shifts his weight, watching you
                    ```
                    """,
                ExpectedOutput = "Grey the wolf, 15 health: lowers its head, ready to lunge\nRattle the skeleton, 15 health: raises a rusted blade\nVex the bandit, 15 health: shifts his weight, watching you",
                MustContain = ["// The battle round", "abstract class Monster", "Monster[]", "public abstract string Intent", "GetType().Name"],
                MustNotContain = ["Grey the wolf"],
                Hint = "ToString can call GetType().Name.ToLower() for wolf, skeleton and bandit. Each kind passes its numbers up: : Monster(name, 15, 6).",
                Solution = """
                    // The battle round
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine($"{foe}: {foe.Intent}");
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public abstract string Intent { get; }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the enemies' turn",
                Prompt = """
                    Now the foes fight back. Write `class Hero(string name, int maxHealth, int potions)` with read-only `Name` and `MaxHealth`, and a `Health` and `Potions` with private sets. Health starts at maxHealth. `TakeHit(int amount)` lowers Health, never below 0, and returns how much it took: all of it, for now. Its ToString gives the line below.

                    Give Monster an abstract read-only `Verb`, and a virtual method `TakeTurn(Hero hero)` that hits the hero for the monster's damage and prints what happened. It's virtual because one kind changes it in step 6. The verbs are `bites`, `slashes` and `stabs`. Swap the loop at the top for one that prints Ayla (60 health, 1 potion), gives each foe a turn, and prints her again:

                    ```text
                    Ayla: 60/60 health | potions 1
                    Grey bites you - 6 damage.
                    Rattle slashes you - 5 damage.
                    Vex stabs you - 8 damage.
                    Ayla: 41/60 health | potions 1
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine($"{foe}: {foe.Intent}");
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public abstract string Intent { get; }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
                ExpectedOutput = "Ayla: 60/60 health | potions 1\nGrey bites you - 6 damage.\nRattle slashes you - 5 damage.\nVex stabs you - 8 damage.\nAyla: 41/60 health | potions 1",
                MustContain = ["class Hero", "public virtual void TakeTurn(Hero hero)", "public abstract string Verb"],
                MustNotContain = ["41/60", "bites you"],
                Hint = "TakeTurn lives in Monster: int taken = hero.TakeHit(Damage);, then one WriteLine using Name, Verb and taken. Console.WriteLine(ayla) uses Hero's ToString.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    Console.WriteLine(ayla);
                    foreach (Monster foe in foes)
                    {
                        foe.TakeTurn(ayla);
                    }

                    Console.WriteLine(ayla);

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: armour and your strike",
                Prompt = """
                    Your turn to hit back. Give Monster a virtual `Armour` of 0, which Skeleton overrides with 3; a method `TakeHit(int amount)` that takes the amount minus the armour, never below 0, lowers Health, never below 0, and returns what it took; and a computed `Condition`, which is `it falls` at 0 health, and otherwise the health left, as below. Give Hero a `Damage` of 15. Swap the test at the top for a loop that strikes each foe once with Ayla's damage:

                    ```text
                    You strike Grey - 15 damage - it falls.
                    You strike Rattle - 12 damage - 3 health left.
                    You strike Vex - 15 damage - it falls.
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    Console.WriteLine(ayla);
                    foreach (Monster foe in foes)
                    {
                        foe.TakeTurn(ayla);
                    }

                    Console.WriteLine(ayla);

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
                ExpectedOutput = "You strike Grey - 15 damage - it falls.\nYou strike Rattle - 12 damage - 3 health left.\nYou strike Vex - 15 damage - it falls.",
                MustContain = ["public virtual int Armour", "public override int Armour", "public int TakeHit(int amount)"],
                MustNotContain = ["12 damage", "3 health left"],
                Hint = "TakeHit uses Armour, so the skeleton's override softens each blow: 15 - 3 is 12. Condition can be one line with ?:.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    foreach (Monster foe in foes)
                    {
                        int taken = foe.TakeHit(ayla.Damage);
                        Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the state line",
                Prompt = """
                    Every round starts with the state line: the hero, then each foe still standing, with its intent. Write `static class Battle` with `ShowState(Hero hero, Monster[] foes)`, which prints the hero, then each foe still standing, indented by two spaces, and `Standing(Monster[] foes)`, which returns how many foes have health left. Test them: show the state, strike Grey once with Ayla's damage, show the state again, then print how many are standing:

                    ```text
                    Ayla: 60/60 health | potions 1
                      Grey the wolf, 15 health: lowers its head, ready to lunge
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Ayla: 60/60 health | potions 1
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Foes standing: 2
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    foreach (Monster foe in foes)
                    {
                        int taken = foe.TakeHit(ayla.Damage);
                        Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
                ExpectedOutput = "Ayla: 60/60 health | potions 1\n  Grey the wolf, 15 health: lowers its head, ready to lunge\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nAyla: 60/60 health | potions 1\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nFoes standing: 2",
                MustContain = ["static class Battle", "public static void ShowState(Hero hero, Monster[] foes)", "public static int Standing(Monster[] foes)"],
                MustNotContain = ["Foes standing: 2"],
                Hint = "Standing counts with a loop, like the counts in lesson 1.8.6. ShowState prints the hero with Console.WriteLine(hero), then a line for each foe whose Health is above 0.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    Battle.ShowState(ayla, foes);
                    foes[0].TakeHit(ayla.Damage);
                    Battle.ShowState(ayla, foes);
                    Console.WriteLine($"Foes standing: {Battle.Standing(foes)}");

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: your moves, made by a factory",
                Prompt = """
                    Now the player's moves, as classes instead of a switch that does each one. Write `abstract class Move` with an abstract method `Perform(Hero hero, Monster[] foes)`, and three sealed moves. `StrikeMove` hits the first foe still standing, and prints the line from step 3. `GuardMove` raises the hero's guard, and says so. `PotionMove` drinks a potion, or says the bag is empty.

                    Give Hero a private `_guarding` field, a `RaiseGuard` method, an `EndRound` method that lowers the guard again, and `DrinkPotion`, which returns false when there are no potions, and otherwise uses one and heals 20, never above MaxHealth. While Ayla is guarding, TakeHit takes only half, with integer division. Give Battle a factory, `ReadMove(string word)`, that makes a move for `strike`, `guard` or `potion`, and gives null for anything else.

                    Test it with the words `strike`, `guard`, `potion`, `potion` and `dance`: perform each, or print `You hesitate, and the moment passes.` for null; then let Rattle take a turn, and end the round. Finally, print Ayla:

                    ```text
                    You strike Grey - 15 damage - it falls.
                    Rattle slashes you - 5 damage.
                    You raise your guard. Blows land at half strength this round.
                    Rattle slashes you - 2 damage.
                    You drink a potion - 60 health.
                    Rattle slashes you - 5 damage.
                    You reach for a potion, but your bag is empty.
                    Rattle slashes you - 5 damage.
                    You hesitate, and the moment passes.
                    Rattle slashes you - 5 damage.
                    Ayla: 45/60 health | potions 0
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];

                    Battle.ShowState(ayla, foes);
                    foes[0].TakeHit(ayla.Damage);
                    Battle.ShowState(ayla, foes);
                    Console.WriteLine($"Foes standing: {Battle.Standing(foes)}");

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
                ExpectedOutput = "You strike Grey - 15 damage - it falls.\nRattle slashes you - 5 damage.\nYou raise your guard. Blows land at half strength this round.\nRattle slashes you - 2 damage.\nYou drink a potion - 60 health.\nRattle slashes you - 5 damage.\nYou reach for a potion, but your bag is empty.\nRattle slashes you - 5 damage.\nYou hesitate, and the moment passes.\nRattle slashes you - 5 damage.\nAyla: 45/60 health | potions 0",
                MustContain = ["abstract class Move", "public abstract void Perform(Hero hero, Monster[] foes)", "public static Move? ReadMove(string word)", "_ => null"],
                MustNotContain = ["45/60"],
                Hint = "StrikeMove loops over the foes and returns as soon as it has hit one. ReadMove is a switch expression whose return type is Move?, with _ => null last.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];
                    string[] words = ["strike", "guard", "potion", "potion", "dance"];

                    foreach (string word in words)
                    {
                        Move? move = Battle.ReadMove(word);
                        if (move is null)
                        {
                            Console.WriteLine("You hesitate, and the moment passes.");
                        }
                        else
                        {
                            move.Perform(ayla, foes);
                        }

                        foes[1].TakeTurn(ayla);
                        ayla.EndRound();
                    }

                    Console.WriteLine(ayla);

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the bandit's pattern",
                Prompt = """
                    The bandit has a pattern: he feints on his first turn, stabs on the next, and so on. His intent gives it away. Give Bandit a private `_feinted` field. His Intent is `grips his knife, ready to stab` after a feint, and `shifts his weight, watching you` otherwise. Override TakeTurn: after a feint, it calls base.TakeTurn, so he stabs the usual way; otherwise, it prints the feint. Either way, it flips `_feinted`.

                    Test him through a `Monster` variable, which shows the override runs whatever the declared type: for three turns, print his name and intent, then give him a turn. Then print Ayla:

                    ```text
                    Vex shifts his weight, watching you.
                    Vex feints, testing your guard.
                    Vex grips his knife, ready to stab.
                    Vex stabs you - 8 damage.
                    Vex shifts his weight, watching you.
                    Vex feints, testing your guard.
                    Ayla: 52/60 health | potions 1
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];
                    string[] words = ["strike", "guard", "potion", "potion", "dance"];

                    foreach (string word in words)
                    {
                        Move? move = Battle.ReadMove(word);
                        if (move is null)
                        {
                            Console.WriteLine("You hesitate, and the moment passes.");
                        }
                        else
                        {
                            move.Perform(ayla, foes);
                        }

                        foes[1].TakeTurn(ayla);
                        ayla.EndRound();
                    }

                    Console.WriteLine(ayla);

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => "shifts his weight, watching you";
                    }
                    """,
                ExpectedOutput = "Vex shifts his weight, watching you.\nVex feints, testing your guard.\nVex grips his knife, ready to stab.\nVex stabs you - 8 damage.\nVex shifts his weight, watching you.\nVex feints, testing your guard.\nAyla: 52/60 health | potions 1",
                MustContain = ["public override void TakeTurn(Hero hero)", "base.TakeTurn(hero)", "Monster vex = new Bandit("],
                MustNotContain = ["52/60"],
                Hint = "Monster vex = new Bandit(\"Vex\", 15); is an upcast, and vex.TakeTurn(ayla) still runs Bandit's override. _feinted = !_feinted; flips it.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster vex = new Bandit("Vex", 15);

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"{vex.Name} {vex.Intent}.");
                        vex.TakeTurn(ayla);
                    }

                    Console.WriteLine(ayla);

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        private bool _feinted;

                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => _feinted ? "grips his knife, ready to stab" : "shifts his weight, watching you";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the round loop",
                Prompt = """
                    Swap the tests for the fight itself. Print the opening line, then run rounds while Ayla has health and a foe is standing. Each round prints its number, shows the state, asks `Strike, guard or potion?`, reads the player's word (trimmed and in lower case, or guard if there's nothing to read), and performs the move, or hesitates. Then each foe still standing takes a turn, as long as Ayla is up, through a new `Battle.EnemyTurns(Hero hero, Monster[] foes)`, and the round ends. After the loop, say how many rounds it took. If the player types `strike`, `guard`, `Strike`, `strike` and `strike`, it prints:

                    ```text
                    Three shapes step onto the forest road.
                    == Round 1 ==
                    Ayla: 60/60 health | potions 1
                      Grey the wolf, 15 health: lowers its head, ready to lunge
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Grey - 15 damage - it falls.
                    Rattle slashes you - 5 damage.
                    Vex feints, testing your guard.
                    == Round 2 ==
                    Ayla: 55/60 health | potions 1
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: grips his knife, ready to stab
                    Strike, guard or potion?
                    You raise your guard. Blows land at half strength this round.
                    Rattle slashes you - 2 damage.
                    Vex stabs you - 4 damage.
                    == Round 3 ==
                    Ayla: 49/60 health | potions 1
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Rattle - 12 damage - 3 health left.
                    Rattle slashes you - 5 damage.
                    Vex feints, testing your guard.
                    == Round 4 ==
                    Ayla: 44/60 health | potions 1
                      Rattle the skeleton, 3 health: raises a rusted blade
                      Vex the bandit, 15 health: grips his knife, ready to stab
                    Strike, guard or potion?
                    You strike Rattle - 12 damage - it falls.
                    Vex stabs you - 8 damage.
                    == Round 5 ==
                    Ayla: 36/60 health | potions 1
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Vex - 15 damage - it falls.
                    The fight is over after 5 rounds.
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster vex = new Bandit("Vex", 15);

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"{vex.Name} {vex.Intent}.");
                        vex.TakeTurn(ayla);
                    }

                    Console.WriteLine(ayla);

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        private bool _feinted;

                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => _feinted ? "grips his knife, ready to stab" : "shifts his weight, watching you";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
                ExpectedOutput = "Three shapes step onto the forest road.\n== Round 1 ==\nAyla: 60/60 health | potions 1\n  Grey the wolf, 15 health: lowers its head, ready to lunge\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Grey - 15 damage - it falls.\nRattle slashes you - 5 damage.\nVex feints, testing your guard.\n== Round 2 ==\nAyla: 55/60 health | potions 1\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: grips his knife, ready to stab\nStrike, guard or potion?\nYou raise your guard. Blows land at half strength this round.\nRattle slashes you - 2 damage.\nVex stabs you - 4 damage.\n== Round 3 ==\nAyla: 49/60 health | potions 1\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Rattle - 12 damage - 3 health left.\nRattle slashes you - 5 damage.\nVex feints, testing your guard.\n== Round 4 ==\nAyla: 44/60 health | potions 1\n  Rattle the skeleton, 3 health: raises a rusted blade\n  Vex the bandit, 15 health: grips his knife, ready to stab\nStrike, guard or potion?\nYou strike Rattle - 12 damage - it falls.\nVex stabs you - 8 damage.\n== Round 5 ==\nAyla: 36/60 health | potions 1\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Vex - 15 damage - it falls.\nThe fight is over after 5 rounds.",
                Input = ["strike", "guard", "Strike", "strike", "strike"],
                MustContain = ["while (", "Console.ReadLine()", "Battle.EnemyTurns(ayla, foes)"],
                MustNotContain = ["after 5 rounds"],
                Hint = "while (ayla.Health > 0 && Battle.Standing(foes) > 0) keeps the fight going. EnemyTurns checks both the foe's health and Ayla's before each turn.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];
                    Console.WriteLine("Three shapes step onto the forest road.");

                    int round = 0;
                    while (ayla.Health > 0 && Battle.Standing(foes) > 0)
                    {
                        round++;
                        Console.WriteLine($"== Round {round} ==");
                        Battle.ShowState(ayla, foes);
                        Console.WriteLine("Strike, guard or potion?");
                        string word = (Console.ReadLine() ?? "guard").Trim().ToLower();
                        Move? move = Battle.ReadMove(word);
                        if (move is null)
                        {
                            Console.WriteLine("You hesitate, and the moment passes.");
                        }
                        else
                        {
                            move.Perform(ayla, foes);
                        }

                        Battle.EnemyTurns(ayla, foes);
                        ayla.EndRound();
                    }

                    Console.WriteLine($"The fight is over after {round} rounds.");

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };

                        public static void EnemyTurns(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0 && hero.Health > 0)
                                {
                                    foe.TakeTurn(hero);
                                }
                            }
                        }
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        private bool _feinted;

                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => _feinted ? "grips his knife, ready to stab" : "shifts his weight, watching you";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the ending",
                Prompt = """
                    Finish with the ending. Give Monster an abstract `Loot`: a wolf leaves `a pelt`, a skeleton `a handful of bone dust`, and a bandit `a few coins`. Write `Battle.ShowEnding(Hero hero, Monster[] foes, int rounds)`, and call it in place of the last line. If Ayla has fallen, it prints `You fall after`, the rounds and ` rounds. A farmer finds you at dawn.`. Otherwise it says the road is clear, lists what each foe leaves, and adds up the bounties the road warden pays. Paying bounties is the warden's rule, not the monster's, so pick out the bandits with a type pattern. With the same words as step 7, it prints:

                    ```text
                    Three shapes step onto the forest road.
                    == Round 1 ==
                    Ayla: 60/60 health | potions 1
                      Grey the wolf, 15 health: lowers its head, ready to lunge
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Grey - 15 damage - it falls.
                    Rattle slashes you - 5 damage.
                    Vex feints, testing your guard.
                    == Round 2 ==
                    Ayla: 55/60 health | potions 1
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: grips his knife, ready to stab
                    Strike, guard or potion?
                    You raise your guard. Blows land at half strength this round.
                    Rattle slashes you - 2 damage.
                    Vex stabs you - 4 damage.
                    == Round 3 ==
                    Ayla: 49/60 health | potions 1
                      Rattle the skeleton, 15 health: raises a rusted blade
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Rattle - 12 damage - 3 health left.
                    Rattle slashes you - 5 damage.
                    Vex feints, testing your guard.
                    == Round 4 ==
                    Ayla: 44/60 health | potions 1
                      Rattle the skeleton, 3 health: raises a rusted blade
                      Vex the bandit, 15 health: grips his knife, ready to stab
                    Strike, guard or potion?
                    You strike Rattle - 12 damage - it falls.
                    Vex stabs you - 8 damage.
                    == Round 5 ==
                    Ayla: 36/60 health | potions 1
                      Vex the bandit, 15 health: shifts his weight, watching you
                    Strike, guard or potion?
                    You strike Vex - 15 damage - it falls.
                    The road is clear after 5 rounds.
                      Grey leaves a pelt.
                      Rattle leaves a handful of bone dust.
                      Vex leaves a few coins.
                    The road warden pays 15 gold in bounties.
                    ```
                    """,
                StarterCode = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];
                    Console.WriteLine("Three shapes step onto the forest road.");

                    int round = 0;
                    while (ayla.Health > 0 && Battle.Standing(foes) > 0)
                    {
                        round++;
                        Console.WriteLine($"== Round {round} ==");
                        Battle.ShowState(ayla, foes);
                        Console.WriteLine("Strike, guard or potion?");
                        string word = (Console.ReadLine() ?? "guard").Trim().ToLower();
                        Move? move = Battle.ReadMove(word);
                        if (move is null)
                        {
                            Console.WriteLine("You hesitate, and the moment passes.");
                        }
                        else
                        {
                            move.Perform(ayla, foes);
                        }

                        Battle.EnemyTurns(ayla, foes);
                        ayla.EndRound();
                    }

                    Console.WriteLine($"The fight is over after {round} rounds.");

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };

                        public static void EnemyTurns(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0 && hero.Health > 0)
                                {
                                    foe.TakeTurn(hero);
                                }
                            }
                        }
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        private bool _feinted;

                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => _feinted ? "grips his knife, ready to stab" : "shifts his weight, watching you";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
                ExpectedOutput = "Three shapes step onto the forest road.\n== Round 1 ==\nAyla: 60/60 health | potions 1\n  Grey the wolf, 15 health: lowers its head, ready to lunge\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Grey - 15 damage - it falls.\nRattle slashes you - 5 damage.\nVex feints, testing your guard.\n== Round 2 ==\nAyla: 55/60 health | potions 1\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: grips his knife, ready to stab\nStrike, guard or potion?\nYou raise your guard. Blows land at half strength this round.\nRattle slashes you - 2 damage.\nVex stabs you - 4 damage.\n== Round 3 ==\nAyla: 49/60 health | potions 1\n  Rattle the skeleton, 15 health: raises a rusted blade\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Rattle - 12 damage - 3 health left.\nRattle slashes you - 5 damage.\nVex feints, testing your guard.\n== Round 4 ==\nAyla: 44/60 health | potions 1\n  Rattle the skeleton, 3 health: raises a rusted blade\n  Vex the bandit, 15 health: grips his knife, ready to stab\nStrike, guard or potion?\nYou strike Rattle - 12 damage - it falls.\nVex stabs you - 8 damage.\n== Round 5 ==\nAyla: 36/60 health | potions 1\n  Vex the bandit, 15 health: shifts his weight, watching you\nStrike, guard or potion?\nYou strike Vex - 15 damage - it falls.\nThe road is clear after 5 rounds.\n  Grey leaves a pelt.\n  Rattle leaves a handful of bone dust.\n  Vex leaves a few coins.\nThe road warden pays 15 gold in bounties.",
                Input = ["strike", "guard", "Strike", "strike", "strike"],
                MustContain = ["public abstract string Loot", "is Bandit bandit", "public static void ShowEnding(Hero hero, Monster[] foes, int rounds)"],
                MustNotContain = ["15 gold in bounties", "after 5 rounds"],
                Hint = "ShowEnding returns early when Ayla has fallen. In the loop, if (foe is Bandit bandit) adds bandit.Bounty to the total.",
                Solution = """
                    // The battle round
                    var ayla = new Hero("Ayla", 60, 1);
                    Monster[] foes = [new Wolf("Grey"), new Skeleton("Rattle"), new Bandit("Vex", 15)];
                    Console.WriteLine("Three shapes step onto the forest road.");

                    int round = 0;
                    while (ayla.Health > 0 && Battle.Standing(foes) > 0)
                    {
                        round++;
                        Console.WriteLine($"== Round {round} ==");
                        Battle.ShowState(ayla, foes);
                        Console.WriteLine("Strike, guard or potion?");
                        string word = (Console.ReadLine() ?? "guard").Trim().ToLower();
                        Move? move = Battle.ReadMove(word);
                        if (move is null)
                        {
                            Console.WriteLine("You hesitate, and the moment passes.");
                        }
                        else
                        {
                            move.Perform(ayla, foes);
                        }

                        Battle.EnemyTurns(ayla, foes);
                        ayla.EndRound();
                    }

                    Battle.ShowEnding(ayla, foes, round);

                    static class Battle
                    {
                        public static int Standing(Monster[] foes)
                        {
                            int standing = 0;
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    standing++;
                                }
                            }

                            return standing;
                        }

                        public static void ShowState(Hero hero, Monster[] foes)
                        {
                            Console.WriteLine(hero);
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    Console.WriteLine($"  {foe}: {foe.Intent}");
                                }
                            }
                        }

                        public static Move? ReadMove(string word) => word switch
                        {
                            "strike" => new StrikeMove(),
                            "guard" => new GuardMove(),
                            "potion" => new PotionMove(),
                            _ => null,
                        };

                        public static void EnemyTurns(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0 && hero.Health > 0)
                                {
                                    foe.TakeTurn(hero);
                                }
                            }
                        }

                        public static void ShowEnding(Hero hero, Monster[] foes, int rounds)
                        {
                            if (hero.Health == 0)
                            {
                                Console.WriteLine($"You fall after {rounds} rounds. A farmer finds you at dawn.");
                                return;
                            }

                            Console.WriteLine($"The road is clear after {rounds} rounds.");
                            int bounty = 0;
                            foreach (Monster foe in foes)
                            {
                                Console.WriteLine($"  {foe.Name} leaves {foe.Loot}.");
                                if (foe is Bandit bandit)
                                {
                                    bounty += bandit.Bounty;
                                }
                            }

                            Console.WriteLine($"The road warden pays {bounty} gold in bounties.");
                        }
                    }

                    class Hero(string name, int maxHealth, int potions)
                    {
                        private bool _guarding;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public int Potions { get; private set; } = potions;
                        public int Damage => 15;

                        public int TakeHit(int amount)
                        {
                            int taken = _guarding ? amount / 2 : amount;
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public void RaiseGuard()
                        {
                            _guarding = true;
                        }

                        public void EndRound()
                        {
                            _guarding = false;
                        }

                        public bool DrinkPotion()
                        {
                            if (Potions == 0)
                            {
                                return false;
                            }

                            Potions--;
                            Health = Math.Min(Health + 20, MaxHealth);
                            return true;
                        }

                        public override string ToString() => $"{Name}: {Health}/{MaxHealth} health | potions {Potions}";
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }

                    sealed class GuardMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            hero.RaiseGuard();
                            Console.WriteLine("You raise your guard. Blows land at half strength this round.");
                        }
                    }

                    sealed class PotionMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            if (hero.DrinkPotion())
                            {
                                Console.WriteLine($"You drink a potion - {hero.Health} health.");
                            }
                            else
                            {
                                Console.WriteLine("You reach for a potion, but your bag is empty.");
                            }
                        }
                    }

                    abstract class Monster(string name, int health, int damage)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Damage { get; } = damage;
                        public virtual int Armour => 0;
                        public abstract string Verb { get; }
                        public abstract string Intent { get; }
                        public abstract string Loot { get; }
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            int taken = Math.Max(amount - Armour, 0);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }

                        public override string ToString() => $"{Name} the {GetType().Name.ToLower()}, {Health} health";
                    }

                    sealed class Wolf(string name) : Monster(name, 15, 6)
                    {
                        public override string Verb => "bites";
                        public override string Intent => "lowers its head, ready to lunge";
                        public override string Loot => "a pelt";
                    }

                    sealed class Skeleton(string name) : Monster(name, 15, 5)
                    {
                        public override int Armour => 3;
                        public override string Verb => "slashes";
                        public override string Intent => "raises a rusted blade";
                        public override string Loot => "a handful of bone dust";
                    }

                    sealed class Bandit(string name, int bounty) : Monster(name, 15, 8)
                    {
                        private bool _feinted;

                        public int Bounty { get; } = bounty;
                        public override string Verb => "stabs";
                        public override string Intent => _feinted ? "grips his knife, ready to stab" : "shifts his weight, watching you";
                        public override string Loot => "a few coins";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.7.d1",
                Prompt = """
                    Vex should feint, then stab, then feint, but he stabs every turn, and Sharpen shows warning CS0114: 'Bandit.TakeTurn(Hero)' hides inherited member 'Monster.TakeTurn(Hero)'. Fix Bandit so the program prints:

                    ```text
                    Vex feints, testing your guard.
                    Vex stabs you - 8 damage.
                    Vex feints, testing your guard.
                    Ayla has 52 health.
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero(60);
                    Monster vex = new Bandit("Vex");

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        vex.TakeTurn(ayla);
                    }

                    Console.WriteLine($"Ayla has {ayla.Health} health.");

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }
                    }

                    abstract class Monster(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }
                    }

                    sealed class Bandit(string name) : Monster(name, 8)
                    {
                        private bool _feinted;

                        public override string Verb => "stabs";

                        public void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
                ExpectedOutput = "Vex feints, testing your guard.\nVex stabs you - 8 damage.\nVex feints, testing your guard.\nAyla has 52 health.",
                Hint = "vex is declared as a Monster, so only an override can replace Monster's TakeTurn. Which word is missing?",
                Solution = """
                    var ayla = new Hero(60);
                    Monster vex = new Bandit("Vex");

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        vex.TakeTurn(ayla);
                    }

                    Console.WriteLine($"Ayla has {ayla.Health} health.");

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }
                    }

                    abstract class Monster(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                        public abstract string Verb { get; }

                        public virtual void TakeTurn(Hero hero)
                        {
                            int taken = hero.TakeHit(Damage);
                            Console.WriteLine($"{Name} {Verb} you - {taken} damage.");
                        }
                    }

                    sealed class Bandit(string name) : Monster(name, 8)
                    {
                        private bool _feinted;

                        public override string Verb => "stabs";

                        public override void TakeTurn(Hero hero)
                        {
                            if (_feinted)
                            {
                                base.TakeTurn(hero);
                            }
                            else
                            {
                                Console.WriteLine($"{Name} feints, testing your guard.");
                            }

                            _feinted = !_feinted;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.7.d2",
                Prompt = """
                    A strike should hit only the first foe still standing, but each one hits every foe standing. Fix StrikeMove so the program prints:

                    ```text
                    You strike Grey - 15 damage - it falls.
                    You strike Vex - 15 damage - 5 health left.
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero();
                    Monster[] foes = [new Wolf("Grey"), new Bandit("Vex")];
                    Move strike = new StrikeMove();

                    strike.Perform(ayla, foes);
                    strike.Perform(ayla, foes);

                    class Hero
                    {
                        public int Damage => 15;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }
                    }

                    sealed class Wolf(string name) : Monster(name, 15)
                    {
                    }

                    sealed class Bandit(string name) : Monster(name, 20)
                    {
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "You strike Grey - 15 damage - it falls.\nYou strike Vex - 15 damage - 5 health left.",
                Hint = "Once the strike has landed, Perform's job is done. How do you leave a method from inside a loop?",
                Solution = """
                    var ayla = new Hero();
                    Monster[] foes = [new Wolf("Grey"), new Bandit("Vex")];
                    Move strike = new StrikeMove();

                    strike.Perform(ayla, foes);
                    strike.Perform(ayla, foes);

                    class Hero
                    {
                        public int Damage => 15;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public string Condition => Health == 0 ? "it falls" : $"{Health} health left";

                        public int TakeHit(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            return amount;
                        }
                    }

                    sealed class Wolf(string name) : Monster(name, 15)
                    {
                    }

                    sealed class Bandit(string name) : Monster(name, 20)
                    {
                    }

                    abstract class Move
                    {
                        public abstract void Perform(Hero hero, Monster[] foes);
                    }

                    sealed class StrikeMove : Move
                    {
                        public override void Perform(Hero hero, Monster[] foes)
                        {
                            foreach (Monster foe in foes)
                            {
                                if (foe.Health > 0)
                                {
                                    int taken = foe.TakeHit(hero.Damage);
                                    Console.WriteLine($"You strike {foe.Name} - {taken} damage - {foe.Condition}.");
                                    return;
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are the player's moves classes instead of one switch that does each move?",
                null,
                ["Each move keeps its code in one place, and a new move is one class plus one arm in the factory", "Classes run faster than switches", "A switch can't compare words", "Because Hero is abstract"],
                0,
                "The round loop just calls Perform. The only switch left is the factory, which turns a word into a move."),
            new QuizQuestion(
                "Why is TakeTurn virtual in Monster, rather than abstract?",
                null,
                ["Most foes attack the usual way, and only the bandit changes it", "Abstract methods can't print", "So that Battle can call it", "Because Monster has a constructor"],
                0,
                "Virtual gives every foe the usual attack, and lets the bandit override it with his feint, calling base to stab."),
            new QuizQuestion(
                "What does the state line print for Rattle's kind, and where does it come from?",
                null,
                ["skeleton, from GetType().Name.ToLower(), which gives the runtime type", "Monster, the declared type of the array", "Rattle, from Name", "Skeleton, from a Kind property"],
                0,
                "GetType asks the object for its class, so a skeleton in a Monster[] still says skeleton."),
            new QuizQuestion(
                "Why does ShowEnding use is Bandit bandit to add up bounties?",
                null,
                ["Paying bounties is the road warden's rule, and only bandits have a Bounty", "Because Loot is abstract", "Because every monster has a bounty", "A virtual property can't be an int"],
                0,
                "A type pattern fits when only some kinds matter and the decision belongs to someone else."),
            new QuizQuestion(
                "What does the factory give for a word it doesn't know, and what happens then?",
                null,
                ["null, and the round says you hesitate", "A StrikeMove", "It stops the program", "A GuardMove"],
                0,
                "The _ arm gives null. The loop checks for it before calling Perform, so a typo costs the player a turn, not the game."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.7.c1", "How did the battle round use polymorphism?", "One Monster[] held every kind of foe, and each foe's Verb, Intent, Armour, Loot and TakeTurn were its own, reached through calls written once."),
            new RecapCard("2.9.7.c2", "Where did the bandit's feint live?", "In Bandit's override of TakeTurn, which feints, or calls base.TakeTurn to stab, every other turn."),
            new RecapCard("2.9.7.c3", "What turned the player's word into a move?", "The factory Battle.ReadMove: a switch expression giving a new StrikeMove, GuardMove or PotionMove, or null."),
        ],
    };
}
