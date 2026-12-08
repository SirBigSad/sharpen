namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.7, Events: how one part of a game is told that something happened in another. The event keyword and the
/// observer pattern; declaring and raising an event, with details as an Action's parameters or a delegate type of your
/// own; subscribing and unsubscribing with += and -=, and why a lambda must be kept in a variable to come off again;
/// .NET's EventHandler with sender and EventArgs, then EventHandler&lt;T&gt; with a details class derived from EventArgs;
/// the memory leaks a forgotten subscriber causes, and the clean-up that prevents them; and add and remove accessors
/// written by hand, ending with achievements that listen. It's for someone who has finished Parts 1 and 2 and units 3.1
/// to 3.6. Events are themed on the game (a monster dying, gold changing, a quest finished), not on app windows: Unity's
/// events come in Part 6, and LINQ in unit 3.8. Every program prints the same thing on every run.
/// </summary>
internal static class Unit_3_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        EventsTellingOthers(),
        DeclaringAndRaisingAnEvent(),
        SubscribingAndUnsubscribing(),
        EventHandlerAndEventArgs(),
        SendingDetailsWithEventHandlerOfT(),
        EventMemoryLeaks(),
        CustomEventAccessors(),
        ProjectAchievementsThatListen(),
    ];

    private static LessonContent EventsTellingOthers() => new()
    {
        LessonId = "3.7.1",
        Concept = """
            When a wolf dies in a game, it isn't only the wolf's business. The quest log wants to count it, the bounty board wants to cross it off, and the loot table wants to drop a pelt. Unit 3.5 gave you a way for one part of a program to hand another a method to call later. An **event** is a member that lets other code be told when something happens, such as a monster dying.

            **Why you'd want it.** Without events, there are two ways for the rest of the game to find out that the wolf has died, and both are poor:

            - Every part of the game checks the wolf on every turn: is it dead yet? That's **polling**: checking something again and again to see whether it has changed. The answer is nearly always no, and every part has to know about every monster.
            - The wolf keeps a public delegate field, a multicast one like lesson 3.5.7's, and each part adds its method with `+=`. That works, but a public field lets any code do anything with it: call it while the wolf is still alive, or write `=` where it meant `+=` and wipe out everyone else's methods.

            An event is the second way with the danger taken out: a delegate the monster keeps, which other code can add its methods to and take them off, but which only the monster can call. Building a program this way has a name, the **observer pattern**: a design where objects sign up to be told about a change, instead of checking for it again and again.

            Think of the bell above an inn's door. The innkeeper doesn't stare at the door all day: she listens for the bell. Anyone in the inn can listen for it, but only the door rings it. A guest can't ring it from their table to fool her.

            **The smallest program with an event:**

            ```
            Monster wolf = new("Wolf", 12);
            wolf.Died += () => Console.WriteLine("The bounty board crosses off a wolf.");

            wolf.TakeDamage(5);
            wolf.TakeDamage(9);

            class Monster(string name, int health)
            {
                public int Health { get; private set; } = health;

                public event Action? Died;

                public void TakeDamage(int damage)
                {
                    Health = Math.Max(0, Health - damage);
                    Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                    if (Health == 0)
                    {
                        Died?.Invoke();
                    }
                }
            }
            ```

            ```text
            The Wolf takes 5 damage. Health: 7.
            The Wolf takes 9 damage. Health: 0.
            The bounty board crosses off a wolf.
            ```

            **Piece by piece:**

            - `public event Action? Died;` declares the event. It looks like a delegate field with the keyword `event` in front. Its delegate type is Action, so the methods it holds take nothing and give back nothing. The ? says it starts as null, with no methods in it yet.
            - Inside the class, Died works just like the multicast delegates of lesson 3.5.7. `Died?.Invoke()` calls every method it holds, in the order they were added, or does nothing at all if there are none (lesson 3.5.2).
            - The monster calls it only when the thing really happens: when its health reaches 0. The first hit leaves the wolf standing, so nobody hears anything.
            - Outside the class, `wolf.Died += ...` adds a method, here a lambda (lesson 3.6.1). The monster doesn't know who added it, or what it does.

            **What event takes away.** Outside its class, an event can only appear on the left of `+=` and `-=`. That's the whole difference from a public delegate field, and it's the point. Code outside can add and take off its own methods, but it can't call the event, can't replace everything in it with `=`, and can't even ask whether it's null. Only the monster decides when the monster has died.

            **The rules:**

            1. Declare an event like a delegate field, with event in front: `public event Action? Died;`.
            2. Make its type nullable, because no method has been added at first.
            3. Inside its class, call it with `?.Invoke()`, at the moment the thing happens.
            4. Outside its class, the only things you can do with it are `+=` and `-=`.
            5. The class with the event doesn't know who's listening, or what they'll do.

            **Common mistakes:**

            - Calling the event from outside its class: `wolf.Died?.Invoke();` is **CS0070**, The event 'Monster.Died' can only appear on the left hand side of += or -= (except when used from within the type 'Monster').
            - Using `=` from outside: `wolf.Died = Cheer;` is **CS0070** too, which is exactly the protection you want.
            - Leaving out the ?: `public event Action Died;` gets warning **CS8618**, which says it must hold a value when the constructor finishes, and suggests declaring it as nullable.
            - Calling it as `Died()`, without ?., when nothing has been added. Died is null, so the program stops with a NullReferenceException, after warning **CS8602**.
            """,
        UnderTheHood = """
            **What event writes for you.** From `public event Action? Died;`, the compiler makes three things: a private delegate field that holds the methods, and two small methods called add and remove, which are what `+=` and `-=` use from outside. Inside the class, the name Died means the field itself, which is why the monster can call it. Outside, the field is private, so there's nothing to call: only add and remove can be reached. Lesson 3.7.7 writes add and remove by hand.

            **Still a multicast delegate.** The hidden field holds an ordinary multicast delegate, so everything from lesson 3.5.7 still holds: the methods are called one after another, in the order they were added, a method added twice is called twice, and if one of them stops the program with an exception, the ones after it never run.

            **Less coupling.** The monster's code mentions no bounty board, quest log or loot table, so they can change, come and go without the monster changing at all. That's low **coupling** (lesson 2.19.5): the monster says what happened, and each listener decides what it means to them. Game engines lean on this to keep a game's systems apart, and Unity is no exception, as Part 6 shows.

            **A famous pattern.** The observer pattern is one of the 23 designs in the book Design Patterns, published in 1994, which gave many of them the names programmers still use. C# has had it built in, with the event keyword, since its first version.
            """,
        Words =
        [
            new GlossaryWord("polling", "Checking something again and again to see whether it has changed, instead of being told when it does."),
        ],
        Examples =
        [
            new WorkedExample(
                "One death, two listeners",
                """
                Monster wolf = new("Wolf", 12);
                wolf.Died += () => Console.WriteLine("Bounty board: one wolf crossed off.");
                wolf.Died += () => Console.WriteLine("Log: the wolf is dead.");

                wolf.TakeDamage(5);
                wolf.TakeDamage(9);

                class Monster(string name, int health)
                {
                    public int Health { get; private set; } = health;

                    public event Action? Died;

                    public void TakeDamage(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                        if (Health == 0)
                        {
                            Died?.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Wolf takes 5 damage. Health: 7.
                The Wolf takes 9 damage. Health: 0.
                Bounty board: one wolf crossed off.
                Log: the wolf is dead.
                ```

                Two lambdas are added to Died before the fight. The first hit takes the wolf from 12 to 7, so TakeDamage doesn't call the event. The second would take it to -2, which Math.Max turns into 0, so TakeDamage calls `Died?.Invoke()`, and both lambdas run, in the order they were added.

                Notice what the Monster class doesn't say: nothing in it mentions a bounty board or a log. They signed up from outside.

                **Try this:** add a third listener that prints `Loot: a grey pelt.`, and see where its line appears.
                """),
            new WorkedExample(
                "What a public field lets through",
                """
                Chest chest = new();
                chest.Opened += () => Console.WriteLine("Quest log: you found the old chest.");
                chest.Opened += () => Console.WriteLine("Achievement: Treasure hunter.");

                chest.Opened = () => Console.WriteLine("A goblin's note: this chest is mine.");
                chest.Opened?.Invoke();

                class Chest
                {
                    public Action? Opened;

                    public void Open()
                    {
                        Console.WriteLine("The lid creaks open.");
                        Opened?.Invoke();
                    }
                }
                """,
                """
                This prints just one line:

                ```text
                A goblin's note: this chest is mine.
                ```

                Here Opened is a public delegate field, with no event keyword, and the code outside makes two mistakes that nothing stops. The `=` replaces the whole delegate, so the quest log and the achievement are gone. Then `chest.Opened?.Invoke()` calls it from outside, although nobody opened the chest: Open was never called.

                **Try this:** put event in front of `Action? Opened;`. Both mistakes become error CS0070. Delete those two lines and call `chest.Open();` instead, and the lid creaks open, followed by both listeners.
                """),
            new WorkedExample(
                "Told, not checking",
                """
                int slain = 0;
                Monster[] pack = [new("Grey wolf", 6), new("Black wolf", 8)];

                foreach (Monster wolf in pack)
                {
                    wolf.Died += () => slain++;
                }

                pack[0].TakeDamage(6);
                pack[1].TakeDamage(4);
                pack[1].TakeDamage(4);
                Console.WriteLine($"Wolves slain: {slain} of {pack.Length}");

                class Monster(string name, int health)
                {
                    public int Health { get; private set; } = health;

                    public event Action? Died;

                    public void TakeDamage(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                        if (Health == 0)
                        {
                            Died?.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey wolf takes 6 damage. Health: 0.
                The Black wolf takes 4 damage. Health: 4.
                The Black wolf takes 4 damage. Health: 0.
                Wolves slain: 2 of 2
                ```

                Each wolf gets a lambda that adds 1 to slain, a captured variable (lesson 3.6.6). Nothing in the program loops over the wolves asking whether they're dead: the count goes up because each wolf says so, at the moment it dies. That's the observer pattern instead of polling.

                **Try this:** add a third wolf to the pack, and hit it hard enough to kill it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Rat rat = new();
                rat.Died += () => Console.WriteLine("Squeak!");
                rat.Hit(4);
                rat.Hit(4);
                Console.WriteLine($"Health: {rat.Health}");

                class Rat
                {
                    public int Health { get; private set; } = 10;

                    public event Action? Died;

                    public void Hit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        if (Health == 0)
                        {
                            Died?.Invoke();
                        }
                    }
                }
                """,
                "What does this print?",
                ["Only Health: 2", "Squeak!, then Health: 2", "Squeak! twice, then Health: 2", "Squeak!, then Health: 0"],
                0,
                "Two hits of 4 take the rat from 10 to 2. Its health never reaches 0, so Died is never called, and the lambda never runs."),
            new PredictQuestion(
                """
                Rat rat = new();
                rat.Died += Squeak;
                rat.Died -= Squeak;
                rat.Died?.Invoke();
                rat.Hit(10);

                void Squeak() => Console.WriteLine("Squeak!");

                class Rat
                {
                    public int Health { get; private set; } = 10;

                    public event Action? Died;

                    public void Hit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        if (Health == 0)
                        {
                            Died?.Invoke();
                        }
                    }
                }
                """,
                "Which line doesn't compile?",
                ["rat.Died?.Invoke();", "rat.Died += Squeak;", "rat.Died -= Squeak;", "rat.Hit(10);"],
                0,
                "Outside its class, an event can only appear on the left of += and -=. Calling it from outside is CS0070. Calling Hit is fine: Hit is a method, and it calls the event from inside."),
            new PredictQuestion(
                """
                Bell bell = new();
                bell.Rang += () => Console.Write("A");
                bell.Rang += () => Console.Write("B");
                bell.Rang += () => Console.Write("A");
                bell.Ring();

                class Bell
                {
                    public event Action? Rang;

                    public void Ring() => Rang?.Invoke();
                }
                """,
                "What does this print?",
                ["ABA", "AB", "BA", "AAB"],
                0,
                "An event holds a multicast delegate, so every method added is called, in the order it was added. Two different lambdas that both print A are two methods, so A appears twice."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A chest that tells",
                Prompt = """
                    Write a class `Chest` with an event `public event Action? Opened;` and a method `Open()` that prints `The lid creaks open.` and then calls the event. Outside the class, make a chest, add a lambda to Opened that prints `Quest log: you found the chest.`, and open it:

                    ```text
                    The lid creaks open.
                    Quest log: you found the chest.
                    ```
                    """,
                ExpectedOutput = "The lid creaks open.\nQuest log: you found the chest.",
                MustContain = ["public event Action? Opened;", "Opened?.Invoke()", ".Opened += "],
                Hint = "Copy the shape of the smallest program: the event is a line in the class, and Open prints first, then calls Opened?.Invoke(). Outside, chest.Opened += () => ...; adds the lambda.",
                Solution = """
                    Chest chest = new();
                    chest.Opened += () => Console.WriteLine("Quest log: you found the chest.");
                    chest.Open();

                    class Chest
                    {
                        public event Action? Opened;

                        public void Open()
                        {
                            Console.WriteLine("The lid creaks open.");
                            Opened?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Only the bell may ring",
                Prompt = """
                    This alarm bell keeps its listeners in a public delegate field, and the code outside rings it without anyone touching the bell, so the guards come running twice. Make Rang an event, then delete the line outside that the compiler now refuses, so it prints:

                    ```text
                    Clang! The alarm bell rings.
                    The guards come running.
                    ```
                    """,
                StarterCode = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");

                    bell.Rang?.Invoke();
                    bell.Ring();

                    class Bell
                    {
                        public Action? Rang;

                        public void Ring()
                        {
                            Console.WriteLine("Clang! The alarm bell rings.");
                            Rang?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Clang! The alarm bell rings.\nThe guards come running.",
                MustContain = ["public event Action? Rang;"],
                MustNotContain = ["bell.Rang?.Invoke()", "bell.Rang()", "bell.Rang ="],
                Hint = "Put event between public and Action. The compiler then reports CS0070 on the line that calls Rang from outside the class: that's the line to delete.",
                Solution = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");

                    bell.Ring();

                    class Bell
                    {
                        public event Action? Rang;

                        public void Ring()
                        {
                            Console.WriteLine("Clang! The alarm bell rings.");
                            Rang?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The slime's last moment",
                Prompt = """
                    Write a class `Slime(int health)` with a property `Health` that starts at the health it's given, an event `Died` (an Action), and a method `Hit(int damage)`. Hit takes the damage off, never going below 0, prints `The slime has N health.`, and calls Died when the health reaches 0.

                    Make a slime with 10 health, add three listeners to Died, in this order, then hit it for 4 and then for 8:

                    ```text
                    The slime has 6 health.
                    The slime has 0 health.
                    Log: the slime bursts.
                    Loot: 2 gold.
                    Bounty: 1 of 3 slimes.
                    ```
                    """,
                ExpectedOutput = "The slime has 6 health.\nThe slime has 0 health.\nLog: the slime bursts.\nLoot: 2 gold.\nBounty: 1 of 3 slimes.",
                MustContain = ["class Slime(int health)", "public event Action? Died;", "Died?.Invoke()"],
                Hint = "The property starts from the primary constructor: public int Health { get; private set; } = health;. Math.Max(0, Health - damage) keeps it at 0 or above. Call Died only inside if (Health == 0).",
                Solution = """
                    Slime slime = new(10);
                    slime.Died += () => Console.WriteLine("Log: the slime bursts.");
                    slime.Died += () => Console.WriteLine("Loot: 2 gold.");
                    slime.Died += () => Console.WriteLine("Bounty: 1 of 3 slimes.");

                    slime.Hit(4);
                    slime.Hit(8);

                    class Slime(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void Hit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The slime has {Health} health.");
                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold from rats",
                Prompt = """
                    Write a class `Rat(string name)` with an event `Died` (an Action) and a method `Squash()` that prints `You squash NAME.` and calls the event.

                    In the program, start with `int gold = 0;` and an array of three rats: `the cellar rat`, `the barn rat` and `the sewer rat`. With a foreach loop, add a lambda to each rat's Died that adds 2 to gold. Then squash the first rat and the third, and print the gold:

                    ```text
                    You squash the cellar rat.
                    You squash the sewer rat.
                    Gold from rats: 4
                    ```
                    """,
                ExpectedOutput = "You squash the cellar rat.\nYou squash the sewer rat.\nGold from rats: 4",
                MustContain = ["public event Action? Died;", "Died?.Invoke()", "foreach (", "gold += 2"],
                MustNotContain = ["Gold from rats: 4"],
                Hint = "Inside the foreach loop, rat.Died += () => gold += 2;. The lambda captures gold (lesson 3.6.6), so every rat's lambda adds to the same variable.",
                Solution = """
                    int gold = 0;
                    Rat[] rats = [new("the cellar rat"), new("the barn rat"), new("the sewer rat")];

                    foreach (Rat rat in rats)
                    {
                        rat.Died += () => gold += 2;
                    }

                    rats[0].Squash();
                    rats[2].Squash();
                    Console.WriteLine($"Gold from rats: {gold}");

                    class Rat(string name)
                    {
                        public event Action? Died;

                        public void Squash()
                        {
                            Console.WriteLine($"You squash {name}.");
                            Died?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a door that opens once",
                Prompt = """
                    Without looking back, write a class `Door` with an event `Opened` (an Action) and a method `Open()`. The first time, Open prints `The door swings open.` and calls the event. After that, it prints `The door is already open.` and doesn't call it again.

                    Add a listener that prints `Cold air rushes in.`, then open the door three times:

                    ```text
                    The door swings open.
                    Cold air rushes in.
                    The door is already open.
                    The door is already open.
                    ```
                    """,
                ExpectedOutput = "The door swings open.\nCold air rushes in.\nThe door is already open.\nThe door is already open.",
                MustContain = ["event Action? Opened;", "Opened?.Invoke()"],
                Hint = "A private bool field remembers whether the door is open. Check it first, and return early if it's already open. Call the event only on the one time the door really opens.",
                Solution = """
                    Door door = new();
                    door.Opened += () => Console.WriteLine("Cold air rushes in.");

                    door.Open();
                    door.Open();
                    door.Open();

                    class Door
                    {
                        private bool isOpen;

                        public event Action? Opened;

                        public void Open()
                        {
                            if (isOpen)
                            {
                                Console.WriteLine("The door is already open.");
                                return;
                            }

                            isOpen = true;
                            Console.WriteLine("The door swings open.");
                            Opened?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A second event: Bloodied",
                Prompt = """
                    This ogre tells the world when it dies. Give it a second event, `Bloodied` (an Action), called the first time its health falls to half its starting health or below, and only that once. In a hit that does both, Bloodied comes before Died. Add a listener to Bloodied that prints `The ogre roars in pain!`, so the program prints:

                    ```text
                    The ogre has 18 health.
                    The ogre has 8 health.
                    The ogre roars in pain!
                    The ogre has 0 health.
                    The ogre crashes to the ground.
                    ```
                    """,
                StarterCode = """
                    Ogre ogre = new(30);
                    ogre.Died += () => Console.WriteLine("The ogre crashes to the ground.");

                    ogre.Hit(12);
                    ogre.Hit(10);
                    ogre.Hit(9);

                    class Ogre(int health)
                    {
                        private readonly int start = health;

                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void Hit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The ogre has {Health} health.");
                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The ogre has 18 health.\nThe ogre has 8 health.\nThe ogre roars in pain!\nThe ogre has 0 health.\nThe ogre crashes to the ground.",
                MustContain = ["public event Action? Bloodied;", "Bloodied?.Invoke()", "ogre.Bloodied += "],
                Hint = "Half the starting health is start / 2. A private bool, bloodied, remembers that the event has been called, so the killing blow doesn't call it a second time. Put the Bloodied check before the Died check.",
                Solution = """
                    Ogre ogre = new(30);
                    ogre.Died += () => Console.WriteLine("The ogre crashes to the ground.");
                    ogre.Bloodied += () => Console.WriteLine("The ogre roars in pain!");

                    ogre.Hit(12);
                    ogre.Hit(10);
                    ogre.Hit(9);

                    class Ogre(int health)
                    {
                        private readonly int start = health;
                        private bool bloodied;

                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public event Action? Bloodied;

                        public void Hit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The ogre has {Health} health.");
                            if (!bloodied && Health <= start / 2)
                            {
                                bloodied = true;
                                Bloodied?.Invoke();
                            }

                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The pack",
                Prompt = """
                    Write a class `Wolf(string name)` with an event `Died` (an Action) and a method `Kill()` that prints `NAME falls.` and calls the event.

                    Make an array of three wolves, `Greyback`, `Nightfang` and `Frostpaw`, and keep a count in `int slain`. With a foreach loop, give each wolf a listener that adds 1 to slain, prints `Wolves slain: N of 3` (using the array's Length), and, once every wolf is slain, prints `The pack is broken!`. Then kill Nightfang, Greyback and Frostpaw, in that order:

                    ```text
                    Nightfang falls.
                    Wolves slain: 1 of 3
                    Greyback falls.
                    Wolves slain: 2 of 3
                    Frostpaw falls.
                    Wolves slain: 3 of 3
                    The pack is broken!
                    ```
                    """,
                ExpectedOutput = "Nightfang falls.\nWolves slain: 1 of 3\nGreyback falls.\nWolves slain: 2 of 3\nFrostpaw falls.\nWolves slain: 3 of 3\nThe pack is broken!",
                MustContain = ["public event Action? Died;", "foreach (", "slain++"],
                MustNotContain = ["Wolves slain: 1", "of 3\""],
                Hint = "The listener needs a few steps, so it's a statement lambda (lesson 3.6.3) in braces, ending with };. It captures slain and the array, so every wolf's listener counts in the same place.",
                Solution = """
                    int slain = 0;
                    Wolf[] pack = [new("Greyback"), new("Nightfang"), new("Frostpaw")];

                    foreach (Wolf wolf in pack)
                    {
                        wolf.Died += () =>
                        {
                            slain++;
                            Console.WriteLine($"Wolves slain: {slain} of {pack.Length}");
                            if (slain == pack.Length)
                            {
                                Console.WriteLine("The pack is broken!");
                            }
                        };
                    }

                    pack[1].Kill();
                    pack[0].Kill();
                    pack[2].Kill();

                    class Wolf(string name)
                    {
                        public event Action? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"{name} falls.");
                            Died?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The torch burns down",
                Prompt = """
                    Exploring a crypt, you can search one room for each turn your torch lasts. Write a class `Torch(int turns)` with a property `TurnsLeft`, an event `WentOut` (an Action) and a method `Burn()`. If the torch is already out, Burn does nothing. Otherwise it takes 1 off TurnsLeft, prints `The torch flickers. Turns left: N.`, and calls WentOut when TurnsLeft reaches 0.

                    In the program, keep `bool dark = false;` and `int rooms = 0;`, and make a torch with 3 turns. Add two listeners to WentOut: one sets dark to true, and one prints `Your torch goes out. It's pitch black.`. Then, while it isn't dark, search the next room: add 1 to rooms, print `You search room N.`, and burn the torch. Finally, print how many rooms you searched.

                    The loop mustn't look at the torch's TurnsLeft: it's told when the light goes.

                    ```text
                    You search room 1.
                    The torch flickers. Turns left: 2.
                    You search room 2.
                    The torch flickers. Turns left: 1.
                    You search room 3.
                    The torch flickers. Turns left: 0.
                    Your torch goes out. It's pitch black.
                    You searched 3 rooms before dark.
                    ```
                    """,
                ExpectedOutput = "You search room 1.\nThe torch flickers. Turns left: 2.\nYou search room 2.\nThe torch flickers. Turns left: 1.\nYou search room 3.\nThe torch flickers. Turns left: 0.\nYour torch goes out. It's pitch black.\nYou searched 3 rooms before dark.",
                MustContain = ["event Action? WentOut;", "WentOut?.Invoke()", "while (!dark)", "dark = true"],
                MustNotContain = ["torch.TurnsLeft", "searched 3 rooms"],
                Hint = "One listener is a lambda whose whole body is an assignment: () => dark = true. The while loop only reads dark; the torch's event changes it from outside the loop.",
                Solution = """
                    bool dark = false;
                    int rooms = 0;

                    Torch torch = new(3);
                    torch.WentOut += () => dark = true;
                    torch.WentOut += () => Console.WriteLine("Your torch goes out. It's pitch black.");

                    while (!dark)
                    {
                        rooms++;
                        Console.WriteLine($"You search room {rooms}.");
                        torch.Burn();
                    }

                    Console.WriteLine($"You searched {rooms} rooms before dark.");

                    class Torch(int turns)
                    {
                        public int TurnsLeft { get; private set; } = turns;

                        public event Action? WentOut;

                        public void Burn()
                        {
                            if (TurnsLeft == 0)
                            {
                                return;
                            }

                            TurnsLeft--;
                            Console.WriteLine($"The torch flickers. Turns left: {TurnsLeft}.");
                            if (TurnsLeft == 0)
                            {
                                WentOut?.Invoke();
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
                Id = "3.7.1.d1",
                Prompt = """
                    This program should print the lines below, but it doesn't compile: error **CS0070**, The event 'Monster.Died' can only appear on the left hand side of += or -= (except when used from within the type 'Monster'). Only the bat may say that it has died. Fix the program so the bat dies the proper way, by taking damage:

                    ```text
                    The Bat takes 4 damage. Health: 0.
                    The bounty board crosses off a bat.
                    ```
                    """,
                BrokenCode = """
                    Monster bat = new("Bat", 4);
                    bat.Died += () => Console.WriteLine("The bounty board crosses off a bat.");

                    bat.Died?.Invoke();

                    class Monster(string name, int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Bat takes 4 damage. Health: 0.\nThe bounty board crosses off a bat.",
                Hint = "Outside the class, Died can only be used with += and -=. Call the method that hurts the bat instead, and let the bat call its own event.",
                Solution = """
                    Monster bat = new("Bat", 4);
                    bat.Died += () => Console.WriteLine("The bounty board crosses off a bat.");

                    bat.TakeDamage(4);

                    class Monster(string name, int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.1.d2",
                Prompt = """
                    This program should print the lines below, but it stops with a NullReferenceException, Object reference not set to an instance of an object. Nobody is listening for the mole's death, and that should be fine. Fix the way the event is called:

                    ```text
                    The Mole takes 3 damage. Health: 0.
                    You win the fight.
                    ```
                    """,
                BrokenCode = """
                    Monster mole = new("Mole", 3);
                    mole.TakeDamage(3);
                    Console.WriteLine("You win the fight.");

                    class Monster(string name, int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                            if (Health == 0)
                            {
                                Died();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Mole takes 3 damage. Health: 0.\nYou win the fight.",
                Hint = "With no methods added, Died is null. The compiler warned about it with CS8602. Which way of calling a delegate does nothing when it's null?",
                Solution = """
                    Monster mole = new("Mole", 3);
                    mole.TakeDamage(3);
                    Console.WriteLine("You win the fight.");

                    class Monster(string name, int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Died;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"The {name} takes {damage} damage. Health: {Health}.");
                            if (Health == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an event?",
                null,
                ["A member that lets other code be told when something happens, and that only its own class can call", "A method that runs by itself on every turn", "A delegate that can only ever hold one method", "A list that checks its items for changes"],
                0,
                "An event is a delegate field with the event keyword in front. Other code adds methods to it, and the class calls them when the thing happens."),
            new QuizQuestion(
                "Outside its class, what can code do with an event?",
                null,
                ["Only += and -=", "Call it, and use = like any delegate field", "Only call it", "Nothing at all"],
                0,
                "Outside code can add its own methods and take them off. It can't call the event, replace its methods with =, or check it for null."),
            new QuizQuestion(
                "What's wrong with this line, written outside the Monster class?",
                "wolf.Died = Cheer;",
                ["It's error CS0070: outside its class, an event allows only += and -=", "Nothing: it adds Cheer to the event", "Cheer needs brackets after it", "It compiles, but it removes every other method"],
                0,
                "With a public delegate field, this would compile and quietly throw away every other method. With an event, the compiler refuses it."),
            new QuizQuestion(
                "Why is the observer pattern better than polling for a monster's death?",
                null,
                ["Listeners are told once, when it happens, instead of asking every turn and needing to know every monster", "Polling can't use if statements", "Polling only works with arrays", "The observer pattern makes monsters die faster"],
                0,
                "Polling asks over and over, and the answer is nearly always no. With an event, the monster tells whoever signed up, at the moment it dies."),
            new QuizQuestion(
                "Why does the type of Died end with a question mark?",
                "public event Action? Died;",
                ["It's null until a method is added, and the ? says so honestly", "An event must be nullable or it won't compile", "So that it can give back a value", "So that code outside can call it"],
                0,
                "No method has been added when the monster is made, so the event holds null. Without the ?, the compiler warns with CS8618: a warning, not an error."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.1.c1", "What is an event?", "A member that lets other code be told when something happens. It's declared like a delegate field with event in front: public event Action? Died;."),
            new RecapCard("3.7.1.c2", "What can code outside the class do with an event?", "Only += and -=. It can't call the event, replace it with =, or check it for null: each of those is CS0070."),
            new RecapCard("3.7.1.c3", "What is the observer pattern?", "A design where objects sign up to be told about a change, instead of checking for it again and again, which is polling."),
            new RecapCard("3.7.1.c4", "How does a class call its own event safely?", "Died?.Invoke(), which calls every method added, in order, or does nothing when none have been."),
        ],
    };

    private static LessonContent DeclaringAndRaisingAnEvent() => new()
    {
        LessonId = "3.7.2",
        Concept = """
            Lesson 3.7.1 showed what an event is for. This lesson is about the two parts the class itself writes: the declaration, and the moment it calls the event. That moment has a word of its own. To **raise** an event is to trigger it, so every method added to it is called. The class that declares an event and raises it is the event's **publisher**: it publishes the news, and others listen for it.

            **Why you'd want it.** "The wolf died" is often not enough. A purse whose gold changes should say how much gold there is now; a troll that's hit should say who hit it and how hard. An event can hand details to every listener, and when and how the publisher raises it decides whether those details can be trusted.

            Think of the town crier. He doesn't just ring his bell: he calls out the news, the same words to everyone in the square, and only once it has really happened. A crier who shouted "the king is here!" before the king arrived would soon be ignored.

            **An event with a detail:**

            ```
            Purse purse = new();
            purse.GoldChanged += gold => Console.WriteLine($"Purse: {gold} gold");

            purse.Earn(5);
            purse.Earn(12);

            class Purse
            {
                public int Gold { get; private set; }

                public event Action<int>? GoldChanged;

                public void Earn(int amount)
                {
                    Gold += amount;
                    GoldChanged?.Invoke(Gold);
                }
            }
            ```

            ```text
            Purse: 5 gold
            Purse: 17 gold
            ```

            **Piece by piece:**

            - `public event Action<int>? GoldChanged;` declares the event: an access modifier, the keyword event, a delegate type, ? and a name. Its delegate type is `Action<int>`, so every listener must take one int.
            - Earn changes the gold first, and then raises the event with `GoldChanged?.Invoke(Gold)`. Raising passes arguments, exactly like calling any delegate (lesson 3.5.2): here, the new total.
            - The listener, `gold => ...`, takes that int as its parameter and prints it.

            **Any delegate type.** The event's delegate type says what details it hands over: Action for none, `Action<int>` for one number, `Action<string, int>` for a name and a number. When a bare `Action<string, int, int>` wouldn't say which int is which, declare a delegate type of your own (lesson 3.5.1), whose parameter names say it: `delegate void PriceChange(string item, int oldPrice, int newPrice);`, then `public event PriceChange? PriceChanged;`. Events almost always use delegate types that return void: with several listeners, an answer given back would only be the last one's (lesson 3.5.7).

            **Naming an event.** Name it with a verb that says when it's raised. Past tense for just after something happened: Died, Opened, GoldChanged, LevelledUp. The -ing form for just before: Dying, Opening. .NET's naming guidelines say not to use Before or After in the name instead.

            **When to raise it:**

            - After the change. Listeners often look back at the publisher, as in `purse.Gold`. Raise before the change, and they see the old value.
            - Only when it really happened. If a spend fails, or a door is already open, or the gold didn't change, don't raise anything. Listeners trust the event.
            - From one place. When several methods can change the gold, give the raising its own method, named On and the event's name, such as `private void OnGoldChanged() => GoldChanged?.Invoke(Gold);`, and call it from each of them. Then none of them can forget, or do it differently.

            Raising an event that nobody is listening to is always safe with `?.Invoke`: it simply does nothing.

            **The rules:**

            1. Declare it: access modifier, event, a delegate type with ?, and a verb for a name.
            2. The delegate type's parameters are the details, and every listener must take them.
            3. Raise it only from inside its class, with `?.Invoke(...)` and the details as arguments.
            4. Make the change first, then raise, and raise only when something really happened.
            5. When several methods raise the same event, put the raising in one method, such as OnGoldChanged.

            **Common mistakes:**

            - Raising before the change. Nothing warns you: listeners just see the old state.
            - Raising when nothing happened, such as after a spend that was refused.
            - A listener that doesn't take the details: `purse.GoldChanged += () => Console.WriteLine("Clink!");` is **CS1593**, Delegate 'Action<int>' does not take 0 arguments. Write `gold => ...`, even if it ignores gold.
            - Raising without the details: `GoldChanged?.Invoke();` doesn't compile, because the int it needs is missing.
            - Raising it from outside the class: **CS0070**, as in lesson 3.7.1.
            """,
        UnderTheHood = """
            **One listener at a time.** Raising an event calls each listener in turn, one after another, and `?.Invoke` doesn't finish until the last one has. So everything the listeners print comes out before the line after the raise runs. A listener that takes a long time holds up the publisher, and one that stops the program with an exception stops the listeners after it, and the publisher too (lesson 3.5.7).

            **Read once.** `GoldChanged?.Invoke(Gold)` reads the hidden field once, checks it for null, and calls the delegate it found. Lesson 3.7.3 shows why that matters when a listener leaves in the middle of a raise.

            **Not even a derived class.** An event can be raised only by the class that declares it. A class derived from Purse (lesson 2.8.2) can add its methods with += like anyone else, but raising Purse's event from it is CS0070 again. So a class meant to be inherited from raises each event from a `protected virtual` method, such as OnGoldChanged, which derived classes can call, or override to add to what happens, calling the base version so the event is still raised.

            **Static events.** An event can be static (unit 2.6), like a field: `public static event Action<int>? DayBroke;` belongs to the class itself, not to any one object, and the class's static methods raise it. It suits news that belongs to the whole game, such as dawn breaking.

            **Raise, not fire.** You'll read that events are "fired" or "triggered" in other places. .NET's own guidelines use the word raise, and so does this course.
            """,
        Words =
        [
            new GlossaryWord("publisher", "The class that declares an event and raises it. Other code listens for its news."),
        ],
        Examples =
        [
            new WorkedExample(
                "Raise only when it happened",
                """
                Purse purse = new();
                purse.GoldChanged += gold => Console.WriteLine($"Purse: {gold} gold");

                purse.Earn(20);
                purse.Spend(8);
                purse.Spend(50);
                purse.Earn(0);

                class Purse
                {
                    public int Gold { get; private set; }

                    public event Action<int>? GoldChanged;

                    public void Earn(int amount)
                    {
                        if (amount <= 0)
                        {
                            return;
                        }

                        Gold += amount;
                        OnGoldChanged();
                    }

                    public void Spend(int amount)
                    {
                        if (amount > Gold)
                        {
                            Console.WriteLine($"You can't afford {amount} gold.");
                            return;
                        }

                        Gold -= amount;
                        OnGoldChanged();
                    }

                    private void OnGoldChanged() => GoldChanged?.Invoke(Gold);
                }
                """,
                """
                This prints:

                ```text
                Purse: 20 gold
                Purse: 12 gold
                You can't afford 50 gold.
                ```

                Four calls, but only two raises. Spending 50 is refused before anything changes, so there's no news. Earning 0 changes nothing, so there's no news either. Both methods that do change the gold raise through OnGoldChanged, so they raise in exactly the same way, always after the change.

                **Try this:** add a method `Lose(int amount)` for a pickpocket, which takes the gold, never below 0, and raises through OnGoldChanged.
                """),
            new WorkedExample(
                "Two details at once",
                """
                Troll troll = new(40);
                troll.Hit += (attacker, damage) => Console.WriteLine($"{attacker} hits the troll for {damage}.");
                troll.Hit += (attacker, damage) => Console.WriteLine($"The troll glares at {attacker}.");

                troll.TakeHit("Ayla", 9);
                troll.TakeHit("Bram", 14);
                Console.WriteLine($"Troll health: {troll.Health}");

                class Troll(int health)
                {
                    public int Health { get; private set; } = health;

                    public event Action<string, int>? Hit;

                    public void TakeHit(string attacker, int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        Hit?.Invoke(attacker, damage);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla hits the troll for 9.
                The troll glares at Ayla.
                Bram hits the troll for 14.
                The troll glares at Bram.
                Troll health: 17
                ```

                Hit is an `Action<string, int>`, so it hands every listener two details, the attacker and the damage, in that order. Both listeners take both, though the second only uses the attacker. Each raise finishes, with both listeners run, before the next line of the program: 40 - 9 - 14 leaves 17.

                **Try this:** add a third listener that prints `That one stung!` only when the damage is over 10.
                """),
            new WorkedExample(
                "A delegate type that names its details",
                """
                Shop shop = new();
                shop.PriceChanged += (item, oldPrice, newPrice) => Console.WriteLine($"{item}: {oldPrice} -> {newPrice} gold");

                shop.SetPrice("Rope", 4);
                shop.SetPrice("Rope", 4);
                shop.SetPrice("Lantern", 15);

                class Shop
                {
                    private readonly Dictionary<string, int> prices = new()
                    {
                        ["Rope"] = 5,
                        ["Lantern"] = 12,
                    };

                    public event PriceChange? PriceChanged;

                    public void SetPrice(string item, int price)
                    {
                        int oldPrice = prices[item];
                        if (oldPrice == price)
                        {
                            return;
                        }

                        prices[item] = price;
                        PriceChanged?.Invoke(item, oldPrice, price);
                    }
                }

                delegate void PriceChange(string item, int oldPrice, int newPrice);
                """,
                """
                This prints:

                ```text
                Rope: 5 -> 4 gold
                Lantern: 12 -> 15 gold
                ```

                Two of the details are ints, and `Action<string, int, int>` wouldn't say which is the old price and which the new. The delegate type PriceChange says it in its parameter names, so the listener's lambda reads clearly. The second `SetPrice("Rope", 4)` changes nothing, so it raises nothing.

                **Try this:** set the lantern back to 12, and see the event report it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Purse purse = new();
                purse.GoldChanged += () => Console.WriteLine($"Gold: {purse.Gold}");
                purse.Earn(10);

                class Purse
                {
                    public int Gold { get; private set; }

                    public event Action? GoldChanged;

                    public void Earn(int amount)
                    {
                        GoldChanged?.Invoke();
                        Gold += amount;
                    }
                }
                """,
                "What does this print?",
                ["Gold: 0", "Gold: 10", "Nothing", "It doesn't compile: CS0070"],
                0,
                "Earn raises the event before it changes the gold, so the listener looks at the purse and sees the old amount, 0. Raise after the change."),
            new PredictQuestion(
                """
                Purse purse = new();
                int told = 0;
                purse.GoldChanged += gold => told++;

                purse.Earn(5);
                purse.Spend(3);
                purse.Spend(9);
                Console.WriteLine(told);

                class Purse
                {
                    public int Gold { get; private set; }

                    public event Action<int>? GoldChanged;

                    public void Earn(int amount)
                    {
                        Gold += amount;
                        GoldChanged?.Invoke(Gold);
                    }

                    public void Spend(int amount)
                    {
                        if (amount <= Gold)
                        {
                            Gold -= amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }
                }
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "Earning 5 raises the event, and so does spending 3. Spending 9 out of 2 is refused, so the event isn't raised. The listener ran twice."),
            new PredictQuestion(
                """
                Troll troll = new();
                troll.Hit += (attacker, damage) => Console.WriteLine($"{damage} from {attacker}");
                troll.TakeHit("Cole", 6);

                class Troll
                {
                    public event Action<string, int>? Hit;

                    public void TakeHit(string attacker, int damage) => Hit?.Invoke(attacker, damage);
                }
                """,
                "What does this print?",
                ["6 from Cole", "Cole from 6", "Nothing: the lambda needs types on its parameters", "Nothing: nobody raised Hit"],
                0,
                "The details arrive in the order of the delegate type's parameters: the string first, then the int. The listener prints them the other way round, which is its own choice."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A purse that reports",
                Prompt = """
                    Write a class `Purse` with a property `Gold`, an event `GoldChanged` whose delegate type is `Action<int>`, and a method `Earn(int amount)` that adds the amount and then raises the event with the new total. Add a listener that prints the total, then earn 5 and then 12:

                    ```text
                    Purse: 5 gold
                    Purse: 17 gold
                    ```
                    """,
                ExpectedOutput = "Purse: 5 gold\nPurse: 17 gold",
                MustContain = ["event Action<int>? GoldChanged;", "GoldChanged?.Invoke(Gold)"],
                MustNotContain = ["17 gold"],
                Hint = "The listener takes the int the event hands over: purse.GoldChanged += gold => ...;. In Earn, change Gold first, then raise.",
                Solution = """
                    Purse purse = new();
                    purse.GoldChanged += gold => Console.WriteLine($"Purse: {gold} gold");

                    purse.Earn(5);
                    purse.Earn(12);

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Change first, then raise",
                Prompt = """
                    The listener in this program prints the hero's health after each healing, but it's always one healing behind. Fix Heal, so it prints:

                    ```text
                    Health is now 65.
                    Health is now 75.
                    ```
                    """,
                StarterCode = """
                    Hero hero = new(40);
                    hero.Healed += () => Console.WriteLine($"Health is now {hero.Health}.");

                    hero.Heal(25);
                    hero.Heal(10);

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Healed;

                        public void Heal(int amount)
                        {
                            Healed?.Invoke();
                            Health = Math.Min(100, Health + amount);
                        }
                    }
                    """,
                ExpectedOutput = "Health is now 65.\nHealth is now 75.",
                MustContain = ["Healed?.Invoke()"],
                Hint = "The listener reads hero.Health when the event is raised. What has Heal done to Health by that moment?",
                Solution = """
                    Hero hero = new(40);
                    hero.Healed += () => Console.WriteLine($"Health is now {hero.Health}.");

                    hero.Heal(25);
                    hero.Heal(10);

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action? Healed;

                        public void Heal(int amount)
                        {
                            Health = Math.Min(100, Health + amount);
                            Healed?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Level up",
                Prompt = """
                    Write a class `Hero` with properties `Xp` (starting at 0) and `Level` (starting at 1), an event `LevelledUp` whose delegate type is `Action<int>`, and a method `AddXp(int amount)`. AddXp adds the amount, prints `XP: N`, and works out the level as 1 + Xp / 100. Only if that's higher than the level before does it set Level and raise LevelledUp with the new level.

                    Add a listener that prints `Level up! You are now level N.`, then add 60, 50, 30 and 70 XP:

                    ```text
                    XP: 60
                    XP: 110
                    Level up! You are now level 2.
                    XP: 140
                    XP: 210
                    Level up! You are now level 3.
                    ```
                    """,
                ExpectedOutput = "XP: 60\nXP: 110\nLevel up! You are now level 2.\nXP: 140\nXP: 210\nLevel up! You are now level 3.",
                MustContain = ["event Action<int>? LevelledUp;", "LevelledUp?.Invoke(Level)"],
                MustNotContain = ["level 2", "level 3"],
                Hint = "Work the new level out into a local variable first, then compare it with Level. Raise only inside that if, after setting Level.",
                Solution = """
                    Hero hero = new();
                    hero.LevelledUp += level => Console.WriteLine($"Level up! You are now level {level}.");

                    hero.AddXp(60);
                    hero.AddXp(50);
                    hero.AddXp(30);
                    hero.AddXp(70);

                    class Hero
                    {
                        public int Xp { get; private set; }

                        public int Level { get; private set; } = 1;

                        public event Action<int>? LevelledUp;

                        public void AddXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"XP: {Xp}");

                            int level = 1 + Xp / 100;
                            if (level > Level)
                            {
                                Level = level;
                                LevelledUp?.Invoke(Level);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Only when it changes",
                Prompt = """
                    Write a class `Door` with a property `IsLocked` that starts as true, an event `LockChanged` whose delegate type is `Action<bool>`, and two methods, `Lock()` and `Unlock()`. Each one changes IsLocked and raises LockChanged with the new value, but only if it really changes; otherwise it prints `It's already locked.` or `It's already unlocked.`.

                    Add a listener that prints `The door is now locked.` or `The door is now unlocked.`, then unlock the door twice and lock it twice:

                    ```text
                    The door is now unlocked.
                    It's already unlocked.
                    The door is now locked.
                    It's already locked.
                    ```
                    """,
                ExpectedOutput = "The door is now unlocked.\nIt's already unlocked.\nThe door is now locked.\nIt's already locked.",
                MustContain = ["event Action<bool>? LockChanged;", "LockChanged?.Invoke("],
                Hint = "Each method checks first and returns early when there's nothing to change. The listener can choose its line with the conditional operator: locked ? \"...\" : \"...\".",
                Solution = """
                    Door door = new();
                    door.LockChanged += locked => Console.WriteLine(locked ? "The door is now locked." : "The door is now unlocked.");

                    door.Unlock();
                    door.Unlock();
                    door.Lock();
                    door.Lock();

                    class Door
                    {
                        public bool IsLocked { get; private set; } = true;

                        public event Action<bool>? LockChanged;

                        public void Lock()
                        {
                            if (IsLocked)
                            {
                                Console.WriteLine("It's already locked.");
                                return;
                            }

                            IsLocked = true;
                            LockChanged?.Invoke(IsLocked);
                        }

                        public void Unlock()
                        {
                            if (!IsLocked)
                            {
                                Console.WriteLine("It's already unlocked.");
                                return;
                            }

                            IsLocked = false;
                            LockChanged?.Invoke(IsLocked);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a quest that completes",
                Prompt = """
                    Without looking back, write a class `Quest(string title, int goal)` with an event `Completed`, an `Action<string>` raised with the quest's title, and a method `Progress()`. Each call adds 1 to the quest's progress, prints `TITLE: DONE/GOAL`, and raises Completed when the progress reaches the goal. Once the quest is complete, Progress prints `TITLE is already complete.` and changes nothing.

                    Add a listener that prints `Quest complete: TITLE!`, and call Progress three times on a quest called `Rats in the cellar` with a goal of 2:

                    ```text
                    Rats in the cellar: 1/2
                    Rats in the cellar: 2/2
                    Quest complete: Rats in the cellar!
                    Rats in the cellar is already complete.
                    ```
                    """,
                ExpectedOutput = "Rats in the cellar: 1/2\nRats in the cellar: 2/2\nQuest complete: Rats in the cellar!\nRats in the cellar is already complete.",
                MustContain = ["event Action<string>? Completed;", "Completed?.Invoke(title)"],
                Hint = "Keep the progress in a private int field. Check for a finished quest first, then count, print, and raise only when the count has just reached the goal.",
                Solution = """
                    Quest rats = new("Rats in the cellar", 2);
                    rats.Completed += title => Console.WriteLine($"Quest complete: {title}!");

                    rats.Progress();
                    rats.Progress();
                    rats.Progress();

                    class Quest(string title, int goal)
                    {
                        private int done;

                        public event Action<string>? Completed;

                        public void Progress()
                        {
                            if (done == goal)
                            {
                                Console.WriteLine($"{title} is already complete.");
                                return;
                            }

                            done++;
                            Console.WriteLine($"{title}: {done}/{goal}");
                            if (done == goal)
                            {
                                Completed?.Invoke(title);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who hit me?",
                Prompt = """
                    This troll's Hit event hands over only the damage. Change it to an `Action<string, int>` that hands over who struck as well, give TakeHit a `string attacker` as its first parameter, and make the listener print who hit the troll, how hard, and the health it has left. Bram hits for 7, then Ayla for 12:

                    ```text
                    Bram hits the troll for 7. It has 23 left.
                    Ayla hits the troll for 12. It has 11 left.
                    ```
                    """,
                StarterCode = """
                    Troll troll = new(30);
                    troll.Hit += damage => Console.WriteLine($"The troll takes {damage}.");

                    troll.TakeHit(7);
                    troll.TakeHit(12);

                    class Troll(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action<int>? Hit;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Hit?.Invoke(damage);
                        }
                    }
                    """,
                ExpectedOutput = "Bram hits the troll for 7. It has 23 left.\nAyla hits the troll for 12. It has 11 left.",
                MustContain = ["event Action<string, int>? Hit;", "Hit?.Invoke(attacker, damage)", "TakeHit(\"Bram\", 7)"],
                MustNotContain = ["23 left", "11 left"],
                Hint = "Three things change together: the delegate type, the raise, which now passes two arguments, and the listener, which now takes two parameters in brackets. It reads troll.Health, so the change must happen before the raise.",
                Solution = """
                    Troll troll = new(30);
                    troll.Hit += (attacker, damage) => Console.WriteLine($"{attacker} hits the troll for {damage}. It has {troll.Health} left.");

                    troll.TakeHit("Bram", 7);
                    troll.TakeHit("Ayla", 12);

                    class Troll(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action<string, int>? Hit;

                        public void TakeHit(string attacker, int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Hit?.Invoke(attacker, damage);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prices with names",
                Prompt = """
                    Declare `delegate void PriceChange(string item, int oldPrice, int newPrice);` and write a class `Shop` that keeps its prices in a `Dictionary<string, int>`, starting with Rope at 5 and Torch at 2. It has an event `PriceChanged` of type PriceChange, and a method `SetPrice(string item, int price)`:

                    - if the shop doesn't sell the item, it prints `The shop doesn't sell ITEM.`;
                    - if the price is the same as before, it does nothing;
                    - otherwise it changes the price and raises the event.

                    Add a listener that prints `ITEM: OLD -> NEW gold`, then set the torch to 3, the rope to 5, a saddle to 40 and the rope to 4:

                    ```text
                    Torch: 2 -> 3 gold
                    The shop doesn't sell Saddle.
                    Rope: 5 -> 4 gold
                    ```
                    """,
                ExpectedOutput = "Torch: 2 -> 3 gold\nThe shop doesn't sell Saddle.\nRope: 5 -> 4 gold",
                MustContain = ["delegate void PriceChange(string item, int oldPrice, int newPrice);", "event PriceChange? PriceChanged;", "PriceChanged?.Invoke("],
                MustNotContain = ["Torch: 2 -> 3", "Rope: 5 -> 4"],
                Hint = "TryGetValue (lesson 3.2.3) answers both questions at once: whether the shop sells the item, and its old price. The delegate type goes at the bottom of the file, after the class.",
                Solution = """
                    Shop shop = new();
                    shop.PriceChanged += (item, oldPrice, newPrice) => Console.WriteLine($"{item}: {oldPrice} -> {newPrice} gold");

                    shop.SetPrice("Torch", 3);
                    shop.SetPrice("Rope", 5);
                    shop.SetPrice("Saddle", 40);
                    shop.SetPrice("Rope", 4);

                    class Shop
                    {
                        private readonly Dictionary<string, int> prices = new()
                        {
                            ["Rope"] = 5,
                            ["Torch"] = 2,
                        };

                        public event PriceChange? PriceChanged;

                        public void SetPrice(string item, int price)
                        {
                            if (!prices.TryGetValue(item, out int oldPrice))
                            {
                                Console.WriteLine($"The shop doesn't sell {item}.");
                                return;
                            }

                            if (oldPrice == price)
                            {
                                return;
                            }

                            prices[item] = price;
                            PriceChanged?.Invoke(item, oldPrice, price);
                        }
                    }

                    delegate void PriceChange(string item, int oldPrice, int newPrice);
                    """,
            },
            new Exercise
            {
                Id = "3.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Hunger",
                Prompt = """
                    Out in the wilds, the hero grows hungry. Write a class `Hunger` with:

                    - an int property `Value`, from 0 to 100, starting at 0;
                    - a computed property `Stage`: `Full` below 40, `Peckish` below 80, and `Starving` from 80 up;
                    - an event `StageChanged`, an `Action<string>` raised with the new stage;
                    - `Pass(int hours)`, which adds 10 for each hour, never going above 100, and `Eat()`, which sets it back to 0.

                    Pass and Eat both print `Hunger: N`, and raise StageChanged only when the stage is different from what it was before. Write the change, the printing and the raising once, in one private method that both of them call.

                    Add a listener that prints `Stage: STAGE`, then pass 3 hours, 2, 2 and 1, and eat twice:

                    ```text
                    Hunger: 30
                    Hunger: 50
                    Stage: Peckish
                    Hunger: 70
                    Hunger: 80
                    Stage: Starving
                    Hunger: 0
                    Stage: Full
                    Hunger: 0
                    ```
                    """,
                ExpectedOutput = "Hunger: 30\nHunger: 50\nStage: Peckish\nHunger: 70\nHunger: 80\nStage: Starving\nHunger: 0\nStage: Full\nHunger: 0",
                MustContain = ["event Action<string>? StageChanged;", "StageChanged?.Invoke("],
                MustNotContain = ["Stage: Peckish", "Stage: Starving"],
                Hint = "Stage can be a switch expression on Value with < 40 and < 80 (lesson 1.12.3). The private method keeps the stage before the change in a variable, sets Value, prints, and compares Stage with what it was.",
                Solution = """
                    Hunger hunger = new();
                    hunger.StageChanged += stage => Console.WriteLine($"Stage: {stage}");

                    hunger.Pass(3);
                    hunger.Pass(2);
                    hunger.Pass(2);
                    hunger.Pass(1);
                    hunger.Eat();
                    hunger.Eat();

                    class Hunger
                    {
                        public int Value { get; private set; }

                        public string Stage => Value switch
                        {
                            < 40 => "Full",
                            < 80 => "Peckish",
                            _ => "Starving",
                        };

                        public event Action<string>? StageChanged;

                        public void Pass(int hours) => SetValue(Math.Min(100, Value + hours * 10));

                        public void Eat() => SetValue(0);

                        private void SetValue(int value)
                        {
                            string before = Stage;
                            Value = value;
                            Console.WriteLine($"Hunger: {Value}");
                            if (Stage != before)
                            {
                                StageChanged?.Invoke(Stage);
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
                Id = "3.7.2.d1",
                Prompt = """
                    This program should print the lines below, but the listener hears about a spend that never happened. Raise GoldChanged only when the gold really changes:

                    ```text
                    Purse: 10 gold
                    You can't afford 25 gold.
                    Purse: 4 gold
                    ```
                    """,
                BrokenCode = """
                    Purse purse = new();
                    purse.GoldChanged += gold => Console.WriteLine($"Purse: {gold} gold");

                    purse.Earn(10);
                    purse.Spend(25);
                    purse.Spend(6);

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }

                        public void Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                Console.WriteLine($"You can't afford {amount} gold.");
                            }
                            else
                            {
                                Gold -= amount;
                            }

                            GoldChanged?.Invoke(Gold);
                        }
                    }
                    """,
                ExpectedOutput = "Purse: 10 gold\nYou can't afford 25 gold.\nPurse: 4 gold",
                Hint = "The raise is after the whole if-else, so it runs on both paths. It belongs only on the path where the gold changed.",
                Solution = """
                    Purse purse = new();
                    purse.GoldChanged += gold => Console.WriteLine($"Purse: {gold} gold");

                    purse.Earn(10);
                    purse.Spend(25);
                    purse.Spend(6);

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }

                        public void Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                Console.WriteLine($"You can't afford {amount} gold.");
                                return;
                            }

                            Gold -= amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.2.d2",
                Prompt = """
                    This program should print `Level up! You are now level 2.`, but it doesn't compile: error **CS1593**, Delegate 'Action<int>' does not take 0 arguments. The event hands every listener the new level. Make the listener take it, and print it.
                    """,
                BrokenCode = """
                    Hero hero = new();
                    hero.LevelledUp += () => Console.WriteLine("Level up!");
                    hero.AddXp(150);

                    class Hero
                    {
                        public int Xp { get; private set; }

                        public event Action<int>? LevelledUp;

                        public void AddXp(int amount)
                        {
                            int before = 1 + Xp / 100;
                            Xp += amount;
                            int after = 1 + Xp / 100;
                            if (after > before)
                            {
                                LevelledUp?.Invoke(after);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Level up! You are now level 2.",
                Hint = "An Action<int> calls each listener with one int, so the lambda needs one parameter before its arrow, such as level.",
                Solution = """
                    Hero hero = new();
                    hero.LevelledUp += level => Console.WriteLine($"Level up! You are now level {level}.");
                    hero.AddXp(150);

                    class Hero
                    {
                        public int Xp { get; private set; }

                        public event Action<int>? LevelledUp;

                        public void AddXp(int amount)
                        {
                            int before = 1 + Xp / 100;
                            Xp += amount;
                            int after = 1 + Xp / 100;
                            if (after > before)
                            {
                                LevelledUp?.Invoke(after);
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to raise an event?",
                null,
                ["To trigger it from inside its class, so every method added to it is called", "To add a method to it with +=", "To declare it with the event keyword", "To make it public"],
                0,
                "Raising is the moment the publisher says that the thing has happened: GoldChanged?.Invoke(Gold) calls every listener with the details."),
            new QuizQuestion(
                "Why should Earn change Gold before it raises GoldChanged?",
                null,
                ["So listeners that look at the purse see the new amount", "C# needs the raise to be the last line of a method", "So the event is raised twice", "Raising first would be CS0070"],
                0,
                "Listeners often read the publisher's state. If the raise comes first, they read the old value, and nothing warns you."),
            new QuizQuestion(
                "What's the best name for an event raised just after a chest has been opened?",
                null,
                ["Opened", "AfterOpen", "OpenChest", "Opening"],
                0,
                "Name events with a verb: past tense for just after, -ing for just before. Opening would be raised before the lid moves, and .NET's guidelines say not to use Before or After."),
            new QuizQuestion(
                "A class raises an event with ?.Invoke, and nobody has added a method to it. What happens?",
                null,
                ["Nothing: the event is null, so ?. skips the call", "A NullReferenceException", "Error CS0070", "It waits until someone listens"],
                0,
                "An event with no listeners holds null, and ?.Invoke does nothing when it's null. Raising an event nobody listens to is always safe."),
            new QuizQuestion(
                "Which listener fits this event?",
                "public event Action<string, int>? Hit;",
                ["(attacker, damage) => Console.WriteLine(attacker)", "attacker => Console.WriteLine(attacker)", "() => Console.WriteLine(\"Hit!\")", "(int damage, string attacker) => Console.WriteLine(attacker)"],
                0,
                "An Action<string, int> hands over a string and then an int, so a listener takes two parameters in that order. It may ignore one of them."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.2.c1", "What does it mean to raise an event?", "To trigger it from inside its class, with ?.Invoke(...), so every method added to it is called, in order."),
            new RecapCard("3.7.2.c2", "When should a class raise an event?", "After the change is made, and only when something really happened."),
            new RecapCard("3.7.2.c3", "How do you name an event?", "With a verb: past tense for just after (Died, GoldChanged), the -ing form for just before (Dying)."),
            new RecapCard("3.7.2.c4", "How does an event hand over details?", "As its delegate type's parameters: an Action<int> event is raised with an int, and every listener takes one."),
        ],
    };

    private static LessonContent SubscribingAndUnsubscribing() => new()
    {
        LessonId = "3.7.3",
        Concept = """
            So far, every method added to an event stayed there for good. In a game, listeners come and go: a quest counts wolves only until it's done, a companion watches the hero's health only while they travel together, and a shopkeeper's greeting matters only while you're in the shop. To **subscribe** is to add a method to an event with +=, so it's called each time the event is raised. To **unsubscribe** is to take a method off with -=, so it's no longer called. A method, or the object it belongs to, that has subscribed to an event is a **subscriber**.

            **Why you'd want it.** A listener that never leaves keeps reacting after its job is over. A finished quest that still counts every wolf, or a companion who left the party but still bandages your wounds, is a bug the player can see. Unsubscribing is how a listener says it's done.

            Think of the list at the stable for news of the next horse sale. Write your name on it, and you're told every time there's a sale. Cross it off, and you aren't. The stable never needs to know why you joined or why you left.

            **Subscribing and unsubscribing:**

            ```
            Horn horn = new();
            horn.Sounded += Guards;
            horn.Blow();

            horn.Sounded -= Guards;
            horn.Blow();

            void Guards() => Console.WriteLine("The guards take their posts.");

            class Horn
            {
                public event Action? Sounded;

                public void Blow()
                {
                    Console.WriteLine("The horn sounds!");
                    Sounded?.Invoke();
                }
            }
            ```

            ```text
            The horn sounds!
            The guards take their posts.
            The horn sounds!
            ```

            **Piece by piece:**

            - `horn.Sounded += Guards;` subscribes the method group Guards (lesson 3.5.3). Each Blow now calls it.
            - `horn.Sounded -= Guards;` unsubscribes it. The second Blow finds nobody listening, so only the horn speaks.
            - -= takes off the method that's equal to the one you hand it: the same method, belonging to the same object.

            **What can subscribe.** Any method that fits the event's delegate type:

            - a local function, as above, or a static method;
            - a method of an object, such as `horn.Sounded += north.LightBeacon;`. The delegate remembers the object (lesson 3.5.3), so that tower is the subscriber, and `horn.Sounded -= north.LightBeacon;` takes off that tower and no other;
            - a lambda, such as `horn.Sounded += () => Console.WriteLine("Birds scatter.");`.

            **Unsubscribing a lambda.** Every lambda you write is a method of its own, even if it looks exactly like another one. So writing the same lambda again after -= takes nothing off, and there's no error to tell you. To be able to unsubscribe a lambda, keep it in a variable and use the variable both times:

            ```
            Action scatter = () => Console.WriteLine("Birds scatter.");
            horn.Sounded += scatter;
            horn.Sounded -= scatter;
            ```

            **Once and only once.** A subscriber may unsubscribe itself while it's running. That makes a reaction that happens only the first time:

            ```
            horn.Sounded += FirstCall;

            void FirstCall()
            {
                Console.WriteLine("The recruit leaps out of bed.");
                horn.Sounded -= FirstCall;
            }
            ```

            **The rules:**

            1. `+=` subscribes a method. It's called every time the event is raised, in the order of subscribing.
            2. `-=` unsubscribes it. Taking off a method that isn't subscribed does nothing.
            3. A method subscribed twice is called twice, and needs unsubscribing twice.
            4. -= needs a delegate equal to the one subscribed: the same method, on the same object. Keep a lambda in a variable if you'll want to take it off.
            5. A subscriber may unsubscribe itself while it's running.

            **Common mistakes:**

            - Unsubscribing a lambda by writing it out again. It compiles and runs, and the first lambda is still subscribed.
            - Subscribing in code that runs more than once, such as inside a loop or a method called on every visit, so the same method piles up and runs several times.
            - A subscriber that doesn't fit: on an `Action<int>` event, `hero.GoldChanged += () => ...` is **CS1593**, as in lesson 3.7.2.
            - Trying to clear an event from outside with `horn.Sounded = null;`: **CS0070**. Outside code can only add and take off its own methods.
            """,
        UnderTheHood = """
            **What += really calls.** Outside its class, `horn.Sounded += Guards` doesn't touch the hidden field: it calls the event's add method, which uses Delegate.Combine (lesson 3.5.7) to make a new delegate with Guards on the end, and stores it. `-=` calls the remove method, which uses Delegate.Remove: it looks from the end of the list for a delegate equal to the one it's handed, and takes off the first one it finds.

            **When two delegates are equal.** Two delegates are equal when they hold the same method, to be called on the same object. Two method groups for Guards are equal, so -= finds it. Two lambdas that look the same aren't: the compiler makes a separate hidden method for each lambda you write (lesson 3.6.1), so they're different methods. A lambda kept in a variable is one delegate, used twice, so it's certainly equal to itself.

            **Leaving in the middle of a raise.** A raise reads the hidden field once, and calls each method in the delegate it found. Delegates never change (lesson 3.5.2): unsubscribing makes a new delegate and stores that in the field. So if a subscriber unsubscribes itself, or another subscriber, while the event is being raised, this raise carries on with the list it already had, and the change counts from the next raise. That's why a run-once subscriber is safe.

            **Who's subscribed?** Code outside the class can't find out: the field is private, and an event offers nothing but add and remove. The publisher itself can count its subscribers with GetInvocationList (lesson 3.5.7). Lesson 3.7.6 puts that to use.
            """,
        Words =
        [
            new GlossaryWord("subscriber", "A method, or the object it belongs to, that has subscribed to an event, so it's called when the event is raised."),
        ],
        Examples =
        [
            new WorkedExample(
                "Counting only while the quest lasts",
                """
                Hunter ayla = new("Ayla");
                int rats = 0;
                ayla.Slew += CountRats;

                ayla.Slay("rat");
                ayla.Slay("bat");
                ayla.Slay("rat");
                ayla.Slay("rat");
                ayla.Slay("rat");

                void CountRats(string foe)
                {
                    if (foe != "rat")
                    {
                        return;
                    }

                    rats++;
                    Console.WriteLine($"Quest: {rats}/3 rats");
                    if (rats == 3)
                    {
                        Console.WriteLine("Quest complete!");
                        ayla.Slew -= CountRats;
                    }
                }

                class Hunter(string name)
                {
                    public event Action<string>? Slew;

                    public void Slay(string foe)
                    {
                        Console.WriteLine($"{name} slays a {foe}.");
                        Slew?.Invoke(foe);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla slays a rat.
                Quest: 1/3 rats
                Ayla slays a bat.
                Ayla slays a rat.
                Quest: 2/3 rats
                Ayla slays a rat.
                Quest: 3/3 rats
                Quest complete!
                Ayla slays a rat.
                ```

                CountRats is subscribed before the hunt. It ignores the bat, counts each rat, and when the third falls it finishes the quest and unsubscribes itself. The fourth rat's Slew finds nobody subscribed, so the quest doesn't count to 4.

                **Try this:** take out the line with -=, and see the quest count a fourth rat it no longer cares about.
                """),
            new WorkedExample(
                "Taking a lambda off",
                """
                Horn horn = new();
                horn.Sounded += () => Console.WriteLine("Birds scatter.");
                horn.Sounded -= () => Console.WriteLine("Birds scatter.");
                horn.Blow();

                Action wake = () => Console.WriteLine("The camp wakes.");
                horn.Sounded += wake;
                horn.Blow();

                horn.Sounded -= wake;
                horn.Blow();

                class Horn
                {
                    public event Action? Sounded;

                    public void Blow()
                    {
                        Console.WriteLine("The horn sounds!");
                        Sounded?.Invoke();
                    }
                }
                """,
                """
                This prints:

                ```text
                The horn sounds!
                Birds scatter.
                The horn sounds!
                Birds scatter.
                The camp wakes.
                The horn sounds!
                Birds scatter.
                ```

                The birds never leave. The second line of the program writes a new lambda, a different method from the first, so -= finds nothing equal to it and takes nothing off. The camp is different: its lambda is kept in `wake`, so += and -= both use the very same delegate, and -= takes it off.

                **Try this:** keep the birds' lambda in a variable called `scatter` too, and make them leave before the first Blow.
                """),
            new WorkedExample(
                "Two towers, one horn",
                """
                Horn horn = new();
                Tower north = new("The north tower");
                Tower east = new("The east tower");

                horn.Sounded += north.LightBeacon;
                horn.Sounded += east.LightBeacon;
                horn.Blow();

                horn.Sounded -= north.LightBeacon;
                horn.Blow();

                class Tower(string name)
                {
                    public void LightBeacon() => Console.WriteLine($"{name} lights its beacon.");
                }

                class Horn
                {
                    public event Action? Sounded;

                    public void Blow()
                    {
                        Console.WriteLine("The horn sounds!");
                        Sounded?.Invoke();
                    }
                }
                """,
                """
                This prints:

                ```text
                The horn sounds!
                The north tower lights its beacon.
                The east tower lights its beacon.
                The horn sounds!
                The east tower lights its beacon.
                ```

                Both towers subscribe the same method, LightBeacon, but each delegate remembers its own tower. `north.LightBeacon` is equal only to another delegate for LightBeacon on the north tower, so -= takes that one off and leaves the east tower listening.

                **Try this:** add a west tower, subscribe it, and unsubscribe the east one instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Horn horn = new();
                horn.Sounded += Cheer;
                horn.Sounded += Cheer;
                horn.Sounded -= Cheer;
                horn.Blow();

                void Cheer() => Console.WriteLine("Hurrah!");

                class Horn
                {
                    public event Action? Sounded;

                    public void Blow()
                    {
                        Console.WriteLine("The horn sounds!");
                        Sounded?.Invoke();
                    }
                }
                """,
                "What does this print?",
                ["The horn sounds!, then Hurrah! once", "The horn sounds!, then Hurrah! twice", "Only The horn sounds!", "Nothing: the second += doesn't compile"],
                0,
                "Subscribing Cheer twice puts it on the list twice. One -= takes off one of them, so one is left, and Hurrah! is printed once."),
            new PredictQuestion(
                """
                Horn horn = new();
                int calls = 0;
                horn.Sounded += () => calls++;
                horn.Sounded -= () => calls++;
                horn.Blow();
                horn.Blow();
                Console.WriteLine(calls);

                class Horn
                {
                    public event Action? Sounded;

                    public void Blow() => Sounded?.Invoke();
                }
                """,
                "What does this print?",
                ["2", "0", "1", "It doesn't compile: CS0070"],
                0,
                "The lambda after -= is a new lambda, a different method from the one subscribed, so nothing comes off. The first lambda runs on both Blows."),
            new PredictQuestion(
                """
                Horn horn = new();
                horn.Sounded += Wake;
                horn.Blow();
                horn.Blow();
                horn.Blow();

                void Wake()
                {
                    Console.WriteLine("Up!");
                    horn.Sounded -= Wake;
                }

                class Horn
                {
                    public event Action? Sounded;

                    public void Blow() => Sounded?.Invoke();
                }
                """,
                "How many times is Up! printed?",
                ["Once", "Three times", "Never", "Twice"],
                0,
                "The first Blow calls Wake, which prints and then unsubscribes itself. The next two Blows find nobody subscribed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "On and off",
                Prompt = """
                    Start with this class:

                    ```
                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    ```

                    Write a method `Guards()` that prints `The guards take their posts.`. Make a horn, subscribe Guards, blow the horn, unsubscribe Guards, and blow it again:

                    ```text
                    The horn sounds!
                    The guards take their posts.
                    The horn sounds!
                    ```
                    """,
                ExpectedOutput = "The horn sounds!\nThe guards take their posts.\nThe horn sounds!",
                MustContain = ["horn.Sounded += Guards;", "horn.Sounded -= Guards;"],
                Hint = "Guards is a method group: no brackets after it when you subscribe or unsubscribe it.",
                Solution = """
                    Horn horn = new();
                    horn.Sounded += Guards;
                    horn.Blow();

                    horn.Sounded -= Guards;
                    horn.Blow();

                    void Guards() => Console.WriteLine("The guards take their posts.");

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Take the lambda off properly",
                Prompt = """
                    The birds in this program should leave after the first horn, but they scatter on both. Keep their lambda in a variable called `scatter`, and subscribe and unsubscribe that, so it prints:

                    ```text
                    The horn sounds!
                    Birds scatter.
                    The horn sounds!
                    ```
                    """,
                StarterCode = """
                    Horn horn = new();
                    horn.Sounded += () => Console.WriteLine("Birds scatter.");
                    horn.Blow();

                    horn.Sounded -= () => Console.WriteLine("Birds scatter.");
                    horn.Blow();

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "The horn sounds!\nBirds scatter.\nThe horn sounds!",
                MustContain = ["Action scatter = () =>", "horn.Sounded += scatter;", "horn.Sounded -= scatter;"],
                Hint = "The lambda after -= is a second, different lambda. Write the lambda once, into Action scatter = ...;, and use scatter after both += and -=.",
                Solution = """
                    Horn horn = new();
                    Action scatter = () => Console.WriteLine("Birds scatter.");
                    horn.Sounded += scatter;
                    horn.Blow();

                    horn.Sounded -= scatter;
                    horn.Blow();

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "One leaves the wall",
                Prompt = """
                    Using the Horn class from the first exercise, write three methods: `Guards()`, which prints `The guards take their posts.`, `Archers()`, which prints `The archers climb the wall.`, and `Cooks()`, which prints `The cooks hide the bread.`. Subscribe all three, in that order, and blow the horn. Then unsubscribe the archers, and blow it again:

                    ```text
                    The horn sounds!
                    The guards take their posts.
                    The archers climb the wall.
                    The cooks hide the bread.
                    The horn sounds!
                    The guards take their posts.
                    The cooks hide the bread.
                    ```
                    """,
                ExpectedOutput = "The horn sounds!\nThe guards take their posts.\nThe archers climb the wall.\nThe cooks hide the bread.\nThe horn sounds!\nThe guards take their posts.\nThe cooks hide the bread.",
                MustContain = ["+= Guards", "+= Archers", "+= Cooks", "-= Archers"],
                Hint = "Subscribers are called in the order they subscribed. Taking one off the middle leaves the others in their order.",
                Solution = """
                    Horn horn = new();
                    horn.Sounded += Guards;
                    horn.Sounded += Archers;
                    horn.Sounded += Cooks;
                    horn.Blow();

                    horn.Sounded -= Archers;
                    horn.Blow();

                    void Guards() => Console.WriteLine("The guards take their posts.");
                    void Archers() => Console.WriteLine("The archers climb the wall.");
                    void Cooks() => Console.WriteLine("The cooks hide the bread.");

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Towers that listen",
                Prompt = """
                    Using the Horn class from the first exercise, write a class `Tower(string name)` with a method `LightBeacon()` that prints `NAME lights its beacon.`. Make three towers, `The north tower`, `The east tower` and `The west tower`, and subscribe each one's LightBeacon to the horn. Blow it, unsubscribe the west tower, and blow it again:

                    ```text
                    The horn sounds!
                    The north tower lights its beacon.
                    The east tower lights its beacon.
                    The west tower lights its beacon.
                    The horn sounds!
                    The north tower lights its beacon.
                    The east tower lights its beacon.
                    ```
                    """,
                ExpectedOutput = "The horn sounds!\nThe north tower lights its beacon.\nThe east tower lights its beacon.\nThe west tower lights its beacon.\nThe horn sounds!\nThe north tower lights its beacon.\nThe east tower lights its beacon.",
                MustContain = ["class Tower(string name)", "-= west.LightBeacon"],
                MustNotContain = ["The north tower lights"],
                Hint = "west.LightBeacon is a delegate that remembers the west tower, so -= west.LightBeacon takes off that tower's subscription and no other.",
                Solution = """
                    Horn horn = new();
                    Tower north = new("The north tower");
                    Tower east = new("The east tower");
                    Tower west = new("The west tower");

                    horn.Sounded += north.LightBeacon;
                    horn.Sounded += east.LightBeacon;
                    horn.Sounded += west.LightBeacon;
                    horn.Blow();

                    horn.Sounded -= west.LightBeacon;
                    horn.Blow();

                    class Tower(string name)
                    {
                        public void LightBeacon() => Console.WriteLine($"{name} lights its beacon.");
                    }

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: only the first time",
                Prompt = """
                    Without looking back, write a class `Gong` with an event `Struck` (an Action) and a method `Strike()` that prints `BONG!` and raises it. Then write a method `Wake()` that prints `The monks wake.` and unsubscribes itself, so it runs only the first time. Subscribe Wake, and strike the gong three times:

                    ```text
                    BONG!
                    The monks wake.
                    BONG!
                    BONG!
                    ```
                    """,
                ExpectedOutput = "BONG!\nThe monks wake.\nBONG!\nBONG!",
                MustContain = ["event Action? Struck;", "+= Wake", "-= Wake"],
                Hint = "Wake is a local function that uses the gong from the top of the program, the way a local function can. Its last line is gong.Struck -= Wake;.",
                Solution = """
                    Gong gong = new();
                    gong.Struck += Wake;

                    gong.Strike();
                    gong.Strike();
                    gong.Strike();

                    void Wake()
                    {
                        Console.WriteLine("The monks wake.");
                        gong.Struck -= Wake;
                    }

                    class Gong
                    {
                        public event Action? Struck;

                        public void Strike()
                        {
                            Console.WriteLine("BONG!");
                            Struck?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Joined twice",
                Prompt = """
                    In this program, Bram is told to join twice, so he's subscribed twice: he bandages every wound twice, and still bandages one after he has left. Don't remove the second call to Join. Instead, make Join safe to call more than once: unsubscribe Bandage first, then subscribe it, so Bram is never on the list twice. It should print:

                    ```text
                    Bram is at your side.
                    Bram is at your side.
                    You take 12 damage. Health: 38.
                    Bram bandages your wound.
                    Bram leaves.
                    You take 5 damage. Health: 33.
                    ```
                    """,
                StarterCode = """
                    Hero hero = new();
                    Companion bram = new("Bram");
                    bram.Join(hero);
                    bram.Join(hero);

                    hero.TakeDamage(12);
                    bram.Leave(hero);
                    hero.TakeDamage(5);

                    class Hero
                    {
                        public int Health { get; private set; } = 50;

                        public event Action<int>? Wounded;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"You take {damage} damage. Health: {Health}.");
                            Wounded?.Invoke(damage);
                        }
                    }

                    class Companion(string name)
                    {
                        public void Join(Hero hero)
                        {
                            hero.Wounded += Bandage;
                            Console.WriteLine($"{name} is at your side.");
                        }

                        public void Leave(Hero hero)
                        {
                            hero.Wounded -= Bandage;
                            Console.WriteLine($"{name} leaves.");
                        }

                        private void Bandage(int damage) => Console.WriteLine($"{name} bandages your wound.");
                    }
                    """,
                ExpectedOutput = "Bram is at your side.\nBram is at your side.\nYou take 12 damage. Health: 38.\nBram bandages your wound.\nBram leaves.\nYou take 5 damage. Health: 33.",
                Hint = "Taking off a method that isn't subscribed does nothing, so -= then += is always safe: after it, Bandage is on the list exactly once.",
                Solution = """
                    Hero hero = new();
                    Companion bram = new("Bram");
                    bram.Join(hero);
                    bram.Join(hero);

                    hero.TakeDamage(12);
                    bram.Leave(hero);
                    hero.TakeDamage(5);

                    class Hero
                    {
                        public int Health { get; private set; } = 50;

                        public event Action<int>? Wounded;

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"You take {damage} damage. Health: {Health}.");
                            Wounded?.Invoke(damage);
                        }
                    }

                    class Companion(string name)
                    {
                        public void Join(Hero hero)
                        {
                            hero.Wounded -= Bandage;
                            hero.Wounded += Bandage;
                            Console.WriteLine($"{name} is at your side.");
                        }

                        public void Leave(Hero hero)
                        {
                            hero.Wounded -= Bandage;
                            Console.WriteLine($"{name} leaves.");
                        }

                        private void Bandage(int damage) => Console.WriteLine($"{name} bandages your wound.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The miser's grumbles",
                Prompt = """
                    Write a class `Purse` whose `Gold` starts at 30, with an event `GoldChanged` (an `Action<int>`, raised with the gold left) and a method `Spend(int amount)` that takes the amount off, prints `You spend N gold.` and raises the event. (Every spend here is affordable, so there's no need to check.)

                    Keep a lambda in a variable, `Action<int> grumble`, that prints `The miser grumbles: only N gold left.`. Subscribe it, spend 10 and 5, unsubscribe it, and spend 5 more:

                    ```text
                    You spend 10 gold.
                    The miser grumbles: only 20 gold left.
                    You spend 5 gold.
                    The miser grumbles: only 15 gold left.
                    You spend 5 gold.
                    ```
                    """,
                ExpectedOutput = "You spend 10 gold.\nThe miser grumbles: only 20 gold left.\nYou spend 5 gold.\nThe miser grumbles: only 15 gold left.\nYou spend 5 gold.",
                MustContain = ["Action<int> grumble = ", "+= grumble", "-= grumble"],
                MustNotContain = ["only 20", "only 15"],
                Hint = "The variable's type is Action<int>, the same as the event's, so the lambda takes the gold left: gold => ....",
                Solution = """
                    Purse purse = new();
                    Action<int> grumble = gold => Console.WriteLine($"The miser grumbles: only {gold} gold left.");

                    purse.GoldChanged += grumble;
                    purse.Spend(10);
                    purse.Spend(5);

                    purse.GoldChanged -= grumble;
                    purse.Spend(5);

                    class Purse
                    {
                        public int Gold { get; private set; } = 30;

                        public event Action<int>? GoldChanged;

                        public void Spend(int amount)
                        {
                            Gold -= amount;
                            Console.WriteLine($"You spend {amount} gold.");
                            GoldChanged?.Invoke(Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty that closes",
                Prompt = """
                    The bounty board pays for two wolves, then closes. Write:

                    - a class `Wolf(string name)` with an event `Died`, an `Action<string>` raised with the wolf's name, and a method `Kill()` that prints `NAME falls.` and raises it;
                    - a class `Bounty(int goal)` with a method `Watch(Wolf wolf)`, which subscribes the bounty's private method `OnWolfDied` to that wolf's Died and remembers the wolf in a list. OnWolfDied counts the kill and prints `Bounty: N/GOAL (NAME)`. When the count reaches the goal, it prints `Bounty paid: 10 gold.` and unsubscribes from every wolf it's watching.

                    Make three wolves, `Ashfur`, `Brindle` and `Cinder`, have a bounty with a goal of 2 watch them all, then kill all three, in that order:

                    ```text
                    Ashfur falls.
                    Bounty: 1/2 (Ashfur)
                    Brindle falls.
                    Bounty: 2/2 (Brindle)
                    Bounty paid: 10 gold.
                    Cinder falls.
                    ```
                    """,
                ExpectedOutput = "Ashfur falls.\nBounty: 1/2 (Ashfur)\nBrindle falls.\nBounty: 2/2 (Brindle)\nBounty paid: 10 gold.\nCinder falls.",
                MustContain = ["class Bounty(int goal)", "wolf.Died += OnWolfDied;", "wolf.Died -= OnWolfDied;"],
                MustNotContain = ["Bounty: 1/2", "Bounty: 2/2"],
                Hint = "The bounty is the subscriber, so it's the one that must remember which wolves it subscribed to: a List<Wolf>. When it's paid, a foreach over that list unsubscribes from each. Unsubscribing during Brindle's raise is safe.",
                Solution = """
                    Wolf[] wolves = [new("Ashfur"), new("Brindle"), new("Cinder")];
                    Bounty bounty = new(2);

                    foreach (Wolf wolf in wolves)
                    {
                        bounty.Watch(wolf);
                    }

                    foreach (Wolf wolf in wolves)
                    {
                        wolf.Kill();
                    }

                    class Wolf(string name)
                    {
                        public event Action<string>? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"{name} falls.");
                            Died?.Invoke(name);
                        }
                    }

                    class Bounty(int goal)
                    {
                        private readonly List<Wolf> watched = [];
                        private int kills;

                        public void Watch(Wolf wolf)
                        {
                            wolf.Died += OnWolfDied;
                            watched.Add(wolf);
                        }

                        private void OnWolfDied(string name)
                        {
                            kills++;
                            Console.WriteLine($"Bounty: {kills}/{goal} ({name})");
                            if (kills == goal)
                            {
                                Console.WriteLine("Bounty paid: 10 gold.");
                                foreach (Wolf wolf in watched)
                                {
                                    wolf.Died -= OnWolfDied;
                                }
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
                Id = "3.7.3.d1",
                Prompt = """
                    The cook should run for cover only the first time the horn sounds, but she runs every time. Fix the unsubscribing, so the program prints:

                    ```text
                    The horn sounds!
                    The cook runs for cover.
                    The horn sounds!
                    The horn sounds!
                    ```
                    """,
                BrokenCode = """
                    Horn horn = new();
                    horn.Sounded += () => Console.WriteLine("The cook runs for cover.");
                    horn.Blow();

                    horn.Sounded -= () => Console.WriteLine("The cook runs for cover.");
                    horn.Blow();
                    horn.Blow();

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "The horn sounds!\nThe cook runs for cover.\nThe horn sounds!\nThe horn sounds!",
                Hint = "Two lambdas that look the same are two different methods. Keep the cook's lambda in a variable, and subscribe and unsubscribe the variable.",
                Solution = """
                    Horn horn = new();
                    Action hide = () => Console.WriteLine("The cook runs for cover.");
                    horn.Sounded += hide;
                    horn.Blow();

                    horn.Sounded -= hide;
                    horn.Blow();
                    horn.Blow();

                    class Horn
                    {
                        public event Action? Sounded;

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            Sounded?.Invoke();
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.3.d2",
                Prompt = """
                    The rooster should crow once each morning, but each day he crows once more than the day before. Fix the program so it prints:

                    ```text
                    Day 1 begins.
                    Cock-a-doodle-doo!
                    Day 2 begins.
                    Cock-a-doodle-doo!
                    Day 3 begins.
                    Cock-a-doodle-doo!
                    ```
                    """,
                BrokenCode = """
                    Clock clock = new();
                    for (int day = 1; day <= 3; day++)
                    {
                        clock.Dawned += Rooster;
                        clock.Dawn(day);
                    }

                    void Rooster() => Console.WriteLine("Cock-a-doodle-doo!");

                    class Clock
                    {
                        public event Action? Dawned;

                        public void Dawn(int day)
                        {
                            Console.WriteLine($"Day {day} begins.");
                            Dawned?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Day 1 begins.\nCock-a-doodle-doo!\nDay 2 begins.\nCock-a-doodle-doo!\nDay 3 begins.\nCock-a-doodle-doo!",
                Hint = "Every pass of the loop subscribes Rooster again, and a method subscribed twice is called twice. How many times should he subscribe?",
                Solution = """
                    Clock clock = new();
                    clock.Dawned += Rooster;
                    for (int day = 1; day <= 3; day++)
                    {
                        clock.Dawn(day);
                    }

                    void Rooster() => Console.WriteLine("Cock-a-doodle-doo!");

                    class Clock
                    {
                        public event Action? Dawned;

                        public void Dawn(int day)
                        {
                            Console.WriteLine($"Day {day} begins.");
                            Dawned?.Invoke();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to subscribe to an event?",
                null,
                ["To add a method to it with +=, so it's called each time the event is raised", "To raise it from inside its class", "To declare it with the event keyword", "To call it once, straight away"],
                0,
                "Subscribing puts a method on the event's list. Unsubscribing, with -=, takes it off again."),
            new QuizQuestion(
                "Why doesn't the second line take the lambda off?",
                "horn.Sounded += () => Console.WriteLine(\"Hi\");\nhorn.Sounded -= () => Console.WriteLine(\"Hi\");",
                ["Each lambda is a separate method, so the second isn't equal to the first", "-= only works inside the event's class", "Lambdas can never be unsubscribed", "It does take it off"],
                0,
                "-= looks for an equal delegate: the same method on the same object. To take a lambda off, keep it in a variable and use that both times."),
            new QuizQuestion(
                "Cheer is subscribed twice, then unsubscribed once. How many times does the next raise call it?",
                null,
                ["Once", "Twice", "Not at all", "It doesn't compile"],
                0,
                "Each += adds one entry, and each -= takes one off. Two minus one leaves one."),
            new QuizQuestion(
                "What does -= do when the method isn't subscribed at all?",
                null,
                ["Nothing", "It stops the program with an exception", "It's error CS0070", "It subscribes the method"],
                0,
                "Taking off something that isn't there quietly does nothing. That's what makes -= then += a safe way to subscribe exactly once."),
            new QuizQuestion(
                "Two towers have subscribed their LightBeacon method. What does this take off?",
                "horn.Sounded -= north.LightBeacon;",
                ["Only the north tower's subscription", "Both towers' subscriptions", "Whichever tower subscribed last", "Nothing: an object's method can't be unsubscribed"],
                0,
                "A delegate made from north.LightBeacon remembers the north tower, so it's equal only to the north tower's subscription."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.3.c1", "What do subscribe and unsubscribe mean?", "Subscribe: add a method to an event with +=. Unsubscribe: take it off with -=, so it's no longer called."),
            new RecapCard("3.7.3.c2", "How do you unsubscribe a lambda?", "Keep it in a variable, and use the variable with both += and -=. A lambda written out again is a different method."),
            new RecapCard("3.7.3.c3", "When are two delegates equal, for -=?", "When they hold the same method, to be called on the same object."),
            new RecapCard("3.7.3.c4", "Can a subscriber unsubscribe itself while it's running?", "Yes. The raise that's under way carries on as it was, and the subscriber isn't called the next time."),
        ],
    };

    private static LessonContent EventHandlerAndEventArgs() => new()
    {
        LessonId = "3.7.4",
        Concept = """
            Every event so far picked its own delegate type: Action, `Action<int>`, `Action<string, int>`. That works, but in .NET nearly every event has the same shape, and when yours follow it, anyone who has read one .NET event can read yours. The shape comes from a delegate type .NET gives you, called EventHandler:

            ```
            public event EventHandler? Died;
            ```

            An **event handler** is a method that runs when an event is raised. .NET's EventHandler type takes the sender and an EventArgs: every method subscribed to an EventHandler event has the same two parameters.

            - `object? sender` is the **sender**: the object that raised the event. Its type is object, every class's base (unit 2.8), so one delegate type fits every publisher. It's nullable, because a static event has no object to send.
            - `EventArgs e` holds the details. **EventArgs** is the type that carries the details of an event to its handlers. Your own details go in a class derived from it, which the next lesson shows. When there are no details, you pass `EventArgs.Empty`, a ready-made EventArgs that says "nothing more to tell".

            **Why you'd want it.** One shape for every event means a handler can be read at a glance, and one handler can serve many publishers, because sender tells it which one raised the event. It's the shape of the events in .NET's own classes, and of what other .NET programmers will expect from yours.

            Think of the report forms at the guild hall. Whatever a report is about, it has the same two boxes at the top: who sent it, and what happened. A clerk can file any of them without reading the instructions first.

            **The standard shape:**

            ```
            Monster wolf = new("Wolf");
            wolf.Died += CrossOffBounty;
            wolf.Kill();

            void CrossOffBounty(object? sender, EventArgs e)
            {
                if (sender is Monster monster)
                {
                    Console.WriteLine($"Bounty board: the {monster.Name} is crossed off.");
                }
            }

            class Monster(string name)
            {
                public string Name { get; } = name;

                public event EventHandler? Died;

                public void Kill()
                {
                    Console.WriteLine($"The {Name} falls.");
                    Died?.Invoke(this, EventArgs.Empty);
                }
            }
            ```

            ```text
            The Wolf falls.
            Bounty board: the Wolf is crossed off.
            ```

            **Piece by piece:**

            - `public event EventHandler? Died;` declares the event. EventHandler is in the System namespace, like Action, so it needs no using directive.
            - `Died?.Invoke(this, EventArgs.Empty);` raises it. `this` is the monster itself (lesson 2.1.8), sent as the sender, and EventArgs.Empty says there are no details.
            - CrossOffBounty is the event handler. It takes an `object?` and an EventArgs, and gives back nothing, so it fits EventHandler. By custom its parameters are always called sender and e.
            - `sender is Monster monster` (lesson 2.9.4) checks that the sender really is a Monster, and names it, so the handler can read its Name. sender's type is `object?`, so without the check C# won't let you use Name.

            **Lambdas.** A lambda handler takes two parameters, `(sender, e) => ...`. When it uses neither, write discards (lesson 3.6.4): `wolf.Died += (_, _) => Console.WriteLine("A howl fades.");`.

            **The pattern, in full.** .NET's guidelines for events say:

            1. Use EventHandler (or the next lesson's `EventHandler<T>`) rather than a delegate type of your own.
            2. Raise with `this` as the sender. A static event has no object, so it passes null.
            3. Never pass null for e: pass EventArgs.Empty when there are no details.
            4. Call the parameters sender and e, and give handlers nothing to return.
            5. Name a handler for what it does, such as CrossOffBounty.

            **Common mistakes:**

            - A handler without the two parameters: with `void Cheer()`, `wolf.Died += Cheer;` is **CS0123**, No overload for 'Cheer' matches delegate 'EventHandler'.
            - A lambda with one parameter: `wolf.Died += e => ...` is **CS1593**, Delegate 'EventHandler' does not take 1 arguments.
            - Using the sender without checking it: `sender.Name` is **CS1061**, 'object' does not contain a definition for 'Name'.
            - Passing null as the details: `Died?.Invoke(this, null);` is warning **CS8625**, Cannot convert null literal to non-nullable reference type.
            """,
        UnderTheHood = """
            **Declared like Action.** EventHandler is an ordinary delegate type in the System namespace:

            ```
            public delegate void EventHandler(object? sender, EventArgs e);
            ```

            **EventArgs is nearly empty.** The EventArgs class has no details of its own: it's there to be derived from. EventArgs.Empty is a static readonly field (lesson 2.6.3) holding one EventArgs made once, so raising an event with no details never makes a new object.

            **Why object, and why EventArgs at all.** With object as the sender's type, one delegate type fits every publisher; the price is the type check in the handler. And an event with no details still takes an EventArgs so that its shape never has to change: when details come along later, there's already a place for them.

            **The On method in a family.** Lesson 3.7.2 said a class meant to be inherited from raises each event from a protected virtual method. .NET's guidelines give that method one parameter, the EventArgs, named e: `protected virtual void OnDied(EventArgs e) => Died?.Invoke(this, e);`. A derived class that overrides it calls `base.OnDied(e)`, so the event is still raised.

            **Static events pass null.** A static event belongs to no object, so it raises with null as the sender: `DayBroke?.Invoke(null, EventArgs.Empty);`. That's why sender is `object?`, and why a handler checks it before using it.
            """,
        Words =
        [
            new GlossaryWord("sender", "The object that raised an event, handed to each event handler as its first parameter, typed object?."),
        ],
        Examples =
        [
            new WorkedExample(
                "The standard shape",
                """
                Monster wolf = new("Wolf");
                wolf.Died += CrossOffBounty;
                wolf.Died += (_, _) => Console.WriteLine("A howl fades in the distance.");
                wolf.Kill();

                void CrossOffBounty(object? sender, EventArgs e)
                {
                    if (sender is Monster monster)
                    {
                        Console.WriteLine($"Bounty board: the {monster.Name} is crossed off.");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler? Died;

                    public void Kill()
                    {
                        Console.WriteLine($"The {Name} falls.");
                        Died?.Invoke(this, EventArgs.Empty);
                    }
                }
                """,
                """
                This prints:

                ```text
                The Wolf falls.
                Bounty board: the Wolf is crossed off.
                A howl fades in the distance.
                ```

                Kill raises Died with the monster as the sender and no details. CrossOffBounty checks that the sender is a Monster before reading its Name. The lambda needs neither parameter, so both are discards, but it still has to take two, because EventHandler hands over two.

                **Try this:** write a second named handler, `void DropPelt(object? sender, EventArgs e)`, that prints `Loot: a pelt.`, and subscribe it.
                """),
            new WorkedExample(
                "One handler, many monsters",
                """
                Monster[] foes = [new("Rat"), new("Bat"), new("Spider")];
                foreach (Monster foe in foes)
                {
                    foe.Died += Report;
                }

                foes[2].Kill();
                foes[0].Kill();

                void Report(object? sender, EventArgs e)
                {
                    if (sender is Monster monster)
                    {
                        Console.WriteLine($"Log: the {monster.Name} is dead.");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler? Died;

                    public void Kill()
                    {
                        Console.WriteLine($"The {Name} falls.");
                        Died?.Invoke(this, EventArgs.Empty);
                    }
                }
                """,
                """
                This prints:

                ```text
                The Spider falls.
                Log: the Spider is dead.
                The Rat falls.
                Log: the Rat is dead.
                ```

                The same Report is subscribed to all three monsters. It doesn't need to capture anything to know which one died: each monster sends itself as the sender, so Report reads the right name every time. The bat never dies, so its Report never runs.

                **Try this:** kill the bat as well, and see Report name it.
                """),
            new WorkedExample(
                "A static event sends null",
                """
                World.DayBroke += (_, _) => Console.WriteLine("The rooster crows.");
                World.DayBroke += (_, _) => Console.WriteLine("The market opens.");

                World.Dawn(1);
                World.Dawn(2);

                static class World
                {
                    public static event EventHandler? DayBroke;

                    public static void Dawn(int day)
                    {
                        Console.WriteLine($"Day {day} begins.");
                        DayBroke?.Invoke(null, EventArgs.Empty);
                    }
                }
                """,
                """
                This prints:

                ```text
                Day 1 begins.
                The rooster crows.
                The market opens.
                Day 2 begins.
                The rooster crows.
                The market opens.
                ```

                DayBroke is static, so it belongs to the World class itself: there's no object to make, and you subscribe through the class's name, `World.DayBroke`. Dawn is static too, so there's no `this` to send. It passes null as the sender, as .NET's guidelines say a static event should.

                **Try this:** subscribe a handler with a named first parameter, `(sender, _) => Console.WriteLine(sender is null)`, and see it print True on each dawn.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster rat = new("Rat");
                Monster bat = new("Bat");
                rat.Died += Report;
                bat.Died += Report;
                bat.Kill();

                void Report(object? sender, EventArgs e)
                {
                    if (sender is Monster monster)
                    {
                        Console.WriteLine($"{monster.Name} is gone.");
                    }
                }

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler? Died;

                    public void Kill() => Died?.Invoke(this, EventArgs.Empty);
                }
                """,
                "What does this print?",
                ["Bat is gone.", "Rat is gone.", "Rat is gone., then Bat is gone.", "Nothing: sender is null"],
                0,
                "Only the bat is killed, and it sends itself as the sender. Report is subscribed to the rat too, but the rat's event is never raised."),
            new PredictQuestion(
                """
                Monster bat = new("Bat");
                bat.Died += (sender, e) => Console.WriteLine(sender == bat);
                bat.Kill();

                class Monster(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler? Died;

                    public void Kill() => Died?.Invoke(this, EventArgs.Empty);
                }
                """,
                "What does this print?",
                ["True", "False", "Bat", "Nothing: it doesn't compile, because sender is an object"],
                0,
                "Kill passes this, the bat itself, as the sender. sender and bat refer to the same object, so == between them is True."),
            new PredictQuestion(
                """
                World.DayBroke += (sender, e) => Console.WriteLine(sender is null ? "No sender" : "A sender");
                World.Dawn();

                static class World
                {
                    public static event EventHandler? DayBroke;

                    public static void Dawn() => DayBroke?.Invoke(null, EventArgs.Empty);
                }
                """,
                "What does this print?",
                ["No sender", "A sender", "World", "Nothing: a static event can't use EventHandler"],
                0,
                "A static event has no object to send, so it raises with null as the sender, and the handler sees null."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The standard shape",
                Prompt = """
                    Write a class `Chest` with an event `public event EventHandler? Opened;` and a method `Open()` that prints `The lid creaks open.` and raises the event, with the chest as the sender and no details. Write a handler `void Loot(object? sender, EventArgs e)` that prints `You find 12 gold.`, subscribe it, and open a chest:

                    ```text
                    The lid creaks open.
                    You find 12 gold.
                    ```
                    """,
                ExpectedOutput = "The lid creaks open.\nYou find 12 gold.",
                MustContain = ["public event EventHandler? Opened;", "Opened?.Invoke(this, EventArgs.Empty)", "void Loot(object? sender, EventArgs e)"],
                Hint = "The sender is this, the chest itself, and EventArgs.Empty says there are no details. Loot is subscribed as a method group: chest.Opened += Loot;.",
                Solution = """
                    Chest chest = new();
                    chest.Opened += Loot;
                    chest.Open();

                    void Loot(object? sender, EventArgs e) => Console.WriteLine("You find 12 gold.");

                    class Chest
                    {
                        public event EventHandler? Opened;

                        public void Open()
                        {
                            Console.WriteLine("The lid creaks open.");
                            Opened?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "From Action to EventHandler",
                Prompt = """
                    This bell's event uses Action. Change it to the standard shape: make Rang an EventHandler, raise it with the bell as the sender and EventArgs.Empty, and give the listener the two parameters it now needs, as discards. It should still print:

                    ```text
                    Clang!
                    The guards come running.
                    ```
                    """,
                StarterCode = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");
                    bell.Ring();

                    class Bell
                    {
                        public event Action? Rang;

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            Rang?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Clang!\nThe guards come running.",
                MustContain = ["public event EventHandler? Rang;", "Rang?.Invoke(this, EventArgs.Empty)", "(_, _) =>"],
                Hint = "Three changes: the event's type, the arguments to Invoke, and the lambda's brackets, which become (_, _).",
                Solution = """
                    Bell bell = new();
                    bell.Rang += (_, _) => Console.WriteLine("The guards come running.");
                    bell.Ring();

                    class Bell
                    {
                        public event EventHandler? Rang;

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            Rang?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "One handler for every chest",
                Prompt = """
                    Write a class `Chest(string place)` with a property `Place`, an event `Opened` (an EventHandler) and a method `Open()` that prints `You open the chest in PLACE.` and raises the event with itself as the sender.

                    Make an array of three chests, in `the crypt`, `the attic` and `the well`. Subscribe one handler, `Note`, to all three with a foreach loop. Note uses the sender to print which chest was opened. Open the attic's chest, then the well's:

                    ```text
                    You open the chest in the attic.
                    Map: the chest in the attic is marked as looted.
                    You open the chest in the well.
                    Map: the chest in the well is marked as looted.
                    ```
                    """,
                ExpectedOutput = "You open the chest in the attic.\nMap: the chest in the attic is marked as looted.\nYou open the chest in the well.\nMap: the chest in the well is marked as looted.",
                MustContain = ["event EventHandler? Opened;", "sender is Chest", "foreach ("],
                MustNotContain = ["Map: the chest in the attic"],
                Hint = "Note can't capture which chest it's for, because it's one method for all three. The chest is in sender: if (sender is Chest chest), then chest.Place.",
                Solution = """
                    Chest[] chests = [new("the crypt"), new("the attic"), new("the well")];
                    foreach (Chest chest in chests)
                    {
                        chest.Opened += Note;
                    }

                    chests[1].Open();
                    chests[2].Open();

                    void Note(object? sender, EventArgs e)
                    {
                        if (sender is Chest chest)
                        {
                            Console.WriteLine($"Map: the chest in {chest.Place} is marked as looted.");
                        }
                    }

                    class Chest(string place)
                    {
                        public string Place { get; } = place;

                        public event EventHandler? Opened;

                        public void Open()
                        {
                            Console.WriteLine($"You open the chest in {Place}.");
                            Opened?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Lambdas with discards",
                Prompt = """
                    Write a class `Gate` with an event `Closed` (an EventHandler) and a method `Close()` that prints `The gate slams shut.` and raises it. Subscribe two lambdas, each with two discards for parameters: one prints `The guards lower the bar.`, and the other `Outside, the wolves howl.`. Close the gate:

                    ```text
                    The gate slams shut.
                    The guards lower the bar.
                    Outside, the wolves howl.
                    ```
                    """,
                ExpectedOutput = "The gate slams shut.\nThe guards lower the bar.\nOutside, the wolves howl.",
                MustContain = ["event EventHandler? Closed;", "(_, _) =>", "EventArgs.Empty"],
                Hint = "A lambda for an EventHandler takes two parameters even when it uses neither: (_, _) => ....",
                Solution = """
                    Gate gate = new();
                    gate.Closed += (_, _) => Console.WriteLine("The guards lower the bar.");
                    gate.Closed += (_, _) => Console.WriteLine("Outside, the wolves howl.");
                    gate.Close();

                    class Gate
                    {
                        public event EventHandler? Closed;

                        public void Close()
                        {
                            Console.WriteLine("The gate slams shut.");
                            Closed?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: who fell?",
                Prompt = """
                    Without looking back, write a class `Monster(string name)` with a property `Name`, an event `Died` (an EventHandler), and a method `Kill()` that prints `The NAME falls.` and raises the event with itself as the sender and no details.

                    Keep `int fallen = 0;`, and write one handler, `Tally`, that adds 1 to fallen and prints `NAME is down. Fallen: N.`, using the sender for the name. Subscribe it to a Goblin, an Orc and a Troll with a foreach loop, and kill them in that order:

                    ```text
                    The Goblin falls.
                    Goblin is down. Fallen: 1.
                    The Orc falls.
                    Orc is down. Fallen: 2.
                    The Troll falls.
                    Troll is down. Fallen: 3.
                    ```
                    """,
                ExpectedOutput = "The Goblin falls.\nGoblin is down. Fallen: 1.\nThe Orc falls.\nOrc is down. Fallen: 2.\nThe Troll falls.\nTroll is down. Fallen: 3.",
                MustContain = ["event EventHandler? Died;", "Died?.Invoke(this, EventArgs.Empty)", "void Tally(object? sender, EventArgs e)", "fallen++"],
                MustNotContain = ["Fallen: 1", "Fallen: 2"],
                Hint = "Tally is a local function that uses fallen from the top of the program, so declare fallen before you subscribe Tally. Read the name through if (sender is Monster monster).",
                Solution = """
                    int fallen = 0;
                    Monster[] foes = [new("Goblin"), new("Orc"), new("Troll")];
                    foreach (Monster foe in foes)
                    {
                        foe.Died += Tally;
                    }

                    foreach (Monster foe in foes)
                    {
                        foe.Kill();
                    }

                    void Tally(object? sender, EventArgs e)
                    {
                        if (sender is Monster monster)
                        {
                            fallen++;
                            Console.WriteLine($"{monster.Name} is down. Fallen: {fallen}.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public event EventHandler? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"The {Name} falls.");
                            Died?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A static event at dawn",
                Prompt = """
                    Write a static class `World` with a static event `DayBroke` (an EventHandler) and a static method `Dawn(int day)` that prints `Day N begins.` and raises the event with null as the sender, since there's no object.

                    Subscribe a handler `Baker` that prints `The baker lights the oven.`, and a lambda that adds 1 to `int days`. With a for loop, dawn days 1 to 3, then print how many days the lambda counted:

                    ```text
                    Day 1 begins.
                    The baker lights the oven.
                    Day 2 begins.
                    The baker lights the oven.
                    Day 3 begins.
                    The baker lights the oven.
                    Days passed: 3
                    ```
                    """,
                ExpectedOutput = "Day 1 begins.\nThe baker lights the oven.\nDay 2 begins.\nThe baker lights the oven.\nDay 3 begins.\nThe baker lights the oven.\nDays passed: 3",
                MustContain = ["static event EventHandler? DayBroke;", "DayBroke?.Invoke(null, EventArgs.Empty)", "for ("],
                MustNotContain = ["Days passed: 3"],
                Hint = "Subscribe through the class's name: World.DayBroke += Baker;. The counting lambda takes two discards and adds 1: (_, _) => days++.",
                Solution = """
                    int days = 0;
                    World.DayBroke += Baker;
                    World.DayBroke += (_, _) => days++;

                    for (int day = 1; day <= 3; day++)
                    {
                        World.Dawn(day);
                    }

                    Console.WriteLine($"Days passed: {days}");

                    void Baker(object? sender, EventArgs e) => Console.WriteLine("The baker lights the oven.");

                    static class World
                    {
                        public static event EventHandler? DayBroke;

                        public static void Dawn(int day)
                        {
                            Console.WriteLine($"Day {day} begins.");
                            DayBroke?.Invoke(null, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the handler's shape",
                Prompt = """
                    This program doesn't compile: error **CS0123**, No overload for 'Cheer' matches delegate 'EventHandler'. Give Cheer the parameters an event handler needs, and change nothing else, so it prints:

                    ```text
                    The champion wins the duel.
                    The crowd cheers!
                    ```
                    """,
                StarterCode = """
                    Duel duel = new();
                    duel.Won += Cheer;
                    duel.Finish();

                    void Cheer() => Console.WriteLine("The crowd cheers!");

                    class Duel
                    {
                        public event EventHandler? Won;

                        public void Finish()
                        {
                            Console.WriteLine("The champion wins the duel.");
                            Won?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
                ExpectedOutput = "The champion wins the duel.\nThe crowd cheers!",
                MustContain = ["void Cheer(object? sender, EventArgs e)", "duel.Won += Cheer;"],
                Hint = "EventHandler hands every handler an object? and an EventArgs. Cheer must take both, even though it uses neither.",
                Solution = """
                    Duel duel = new();
                    duel.Won += Cheer;
                    duel.Finish();

                    void Cheer(object? sender, EventArgs e) => Console.WriteLine("The crowd cheers!");

                    class Duel
                    {
                        public event EventHandler? Won;

                        public void Finish()
                        {
                            Console.WriteLine("The champion wins the duel.");
                            Won?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The alarm network",
                Prompt = """
                    A vault is guarded by two kinds of trap, and one alarm listens to them all. Write:

                    - a class `Tripwire(string hall)` with a property `Hall`, an event `Sprung` (an EventHandler), and a method `Cross()` that prints `Someone crosses the tripwire in HALL.` and raises Sprung;
                    - a class `PressurePlate(string room, int limit)` with a property `Room`, an event `Sprung` (an EventHandler), and a method `Step(int weight)`. If the weight is over the limit, it prints `The plate in ROOM clicks.` and raises Sprung; otherwise it prints `The plate in ROOM holds still.`;
                    - one handler, `Alarm`, that adds 1 to `int alarms` and uses a switch expression on the sender to print `Alarm: tripwire in HALL!` or `Alarm: pressure plate in ROOM!`, or `Alarm: something unknown!` for anything else.

                    Subscribe Alarm to a tripwire in `the east hall` and a plate in `the vault` with a limit of 50. Step on the plate with 30, cross the wire, step on the plate with 80, and print how many alarms there were:

                    ```text
                    The plate in the vault holds still.
                    Someone crosses the tripwire in the east hall.
                    Alarm: tripwire in the east hall!
                    The plate in the vault clicks.
                    Alarm: pressure plate in the vault!
                    Alarms raised: 2
                    ```
                    """,
                ExpectedOutput = "The plate in the vault holds still.\nSomeone crosses the tripwire in the east hall.\nAlarm: tripwire in the east hall!\nThe plate in the vault clicks.\nAlarm: pressure plate in the vault!\nAlarms raised: 2",
                MustContain = ["void Alarm(object? sender, EventArgs e)", "sender switch", "Tripwire ", "PressurePlate "],
                MustNotContain = ["Alarms raised: 2"],
                Hint = "A switch expression can match types and name them, as in Tripwire tripwire => $\"tripwire in {tripwire.Hall}\" (unit 2.17). The discard arm, _, covers anything else.",
                Solution = """
                    int alarms = 0;
                    Tripwire wire = new("the east hall");
                    PressurePlate plate = new("the vault", 50);
                    wire.Sprung += Alarm;
                    plate.Sprung += Alarm;

                    plate.Step(30);
                    wire.Cross();
                    plate.Step(80);
                    Console.WriteLine($"Alarms raised: {alarms}");

                    void Alarm(object? sender, EventArgs e)
                    {
                        alarms++;
                        string where = sender switch
                        {
                            Tripwire tripwire => $"tripwire in {tripwire.Hall}",
                            PressurePlate pressurePlate => $"pressure plate in {pressurePlate.Room}",
                            _ => "something unknown",
                        };
                        Console.WriteLine($"Alarm: {where}!");
                    }

                    class Tripwire(string hall)
                    {
                        public string Hall { get; } = hall;

                        public event EventHandler? Sprung;

                        public void Cross()
                        {
                            Console.WriteLine($"Someone crosses the tripwire in {Hall}.");
                            Sprung?.Invoke(this, EventArgs.Empty);
                        }
                    }

                    class PressurePlate(string room, int limit)
                    {
                        public string Room { get; } = room;

                        public event EventHandler? Sprung;

                        public void Step(int weight)
                        {
                            if (weight <= limit)
                            {
                                Console.WriteLine($"The plate in {Room} holds still.");
                                return;
                            }

                            Console.WriteLine($"The plate in {Room} clicks.");
                            Sprung?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.7.4.d1",
                Prompt = """
                    This program should print the lines below, but it doesn't compile: error **CS1061**, 'object' does not contain a definition for 'Name'. Fix the handler so it checks what the sender is before it uses it:

                    ```text
                    The Boar falls.
                    Log: the Boar is dead.
                    ```
                    """,
                BrokenCode = """
                    Monster boar = new("Boar");
                    boar.Died += Report;
                    boar.Kill();

                    void Report(object? sender, EventArgs e) => Console.WriteLine($"Log: the {sender.Name} is dead.");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public event EventHandler? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"The {Name} falls.");
                            Died?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
                ExpectedOutput = "The Boar falls.\nLog: the Boar is dead.",
                Hint = "sender is typed object?, which has no Name. A type pattern, if (sender is Monster monster), checks it and gives you a Monster to read.",
                Solution = """
                    Monster boar = new("Boar");
                    boar.Died += Report;
                    boar.Kill();

                    void Report(object? sender, EventArgs e)
                    {
                        if (sender is Monster monster)
                        {
                            Console.WriteLine($"Log: the {monster.Name} is dead.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public event EventHandler? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"The {Name} falls.");
                            Died?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.4.d2",
                Prompt = """
                    This program compiles and runs, but the log line never appears. Fix the way the event is raised, so it prints:

                    ```text
                    The Imp falls.
                    Log: the Imp is dead.
                    ```
                    """,
                BrokenCode = """
                    Monster imp = new("Imp");
                    imp.Died += Report;
                    imp.Kill();

                    void Report(object? sender, EventArgs e)
                    {
                        if (sender is Monster monster)
                        {
                            Console.WriteLine($"Log: the {monster.Name} is dead.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public event EventHandler? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"The {Name} falls.");
                            Died?.Invoke(null, EventArgs.Empty);
                        }
                    }
                    """,
                ExpectedOutput = "The Imp falls.\nLog: the Imp is dead.",
                Hint = "Report runs, but its check fails: null isn't a Monster. Which object should the monster send as the sender?",
                Solution = """
                    Monster imp = new("Imp");
                    imp.Died += Report;
                    imp.Kill();

                    void Report(object? sender, EventArgs e)
                    {
                        if (sender is Monster monster)
                        {
                            Console.WriteLine($"Log: the {monster.Name} is dead.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public event EventHandler? Died;

                        public void Kill()
                        {
                            Console.WriteLine($"The {Name} falls.");
                            Died?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What are EventHandler's two parameters?",
                null,
                ["object? sender, the object that raised the event, and EventArgs e, the details", "string name and int value", "The event, and the method to call", "EventArgs e first, then object? sender"],
                0,
                "Every EventHandler handler takes the sender first and the details second, and gives back nothing."),
            new QuizQuestion(
                "What should a class pass as e when its event has no details?",
                null,
                ["EventArgs.Empty", "null", "this", "Nothing: leave the argument out"],
                0,
                "EventArgs.Empty is a ready-made EventArgs for exactly this. Passing null gets warning CS8625, and .NET's guidelines say never to do it."),
            new QuizQuestion(
                "Why does a handler check sender with is before using it?",
                null,
                ["Its type is object?, so C# doesn't know it's a Monster, and it might be null", "sender is always null", "is makes a copy of the sender", "Handlers can't read properties"],
                0,
                "sender is typed object? so that one delegate type fits every publisher. A type pattern checks it and gives you the right type."),
            new QuizQuestion(
                "What should a static event pass as its sender?",
                null,
                ["null, because there's no object", "this", "The name of its class", "EventArgs.Empty"],
                0,
                "A static event belongs to the class, not to an object, so there's no this. .NET's guidelines say to pass null."),
            new QuizQuestion(
                "What is an event handler?",
                null,
                ["A method that runs when an event is raised", "The class that raises an event", "The event keyword", "The hidden field behind an event"],
                0,
                "An event handler is a subscriber's method. With .NET's EventHandler type, it takes the sender and an EventArgs."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.4.c1", "What does .NET's EventHandler look like?", "A delegate type that gives back nothing and takes object? sender, who raised the event, and EventArgs e, the details."),
            new RecapCard("3.7.4.c2", "How do you raise an EventHandler event that has no details?", "Died?.Invoke(this, EventArgs.Empty);: this as the sender, EventArgs.Empty as the details. A static event passes null as the sender."),
            new RecapCard("3.7.4.c3", "How does a handler find out which object raised the event?", "From sender: check it with a type pattern, as in if (sender is Monster monster), then use monster."),
        ],
    };

    private static LessonContent SendingDetailsWithEventHandlerOfT() => new()
    {
        LessonId = "3.7.5",
        Concept = """
            EventArgs.Empty says only that something happened. Most events have more to say: how much the gold changed, which monster fell, how much XP it was worth. For those, .NET has a generic version of EventHandler, `EventHandler<TEventArgs>`, whose second parameter is a type you choose. You put the details in a class derived from EventArgs, and each handler receives one, as e.

            **Why you'd want it.** In lesson 3.7.2, details travelled as an Action's parameters, such as `Action<string, int>`. That's fine for one or two. But every new detail changes the event's delegate type, and then every handler has to change to take it, even the ones that don't care. With a details class, a new detail is a new property: handlers that don't need it don't change at all. .NET's guidelines say the same: an event handler has just two parameters, the sender and e.

            Think of a parcel sent by courier. However much is packed inside, it's one parcel with one label, and the courier handles every parcel the same way. Packing one more thing in the box doesn't change the courier's job.

            **Gold changes, with the details:**

            ```
            Purse purse = new();
            purse.GoldChanged += ShowChange;

            purse.Earn(25);
            purse.Earn(10);

            void ShowChange(object? sender, GoldChangedEventArgs e) => Console.WriteLine($"Gold: {e.Before} -> {e.After}");

            class GoldChangedEventArgs(int before, int after) : EventArgs
            {
                public int Before { get; } = before;

                public int After { get; } = after;
            }

            class Purse
            {
                public int Gold { get; private set; }

                public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                public void Earn(int amount)
                {
                    int before = Gold;
                    Gold += amount;
                    GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                }
            }
            ```

            ```text
            Gold: 0 -> 25
            Gold: 25 -> 35
            ```

            **Piece by piece:**

            - GoldChangedEventArgs derives from EventArgs (lesson 2.8.1). Its name is the event's name with EventArgs on the end, which is .NET's custom. Its primary constructor takes the details, and get-only properties keep them.
            - `EventHandler<GoldChangedEventArgs>` is EventHandler with your details class as its type argument (unit 2.13). Its handlers take `(object? sender, GoldChangedEventArgs e)`.
            - Each raise makes a new details object with this raise's values: `new GoldChangedEventArgs(before, Gold)`. Earn keeps the old gold in before, makes the change, then raises.
            - ShowChange reads e.Before and e.After with no check and no cast: e is already a GoldChangedEventArgs. Only the sender still needs checking, if a handler wants it.

            **Read-only details.** Every handler is handed the same details object, one after another. If one handler could change e.After, the next would see the changed value. So details have get-only properties, set once, when the object is made.

            **A class, not a record.** A record can only derive from another record, and EventArgs is a class, so `record GoldChangedEventArgs(int Before, int After) : EventArgs;` is **CS8864**, Records may only inherit from object or another record. Details classes are ordinary classes.

            **The rules:**

            1. Put the details in a class derived from EventArgs, named for the event with EventArgs on the end.
            2. Give it get-only properties, set by its constructor.
            3. Declare the event as `EventHandler<YourEventArgs>?`.
            4. Raise it with `this` and a new details object.
            5. Handlers take `(object? sender, YourEventArgs e)` and read the details from e.

            **Common mistakes:**

            - Raising with no details: `GoldChanged?.Invoke(this, EventArgs.Empty);` is **CS1503**, Argument 2: cannot convert from 'System.EventArgs' to 'GoldChangedEventArgs'.
            - A handler for a different details type: subscribing `void Show(object? sender, LevelledUpEventArgs e)` to GoldChanged is **CS0123**: it doesn't match the delegate.
            - Making the details a record: **CS8864**.
            - Giving a detail a set accessor, so one handler can change what the next one reads. Nothing warns you.
            """,
        UnderTheHood = """
            **One generic delegate.** `EventHandler<TEventArgs>` is a generic delegate type: .NET declares it once, and `EventHandler<GoldChangedEventArgs>` is that delegate with your class filled in. Its handlers take an `object?` and a TEventArgs, and give back nothing, just like EventHandler's.

            **Must it be an EventArgs?** In today's .NET, C# doesn't force the type argument to derive from EventArgs, though early versions of .NET Framework did. Deriving from it is still the custom, and it buys you the next point.

            **One handler for every event.** Because every details class derives from EventArgs, a handler whose second parameter is a plain EventArgs fits every `EventHandler<T>` event too. A method group can take a more general parameter than its delegate type's (the contravariance of lesson 3.5.3), so one logging method can subscribe to GoldChanged, Slew and the rest, and check e's type to see which it got. The third example does exactly that.

            **Answers going back.** Details are nearly always read-only, but .NET has a few events whose details have a property that handlers set on purpose, as an answer. The publisher raises the event, then reads the property to see what the handlers decided. These events are raised just before something happens, so they're named with -ing, and a handler can call the thing off. The Challenge builds one: a Dying event that a charm can stop.

            **A new object each raise.** Each raise makes a details object on the heap, which the garbage collector clears away once the handlers are done with it. That costs very little. And when nobody is subscribed, `GoldChanged?.Invoke(...)` skips the whole call, arguments and all (lesson 3.5.2), so no details object is made at all.
            """,
        Examples =
        [
            new WorkedExample(
                "Before, after and the change",
                """
                Purse purse = new();
                purse.GoldChanged += ShowChange;
                purse.GoldChanged += WarnIfLow;

                purse.Earn(25);
                purse.Spend(18);
                purse.Spend(30);

                void ShowChange(object? sender, GoldChangedEventArgs e) => Console.WriteLine($"Gold: {e.Before} -> {e.After} (change {e.Change})");

                void WarnIfLow(object? sender, GoldChangedEventArgs e)
                {
                    if (e.After < 10)
                    {
                        Console.WriteLine("Your purse feels light.");
                    }
                }

                class GoldChangedEventArgs(int before, int after) : EventArgs
                {
                    public int Before { get; } = before;

                    public int After { get; } = after;

                    public int Change => After - Before;
                }

                class Purse
                {
                    public int Gold { get; private set; }

                    public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                    public void Earn(int amount) => SetGold(Gold + amount);

                    public void Spend(int amount)
                    {
                        if (amount > Gold)
                        {
                            Console.WriteLine($"You can't afford {amount} gold.");
                            return;
                        }

                        SetGold(Gold - amount);
                    }

                    private void SetGold(int gold)
                    {
                        int before = Gold;
                        Gold = gold;
                        GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                    }
                }
                """,
                """
                This prints:

                ```text
                Gold: 0 -> 25 (change 25)
                Gold: 25 -> 7 (change -18)
                Your purse feels light.
                You can't afford 30 gold.
                ```

                The details class has a computed property too (lesson 2.3.6): Change works itself out from Before and After, so the publisher doesn't have to send it. Both handlers get the same details object. WarnIfLow speaks up only when fewer than 10 gold are left: after spending 18, there are 7. The refused spend changes nothing, so SetGold never runs and nobody hears of it.

                **Try this:** add a handler that prints `A fine haul!` when the change is 20 or more.
                """),
            new WorkedExample(
                "A foe slain, with its reward",
                """
                Hunter ayla = new("Ayla");
                int xp = 0;
                ayla.Slew += (_, e) => xp += e.Xp;
                ayla.Slew += (sender, e) =>
                {
                    if (sender is Hunter hunter)
                    {
                        Console.WriteLine($"Log: {hunter.Name} slew a {e.Foe} for {e.Xp} XP.");
                    }
                };

                ayla.Slay("wolf", 40);
                ayla.Slay("boar", 55);
                Console.WriteLine($"Total XP: {xp}");

                class SlewEventArgs(string foe, int xp) : EventArgs
                {
                    public string Foe { get; } = foe;

                    public int Xp { get; } = xp;
                }

                class Hunter(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler<SlewEventArgs>? Slew;

                    public void Slay(string foe, int xp) => Slew?.Invoke(this, new SlewEventArgs(foe, xp));
                }
                """,
                """
                This prints:

                ```text
                Log: Ayla slew a wolf for 40 XP.
                Log: Ayla slew a boar for 55 XP.
                Total XP: 95
                ```

                Two details travel together in one SlewEventArgs. The first handler only needs e, so its sender is a discard; it adds the XP to a captured variable. The second uses both: the sender for the hunter's name, and e for the foe and the XP.

                **Try this:** add a third detail, `int Gold`, to SlewEventArgs, and a handler that counts it. Notice that the two handlers here don't change.
                """),
            new WorkedExample(
                "One logger for every event",
                """
                Purse purse = new();
                Hunter ayla = new("Ayla");
                purse.GoldChanged += Log;
                ayla.Slew += Log;

                ayla.Slay("rat");
                purse.Earn(3);
                ayla.Slay("bat");

                void Log(object? sender, EventArgs e)
                {
                    string what = e switch
                    {
                        GoldChangedEventArgs gold => $"gold went from {gold.Before} to {gold.After}",
                        SlewEventArgs slew => $"a {slew.Foe} was slain",
                        _ => "something happened",
                    };
                    Console.WriteLine($"Log: {what}.");
                }

                class GoldChangedEventArgs(int before, int after) : EventArgs
                {
                    public int Before { get; } = before;

                    public int After { get; } = after;
                }

                class SlewEventArgs(string foe) : EventArgs
                {
                    public string Foe { get; } = foe;
                }

                class Purse
                {
                    public int Gold { get; private set; }

                    public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                    public void Earn(int amount)
                    {
                        int before = Gold;
                        Gold += amount;
                        GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                    }
                }

                class Hunter(string name)
                {
                    public event EventHandler<SlewEventArgs>? Slew;

                    public void Slay(string foe)
                    {
                        Console.WriteLine($"{name} slays a {foe}.");
                        Slew?.Invoke(this, new SlewEventArgs(foe));
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla slays a rat.
                Log: a rat was slain.
                Log: gold went from 0 to 3.
                Ayla slays a bat.
                Log: a bat was slain.
                ```

                Log takes a plain EventArgs, yet it subscribes to two events with different details types. That works because both details classes derive from EventArgs, so any GoldChangedEventArgs or SlewEventArgs is an EventArgs. Inside, a switch expression with type patterns (unit 2.17) finds out which kind of details arrived.

                **Try this:** make Log also say who raised the event, using `sender is Purse` to tell the purse from the hunter.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Purse purse = new();
                purse.GoldChanged += (_, e) => Console.WriteLine($"{e.Before} to {e.After}");
                purse.Earn(4);
                purse.Earn(6);

                class GoldChangedEventArgs(int before, int after) : EventArgs
                {
                    public int Before { get; } = before;

                    public int After { get; } = after;
                }

                class Purse
                {
                    public int Gold { get; private set; }

                    public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                    public void Earn(int amount)
                    {
                        int before = Gold;
                        Gold += amount;
                        GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                    }
                }
                """,
                "What is the second line printed?",
                ["4 to 10", "0 to 10", "0 to 6", "6 to 10"],
                0,
                "The first Earn takes the gold from 0 to 4. The second starts from 4, adds 6, and raises with 4 as Before and 10 as After."),
            new PredictQuestion(
                """
                Troll troll = new();
                troll.Hit += (_, e) => e.Damage = 0;
                troll.Hit += (_, e) => Console.WriteLine(e.Damage);
                troll.TakeHit(9);

                class HitEventArgs(int damage) : EventArgs
                {
                    public int Damage { get; set; } = damage;
                }

                class Troll
                {
                    public event EventHandler<HitEventArgs>? Hit;

                    public void TakeHit(int damage) => Hit?.Invoke(this, new HitEventArgs(damage));
                }
                """,
                "What does this print?",
                ["0", "9", "Nothing: it doesn't compile, because e is read-only", "Nothing: the second handler never runs"],
                0,
                "Both handlers get the same details object. The first sets its Damage to 0 before the second reads it. That's why details are usually get-only."),
            new PredictQuestion(
                """
                class Purse
                {
                    public int Gold { get; private set; }

                    public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                    public void Earn(int amount)
                    {
                        Gold += amount;
                        GoldChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                """,
                "GoldChangedEventArgs derives from EventArgs. What happens with this Purse?",
                ["It doesn't compile: an EventArgs isn't a GoldChangedEventArgs", "Handlers get Before and After as 0", "It raises the event with no details", "It stops with a NullReferenceException"],
                0,
                "Every GoldChangedEventArgs is an EventArgs, but not the other way round. The event promises its handlers a GoldChangedEventArgs, so EventArgs.Empty won't do: CS1503."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold, with the details",
                Prompt = """
                    Write a class `GoldChangedEventArgs(int before, int after)` derived from EventArgs, with get-only properties `Before` and `After`. Write a class `Purse` with a property `Gold`, an event `GoldChanged` whose type is `EventHandler<GoldChangedEventArgs>`, and a method `Earn(int amount)` that raises it with the gold before and after.

                    Subscribe a handler `ShowChange` that prints `Gold: BEFORE -> AFTER`, then earn 25 and 10:

                    ```text
                    Gold: 0 -> 25
                    Gold: 25 -> 35
                    ```
                    """,
                ExpectedOutput = "Gold: 0 -> 25\nGold: 25 -> 35",
                MustContain = ["class GoldChangedEventArgs(int before, int after) : EventArgs", "EventHandler<GoldChangedEventArgs>? GoldChanged", "new GoldChangedEventArgs(", "void ShowChange(object? sender, GoldChangedEventArgs e)"],
                MustNotContain = ["0 -> 25", "25 -> 35"],
                Hint = "Earn keeps the old gold in a variable, changes Gold, then raises with this and new GoldChangedEventArgs(before, Gold).",
                Solution = """
                    Purse purse = new();
                    purse.GoldChanged += ShowChange;

                    purse.Earn(25);
                    purse.Earn(10);

                    void ShowChange(object? sender, GoldChangedEventArgs e) => Console.WriteLine($"Gold: {e.Before} -> {e.After}");

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;
                    }

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Earn(int amount)
                        {
                            int before = Gold;
                            Gold += amount;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "From Action to details",
                Prompt = """
                    This hero's Healed event hands over its details as an `Action<int, int>`. Change it to the standard shape: a class `HealedEventArgs(int before, int after)` derived from EventArgs, with get-only `Before` and `After`, and an event of type `EventHandler<HealedEventArgs>`. The listener becomes a lambda that takes a discard and e. It should still print:

                    ```text
                    Healed: 40 -> 65
                    Healed: 65 -> 100
                    ```
                    """,
                StarterCode = """
                    Hero hero = new(40);
                    hero.Healed += (before, after) => Console.WriteLine($"Healed: {before} -> {after}");

                    hero.Heal(25);
                    hero.Heal(50);

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event Action<int, int>? Healed;

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(100, Health + amount);
                            Healed?.Invoke(before, Health);
                        }
                    }
                    """,
                ExpectedOutput = "Healed: 40 -> 65\nHealed: 65 -> 100",
                MustContain = ["class HealedEventArgs(int before, int after) : EventArgs", "EventHandler<HealedEventArgs>? Healed", "e.Before", "e.After"],
                Hint = "The raise becomes Healed?.Invoke(this, new HealedEventArgs(before, Health)), and the listener (_, e) => ..., reading e.Before and e.After.",
                Solution = """
                    Hero hero = new(40);
                    hero.Healed += (_, e) => Console.WriteLine($"Healed: {e.Before} -> {e.After}");

                    hero.Heal(25);
                    hero.Heal(50);

                    class HealedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event EventHandler<HealedEventArgs>? Healed;

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(100, Health + amount);
                            Healed?.Invoke(this, new HealedEventArgs(before, Health));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Level up, with details",
                Prompt = """
                    In Emberfall, a hero's health is 50 + Level × 14 + Vigour × 10. Write a class `LevelledUpEventArgs(int level, int maxHealth)` derived from EventArgs, with get-only `Level` and `MaxHealth`, and a class `Hero` with:

                    - a constant `private const int Vigour = 3;`;
                    - properties `Xp`, starting at 0, and `Level`, starting at 1, and a computed property `MaxHealth` that uses the formula;
                    - an event `LevelledUp` of type `EventHandler<LevelledUpEventArgs>`;
                    - `AddXp(int amount)`, which adds the XP, prints `XP: N`, works out the level as 1 + Xp / 100, and, only if that's higher than before, sets Level and raises LevelledUp with the new level and max health.

                    Subscribe a handler `Announce` that prints `Level N! Max health is now M.`, then add 120, 60 and 20 XP:

                    ```text
                    XP: 120
                    Level 2! Max health is now 108.
                    XP: 180
                    XP: 200
                    Level 3! Max health is now 122.
                    ```
                    """,
                ExpectedOutput = "XP: 120\nLevel 2! Max health is now 108.\nXP: 180\nXP: 200\nLevel 3! Max health is now 122.",
                MustContain = ["class LevelledUpEventArgs(int level, int maxHealth) : EventArgs", "EventHandler<LevelledUpEventArgs>? LevelledUp", "const int Vigour = 3;"],
                MustNotContain = ["108", "122"],
                Hint = "Set Level before you raise, so MaxHealth already uses the new level: new LevelledUpEventArgs(Level, MaxHealth).",
                Solution = """
                    Hero hero = new();
                    hero.LevelledUp += Announce;

                    hero.AddXp(120);
                    hero.AddXp(60);
                    hero.AddXp(20);

                    void Announce(object? sender, LevelledUpEventArgs e) => Console.WriteLine($"Level {e.Level}! Max health is now {e.MaxHealth}.");

                    class LevelledUpEventArgs(int level, int maxHealth) : EventArgs
                    {
                        public int Level { get; } = level;

                        public int MaxHealth { get; } = maxHealth;
                    }

                    class Hero
                    {
                        private const int Vigour = 3;

                        public int Xp { get; private set; }

                        public int Level { get; private set; } = 1;

                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public event EventHandler<LevelledUpEventArgs>? LevelledUp;

                        public void AddXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"XP: {Xp}");

                            int level = 1 + Xp / 100;
                            if (level > Level)
                            {
                                Level = level;
                                LevelledUp?.Invoke(this, new LevelledUpEventArgs(Level, MaxHealth));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Slain, with the loot",
                Prompt = """
                    Write a class `SlewEventArgs(string foe, int gold)` derived from EventArgs, with get-only `Foe` and `Gold`, and a class `Hunter(string name)` with an event `Slew` of type `EventHandler<SlewEventArgs>` and a method `Slay(string foe, int gold)` that prints `NAME slays the FOE.` and raises Slew.

                    Keep `int total = 0;`, and subscribe a handler `TakeLoot` that adds the gold to total and prints `You loot N gold from the FOE.`. Ayla slays a bandit carrying 12 gold and a goblin carrying 5; then print the total:

                    ```text
                    Ayla slays the bandit.
                    You loot 12 gold from the bandit.
                    Ayla slays the goblin.
                    You loot 5 gold from the goblin.
                    Total: 17 gold
                    ```
                    """,
                ExpectedOutput = "Ayla slays the bandit.\nYou loot 12 gold from the bandit.\nAyla slays the goblin.\nYou loot 5 gold from the goblin.\nTotal: 17 gold",
                MustContain = ["class SlewEventArgs(string foe, int gold) : EventArgs", "EventHandler<SlewEventArgs>? Slew", "void TakeLoot(object? sender, SlewEventArgs e)"],
                MustNotContain = ["Total: 17", "loot 12"],
                Hint = "TakeLoot reads both details from e: e.Gold to add, and e.Foe to print. It uses total from the top of the program, so declare total before you subscribe it.",
                Solution = """
                    int total = 0;
                    Hunter ayla = new("Ayla");
                    ayla.Slew += TakeLoot;

                    ayla.Slay("bandit", 12);
                    ayla.Slay("goblin", 5);
                    Console.WriteLine($"Total: {total} gold");

                    void TakeLoot(object? sender, SlewEventArgs e)
                    {
                        total += e.Gold;
                        Console.WriteLine($"You loot {e.Gold} gold from the {e.Foe}.");
                    }

                    class SlewEventArgs(string foe, int gold) : EventArgs
                    {
                        public string Foe { get; } = foe;

                        public int Gold { get; } = gold;
                    }

                    class Hunter(string name)
                    {
                        public event EventHandler<SlewEventArgs>? Slew;

                        public void Slay(string foe, int gold)
                        {
                            Console.WriteLine($"{name} slays the {foe}.");
                            Slew?.Invoke(this, new SlewEventArgs(foe, gold));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest board",
                Prompt = """
                    Without looking back, write a class `QuestCompletedEventArgs(string title, int reward)` derived from EventArgs, with get-only `Title` and `Reward`, and a class `Quest(string title, int reward)` with an event `Completed` of type `EventHandler<QuestCompletedEventArgs>` and a method `Complete()`. The first time, Complete raises the event; after that, it prints `TITLE is already done.` instead.

                    Subscribe one handler, `PayOut`, to two quests: `Rats in the cellar` (10 gold) and `Wolves at the mill` (25 gold). It prints `Quest complete: TITLE. Reward: N gold.`. Complete the wolves, the rats, and the wolves again:

                    ```text
                    Quest complete: Wolves at the mill. Reward: 25 gold.
                    Quest complete: Rats in the cellar. Reward: 10 gold.
                    Wolves at the mill is already done.
                    ```
                    """,
                ExpectedOutput = "Quest complete: Wolves at the mill. Reward: 25 gold.\nQuest complete: Rats in the cellar. Reward: 10 gold.\nWolves at the mill is already done.",
                MustContain = ["class QuestCompletedEventArgs(string title, int reward) : EventArgs", "EventHandler<QuestCompletedEventArgs>? Completed", "void PayOut(object? sender, QuestCompletedEventArgs e)"],
                MustNotContain = ["Reward: 25", "Reward: 10"],
                Hint = "A private bool in Quest remembers that it's done. The details carry everything PayOut needs, so it never looks at the sender.",
                Solution = """
                    Quest rats = new("Rats in the cellar", 10);
                    Quest wolves = new("Wolves at the mill", 25);
                    rats.Completed += PayOut;
                    wolves.Completed += PayOut;

                    wolves.Complete();
                    rats.Complete();
                    wolves.Complete();

                    void PayOut(object? sender, QuestCompletedEventArgs e) => Console.WriteLine($"Quest complete: {e.Title}. Reward: {e.Reward} gold.");

                    class QuestCompletedEventArgs(string title, int reward) : EventArgs
                    {
                        public string Title { get; } = title;

                        public int Reward { get; } = reward;
                    }

                    class Quest(string title, int reward)
                    {
                        private bool done;

                        public event EventHandler<QuestCompletedEventArgs>? Completed;

                        public void Complete()
                        {
                            if (done)
                            {
                                Console.WriteLine($"{title} is already done.");
                                return;
                            }

                            done = true;
                            Completed?.Invoke(this, new QuestCompletedEventArgs(title, reward));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One log for two events",
                Prompt = """
                    Write two details classes derived from EventArgs: `HurtEventArgs(int damage)` with a get-only `Damage`, and `HealedEventArgs(int amount)` with a get-only `Amount`. Write a class `Hero` whose `Health` starts at 50, with an event `Hurt` of type `EventHandler<HurtEventArgs>`, an event `Healed` of type `EventHandler<HealedEventArgs>`, and methods `TakeDamage(int damage)` and `Heal(int amount)` that change Health and raise the right event.

                    Write one handler, `void Log(object? sender, EventArgs e)`, and subscribe it to both events. It uses a switch expression on e to print `Log: the hero took N damage.` or `Log: the hero healed N.`. Take 12 damage, heal 5, and print the health:

                    ```text
                    Log: the hero took 12 damage.
                    Log: the hero healed 5.
                    Health: 43
                    ```
                    """,
                ExpectedOutput = "Log: the hero took 12 damage.\nLog: the hero healed 5.\nHealth: 43",
                MustContain = ["void Log(object? sender, EventArgs e)", "hero.Hurt += Log;", "hero.Healed += Log;", "e switch"],
                MustNotContain = ["took 12", "healed 5"],
                Hint = "Log's second parameter is a plain EventArgs, so it fits both events. Inside, the switch's arms are type patterns, such as HurtEventArgs hurt => ..., with _ for anything else.",
                Solution = """
                    Hero hero = new();
                    hero.Hurt += Log;
                    hero.Healed += Log;

                    hero.TakeDamage(12);
                    hero.Heal(5);
                    Console.WriteLine($"Health: {hero.Health}");

                    void Log(object? sender, EventArgs e)
                    {
                        string entry = e switch
                        {
                            HurtEventArgs hurt => $"took {hurt.Damage} damage",
                            HealedEventArgs healed => $"healed {healed.Amount}",
                            _ => "did something",
                        };
                        Console.WriteLine($"Log: the hero {entry}.");
                    }

                    class HurtEventArgs(int damage) : EventArgs
                    {
                        public int Damage { get; } = damage;
                    }

                    class HealedEventArgs(int amount) : EventArgs
                    {
                        public int Amount { get; } = amount;
                    }

                    class Hero
                    {
                        public int Health { get; private set; } = 50;

                        public event EventHandler<HurtEventArgs>? Hurt;

                        public event EventHandler<HealedEventArgs>? Healed;

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                            Hurt?.Invoke(this, new HurtEventArgs(damage));
                        }

                        public void Heal(int amount)
                        {
                            Health += amount;
                            Healed?.Invoke(this, new HealedEventArgs(amount));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Details nobody can change",
                Prompt = """
                    The troll's armour handler works out how much damage gets through by changing the details themselves, so the log, which runs next, reports the wrong hit. Make HitEventArgs's Damage get-only, and have Armour work out what gets through in a variable of its own, so it prints:

                    ```text
                    Armour: the troll's hide turns 3, so 6 gets through.
                    Log: the troll was hit for 9.
                    ```
                    """,
                StarterCode = """
                    Troll troll = new();
                    troll.Hit += Armour;
                    troll.Hit += Log;

                    troll.TakeHit(9);

                    void Armour(object? sender, HitEventArgs e)
                    {
                        e.Damage -= 3;
                        Console.WriteLine($"Armour: the troll's hide turns 3, so {e.Damage} gets through.");
                    }

                    void Log(object? sender, HitEventArgs e) => Console.WriteLine($"Log: the troll was hit for {e.Damage}.");

                    class HitEventArgs(int damage) : EventArgs
                    {
                        public int Damage { get; set; } = damage;
                    }

                    class Troll
                    {
                        public event EventHandler<HitEventArgs>? Hit;

                        public void TakeHit(int damage) => Hit?.Invoke(this, new HitEventArgs(damage));
                    }
                    """,
                ExpectedOutput = "Armour: the troll's hide turns 3, so 6 gets through.\nLog: the troll was hit for 9.",
                MustContain = ["public int Damage { get; } = damage;"],
                MustNotContain = ["e.Damage -=", "e.Damage ="],
                Hint = "Once Damage has no set accessor, e.Damage -= 3 won't compile. Work out e.Damage - 3 into a local variable and print that.",
                Solution = """
                    Troll troll = new();
                    troll.Hit += Armour;
                    troll.Hit += Log;

                    troll.TakeHit(9);

                    void Armour(object? sender, HitEventArgs e)
                    {
                        int through = e.Damage - 3;
                        Console.WriteLine($"Armour: the troll's hide turns 3, so {through} gets through.");
                    }

                    void Log(object? sender, HitEventArgs e) => Console.WriteLine($"Log: the troll was hit for {e.Damage}.");

                    class HitEventArgs(int damage) : EventArgs
                    {
                        public int Damage { get; } = damage;
                    }

                    class Troll
                    {
                        public event EventHandler<HitEventArgs>? Hit;

                        public void TakeHit(int damage) => Hit?.Invoke(this, new HitEventArgs(damage));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The phoenix charm",
                Prompt = """
                    A phoenix charm can save the hero from one killing blow. Write:

                    - a class `DyingEventArgs(int damage)` derived from EventArgs, with a get-only `Damage` and a property `public bool Prevented { get; set; }`, which handlers set on purpose, as their answer;
                    - a class `Hero(int health)` with a `Health` property and an event `Dying` of type `EventHandler<DyingEventArgs>`. Its method `TakeDamage(int damage)` takes the damage off and prints `Health: N.` if the hero would still have more than 0. Otherwise it raises Dying first, then looks at Prevented: if a handler prevented the death, the hero is left on 1 health and it prints `You cling to life with 1 health.`; if not, health becomes 0 and it prints `You fall.`;
                    - a class `Charm` with a method `Protect(Hero hero)` that subscribes its private handler `Save`. Save sets Prevented, prints `A blow of N would kill you, but your phoenix charm flares and crumbles!`, and then unsubscribes itself from the hero (the sender), since the charm is dust.

                    A hero with 30 health, protected by a charm, takes hits of 12, 25 and 10:

                    ```text
                    Health: 18.
                    A blow of 25 would kill you, but your phoenix charm flares and crumbles!
                    You cling to life with 1 health.
                    You fall.
                    ```
                    """,
                ExpectedOutput = "Health: 18.\nA blow of 25 would kill you, but your phoenix charm flares and crumbles!\nYou cling to life with 1 health.\nYou fall.",
                MustContain = ["public bool Prevented { get; set; }", "EventHandler<DyingEventArgs>? Dying", "e.Prevented", "-= Save"],
                MustNotContain = ["A blow of 25"],
                Hint = "TakeDamage keeps its details object in a variable, DyingEventArgs e = new(damage);, raises Dying with it, and then reads e.Prevented. Save finds the hero to unsubscribe from in its sender: if (sender is Hero hero).",
                Solution = """
                    Hero hero = new(30);
                    Charm charm = new();
                    charm.Protect(hero);

                    hero.TakeDamage(12);
                    hero.TakeDamage(25);
                    hero.TakeDamage(10);

                    class DyingEventArgs(int damage) : EventArgs
                    {
                        public int Damage { get; } = damage;

                        public bool Prevented { get; set; }
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public event EventHandler<DyingEventArgs>? Dying;

                        public void TakeDamage(int damage)
                        {
                            if (Health - damage > 0)
                            {
                                Health -= damage;
                                Console.WriteLine($"Health: {Health}.");
                                return;
                            }

                            DyingEventArgs e = new(damage);
                            Dying?.Invoke(this, e);
                            if (e.Prevented)
                            {
                                Health = 1;
                                Console.WriteLine("You cling to life with 1 health.");
                            }
                            else
                            {
                                Health = 0;
                                Console.WriteLine("You fall.");
                            }
                        }
                    }

                    class Charm
                    {
                        public void Protect(Hero hero) => hero.Dying += Save;

                        private void Save(object? sender, DyingEventArgs e)
                        {
                            e.Prevented = true;
                            Console.WriteLine($"A blow of {e.Damage} would kill you, but your phoenix charm flares and crumbles!");
                            if (sender is Hero hero)
                            {
                                hero.Dying -= Save;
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
                Id = "3.7.5.d1",
                Prompt = """
                    This program should print `Gold: 0 -> 8`, but it doesn't compile: error **CS1503**, Argument 2: cannot convert from 'System.EventArgs' to 'GoldChangedEventArgs'. Raise the event with the details its handlers are promised.
                    """,
                BrokenCode = """
                    Purse purse = new();
                    purse.GoldChanged += (_, e) => Console.WriteLine($"Gold: {e.Before} -> {e.After}");
                    purse.Earn(8);

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;
                    }

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Earn(int amount)
                        {
                            int before = Gold;
                            Gold += amount;
                            GoldChanged?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 0 -> 8",
                Hint = "EventArgs.Empty is a plain EventArgs, with no Before or After. Make a new GoldChangedEventArgs from the gold before and after.",
                Solution = """
                    Purse purse = new();
                    purse.GoldChanged += (_, e) => Console.WriteLine($"Gold: {e.Before} -> {e.After}");
                    purse.Earn(8);

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;
                    }

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Earn(int amount)
                        {
                            int before = Gold;
                            Gold += amount;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.5.d2",
                Prompt = """
                    This program should print `The Wraith fades. 60 XP.`, but it doesn't compile: error **CS8864**, Records may only inherit from object or another record. Rewrite the details as a class with get-only properties.
                    """,
                BrokenCode = """
                    Hunter hunter = new();
                    hunter.Slew += (_, e) => Console.WriteLine($"The {e.Foe} fades. {e.Xp} XP.");
                    hunter.Slay("Wraith", 60);

                    record SlewEventArgs(string Foe, int Xp) : EventArgs;

                    class Hunter
                    {
                        public event EventHandler<SlewEventArgs>? Slew;

                        public void Slay(string foe, int xp) => Slew?.Invoke(this, new SlewEventArgs(foe, xp));
                    }
                    """,
                ExpectedOutput = "The Wraith fades. 60 XP.",
                Hint = "EventArgs is a class, and a record can only derive from a record. A class with a primary constructor, class SlewEventArgs(string foe, int xp) : EventArgs, and two get-only properties does the same job.",
                Solution = """
                    Hunter hunter = new();
                    hunter.Slew += (_, e) => Console.WriteLine($"The {e.Foe} fades. {e.Xp} XP.");
                    hunter.Slay("Wraith", 60);

                    class SlewEventArgs(string foe, int xp) : EventArgs
                    {
                        public string Foe { get; } = foe;

                        public int Xp { get; } = xp;
                    }

                    class Hunter
                    {
                        public event EventHandler<SlewEventArgs>? Slew;

                        public void Slay(string foe, int xp) => Slew?.Invoke(this, new SlewEventArgs(foe, xp));
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where do an event's details go with EventHandler<T>?",
                null,
                ["In a class derived from EventArgs, used as the type argument", "In extra parameters after e", "In static fields of the publisher", "In the sender"],
                0,
                "The details class is T. Every handler receives one as e, and new details mean new properties, not new parameters."),
            new QuizQuestion(
                "Why are a details class's properties usually get-only?",
                null,
                ["Every handler gets the same object, so one handler mustn't change what the next one reads", "EventArgs forbids set accessors", "So the details can be null", "So that the class can be a record"],
                0,
                "Handlers run one after another with one shared details object. Get-only properties make sure all of them see what the publisher sent."),
            new QuizQuestion(
                "Why can't GoldChangedEventArgs be a record?",
                null,
                ["A record can only derive from another record, and EventArgs is a class: CS8864", "Records can't have properties", "EventHandler<T> only takes structs", "It can: records work fine here"],
                0,
                "Records and classes can't be mixed in one family. A class with get-only properties does the job."),
            new QuizQuestion(
                "Which events can this method subscribe to?",
                "void Log(object? sender, EventArgs e)",
                ["Any EventHandler event, and any EventHandler<T> event whose T derives from EventArgs", "Only EventHandler events", "Only events of its own class", "None, because it has no details type"],
                0,
                "A method group may take a more general parameter than its delegate type's. Every details class is an EventArgs, so Log fits them all."),
            new QuizQuestion(
                "What's the usual name for the details class of an event called GoldChanged?",
                null,
                ["GoldChangedEventArgs", "GoldChangedHandler", "GoldDetails", "EventArgsGoldChanged"],
                0,
                ".NET's custom is the event's name with EventArgs on the end."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.5.c1", "How do you send details with an event, the .NET way?", "Put them in a class derived from EventArgs, such as GoldChangedEventArgs, and declare the event as EventHandler<GoldChangedEventArgs>?."),
            new RecapCard("3.7.5.c2", "How do you raise an EventHandler<T> event?", "With this and a new details object: GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));."),
            new RecapCard("3.7.5.c3", "Why are details usually get-only?", "Every handler is handed the same object, so a set accessor would let one handler change what the next one reads."),
            new RecapCard("3.7.5.c4", "Why can one handler taking a plain EventArgs subscribe to many events?", "Every details class derives from EventArgs, and a method group may take a more general parameter than its delegate type's."),
        ],
    };

    private static LessonContent EventMemoryLeaks() => new()
    {
        LessonId = "3.7.6",
        Concept = """
            A subscription is a reference. After `hero.GoldChanged += window.Show;`, the hero's event holds a delegate, and that delegate holds the window it was made from (lesson 3.5.3). A subscribed lambda holds every variable it captures (lesson 3.6.6). So for as long as the hero is alive, so is everything subscribed to its events, even after the rest of the game has forgotten all about it.

            A **memory leak** is memory a program keeps holding although it no longer needs it, such as an object kept alive because an event still refers to it. The garbage collector (lesson 2.11.2) can only free objects that nothing refers to, and a forgotten subscriber is still referred to: by the event.

            **Worse than wasted memory.** A forgotten subscriber doesn't just take up room. It still runs, every time the event is raised. In a game, that's a bug the player sees: a shop window that was closed long ago still reporting your gold, a finished quest still counting wolves.

            Think of leaving your name on the innkeeper's list for news of the caravan, then leaving town without crossing it off. Every time the caravan comes, she writes you a letter and leaves it in your old room, and that room can never be let to anyone else.

            **A leak you can see:**

            ```
            Hero hero = new();
            ShopWindow window = new("The general store");
            window.Open(hero);
            hero.Earn(10);

            window = new ShopWindow("The smithy");
            window.Open(hero);
            hero.Earn(5);

            class Hero
            {
                public int Gold { get; private set; }

                public event Action<int>? GoldChanged;

                public void Earn(int amount)
                {
                    Gold += amount;
                    GoldChanged?.Invoke(Gold);
                }
            }

            class ShopWindow(string title)
            {
                public void Open(Hero hero) => hero.GoldChanged += Show;

                private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
            }
            ```

            ```text
            The general store: you have 10 gold.
            The general store: you have 15 gold.
            The smithy: you have 15 gold.
            ```

            The program replaces the store's window with the smithy's, and nothing in it refers to the store's window any more, except the hero's event. So the old window is never freed, and it still answers every change of gold.

            **The fix: unsubscribe when you're done.** Every subscription needs a matching unsubscribe at the moment the subscriber stops caring. Give the subscriber a method that does it, and call that method when its job is over:

            ```
            public void Close(Hero hero) => hero.GoldChanged -= Show;
            ```

            With `window.Close(hero);` before the window is replaced, the store's window is no longer subscribed: it stops answering, and once nothing refers to it, the garbage collector can free it.

            **Who lives longer.** A leak happens when the publisher outlives the subscriber: the hero, a world clock, or a static event, which lasts as long as the program. A subscription to something short-lived is harmless. When a wolf has died and nothing refers to it any more, the garbage collector frees the wolf and its event's list together, so whatever was subscribed to it is free to go too.

            **Counting who's still there.** Outside code can't look inside an event, but the publisher can. A property such as `public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;` says how many methods are subscribed (lesson 3.5.7), which makes it easy to check that subscribers really do leave.

            **The rules:**

            1. When a subscriber's job is done, unsubscribe it, if the publisher will live longer than it.
            2. Give subscribers a method that unsubscribes, such as Close, Leave or Stop, and call it.
            3. To be able to unsubscribe a lambda, keep it in a variable or a field (lesson 3.7.3).
            4. Take the most care with static events and long-lived objects, such as the hero.
            5. A subscription to a short-lived publisher needs no clean-up.

            **Common mistakes:** none of these is an error or a warning, which is what makes them leaks.

            - Replacing or forgetting an object without unsubscribing it, so it lives on and keeps running.
            - Unsubscribing a lambda by writing it out again, so it stays subscribed.
            - Subscribing every time something opens, and never unsubscribing, so subscriptions pile up.
            - Subscribing a lambda that captures something big, such as a long list, to a long-lived event: the whole list stays in memory as long as the lambda is subscribed.
            """,
        UnderTheHood = """
            **The chain of references.** The garbage collector starts from what the program can still reach directly, such as the variables of methods that are running and static fields, and follows every reference from there. Anything it reaches stays; anything it can't reach is freed. The hero is reachable. Its event's hidden field refers to a delegate, and the delegate refers to the window. So the window is reachable too, and stays.

            **Circles are fine.** If the window also kept a reference to the hero, that wouldn't matter by itself. Once nothing reachable refers to either of them, the garbage collector frees both, even though they refer to each other. The danger is only ever something long-lived holding on to something short-lived.

            **Static events last for ever.** A static event's hidden field is a static field, and static fields are always reachable. So a subscriber to a static event stays alive until the program ends, unless it unsubscribes.

            **Weak events.** Some frameworks, such as WPF for Windows apps, offer weak events, which don't keep their subscribers alive. Plain C# events always do. In Unity, a script usually subscribes when it's switched on and unsubscribes when it's switched off: the same rule you've just learned.
            """,
        Examples =
        [
            new WorkedExample(
                "Closing the window",
                """
                Hero hero = new();
                ShopWindow store = new("The general store");
                store.Open(hero);
                hero.Earn(10);
                store.Close(hero);

                ShopWindow smithy = new("The smithy");
                smithy.Open(hero);
                hero.Earn(5);
                Console.WriteLine($"Listening to the hero: {hero.Listeners}");

                class Hero
                {
                    public int Gold { get; private set; }

                    public event Action<int>? GoldChanged;

                    public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                    public void Earn(int amount)
                    {
                        Gold += amount;
                        GoldChanged?.Invoke(Gold);
                    }
                }

                class ShopWindow(string title)
                {
                    public void Open(Hero hero) => hero.GoldChanged += Show;

                    public void Close(Hero hero) => hero.GoldChanged -= Show;

                    private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
                }
                """,
                """
                This prints:

                ```text
                The general store: you have 10 gold.
                The smithy: you have 15 gold.
                Listening to the hero: 1
                ```

                The store's window closes before the smithy's opens, and Close unsubscribes the very method Open subscribed. Only the smithy hears about the next 5 gold, and Listeners confirms that one subscriber is left, not two.

                **Try this:** remove the line `store.Close(hero);`, and watch both the ghost line and the count come back.
                """),
            new WorkedExample(
                "A lambda kept so it can leave",
                """
                Clock clock = new();
                List<string> journal = [];
                Action<int> write = hour => journal.Add($"Hour {hour}: the caravan moves on.");

                clock.Ticked += write;
                clock.Tick(1);
                clock.Tick(2);
                clock.Ticked -= write;
                clock.Tick(3);

                Console.WriteLine($"Journal lines: {journal.Count}. Listeners: {clock.Listeners}.");

                class Clock
                {
                    public event Action<int>? Ticked;

                    public int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                    public void Tick(int hour) => Ticked?.Invoke(hour);
                }
                """,
                """
                This prints:

                ```text
                Journal lines: 2. Listeners: 0.
                ```

                The lambda captures the journal, so while it's subscribed, the clock keeps the whole journal alive. Because the lambda is kept in `write`, -= can take it off again: the third tick finds nobody listening, and the clock no longer holds the journal.

                **Try this:** change the -= line to write the lambda out again instead of using write, and see Listeners stay at 1 and the journal grow to 3 lines.
                """),
            new WorkedExample(
                "A static event remembers everyone",
                """
                Campfire fire = new("the riverside camp");
                fire.Light();
                Weather.Rain();

                fire.PutOut();
                fire = new Campfire("the hilltop camp");
                fire.Light();
                Weather.Rain();
                Console.WriteLine($"Listening to the weather: {Weather.Listeners}");

                static class Weather
                {
                    public static event Action? Rained;

                    public static int Listeners => Rained?.GetInvocationList().Length ?? 0;

                    public static void Rain()
                    {
                        Console.WriteLine("Rain begins to fall.");
                        Rained?.Invoke();
                    }
                }

                class Campfire(string place)
                {
                    public void Light() => Weather.Rained += Hiss;

                    public void PutOut() => Weather.Rained -= Hiss;

                    private void Hiss() => Console.WriteLine($"The fire at {place} hisses in the rain.");
                }
                """,
                """
                This prints:

                ```text
                Rain begins to fall.
                The fire at the riverside camp hisses in the rain.
                Rain begins to fall.
                The fire at the hilltop camp hisses in the rain.
                Listening to the weather: 1
                ```

                Weather is a static class, so its event lasts as long as the program. A campfire that lit itself and never put itself out would stay subscribed for the rest of the game. PutOut unsubscribes the riverside fire before it's replaced, so the second rain reaches only the hilltop fire.

                **Try this:** take out `fire.PutOut();`, and see a fire that's no longer in the program hiss in the rain.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero hero = new();
                Companion bram = new("Bram");
                bram.Join(hero);
                bram = new Companion("Cole");
                bram.Join(hero);
                hero.Earn(4);

                class Hero
                {
                    public event Action<int>? GoldChanged;

                    public void Earn(int amount) => GoldChanged?.Invoke(amount);
                }

                class Companion(string name)
                {
                    public void Join(Hero hero) => hero.GoldChanged += Share;

                    private void Share(int gold) => Console.WriteLine($"{name} wants a share.");
                }
                """,
                "What does this print?",
                ["Bram wants a share., then Cole wants a share.", "Only Cole wants a share.", "Only Bram wants a share.", "Nothing: Bram's object has been freed"],
                0,
                "The variable now holds Cole, but Bram's object is still subscribed to the hero's event, which keeps it alive. It never unsubscribed, so it still asks for a share."),
            new PredictQuestion(
                """
                Clock clock = new();
                clock.Ticked += () => Console.WriteLine("Tick");
                clock.Ticked -= () => Console.WriteLine("Tick");
                Console.WriteLine(clock.Listeners);

                class Clock
                {
                    public event Action? Ticked;

                    public int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                    public void Tick() => Ticked?.Invoke();
                }
                """,
                "What does this print?",
                ["1", "0", "2", "It doesn't compile: CS0070"],
                0,
                "The lambda after -= is a different lambda, so nothing comes off, and the first one is still subscribed. A leak that compiles and runs without a word."),
            new PredictQuestion(
                """
                Clock clock = new();
                Candle candle = new(clock);
                clock.Tick();
                clock.Tick();
                Console.WriteLine(clock.Listeners);

                class Clock
                {
                    public event Action? Ticked;

                    public int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                    public void Tick() => Ticked?.Invoke();
                }

                class Candle
                {
                    private readonly Clock clock;

                    public Candle(Clock clock)
                    {
                        this.clock = clock;
                        clock.Ticked += BurnOut;
                    }

                    private void BurnOut()
                    {
                        Console.WriteLine("The candle gutters out.");
                        clock.Ticked -= BurnOut;
                    }
                }
                """,
                "What does this print?",
                ["The candle gutters out., then 0", "The candle gutters out. twice, then 0", "The candle gutters out., then 1", "Only 1"],
                0,
                "The candle subscribes when it's made, and unsubscribes itself the first time it's called. The second tick finds nobody, and Listeners is 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Close the window",
                Prompt = """
                    In this program, the general store's window is replaced by the smithy's, but it never unsubscribes, so it keeps reporting the hero's gold. Give ShopWindow a method `Close(Hero hero)` that unsubscribes Show, and call it before the window is replaced, so it prints:

                    ```text
                    The general store: you have 10 gold.
                    The smithy: you have 15 gold.
                    ```
                    """,
                StarterCode = """
                    Hero hero = new();
                    ShopWindow window = new("The general store");
                    window.Open(hero);
                    hero.Earn(10);

                    window = new ShopWindow("The smithy");
                    window.Open(hero);
                    hero.Earn(5);

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class ShopWindow(string title)
                    {
                        public void Open(Hero hero) => hero.GoldChanged += Show;

                        private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
                    }
                    """,
                ExpectedOutput = "The general store: you have 10 gold.\nThe smithy: you have 15 gold.",
                MustContain = ["public void Close(Hero hero)", "-= Show", "window.Close(hero);"],
                Hint = "Close is Open with -= instead of +=. Call it on the old window while the variable still holds it, before window = new ShopWindow(...).",
                Solution = """
                    Hero hero = new();
                    ShopWindow window = new("The general store");
                    window.Open(hero);
                    hero.Earn(10);
                    window.Close(hero);

                    window = new ShopWindow("The smithy");
                    window.Open(hero);
                    hero.Earn(5);

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class ShopWindow(string title)
                    {
                        public void Open(Hero hero) => hero.GoldChanged += Show;

                        public void Close(Hero hero) => hero.GoldChanged -= Show;

                        private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the listeners",
                Prompt = """
                    Write a class `Hero` with a `Gold` property, an event `GoldChanged` (an `Action<int>`, raised with the new gold), a method `Earn(int amount)`, and a property `Listeners` that counts the subscribed methods with GetInvocationList, or gives 0 when there are none.

                    Keep two lambdas in variables: `cheer`, which prints `The crowd cheers: N gold!`, and `grumble`, which prints `The miser grumbles: N gold.`. Subscribe both and print the listeners; earn 5; unsubscribe cheer and print the listeners; earn 5; unsubscribe grumble and print the listeners:

                    ```text
                    Listeners: 2
                    The crowd cheers: 5 gold!
                    The miser grumbles: 5 gold.
                    Listeners: 1
                    The miser grumbles: 10 gold.
                    Listeners: 0
                    ```
                    """,
                ExpectedOutput = "Listeners: 2\nThe crowd cheers: 5 gold!\nThe miser grumbles: 5 gold.\nListeners: 1\nThe miser grumbles: 10 gold.\nListeners: 0",
                MustContain = ["GetInvocationList()", "Action<int> cheer = ", "Action<int> grumble = ", "-= cheer", "-= grumble"],
                MustNotContain = ["Listeners: 2", "Listeners: 1", "Listeners: 0"],
                Hint = "Inside the class, GoldChanged is the hidden field, so GoldChanged?.GetInvocationList().Length ?? 0 counts it, and gives 0 when it's null.",
                Solution = """
                    Hero hero = new();
                    Action<int> cheer = gold => Console.WriteLine($"The crowd cheers: {gold} gold!");
                    Action<int> grumble = gold => Console.WriteLine($"The miser grumbles: {gold} gold.");

                    hero.GoldChanged += cheer;
                    hero.GoldChanged += grumble;
                    Console.WriteLine($"Listeners: {hero.Listeners}");
                    hero.Earn(5);

                    hero.GoldChanged -= cheer;
                    Console.WriteLine($"Listeners: {hero.Listeners}");
                    hero.Earn(5);

                    hero.GoldChanged -= grumble;
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A companion who leaves properly",
                Prompt = """
                    Write a class `Hero` with an event `Wounded` (an `Action<int>`), a `Listeners` property that counts its subscribers, and a method `TakeDamage(int damage)` that prints `You take N damage.` and raises Wounded. Write a class `Companion(string name)` with:

                    - `Join(Hero hero)`, which subscribes the companion's private method `Bandage` and prints `NAME joins you.`;
                    - `Leave(Hero hero)`, which unsubscribes Bandage and prints `NAME leaves.`;
                    - `Bandage`, which prints `NAME bandages your wound.`.

                    Bram joins, you take 10 damage, Bram leaves, you take 10 more, and then print the listeners:

                    ```text
                    Bram joins you.
                    You take 10 damage.
                    Bram bandages your wound.
                    Bram leaves.
                    You take 10 damage.
                    Listeners: 0
                    ```
                    """,
                ExpectedOutput = "Bram joins you.\nYou take 10 damage.\nBram bandages your wound.\nBram leaves.\nYou take 10 damage.\nListeners: 0",
                MustContain = ["class Companion(string name)", "+= Bandage", "-= Bandage", "GetInvocationList()"],
                MustNotContain = ["Listeners: 0"],
                Hint = "Bandage must take the int that Wounded hands over, even though it doesn't use it: private void Bandage(int damage).",
                Solution = """
                    Hero hero = new();
                    Companion bram = new("Bram");

                    bram.Join(hero);
                    hero.TakeDamage(10);
                    bram.Leave(hero);
                    hero.TakeDamage(10);
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    class Hero
                    {
                        public event Action<int>? Wounded;

                        public int Listeners => Wounded?.GetInvocationList().Length ?? 0;

                        public void TakeDamage(int damage)
                        {
                            Console.WriteLine($"You take {damage} damage.");
                            Wounded?.Invoke(damage);
                        }
                    }

                    class Companion(string name)
                    {
                        public void Join(Hero hero)
                        {
                            hero.Wounded += Bandage;
                            Console.WriteLine($"{name} joins you.");
                        }

                        public void Leave(Hero hero)
                        {
                            hero.Wounded -= Bandage;
                            Console.WriteLine($"{name} leaves.");
                        }

                        private void Bandage(int damage) => Console.WriteLine($"{name} bandages your wound.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Fires in the rain",
                Prompt = """
                    Write a static class `Weather` with a static event `Rained` (an Action), a static `Listeners` property, and a static method `Rain()` that prints `Rain begins to fall.` and raises Rained. Write a class `Campfire(string place)` with `Light()`, which subscribes its private method `Hiss`, `PutOut()`, which unsubscribes it, and `Hiss`, which prints `The fire at PLACE hisses.`.

                    Light fires at `the river camp` and `the hill camp`, and let it rain. Put out the river camp's fire, let it rain again, and print how many are still listening:

                    ```text
                    Rain begins to fall.
                    The fire at the river camp hisses.
                    The fire at the hill camp hisses.
                    Rain begins to fall.
                    The fire at the hill camp hisses.
                    Listening to the weather: 1
                    ```
                    """,
                ExpectedOutput = "Rain begins to fall.\nThe fire at the river camp hisses.\nThe fire at the hill camp hisses.\nRain begins to fall.\nThe fire at the hill camp hisses.\nListening to the weather: 1",
                MustContain = ["static event Action? Rained;", "Weather.Rained += Hiss", "Weather.Rained -= Hiss"],
                MustNotContain = ["Listening to the weather: 1"],
                Hint = "Everything in a static class is static, the Listeners property included. A campfire subscribes through the class's name: Weather.Rained += Hiss.",
                Solution = """
                    Campfire river = new("the river camp");
                    Campfire hill = new("the hill camp");
                    river.Light();
                    hill.Light();
                    Weather.Rain();

                    river.PutOut();
                    Weather.Rain();
                    Console.WriteLine($"Listening to the weather: {Weather.Listeners}");

                    static class Weather
                    {
                        public static event Action? Rained;

                        public static int Listeners => Rained?.GetInvocationList().Length ?? 0;

                        public static void Rain()
                        {
                            Console.WriteLine("Rain begins to fall.");
                            Rained?.Invoke();
                        }
                    }

                    class Campfire(string place)
                    {
                        public void Light() => Weather.Rained += Hiss;

                        public void PutOut() => Weather.Rained -= Hiss;

                        private void Hiss() => Console.WriteLine($"The fire at {place} hisses.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: open and close",
                Prompt = """
                    Without looking back, write a class `Hero` with a `Gold` property, an event `GoldChanged` (an `Action<int>`), a `Listeners` property and a method `Earn(int amount)`, and a class `ShopWindow(string title)` with `Open(Hero hero)`, `Close(Hero hero)` and a private `Show(int gold)` that prints `TITLE: you have N gold.`.

                    Open the general store's window, earn 10 and close it; open the smithy's window and earn 5; then print the listeners:

                    ```text
                    The general store: you have 10 gold.
                    The smithy: you have 15 gold.
                    Listening to the hero: 1
                    ```
                    """,
                ExpectedOutput = "The general store: you have 10 gold.\nThe smithy: you have 15 gold.\nListening to the hero: 1",
                MustContain = ["class ShopWindow(string title)", "+= Show", "-= Show", "GetInvocationList()"],
                MustNotContain = ["hero: 1"],
                Hint = "Open and Close are one line each, the same line with += and -=. Listeners lives in Hero, which is the only class that can see its event's list.",
                Solution = """
                    Hero hero = new();
                    ShopWindow store = new("The general store");
                    store.Open(hero);
                    hero.Earn(10);
                    store.Close(hero);

                    ShopWindow smithy = new("The smithy");
                    smithy.Open(hero);
                    hero.Earn(5);
                    Console.WriteLine($"Listening to the hero: {hero.Listeners}");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class ShopWindow(string title)
                    {
                        public void Open(Hero hero) => hero.GoldChanged += Show;

                        public void Close(Hero hero) => hero.GoldChanged -= Show;

                        private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The lambda that wouldn't leave",
                Prompt = """
                    The caravan should stop writing after the first hour, but its lambda never leaves the clock. Keep it in a variable, `Action<int> move`, and subscribe and unsubscribe that, so it prints:

                    ```text
                    Hour 1: the caravan moves on.
                    Listeners: 0
                    ```
                    """,
                StarterCode = """
                    Clock clock = new();
                    clock.Ticked += hour => Console.WriteLine($"Hour {hour}: the caravan moves on.");
                    clock.Tick(1);

                    clock.Ticked -= hour => Console.WriteLine($"Hour {hour}: the caravan moves on.");
                    clock.Tick(2);
                    Console.WriteLine($"Listeners: {clock.Listeners}");

                    class Clock
                    {
                        public event Action<int>? Ticked;

                        public int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                        public void Tick(int hour) => Ticked?.Invoke(hour);
                    }
                    """,
                ExpectedOutput = "Hour 1: the caravan moves on.\nListeners: 0",
                MustContain = ["Action<int> move = ", "clock.Ticked += move;", "clock.Ticked -= move;"],
                Hint = "A lambda written out a second time is a second method, so -= finds nothing to take off. Write it once, into move.",
                Solution = """
                    Clock clock = new();
                    Action<int> move = hour => Console.WriteLine($"Hour {hour}: the caravan moves on.");
                    clock.Ticked += move;
                    clock.Tick(1);

                    clock.Ticked -= move;
                    clock.Tick(2);
                    Console.WriteLine($"Listeners: {clock.Listeners}");

                    class Clock
                    {
                        public event Action<int>? Ticked;

                        public int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                        public void Tick(int hour) => Ticked?.Invoke(hour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A candle that lets go",
                Prompt = """
                    Write a static class `Clock` with a static event `Ticked` (an `Action<int>`, raised with the hour), a static `Listeners` property, and a static method `Tick(int hour)` that prints `Hour N.` and raises Ticked.

                    Write a class `Candle(string name, int hours)` with `Light()`, which subscribes its private method `Burn` and prints `You light the NAME.`. Each time Burn is called, the candle has one hour less. While it has hours left, Burn prints `The NAME burns lower.`; when none are left, it prints `The NAME gutters out.` and unsubscribes itself.

                    Light a `shrine candle` that lasts 2 hours, print the listeners, tick hours 1 to 3 with a for loop, and print the listeners again:

                    ```text
                    You light the shrine candle.
                    Listeners: 1
                    Hour 1.
                    The shrine candle burns lower.
                    Hour 2.
                    The shrine candle gutters out.
                    Hour 3.
                    Listeners: 0
                    ```
                    """,
                ExpectedOutput = "You light the shrine candle.\nListeners: 1\nHour 1.\nThe shrine candle burns lower.\nHour 2.\nThe shrine candle gutters out.\nHour 3.\nListeners: 0",
                MustContain = ["static event Action<int>? Ticked;", "Clock.Ticked += Burn", "Clock.Ticked -= Burn", "for ("],
                MustNotContain = ["Listeners: 1", "Listeners: 0"],
                Hint = "Keep the hours left in a private field that starts from the primary constructor: private int left = hours;. Burn takes the hour, even though it doesn't use it, because Ticked hands one over.",
                Solution = """
                    Candle candle = new("shrine candle", 2);
                    candle.Light();
                    Console.WriteLine($"Listeners: {Clock.Listeners}");

                    for (int hour = 1; hour <= 3; hour++)
                    {
                        Clock.Tick(hour);
                    }

                    Console.WriteLine($"Listeners: {Clock.Listeners}");

                    static class Clock
                    {
                        public static event Action<int>? Ticked;

                        public static int Listeners => Ticked?.GetInvocationList().Length ?? 0;

                        public static void Tick(int hour)
                        {
                            Console.WriteLine($"Hour {hour}.");
                            Ticked?.Invoke(hour);
                        }
                    }

                    class Candle(string name, int hours)
                    {
                        private int left = hours;

                        public void Light()
                        {
                            Clock.Ticked += Burn;
                            Console.WriteLine($"You light the {name}.");
                        }

                        private void Burn(int hour)
                        {
                            left--;
                            if (left > 0)
                            {
                                Console.WriteLine($"The {name} burns lower.");
                                return;
                            }

                            Console.WriteLine($"The {name} gutters out.");
                            Clock.Ticked -= Burn;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rooms that stop listening",
                Prompt = """
                    As the hero walks through town, the room they're in describes each passing hour. Write:

                    - a class `WorldClock` whose `Hour` starts at 18, with an event `HourPassed` (an `Action<int>`), a `Listeners` property, and a method `Advance()` that adds 1 to the hour and raises HourPassed with it;
                    - a class `Room(string name, string sound)` with `Enter(WorldClock clock)`, which prints `You enter the NAME.` and subscribes the room's private method `Listen`; `Leave(WorldClock clock)`, which unsubscribes it; and `Listen`, which prints `HOUR:00. SOUND`.

                    In the program, keep `Room? current = null;` and write a method `MoveTo(Room next)` that makes the current room leave, if there is one, then makes next the current room and enters it. Visit a `tavern` (`The fire crackles.`), a `market` (`Stalls are packing up.`) and a `chapel` (`A bell tolls.`) in a foreach loop, advancing the clock once in each, then print the listeners. Only the room you're in may hear the clock:

                    ```text
                    You enter the tavern.
                    19:00. The fire crackles.
                    You enter the market.
                    20:00. Stalls are packing up.
                    You enter the chapel.
                    21:00. A bell tolls.
                    Listeners: 1
                    ```
                    """,
                ExpectedOutput = "You enter the tavern.\n19:00. The fire crackles.\nYou enter the market.\n20:00. Stalls are packing up.\nYou enter the chapel.\n21:00. A bell tolls.\nListeners: 1",
                MustContain = ["Room? current = null;", "void MoveTo(Room next)", "current?.Leave(clock)", "-= Listen"],
                MustNotContain = ["Listeners: 1", "19:00", "20:00"],
                Hint = "MoveTo uses current and clock from the top of the program, as a local function can. current?.Leave(clock) does nothing on the first move, when there's no room yet. Without Leave, the tavern would still crackle at 20:00 and 21:00.",
                Solution = """
                    WorldClock clock = new();
                    Room[] rooms = [new("tavern", "The fire crackles."), new("market", "Stalls are packing up."), new("chapel", "A bell tolls.")];
                    Room? current = null;

                    foreach (Room room in rooms)
                    {
                        MoveTo(room);
                        clock.Advance();
                    }

                    Console.WriteLine($"Listeners: {clock.Listeners}");

                    void MoveTo(Room next)
                    {
                        current?.Leave(clock);
                        current = next;
                        next.Enter(clock);
                    }

                    class WorldClock
                    {
                        public int Hour { get; private set; } = 18;

                        public event Action<int>? HourPassed;

                        public int Listeners => HourPassed?.GetInvocationList().Length ?? 0;

                        public void Advance()
                        {
                            Hour++;
                            HourPassed?.Invoke(Hour);
                        }
                    }

                    class Room(string name, string sound)
                    {
                        public void Enter(WorldClock clock)
                        {
                            Console.WriteLine($"You enter the {name}.");
                            clock.HourPassed += Listen;
                        }

                        public void Leave(WorldClock clock) => clock.HourPassed -= Listen;

                        private void Listen(int hour) => Console.WriteLine($"{hour}:00. {sound}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.7.6.d1",
                Prompt = """
                    Bram says he leaves, but he goes on bandaging. Fix Leave, so the program prints:

                    ```text
                    Bram joins you.
                    You take 8 damage.
                    Bram bandages your wound.
                    Bram leaves.
                    You take 6 damage.
                    Listeners: 0
                    ```
                    """,
                BrokenCode = """
                    Hero hero = new();
                    Companion bram = new("Bram");

                    bram.Join(hero);
                    hero.TakeDamage(8);
                    bram.Leave(hero);
                    hero.TakeDamage(6);
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    class Hero
                    {
                        public event Action<int>? Wounded;

                        public int Listeners => Wounded?.GetInvocationList().Length ?? 0;

                        public void TakeDamage(int damage)
                        {
                            Console.WriteLine($"You take {damage} damage.");
                            Wounded?.Invoke(damage);
                        }
                    }

                    class Companion(string name)
                    {
                        public void Join(Hero hero)
                        {
                            hero.Wounded += Bandage;
                            Console.WriteLine($"{name} joins you.");
                        }

                        public void Leave(Hero hero) => Console.WriteLine($"{name} leaves.");

                        private void Bandage(int damage) => Console.WriteLine($"{name} bandages your wound.");
                    }
                    """,
                ExpectedOutput = "Bram joins you.\nYou take 8 damage.\nBram bandages your wound.\nBram leaves.\nYou take 6 damage.\nListeners: 0",
                Hint = "Leave says goodbye, but the hero's event still holds Bram's Bandage. Every += needs a matching -=.",
                Solution = """
                    Hero hero = new();
                    Companion bram = new("Bram");

                    bram.Join(hero);
                    hero.TakeDamage(8);
                    bram.Leave(hero);
                    hero.TakeDamage(6);
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    class Hero
                    {
                        public event Action<int>? Wounded;

                        public int Listeners => Wounded?.GetInvocationList().Length ?? 0;

                        public void TakeDamage(int damage)
                        {
                            Console.WriteLine($"You take {damage} damage.");
                            Wounded?.Invoke(damage);
                        }
                    }

                    class Companion(string name)
                    {
                        public void Join(Hero hero)
                        {
                            hero.Wounded += Bandage;
                            Console.WriteLine($"{name} joins you.");
                        }

                        public void Leave(Hero hero)
                        {
                            hero.Wounded -= Bandage;
                            Console.WriteLine($"{name} leaves.");
                        }

                        private void Bandage(int damage) => Console.WriteLine($"{name} bandages your wound.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.6.d2",
                Prompt = """
                    This shop window closes, but it goes on reporting the hero's gold, and the hero still has a listener at the end. Fix ShopWindow so Close really unsubscribes, and the program prints:

                    ```text
                    The general store: you have 10 gold.
                    Listening to the hero: 0
                    ```
                    """,
                BrokenCode = """
                    Hero hero = new();
                    ShopWindow store = new("The general store");
                    store.Open(hero);
                    hero.Earn(10);
                    store.Close(hero);
                    hero.Earn(5);
                    Console.WriteLine($"Listening to the hero: {hero.Listeners}");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class ShopWindow(string title)
                    {
                        public void Open(Hero hero) => hero.GoldChanged += gold => Console.WriteLine($"{title}: you have {gold} gold.");

                        public void Close(Hero hero) => hero.GoldChanged -= gold => Console.WriteLine($"{title}: you have {gold} gold.");
                    }
                    """,
                ExpectedOutput = "The general store: you have 10 gold.\nListening to the hero: 0",
                Hint = "Open and Close each write their own lambda, so they're two different methods, and Close takes nothing off. Give the method a name, a private Show, and subscribe and unsubscribe that.",
                Solution = """
                    Hero hero = new();
                    ShopWindow store = new("The general store");
                    store.Open(hero);
                    hero.Earn(10);
                    store.Close(hero);
                    hero.Earn(5);
                    Console.WriteLine($"Listening to the hero: {hero.Listeners}");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class ShopWindow(string title)
                    {
                        public void Open(Hero hero) => hero.GoldChanged += Show;

                        public void Close(Hero hero) => hero.GoldChanged -= Show;

                        private void Show(int gold) => Console.WriteLine($"{title}: you have {gold} gold.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a memory leak?",
                null,
                ["Memory a program keeps holding although it no longer needs it", "A crash when the phone runs out of memory", "Memory freed while it's still in use", "A variable that's declared but never used"],
                0,
                "Leaked memory is still in use as far as .NET can tell, because something still refers to it, so it's never freed."),
            new QuizQuestion(
                "Why does a forgotten, subscribed shop window stay alive?",
                null,
                ["The hero's event holds a delegate, and the delegate refers to the window", "Windows are static", "The garbage collector never frees objects with methods", "Because ShopWindow is a class, not a struct"],
                0,
                "The garbage collector follows references from the hero, through its event's field and the delegate, to the window, so the window counts as in use."),
            new QuizQuestion(
                "When is a subscription that's never undone harmless?",
                null,
                ["When the publisher doesn't outlive the subscriber, such as one wolf's Died event", "Never: every subscription must be undone", "Whenever the subscriber is a lambda", "Whenever the event is static"],
                0,
                "Once the short-lived publisher can't be reached, it's freed together with its list. The trouble is a long-lived publisher holding short-lived subscribers."),
            new QuizQuestion(
                "How do you stop a subscriber leaking?",
                null,
                ["Unsubscribe it with -= when its job is done, from a method such as Close", "Set the variable that holds it to null", "Make the event private", "Subscribe it a second time"],
                0,
                "Setting your own variable to null doesn't help: the event still refers to the subscriber. Only -= takes it off the event's list."),
            new QuizQuestion(
                "Why are static events the riskiest for leaks?",
                null,
                ["They last as long as the program, so a subscriber stays alive until it unsubscribes", "They can't be unsubscribed from", "They make a copy of every subscriber", "They can only hold lambdas"],
                0,
                "A static event's hidden field is a static field, which the garbage collector can always reach."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.6.c1", "What is a memory leak?", "Memory a program keeps holding although it no longer needs it, such as an object kept alive because an event still refers to it."),
            new RecapCard("3.7.6.c2", "Why does subscribing keep an object alive?", "The event holds a delegate, and a delegate made from an object's method refers to that object. A lambda keeps whatever it captures."),
            new RecapCard("3.7.6.c3", "How do you avoid event leaks?", "Unsubscribe with -= when the subscriber's job is done, from a method such as Close or Leave. Keep lambdas in variables so they can be taken off."),
            new RecapCard("3.7.6.c4", "When does a forgotten subscription matter?", "When the publisher outlives the subscriber: the hero, a world clock or a static event. A short-lived publisher takes its list with it."),
        ],
    };

    private static LessonContent CustomEventAccessors() => new()
    {
        LessonId = "3.7.7",
        Concept = """
            Since lesson 3.7.1, a line such as `public event Action? Died;` has done two jobs at once. It makes a hidden field to keep the subscribers in, and it makes add and remove, which += and -= use from outside. An event declared that way, with a semicolon and nothing more, is a **field-like event**. You can write add and remove yourself instead, the way you write a property's get and set (lesson 2.3.2). The add and remove blocks of an event, which run when a method subscribes or unsubscribes, are its **event accessors**.

            **Why you'd want it.** Most events never need them; Microsoft's own docs say the ones C# writes are enough for most programs. But when you want code to run as subscribers come and go, the accessors are the place for it: turn away a method that's already subscribed, report who's listening while you test, or pass subscribers straight on to another object's event, so callers never need to know that object exists.

            Think of the clerk at the guild hall who keeps the list of members who want news. Normally any name just goes on the end of the list. A careful clerk checks first: is this name on the list already?

            **An event with accessors of its own:**

            ```
            Bell bell = new();
            bell.Rang += Guards;
            bell.Rang += Guards;
            bell.Ring();

            void Guards() => Console.WriteLine("The guards come running.");

            class Bell
            {
                private Action? rang;

                public event Action? Rang
                {
                    add
                    {
                        rang -= value;
                        rang += value;
                    }
                    remove
                    {
                        rang -= value;
                    }
                }

                public void Ring()
                {
                    Console.WriteLine("Clang!");
                    rang?.Invoke();
                }
            }
            ```

            ```text
            Clang!
            The guards come running.
            ```

            **Piece by piece:**

            - `private Action? rang;` is the field that keeps the subscribers. With accessors of your own, C# doesn't make a hidden field: you make one, and keep the delegates in it yourself.
            - `public event Action? Rang { ... }` has braces after its name instead of a semicolon, like a property.
            - add runs on every `+=`. Inside it, `value` is the delegate being subscribed, as in a property's set. This add takes value off first and then puts it on, so a method can never be on the list twice: the second `+= Guards` changes nothing.
            - remove runs on every `-=`, with the delegate being unsubscribed as value.
            - Ring raises the field, `rang?.Invoke()`, not the event. An event with accessors has no field behind its name, so `Rang?.Invoke()` doesn't compile, even inside the class.

            **Short accessors.** Like a property's, an accessor can be written with =>, as in `remove => rang -= value;`.

            **Passing subscribers on.** An event's accessors don't have to keep anything at all. They can hand each subscriber to another object's event:

            ```
            class Hero
            {
                private readonly Purse purse = new();

                public event Action<int>? GoldChanged
                {
                    add => purse.GoldChanged += value;
                    remove => purse.GoldChanged -= value;
                }

                public void Loot(int gold) => purse.Earn(gold);
            }
            ```

            Code outside subscribes to the hero's GoldChanged. The methods really go on the purse's event, and the purse raises them, but nobody outside needs to know the purse is there.

            **The rules:**

            1. Write both add and remove, in braces after the event's name.
            2. In each, value is the delegate being subscribed or unsubscribed.
            3. Keep the delegates in a field of your own, and raise the field, not the event.
            4. With accessors, the event's name can only be used with += and -=, even inside its class.
            5. Write accessors only when you need code to run as subscribers come and go. Otherwise, a field-like event is simpler.

            **Common mistakes:**

            - Only one accessor: **CS0065**, 'Bell.Rang': event property must have both add and remove accessors.
            - Raising through the event's name: `Rang?.Invoke();` is **CS0079**, The event 'Bell.Rang' can only appear on the left hand side of += or -=. Raise the field.
            - An add that forgets to store value. Every subscriber is quietly dropped, and raising the event calls nobody.
            - Writing `Rang += value;` inside Rang's own add. That runs add again, which runs it again, for ever, until the program stops with a stack overflow (lesson 1.14.4). Add to the field, rang, not to the event.
            """,
        UnderTheHood = """
            **Two methods underneath.** Each accessor becomes a method of its own, add_Rang and remove_Rang, each taking value as its parameter. From outside the class, += and -= turn into calls to them. That's why they're all outside code can ever do with an event: they're the only two methods there are.

            **What a field-like event gives you.** `public event Action? Died;` is short for a private field and two accessors that add to it and remove from it. The C# specification also promises that those accessors are thread safe: if two parts of a program running at the same moment subscribe at once, neither subscription is lost. Accessors you write yourself don't get that for free. A game's rules usually run one step at a time, so here it doesn't matter.

            **Like properties.** A property is a pair of accessors that may or may not have a field behind them, and so is an event. A field-like event is to an event what an auto-property is to a property (lesson 2.3.3).

            **Where else you'll meet them.** Interfaces can list events too (unit 2.10). A class that implements an interface's event explicitly (lesson 2.10.7) must write that event's add and remove itself; C# won't write them for it. And an event can be abstract, with no accessors at all, for each derived class to supply.
            """,
        Words =
        [
            new GlossaryWord("field-like event", "An event declared with a semicolon, such as public event Action? Died;, for which C# makes the hidden field and the add and remove accessors."),
        ],
        Examples =
        [
            new WorkedExample(
                "No one twice",
                """
                Bell bell = new();
                bell.Rang += Guards;
                bell.Rang += Guards;
                bell.Rang += Archers;
                bell.Ring();

                bell.Rang -= Guards;
                bell.Ring();

                void Guards() => Console.WriteLine("The guards come running.");
                void Archers() => Console.WriteLine("The archers string their bows.");

                class Bell
                {
                    private Action? rang;

                    public event Action? Rang
                    {
                        add
                        {
                            rang -= value;
                            rang += value;
                        }
                        remove
                        {
                            rang -= value;
                        }
                    }

                    public void Ring()
                    {
                        Console.WriteLine("Clang!");
                        rang?.Invoke();
                    }
                }
                """,
                """
                This prints:

                ```text
                Clang!
                The guards come running.
                The archers string their bows.
                Clang!
                The archers string their bows.
                ```

                The second `+= Guards` runs add again, which takes Guards off and puts it back on, so the guards are on the list once. That's also why one `-= Guards` is enough to remove them completely. With a field-like event, they'd have been called twice on the first ring, and once more on the second.

                **Try this:** make Rang a field-like event again, by replacing the braces and everything in them with a semicolon and raising Rang instead of rang, and count the guards.
                """),
            new WorkedExample(
                "Who's listening?",
                """
                Shrine shrine = new();
                shrine.Blessed += Heal;
                shrine.Blessed += Cheer;
                shrine.Blessed -= Cheer;
                shrine.Pray();

                void Heal() => Console.WriteLine("Your wounds close.");
                void Cheer() => Console.WriteLine("You feel brave.");

                class Shrine
                {
                    private Action? blessed;

                    public event Action? Blessed
                    {
                        add
                        {
                            blessed += value;
                            Console.WriteLine($"(Listening: {Count})");
                        }
                        remove
                        {
                            blessed -= value;
                            Console.WriteLine($"(Listening: {Count})");
                        }
                    }

                    private int Count => blessed?.GetInvocationList().Length ?? 0;

                    public void Pray()
                    {
                        Console.WriteLine("You kneel at the shrine.");
                        blessed?.Invoke();
                    }
                }
                """,
                """
                This prints:

                ```text
                (Listening: 1)
                (Listening: 2)
                (Listening: 1)
                You kneel at the shrine.
                Your wounds close.
                ```

                Every subscribe and unsubscribe now reports how many are listening. Count works it out from the field each time, with GetInvocationList, so it's right even after a -= that took nothing off. Reports like this are handy while you're hunting a leak (lesson 3.7.6).

                **Try this:** unsubscribe Cheer a second time, and see the count stay at 1.
                """),
            new WorkedExample(
                "Passing subscribers on",
                """
                Hero hero = new();
                hero.GoldChanged += gold => Console.WriteLine($"Gold: {gold}");
                hero.Loot(8);
                hero.Loot(4);

                class Purse
                {
                    public int Gold { get; private set; }

                    public event Action<int>? GoldChanged;

                    public void Earn(int amount)
                    {
                        Gold += amount;
                        GoldChanged?.Invoke(Gold);
                    }
                }

                class Hero
                {
                    private readonly Purse purse = new();

                    public event Action<int>? GoldChanged
                    {
                        add => purse.GoldChanged += value;
                        remove => purse.GoldChanged -= value;
                    }

                    public void Loot(int gold) => purse.Earn(gold);
                }
                """,
                """
                This prints:

                ```text
                Gold: 8
                Gold: 12
                ```

                The lambda is subscribed to hero.GoldChanged, but the hero's add passes it straight on to the purse's event. The hero keeps no field for subscribers, and never raises anything: when Loot calls Earn, the purse raises its own event, and the lambda runs. The purse stays private, so the hero could swap it for something else later without changing any code outside.

                **Try this:** give Hero a second purse for its bank, and make GoldChanged subscribe each method to both purses.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Bell bell = new();
                bell.Rang += Guards;
                bell.Rang += Guards;
                bell.Rang += Guards;
                bell.Ring();

                void Guards() => Console.WriteLine("Guards!");

                class Bell
                {
                    private Action? rang;

                    public event Action? Rang
                    {
                        add
                        {
                            rang -= value;
                            rang += value;
                        }
                        remove => rang -= value;
                    }

                    public void Ring() => rang?.Invoke();
                }
                """,
                "How many times is Guards! printed?",
                ["Once", "Three times", "Twice", "Never"],
                0,
                "Each += runs add, which takes Guards off before putting it back. However many times it's subscribed, it's on the list once."),
            new PredictQuestion(
                """
                Bell bell = new();
                bell.Rang += () => Console.WriteLine("Guards!");
                bell.Ring();

                class Bell
                {
                    private Action? rang;

                    public event Action? Rang
                    {
                        add => Console.WriteLine("Someone subscribed.");
                        remove => rang -= value;
                    }

                    public void Ring()
                    {
                        Console.WriteLine("Clang!");
                        rang?.Invoke();
                    }
                }
                """,
                "What does this print?",
                ["Someone subscribed., then Clang!", "Someone subscribed., Clang!, then Guards!", "Clang!, then Guards!", "It doesn't compile: add must use value"],
                0,
                "add runs, but it never stores value, so the field stays null. Ring finds nobody to call. It compiles, which makes it an easy mistake to miss."),
            new PredictQuestion(
                """
                Shrine shrine = new();
                shrine.Blessed += Heal;
                shrine.Blessed -= Cheer;
                shrine.Blessed += Cheer;

                void Heal() { }
                void Cheer() { }

                class Shrine
                {
                    private Action? blessed;

                    public event Action? Blessed
                    {
                        add
                        {
                            blessed += value;
                            Console.Write($"{Count} ");
                        }
                        remove
                        {
                            blessed -= value;
                            Console.Write($"{Count} ");
                        }
                    }

                    private int Count => blessed?.GetInvocationList().Length ?? 0;

                    public void Pray() => blessed?.Invoke();
                }
                """,
                "What does this print?",
                ["1 1 2", "1 0 1", "1 2 3", "0 1 2"],
                0,
                "Heal goes on: 1. Taking off Cheer, which isn't there, does nothing, but remove still runs and reports 1. Then Cheer goes on: 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Accessors of your own",
                Prompt = """
                    Write a class `Bell` with a private field `private Action? rang;` and an event `Rang` with accessors of its own: add adds value to the field, and remove takes value off it. Its method `Ring()` prints `Clang!` and raises the field. Subscribe a lambda that prints `The guards come running.`, and ring the bell:

                    ```text
                    Clang!
                    The guards come running.
                    ```
                    """,
                ExpectedOutput = "Clang!\nThe guards come running.",
                MustContain = ["private Action? rang;", "rang += value", "rang -= value", "rang?.Invoke()"],
                Hint = "The event has braces where a field-like event has a semicolon, with add { ... } and remove { ... } inside. Ring raises rang, the field, not Rang.",
                Solution = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");
                    bell.Ring();

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add
                            {
                                rang += value;
                            }
                            remove
                            {
                                rang -= value;
                            }
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            rang?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Turn away the second",
                Prompt = """
                    In this program, Guards is subscribed twice by mistake, so the guards come running twice. Give Rang accessors of its own, keeping the subscribers in a private field `rang`, so that a method that's already subscribed is never added again. Don't remove either `+= Guards`. It should print:

                    ```text
                    Clang!
                    The guards come running.
                    ```
                    """,
                StarterCode = """
                    Bell bell = new();
                    bell.Rang += Guards;
                    bell.Rang += Guards;
                    bell.Ring();

                    void Guards() => Console.WriteLine("The guards come running.");

                    class Bell
                    {
                        public event Action? Rang;

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            Rang?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Clang!\nThe guards come running.",
                MustContain = ["private Action? rang;", "rang -= value;", "rang += value;", "rang?.Invoke()"],
                Hint = "In add, take value off the field before putting it on: if it wasn't there, -= does nothing. Then Ring must raise the field, because the event's name can no longer be raised.",
                Solution = """
                    Bell bell = new();
                    bell.Rang += Guards;
                    bell.Rang += Guards;
                    bell.Ring();

                    void Guards() => Console.WriteLine("The guards come running.");

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add
                            {
                                rang -= value;
                                rang += value;
                            }
                            remove
                            {
                                rang -= value;
                            }
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            rang?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Who's listening at the shrine?",
                Prompt = """
                    Write a class `Shrine` with a private field `blessed` and an event `Blessed` (an Action) whose add and remove change the field and then print `(Listening: N)`, where N comes from a private property `Count` that uses GetInvocationList, or is 0 when there's nobody. Its method `Pray()` prints `You kneel at the shrine.` and raises the field.

                    Write two methods, `Heal()`, which prints `Your wounds close.`, and `Cheer()`, which prints `You feel brave.`. Subscribe Heal and Cheer, unsubscribe Cheer, and pray:

                    ```text
                    (Listening: 1)
                    (Listening: 2)
                    (Listening: 1)
                    You kneel at the shrine.
                    Your wounds close.
                    ```
                    """,
                ExpectedOutput = "(Listening: 1)\n(Listening: 2)\n(Listening: 1)\nYou kneel at the shrine.\nYour wounds close.",
                MustContain = ["private Action? blessed;", "blessed += value", "blessed -= value", "GetInvocationList()"],
                MustNotContain = ["(Listening: 1)", "(Listening: 2)"],
                Hint = "Count is blessed?.GetInvocationList().Length ?? 0. Each accessor changes the field first, then prints the count, so the number is the one after the change.",
                Solution = """
                    Shrine shrine = new();
                    shrine.Blessed += Heal;
                    shrine.Blessed += Cheer;
                    shrine.Blessed -= Cheer;
                    shrine.Pray();

                    void Heal() => Console.WriteLine("Your wounds close.");
                    void Cheer() => Console.WriteLine("You feel brave.");

                    class Shrine
                    {
                        private Action? blessed;

                        public event Action? Blessed
                        {
                            add
                            {
                                blessed += value;
                                Console.WriteLine($"(Listening: {Count})");
                            }
                            remove
                            {
                                blessed -= value;
                                Console.WriteLine($"(Listening: {Count})");
                            }
                        }

                        private int Count => blessed?.GetInvocationList().Length ?? 0;

                        public void Pray()
                        {
                            Console.WriteLine("You kneel at the shrine.");
                            blessed?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Passing it on",
                Prompt = """
                    Write a class `Purse` with a `Gold` property, a field-like event `GoldChanged` (an `Action<int>`) and a method `Earn(int amount)` that raises it with the new gold. Then write a class `Hero` with a private purse, `private readonly Purse purse = new();`, an event `GoldChanged` whose add and remove pass each subscriber on to the purse's event, and a method `Loot(int gold)` that has the purse earn it.

                    Subscribe a lambda to the hero's GoldChanged that prints `Gold: N`, and loot 8 and then 4:

                    ```text
                    Gold: 8
                    Gold: 12
                    ```
                    """,
                ExpectedOutput = "Gold: 8\nGold: 12",
                MustContain = ["private readonly Purse purse = new();", "purse.GoldChanged += value", "purse.GoldChanged -= value", "hero.GoldChanged += "],
                Hint = "The hero's accessors can each be one line with =>: add => purse.GoldChanged += value;. The hero never raises anything itself: the purse does.",
                Solution = """
                    Hero hero = new();
                    hero.GoldChanged += gold => Console.WriteLine($"Gold: {gold}");
                    hero.Loot(8);
                    hero.Loot(4);

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class Hero
                    {
                        private readonly Purse purse = new();

                        public event Action<int>? GoldChanged
                        {
                            add => purse.GoldChanged += value;
                            remove => purse.GoldChanged -= value;
                        }

                        public void Loot(int gold) => purse.Earn(gold);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one of each",
                Prompt = """
                    Without looking back, write a class `Gong` with a private field `struck` and an event `Struck` (an Action) whose accessors never let the same method be subscribed twice, and a method `Strike()` that prints `BONG!` and raises the field.

                    Write `Monks()`, which prints `The monks wake.`, and `Bats()`, which prints `Bats pour out of the tower.`. Subscribe Monks, Monks again and Bats, and strike the gong:

                    ```text
                    BONG!
                    The monks wake.
                    Bats pour out of the tower.
                    ```
                    """,
                ExpectedOutput = "BONG!\nThe monks wake.\nBats pour out of the tower.",
                MustContain = ["private Action? struck;", "struck -= value;", "struck += value;", "struck?.Invoke()"],
                Hint = "The add accessor is the one that does the work: off, then on. remove just takes value off.",
                Solution = """
                    Gong gong = new();
                    gong.Struck += Monks;
                    gong.Struck += Monks;
                    gong.Struck += Bats;
                    gong.Strike();

                    void Monks() => Console.WriteLine("The monks wake.");
                    void Bats() => Console.WriteLine("Bats pour out of the tower.");

                    class Gong
                    {
                        private Action? struck;

                        public event Action? Struck
                        {
                            add
                            {
                                struck -= value;
                                struck += value;
                            }
                            remove
                            {
                                struck -= value;
                            }
                        }

                        public void Strike()
                        {
                            Console.WriteLine("BONG!");
                            struck?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The missing accessor",
                Prompt = """
                    This program doesn't compile: error **CS0065**, 'Bell.Rang': event property must have both add and remove accessors. Give Rang the accessor it's missing, so it prints:

                    ```text
                    Clang!
                    The guards come running.
                    Clang!
                    ```
                    """,
                StarterCode = """
                    Bell bell = new();
                    bell.Rang += Guards;
                    bell.Ring();

                    bell.Rang -= Guards;
                    bell.Ring();

                    void Guards() => Console.WriteLine("The guards come running.");

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add
                            {
                                rang += value;
                            }
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            rang?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Clang!\nThe guards come running.\nClang!",
                MustContain = ["rang -= value"],
                Hint = "An event with accessors needs both of them. remove is add's mirror image, with -= instead of +=.",
                Solution = """
                    Bell bell = new();
                    bell.Rang += Guards;
                    bell.Ring();

                    bell.Rang -= Guards;
                    bell.Ring();

                    void Guards() => Console.WriteLine("The guards come running.");

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add
                            {
                                rang += value;
                            }
                            remove
                            {
                                rang -= value;
                            }
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            rang?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Room for two",
                Prompt = """
                    The watchtower's horn can only be heard by two other towers. Write a class `Horn` with a private field `sounded` and an event `Sounded` (an Action). Its add accessor turns away a third subscriber: when two are already subscribed, it prints `The horn can't reach anyone else.` and adds nothing. Its method `Blow()` prints `The horn sounds!` and raises the field.

                    Write a class `Tower(string name)` with a method `LightBeacon()` that prints `NAME lights its beacon.`. Subscribe the north, east and west towers, in that order, and blow the horn:

                    ```text
                    The horn can't reach anyone else.
                    The horn sounds!
                    The north tower lights its beacon.
                    The east tower lights its beacon.
                    ```
                    """,
                ExpectedOutput = "The horn can't reach anyone else.\nThe horn sounds!\nThe north tower lights its beacon.\nThe east tower lights its beacon.",
                MustContain = ["private Action? sounded;", "GetInvocationList()", "sounded += value", "sounded -= value"],
                Hint = "In add, count the subscribers first, with sounded?.GetInvocationList().Length ?? 0. If there are already two, print the message and return, which ends the accessor.",
                Solution = """
                    Horn horn = new();
                    Tower north = new("The north tower");
                    Tower east = new("The east tower");
                    Tower west = new("The west tower");

                    horn.Sounded += north.LightBeacon;
                    horn.Sounded += east.LightBeacon;
                    horn.Sounded += west.LightBeacon;
                    horn.Blow();

                    class Tower(string name)
                    {
                        public void LightBeacon() => Console.WriteLine($"{name} lights its beacon.");
                    }

                    class Horn
                    {
                        private const int Reach = 2;
                        private Action? sounded;

                        public event Action? Sounded
                        {
                            add
                            {
                                if ((sounded?.GetInvocationList().Length ?? 0) >= Reach)
                                {
                                    Console.WriteLine("The horn can't reach anyone else.");
                                    return;
                                }

                                sounded += value;
                            }
                            remove
                            {
                                sounded -= value;
                            }
                        }

                        public void Blow()
                        {
                            Console.WriteLine("The horn sounds!");
                            sounded?.Invoke();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Weather you hear at once",
                Prompt = """
                    Anyone who starts listening for the weather should be told what it's like right now, without waiting for it to change. Write a class `Weather` with:

                    - a `Sky` property that starts as `clear`;
                    - a private field `changed` and an event `Changed` (an `Action<string>`) whose add accessor adds value to the field and then calls the new subscriber straight away with the sky as it is now; remove just takes value off;
                    - a method `Set(string sky)` that does nothing if the sky is already that, and otherwise changes it, prints `The weather turns to SKY.`, and raises the field.

                    Set the weather to rain. Then subscribe a farmer, who prints `Farmer: SKY? Good for the crops.`, set it to storm, subscribe a sailor, who prints `Sailor: SKY? I'm staying in port.`, and set it to clear. Each new listener hears the weather the moment it subscribes:

                    ```text
                    The weather turns to rain.
                    Farmer: rain? Good for the crops.
                    The weather turns to storm.
                    Farmer: storm? Good for the crops.
                    Sailor: storm? I'm staying in port.
                    The weather turns to clear.
                    Farmer: clear? Good for the crops.
                    Sailor: clear? I'm staying in port.
                    ```
                    """,
                ExpectedOutput = "The weather turns to rain.\nFarmer: rain? Good for the crops.\nThe weather turns to storm.\nFarmer: storm? Good for the crops.\nSailor: storm? I'm staying in port.\nThe weather turns to clear.\nFarmer: clear? Good for the crops.\nSailor: clear? I'm staying in port.",
                MustContain = ["private Action<string>? changed;", "changed += value", "value?.Invoke(Sky)", "changed?.Invoke(Sky)"],
                MustNotContain = ["Farmer: rain", "Sailor: storm"],
                Hint = "value is the new subscriber, so value?.Invoke(Sky) calls just that one, after it has been added. Set returns early when the sky doesn't change.",
                Solution = """
                    Weather weather = new();
                    weather.Set("rain");
                    weather.Changed += sky => Console.WriteLine($"Farmer: {sky}? Good for the crops.");
                    weather.Set("storm");
                    weather.Changed += sky => Console.WriteLine($"Sailor: {sky}? I'm staying in port.");
                    weather.Set("clear");

                    class Weather
                    {
                        private Action<string>? changed;

                        public string Sky { get; private set; } = "clear";

                        public event Action<string>? Changed
                        {
                            add
                            {
                                changed += value;
                                value?.Invoke(Sky);
                            }
                            remove
                            {
                                changed -= value;
                            }
                        }

                        public void Set(string sky)
                        {
                            if (sky == Sky)
                            {
                                return;
                            }

                            Sky = sky;
                            Console.WriteLine($"The weather turns to {Sky}.");
                            changed?.Invoke(Sky);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.7.7.d1",
                Prompt = """
                    This program should print the lines below, but it doesn't compile: error **CS0079**, The event 'Bell.Rang' can only appear on the left hand side of += or -=. Fix the way Ring raises the event:

                    ```text
                    Clang!
                    The guards come running.
                    ```
                    """,
                BrokenCode = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");
                    bell.Ring();

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add => rang += value;
                            remove => rang -= value;
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            Rang?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "Clang!\nThe guards come running.",
                Hint = "An event with accessors of its own has no field behind its name. The subscribers are kept in rang, so that's what Ring must raise.",
                Solution = """
                    Bell bell = new();
                    bell.Rang += () => Console.WriteLine("The guards come running.");
                    bell.Ring();

                    class Bell
                    {
                        private Action? rang;

                        public event Action? Rang
                        {
                            add => rang += value;
                            remove => rang -= value;
                        }

                        public void Ring()
                        {
                            Console.WriteLine("Clang!");
                            rang?.Invoke();
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.7.7.d2",
                Prompt = """
                    This program compiles and runs, but the shrine never blesses anyone: only its first line appears. Fix the add accessor, so it prints:

                    ```text
                    You kneel at the shrine.
                    Your wounds close.
                    ```
                    """,
                BrokenCode = """
                    Shrine shrine = new();
                    shrine.Blessed += () => Console.WriteLine("Your wounds close.");
                    shrine.Pray();

                    class Shrine
                    {
                        private Action? blessed;

                        public event Action? Blessed
                        {
                            add
                            {
                                blessed -= value;
                            }
                            remove
                            {
                                blessed -= value;
                            }
                        }

                        public void Pray()
                        {
                            Console.WriteLine("You kneel at the shrine.");
                            blessed?.Invoke();
                        }
                    }
                    """,
                ExpectedOutput = "You kneel at the shrine.\nYour wounds close.",
                Hint = "add runs on +=, and its job is to keep value in the field. What does this add do with value?",
                Solution = """
                    Shrine shrine = new();
                    shrine.Blessed += () => Console.WriteLine("Your wounds close.");
                    shrine.Pray();

                    class Shrine
                    {
                        private Action? blessed;

                        public event Action? Blessed
                        {
                            add
                            {
                                blessed += value;
                            }
                            remove
                            {
                                blessed -= value;
                            }
                        }

                        public void Pray()
                        {
                            Console.WriteLine("You kneel at the shrine.");
                            blessed?.Invoke();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What are an event's accessors?",
                null,
                ["Its add and remove blocks, which run on += and -=", "The methods subscribed to it", "A property's get and set", "The ?. and Invoke used to raise it"],
                0,
                "Every event has add and remove. A field-like event gets them from C#; with accessors of your own, you write them."),
            new QuizQuestion(
                "Inside an add accessor, what is value?",
                null,
                ["The delegate being subscribed", "Everything already subscribed", "The publisher", "How many subscribers there are"],
                0,
                "As in a property's set, value is what's being handed in: here, the delegate on the right of +=."),
            new QuizQuestion(
                "Why doesn't this compile, inside a class whose Rang event has accessors of its own?",
                "Rang?.Invoke();",
                ["There's no field behind the name, so it can only be used with += and -=: CS0079", "Events can never be raised", "Invoke needs an argument", "It does compile"],
                0,
                "With accessors of your own, C# makes no hidden field. Raise the field you keep the subscribers in."),
            new QuizQuestion(
                "What happens if an event has an add accessor and no remove?",
                null,
                ["It doesn't compile: CS0065 says it needs both", "Unsubscribing quietly does nothing", "C# writes the remove for you", "Nothing: remove is optional"],
                0,
                "An event that isn't field-like must have both add and remove."),
            new QuizQuestion(
                "When should you write an event's accessors yourself?",
                null,
                ["Only when code must run as subscribers come and go, such as turning away duplicates", "For every public event", "Whenever an event uses Action", "To make raising faster"],
                0,
                "The accessors C# writes are enough for most events, and they're also safe when two subscriptions happen at the same moment."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.7.c1", "What are event accessors?", "The add and remove blocks of an event, which run when a method subscribes with += or unsubscribes with -=. In each, value is that method's delegate."),
            new RecapCard("3.7.7.c2", "With accessors of your own, where do the subscribers go, and how do you raise them?", "In a private delegate field you declare yourself. Raise the field, as in rang?.Invoke(): the event's name can't be raised (CS0079)."),
            new RecapCard("3.7.7.c3", "What is a field-like event?", "One declared with a semicolon, such as public event Action? Died;, for which C# makes the hidden field and the add and remove accessors."),
            new RecapCard("3.7.7.c4", "How do accessors stop a method being subscribed twice?", "add takes value off the field before adding it: rang -= value; rang += value;."),
        ],
    };

    private static LessonContent ProjectAchievementsThatListen() => new()
    {
        LessonId = "3.7.8",
        Concept = """
            **What you'll build:** the hunting grounds of the Thornwood, where Ayla hunts foes, buys potions and earns achievements. The game's objects don't know the achievements exist. The hero only raises events: when a foe falls, and when the gold changes. Each achievement subscribes to the events it cares about, unlocks itself when its moment comes, tells the board, and then unsubscribes, so it never runs again and nothing leaks. Every idea in this unit has a job: events with EventHandler and EventHandler<T>, details classes derived from EventArgs, raising after each change and from one place, a protected method that raises an event for a family of classes, subscribing and unsubscribing, a count of listeners, and accessors of your own that turn away a method subscribed twice.

            **The Thornwood.** Six foes wait, in this order: a Goblin carrying 5 gold, a Rat with 1, a Goblin with 5, a Bandit with 8, a Goblin with 5 and a Skeleton with 3. A potion costs 4 gold. There are four achievements:

            - First blood: defeat your first foe.
            - Goblin bane: defeat 3 Goblins.
            - Deep pockets: hold 20 gold at once.
            - Big spender: spend 15 gold in all.

            When the last of them is unlocked, the hero earns a title: Warden of the Thornwood.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `status`, `hunt`, `hunt`, `buy`, `buy`, `hunt`, `hunt`, `achievements`, `hunt`, `buy`, `buy`, `buy`, `status`, `hunt`, `hunt`, `dance` and `done`, it prints:

            ```text
            Command?
            Gold: 0. Foes defeated: 0. Listeners: 5.
            Command?
            Ayla defeats the Goblin.
            *** Achievement unlocked: First blood ***
            You loot 5 gold. Gold: 5.
            Command?
            Ayla defeats the Rat.
            You loot 1 gold. Gold: 6.
            Command?
            You pay 4 gold. Gold: 2.
            You put a potion in your bag.
            Command?
            A potion costs 4 gold. You have 2.
            Command?
            Ayla defeats the Goblin.
            You loot 5 gold. Gold: 7.
            Command?
            Ayla defeats the Bandit.
            You loot 8 gold. Gold: 15.
            Command?
            [x] First blood: Defeat your first foe.
            [ ] Goblin bane: Defeat 3 Goblins.
            [ ] Deep pockets: Hold 20 gold at once.
            [ ] Big spender: Spend 15 gold in all.
            1 of 4 unlocked.
            Command?
            Ayla defeats the Goblin.
            *** Achievement unlocked: Goblin bane ***
            You loot 5 gold. Gold: 20.
            *** Achievement unlocked: Deep pockets ***
            Command?
            You pay 4 gold. Gold: 16.
            You put a potion in your bag.
            Command?
            You pay 4 gold. Gold: 12.
            You put a potion in your bag.
            Command?
            You pay 4 gold. Gold: 8.
            *** Achievement unlocked: Big spender ***
            Every achievement is yours! Title earned: Warden of the Thornwood.
            You put a potion in your bag.
            Command?
            Gold: 8. Foes defeated: 5. Listeners: 1.
            Command?
            Ayla defeats the Skeleton.
            You loot 3 gold. Gold: 11.
            Command?
            The Thornwood is quiet.
            Command?
            Try hunt, buy, status, achievements or done.
            Command?
            You leave the Thornwood with 11 gold and 4 of 4 achievements.
            ```

            **The pieces:**

            - `record Foe(string Name, int Gold)`.
            - Two details classes, derived from EventArgs: SlainEventArgs, with the foe's name, and GoldChangedEventArgs, with the gold before and after a change, and the change itself.
            - `class Hero`, the publisher: its Slain and GoldChanged events, Slay, Spend, a count of its listeners, and accessors of its own that turn away a second subscription to Slain.
            - ShowGold, a handler that prints every change of gold.
            - `abstract class Achievement`, with a title, a goal, an Earned event, and a protected Unlock that stops listening and raises Earned. Four achievements derive from it: FirstBlood, Slayer, Hoard and Spender.
            - `class Board`, which keeps the achievements, listens for each one being earned, and shows them all.
            - Hunt, Buy and Run, and the command loop.

            **The plan:**

            1. The hero and the details: Foe, the two details classes, Hero and ShowGold.
            2. Achievements that unlock themselves: Achievement, FirstBlood and Slayer.
            3. Gold achievements: Hoard and Spender.
            4. The board.
            5. Listening safely: a count of listeners, and accessors that turn away a second subscription.
            6. The Thornwood: the queue of foes, hunting and buying.
            7. Reading commands.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask what it needs. The line that unlocks Goblin bane appears in the middle of a hunt, between the defeat and the loot, so the achievement must hear about the defeat at the moment it happens: an event raised inside Slay, before the gold changes. `Listeners: 1` near the end says that every achievement has let go, and only ShowGold is still listening.

            **Draw who knows whom.** Draw an arrow from each class to the classes it refers to. The board knows its achievements; each achievement knows the hero; the hero knows nobody. That's the observer pattern doing its job: a fifth achievement is a new class and one line in the setup, with no change to Hero at all.

            **Pair every += with a -=.** Each achievement subscribes in its constructor and unsubscribes in StopListening, which Unlock calls. Write the two lines together, so neither is forgotten, and then let Listeners prove that they work. The board never unsubscribes from its achievements, and doesn't need to: they live exactly as long as the board does.

            **Test the edges.** Each step's tests try more than the easy path: a foe that isn't a Goblin, a spend that's refused, two achievements unlocked by a single hunt, a handler subscribed twice, a forest with no foes left, and a command the program doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller listener: the bestiary",
                """
                Hunter cole = new("Cole");
                Bestiary bestiary = new(cole);

                cole.Slay("Wolf");
                cole.Slay("Wolf");
                cole.Slay("Bat");
                bestiary.Show();

                class SlewEventArgs(string foe) : EventArgs
                {
                    public string Foe { get; } = foe;
                }

                class Hunter(string name)
                {
                    public string Name { get; } = name;

                    public event EventHandler<SlewEventArgs>? Slew;

                    public void Slay(string foe)
                    {
                        Console.WriteLine($"{Name} slays a {foe}.");
                        Slew?.Invoke(this, new SlewEventArgs(foe));
                    }
                }

                class Bestiary
                {
                    private readonly SortedSet<string> known = new();

                    public Bestiary(Hunter hunter) => hunter.Slew += Record;

                    public void Show() => Console.WriteLine($"Bestiary: {string.Join(", ", known)}");

                    private void Record(object? sender, SlewEventArgs e)
                    {
                        if (known.Add(e.Foe))
                        {
                            Console.WriteLine($"New bestiary entry: {e.Foe}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Cole slays a Wolf.
                New bestiary entry: Wolf.
                Cole slays a Wolf.
                Cole slays a Bat.
                New bestiary entry: Bat.
                Bestiary: Bat, Wolf
                ```

                The shape of step 1, with a listener of a different kind. The bestiary subscribes in its constructor and reads the foe from e. A SortedSet (lesson 3.2.8) keeps each kind once, and its Add gives back false for one it already knows, so the second wolf makes no new entry. The hunter never mentions the bestiary.

                **Try this:** make a second bestiary for the same hunter, and see both write their entries.
                """),
            new WorkedExample(
                "A smaller achievement: the medal",
                """
                Hunter cole = new("Cole");
                Medal medal = new(cole, 2);
                medal.Earned += (_, _) => Console.WriteLine("*** Medal earned: Monster hunter ***");

                cole.Slay("rat");
                Console.WriteLine($"Listening to Cole: {cole.Listeners}");
                cole.Slay("bat");
                cole.Slay("wolf");
                Console.WriteLine($"Listening to Cole: {cole.Listeners}");

                class SlewEventArgs(string foe) : EventArgs
                {
                    public string Foe { get; } = foe;
                }

                class Hunter(string name)
                {
                    public event EventHandler<SlewEventArgs>? Slew;

                    public int Listeners => Slew?.GetInvocationList().Length ?? 0;

                    public void Slay(string foe)
                    {
                        Console.WriteLine($"{name} slays a {foe}.");
                        Slew?.Invoke(this, new SlewEventArgs(foe));
                    }
                }

                class Medal
                {
                    private readonly Hunter hunter;
                    private readonly int goal;
                    private int kills;

                    public Medal(Hunter hunter, int goal)
                    {
                        this.hunter = hunter;
                        this.goal = goal;
                        hunter.Slew += OnSlew;
                    }

                    public event EventHandler? Earned;

                    private void OnSlew(object? sender, SlewEventArgs e)
                    {
                        kills++;
                        if (kills == goal)
                        {
                            hunter.Slew -= OnSlew;
                            Earned?.Invoke(this, EventArgs.Empty);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Cole slays a rat.
                Listening to Cole: 1
                Cole slays a bat.
                *** Medal earned: Monster hunter ***
                Cole slays a wolf.
                Listening to Cole: 0
                ```

                The shape of steps 2 and 5 in one small class. The medal is both a subscriber, to the hunter's Slew, and a publisher, of its own Earned. On the second kill it unsubscribes and then raises Earned with no details. The count of listeners shows it has really let go: the third kill reaches nobody.

                **Try this:** move the -= line to after the raise, and check that the output doesn't change. Then delete it, and watch the count stay at 1.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Bell bell = new();
                bell.Rang += Once;
                bell.Rang += Always;
                bell.Ring();
                bell.Ring();

                void Once()
                {
                    Console.WriteLine("Once");
                    bell.Rang -= Once;
                }

                void Always() => Console.WriteLine("Always");

                class Bell
                {
                    public event Action? Rang;

                    public void Ring() => Rang?.Invoke();
                }
                """,
                "What does this print?",
                ["Once, Always, Always", "Once, Always", "Once, Always, Once, Always", "Once, then nothing"],
                0,
                "Once unsubscribes itself during the first ring, but that ring carries on with the list it started with, so Always still runs. The second ring calls only Always."),
            new PredictQuestion(
                """
                Hero hero = new();
                EventHandler cheer = (_, _) => Console.WriteLine("Hurrah!");
                hero.Slain += cheer;
                hero.Slain += cheer;
                hero.Slay();

                class Hero
                {
                    private EventHandler? slain;

                    public event EventHandler? Slain
                    {
                        add
                        {
                            slain -= value;
                            slain += value;
                        }
                        remove => slain -= value;
                    }

                    public void Slay() => slain?.Invoke(this, EventArgs.Empty);
                }
                """,
                "How many times is Hurrah! printed?",
                ["Once", "Twice", "Never", "It doesn't compile: CS0079"],
                0,
                "The add accessor takes the delegate off before adding it, so the second += leaves just one. Slay raises the field, not the event, so it compiles."),
            new PredictQuestion(
                """
                abstract class Achievement
                {
                    public event EventHandler? Earned;

                    protected void Unlock() => Earned?.Invoke(this, EventArgs.Empty);
                }

                sealed class FirstBlood : Achievement
                {
                    public void Win() => Unlock();
                }
                """,
                "Why does FirstBlood call Unlock instead of raising Earned itself?",
                ["Only the class that declares an event can raise it, so a derived class raises it through a protected method", "Earned is private", "Sealed classes can't use events", "Unlock is faster than Invoke"],
                0,
                "Raising Earned from FirstBlood would be CS0070, even though FirstBlood inherits it. A protected method in the base class lets the family raise it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the hero and the details",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Achievements that listen` and has:

                    - a record `Foe(string Name, int Gold)`;
                    - a class `SlainEventArgs(string foe)` derived from EventArgs, with a get-only `Foe`, and a class `GoldChangedEventArgs(int before, int after)` derived from EventArgs, with get-only `Before` and `After` and a computed `Change`, which is After − Before;
                    - a class `Hero(string name)` with a get-only `Name`, and `Gold` and `Kills` properties that only the hero can change. It has two events, `Slain` of type `EventHandler<SlainEventArgs>` and `GoldChanged` of type `EventHandler<GoldChangedEventArgs>`, and three methods. `Slay(Foe foe)` adds 1 to Kills, prints `NAME defeats the FOE.`, raises Slain, and then adds the foe's gold. `bool Spend(int amount)` gives back false if the hero can't afford it, and otherwise takes the gold and gives back true. A private `SetGold(int gold)` is the one place the gold changes, and raises GoldChanged after the change;
                    - a handler `ShowGold(object? sender, GoldChangedEventArgs e)` that prints `You loot N gold. Gold: G.` when the change is more than 0, and `You pay N gold. Gold: G.` otherwise;
                    - `Hero hero = new("Ayla");`, with ShowGold subscribed to the hero's GoldChanged.

                    Test it with these lines:

                    ```
                    hero.Slain += (_, e) => Console.WriteLine($"(Slain: {e.Foe})");
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine(hero.Spend(4));
                    Console.WriteLine(hero.Spend(50));
                    Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}.");
                    ```

                    ```text
                    Ayla defeats the Goblin.
                    (Slain: Goblin)
                    You loot 5 gold. Gold: 5.
                    Ayla defeats the Rat.
                    (Slain: Rat)
                    You loot 1 gold. Gold: 6.
                    You pay 4 gold. Gold: 2.
                    True
                    False
                    Gold: 2. Foes defeated: 2.
                    ```
                    """,
                ExpectedOutput = "Ayla defeats the Goblin.\n(Slain: Goblin)\nYou loot 5 gold. Gold: 5.\nAyla defeats the Rat.\n(Slain: Rat)\nYou loot 1 gold. Gold: 6.\nYou pay 4 gold. Gold: 2.\nTrue\nFalse\nGold: 2. Foes defeated: 2.",
                MustContain = ["// Achievements that listen", "record Foe(string Name, int Gold)", "class SlainEventArgs(string foe) : EventArgs", "class GoldChangedEventArgs(int before, int after) : EventArgs", "EventHandler<SlainEventArgs>? Slain", "EventHandler<GoldChangedEventArgs>? GoldChanged", "void ShowGold(object? sender, GoldChangedEventArgs e)", "hero.GoldChanged += ShowGold;"],
                MustNotContain = ["You loot 5", "You pay 4"],
                Hint = "Slay and Spend both call SetGold, which keeps the gold before the change, sets it, and raises GoldChanged with new GoldChangedEventArgs(before, Gold). In ShowGold, the paid amount is -e.Change, since the change is negative.",
                Solution = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    hero.Slain += (_, e) => Console.WriteLine($"(Slain: {e.Foe})");
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine(hero.Spend(4));
                    Console.WriteLine(hero.Spend(50));
                    Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}.");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: achievements that unlock themselves",
                Prompt = """
                    Add an abstract class `Achievement(string title, string goal)` with get-only `Title` and `Goal`, a `bool Unlocked` property that only it can set, an event `Earned` (an EventHandler), a protected method `Unlock()` that sets Unlocked, calls `StopListening()` and then raises Earned with itself and EventArgs.Empty, and a `protected abstract void StopListening();`.

                    Then add two sealed classes derived from it, each with a constructor that subscribes its private handler `OnSlain` to the hero's Slain, and a StopListening that unsubscribes it:

                    - `FirstBlood(Hero hero)`, titled `First blood`, with the goal `Defeat your first foe.`, which unlocks on any defeat;
                    - `Slayer(Hero hero, string foe, int goal)`, titled `FOE bane`, with the goal `Defeat GOAL FOEs.`, which counts only the foes with that name and unlocks when the count reaches the goal.

                    Replace the test lines with these:

                    ```
                    FirstBlood firstBlood = new(hero);
                    Slayer goblinBane = new(hero, "Goblin", 2);
                    firstBlood.Earned += (_, _) => Console.WriteLine("(First blood earned)");
                    goblinBane.Earned += (_, _) => Console.WriteLine("(Goblin bane earned)");

                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    Console.WriteLine($"{firstBlood.Title}: {firstBlood.Unlocked}. {goblinBane.Title}: {goblinBane.Unlocked}. {goblinBane.Goal}");
                    ```

                    It should print:

                    ```text
                    Ayla defeats the Goblin.
                    (First blood earned)
                    You loot 5 gold. Gold: 5.
                    Ayla defeats the Rat.
                    You loot 1 gold. Gold: 6.
                    Ayla defeats the Goblin.
                    (Goblin bane earned)
                    You loot 5 gold. Gold: 11.
                    Ayla defeats the Goblin.
                    You loot 5 gold. Gold: 16.
                    First blood: True. Goblin bane: True. Defeat 2 Goblins.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    hero.Slain += (_, e) => Console.WriteLine($"(Slain: {e.Foe})");
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine(hero.Spend(4));
                    Console.WriteLine(hero.Spend(50));
                    Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}.");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }
                    """,
                ExpectedOutput = "Ayla defeats the Goblin.\n(First blood earned)\nYou loot 5 gold. Gold: 5.\nAyla defeats the Rat.\nYou loot 1 gold. Gold: 6.\nAyla defeats the Goblin.\n(Goblin bane earned)\nYou loot 5 gold. Gold: 11.\nAyla defeats the Goblin.\nYou loot 5 gold. Gold: 16.\nFirst blood: True. Goblin bane: True. Defeat 2 Goblins.",
                MustContain = ["abstract class Achievement(string title, string goal)", "protected void Unlock()", "protected abstract void StopListening();", "sealed class FirstBlood : Achievement", "sealed class Slayer : Achievement", "hero.Slain += OnSlain;", "hero.Slain -= OnSlain"],
                MustNotContain = ["Defeat 2 Goblins", "First blood: True"],
                Hint = "A derived class calls the base class's primary constructor with : base(\"First blood\", \"Defeat your first foe.\") after its own constructor's brackets. Only Achievement can raise Earned, which is why the derived classes call Unlock instead.",
                Solution = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    FirstBlood firstBlood = new(hero);
                    Slayer goblinBane = new(hero, "Goblin", 2);
                    firstBlood.Earned += (_, _) => Console.WriteLine("(First blood earned)");
                    goblinBane.Earned += (_, _) => Console.WriteLine("(Goblin bane earned)");

                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    Console.WriteLine($"{firstBlood.Title}: {firstBlood.Unlocked}. {goblinBane.Title}: {goblinBane.Unlocked}. {goblinBane.Goal}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: gold achievements",
                Prompt = """
                    Add two more sealed achievements, each subscribing its private handler `OnGoldChanged` to the hero's GoldChanged in its constructor, and unsubscribing it in StopListening:

                    - `Hoard(Hero hero, int target)`, titled `Deep pockets`, with the goal `Hold TARGET gold at once.`, which unlocks when the gold after a change is at least the target;
                    - `Spender(Hero hero, int target)`, titled `Big spender`, with the goal `Spend TARGET gold in all.`, which adds up the gold spent, from changes below 0, and unlocks when the total reaches the target.

                    Replace the test lines with these:

                    ```
                    Hoard hoard = new(hero, 9);
                    Spender spender = new(hero, 6);
                    hoard.Earned += (_, _) => Console.WriteLine("(Deep pockets earned)");
                    spender.Earned += (_, _) => Console.WriteLine("(Big spender earned)");

                    hero.Slay(new Foe("Bandit", 8));
                    hero.Spend(4);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Spend(3);
                    hero.Spend(1);
                    Console.WriteLine($"{hoard.Goal} {spender.Goal}");
                    ```

                    It should print:

                    ```text
                    Ayla defeats the Bandit.
                    You loot 8 gold. Gold: 8.
                    You pay 4 gold. Gold: 4.
                    Ayla defeats the Goblin.
                    You loot 5 gold. Gold: 9.
                    (Deep pockets earned)
                    You pay 3 gold. Gold: 6.
                    (Big spender earned)
                    You pay 1 gold. Gold: 5.
                    Hold 9 gold at once. Spend 6 gold in all.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    FirstBlood firstBlood = new(hero);
                    Slayer goblinBane = new(hero, "Goblin", 2);
                    firstBlood.Earned += (_, _) => Console.WriteLine("(First blood earned)");
                    goblinBane.Earned += (_, _) => Console.WriteLine("(Goblin bane earned)");

                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Rat", 1));
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    Console.WriteLine($"{firstBlood.Title}: {firstBlood.Unlocked}. {goblinBane.Title}: {goblinBane.Unlocked}. {goblinBane.Goal}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla defeats the Bandit.\nYou loot 8 gold. Gold: 8.\nYou pay 4 gold. Gold: 4.\nAyla defeats the Goblin.\nYou loot 5 gold. Gold: 9.\n(Deep pockets earned)\nYou pay 3 gold. Gold: 6.\n(Big spender earned)\nYou pay 1 gold. Gold: 5.\nHold 9 gold at once. Spend 6 gold in all.",
                MustContain = ["sealed class Hoard : Achievement", "sealed class Spender : Achievement", "hero.GoldChanged += OnGoldChanged;", "hero.GoldChanged -= OnGoldChanged"],
                MustNotContain = ["Hold 9 gold", "Spend 6 gold"],
                Hint = "Spender ignores changes of 0 or more. For a spend, e.Change is negative, so spent -= e.Change adds the amount spent.",
                Solution = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Hoard hoard = new(hero, 9);
                    Spender spender = new(hero, 6);
                    hoard.Earned += (_, _) => Console.WriteLine("(Deep pockets earned)");
                    spender.Earned += (_, _) => Console.WriteLine("(Big spender earned)");

                    hero.Slay(new Foe("Bandit", 8));
                    hero.Spend(4);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Spend(3);
                    hero.Spend(1);
                    Console.WriteLine($"{hoard.Goal} {spender.Goal}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the board",
                Prompt = """
                    Add a class `Board` that keeps a `List<Achievement>`, with:

                    - `Add(Achievement achievement)`, which adds it to the list and subscribes the board's private handler `OnEarned` to its Earned event;
                    - `Count`, how many achievements there are, and `UnlockedCount`, how many have been earned, which only the board can change;
                    - `Show()`, which prints each achievement as `[x] TITLE: GOAL` if it's unlocked or `[ ] TITLE: GOAL` if not, then `N of M unlocked.`;
                    - OnEarned, which uses the sender to print a banner with the earned achievement's title, exactly as in the output below, and, when every achievement is unlocked, `Every achievement is yours! Title earned: Warden of the Thornwood.`.

                    Add these lines to the setup, after the hero's:

                    ```
                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));
                    ```

                    Then replace the test lines with these:

                    ```
                    board.Show();
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Bandit", 15));
                    hero.Spend(12);
                    hero.Spend(3);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    board.Show();
                    ```

                    It should print:

                    ```text
                    [ ] First blood: Defeat your first foe.
                    [ ] Goblin bane: Defeat 3 Goblins.
                    [ ] Deep pockets: Hold 20 gold at once.
                    [ ] Big spender: Spend 15 gold in all.
                    0 of 4 unlocked.
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: First blood ***
                    You loot 5 gold. Gold: 5.
                    Ayla defeats the Bandit.
                    You loot 15 gold. Gold: 20.
                    *** Achievement unlocked: Deep pockets ***
                    You pay 12 gold. Gold: 8.
                    You pay 3 gold. Gold: 5.
                    *** Achievement unlocked: Big spender ***
                    Ayla defeats the Goblin.
                    You loot 5 gold. Gold: 10.
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: Goblin bane ***
                    Every achievement is yours! Title earned: Warden of the Thornwood.
                    You loot 5 gold. Gold: 15.
                    [x] First blood: Defeat your first foe.
                    [x] Goblin bane: Defeat 3 Goblins.
                    [x] Deep pockets: Hold 20 gold at once.
                    [x] Big spender: Spend 15 gold in all.
                    4 of 4 unlocked.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Hoard hoard = new(hero, 9);
                    Spender spender = new(hero, 6);
                    hoard.Earned += (_, _) => Console.WriteLine("(Deep pockets earned)");
                    spender.Earned += (_, _) => Console.WriteLine("(Big spender earned)");

                    hero.Slay(new Foe("Bandit", 8));
                    hero.Spend(4);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Spend(3);
                    hero.Spend(1);
                    Console.WriteLine($"{hoard.Goal} {spender.Goal}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[ ] First blood: Defeat your first foe.\n[ ] Goblin bane: Defeat 3 Goblins.\n[ ] Deep pockets: Hold 20 gold at once.\n[ ] Big spender: Spend 15 gold in all.\n0 of 4 unlocked.\nAyla defeats the Goblin.\n*** Achievement unlocked: First blood ***\nYou loot 5 gold. Gold: 5.\nAyla defeats the Bandit.\nYou loot 15 gold. Gold: 20.\n*** Achievement unlocked: Deep pockets ***\nYou pay 12 gold. Gold: 8.\nYou pay 3 gold. Gold: 5.\n*** Achievement unlocked: Big spender ***\nAyla defeats the Goblin.\nYou loot 5 gold. Gold: 10.\nAyla defeats the Goblin.\n*** Achievement unlocked: Goblin bane ***\nEvery achievement is yours! Title earned: Warden of the Thornwood.\nYou loot 5 gold. Gold: 15.\n[x] First blood: Defeat your first foe.\n[x] Goblin bane: Defeat 3 Goblins.\n[x] Deep pockets: Hold 20 gold at once.\n[x] Big spender: Spend 15 gold in all.\n4 of 4 unlocked.",
                MustContain = ["class Board", "achievement.Earned += OnEarned;", "board.Add(new Slayer(hero, \"Goblin\", 3));", "sender is Achievement"],
                MustNotContain = ["0 of 4", "4 of 4", "*** Achievement unlocked: First blood"],
                Hint = "OnEarned is a plain EventHandler handler, so it takes object? sender and EventArgs e. The achievement that was earned is the sender: if (sender is Achievement achievement).",
                Solution = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    board.Show();
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Bandit", 15));
                    hero.Spend(12);
                    hero.Spend(3);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    board.Show();

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: listening safely",
                Prompt = """
                    Give the hero two safeguards:

                    - a property `Listeners`, the number of methods subscribed to Slain and GoldChanged together, counted with GetInvocationList;
                    - accessors of its own for Slain, keeping the subscribers in a private field `slain`, so that a method already subscribed is never added a second time. Slay now raises the field.

                    Replace the test lines with these, which subscribe the same lambda twice:

                    ```
                    EventHandler<SlainEventArgs> cheer = (_, e) => Console.WriteLine($"A crowd cheers: down goes the {e.Foe}!");
                    hero.Slain += cheer;
                    hero.Slain += cheer;
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slain -= cheer;
                    hero.Slay(new Foe("Goblin", 19));
                    Console.WriteLine($"Listeners: {hero.Listeners}");
                    ```

                    It should print:

                    ```text
                    Listeners: 6
                    Ayla defeats the Rat.
                    *** Achievement unlocked: First blood ***
                    A crowd cheers: down goes the Rat!
                    You loot 1 gold. Gold: 1.
                    Listeners: 5
                    Ayla defeats the Goblin.
                    You loot 19 gold. Gold: 20.
                    *** Achievement unlocked: Deep pockets ***
                    Listeners: 3
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    board.Show();
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Bandit", 15));
                    hero.Spend(12);
                    hero.Spend(3);
                    hero.Slay(new Foe("Goblin", 5));
                    hero.Slay(new Foe("Goblin", 5));
                    board.Show();

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public event EventHandler<SlainEventArgs>? Slain;

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            Slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Listeners: 6\nAyla defeats the Rat.\n*** Achievement unlocked: First blood ***\nA crowd cheers: down goes the Rat!\nYou loot 1 gold. Gold: 1.\nListeners: 5\nAyla defeats the Goblin.\nYou loot 19 gold. Gold: 20.\n*** Achievement unlocked: Deep pockets ***\nListeners: 3",
                MustContain = ["private EventHandler<SlainEventArgs>? slain;", "slain -= value;", "slain += value;", "slain?.Invoke(this", "GetInvocationList()"],
                MustNotContain = ["Listeners: 6", "Listeners: 5", "Listeners: 3"],
                Hint = "Inside the class, GoldChanged is still field-like, so GoldChanged?.GetInvocationList() works on it; Slain no longer has a field behind its name, so count slain instead. Add both counts, using ?? 0 for each.",
                Solution = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    EventHandler<SlainEventArgs> cheer = (_, e) => Console.WriteLine($"A crowd cheers: down goes the {e.Foe}!");
                    hero.Slain += cheer;
                    hero.Slain += cheer;
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slain -= cheer;
                    hero.Slay(new Foe("Goblin", 19));
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the Thornwood",
                Prompt = """
                    Add `const int PotionPrice = 4;` straight after the comment at the top, and these lines to the end of the setup:

                    ```
                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);
                    ```

                    Then add two methods after ShowGold:

                    - `Hunt()`, which takes the next foe off the queue with TryDequeue and has the hero slay it, or prints `The Thornwood is quiet.` when there are none left;
                    - `Buy()`, which spends PotionPrice and prints `You put a potion in your bag.`, or, if the hero can't afford it, prints `A potion costs 4 gold. You have N.`.

                    Replace the test lines with these:

                    ```
                    Hunt();
                    Buy();
                    Buy();
                    for (int i = 0; i < 6; i++)
                    {
                        Hunt();
                    }
                    ```

                    It should print:

                    ```text
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: First blood ***
                    You loot 5 gold. Gold: 5.
                    You pay 4 gold. Gold: 1.
                    You put a potion in your bag.
                    A potion costs 4 gold. You have 1.
                    Ayla defeats the Rat.
                    You loot 1 gold. Gold: 2.
                    Ayla defeats the Goblin.
                    You loot 5 gold. Gold: 7.
                    Ayla defeats the Bandit.
                    You loot 8 gold. Gold: 15.
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: Goblin bane ***
                    You loot 5 gold. Gold: 20.
                    *** Achievement unlocked: Deep pockets ***
                    Ayla defeats the Skeleton.
                    You loot 3 gold. Gold: 23.
                    The Thornwood is quiet.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    EventHandler<SlainEventArgs> cheer = (_, e) => Console.WriteLine($"A crowd cheers: down goes the {e.Foe}!");
                    hero.Slain += cheer;
                    hero.Slain += cheer;
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slay(new Foe("Rat", 1));
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    hero.Slain -= cheer;
                    hero.Slay(new Foe("Goblin", 19));
                    Console.WriteLine($"Listeners: {hero.Listeners}");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla defeats the Goblin.\n*** Achievement unlocked: First blood ***\nYou loot 5 gold. Gold: 5.\nYou pay 4 gold. Gold: 1.\nYou put a potion in your bag.\nA potion costs 4 gold. You have 1.\nAyla defeats the Rat.\nYou loot 1 gold. Gold: 2.\nAyla defeats the Goblin.\nYou loot 5 gold. Gold: 7.\nAyla defeats the Bandit.\nYou loot 8 gold. Gold: 15.\nAyla defeats the Goblin.\n*** Achievement unlocked: Goblin bane ***\nYou loot 5 gold. Gold: 20.\n*** Achievement unlocked: Deep pockets ***\nAyla defeats the Skeleton.\nYou loot 3 gold. Gold: 23.\nThe Thornwood is quiet.",
                MustContain = ["const int PotionPrice = 4;", "Queue<Foe> thornwood", "TryDequeue(", "void Hunt()", "void Buy()"],
                MustNotContain = ["A potion costs 4", "Gold: 23"],
                Hint = "TryDequeue(out Foe? foe) gives back false when the queue is empty (lesson 3.3.1). Buy uses Spend's answer to choose its line, so the gold changes, and ShowGold prints, before the potion goes in the bag.",
                Solution = """
                    // Achievements that listen

                    const int PotionPrice = 4;

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);

                    Hunt();
                    Buy();
                    Buy();
                    for (int i = 0; i < 6; i++)
                    {
                        Hunt();
                    }

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    void Hunt()
                    {
                        if (!thornwood.TryDequeue(out Foe? foe))
                        {
                            Console.WriteLine("The Thornwood is quiet.");
                            return;
                        }

                        hero.Slay(foe);
                    }

                    void Buy()
                    {
                        if (!hero.Spend(PotionPrice))
                        {
                            Console.WriteLine($"A potion costs {PotionPrice} gold. You have {hero.Gold}.");
                            return;
                        }

                        Console.WriteLine("You put a potion in your bag.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: reading commands",
                Prompt = """
                    Add a method `Run(string command)` after Buy, with a switch statement: `hunt` hunts, `buy` buys, `status` prints `Gold: G. Foes defeated: K. Listeners: L.`, `achievements` shows the board, and anything else prints `Try hunt, buy, status, achievements or done.`.

                    Replace the test lines with these:

                    ```
                    string[] script = ["status", "hunt", "achievements", "buy", "sing", "status"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }
                    ```

                    It should print:

                    ```text
                    > status
                    Gold: 0. Foes defeated: 0. Listeners: 5.
                    > hunt
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: First blood ***
                    You loot 5 gold. Gold: 5.
                    > achievements
                    [x] First blood: Defeat your first foe.
                    [ ] Goblin bane: Defeat 3 Goblins.
                    [ ] Deep pockets: Hold 20 gold at once.
                    [ ] Big spender: Spend 15 gold in all.
                    1 of 4 unlocked.
                    > buy
                    You pay 4 gold. Gold: 1.
                    You put a potion in your bag.
                    > sing
                    Try hunt, buy, status, achievements or done.
                    > status
                    Gold: 1. Foes defeated: 1. Listeners: 4.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    const int PotionPrice = 4;

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);

                    Hunt();
                    Buy();
                    Buy();
                    for (int i = 0; i < 6; i++)
                    {
                        Hunt();
                    }

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    void Hunt()
                    {
                        if (!thornwood.TryDequeue(out Foe? foe))
                        {
                            Console.WriteLine("The Thornwood is quiet.");
                            return;
                        }

                        hero.Slay(foe);
                    }

                    void Buy()
                    {
                        if (!hero.Spend(PotionPrice))
                        {
                            Console.WriteLine($"A potion costs {PotionPrice} gold. You have {hero.Gold}.");
                            return;
                        }

                        Console.WriteLine("You put a potion in your bag.");
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "> status\nGold: 0. Foes defeated: 0. Listeners: 5.\n> hunt\nAyla defeats the Goblin.\n*** Achievement unlocked: First blood ***\nYou loot 5 gold. Gold: 5.\n> achievements\n[x] First blood: Defeat your first foe.\n[ ] Goblin bane: Defeat 3 Goblins.\n[ ] Deep pockets: Hold 20 gold at once.\n[ ] Big spender: Spend 15 gold in all.\n1 of 4 unlocked.\n> buy\nYou pay 4 gold. Gold: 1.\nYou put a potion in your bag.\n> sing\nTry hunt, buy, status, achievements or done.\n> status\nGold: 1. Foes defeated: 1. Listeners: 4.",
                MustContain = ["void Run(string command)", "switch (command)"],
                MustNotContain = ["Listeners: 5", "1 of 4"],
                Hint = "Each case calls a method you already have, then break. The status line reads hero.Gold, hero.Kills and hero.Listeners.",
                Solution = """
                    // Achievements that listen

                    const int PotionPrice = 4;

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);

                    string[] script = ["status", "hunt", "achievements", "buy", "sing", "status"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    void Hunt()
                    {
                        if (!thornwood.TryDequeue(out Foe? foe))
                        {
                            Console.WriteLine("The Thornwood is quiet.");
                            return;
                        }

                        hero.Slay(foe);
                    }

                    void Buy()
                    {
                        if (!hero.Spend(PotionPrice))
                        {
                            Console.WriteLine($"A potion costs {PotionPrice} gold. You have {hero.Gold}.");
                            return;
                        }

                        Console.WriteLine("You put a potion in your bag.");
                    }

                    void Run(string command)
                    {
                        switch (command)
                        {
                            case "hunt":
                                Hunt();
                                break;
                            case "buy":
                                Buy();
                                break;
                            case "status":
                                Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}. Listeners: {hero.Listeners}.");
                                break;
                            case "achievements":
                                board.Show();
                                break;
                            default:
                                Console.WriteLine("Try hunt, buy, status, achievements or done.");
                                break;
                        }
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.7.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. In a loop, print `Command?` and read a line, `done` if there's none. `done` leaves the loop; anything else goes to Run. After the loop, print `You leave the Thornwood with G gold and N of M achievements.`. With the player typing `status`, `hunt`, `hunt`, `buy`, `buy`, `hunt`, `hunt`, `achievements`, `hunt`, `buy`, `buy`, `buy`, `status`, `hunt`, `hunt`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    Gold: 0. Foes defeated: 0. Listeners: 5.
                    Command?
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: First blood ***
                    You loot 5 gold. Gold: 5.
                    Command?
                    Ayla defeats the Rat.
                    You loot 1 gold. Gold: 6.
                    Command?
                    You pay 4 gold. Gold: 2.
                    You put a potion in your bag.
                    Command?
                    A potion costs 4 gold. You have 2.
                    Command?
                    Ayla defeats the Goblin.
                    You loot 5 gold. Gold: 7.
                    Command?
                    Ayla defeats the Bandit.
                    You loot 8 gold. Gold: 15.
                    Command?
                    [x] First blood: Defeat your first foe.
                    [ ] Goblin bane: Defeat 3 Goblins.
                    [ ] Deep pockets: Hold 20 gold at once.
                    [ ] Big spender: Spend 15 gold in all.
                    1 of 4 unlocked.
                    Command?
                    Ayla defeats the Goblin.
                    *** Achievement unlocked: Goblin bane ***
                    You loot 5 gold. Gold: 20.
                    *** Achievement unlocked: Deep pockets ***
                    Command?
                    You pay 4 gold. Gold: 16.
                    You put a potion in your bag.
                    Command?
                    You pay 4 gold. Gold: 12.
                    You put a potion in your bag.
                    Command?
                    You pay 4 gold. Gold: 8.
                    *** Achievement unlocked: Big spender ***
                    Every achievement is yours! Title earned: Warden of the Thornwood.
                    You put a potion in your bag.
                    Command?
                    Gold: 8. Foes defeated: 5. Listeners: 1.
                    Command?
                    Ayla defeats the Skeleton.
                    You loot 3 gold. Gold: 11.
                    Command?
                    The Thornwood is quiet.
                    Command?
                    Try hunt, buy, status, achievements or done.
                    Command?
                    You leave the Thornwood with 11 gold and 4 of 4 achievements.
                    ```
                    """,
                StarterCode = """
                    // Achievements that listen

                    const int PotionPrice = 4;

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);

                    string[] script = ["status", "hunt", "achievements", "buy", "sing", "status"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    void Hunt()
                    {
                        if (!thornwood.TryDequeue(out Foe? foe))
                        {
                            Console.WriteLine("The Thornwood is quiet.");
                            return;
                        }

                        hero.Slay(foe);
                    }

                    void Buy()
                    {
                        if (!hero.Spend(PotionPrice))
                        {
                            Console.WriteLine($"A potion costs {PotionPrice} gold. You have {hero.Gold}.");
                            return;
                        }

                        Console.WriteLine("You put a potion in your bag.");
                    }

                    void Run(string command)
                    {
                        switch (command)
                        {
                            case "hunt":
                                Hunt();
                                break;
                            case "buy":
                                Buy();
                                break;
                            case "status":
                                Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}. Listeners: {hero.Listeners}.");
                                break;
                            case "achievements":
                                board.Show();
                                break;
                            default:
                                Console.WriteLine("Try hunt, buy, status, achievements or done.");
                                break;
                        }
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Command?\nGold: 0. Foes defeated: 0. Listeners: 5.\nCommand?\nAyla defeats the Goblin.\n*** Achievement unlocked: First blood ***\nYou loot 5 gold. Gold: 5.\nCommand?\nAyla defeats the Rat.\nYou loot 1 gold. Gold: 6.\nCommand?\nYou pay 4 gold. Gold: 2.\nYou put a potion in your bag.\nCommand?\nA potion costs 4 gold. You have 2.\nCommand?\nAyla defeats the Goblin.\nYou loot 5 gold. Gold: 7.\nCommand?\nAyla defeats the Bandit.\nYou loot 8 gold. Gold: 15.\nCommand?\n[x] First blood: Defeat your first foe.\n[ ] Goblin bane: Defeat 3 Goblins.\n[ ] Deep pockets: Hold 20 gold at once.\n[ ] Big spender: Spend 15 gold in all.\n1 of 4 unlocked.\nCommand?\nAyla defeats the Goblin.\n*** Achievement unlocked: Goblin bane ***\nYou loot 5 gold. Gold: 20.\n*** Achievement unlocked: Deep pockets ***\nCommand?\nYou pay 4 gold. Gold: 16.\nYou put a potion in your bag.\nCommand?\nYou pay 4 gold. Gold: 12.\nYou put a potion in your bag.\nCommand?\nYou pay 4 gold. Gold: 8.\n*** Achievement unlocked: Big spender ***\nEvery achievement is yours! Title earned: Warden of the Thornwood.\nYou put a potion in your bag.\nCommand?\nGold: 8. Foes defeated: 5. Listeners: 1.\nCommand?\nAyla defeats the Skeleton.\nYou loot 3 gold. Gold: 11.\nCommand?\nThe Thornwood is quiet.\nCommand?\nTry hunt, buy, status, achievements or done.\nCommand?\nYou leave the Thornwood with 11 gold and 4 of 4 achievements.",
                Input = ["status", "hunt", "hunt", "buy", "buy", "hunt", "hunt", "achievements", "hunt", "buy", "buy", "buy", "status", "hunt", "hunt", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "Run(command)"],
                MustNotContain = ["11 gold and", "4 of 4"],
                Hint = "The loop is the same shape as every command loop so far: print the prompt, read with ?? \"done\", break on done. The board knows UnlockedCount and Count.",
                Solution = """
                    // Achievements that listen

                    const int PotionPrice = 4;

                    Hero hero = new("Ayla");
                    hero.GoldChanged += ShowGold;

                    Board board = new();
                    board.Add(new FirstBlood(hero));
                    board.Add(new Slayer(hero, "Goblin", 3));
                    board.Add(new Hoard(hero, 20));
                    board.Add(new Spender(hero, 15));

                    Foe[] foes = [new("Goblin", 5), new("Rat", 1), new("Goblin", 5), new("Bandit", 8), new("Goblin", 5), new("Skeleton", 3)];
                    Queue<Foe> thornwood = new(foes);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "done";
                        if (command == "done")
                        {
                            break;
                        }

                        Run(command);
                    }

                    Console.WriteLine($"You leave the Thornwood with {hero.Gold} gold and {board.UnlockedCount} of {board.Count} achievements.");

                    void ShowGold(object? sender, GoldChangedEventArgs e)
                    {
                        string what = e.Change > 0 ? $"You loot {e.Change} gold." : $"You pay {-e.Change} gold.";
                        Console.WriteLine($"{what} Gold: {e.After}.");
                    }

                    void Hunt()
                    {
                        if (!thornwood.TryDequeue(out Foe? foe))
                        {
                            Console.WriteLine("The Thornwood is quiet.");
                            return;
                        }

                        hero.Slay(foe);
                    }

                    void Buy()
                    {
                        if (!hero.Spend(PotionPrice))
                        {
                            Console.WriteLine($"A potion costs {PotionPrice} gold. You have {hero.Gold}.");
                            return;
                        }

                        Console.WriteLine("You put a potion in your bag.");
                    }

                    void Run(string command)
                    {
                        switch (command)
                        {
                            case "hunt":
                                Hunt();
                                break;
                            case "buy":
                                Buy();
                                break;
                            case "status":
                                Console.WriteLine($"Gold: {hero.Gold}. Foes defeated: {hero.Kills}. Listeners: {hero.Listeners}.");
                                break;
                            case "achievements":
                                board.Show();
                                break;
                            default:
                                Console.WriteLine("Try hunt, buy, status, achievements or done.");
                                break;
                        }
                    }

                    record Foe(string Name, int Gold);

                    class SlainEventArgs(string foe) : EventArgs
                    {
                        public string Foe { get; } = foe;
                    }

                    class GoldChangedEventArgs(int before, int after) : EventArgs
                    {
                        public int Before { get; } = before;

                        public int After { get; } = after;

                        public int Change => After - Before;
                    }

                    class Hero(string name)
                    {
                        private EventHandler<SlainEventArgs>? slain;

                        public string Name { get; } = name;

                        public int Gold { get; private set; }

                        public int Kills { get; private set; }

                        public int Listeners => (slain?.GetInvocationList().Length ?? 0) + (GoldChanged?.GetInvocationList().Length ?? 0);

                        public event EventHandler<SlainEventArgs>? Slain
                        {
                            add
                            {
                                slain -= value;
                                slain += value;
                            }
                            remove => slain -= value;
                        }

                        public event EventHandler<GoldChangedEventArgs>? GoldChanged;

                        public void Slay(Foe foe)
                        {
                            Kills++;
                            Console.WriteLine($"{Name} defeats the {foe.Name}.");
                            slain?.Invoke(this, new SlainEventArgs(foe.Name));
                            SetGold(Gold + foe.Gold);
                        }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            SetGold(Gold - amount);
                            return true;
                        }

                        private void SetGold(int gold)
                        {
                            int before = Gold;
                            Gold = gold;
                            GoldChanged?.Invoke(this, new GoldChangedEventArgs(before, Gold));
                        }
                    }

                    abstract class Achievement(string title, string goal)
                    {
                        public string Title { get; } = title;

                        public string Goal { get; } = goal;

                        public bool Unlocked { get; private set; }

                        public event EventHandler? Earned;

                        protected void Unlock()
                        {
                            Unlocked = true;
                            StopListening();
                            Earned?.Invoke(this, EventArgs.Empty);
                        }

                        protected abstract void StopListening();
                    }

                    sealed class FirstBlood : Achievement
                    {
                        private readonly Hero hero;

                        public FirstBlood(Hero hero)
                            : base("First blood", "Defeat your first foe.")
                        {
                            this.hero = hero;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e) => Unlock();
                    }

                    sealed class Slayer : Achievement
                    {
                        private readonly Hero hero;
                        private readonly string foe;
                        private readonly int goal;
                        private int count;

                        public Slayer(Hero hero, string foe, int goal)
                            : base($"{foe} bane", $"Defeat {goal} {foe}s.")
                        {
                            this.hero = hero;
                            this.foe = foe;
                            this.goal = goal;
                            hero.Slain += OnSlain;
                        }

                        protected override void StopListening() => hero.Slain -= OnSlain;

                        private void OnSlain(object? sender, SlainEventArgs e)
                        {
                            if (e.Foe != foe)
                            {
                                return;
                            }

                            count++;
                            if (count == goal)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Hoard : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;

                        public Hoard(Hero hero, int target)
                            : base("Deep pockets", $"Hold {target} gold at once.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.After >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    sealed class Spender : Achievement
                    {
                        private readonly Hero hero;
                        private readonly int target;
                        private int spent;

                        public Spender(Hero hero, int target)
                            : base("Big spender", $"Spend {target} gold in all.")
                        {
                            this.hero = hero;
                            this.target = target;
                            hero.GoldChanged += OnGoldChanged;
                        }

                        protected override void StopListening() => hero.GoldChanged -= OnGoldChanged;

                        private void OnGoldChanged(object? sender, GoldChangedEventArgs e)
                        {
                            if (e.Change >= 0)
                            {
                                return;
                            }

                            spent -= e.Change;
                            if (spent >= target)
                            {
                                Unlock();
                            }
                        }
                    }

                    class Board
                    {
                        private readonly List<Achievement> achievements = [];

                        public int Count => achievements.Count;

                        public int UnlockedCount { get; private set; }

                        public void Add(Achievement achievement)
                        {
                            achievements.Add(achievement);
                            achievement.Earned += OnEarned;
                        }

                        public void Show()
                        {
                            foreach (Achievement achievement in achievements)
                            {
                                string mark = achievement.Unlocked ? "x" : " ";
                                Console.WriteLine($"[{mark}] {achievement.Title}: {achievement.Goal}");
                            }

                            Console.WriteLine($"{UnlockedCount} of {Count} unlocked.");
                        }

                        private void OnEarned(object? sender, EventArgs e)
                        {
                            if (sender is Achievement achievement)
                            {
                                UnlockedCount++;
                                Console.WriteLine($"*** Achievement unlocked: {achievement.Title} ***");
                                if (UnlockedCount == Count)
                                {
                                    Console.WriteLine("Every achievement is yours! Title earned: Warden of the Thornwood.");
                                }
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
                Id = "3.7.8.d1",
                Prompt = """
                    This achievement unlocks again every time the gold is 10 or more, and it never stops listening. Make it unsubscribe when it unlocks, so the program prints:

                    ```text
                    Gold: 12
                    *** Achievement unlocked: Deep pockets ***
                    Gold: 15
                    Listeners: 0
                    ```
                    """,
                BrokenCode = """
                    Purse purse = new();
                    Hoard hoard = new(purse, 10);
                    purse.Earn(12);
                    purse.Earn(3);
                    Console.WriteLine($"Listeners: {purse.Listeners}");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            Console.WriteLine($"Gold: {Gold}");
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class Hoard
                    {
                        private readonly Purse purse;
                        private readonly int target;

                        public Hoard(Purse purse, int target)
                        {
                            this.purse = purse;
                            this.target = target;
                            purse.GoldChanged += Check;
                        }

                        private void Check(int gold)
                        {
                            if (gold >= target)
                            {
                                Console.WriteLine("*** Achievement unlocked: Deep pockets ***");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 12\n*** Achievement unlocked: Deep pockets ***\nGold: 15\nListeners: 0",
                Hint = "The Hoard keeps the purse in a field for exactly this. Once it has unlocked, it should take Check off the purse's event with -=.",
                Solution = """
                    Purse purse = new();
                    Hoard hoard = new(purse, 10);
                    purse.Earn(12);
                    purse.Earn(3);
                    Console.WriteLine($"Listeners: {purse.Listeners}");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public int Listeners => GoldChanged?.GetInvocationList().Length ?? 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            Console.WriteLine($"Gold: {Gold}");
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    class Hoard
                    {
                        private readonly Purse purse;
                        private readonly int target;

                        public Hoard(Purse purse, int target)
                        {
                            this.purse = purse;
                            this.target = target;
                            purse.GoldChanged += Check;
                        }

                        private void Check(int gold)
                        {
                            if (gold >= target)
                            {
                                Console.WriteLine("*** Achievement unlocked: Deep pockets ***");
                                purse.GoldChanged -= Check;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why doesn't Hero have to change when you add a fifth achievement?",
                null,
                ["The achievement subscribes to the hero's events itself, and the hero never knows who's listening", "Because Hero is sealed", "Because the board raises the hero's events", "Because achievements are records"],
                0,
                "The hero only raises its events. Whoever cares subscribes from outside: that's the observer pattern, and the low coupling it brings."),
            new QuizQuestion(
                "Why does each achievement unsubscribe when it unlocks?",
                null,
                ["So it never runs again, and the hero's events stop keeping it alive", "Because an event can only be raised once", "To set the hero's events to null", "Because CS0070 requires it"],
                0,
                "An unlocked achievement has nothing left to do. Staying subscribed would waste a call on every event, and keep the object alive as long as the hero."),
            new QuizQuestion(
                "Why does Achievement raise Earned in a protected method, Unlock?",
                null,
                ["Only the class that declares an event can raise it, so derived classes raise it through Unlock", "Protected methods run faster", "So that the board can call it", "Because events must be raised from abstract methods"],
                0,
                "Unlock also does the work every achievement shares: it sets Unlocked and stops listening, so no derived class can forget either."),
            new QuizQuestion(
                "Why does the status line show Listeners: 1 at the end of the sample run?",
                null,
                ["Every achievement has unsubscribed, and only ShowGold is still listening", "Because Slain has accessors of its own", "Because the queue of foes is empty", "Because the board listens to the hero"],
                0,
                "At the start there are five: two achievements on Slain, and ShowGold and two achievements on GoldChanged. One by one, the achievements let go."),
        ],
        RecapCards =
        [
            new RecapCard("3.7.8.c1", "How did each achievement hear what happened in the game?", "It subscribed to the hero's Slain or GoldChanged event in its constructor, and read the details from e."),
            new RecapCard("3.7.8.c2", "What did Achievement's Unlock do?", "It set Unlocked, called StopListening so the achievement unsubscribed from the hero, then raised Earned with this and EventArgs.Empty."),
            new RecapCard("3.7.8.c3", "How did the hero stop a handler being subscribed to Slain twice?", "With accessors of its own: add took value off the private field slain before adding it."),
        ],
    };
}
