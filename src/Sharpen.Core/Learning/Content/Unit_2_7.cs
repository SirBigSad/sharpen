namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.7, Polymorphism: one call, many behaviours, and how to work safely with the real type behind a base-class variable.</summary>
internal static class Unit_2_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatPolymorphismMeans(),
        RuntimeDispatch(),
        PolymorphicCollections(),
        IsAndAs(),
        DowncastingSafely(),
        ReplacingSwitchWithPolymorphism(),
    ];

    private static LessonContent WhatPolymorphismMeans() => new()
    {
        LessonId = "2.7.1",
        Concept = """
            **Polymorphism** means "many forms". In C#, it means one piece of code can work with many types of object, and each object responds in its own way. The call `monster.Attack()` makes a wolf bite and a drake breathe fire, without the calling code knowing which one it has.

            It's the last of the four pillars of OOP from lesson 2.1.1, and it's the reason inheritance (unit 2.6) is worth having. Combat code that talks to "a monster" keeps working when you add the hundredth kind of monster. Emberfall will have hundreds of foes, and you don't want to change the fight for every one.

            **An everyday picture.** A party leader shouts "Attack!" The warrior swings an axe, the mage hurls a firebolt and the ranger looses an arrow. The leader gave one order, and didn't need to know how each of them fights. Each of them knows their own job.

            **You already have both ingredients:**

            1. **A derived object can be used wherever its base type is expected.** A `Wolf` is a `Monster`, so a `Monster` variable, parameter or array slot can hold one. This conversion is called an **upcast**. It's implicit, and it can never fail.
            2. **Virtual and abstract members**, which derived classes **override** (lessons 2.6.4 and 2.6.6).

            Put them together, and a call through the base type runs the derived class's version.

            **Two types for every variable.** In `Monster monster = new Wolf();`:

            - The **static type** is the type the variable was declared with: `Monster`. It's all the compiler knows.
            - The **runtime type** is the type of the object the variable refers to: `Wolf`. It's only known while the program runs, and `GetType()` reports it.

            The rule that makes polymorphism work:

            - The static type decides **what you're allowed to call**.
            - The runtime type decides **which version runs**, for virtual and abstract members.

            So `monster.Attack()` runs the wolf's attack, but `monster.Howl()` doesn't compile when only `Wolf` has `Howl`, because the compiler checks against `Monster`. Lessons 2.7.4 and 2.7.5 show how to reach wolf-only members safely when you really need them.

            **Other kinds of polymorphism.** Overloading (lesson 1.13.2) is sometimes called ad hoc polymorphism, and generics (unit 2.14) parametric polymorphism. When C# programmers say "polymorphism" on its own, they almost always mean this kind: overriding, chosen while the program runs.

            **The errors to know:**

            - **CS1061**: 'Monster' does not contain a definition for 'Howl'. The member exists on the derived class, but the static type doesn't have it.
            - **CS0506**: cannot override inherited member 'Monster.Cry()' because it is not marked virtual, abstract, or override. The base class has to allow overriding.
            - **CS0534**: 'Mage' does not implement inherited abstract member 'Hero.Strike()'. Every abstract member needs an override.
            - Warning **CS0114**: 'Wolf.Cry()' hides inherited member 'Monster.Cry()'. You forgot `override`, so the method hides instead (lesson 2.6.5), and calls through a `Monster` variable never reach it.
            """,
        UnderTheHood = """
            When you write `Monster monster = new Wolf();`, `new Wolf()` builds the object on the heap and gives back a reference to it (lesson 2.1.9). Storing that reference in a `Monster` variable copies the reference and nothing else. The object isn't converted, copied or trimmed down. It's still a whole wolf, with every field a wolf has. That's why an upcast is free and can never fail.

            Every object on the heap starts with a small header, which includes a pointer to its type's information. This course calls that information the **method table**, the name the main .NET runtime uses for it. The pointer is how `GetType()` can always tell you the runtime type, whatever kind of variable you reach the object through.

            The compiler only ever sees static types. When it compiles `monster.Cry()`, it looks for `Cry` on `Monster`. If `Monster` has no `Cry`, that's CS1061, even if every object you'll ever store there has one. If `Cry` is virtual, the compiler writes a call to `Monster.Cry` and leaves the final choice to the runtime. When the call happens, the runtime follows the object's pointer to its method table and finds the version for its real type. Lesson 2.7.2 looks at that step in detail.

            So the two types have two jobs, and they never swap:

            - The compiler checks your code against the static type, before the program runs.
            - The runtime picks the override from the runtime type, while it runs.

            A method that isn't virtual skips the run-time choice altogether. The compiler already knows exactly which method it means, because there's only one.

            This is also why the compiler is strict about `override`. Writing `override` says "replace the base version for objects of my class", and the compiler checks that there's a virtual or abstract member to replace. Leaving it out makes a separate method with the same name, which only a variable of the derived type can see.
            """,
        Examples =
        [
            new WorkedExample(
                "One call, three behaviours",
                """
                Fight(new Wolf());
                Fight(new Goblin());
                Fight(new Drake());

                static void Fight(Monster monster)
                {
                    Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                }

                abstract class Monster
                {
                    public abstract string Name { get; }

                    public abstract string Attack();
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";

                    public override string Attack() => "bites for 6";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";

                    public override string Attack() => "stabs for 4";
                }

                class Drake : Monster
                {
                    public override string Name => "drake";

                    public override string Attack() => "breathes fire for 15";
                }
                """,
                """
                This prints `The wolf bites for 6.`, `The goblin stabs for 4.` and `The drake breathes fire for 15.`

                - `Fight` takes a `Monster`. It has no idea wolves, goblins or drakes exist.
                - Each call passes a different object. Passing a `Wolf` where a `Monster` is expected is an upcast, which happens automatically.
                - Inside `Fight`, `monster.Name` and `monster.Attack()` run the overrides of whichever object arrived.

                One line of code, three different behaviours. That's polymorphism.

                Try adding a `Slime` class that derives from `Monster`, with its own `Name` and `Attack`, and call `Fight(new Slime());`. `Fight` handles it without a single change.
                """),
            new WorkedExample(
                "Static type and runtime type",
                """
                Monster monster = new Wolf();
                Console.WriteLine(monster.Cry());
                Console.WriteLine(monster.GetType().Name);

                Wolf wolf = new Wolf();
                Console.WriteLine(wolf.Cry());
                Console.WriteLine(wolf.Howl());

                class Monster
                {
                    public virtual string Cry() => "The monster growls.";
                }

                class Wolf : Monster
                {
                    public override string Cry() => "The wolf snarls.";

                    public string Howl() => "Aroooo!";
                }
                """,
                """
                This prints `The wolf snarls.`, `Wolf`, `The wolf snarls.` and `Aroooo!`.

                - `monster` has the static type `Monster` and the runtime type `Wolf`. `Cry` is virtual, so the runtime type decides, and the wolf snarls.
                - `GetType()` reports the runtime type, so `.Name` is `Wolf`, even though the variable says `Monster`.
                - `wolf` is declared as `Wolf`, so the compiler lets you call `Howl` too.

                Try adding `Console.WriteLine(monster.Howl());`. You get CS1061, because the compiler only checks what `Monster` has, even though this particular object could howl.
                """),
            new WorkedExample(
                "A default most companions keep",
                """
                Rally(new Knight());
                Rally(new Bard());
                Rally(new Ranger());

                static void Rally(Companion companion)
                {
                    Console.WriteLine($"{companion.Name}: {companion.Cheer()}");
                }

                abstract class Companion
                {
                    public abstract string Name { get; }

                    public virtual string Cheer() => "Onward!";
                }

                class Knight : Companion
                {
                    public override string Name => "Knight";
                }

                class Bard : Companion
                {
                    public override string Name => "Bard";

                    public override string Cheer() => "A song for the brave!";
                }

                class Ranger : Companion
                {
                    public override string Name => "Ranger";
                }
                """,
                """
                This prints `Knight: Onward!`, `Bard: A song for the brave!` and `Ranger: Onward!`.

                - `Name` is abstract, so every companion must say who it is.
                - `Cheer` is virtual with a body, so it's a default. The knight and the ranger keep it; only the bard overrides it.

                Polymorphism doesn't mean every class must be different. It means each class is free to be, and the calling code (`Rally`) doesn't need to care which ones are.

                Try overriding `Cheer` in `Ranger` to return `"Arrows ready!"`. Only the ranger's line changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster monster = new Skeleton();
                Console.WriteLine(monster.Sound());

                class Monster
                {
                    public virtual string Sound() => "Grr";
                }

                class Skeleton : Monster
                {
                    public override string Sound() => "Rattle";
                }
                """,
                "What does this print?",
                ["Rattle", "Grr", "Grr, then Rattle", "An error, because a Monster variable can't hold a Skeleton"],
                0,
                "Sound is virtual, so the runtime type decides. The object is a Skeleton, so its override runs, even through a Monster variable."),
            new PredictQuestion(
                """
                Monster monster = new Skeleton();
                Console.WriteLine(monster.Reassemble());

                class Monster
                {
                    public virtual string Sound() => "Grr";
                }

                class Skeleton : Monster
                {
                    public string Reassemble() => "The bones click back together.";
                }
                """,
                "What happens?",
                ["Error CS1061, because Monster has no Reassemble method", "It prints The bones click back together.", "It compiles, then crashes when it runs", "Error CS0266, because the variable needs a cast"],
                0,
                "The static type decides what you may call. The compiler only knows monster is a Monster, and Monster has no Reassemble."),
            new PredictQuestion(
                """
                Monster rat = new Rat();
                Console.WriteLine(rat.Sound());

                class Monster
                {
                    public virtual string Sound() => "Grr";
                }

                class Rat : Monster
                {
                }
                """,
                "What does this print?",
                ["Grr", "Nothing", "Rat", "Error CS0534, because Rat doesn't override Sound"],
                0,
                "A virtual member with a body is a default. Rat doesn't override it, so it uses Monster's version. Only abstract members must be overridden."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it override",
                Prompt = "The wolf should snarl, but the program prints `The monster growls.` The compiler gives warning **CS0114**: 'Wolf.Cry()' hides inherited member 'Monster.Cry()'. Make the wolf's method an override, so the program prints `The wolf snarls.`",
                StarterCode = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public string Cry() => "The wolf snarls.";
                    }
                    """,
                ExpectedOutput = "The wolf snarls.",
                MustContain = ["public override string Cry()"],
                Hint = "One word is missing between public and string in Wolf.",
                Solution = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "One method for every monster",
                Prompt = "Write a method `static void Announce(Monster monster)` that prints `A {name} appears!`, using the monster's `Name`. The calls are already written, so the program should print `A wolf appears!`, `A goblin appears!` and `A drake appears!`.",
                StarterCode = """
                    Announce(new Wolf());
                    Announce(new Goblin());
                    Announce(new Drake());

                    // Write Announce here.

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }

                    class Drake : Monster
                    {
                        public override string Name => "drake";
                    }
                    """,
                ExpectedOutput = "A wolf appears!\nA goblin appears!\nA drake appears!",
                MustContain = ["Announce(Monster monster)"],
                Hint = "The parameter's type is Monster, so any kind of monster can be passed in. Use $\"A {monster.Name} appears!\".",
                Solution = """
                    Announce(new Wolf());
                    Announce(new Goblin());
                    Announce(new Drake());

                    static void Announce(Monster monster)
                    {
                        Console.WriteLine($"A {monster.Name} appears!");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }

                    class Drake : Monster
                    {
                        public override string Name => "drake";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Every hero strikes",
                Prompt = "`Hero` has an abstract `Strike` method. `Warrior` overrides it, but `Mage` and `Ranger` don't, so the compiler reports **CS0534**: 'Mage' does not implement inherited abstract member 'Hero.Strike()'. Override `Strike` in both, so the program prints `The warrior swings an axe.`, `The mage hurls a firebolt.` and `The ranger looses an arrow.`",
                StarterCode = """
                    Hero first = new Warrior();
                    Hero second = new Mage();
                    Hero third = new Ranger();
                    Console.WriteLine(first.Strike());
                    Console.WriteLine(second.Strike());
                    Console.WriteLine(third.Strike());

                    abstract class Hero
                    {
                        public abstract string Strike();
                    }

                    class Warrior : Hero
                    {
                        public override string Strike() => "The warrior swings an axe.";
                    }

                    class Mage : Hero
                    {
                    }

                    class Ranger : Hero
                    {
                    }
                    """,
                ExpectedOutput = "The warrior swings an axe.\nThe mage hurls a firebolt.\nThe ranger looses an arrow.",
                Hint = "Copy the shape of Warrior's override into Mage and Ranger, and change the text.",
                Solution = """
                    Hero first = new Warrior();
                    Hero second = new Mage();
                    Hero third = new Ranger();
                    Console.WriteLine(first.Strike());
                    Console.WriteLine(second.Strike());
                    Console.WriteLine(third.Strike());

                    abstract class Hero
                    {
                        public abstract string Strike();
                    }

                    class Warrior : Hero
                    {
                        public override string Strike() => "The warrior swings an axe.";
                    }

                    class Mage : Hero
                    {
                        public override string Strike() => "The mage hurls a firebolt.";
                    }

                    class Ranger : Hero
                    {
                        public override string Strike() => "The ranger looses an arrow.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "What is it really?",
                Prompt = "Both variables are declared as `Monster`. Print the **runtime type** of each, using `GetType().Name`, so the program prints `Bat`, then `Troll`. Don't type the names yourself.",
                StarterCode = """
                    Monster first = new Bat();
                    Monster second = new Troll();
                    // Print the runtime type of each monster.

                    class Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }

                    class Troll : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Bat\nTroll",
                MustContain = ["GetType().Name"],
                MustNotContain = ["\"Bat\"", "\"Troll\""],
                Hint = "first.GetType() gives the type of the object first refers to, not the type of the variable. Its Name is the class name.",
                Solution = """
                    Monster first = new Bat();
                    Monster second = new Troll();
                    Console.WriteLine(first.GetType().Name);
                    Console.WriteLine(second.GetType().Name);

                    class Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }

                    class Troll : Monster
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Add a monster, change nothing",
                Prompt = "`Fight` works with any `Monster`. Add a `Slime` class that derives from `Monster`, named `slime`, whose attack is `splashes for 2`. Don't change `Fight`. The program should print `The wolf bites for 6.` and `The slime splashes for 2.`",
                StarterCode = """
                    Fight(new Wolf());
                    Fight(new Slime());

                    static void Fight(Monster monster)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }

                    // Add Slime here.
                    """,
                ExpectedOutput = "The wolf bites for 6.\nThe slime splashes for 2.",
                MustContain = ["class Slime : Monster"],
                Hint = "Copy the shape of Wolf: derive from Monster, then override Name and Attack.",
                Solution = """
                    Fight(new Wolf());
                    Fight(new Slime());

                    static void Fight(Monster monster)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }

                    class Slime : Monster
                    {
                        public override string Name => "slime";

                        public override string Attack() => "splashes for 2";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three methods into one",
                Prompt = "There's one describe method per monster, and they all do the same thing. Replace them with a single `static void Describe(Monster monster)` that prints `{Name} has {Health} health.`, and call it three times. The output stays `Wolf has 40 health.`, `Bat has 12 health.` and `Troll has 90 health.`",
                StarterCode = """
                    DescribeWolf(new Wolf());
                    DescribeBat(new Bat());
                    DescribeTroll(new Troll());

                    static void DescribeWolf(Wolf wolf)
                    {
                        Console.WriteLine($"{wolf.Name} has {wolf.Health} health.");
                    }

                    static void DescribeBat(Bat bat)
                    {
                        Console.WriteLine($"{bat.Name} has {bat.Health} health.");
                    }

                    static void DescribeTroll(Troll troll)
                    {
                        Console.WriteLine($"{troll.Name} has {troll.Health} health.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Health { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";

                        public override int Health => 40;
                    }

                    class Bat : Monster
                    {
                        public override string Name => "Bat";

                        public override int Health => 12;
                    }

                    class Troll : Monster
                    {
                        public override string Name => "Troll";

                        public override int Health => 90;
                    }
                    """,
                ExpectedOutput = "Wolf has 40 health.\nBat has 12 health.\nTroll has 90 health.",
                MustContain = ["Describe(Monster monster)"],
                MustNotContain = ["DescribeWolf", "DescribeBat", "DescribeTroll"],
                Hint = "Name and Health are declared on Monster, so a Monster parameter can read them for any kind of monster.",
                Solution = """
                    Describe(new Wolf());
                    Describe(new Bat());
                    Describe(new Troll());

                    static void Describe(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} has {monster.Health} health.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Health { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";

                        public override int Health => 40;
                    }

                    class Bat : Monster
                    {
                        public override string Name => "Bat";

                        public override int Health => 12;
                    }

                    class Troll : Monster
                    {
                        public override string Name => "Troll";

                        public override int Health => 90;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The right type for the job",
                Prompt = "`Howl` belongs only to wolves, so calling it through a `Monster` variable fails with **CS1061**: 'Monster' does not contain a definition for 'Howl'. This code really does need a wolf, so declare the variable as `Wolf`. The program should print `The wolf snarls.` and `Aroooo!`.",
                StarterCode = """
                    Monster wolf = new Wolf();
                    Console.WriteLine(wolf.Cry());
                    Console.WriteLine(wolf.Howl());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";

                        public string Howl() => "Aroooo!";
                    }
                    """,
                ExpectedOutput = "The wolf snarls.\nAroooo!",
                MustContain = ["Wolf wolf = new Wolf()"],
                Hint = "Change the type at the start of the first line. Cry still works, because a Wolf has everything a Monster has.",
                Solution = """
                    Wolf wolf = new Wolf();
                    Console.WriteLine(wolf.Cry());
                    Console.WriteLine(wolf.Howl());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";

                        public string Howl() => "Aroooo!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A party that fights",
                Prompt = """
                    Finish the party.

                    - Write `static int Strike(Hero hero)`. It prints `{Name} (level {Level}) deals {damage} damage.` and returns the damage.
                    - Write `Warrior`, `Mage` and `Ranger`, each deriving from `Hero`. Each one passes its level to `Hero`'s constructor with `: base(level)`, and overrides `Name` and `Damage`.
                    - A warrior deals its level × 3. A mage deals its level × 4. A ranger deals its level × 3 + 2.

                    The program should print:

                    ```
                    Warrior (level 5) deals 15 damage.
                    Mage (level 4) deals 16 damage.
                    Ranger (level 6) deals 20 damage.
                    Party total: 51
                    ```
                    """,
                StarterCode = """
                    int total = 0;
                    total += Strike(new Warrior(5));
                    total += Strike(new Mage(4));
                    total += Strike(new Ranger(6));
                    Console.WriteLine($"Party total: {total}");

                    // Write Strike here.

                    abstract class Hero
                    {
                        protected Hero(int level)
                        {
                            Level = level;
                        }

                        public int Level { get; }

                        public abstract string Name { get; }

                        public abstract int Damage();
                    }

                    // Write Warrior, Mage and Ranger here.
                    """,
                ExpectedOutput = "Warrior (level 5) deals 15 damage.\nMage (level 4) deals 16 damage.\nRanger (level 6) deals 20 damage.\nParty total: 51",
                MustContain = ["Strike(Hero hero)", "override int Damage()"],
                MustNotContain = ["51"],
                Hint = "In Strike, store hero.Damage() in a local variable, print the line, then return the variable. Each class needs a constructor like public Warrior(int level) : base(level) { }, plus its two overrides.",
                Solution = """
                    int total = 0;
                    total += Strike(new Warrior(5));
                    total += Strike(new Mage(4));
                    total += Strike(new Ranger(6));
                    Console.WriteLine($"Party total: {total}");

                    static int Strike(Hero hero)
                    {
                        int damage = hero.Damage();
                        Console.WriteLine($"{hero.Name} (level {hero.Level}) deals {damage} damage.");
                        return damage;
                    }

                    abstract class Hero
                    {
                        protected Hero(int level)
                        {
                            Level = level;
                        }

                        public int Level { get; }

                        public abstract string Name { get; }

                        public abstract int Damage();
                    }

                    class Warrior : Hero
                    {
                        public Warrior(int level) : base(level)
                        {
                        }

                        public override string Name => "Warrior";

                        public override int Damage() => Level * 3;
                    }

                    class Mage : Hero
                    {
                        public Mage(int level) : base(level)
                        {
                        }

                        public override string Name => "Mage";

                        public override int Damage() => Level * 4;
                    }

                    class Ranger : Hero
                    {
                        public Ranger(int level) : base(level)
                        {
                        }

                        public override string Name => "Ranger";

                        public override int Damage() => Level * 3 + 2;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.1.d1",
                Prompt = "This should print `The wolf snarls.`, but it prints `The monster growls.` The wolf's `Cry` is declared with `new`, which hides the base method instead of overriding it, so a `Monster` variable never finds the wolf's version.",
                BrokenCode = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public new string Cry() => "The wolf snarls.";
                    }
                    """,
                ExpectedOutput = "The wolf snarls.",
                Hint = "Hiding is chosen by the variable's type. Overriding is chosen by the object's type. Which keyword overrides?",
                Solution = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.1.d2",
                Prompt = "The compiler says **CS0506**: 'Wolf.Cry()': cannot override inherited member 'Monster.Cry()' because it is not marked virtual, abstract, or override. Let monsters' cries be overridden, so the program prints `The wolf snarls.`",
                BrokenCode = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";
                    }
                    """,
                ExpectedOutput = "The wolf snarls.",
                Hint = "The fix goes in Monster, not Wolf. The base class has to say its method may be overridden.",
                Solution = """
                    Monster monster = new Wolf();
                    Console.WriteLine(monster.Cry());

                    class Monster
                    {
                        public virtual string Cry() => "The monster growls.";
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "The wolf snarls.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does polymorphism mean in C#?",
                null,
                ["One call works with many types, and each object runs its own version", "A class can have many constructors", "A variable can change its declared type", "A method can take many parameters"],
                0,
                "Code written against a base type, like monster.Attack(), runs whichever override the object's real class provides."),
            new QuizQuestion(
                "Which type decides which override of a virtual method runs?",
                "Monster monster = new Wolf();\nConsole.WriteLine(monster.Cry());",
                ["Wolf, the runtime type of the object", "Monster, the static type of the variable", "Whichever class was written first", "Neither: it always runs Monster's version"],
                0,
                "For virtual and abstract members, the runtime looks at the object's real type and runs its override."),
            new QuizQuestion(
                "Only Wolf has a Howl method. What happens?",
                "Monster monster = new Wolf();\nmonster.Howl();",
                ["Error CS1061: Monster has no Howl", "It howls, because the object is a wolf", "It crashes when it runs", "It does nothing"],
                0,
                "The static type decides what you may call. The compiler only knows the variable is a Monster."),
            new QuizQuestion(
                "Does `Monster monster = new Wolf();` need a cast, when Wolf derives from Monster?",
                null,
                ["No: every wolf is a monster, so the upcast is implicit and always safe", "Yes, it needs (Monster)", "Only if Monster is abstract", "Only if Wolf overrides every method"],
                0,
                "Going from a derived type to its base type can never fail, so C# does it for you."),
            new QuizQuestion(
                "What does `monster.GetType().Name` give for `Monster monster = new Wolf();`?",
                null,
                ["Wolf", "Monster", "Object", "monster"],
                0,
                "GetType() reports the runtime type of the object, whatever type of variable you reach it through."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.1.c1", "What is polymorphism?", "One piece of code working with many types, each object responding in its own way. monster.Attack() runs the wolf's attack for a wolf and the drake's for a drake."),
            new RecapCard("2.7.1.c2", "Static type vs runtime type", "The static type is the variable's declared type and decides what you may call. The runtime type is the object's real type and decides which override runs."),
            new RecapCard("2.7.1.c3", "Can a Monster variable hold a Wolf?", "Yes. A derived object fits wherever its base type is expected. This upcast is implicit, free and always safe."),
            new RecapCard("2.7.1.c4", "Why does monster.Howl() fail with CS1061 when the object is a wolf?", "The compiler checks against the static type, Monster, and Monster has no Howl."),
        ],
    };

    private static LessonContent RuntimeDispatch() => new()
    {
        LessonId = "2.7.2",
        Concept = """
            Every method call needs an answer to one question: which block of code actually runs? Choosing it is called **dispatch**. C# answers in two stages, and knowing which stage decides what explains almost every surprise polymorphism can give you.

            **Stage one: the compiler, before the program runs.** Using only static types, the compiler decides which member you mean. That includes picking an overload (lesson 1.13.2) from the static types of the arguments. This is **static dispatch**, also called early binding.

            **Stage two: the runtime, while the program runs.** If the member is virtual, abstract or an override, the final choice waits until the call happens. The runtime looks at the object's runtime type and runs the **most derived override**: the one nearest to the object's own class. This is **runtime dispatch**, also called dynamic dispatch or late binding.

            **An everyday picture.** You send a letter addressed "To the innkeeper of the Copper Kettle". The courier checks the address is real before taking it: that's the compiler. Who opens it depends on who's running the inn the day it arrives: that's the runtime. Same letter, different reader.

            **The rules, one by one:**

            - **Overrides are found at run time.** `monster.Attack()` runs the override for the object's class, wherever the call is written. Calls inside the base class dispatch too: if `Monster.Strike()` reads the virtual `Damage`, a berserker's `Strike` uses the berserker's `Damage`.
            - **The most derived override wins.** In `Monster`, then `Wolf`, then `DireWolf`, if `DireWolf` doesn't override `Name`, it gets `Wolf`'s, not `Monster`'s.
            - **Overloads are chosen at compile time.** If `Describe(Monster)` and `Describe(Dragon)` both exist, `Describe(monster)` picks `Describe(Monster)` whenever `monster` is declared as `Monster`, even when it holds a dragon.
            - **Hiding is decided at compile time.** A method declared with `new` (lesson 2.6.5) is only found through a variable of the derived type.
            - **`base.Attack()` doesn't dispatch.** It always runs the base class's version, which is how an override can build on it (lesson 2.6.2).
            - **`sealed override` ends the chain** (lesson 2.6.7). No class below can override that member again.
            - **Constructors are a trap.** If a base constructor calls a virtual method, the derived override runs, even though the body of the derived constructor hasn't run yet. Anything that body sets up isn't ready. Keep virtual calls out of constructors.

            **The errors to know:**

            - **CS0115**: 'Wolf.Attak()': no suitable method found to override. A typo in the name or the parameters means there's nothing to override.
            - **CS0239**: cannot override inherited member 'Wolf.Attack()' because it is sealed.
            - **CS0506**: cannot override inherited member, because it is not marked virtual, abstract, or override.
            """,
        UnderTheHood = """
            The runtime keeps a **method table** for every type: the information an object's header points to (lesson 2.7.1). Part of it is a list of **slots**, one per virtual method, each holding the address of the code to run.

            When `Wolf` derives from `Monster`, its table starts as a copy of `Monster`'s slots, in the same order. Each `override` replaces the address in its slot. Each new `virtual` method adds a slot on the end. A method declared with `new` doesn't touch the base method's slot at all, which is why a `Monster` variable never finds it.

            For `monster.Attack()`, the compiler emits the IL instruction `callvirt`, naming `Monster::Attack`. When it runs, the machine code the JIT made for it:

            1. reads the method table pointer from the object's header,
            2. reads the `Attack` slot from that table,
            3. jumps to the address it finds.

            Because a slot keeps the same position in every derived table, those steps work for any kind of monster, including ones written long after the calling code. That's the whole trick behind runtime dispatch: a few memory reads, then a jump.

            As lesson 2.1.5 mentioned, C# emits `callvirt` for most calls on objects, even non-virtual ones, because it also checks for null. For a method that isn't virtual, the JIT just calls the one method there is. `base.Attack()` is different: it compiles to the plain `call` instruction, which runs exactly the method it names and never looks in a slot. If it dispatched, an override calling `base.Attack()` would call itself forever.

            Overload resolution, by contrast, finishes inside the compiler. The IL names one exact overload, and the runtime never reconsiders it. That's why the runtime type can't change which overload runs.

            The JIT can sometimes skip the lookup. If the class is `sealed`, or it can see the object was just created with `new Wolf()`, it knows exactly which method will run, so it can call it directly, or even copy its body into the caller (**inlining**). On Windows, since .NET 8, the JIT also watches which type usually turns up at a busy call and adds a fast path for it, with a quick type check in front. You never have to think about any of this, because the result is always the same as a real lookup.
            """,
        Examples =
        [
            new WorkedExample(
                "The most derived override wins",
                """
                Report(new Monster());
                Report(new Wolf());
                Report(new DireWolf());

                static void Report(Monster monster)
                {
                    Console.WriteLine($"{monster.Name}: {monster.Attack()}");
                }

                class Monster
                {
                    public virtual string Name => "Monster";

                    public virtual string Attack() => "hits for 3";
                }

                class Wolf : Monster
                {
                    public override string Name => "Wolf";

                    public override string Attack() => "bites for 6";
                }

                class DireWolf : Wolf
                {
                    public override string Attack() => "mauls for 11";
                }
                """,
                """
                This prints `Monster: hits for 3`, `Wolf: bites for 6` and `Wolf: mauls for 11`.

                - `Monster` isn't abstract here, so you can make a plain one, and it uses its own versions.
                - `Wolf` overrides both members.
                - `DireWolf` overrides only `Attack`. For `Name`, the runtime walks up to the nearest override, which is `Wolf`'s, so the dire wolf calls itself `Wolf`.

                Each call to `Report` runs the same two lines, but the runtime picks the methods afresh for each object.

                Try adding `public override string Name => "Dire wolf";` to `DireWolf`. Only the last line changes.
                """),
            new WorkedExample(
                "Overloads are picked early, overrides late",
                """
                Monster monster = new Dragon();
                Dragon dragon = new Dragon();

                Bestiary.Describe(monster);
                Bestiary.Describe(dragon);

                static class Bestiary
                {
                    public static void Describe(Monster monster) => Console.WriteLine($"A monster that says {monster.Roar()}");

                    public static void Describe(Dragon dragon) => Console.WriteLine($"A dragon that says {dragon.Roar()}");
                }

                class Monster
                {
                    public virtual string Roar() => "grr";
                }

                class Dragon : Monster
                {
                    public override string Roar() => "ROAR";
                }
                """,
                """
                This prints `A monster that says ROAR`, then `A dragon that says ROAR`. Both stages of dispatch happen in one line.

                - **Stage one.** For `Bestiary.Describe(monster)`, the compiler only knows `monster` is a `Monster`, so it picks the `Describe(Monster)` overload. The object is a dragon, but overloads never look at that.
                - **Stage two.** Inside that overload, `monster.Roar()` is a virtual call, so the runtime checks the object and runs the dragon's `Roar`.

                The second call passes a variable declared as `Dragon`, so the compiler picks `Describe(Dragon)`.

                The overloads live in a static class (lesson 2.5.2), because local functions in top-level code can't be overloaded. Try changing the first line to `Dragon monster = new Dragon();`: now both lines say `A dragon`.
                """),
            new WorkedExample(
                "Hiding versus overriding",
                """
                Monster ghost = new Ghost();
                Monster wraith = new Wraith();
                Console.WriteLine(ghost.Whisper());
                Console.WriteLine(wraith.Whisper());

                Ghost sameGhost = new Ghost();
                Console.WriteLine(sameGhost.Whisper());

                class Monster
                {
                    public virtual string Whisper() => "...";
                }

                class Ghost : Monster
                {
                    public new string Whisper() => "Boo.";
                }

                class Wraith : Monster
                {
                    public override string Whisper() => "Leave this place.";
                }
                """,
                """
                This prints `...`, `Leave this place.` and `Boo.`.

                - `Wraith` overrides, so its version replaces `Monster`'s in the method table. A `Monster` variable finds it.
                - `Ghost` hides with `new`. Its method is a separate one that happens to share the name, so a `Monster` variable still runs `Monster`'s version.
                - Only a variable declared as `Ghost` finds the ghost's own `Whisper`.

                Hiding is almost never what you want in a class hierarchy, because the same object behaves differently depending on how you look at it. Try changing `new` to `override` in `Ghost`, and the first line becomes `Boo.` too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster monster = new DireWolf();
                Console.WriteLine(monster.Name);

                class Monster
                {
                    public virtual string Name => "Monster";
                }

                class Wolf : Monster
                {
                    public override string Name => "Wolf";
                }

                class DireWolf : Wolf
                {
                }
                """,
                "What does this print?",
                ["Wolf", "Monster", "DireWolf", "An error, because DireWolf must override Name"],
                0,
                "DireWolf has no override of its own, so the runtime uses the nearest one above it, which is Wolf's."),
            new PredictQuestion(
                """
                Monster monster = new Slime();
                Console.WriteLine(Loot.For(monster));

                static class Loot
                {
                    public static string For(Monster monster) => "coins";

                    public static string For(Slime slime) => "goo";
                }

                class Monster
                {
                }

                class Slime : Monster
                {
                }
                """,
                "What does this print?",
                ["coins", "goo", "coins, then goo", "An error, because the call is ambiguous"],
                0,
                "Overloads are chosen at compile time from the static type. monster is declared as Monster, so For(Monster) is picked, whatever the object is."),
            new PredictQuestion(
                """
                var boss = new Boss();

                class Monster
                {
                    public Monster()
                    {
                        Console.WriteLine($"A {Title()} appears!");
                    }

                    public virtual string Title() => "monster";
                }

                class Boss : Monster
                {
                    public override string Title() => "boss";
                }
                """,
                "What does this print?",
                ["A boss appears!", "A monster appears!", "Nothing", "Both lines, one after the other"],
                0,
                "The object is a Boss from the very start, so even a call made in Monster's constructor runs Boss's override. That's why virtual calls in constructors are risky: the body of the Boss constructor hasn't run yet."),
            new PredictQuestion(
                """
                Monster troll = new Troll();
                Console.WriteLine(troll.Attack());

                class Monster
                {
                    public virtual string Attack() => "hits";
                }

                class Troll : Monster
                {
                    public override string Attack() => base.Attack() + " hard";
                }
                """,
                "What does this print?",
                ["hits hard", "hard", "hits", "Nothing: the override calls itself forever"],
                0,
                "base.Attack() always runs Monster's version without dispatching, so the troll builds on it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The nearest override wins",
                Prompt = "A skeleton knight inherits the plain skeleton's claws, so the program prints `Skeleton knight: claws for 4`. Override `Attack` in `SkeletonKnight` so it `slashes for 9`. The output should be `Skeleton: claws for 4`, then `Skeleton knight: slashes for 9`.",
                StarterCode = """
                    Report(new Skeleton());
                    Report(new SkeletonKnight());

                    static void Report(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Attack()}");
                    }

                    class Monster
                    {
                        public virtual string Name => "Monster";

                        public virtual string Attack() => "hits for 3";
                    }

                    class Skeleton : Monster
                    {
                        public override string Name => "Skeleton";

                        public override string Attack() => "claws for 4";
                    }

                    class SkeletonKnight : Skeleton
                    {
                        public override string Name => "Skeleton knight";
                    }
                    """,
                ExpectedOutput = "Skeleton: claws for 4\nSkeleton knight: slashes for 9",
                Hint = "Skeleton's Attack is an override, and overrides can be overridden again. Add public override string Attack() to SkeletonKnight.",
                Solution = """
                    Report(new Skeleton());
                    Report(new SkeletonKnight());

                    static void Report(Monster monster)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Attack()}");
                    }

                    class Monster
                    {
                        public virtual string Name => "Monster";

                        public virtual string Attack() => "hits for 3";
                    }

                    class Skeleton : Monster
                    {
                        public override string Name => "Skeleton";

                        public override string Attack() => "claws for 4";
                    }

                    class SkeletonKnight : Skeleton
                    {
                        public override string Name => "Skeleton knight";

                        public override string Attack() => "slashes for 9";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Build on the base version",
                Prompt = "A troll hits like any monster, then roars. Change the troll's `Attack` to use `base.Attack()` and add ` and roars` on the end, so the program prints `hits for 5 and roars`.",
                StarterCode = """
                    Monster troll = new Troll();
                    Console.WriteLine(troll.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 5";
                    }

                    class Troll : Monster
                    {
                        public override string Attack() => "and roars";
                    }
                    """,
                ExpectedOutput = "hits for 5 and roars",
                MustContain = ["base.Attack()"],
                Hint = "base.Attack() gives Monster's text. Join it to \" and roars\" with +. Don't call Attack() without base, or the troll's Attack calls itself forever.",
                Solution = """
                    Monster troll = new Troll();
                    Console.WriteLine(troll.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 5";
                    }

                    class Troll : Monster
                    {
                        public override string Attack() => base.Attack() + " and roars";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Even the base class asks",
                Prompt = "`Strike` isn't virtual, but it reads `Name` and `Damage`, which are. Override `Damage` in `Berserker` to return 10, without touching `Strike`. The program should print `Goblin hits for 4.`, then `Berserker hits for 10.`",
                StarterCode = """
                    Monster goblin = new Goblin();
                    Monster berserker = new Berserker();
                    Console.WriteLine(goblin.Strike());
                    Console.WriteLine(berserker.Strike());

                    class Monster
                    {
                        public virtual string Name => "Monster";

                        public virtual int Damage => 4;

                        public string Strike() => $"{Name} hits for {Damage}.";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }

                    class Berserker : Monster
                    {
                        public override string Name => "Berserker";
                    }
                    """,
                ExpectedOutput = "Goblin hits for 4.\nBerserker hits for 10.",
                MustContain = ["override int Damage"],
                Hint = "Name is already overridden in the same way. Write public override int Damage => 10; in Berserker. The Damage inside Strike is a virtual call, so it finds your override.",
                Solution = """
                    Monster goblin = new Goblin();
                    Monster berserker = new Berserker();
                    Console.WriteLine(goblin.Strike());
                    Console.WriteLine(berserker.Strike());

                    class Monster
                    {
                        public virtual string Name => "Monster";

                        public virtual int Damage => 4;

                        public string Strike() => $"{Name} hits for {Damage}.";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }

                    class Berserker : Monster
                    {
                        public override string Name => "Berserker";

                        public override int Damage => 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "One ghost, two answers",
                Prompt = "Both variables refer to the same ghost, but the program prints `Boo.`, then `...`. A method hidden with `new` is chosen by the variable's type. Make the ghost's `Whisper` an override, so both lines print `Boo.`",
                StarterCode = """
                    Ghost ghost = new Ghost();
                    Monster sameGhost = ghost;
                    Console.WriteLine(ghost.Whisper());
                    Console.WriteLine(sameGhost.Whisper());

                    class Monster
                    {
                        public virtual string Whisper() => "...";
                    }

                    class Ghost : Monster
                    {
                        public new string Whisper() => "Boo.";
                    }
                    """,
                ExpectedOutput = "Boo.\nBoo.",
                MustNotContain = ["new string"],
                Hint = "Swap new for the keyword that replaces the base version in the method table.",
                Solution = """
                    Ghost ghost = new Ghost();
                    Monster sameGhost = ghost;
                    Console.WriteLine(ghost.Whisper());
                    Console.WriteLine(sameGhost.Whisper());

                    class Monster
                    {
                        public virtual string Whisper() => "...";
                    }

                    class Ghost : Monster
                    {
                        public override string Whisper() => "Boo.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Overloads don't dispatch",
                Prompt = """
                    Wolves should drop `a wolf pelt` and slimes `a jar of goo`, but the program prints `a few coins` twice. Overloads are picked from the variable's type, and both variables are declared as `Monster`.

                    Delete `LootTable`. Instead, give `Monster` a virtual method `Loot()` that returns `a few coins`, and override it in `Wolf` and `Slime`. Print `first.Loot()` and `second.Loot()`.
                    """,
                StarterCode = """
                    Monster first = new Wolf();
                    Monster second = new Slime();
                    Console.WriteLine(LootTable.For(first));
                    Console.WriteLine(LootTable.For(second));

                    static class LootTable
                    {
                        public static string For(Monster monster) => "a few coins";

                        public static string For(Slime slime) => "a jar of goo";
                    }

                    class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Slime : Monster
                    {
                    }
                    """,
                ExpectedOutput = "a wolf pelt\na jar of goo",
                MustContain = ["virtual string Loot()", "first.Loot()"],
                MustNotContain = ["LootTable"],
                Hint = "A virtual method is chosen by the object's type while the program runs, which is exactly what the overloads couldn't do.",
                Solution = """
                    Monster first = new Wolf();
                    Monster second = new Slime();
                    Console.WriteLine(first.Loot());
                    Console.WriteLine(second.Loot());

                    class Monster
                    {
                        public virtual string Loot() => "a few coins";
                    }

                    class Wolf : Monster
                    {
                        public override string Loot() => "a wolf pelt";
                    }

                    class Slime : Monster
                    {
                        public override string Loot() => "a jar of goo";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three levels deep",
                Prompt = "Add a `Lich` class: a kind of `Undead`, titled `Lich`. Only override what's different, and let its family come from `Undead`. The program should print `Zombie (Undead)` and `Lich (Undead)`.",
                StarterCode = """
                    Show(new Zombie());
                    Show(new Lich());

                    static void Show(Monster monster)
                    {
                        Console.WriteLine($"{monster.Title} ({monster.Family})");
                    }

                    class Monster
                    {
                        public virtual string Title => "Monster";

                        public virtual string Family => "Beast";
                    }

                    class Undead : Monster
                    {
                        public override string Family => "Undead";
                    }

                    class Zombie : Undead
                    {
                        public override string Title => "Zombie";
                    }

                    // Add Lich here.
                    """,
                ExpectedOutput = "Zombie (Undead)\nLich (Undead)",
                MustContain = ["class Lich : Undead"],
                Hint = "Copy the shape of Zombie. The nearest override of Family above Lich is Undead's.",
                Solution = """
                    Show(new Zombie());
                    Show(new Lich());

                    static void Show(Monster monster)
                    {
                        Console.WriteLine($"{monster.Title} ({monster.Family})");
                    }

                    class Monster
                    {
                        public virtual string Title => "Monster";

                        public virtual string Family => "Beast";
                    }

                    class Undead : Monster
                    {
                        public override string Family => "Undead";
                    }

                    class Zombie : Undead
                    {
                        public override string Title => "Zombie";
                    }

                    class Lich : Undead
                    {
                        public override string Title => "Lich";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A chain of base calls",
                Prompt = "A wolf describes itself by building on `Monster`'s description. Override `Describe` in `DireWolf` the same way, using `base.Describe()` and adding `, huge`. The program should print `a creature, four-legged`, then `a creature, four-legged, huge`.",
                StarterCode = """
                    Monster wolf = new Wolf();
                    Monster direWolf = new DireWolf();
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(direWolf.Describe());

                    class Monster
                    {
                        public virtual string Describe() => "a creature";
                    }

                    class Wolf : Monster
                    {
                        public override string Describe() => base.Describe() + ", four-legged";
                    }

                    class DireWolf : Wolf
                    {
                        // Override Describe here.
                    }
                    """,
                ExpectedOutput = "a creature, four-legged\na creature, four-legged, huge",
                MustNotContain = ["\"a creature, four-legged, huge\""],
                Hint = "Inside DireWolf, base means Wolf. So base.Describe() runs Wolf's version, which runs Monster's in turn.",
                Solution = """
                    Monster wolf = new Wolf();
                    Monster direWolf = new DireWolf();
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(direWolf.Describe());

                    class Monster
                    {
                        public virtual string Describe() => "a creature";
                    }

                    class Wolf : Monster
                    {
                        public override string Describe() => base.Describe() + ", four-legged";
                    }

                    class DireWolf : Wolf
                    {
                        public override string Describe() => base.Describe() + ", huge";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Armour turns the blow",
                Prompt = """
                    `TakeHit` is the same for every fighter, but it asks the virtual `Reduce` how much of a blow gets through. Write two classes that derive from `Fighter`, without changing `Fighter` or `Hit`:

                    - `Knight`, named `Knight`. Its armour turns 4 of every blow, but it never takes less than 0.
                    - `Warder`, named `Warder`. Its ward halves every blow, using integer division.

                    The program should print:

                    ```
                    Recruit takes 10. Health 20/30
                    Knight takes 6. Health 24/30
                    Knight takes 0. Health 30/30
                    Warder takes 5. Health 25/30
                    ```
                    """,
                StarterCode = """
                    Hit(new Fighter(), 10);
                    Hit(new Knight(), 10);
                    Hit(new Knight(), 3);
                    Hit(new Warder(), 10);

                    static void Hit(Fighter fighter, int damage)
                    {
                        int taken = fighter.TakeHit(damage);
                        Console.WriteLine($"{fighter.Name} takes {taken}. Health {fighter.Health}/30");
                    }

                    class Fighter
                    {
                        public virtual string Name => "Recruit";

                        public int Health { get; private set; } = 30;

                        public int TakeHit(int damage)
                        {
                            int taken = Reduce(damage);
                            Health -= taken;
                            return taken;
                        }

                        protected virtual int Reduce(int damage) => damage;
                    }

                    // Write Knight and Warder here.
                    """,
                ExpectedOutput = "Recruit takes 10. Health 20/30\nKnight takes 6. Health 24/30\nKnight takes 0. Health 30/30\nWarder takes 5. Health 25/30",
                MustContain = ["override int Reduce(int damage)"],
                Hint = "Each class overrides Name and Reduce. Reduce is protected, so the override is protected too. Math.Max(0, damage - 4) never goes below 0.",
                Solution = """
                    Hit(new Fighter(), 10);
                    Hit(new Knight(), 10);
                    Hit(new Knight(), 3);
                    Hit(new Warder(), 10);

                    static void Hit(Fighter fighter, int damage)
                    {
                        int taken = fighter.TakeHit(damage);
                        Console.WriteLine($"{fighter.Name} takes {taken}. Health {fighter.Health}/30");
                    }

                    class Fighter
                    {
                        public virtual string Name => "Recruit";

                        public int Health { get; private set; } = 30;

                        public int TakeHit(int damage)
                        {
                            int taken = Reduce(damage);
                            Health -= taken;
                            return taken;
                        }

                        protected virtual int Reduce(int damage) => damage;
                    }

                    class Knight : Fighter
                    {
                        public override string Name => "Knight";

                        protected override int Reduce(int damage) => Math.Max(0, damage - 4);
                    }

                    class Warder : Fighter
                    {
                        public override string Name => "Warder";

                        protected override int Reduce(int damage) => damage / 2;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.2.d1",
                Prompt = "The compiler says **CS0115**: 'Wolf.Attak()': no suitable method found to override. Fix it so the program prints `bites for 6`.",
                BrokenCode = """
                    Monster wolf = new Wolf();
                    Console.WriteLine(wolf.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 3";
                    }

                    class Wolf : Monster
                    {
                        public override string Attak() => "bites for 6";
                    }
                    """,
                ExpectedOutput = "bites for 6",
                Hint = "An override must match the base method's name and parameters exactly. Compare the two names letter by letter.",
                Solution = """
                    Monster wolf = new Wolf();
                    Console.WriteLine(wolf.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 3";
                    }

                    class Wolf : Monster
                    {
                        public override string Attack() => "bites for 6";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.2.d2",
                Prompt = "An alpha wolf needs its own attack, but the compiler says **CS0239**: 'AlphaWolf.Attack()': cannot override inherited member 'Wolf.Attack()' because it is sealed. Fix it so the program prints `savages for 14`.",
                BrokenCode = """
                    Monster alpha = new AlphaWolf();
                    Console.WriteLine(alpha.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 3";
                    }

                    class Wolf : Monster
                    {
                        public sealed override string Attack() => "bites for 6";
                    }

                    class AlphaWolf : Wolf
                    {
                        public override string Attack() => "savages for 14";
                    }
                    """,
                ExpectedOutput = "savages for 14",
                Hint = "Wolf closed the chain. Since kinds of wolf need their own attacks, Wolf's override shouldn't be sealed.",
                Solution = """
                    Monster alpha = new AlphaWolf();
                    Console.WriteLine(alpha.Attack());

                    class Monster
                    {
                        public virtual string Attack() => "hits for 3";
                    }

                    class Wolf : Monster
                    {
                        public override string Attack() => "bites for 6";
                    }

                    class AlphaWolf : Wolf
                    {
                        public override string Attack() => "savages for 14";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is the override chosen for a call to a virtual method?",
                null,
                ["While the program runs, from the object's runtime type", "At compile time, from the variable's type", "When the class is first written", "When the object is created, once and for all"],
                0,
                "Runtime dispatch waits until the call happens, then looks in the object's own method table."),
            new QuizQuestion(
                "Which overload does `Describe(monster)` pick?",
                "Monster monster = new Dragon();\nDescribe(monster);\n// Overloads: Describe(Monster m) and Describe(Dragon d)",
                ["Describe(Monster), because overloads are chosen from static types at compile time", "Describe(Dragon), because the object is a dragon", "Both, one after the other", "Neither: it's an error"],
                0,
                "Overload resolution happens entirely in the compiler, which only knows monster is a Monster."),
            new QuizQuestion(
                "Inside an override, what does `base.Attack()` run?",
                null,
                ["The base class's version, without any dispatch", "The most derived override", "The same override again", "Nothing: base calls are ignored"],
                0,
                "base calls compile to a plain call that never looks in the method table, so they can't loop back to the override."),
            new QuizQuestion(
                "Monster has a virtual Name. Wolf overrides it. DireWolf derives from Wolf and doesn't. Which Name does a dire wolf use?",
                null,
                ["Wolf's, the nearest override above it", "Monster's, the original", "None: DireWolf won't compile", "A blank name"],
                0,
                "The most derived override wins: the runtime uses the nearest one in the inheritance chain."),
            new QuizQuestion(
                "Why avoid calling virtual methods from a constructor?",
                null,
                ["The derived override can run before the derived constructor has set things up", "Virtual methods can't be called from constructors", "It makes the call static", "It creates a second object"],
                0,
                "The object already has its real type while the base constructor runs, so the override runs early."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.2.c1", "What is runtime dispatch?", "Choosing which override of a virtual member runs, while the program runs, from the object's real type."),
            new RecapCard("2.7.2.c2", "What is decided at compile time?", "Which member is called, including which overload, from static types. Only the choice of override waits until run time."),
            new RecapCard("2.7.2.c3", "Which override runs when the object's class doesn't override?", "The nearest one above it in the inheritance chain: the most derived override."),
            new RecapCard("2.7.2.c4", "What is a method table slot?", "A place in each type's method table holding the address of one virtual method. An override replaces the address, so a virtual call is a lookup in the object's own table."),
        ],
    };

    private static LessonContent PolymorphicCollections() => new()
    {
        LessonId = "2.7.3",
        Concept = """
            A **polymorphic collection** is a collection whose element type is a base class, holding objects of many derived classes. A fight has three wolves and a goblin. A bag has potions, scrolls and a sword. A party has a knight, a mage and a ranger. Each group is one array, and one loop handles everything in it.

            ```
            Monster[] encounter = [new Wolf(), new Goblin(), new Wolf()];

            foreach (Monster monster in encounter)
            {
                Console.WriteLine(monster.Attack());
            }
            ```

            Each pass of the loop calls `Attack` on a different object, and runtime dispatch (lesson 2.7.2) runs that object's own override. Add a drake to the array, and the loop handles it without a single change.

            **An everyday picture.** An adventurer's pack holds a potion, a rope and a map. You can "use" anything in it, and each thing knows what using it means: the potion heals, the rope gets tied off, the map unfolds. The pack doesn't need a separate pocket for each kind of thing.

            **The rules:**

            - **The element type is every element's static type.** `encounter[1]` is a `Monster` to the compiler, whatever it holds. You can call anything `Monster` has, and nothing more (**CS1061**).
            - **Choose the element type carefully.** Use the most specific base class that has everything the loop needs. An `object[]` can hold anything at all, but then you can only use the members every object has, such as `ToString` (lesson 2.6.9).
            - **Collection expressions need a target type.** `Monster[] pack = [new Wolf(), new Goblin()];` works, because `Monster[]` tells the compiler what to build (lesson 1.15.1).
            - **The compiler won't guess a base class.** `var pack = new[] { new Wolf(), new Goblin() };` fails with **CS0826**: No best type found for implicitly-typed array. The compiler only chooses among the elements' own types, and neither `Wolf` nor `Goblin` can hold the other. Write `new Monster[] { ... }` instead.
            - **Only family members fit.** Putting a potion into a `Monster[]` fails with **CS0029**: Cannot implicitly convert type 'Potion' to 'Monster'.

            **Common jobs on a mixed collection** follow the loop patterns from lesson 1.8.6:

            - **Act**: call a virtual method on each element, as above.
            - **Total**: add up a virtual property, such as the gold value of a bag.
            - **Find the best**: start with the first element, and keep whichever beats it, such as the monster with the most health.
            - **Count**: count the elements where a virtual property is true, such as bosses.

            **Methods can take the whole group.** A method with a `Monster[]` parameter accepts any mix of monsters, so one `TotalXp` method works for a goblin camp and a wolf den alike.

            Lists, which you'll meet in unit 3.1, work the same way: a `List<Monster>` holds any kind of monster.
            """,
        UnderTheHood = """
            An array of a class type stores **references**, not objects. A `Monster[]` with three elements is three reference-sized slots in a row (8 bytes each on a 64-bit device), after the array's own small header. The wolf, the goblin and the drake live elsewhere on the heap, each with its own size and its own method table pointer. That's why mixing types costs nothing: every slot holds the same kind of thing, a reference, however different the objects are.

            The loop then does one dispatch per element. Each `monster.Attack()` reads that particular object's method table, so a single line of code can run three different methods in three passes.

            **Array covariance.** C# lets you treat an array of a derived type as an array of its base type:

            ```
            Wolf[] wolves = new Wolf[2];
            Monster[] monsters = wolves;
            monsters[0] = new Goblin();
            ```

            This compiles, because a goblin is a monster. But the array really is a `Wolf[]`, and a goblin isn't a wolf. So the runtime checks stores into arrays of class types, and this one throws an **ArrayTypeMismatchException**. The check is the price of an old rule kept for compatibility. Generic collections such as `List<T>` don't allow the trick at all: a `List<Wolf>` can never be used as a `List<Monster>`, so the mistake is caught at compile time instead. Unit 2.14 explains why.

            The simple way to stay safe: create each array with the element type you mean, such as `new Monster[2]` or `Monster[] pack = [...]`, and never hand a `Wolf[]` to code that might store other monsters in it.

            Finally, an array doesn't keep its own list of what kinds of objects you put in it. Its own type is fixed when it's created, `Monster[]`, and each element's runtime type lives in that element's own header. That's why calling `GetType()` on an element still reports its own class, such as `Drake`, even though the array only promises `Monster`.
            """,
        Examples =
        [
            new WorkedExample(
                "One loop, every monster",
                """
                Monster[] encounter = [new Wolf(), new Goblin(), new Drake(), new Wolf()];

                foreach (Monster monster in encounter)
                {
                    Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                }

                Console.WriteLine($"{encounter.Length} foes in all.");

                abstract class Monster
                {
                    public abstract string Name { get; }

                    public abstract string Attack();
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";

                    public override string Attack() => "bites for 6";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";

                    public override string Attack() => "stabs for 4";
                }

                class Drake : Monster
                {
                    public override string Name => "drake";

                    public override string Attack() => "breathes fire for 15";
                }
                """,
                """
                This prints one line per monster, `The wolf bites for 6.`, `The goblin stabs for 4.`, `The drake breathes fire for 15.` and `The wolf bites for 6.`, then `4 foes in all.`

                - `Monster[] encounter = [...]` makes an array of monsters. Each `new Wolf()` and `new Goblin()` is upcast to `Monster` as it goes in.
                - The loop variable is a `Monster`, so the loop body can only use `Monster`'s members, and that's all it needs.
                - Each pass dispatches to the right override, so the same line prints four different attacks.

                Try adding `new Drake()` to the end of the array. The loop and the count both pick it up, with no other change.
                """),
            new WorkedExample(
                "Totals and the best",
                """
                Item[] bag = [new Potion(), new Scroll(), new Blade(), new Potion()];

                int total = 0;
                Item best = bag[0];
                foreach (Item item in bag)
                {
                    total += item.Value;
                    if (item.Value > best.Value)
                    {
                        best = item;
                    }
                }

                Console.WriteLine($"{bag.Length} items worth {total} gold");
                Console.WriteLine($"Most valuable: {best.Name}");

                abstract class Item
                {
                    public abstract string Name { get; }

                    public abstract int Value { get; }
                }

                class Potion : Item
                {
                    public override string Name => "Potion";

                    public override int Value => 5;
                }

                class Scroll : Item
                {
                    public override string Name => "Scroll";

                    public override int Value => 12;
                }

                class Blade : Item
                {
                    public override string Name => "Blade";

                    public override int Value => 30;
                }
                """,
                """
                This prints `4 items worth 52 gold`, then `Most valuable: Blade`.

                One loop does two jobs from lesson 1.8.6:

                - **Total.** `total += item.Value;` adds each item's own value: 5 + 12 + 30 + 5 = 52.
                - **Find the best.** `best` starts as the first item. Whenever an item's value beats the best so far, it becomes the new best.

                `best` is an `Item` variable, so it can hold whichever kind of item wins. Try adding a `Crown` class worth 100 gold and putting one in the bag: both lines change, and nothing else does.
                """),
            new WorkedExample(
                "A method for any group",
                """
                Monster[] cave = [new Bat(), new Bat(), new Troll()];
                Monster[] tower = [new Wraith()];

                Console.WriteLine($"Cave threat: {TotalThreat(cave)}");
                Console.WriteLine($"Tower threat: {TotalThreat(tower)}");

                static int TotalThreat(Monster[] monsters)
                {
                    int total = 0;
                    foreach (Monster monster in monsters)
                    {
                        total += monster.Threat;
                    }

                    return total;
                }

                abstract class Monster
                {
                    public abstract int Threat { get; }
                }

                class Bat : Monster
                {
                    public override int Threat => 2;
                }

                class Troll : Monster
                {
                    public override int Threat => 9;
                }

                class Wraith : Monster
                {
                    public override int Threat => 12;
                }
                """,
                """
                This prints `Cave threat: 13`, then `Tower threat: 12`.

                `TotalThreat` takes a `Monster[]`, so it works for any group of monsters, of any mix and any length. The cave has bats and a troll (2 + 2 + 9); the tower has a single wraith.

                Writing the method against the base type means it never needs to change. A level designer can fill a new dungeon with any monsters at all, and `TotalThreat` still works. Try making a third group, `Monster[] crypt = [new Wraith(), new Wraith(), new Bat()];`, and printing its threat.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster[] pack = [new Wolf(), new Wolf(), new Alpha()];
                foreach (Monster monster in pack)
                {
                    Console.Write(monster.Sound() + " ");
                }

                class Monster
                {
                    public virtual string Sound() => "grr";
                }

                class Wolf : Monster
                {
                    public override string Sound() => "growl";
                }

                class Alpha : Wolf
                {
                    public override string Sound() => "HOWL";
                }
                """,
                "What does this print?",
                ["growl growl HOWL", "grr grr grr", "growl growl growl", "An error, because Alpha isn't a Monster"],
                0,
                "Each element dispatches on its own runtime type. Alpha derives from Wolf, which derives from Monster, so it fits in the array and uses its own override."),
            new PredictQuestion(
                """
                var pack = new[] { new Wolf(), new Goblin() };
                Console.WriteLine(pack.Length);

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class Goblin : Monster
                {
                }
                """,
                "What happens?",
                ["Error CS0826, because the compiler won't pick Monster for you", "It prints 2, because pack is a Monster[]", "It prints 2, because pack is an object[]", "It prints 1, because only the wolf fits"],
                0,
                "The compiler only chooses among the elements' own types, Wolf and Goblin, and neither can hold the other. Write new Monster[] { ... }."),
            new PredictQuestion(
                """
                Monster[] monsters = new Wolf[2];
                monsters[0] = new Goblin();
                Console.WriteLine("Stored");

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class Goblin : Monster
                {
                }
                """,
                "What happens?",
                ["It compiles, then crashes with an ArrayTypeMismatchException", "It prints Stored", "Error CS0029, because a goblin isn't a wolf", "Error CS0266, because the array needs a cast"],
                0,
                "Array covariance lets a Wolf[] be used as a Monster[], so it compiles. But the array is really a Wolf[], so the runtime refuses to store a goblin in it."),
            new PredictQuestion(
                """
                Monster[] pack = [new Wolf(), new Wolf()];
                Console.WriteLine(pack[0].Howl());

                class Monster
                {
                }

                class Wolf : Monster
                {
                    public string Howl() => "Aroo";
                }
                """,
                "What happens?",
                ["Error CS1061, because pack[0] is a Monster to the compiler", "It prints Aroo", "It crashes, because pack[0] might not be a wolf", "Error CS0826"],
                0,
                "Every element's static type is the array's element type, Monster, and Monster has no Howl."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill the encounter",
                Prompt = "The loop is ready, but there's nothing to loop over. Make a `Monster` array called `encounter` holding a bat, a skeleton and another bat. The program should print `Bat: bites for 2`, `Skeleton: slashes for 5` and `Bat: bites for 2`.",
                StarterCode = """
                    // Make a Monster array called encounter: a bat, a skeleton, then another bat.

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Attack()}");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Bat : Monster
                    {
                        public override string Name => "Bat";

                        public override string Attack() => "bites for 2";
                    }

                    class Skeleton : Monster
                    {
                        public override string Name => "Skeleton";

                        public override string Attack() => "slashes for 5";
                    }
                    """,
                ExpectedOutput = "Bat: bites for 2\nSkeleton: slashes for 5\nBat: bites for 2",
                MustContain = ["Monster[] encounter"],
                Hint = "Monster[] encounter = [new Bat(), ...]; with the three monsters in order.",
                Solution = """
                    Monster[] encounter = [new Bat(), new Skeleton(), new Bat()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Attack()}");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Bat : Monster
                    {
                        public override string Name => "Bat";

                        public override string Attack() => "bites for 2";
                    }

                    class Skeleton : Monster
                    {
                        public override string Name => "Skeleton";

                        public override string Attack() => "slashes for 5";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Let the loop do it",
                Prompt = "The array has four monsters, but only three get to attack. Replace the three print lines with a `foreach` loop, so every monster attacks however long the array gets. The program should print `The goblin stabs.` twice, `The ogre smashes.`, then `The goblin stabs.`",
                StarterCode = """
                    Monster[] encounter = [new Goblin(), new Goblin(), new Ogre(), new Goblin()];

                    Console.WriteLine(encounter[0].Attack());
                    Console.WriteLine(encounter[1].Attack());
                    Console.WriteLine(encounter[2].Attack());

                    abstract class Monster
                    {
                        public abstract string Attack();
                    }

                    class Goblin : Monster
                    {
                        public override string Attack() => "The goblin stabs.";
                    }

                    class Ogre : Monster
                    {
                        public override string Attack() => "The ogre smashes.";
                    }
                    """,
                ExpectedOutput = "The goblin stabs.\nThe goblin stabs.\nThe ogre smashes.\nThe goblin stabs.",
                MustContain = ["foreach"],
                MustNotContain = ["encounter[0]"],
                Hint = "foreach (Monster monster in encounter) visits every element, then call Attack on the loop variable.",
                Solution = """
                    Monster[] encounter = [new Goblin(), new Goblin(), new Ogre(), new Goblin()];

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine(monster.Attack());
                    }

                    abstract class Monster
                    {
                        public abstract string Attack();
                    }

                    class Goblin : Monster
                    {
                        public override string Attack() => "The goblin stabs.";
                    }

                    class Ogre : Monster
                    {
                        public override string Attack() => "The ogre smashes.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "What's the bag worth?",
                Prompt = "Add up the value of every item in the bag with a `foreach` loop, so the program prints `Bag value: 47 gold`. Let the items supply their own values.",
                StarterCode = """
                    Item[] bag = [new Potion(), new Potion(), new Scroll(), new Dagger()];

                    int total = 0;
                    // Add up the value of every item.

                    Console.WriteLine($"Bag value: {total} gold");

                    abstract class Item
                    {
                        public abstract int Value { get; }
                    }

                    class Potion : Item
                    {
                        public override int Value => 5;
                    }

                    class Scroll : Item
                    {
                        public override int Value => 12;
                    }

                    class Dagger : Item
                    {
                        public override int Value => 25;
                    }
                    """,
                ExpectedOutput = "Bag value: 47 gold",
                MustContain = ["foreach", ".Value"],
                MustNotContain = ["47"],
                Hint = "Loop over bag, and add each item.Value to total.",
                Solution = """
                    Item[] bag = [new Potion(), new Potion(), new Scroll(), new Dagger()];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        total += item.Value;
                    }

                    Console.WriteLine($"Bag value: {total} gold");

                    abstract class Item
                    {
                        public abstract int Value { get; }
                    }

                    class Potion : Item
                    {
                        public override int Value => 5;
                    }

                    class Scroll : Item
                    {
                        public override int Value => 12;
                    }

                    class Dagger : Item
                    {
                        public override int Value => 25;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "No best type",
                Prompt = "The first line fails with **CS0826**: No best type found for implicitly-typed array. Give the array the element type `Companion`, so the program prints `For the realm!`, `Sing it with me!` and `For the realm!`.",
                StarterCode = """
                    var crew = new[] { new Knight(), new Bard(), new Knight() };

                    foreach (Companion companion in crew)
                    {
                        Console.WriteLine(companion.Cheer());
                    }

                    abstract class Companion
                    {
                        public abstract string Cheer();
                    }

                    class Knight : Companion
                    {
                        public override string Cheer() => "For the realm!";
                    }

                    class Bard : Companion
                    {
                        public override string Cheer() => "Sing it with me!";
                    }
                    """,
                ExpectedOutput = "For the realm!\nSing it with me!\nFor the realm!",
                MustContain = ["Companion["],
                Hint = "The compiler won't pick Companion for you. Either write Companion[] crew = [...]; or new Companion[] { ... }.",
                Solution = """
                    Companion[] crew = [new Knight(), new Bard(), new Knight()];

                    foreach (Companion companion in crew)
                    {
                        Console.WriteLine(companion.Cheer());
                    }

                    abstract class Companion
                    {
                        public abstract string Cheer();
                    }

                    class Knight : Companion
                    {
                        public override string Cheer() => "For the realm!";
                    }

                    class Bard : Companion
                    {
                        public override string Cheer() => "Sing it with me!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Strongest in the room",
                Prompt = "`strongest` starts as the first monster. Loop over the room and keep whichever monster has the most health, so the program prints `Strongest: Ogre (70 health)`.",
                StarterCode = """
                    Monster[] room = [new Rat(), new Ogre(), new Wolf()];

                    Monster strongest = room[0];
                    // Keep whichever monster has the most health.

                    Console.WriteLine($"Strongest: {strongest.Name} ({strongest.Health} health)");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Health { get; }
                    }

                    class Rat : Monster
                    {
                        public override string Name => "Rat";

                        public override int Health => 8;
                    }

                    class Ogre : Monster
                    {
                        public override string Name => "Ogre";

                        public override int Health => 70;
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";

                        public override int Health => 40;
                    }
                    """,
                ExpectedOutput = "Strongest: Ogre (70 health)",
                MustContain = ["foreach"],
                MustNotContain = ["room[1]"],
                Hint = "Inside the loop, if monster.Health is greater than strongest.Health, set strongest to monster.",
                Solution = """
                    Monster[] room = [new Rat(), new Ogre(), new Wolf()];

                    Monster strongest = room[0];
                    foreach (Monster monster in room)
                    {
                        if (monster.Health > strongest.Health)
                        {
                            strongest = monster;
                        }
                    }

                    Console.WriteLine($"Strongest: {strongest.Name} ({strongest.Health} health)");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Health { get; }
                    }

                    class Rat : Monster
                    {
                        public override string Name => "Rat";

                        public override int Health => 8;
                    }

                    class Ogre : Monster
                    {
                        public override string Name => "Ogre";

                        public override int Health => 70;
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";

                        public override int Health => 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP for any group",
                Prompt = "Write `static int TotalXp(Monster[] monsters)`, which adds up the XP of every monster in the array. The program should print `Camp XP: 30` and `Den XP: 95`.",
                StarterCode = """
                    Monster[] camp = [new Goblin(), new Goblin(), new Goblin()];
                    Monster[] den = [new Wolf(), new Wolf(), new AlphaWolf()];

                    Console.WriteLine($"Camp XP: {TotalXp(camp)}");
                    Console.WriteLine($"Den XP: {TotalXp(den)}");

                    // Write TotalXp here.

                    abstract class Monster
                    {
                        public abstract int Xp { get; }
                    }

                    class Goblin : Monster
                    {
                        public override int Xp => 10;
                    }

                    class Wolf : Monster
                    {
                        public override int Xp => 15;
                    }

                    class AlphaWolf : Wolf
                    {
                        public override int Xp => 65;
                    }
                    """,
                ExpectedOutput = "Camp XP: 30\nDen XP: 95",
                MustContain = ["TotalXp(Monster[] monsters)"],
                MustNotContain = ["95"],
                Hint = "Start a local total at 0, loop over monsters adding monster.Xp, then return the total. The alpha wolf brings its own XP, because its override is the one that runs.",
                Solution = """
                    Monster[] camp = [new Goblin(), new Goblin(), new Goblin()];
                    Monster[] den = [new Wolf(), new Wolf(), new AlphaWolf()];

                    Console.WriteLine($"Camp XP: {TotalXp(camp)}");
                    Console.WriteLine($"Den XP: {TotalXp(den)}");

                    static int TotalXp(Monster[] monsters)
                    {
                        int total = 0;
                        foreach (Monster monster in monsters)
                        {
                            total += monster.Xp;
                        }

                        return total;
                    }

                    abstract class Monster
                    {
                        public abstract int Xp { get; }
                    }

                    class Goblin : Monster
                    {
                        public override int Xp => 10;
                    }

                    class Wolf : Monster
                    {
                        public override int Xp => 15;
                    }

                    class AlphaWolf : Wolf
                    {
                        public override int Xp => 65;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the bosses",
                Prompt = """
                    Most monsters aren't bosses, so `IsBoss` is virtual with a default of `false`. Make the warlord a boss by overriding `IsBoss` in `Warlord`, and count the bosses inside the loop. The program should print:

                    ```
                    Goblin
                    Warlord (boss)
                    Wolf
                    Goblin
                    Bosses: 1
                    ```
                    """,
                StarterCode = """
                    Monster[] fort = [new Goblin(), new Warlord(), new Wolf(), new Goblin()];

                    int bosses = 0;
                    foreach (Monster monster in fort)
                    {
                        Console.WriteLine(monster.IsBoss ? $"{monster.Name} (boss)" : monster.Name);
                        // Count the bosses here.
                    }

                    Console.WriteLine($"Bosses: {bosses}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public virtual bool IsBoss => false;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";
                    }

                    class Warlord : Monster
                    {
                        public override string Name => "Warlord";
                    }
                    """,
                ExpectedOutput = "Goblin\nWarlord (boss)\nWolf\nGoblin\nBosses: 1",
                MustContain = ["override bool IsBoss"],
                Hint = "In Warlord, write public override bool IsBoss => true;. In the loop, if monster.IsBoss is true, add 1 to bosses.",
                Solution = """
                    Monster[] fort = [new Goblin(), new Warlord(), new Wolf(), new Goblin()];

                    int bosses = 0;
                    foreach (Monster monster in fort)
                    {
                        Console.WriteLine(monster.IsBoss ? $"{monster.Name} (boss)" : monster.Name);
                        if (monster.IsBoss)
                        {
                            bosses++;
                        }
                    }

                    Console.WriteLine($"Bosses: {bosses}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public virtual bool IsBoss => false;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";
                    }

                    class Warlord : Monster
                    {
                        public override string Name => "Warlord";

                        public override bool IsBoss => true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Loot the whole fight",
                Prompt = """
                    After a fight, print what each defeated monster drops, then the XP the fight was worth. Write the three classes, and the loop.

                    - `Wolf`: named `Wolf`, drops `a wolf pelt`, worth 12 XP. Beasts drop goods, never gold.
                    - `Bandit`: named `Bandit`, drops `8 gold`, worth 15 XP.
                    - `BanditChief` is a kind of `Bandit`: named `Bandit chief`, drops `30 gold and a rusty key`, worth 40 XP.

                    Each line is `{Name} drops {loot}.`, and the last line is `Total XP: {total}`:

                    ```
                    Wolf drops a wolf pelt.
                    Bandit drops 8 gold.
                    Wolf drops a wolf pelt.
                    Bandit chief drops 30 gold and a rusty key.
                    Total XP: 79
                    ```
                    """,
                StarterCode = """
                    Monster[] defeated = [new Wolf(), new Bandit(), new Wolf(), new BanditChief()];

                    // Print each monster's loot line, then the total XP.

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Xp { get; }

                        public abstract string Loot();
                    }

                    // Write Wolf, Bandit and BanditChief here.
                    """,
                ExpectedOutput = "Wolf drops a wolf pelt.\nBandit drops 8 gold.\nWolf drops a wolf pelt.\nBandit chief drops 30 gold and a rusty key.\nTotal XP: 79",
                MustContain = ["class BanditChief : Bandit", "foreach"],
                MustNotContain = ["79"],
                Hint = "Each class overrides Name, Xp and Loot. BanditChief derives from Bandit and overrides all three again. In the loop, print each line and add monster.Xp to a running total.",
                Solution = """
                    Monster[] defeated = [new Wolf(), new Bandit(), new Wolf(), new BanditChief()];

                    int totalXp = 0;
                    foreach (Monster monster in defeated)
                    {
                        Console.WriteLine($"{monster.Name} drops {monster.Loot()}.");
                        totalXp += monster.Xp;
                    }

                    Console.WriteLine($"Total XP: {totalXp}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Xp { get; }

                        public abstract string Loot();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";

                        public override int Xp => 12;

                        public override string Loot() => "a wolf pelt";
                    }

                    class Bandit : Monster
                    {
                        public override string Name => "Bandit";

                        public override int Xp => 15;

                        public override string Loot() => "8 gold";
                    }

                    class BanditChief : Bandit
                    {
                        public override string Name => "Bandit chief";

                        public override int Xp => 40;

                        public override string Loot() => "30 gold and a rusty key";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.3.d1",
                Prompt = "The encounter mixes wolves and a goblin, but the compiler says **CS0029**: Cannot implicitly convert type 'Goblin' to 'Wolf'. Fix the array so the program prints `The wolf bites.`, `The goblin stabs.` and `The wolf bites.`",
                BrokenCode = """
                    Wolf[] encounter = new Wolf[] { new Wolf(), new Goblin(), new Wolf() };

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine(monster.Attack());
                    }

                    abstract class Monster
                    {
                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Attack() => "The wolf bites.";
                    }

                    class Goblin : Monster
                    {
                        public override string Attack() => "The goblin stabs.";
                    }
                    """,
                ExpectedOutput = "The wolf bites.\nThe goblin stabs.\nThe wolf bites.",
                Hint = "An array of wolves can only hold wolves. What do a wolf and a goblin have in common?",
                Solution = """
                    Monster[] encounter = new Monster[] { new Wolf(), new Goblin(), new Wolf() };

                    foreach (Monster monster in encounter)
                    {
                        Console.WriteLine(monster.Attack());
                    }

                    abstract class Monster
                    {
                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Attack() => "The wolf bites.";
                    }

                    class Goblin : Monster
                    {
                        public override string Attack() => "The goblin stabs.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.3.d2",
                Prompt = "The sword is worth 40 gold, so this should print `Bag value: 45 gold`. It prints `Bag value: 6 gold`. The compiler left a clue: warning **CS0114**: 'Sword.Value' hides inherited member 'Item.Value'.",
                BrokenCode = """
                    Item[] bag = [new Potion(), new Sword()];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        total += item.Value;
                    }

                    Console.WriteLine($"Bag value: {total} gold");

                    class Item
                    {
                        public virtual int Value => 1;
                    }

                    class Potion : Item
                    {
                        public override int Value => 5;
                    }

                    class Sword : Item
                    {
                        public int Value => 40;
                    }
                    """,
                ExpectedOutput = "Bag value: 45 gold",
                Hint = "The loop sees every element as an Item. Sword's Value hides Item's instead of replacing it, so the loop still gets 1 for the sword.",
                Solution = """
                    Item[] bag = [new Potion(), new Sword()];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        total += item.Value;
                    }

                    Console.WriteLine($"Bag value: {total} gold");

                    class Item
                    {
                        public virtual int Value => 1;
                    }

                    class Potion : Item
                    {
                        public override int Value => 5;
                    }

                    class Sword : Item
                    {
                        public override int Value => 40;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the static type of `encounter[1]`?",
                "Monster[] encounter = [new Wolf(), new Goblin()];",
                ["Monster", "Goblin", "Wolf", "object"],
                0,
                "Every element's static type is the array's element type. Its runtime type is Goblin, but the compiler only knows Monster."),
            new QuizQuestion(
                "Why does `var pack = new[] { new Wolf(), new Goblin() };` fail with CS0826?",
                null,
                ["The compiler only picks an element type from the elements' own types, and neither fits both", "Arrays can't hold objects", "var can't be used with arrays", "Wolf and Goblin need a cast to object first"],
                0,
                "It won't invent their shared base class. Name it yourself: new Monster[] { ... }."),
            new QuizQuestion(
                "What does each slot of a `Monster[]` hold?",
                null,
                ["A reference to an object, which can be any kind of Monster", "A complete copy of a Monster", "Only the monster's name", "The monster's method table"],
                0,
                "Arrays of class types store references. The objects live on the heap, each with its own runtime type."),
            new QuizQuestion(
                "A bag holds potions, scrolls and swords, which all derive from Item. Which element type should its array use?",
                null,
                ["Item[]", "object[]", "Potion[]", "A separate array for each kind"],
                0,
                "The shared base class holds every kind and still offers Item's members. object[] would hold them too, but you could only use object's members."),
            new QuizQuestion(
                "What happens when this runs?",
                "Monster[] monsters = new Wolf[2];\nmonsters[0] = new Goblin();",
                ["It throws an ArrayTypeMismatchException", "It stores the goblin", "It doesn't compile", "The goblin becomes a wolf"],
                0,
                "Array covariance lets the code compile, but the array is really a Wolf[], so the runtime refuses the goblin."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.3.c1", "What is a polymorphic collection?", "A collection whose element type is a base class, holding many kinds of derived objects. One loop calls each object's own overrides."),
            new RecapCard("2.7.3.c2", "Why does new[] { new Wolf(), new Goblin() } fail?", "CS0826: the compiler only chooses among the elements' own types. Write new Monster[] { ... } or Monster[] pack = [...]."),
            new RecapCard("2.7.3.c3", "How do you total a virtual property across a mixed array?", "Start a total at 0, loop with foreach, and add each element's property. Each element supplies its own override."),
            new RecapCard("2.7.3.c4", "What is array covariance?", "A Wolf[] can be used as a Monster[], but storing a non-wolf in it throws an ArrayTypeMismatchException while the program runs."),
        ],
    };

    private static LessonContent IsAndAs() => new()
    {
        LessonId = "2.7.4",
        Concept = """
            Most of the time, polymorphism means you don't care which kind of monster you have. Sometimes you do. Only dragons have a hoard, and the loot screen wants it. You hold a `Monster`, and you need to ask: **is this a dragon, and if it is, can I use it as one?** C# gives you two operators for that: `is` and `as`.

            **An everyday picture.** A guard at the city gate asks each traveller, "Are you with the Ember Guild?" That's `is`: a yes-or-no answer. A better guard says, "If you are, show me your guild badge," and then uses the badge. That's `is` with a pattern. A third guard holds out a hand and says, "Your guild badge, please." Either a badge lands in it, or nothing does. That's `as`.

            **`is` asks a question.** `monster is Dragon` is `true` when the object is a `Dragon` or any class derived from `Dragon`, and `false` otherwise. It checks the runtime type, while the program runs. A null reference isn't any kind of object, so `null is Dragon` is always `false`.

            **`is` with a declaration pattern asks and unwraps in one go.** You met patterns in lesson 1.12.3. `monster is Dragon` uses a **type pattern**. Add a variable name, and it becomes a **declaration pattern**:

            ```
            if (monster is Dragon dragon)
            {
                Console.WriteLine(dragon.Hoard);
            }
            ```

            If the test passes, `dragon` is a new variable of type `Dragon` that refers to the same object, so you can use dragon-only members. You can only use it where the compiler knows the test passed. Use it after the `if`, and you get **CS0165**: Use of unassigned local variable 'dragon'. The opposite test is `is not`, as in `if (monster is not Dragon)`.

            **`as` tries a conversion.** `monster as Dragon` gives back the same object as a `Dragon` if it is one, and `null` if it isn't. It never throws. Because the answer might be null, its type is `Dragon?`, and you must check it before you use it:

            ```
            Dragon? dragon = monster as Dragon;
            if (dragon is not null)
            {
                Console.WriteLine(dragon.Hoard);
            }
            ```

            Forget the check, and the compiler warns **CS8602**: Dereference of a possibly null reference. If the program runs anyway, a monster that isn't a dragon crashes it with a `NullReferenceException`.

            **Which should you use?** Prefer `is` with a pattern. It tests and declares in one step, and the variable only exists where it's safe. `as` is older, and you'll see it a lot in existing code. `as` only works with types that can be null: `reward as int` fails with **CS0077**, but `reward is int gold` works fine.

            **The whole family, or one class?** `is` matches derived classes too, so a dire wolf `is Wolf`. To test for exactly one class, compare `GetType()` with `typeof(Wolf)`, which gives the type information for a class you name. You'll rarely need it.

            **Impossible tests are caught early.** When no object could ever pass, such as a variable declared as `Wolf` tested against an unrelated `Dragon`, a declaration pattern fails with **CS8121**: An expression of type 'Wolf' cannot be handled by a pattern of type 'Dragon', and `as` fails with **CS0039**. A plain `wolf is Dragon`, with no variable, only gets warning **CS0184**: The given expression is never of the provided ('Dragon') type.
            """,
        UnderTheHood = """
            `is`, `as` and declaration patterns all come down to one IL instruction, `isinst`. It takes a reference and a type, and:

            - if the reference is null, it gives back null;
            - if the object's runtime type is that type, or derives from it, it gives back the same reference;
            - otherwise, it gives back null.

            The runtime answers by comparing the object's method table with the type you asked about, then with its parent's, and so on up the chain. It's quick, and the runtime has fast paths for the common cases.

            From there:

            - `monster as Dragon` is `isinst` on its own. Its result is the answer, null or not.
            - `monster is Dragon` is `isinst`, followed by a check that the result isn't null.
            - `monster is Dragon dragon` is `isinst`, then storing the result in `dragon`, then the null check. The pattern tests once and keeps what it found. The older style, `is` followed by a cast, tests twice.

            None of these ever changes the object. `dragon` and `monster` refer to the very same thing on the heap. The new variable just has a more specific static type, so the compiler lets you use more members.

            `is` and `as` only use the conversions built into the language for checking types, such as reference conversions, and unboxing a value that was stored in an `object` (unit 2.9). They never run conversion code you write yourself (lesson 2.11.2). That's why `reward is int gold` can take a number back out of an `object`, but `reward as int` can't work: when the test fails, `as` must give back null, and an `int` can't be null. `reward as int?` is allowed, because an `int?` can be null.

            The compiler follows the results, too. After `if (dragon is not null)`, nullable analysis (lesson 2.1.7) knows `dragon` is safe inside the `if`. And because every class has exactly one parent, the compiler can prove that some tests can never succeed. That's where CS8121 and CS0039 come from: they save you from a check that would always be false.
            """,
        Examples =
        [
            new WorkedExample(
                "Asking with is",
                """
                Monster[] cave = [new Wolf(), new Dragon(), new Bat()];

                foreach (Monster monster in cave)
                {
                    if (monster is Dragon dragon)
                    {
                        Console.WriteLine($"The {dragon.Name} guards {dragon.Hoard} gold!");
                    }
                    else
                    {
                        Console.WriteLine($"The {monster.Name} has nothing worth taking.");
                    }
                }

                abstract class Monster
                {
                    public abstract string Name { get; }
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";
                }

                class Bat : Monster
                {
                    public override string Name => "bat";
                }

                class Dragon : Monster
                {
                    public override string Name => "dragon";

                    public int Hoard => 500;
                }
                """,
                """
                This prints `The wolf has nothing worth taking.`, `The dragon guards 500 gold!` and `The bat has nothing worth taking.`

                - `monster is Dragon dragon` checks each object's runtime type.
                - For the dragon, the test passes and `dragon` is the same object, seen as a `Dragon`. That's what makes `dragon.Hoard` legal.
                - For the others, the test fails, and the `else` branch uses `monster`, which still works for everything a `Monster` has.

                Try writing `monster.Hoard` in the `else` branch. You get CS1061, because a plain `Monster` has no hoard.
                """),
            new WorkedExample(
                "as and a null check",
                """
                Monster first = new Dragon();
                Monster second = new Wolf();

                Dragon? dragon = first as Dragon;
                if (dragon is not null)
                {
                    Console.WriteLine($"Hoard: {dragon.Hoard}");
                }

                Dragon? another = second as Dragon;
                Console.WriteLine(another is null ? "That's no dragon." : "Another dragon!");

                abstract class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class Dragon : Monster
                {
                    public int Hoard => 500;
                }
                """,
                """
                This prints `Hoard: 500`, then `That's no dragon.`

                - `first as Dragon` succeeds, so `dragon` refers to the dragon. Its type is `Dragon?`, so the `is not null` check comes first, and inside the `if` the compiler knows it's safe.
                - `second as Dragon` fails quietly: no crash, just `null`. The conditional operator (lesson 1.12.1) turns that into a message.

                Try deleting the `if` around the first `WriteLine`. It still prints the hoard, but you get warning CS8602, because the compiler can't be sure `dragon` isn't null.
                """),
            new WorkedExample(
                "is matches the whole family",
                """
                Monster[] foes = [new Wolf(), new DireWolf(), new Goblin()];

                foreach (Monster foe in foes)
                {
                    bool isWolf = foe is Wolf;
                    bool exactlyWolf = foe.GetType() == typeof(Wolf);
                    Console.WriteLine($"{foe.Name}: is Wolf {isWolf}, exactly Wolf {exactlyWolf}");
                }

                abstract class Monster
                {
                    public abstract string Name { get; }
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";
                }

                class DireWolf : Wolf
                {
                    public override string Name => "dire wolf";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";
                }
                """,
                """
                This prints:

                ```
                wolf: is Wolf True, exactly Wolf True
                dire wolf: is Wolf True, exactly Wolf False
                goblin: is Wolf False, exactly Wolf False
                ```

                - `foe is Wolf` is true for the wolf and for the dire wolf, because a `DireWolf` is a kind of `Wolf`.
                - `foe.GetType() == typeof(Wolf)` compares the exact runtime type with `Wolf`, so only the plain wolf matches.

                Almost always, `is` is the question you mean: code that works for wolves should work for every kind of wolf, too. Try adding an `AlphaWolf : DireWolf` to the array, and predict its line before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster monster = new DireWolf();
                Console.WriteLine(monster is Wolf);

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class DireWolf : Wolf
                {
                }
                """,
                "What does this print?",
                ["True", "False", "An error, because monster is declared as Monster", "DireWolf"],
                0,
                "is checks the runtime type, and matches derived classes too. A dire wolf is a kind of wolf."),
            new PredictQuestion(
                """
                Monster? nobody = null;
                Console.WriteLine(nobody is Monster);

                class Monster
                {
                }
                """,
                "What does this print?",
                ["False", "True", "It crashes with a NullReferenceException", "An error, because nobody might be null"],
                0,
                "is never crashes on null. A null reference isn't any kind of object, so the test is simply false."),
            new PredictQuestion(
                """
                Monster monster = new Bat();
                Dragon? dragon = monster as Dragon;
                Console.WriteLine(dragon is null);

                class Monster
                {
                }

                class Bat : Monster
                {
                }

                class Dragon : Monster
                {
                }
                """,
                "What does this print?",
                ["True", "False", "It crashes with an InvalidCastException", "An error, because a bat can't be a dragon"],
                0,
                "as never throws. A bat isn't a dragon, so as gives back null."),
            new PredictQuestion(
                """
                object reward = 50;
                int gold = reward as int;
                Console.WriteLine(gold);
                """,
                "What happens?",
                ["Error CS0077, because as needs a type that can be null", "It prints 50", "It prints 0", "It crashes when it runs"],
                0,
                "When as fails, it gives back null, and an int can't be null. reward is int gold works instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Spot the dragon",
                Prompt = "Inside the loop, use `is` to print `Dragon!` for a dragon and `Not a dragon` for anything else. The program should print `Not a dragon`, `Dragon!` and `Not a dragon`.",
                StarterCode = """
                    Monster[] cave = [new Wolf(), new Dragon(), new Bat()];

                    foreach (Monster monster in cave)
                    {
                        // Print "Dragon!" for a dragon, and "Not a dragon" for anything else.
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Dragon : Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Not a dragon\nDragon!\nNot a dragon",
                MustContain = ["is Dragon"],
                Hint = "if (monster is Dragon) { ... } else { ... }. You don't need a variable name, because you only want the answer.",
                Solution = """
                    Monster[] cave = [new Wolf(), new Dragon(), new Bat()];

                    foreach (Monster monster in cave)
                    {
                        if (monster is Dragon)
                        {
                            Console.WriteLine("Dragon!");
                        }
                        else
                        {
                            Console.WriteLine("Not a dragon");
                        }
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Dragon : Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Reach the hoard",
                Prompt = "The second line fails with **CS1061**: 'Monster' does not contain a definition for 'Hoard'. Use `if (monster is Dragon dragon)` and read the hoard through `dragon`, so the program prints `Hoard: 500`.",
                StarterCode = """
                    Monster monster = new Dragon();
                    Console.WriteLine($"Hoard: {monster.Hoard}");

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
                ExpectedOutput = "Hoard: 500",
                MustContain = ["is Dragon dragon"],
                MustNotContain = ["(Dragon)"],
                Hint = "Put the WriteLine inside the if, and change monster.Hoard to dragon.Hoard.",
                Solution = """
                    Monster monster = new Dragon();
                    if (monster is Dragon dragon)
                    {
                        Console.WriteLine($"Hoard: {dragon.Hoard}");
                    }

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask with as",
                Prompt = "Inside the loop, use `as` to get a `Dragon?` from `foe`, then check it for null. Print `The dragon's hoard: 500 gold` for a dragon, and `The {Name} has no hoard.` for anything else. The program should print `The dragon's hoard: 500 gold`, then `The wolf has no hoard.`",
                StarterCode = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        // Use as to get a Dragon? from foe, then check it for null.
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }
                    """,
                ExpectedOutput = "The dragon's hoard: 500 gold\nThe wolf has no hoard.",
                MustContain = [" as Dragon"],
                Hint = "Dragon? dragon = foe as Dragon; then if (dragon is not null) { ... } else { ... }. In the else branch, use foe.Name.",
                Solution = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        Dragon? dragon = foe as Dragon;
                        if (dragon is not null)
                        {
                            Console.WriteLine($"The {dragon.Name}'s hoard: {dragon.Hoard} gold");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} has no hoard.");
                        }
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "is works where as can't",
                Prompt = "An `object` variable can hold anything, even a number. The second line fails with **CS0077**: The as operator must be used with a reference type or nullable type ('int' is a non-nullable value type). Use `if (reward is int gold)` instead, so the program prints `Gold: 50`.",
                StarterCode = """
                    object reward = 50;
                    int gold = reward as int;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["is int gold"],
                Hint = "Replace the second line with the if, and move the WriteLine inside it.",
                Solution = """
                    object reward = 50;
                    if (reward is int gold)
                    {
                        Console.WriteLine($"Gold: {gold}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Count the undead",
                Prompt = "Skeletons and zombies are both kinds of `Undead`. Count every undead monster in the crypt with a single `is Undead` test, without naming `Skeleton` or `Zombie`, so the program prints `Undead: 3`.",
                StarterCode = """
                    Monster[] crypt = [new Skeleton(), new Rat(), new Zombie(), new Skeleton(), new Bat()];

                    int undead = 0;
                    // Count every kind of Undead.

                    Console.WriteLine($"Undead: {undead}");

                    abstract class Monster
                    {
                    }

                    abstract class Undead : Monster
                    {
                    }

                    class Skeleton : Undead
                    {
                    }

                    class Zombie : Undead
                    {
                    }

                    class Rat : Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Undead: 3",
                MustContain = ["is Undead"],
                MustNotContain = ["is Skeleton", "is Zombie"],
                Hint = "is matches derived classes, so one test against Undead catches both skeletons and zombies. Add 1 to undead each time it passes.",
                Solution = """
                    Monster[] crypt = [new Skeleton(), new Rat(), new Zombie(), new Skeleton(), new Bat()];

                    int undead = 0;
                    foreach (Monster monster in crypt)
                    {
                        if (monster is Undead)
                        {
                            undead++;
                        }
                    }

                    Console.WriteLine($"Undead: {undead}");

                    abstract class Monster
                    {
                    }

                    abstract class Undead : Monster
                    {
                    }

                    class Skeleton : Undead
                    {
                    }

                    class Zombie : Undead
                    {
                    }

                    class Rat : Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "First weapon in the bag",
                Prompt = "Find the first weapon in the bag, print `Equipped: {Name} ({Damage} damage)`, and stop looking with `break`. The program should print `Equipped: Sword (9 damage)`.",
                StarterCode = """
                    Item[] bag = [new Item("Rope"), new Item("Red potion"), new Weapon("Sword", 9), new Weapon("Axe", 12)];

                    // Equip the first weapon in the bag.

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }
                    """,
                ExpectedOutput = "Equipped: Sword (9 damage)",
                MustContain = ["is Weapon weapon", "break"],
                Hint = "Loop over the bag. When item is Weapon weapon, print using weapon.Name and weapon.Damage, then break out of the loop (lesson 1.5.6).",
                Solution = """
                    Item[] bag = [new Item("Rope"), new Item("Red potion"), new Weapon("Sword", 9), new Weapon("Axe", 12)];

                    foreach (Item item in bag)
                    {
                        if (item is Weapon weapon)
                        {
                            Console.WriteLine($"Equipped: {weapon.Name} ({weapon.Damage} damage)");
                            break;
                        }
                    }

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Healers in the party",
                Prompt = """
                    Use `as` to find the healers in the party. For each one, print `{Name} heals {Power}.` and add its power to `healing`. The program should print:

                    ```
                    Sister Wren heals 12.
                    Old Tamsin heals 8.
                    Healing per rest: 20
                    ```
                    """,
                StarterCode = """
                    Companion[] party = [new Companion("Knight"), new Healer("Sister Wren", 12), new Companion("Bard"), new Healer("Old Tamsin", 8)];

                    int healing = 0;
                    // Use as to find the healers, and add up how much they heal.

                    Console.WriteLine($"Healing per rest: {healing}");

                    class Companion(string name)
                    {
                        public string Name => name;
                    }

                    class Healer(string name, int power) : Companion(name)
                    {
                        public int Power => power;
                    }
                    """,
                ExpectedOutput = "Sister Wren heals 12.\nOld Tamsin heals 8.\nHealing per rest: 20",
                MustContain = [" as Healer"],
                Hint = "In a foreach, write Healer? healer = companion as Healer; and only use healer inside if (healer is not null).",
                Solution = """
                    Companion[] party = [new Companion("Knight"), new Healer("Sister Wren", 12), new Companion("Bard"), new Healer("Old Tamsin", 8)];

                    int healing = 0;
                    foreach (Companion companion in party)
                    {
                        Healer? healer = companion as Healer;
                        if (healer is not null)
                        {
                            Console.WriteLine($"{healer.Name} heals {healer.Power}.");
                            healing += healer.Power;
                        }
                    }

                    Console.WriteLine($"Healing per rest: {healing}");

                    class Companion(string name)
                    {
                        public string Name => name;
                    }

                    class Healer(string name, int power) : Companion(name)
                    {
                        public int Power => power;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Sort the loot",
                Prompt = """
                    Describe each piece of loot, using `is` with a declaration pattern for weapons and for potions. Anything else is junk. Count the weapons and add up the healing as you go, then print the totals:

                    ```
                    Sword: weapon, 9 damage
                    Red potion: potion, heals 20
                    Bent nail: junk
                    Axe: weapon, 12 damage
                    Blue potion: potion, heals 15
                    Weapons: 2, healing: 35
                    ```
                    """,
                StarterCode = """
                    Item[] loot = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Bent nail"), new Weapon("Axe", 12), new Potion("Blue potion", 15)];

                    // Describe each item, then print the totals.

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
                ExpectedOutput = "Sword: weapon, 9 damage\nRed potion: potion, heals 20\nBent nail: junk\nAxe: weapon, 12 damage\nBlue potion: potion, heals 15\nWeapons: 2, healing: 35",
                MustContain = ["is Weapon weapon", "is Potion potion"],
                MustNotContain = ["35"],
                Hint = "Use if (item is Weapon weapon) { ... } else if (item is Potion potion) { ... } else { ... } inside the loop, with two counters declared before it.",
                Solution = """
                    Item[] loot = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Bent nail"), new Weapon("Axe", 12), new Potion("Blue potion", 15)];

                    int weapons = 0;
                    int healing = 0;
                    foreach (Item item in loot)
                    {
                        if (item is Weapon weapon)
                        {
                            Console.WriteLine($"{weapon.Name}: weapon, {weapon.Damage} damage");
                            weapons++;
                        }
                        else if (item is Potion potion)
                        {
                            Console.WriteLine($"{potion.Name}: potion, heals {potion.Healing}");
                            healing += potion.Healing;
                        }
                        else
                        {
                            Console.WriteLine($"{item.Name}: junk");
                        }
                    }

                    Console.WriteLine($"Weapons: {weapons}, healing: {healing}");

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.4.d1",
                Prompt = "This should print `A dragon!`, then `Hoard: 500`. The compiler says **CS0165**: Use of unassigned local variable 'dragon'. The pattern variable only has a value where the test is known to have passed.",
                BrokenCode = """
                    Monster monster = new Dragon();

                    if (monster is Dragon dragon)
                    {
                        Console.WriteLine("A dragon!");
                    }

                    Console.WriteLine($"Hoard: {dragon.Hoard}");

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
                ExpectedOutput = "A dragon!\nHoard: 500",
                Hint = "After the if, the compiler can't be sure the test passed. Move the second WriteLine to where it can.",
                Solution = """
                    Monster monster = new Dragon();

                    if (monster is Dragon dragon)
                    {
                        Console.WriteLine("A dragon!");
                        Console.WriteLine($"Hoard: {dragon.Hoard}");
                    }

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.4.d2",
                Prompt = "This should print `Hoard: 500`, then `No hoard here.` It prints the first line, then crashes with a **NullReferenceException** on the wolf. The compiler warned you first: **CS8602**: Dereference of a possibly null reference.",
                BrokenCode = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        Dragon? dragon = foe as Dragon;
                        Console.WriteLine($"Hoard: {dragon.Hoard}");
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
                ExpectedOutput = "Hoard: 500\nNo hoard here.",
                Hint = "as gives back null for the wolf. Check dragon for null before reading its Hoard, and print the other message when it is null.",
                Solution = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        Dragon? dragon = foe as Dragon;
                        if (dragon is not null)
                        {
                            Console.WriteLine($"Hoard: {dragon.Hoard}");
                        }
                        else
                        {
                            Console.WriteLine("No hoard here.");
                        }
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When `monster` refers to a dragon, what does `monster is Dragon dragon` do?",
                null,
                ["Gives true, and a Dragon variable for the same object", "Makes a copy of the monster as a new Dragon", "Changes the object's type to Dragon", "Gives the dragon's name"],
                0,
                "The pattern tests the runtime type and, when it passes, gives you a variable with the more specific static type. The object itself never changes."),
            new QuizQuestion(
                "What does `monster as Dragon` give back when `monster` is a wolf?",
                null,
                ["null", "An empty Dragon", "The wolf, still as a Monster", "It throws an InvalidCastException"],
                0,
                "as never throws. When the object isn't that type, the answer is null, so check before you use it."),
            new QuizQuestion(
                "Why does `int gold = reward as int;` fail with CS0077?",
                null,
                ["as gives null when it fails, and an int can't be null", "reward must be turned into a string first", "as only works on arrays", "int isn't a real type"],
                0,
                "Use reward is int gold instead. A pattern doesn't need null to say no."),
            new QuizQuestion(
                "DireWolf derives from Wolf. Is `direWolf is Wolf` true?",
                null,
                ["Yes: is matches the class and anything derived from it", "No: is only matches the exact class", "Only if DireWolf overrides something", "It doesn't compile"],
                0,
                "To test for one exact class, compare GetType() with typeof(Wolf). You'll rarely need to."),
            new QuizQuestion(
                "Which is the preferred way to check for a dragon and use it, in modern C#?",
                null,
                ["if (monster is Dragon dragon) { ... }", "Read monster.Hoard and hope it's a dragon", "Compare monster.GetType().Name with \"Dragon\"", "Dragon? d = monster as Dragon; with no null check"],
                0,
                "It tests once, declares the variable, and only lets you use it where the test passed."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.4.c1", "What does x is Dragon test?", "Whether the object x refers to is a Dragon, or derives from Dragon. It's always false for null."),
            new RecapCard("2.7.4.c2", "What does if (x is Dragon d) add?", "When the test passes, d is a Dragon variable for the same object, ready to use inside the if."),
            new RecapCard("2.7.4.c3", "What does x as Dragon give back?", "The same object as a Dragon?, or null if it isn't a dragon. Check for null before using it."),
            new RecapCard("2.7.4.c4", "Why doesn't o as int compile?", "as gives back null when it fails, and an int can't be null (CS0077). Use o is int n instead."),
        ],
    };

    private static LessonContent DowncastingSafely() => new()
    {
        LessonId = "2.7.5",
        Concept = """
            **Downcasting** means going from a base type to a derived type: you hold a `Monster`, and you want a `Dragon`. It's the opposite of the upcast from lesson 2.7.1, and it's the risky direction.

            - **Upcast**, derived to base: `Monster monster = dragon;` Every dragon is a monster, so it's implicit and can never fail.
            - **Downcast**, base to derived: `Dragon dragon = (Dragon)monster;` Not every monster is a dragon, so you must write a **cast**, and it can fail.

            **An everyday picture.** The quartermaster hands you a crate stamped "supplies". Shouting "It's a crossbow!" and reaching in for the trigger is a cast: if you're wrong, things go badly. Looking inside first is `is`. Checking costs a moment; guessing wrong can cost the fight.

            **The plain cast.** `(Dragon)monster` tells the compiler, "Trust me, this is a dragon." The compiler accepts it, because a `Monster` might be a dragon. The runtime still checks, and if the object is anything else, the program stops with an **InvalidCastException**. Only use a plain cast when you know for certain, because you just made the object or already checked it.

            **Leave the cast out**, and you get **CS0266**: Cannot implicitly convert type 'Monster' to 'Dragon'. An explicit conversion exists (are you missing a cast?). The compiler is reminding you that this direction can fail. Don't add a cast just to silence it. Decide what should happen to the monsters that aren't dragons.

            **Impossible casts don't compile.** `(Dragon)wolf`, where `wolf` is declared as a `Wolf` and the two classes are unrelated, is **CS0030**: Cannot convert type 'Wolf' to 'Dragon'.

            **The safe ways to downcast:**

            1. **`is` with a pattern** (lesson 2.7.4): `if (monster is Dragon dragon) { ... }`
            2. **A guard clause with `is not`** (lesson 1.12.5). Deal with the wrong type first and leave, and the variable is ready for the rest of the method.
            3. **`as` and a null check** (lesson 2.7.4).
            4. **A switch on type**, when there are several kinds to handle. Each arm tests a type, and can name a variable.

            Here are the guard clause and the switch:

            ```
            if (monster is not Dragon dragon)
            {
                return "Nothing to loot.";
            }

            return $"You loot {dragon.Hoard} gold.";
            ```

            ```
            string plan = monster switch
            {
                Dragon dragon => $"Sneak past {dragon.Hoard} gold.",
                Wolf => "Throw it a bone.",
                _ => "Fight.",
            };
            ```

            `Wolf =>` tests the type without naming a variable, and `_` catches everything else. A switch statement does the same with `case Dragon dragon:` (lessons 1.4.10 and 1.12.2).

            **Order matters in a type switch.** Arms are tried from the top, and a `DireWolf` is also a `Wolf`. Put `Wolf` before `DireWolf`, and the dire wolf arm can never be reached. A switch expression reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. A switch statement reports **CS8120**. Put the most specific types first.

            **A warning sign.** If you're downcasting to decide how an object behaves, the behaviour probably belongs in a virtual method instead, and the next lesson shows how. Downcasting is the right tool when the decision belongs to someone else, such as a codex page describing each foe, or a merchant setting prices.
            """,
        UnderTheHood = """
            A cast to a class type compiles to the IL instruction `castclass`. It runs the same test as `isinst` from lesson 2.7.4. The only difference is what happens when the test fails: `isinst` gives back null, and `castclass` throws an `InvalidCastException`. That's the whole difference between `as` and a cast. On Windows, the exception's message names both types, such as Unable to cast object of type 'Wolf' to type 'Dragon'. On a phone, the message can be shorter, but the exception is the same.

            An upcast produces no instruction at all. The compiler already knows every `Dragon` is a `Monster`, so it just uses the reference as it is. That's why upcasts are free.

            Casting a null reference to a class type doesn't throw: `castclass` lets null straight through. So a cast of a null `Monster` gives you a null `Dragon`, which crashes later, when you use it, far from the real mistake. Patterns behave the other way: `null is Dragon` is false, and `case Dragon dragon:` never matches null. That's one more reason patterns are safer.

            A switch on type compiles to a series of type tests. The compiler is free to arrange them however it likes, but the result always matches trying the arms in the order you wrote them. While it builds the tests, it works out which arms can ever be reached. If every object an arm could match has already been taken by an earlier arm, running it would be pointless, so the compiler stops with CS8510 or CS8120 instead of keeping dead code.

            A switch expression must produce a value for every input. If the compiler can see inputs that no arm handles, it gives warning **CS8509**: The switch expression does not handle all possible values of its input type. If one of those inputs turns up while the program runs, it throws a `SwitchExpressionException`. New derived classes can always be written later, so a switch on a class type nearly always needs a final `_` arm.

            Casts and patterns both check the runtime type, so neither can be fooled. There's no way to make a wolf pass as a dragon: the object's method table pointer is set when it's created and never changes.
            """,
        Examples =
        [
            new WorkedExample(
                "A cast you can trust",
                """
                Monster monster = new Dragon();
                Dragon dragon = (Dragon)monster;

                Console.WriteLine($"Hoard: {dragon.Hoard}");
                Console.WriteLine(object.ReferenceEquals(monster, dragon));

                abstract class Monster
                {
                }

                class Dragon : Monster
                {
                    public int Hoard => 500;
                }
                """,
                """
                This prints `Hoard: 500`, then `True`.

                - `(Dragon)monster` is safe here, because the line above created a dragon. Nothing in between could change that.
                - `object.ReferenceEquals` checks whether two variables refer to the very same object. They do: the cast didn't copy or change anything, it only gave the compiler a more specific view.

                Try adding `class Wolf : Monster { }` at the bottom and changing the first line to `Monster monster = new Wolf();`. It still compiles, but running it crashes with an InvalidCastException, because a wolf isn't a dragon.
                """),
            new WorkedExample(
                "A plan for each kind of foe",
                """
                Monster[] foes = [new Dragon(), new Wolf(), new Goblin()];

                foreach (Monster foe in foes)
                {
                    Console.WriteLine(Plan(foe));
                }

                static string Plan(Monster foe) => foe switch
                {
                    Dragon dragon => $"Sneak past the dragon and its {dragon.Hoard} gold.",
                    Wolf wolf => $"Throw a bone to the pack of {wolf.PackSize}.",
                    _ => $"Fight the {foe.Name}.",
                };

                abstract class Monster
                {
                    public abstract string Name { get; }
                }

                class Dragon : Monster
                {
                    public override string Name => "dragon";

                    public int Hoard => 500;
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";

                    public int PackSize => 4;
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";
                }
                """,
                """
                This prints `Sneak past the dragon and its 500 gold.`, `Throw a bone to the pack of 4.` and `Fight the goblin.`

                - Each arm is a declaration pattern. `Dragon dragon` tests the type and, if it matches, names a `Dragon` variable for that arm only.
                - `Wolf wolf` does the same for wolves, so the arm can read `PackSize`.
                - `_` catches anything else. It uses `foe`, which works for every monster.

                Planning a fight is the player's decision, not the monster's, so a switch on type fits here. Try adding a `Bat` to the array: it falls into the `_` arm without any change to `Plan`.
                """),
            new WorkedExample(
                "A guard clause with is not",
                """
                Console.WriteLine(Tame(new Wolf()));
                Console.WriteLine(Tame(new Goblin()));

                static string Tame(Monster monster)
                {
                    if (monster is not Beast beast)
                    {
                        return $"The {monster.Name} won't be tamed.";
                    }

                    return $"You feed the {beast.Name} some {beast.FavouriteFood}. It follows you now.";
                }

                abstract class Monster
                {
                    public abstract string Name { get; }
                }

                abstract class Beast : Monster
                {
                    public abstract string FavouriteFood { get; }
                }

                class Wolf : Beast
                {
                    public override string Name => "wolf";

                    public override string FavouriteFood => "dried venison";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";
                }
                """,
                """
                This prints `You feed the wolf some dried venison. It follows you now.`, then `The goblin won't be tamed.`

                - `monster is not Beast beast` is true when the monster isn't a beast. That case is handled first, and the method returns straight away.
                - If the method gets past the `if`, the test must have been false, so the monster is a beast. The compiler knows that, so `beast` is ready to use for the rest of the method.

                This is the guard clause shape from lesson 1.12.5: deal with the case you can't handle, then get on with the main job without extra nesting. Try adding a `Boar : Beast` that likes acorns, and tame one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster monster = new Wolf();
                Dragon dragon = (Dragon)monster;
                Console.WriteLine("Got a dragon");

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class Dragon : Monster
                {
                }
                """,
                "What happens?",
                ["It compiles, then crashes with an InvalidCastException", "It prints Got a dragon", "Error CS0266", "dragon is null, and it prints Got a dragon"],
                0,
                "A Monster might be a dragon, so the compiler allows the cast. The runtime checks the real object, finds a wolf, and throws."),
            new PredictQuestion(
                """
                Monster monster = new Dragon();
                Dragon dragon = monster;

                class Monster
                {
                }

                class Dragon : Monster
                {
                }
                """,
                "What happens?",
                ["Error CS0266, because a downcast needs an explicit cast", "It works, because the object is a dragon", "It crashes when it runs", "dragon is null"],
                0,
                "The compiler only knows the static type, Monster. Going down to Dragon can fail, so it won't do it silently."),
            new PredictQuestion(
                """
                Monster monster = new DireWolf();
                string kind = monster switch
                {
                    DireWolf => "dire wolf",
                    Wolf => "wolf",
                    _ => "something else",
                };
                Console.WriteLine(kind);

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class DireWolf : Wolf
                {
                }
                """,
                "What does this print?",
                ["dire wolf", "wolf", "dire wolf, then wolf", "Error CS8510"],
                0,
                "Arms are tried in order, and the first match wins. DireWolf comes first, so it matches before Wolf gets a chance."),
            new PredictQuestion(
                """
                Monster monster = new DireWolf();
                string kind = monster switch
                {
                    Wolf => "wolf",
                    DireWolf => "dire wolf",
                    _ => "something else",
                };
                Console.WriteLine(kind);

                class Monster
                {
                }

                class Wolf : Monster
                {
                }

                class DireWolf : Wolf
                {
                }
                """,
                "What happens?",
                ["Error CS8510, because the DireWolf arm can never be reached", "It prints wolf", "It prints dire wolf", "It prints something else"],
                0,
                "Every dire wolf is a wolf, so the Wolf arm takes them all first. The compiler refuses to keep an arm that can never run."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the cast",
                Prompt = "The compiler says **CS0266**: Cannot implicitly convert type 'Monster' to 'Dragon'. An explicit conversion exists (are you missing a cast?). The line before creates a dragon, so a plain cast is safe here. Add it, so the program prints `Hoard: 500`.",
                StarterCode = """
                    Monster monster = new Dragon();
                    Dragon dragon = monster;
                    Console.WriteLine($"Hoard: {dragon.Hoard}");

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
                ExpectedOutput = "Hoard: 500",
                MustContain = ["(Dragon)monster"],
                Hint = "A cast is the type in brackets, written in front of the value: (Dragon)monster.",
                Solution = """
                    Monster monster = new Dragon();
                    Dragon dragon = (Dragon)monster;
                    Console.WriteLine($"Hoard: {dragon.Hoard}");

                    abstract class Monster
                    {
                    }

                    class Dragon : Monster
                    {
                        public int Hoard => 500;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Check before you cast",
                Prompt = "This prints `Hoard: 500`, then crashes with an **InvalidCastException** on the wolf. Replace the cast with `is` and a declaration pattern. Print `Hoard: 500` for the dragon and `The wolf has no hoard.` for the wolf.",
                StarterCode = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        Dragon dragon = (Dragon)foe;
                        Console.WriteLine($"Hoard: {dragon.Hoard}");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }
                    """,
                ExpectedOutput = "Hoard: 500\nThe wolf has no hoard.",
                MustContain = ["is Dragon dragon"],
                MustNotContain = ["(Dragon)"],
                Hint = "if (foe is Dragon dragon) { ... } else { ... }. In the else branch, use foe.Name.",
                Solution = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        if (foe is Dragon dragon)
                        {
                            Console.WriteLine($"Hoard: {dragon.Hoard}");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} has no hoard.");
                        }
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Battle cries by type",
                Prompt = "Set `cry` with a switch expression on `companion`: a knight shouts `Shields up!`, a ranger shouts `{Arrows} arrows ready!`, and anyone else shouts `Everyone, sing!`. The program should print `Shields up!`, `12 arrows ready!` and `Everyone, sing!`.",
                StarterCode = """
                    Companion[] party = [new Knight(), new Ranger(12), new Bard()];

                    foreach (Companion companion in party)
                    {
                        string cry = "";
                        // Set cry with a switch expression on companion's type.
                        Console.WriteLine(cry);
                    }

                    abstract class Companion
                    {
                    }

                    class Knight : Companion
                    {
                    }

                    class Ranger(int arrows) : Companion
                    {
                        public int Arrows => arrows;
                    }

                    class Bard : Companion
                    {
                    }
                    """,
                ExpectedOutput = "Shields up!\n12 arrows ready!\nEveryone, sing!",
                MustContain = ["companion switch"],
                Hint = "string cry = companion switch { Knight => ..., Ranger ranger => ..., _ => ... }; The ranger arm needs a variable name so it can read Arrows.",
                Solution = """
                    Companion[] party = [new Knight(), new Ranger(12), new Bard()];

                    foreach (Companion companion in party)
                    {
                        string cry = companion switch
                        {
                            Knight => "Shields up!",
                            Ranger ranger => $"{ranger.Arrows} arrows ready!",
                            _ => "Everyone, sing!",
                        };
                        Console.WriteLine(cry);
                    }

                    abstract class Companion
                    {
                    }

                    class Knight : Companion
                    {
                    }

                    class Ranger(int arrows) : Companion
                    {
                        public int Arrows => arrows;
                    }

                    class Bard : Companion
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A guard clause",
                Prompt = "`Brew` crashes when it's given rope, because of the cast. Replace the cast with a guard clause using `is not Herb herb`, which returns `You can't brew {Name}.` for anything that isn't a herb. The program should print `You brew a tonic from Moonleaf. It heals 20.`, then `You can't brew Rope.`",
                StarterCode = """
                    Console.WriteLine(Brew(new Herb("Moonleaf", 4)));
                    Console.WriteLine(Brew(new Item("Rope")));

                    static string Brew(Item item)
                    {
                        Herb herb = (Herb)item;
                        return $"You brew a tonic from {herb.Name}. It heals {herb.Potency * 5}.";
                    }

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Herb(string name, int potency) : Item(name)
                    {
                        public int Potency => potency;
                    }
                    """,
                ExpectedOutput = "You brew a tonic from Moonleaf. It heals 20.\nYou can't brew Rope.",
                MustContain = ["is not Herb herb"],
                MustNotContain = ["(Herb)"],
                Hint = "if (item is not Herb herb) { return ...; } goes first. After it, herb is ready to use, so the last line stays as it is.",
                Solution = """
                    Console.WriteLine(Brew(new Herb("Moonleaf", 4)));
                    Console.WriteLine(Brew(new Item("Rope")));

                    static string Brew(Item item)
                    {
                        if (item is not Herb herb)
                        {
                            return $"You can't brew {item.Name}.";
                        }

                        return $"You brew a tonic from {herb.Name}. It heals {herb.Potency * 5}.";
                    }

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Herb(string name, int potency) : Item(name)
                    {
                        public int Potency => potency;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Most specific first",
                Prompt = "The compiler says **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix the order of the arms, so the program prints `A wolf.`, `A huge dire wolf.` and `Something else.`",
                StarterCode = """
                    Monster[] pack = [new Wolf(), new DireWolf(), new Bat()];

                    foreach (Monster monster in pack)
                    {
                        Console.WriteLine(Describe(monster));
                    }

                    static string Describe(Monster monster) => monster switch
                    {
                        Wolf => "A wolf.",
                        DireWolf => "A huge dire wolf.",
                        _ => "Something else.",
                    };

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class DireWolf : Wolf
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
                ExpectedOutput = "A wolf.\nA huge dire wolf.\nSomething else.",
                Hint = "Every dire wolf is a wolf, so the Wolf arm catches them first. Which arm should be tried before the other?",
                Solution = """
                    Monster[] pack = [new Wolf(), new DireWolf(), new Bat()];

                    foreach (Monster monster in pack)
                    {
                        Console.WriteLine(Describe(monster));
                    }

                    static string Describe(Monster monster) => monster switch
                    {
                        DireWolf => "A huge dire wolf.",
                        Wolf => "A wolf.",
                        _ => "Something else.",
                    };

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class DireWolf : Wolf
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A switch statement on type",
                Prompt = """
                    Use a switch statement on `item`, with `case Weapon weapon:` and `case Potion potion:`.

                    - For a weapon, print `{Name}: {Damage} damage`.
                    - For a potion, print `{Name}: heals {Healing}`, and add its healing to `healing`.
                    - For anything else, print its name.

                    The program should print:

                    ```
                    Sword: 9 damage
                    Red potion: heals 20
                    Rope
                    Blue potion: heals 15
                    Total healing: 35
                    ```
                    """,
                StarterCode = """
                    Item[] bag = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Rope"), new Potion("Blue potion", 15)];

                    int healing = 0;
                    foreach (Item item in bag)
                    {
                        // Use a switch statement on item: weapons, potions, and everything else.
                    }

                    Console.WriteLine($"Total healing: {healing}");

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
                ExpectedOutput = "Sword: 9 damage\nRed potion: heals 20\nRope\nBlue potion: heals 15\nTotal healing: 35",
                MustContain = ["switch (item)", "case Weapon weapon:", "case Potion potion:"],
                MustNotContain = ["35"],
                Hint = "A switch statement suits this, because the potion case does two things. End each section with break;, and use default: for everything else.",
                Solution = """
                    Item[] bag = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Rope"), new Potion("Blue potion", 15)];

                    int healing = 0;
                    foreach (Item item in bag)
                    {
                        switch (item)
                        {
                            case Weapon weapon:
                                Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                                break;
                            case Potion potion:
                                Console.WriteLine($"{potion.Name}: heals {potion.Healing}");
                                healing += potion.Healing;
                                break;
                            default:
                                Console.WriteLine(item.Name);
                                break;
                        }
                    }

                    Console.WriteLine($"Total healing: {healing}");

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What the merchant pays",
                Prompt = """
                    Prices are the merchant's rules, not the items', so a switch on type fits. Write `static int SellPrice(Item item)` as a switch expression:

                    - a weapon sells for its damage × 3,
                    - a potion sells for its healing / 2, using integer division,
                    - anything else sells for 1.

                    The program should print:

                    ```
                    Sword: 27 gold
                    Red potion: 10 gold
                    Bent nail: 1 gold
                    Axe: 36 gold
                    Total: 74 gold
                    ```
                    """,
                StarterCode = """
                    Item[] bag = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Bent nail"), new Weapon("Axe", 12)];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        int price = SellPrice(item);
                        Console.WriteLine($"{item.Name}: {price} gold");
                        total += price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    // Write SellPrice here.

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
                ExpectedOutput = "Sword: 27 gold\nRed potion: 10 gold\nBent nail: 1 gold\nAxe: 36 gold\nTotal: 74 gold",
                MustContain = ["item switch", "_ =>"],
                MustNotContain = ["74"],
                Hint = "static int SellPrice(Item item) => item switch { Weapon weapon => ..., Potion potion => ..., _ => 1, };",
                Solution = """
                    Item[] bag = [new Weapon("Sword", 9), new Potion("Red potion", 20), new Item("Bent nail"), new Weapon("Axe", 12)];

                    int total = 0;
                    foreach (Item item in bag)
                    {
                        int price = SellPrice(item);
                        Console.WriteLine($"{item.Name}: {price} gold");
                        total += price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    static int SellPrice(Item item) => item switch
                    {
                        Weapon weapon => weapon.Damage * 3,
                        Potion potion => potion.Healing / 2,
                        _ => 1,
                    };

                    class Item(string name)
                    {
                        public string Name => name;
                    }

                    class Weapon(string name, int damage) : Item(name)
                    {
                        public int Damage => damage;
                    }

                    class Potion(string name, int amount) : Item(name)
                    {
                        public int Healing => amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Write the codex",
                Prompt = """
                    The codex describes each foe the player has met. That's the codex's job, not the monsters', so a switch on type is the right tool. Write `static string Entry(Monster monster)`:

                    - a wolf: `Wolf: hunts in packs of {PackSize}.`
                    - a dragon: `Dragon: sleeps on {Hoard} gold.`, with ` Do not wake it.` on the end when the hoard is 500 or more.
                    - a lich: `Lich: bound to {Phylacteries} phylacteries.`
                    - anything else: `{Name}: no notes yet.`

                    The program should print:

                    ```
                    Wolf: hunts in packs of 3.
                    Dragon: sleeps on 800 gold. Do not wake it.
                    Goblin: no notes yet.
                    Lich: bound to 2 phylacteries.
                    Dragon: sleeps on 120 gold.
                    ```
                    """,
                StarterCode = """
                    Monster[] seen = [new Wolf(3), new Dragon(800), new Goblin(), new Lich(2), new Dragon(120)];

                    foreach (Monster monster in seen)
                    {
                        Console.WriteLine(Entry(monster));
                    }

                    // Write Entry here.

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf(int packSize) : Monster
                    {
                        public override string Name => "Wolf";

                        public int PackSize => packSize;
                    }

                    class Dragon(int hoard) : Monster
                    {
                        public override string Name => "Dragon";

                        public int Hoard => hoard;
                    }

                    class Lich(int phylacteries) : Monster
                    {
                        public override string Name => "Lich";

                        public int Phylacteries => phylacteries;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }
                    """,
                ExpectedOutput = "Wolf: hunts in packs of 3.\nDragon: sleeps on 800 gold. Do not wake it.\nGoblin: no notes yet.\nLich: bound to 2 phylacteries.\nDragon: sleeps on 120 gold.",
                MustContain = ["Wolf wolf", "Dragon dragon", "Lich lich"],
                Hint = "A switch expression with an arm for each type, and _ for the rest. For the dragon, join the main text to (dragon.Hoard >= 500 ? \" Do not wake it.\" : \"\") with +.",
                Solution = """
                    Monster[] seen = [new Wolf(3), new Dragon(800), new Goblin(), new Lich(2), new Dragon(120)];

                    foreach (Monster monster in seen)
                    {
                        Console.WriteLine(Entry(monster));
                    }

                    static string Entry(Monster monster) => monster switch
                    {
                        Wolf wolf => $"Wolf: hunts in packs of {wolf.PackSize}.",
                        Dragon dragon => $"Dragon: sleeps on {dragon.Hoard} gold." + (dragon.Hoard >= 500 ? " Do not wake it." : ""),
                        Lich lich => $"Lich: bound to {lich.Phylacteries} phylacteries.",
                        _ => $"{monster.Name}: no notes yet.",
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf(int packSize) : Monster
                    {
                        public override string Name => "Wolf";

                        public int PackSize => packSize;
                    }

                    class Dragon(int hoard) : Monster
                    {
                        public override string Name => "Dragon";

                        public int Hoard => hoard;
                    }

                    class Lich(int phylacteries) : Monster
                    {
                        public override string Name => "Lich";

                        public int Phylacteries => phylacteries;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "Goblin";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.5.d1",
                Prompt = "This prints `You take 500 gold.`, then crashes with an **InvalidCastException**, because a goblin isn't a dragon. Make `Loot` return `The goblin has nothing.` for anything that isn't a dragon.",
                BrokenCode = """
                    Console.WriteLine(Loot(new Dragon()));
                    Console.WriteLine(Loot(new Goblin()));

                    static string Loot(Monster monster)
                    {
                        Dragon dragon = (Dragon)monster;
                        return $"You take {dragon.Hoard} gold.";
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }
                    """,
                ExpectedOutput = "You take 500 gold.\nThe goblin has nothing.",
                Hint = "Check before you cast. A guard clause with is not Dragon dragon handles the goblin first, using monster.Name.",
                Solution = """
                    Console.WriteLine(Loot(new Dragon()));
                    Console.WriteLine(Loot(new Goblin()));

                    static string Loot(Monster monster)
                    {
                        if (monster is not Dragon dragon)
                        {
                            return $"The {monster.Name} has nothing.";
                        }

                        return $"You take {dragon.Hoard} gold.";
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "dragon";

                        public int Hoard => 500;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.5.d2",
                Prompt = "This should print `Run from the Dragon!`, then `Fight the Wolf.` The compiler says **CS8120**: The switch case is unreachable. It has already been handled by a previous case or it is impossible to match.",
                BrokenCode = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        switch (foe)
                        {
                            case Monster monster:
                                Console.WriteLine($"Fight the {monster.Name}.");
                                break;
                            case Dragon dragon:
                                Console.WriteLine($"Run from the {dragon.Name}!");
                                break;
                        }
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "Dragon";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";
                    }
                    """,
                ExpectedOutput = "Run from the Dragon!\nFight the Wolf.",
                Hint = "Every foe is a Monster, so the first case catches everything, dragons included. Put the dragon case first, and use default: for the rest.",
                Solution = """
                    Monster[] foes = [new Dragon(), new Wolf()];

                    foreach (Monster foe in foes)
                    {
                        switch (foe)
                        {
                            case Dragon dragon:
                                Console.WriteLine($"Run from the {dragon.Name}!");
                                break;
                            default:
                                Console.WriteLine($"Fight the {foe.Name}.");
                                break;
                        }
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Dragon : Monster
                    {
                        public override string Name => "Dragon";
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "Wolf";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Dragon derives from Monster. Which conversion needs an explicit cast?",
                null,
                ["Monster to Dragon", "Dragon to Monster", "Dragon to object", "None of them"],
                0,
                "Going down from base to derived can fail, so C# makes you ask for it. Going up is always safe and implicit."),
            new QuizQuestion(
                "What happens when `(Dragon)monster` runs and `monster` holds a wolf?",
                null,
                ["It throws an InvalidCastException", "It gives back null", "It turns the wolf into a dragon", "Nothing: it carries on with the wolf"],
                0,
                "A cast checks the runtime type and throws when it's wrong. as gives back null instead."),
            new QuizQuestion(
                "Why does putting `Wolf =>` before `DireWolf =>` in a switch expression fail?",
                null,
                ["Every dire wolf is a wolf, so the DireWolf arm could never run (CS8510)", "Arms must be in alphabetical order", "A switch can only test one type", "DireWolf needs a variable name"],
                0,
                "Arms are tried from the top. Put the most specific types first."),
            new QuizQuestion(
                "What does a cast do to the object?",
                null,
                ["Nothing: it's the same object, and only the static type changes", "It makes a copy of the right type", "It removes the base class's members", "It changes the object's runtime type"],
                0,
                "A cast only changes how the compiler lets you see the object. object.ReferenceEquals shows both variables refer to the same thing."),
            new QuizQuestion(
                "When is a plain cast like `(Dragon)monster` fine?",
                null,
                ["When you know for certain it's a dragon, for example because you just created it", "Whenever the compiler allows it", "Never: casts always crash", "Only inside a switch"],
                0,
                "If there's any doubt, use is, is not or a switch instead, so the other cases are handled on purpose."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.5.c1", "Upcast vs downcast", "An upcast (Dragon to Monster) is implicit and always safe. A downcast (Monster to Dragon) needs a cast or a pattern, because it can fail."),
            new RecapCard("2.7.5.c2", "What happens when a cast fails?", "The runtime throws an InvalidCastException and the program stops, unless something catches it (unit 4.1)."),
            new RecapCard("2.7.5.c3", "Name four safe ways to downcast.", "is with a pattern, a guard clause with is not, as with a null check, and a switch on type."),
            new RecapCard("2.7.5.c4", "Why put specific types first in a type switch?", "Arms are tried in order, so a general type first catches the specific ones too. The compiler reports CS8510 (expressions) or CS8120 (statements)."),
        ],
    };

    private static LessonContent ReplacingSwitchWithPolymorphism() => new()
    {
        LessonId = "2.7.6",
        Concept = """
            Lesson 2.7.5 ended with a warning sign. This lesson is the cure.

            Picture a game that keeps each monster's kind in an enum (lesson 1.16.1), and switches on it wherever monsters differ:

            ```
            static string Attack(MonsterKind kind) => kind switch
            {
                MonsterKind.Wolf => "bites for 6",
                MonsterKind.Drake => "breathes fire for 15",
                _ => "does nothing",
            };
            ```

            One switch is fine. But soon there's another for the name, another for the loot, another for the XP, and more for every new rule. That's the **repeated switch**, and it has three problems:

            - **Adding a kind means hunting.** A new slime needs a case in every switch, wherever they are.
            - **Missing one fails quietly.** The `_` arm swallows the slime, and it "does nothing" in the middle of a fight. No error, no warning.
            - **Each kind is scattered.** Everything about wolves is spread across many methods, mixed in with everything about drakes.

            **The refactor** is often called **Replace Conditional with Polymorphism**:

            1. Make an abstract base class with one abstract member for each switch.
            2. Make one derived class for each case.
            3. Move each case's code into the matching override.
            4. Replace each switch with a call to the member, and delete the enum once nothing uses it.

            Now `monster.Attack()` does the job of the whole switch, and runtime dispatch picks the right code.

            **An everyday picture.** An innkeeper keeps one big rulebook: "If the guest is a dwarf, pour ale. If an elf, pour wine. If a halfling, bring seconds." Every new kind of guest means rewriting pages all through the book. A better inn just asks each guest, "What'll it be?" A new kind of guest brings their own answer.

            **What you gain:**

            - **A new kind is one new class.** The code that uses monsters doesn't change.
            - **The compiler checks your work.** Forget a member, and **CS0534** names exactly what's missing: 'Slime' does not implement inherited abstract member 'Monster.Attack()'. Nothing gets swallowed by `_`.
            - **Each kind is in one place.** Everything about slimes lives in `Slime`.
            - **A `_` arm becomes a default.** A result most kinds share becomes a virtual member with that body, and only the special kinds override it.

            This is the idea behind "tell, don't ask" (lesson 2.17.7): instead of asking what something is and deciding for it, tell it what to do.

            **When a switch is still right:**

            - **Creating objects.** Something has to turn the saved text "wolf" into `new Wolf()`. That one switch, called a **factory**, is fine: it's the single place a new kind gets added.
            - **When the decision belongs to someone else.** A codex page, a merchant's prices or a save file can switch on type, as in lesson 2.7.5, because that isn't the monster's job.
            - **When the kinds are fixed but the operations keep growing.** Then a new operation is one new switch, while with classes it's a new member in every class. Pattern matching (unit 2.15) and union types (unit 2.16) are built for that side.
            - **Plain data.** An enum with no behaviour attached, such as a compass direction, is fine as it is.

            **The errors to know:** **CS0534** for a missing override, **CS0144**: Cannot create an instance of the abstract type or interface 'Monster', and warning **CS8509** when a switch expression without a `_` arm misses a value.
            """,
        UnderTheHood = """
            Both designs store each monster's kind somewhere. With an enum, every object carries a `Kind` value, and every switch reads it and compares. With classes, the kind is the object's runtime type, which the object carries anyway in its method table pointer (lesson 2.7.2). Polymorphism uses information that's already there.

            A switch on an enum often compiles to a **jump table**: the IL `switch` instruction uses the value as an index into a list of places to jump to. A virtual call reads a slot from the method table and jumps. Both take a couple of memory reads, and both are fast. Choose between them for the design, never for speed.

            The real difference is what the compiler can check. A switch with a `_` arm compiles happily however many kinds it forgets. Without the `_` arm, a switch expression on an enum gets warning CS8509 for a missing value, but it's only a warning, and every switch has to be found and fixed on its own. An abstract member is checked once, for every class: every class you can create must override it, or it can't compile, so a new kind can never be half finished.

            Why does the factory keep its switch? Runtime dispatch needs an object, because it looks the method up in the object's method table. Before the object exists, there's nothing to look in, so the choice of class has to be made another way: a switch, a lookup table (unit 3.2), or data loaded from a file (unit 5.9). Once the object exists, every later decision can go through its virtual members.

            The trade-off in the third rule has a name: the **expression problem**. Classes make it easy to add new kinds and harder to add new operations. Switches make it easy to add new operations and harder to add new kinds. Neither wins everywhere, which is why C# gives you both, and why good designers ask which one their game will grow along.
            """,
        Examples =
        [
            new WorkedExample(
                "Before: a switch for every question",
                """
                MonsterKind[] encounter = [MonsterKind.Wolf, MonsterKind.Goblin, MonsterKind.Drake];

                foreach (MonsterKind kind in encounter)
                {
                    Console.WriteLine($"The {Name(kind)} {Attack(kind)}.");
                }

                static string Name(MonsterKind kind) => kind switch
                {
                    MonsterKind.Wolf => "wolf",
                    MonsterKind.Goblin => "goblin",
                    MonsterKind.Drake => "drake",
                    _ => "thing",
                };

                static string Attack(MonsterKind kind) => kind switch
                {
                    MonsterKind.Wolf => "bites for 6",
                    MonsterKind.Goblin => "stabs for 4",
                    MonsterKind.Drake => "breathes fire for 15",
                    _ => "does nothing",
                };

                enum MonsterKind
                {
                    Wolf,
                    Goblin,
                    Drake,
                }
                """,
                """
                This prints `The wolf bites for 6.`, `The goblin stabs for 4.` and `The drake breathes fire for 15.`

                It works, and with two switches it's easy to follow. But look at the shape:

                - Everything about wolves is split between `Name` and `Attack`.
                - Every new question about monsters, such as loot or XP, means another switch with an arm for every kind.
                - Every new kind means finding every switch and adding an arm to each.

                Try adding `Slime` to the enum and to the array, without touching the switches. It compiles, runs, and prints `The thing does nothing.` That's the quiet failure the refactor removes.
                """),
            new WorkedExample(
                "After: each kind knows itself",
                """
                Monster[] encounter = [new Wolf(), new Goblin(), new Drake()];

                foreach (Monster monster in encounter)
                {
                    Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                }

                abstract class Monster
                {
                    public abstract string Name { get; }

                    public abstract string Attack();
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";

                    public override string Attack() => "bites for 6";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";

                    public override string Attack() => "stabs for 4";
                }

                class Drake : Monster
                {
                    public override string Name => "drake";

                    public override string Attack() => "breathes fire for 15";
                }
                """,
                """
                This prints exactly the same three lines as the switch version.

                Here's how each step of the refactor landed:

                1. Each switch became an abstract member of `Monster`: `Name` and `Attack`.
                2. Each enum value became a class.
                3. Each arm's code moved into that class's override.
                4. The switches and the enum are gone, and the loop calls the members.

                Try adding a `Slime` class that only overrides `Name`. This time it doesn't compile: CS0534 tells you `Attack` is missing, before anyone meets a slime that does nothing.
                """),
            new WorkedExample(
                "The one switch that stays",
                """
                string[] saved = ["wolf", "drake", "goblin", "wolf"];

                foreach (string id in saved)
                {
                    Monster monster = Spawn(id);
                    Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                }

                static Monster Spawn(string id) => id switch
                {
                    "wolf" => new Wolf(),
                    "goblin" => new Goblin(),
                    "drake" => new Drake(),
                    _ => throw new ArgumentException($"No monster called {id}."),
                };

                abstract class Monster
                {
                    public abstract string Name { get; }

                    public abstract string Attack();
                }

                class Wolf : Monster
                {
                    public override string Name => "wolf";

                    public override string Attack() => "bites for 6";
                }

                class Goblin : Monster
                {
                    public override string Name => "goblin";

                    public override string Attack() => "stabs for 4";
                }

                class Drake : Monster
                {
                    public override string Name => "drake";

                    public override string Attack() => "breathes fire for 15";
                }
                """,
                """
                This prints a line for each saved monster: the wolf, the drake, the goblin, then the wolf again.

                A save file can't hold objects, only text, so loading has to turn `"wolf"` back into a `Wolf`. That needs a decision before any object exists, so it can't be a virtual call. `Spawn` is a **factory**: the one switch on kind that remains.

                - It returns `Monster`, so the code that uses it never needs to know which class it got.
                - The `_` arm doesn't hide mistakes. `throw` stops the program with an `ArgumentException` and a clear message, instead of inventing a monster. Unit 4.1 covers exceptions properly.

                Try adding `"slime"` to the saved array. The program stops with `No monster called slime.`, which points straight at the one place to add it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Attack(MonsterKind.Slime));

                static string Attack(MonsterKind kind) => kind switch
                {
                    MonsterKind.Wolf => "bites for 6",
                    MonsterKind.Goblin => "stabs for 4",
                    _ => "does nothing",
                };

                enum MonsterKind
                {
                    Wolf,
                    Goblin,
                    Slime,
                }
                """,
                "What does this print?",
                ["does nothing", "Error CS8509, because Slime has no arm", "Nothing at all", "It crashes, because Slime has no arm"],
                0,
                "The _ arm catches the slime, so it compiles without a warning and quietly does nothing. That silence is the problem with repeated switches."),
            new PredictQuestion(
                """
                Monster slime = new Slime();
                Console.WriteLine(slime.Name);

                abstract class Monster
                {
                    public abstract string Name { get; }

                    public abstract string Attack();
                }

                class Slime : Monster
                {
                    public override string Name => "slime";
                }
                """,
                "What happens?",
                ["Error CS0534, because Slime doesn't override Attack", "It prints slime", "It prints slime, then crashes when Attack is needed", "Error CS0144"],
                0,
                "Every abstract member must be overridden, even ones this program never calls. The compiler won't let a half-finished kind exist."),
            new PredictQuestion(
                """
                Companion[] party = [new Knight(), new Bard()];
                foreach (Companion companion in party)
                {
                    Console.WriteLine(companion.Camp());
                }

                abstract class Companion
                {
                    public virtual string Camp() => "rests";
                }

                class Knight : Companion
                {
                }

                class Bard : Companion
                {
                    public override string Camp() => "sings";
                }
                """,
                "What does this print?",
                ["rests, then sings", "sings, then sings", "rests, then rests", "An error, because Knight doesn't override Camp"],
                0,
                "A virtual member with a body works like a switch's _ arm: the default for every kind that doesn't override it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Move the switch into the classes",
                Prompt = "`Cry` switches on the type of monster. Replace it with an abstract method `Cry()` on `Monster`, overridden in `Wolf` (`Aroooo!`) and `Goblin` (`Hehehe!`), and call `monster.Cry()` in the loop. Delete the old method. The output stays `Aroooo!`, then `Hehehe!`.",
                StarterCode = """
                    Monster[] cave = [new Wolf(), new Goblin()];

                    foreach (Monster monster in cave)
                    {
                        Console.WriteLine(Cry(monster));
                    }

                    static string Cry(Monster monster) => monster switch
                    {
                        Wolf => "Aroooo!",
                        Goblin => "Hehehe!",
                        _ => "...",
                    };

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Goblin : Monster
                    {
                    }
                    """,
                ExpectedOutput = "Aroooo!\nHehehe!",
                MustContain = ["abstract string Cry()"],
                MustNotContain = ["switch"],
                Hint = "Each arm's text moves into the matching class as public override string Cry() => ...;. The _ arm has nowhere to go, because every monster now must answer for itself.",
                Solution = """
                    Monster[] cave = [new Wolf(), new Goblin()];

                    foreach (Monster monster in cave)
                    {
                        Console.WriteLine(monster.Cry());
                    }

                    abstract class Monster
                    {
                        public abstract string Cry();
                    }

                    class Wolf : Monster
                    {
                        public override string Cry() => "Aroooo!";
                    }

                    class Goblin : Monster
                    {
                        public override string Cry() => "Hehehe!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Let the compiler remind you",
                Prompt = "Monsters now give XP, so `Monster` has a new abstract `Xp` property. The compiler reports **CS0534** for every class that doesn't have it yet, so none can be forgotten. Give wolves 12 XP, goblins 10 and drakes 45, so the program prints `XP: 67`.",
                StarterCode = """
                    Monster[] fight = [new Wolf(), new Goblin(), new Drake()];

                    int xp = 0;
                    foreach (Monster monster in fight)
                    {
                        xp += monster.Xp;
                    }

                    Console.WriteLine($"XP: {xp}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Xp { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";
                    }

                    class Drake : Monster
                    {
                        public override string Name => "drake";
                    }
                    """,
                ExpectedOutput = "XP: 67",
                MustNotContain = ["67"],
                Hint = "Add public override int Xp => ...; to each class, next to its Name.",
                Solution = """
                    Monster[] fight = [new Wolf(), new Goblin(), new Drake()];

                    int xp = 0;
                    foreach (Monster monster in fight)
                    {
                        xp += monster.Xp;
                    }

                    Console.WriteLine($"XP: {xp}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract int Xp { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override int Xp => 12;
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";

                        public override int Xp => 10;
                    }

                    class Drake : Monster
                    {
                        public override string Name => "drake";

                        public override int Xp => 45;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A default instead of _",
                Prompt = "Replace the `Camp` switch with a virtual method `Camp()` on `Companion`. Its body is the `_` arm's answer, `rests by the fire.` Only `Bard` and `Ranger` override it. The output stays `The knight rests by the fire.`, `The bard sings by the fire.` and `The ranger keeps watch.`",
                StarterCode = """
                    Companion[] party = [new Knight(), new Bard(), new Ranger()];

                    foreach (Companion companion in party)
                    {
                        Console.WriteLine($"The {companion.Name} {Camp(companion)}");
                    }

                    static string Camp(Companion companion) => companion switch
                    {
                        Bard => "sings by the fire.",
                        Ranger => "keeps watch.",
                        _ => "rests by the fire.",
                    };

                    abstract class Companion
                    {
                        public abstract string Name { get; }
                    }

                    class Knight : Companion
                    {
                        public override string Name => "knight";
                    }

                    class Bard : Companion
                    {
                        public override string Name => "bard";
                    }

                    class Ranger : Companion
                    {
                        public override string Name => "ranger";
                    }
                    """,
                ExpectedOutput = "The knight rests by the fire.\nThe bard sings by the fire.\nThe ranger keeps watch.",
                MustContain = ["virtual string Camp()"],
                MustNotContain = ["switch"],
                Hint = "public virtual string Camp() => \"rests by the fire.\"; goes in Companion. The knight needs nothing at all, because the default is its answer.",
                Solution = """
                    Companion[] party = [new Knight(), new Bard(), new Ranger()];

                    foreach (Companion companion in party)
                    {
                        Console.WriteLine($"The {companion.Name} {companion.Camp()}");
                    }

                    abstract class Companion
                    {
                        public abstract string Name { get; }

                        public virtual string Camp() => "rests by the fire.";
                    }

                    class Knight : Companion
                    {
                        public override string Name => "knight";
                    }

                    class Bard : Companion
                    {
                        public override string Name => "bard";

                        public override string Camp() => "sings by the fire.";
                    }

                    class Ranger : Companion
                    {
                        public override string Name => "ranger";

                        public override string Camp() => "keeps watch.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Two places, and only two",
                Prompt = "The save file now has a slime in it, and loading it stops with an **ArgumentException**: No monster called slime. Add a `Slime` class (named `slime`, attack `splashes for 2`), and one arm in `Spawn` that creates it. The program should print `The wolf bites for 6.`, `The slime splashes for 2.` and `The wolf bites for 6.`",
                StarterCode = """
                    string[] saved = ["wolf", "slime", "wolf"];

                    foreach (string id in saved)
                    {
                        Monster monster = Spawn(id);
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    static Monster Spawn(string id) => id switch
                    {
                        "wolf" => new Wolf(),
                        _ => throw new ArgumentException($"No monster called {id}."),
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }
                    """,
                ExpectedOutput = "The wolf bites for 6.\nThe slime splashes for 2.\nThe wolf bites for 6.",
                MustContain = ["class Slime : Monster", "\"slime\" => new Slime()"],
                Hint = "The new arm goes before the _ arm, in the same shape as the wolf's. The loop doesn't change at all.",
                Solution = """
                    string[] saved = ["wolf", "slime", "wolf"];

                    foreach (string id in saved)
                    {
                        Monster monster = Spawn(id);
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    static Monster Spawn(string id) => id switch
                    {
                        "wolf" => new Wolf(),
                        "slime" => new Slime(),
                        _ => throw new ArgumentException($"No monster called {id}."),
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }

                    class Slime : Monster
                    {
                        public override string Name => "slime";

                        public override string Attack() => "splashes for 2";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From enum to classes",
                Prompt = """
                    Refactor the potions. Replace the enum and both switches with an abstract class `Potion`, which has an abstract `Label` property and an abstract `Effect()` method, and three classes: `HealingPotion`, `ManaPotion` and `SwiftnessPotion`. Make `belt` a `Potion[]`. The output stays the same:

                    ```
                    Healing draught: restores 30 health
                    Mana tonic: restores 20 mana
                    Swiftness elixir: you act first next round
                    ```
                    """,
                StarterCode = """
                    PotionKind[] belt = [PotionKind.Healing, PotionKind.Mana, PotionKind.Swiftness];

                    foreach (PotionKind kind in belt)
                    {
                        Console.WriteLine($"{Label(kind)}: {Effect(kind)}");
                    }

                    static string Label(PotionKind kind) => kind switch
                    {
                        PotionKind.Healing => "Healing draught",
                        PotionKind.Mana => "Mana tonic",
                        PotionKind.Swiftness => "Swiftness elixir",
                        _ => "Murky bottle",
                    };

                    static string Effect(PotionKind kind) => kind switch
                    {
                        PotionKind.Healing => "restores 30 health",
                        PotionKind.Mana => "restores 20 mana",
                        PotionKind.Swiftness => "you act first next round",
                        _ => "nothing happens",
                    };

                    enum PotionKind
                    {
                        Healing,
                        Mana,
                        Swiftness,
                    }
                    """,
                ExpectedOutput = "Healing draught: restores 30 health\nMana tonic: restores 20 mana\nSwiftness elixir: you act first next round",
                MustContain = ["abstract class Potion", "Potion[] belt"],
                MustNotContain = ["switch", "enum"],
                Hint = "Follow the four steps: abstract members for Label and Effect, one class per enum value, each arm's text into the matching override, then a loop over a Potion[] that calls potion.Label and potion.Effect().",
                Solution = """
                    Potion[] belt = [new HealingPotion(), new ManaPotion(), new SwiftnessPotion()];

                    foreach (Potion potion in belt)
                    {
                        Console.WriteLine($"{potion.Label}: {potion.Effect()}");
                    }

                    abstract class Potion
                    {
                        public abstract string Label { get; }

                        public abstract string Effect();
                    }

                    class HealingPotion : Potion
                    {
                        public override string Label => "Healing draught";

                        public override string Effect() => "restores 30 health";
                    }

                    class ManaPotion : Potion
                    {
                        public override string Label => "Mana tonic";

                        public override string Effect() => "restores 20 mana";
                    }

                    class SwiftnessPotion : Potion
                    {
                        public override string Label => "Swiftness elixir";

                        public override string Effect() => "you act first next round";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Write the factory",
                Prompt = "A save file stores each monster as text. Write the factory `static Monster Spawn(string id)` as a switch expression: `wolf` makes a `Wolf`, `goblin` makes a `Goblin`, and anything else throws `new ArgumentException($\"No monster called {id}.\")`. The program should print `The goblin stabs for 4.`, `The wolf bites for 6.` and `The goblin stabs for 4.`",
                StarterCode = """
                    string[] saved = ["goblin", "wolf", "goblin"];

                    foreach (string id in saved)
                    {
                        Monster monster = Spawn(id);
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    // Write Spawn here.

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";

                        public override string Attack() => "stabs for 4";
                    }
                    """,
                ExpectedOutput = "The goblin stabs for 4.\nThe wolf bites for 6.\nThe goblin stabs for 4.",
                MustContain = ["static Monster Spawn(string id)", "id switch"],
                Hint = "static Monster Spawn(string id) => id switch { \"wolf\" => new Wolf(), ..., _ => throw ... }; The return type Monster lets each arm create a different class.",
                Solution = """
                    string[] saved = ["goblin", "wolf", "goblin"];

                    foreach (string id in saved)
                    {
                        Monster monster = Spawn(id);
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    static Monster Spawn(string id) => id switch
                    {
                        "wolf" => new Wolf(),
                        "goblin" => new Goblin(),
                        _ => throw new ArgumentException($"No monster called {id}."),
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";

                        public override string Attack() => "bites for 6";
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";

                        public override string Attack() => "stabs for 4";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The data moves too",
                Prompt = """
                    `Threat` switches on type to reach each class's own data. Move the rule to where the data lives: give `Monster` a virtual `Threat` property that returns 1, override it in `Wolf` (pack size × 3) and `Troll` (size × 10), and read `monster.Threat` in the loop. Delete the old method. The output stays:

                    ```
                    Wolf pack: threat 12
                    Troll: threat 20
                    Rat: threat 1
                    Wolf pack: threat 6
                    Total threat: 39
                    ```
                    """,
                StarterCode = """
                    Monster[] ridge = [new Wolf(4), new Troll(2), new Rat(), new Wolf(2)];

                    int total = 0;
                    foreach (Monster monster in ridge)
                    {
                        int threat = Threat(monster);
                        Console.WriteLine($"{monster.Name}: threat {threat}");
                        total += threat;
                    }

                    Console.WriteLine($"Total threat: {total}");

                    static int Threat(Monster monster) => monster switch
                    {
                        Wolf wolf => wolf.PackSize * 3,
                        Troll troll => troll.Size * 10,
                        _ => 1,
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                    }

                    class Wolf(int packSize) : Monster
                    {
                        public override string Name => "Wolf pack";

                        public int PackSize => packSize;
                    }

                    class Troll(int size) : Monster
                    {
                        public override string Name => "Troll";

                        public int Size => size;
                    }

                    class Rat : Monster
                    {
                        public override string Name => "Rat";
                    }
                    """,
                ExpectedOutput = "Wolf pack: threat 12\nTroll: threat 20\nRat: threat 1\nWolf pack: threat 6\nTotal threat: 39",
                MustContain = ["virtual int Threat", "monster.Threat"],
                MustNotContain = ["switch", "39"],
                Hint = "In Wolf, public override int Threat => PackSize * 3; reads its own property, with no pattern needed. The rat keeps the default.",
                Solution = """
                    Monster[] ridge = [new Wolf(4), new Troll(2), new Rat(), new Wolf(2)];

                    int total = 0;
                    foreach (Monster monster in ridge)
                    {
                        int threat = monster.Threat;
                        Console.WriteLine($"{monster.Name}: threat {threat}");
                        total += threat;
                    }

                    Console.WriteLine($"Total threat: {total}");

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public virtual int Threat => 1;
                    }

                    class Wolf(int packSize) : Monster
                    {
                        public override string Name => "Wolf pack";

                        public int PackSize => packSize;

                        public override int Threat => PackSize * 3;
                    }

                    class Troll(int size) : Monster
                    {
                        public override string Name => "Troll";

                        public int Size => size;

                        public override int Threat => Size * 10;
                    }

                    class Rat : Monster
                    {
                        public override string Name => "Rat";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Refactor the class kit",
                Prompt = """
                    Emberfall's classes each have a resource, a weakness and their own Vigour. Health uses one formula for everyone: 50 + level × 14 + Vigour × 10. Refactor the switches into classes:

                    - An abstract class `Hero` with a primary constructor taking `int level`, a `Level` property, abstract `Title`, `Resource`, `Vigour` and `Weakness` properties, and a non-virtual `Health` property that uses the formula.
                    - Three classes, `Guardian`, `LeyMage` and `Shade`, each passing its level to `Hero`, as in `class Guardian(int level) : Hero(level)`.
                    - A `Hero[]` of three heroes at level 10.

                    No switches and no enum. The output stays:

                    ```
                    Guardian: rage, 270 health, weak to slow starts
                    Ley-mage: mana, 220 health, weak to overheating
                    Shade: energy, 240 health, weak to long fights
                    ```
                    """,
                StarterCode = """
                    HeroClass[] party = [HeroClass.Guardian, HeroClass.LeyMage, HeroClass.Shade];
                    int level = 10;

                    foreach (HeroClass heroClass in party)
                    {
                        Console.WriteLine($"{Title(heroClass)}: {Resource(heroClass)}, {Health(heroClass, level)} health, weak to {Weakness(heroClass)}");
                    }

                    static string Title(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Guardian => "Guardian",
                        HeroClass.LeyMage => "Ley-mage",
                        HeroClass.Shade => "Shade",
                        _ => "Wanderer",
                    };

                    static string Resource(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Guardian => "rage",
                        HeroClass.LeyMage => "mana",
                        HeroClass.Shade => "energy",
                        _ => "nothing",
                    };

                    static int Health(HeroClass heroClass, int level) => heroClass switch
                    {
                        HeroClass.Guardian => 50 + level * 14 + 8 * 10,
                        HeroClass.LeyMage => 50 + level * 14 + 3 * 10,
                        HeroClass.Shade => 50 + level * 14 + 5 * 10,
                        _ => 50 + level * 14,
                    };

                    static string Weakness(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Guardian => "slow starts",
                        HeroClass.LeyMage => "overheating",
                        HeroClass.Shade => "long fights",
                        _ => "nothing",
                    };

                    enum HeroClass
                    {
                        Guardian,
                        LeyMage,
                        Shade,
                    }
                    """,
                ExpectedOutput = "Guardian: rage, 270 health, weak to slow starts\nLey-mage: mana, 220 health, weak to overheating\nShade: energy, 240 health, weak to long fights",
                MustContain = ["abstract class Hero", "override int Vigour", "Hero[]"],
                MustNotContain = ["switch", "enum", "270"],
                Hint = "The Health switch repeats one formula with a different Vigour each time. Put the formula once in Hero, reading the abstract Vigour, and each class only supplies its number: 8 for the guardian, 3 for the ley-mage, 5 for the shade.",
                Solution = """
                    Hero[] party = [new Guardian(10), new LeyMage(10), new Shade(10)];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Title}: {hero.Resource}, {hero.Health} health, weak to {hero.Weakness}");
                    }

                    abstract class Hero(int level)
                    {
                        public int Level => level;

                        public int Health => 50 + Level * 14 + Vigour * 10;

                        public abstract string Title { get; }

                        public abstract string Resource { get; }

                        public abstract int Vigour { get; }

                        public abstract string Weakness { get; }
                    }

                    class Guardian(int level) : Hero(level)
                    {
                        public override string Title => "Guardian";

                        public override string Resource => "rage";

                        public override int Vigour => 8;

                        public override string Weakness => "slow starts";
                    }

                    class LeyMage(int level) : Hero(level)
                    {
                        public override string Title => "Ley-mage";

                        public override string Resource => "mana";

                        public override int Vigour => 3;

                        public override string Weakness => "overheating";
                    }

                    class Shade(int level) : Hero(level)
                    {
                        public override string Title => "Shade";

                        public override string Resource => "energy";

                        public override int Vigour => 5;

                        public override string Weakness => "long fights";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.7.6.d1",
                Prompt = "Slimes should `splash for 2`, but the program prints `The slime does nothing.` There's no error and no warning, because the `_` arm swallowed the new kind. This is exactly the bug the refactor prevents, but in this code, fix it the switch way.",
                BrokenCode = """
                    MonsterKind[] swamp = [MonsterKind.Wolf, MonsterKind.Slime];

                    foreach (MonsterKind kind in swamp)
                    {
                        Console.WriteLine($"The {Name(kind)} {Attack(kind)}.");
                    }

                    static string Name(MonsterKind kind) => kind switch
                    {
                        MonsterKind.Wolf => "wolf",
                        MonsterKind.Slime => "slime",
                        _ => "thing",
                    };

                    static string Attack(MonsterKind kind) => kind switch
                    {
                        MonsterKind.Wolf => "bites for 6",
                        _ => "does nothing",
                    };

                    enum MonsterKind
                    {
                        Wolf,
                        Slime,
                    }
                    """,
                ExpectedOutput = "The wolf bites for 6.\nThe slime splashes for 2.",
                Hint = "Name knows about slimes, but Attack doesn't. Add the missing arm before the _ arm.",
                Solution = """
                    MonsterKind[] swamp = [MonsterKind.Wolf, MonsterKind.Slime];

                    foreach (MonsterKind kind in swamp)
                    {
                        Console.WriteLine($"The {Name(kind)} {Attack(kind)}.");
                    }

                    static string Name(MonsterKind kind) => kind switch
                    {
                        MonsterKind.Wolf => "wolf",
                        MonsterKind.Slime => "slime",
                        _ => "thing",
                    };

                    static string Attack(MonsterKind kind) => kind switch
                    {
                        MonsterKind.Wolf => "bites for 6",
                        MonsterKind.Slime => "splashes for 2",
                        _ => "does nothing",
                    };

                    enum MonsterKind
                    {
                        Wolf,
                        Slime,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.7.6.d2",
                Prompt = "The goblin camp should hold a goblin and a shaman, but the compiler says **CS0144**: Cannot create an instance of the abstract type or interface 'Monster'. After the refactor, `Monster` only describes what every monster can do; each real monster is one of its classes. Put a shaman in the camp, so the program prints `The goblin stabs for 4.`, then `The shaman casts a hex for 7.`",
                BrokenCode = """
                    Monster[] camp = [new Goblin(), new Monster()];

                    foreach (Monster monster in camp)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";

                        public override string Attack() => "stabs for 4";
                    }

                    class Shaman : Monster
                    {
                        public override string Name => "shaman";

                        public override string Attack() => "casts a hex for 7";
                    }
                    """,
                ExpectedOutput = "The goblin stabs for 4.\nThe shaman casts a hex for 7.",
                Hint = "An abstract class can't be created with new. Which class in the code is the shaman?",
                Solution = """
                    Monster[] camp = [new Goblin(), new Shaman()];

                    foreach (Monster monster in camp)
                    {
                        Console.WriteLine($"The {monster.Name} {monster.Attack()}.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }

                        public abstract string Attack();
                    }

                    class Goblin : Monster
                    {
                        public override string Name => "goblin";

                        public override string Attack() => "stabs for 4";
                    }

                    class Shaman : Monster
                    {
                        public override string Name => "shaman";

                        public override string Attack() => "casts a hex for 7";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the warning sign that a switch should become polymorphism?",
                null,
                ["The same switch on a kind is repeated in several methods", "A switch has more than two arms", "A switch uses strings", "A switch sits inside a loop"],
                0,
                "One switch is fine. The same kinds switched on again and again means each kind's behaviour belongs in its own class."),
            new QuizQuestion(
                "After the refactor, how do you add a new kind of monster?",
                null,
                ["Write one new class, and add it to the factory if there is one", "Add an arm to every switch", "Add a value to the enum", "Change the loop that uses the monsters"],
                0,
                "Code written against the base class never changes. The compiler tells you which members the new class must override."),
            new QuizQuestion(
                "Why does a factory still use a switch?",
                null,
                ["Runtime dispatch needs an object, and the factory's job is to create it", "Factories can't call methods", "Switches are faster than virtual calls", "The compiler forbids new inside methods"],
                0,
                "Until the object exists, there's no method table to look in, so something else has to choose the class."),
            new QuizQuestion(
                "After you add an abstract member to a base class, what does CS0534 tell you?",
                null,
                ["Which classes still need to override it", "That the member must be static", "That abstract classes can't have new members", "That a switch is missing an arm"],
                0,
                "Every non-abstract class that doesn't override the new member fails to compile, so none can be forgotten."),
            new QuizQuestion(
                "When is a switch on type still the right choice?",
                null,
                ["When the decision belongs to other code, such as a codex page or a merchant's prices", "Whenever a class has more than one method", "Whenever there are fewer than three kinds", "Never"],
                0,
                "Behaviour that belongs to the object goes in the object. Decisions that belong to someone else can switch on it."),
        ],
        RecapCards =
        [
            new RecapCard("2.7.6.c1", "What is Replace Conditional with Polymorphism?", "Turning a repeated switch on a kind into abstract members, with one class per kind holding that case's code."),
            new RecapCard("2.7.6.c2", "What happens to a switch's _ arm in the refactor?", "It becomes a virtual member whose body is the default. Only the kinds that differ override it."),
            new RecapCard("2.7.6.c3", "Where does a switch still belong?", "In a factory that creates objects, in code whose decision isn't the object's job, and where the kinds are fixed but the operations keep growing."),
            new RecapCard("2.7.6.c4", "Why is a missing override safer than a missing switch arm?", "The compiler reports a missing override (CS0534). A missing arm falls into _ without a word."),
        ],
    };
}
