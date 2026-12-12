namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.9, Composition and components: Emberfall's creatures built from parts, for someone who has finished Parts 1
/// to 5 and units 6.1 to 6.8. The limits of inheritance trees, with a tree of Creature, FlyingCreature, VenomousCreature
/// and FlyingVenomousCreature: the class explosion of 2 to the power n mixes, one base class (CS1721) so mixes copy code,
/// classes fixed for life so a wolf can't catch fire, rows that can't make classes, and is checks that miss a mix;
/// creatures built from parts, a Creature holding a List of IPart with Add, Has, Get (which throws an
/// InvalidOperationException naming the missing part), Remove and Describe, and parts for health, bite, flying, venom
/// and burning, given to the constructor through params and never shared; Unity's components beside plain C# parts,
/// AddComponent, GetComponent, TryGetComponent and Destroy (at the end of the frame) against Add, Get, Has and Remove (at
/// once), with when each fits and a thin CreatureView whose Inspector fields build a plain C# creature; component
/// systems, ITurnSystem with BurningSystem, RegenerationSystem (which fire stops), FallenSystem (removing with RemoveAll
/// after its loop) and a TurnSystems that runs them in a fixed order, giving back the log; and when Unity's ECS is worth
/// it, checked against the Entities manual (entities as IDs, IComponentData structs, archetypes in 16 KiB chunks,
/// systems once a frame, Burst and the Job System, baking), with the same data-oriented idea in plain C#: entities as
/// numbers, a SortedDictionary table of structs for each kind of component, and systems as loops that copy a struct,
/// change it and store it back. It ends with a monster built from parts: creatures made from MonsterRow by a
/// CreatureFactory, a BiteSystem, and an Ambush whose Strike and Firebrand each run a turn of systems, tested, played
/// with keys from a thin AmbushKeys script, built in Emberfall in an Ambush scene and committed.
///
/// The holder is called Creature, not Monster, because Practice and Emberfall already have Monster and Hero scripts in
/// their Game assemblies, where a rules class of the same name would be hidden; the Unity versions of the parts end in
/// Component, such as HealthComponent, for the same reason. Parts and systems give back strings and never print, so
/// programs print with Console.WriteLine and scripts log with Debug.Log. Rules are in namespace Emberfall.Rules and keep
/// to C# 9, without nullable annotations, collection expressions or records, so they copy straight to Unity; the
/// project's tests keep to C# 9 too, and test fields start as null! only on the phone. Lesson 6.9.5's tables of structs
/// are a model, not Emberfall's rules, so they stay outside the namespace, and the lesson has no PC tasks: Emberfall
/// doesn't install Entities. Every program ends by itself: scripts with Update switch themselves off when they're done,
/// and checks press their keys a frame apart. No checked output depends on a Dictionary's order: tables are
/// SortedDictionary or SortedSet, walked by entity. Lessons practise at the PC in Practice's Components scene, with
/// rules in Assets/Scripts/Rules, scripts in Game and tests in Tests; the project copies the rules into Emberfall and
/// adds three fields to unit 6.8's MonsterRow. Unity code in PC tasks keeps to C# 9, uses private serialized fields
/// where the phone's set-up lines set public ones, and never relies on Application.Quit.
/// </summary>
internal static class Unit_6_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TheLimitsOfInheritanceTrees(),
        BuildingThingsFromParts(),
        ComponentsInUnityAndInPlainCSharp(),
        SystemsThatProcessComponents(),
        WhenUnitysEcsIsWorthIt(),
        ProjectAMonsterBuiltFromParts(),
    ];

    private static LessonContent TheLimitsOfInheritanceTrees() => new()
    {
        LessonId = "6.9.1",
        Concept = """
            Emberfall's design asks for 25 to 35 families of enemies, each with 4 to 6 members and 3 or 4 variants, such as elite or aged. Some fly, some are venomous, some are armoured, and in a fight they catch fire, are poisoned and recover. Unit 2.8 built monsters as a family of classes, and lessons 2.8.10 and 2.19.6 warned that a family can grow out of hand. This lesson shows exactly where an inheritance tree stops working, so you can see the trouble coming before you're in it.

            A **class explosion** is needing a new class for every mix of features, such as a FlyingVenomousCreature, which happens when features are added by **inheritance**. It's the main limit of inheritance trees, and the reason the rest of this unit builds creatures from parts instead.

            **Why it matters.** An ember bat flies. A cave spider is venomous. A marsh wyvern does both. With a tree, the bat is a FlyingCreature and the spider a VenomousCreature, but the wyvern needs a class of its own, and so will every other mix a designer dreams up.

            Think of a tailor who sews a whole new coat for every mix of hood, pockets and lining a customer might ask for, instead of one coat that a hood and pockets can be added to. Two choices make four coats. Five make thirty-two.

            **A tree with two features:**

            ```
            using Emberfall.Rules;

            List<Creature> bestiary =
            [
                new Creature("Grey wolf", 60),
                new FlyingCreature("Ember bat", 25),
                new VenomousCreature("Cave spider", 30),
                new FlyingVenomousCreature("Marsh wyvern", 80),
            ];

            foreach (Creature creature in bestiary)
            {
                Console.WriteLine(creature.Describe());
            }

            namespace Emberfall.Rules
            {
                public class Creature
                {
                    public Creature(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public string Name { get; }

                    public int Health { get; }

                    public virtual string Describe() => $"{Name}: {Health} health";
                }

                public class FlyingCreature : Creature
                {
                    public FlyingCreature(string name, int health) : base(name, health)
                    {
                    }

                    public override string Describe() => base.Describe() + ", flies";
                }

                public class VenomousCreature : Creature
                {
                    public VenomousCreature(string name, int health) : base(name, health)
                    {
                    }

                    public override string Describe() => base.Describe() + ", venomous";
                }

                public class FlyingVenomousCreature : Creature
                {
                    public FlyingVenomousCreature(string name, int health) : base(name, health)
                    {
                    }

                    public override string Describe() => base.Describe() + ", flies, venomous";
                }
            }
            ```

            ```text
            Grey wolf: 60 health
            Ember bat: 25 health, flies
            Cave spider: 30 health, venomous
            Marsh wyvern: 80 health, flies, venomous
            ```

            **Piece by piece:**

            - Creature is the **base class**: a name, health, and a virtual Describe.
            - FlyingCreature and VenomousCreature each add one feature, by overriding Describe and adding their words to the base's.
            - The marsh wyvern flies and is venomous. A C# class can have only one base class, so FlyingVenomousCreature can't inherit from both. It inherits from Creature and copies both features' words.
            - Two features made four classes. A third, such as armoured, makes eight: every mix so far, with and without armour.

            **Where a tree stops working:**

            1. Features that mix. Every yes-or-no feature doubles the classes, so five features need 2 × 2 × 2 × 2 × 2 = 32.
            2. One base class. A mix can inherit one of its features and must copy the rest, so a change to venom has to be made in every class that copied it.
            3. Fixed for life. `new` chooses an object's class once. A wolf that catches fire in a fight can't become a BurningCreature: you'd have to make a new object and copy its values across, and anything holding the old wolf would still hold the old wolf.
            4. Only code makes classes. Lesson 6.8.1's rows can say a monster flies and is venomous, but a file can't write a class. Every mix a designer might want has to be written in code first.
            5. Checks by class go wrong. `creature is FlyingCreature` misses the wyvern, whose class doesn't inherit from FlyingCreature. Every check for flying has to list every class that flies, and each new mix breaks them.

            **When a tree is still right.** A few kinds that never mix and never change, each with its own job, such as unit 6.4's game states or unit 6.6's commands. Keep such trees shallow: one or two levels.

            **The rules:**

            1. Use inheritance for kinds that never mix and never change.
            2. Count the features things can mix. Each one doubles a tree.
            3. A class name that strings features together, such as FlyingVenomousCreature, is a warning sign.
            4. So is code copied from one branch to another, and an `is` check that has to name several classes.
            5. Anything that comes and goes while the game runs, such as burning, can't be a class.

            **Common mistakes:**

            - Trying to inherit twice: `public class Wyvern : FlyingCreature, VenomousCreature` is **CS1721**, saying Wyvern can't have more than one base class.
            - Changing a feature in one branch and forgetting its copy in another, so the bat and the wyvern no longer agree about flying.
            - Leaving `virtual` off the base's Describe. Then each `override` is **CS0506**: there's nothing marked virtual to override.
            """,
        UnderTheHood = """
            **Why only one base class?** An object of a derived class is built as its base class's object with more added, so every derived class knows exactly what's underneath it. With two base classes, both could bring a member with the same name: two Describe methods, two Health properties. Which one would `base.Describe()` mean, and would a FlyingVenomousCreature hold one Health or two? C++ allows several base classes and has rules to settle these clashes; the best known is called the diamond problem. C# chose one base class and any number of interfaces, because an interface only promises members and can't hold an object's data. That's why lesson 2.19.6 gave its monsters parts through interfaces.

            **The fragile top.** The deeper a tree, the more each class depends on the ones above it. Change Creature, and every class below changes with it, whether it wanted to or not. A feature put in the middle of a tree, such as wings on FlyingCreature, is forced on everything below it, even on a ghost that flies without wings.

            **The sums.** Mixing n yes-or-no features gives 2 to the power n mixes, because each feature is in or out of every mix so far. Emberfall's flies, venomous, armoured, elite and aged are 5 features: 32 classes for every family that mixes them. Built from parts, they're 5 small classes, and every family shares them.
            """,
        Examples =
        [
            new WorkedExample(
                "One feature, one more class",
                """
                using Emberfall.Rules;

                Creature wolf = new Creature("Grey wolf", 60);
                Creature bat = new FlyingCreature("Ember bat", 25);
                Console.WriteLine(wolf.Describe());
                Console.WriteLine(bat.Describe());

                namespace Emberfall.Rules
                {
                    public class Creature
                    {
                        public Creature(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; }

                        public virtual string Describe() => $"{Name}: {Health} health";
                    }

                    public class FlyingCreature : Creature
                    {
                        public FlyingCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", flies";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf: 60 health
                Ember bat: 25 health, flies
                ```

                The bat is a FlyingCreature kept in a Creature variable, an upcast (lesson 2.9.2). Describe is virtual, so the call runs the bat's override, which asks `base.Describe()` for the name and health and adds `, flies`. One feature needs two classes, and that's fine: a tree this small is easy to follow.

                **Try this:** add a cave spider that's venomous. You need another class, VenomousCreature, written like FlyingCreature with its own words. Three classes now.
                """),
            new WorkedExample(
                "Two features, four classes",
                """
                using Emberfall.Rules;

                List<Creature> bestiary =
                [
                    new Creature("Grey wolf", 60),
                    new FlyingCreature("Ember bat", 25),
                    new VenomousCreature("Cave spider", 30),
                    new FlyingVenomousCreature("Marsh wyvern", 80),
                ];

                foreach (Creature creature in bestiary)
                {
                    Console.WriteLine(creature.Describe());
                }

                Console.WriteLine($"{bestiary.Count} creatures, 4 classes for 2 features.");

                namespace Emberfall.Rules
                {
                    public class Creature
                    {
                        public Creature(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; }

                        public virtual string Describe() => $"{Name}: {Health} health";
                    }

                    public class FlyingCreature : Creature
                    {
                        public FlyingCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", flies";
                    }

                    public class VenomousCreature : Creature
                    {
                        public VenomousCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", venomous";
                    }

                    public class FlyingVenomousCreature : Creature
                    {
                        public FlyingVenomousCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", flies, venomous";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf: 60 health
                Ember bat: 25 health, flies
                Cave spider: 30 health, venomous
                Marsh wyvern: 80 health, flies, venomous
                4 creatures, 4 classes for 2 features.
                ```

                Read FlyingVenomousCreature. Its words, `, flies, venomous`, are copies of the other two classes' words. It had to inherit from Creature, because C# allows one base class, so it couldn't reuse either feature's code.

                **Try this:** change FlyingCreature's words to `, soars`, and run it. The bat soars and the wyvern still flies. One change to flying needed two edits, and the tree didn't tell you about the second.
                """),
            new WorkedExample(
                "A check by class misses a mix",
                """
                using Emberfall.Rules;

                List<Creature> bestiary =
                [
                    new Creature("Grey wolf", 60),
                    new FlyingCreature("Ember bat", 25),
                    new VenomousCreature("Cave spider", 30),
                    new FlyingVenomousCreature("Marsh wyvern", 80),
                ];

                foreach (Creature creature in bestiary)
                {
                    if (creature is FlyingCreature)
                    {
                        Console.WriteLine($"{creature.Name} takes to the air.");
                    }
                }

                Console.WriteLine("Everything else stays on the ground.");

                namespace Emberfall.Rules
                {
                    public class Creature
                    {
                        public Creature(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; }

                        public virtual string Describe() => $"{Name}: {Health} health";
                    }

                    public class FlyingCreature : Creature
                    {
                        public FlyingCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", flies";
                    }

                    public class VenomousCreature : Creature
                    {
                        public VenomousCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", venomous";
                    }

                    public class FlyingVenomousCreature : Creature
                    {
                        public FlyingVenomousCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", flies, venomous";
                    }
                }
                """,
                """
                This prints:

                ```text
                Ember bat takes to the air.
                Everything else stays on the ground.
                ```

                The wyvern flies, but it isn't a FlyingCreature: its class inherits from Creature. A check by class (lesson 2.9.4) only knows about the classes it names, so it quietly misses every mix that copied the feature instead of inheriting it. Nothing warns you.

                **Try this:** change the check to `creature is FlyingCreature or FlyingVenomousCreature`. Now the wyvern takes to the air too, but every check for flying in the game needs the same change, and again for each new flying mix.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] features = ["flies", "venomous", "armoured", "elite"];
                int classes = 1;
                foreach (string feature in features)
                {
                    classes *= 2;
                }

                Console.WriteLine($"{features.Length} features: {classes} classes");
                """,
                "How many classes does a tree need for every mix of these features?",
                ["4 features: 16 classes", "4 features: 8 classes", "4 features: 5 classes", "4 features: 4 classes"],
                0,
                "Each feature is in or out of every mix so far, so each one doubles the count: 2, 4, 8, 16. The five answer would be a class per feature plus the base, which is what parts give you in lesson 6.9.2."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature wolf = new Creature("Grey wolf", 60);
                Creature target = wolf;
                wolf = new BurningCreature(wolf.Name, wolf.Health);
                Console.WriteLine(wolf.Describe());
                Console.WriteLine(target.Describe());

                namespace Emberfall.Rules
                {
                    public class Creature
                    {
                        public Creature(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; }

                        public virtual string Describe() => $"{Name}: {Health} health";
                    }

                    public class BurningCreature : Creature
                    {
                        public BurningCreature(string name, int health) : base(name, health)
                        {
                        }

                        public override string Describe() => base.Describe() + ", burning";
                    }
                }
                """,
                "The fight chose the wolf as its target, then the wolf caught fire. What does this print?",
                ["Grey wolf: 60 health, burning, then Grey wolf: 60 health", "Grey wolf: 60 health, burning, twice", "Grey wolf: 60 health, twice", "It stops with an error"],
                0,
                "An object's class can't change, so catching fire meant making a new object. `wolf` now points at the new, burning one, but `target` still points at the old one, which never caught fire. Every reference to the old wolf would have to be found and changed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A third branch",
                Prompt = """
                    The tree has Creature and FlyingCreature. Add a class `VenomousCreature` in namespace Emberfall.Rules, written like FlyingCreature but adding `, venomous`, and add a cave spider with 30 health, so it prints:

                    ```text
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Cave spider: 30 health, venomous
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", 60);
                    Creature bat = new FlyingCreature("Ember bat", 25);
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(bat.Describe());

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Cave spider: 30 health, venomous
                    """,
                MustContain = ["public class VenomousCreature : Creature", "new VenomousCreature(\"Cave spider\", 30)"],
                MustNotContain = ["Console.WriteLine(\"Cave spider"],
                Hint = "Copy FlyingCreature, rename the class and its constructor, and change the words its Describe adds. Then make the spider with `new VenomousCreature(...)` and print its Describe.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", 60);
                    Creature bat = new FlyingCreature("Ember bat", 25);
                    Creature spider = new VenomousCreature("Cave spider", 30);
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(bat.Describe());
                    Console.WriteLine(spider.Describe());

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Counting the explosion",
                Prompt = """
                    Write a program that prints how many classes a tree needs for every mix of 1 to 5 yes-or-no features. Start a count at 1 and double it with `*= 2` once for each feature, in a for loop, rather than typing the answers. Mind the first line's `feature`:

                    ```text
                    1 feature: 2 classes
                    2 features: 4 classes
                    3 features: 8 classes
                    4 features: 16 classes
                    5 features: 32 classes
                    ```
                    """,
                ExpectedOutput = """
                    1 feature: 2 classes
                    2 features: 4 classes
                    3 features: 8 classes
                    4 features: 16 classes
                    5 features: 32 classes
                    """,
                MustContain = ["for (", "*= 2"],
                MustNotContain = ["32", "16"],
                Hint = "Keep `int classes = 1;` before the loop, and inside it double classes before printing. `features == 1 ? \"feature\" : \"features\"` picks the word.",
                Solution = """
                    int classes = 1;
                    for (int features = 1; features <= 5; features++)
                    {
                        classes *= 2;
                        string word = features == 1 ? "feature" : "features";
                        Console.WriteLine($"{features} {word}: {classes} classes");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Every class that flies",
                Prompt = """
                    Write the four-class tree from the lesson in namespace Emberfall.Rules (Creature, FlyingCreature, VenomousCreature and FlyingVenomousCreature) and its bestiary of four. Print each creature that flies, using one `is` check that names both flying classes, joined with `or`, then count them:

                    ```text
                    Ember bat flies.
                    Marsh wyvern flies.
                    2 of 4 creatures fly.
                    ```

                    This is the check a tree forces on you: it has to name every class that flies.
                    """,
                ExpectedOutput = """
                    Ember bat flies.
                    Marsh wyvern flies.
                    2 of 4 creatures fly.
                    """,
                MustContain = ["namespace Emberfall.Rules", "is FlyingCreature or FlyingVenomousCreature"],
                MustNotContain = ["\"Ember bat flies", "2 of 4"],
                Hint = "Inside the foreach, `if (creature is FlyingCreature or FlyingVenomousCreature)` prints the name and adds one to a counter. After the loop, print the counter and `bestiary.Count`.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> bestiary =
                    [
                        new Creature("Grey wolf", 60),
                        new FlyingCreature("Ember bat", 25),
                        new VenomousCreature("Cave spider", 30),
                        new FlyingVenomousCreature("Marsh wyvern", 80),
                    ];

                    int fliers = 0;
                    foreach (Creature creature in bestiary)
                    {
                        if (creature is FlyingCreature or FlyingVenomousCreature)
                        {
                            Console.WriteLine($"{creature.Name} flies.");
                            fliers++;
                        }
                    }

                    Console.WriteLine($"{fliers} of {bestiary.Count} creatures fly.");

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class FlyingVenomousCreature : Creature
                        {
                            public FlyingVenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "One change, two places",
                Prompt = """
                    The designers want every flying creature to soar. Change the tree so the words `, flies` become `, soars` for every creature that flies. Flying lives in two classes, so look for both:

                    ```text
                    Grey wolf: 60 health
                    Ember bat: 25 health, soars
                    Cave spider: 30 health, venomous
                    Marsh wyvern: 80 health, soars, venomous
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<Creature> bestiary =
                    [
                        new Creature("Grey wolf", 60),
                        new FlyingCreature("Ember bat", 25),
                        new VenomousCreature("Cave spider", 30),
                        new FlyingVenomousCreature("Marsh wyvern", 80),
                    ];

                    foreach (Creature creature in bestiary)
                    {
                        Console.WriteLine(creature.Describe());
                    }

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class FlyingVenomousCreature : Creature
                        {
                            public FlyingVenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, venomous";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: 60 health
                    Ember bat: 25 health, soars
                    Cave spider: 30 health, venomous
                    Marsh wyvern: 80 health, soars, venomous
                    """,
                MustContain = ["\", soars\"", "\", soars, venomous\""],
                MustNotContain = ["flies\""],
                Hint = "FlyingCreature has the words once. FlyingVenomousCreature copied them, because it couldn't inherit them. Change both.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> bestiary =
                    [
                        new Creature("Grey wolf", 60),
                        new FlyingCreature("Ember bat", 25),
                        new VenomousCreature("Cave spider", 30),
                        new FlyingVenomousCreature("Marsh wyvern", 80),
                    ];

                    foreach (Creature creature in bestiary)
                    {
                        Console.WriteLine(creature.Describe());
                    }

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", soars";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class FlyingVenomousCreature : Creature
                        {
                            public FlyingVenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", soars, venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The wolf catches fire",
                Prompt = """
                    The grey wolf in the room catches fire. Its class can't change, so write a method `Creature Ignite(Creature creature)` that gives back a new BurningCreature with the same name and health, and use it to replace the wolf in the room's list. The fight's target was chosen before the fire, so it still holds the old wolf, and the program shows it:

                    ```text
                    In the room: Grey wolf: 60 health, burning
                    The fight's target: Grey wolf: 60 health
                    Same wolf: False
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", 60);
                    Creature target = wolf;
                    List<Creature> room = [wolf];

                    // Set the wolf in the room alight here.

                    Console.WriteLine($"In the room: {room[0].Describe()}");
                    Console.WriteLine($"The fight's target: {target.Describe()}");
                    Console.WriteLine($"Same wolf: {room[0] == target}");

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class BurningCreature : Creature
                        {
                            public BurningCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", burning";
                        }
                    }
                    """,
                ExpectedOutput = """
                    In the room: Grey wolf: 60 health, burning
                    The fight's target: Grey wolf: 60 health
                    Same wolf: False
                    """,
                MustContain = ["Creature Ignite(Creature creature)", "new BurningCreature(creature.Name, creature.Health)", "room[0] = Ignite(room[0]);"],
                MustNotContain = ["\"In the room: Grey"],
                Hint = "Ignite is one line: `=> new BurningCreature(creature.Name, creature.Health);`. Put it after the statements, and call it where the comment is, storing what it gives back in `room[0]`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", 60);
                    Creature target = wolf;
                    List<Creature> room = [wolf];

                    room[0] = Ignite(room[0]);

                    Console.WriteLine($"In the room: {room[0].Describe()}");
                    Console.WriteLine($"The fight's target: {target.Describe()}");
                    Console.WriteLine($"Same wolf: {room[0] == target}");

                    Creature Ignite(Creature creature) => new BurningCreature(creature.Name, creature.Health);

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class BurningCreature : Creature
                        {
                            public BurningCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", burning";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rows can't write classes",
                Prompt = """
                    Content rows (lesson 6.8.1) can say what a creature does, but a row can't write a class, so the code needs one ready for every mix. Write the four-class tree and a row class `CreatureRow` with public fields `name` (starting as `""`), `health`, `flies` and `venomous`, all in namespace Emberfall.Rules. Fill a list with four rows: the grey wolf (60), the ember bat (25, flies), the cave spider (30, venomous) and the marsh wyvern (80, both). Write `Creature Make(CreatureRow row)` with a switch expression on `(row.flies, row.venomous)` that has a case for each of the four mixes, and print what it makes from each row:

                    ```text
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Cave spider: 30 health, venomous
                    Marsh wyvern: 80 health, flies, venomous
                    ```

                    A third yes-or-no field would need eight cases, and eight classes behind them.
                    """,
                ExpectedOutput = """
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Cave spider: 30 health, venomous
                    Marsh wyvern: 80 health, flies, venomous
                    """,
                MustContain = ["public class CreatureRow", "(row.flies, row.venomous) switch", "(true, true) =>"],
                MustNotContain = ["Console.WriteLine(\"Grey"],
                Hint = "Each case is a tuple pattern (lesson 2.17.5): `(true, false) => new FlyingCreature(row.name, row.health),`. The method's return type, Creature, lets each case make a different class.",
                Solution = """
                    using Emberfall.Rules;

                    List<CreatureRow> rows =
                    [
                        new CreatureRow { name = "Grey wolf", health = 60 },
                        new CreatureRow { name = "Ember bat", health = 25, flies = true },
                        new CreatureRow { name = "Cave spider", health = 30, venomous = true },
                        new CreatureRow { name = "Marsh wyvern", health = 80, flies = true, venomous = true },
                    ];

                    foreach (CreatureRow row in rows)
                    {
                        Console.WriteLine(Make(row).Describe());
                    }

                    Creature Make(CreatureRow row) => (row.flies, row.venomous) switch
                    {
                        (false, false) => new Creature(row.name, row.health),
                        (true, false) => new FlyingCreature(row.name, row.health),
                        (false, true) => new VenomousCreature(row.name, row.health),
                        (true, true) => new FlyingVenomousCreature(row.name, row.health),
                    };

                    namespace Emberfall.Rules
                    {
                        public class CreatureRow
                        {
                            public string name = "";
                            public int health;
                            public bool flies;
                            public bool venomous;
                        }

                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class FlyingVenomousCreature : Creature
                        {
                            public FlyingVenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Wings and stone",
                Prompt = """
                    Without looking back, write a tree for two other features, flying and armoured, in namespace Emberfall.Rules: Creature (a name, health, and a virtual Describe), FlyingCreature, ArmouredCreature and FlyingArmouredCreature, which add `, flies`, `, armoured` and `, flies, armoured`. Print this bestiary:

                    ```text
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Stone golem: 120 health, armoured
                    Gargoyle: 70 health, flies, armoured
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: 60 health
                    Ember bat: 25 health, flies
                    Stone golem: 120 health, armoured
                    Gargoyle: 70 health, flies, armoured
                    """,
                MustContain = ["namespace Emberfall.Rules", "public virtual string Describe()", "base.Describe()", "public class FlyingArmouredCreature : Creature"],
                MustNotContain = ["Console.WriteLine(\"Grey", "\"Gargoyle: "],
                Hint = "Each derived class has a constructor that passes its name and health on with `: base(name, health)`, and an override of Describe that adds its words to `base.Describe()`.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> bestiary =
                    [
                        new Creature("Grey wolf", 60),
                        new FlyingCreature("Ember bat", 25),
                        new ArmouredCreature("Stone golem", 120),
                        new FlyingArmouredCreature("Gargoyle", 70),
                    ];

                    foreach (Creature creature in bestiary)
                    {
                        Console.WriteLine(creature.Describe());
                    }

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class ArmouredCreature : Creature
                        {
                            public ArmouredCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", armoured";
                        }

                        public class FlyingArmouredCreature : Creature
                        {
                            public FlyingArmouredCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, armoured";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The class report",
                Prompt = """
                    How big would Emberfall's tree get? Write a flags enum `Features` (lesson 1.16.4) with None = 0, Flies = 1, Venomous = 2 and Armoured = 4, and a list of `(string Name, Features Mix)` tuples for seven creatures: the grey wolf and the cave bear (no features), the ember bat (flies), the cave spider (venomous), the marsh wyvern (flies and venomous), the stone golem (armoured) and the gargoyle (flies and armoured).

                    For each different mix, in order of its value, print the class a tree would need and the creatures that need it. Build each class name with `HasFlag`: Flying, then Venomous, then Armoured, for each flag the mix has, then Creature. Find the mixes with Distinct. Then print a summary:

                    ```text
                    Creature: Grey wolf, Cave bear
                    FlyingCreature: Ember bat
                    VenomousCreature: Cave spider
                    FlyingVenomousCreature: Marsh wyvern
                    ArmouredCreature: Stone golem
                    FlyingArmouredCreature: Gargoyle
                    7 creatures need 6 of the 8 classes that 3 features make.
                    ```
                    """,
                ExpectedOutput = """
                    Creature: Grey wolf, Cave bear
                    FlyingCreature: Ember bat
                    VenomousCreature: Cave spider
                    FlyingVenomousCreature: Marsh wyvern
                    ArmouredCreature: Stone golem
                    FlyingArmouredCreature: Gargoyle
                    7 creatures need 6 of the 8 classes that 3 features make.
                    """,
                MustContain = ["[Flags]", ".HasFlag(", ".Distinct()"],
                MustNotContain = ["FlyingArmouredCreature", "FlyingVenomousCreature", "6 of the 8"],
                Hint = "`bestiary.Select(creature => creature.Mix).Distinct().OrderBy(mix => mix).ToList()` gives the mixes in order. For each, Where picks the creatures with that mix, and a method `string ClassFor(Features mix)` adds a word for each flag it has.",
                Solution = """
                    List<(string Name, Features Mix)> bestiary =
                    [
                        ("Grey wolf", Features.None),
                        ("Cave bear", Features.None),
                        ("Ember bat", Features.Flies),
                        ("Cave spider", Features.Venomous),
                        ("Marsh wyvern", Features.Flies | Features.Venomous),
                        ("Stone golem", Features.Armoured),
                        ("Gargoyle", Features.Flies | Features.Armoured),
                    ];

                    List<Features> mixes = bestiary.Select(creature => creature.Mix).Distinct().OrderBy(mix => mix).ToList();
                    foreach (Features mix in mixes)
                    {
                        IEnumerable<string> names = bestiary.Where(creature => creature.Mix == mix).Select(creature => creature.Name);
                        Console.WriteLine($"{ClassFor(mix)}: {string.Join(", ", names)}");
                    }

                    Console.WriteLine($"{bestiary.Count} creatures need {mixes.Count} of the 8 classes that 3 features make.");

                    string ClassFor(Features mix)
                    {
                        string name = "";
                        if (mix.HasFlag(Features.Flies))
                        {
                            name += "Flying";
                        }

                        if (mix.HasFlag(Features.Venomous))
                        {
                            name += "Venomous";
                        }

                        if (mix.HasFlag(Features.Armoured))
                        {
                            name += "Armoured";
                        }

                        return name + "Creature";
                    }

                    [Flags]
                    enum Features
                    {
                        None = 0,
                        Flies = 1,
                        Venomous = 2,
                        Armoured = 4,
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.9.1.pc1",
                Title = "The tree in Unity, and the error it can't get past",
                Steps = """
                    1. Open Practice from Unity Hub. In Assets/Scenes, make a new scene called Components, and open it. This unit's lessons practise there.
                    2. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it CreatureTree. Replace everything in it with the first file below. It's four plain classes, not a script.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called TreeBestiary, and replace everything in it with the second file. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > Create Empty, rename it Tree Bestiary, and add the TreeBestiary script to it. Save the scene.
                    5. Make sure Clear on Play is on in the Console window. Press Play, read the Console window, and stop.
                    6. Try the wyvern the way it can't be written. In CreatureTree.cs, add the third block inside the namespace, after the last class. Save, switch to Unity, and read the Console window. Then take the block out again, save, and check the red error has gone.

                    ```
                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class FlyingVenomousCreature : Creature
                        {
                            public FlyingVenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, venomous";
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class TreeBestiary : MonoBehaviour
                    {
                        void Start()
                        {
                            List<Creature> bestiary = new List<Creature>
                            {
                                new Creature("Grey wolf", 60),
                                new FlyingCreature("Ember bat", 25),
                                new VenomousCreature("Cave spider", 30),
                                new FlyingVenomousCreature("Marsh wyvern", 80),
                            };

                            foreach (Creature creature in bestiary)
                            {
                                Debug.Log(creature.Describe());
                            }
                        }
                    }
                    ```

                    ```
                    public class Wyvern : FlyingCreature, VenomousCreature
                    {
                        public Wyvern(string name, int health) : base(name, health)
                        {
                        }
                    }
                    ```
                    """,
                Expected = """
                    Play logs four lines: `Grey wolf: 60 health`, `Ember bat: 25 health, flies`, `Cave spider: 30 health, venomous` and `Marsh wyvern: 80 health, flies, venomous`. With the Wyvern block in, the Console window shows a red compile error from CreatureTree.cs with the code CS1721, saying Wyvern can't have multiple base classes, and Unity won't enter Play mode until it's fixed. Taking the block out clears it.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Creature' could not be found`, **CS0246**: CreatureTree.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - **CS0506** on an override: Creature's Describe has lost its `virtual`. Put it back.
                    - Nothing is logged: the Tree Bestiary game object isn't in the Components scene, or TreeBestiary isn't on it.
                    - A Wyvern error is still there after you took the block out: the file wasn't saved, or part of the block is left. Compare CreatureTree.cs with the first file.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.1.d1",
                Prompt = """
                    The marsh wyvern flies and is venomous, so this tree tries to give it both features by inheriting from both classes. The compiler stops with **CS1721**, saying Wyvern can't have more than one base class. Keep the class called Wyvern, and fix it so the program prints:

                    ```text
                    Marsh wyvern: 80 health, flies, venomous
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Creature wyvern = new Wyvern("Marsh wyvern", 80);
                    Console.WriteLine(wyvern.Describe());

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class Wyvern : FlyingCreature, VenomousCreature
                        {
                            public Wyvern(string name, int health) : base(name, health)
                            {
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Marsh wyvern: 80 health, flies, venomous
                    """,
                Hint = "A class gets one base class. Inherit from Creature, and give Wyvern its own override of Describe with both features' words: the copy that a tree forces on a mix.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wyvern = new Wyvern("Marsh wyvern", 80);
                    Console.WriteLine(wyvern.Describe());

                    namespace Emberfall.Rules
                    {
                        public class Creature
                        {
                            public Creature(string name, int health)
                            {
                                Name = name;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Health { get; }

                            public virtual string Describe() => $"{Name}: {Health} health";
                        }

                        public class FlyingCreature : Creature
                        {
                            public FlyingCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies";
                        }

                        public class VenomousCreature : Creature
                        {
                            public VenomousCreature(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", venomous";
                        }

                        public class Wyvern : Creature
                        {
                            public Wyvern(string name, int health) : base(name, health)
                            {
                            }

                            public override string Describe() => base.Describe() + ", flies, venomous";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a class explosion?",
                null,
                ["Needing a new class for every mix of features", "A program that crashes because it has too many classes", "A base class with too many methods", "Making many objects from one class"],
                0,
                "When features are added by inheritance, each mix of them needs a class of its own, such as FlyingVenomousCreature, so the classes multiply."),
            new QuizQuestion(
                "Creatures in a tree mix three yes-or-no features freely. How many classes does the tree need for every mix?",
                null,
                ["8", "4", "3", "6"],
                0,
                "Each feature doubles the mixes so far: 2, 4, 8. Counting the plain Creature, that's 8 classes."),
            new QuizQuestion(
                "Why does FlyingVenomousCreature copy flying's code instead of inheriting it?",
                null,
                ["A C# class can have only one base class", "Inherited code runs more slowly", "Copied code is easier to change later", "Virtual methods can't be inherited twice in a row"],
                0,
                "C# gives a class one base class, CS1721 otherwise, so a mix can inherit at most one of its features and must copy the others."),
            new QuizQuestion(
                "In the middle of a fight, a wolf catches fire. Why can't a tree make it a BurningCreature?",
                null,
                ["An object's class is chosen by new and never changes", "BurningCreature would need two base classes", "Burning creatures can't have health", "A derived class can't be stored in a list of its base class"],
                0,
                "The only way is a new object with the values copied across, and everything holding the old wolf still holds the old one."),
            new QuizQuestion(
                "What does this print?",
                """
                Creature wyvern = new FlyingVenomousCreature("Marsh wyvern", 80);
                Console.WriteLine(wyvern is FlyingCreature);
                """,
                ["False", "True", "Marsh wyvern", "It doesn't compile"],
                0,
                "FlyingVenomousCreature inherits from Creature, not FlyingCreature, so the check by class says it doesn't fly, though it does."),
            new QuizQuestion(
                "When is an inheritance tree still a good choice?",
                null,
                ["For a few kinds that never mix and never change, such as game states", "Whenever two classes share a feature", "For status effects that come and go in a fight", "For every feature a designer might add later"],
                0,
                "Trees work when each kind is fixed for life and doesn't combine with others. Keep them shallow."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.1.c1", "What is a class explosion?", "Needing a new class for every mix of features, such as FlyingVenomousCreature, because the features were added by inheritance."),
            new RecapCard("6.9.1.c2", "How many classes do n mixable yes-or-no features need in a tree?", "2 to the power n: each feature doubles the count, so 3 features need 8 and 5 need 32."),
            new RecapCard("6.9.1.c3", "Name three limits of inheritance trees.", "One base class, so mixes copy code; an object's class is fixed for life; and only code can make classes, so data can't add a mix."),
            new RecapCard("6.9.1.c4", "Why is `creature is FlyingCreature` a risky way to ask whether a creature flies?", "It misses every class that flies without inheriting from FlyingCreature, such as a mix that copied the feature."),
        ],
    };

    private static LessonContent BuildingThingsFromParts() => new()
    {
        LessonId = "6.9.2",
        Concept = """
            Lesson 6.9.1's tree doubled with every feature. This lesson builds the same creatures another way: from parts. A part is a small class for one feature, such as Health, Bite or Flying, and a creature is a name and a list of the parts it has. A marsh wyvern that flies and is venomous isn't a new class: it's a creature with a Flying part and a Venomous part.

            This is **composition** (unit 2.7), taken a step further. Lesson 2.19.6's monsters had one fixed slot for each part: an attack and a movement. Here a creature holds any parts at all, in any number, and they can be added and taken away while the game runs.

            **Why you'd want it.** Five features are five small classes, not thirty-two. A wolf catches fire by gaining a Burning part and stops burning by losing it, and it's the same wolf all along, so everything holding it sees the change. And a content row can list a creature's parts, so one method builds any mix a designer writes.

            Think of a traveller's pack. Nobody buys a different pack for each mix of rope, lantern and bread. You put in what the trip needs, check what's inside before you reach for it, and take things out when they're used up.

            **The same four creatures, from parts:**

            ```
            using Emberfall.Rules;

            List<Creature> bestiary =
            [
                new Creature("Grey wolf", new Health(60), new Bite(6)),
                new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                new Creature("Cave spider", new Health(30), new Bite(5), new Venomous()),
                new Creature("Marsh wyvern", new Health(80), new Bite(9), new Flying(), new Venomous()),
            ];

            foreach (Creature creature in bestiary)
            {
                Console.WriteLine(creature.Describe());
            }

            foreach (Creature creature in bestiary)
            {
                if (creature.Has<Flying>())
                {
                    Console.WriteLine($"{creature.Name} takes to the air.");
                }
            }

            Console.WriteLine($"The wyvern bites for {bestiary[3].Get<Bite>().Damage}.");

            namespace Emberfall.Rules
            {
                public interface IPart
                {
                    string Describe();
                }

                public class Creature
                {
                    private readonly List<IPart> _parts = new List<IPart>();

                    public Creature(string name, params IPart[] parts)
                    {
                        Name = name;
                        _parts.AddRange(parts);
                    }

                    public string Name { get; }

                    public void Add(IPart part) => _parts.Add(part);

                    public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                    public T Get<T>() where T : IPart
                    {
                        foreach (IPart part in _parts)
                        {
                            if (part is T found)
                            {
                                return found;
                            }
                        }

                        throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                    }

                    public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                    public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                }

                public class Health : IPart
                {
                    public Health(int max)
                    {
                        Max = max;
                        Current = max;
                    }

                    public int Max { get; }

                    public int Current { get; private set; }

                    public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                    public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                    public string Describe() => $"{Current}/{Max} health";
                }

                public class Bite : IPart
                {
                    public Bite(int damage)
                    {
                        Damage = damage;
                    }

                    public int Damage { get; }

                    public string Describe() => $"bites for {Damage}";
                }

                public class Flying : IPart
                {
                    public string Describe() => "flies";
                }

                public class Venomous : IPart
                {
                    public string Describe() => "venomous";
                }
            }
            ```

            ```text
            Grey wolf: 60/60 health, bites for 6
            Ember bat: 25/25 health, bites for 4, flies
            Cave spider: 30/30 health, bites for 5, venomous
            Marsh wyvern: 80/80 health, bites for 9, flies, venomous
            Ember bat takes to the air.
            Marsh wyvern takes to the air.
            The wyvern bites for 9.
            ```

            **Piece by piece:**

            - IPart is the **interface** every part implements. It promises one thing: a part can describe itself.
            - Health, Bite, Flying and Venomous are the parts, one small class for each feature, holding the numbers that feature needs. Flying and Venomous need none. Health keeps its Current between 0 and Max: TakeDamage and Heal are the only ways to change it.
            - Creature holds a name and a `List<IPart>`. Its constructor takes `params IPart[] parts` (lesson 1.13.5), so you list as many parts as you like.
            - `Has<T>()` is a **generic method** (lesson 2.13.2). `where T : IPart` is its **constraint**: T must be a kind of part. Inside, `part is T` asks whether a part is of that kind, so `Has<Flying>()` is true for the bat and the wyvern, and for nothing else.
            - `Get<T>()` finds the part and gives it back as a T, so you can use its own members, such as a Bite's Damage. If there's none, it throws an InvalidOperationException that names the missing part: `typeof(T).Name` is the class's name, such as Bite.
            - `Add` puts a part in while the game runs, and `Remove<T>()` takes out every part of that kind.
            - Describe asks each part to describe itself, with Select, and joins the answers.

            Compare lesson 6.9.1's third example: the check for flying missed the wyvern, because it asked about classes. `Has<Flying>()` asks the creature what it has, so every flier is found, however its parts are mixed.

            **The rules:**

            1. Make one small class for each feature, implementing IPart and holding that feature's numbers.
            2. A creature is a name and the parts it should have. Give a new creature its parts when you make it.
            3. Ask `Has<T>()` whether a creature has a kind of part. Use `Get<T>()` to work with it.
            4. Only call `Get<T>()` when you know the part is there, because it throws if it isn't.
            5. Add and remove parts as things change in the game: catching fire adds Burning, and the flames going out removes it.
            6. Give every creature parts of its own. Never hand one part object to two creatures.

            **Common mistakes:**

            - `Get<Bite>()` on a creature with no Bite, such as a training dummy. It throws an InvalidOperationException, `Training dummy has no Bite.` Check with `Has<Bite>()` first.
            - Forgetting `: IPart` on a part's class. Handing it to a creature is then **CS1503**, because it can't be turned into an IPart, and `Has<Flying>()` is **CS0311**, because Flying doesn't meet the constraint.
            - One part shared by two creatures: `Health health = new Health(60);` given to two wolves. Hurt one and both lose health, because both hold the same object (lesson 2.5.2).
            """,
        UnderTheHood = """
            **Finding a part.** Has and Get walk the list from the start, testing each part's type with `is`, which looks at the object's runtime type (lesson 2.9.3), not the variable's. It's a linear search (lesson 3.1.5), which is quick for the handful of parts a creature has. A creature with hundreds of parts would want a dictionary keyed by type instead, but a creature that complicated is usually a sign of a mistake.

            **One of each kind.** Nothing stops a creature having two Bites. Get gives back the first, as `List<T>`'s order keeps them, and Remove takes out both, because RemoveAll removes every part that matches. Most games keep to one part of each kind, and code that adds a part can check Has first.

            **Parts don't know their creature.** A Bite holds a number and nothing else: it doesn't know who it belongs to, or what a turn is. That keeps parts tiny and easy to test, and lets the same kind of part serve a wolf, a bat or a hero. Lesson 6.9.4 puts what happens each turn in systems instead.

            **You've used this before.** A Unity game object is a holder of parts, its components, and `GetComponent<Health>()` is a Get. Lesson 6.9.3 puts the two side by side.
            """,
        Examples =
        [
            new WorkedExample(
                "A creature from parts",
                """
                using Emberfall.Rules;

                Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));
                Console.WriteLine(wolf.Describe());
                Console.WriteLine($"Does it bite? {wolf.Has<Bite>()}");
                Console.WriteLine($"It bites for {wolf.Get<Bite>().Damage}.");

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf: 60/60 health, bites for 6
                Does it bite? True
                It bites for 6.
                ```

                The wolf is one Creature with two parts, handed to its constructor. Describe joins what each part says about itself, in the order the parts were given. `Has<Bite>()` is true, so `Get<Bite>()` is safe, and it gives back the Bite itself, so `.Damage` works.

                **Try this:** make a cave bear with `new Health(110)` and `new Bite(12)`. You need no new class, only new numbers.
                """),
            new WorkedExample(
                "No class for every mix",
                """
                using Emberfall.Rules;

                List<Creature> bestiary =
                [
                    new Creature("Grey wolf", new Health(60), new Bite(6)),
                    new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                    new Creature("Cave spider", new Health(30), new Bite(5), new Venomous()),
                    new Creature("Marsh wyvern", new Health(80), new Bite(9), new Flying(), new Venomous()),
                ];

                foreach (Creature creature in bestiary)
                {
                    string ground = creature.Has<Flying>() ? "flies" : "walks";
                    string venom = creature.Has<Venomous>() ? " and is venomous" : "";
                    Console.WriteLine($"{creature.Name} {ground}{venom}.");
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Flying : IPart
                    {
                        public string Describe() => "flies";
                    }

                    public class Venomous : IPart
                    {
                        public string Describe() => "venomous";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf walks.
                Ember bat flies.
                Cave spider walks and is venomous.
                Marsh wyvern flies and is venomous.
                ```

                Four mixes of two features, and only two feature classes, Flying and Venomous. Each question is asked of the creature, not of its class, so the wyvern answers yes to both. Lesson 6.9.1 needed four classes and an `is` check naming two of them to do the same.

                **Try this:** add a gargoyle, `new Creature("Gargoyle", new Health(70), new Flying())`. It joins the list with no change to any class, and the loop finds that it flies.
                """),
            new WorkedExample(
                "Parts that come and go",
                """
                using Emberfall.Rules;

                Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));
                Creature target = wolf;

                wolf.Add(new Burning(5, 3));
                Console.WriteLine(target.Describe());
                Console.WriteLine($"Burning: {target.Has<Burning>()}");

                wolf.Remove<Burning>();
                Console.WriteLine(target.Describe());
                Console.WriteLine($"Burning: {target.Has<Burning>()}");

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; }

                        public string Describe() => $"burning ({Damage} a turn)";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf: 60/60 health, bites for 6, burning (5 a turn)
                Burning: True
                Grey wolf: 60/60 health, bites for 6
                Burning: False
                ```

                Catching fire is one Add, and the flames going out is one Remove. The wolf is the same object throughout, so `target`, chosen before the fire, sees every change. In lesson 6.9.1's tree, the target was left holding a wolf that never burned.

                **Try this:** add a second Burning before the Remove. Describe lists both, and one `Remove<Burning>()` takes them both away, because RemoveAll removes every part of that kind.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature dummy = new Creature("Training dummy", new Health(50));
                Console.WriteLine(dummy.Has<Bite>());
                Console.WriteLine(dummy.Get<Bite>().Damage);

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }
                }
                """,
                "What happens?",
                ["It prints False, then stops with an InvalidOperationException: Training dummy has no Bite.", "It prints False, then 0", "It prints False, and nothing more", "It doesn't compile, because the dummy has no Bite"],
                0,
                "Has says no, but the next line asks for the Bite anyway. Get finds no part of that kind and throws, naming it. The compiler can't know which parts a creature will have, so it's a problem while running, not a compile error."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature first = new Creature("First wolf", new Health(60));
                Creature second = new Creature("Second wolf", new Health(60));
                first.Get<Health>().TakeDamage(15);
                second.Add(first.Get<Health>());
                Console.WriteLine(second.Get<Health>().Current);

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }
                }
                """,
                "What does this print?",
                ["60", "45", "15", "It stops with an exception"],
                0,
                "The second wolf now has two Health parts: its own, still at 60, and the first wolf's, at 45. Get gives back the first one in the list, its own. Sharing a part like this is a mistake: the first wolf's wounds now belong to both."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The ember bat",
                Prompt = """
                    Make the ember bat from parts: 25 health, a bite of 4, and Flying. Print it after the wolf:

                    ```text
                    Grey wolf: 60/60 health, bites for 6
                    Ember bat: 25/25 health, bites for 4, flies
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));
                    Console.WriteLine(wolf.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60 health, bites for 6
                    Ember bat: 25/25 health, bites for 4, flies
                    """,
                MustContain = ["new Creature(\"Ember bat\", new Health(25), new Bite(4), new Flying())"],
                MustNotContain = ["Console.WriteLine(\"Ember"],
                Hint = "Copy the wolf's line, and list the bat's three parts in the order the output shows them.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));
                    Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(bat.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A creature that describes itself",
                Prompt = """
                    In namespace Emberfall.Rules, write the interface `IPart` with `string Describe();`, and two parts. `Health` takes its maximum in its constructor and starts full, with get-only `Max` and `Current`, and describes itself as `60/60 health`. `Bite` takes its damage and describes itself as `bites for 6`. Then write `Creature`, with a Name, a list of parts, a constructor taking a name and `params IPart[] parts`, and a Describe that joins its parts' descriptions after its name. Make the grey wolf (60 health, a bite of 6) and the cave bear (110 health, a bite of 12):

                    ```text
                    Grey wolf: 60/60 health, bites for 6
                    Cave bear: 110/110 health, bites for 12
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60 health, bites for 6
                    Cave bear: 110/110 health, bites for 12
                    """,
                MustContain = ["public interface IPart", ": IPart", "params IPart[] parts", "namespace Emberfall.Rules"],
                MustNotContain = ["Console.WriteLine(\"Grey", "\"bites for 6\""],
                Hint = "Keep the parts in `private readonly List<IPart> _parts = new List<IPart>();` and fill it with AddRange. Describe can use `string.Join(\", \", _parts.Select(part => part.Describe()))`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));
                    Creature bear = new Creature("Cave bear", new Health(110), new Bite(12));
                    Console.WriteLine(wolf.Describe());
                    Console.WriteLine(bear.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; }

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask the creature",
                Prompt = """
                    In namespace Emberfall.Rules, write `IPart` with Describe, two parts with no numbers, `Flying` and `Venomous`, which describe themselves as `flies` and `venomous`, and a `Creature` with a Name, a constructor taking a name and `params IPart[] parts`, and `public bool Has<T>() where T : IPart`. Make the four creatures with only these parts: the grey wolf (none), the ember bat (Flying), the cave spider (Venomous) and the marsh wyvern (both). For each, print whether it flies or walks, and add `, venomous` if it is:

                    ```text
                    Grey wolf: walks
                    Ember bat: flies
                    Cave spider: walks, venomous
                    Marsh wyvern: flies, venomous
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: walks
                    Ember bat: flies
                    Cave spider: walks, venomous
                    Marsh wyvern: flies, venomous
                    """,
                MustContain = ["public bool Has<T>() where T : IPart", ".Has<Flying>()", ".Has<Venomous>()"],
                MustNotContain = ["Console.WriteLine(\"Grey", "is Flying"],
                Hint = "Has can be one line: `_parts.Any(part => part is T)`. In the loop, `creature.Has<Flying>() ? \"flies\" : \"walks\"` picks the first word.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> bestiary =
                    [
                        new Creature("Grey wolf"),
                        new Creature("Ember bat", new Flying()),
                        new Creature("Cave spider", new Venomous()),
                        new Creature("Marsh wyvern", new Flying(), new Venomous()),
                    ];

                    foreach (Creature creature in bestiary)
                    {
                        string moves = creature.Has<Flying>() ? "flies" : "walks";
                        string venom = creature.Has<Venomous>() ? ", venomous" : "";
                        Console.WriteLine($"{creature.Name}: {moves}{venom}");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Venomous : IPart
                        {
                            public string Describe() => "venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Reach for the part",
                Prompt = """
                    Use `Get<T>()` to print each creature's bite and maximum health, without changing the classes:

                    ```text
                    Grey wolf bites for 6 and has 60 health.
                    Ember bat bites for 4 and has 25 health.
                    Cave bear bites for 12 and has 110 health.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<Creature> room =
                    [
                        new Creature("Grey wolf", new Health(60), new Bite(6)),
                        new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                        new Creature("Cave bear", new Health(110), new Bite(12)),
                    ];

                    foreach (Creature creature in room)
                    {
                        Console.WriteLine(creature.Describe());
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf bites for 6 and has 60 health.
                    Ember bat bites for 4 and has 25 health.
                    Cave bear bites for 12 and has 110 health.
                    """,
                MustContain = [".Get<Bite>().Damage", ".Get<Health>().Max"],
                MustNotContain = ["bites for 6 and"],
                Hint = "Inside the loop, `creature.Get<Bite>().Damage` is the bite and `creature.Get<Health>().Max` the maximum health.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> room =
                    [
                        new Creature("Grey wolf", new Health(60), new Bite(6)),
                        new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                        new Creature("Cave bear", new Health(110), new Bite(12)),
                    ];

                    foreach (Creature creature in room)
                    {
                        Console.WriteLine($"{creature.Name} bites for {creature.Get<Bite>().Damage} and has {creature.Get<Health>().Max} health.");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Caught by the flames",
                Prompt = """
                    In namespace Emberfall.Rules, write `IPart` (with Describe), `Health` as the lesson has it (Max, Current and Describe are enough), `Burning`, which takes a damage and a number of turns and describes itself as `burning (5 a turn)`, and a `Creature` with Add, `Has<T>()`, `Remove<T>()` and Describe. The grey wolf (60 health) catches fire for 5 a turn and 3 turns, then the flames go out. Print the wolf and whether it's burning, before the fire, during it and after:

                    ```text
                    Grey wolf: 60/60 health
                    Burning: False
                    Grey wolf: 60/60 health, burning (5 a turn)
                    Burning: True
                    Grey wolf: 60/60 health
                    Burning: False
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60 health
                    Burning: False
                    Grey wolf: 60/60 health, burning (5 a turn)
                    Burning: True
                    Grey wolf: 60/60 health
                    Burning: False
                    """,
                MustContain = ["public void Add(IPart part)", "public void Remove<T>() where T : IPart", ".Add(new Burning(5, 3))", ".Remove<Burning>()"],
                MustNotContain = ["Console.WriteLine(\"Grey", "Console.WriteLine(\"Burning"],
                Hint = "Remove can be one line: `_parts.RemoveAll(part => part is T)`. A small method that prints the wolf and `Burning: {wolf.Has<Burning>()}` saves writing those lines three times.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", new Health(60));
                    Show();
                    wolf.Add(new Burning(5, 3));
                    Show();
                    wolf.Remove<Burning>();
                    Show();

                    void Show()
                    {
                        Console.WriteLine(wolf.Describe());
                        Console.WriteLine($"Burning: {wolf.Has<Burning>()}");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; }

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; }

                            public string Describe() => $"burning ({Damage} a turn)";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The skinchanger",
                Prompt = """
                    Without looking back, write `IPart`, the whole `Creature` (a constructor taking a name and `params IPart[] parts`, Name, Add, `Has<T>()`, `Get<T>()` that throws an InvalidOperationException when the part is missing, `Remove<T>()` and Describe), and the parts `Health` (Max, Current and Describe), `Bite` and `Flying`, in namespace Emberfall.Rules.

                    A skinchanger, 70 health, starts in wolf form with a bite of 8. It changes into a bat: its bite goes, and it gains Flying and a bite of 3. Print it before and after, then use Get for its new bite:

                    ```text
                    Skinchanger: 70/70 health, bites for 8
                    Skinchanger: 70/70 health, flies, bites for 3
                    In bat form it bites for 3.
                    ```
                    """,
                ExpectedOutput = """
                    Skinchanger: 70/70 health, bites for 8
                    Skinchanger: 70/70 health, flies, bites for 3
                    In bat form it bites for 3.
                    """,
                MustContain = ["public T Get<T>() where T : IPart", "throw new InvalidOperationException(", ".Remove<Bite>()", ".Get<Bite>().Damage"],
                MustNotContain = ["Console.WriteLine(\"Skinchanger", "for 3.\""],
                Hint = "Remove the Bite before adding the new parts, in the order the output lists them: Flying, then the new Bite. Get loops over the parts and gives back the first `part is T found`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature skinchanger = new Creature("Skinchanger", new Health(70), new Bite(8));
                    Console.WriteLine(skinchanger.Describe());

                    skinchanger.Remove<Bite>();
                    skinchanger.Add(new Flying());
                    skinchanger.Add(new Bite(3));
                    Console.WriteLine(skinchanger.Describe());
                    Console.WriteLine($"In bat form it bites for {skinchanger.Get<Bite>().Damage}.");

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; }

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Parts from rows",
                Prompt = """
                    Lesson 6.9.1's rows needed a case for every mix. With parts, they need one line for each field. Write a row class `CreatureRow` with public fields `name` (starting as `""`), `health`, `bite`, `flies` and `venomous`, and the lesson's `IPart`, `Creature`, `Health`, `Bite`, `Flying` and `Venomous`, all in namespace Emberfall.Rules. Write `Creature Build(CreatureRow row)`, which always gives the creature Health and a Bite, and adds Flying and Venomous only when the row says so. Build the four creatures from rows: the grey wolf (60, bite 6), the ember bat (25, bite 4, flies), the cave spider (30, bite 5, venomous) and the marsh wyvern (80, bite 9, both):

                    ```text
                    Grey wolf: 60/60 health, bites for 6
                    Ember bat: 25/25 health, bites for 4, flies
                    Cave spider: 30/30 health, bites for 5, venomous
                    Marsh wyvern: 80/80 health, bites for 9, flies, venomous
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60 health, bites for 6
                    Ember bat: 25/25 health, bites for 4, flies
                    Cave spider: 30/30 health, bites for 5, venomous
                    Marsh wyvern: 80/80 health, bites for 9, flies, venomous
                    """,
                MustContain = ["public class CreatureRow", "Creature Build(CreatureRow row)", ".Add(new Flying())", ".Add(new Venomous())"],
                MustNotContain = ["switch", "Console.WriteLine(\"Grey"],
                Hint = "Start with `Creature creature = new Creature(row.name, new Health(row.health), new Bite(row.bite));`, then `if (row.flies) { creature.Add(new Flying()); }`, the same for venom, and give the creature back.",
                Solution = """
                    using Emberfall.Rules;

                    List<CreatureRow> rows =
                    [
                        new CreatureRow { name = "Grey wolf", health = 60, bite = 6 },
                        new CreatureRow { name = "Ember bat", health = 25, bite = 4, flies = true },
                        new CreatureRow { name = "Cave spider", health = 30, bite = 5, venomous = true },
                        new CreatureRow { name = "Marsh wyvern", health = 80, bite = 9, flies = true, venomous = true },
                    ];

                    foreach (CreatureRow row in rows)
                    {
                        Console.WriteLine(Build(row).Describe());
                    }

                    Creature Build(CreatureRow row)
                    {
                        Creature creature = new Creature(row.name, new Health(row.health), new Bite(row.bite));
                        if (row.flies)
                        {
                            creature.Add(new Flying());
                        }

                        if (row.venomous)
                        {
                            creature.Add(new Venomous());
                        }

                        return creature;
                    }

                    namespace Emberfall.Rules
                    {
                        public class CreatureRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public bool flies;
                            public bool venomous;
                        }

                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Venomous : IPart
                        {
                            public string Describe() => "venomous";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A round of bites",
                Prompt = """
                    Ayla is built from parts too: a creature with 90 health and nothing else. She walks into a room with the grey wolf (60 health, a bite of 6), a training dummy (50 health, no bite) and the ember bat (25 health, a bite of 4, flies). Every creature in the room that has a Bite bites her once, in order: she takes its damage, and the program says so, with her health after. Anything without a Bite does nothing. Use the lesson's classes, with Health's TakeDamage, and print:

                    ```text
                    Grey wolf bites Ayla for 6: 84/90.
                    Training dummy does nothing.
                    Ember bat bites Ayla for 4: 80/90.
                    Ayla: 80/90 health
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf bites Ayla for 6: 84/90.
                    Training dummy does nothing.
                    Ember bat bites Ayla for 4: 80/90.
                    Ayla: 80/90 health
                    """,
                MustContain = [".Has<Bite>()", ".Get<Bite>().Damage", ".TakeDamage(", "new Creature(\"Ayla\", new Health(90))"],
                MustNotContain = ["84/90", "80/90"],
                Hint = "Keep Ayla's Health in a variable: `Health aylaHealth = ayla.Get<Health>();`. In the loop over the room, check `Has<Bite>()` before you Get it.",
                Solution = """
                    using Emberfall.Rules;

                    Creature ayla = new Creature("Ayla", new Health(90));
                    List<Creature> room =
                    [
                        new Creature("Grey wolf", new Health(60), new Bite(6)),
                        new Creature("Training dummy", new Health(50)),
                        new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                    ];

                    Health aylaHealth = ayla.Get<Health>();
                    foreach (Creature creature in room)
                    {
                        if (!creature.Has<Bite>())
                        {
                            Console.WriteLine($"{creature.Name} does nothing.");
                            continue;
                        }

                        int damage = creature.Get<Bite>().Damage;
                        aylaHealth.TakeDamage(damage);
                        Console.WriteLine($"{creature.Name} bites {ayla.Name} for {damage}: {aylaHealth.Current}/{aylaHealth.Max}.");
                    }

                    Console.WriteLine(ayla.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.9.2.pc1",
                Title = "Creatures from parts, with tests",
                Steps = """
                    1. Open Practice and the Components scene. Delete the Tree Bestiary game object from the Hierarchy and save the scene. Then, in the Project window, delete Assets/Scripts/Rules/CreatureTree.cs and Assets/Scripts/Game/TreeBestiary.cs: parts replace the tree, and the new Creature would clash with the old one.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Creature, and replace everything in it with the first file below: IPart and Creature. Unity has no implicit usings (lesson 1.18.6), so the file says which namespaces it needs.
                    3. In the same folder, make a MonoBehaviour Script called CreatureParts and replace everything in it with the second file: the parts.
                    4. Click Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, name it CreatureTests, and replace everything in it with the third file. Save all three, switch to Unity, and check the Console window has no red errors.
                    5. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }
                    }
                    ```

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Venomous : IPart
                        {
                            public string Describe() => "venomous";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; }

                            public string Describe() => $"burning ({Damage} a turn)";
                        }
                    }
                    ```

                    ```
                    using System;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Bite>(), Is.False);
                        }

                        [Test]
                        public void Get_gives_back_the_part_with_its_numbers()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Bite(6));

                            Assert.That(wolf.Get<Bite>().Damage, Is.EqualTo(6));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go_while_the_game_runs()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(5, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature wyvern = new Creature("Marsh wyvern", new Health(80), new Flying(), new Venomous());

                            Assert.That(wyvern.Describe(), Is.EqualTo("Marsh wyvern: 80/80 health, flies, venomous"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window has no red errors. In the Test Runner's EditMode tab, CreatureTests has five green ticks: A_creature_has_the_parts_it_was_made_with, Get_gives_back_the_part_with_its_numbers, Get_throws_for_a_missing_part, A_part_can_come_and_go_while_the_game_runs and Describe_lists_every_part.
                    """,
                Troubleshooting = """
                    - `The namespace 'Emberfall.Rules' already contains a definition for 'Creature'`, **CS0101**: CreatureTree.cs is still there. Delete it.
                    - `The name 'Math' does not exist in the current context`, **CS0103**, in CreatureParts.cs: the file is missing `using System;` at the top.
                    - `'List<IPart>' does not contain a definition for 'Any'`, or the same for Select, **CS1061**: Creature.cs is missing `using System.Linq;`.
                    - CreatureTests isn't in the Test Runner: it isn't in Assets/Scripts/Tests, so it isn't in the test assembly.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.2.d1",
                Prompt = """
                    Ayla strikes the first wolf of a pack for 20, but both wolves are hurt:

                    ```text
                    First wolf: 40/60 health, bites for 6
                    Second wolf: 40/60 health, bites for 6
                    ```

                    Fix it so only the wolf she struck is hurt:

                    ```text
                    First wolf: 40/60 health, bites for 6
                    Second wolf: 60/60 health, bites for 6
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Health wolfHealth = new Health(60);
                    Creature first = new Creature("First wolf", wolfHealth, new Bite(6));
                    Creature second = new Creature("Second wolf", wolfHealth, new Bite(6));

                    first.Get<Health>().TakeDamage(20);
                    Console.WriteLine(first.Describe());
                    Console.WriteLine(second.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }
                    }
                    """,
                ExpectedOutput = """
                    First wolf: 40/60 health, bites for 6
                    Second wolf: 60/60 health, bites for 6
                    """,
                Hint = "How many Health objects are there? Each wolf needs a part of its own.",
                Solution = """
                    using Emberfall.Rules;

                    Creature first = new Creature("First wolf", new Health(60), new Bite(6));
                    Creature second = new Creature("Second wolf", new Health(60), new Bite(6));

                    first.Get<Health>().TakeDamage(20);
                    Console.WriteLine(first.Describe());
                    Console.WriteLine(second.Describe());

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.9.2.d2",
                Prompt = """
                    The room's roll call prints the wolf, then stops with an InvalidOperationException: `Training dummy has no Bite.` Fix it so it prints:

                    ```text
                    Grey wolf bites for 6.
                    Training dummy doesn't bite.
                    Ember bat bites for 4.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    List<Creature> room =
                    [
                        new Creature("Grey wolf", new Health(60), new Bite(6)),
                        new Creature("Training dummy", new Health(50)),
                        new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                    ];

                    foreach (Creature creature in room)
                    {
                        Console.WriteLine($"{creature.Name} bites for {creature.Get<Bite>().Damage}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf bites for 6.
                    Training dummy doesn't bite.
                    Ember bat bites for 4.
                    """,
                Hint = "Get throws when the part isn't there. Ask the creature whether it has a Bite before you reach for it.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> room =
                    [
                        new Creature("Grey wolf", new Health(60), new Bite(6)),
                        new Creature("Training dummy", new Health(50)),
                        new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                    ];

                    foreach (Creature creature in room)
                    {
                        if (creature.Has<Bite>())
                        {
                            Console.WriteLine($"{creature.Name} bites for {creature.Get<Bite>().Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{creature.Name} doesn't bite.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this lesson, what is a creature made of?",
                null,
                ["A name and a list of parts, one small class for each feature", "A class derived from a class for each of its features", "One big class with a field for every feature in the game", "A row of data with no code at all"],
                0,
                "A creature holds the parts it has. Different mixes are different lists, not different classes."),
            new QuizQuestion(
                "What does `where T : IPart` do in `public bool Has<T>() where T : IPart`?",
                null,
                ["It lets T only be a kind of part", "It makes Has return an IPart", "It makes T default to IPart", "It checks the part at run time and returns false if it isn't one"],
                0,
                "It's a constraint (lesson 2.13.5): `Has<Flying>()` compiles because Flying implements IPart, and `Has<string>()` doesn't."),
            new QuizQuestion(
                "What does `dummy.Get<Bite>()` do when the dummy has no Bite?",
                null,
                ["Throws an InvalidOperationException naming the missing part", "Gives back null", "Gives back a Bite of 0", "Adds a Bite and gives it back"],
                0,
                "Get fails fast with a message that says what's missing. Ask Has first when a part may not be there."),
            new QuizQuestion(
                "A wolf catches fire during a fight. How does a creature built from parts show it?",
                null,
                ["wolf.Add(new Burning(5, 3)), and everything holding the wolf sees it", "By making a new BurningCreature and copying the wolf's values", "By changing the wolf's class to Burning", "It can't: parts are fixed when the creature is made"],
                0,
                "Parts come and go while the game runs, and the wolf stays the same object, so no one is left holding an old copy."),
            new QuizQuestion(
                "What goes wrong here?",
                """
                Health health = new Health(60);
                Creature first = new Creature("First wolf", health);
                Creature second = new Creature("Second wolf", health);
                """,
                ["Both wolves share one Health, so hurting one hurts both", "It doesn't compile: a Health can't be passed twice", "The second wolf has no health", "Nothing: each wolf gets a copy of the Health"],
                0,
                "Health is a class, so both wolves hold a reference to the same object. Give each creature parts of its own."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.2.c1", "How is a creature built from parts?", "A name and a list of parts, each a small class for one feature that implements IPart, such as Health, Bite or Flying."),
            new RecapCard("6.9.2.c2", "What do Has<T>() and Get<T>() do?", "Has asks whether the creature holds a part of kind T. Get gives that part back as a T, so you can use its members, and throws if there isn't one."),
            new RecapCard("6.9.2.c3", "How does a creature start or stop burning?", "Add a Burning part when it catches fire and Remove<Burning>() when the flames go out. It stays the same object throughout."),
            new RecapCard("6.9.2.c4", "Why must two creatures never share one part object?", "Parts are classes, so both would hold the same object: hurting one creature's Health would hurt the other's too."),
        ],
    };

    private static LessonContent ComponentsInUnityAndInPlainCSharp() => new()
    {
        LessonId = "6.9.3",
        Concept = """
            You've met this shape before. A Unity **game object** is a holder of parts: its **components** (unit 5.3). It has a name, and what it can do comes from the components on it, just as a creature's comes from its parts. This lesson puts Unity's components and lesson 6.9.2's plain C# parts side by side, so you can choose the right kind for each job in Emberfall.

            **Why it matters.** Emberfall is a Unity game, but its rules are plain C#, kept apart from Unity so they can be tested (units 5.10 and 5.11). A creature's health and bite are rules. The screen that shows the creature is Unity's. Knowing which kind of part a thing should be keeps the rules testable and the scripts thin.

            Think of two toolboxes holding the same tools. One is bolted to the workshop wall, beside the lights and the workbench: handy for jobs at the bench, but it stays in the workshop. The other you carry anywhere, to a test bench, onto a cart, out to a job. Unity's components are the toolbox on the wall; plain C# parts are the one you carry.

            **The same bat, both ways.** In Unity, with components:

            ```
            GameObject bat = new GameObject("Ember bat");
            bat.AddComponent<HealthComponent>().Max = 25;
            bat.AddComponent<FlyingComponent>();
            bool flies = bat.GetComponent<FlyingComponent>() != null;
            ```

            In plain C#, with parts:

            ```
            Creature bat = new Creature("Ember bat", new Health(25), new Flying());
            bool flies = bat.Has<Flying>();
            ```

            **Piece by piece, side by side:**

            - `new GameObject("Ember bat")` and `new Creature("Ember bat", ...)` both make a holder with a name.
            - `AddComponent<FlyingComponent>()` and `Add(new Flying())` both put a part on it. A component's values are set after it's added, from the Inspector or by code. A part gets its numbers through its constructor, so it's never half-made.
            - `GetComponent<T>()` gives null when there's no such component, and `TryGetComponent` (lesson 5.3.5) asks and gets in one go. `Has<T>()` asks, and `Get<T>()` throws when the part is missing.
            - `Destroy(component)` takes a component off at the end of the frame (lesson 5.3.8). `Remove<T>()` takes a part out at once.
            - Unity calls a component's Awake, Start and Update for you. A part does nothing until code asks it.

            The Unity versions here end in Component, such as HealthComponent, so one project can hold both kinds without two classes called Health.

            **When each fits.** Use Unity components for what lives in a scene and needs Unity:

            - things on screen, such as canvases, text and buttons;
            - anything that needs Update, coroutines or keys;
            - anything set up by hand in the Inspector, or kept in a prefab or a scene.

            Use plain C# parts for the game's rules:

            - anything you'd test in Edit mode with NUnit, with no scene and no frames;
            - anything made from content rows or kept in a save;
            - lots of small things, such as every item in every bag;
            - anything that happens in turns.

            Emberfall's creatures are rules, so their parts are plain C#. A thin script holds a creature and shows it: the **humble object** of lesson 5.11.7. Its Inspector fields say which parts to build, so a designer can still set a creature up in the Editor.

            **The rules:**

            1. If it needs a scene, the screen or frames, make it a Unity component.
            2. If it's a rule, make it a plain C# part, and test it.
            3. Let a thin script hold the plain C# creature and pass things in and out.
            4. Expect GetComponent to give null, and check, or use TryGetComponent.
            5. Remember Destroy waits for the end of the frame, while Remove happens at once.

            **Common mistakes:**

            - Making a component with `new HealthComponent()`. Unity warns that it isn't allowed: a component only exists on a game object, so add it with AddComponent.
            - Reading a component GetComponent didn't find. `GetComponent<BiteComponent>()` on a wooden door is null, and using it throws a NullReferenceException, which Unity logs before going on.
            - Expecting Destroy to act at once. GetComponent still finds the component until the frame ends.
            - Writing a rule inside a MonoBehaviour, so it can only be tested in Play mode, with a scene and frames.
            """,
        UnderTheHood = """
            **Two kinds of object.** A component is a Unity Object (lesson 5.4.9): Unity keeps track of it, calls its messages, shows its serialized fields in the Inspector and saves them in scenes and prefabs. That's also why a destroyed component compares equal to null. A plain C# part is an ordinary .NET object. Nothing calls it, nothing saves it unless you do, and the garbage collector (lesson 2.11.2) frees it once nothing refers to it.

            **What the Editor can see.** The Inspector shows a game object's components and their serialized fields, and Sharpen's Hierarchy view does the same on your phone. A plain C# creature held by a script doesn't appear there: it isn't a component, and its parts live in a private list. That's why a view keeps simple fields, such as MaxHealth and Flies, for the Inspector, and builds the creature from them.

            **Speed is rarely the reason.** Adding a component is more work than making a part, because Unity sets the component up and calls its messages. For a handful of creatures, neither cost matters at all. Choose by what the thing is, a rule or something in the scene, and let lesson 6.9.5 worry about thousands.
            """,
        Examples =
        [
            new WorkedExample(
                "Creatures as game objects",
                """
                using Sharpen.Engine;

                GameObject bat = new GameObject("Ember bat");
                bat.AddComponent<HealthComponent>().Max = 25;
                bat.AddComponent<BiteComponent>().Damage = 4;
                bat.AddComponent<FlyingComponent>();
                GameObject wolf = new GameObject("Grey wolf");
                wolf.AddComponent<HealthComponent>().Max = 60;
                wolf.AddComponent<BiteComponent>().Damage = 6;
                new GameObject("Bestiary").AddComponent<BestiaryLog>().Creatures = [bat, wolf];
                Application.Run();

                public class HealthComponent : MonoBehaviour
                {
                    public int Max = 10;
                }

                public class BiteComponent : MonoBehaviour
                {
                    public int Damage = 1;
                }

                public class FlyingComponent : MonoBehaviour
                {
                }

                public class BestiaryLog : MonoBehaviour
                {
                    public GameObject[] Creatures = [];

                    void Start()
                    {
                        foreach (GameObject creature in Creatures)
                        {
                            List<string> words = new List<string>();
                            if (creature.TryGetComponent(out HealthComponent health))
                            {
                                words.Add($"{health.Max} health");
                            }

                            if (creature.TryGetComponent(out BiteComponent bite))
                            {
                                words.Add($"bites for {bite.Damage}");
                            }

                            if (creature.GetComponent<FlyingComponent>() != null)
                            {
                                words.Add("flies");
                            }

                            Debug.Log($"{creature.name}: {string.Join(", ", words)}");
                        }
                    }
                }
                """,
                """
                This logs:

                ```text
                Ember bat: 25 health, bites for 4, flies
                Grey wolf: 60 health, bites for 6
                ```

                Each creature is a game object, and each feature a component: a script with fields and no Update. The set-up lines stand for the Editor, adding components and typing their values in the Inspector. BestiaryLog asks each game object for its components: TryGetComponent gets health and bite when they're there, and a null check finds the wings. In the Editor, the Inspector would list each creature's components, just as the set-up lines added them.

                **Try this:** add a third game object, a wooden door, with only a HealthComponent of 40, and add it to Creatures. It logs `Wooden door: 40 health`: no bite, no wings, and no error.
                """),
            new WorkedExample(
                "The same creatures as plain C#",
                """
                using Emberfall.Rules;

                List<Creature> bestiary =
                [
                    new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                    new Creature("Grey wolf", new Health(60), new Bite(6)),
                ];

                foreach (Creature creature in bestiary)
                {
                    Console.WriteLine(creature.Describe());
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Flying : IPart
                    {
                        public string Describe() => "flies";
                    }
                }
                """,
                """
                This prints:

                ```text
                Ember bat: 25/25 health, bites for 4, flies
                Grey wolf: 60/60 health, bites for 6
                ```

                The same two creatures, with no game objects, no scene and no frames. Nothing here mentions Sharpen.Engine, so it's a rule: it runs on your phone, in an Edit mode test or in a tool, unchanged. Each part got its numbers through its constructor, so no part was ever made without them.

                **Try this:** compare the two programs line by line. AddComponent became a part in the constructor, TryGetComponent became Has and Get, and BestiaryLog's three checks became Describe.
                """),
            new WorkedExample(
                "A view that holds a creature",
                """
                using Emberfall.Rules;
                using Sharpen.Engine;

                CreatureView wyvern = new GameObject("Marsh wyvern").AddComponent<CreatureView>();
                wyvern.MaxHealth = 80;
                wyvern.BiteDamage = 9;
                wyvern.Flies = true;
                wyvern.HasVenom = true;
                Application.Run();

                public class CreatureView : MonoBehaviour
                {
                    public int MaxHealth = 10;
                    public int BiteDamage;
                    public bool Flies;
                    public bool HasVenom;

                    public Creature? Creature { get; private set; }

                    void Start()
                    {
                        Creature creature = new Creature(name, new Health(MaxHealth));
                        if (BiteDamage > 0)
                        {
                            creature.Add(new Bite(BiteDamage));
                        }

                        if (Flies)
                        {
                            creature.Add(new Flying());
                        }

                        if (HasVenom)
                        {
                            creature.Add(new Venomous());
                        }

                        Creature = creature;
                        Debug.Log(creature.Describe());
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Flying : IPart
                    {
                        public string Describe() => "flies";
                    }

                    public class Venomous : IPart
                    {
                        public string Describe() => "venomous";
                    }
                }
                """,
                """
                This logs:

                ```text
                Marsh wyvern: 80/80 health, bites for 9, flies, venomous
                ```

                CreatureView is the bridge. It's a component, so it sits on a game object in the scene, and its four fields are what a designer fills in in the Inspector. In Start it builds a plain C# creature from them and keeps it in its Creature property, where other scripts can reach it. Every rule about the wyvern lives in the creature; the script only builds and shows it. It builds in Start because, on your phone, the set-up lines fill the fields after AddComponent's Awake.

                **Try this:** add `Debug.Log(GetComponents<MonoBehaviour>().Length);` to the end of Start. It logs 1: the view is the only script on the wyvern, because the creature and its parts aren't components.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                GameObject wolf = new GameObject("Grey wolf");
                new GameObject("Rain").AddComponent<Rain>().Target = wolf;
                Application.Run();

                public class BurningComponent : MonoBehaviour
                {
                    public int Damage = 1;
                }

                public class Rain : MonoBehaviour
                {
                    public GameObject? Target;

                    IEnumerator Start()
                    {
                        if (Target == null)
                        {
                            yield break;
                        }

                        BurningComponent fire = Target.AddComponent<BurningComponent>();
                        Destroy(fire);
                        Debug.Log(Target.GetComponent<BurningComponent>() != null);
                        yield return null;
                        Debug.Log(Target.GetComponent<BurningComponent>() != null);
                    }
                }
                """,
                "The rain puts the fire out the moment it starts. What does this log?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "Destroy takes the component off at the end of the frame, so GetComponent still finds it straight after. A frame later it's gone. A plain C# Remove would have taken it out at once."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject bear = new GameObject("Cave bear");
                HealthComponent health = bear.AddComponent<HealthComponent>();
                Debug.Log(health.Max);

                public class HealthComponent : MonoBehaviour
                {
                    public int Max = 10;
                }
                """,
                "Nothing has set the bear's health yet. What does this log?",
                ["10", "0", "110", "null"],
                0,
                "A component starts with the values its fields start with, here 10, until the Inspector or code changes them. A plain C# Health takes its maximum through its constructor, so it can't be made without one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Wings for the bat",
                Prompt = """
                    The ember bat has lost its wings. Add a FlyingComponent to it in the set-up lines, so the bestiary logs:

                    ```text
                    Ember bat: 25 health, bites for 4, flies
                    Grey wolf: 60 health, bites for 6
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject bat = new GameObject("Ember bat");
                    bat.AddComponent<HealthComponent>().Max = 25;
                    bat.AddComponent<BiteComponent>().Damage = 4;
                    GameObject wolf = new GameObject("Grey wolf");
                    wolf.AddComponent<HealthComponent>().Max = 60;
                    wolf.AddComponent<BiteComponent>().Damage = 6;
                    new GameObject("Bestiary").AddComponent<BestiaryLog>().Creatures = [bat, wolf];
                    Application.Run();

                    public class HealthComponent : MonoBehaviour
                    {
                        public int Max = 10;
                    }

                    public class BiteComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class FlyingComponent : MonoBehaviour
                    {
                    }

                    public class BestiaryLog : MonoBehaviour
                    {
                        public GameObject[] Creatures = [];

                        void Start()
                        {
                            foreach (GameObject creature in Creatures)
                            {
                                List<string> words = new List<string>();
                                if (creature.TryGetComponent(out HealthComponent health))
                                {
                                    words.Add($"{health.Max} health");
                                }

                                if (creature.TryGetComponent(out BiteComponent bite))
                                {
                                    words.Add($"bites for {bite.Damage}");
                                }

                                if (creature.GetComponent<FlyingComponent>() != null)
                                {
                                    words.Add("flies");
                                }

                                Debug.Log($"{creature.name}: {string.Join(", ", words)}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ember bat: 25 health, bites for 4, flies
                    Grey wolf: 60 health, bites for 6
                    """,
                MustContain = ["bat.AddComponent<FlyingComponent>();"],
                MustNotContain = ["Debug.Log(\"Ember"],
                Hint = "One line after the bat's bite: `bat.AddComponent<FlyingComponent>();`. BestiaryLog already looks for it.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject bat = new GameObject("Ember bat");
                    bat.AddComponent<HealthComponent>().Max = 25;
                    bat.AddComponent<BiteComponent>().Damage = 4;
                    bat.AddComponent<FlyingComponent>();
                    GameObject wolf = new GameObject("Grey wolf");
                    wolf.AddComponent<HealthComponent>().Max = 60;
                    wolf.AddComponent<BiteComponent>().Damage = 6;
                    new GameObject("Bestiary").AddComponent<BestiaryLog>().Creatures = [bat, wolf];
                    Application.Run();

                    public class HealthComponent : MonoBehaviour
                    {
                        public int Max = 10;
                    }

                    public class BiteComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class FlyingComponent : MonoBehaviour
                    {
                    }

                    public class BestiaryLog : MonoBehaviour
                    {
                        public GameObject[] Creatures = [];

                        void Start()
                        {
                            foreach (GameObject creature in Creatures)
                            {
                                List<string> words = new List<string>();
                                if (creature.TryGetComponent(out HealthComponent health))
                                {
                                    words.Add($"{health.Max} health");
                                }

                                if (creature.TryGetComponent(out BiteComponent bite))
                                {
                                    words.Add($"bites for {bite.Damage}");
                                }

                                if (creature.GetComponent<FlyingComponent>() != null)
                                {
                                    words.Add("flies");
                                }

                                Debug.Log($"{creature.name}: {string.Join(", ", words)}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Roll call, Unity's way",
                Prompt = """
                    Write a component `HealthComponent` with a public field `Max`, and a script `RollCall` with a public `GameObject[] Things`. Make two game objects: a grey wolf with a HealthComponent of 60, and a wooden door with no components. In RollCall's Start, use TryGetComponent to log each thing's health, or that it has none:

                    ```text
                    Grey wolf has 60 health.
                    Wooden door has no health.
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf has 60 health.
                    Wooden door has no health.
                    """,
                MustContain = ["using Sharpen.Engine;", "public class HealthComponent : MonoBehaviour", ".TryGetComponent(out HealthComponent", "Application.Run();"],
                MustNotContain = ["Debug.Log(\"Grey", "60 health."],
                Hint = "`if (thing.TryGetComponent(out HealthComponent health))` gives you the component when it's there. The else logs `{thing.name} has no health.`",
                Solution = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    wolf.AddComponent<HealthComponent>().Max = 60;
                    GameObject door = new GameObject("Wooden door");
                    new GameObject("Roll Call").AddComponent<RollCall>().Things = [wolf, door];
                    Application.Run();

                    public class HealthComponent : MonoBehaviour
                    {
                        public int Max = 10;
                    }

                    public class RollCall : MonoBehaviour
                    {
                        public GameObject[] Things = [];

                        void Start()
                        {
                            foreach (GameObject thing in Things)
                            {
                                if (thing.TryGetComponent(out HealthComponent health))
                                {
                                    Debug.Log($"{thing.name} has {health.Max} health.");
                                }
                                else
                                {
                                    Debug.Log($"{thing.name} has no health.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Roll call, in plain C#",
                Prompt = """
                    Now the same roll call as rules, with no Unity at all. In namespace Emberfall.Rules, write `IPart` with Describe, `Health` (a maximum, starting full, described as `60/60 health`), and a `Creature` with a name, a constructor taking `params IPart[] parts`, `Has<T>()` and `Get<T>()`. Make the grey wolf with a Health of 60 and the wooden door with no parts, and print with Console.WriteLine:

                    ```text
                    Grey wolf has 60 health.
                    Wooden door has no health.
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf has 60 health.
                    Wooden door has no health.
                    """,
                MustContain = ["namespace Emberfall.Rules", ".Has<Health>()", ".Get<Health>().Max"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"Grey"],
                Hint = "Has and Get are lesson 6.9.2's. The door is `new Creature(\"Wooden door\")`, with no parts at all.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> things = [new Creature("Grey wolf", new Health(60)), new Creature("Wooden door")];
                    foreach (Creature thing in things)
                    {
                        if (thing.Has<Health>())
                        {
                            Console.WriteLine($"{thing.Name} has {thing.Get<Health>().Max} health.");
                        }
                        else
                        {
                            Console.WriteLine($"{thing.Name} has no health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; }

                            public string Describe() => $"{Current}/{Max} health";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The fire trap",
                Prompt = """
                    Components can be added while the game runs. Write `BurningComponent` with a public field `Damage`, and a script `FireTrap` with a public `GameObject? Victim`. In its Start, the trap adds a BurningComponent to its victim, sets its Damage to 5, and logs what happened, reading the damage back with GetComponent. The victim is a grey wolf:

                    ```text
                    The trap sets Grey wolf alight.
                    Grey wolf burns for 5 a turn.
                    ```
                    """,
                ExpectedOutput = """
                    The trap sets Grey wolf alight.
                    Grey wolf burns for 5 a turn.
                    """,
                MustContain = ["public class BurningComponent : MonoBehaviour", ".AddComponent<BurningComponent>()", ".GetComponent<BurningComponent>()"],
                MustNotContain = ["Debug.Log(\"The trap", "Debug.Log(\"Grey"],
                Hint = "Check `if (Victim == null) { return; }` first. AddComponent gives back the new component, so you can set its Damage straight away. GetComponent gives `BurningComponent?`, so read it with `?.Damage`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    new GameObject("Fire Trap").AddComponent<FireTrap>().Victim = wolf;
                    Application.Run();

                    public class BurningComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class FireTrap : MonoBehaviour
                    {
                        public GameObject? Victim;

                        void Start()
                        {
                            if (Victim == null)
                            {
                                return;
                            }

                            Victim.AddComponent<BurningComponent>().Damage = 5;
                            Debug.Log($"The trap sets {Victim.name} alight.");
                            Debug.Log($"{Victim.name} burns for {Victim.GetComponent<BurningComponent>()?.Damage} a turn.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The flames go out",
                Prompt = """
                    The wolf caught fire in the first frame. In the next, the flames go out. Finish the coroutine: after the first wait, log that the flames go out and Destroy the wolf's BurningComponent, then log whether it's still there in the same frame. Wait one more frame and log it again:

                    ```text
                    Grey wolf catches fire.
                    Burning: True
                    The flames go out.
                    Burning this frame: True
                    Burning next frame: False
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    new GameObject("Fire").AddComponent<Fire>().Victim = wolf;
                    Application.Run();

                    public class BurningComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class Fire : MonoBehaviour
                    {
                        public GameObject? Victim;

                        IEnumerator Start()
                        {
                            if (Victim == null)
                            {
                                yield break;
                            }

                            Victim.AddComponent<BurningComponent>().Damage = 5;
                            Debug.Log($"{Victim.name} catches fire.");
                            Debug.Log($"Burning: {IsBurning()}");
                            yield return null;
                        }

                        private bool IsBurning() => Victim != null && Victim.GetComponent<BurningComponent>() != null;
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf catches fire.
                    Burning: True
                    The flames go out.
                    Burning this frame: True
                    Burning next frame: False
                    """,
                MustContain = ["Destroy(", "yield return null;"],
                MustNotContain = ["Burning next frame: False\""],
                Hint = "After the first `yield return null;`, call `Destroy(Victim.GetComponent<BurningComponent>());`, log, then wait again with another `yield return null;` before the last line.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    new GameObject("Fire").AddComponent<Fire>().Victim = wolf;
                    Application.Run();

                    public class BurningComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class Fire : MonoBehaviour
                    {
                        public GameObject? Victim;

                        IEnumerator Start()
                        {
                            if (Victim == null)
                            {
                                yield break;
                            }

                            Victim.AddComponent<BurningComponent>().Damage = 5;
                            Debug.Log($"{Victim.name} catches fire.");
                            Debug.Log($"Burning: {IsBurning()}");
                            yield return null;

                            Debug.Log("The flames go out.");
                            Destroy(Victim.GetComponent<BurningComponent>());
                            Debug.Log($"Burning this frame: {IsBurning()}");
                            yield return null;

                            Debug.Log($"Burning next frame: {IsBurning()}");
                        }

                        private bool IsBurning() => Victim != null && Victim.GetComponent<BurningComponent>() != null;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A view for the bat",
                Prompt = """
                    Write the bridge. A script `CreatureView` has public fields `MaxHealth` (starting at 10), `BiteDamage` and `Flies`, and a `Creature? Creature` property with a private set. In Start it builds a plain C# creature named after its game object, with a Health, a Bite if BiteDamage is more than 0, and Flying if Flies is true, keeps it in Creature, and logs its Describe. Use the lesson's `IPart`, `Creature`, `Health`, `Bite` and `Flying` in namespace Emberfall.Rules. Put a view on an ember bat game object with 25 health, a bite of 4, and wings:

                    ```text
                    Ember bat: 25/25 health, bites for 4, flies
                    ```
                    """,
                ExpectedOutput = """
                    Ember bat: 25/25 health, bites for 4, flies
                    """,
                MustContain = ["public class CreatureView : MonoBehaviour", "new Creature(name, new Health(MaxHealth))", "namespace Emberfall.Rules"],
                MustNotContain = ["Debug.Log(\"Ember"],
                Hint = "Build into a local variable first, `Creature creature = new Creature(name, new Health(MaxHealth));`, add the other parts with ifs, then set the property and log `creature.Describe()`.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    CreatureView bat = new GameObject("Ember bat").AddComponent<CreatureView>();
                    bat.MaxHealth = 25;
                    bat.BiteDamage = 4;
                    bat.Flies = true;
                    Application.Run();

                    public class CreatureView : MonoBehaviour
                    {
                        public int MaxHealth = 10;
                        public int BiteDamage;
                        public bool Flies;

                        public Creature? Creature { get; private set; }

                        void Start()
                        {
                            Creature creature = new Creature(name, new Health(MaxHealth));
                            if (BiteDamage > 0)
                            {
                                creature.Add(new Bite(BiteDamage));
                            }

                            if (Flies)
                            {
                                creature.Add(new Flying());
                            }

                            Creature = creature;
                            Debug.Log(creature.Describe());
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Eyes on the sky",
                Prompt = """
                    Without looking back, write the Unity version of flying: a component `FlyingComponent` with nothing in it, and a script `SkyWatch` with a public `GameObject[] Creatures` that, in Start, logs each creature that has a FlyingComponent and then how many of them fly. Make three game objects, an ember bat and a gargoyle with FlyingComponents and a grey wolf without, listed in that order with the wolf in the middle:

                    ```text
                    Ember bat circles overhead.
                    Gargoyle circles overhead.
                    2 of 3 take to the air.
                    ```
                    """,
                ExpectedOutput = """
                    Ember bat circles overhead.
                    Gargoyle circles overhead.
                    2 of 3 take to the air.
                    """,
                MustContain = ["public class FlyingComponent : MonoBehaviour", "GetComponent<FlyingComponent>()", "Application.Run();"],
                MustNotContain = ["Debug.Log(\"Ember", "2 of 3"],
                Hint = "Count the fliers in the loop with a null check on `GetComponent<FlyingComponent>()`, and log the count with `Creatures.Length` at the end.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject bat = new GameObject("Ember bat");
                    bat.AddComponent<FlyingComponent>();
                    GameObject wolf = new GameObject("Grey wolf");
                    GameObject gargoyle = new GameObject("Gargoyle");
                    gargoyle.AddComponent<FlyingComponent>();
                    new GameObject("Sky Watch").AddComponent<SkyWatch>().Creatures = [bat, wolf, gargoyle];
                    Application.Run();

                    public class FlyingComponent : MonoBehaviour
                    {
                    }

                    public class SkyWatch : MonoBehaviour
                    {
                        public GameObject[] Creatures = [];

                        void Start()
                        {
                            int fliers = 0;
                            foreach (GameObject creature in Creatures)
                            {
                                if (creature.GetComponent<FlyingComponent>() != null)
                                {
                                    Debug.Log($"{creature.name} circles overhead.");
                                    fliers++;
                                }
                            }

                            Debug.Log($"{fliers} of {Creatures.Length} take to the air.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fire in the cave",
                Prompt = """
                    Use both kinds of part. Three game objects each have a CreatureView, as exercise 6 wrote it but without the log in Start: a grey wolf (60 health, bite 6), an ember bat (25, bite 4, flies) and a cave bear (110, bite 12). A script `FireTrap` has a public `CreatureView[] Victims`. Its Start is a coroutine that waits one frame, so every view has built its creature, then goes through the victims: a creature that flies escapes, and any other catches fire with a plain C# `Burning` part of 5 a turn for 3 turns, and the trap logs its Describe:

                    ```text
                    Grey wolf: 60/60 health, bites for 6, burning (5 a turn)
                    Ember bat flits above the flames.
                    Cave bear: 110/110 health, bites for 12, burning (5 a turn)
                    ```

                    Use the lesson's classes, with `Burning` as lesson 6.9.2 has it, in namespace Emberfall.Rules.
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60 health, bites for 6, burning (5 a turn)
                    Ember bat flits above the flames.
                    Cave bear: 110/110 health, bites for 12, burning (5 a turn)
                    """,
                MustContain = ["IEnumerator Start()", "yield return null;", ".Has<Flying>()", ".Add(new Burning(5, 3))", "public CreatureView[] Victims"],
                MustNotContain = ["Debug.Log(\"Grey", "Debug.Log(\"Ember"],
                Hint = "Without the wait, the trap's Start might run before a view's Start has built its creature, and Unity promises no order. After `yield return null;`, read each `view.Creature` into a variable and skip it if it's null.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    CreatureView wolf = new GameObject("Grey wolf").AddComponent<CreatureView>();
                    wolf.MaxHealth = 60;
                    wolf.BiteDamage = 6;
                    CreatureView bat = new GameObject("Ember bat").AddComponent<CreatureView>();
                    bat.MaxHealth = 25;
                    bat.BiteDamage = 4;
                    bat.Flies = true;
                    CreatureView bear = new GameObject("Cave bear").AddComponent<CreatureView>();
                    bear.MaxHealth = 110;
                    bear.BiteDamage = 12;
                    new GameObject("Fire Trap").AddComponent<FireTrap>().Victims = [wolf, bat, bear];
                    Application.Run();

                    public class CreatureView : MonoBehaviour
                    {
                        public int MaxHealth = 10;
                        public int BiteDamage;
                        public bool Flies;

                        public Creature? Creature { get; private set; }

                        void Start()
                        {
                            Creature creature = new Creature(name, new Health(MaxHealth));
                            if (BiteDamage > 0)
                            {
                                creature.Add(new Bite(BiteDamage));
                            }

                            if (Flies)
                            {
                                creature.Add(new Flying());
                            }

                            Creature = creature;
                        }
                    }

                    public class FireTrap : MonoBehaviour
                    {
                        public CreatureView[] Victims = [];

                        IEnumerator Start()
                        {
                            yield return null;
                            foreach (CreatureView view in Victims)
                            {
                                Creature? creature = view.Creature;
                                if (creature == null)
                                {
                                    continue;
                                }

                                if (creature.Has<Flying>())
                                {
                                    Debug.Log($"{creature.Name} flits above the flames.");
                                }
                                else
                                {
                                    creature.Add(new Burning(5, 3));
                                    Debug.Log(creature.Describe());
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; }

                            public string Describe() => $"burning ({Damage} a turn)";
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.9.3.pc1",
                Title = "Creatures as game objects, in the Inspector",
                Steps = """
                    1. Open Practice and the Components scene. Click Assets/Scripts/Game and make four MonoBehaviour Scripts, HealthComponent, BiteComponent, FlyingComponent and BestiaryLog, with the four files below. As Unity has them, the values are private serialized fields. Save, switch to Unity, and check the Console window has no red errors.
                    2. Choose GameObject > Create Empty and rename it Ember bat. Click Add Component at the bottom of the Inspector, type HealthComponent, and choose it. Add BiteComponent and FlyingComponent the same way. Set Max to 25 and Damage to 4.
                    3. Make another empty game object, Grey wolf, with a HealthComponent (Max 60) and a BiteComponent (Damage 6).
                    4. Make a third, Bestiary, and add BestiaryLog. In the Inspector, click the + under Creatures twice, and drag Ember bat and Grey wolf from the Hierarchy into the two slots. Save the scene.
                    5. Press Play, read the Console window, and stop.
                    6. Click Ember bat, open the ⋮ menu at the right of FlyingComponent's title, and choose Remove Component. Press Play again and stop. Then put the wings back with Add Component, and save the scene.

                    ```
                    using UnityEngine;

                    public class HealthComponent : MonoBehaviour
                    {
                        [SerializeField] private int _max = 10;

                        public int Max => _max;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class BiteComponent : MonoBehaviour
                    {
                        [SerializeField] private int _damage = 1;

                        public int Damage => _damage;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class FlyingComponent : MonoBehaviour
                    {
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class BestiaryLog : MonoBehaviour
                    {
                        [SerializeField] private GameObject[] _creatures = new GameObject[0];

                        void Start()
                        {
                            foreach (GameObject creature in _creatures)
                            {
                                List<string> words = new List<string>();
                                if (creature.TryGetComponent(out HealthComponent health))
                                {
                                    words.Add($"{health.Max} health");
                                }

                                if (creature.TryGetComponent(out BiteComponent bite))
                                {
                                    words.Add($"bites for {bite.Damage}");
                                }

                                if (creature.GetComponent<FlyingComponent>() != null)
                                {
                                    words.Add("flies");
                                }

                                Debug.Log($"{creature.name}: {string.Join(", ", words)}");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Ember bat's Inspector lists Transform, Health Component, Bite Component and Flying Component. The first Play logs `Ember bat: 25 health, bites for 4, flies` and `Grey wolf: 60 health, bites for 6`. Without its FlyingComponent, the bat logs `Ember bat: 25 health, bites for 4`, and no code changed: the game object's components decided.
                    """,
                Troubleshooting = """
                    - A script isn't in the Add Component list: its file name doesn't match its class name, or the Console window has a red error to fix first.
                    - `NullReferenceException` from BestiaryLog: a Creatures slot is empty. Drag a game object into it, or click − to remove the slot.
                    - The values went back to 10 and 1: you set them while playing, and Unity puts everything back when you stop. Set them in Edit mode and save the scene.
                    """,
            },
            new PcTask
            {
                Id = "6.9.3.pc2",
                Title = "A view that holds a plain C# creature",
                Steps = """
                    1. Click Assets/Scripts/Game and make a MonoBehaviour Script called CreatureView with the file below. It uses lesson 6.9.2's Creature and parts from Assets/Scripts/Rules. Save, switch to Unity, and check the Console window has no red errors.
                    2. Make an empty game object called Marsh wyvern and add CreatureView. In the Inspector, set Max Health to 80 and Bite Damage to 9, and tick Flies and Has Venom. Save the scene.
                    3. Press Play, read the Console window, and look at the wyvern's Inspector while it plays. Stop.

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class CreatureView : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 10;
                        [SerializeField] private int _biteDamage;
                        [SerializeField] private bool _flies;
                        [SerializeField] private bool _hasVenom;

                        public Creature Creature { get; private set; }

                        void Start()
                        {
                            Creature creature = new Creature(name, new Health(_maxHealth));
                            if (_biteDamage > 0)
                            {
                                creature.Add(new Bite(_biteDamage));
                            }

                            if (_flies)
                            {
                                creature.Add(new Flying());
                            }

                            if (_hasVenom)
                            {
                                creature.Add(new Venomous());
                            }

                            Creature = creature;
                            Debug.Log(creature.Describe());
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window logs `Marsh wyvern: 80/80 health, bites for 9, flies, venomous` along with the bestiary's two lines. The wyvern's Inspector shows only Transform and Creature View, with its four fields: the creature and its parts are plain C#, so they aren't components and don't appear.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Creature' could not be found`, **CS0246**: Creature.cs isn't in Assets/Scripts/Rules, from lesson 6.9.2's task, or Emberfall.Game doesn't reference Emberfall.Rules.
                    - The wyvern logs `80/80 health` and nothing else: Bite Damage is 0 and the boxes aren't ticked. Set them in Edit mode and save.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.3.d1",
                Prompt = """
                    The roll call logs the wolf, then a NullReferenceException, and never reaches the bat: the wooden door has no BiteComponent. Fix BiteCall so it logs:

                    ```text
                    Grey wolf bites for 6.
                    Wooden door doesn't bite.
                    Ember bat bites for 4.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    wolf.AddComponent<BiteComponent>().Damage = 6;
                    GameObject door = new GameObject("Wooden door");
                    GameObject bat = new GameObject("Ember bat");
                    bat.AddComponent<BiteComponent>().Damage = 4;
                    new GameObject("Bite Call").AddComponent<BiteCall>().Creatures = [wolf, door, bat];
                    Application.Run();

                    public class BiteComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class BiteCall : MonoBehaviour
                    {
                        public GameObject[] Creatures = [];

                        void Start()
                        {
                            foreach (GameObject creature in Creatures)
                            {
                                BiteComponent bite = creature.GetComponent<BiteComponent>()!;
                                Debug.Log($"{creature.name} bites for {bite.Damage}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf bites for 6.
                    Wooden door doesn't bite.
                    Ember bat bites for 4.
                    """,
                Hint = "The `!` promised the compiler there would always be a bite, and the door broke the promise. TryGetComponent asks first.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey wolf");
                    wolf.AddComponent<BiteComponent>().Damage = 6;
                    GameObject door = new GameObject("Wooden door");
                    GameObject bat = new GameObject("Ember bat");
                    bat.AddComponent<BiteComponent>().Damage = 4;
                    new GameObject("Bite Call").AddComponent<BiteCall>().Creatures = [wolf, door, bat];
                    Application.Run();

                    public class BiteComponent : MonoBehaviour
                    {
                        public int Damage = 1;
                    }

                    public class BiteCall : MonoBehaviour
                    {
                        public GameObject[] Creatures = [];

                        void Start()
                        {
                            foreach (GameObject creature in Creatures)
                            {
                                if (creature.TryGetComponent(out BiteComponent bite))
                                {
                                    Debug.Log($"{creature.name} bites for {bite.Damage}.");
                                }
                                else
                                {
                                    Debug.Log($"{creature.name} doesn't bite.");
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
                "Which plain C# call matches `wolf.GetComponent<BiteComponent>()` most closely?",
                null,
                ["wolf.Get<Bite>(), though Get throws where GetComponent gives null", "wolf.Add(new Bite(6))", "new Bite(6)", "wolf.Remove<Bite>()"],
                0,
                "Both find a part of a kind on its holder. GetComponent gives null when there's none; this unit's Get throws, so ask Has first."),
            new QuizQuestion(
                "A creature's bite damage is a rule of the fight. Where should it live in Emberfall?",
                null,
                ["In a plain C# part, tested in Edit mode", "In a MonoBehaviour component, tested in Play mode", "In a canvas's text", "In the scene file only"],
                0,
                "Rules go in plain C#, where NUnit can test them without a scene or frames. A thin script can hold the creature and show it."),
            new QuizQuestion(
                "Which of these should be a Unity component?",
                null,
                ["The button that ends the hero's turn", "A creature's Venomous part", "The burning rule that runs each turn", "The list of a creature's parts"],
                0,
                "A button is on screen and needs Unity's UI and clicks. The others are rules, and belong in plain C#."),
            new QuizQuestion(
                "Straight after `Destroy(fire);`, in the same frame, what does `wolf.GetComponent<BurningComponent>() != null` give?",
                null,
                ["true: Destroy takes it off at the end of the frame", "false: Destroy takes it off at once", "It throws, because the component is destroyed", "It doesn't compile"],
                0,
                "Unity delays destroying until the frame's end. A plain C# Remove takes the part out at once."),
            new QuizQuestion(
                "Why does CreatureView build its creature from simple fields, such as MaxHealth and Flies?",
                null,
                ["The Inspector shows serialized fields, not a plain C# creature held by a script", "Plain C# objects can't be made inside a MonoBehaviour", "Creature can only be made in Awake", "So the creature appears in the Hierarchy"],
                0,
                "A designer fills in the fields in the Inspector, and the view turns them into the creature the rules use."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.3.c1", "How is a Unity game object like a creature built from parts?", "Both are a holder with a name and parts: components on a game object, parts in a creature. AddComponent, GetComponent and Destroy match Add, Get and Remove."),
            new RecapCard("6.9.3.c2", "When should something be a Unity component?", "When it lives in a scene and needs Unity: on screen, Update, coroutines, keys, or set up in the Inspector, prefabs and scenes."),
            new RecapCard("6.9.3.c3", "When should something be a plain C# part?", "When it's a rule: tested in Edit mode, made from content rows or saves, numerous, or turn-based."),
            new RecapCard("6.9.3.c4", "What does a view such as CreatureView do?", "It's a thin script with Inspector fields that builds a plain C# creature, keeps it for other scripts, and shows it. The rules stay in the creature."),
        ],
    };

    private static LessonContent SystemsThatProcessComponents() => new()
    {
        LessonId = "6.9.4",
        Concept = """
            Lesson 6.9.2's parts hold numbers and nothing more. A Burning part knows its damage and how many turns it has left, but nothing makes it burn. Something has to, every turn, for every creature that's on fire.

            That something is a **component system**: code that runs over every component of one kind each turn or frame, such as a burning system that hurts everything with a Burning component. In this unit the components are plain C# parts, and the systems run once a turn.

            **Why you'd want it.** The burning rule lives in one place, BurningSystem, instead of being spread over every creature. A turn becomes a list of systems in a fixed order, which you can read from top to bottom. A new status effect, such as poison, is a new part and a new system, and nothing else changes. And a system is plain C#, so a test can hand it two creatures and check what happened.

            Think of a village's lamplighter. Every evening she walks the streets and lights every lamp. The lamps don't light themselves: one person with one job visits each in turn, and passes by the houses that have none. A component system is the lamplighter for one kind of part.

            **A burning system, three turns:**

            ```
            using Emberfall.Rules;

            List<Creature> cave =
            [
                new Creature("Grey wolf", new Health(60), new Burning(5, 2)),
                new Creature("Ember bat", new Health(25)),
                new Creature("Cave bear", new Health(110), new Burning(5, 3)),
            ];
            BurningSystem burning = new BurningSystem();

            for (int turn = 1; turn <= 3; turn++)
            {
                Console.WriteLine($"Turn {turn}:");
                List<string> log = new List<string>();
                burning.Run(cave, log);
                foreach (string line in log)
                {
                    Console.WriteLine($"  {line}");
                }
            }

            namespace Emberfall.Rules
            {
                public interface IPart
                {
                    string Describe();
                }

                public class Creature
                {
                    private readonly List<IPart> _parts = new List<IPart>();

                    public Creature(string name, params IPart[] parts)
                    {
                        Name = name;
                        _parts.AddRange(parts);
                    }

                    public string Name { get; }

                    public void Add(IPart part) => _parts.Add(part);

                    public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                    public T Get<T>() where T : IPart
                    {
                        foreach (IPart part in _parts)
                        {
                            if (part is T found)
                            {
                                return found;
                            }
                        }

                        throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                    }

                    public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                    public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                }

                public class Health : IPart
                {
                    public Health(int max)
                    {
                        Max = max;
                        Current = max;
                    }

                    public int Max { get; }

                    public int Current { get; private set; }

                    public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                    public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                    public string Describe() => $"{Current}/{Max} health";
                }

                public class Burning : IPart
                {
                    public Burning(int damage, int turns)
                    {
                        Damage = damage;
                        TurnsLeft = turns;
                    }

                    public int Damage { get; }

                    public int TurnsLeft { get; private set; }

                    public void PassTurn() => TurnsLeft--;

                    public string Describe() => $"burning ({Damage} a turn)";
                }

                public interface ITurnSystem
                {
                    void Run(List<Creature> creatures, List<string> log);
                }

                public class BurningSystem : ITurnSystem
                {
                    public void Run(List<Creature> creatures, List<string> log)
                    {
                        foreach (Creature creature in creatures)
                        {
                            if (!creature.Has<Burning>() || !creature.Has<Health>())
                            {
                                continue;
                            }

                            Burning burning = creature.Get<Burning>();
                            Health health = creature.Get<Health>();
                            health.TakeDamage(burning.Damage);
                            burning.PassTurn();
                            log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                            if (burning.TurnsLeft == 0)
                            {
                                creature.Remove<Burning>();
                                log.Add($"{creature.Name} stops burning.");
                            }
                        }
                    }
                }
            }
            ```

            ```text
            Turn 1:
              Grey wolf burns for 5: 55/60.
              Cave bear burns for 5: 105/110.
            Turn 2:
              Grey wolf burns for 5: 50/60.
              Grey wolf stops burning.
              Cave bear burns for 5: 100/110.
            Turn 3:
              Cave bear burns for 5: 95/110.
              Cave bear stops burning.
            ```

            **Piece by piece:**

            - Burning now has `PassTurn()`, which counts one turn off, with a private set on TurnsLeft so only the part itself can change it.
            - ITurnSystem is what every system promises: a Run that takes the creatures and a log to add lines to. Systems give back lines and never print, like every rule since unit 5.10.
            - BurningSystem's Run visits every creature and skips any that hasn't both parts it needs, a Burning and a Health. The bat isn't on fire, so the system passes it by.
            - For each burning creature it does the whole rule: take the damage, count a turn off, say so, and take the Burning part out when its turns are spent.
            - The loop at the top is the game's turns. Each turn, the system runs once over the whole cave.

            **Several systems, one turn.** A turn usually runs several systems, always in the same order. A RegenerationSystem heals creatures with a Regeneration part, unless they're burning: fire stops a troll's healing. A FallenSystem takes creatures at 0 health out of the list. TurnSystems keeps them in order and runs them all:

            ```
            TurnSystems turn = new TurnSystems(new BurningSystem(), new RegenerationSystem(), new FallenSystem());
            List<string> log = turn.RunTurn(cave);
            ```

            Order matters. With burning first, a troll whose flames go out this turn regenerates straight away. With regeneration first, it waits until the next turn.

            **The rules:**

            1. Parts hold numbers. Systems hold rules.
            2. A system visits every creature and works only on those with every part it needs.
            3. Each system does one job, such as burning, regenerating or clearing the fallen.
            4. Run the systems in a fixed order every turn, and decide that order on purpose.
            5. Systems add lines to a log and never print.
            6. Never add to or remove from a list while a foreach is walking it. Remove afterwards, with RemoveAll.

            **Common mistakes:**

            - Removing a fallen creature inside the foreach: the next step of the loop throws an InvalidOperationException, because the list changed while foreach was walking it (lesson 3.1.7).
            - Forgetting a part the system needs. A burning wooden barricade with no Health makes `Get<Health>()` throw. Check for every part with Has.
            - Putting the turn's work back in the parts, with a method on each that you must remember to call, in the right order, for every creature.
            """,
        UnderTheHood = """
            **Who knows the order.** If each part had its own `OnTurn`, like Update on a component, the order of a turn would depend on which creature was first in the list and which part was added first. With systems, the order is one line of code: burning, then regeneration, then the fallen. Rules that need two parts, such as "fire stops regeneration", have an obvious home: the system for the part that changes.

            **What a system costs.** BurningSystem visits every creature, burning or not. For the dozen creatures in an Emberfall fight that's nothing. A game with ten thousand things updating sixty times a second would want each system to visit only the creatures that have its parts, kept together. That's what Unity's ECS does, and lesson 6.9.5 looks at when it's worth it.

            **Testing a system.** A system needs no scene and no frames: make a couple of creatures, run the system once, and assert on their parts. Each test sets up just the parts that matter, which is why systems check with Has rather than assuming a creature is complete.
            """,
        Examples =
        [
            new WorkedExample(
                "One wolf on fire",
                """
                using Emberfall.Rules;

                List<Creature> cave = [new Creature("Grey wolf", new Health(60), new Burning(5, 2))];
                BurningSystem burning = new BurningSystem();

                for (int turn = 1; turn <= 3; turn++)
                {
                    List<string> log = new List<string>();
                    burning.Run(cave, log);
                    string news = log.Count == 0 ? "nothing burns." : string.Join(" ", log);
                    Console.WriteLine($"Turn {turn}: {news}");
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Turn 1: Grey wolf burns for 5: 55/60.
                Turn 2: Grey wolf burns for 5: 50/60. Grey wolf stops burning.
                Turn 3: nothing burns.
                ```

                The wolf's Burning part starts with 2 turns. Each Run takes its damage and calls PassTurn, and on the second turn TurnsLeft reaches 0, so the system removes the part and says so. On the third turn the wolf has no Burning, so the system passes it by and the log stays empty.

                **Try this:** make it `new Burning(5, 4)` and run 5 turns. The wolf burns down to 40/60, and the flames go out on turn 4.
                """),
            new WorkedExample(
                "Two systems in order",
                """
                using Emberfall.Rules;

                Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 2));
                troll.Get<Health>().TakeDamage(20);
                List<Creature> cave = [troll];
                TurnSystems systems = new TurnSystems(new BurningSystem(), new RegenerationSystem());

                for (int turn = 1; turn <= 3; turn++)
                {
                    Console.WriteLine($"Turn {turn}:");
                    foreach (string line in systems.RunTurn(cave))
                    {
                        Console.WriteLine($"  {line}");
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Turn 1:
                  Cave troll burns for 5: 65/90.
                Turn 2:
                  Cave troll burns for 5: 60/90.
                  Cave troll stops burning.
                  Cave troll regenerates 6: 66/90.
                Turn 3:
                  Cave troll regenerates 6: 72/90.
                ```

                On turn 1 the troll burns, and RegenerationSystem skips it because it has a Burning part. On turn 2 the burning system runs first, the flames go out, and by the time regeneration runs, the troll isn't burning, so it heals that same turn. RunTurn hands one log to every system in order and gives it back.

                **Try this:** swap the two systems in TurnSystems. On turn 2 the troll no longer regenerates, because regeneration ran while it was still burning. Its healing starts on turn 3 instead.
                """),
            new WorkedExample(
                "Systems, tested",
                """
                using Emberfall.Rules;
                using NUnit.Framework;

                public class TurnSystemTests
                {
                    [Test]
                    public void Burning_hurts_every_burning_creature()
                    {
                        Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(5, 3));
                        Creature bat = new Creature("Ember bat", new Health(25), new Burning(4, 3));

                        new BurningSystem().Run([wolf, bat], []);

                        Assert.That(wolf.Get<Health>().Current, Is.EqualTo(55));
                        Assert.That(bat.Get<Health>().Current, Is.EqualTo(21));
                    }

                    [Test]
                    public void The_flames_go_out_when_their_turns_are_spent()
                    {
                        Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(5, 1));

                        new BurningSystem().Run([wolf], []);

                        Assert.That(wolf.Has<Burning>(), Is.False);
                    }

                    [Test]
                    public void Fire_stops_regeneration()
                    {
                        Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 3));
                        troll.Get<Health>().TakeDamage(20);

                        new RegenerationSystem().Run([troll], []);

                        Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }
                }
                """,
                """
                The Test button's report:

                ```text
                Passed: TurnSystemTests.Burning_hurts_every_burning_creature
                Passed: TurnSystemTests.The_flames_go_out_when_their_turns_are_spent
                Passed: TurnSystemTests.Fire_stops_regeneration
                ```

                Each test makes only the creatures and parts it needs, runs one system once, and checks the parts afterwards. The lists are collection expressions, `[wolf, bat]` for the creatures and `[]` for an empty log, because Run takes a `List<Creature>` and a `List<string>`. No scene and no frames: these are Edit mode tests, as in unit 5.11.

                **Try this:** change the first test to expect 50 for the wolf. The report says `Failed: TurnSystemTests.Burning_hurts_every_burning_creature`, and its message shows `Expected: 50` and `But was:  55`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 1));
                troll.Get<Health>().TakeDamage(10);
                new TurnSystems(new BurningSystem(), new RegenerationSystem()).RunTurn([troll]);
                Console.WriteLine(troll.Get<Health>().Current);

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }
                }
                """,
                "The troll's flames have one turn left. What does this print?",
                ["81", "75", "86", "80"],
                0,
                "The troll starts at 80. Burning runs first: 75, and its last turn is spent, so the part comes off. Then regeneration finds a troll that isn't burning and heals 6: 81. With the systems the other way round, it would end the turn at 75."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                List<Creature> cave =
                [
                    new Creature("Ember bat", new Health(25)),
                    new Creature("Grey wolf", new Health(60)),
                ];
                cave[0].Get<Health>().TakeDamage(25);

                foreach (Creature creature in cave)
                {
                    if (creature.Get<Health>().Current == 0)
                    {
                        cave.Remove(creature);
                        Console.WriteLine($"{creature.Name} falls.");
                    }
                }

                Console.WriteLine($"{cave.Count} left.");

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }
                }
                """,
                "What happens?",
                ["It prints Ember bat falls., then stops with an InvalidOperationException", "It prints Ember bat falls. and 1 left.", "It prints 1 left. only", "It doesn't compile"],
                0,
                "Removing the bat changes the list while foreach is walking it, so the loop's next step throws: Collection was modified. Note who's fallen in the loop, and remove them afterwards, as FallenSystem does with RemoveAll."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The bat catches fire too",
                Prompt = """
                    Set the ember bat alight as well, with a Burning part of 4 for 1 turn, given in its constructor after its Health. The burning system needs no change:

                    ```text
                    Turn 1:
                      Grey wolf burns for 5: 55/60.
                      Ember bat burns for 4: 21/25.
                      Ember bat stops burning.
                      Cave bear burns for 5: 105/110.
                    Turn 2:
                      Grey wolf burns for 5: 50/60.
                      Grey wolf stops burning.
                      Cave bear burns for 5: 100/110.
                    Turn 3:
                      Cave bear burns for 5: 95/110.
                      Cave bear stops burning.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<Creature> cave =
                    [
                        new Creature("Grey wolf", new Health(60), new Burning(5, 2)),
                        new Creature("Ember bat", new Health(25)),
                        new Creature("Cave bear", new Health(110), new Burning(5, 3)),
                    ];
                    BurningSystem burning = new BurningSystem();

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        List<string> log = new List<string>();
                        burning.Run(cave, log);
                        foreach (string line in log)
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Turn 1:
                      Grey wolf burns for 5: 55/60.
                      Ember bat burns for 4: 21/25.
                      Ember bat stops burning.
                      Cave bear burns for 5: 105/110.
                    Turn 2:
                      Grey wolf burns for 5: 50/60.
                      Grey wolf stops burning.
                      Cave bear burns for 5: 100/110.
                    Turn 3:
                      Cave bear burns for 5: 95/110.
                      Cave bear stops burning.
                    """,
                MustContain = ["new Creature(\"Ember bat\", new Health(25), new Burning(4, 1))"],
                MustNotContain = ["Console.WriteLine(\"  Ember"],
                Hint = "Give the bat a third argument: `new Burning(4, 1)`. The system finds it because it visits every creature.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> cave =
                    [
                        new Creature("Grey wolf", new Health(60), new Burning(5, 2)),
                        new Creature("Ember bat", new Health(25), new Burning(4, 1)),
                        new Creature("Cave bear", new Health(110), new Burning(5, 3)),
                    ];
                    BurningSystem burning = new BurningSystem();

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        List<string> log = new List<string>();
                        burning.Run(cave, log);
                        foreach (string line in log)
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A regeneration system",
                Prompt = """
                    Using lesson 6.9.2's `IPart`, `Creature` and `Health` in namespace Emberfall.Rules, write a part `Regeneration` (its `PerTurn`, described as `regenerates 6 a turn`) and a class `RegenerationSystem` with `public void Run(List<Creature> creatures, List<string> log)`. Every creature with both a Regeneration and a Health that isn't at full health heals its PerTurn, never above its maximum, and the log says how much it really healed. A cave troll of 90 health has taken 10. Run three turns, printing `nothing happens.` for a turn with an empty log:

                    ```text
                    Turn 1: Cave troll regenerates 6: 86/90.
                    Turn 2: Cave troll regenerates 4: 90/90.
                    Turn 3: nothing happens.
                    ```
                    """,
                ExpectedOutput = """
                    Turn 1: Cave troll regenerates 6: 86/90.
                    Turn 2: Cave troll regenerates 4: 90/90.
                    Turn 3: nothing happens.
                    """,
                MustContain = ["public class RegenerationSystem", "public void Run(List<Creature> creatures, List<string> log)", ".Heal(", "namespace Emberfall.Rules"],
                MustNotContain = ["86/90", "regenerates 4"],
                Hint = "Keep Current in `before`, call Heal, and the amount healed is `health.Current - before`. Health's Heal already stops at Max. Skip a creature when `health.Current == health.Max`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6));
                    troll.Get<Health>().TakeDamage(10);
                    List<Creature> cave = [troll];
                    RegenerationSystem regeneration = new RegenerationSystem();

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        List<string> log = new List<string>();
                        regeneration.Run(cave, log);
                        string news = log.Count == 0 ? "nothing happens." : string.Join(" ", log);
                        Console.WriteLine($"Turn {turn}: {news}");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class RegenerationSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Poison: a new part and a new system",
                Prompt = """
                    A new status effect is a new part and a new system. Using lesson 6.9.2's `IPart`, `Creature` and `Health`, write a part `Poisoned` with a `Damage`, described as `poisoned (3 a turn)`, and a `PoisonSystem` whose Run hurts every creature that has both a Poisoned and a Health by the poison's damage, adding a line to the log. Ayla (90 health) is poisoned for 3 a turn; the grey wolf beside her (60 health) isn't. Run two turns and print each line:

                    ```text
                    Ayla takes 3 from poison: 87/90.
                    Ayla takes 3 from poison: 84/90.
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes 3 from poison: 87/90.
                    Ayla takes 3 from poison: 84/90.
                    """,
                MustContain = ["public class Poisoned : IPart", "public class PoisonSystem", ".Has<Poisoned>()", "namespace Emberfall.Rules"],
                MustNotContain = ["87/90", "Console.WriteLine(\"Ayla"],
                Hint = "PoisonSystem is BurningSystem without the countdown: check both parts with Has, Get them, TakeDamage, and add the line.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> camp =
                    [
                        new Creature("Ayla", new Health(90), new Poisoned(3)),
                        new Creature("Grey wolf", new Health(60)),
                    ];
                    PoisonSystem poison = new PoisonSystem();

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        List<string> log = new List<string>();
                        poison.Run(camp, log);
                        foreach (string line in log)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Poisoned : IPart
                        {
                            public Poisoned(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"poisoned ({Damage} a turn)";
                        }

                        public class PoisonSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Poisoned>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Poisoned>().Damage;
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} takes {damage} from poison: {health.Current}/{health.Max}.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "One list of systems",
                Prompt = """
                    This program calls each system by name. Add the interface `ITurnSystem`, with `void Run(List<Creature> creatures, List<string> log);`, make both systems implement it, and run them each turn from a `List<ITurnSystem>` with a foreach, burning first. The output stays the same:

                    ```text
                    Turn 1:
                      Cave troll burns for 5: 65/90.
                    Turn 2:
                      Cave troll burns for 5: 60/90.
                      Cave troll stops burning.
                      Cave troll regenerates 6: 66/90.
                    Turn 3:
                      Cave troll regenerates 6: 72/90.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 2));
                    troll.Get<Health>().TakeDamage(20);
                    List<Creature> cave = [troll];
                    BurningSystem burning = new BurningSystem();
                    RegenerationSystem regeneration = new RegenerationSystem();

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        List<string> log = new List<string>();
                        burning.Run(cave, log);
                        regeneration.Run(cave, log);
                        foreach (string line in log)
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class BurningSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Turn 1:
                      Cave troll burns for 5: 65/90.
                    Turn 2:
                      Cave troll burns for 5: 60/90.
                      Cave troll stops burning.
                      Cave troll regenerates 6: 66/90.
                    Turn 3:
                      Cave troll regenerates 6: 72/90.
                    """,
                MustContain = ["public interface ITurnSystem", "public class BurningSystem : ITurnSystem", "public class RegenerationSystem : ITurnSystem", "List<ITurnSystem>", "foreach (ITurnSystem"],
                MustNotContain = ["burning.Run(", "regeneration.Run("],
                Hint = "`List<ITurnSystem> systems = [new BurningSystem(), new RegenerationSystem()];` before the loop, and inside it `foreach (ITurnSystem system in systems) { system.Run(cave, log); }`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 2));
                    troll.Get<Health>().TakeDamage(20);
                    List<Creature> cave = [troll];
                    List<ITurnSystem> systems = [new BurningSystem(), new RegenerationSystem()];

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        List<string> log = new List<string>();
                        foreach (ITurnSystem system in systems)
                        {
                            system.Run(cave, log);
                        }

                        foreach (string line in log)
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Clearing the fallen",
                Prompt = """
                    Using this lesson's `IPart`, `Creature`, `Health` and `ITurnSystem`, write a `FallenSystem` that implements ITurnSystem. Its Run adds `<name> falls.` to the log for every creature with a Health at 0, then, after the loop, takes them all out of the list with RemoveAll. In the cave, the grey wolf is unhurt, the ember bat has taken 25 and the cave bear 110. Run it once, print the log, then who's left:

                    ```text
                    Ember bat falls.
                    Cave bear falls.
                    Left: Grey wolf
                    ```
                    """,
                ExpectedOutput = """
                    Ember bat falls.
                    Cave bear falls.
                    Left: Grey wolf
                    """,
                MustContain = ["public class FallenSystem : ITurnSystem", ".RemoveAll(", "namespace Emberfall.Rules"],
                MustNotContain = ["creatures.Remove(", "Console.WriteLine(\"Ember"],
                Hint = "A small private static method, `IsFallen(Creature creature)`, can serve both the loop and RemoveAll: `creatures.RemoveAll(IsFallen);`.",
                Solution = """
                    using Emberfall.Rules;

                    Creature wolf = new Creature("Grey wolf", new Health(60));
                    Creature bat = new Creature("Ember bat", new Health(25));
                    Creature bear = new Creature("Cave bear", new Health(110));
                    bat.Get<Health>().TakeDamage(25);
                    bear.Get<Health>().TakeDamage(110);
                    List<Creature> cave = [wolf, bat, bear];

                    List<string> log = new List<string>();
                    new FallenSystem().Run(cave, log);
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Left: {string.Join(", ", cave.Select(creature => creature.Name))}");

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The order, tested",
                Prompt = """
                    Pin the order of a turn down with tests. Using this lesson's rules (IPart, Creature, Health, Burning with PassTurn, Regeneration, ITurnSystem, BurningSystem, RegenerationSystem and TurnSystems), write a test class `TurnOrderTests` with two NUnit tests and a private static method `Troll()` that makes a cave troll of 90 health that has taken 10, regenerates 6 and has 1 turn of burning left at 5. Each test runs one turn on a fresh troll:

                    - `Burning_first_lets_regeneration_start_the_same_turn`: burning, then regeneration; the troll ends on 81.
                    - `Regeneration_first_waits_until_next_turn`: regeneration, then burning; the troll ends on 75.

                    The Test button's report:

                    ```text
                    Passed: TurnOrderTests.Burning_first_lets_regeneration_start_the_same_turn
                    Passed: TurnOrderTests.Regeneration_first_waits_until_next_turn
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TurnOrderTests.Burning_first_lets_regeneration_start_the_same_turn
                    Passed: TurnOrderTests.Regeneration_first_waits_until_next_turn
                    """,
                MustContain = ["using NUnit.Framework;", "[Test]", "new TurnSystems(new BurningSystem(), new RegenerationSystem())", "new TurnSystems(new RegenerationSystem(), new BurningSystem())", "Is.EqualTo(81)", "Is.EqualTo(75)"],
                Hint = "Troll() makes the creature, calls `TakeDamage(10)` on its Health, and gives it back. Each test calls `RunTurn([troll])` on its own TurnSystems, then asserts on `troll.Get<Health>().Current`.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class TurnOrderTests
                    {
                        [Test]
                        public void Burning_first_lets_regeneration_start_the_same_turn()
                        {
                            Creature troll = Troll();

                            new TurnSystems(new BurningSystem(), new RegenerationSystem()).RunTurn([troll]);

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(81));
                        }

                        [Test]
                        public void Regeneration_first_waits_until_next_turn()
                        {
                            Creature troll = Troll();

                            new TurnSystems(new RegenerationSystem(), new BurningSystem()).RunTurn([troll]);

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(75));
                        }

                        private static Creature Troll()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 1));
                            troll.Get<Health>().TakeDamage(10);
                            return troll;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The burning system, from memory",
                Prompt = """
                    Without looking back, write the burning system and what it needs, in namespace Emberfall.Rules: `IPart`, `Creature` and `Health` as lesson 6.9.2 has them; `Burning`, with its Damage, a TurnsLeft that only the part can change, and `PassTurn()`; the interface `ITurnSystem`; `BurningSystem`, which takes the damage, passes a turn and removes the part when its turns are spent; and `TurnSystems`, which runs its systems in order and gives back the log. The grey wolf (60 health) burns for 4 for 2 turns. Run two turns:

                    ```text
                    Turn 1:
                      Grey wolf burns for 4: 56/60.
                    Turn 2:
                      Grey wolf burns for 4: 52/60.
                      Grey wolf stops burning.
                    ```
                    """,
                ExpectedOutput = """
                    Turn 1:
                      Grey wolf burns for 4: 56/60.
                    Turn 2:
                      Grey wolf burns for 4: 52/60.
                      Grey wolf stops burning.
                    """,
                MustContain = ["public interface ITurnSystem", "public class TurnSystems", "public void PassTurn()", ".Remove<Burning>()", "namespace Emberfall.Rules"],
                MustNotContain = ["Console.WriteLine(\"  Grey", "56/60"],
                Hint = "TurnSystems keeps a `List<ITurnSystem>` filled from `params ITurnSystem[] systems`. RunTurn makes one log, runs every system with it, and gives it back.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> cave = [new Creature("Grey wolf", new Health(60), new Burning(4, 2))];
                    TurnSystems systems = new TurnSystems(new BurningSystem());

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        foreach (string line in systems.RunTurn(cave))
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three turns in the burning cave",
                Prompt = """
                    Put it all together. Using this lesson's rules, with BurningSystem, RegenerationSystem and FallenSystem run in that order by one TurnSystems, play three turns in a cave of three creatures, in this order:

                    - a cave troll, 90 health but down 30, regenerating 6 a turn and burning for 6 for 2 turns;
                    - an ember bat, 25 health but down 15, burning for 6 for 3 turns;
                    - a moss golem, 80 health but down 10, regenerating 5 a turn.

                    After each turn's lines, print who's left:

                    ```text
                    Turn 1:
                      Cave troll burns for 6: 54/90.
                      Ember bat burns for 6: 4/25.
                      Moss golem regenerates 5: 75/80.
                      Left: Cave troll, Ember bat, Moss golem
                    Turn 2:
                      Cave troll burns for 6: 48/90.
                      Cave troll stops burning.
                      Ember bat burns for 6: 0/25.
                      Cave troll regenerates 6: 54/90.
                      Moss golem regenerates 5: 80/80.
                      Ember bat falls.
                      Left: Cave troll, Moss golem
                    Turn 3:
                      Cave troll regenerates 6: 60/90.
                      Left: Cave troll, Moss golem
                    ```
                    """,
                ExpectedOutput = """
                    Turn 1:
                      Cave troll burns for 6: 54/90.
                      Ember bat burns for 6: 4/25.
                      Moss golem regenerates 5: 75/80.
                      Left: Cave troll, Ember bat, Moss golem
                    Turn 2:
                      Cave troll burns for 6: 48/90.
                      Cave troll stops burning.
                      Ember bat burns for 6: 0/25.
                      Cave troll regenerates 6: 54/90.
                      Moss golem regenerates 5: 80/80.
                      Ember bat falls.
                      Left: Cave troll, Moss golem
                    Turn 3:
                      Cave troll regenerates 6: 60/90.
                      Left: Cave troll, Moss golem
                    """,
                MustContain = ["new TurnSystems(new BurningSystem(), new RegenerationSystem(), new FallenSystem())", ".RunTurn(", "namespace Emberfall.Rules"],
                MustNotContain = ["54/90", "Console.WriteLine(\"  Cave"],
                Hint = "A small method that makes a creature and calls TakeDamage on its Health keeps the set-up short. Print `Left:` with `string.Join(\", \", cave.Select(creature => creature.Name))` after each turn's lines.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> cave =
                    [
                        Hurt(new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 2)), 30),
                        Hurt(new Creature("Ember bat", new Health(25), new Burning(6, 3)), 15),
                        Hurt(new Creature("Moss golem", new Health(80), new Regeneration(5)), 10),
                    ];
                    TurnSystems systems = new TurnSystems(new BurningSystem(), new RegenerationSystem(), new FallenSystem());

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        foreach (string line in systems.RunTurn(cave))
                        {
                            Console.WriteLine($"  {line}");
                        }

                        Console.WriteLine($"  Left: {string.Join(", ", cave.Select(creature => creature.Name))}");
                    }

                    Creature Hurt(Creature creature, int damage)
                    {
                        creature.Get<Health>().TakeDamage(damage);
                        return creature;
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.9.4.pc1",
                Title = "Systems in the rules, with tests",
                Steps = """
                    1. Open Practice. Replace everything in Assets/Scripts/Rules/CreatureParts.cs with the first file below: Burning gains PassTurn, and there's a Regeneration part.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called TurnSystems, and replace everything in it with the second file: ITurnSystem, the three systems and TurnSystems.
                    3. Click Assets/Scripts/Tests, make a C# Test Script called TurnSystemsTests, and replace everything in it with the third file: the lesson's tests, as Unity has them, and one for the fallen. Save all three, switch to Unity, and check the Console window has no red errors.
                    4. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Venomous : IPart
                        {
                            public string Describe() => "venomous";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class TurnSystemsTests
                    {
                        [Test]
                        public void Burning_hurts_every_burning_creature()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(5, 3));
                            Creature bat = new Creature("Ember bat", new Health(25), new Burning(4, 3));

                            new BurningSystem().Run(new List<Creature> { wolf, bat }, new List<string>());

                            Assert.That(wolf.Get<Health>().Current, Is.EqualTo(55));
                            Assert.That(bat.Get<Health>().Current, Is.EqualTo(21));
                        }

                        [Test]
                        public void The_flames_go_out_when_their_turns_are_spent()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(5, 1));

                            new BurningSystem().Run(new List<Creature> { wolf }, new List<string>());

                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Fire_stops_regeneration()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(5, 3));
                            troll.Get<Health>().TakeDamage(20);

                            new RegenerationSystem().Run(new List<Creature> { troll }, new List<string>());

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                        }

                        [Test]
                        public void The_fallen_are_taken_out()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));
                            Creature bat = new Creature("Ember bat", new Health(25));
                            bat.Get<Health>().TakeDamage(25);
                            List<Creature> cave = new List<Creature> { wolf, bat };

                            new FallenSystem().Run(cave, new List<string>());

                            Assert.That(cave.Count, Is.EqualTo(1));
                            Assert.That(cave[0].Name, Is.EqualTo("Grey wolf"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window has no red errors, and lesson 6.9.2's CreatureTests still pass. TurnSystemsTests has four green ticks: Burning_hurts_every_burning_creature, The_flames_go_out_when_their_turns_are_spent, Fire_stops_regeneration and The_fallen_are_taken_out.
                    """,
                Troubleshooting = """
                    - `'Burning' does not contain a definition for 'PassTurn'`, **CS1061**: CreatureParts.cs still has lesson 6.9.2's Burning. Replace the whole file.
                    - `The type or namespace name 'List<>' could not be found`, **CS0246**, in TurnSystems.cs or the tests: the file is missing `using System.Collections.Generic;`.
                    - A test fails with `Expected: 55` and `But was:  60`: BurningSystem's check is the wrong way round, skipping the creatures it should burn. Compare it with the second file.
                    """,
            },
            new PcTask
            {
                Id = "6.9.4.pc2",
                Title = "Turns at the press of a key",
                Steps = """
                    1. In Practice's Components scene, click Assets/Scripts/Game and make a MonoBehaviour Script called CaveTurns with the code below. It's thin: it holds the cave and the systems, and runs a turn when you press Space. Save, switch to Unity, and check the Console window has no red errors.
                    2. Make an empty game object called Cave and add CaveTurns. Clear the tick boxes beside the names of Bestiary and Marsh wyvern, at the top of their Inspectors, so only the cave logs. Save the scene.
                    3. Press Play. Click inside the Game view so it has the keyboard, then press Space three times, reading the Console window after each. Stop.

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;
                    using UnityEngine.InputSystem;

                    public class CaveTurns : MonoBehaviour
                    {
                        private readonly List<Creature> _cave = new List<Creature>();
                        private readonly TurnSystems _systems = new TurnSystems(new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                        private int _turn;

                        void Start()
                        {
                            _cave.Add(Hurt(new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 2)), 30));
                            _cave.Add(Hurt(new Creature("Ember bat", new Health(25), new Burning(6, 3)), 15));
                            _cave.Add(Hurt(new Creature("Moss golem", new Health(80), new Regeneration(5)), 10));
                            Debug.Log("Press Space to end the turn.");
                        }

                        void Update()
                        {
                            Keyboard keyboard = Keyboard.current;
                            if (keyboard == null || !keyboard.spaceKey.wasPressedThisFrame)
                            {
                                return;
                            }

                            _turn++;
                            foreach (string line in _systems.RunTurn(_cave))
                            {
                                Debug.Log($"Turn {_turn}: {line}");
                            }
                        }

                        private static Creature Hurt(Creature creature, int damage)
                        {
                            creature.Get<Health>().TakeDamage(damage);
                            return creature;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Play logs `Press Space to end the turn.`. The first Space logs `Turn 1: Cave troll burns for 6: 54/90.`, `Turn 1: Ember bat burns for 6: 4/25.` and `Turn 1: Moss golem regenerates 5: 75/80.`. The second logs turn 2's six lines, ending with `Turn 2: Ember bat falls.`, and the third logs `Turn 3: Cave troll regenerates 6: 60/90.`: the same turns as exercise 8, now driven by Unity.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'`: Practice's Game assembly doesn't list Unity.InputSystem. Add it to Emberfall.Game's Assembly Definition References, as in lesson 6.1.1, and click Apply.
                    - Space does nothing: the Game view hasn't got the keyboard. Click inside it, then press Space.
                    - Every line comes twice: there are two Cave game objects, or CaveTurns is on Cave twice. Keep one.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.4.d1",
                Prompt = """
                    The fallen system says the ember bat falls, then the program stops with an InvalidOperationException: `Collection was modified; enumeration operation may not execute.` Fix FallenSystem so it prints:

                    ```text
                    Ember bat falls.
                    Left: Grey wolf
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Creature bat = new Creature("Ember bat", new Health(25));
                    bat.Get<Health>().TakeDamage(25);
                    List<Creature> cave = [bat, new Creature("Grey wolf", new Health(60))];

                    foreach (string line in new TurnSystems(new FallenSystem()).RunTurn(cave))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Left: {string.Join(", ", cave.Select(creature => creature.Name))}");

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (creature.Has<Health>() && creature.Get<Health>().Current == 0)
                                    {
                                        log.Add($"{creature.Name} falls.");
                                        creatures.Remove(creature);
                                    }
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ember bat falls.
                    Left: Grey wolf
                    """,
                Hint = "A foreach can't walk a list that's changing under it. Note the fallen inside the loop, and take them out after it, with RemoveAll.",
                Solution = """
                    using Emberfall.Rules;

                    Creature bat = new Creature("Ember bat", new Health(25));
                    bat.Get<Health>().TakeDamage(25);
                    List<Creature> cave = [bat, new Creature("Grey wolf", new Health(60))];

                    foreach (string line in new TurnSystems(new FallenSystem()).RunTurn(cave))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Left: {string.Join(", ", cave.Select(creature => creature.Name))}");

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.9.4.d2",
                Prompt = """
                    A wooden barricade catches fire beside the grey wolf. It has no health, only a Burning part, and the program stops with an InvalidOperationException: `Wooden barricade has no Health.` A system should only work on creatures with every part it needs. Fix BurningSystem so it prints:

                    ```text
                    Grey wolf burns for 5: 55/60.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    List<Creature> camp =
                    [
                        new Creature("Wooden barricade", new Burning(5, 3)),
                        new Creature("Grey wolf", new Health(60), new Burning(5, 3)),
                    ];

                    List<string> log = new List<string>();
                    new BurningSystem().Run(camp, log);
                    Console.WriteLine(string.Join("\n", log));

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf burns for 5: 55/60.
                    """,
                Hint = "The system checks for one of the two parts it uses. Skip any creature that lacks either.",
                Solution = """
                    using Emberfall.Rules;

                    List<Creature> camp =
                    [
                        new Creature("Wooden barricade", new Burning(5, 3)),
                        new Creature("Grey wolf", new Health(60), new Burning(5, 3)),
                    ];

                    List<string> log = new List<string>();
                    new BurningSystem().Run(camp, log);
                    Console.WriteLine(string.Join("\n", log));

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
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
                "What is a component system?",
                null,
                ["Code that runs over every component of one kind each turn or frame", "A component that holds other components", "Unity's list of every component in a scene", "A part with a method that runs each turn"],
                0,
                "A burning system, for example, visits every creature and works on each one with a Burning part."),
            new QuizQuestion(
                "In this unit, where does the rule \"a burning creature takes its damage each turn\" live?",
                null,
                ["In BurningSystem", "In the Burning part", "In Creature", "In the game's turn loop"],
                0,
                "Parts hold numbers, such as the damage and the turns left. The system holds the rule that uses them."),
            new QuizQuestion(
                "Why does BurningSystem check `Has<Health>()` as well as `Has<Burning>()`?",
                null,
                ["It uses both parts, and Get throws for a part that isn't there", "Has<Health> makes the creature burn faster", "Creatures with health can't burn", "To count how many creatures have health"],
                0,
                "A system works only on creatures with every part it needs, so a burning barricade with no health is passed by."),
            new QuizQuestion(
                "A cave troll's flames go out this turn. With burning run before regeneration, what happens?",
                null,
                ["It burns, the flames go out, then it regenerates in the same turn", "It regenerates, then burns", "It neither burns nor regenerates", "It burns, and regenerates from the next turn"],
                0,
                "Systems run in order. By the time regeneration runs, the troll has no Burning part, so fire no longer stops it."),
            new QuizQuestion(
                "Why does FallenSystem remove the fallen with RemoveAll after its loop?",
                null,
                ["Removing from a list inside a foreach over it throws an InvalidOperationException", "RemoveAll is the only way to remove from a list", "So the fallen are logged twice", "Because the creatures are still burning"],
                0,
                "The loop notes who has fallen; RemoveAll takes them out once the walk is over."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.4.c1", "What is a component system?", "Code that runs over every component of one kind each turn or frame, such as a burning system that hurts everything with a Burning component."),
            new RecapCard("6.9.4.c2", "Parts or systems: which hold the rules?", "Systems. Parts hold numbers; each system holds one rule and visits every creature with the parts it needs."),
            new RecapCard("6.9.4.c3", "Why run the systems in a fixed order?", "Order changes the result, such as whether a troll whose flames go out regenerates that turn, so decide it once, on purpose."),
            new RecapCard("6.9.4.c4", "How do you add a new status effect, such as poison?", "Write a Poisoned part and a PoisonSystem, and add the system to the turn. Nothing else changes."),
        ],
    };

    private static LessonContent WhenUnitysEcsIsWorthIt() => new()
    {
        LessonId = "6.9.5",
        Concept = """
            Lesson 6.9.4's systems visit every creature in a list, and for a dozen creatures that's nothing. Some games update tens of thousands of things every frame: every soldier in a strategy battle, every bird in a flock, every spark in a fire. For games like that, Unity has **ECS**: Entity Component System, building a game from plain data components and systems that process them in bulk. Unity's is called Entities.

            In ECS, an **entity** is just an ID that components are attached to, with no behaviour of its own: no class and no methods, not even a name unless a component holds one. Components are plain data. Systems hold every rule, and each runs over all the entities that have the components it needs. It's **data-oriented design**: a program organised around its data, kept together by kind, and the loops that work on it in bulk, rather than around objects that each look after themselves.

            Think of the post. A city's sorting office runs letters through machines street by street, because it handles hundreds of thousands a day. A village of a dozen houses doesn't build one: the postman walks round. ECS is the sorting office. Emberfall is the village.

            **What Unity's Entities gives you.** These are the facts from Unity's manual, in plain words:

            - Entities with the same **archetype**, the same combination of component types, are stored together in blocks of memory Unity calls chunks, each 16 KiB, with each component type in an array of its own. Adding or removing a component moves an entity to another archetype.
            - A component is a struct marked with the IComponentData interface, which has no methods, and Unity's advice is to keep it pure data:

            ```
            public struct Burning : IComponentData
            {
                public int Damage;
                public int TurnsLeft;
            }
            ```

            - Systems run on the main thread, once a frame by default, walking those arrays. With the Burst compiler, which turns them into fast machine code, and the C# Job System, which shares work across the processor's cores, that's how a game keeps up with huge numbers. Unity calls the three together DOTS, its data-oriented technology stack.
            - You still make scenes with game objects: they go in subscenes, and a step called baking turns them into entities.
            - It's optional, and works alongside game objects. It began as a package called Entities, and newer versions of Unity ship it with the Editor.

            **Why Emberfall doesn't need it.** A fight has a dozen creatures, not ten thousand, and they change once a turn, when the player acts, not sixty times a second. A turn's systems in plain C# finish in a tiny fraction of a millisecond, so there's nothing to speed up. ECS would cost a different way of writing everything, more to learn and to debug, and Emberfall's screens are Unity UI, which is game objects anyway. The rules must stay plain C#, tested on your phone and in Edit mode.

            **What Emberfall keeps is the idea.** Components hold data, systems hold rules, and a turn runs the systems in order: you've done that since lesson 6.9.4. Here it is in the ECS shape, in plain C#:

            ```
            string[] names = ["Grey wolf", "Cave bear", "Ember bat"];

            SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
            {
                [0] = new Health { Current = 60, Max = 60 },
                [1] = new Health { Current = 110, Max = 110 },
                [2] = new Health { Current = 25, Max = 25 },
            };
            SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
            {
                [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                [2] = new Burning { Damage = 4, TurnsLeft = 1 },
            };

            for (int turn = 1; turn <= 2; turn++)
            {
                foreach (int entity in new List<int>(burning.Keys))
                {
                    if (!health.TryGetValue(entity, out Health life))
                    {
                        continue;
                    }

                    Burning fire = burning[entity];
                    life.Current = Math.Max(0, life.Current - fire.Damage);
                    health[entity] = life;
                    fire.TurnsLeft--;
                    Console.WriteLine($"Turn {turn}: {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                    if (fire.TurnsLeft == 0)
                    {
                        burning.Remove(entity);
                    }
                    else
                    {
                        burning[entity] = fire;
                    }
                }
            }

            struct Health
            {
                public int Current;
                public int Max;
            }

            struct Burning
            {
                public int Damage;
                public int TurnsLeft;
            }
            ```

            ```text
            Turn 1: Grey wolf burns for 5: 55/60.
            Turn 1: Ember bat burns for 4: 21/25.
            Turn 2: Grey wolf burns for 5: 50/60.
            ```

            **Piece by piece:**

            - The entities are 0, 1 and 2. Nothing else: the names are in an array, and everything else is in tables.
            - Each kind of component has a table of its own, a SortedDictionary (lesson 3.2.8) from entity to component, so it's walked in entity order. Only entities that burn are in the burning table.
            - Health and Burning are structs with public fields, like IComponentData components.
            - The burning system is one loop over one table: the entities that burn and have health. It walks a copy of the keys, because it removes entries as flames go out.
            - A struct taken out of a table is a copy (lesson 2.11.4), so the system changes the copy and stores it back.

            **The rules:**

            1. ECS is for very many things changing very often. Count both before you choose it.
            2. A turn-based game with dozens of creatures doesn't need it: plain C# objects and systems are simpler, and fast enough.
            3. Keep the habits anyway: components hold data, systems hold rules, and the order of a turn is written down.
            4. A struct from a table is a copy. Change it, then store it back.
            5. Walk a copy of a table's keys when the loop adds or removes entries.

            **Common mistakes:**

            - `burning[entity].TurnsLeft--;` is **CS1612**: the dictionary gives back a copy of the struct, and changing a copy no one keeps would do nothing, so C# refuses.
            - Changing the copy and forgetting to store it back, so the table never changes.
            - Removing from a table while foreach walks it, which throws an InvalidOperationException.
            - Reaching for ECS because it's fast, in a game where speed was never the problem.
            """,
        UnderTheHood = """
            **Why data kept together is fast.** A processor reads memory quickest in order, a block at a time, guessing what comes next. Class objects, such as this unit's parts, each live somewhere of their own on the heap (lesson 2.11.2), so walking a list of creatures hops all over memory. Unity's chunks keep every entity's Burning side by side in one array, so a burning system reads them in one straight sweep, and never touches components it doesn't need. At ten thousand entities a frame, that's the difference between keeping up and falling behind.

            **The plain C# version isn't fast.** A SortedDictionary is a tree of separate nodes, not packed memory, so the program above shows the shape of ECS, not its speed. Real speed needs arrays of structs, Burst and jobs, which is what Unity's Entities provides.

            **Measure first.** No game should switch to ECS on a hunch. Unity's Profiler window shows where each frame's time goes, and only when it shows thousands of things updating every frame is ECS worth its cost. For a turn-based text game, the profiler will point at almost anything before its rules.
            """,
        Words =
        [
            new GlossaryWord("data-oriented design", "Organising a program around its data, kept together by kind, and the loops that process it in bulk, rather than objects that each look after themselves."),
            new GlossaryWord("archetype", "In ECS, one combination of component types, such as Health and Burning. Unity stores entities that share an archetype together."),
        ],
        Examples =
        [
            new WorkedExample(
                "Entities, tables and a system",
                """
                string[] names = ["Grey wolf", "Cave bear", "Ember bat"];

                SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                {
                    [0] = new Health { Current = 60, Max = 60 },
                    [1] = new Health { Current = 110, Max = 110 },
                    [2] = new Health { Current = 25, Max = 25 },
                };
                SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                {
                    [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                    [2] = new Burning { Damage = 4, TurnsLeft = 1 },
                };

                for (int turn = 1; turn <= 2; turn++)
                {
                    foreach (int entity in new List<int>(burning.Keys))
                    {
                        if (!health.TryGetValue(entity, out Health life))
                        {
                            continue;
                        }

                        Burning fire = burning[entity];
                        life.Current = Math.Max(0, life.Current - fire.Damage);
                        health[entity] = life;
                        fire.TurnsLeft--;
                        Console.WriteLine($"Turn {turn}: {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                        if (fire.TurnsLeft == 0)
                        {
                            burning.Remove(entity);
                        }
                        else
                        {
                            burning[entity] = fire;
                        }
                    }
                }

                struct Health
                {
                    public int Current;
                    public int Max;
                }

                struct Burning
                {
                    public int Damage;
                    public int TurnsLeft;
                }
                """,
                """
                This prints:

                ```text
                Turn 1: Grey wolf burns for 5: 55/60.
                Turn 1: Ember bat burns for 4: 21/25.
                Turn 2: Grey wolf burns for 5: 50/60.
                ```

                On turn 1 the system walks the burning table's keys, 0 and 2, and the bear, entity 1, is never visited at all: it isn't in the table. The bat's last turn burns, so the bat leaves the table. On turn 2 only the wolf is left in it, and after this turn it leaves too. Each struct is read out, changed and stored back.

                **Try this:** add `[1] = new Burning { Damage = 6, TurnsLeft = 1 },` to the burning table. The bear burns once on turn 1, between the wolf and the bat, because the table is walked in entity order.
                """),
            new WorkedExample(
                "Ten thousand sparks",
                """
                SortedDictionary<int, Life> life = new SortedDictionary<int, Life>();
                for (int entity = 0; entity < 10_000; entity++)
                {
                    life[entity] = new Life { FramesLeft = entity % 4 + 1 };
                }

                int updates = 0;
                for (int frame = 1; frame <= 4; frame++)
                {
                    foreach (int entity in new List<int>(life.Keys))
                    {
                        Life spark = life[entity];
                        spark.FramesLeft--;
                        updates++;
                        if (spark.FramesLeft == 0)
                        {
                            life.Remove(entity);
                        }
                        else
                        {
                            life[entity] = spark;
                        }
                    }

                    Console.WriteLine($"Frame {frame}: {life.Count:N0} sparks left.");
                }

                Console.WriteLine($"{updates:N0} updates in four frames.");

                struct Life
                {
                    public int FramesLeft;
                }
                """,
                """
                This prints:

                ```text
                Frame 1: 7,500 sparks left.
                Frame 2: 5,000 sparks left.
                Frame 3: 2,500 sparks left.
                Frame 4: 0 sparks left.
                25,000 updates in four frames.
                ```

                A spark from a fire is the kind of thing ECS is for: thousands of them, each with a little data, all changing every frame. Each lives 1 to 4 frames, so a quarter go out each frame. Four frames took 25,000 updates. A real fire at 60 frames a second, with new sparks all the time, would need hundreds of thousands a second, and that's where Unity's packed chunks, Burst and jobs earn their keep.

                **Try this:** count how many updates Emberfall's fight needs: a dozen creatures, three systems, once a turn. Even at one turn a second, that's 36 a second.
                """),
            new WorkedExample(
                "A component with no data",
                """
                string[] names = ["Grey wolf", "Ember bat", "Cave bear"];
                SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                {
                    [0] = new Health { Current = 60, Max = 60 },
                    [1] = new Health { Current = 25, Max = 25 },
                    [2] = new Health { Current = 110, Max = 110 },
                };
                SortedSet<int> flying = [1];
                SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>();

                foreach (int entity in health.Keys)
                {
                    if (flying.Contains(entity))
                    {
                        Console.WriteLine($"{names[entity]} flies above the flames.");
                        continue;
                    }

                    burning[entity] = new Burning { Damage = 5, TurnsLeft = 3 };
                    Console.WriteLine($"{names[entity]} catches fire.");
                }

                Console.WriteLine($"{burning.Count} of {health.Count} entities are burning.");

                struct Health
                {
                    public int Current;
                    public int Max;
                }

                struct Burning
                {
                    public int Damage;
                    public int TurnsLeft;
                }
                """,
                """
                This prints:

                ```text
                Grey wolf catches fire.
                Ember bat flies above the flames.
                Cave bear catches fire.
                2 of 3 entities are burning.
                ```

                Flying has no data at all, so its table is just a set of entities (lesson 3.2.8's SortedSet). Unity calls a component like that a tag component, and uses it to choose which entities a system works on. Catching fire is adding an entry to the burning table; in Unity, adding a component moves the entity to another archetype. Unity calls that a structural change, and its manual has advice on keeping them few.

                **Try this:** add the cave bear, entity 2, to flying. Only the wolf catches fire, and it says `1 of 3 entities are burning.`
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                {
                    [0] = new Health { Current = 60, Max = 60 },
                };

                Health life = health[0];
                life.Current -= 15;
                Console.WriteLine(health[0].Current);

                struct Health
                {
                    public int Current;
                    public int Max;
                }
                """,
                "What does this print?",
                ["60", "45", "15", "It doesn't compile"],
                0,
                "Health is a struct, so `life` is a copy of what's in the table. The copy lost 15; the table's value didn't. Store it back with `health[0] = life;`."),
            new PredictQuestion(
                """
                string[] names = ["Grey wolf", "Ember bat", "Cave bear", "Cave spider", "Gargoyle"];
                SortedSet<int> flying = [1, 4];
                SortedSet<int> venomous = [3];

                HashSet<string> archetypes = new HashSet<string>();
                for (int entity = 0; entity < names.Length; entity++)
                {
                    string kinds = "Health";
                    if (flying.Contains(entity))
                    {
                        kinds += "+Flying";
                    }

                    if (venomous.Contains(entity))
                    {
                        kinds += "+Venomous";
                    }

                    archetypes.Add(kinds);
                }

                Console.WriteLine(archetypes.Count);
                """,
                "Every entity has Health. How many archetypes do these five make?",
                ["3", "5", "2", "4"],
                0,
                "The wolf and the bear are Health; the bat and the gargoyle are Health and Flying; the spider is Health and Venomous. A set keeps each combination once, so there are 3 archetypes, and Unity would keep each in its own chunks."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The bear catches fire",
                Prompt = """
                    Add the cave bear, entity 1, to the burning table, burning for 6 for 1 turn. The system needs no change:

                    ```text
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 1: Cave bear burns for 6: 104/110.
                    Turn 1: Ember bat burns for 4: 21/25.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Grey wolf", "Cave bear", "Ember bat"];

                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                        [1] = new Health { Current = 110, Max = 110 },
                        [2] = new Health { Current = 25, Max = 25 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                        [2] = new Burning { Damage = 4, TurnsLeft = 1 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in new List<int>(burning.Keys))
                        {
                            if (!health.TryGetValue(entity, out Health life))
                            {
                                continue;
                            }

                            Burning fire = burning[entity];
                            life.Current = Math.Max(0, life.Current - fire.Damage);
                            health[entity] = life;
                            fire.TurnsLeft--;
                            Console.WriteLine($"Turn {turn}: {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                            if (fire.TurnsLeft == 0)
                            {
                                burning.Remove(entity);
                            }
                            else
                            {
                                burning[entity] = fire;
                            }
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
                ExpectedOutput = """
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 1: Cave bear burns for 6: 104/110.
                    Turn 1: Ember bat burns for 4: 21/25.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    """,
                MustContain = ["[1] = new Burning { Damage = 6, TurnsLeft = 1 }"],
                MustNotContain = ["Console.WriteLine(\"Turn 1: Cave"],
                Hint = "One more line in the burning table, between the wolf's and the bat's. The table is sorted by entity, so the bear burns between them.",
                Solution = """
                    string[] names = ["Grey wolf", "Cave bear", "Ember bat"];

                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                        [1] = new Health { Current = 110, Max = 110 },
                        [2] = new Health { Current = 25, Max = 25 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                        [1] = new Burning { Damage = 6, TurnsLeft = 1 },
                        [2] = new Burning { Damage = 4, TurnsLeft = 1 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in new List<int>(burning.Keys))
                        {
                            if (!health.TryGetValue(entity, out Health life))
                            {
                                continue;
                            }

                            Burning fire = burning[entity];
                            life.Current = Math.Max(0, life.Current - fire.Damage);
                            health[entity] = life;
                            fire.TurnsLeft--;
                            Console.WriteLine($"Turn {turn}: {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                            if (fire.TurnsLeft == 0)
                            {
                                burning.Remove(entity);
                            }
                            else
                            {
                                burning[entity] = fire;
                            }
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A health table",
                Prompt = """
                    Write a struct `Health` with public fields `Current` and `Max`. There are four entities, whose names are in an array: the grey wolf, the cave bear, the ember bat and a wooden door. Make a `SortedDictionary<int, Health>` with health for the first three only, at full health: 60, 110 and 25. Walk the table to print each entity with health, then how many entities there are and how many have health:

                    ```text
                    Grey wolf: 60/60
                    Cave bear: 110/110
                    Ember bat: 25/25
                    4 entities, 3 with health.
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf: 60/60
                    Cave bear: 110/110
                    Ember bat: 25/25
                    4 entities, 3 with health.
                    """,
                MustContain = ["struct Health", "SortedDictionary<int, Health>", "foreach ("],
                MustNotContain = ["Console.WriteLine(\"Grey", "4 entities"],
                Hint = "`foreach (int entity in health.Keys)` walks the entities with health, in order. The door is entity 3: it has a name and nothing else.",
                Solution = """
                    string[] names = ["Grey wolf", "Cave bear", "Ember bat", "Wooden door"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                        [1] = new Health { Current = 110, Max = 110 },
                        [2] = new Health { Current = 25, Max = 25 },
                    };

                    foreach (int entity in health.Keys)
                    {
                        Health life = health[entity];
                        Console.WriteLine($"{names[entity]}: {life.Current}/{life.Max}");
                    }

                    Console.WriteLine($"{names.Length} entities, {health.Count} with health.");

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Who flies",
                Prompt = """
                    Flying needs no data, so its table can be a set of entities. The names are the grey wolf, the ember bat, the cave bear and the gargoyle, entities 0 to 3. Keep the fliers, 1 and 3, in a `SortedSet<int>` called `flying`, walk it to print each, then count them:

                    ```text
                    Ember bat flies.
                    Gargoyle flies.
                    2 of 4 fly.
                    ```
                    """,
                ExpectedOutput = """
                    Ember bat flies.
                    Gargoyle flies.
                    2 of 4 fly.
                    """,
                MustContain = ["SortedSet<int> flying", "foreach (int entity in flying)"],
                MustNotContain = ["Console.WriteLine(\"Ember", "2 of 4"],
                Hint = "`SortedSet<int> flying = [1, 3];` makes the set. Its Count and the names array's Length give the last line.",
                Solution = """
                    string[] names = ["Grey wolf", "Ember bat", "Cave bear", "Gargoyle"];
                    SortedSet<int> flying = [1, 3];

                    foreach (int entity in flying)
                    {
                        Console.WriteLine($"{names[entity]} flies.");
                    }

                    Console.WriteLine($"{flying.Count} of {names.Length} fly.");
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Updates every second",
                Prompt = """
                    How much work does each game do? Keep three games in a list of `(string Name, int Things, double TimesPerSecond)` tuples: a strategy battle of 20,000 soldiers at 60 frames a second, a flock of 5,000 birds at 60, and an Emberfall fight of 12 creatures with a turn every 4 seconds, 0.25 a second. Print each game's updates a second, things times how often, with `N0`, then how many times the fight's work the battle does:

                    ```text
                    Strategy battle: 1,200,000 updates a second
                    Flock of birds: 300,000 updates a second
                    Emberfall fight: 3 updates a second
                    The battle does 400,000 times the fight's work.
                    ```
                    """,
                ExpectedOutput = """
                    Strategy battle: 1,200,000 updates a second
                    Flock of birds: 300,000 updates a second
                    Emberfall fight: 3 updates a second
                    The battle does 400,000 times the fight's work.
                    """,
                MustContain = [":N0}", "foreach ("],
                MustNotContain = ["1,200,000", "400,000", "300,000"],
                Hint = "`foreach ((string name, int things, double timesPerSecond) in games)` takes each tuple apart. Work the last line out from the first and third games.",
                Solution = """
                    List<(string Name, int Things, double TimesPerSecond)> games =
                    [
                        ("Strategy battle", 20_000, 60),
                        ("Flock of birds", 5_000, 60),
                        ("Emberfall fight", 12, 0.25),
                    ];

                    foreach ((string name, int things, double timesPerSecond) in games)
                    {
                        Console.WriteLine($"{name}: {things * timesPerSecond:N0} updates a second");
                    }

                    double battle = games[0].Things * games[0].TimesPerSecond;
                    double fight = games[2].Things * games[2].TimesPerSecond;
                    Console.WriteLine($"The battle does {battle / fight:N0} times the fight's work.");
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A regeneration system over tables",
                Prompt = """
                    Write the regeneration system where the comment is: for each entity in the regeneration table that has health and isn't at full health, heal its PerTurn, never above its Max, store the health back, and print how much it really healed:

                    ```text
                    Turn 1: Cave troll regenerates 6: 76/90.
                    Turn 1: Moss golem regenerates 2: 80/80.
                    Turn 2: Cave troll regenerates 6: 82/90.
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Cave troll", "Moss golem"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 70, Max = 90 },
                        [1] = new Health { Current = 78, Max = 80 },
                    };
                    SortedDictionary<int, Regeneration> regeneration = new SortedDictionary<int, Regeneration>
                    {
                        [0] = new Regeneration { PerTurn = 6 },
                        [1] = new Regeneration { PerTurn = 5 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        // The regeneration system goes here.
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Regeneration
                    {
                        public int PerTurn;
                    }
                    """,
                ExpectedOutput = """
                    Turn 1: Cave troll regenerates 6: 76/90.
                    Turn 1: Moss golem regenerates 2: 80/80.
                    Turn 2: Cave troll regenerates 6: 82/90.
                    """,
                MustContain = ["foreach (int entity in regeneration.Keys)", "health[entity] = life;", "Math.Min("],
                MustNotContain = ["76/90", "regenerates 2"],
                Hint = "Skip an entity when `!health.TryGetValue(entity, out Health life) || life.Current == life.Max`. Keep Current in `before` so you can print what was really healed.",
                Solution = """
                    string[] names = ["Cave troll", "Moss golem"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 70, Max = 90 },
                        [1] = new Health { Current = 78, Max = 80 },
                    };
                    SortedDictionary<int, Regeneration> regeneration = new SortedDictionary<int, Regeneration>
                    {
                        [0] = new Regeneration { PerTurn = 6 },
                        [1] = new Regeneration { PerTurn = 5 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in regeneration.Keys)
                        {
                            if (!health.TryGetValue(entity, out Health life) || life.Current == life.Max)
                            {
                                continue;
                            }

                            int before = life.Current;
                            life.Current = Math.Min(life.Max, life.Current + regeneration[entity].PerTurn);
                            health[entity] = life;
                            Console.WriteLine($"Turn {turn}: {names[entity]} regenerates {life.Current - before}: {life.Current}/{life.Max}.");
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Regeneration
                    {
                        public int PerTurn;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fire stops regeneration, again",
                Prompt = """
                    A system can ask about more than one table. Write structs `Health`, `Burning` and `Regeneration` and three tables. The cave troll, entity 0, is at 70/90, burning for 5 for 2 turns, and regenerates 6. The moss golem, entity 1, is at 70/80 and regenerates 5. Run the regeneration system once: an entity that's in the burning table can't regenerate, and says so:

                    ```text
                    Cave troll is burning, so it can't regenerate.
                    Moss golem regenerates 5: 75/80.
                    ```
                    """,
                ExpectedOutput = """
                    Cave troll is burning, so it can't regenerate.
                    Moss golem regenerates 5: 75/80.
                    """,
                MustContain = ["burning.ContainsKey(entity)", "struct Regeneration", "SortedDictionary<int, Burning>"],
                MustNotContain = ["Console.WriteLine(\"Cave", "75/80"],
                Hint = "Walk `regeneration.Keys`. Check `burning.ContainsKey(entity)` first, then read the health, heal it, and store it back.",
                Solution = """
                    string[] names = ["Cave troll", "Moss golem"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 70, Max = 90 },
                        [1] = new Health { Current = 70, Max = 80 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                    };
                    SortedDictionary<int, Regeneration> regeneration = new SortedDictionary<int, Regeneration>
                    {
                        [0] = new Regeneration { PerTurn = 6 },
                        [1] = new Regeneration { PerTurn = 5 },
                    };

                    foreach (int entity in regeneration.Keys)
                    {
                        if (burning.ContainsKey(entity))
                        {
                            Console.WriteLine($"{names[entity]} is burning, so it can't regenerate.");
                            continue;
                        }

                        Health life = health[entity];
                        int before = life.Current;
                        life.Current = Math.Min(life.Max, life.Current + regeneration[entity].PerTurn);
                        health[entity] = life;
                        Console.WriteLine($"{names[entity]} regenerates {life.Current - before}: {life.Current}/{life.Max}.");
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }

                    struct Regeneration
                    {
                        public int PerTurn;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The burning table, from memory",
                Prompt = """
                    Without looking back, write the lesson's data-oriented burning system: structs `Health` (Current, Max) and `Burning` (Damage, TurnsLeft), a names array, and a SortedDictionary table for each. The grey wolf, entity 0, is at 60/60 and burns for 5 for 2 turns; the ember bat, entity 1, is at 25/25 and isn't burning. Run two turns. When an entity's flames go out, take it out of the burning table and say so:

                    ```text
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    Turn 2: Grey wolf stops burning.
                    ```
                    """,
                ExpectedOutput = """
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    Turn 2: Grey wolf stops burning.
                    """,
                MustContain = ["struct Burning", "new List<int>(burning.Keys)", "burning.Remove(entity)", "health[entity] = life;"],
                MustNotContain = ["Console.WriteLine(\"Turn", "55/60"],
                Hint = "Walk a copy of the burning table's keys. Read each struct, change it, and store it back, or remove the entry when its turns are spent.",
                Solution = """
                    string[] names = ["Grey wolf", "Ember bat"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                        [1] = new Health { Current = 25, Max = 25 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in new List<int>(burning.Keys))
                        {
                            Health life = health[entity];
                            Burning fire = burning[entity];
                            life.Current = Math.Max(0, life.Current - fire.Damage);
                            health[entity] = life;
                            fire.TurnsLeft--;
                            Console.WriteLine($"Turn {turn}: {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                            if (fire.TurnsLeft == 0)
                            {
                                burning.Remove(entity);
                                Console.WriteLine($"Turn {turn}: {names[entity]} stops burning.");
                            }
                            else
                            {
                                burning[entity] = fire;
                            }
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The burning cave, as tables",
                Prompt = """
                    Lesson 6.9.4's last exercise, in the ECS shape. Entities 0 to 2 are the cave troll, the ember bat and the moss golem. Keep three tables: health (the troll at 60/90, the bat at 10/25, the golem at 70/80), burning (the troll 6 for 2 turns, the bat 6 for 3) and regeneration (the troll 6, the golem 5). Write three local methods, `BurningSystem`, `RegenerationSystem` and `FallenSystem`, and run them in that order for three turns. Regeneration skips anything burning, at 0 or at full health. The fallen are taken out of every table. After each turn, print who's left, from the health table:

                    ```text
                    Turn 1:
                      Cave troll burns for 6: 54/90.
                      Ember bat burns for 6: 4/25.
                      Moss golem regenerates 5: 75/80.
                      Left: Cave troll, Ember bat, Moss golem
                    Turn 2:
                      Cave troll burns for 6: 48/90.
                      Cave troll stops burning.
                      Ember bat burns for 6: 0/25.
                      Cave troll regenerates 6: 54/90.
                      Moss golem regenerates 5: 80/80.
                      Ember bat falls.
                      Left: Cave troll, Moss golem
                    Turn 3:
                      Cave troll regenerates 6: 60/90.
                      Left: Cave troll, Moss golem
                    ```

                    The same game as before, the same output, and no creature objects at all.
                    """,
                ExpectedOutput = """
                    Turn 1:
                      Cave troll burns for 6: 54/90.
                      Ember bat burns for 6: 4/25.
                      Moss golem regenerates 5: 75/80.
                      Left: Cave troll, Ember bat, Moss golem
                    Turn 2:
                      Cave troll burns for 6: 48/90.
                      Cave troll stops burning.
                      Ember bat burns for 6: 0/25.
                      Cave troll regenerates 6: 54/90.
                      Moss golem regenerates 5: 80/80.
                      Ember bat falls.
                      Left: Cave troll, Moss golem
                    Turn 3:
                      Cave troll regenerates 6: 60/90.
                      Left: Cave troll, Moss golem
                    """,
                MustContain = ["void BurningSystem()", "void RegenerationSystem()", "void FallenSystem()", "SortedDictionary<int, Regeneration>", "burning.ContainsKey(entity)"],
                MustNotContain = ["54/90", "class Creature"],
                Hint = "FallenSystem walks a copy of the health table's keys and, for each entity at 0, says it falls and removes it from all three tables. Left is `string.Join(\", \", health.Keys.Select(entity => names[entity]))`.",
                Solution = """
                    string[] names = ["Cave troll", "Ember bat", "Moss golem"];
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 90 },
                        [1] = new Health { Current = 10, Max = 25 },
                        [2] = new Health { Current = 70, Max = 80 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 6, TurnsLeft = 2 },
                        [1] = new Burning { Damage = 6, TurnsLeft = 3 },
                    };
                    SortedDictionary<int, Regeneration> regeneration = new SortedDictionary<int, Regeneration>
                    {
                        [0] = new Regeneration { PerTurn = 6 },
                        [2] = new Regeneration { PerTurn = 5 },
                    };

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine($"Turn {turn}:");
                        BurningSystem();
                        RegenerationSystem();
                        FallenSystem();
                        Console.WriteLine($"  Left: {string.Join(", ", health.Keys.Select(entity => names[entity]))}");
                    }

                    void BurningSystem()
                    {
                        foreach (int entity in new List<int>(burning.Keys))
                        {
                            if (!health.TryGetValue(entity, out Health life))
                            {
                                continue;
                            }

                            Burning fire = burning[entity];
                            life.Current = Math.Max(0, life.Current - fire.Damage);
                            health[entity] = life;
                            fire.TurnsLeft--;
                            Console.WriteLine($"  {names[entity]} burns for {fire.Damage}: {life.Current}/{life.Max}.");
                            if (fire.TurnsLeft == 0)
                            {
                                burning.Remove(entity);
                                Console.WriteLine($"  {names[entity]} stops burning.");
                            }
                            else
                            {
                                burning[entity] = fire;
                            }
                        }
                    }

                    void RegenerationSystem()
                    {
                        foreach (int entity in regeneration.Keys)
                        {
                            if (burning.ContainsKey(entity) || !health.TryGetValue(entity, out Health life))
                            {
                                continue;
                            }

                            if (life.Current == 0 || life.Current == life.Max)
                            {
                                continue;
                            }

                            int before = life.Current;
                            life.Current = Math.Min(life.Max, life.Current + regeneration[entity].PerTurn);
                            health[entity] = life;
                            Console.WriteLine($"  {names[entity]} regenerates {life.Current - before}: {life.Current}/{life.Max}.");
                        }
                    }

                    void FallenSystem()
                    {
                        foreach (int entity in new List<int>(health.Keys))
                        {
                            if (health[entity].Current > 0)
                            {
                                continue;
                            }

                            Console.WriteLine($"  {names[entity]} falls.");
                            health.Remove(entity);
                            burning.Remove(entity);
                            regeneration.Remove(entity);
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }

                    struct Regeneration
                    {
                        public int PerTurn;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.5.d1",
                Prompt = """
                    This won't compile. The compiler says **CS1612**: it can't change the return value of the dictionary's indexer, because it isn't a variable. Fix it so it prints:

                    ```text
                    Turns left: 1
                    ```
                    """,
                BrokenCode = """
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                    };

                    burning[0].TurnsLeft--;
                    Console.WriteLine($"Turns left: {burning[0].TurnsLeft}");

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
                ExpectedOutput = """
                    Turns left: 1
                    """,
                Hint = "`burning[0]` gives back a copy of the struct. Take the copy into a variable, change it, and store it back.",
                Solution = """
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 2 },
                    };

                    Burning fire = burning[0];
                    fire.TurnsLeft--;
                    burning[0] = fire;
                    Console.WriteLine($"Turns left: {burning[0].TurnsLeft}");

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.9.5.d2",
                Prompt = """
                    The wolf burns twice, but its health only ever drops once:

                    ```text
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 2: Grey wolf burns for 5: 55/60.
                    ```

                    Fix the system so it prints:

                    ```text
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    ```
                    """,
                BrokenCode = """
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 3 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in burning.Keys)
                        {
                            Health life = health[entity];
                            life.Current = Math.Max(0, life.Current - burning[entity].Damage);
                            Console.WriteLine($"Turn {turn}: Grey wolf burns for {burning[entity].Damage}: {life.Current}/{life.Max}.");
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
                ExpectedOutput = """
                    Turn 1: Grey wolf burns for 5: 55/60.
                    Turn 2: Grey wolf burns for 5: 50/60.
                    """,
                Hint = "`life` is a copy of the table's Health. What happens to the table when the copy changes?",
                Solution = """
                    SortedDictionary<int, Health> health = new SortedDictionary<int, Health>
                    {
                        [0] = new Health { Current = 60, Max = 60 },
                    };
                    SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>
                    {
                        [0] = new Burning { Damage = 5, TurnsLeft = 3 },
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (int entity in burning.Keys)
                        {
                            Health life = health[entity];
                            life.Current = Math.Max(0, life.Current - burning[entity].Damage);
                            health[entity] = life;
                            Console.WriteLine($"Turn {turn}: Grey wolf burns for {burning[entity].Damage}: {life.Current}/{life.Max}.");
                        }
                    }

                    struct Health
                    {
                        public int Current;
                        public int Max;
                    }

                    struct Burning
                    {
                        public int Damage;
                        public int TurnsLeft;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In ECS, what is an entity?",
                null,
                ["Just an ID that components are attached to, with no behaviour of its own", "A class with data and methods", "A system that runs every frame", "A game object with a script on it"],
                0,
                "Entities carry nothing themselves. Components hold the data, and systems hold the rules."),
            new QuizQuestion(
                "What is Unity's ECS built for?",
                null,
                ["Games that update very many things, such as tens of thousands, every frame", "Turn-based games with a few creatures", "Making Unity UI screens", "Saving games as JSON"],
                0,
                "It keeps components packed by archetype and runs systems over them in bulk, with Burst and jobs, so huge numbers keep up."),
            new QuizQuestion(
                "Why doesn't Emberfall use ECS?",
                null,
                ["A dozen creatures changing once a turn are already fast in plain C#, and ECS would cost a lot of extra work", "Unity doesn't allow ECS in text games", "ECS can't store health", "Plain C# can't have systems"],
                0,
                "ECS solves a speed problem Emberfall doesn't have. Its habits, data in components and rules in systems, are kept in plain C#."),
            new QuizQuestion(
                "What does this print?",
                """
                SortedDictionary<int, Burning> burning = new SortedDictionary<int, Burning>();
                burning[0] = new Burning { Damage = 5, TurnsLeft = 2 };
                Burning fire = burning[0];
                fire.TurnsLeft--;
                Console.WriteLine(burning[0].TurnsLeft);
                """,
                ["2", "1", "0", "It doesn't compile"],
                0,
                "Burning is a struct, so `fire` is a copy. The table still holds 2 until the copy is stored back."),
            new QuizQuestion(
                "What is an archetype in Unity's ECS?",
                null,
                ["One combination of component types, whose entities are stored together", "A prefab for entities", "The first entity of a kind", "A system that makes entities"],
                0,
                "Entities with the same components share an archetype, and Unity keeps them together in 16 KiB chunks."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.5.c1", "What do the three parts of ECS do?", "Entities are just IDs. Components are plain data attached to them. Systems hold the rules, and process every entity with the components they need, in bulk."),
            new RecapCard("6.9.5.c2", "When is Unity's ECS worth it?", "When very many things, such as tens of thousands, change every frame, and measuring shows that's what makes the game slow."),
            new RecapCard("6.9.5.c3", "Why doesn't a turn-based text RPG need ECS?", "It has dozens of creatures that change once a turn, which plain C# handles in a tiny fraction of a millisecond, and ECS would add a lot of work."),
            new RecapCard("6.9.5.c4", "How do you change a struct component kept in a dictionary?", "Take it out into a variable, change the copy, and store it back. `table[entity].Field--` is CS1612."),
        ],
    };

    private static LessonContent ProjectAMonsterBuiltFromParts() => new()
    {
        LessonId = "6.9.6",
        Concept = """
            **What you'll build:** Emberfall's first creatures made from parts, fighting in a turn-based ambush. A creature is a name and a list of parts. Its parts come from its content row, so a designer makes a new monster with data, not code. Each turn, after Ayla acts, component systems run in a fixed order: the fallen leave, every foe with a bite bites, flames burn, trolls regenerate unless they're burning, and anything the flames finished leaves too. Ayla faces a cave troll and an ember bat, and each turn the player presses S to strike or F to wield a firebrand. The rules are plain C# with tests; one thin script reads the keys and logs. On your phone you build it a step at a time. At your PC you add it to Emberfall, in a scene of its own, and commit.

            **A sample run:** step 5, with the keys F, S, S, F, S, S, F, S, S. The troll regenerates whenever it isn't burning, so fire is the way to beat it; the bat flies, so the firebrand can't reach it.

            ```text
            Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25
            Ayla sets Cave troll alight.
            Cave troll bites Ayla for 9: 111/120.
            Ember bat bites Ayla for 4: 107/120.
            Cave troll burns for 6: 84/90.
            Ayla 107/120 | Cave troll 84/90, burning | Ember bat 25/25
            Ayla strikes Cave troll for 15: 69/90.
            Cave troll bites Ayla for 9: 98/120.
            Ember bat bites Ayla for 4: 94/120.
            Cave troll burns for 6: 63/90.
            Ayla 94/120 | Cave troll 63/90, burning | Ember bat 25/25
            Ayla strikes Cave troll for 15: 48/90.
            Cave troll bites Ayla for 9: 85/120.
            Ember bat bites Ayla for 4: 81/120.
            Cave troll burns for 6: 42/90.
            Cave troll stops burning.
            Cave troll regenerates 6: 48/90.
            Ayla 81/120 | Cave troll 48/90 | Ember bat 25/25
            Ayla sets Cave troll alight.
            Cave troll bites Ayla for 9: 72/120.
            Ember bat bites Ayla for 4: 68/120.
            Cave troll burns for 6: 42/90.
            Ayla 68/120 | Cave troll 42/90, burning | Ember bat 25/25
            Ayla strikes Cave troll for 15: 27/90.
            Cave troll bites Ayla for 9: 59/120.
            Ember bat bites Ayla for 4: 55/120.
            Cave troll burns for 6: 21/90.
            Ayla 55/120 | Cave troll 21/90, burning | Ember bat 25/25
            Ayla strikes Cave troll for 15: 6/90.
            Cave troll bites Ayla for 9: 46/120.
            Ember bat bites Ayla for 4: 42/120.
            Cave troll burns for 6: 0/90.
            Cave troll stops burning.
            Cave troll falls.
            Ayla 42/120 | Ember bat 25/25
            Ember bat flits above the flames.
            Ember bat bites Ayla for 4: 38/120.
            Ayla 38/120 | Ember bat 25/25
            Ayla strikes Ember bat for 15: 10/25.
            Ember bat bites Ayla for 4: 34/120.
            Ayla 34/120 | Ember bat 10/25
            Ayla strikes Ember bat for 15: 0/25.
            Ember bat falls.
            The cave falls quiet. Ayla has won.
            ```

            **What's in it:**

            - Creatures built by **composition**: a Creature holding parts behind IPart, with Add, Has, Get and Remove, from lesson 6.9.2.
            - Parts made from each monster's row, a **content template** (unit 6.8) with fields for its bite, its regeneration and whether it flies, so the monsters are **data-driven**.
            - A **component system** for each rule: bites, burning, regeneration and the fallen, run in a fixed order by TurnSystems, from lesson 6.9.4.
            - A **turn loop** (unit 6.1): Ambush, whose Strike and Firebrand each run a whole turn and give back its lines.
            - **Unit tests** for every rule, and a **humble object** for the screen: AmbushKeys reads keys through the **Input System** and logs what the rules say.

            **The plan:**

            1. The creature and its parts, tested.
            2. Creatures from rows, tested.
            3. The systems, tested.
            4. The ambush, tested.
            5. The ambush in a script, played with keys.

            Each step starts from your code for the step before, with the comment `// Emberfall: a monster built from parts` at the top. Steps 1 to 4 are rules and their tests, with no Unity in them. Step 5 is a program, and on your phone a file runs either its tests or its program, so step 5 takes the tests out: keep a copy, because at the PC they go into Emberfall's tests.
            """,
        UnderTheHood = """
            **Smallest pieces first.** The build starts at the bottom: parts that hold numbers, a creature that holds parts, then the rows that choose parts, the systems that use them, and only then the ambush that runs a turn. Each layer only needs the ones under it, so each can be tested before the next exists. When a test fails, the bug is almost always in the newest layer.

            **The sample run is a test you can read.** Every number in it can be worked out by hand: 90 take 6 is 84, a strike of 15 takes it to 69, and so on. The step 4 tests pin a few of those numbers down, such as the troll at 81 after one strike, because a rule that's wrong changes one of them. When the full run comes out exactly as written, every system ran in the right order.

            **Order is a decision.** FallenSystem runs twice a turn. First, so a foe that Ayla's blow dropped can't bite back from beyond the grave; last, so a foe the flames finished leaves before the state line. The order is one line in Ambush's constructor, which is the whole point of systems: the shape of a turn is written down where anyone can read it.

            **Thin script, last.** AmbushKeys holds no rules. It builds the creatures from its rows, passes each key to the ambush, logs the lines it's given, and switches itself off when the ambush is over. Everything worth testing was tested in steps 1 to 4.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller build: rules for resting, tested",
                """
                using Emberfall.Rules;
                using NUnit.Framework;

                public class CampTests
                {
                    [Test]
                    public void A_turn_by_the_fire_heals_ten()
                    {
                        Creature ayla = Tired();

                        new TurnSystems(new RegenerationSystem()).RunTurn(new List<Creature> { ayla });

                        Assert.That(ayla.Get<Health>().Current, Is.EqualTo(95));
                    }

                    [Test]
                    public void Resting_never_heals_past_the_maximum()
                    {
                        Creature ayla = Tired();
                        TurnSystems rest = new TurnSystems(new RegenerationSystem());

                        for (int turn = 0; turn < 10; turn++)
                        {
                            rest.RunTurn(new List<Creature> { ayla });
                        }

                        Assert.That(ayla.Get<Health>().Current, Is.EqualTo(120));
                    }

                    private static Creature Tired()
                    {
                        Creature ayla = new Creature("Ayla", new Health(120), new Regeneration(10));
                        ayla.Get<Health>().TakeDamage(35);
                        return ayla;
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }
                }
                """,
                """
                The Test button's report:

                ```text
                Passed: CampTests.A_turn_by_the_fire_heals_ten
                Passed: CampTests.Resting_never_heals_past_the_maximum
                ```

                A camp, not a fight: Ayla rests by the fire, and a Regeneration part heals her each turn. The shape is the project's: parts, a system, TurnSystems to run it, and tests that make the smallest set-up and check one number. Tired is a helper that makes the same starting creature for every test, so each test starts fresh.

                **Try this:** add a test that a burning Ayla doesn't heal by the fire. Give her `new Burning(6, 3)` too, run one turn, and expect 85.
                """),
            new WorkedExample(
                "A smaller build: a turn a second",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;

                new GameObject("Camp").AddComponent<Campfire>();
                Application.Run();

                public class Campfire : MonoBehaviour
                {
                    private readonly List<Creature> _camp = new List<Creature>();
                    private readonly TurnSystems _systems = new TurnSystems(new RegenerationSystem());

                    IEnumerator Start()
                    {
                        Creature ayla = new Creature("Ayla", new Health(120), new Regeneration(10));
                        ayla.Get<Health>().TakeDamage(35);
                        _camp.Add(ayla);

                        Health health = ayla.Get<Health>();
                        int turn = 0;
                        while (health.Current < health.Max)
                        {
                            yield return new WaitForSeconds(1f);
                            turn++;
                            foreach (string line in _systems.RunTurn(_camp))
                            {
                                Debug.Log($"Turn {turn}: {line}");
                            }
                        }

                        Debug.Log($"{ayla.Name} is rested after {turn} turns, at {Time.time:F0} seconds.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }
                }
                """,
                """
                This logs:

                ```text
                Turn 1: Ayla regenerates 10: 95/120.
                Turn 2: Ayla regenerates 10: 105/120.
                Turn 3: Ayla regenerates 10: 115/120.
                Turn 4: Ayla regenerates 5: 120/120.
                Ayla is rested after 4 turns, at 4 seconds.
                ```

                The script is thin: it holds the camp and the systems, waits a second of game time between turns with a coroutine (unit 5.8), and logs what the systems say. It knows nothing about how regeneration works. The project's script is the same idea, with the player's keys deciding when each turn happens instead of a timer.

                **Try this:** make the wait `0.5f`. The same four turns happen, and Ayla is rested at 2 seconds.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature ayla = new Creature("Ayla", new Health(120));
                Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });
                Ambush ambush = new Ambush(ayla, new List<Creature> { troll });

                ambush.Strike();
                Console.WriteLine(ambush.StateLine());

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Flying : IPart
                    {
                        public string Describe() => "flies";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    [Serializable]
                    public class MonsterRow
                    {
                        public string name = "";
                        public int health;
                        public int bite;
                        public int regeneration;
                        public bool flies;
                    }

                    public static class CreatureFactory
                    {
                        public static Creature Build(MonsterRow row)
                        {
                            Creature creature = new Creature(row.name, new Health(row.health));
                            if (row.bite > 0)
                            {
                                creature.Add(new Bite(row.bite));
                            }

                            if (row.regeneration > 0)
                            {
                                creature.Add(new Regeneration(row.regeneration));
                            }

                            if (row.flies)
                            {
                                creature.Add(new Flying());
                            }

                            return creature;
                        }
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class FallenSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (IsFallen(creature))
                                {
                                    log.Add($"{creature.Name} falls.");
                                }
                            }

                            creatures.RemoveAll(IsFallen);
                        }

                        private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                    }

                    public class BiteSystem : ITurnSystem
                    {
                        private readonly Creature _target;

                        public BiteSystem(Creature target)
                        {
                            _target = target;
                        }

                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            Health health = _target.Get<Health>();
                            foreach (Creature creature in creatures)
                            {
                                if (health.Current == 0)
                                {
                                    return;
                                }

                                if (!creature.Has<Bite>())
                                {
                                    continue;
                                }

                                int damage = creature.Get<Bite>().Damage;
                                health.TakeDamage(damage);
                                log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }

                    public class Ambush
                    {
                        public const int StrikeDamage = 15;
                        public const int FireDamage = 6;
                        public const int FireTurns = 3;

                        private readonly Creature _hero;
                        private readonly List<Creature> _foes;
                        private readonly TurnSystems _systems;

                        public Ambush(Creature hero, List<Creature> foes)
                        {
                            _hero = hero;
                            _foes = foes;
                            _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                        }

                        public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                        public string StateLine()
                        {
                            List<string> statuses = new List<string> { Status(_hero) };
                            foreach (Creature foe in _foes)
                            {
                                statuses.Add(Status(foe));
                            }

                            return string.Join(" | ", statuses);
                        }

                        public List<string> Strike()
                        {
                            Creature target = Target();
                            Health health = target.Get<Health>();
                            health.TakeDamage(StrikeDamage);
                            return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                        }

                        public List<string> Firebrand()
                        {
                            Creature target = Target();
                            if (target.Has<Flying>())
                            {
                                return Turn($"{target.Name} flits above the flames.");
                            }

                            target.Remove<Burning>();
                            target.Add(new Burning(FireDamage, FireTurns));
                            return Turn($"{_hero.Name} sets {target.Name} alight.");
                        }

                        private Creature Target()
                        {
                            if (IsOver)
                            {
                                throw new InvalidOperationException("The ambush is over.");
                            }

                            return _foes[0];
                        }

                        private List<string> Turn(string heroLine)
                        {
                            List<string> log = new List<string> { heroLine };
                            log.AddRange(_systems.RunTurn(_foes));
                            if (_foes.Count == 0)
                            {
                                log.Add($"The cave falls quiet. {_hero.Name} has won.");
                            }
                            else if (_hero.Get<Health>().Current == 0)
                            {
                                log.Add($"{_hero.Name} falls. The ambush has won.");
                            }

                            return log;
                        }

                        private static string Status(Creature creature)
                        {
                            Health health = creature.Get<Health>();
                            string burning = creature.Has<Burning>() ? ", burning" : "";
                            return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                        }
                    }
                }
                """,
                "One strike, then the troll's turn. What does the state line say?",
                ["Ayla 111/120 | Cave troll 81/90", "Ayla 111/120 | Cave troll 75/90", "Ayla 120/120 | Cave troll 81/90", "Ayla 111/120 | Cave troll 90/90"],
                0,
                "The strike takes the troll to 75. Then the systems run: the troll bites Ayla for 9, nothing burns, and the troll isn't burning, so it regenerates 6, back to 81."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Creature ayla = new Creature("Ayla", new Health(120));
                Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });
                Ambush ambush = new Ambush(ayla, new List<Creature> { bat });

                foreach (string line in ambush.Firebrand())
                {
                    Console.WriteLine(line);
                }

                namespace Emberfall.Rules
                {
                    public interface IPart
                    {
                        string Describe();
                    }

                    public class Creature
                    {
                        private readonly List<IPart> _parts = new List<IPart>();

                        public Creature(string name, params IPart[] parts)
                        {
                            Name = name;
                            _parts.AddRange(parts);
                        }

                        public string Name { get; }

                        public void Add(IPart part) => _parts.Add(part);

                        public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                        public T Get<T>() where T : IPart
                        {
                            foreach (IPart part in _parts)
                            {
                                if (part is T found)
                                {
                                    return found;
                                }
                            }

                            throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                        }

                        public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                        public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                    }

                    public class Health : IPart
                    {
                        public Health(int max)
                        {
                            Max = max;
                            Current = max;
                        }

                        public int Max { get; }

                        public int Current { get; private set; }

                        public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                        public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                        public string Describe() => $"{Current}/{Max} health";
                    }

                    public class Bite : IPart
                    {
                        public Bite(int damage)
                        {
                            Damage = damage;
                        }

                        public int Damage { get; }

                        public string Describe() => $"bites for {Damage}";
                    }

                    public class Flying : IPart
                    {
                        public string Describe() => "flies";
                    }

                    public class Regeneration : IPart
                    {
                        public Regeneration(int perTurn)
                        {
                            PerTurn = perTurn;
                        }

                        public int PerTurn { get; }

                        public string Describe() => $"regenerates {PerTurn} a turn";
                    }

                    public class Burning : IPart
                    {
                        public Burning(int damage, int turns)
                        {
                            Damage = damage;
                            TurnsLeft = turns;
                        }

                        public int Damage { get; }

                        public int TurnsLeft { get; private set; }

                        public void PassTurn() => TurnsLeft--;

                        public string Describe() => $"burning ({Damage} a turn)";
                    }

                    [Serializable]
                    public class MonsterRow
                    {
                        public string name = "";
                        public int health;
                        public int bite;
                        public int regeneration;
                        public bool flies;
                    }

                    public static class CreatureFactory
                    {
                        public static Creature Build(MonsterRow row)
                        {
                            Creature creature = new Creature(row.name, new Health(row.health));
                            if (row.bite > 0)
                            {
                                creature.Add(new Bite(row.bite));
                            }

                            if (row.regeneration > 0)
                            {
                                creature.Add(new Regeneration(row.regeneration));
                            }

                            if (row.flies)
                            {
                                creature.Add(new Flying());
                            }

                            return creature;
                        }
                    }

                    public interface ITurnSystem
                    {
                        void Run(List<Creature> creatures, List<string> log);
                    }

                    public class BurningSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Burning>() || !creature.Has<Health>())
                                {
                                    continue;
                                }

                                Burning burning = creature.Get<Burning>();
                                Health health = creature.Get<Health>();
                                health.TakeDamage(burning.Damage);
                                burning.PassTurn();
                                log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                if (burning.TurnsLeft == 0)
                                {
                                    creature.Remove<Burning>();
                                    log.Add($"{creature.Name} stops burning.");
                                }
                            }
                        }
                    }

                    public class RegenerationSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                {
                                    continue;
                                }

                                Health health = creature.Get<Health>();
                                if (health.Current == 0 || health.Current == health.Max)
                                {
                                    continue;
                                }

                                int before = health.Current;
                                health.Heal(creature.Get<Regeneration>().PerTurn);
                                log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class FallenSystem : ITurnSystem
                    {
                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            foreach (Creature creature in creatures)
                            {
                                if (IsFallen(creature))
                                {
                                    log.Add($"{creature.Name} falls.");
                                }
                            }

                            creatures.RemoveAll(IsFallen);
                        }

                        private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                    }

                    public class BiteSystem : ITurnSystem
                    {
                        private readonly Creature _target;

                        public BiteSystem(Creature target)
                        {
                            _target = target;
                        }

                        public void Run(List<Creature> creatures, List<string> log)
                        {
                            Health health = _target.Get<Health>();
                            foreach (Creature creature in creatures)
                            {
                                if (health.Current == 0)
                                {
                                    return;
                                }

                                if (!creature.Has<Bite>())
                                {
                                    continue;
                                }

                                int damage = creature.Get<Bite>().Damage;
                                health.TakeDamage(damage);
                                log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                            }
                        }
                    }

                    public class TurnSystems
                    {
                        private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                        public TurnSystems(params ITurnSystem[] systems)
                        {
                            _systems.AddRange(systems);
                        }

                        public List<string> RunTurn(List<Creature> creatures)
                        {
                            List<string> log = new List<string>();
                            foreach (ITurnSystem system in _systems)
                            {
                                system.Run(creatures, log);
                            }

                            return log;
                        }
                    }

                    public class Ambush
                    {
                        public const int StrikeDamage = 15;
                        public const int FireDamage = 6;
                        public const int FireTurns = 3;

                        private readonly Creature _hero;
                        private readonly List<Creature> _foes;
                        private readonly TurnSystems _systems;

                        public Ambush(Creature hero, List<Creature> foes)
                        {
                            _hero = hero;
                            _foes = foes;
                            _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                        }

                        public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                        public string StateLine()
                        {
                            List<string> statuses = new List<string> { Status(_hero) };
                            foreach (Creature foe in _foes)
                            {
                                statuses.Add(Status(foe));
                            }

                            return string.Join(" | ", statuses);
                        }

                        public List<string> Strike()
                        {
                            Creature target = Target();
                            Health health = target.Get<Health>();
                            health.TakeDamage(StrikeDamage);
                            return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                        }

                        public List<string> Firebrand()
                        {
                            Creature target = Target();
                            if (target.Has<Flying>())
                            {
                                return Turn($"{target.Name} flits above the flames.");
                            }

                            target.Remove<Burning>();
                            target.Add(new Burning(FireDamage, FireTurns));
                            return Turn($"{_hero.Name} sets {target.Name} alight.");
                        }

                        private Creature Target()
                        {
                            if (IsOver)
                            {
                                throw new InvalidOperationException("The ambush is over.");
                            }

                            return _foes[0];
                        }

                        private List<string> Turn(string heroLine)
                        {
                            List<string> log = new List<string> { heroLine };
                            log.AddRange(_systems.RunTurn(_foes));
                            if (_foes.Count == 0)
                            {
                                log.Add($"The cave falls quiet. {_hero.Name} has won.");
                            }
                            else if (_hero.Get<Health>().Current == 0)
                            {
                                log.Add($"{_hero.Name} falls. The ambush has won.");
                            }

                            return log;
                        }

                        private static string Status(Creature creature)
                        {
                            Health health = creature.Get<Health>();
                            string burning = creature.Has<Burning>() ? ", burning" : "";
                            return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                        }
                    }
                }
                """,
                "Ayla wields her firebrand at the bat. What does this print?",
                ["Ember bat flits above the flames., then Ember bat bites Ayla for 4: 116/120.", "Ayla sets Ember bat alight., then Ember bat burns for 6: 19/25.", "Ember bat flits above the flames. only", "It stops with an InvalidOperationException"],
                0,
                "Firebrand asks Has<Flying>() first, and the bat's row said it flies, so nothing catches fire. The turn still happens: the systems run and the bat bites."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the creature and its parts, tested",
                Prompt = """
                    Start from an empty file with the comment `// Emberfall: a monster built from parts` at the top. In namespace Emberfall.Rules, in C# 9 so it copies straight to Unity, write:

                    - `IPart`, with `string Describe();`.
                    - `Creature`, with a Name, a private list of parts, a constructor taking a name and `params IPart[] parts`, and Add, `Has<T>()`, `Get<T>()` (throwing an InvalidOperationException that names the missing part), `Remove<T>()` and Describe, as lesson 6.9.2 has them.
                    - The parts: `Health` (Max, Current with a private set, TakeDamage never below 0, Heal never above Max), `Bite` (Damage), `Flying`, `Regeneration` (PerTurn) and `Burning` (Damage, TurnsLeft with a private set, and PassTurn), described as in lessons 6.9.2 and 6.9.4.

                    Then a test class `CreatureTests`, with these tests:

                    1. `A_creature_has_the_parts_it_was_made_with`: an ember bat with Health 25, Bite 4 and Flying has Flying, has no Regeneration, and bites for 4.
                    2. `Get_throws_for_a_missing_part`: a training dummy with only Health 50 throws an InvalidOperationException for `Get<Bite>()`.
                    3. `A_part_can_come_and_go`: a grey wolf has Burning after `Add(new Burning(6, 3))`, and not after `Remove<Burning>()`.
                    4. `Health_stays_between_zero_and_its_maximum`: a Health of 60 is at 0 after TakeDamage(100), and at 60 after Heal(200).
                    5. `Describe_lists_every_part`: a cave troll with Health 90, Bite 9 and Regeneration 6 describes itself as `Cave troll: 90/90 health, bites for 9, regenerates 6 a turn`.

                    The Test button's report:

                    ```text
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    ```
                    """,
                ExpectedOutput = """
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    """,
                MustContain = ["// Emberfall: a monster built from parts", "using NUnit.Framework;", "namespace Emberfall.Rules", "public interface IPart", "params IPart[] parts", "public T Get<T>() where T : IPart", "public void PassTurn()", "Assert.Throws<InvalidOperationException>("],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Lesson 6.9.2's Creature and parts are most of it; Burning's PassTurn and Regeneration are lesson 6.9.4's. In the throws test, wrap the call in a lambda: `() => dummy.Get<Bite>()`.",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: creatures from rows, tested",
                Prompt = """
                    Add the content template and the factory to your step 1 file. In namespace Emberfall.Rules:

                    - `MonsterRow`, `[Serializable]`, with public fields `name` (starting as `""`), `health`, `bite`, `regeneration` and `flies`.
                    - `CreatureFactory`, a static class whose `public static Creature Build(MonsterRow row)` gives the creature its name and a Health from the row, then a Bite if `bite` is more than 0, a Regeneration if `regeneration` is more than 0, and Flying if `flies` is true, in that order.

                    Then a test class `CreatureFactoryTests`, after CreatureTests:

                    1. `A_row_gives_the_creature_its_name_and_health`: a cave troll row (90 health, bite 9, regeneration 6) builds a creature called `Cave troll` with a maximum health of 90.
                    2. `Only_the_parts_a_row_asks_for_are_added`: a grey wolf row (60 health, bite 6) builds a creature with a Bite, but no Regeneration and no Flying.
                    3. `A_row_that_flies_makes_a_flier`: an ember bat row (25 health, bite 4, flies) builds a creature with Flying.

                    The Test button's report:

                    ```text
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    """,
                MustContain = ["[Serializable]", "public class MonsterRow", "public static Creature Build(MonsterRow row)", "public class CreatureFactoryTests", "if (row.flies)"],
                MustNotContain = ["Sharpen.Engine", "switch"],
                Hint = "Build starts with `Creature creature = new Creature(row.name, new Health(row.health));` and adds one part for each field that asks for one. No switch: one if for each field covers every mix.",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the systems, tested",
                Prompt = """
                    Add the systems to your step 2 file. In namespace Emberfall.Rules, write lesson 6.9.4's `ITurnSystem`, `BurningSystem`, `RegenerationSystem` (which skips anything burning, at 0 or at full health), `FallenSystem` and `TurnSystems`, and a new one:

                    - `BiteSystem`, an ITurnSystem whose constructor takes the creature it bites, its target. Its Run goes through the creatures, and each one with a Bite bites the target: the target takes its damage, and the log gets `<name> bites <target> for <damage>: <current>/<max>.` It stops as soon as the target's health is 0.

                    Then a test class `TurnSystemsTests`, after the others:

                    1. `Burning_hurts_until_its_turns_are_spent`: a grey wolf of 60 with a Burning of 6 for 1 turn is at 54 after one run of BurningSystem, and no longer burning.
                    2. `Fire_stops_regeneration`: a cave troll of 90 that has taken 20, regenerating 6 and burning 6 for 3 turns, is still at 70 after one run of RegenerationSystem.
                    3. `Every_biter_bites_the_target`: Ayla, with 120 health, is at 107 after BiteSystem runs over a cave troll (bite 9), a training dummy (no bite) and an ember bat (bite 4).
                    4. `The_fallen_are_taken_out`: a cave troll of 90 and an ember bat at 0; after FallenSystem, one creature is left, the troll.

                    Write the tests' lists with `new List<Creature> { ... }`, as Unity's C# 9 has it. The Test button's report:

                    ```text
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    Passed: TurnSystemsTests.Burning_hurts_until_its_turns_are_spent
                    Passed: TurnSystemsTests.Fire_stops_regeneration
                    Passed: TurnSystemsTests.Every_biter_bites_the_target
                    Passed: TurnSystemsTests.The_fallen_are_taken_out
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    Passed: TurnSystemsTests.Burning_hurts_until_its_turns_are_spent
                    Passed: TurnSystemsTests.Fire_stops_regeneration
                    Passed: TurnSystemsTests.Every_biter_bites_the_target
                    Passed: TurnSystemsTests.The_fallen_are_taken_out
                    """,
                MustContain = ["public interface ITurnSystem", "public class BiteSystem : ITurnSystem", "public BiteSystem(Creature target)", "creatures.RemoveAll(", "public class TurnSystemsTests"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "BiteSystem keeps its target in a readonly field. At the start of Run, take the target's Health once; inside the loop, return when it reaches 0 and skip creatures without a Bite.",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    public class TurnSystemsTests
                    {
                        [Test]
                        public void Burning_hurts_until_its_turns_are_spent()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(6, 1));

                            new BurningSystem().Run(new List<Creature> { wolf }, new List<string>());

                            Assert.That(wolf.Get<Health>().Current, Is.EqualTo(54));
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Fire_stops_regeneration()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 3));
                            troll.Get<Health>().TakeDamage(20);

                            new RegenerationSystem().Run(new List<Creature> { troll }, new List<string>());

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                        }

                        [Test]
                        public void Every_biter_bites_the_target()
                        {
                            Creature ayla = new Creature("Ayla", new Health(120));
                            List<Creature> foes = new List<Creature>
                            {
                                new Creature("Cave troll", new Health(90), new Bite(9)),
                                new Creature("Training dummy", new Health(50)),
                                new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                            };

                            new BiteSystem(ayla).Run(foes, new List<string>());

                            Assert.That(ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void The_fallen_are_taken_out()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25));
                            bat.Get<Health>().TakeDamage(25);
                            List<Creature> cave = new List<Creature> { new Creature("Cave troll", new Health(90)), bat };

                            new FallenSystem().Run(cave, new List<string>());

                            Assert.That(cave.Count, Is.EqualTo(1));
                            Assert.That(cave[0].Name, Is.EqualTo("Cave troll"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the ambush, tested",
                Prompt = """
                    Add the ambush to your step 3 file. In namespace Emberfall.Rules, write `Ambush`:

                    - Constants `StrikeDamage` (15), `FireDamage` (6) and `FireTurns` (3).
                    - A constructor taking the hero and a list of foes, which keeps them and makes its TurnSystems: FallenSystem, then BiteSystem with the hero as its target, BurningSystem, RegenerationSystem, and FallenSystem again.
                    - `IsOver`, true when there are no foes left or the hero's health is 0.
                    - `StateLine()`, the hero and each foe as `Name current/max`, with `, burning` after a creature that's burning, joined with ` | `, such as `Ayla 107/120 | Cave troll 84/90, burning | Ember bat 25/25`.
                    - `Strike()`: the first foe takes StrikeDamage, then the turn runs. Its first line is `Ayla strikes Cave troll for 15: 75/90.`
                    - `Firebrand()`: if the first foe flies, the line is `Ember bat flits above the flames.`; otherwise any Burning it has is removed, a new Burning of FireDamage for FireTurns is added, and the line is `Ayla sets Cave troll alight.` Then the turn runs.
                    - A private `Target()` that throws an InvalidOperationException, `The ambush is over.`, when IsOver, and otherwise gives back the first foe.
                    - A private `Turn(string heroLine)` that starts the log with the hero's line, adds what the systems say, then `The cave falls quiet. Ayla has won.` if no foes are left, or `Ayla falls. The ambush has won.` if the hero is down, and gives the log back.

                    Then a test class `AmbushTests`, after the others, with fields for Ayla (120 health), the cave troll (90, bite 9, regeneration 6) and the ambush, starting as `null!`, and a [SetUp] method, `StartTheAmbush`, that makes them fresh, with an ember bat (25, bite 4, flies) as the second foe:

                    1. `A_firebrand_sets_a_walking_foe_alight`: after Firebrand, the troll is burning and at 84.
                    2. `Every_foe_bites_after_the_hero_acts`: after Strike, Ayla is at 107.
                    3. `Regeneration_heals_what_a_strike_took`: after Strike, the troll is at 81.
                    4. `The_ambush_is_over_when_every_foe_has_fallen`: a new ambush of Ayla against a cellar rat of 10 health is over after one Strike, and its log ends with `The cave falls quiet. Ayla has won.`

                    The Test button's report:

                    ```text
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    Passed: TurnSystemsTests.Burning_hurts_until_its_turns_are_spent
                    Passed: TurnSystemsTests.Fire_stops_regeneration
                    Passed: TurnSystemsTests.Every_biter_bites_the_target
                    Passed: TurnSystemsTests.The_fallen_are_taken_out
                    Passed: AmbushTests.A_firebrand_sets_a_walking_foe_alight
                    Passed: AmbushTests.Every_foe_bites_after_the_hero_acts
                    Passed: AmbushTests.Regeneration_heals_what_a_strike_took
                    Passed: AmbushTests.The_ambush_is_over_when_every_foe_has_fallen
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    public class TurnSystemsTests
                    {
                        [Test]
                        public void Burning_hurts_until_its_turns_are_spent()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(6, 1));

                            new BurningSystem().Run(new List<Creature> { wolf }, new List<string>());

                            Assert.That(wolf.Get<Health>().Current, Is.EqualTo(54));
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Fire_stops_regeneration()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 3));
                            troll.Get<Health>().TakeDamage(20);

                            new RegenerationSystem().Run(new List<Creature> { troll }, new List<string>());

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                        }

                        [Test]
                        public void Every_biter_bites_the_target()
                        {
                            Creature ayla = new Creature("Ayla", new Health(120));
                            List<Creature> foes = new List<Creature>
                            {
                                new Creature("Cave troll", new Health(90), new Bite(9)),
                                new Creature("Training dummy", new Health(50)),
                                new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                            };

                            new BiteSystem(ayla).Run(foes, new List<string>());

                            Assert.That(ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void The_fallen_are_taken_out()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25));
                            bat.Get<Health>().TakeDamage(25);
                            List<Creature> cave = new List<Creature> { new Creature("Cave troll", new Health(90)), bat };

                            new FallenSystem().Run(cave, new List<string>());

                            Assert.That(cave.Count, Is.EqualTo(1));
                            Assert.That(cave[0].Name, Is.EqualTo("Cave troll"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: CreatureTests.A_creature_has_the_parts_it_was_made_with
                    Passed: CreatureTests.Get_throws_for_a_missing_part
                    Passed: CreatureTests.A_part_can_come_and_go
                    Passed: CreatureTests.Health_stays_between_zero_and_its_maximum
                    Passed: CreatureTests.Describe_lists_every_part
                    Passed: CreatureFactoryTests.A_row_gives_the_creature_its_name_and_health
                    Passed: CreatureFactoryTests.Only_the_parts_a_row_asks_for_are_added
                    Passed: CreatureFactoryTests.A_row_that_flies_makes_a_flier
                    Passed: TurnSystemsTests.Burning_hurts_until_its_turns_are_spent
                    Passed: TurnSystemsTests.Fire_stops_regeneration
                    Passed: TurnSystemsTests.Every_biter_bites_the_target
                    Passed: TurnSystemsTests.The_fallen_are_taken_out
                    Passed: AmbushTests.A_firebrand_sets_a_walking_foe_alight
                    Passed: AmbushTests.Every_foe_bites_after_the_hero_acts
                    Passed: AmbushTests.Regeneration_heals_what_a_strike_took
                    Passed: AmbushTests.The_ambush_is_over_when_every_foe_has_fallen
                    """,
                MustContain = ["public class Ambush", "new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem())", "public string StateLine()", "[SetUp]", "public class AmbushTests"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Strike and Firebrand both end with `return Turn(...)`. In Turn, `log.AddRange(_systems.RunTurn(_foes));` adds the systems' lines. A private static `Status(Creature creature)` makes one part of the state line.",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    public class TurnSystemsTests
                    {
                        [Test]
                        public void Burning_hurts_until_its_turns_are_spent()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(6, 1));

                            new BurningSystem().Run(new List<Creature> { wolf }, new List<string>());

                            Assert.That(wolf.Get<Health>().Current, Is.EqualTo(54));
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Fire_stops_regeneration()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 3));
                            troll.Get<Health>().TakeDamage(20);

                            new RegenerationSystem().Run(new List<Creature> { troll }, new List<string>());

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                        }

                        [Test]
                        public void Every_biter_bites_the_target()
                        {
                            Creature ayla = new Creature("Ayla", new Health(120));
                            List<Creature> foes = new List<Creature>
                            {
                                new Creature("Cave troll", new Health(90), new Bite(9)),
                                new Creature("Training dummy", new Health(50)),
                                new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                            };

                            new BiteSystem(ayla).Run(foes, new List<string>());

                            Assert.That(ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void The_fallen_are_taken_out()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25));
                            bat.Get<Health>().TakeDamage(25);
                            List<Creature> cave = new List<Creature> { new Creature("Cave troll", new Health(90)), bat };

                            new FallenSystem().Run(cave, new List<string>());

                            Assert.That(cave.Count, Is.EqualTo(1));
                            Assert.That(cave[0].Name, Is.EqualTo("Cave troll"));
                        }
                    }

                    public class AmbushTests
                    {
                        private Creature _ayla = null!;
                        private Creature _troll = null!;
                        private Ambush _ambush = null!;

                        [SetUp]
                        public void StartTheAmbush()
                        {
                            _ayla = new Creature("Ayla", new Health(120));
                            _troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());
                            _ambush = new Ambush(_ayla, new List<Creature> { _troll, bat });
                        }

                        [Test]
                        public void A_firebrand_sets_a_walking_foe_alight()
                        {
                            _ambush.Firebrand();

                            Assert.That(_troll.Has<Burning>(), Is.True);
                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(84));
                        }

                        [Test]
                        public void Every_foe_bites_after_the_hero_acts()
                        {
                            _ambush.Strike();

                            Assert.That(_ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void Regeneration_heals_what_a_strike_took()
                        {
                            _ambush.Strike();

                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(81));
                        }

                        [Test]
                        public void The_ambush_is_over_when_every_foe_has_fallen()
                        {
                            Ambush ambush = new Ambush(_ayla, new List<Creature> { new Creature("Cellar rat", new Health(10)) });

                            List<string> log = ambush.Strike();

                            Assert.That(ambush.IsOver, Is.True);
                            Assert.That(log[log.Count - 1], Is.EqualTo("The cave falls quiet. Ayla has won."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }

                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.9.6.e5",
                Tier = ExerciseTier.Challenge,
                Title = "Step 5: the ambush, played with keys",
                Prompt = """
                    Take the tests out of your step 4 file, keeping a copy for the PC, and make it a program. Add `using Sharpen.Engine;` and `using Sharpen.Engine.InputSystem;` and write a script `AmbushKeys`, the humble object:

                    - Public fields `Monsters`, a list of MonsterRow, and `HeroHealth`, starting at 120, which the Inspector fills in Unity and the set-up lines fill here.
                    - In Start, it builds a creature from each row with CreatureFactory, makes an Ambush of Ayla against them, and logs the state line.
                    - In Update, it reads Keyboard.current: S strikes and F wields the firebrand. A private `Show(Ambush ambush, List<string> lines)` logs every line the turn gave back, then, if the ambush is over, switches the script off with `enabled = false`; otherwise it logs the state line.

                    The set-up lines put an AmbushKeys on a game object called Ambush, with two rows, the cave troll (90 health, bite 9, regeneration 6) and the ember bat (25 health, bite 4, flies), then run the game. Typing F, S, S, F, S, S, F, S and S, it logs:

                    ```text
                    Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 111/120.
                    Ember bat bites Ayla for 4: 107/120.
                    Cave troll burns for 6: 84/90.
                    Ayla 107/120 | Cave troll 84/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 69/90.
                    Cave troll bites Ayla for 9: 98/120.
                    Ember bat bites Ayla for 4: 94/120.
                    Cave troll burns for 6: 63/90.
                    Ayla 94/120 | Cave troll 63/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 48/90.
                    Cave troll bites Ayla for 9: 85/120.
                    Ember bat bites Ayla for 4: 81/120.
                    Cave troll burns for 6: 42/90.
                    Cave troll stops burning.
                    Cave troll regenerates 6: 48/90.
                    Ayla 81/120 | Cave troll 48/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 72/120.
                    Ember bat bites Ayla for 4: 68/120.
                    Cave troll burns for 6: 42/90.
                    Ayla 68/120 | Cave troll 42/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 27/90.
                    Cave troll bites Ayla for 9: 59/120.
                    Ember bat bites Ayla for 4: 55/120.
                    Cave troll burns for 6: 21/90.
                    Ayla 55/120 | Cave troll 21/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 6/90.
                    Cave troll bites Ayla for 9: 46/120.
                    Ember bat bites Ayla for 4: 42/120.
                    Cave troll burns for 6: 0/90.
                    Cave troll stops burning.
                    Cave troll falls.
                    Ayla 42/120 | Ember bat 25/25
                    Ember bat flits above the flames.
                    Ember bat bites Ayla for 4: 38/120.
                    Ayla 38/120 | Ember bat 25/25
                    Ayla strikes Ember bat for 15: 10/25.
                    Ember bat bites Ayla for 4: 34/120.
                    Ayla 34/120 | Ember bat 10/25
                    Ayla strikes Ember bat for 15: 0/25.
                    Ember bat falls.
                    The cave falls quiet. Ayla has won.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureTests
                    {
                        [Test]
                        public void A_creature_has_the_parts_it_was_made_with()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());

                            Assert.That(bat.Has<Flying>(), Is.True);
                            Assert.That(bat.Has<Regeneration>(), Is.False);
                            Assert.That(bat.Get<Bite>().Damage, Is.EqualTo(4));
                        }

                        [Test]
                        public void Get_throws_for_a_missing_part()
                        {
                            Creature dummy = new Creature("Training dummy", new Health(50));

                            Assert.Throws<InvalidOperationException>(() => dummy.Get<Bite>());
                        }

                        [Test]
                        public void A_part_can_come_and_go()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60));

                            wolf.Add(new Burning(6, 3));
                            Assert.That(wolf.Has<Burning>(), Is.True);

                            wolf.Remove<Burning>();
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Health_stays_between_zero_and_its_maximum()
                        {
                            Health health = new Health(60);

                            health.TakeDamage(100);
                            Assert.That(health.Current, Is.EqualTo(0));

                            health.Heal(200);
                            Assert.That(health.Current, Is.EqualTo(60));
                        }

                        [Test]
                        public void Describe_lists_every_part()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));

                            Assert.That(troll.Describe(), Is.EqualTo("Cave troll: 90/90 health, bites for 9, regenerates 6 a turn"));
                        }
                    }

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }

                    public class TurnSystemsTests
                    {
                        [Test]
                        public void Burning_hurts_until_its_turns_are_spent()
                        {
                            Creature wolf = new Creature("Grey wolf", new Health(60), new Burning(6, 1));

                            new BurningSystem().Run(new List<Creature> { wolf }, new List<string>());

                            Assert.That(wolf.Get<Health>().Current, Is.EqualTo(54));
                            Assert.That(wolf.Has<Burning>(), Is.False);
                        }

                        [Test]
                        public void Fire_stops_regeneration()
                        {
                            Creature troll = new Creature("Cave troll", new Health(90), new Regeneration(6), new Burning(6, 3));
                            troll.Get<Health>().TakeDamage(20);

                            new RegenerationSystem().Run(new List<Creature> { troll }, new List<string>());

                            Assert.That(troll.Get<Health>().Current, Is.EqualTo(70));
                        }

                        [Test]
                        public void Every_biter_bites_the_target()
                        {
                            Creature ayla = new Creature("Ayla", new Health(120));
                            List<Creature> foes = new List<Creature>
                            {
                                new Creature("Cave troll", new Health(90), new Bite(9)),
                                new Creature("Training dummy", new Health(50)),
                                new Creature("Ember bat", new Health(25), new Bite(4), new Flying()),
                            };

                            new BiteSystem(ayla).Run(foes, new List<string>());

                            Assert.That(ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void The_fallen_are_taken_out()
                        {
                            Creature bat = new Creature("Ember bat", new Health(25));
                            bat.Get<Health>().TakeDamage(25);
                            List<Creature> cave = new List<Creature> { new Creature("Cave troll", new Health(90)), bat };

                            new FallenSystem().Run(cave, new List<string>());

                            Assert.That(cave.Count, Is.EqualTo(1));
                            Assert.That(cave[0].Name, Is.EqualTo("Cave troll"));
                        }
                    }

                    public class AmbushTests
                    {
                        private Creature _ayla = null!;
                        private Creature _troll = null!;
                        private Ambush _ambush = null!;

                        [SetUp]
                        public void StartTheAmbush()
                        {
                            _ayla = new Creature("Ayla", new Health(120));
                            _troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());
                            _ambush = new Ambush(_ayla, new List<Creature> { _troll, bat });
                        }

                        [Test]
                        public void A_firebrand_sets_a_walking_foe_alight()
                        {
                            _ambush.Firebrand();

                            Assert.That(_troll.Has<Burning>(), Is.True);
                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(84));
                        }

                        [Test]
                        public void Every_foe_bites_after_the_hero_acts()
                        {
                            _ambush.Strike();

                            Assert.That(_ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void Regeneration_heals_what_a_strike_took()
                        {
                            _ambush.Strike();

                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(81));
                        }

                        [Test]
                        public void The_ambush_is_over_when_every_foe_has_fallen()
                        {
                            Ambush ambush = new Ambush(_ayla, new List<Creature> { new Creature("Cellar rat", new Health(10)) });

                            List<string> log = ambush.Strike();

                            Assert.That(ambush.IsOver, Is.True);
                            Assert.That(log[log.Count - 1], Is.EqualTo("The cave falls quiet. Ayla has won."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }

                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 111/120.
                    Ember bat bites Ayla for 4: 107/120.
                    Cave troll burns for 6: 84/90.
                    Ayla 107/120 | Cave troll 84/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 69/90.
                    Cave troll bites Ayla for 9: 98/120.
                    Ember bat bites Ayla for 4: 94/120.
                    Cave troll burns for 6: 63/90.
                    Ayla 94/120 | Cave troll 63/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 48/90.
                    Cave troll bites Ayla for 9: 85/120.
                    Ember bat bites Ayla for 4: 81/120.
                    Cave troll burns for 6: 42/90.
                    Cave troll stops burning.
                    Cave troll regenerates 6: 48/90.
                    Ayla 81/120 | Cave troll 48/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 72/120.
                    Ember bat bites Ayla for 4: 68/120.
                    Cave troll burns for 6: 42/90.
                    Ayla 68/120 | Cave troll 42/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 27/90.
                    Cave troll bites Ayla for 9: 59/120.
                    Ember bat bites Ayla for 4: 55/120.
                    Cave troll burns for 6: 21/90.
                    Ayla 55/120 | Cave troll 21/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 6/90.
                    Cave troll bites Ayla for 9: 46/120.
                    Ember bat bites Ayla for 4: 42/120.
                    Cave troll burns for 6: 0/90.
                    Cave troll stops burning.
                    Cave troll falls.
                    Ayla 42/120 | Ember bat 25/25
                    Ember bat flits above the flames.
                    Ember bat bites Ayla for 4: 38/120.
                    Ayla 38/120 | Ember bat 25/25
                    Ayla strikes Ember bat for 15: 10/25.
                    Ember bat bites Ayla for 4: 34/120.
                    Ayla 34/120 | Ember bat 10/25
                    Ayla strikes Ember bat for 15: 0/25.
                    Ember bat falls.
                    The cave falls quiet. Ayla has won.
                    """,
                Input = ["f", "s", "s", "f", "s", "s", "f", "s", "s"],
                MustContain = ["using Sharpen.Engine.InputSystem;", "public class AmbushKeys : MonoBehaviour", "Keyboard.current", "CreatureFactory.Build(row)", "enabled = false;"],
                MustNotContain = ["using NUnit.Framework;", "Debug.Log(\"Ayla"],
                Hint = "Keep `private Ambush? _ambush;` and return early from Update while it, or the keyboard, is null. Passing the ambush into Show saves checking it for null again there.",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    AmbushKeys ambush = new GameObject("Ambush").AddComponent<AmbushKeys>();
                    ambush.Monsters =
                    [
                        new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 },
                        new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true },
                    ];
                    Application.Run();

                    public class AmbushKeys : MonoBehaviour
                    {
                        public List<MonsterRow> Monsters = new List<MonsterRow>();
                        public int HeroHealth = 120;

                        private Ambush? _ambush;

                        void Start()
                        {
                            List<Creature> foes = new List<Creature>();
                            foreach (MonsterRow row in Monsters)
                            {
                                foes.Add(CreatureFactory.Build(row));
                            }

                            _ambush = new Ambush(new Creature("Ayla", new Health(HeroHealth)), foes);
                            Debug.Log(_ambush.StateLine());
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (_ambush == null || keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.sKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Strike());
                            }
                            else if (keyboard.fKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Firebrand());
                            }
                        }

                        private void Show(Ambush ambush, List<string> lines)
                        {
                            foreach (string line in lines)
                            {
                                Debug.Log(line);
                            }

                            if (ambush.IsOver)
                            {
                                enabled = false;
                                return;
                            }

                            Debug.Log(ambush.StateLine());
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }

                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.9.6.pc1",
                Title = "The creature rules and tests in Emberfall",
                Steps = """
                    1. Close Practice. In File Explorer, open Practice's Assets/Scripts/Rules folder and copy Creature.cs, CreatureParts.cs and TurnSystems.cs, from lessons 6.9.2 and 6.9.4, without their .meta files, since Unity makes new ones. Paste them into Emberfall's Assets/Scripts/Rules. In the same way, copy CreatureTests.cs and TurnSystemsTests.cs from Practice's Assets/Scripts/Tests into Emberfall's Assets/Scripts/Tests.
                    2. Open Emberfall from Unity Hub. Open Assets/Scripts/Rules/MonsterRow.cs, from unit 6.8, and add the three fields of the first block below after its `health` field. Its other fields stay as they are, and the new ones start at 0 and false, so Emberfall's content files still load unchanged.
                    3. Click Assets/Scripts/Rules and make three MonoBehaviour Scripts, CreatureFactory, BiteSystem and Ambush, replacing everything in each with the second, third and fourth files.
                    4. Click Assets/Scripts/Tests and make two C# Test Scripts, CreatureFactoryTests and AmbushTests, with the fifth and sixth files: your step 2 and step 4 tests, as Unity has them. Save everything, switch to Unity, and check the Console window has no red errors.
                    5. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.

                    ```
                    public int bite;
                    public int regeneration;
                    public bool flies;
                    ```

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CreatureFactoryTests
                    {
                        [Test]
                        public void A_row_gives_the_creature_its_name_and_health()
                        {
                            Creature troll = CreatureFactory.Build(new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 });

                            Assert.That(troll.Name, Is.EqualTo("Cave troll"));
                            Assert.That(troll.Get<Health>().Max, Is.EqualTo(90));
                        }

                        [Test]
                        public void Only_the_parts_a_row_asks_for_are_added()
                        {
                            Creature wolf = CreatureFactory.Build(new MonsterRow { name = "Grey wolf", health = 60, bite = 6 });

                            Assert.That(wolf.Has<Bite>(), Is.True);
                            Assert.That(wolf.Has<Regeneration>(), Is.False);
                            Assert.That(wolf.Has<Flying>(), Is.False);
                        }

                        [Test]
                        public void A_row_that_flies_makes_a_flier()
                        {
                            Creature bat = CreatureFactory.Build(new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true });

                            Assert.That(bat.Has<Flying>(), Is.True);
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class AmbushTests
                    {
                        private Creature _ayla;
                        private Creature _troll;
                        private Ambush _ambush;

                        [SetUp]
                        public void StartTheAmbush()
                        {
                            _ayla = new Creature("Ayla", new Health(120));
                            _troll = new Creature("Cave troll", new Health(90), new Bite(9), new Regeneration(6));
                            Creature bat = new Creature("Ember bat", new Health(25), new Bite(4), new Flying());
                            _ambush = new Ambush(_ayla, new List<Creature> { _troll, bat });
                        }

                        [Test]
                        public void A_firebrand_sets_a_walking_foe_alight()
                        {
                            _ambush.Firebrand();

                            Assert.That(_troll.Has<Burning>(), Is.True);
                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(84));
                        }

                        [Test]
                        public void Every_foe_bites_after_the_hero_acts()
                        {
                            _ambush.Strike();

                            Assert.That(_ayla.Get<Health>().Current, Is.EqualTo(107));
                        }

                        [Test]
                        public void Regeneration_heals_what_a_strike_took()
                        {
                            _ambush.Strike();

                            Assert.That(_troll.Get<Health>().Current, Is.EqualTo(81));
                        }

                        [Test]
                        public void The_ambush_is_over_when_every_foe_has_fallen()
                        {
                            Ambush ambush = new Ambush(_ayla, new List<Creature> { new Creature("Cellar rat", new Health(10)) });

                            List<string> log = ambush.Strike();

                            Assert.That(ambush.IsOver, Is.True);
                            Assert.That(log[log.Count - 1], Is.EqualTo("The cave falls quiet. Ayla has won."));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window has no red errors. The EditMode tab lists Emberfall's earlier tests and four new classes, all green: CreatureTests with 5 tests, TurnSystemsTests with 4, CreatureFactoryTests with 3 and AmbushTests with 4.
                    """,
                Troubleshooting = """
                    - Practice has no Creature.cs or TurnSystems.cs: lessons 6.9.2 and 6.9.4's tasks were skipped. Make the files in Emberfall from those tasks' code instead, Creature.cs and CreatureParts.cs from 6.9.2's, then the CreatureParts.cs and TurnSystems.cs of 6.9.4's.
                    - `'MonsterRow' does not contain a definition for 'bite'`, **CS0117** or **CS1061**: step 2 was missed, or the fields went into another class. Add them inside MonsterRow.
                    - `The namespace 'Emberfall.Rules' already contains a definition for 'Creature'`, **CS0101**, or for another class: a file was pasted twice, or Emberfall had a class with that name. Keep one copy.
                    - An AmbushTests test fails: compare Ambush.cs with the fourth file, above all the order of the systems in its constructor.
                    """,
            },
            new PcTask
            {
                Id = "6.9.6.pc2",
                Title = "The Ambush scene",
                Steps = """
                    1. Click Assets/Scripts/Game and make a MonoBehaviour Script called AmbushKeys with the code below: your step 5 script, as Unity has it. Save, switch to Unity, and check the Console window has no red errors.
                    2. In Assets/Scenes, make a new scene called Ambush, and open it. Choose GameObject > Create Empty, rename it Ambush, and add the AmbushKeys script.
                    3. In the Inspector, under Monsters, click + twice. Fill in Element 0 as the cave troll: Name `Cave troll`, Health 90, Bite 9, Regeneration 6. Fill in Element 1 as the ember bat: Name `Ember bat`, Health 25, Bite 4, and tick Flies. Unity may copy one element's values into the next, so check every field. Leave the other fields as they are, and save the scene.
                    4. Make sure Clear on Play is on in the Console window. Press Play, click inside the Game view, and press F, S, S, F, S, S, F, S, S, reading the Console window as you go. Stop.

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;
                    using UnityEngine.InputSystem;

                    public class AmbushKeys : MonoBehaviour
                    {
                        [SerializeField] private List<MonsterRow> _monsters = new List<MonsterRow>();
                        [SerializeField] private int _heroHealth = 120;

                        private Ambush _ambush;

                        void Start()
                        {
                            List<Creature> foes = new List<Creature>();
                            foreach (MonsterRow row in _monsters)
                            {
                                foes.Add(CreatureFactory.Build(row));
                            }

                            _ambush = new Ambush(new Creature("Ayla", new Health(_heroHealth)), foes);
                            Debug.Log(_ambush.StateLine());
                        }

                        void Update()
                        {
                            Keyboard keyboard = Keyboard.current;
                            if (_ambush == null || keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.sKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Strike());
                            }
                            else if (keyboard.fKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Firebrand());
                            }
                        }

                        private void Show(Ambush ambush, List<string> lines)
                        {
                            foreach (string line in lines)
                            {
                                Debug.Log(line);
                            }

                            if (ambush.IsOver)
                            {
                                enabled = false;
                                return;
                            }

                            Debug.Log(ambush.StateLine());
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows the sample run, line for line: from `Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25`, through `Cave troll falls.` after the sixth key and `Ember bat flits above the flames.` after the seventh, to `The cave falls quiet. Ayla has won.` After that, keys do nothing: AmbushKeys has switched itself off, and its tick box in the Inspector is cleared.
                    """,
                Troubleshooting = """
                    - The first line is just `Ayla 120/120`: the Monsters list is empty, or was filled while playing. Fill it in Edit mode and save the scene.
                    - The numbers differ from the sample run: an element has a wrong value, often one Unity copied from the element before. Compare each field with step 3.
                    - Keys do nothing from the start: click inside the Game view first, so it has the keyboard.
                    - `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'`: Emberfall.Game is missing Unity.InputSystem under Assembly Definition References. Add it, as in lesson 5.10.6, and click Apply.
                    """,
            },
            new PcTask
            {
                Id = "6.9.6.pc3",
                Title = "New monsters, no new code",
                Steps = """
                    1. With Play stopped, click Ambush. In Element 0, tick Flies, so the cave troll flies. Save the scene, press Play, and press F, then S a few times. Stop.
                    2. Untick the troll's Flies. Click + under Monsters and fill in Element 2 as a cave spider: Name `Cave spider`, Health 30, Bite 5, with Regeneration 0 and Flies unticked. Save the scene, press Play, press S twice, and stop.
                    3. Look at what you changed: rows in the Inspector, and not a line of code.
                    """,
                Expected = """
                    With the troll flying, F logs `Cave troll flits above the flames.`, and after every strike the troll regenerates 6, because nothing ever sets it alight. With the spider added, the first line lists three foes, `Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25 | Cave spider 30/30`, and each turn has three bites. A monster's parts came from its row each time.
                    """,
                Troubleshooting = """
                    - The spider never bites: its Bite is 0. Set it to 5 in Edit mode.
                    - Nothing changed when you played: the changes were made while playing, and Unity put them back when you stopped. Make them in Edit mode and save the scene.
                    """,
            },
            new PcTask
            {
                Id = "6.9.6.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. Put Ambush's rows back as pc2 had them: untick the troll's Flies if it's still ticked, and leave the spider in if you like. Save the scene.
                    2. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    3. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    4. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add creatures built from parts, component systems and the ambush"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists MonsterRow.cs as modified, and as untracked the six new rules files in Assets/Scripts/Rules (Creature.cs, CreatureParts.cs, TurnSystems.cs, CreatureFactory.cs, BiteSystem.cs and Ambush.cs), the four new test files in Assets/Scripts/Tests, AmbushKeys.cs in Assets/Scripts/Game and Assets/Scenes/Ambush.unity, each with its .meta file. The second lists them all under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A test fails in step 2: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - A file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.9.6.d1",
                Prompt = """
                    Played with F, S, S, F, S, S, F, S, S, the ambush is right until the last turn, where the bat bites back after Ayla's blow has dropped it to 0:

                    ```text
                    Ayla strikes Ember bat for 15: 0/25.
                    Ember bat bites Ayla for 4: 30/120.
                    Ember bat falls.
                    The cave falls quiet. Ayla has won.
                    ```

                    Every rule's test from steps 1 to 3 passes: the mistake is in the order of a turn. Fix it so the run matches step 5's, ending:

                    ```text
                    Ayla strikes Ember bat for 15: 0/25.
                    Ember bat falls.
                    The cave falls quiet. Ayla has won.
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    AmbushKeys ambush = new GameObject("Ambush").AddComponent<AmbushKeys>();
                    ambush.Monsters =
                    [
                        new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 },
                        new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true },
                    ];
                    Application.Run();

                    public class AmbushKeys : MonoBehaviour
                    {
                        public List<MonsterRow> Monsters = new List<MonsterRow>();
                        public int HeroHealth = 120;

                        private Ambush? _ambush;

                        void Start()
                        {
                            List<Creature> foes = new List<Creature>();
                            foreach (MonsterRow row in Monsters)
                            {
                                foes.Add(CreatureFactory.Build(row));
                            }

                            _ambush = new Ambush(new Creature("Ayla", new Health(HeroHealth)), foes);
                            Debug.Log(_ambush.StateLine());
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (_ambush == null || keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.sKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Strike());
                            }
                            else if (keyboard.fKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Firebrand());
                            }
                        }

                        private void Show(Ambush ambush, List<string> lines)
                        {
                            foreach (string line in lines)
                            {
                                Debug.Log(line);
                            }

                            if (ambush.IsOver)
                            {
                                enabled = false;
                                return;
                            }

                            Debug.Log(ambush.StateLine());
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }

                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla 120/120 | Cave troll 90/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 111/120.
                    Ember bat bites Ayla for 4: 107/120.
                    Cave troll burns for 6: 84/90.
                    Ayla 107/120 | Cave troll 84/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 69/90.
                    Cave troll bites Ayla for 9: 98/120.
                    Ember bat bites Ayla for 4: 94/120.
                    Cave troll burns for 6: 63/90.
                    Ayla 94/120 | Cave troll 63/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 48/90.
                    Cave troll bites Ayla for 9: 85/120.
                    Ember bat bites Ayla for 4: 81/120.
                    Cave troll burns for 6: 42/90.
                    Cave troll stops burning.
                    Cave troll regenerates 6: 48/90.
                    Ayla 81/120 | Cave troll 48/90 | Ember bat 25/25
                    Ayla sets Cave troll alight.
                    Cave troll bites Ayla for 9: 72/120.
                    Ember bat bites Ayla for 4: 68/120.
                    Cave troll burns for 6: 42/90.
                    Ayla 68/120 | Cave troll 42/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 27/90.
                    Cave troll bites Ayla for 9: 59/120.
                    Ember bat bites Ayla for 4: 55/120.
                    Cave troll burns for 6: 21/90.
                    Ayla 55/120 | Cave troll 21/90, burning | Ember bat 25/25
                    Ayla strikes Cave troll for 15: 6/90.
                    Cave troll bites Ayla for 9: 46/120.
                    Ember bat bites Ayla for 4: 42/120.
                    Cave troll burns for 6: 0/90.
                    Cave troll stops burning.
                    Cave troll falls.
                    Ayla 42/120 | Ember bat 25/25
                    Ember bat flits above the flames.
                    Ember bat bites Ayla for 4: 38/120.
                    Ayla 38/120 | Ember bat 25/25
                    Ayla strikes Ember bat for 15: 10/25.
                    Ember bat bites Ayla for 4: 34/120.
                    Ayla 34/120 | Ember bat 10/25
                    Ayla strikes Ember bat for 15: 0/25.
                    Ember bat falls.
                    The cave falls quiet. Ayla has won.
                    """,
                Input = ["f", "s", "s", "f", "s", "s", "f", "s", "s"],
                Hint = "Look at the systems Ambush's constructor puts in its TurnSystems. Which one should clear away a foe that Ayla's blow dropped, before anything else in the turn happens?",
                Solution = """
                    // Emberfall: a monster built from parts
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    AmbushKeys ambush = new GameObject("Ambush").AddComponent<AmbushKeys>();
                    ambush.Monsters =
                    [
                        new MonsterRow { name = "Cave troll", health = 90, bite = 9, regeneration = 6 },
                        new MonsterRow { name = "Ember bat", health = 25, bite = 4, flies = true },
                    ];
                    Application.Run();

                    public class AmbushKeys : MonoBehaviour
                    {
                        public List<MonsterRow> Monsters = new List<MonsterRow>();
                        public int HeroHealth = 120;

                        private Ambush? _ambush;

                        void Start()
                        {
                            List<Creature> foes = new List<Creature>();
                            foreach (MonsterRow row in Monsters)
                            {
                                foes.Add(CreatureFactory.Build(row));
                            }

                            _ambush = new Ambush(new Creature("Ayla", new Health(HeroHealth)), foes);
                            Debug.Log(_ambush.StateLine());
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (_ambush == null || keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.sKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Strike());
                            }
                            else if (keyboard.fKey.wasPressedThisFrame)
                            {
                                Show(_ambush, _ambush.Firebrand());
                            }
                        }

                        private void Show(Ambush ambush, List<string> lines)
                        {
                            foreach (string line in lines)
                            {
                                Debug.Log(line);
                            }

                            if (ambush.IsOver)
                            {
                                enabled = false;
                                return;
                            }

                            Debug.Log(ambush.StateLine());
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IPart
                        {
                            string Describe();
                        }

                        public class Creature
                        {
                            private readonly List<IPart> _parts = new List<IPart>();

                            public Creature(string name, params IPart[] parts)
                            {
                                Name = name;
                                _parts.AddRange(parts);
                            }

                            public string Name { get; }

                            public void Add(IPart part) => _parts.Add(part);

                            public bool Has<T>() where T : IPart => _parts.Any(part => part is T);

                            public T Get<T>() where T : IPart
                            {
                                foreach (IPart part in _parts)
                                {
                                    if (part is T found)
                                    {
                                        return found;
                                    }
                                }

                                throw new InvalidOperationException($"{Name} has no {typeof(T).Name}.");
                            }

                            public void Remove<T>() where T : IPart => _parts.RemoveAll(part => part is T);

                            public string Describe() => $"{Name}: {string.Join(", ", _parts.Select(part => part.Describe()))}";
                        }

                        public class Health : IPart
                        {
                            public Health(int max)
                            {
                                Max = max;
                                Current = max;
                            }

                            public int Max { get; }

                            public int Current { get; private set; }

                            public void TakeDamage(int amount) => Current = Math.Max(0, Current - amount);

                            public void Heal(int amount) => Current = Math.Min(Max, Current + amount);

                            public string Describe() => $"{Current}/{Max} health";
                        }

                        public class Bite : IPart
                        {
                            public Bite(int damage)
                            {
                                Damage = damage;
                            }

                            public int Damage { get; }

                            public string Describe() => $"bites for {Damage}";
                        }

                        public class Flying : IPart
                        {
                            public string Describe() => "flies";
                        }

                        public class Regeneration : IPart
                        {
                            public Regeneration(int perTurn)
                            {
                                PerTurn = perTurn;
                            }

                            public int PerTurn { get; }

                            public string Describe() => $"regenerates {PerTurn} a turn";
                        }

                        public class Burning : IPart
                        {
                            public Burning(int damage, int turns)
                            {
                                Damage = damage;
                                TurnsLeft = turns;
                            }

                            public int Damage { get; }

                            public int TurnsLeft { get; private set; }

                            public void PassTurn() => TurnsLeft--;

                            public string Describe() => $"burning ({Damage} a turn)";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int health;
                            public int bite;
                            public int regeneration;
                            public bool flies;
                        }

                        public static class CreatureFactory
                        {
                            public static Creature Build(MonsterRow row)
                            {
                                Creature creature = new Creature(row.name, new Health(row.health));
                                if (row.bite > 0)
                                {
                                    creature.Add(new Bite(row.bite));
                                }

                                if (row.regeneration > 0)
                                {
                                    creature.Add(new Regeneration(row.regeneration));
                                }

                                if (row.flies)
                                {
                                    creature.Add(new Flying());
                                }

                                return creature;
                            }
                        }

                        public interface ITurnSystem
                        {
                            void Run(List<Creature> creatures, List<string> log);
                        }

                        public class BurningSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Burning>() || !creature.Has<Health>())
                                    {
                                        continue;
                                    }

                                    Burning burning = creature.Get<Burning>();
                                    Health health = creature.Get<Health>();
                                    health.TakeDamage(burning.Damage);
                                    burning.PassTurn();
                                    log.Add($"{creature.Name} burns for {burning.Damage}: {health.Current}/{health.Max}.");
                                    if (burning.TurnsLeft == 0)
                                    {
                                        creature.Remove<Burning>();
                                        log.Add($"{creature.Name} stops burning.");
                                    }
                                }
                            }
                        }

                        public class RegenerationSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (!creature.Has<Regeneration>() || !creature.Has<Health>() || creature.Has<Burning>())
                                    {
                                        continue;
                                    }

                                    Health health = creature.Get<Health>();
                                    if (health.Current == 0 || health.Current == health.Max)
                                    {
                                        continue;
                                    }

                                    int before = health.Current;
                                    health.Heal(creature.Get<Regeneration>().PerTurn);
                                    log.Add($"{creature.Name} regenerates {health.Current - before}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class FallenSystem : ITurnSystem
                        {
                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                foreach (Creature creature in creatures)
                                {
                                    if (IsFallen(creature))
                                    {
                                        log.Add($"{creature.Name} falls.");
                                    }
                                }

                                creatures.RemoveAll(IsFallen);
                            }

                            private static bool IsFallen(Creature creature) => creature.Has<Health>() && creature.Get<Health>().Current == 0;
                        }

                        public class BiteSystem : ITurnSystem
                        {
                            private readonly Creature _target;

                            public BiteSystem(Creature target)
                            {
                                _target = target;
                            }

                            public void Run(List<Creature> creatures, List<string> log)
                            {
                                Health health = _target.Get<Health>();
                                foreach (Creature creature in creatures)
                                {
                                    if (health.Current == 0)
                                    {
                                        return;
                                    }

                                    if (!creature.Has<Bite>())
                                    {
                                        continue;
                                    }

                                    int damage = creature.Get<Bite>().Damage;
                                    health.TakeDamage(damage);
                                    log.Add($"{creature.Name} bites {_target.Name} for {damage}: {health.Current}/{health.Max}.");
                                }
                            }
                        }

                        public class TurnSystems
                        {
                            private readonly List<ITurnSystem> _systems = new List<ITurnSystem>();

                            public TurnSystems(params ITurnSystem[] systems)
                            {
                                _systems.AddRange(systems);
                            }

                            public List<string> RunTurn(List<Creature> creatures)
                            {
                                List<string> log = new List<string>();
                                foreach (ITurnSystem system in _systems)
                                {
                                    system.Run(creatures, log);
                                }

                                return log;
                            }
                        }

                        public class Ambush
                        {
                            public const int StrikeDamage = 15;
                            public const int FireDamage = 6;
                            public const int FireTurns = 3;

                            private readonly Creature _hero;
                            private readonly List<Creature> _foes;
                            private readonly TurnSystems _systems;

                            public Ambush(Creature hero, List<Creature> foes)
                            {
                                _hero = hero;
                                _foes = foes;
                                _systems = new TurnSystems(new FallenSystem(), new BiteSystem(hero), new BurningSystem(), new RegenerationSystem(), new FallenSystem());
                            }

                            public bool IsOver => _foes.Count == 0 || _hero.Get<Health>().Current == 0;

                            public string StateLine()
                            {
                                List<string> statuses = new List<string> { Status(_hero) };
                                foreach (Creature foe in _foes)
                                {
                                    statuses.Add(Status(foe));
                                }

                                return string.Join(" | ", statuses);
                            }

                            public List<string> Strike()
                            {
                                Creature target = Target();
                                Health health = target.Get<Health>();
                                health.TakeDamage(StrikeDamage);
                                return Turn($"{_hero.Name} strikes {target.Name} for {StrikeDamage}: {health.Current}/{health.Max}.");
                            }

                            public List<string> Firebrand()
                            {
                                Creature target = Target();
                                if (target.Has<Flying>())
                                {
                                    return Turn($"{target.Name} flits above the flames.");
                                }

                                target.Remove<Burning>();
                                target.Add(new Burning(FireDamage, FireTurns));
                                return Turn($"{_hero.Name} sets {target.Name} alight.");
                            }

                            private Creature Target()
                            {
                                if (IsOver)
                                {
                                    throw new InvalidOperationException("The ambush is over.");
                                }

                                return _foes[0];
                            }

                            private List<string> Turn(string heroLine)
                            {
                                List<string> log = new List<string> { heroLine };
                                log.AddRange(_systems.RunTurn(_foes));
                                if (_foes.Count == 0)
                                {
                                    log.Add($"The cave falls quiet. {_hero.Name} has won.");
                                }
                                else if (_hero.Get<Health>().Current == 0)
                                {
                                    log.Add($"{_hero.Name} falls. The ambush has won.");
                                }

                                return log;
                            }

                            private static string Status(Creature creature)
                            {
                                Health health = creature.Get<Health>();
                                string burning = creature.Has<Burning>() ? ", burning" : "";
                                return $"{creature.Name} {health.Current}/{health.Max}{burning}";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the ambush run FallenSystem both first and last in a turn?",
                null,
                ["First so a foe Ayla's blow dropped can't bite back, last so a foe the flames finished leaves before the state line", "Running it twice makes the fallen fall faster", "The first run marks the fallen and the second removes them", "It doesn't matter: once would give the same run"],
                0,
                "Without the first run, a foe at 0 still bites; the step's debug drill shows exactly that. The order of a turn is one line in Ambush's constructor."),
            new QuizQuestion(
                "Where do a monster's parts come from in the finished project?",
                null,
                ["Its MonsterRow: CreatureFactory adds a part for each field that asks for one", "A class for each monster, such as CaveTroll", "AmbushKeys adds them in Update", "The systems add them on the first turn"],
                0,
                "The rows are data, so a new monster, or a troll that flies, is a change to a row in the Inspector, not to code."),
            new QuizQuestion(
                "What does AmbushKeys do?",
                null,
                ["Reads keys, hands them to the Ambush rules, and logs the lines it's given", "Works out the damage of each blow", "Runs each component system itself", "Decides which foes have fallen"],
                0,
                "It's a humble object: every rule is in plain C#, tested in steps 1 to 4, and the script only connects them to Unity."),
            new QuizQuestion(
                "Ayla wields her firebrand at the ember bat. What happens?",
                null,
                ["The bat flits above the flames, and the turn goes on", "The bat catches fire", "Nothing: the turn is skipped", "The game stops with an exception"],
                0,
                "Firebrand checks `Has<Flying>()` before setting anything alight. The systems still run, so the bat still bites."),
            new QuizQuestion(
                "Why did steps 1 to 4 end in tests rather than a program?",
                null,
                ["They're rules, so tests check them without a scene, frames or keys", "Sharpen can't run programs with classes in them", "Unity only accepts code that has tests", "Tests run faster than programs"],
                0,
                "Each layer was proved before the next was built, so step 5's script had nothing left to get wrong but its keys and logs."),
        ],
        RecapCards =
        [
            new RecapCard("6.9.6.c1", "What happens in one turn of the ambush?", "Ayla strikes or wields her firebrand, then the systems run in order: the fallen leave, the foes bite, flames burn, regeneration heals the unburnt, and the fallen leave again."),
            new RecapCard("6.9.6.c2", "How does a designer make a new monster in the finished project?", "By adding a row in the Inspector, with its name, health, bite, regeneration and whether it flies. CreatureFactory turns the row into parts."),
            new RecapCard("6.9.6.c3", "Why is AmbushKeys so short?", "It's a humble object: it reads keys, passes them to the tested Ambush rules, logs their lines, and switches itself off when the ambush is over."),
        ],
    };
}
