namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.6, IDisposable and resources: objects that borrow something and must give it back. Unmanaged resources, which
/// the garbage collector can't tidy up; IDisposable and Dispose, called by the owner in a finally block; the using
/// statement, as a block and as a declaration; a Dispose that's safe to call twice, and members that refuse with
/// ObjectDisposedException afterwards; the dispose pattern for base and derived classes; finalizers as a last resort,
/// with GC.SuppressFinalize; and test classes that tidy up after every test, ending with a delve whose torches always go
/// back on the rack. It's for someone who has finished Parts 1 to 3 and units 4.1 to 4.5. Files wait for unit 4.7, so the
/// resources are pretend: static classes such as Rack stand in for the operating system, keeping their own counts.
/// IAsyncDisposable and await using wait for unit 9.2. No program shows a finalizer running, because the garbage
/// collector chooses when that happens: every finalizable object is disposed, and finalizers never print. No example or
/// solution ends with an uncaught exception.
/// </summary>
internal static class Unit_4_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ResourcesThingsYouMustGiveBack(),
        IDisposableAndDispose(),
        UsingDisposingForYou(),
        DisposingSafely(),
        TheDisposePattern(),
        FinalizersAndWhyYouRarelyNeedOne(),
        TestsThatCleanUpAfterThemselves(),
        ProjectTheTorchThatAlwaysGoesOut(),
    ];

    private static LessonContent ResourcesThingsYouMustGiveBack() => new()
    {
        LessonId = "4.6.1",
        Concept = """
            Most objects need nothing from you when you've finished with them. Stop using a hero, a list of loot or a string, and the garbage collector (lesson 2.11.2) frees its memory when it's ready. But some objects hold something that isn't memory, and isn't theirs to keep: an open file, a window on the screen, the phone's speaker. They borrow it from the operating system, the program in charge of the whole device, which has only so many of each to lend.

            An **unmanaged resource** is something outside .NET's memory, such as an open file, that the garbage collector can't tidy up, so it must be given back by hand. .NET looks after, or manages, its own memory. It doesn't manage these.

            **Why you'd want to know.** Emberfall will open save files and settings files (unit 4.7), and every one must be closed when the game is done with it. A game that forgets doesn't fail at once. It runs fine for an hour, then can't open the next file, and the bug is nowhere near the line that's failing.

            Think of the quartermaster at the dungeon gate, with a rack of torches. You take one, and when you're done you hang it back. Drop it in a ditch instead, and the rack is one short for good. The sweeper who clears the ditches, like the garbage collector, takes away whatever's lying about, but never carries a torch back to the rack: nobody told him where it came from.

            **Pretend resources.** Real files wait for unit 4.7, so in this unit a static class called `Rack` plays the operating system. It keeps its own count of torches, and nothing the garbage collector does changes that count. Only giving a torch back does.

            **The smallest program:**

            ```
            Torch torch = new Torch("Ayla");
            Console.WriteLine($"On the rack: {Rack.Torches}");
            torch.PutBack();
            Console.WriteLine($"On the rack: {Rack.Torches}");

            static class Rack
            {
                public static int Torches { get; private set; } = 3;

                public static void Lend() => Torches--;

                public static void TakeBack() => Torches++;
            }

            class Torch
            {
                private readonly string _holder;

                public Torch(string holder)
                {
                    _holder = holder;
                    Rack.Lend();
                    Console.WriteLine($"{_holder} takes a torch.");
                }

                public void PutBack()
                {
                    Rack.TakeBack();
                    Console.WriteLine($"{_holder} puts the torch back.");
                }
            }
            ```

            ```text
            Ayla takes a torch.
            On the rack: 2
            Ayla puts the torch back.
            On the rack: 3
            ```

            **Piece by piece:**

            - `Rack` is a static class (lesson 1.13.1), so there's one rack for the whole program, as there's one operating system for the whole device. Its setter is private, so its count changes only through Lend and TakeBack.
            - The constructor borrows: it calls `Rack.Lend()`, and from then on this Torch holds one of the rack's torches.
            - `PutBack` gives it back. Nothing calls it for you: the torch is back on the rack only because the code asked.

            **Forgetting.** Leave out `torch.PutBack();`, and the last line says 2. When the method that made the torch ends, or its variable is given something else, the Torch object can't be reached any more. The garbage collector frees its memory, some time later. But the rack stays at 2 for as long as the program runs. A resource that's never given back has leaked, like the memory in lesson 3.7.6.

            **The rules:**

            1. An object that borrows something from outside .NET gives it back with a method of its own, named for what it does, such as PutBack, Close or Return.
            2. Call that method as soon as you've finished, not some time later.
            3. Make sure it's called even when an exception is thrown: call it in a finally block (lesson 4.1.4).
            4. Losing the last reference gives nothing back. The garbage collector frees memory, and nothing else, when it chooses.

            **Common mistakes:**

            - Never calling the method. Each forgotten torch leaves the rack one short, until there are none.
            - Calling it after code that can throw, outside a finally block. One exception, and it's skipped.
            - Expecting the garbage collector to give the torch back. It doesn't know the rack exists.
            - Giving back twice. The rack then counts a torch it never had. Lesson 4.6.4 makes that safe.

            The next lesson gives the giving-back method the one name every .NET programmer knows.
            """,
        UnderTheHood = """
            **What the garbage collector can see.** It follows references from object to object, and frees whatever it can't reach (lesson 2.11.2). The rack's count is a number in a static property, and nothing links it to any torch, so freeing a torch can't change it.

            **Real unmanaged resources.** When a program opens a file, the operating system opens it and hands back a number that stands for it. The .NET object keeps that number in a field. Freeing the object loses the number, but the operating system still has the file open. Only closing it, with that number, tells the operating system the file is free.

            **Why not let the garbage collector do it anyway?** It runs when memory is getting short, and a game can have plenty of memory while it runs out of files. Its timing is its own, too: a torch could lie in the ditch for an hour of play before anyone sweeps. Things that run short need giving back at a moment you choose.

            **Not only unmanaged.** An event subscription (lesson 3.7.6) lives entirely in .NET's memory, but it still has to be undone, with -=, or it keeps an object alive. The rules in this unit work for anything you borrow and must give back.
            """,
        Examples =
        [
            new WorkedExample(
                "Take one, put it back",
                """
                Torch torch = new Torch("Ayla");
                Console.WriteLine($"On the rack: {Rack.Torches}");
                torch.PutBack();
                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} takes a torch.");
                    }

                    public void PutBack()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder} puts the torch back.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla takes a torch.
                On the rack: 2
                Ayla puts the torch back.
                On the rack: 3
                ```

                The program from the Concept. Making the Torch borrows: its constructor calls `Rack.Lend()`, so the rack drops to 2. `torch.PutBack()` gives it back, and the rack is full again.

                The rack never looks at the Torch object at all. It only counts, and the only things that change its count are Lend and TakeBack.

                **Try this:** make a second torch for Bram before Ayla puts hers back, and print the rack after each line. Work out each number before you run it.
                """),
            new WorkedExample(
                "Dropped, not given back",
                """
                Explore("Ayla", "cellar");
                Explore("Bram", "crypt");
                Console.WriteLine($"On the rack: {Rack.Torches}");

                void Explore(string hero, string room)
                {
                    Torch torch = new Torch(hero);
                    Console.WriteLine($"{hero} explores the {room}.");
                }

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} takes a torch.");
                    }

                    public void PutBack()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder} puts the torch back.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla takes a torch.
                Ayla explores the cellar.
                Bram takes a torch.
                Bram explores the crypt.
                On the rack: 1
                ```

                Each call to Explore makes a torch in a local variable and uses it, and then the method ends. The variable goes with its stack frame (lesson 2.11.2), so nothing refers to either Torch any more, and the garbage collector will free them when it next runs.

                That changes nothing on the rack. Two torches were lent and none were given back, so it ends at 1, and it would stay at 1 if the program ran all day.

                **Try this:** add `torch.PutBack();` as the last line of Explore. Now every torch goes back, and the rack ends at 3.
                """),
            new WorkedExample(
                "Given back, whatever happens",
                """
                Dictionary<string, string> finds = new()
                {
                    ["cellar"] = "a rusty key",
                };

                try
                {
                    Search("Ayla", "cellar");
                    Search("Bram", "well");
                }
                catch (KeyNotFoundException)
                {
                    Console.WriteLine("Nothing down there but echoes.");
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                void Search(string hero, string room)
                {
                    Torch torch = new Torch(hero);
                    try
                    {
                        Console.WriteLine($"{hero} finds {finds[room]}.");
                    }
                    finally
                    {
                        torch.PutBack();
                    }
                }

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} takes a torch.");
                    }

                    public void PutBack()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder} puts the torch back.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla takes a torch.
                Ayla finds a rusty key.
                Ayla puts the torch back.
                Bram takes a torch.
                Bram puts the torch back.
                Nothing down there but echoes.
                On the rack: 3
                ```

                The dictionary has no "well", so reading `finds["well"]` throws a KeyNotFoundException in Bram's search. Search doesn't catch it, but its finally block runs on the way out (lesson 4.1.4), so Bram's torch goes back before the top-level catch block prints its line.

                The torch is made before try, not inside it. If making it threw, there'd be no torch to put back, and the finally block shouldn't run.

                **Try this:** move `torch.PutBack();` out of the finally block, to just after the WriteLine in the try block, and delete the empty finally. Bram's line disappears and the rack ends at 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Rack starts with 3 torches. Each new Torch takes one, and PutBack gives it back.
                Torch first = new Torch("Ayla");
                Torch second = new Torch("Bram");
                first.PutBack();
                Console.WriteLine(Rack.Torches);
                """,
                "What number is printed?",
                ["2", "3", "1", "0"],
                0,
                "Two torches were taken, leaving 1, and one was put back, making 2. Bram's torch is still out, because nothing put it back."),
            new PredictQuestion(
                """
                // Rack starts with 3 torches.
                Explore("Ayla");
                Explore("Bram");
                Explore("Cora");
                Console.WriteLine(Rack.Torches);

                void Explore(string hero)
                {
                    Torch torch = new Torch(hero);
                    Console.WriteLine($"{hero} explores.");
                }
                """,
                "What number does the last line print?",
                ["0", "3", "It depends on when the garbage collector runs", "1"],
                0,
                "Each Explore takes a torch and never gives it back. The garbage collector frees the Torch objects' memory, but it knows nothing about the rack, so the count stays at 0 whenever it runs."),
            new PredictQuestion(
                """
                // Rack starts with 3 torches.
                try
                {
                    Torch torch = new Torch("Ayla");
                    int[] floors = [1, 2];
                    Console.WriteLine(floors[5]);
                    torch.PutBack();
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("No such floor.");
                }

                Console.WriteLine(Rack.Torches);
                """,
                "What number does the last line print?",
                ["2", "3", "1", "Nothing: the program crashes"],
                0,
                "floors[5] throws before PutBack is reached, and the catch block doesn't give the torch back, so the rack stays at 2. A finally block would have put it back."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Put it back",
                Prompt = """
                    Cora takes a torch from the rack, but nothing ever gives it back. Add two lines at the end of the top-level statements: one that puts her torch back, and one that prints the rack again. The program should print:

                    ```text
                    Cora takes a torch.
                    On the rack: 2
                    Cora puts the torch back.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Torch torch = new Torch("Cora");
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Cora takes a torch.
                    On the rack: 2
                    Cora puts the torch back.
                    On the rack: 3
                    """,
                MustContain = ["torch.PutBack();"],
                MustNotContain = ["rack: 3"],
                Hint = "Nothing gives the torch back unless the code asks. Call PutBack on Cora's torch, then copy the line that prints the rack.",
                Solution = """
                    Torch torch = new Torch("Cora");
                    Console.WriteLine($"On the rack: {Rack.Torches}");
                    torch.PutBack();
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A horse from the stable",
                Prompt = """
                    The stable lends horses the way the rack lends torches. Write:

                    - a static class `Stable` with `public static int Horses { get; private set; } = 2;` and two methods, `Lend()` and `TakeBack()`, that take one away and put one back;
                    - a class `Horse` whose constructor takes the rider's name, calls `Stable.Lend()` and prints `RIDER rides out.`, and a method `Return()` that calls `Stable.TakeBack()` and prints `RIDER brings the horse home.`

                    Dain hires a horse. Print the stable's count, return the horse, and print the count again:

                    ```text
                    Dain rides out.
                    Horses in the stable: 1
                    Dain brings the horse home.
                    Horses in the stable: 2
                    ```
                    """,
                ExpectedOutput = """
                    Dain rides out.
                    Horses in the stable: 1
                    Dain brings the horse home.
                    Horses in the stable: 2
                    """,
                MustContain = ["static class Stable", "class Horse", "Stable.TakeBack()"],
                MustNotContain = ["stable: 1", "stable: 2"],
                Hint = "Copy the shape of Rack and Torch from the first example: a private setter on the count, a field for the rider's name, and the borrowing in the constructor.",
                Solution = """
                    Horse horse = new Horse("Dain");
                    Console.WriteLine($"Horses in the stable: {Stable.Horses}");
                    horse.Return();
                    Console.WriteLine($"Horses in the stable: {Stable.Horses}");

                    static class Stable
                    {
                        public static int Horses { get; private set; } = 2;

                        public static void Lend() => Horses--;

                        public static void TakeBack() => Horses++;
                    }

                    class Horse
                    {
                        private readonly string _rider;

                        public Horse(string rider)
                        {
                            _rider = rider;
                            Stable.Lend();
                            Console.WriteLine($"{_rider} rides out.");
                        }

                        public void Return()
                        {
                            Stable.TakeBack();
                            Console.WriteLine($"{_rider} brings the horse home.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "One key, taken in turns",
                Prompt = """
                    The vault has one key, which hangs on a hook. Write a static class `KeyHook` with `Keys` starting at 1, and `Lend()` and `TakeBack()`; and a class `Key` whose constructor takes the holder's name, borrows the key and prints `HOLDER takes the vault key.`, with a method `Hang()` that gives it back and prints `HOLDER hangs the key back.`

                    Write a method `void Visit(string hero)` that makes a Key, prints `HERO opens the vault.` and hangs the key back. Visit with Ayla, then Bram, then print the hook:

                    ```text
                    Ayla takes the vault key.
                    Ayla opens the vault.
                    Ayla hangs the key back.
                    Bram takes the vault key.
                    Bram opens the vault.
                    Bram hangs the key back.
                    Keys on the hook: 1
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes the vault key.
                    Ayla opens the vault.
                    Ayla hangs the key back.
                    Bram takes the vault key.
                    Bram opens the vault.
                    Bram hangs the key back.
                    Keys on the hook: 1
                    """,
                MustContain = ["static class KeyHook", "void Visit(string hero)", ".Hang();"],
                MustNotContain = ["hook: 1"],
                Hint = "Visit is three lines: make the Key, print the line about the vault, and call Hang on the key. Print the hook with KeyHook.Keys.",
                Solution = """
                    Visit("Ayla");
                    Visit("Bram");
                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");

                    void Visit(string hero)
                    {
                        Key key = new Key(hero);
                        Console.WriteLine($"{hero} opens the vault.");
                        key.Hang();
                    }

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend() => Keys--;

                        public static void TakeBack() => Keys++;
                    }

                    class Key
                    {
                        private readonly string _holder;

                        public Key(string holder)
                        {
                            _holder = holder;
                            KeyHook.Lend();
                            Console.WriteLine($"{_holder} takes the vault key.");
                        }

                        public void Hang()
                        {
                            KeyHook.TakeBack();
                            Console.WriteLine($"{_holder} hangs the key back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Two things at once",
                Prompt = """
                    A lantern needs oil, so borrowing one takes two things from the shed. Write a static class `Shed` with `Lanterns` starting at 2 and `Flasks` starting at 3, both with private setters, and the methods `LendLantern()`, `TakeBackLantern()`, `LendFlask()` and `TakeBackFlask()`.

                    Write a class `Lantern` whose constructor takes the holder's name, borrows a lantern and a flask, and prints `HOLDER fills a lantern.`, with a method `Return()` that gives both back and prints `HOLDER returns the lantern and the flask.` Bram borrows one:

                    ```text
                    Bram fills a lantern.
                    Lanterns: 1, flasks: 2
                    Bram returns the lantern and the flask.
                    Lanterns: 2, flasks: 3
                    ```
                    """,
                ExpectedOutput = """
                    Bram fills a lantern.
                    Lanterns: 1, flasks: 2
                    Bram returns the lantern and the flask.
                    Lanterns: 2, flasks: 3
                    """,
                MustContain = ["static class Shed", "Shed.TakeBackLantern()", "Shed.TakeBackFlask()"],
                MustNotContain = ["flasks: 2", "flasks: 3"],
                Hint = "An object can borrow more than one thing. Return has to give back everything the constructor took.",
                Solution = """
                    Lantern lantern = new Lantern("Bram");
                    Console.WriteLine($"Lanterns: {Shed.Lanterns}, flasks: {Shed.Flasks}");
                    lantern.Return();
                    Console.WriteLine($"Lanterns: {Shed.Lanterns}, flasks: {Shed.Flasks}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 2;
                        public static int Flasks { get; private set; } = 3;

                        public static void LendLantern() => Lanterns--;

                        public static void TakeBackLantern() => Lanterns++;

                        public static void LendFlask() => Flasks--;

                        public static void TakeBackFlask() => Flasks++;
                    }

                    class Lantern
                    {
                        private readonly string _holder;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.LendLantern();
                            Shed.LendFlask();
                            Console.WriteLine($"{_holder} fills a lantern.");
                        }

                        public void Return()
                        {
                            Shed.TakeBackFlask();
                            Shed.TakeBackLantern();
                            Console.WriteLine($"{_holder} returns the lantern and the flask.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Even when the trap springs",
                Prompt = """
                    Bram's search throws a KeyNotFoundException, which skips the line that puts his torch back, so the rack ends one short. Change Search so the torch goes back however the search ends. The program should print:

                    ```text
                    Ayla takes a torch.
                    Ayla finds a silver ring.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    Bram puts the torch back.
                    The well is empty.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, string> finds = new()
                    {
                        ["cellar"] = "a silver ring",
                    };

                    try
                    {
                        Search("Ayla", "cellar");
                        Search("Bram", "well");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("The well is empty.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Search(string hero, string room)
                    {
                        Torch torch = new Torch(hero);
                        Console.WriteLine($"{hero} finds {finds[room]}.");
                        torch.PutBack();
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    Ayla finds a silver ring.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    Bram puts the torch back.
                    The well is empty.
                    On the rack: 3
                    """,
                MustContain = ["finally"],
                Hint = "Which kind of block runs however a try block ends? Make the torch before try, and put it back there.",
                Solution = """
                    Dictionary<string, string> finds = new()
                    {
                        ["cellar"] = "a silver ring",
                    };

                    try
                    {
                        Search("Ayla", "cellar");
                        Search("Bram", "well");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("The well is empty.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Search(string hero, string room)
                    {
                        Torch torch = new Torch(hero);
                        try
                        {
                            Console.WriteLine($"{hero} finds {finds[room]}.");
                        }
                        finally
                        {
                            torch.PutBack();
                        }
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: down the stairs",
                Prompt = """
                    Without looking back, write a program with a `Rack` of 2 torches and a `Torch` that takes one in its constructor and gives it back with `PutBack()`, printing `HOLDER takes a torch.` and `HOLDER puts the torch back.`

                    Keep `string[] floors = ["the cellar", "the crypt"];` and write a method `void Explore(string hero, int floor)` that takes a torch, prints `HERO reaches FLOOR.` using `floors[floor]`, and always puts the torch back. In a try block, explore floor 1 with Ayla, then floor 5 with Bram. Catch the IndexOutOfRangeException with `The stairs end in darkness.`, then print the rack:

                    ```text
                    Ayla takes a torch.
                    Ayla reaches the crypt.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    Bram puts the torch back.
                    The stairs end in darkness.
                    On the rack: 2
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    Ayla reaches the crypt.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    Bram puts the torch back.
                    The stairs end in darkness.
                    On the rack: 2
                    """,
                MustContain = ["finally", "catch (IndexOutOfRangeException)"],
                MustNotContain = ["rack: 2"],
                Hint = "Make the torch before try, read floors[floor] inside it, and put the torch back in finally. The catch block goes around the two calls at the top.",
                Solution = """
                    string[] floors = ["the cellar", "the crypt"];

                    try
                    {
                        Explore("Ayla", 1);
                        Explore("Bram", 5);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.WriteLine("The stairs end in darkness.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Explore(string hero, int floor)
                    {
                        Torch torch = new Torch(hero);
                        try
                        {
                            Console.WriteLine($"{hero} reaches {floors[floor]}.");
                        }
                        finally
                        {
                            torch.PutBack();
                        }
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No torches left",
                Prompt = """
                    A real operating system refuses when it has nothing left to lend. Write a `Rack` of 2 torches whose `Lend()` throws `new InvalidOperationException("The rack is empty.")` when there are none, and otherwise takes one. Write `Torch` as before, calling `Rack.Lend()` before it prints.

                    Ayla and Bram each take a torch. In a try block, Cora tries to take one too, and puts it back if she gets it. Catch the InvalidOperationException and print `Cora: ` and its Message. Then Ayla and Bram put theirs back, and you print the rack:

                    ```text
                    Ayla takes a torch.
                    Bram takes a torch.
                    Cora: The rack is empty.
                    Ayla puts the torch back.
                    Bram puts the torch back.
                    On the rack: 2
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    Bram takes a torch.
                    Cora: The rack is empty.
                    Ayla puts the torch back.
                    Bram puts the torch back.
                    On the rack: 2
                    """,
                MustContain = ["throw new InvalidOperationException(\"The rack is empty.\")", "catch (InvalidOperationException", "ex.Message"],
                MustNotContain = ["rack: 2"],
                Hint = "Lend checks Torches == 0 first, as a guard clause that throws. Cora's constructor throws before it prints anything, so she has no torch to put back.",
                Solution = """
                    Torch ayla = new Torch("Ayla");
                    Torch bram = new Torch("Bram");

                    try
                    {
                        Torch cora = new Torch("Cora");
                        cora.PutBack();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Cora: {ex.Message}");
                    }

                    ayla.PutBack();
                    bram.PutBack();
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party at the gate",
                Prompt = """
                    A party of three reaches the barrow, but the rack holds only 2 torches. Write the `Rack` from the last exercise, which throws when it's empty, and the same `Torch`.

                    Keep `string[] party = ["Ayla", "Bram", "Cora"];` and a `List<Torch>` for the torches the party gets. In a try block, go through the party: each hero tries to take a torch and, if they get one, adds it to the list. A hero who doesn't gets `HERO goes without a torch.` Then print `The party explores the barrow.` In a finally block, put every torch in the list back. Last, print the rack:

                    ```text
                    Ayla takes a torch.
                    Bram takes a torch.
                    Cora goes without a torch.
                    The party explores the barrow.
                    Ayla puts the torch back.
                    Bram puts the torch back.
                    On the rack: 2
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    Bram takes a torch.
                    Cora goes without a torch.
                    The party explores the barrow.
                    Ayla puts the torch back.
                    Bram puts the torch back.
                    On the rack: 2
                    """,
                MustContain = ["List<Torch>", "finally", "catch (InvalidOperationException)"],
                MustNotContain = ["rack: 2"],
                Hint = "Two try statements: an inner one around taking each torch, inside the foreach, whose catch prints the line about going without; and an outer one with a finally block that puts back every torch in the list.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cora"];
                    List<Torch> torches = [];

                    try
                    {
                        foreach (string hero in party)
                        {
                            try
                            {
                                torches.Add(new Torch(hero));
                            }
                            catch (InvalidOperationException)
                            {
                                Console.WriteLine($"{hero} goes without a torch.");
                            }
                        }

                        Console.WriteLine("The party explores the barrow.");
                    }
                    finally
                    {
                        foreach (Torch torch in torches)
                        {
                            torch.PutBack();
                        }
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.1.d1",
                Prompt = """
                    This program should end with `On the rack: 3`, but it ends with `On the rack: 2`, and Ayla's line about putting her torch back never appears. Find out why, and fix it so every torch goes back however the search ends:

                    ```text
                    Ayla takes a torch.
                    Ayla finds 40 gold in the chest.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    The urn is empty.
                    Bram puts the torch back.
                    On the rack: 3
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> goldIn = new()
                    {
                        ["chest"] = 40,
                    };

                    Open("Ayla", "chest");
                    Open("Bram", "urn");
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Open(string hero, string thing)
                    {
                        Torch torch = new Torch(hero);
                        try
                        {
                            Console.WriteLine($"{hero} finds {goldIn[thing]} gold in the {thing}.");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine($"The {thing} is empty.");
                            torch.PutBack();
                        }
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    Ayla finds 40 gold in the chest.
                    Ayla puts the torch back.
                    Bram takes a torch.
                    The urn is empty.
                    Bram puts the torch back.
                    On the rack: 3
                    """,
                Hint = "A catch block only runs when something is thrown. Ayla's search throws nothing. Which block runs every time?",
                Solution = """
                    Dictionary<string, int> goldIn = new()
                    {
                        ["chest"] = 40,
                    };

                    Open("Ayla", "chest");
                    Open("Bram", "urn");
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Open(string hero, string thing)
                    {
                        Torch torch = new Torch(hero);
                        try
                        {
                            Console.WriteLine($"{hero} finds {goldIn[thing]} gold in the {thing}.");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine($"The {thing} is empty.");
                        }
                        finally
                        {
                            torch.PutBack();
                        }
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an unmanaged resource?",
                null,
                ["Something outside .NET's memory, such as an open file, that must be given back by hand", "Any object nothing refers to any more", "A variable that hasn't been given a value", "Memory the garbage collector frees for you"],
                0,
                "It's borrowed from outside .NET, usually from the operating system. The garbage collector only tidies .NET's own memory, so the program must give these back itself."),
            new QuizQuestion(
                "A method makes a Torch, which takes one from the rack, and ends without putting it back. What does the garbage collector do?",
                null,
                ["Frees the Torch's memory when it chooses, and leaves the rack one short", "Puts the torch back on the rack straight away", "Puts it back the next time it runs", "Stops the program with an exception"],
                0,
                "The garbage collector frees memory, and nothing else. It has no idea the rack exists, so the borrowed torch is never given back."),
            new QuizQuestion(
                "Where should the call that gives a resource back go, when the code using it can throw?",
                null,
                ["In a finally block", "After the try statement", "In the catch block", "At the very end of the program"],
                0,
                "A finally block runs however the try block ends: finished, thrown or returned. Anywhere else can be skipped by an exception, or by a path that throws nothing."),
            new QuizQuestion(
                "Why not wait for the garbage collector to free objects that hold resources?",
                null,
                ["It runs when memory is short, not when files or torches are, and at a time of its own choosing", "It never runs in a game", "It frees objects in alphabetical order", "It can only free one object at a time"],
                0,
                "A game can run out of files while it has plenty of memory. Things that run short need giving back at a moment you choose."),
            new QuizQuestion(
                "The rack starts with 3. What does this print?",
                "Torch a = new Torch(\"Ayla\");\nTorch b = new Torch(\"Bram\");\nb.PutBack();\nb.PutBack();\nConsole.WriteLine(Rack.Torches);",
                ["3", "2", "1", "4"],
                0,
                "Two taken leaves 1, and PutBack twice adds 2, making 3. It looks right, but Ayla's torch is still out and Bram's was given back twice: the count is now wrong. Lesson 4.6.4 makes giving back twice safe."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.1.c1", "What is an unmanaged resource?", "Something outside .NET's memory, such as an open file, that the garbage collector can't tidy up, so the program must give it back by hand."),
            new RecapCard("4.6.1.c2", "Does the garbage collector give back what an object borrowed?", "No. It frees the object's memory when it chooses, and nothing else."),
            new RecapCard("4.6.1.c3", "How do you make sure a resource is given back even when an exception is thrown?", "Make the object before try, and give the resource back in a finally block."),
            new RecapCard("4.6.1.c4", "What happens to a resource that's never given back?", "It leaks: whatever lent it stays one short for as long as the program runs."),
        ],
    };

    private static LessonContent IDisposableAndDispose() => new()
    {
        LessonId = "4.6.2",
        Concept = """
            Lesson 4.6.1's torch gave itself back with PutBack. A horse might use Return, a key Hang, a file Close. Every class picks its own name, so every reader has to go looking for it, and no code can give back something without knowing exactly what class it is.

            .NET settles it with an interface (lesson 2.10.1) called `IDisposable`. It lists one method, `void Dispose()`, and a class that holds something to give back implements it.

            To **dispose** an object is to give back what it holds, by calling its Dispose method, as soon as you've finished with it.

            **Why you'd want it.** `: IDisposable` on a class tells any C# programmer "call Dispose when you're done". One name also lets code give back anything at all, a torch, a horse, and from unit 4.7 .NET's own files, without knowing what it is. And the next lesson's shortcut works with any IDisposable.

            Think of a quartermaster who used to have a different desk for each thing he lent: one for torches, one for ropes, one for keys. Now there's one hatch marked RETURNS. Whatever you borrowed, it goes back through there.

            **The smallest program:**

            ```
            Torch torch = new Torch("Ayla");
            torch.Search("cellar");
            torch.Dispose();
            Console.WriteLine($"On the rack: {Rack.Torches}");

            static class Rack
            {
                public static int Torches { get; private set; } = 3;

                public static void Lend() => Torches--;

                public static void TakeBack() => Torches++;
            }

            class Torch : IDisposable
            {
                private readonly string _holder;

                public Torch(string holder)
                {
                    _holder = holder;
                    Rack.Lend();
                    Console.WriteLine($"{_holder} lights a torch.");
                }

                public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                public void Dispose()
                {
                    Rack.TakeBack();
                    Console.WriteLine($"{_holder}'s torch goes out.");
                }
            }
            ```

            ```text
            Ayla lights a torch.
            Ayla searches the cellar.
            Ayla's torch goes out.
            On the rack: 3
            ```

            **Piece by piece:**

            - `: IDisposable` says Torch keeps IDisposable's promise (lesson 2.10.2). The interface is in the System namespace, so it needs no using directive.
            - `public void Dispose()` keeps it: public, void and with no parameters, exactly as the interface lists it. Inside, it's lesson 4.6.1's PutBack under its new name.
            - `torch.Dispose();` gives the torch back. As with PutBack, nothing calls it for you: not the garbage collector, and not the end of the program.

            **Dispose in a finally block.** An exception mustn't skip it, so the professional shape is:

            ```
            Torch torch = new Torch("Bram");
            try
            {
                torch.Search("crypt");
            }
            finally
            {
                torch.Dispose();
            }
            ```

            The torch is made before try, so the finally block only runs once there's a torch to dispose. If the constructor throws, there's nothing to give back.

            **Who disposes?** The owner (lesson 2.7.5): the code that made the object, or that was handed it to keep. Code that's only lent it for a moment, such as a method it's passed to, uses it and leaves it alone, because the owner still needs it.

            **The rules:**

            1. A class that holds something to give back implements IDisposable.
            2. Its Dispose gives everything back. It's public, void and takes nothing.
            3. The owner disposes the object when it's finished with it, in a finally block.
            4. Make the object before try, so the finally block only disposes one that exists.
            5. Don't use an object after disposing it.

            **Common mistakes:**

            - Leaving out public: **CS0737**, 'Torch' does not implement interface member 'IDisposable.Dispose()'. 'Torch.Dispose()' cannot implement an interface member because it is not public.
            - Writing `: IDisposable` but keeping the old name, PutBack: **CS0535**, 'Torch' does not implement interface member 'IDisposable.Dispose()'.
            - Disposing something you were only lent. Its owner then finds it given back while still using it.
            - Disposing it, then carrying on using it.
            """,
        UnderTheHood = """
            **A small promise.** IDisposable is one of .NET's smallest interfaces: one method, nothing else. It doesn't say how to give anything back, only that Dispose is where it happens. That's why so much of .NET implements it.

            **You've met one already.** IEnumerator<T> (unit 3.4) implements IDisposable, and foreach disposes the enumerator when the loop ends, even when it ends early with break or return. That's the tidying up lesson 3.4.1 mentioned.

            **Dispose doesn't free memory.** After Dispose, the Torch object is still there, with its fields: it has just finished with what it borrowed. The garbage collector frees its memory later, as usual, once nothing refers to it. Dispose is about what the object borrowed, not about the object itself.

            **Close.** Some of .NET's classes, such as the files of unit 4.7, also have a Close method, because "close" is the usual word for a file. For those classes, Close and Dispose do the same job.
            """,
        Examples =
        [
            new WorkedExample(
                "A torch that can be disposed",
                """
                Torch torch = new Torch("Ayla");
                torch.Search("cellar");
                torch.Dispose();
                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla searches the cellar.
                Ayla's torch goes out.
                On the rack: 3
                ```

                The program from the Concept. It works exactly like lesson 4.6.1's torch: the constructor borrows, and one method gives back. What's new is that the method has the name every C# programmer looks for, and the class says so with `: IDisposable`.

                **Try this:** delete the word `public` in front of Dispose, and read the error. Then put it back.
                """),
            new WorkedExample(
                "One hatch for everything",
                """
                List<IDisposable> borrowed = [new Torch("Ayla"), new Rope("Ayla")];
                Console.WriteLine($"Torches: {Quartermaster.Torches}, ropes: {Quartermaster.Ropes}");

                foreach (IDisposable thing in borrowed)
                {
                    thing.Dispose();
                }

                Console.WriteLine($"Torches: {Quartermaster.Torches}, ropes: {Quartermaster.Ropes}");

                static class Quartermaster
                {
                    public static int Torches { get; private set; } = 2;
                    public static int Ropes { get; private set; } = 1;

                    public static void LendTorch() => Torches--;

                    public static void TakeBackTorch() => Torches++;

                    public static void LendRope() => Ropes--;

                    public static void TakeBackRope() => Ropes++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Quartermaster.LendTorch();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Dispose()
                    {
                        Quartermaster.TakeBackTorch();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }

                class Rope : IDisposable
                {
                    private readonly string _holder;

                    public Rope(string holder)
                    {
                        _holder = holder;
                        Quartermaster.LendRope();
                        Console.WriteLine($"{_holder} coils a rope over one shoulder.");
                    }

                    public void Dispose()
                    {
                        Quartermaster.TakeBackRope();
                        Console.WriteLine($"{_holder} hands back the rope.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla coils a rope over one shoulder.
                Torches: 1, ropes: 0
                Ayla's torch goes out.
                Ayla hands back the rope.
                Torches: 2, ropes: 1
                ```

                The list holds IDisposable, the interface, so it can hold a Torch and a Rope side by side (lesson 2.10.4). The foreach doesn't know or care which is which: it calls Dispose on each, and each class gives back its own thing in its own way.

                That's the point of one name. With PutBack and Return, this loop couldn't be written.

                **Try this:** write a third class, `Shovel`, that borrows nothing and just prints a line in Dispose, and add one to the list.
                """),
            new WorkedExample(
                "The owner disposes",
                """
                Torch torch = new Torch("Ayla");
                try
                {
                    Guide(torch, "cellar");
                    Guide(torch, "crypt");
                }
                finally
                {
                    torch.Dispose();
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                void Guide(Torch light, string room)
                {
                    Console.WriteLine($"Bram follows the light into the {room}.");
                    light.Search(room);
                }

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Bram follows the light into the cellar.
                Ayla searches the cellar.
                Bram follows the light into the crypt.
                Ayla searches the crypt.
                Ayla's torch goes out.
                On the rack: 3
                ```

                The top-level code made the torch, so it owns it, and it disposes it in the finally block once both rooms are done. Guide is only lent the torch for one room at a time. It uses it and leaves it alone, because the owner still needs it for the crypt.

                **Try this:** add `light.Dispose();` as the last line of Guide. The torch goes out after the cellar, Ayla still searches the crypt with it, and the rack ends at 5: two too many. Lesson 4.6.4 shows how a class protects itself from that.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Torch : IDisposable
                {
                    void Dispose()
                    {
                        Rack.TakeBack();
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0737: Dispose isn't public, so it can't keep the interface's promise", "Nothing: it compiles", "Error CS0535: Torch has no Dispose method at all", "Only a warning that Dispose is never called"],
                0,
                "A method with no access modifier is private, and an interface's members must be implemented by public ones. The method is there, so it isn't CS0535, but it can't count: CS0737."),
            new PredictQuestion(
                """
                // Torch's constructor prints "HOLDER lights a torch." and its Dispose prints "HOLDER's torch goes out."
                List<IDisposable> borrowed = [new Torch("Ayla"), new Torch("Bram")];
                foreach (IDisposable thing in borrowed)
                {
                    thing.Dispose();
                }
                """,
                "What's the third line printed?",
                ["Ayla's torch goes out.", "Bram's torch goes out.", "Bram lights a torch.", "Nothing: an IDisposable variable can't call a Torch's Dispose"],
                0,
                "Both torches are made while the list is built, Ayla's first. Then the foreach disposes them in the list's order, so Ayla's goes out first. Calling Dispose through the interface runs Torch's own Dispose."),
            new PredictQuestion(
                """
                // The rack starts with 3.
                try
                {
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        throw new InvalidOperationException("A trap!");
                    }
                    finally
                    {
                        torch.Dispose();
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine(Rack.Torches);
                """,
                "What do the last two lines of output say?",
                ["A trap!, then 3", "A trap!, then 2", "3, then A trap!", "Nothing: the program crashes"],
                0,
                "The inner finally block disposes the torch on the way out, so it's back on the rack before the outer catch block prints the message. Then the rack is full: 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The standard name",
                Prompt = """
                    This torch gives itself back with PutBack. Give it the standard name: make Torch implement IDisposable, rename PutBack to Dispose, and call Dispose instead. The output stays the same:

                    ```text
                    Ayla takes a torch.
                    On the rack: 2
                    Ayla puts the torch back.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Torch torch = new Torch("Ayla");
                    Console.WriteLine($"On the rack: {Rack.Torches}");
                    torch.PutBack();
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void PutBack()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla takes a torch.
                    On the rack: 2
                    Ayla puts the torch back.
                    On the rack: 3
                    """,
                MustContain = ["class Torch : IDisposable", "public void Dispose()", "torch.Dispose();"],
                MustNotContain = ["PutBack"],
                Hint = "Three changes: `: IDisposable` after the class's name, the method's new name, and the call at the top.",
                Solution = """
                    Torch torch = new Torch("Ayla");
                    Console.WriteLine($"On the rack: {Rack.Torches}");
                    torch.Dispose();
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} takes a torch.");
                        }

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder} puts the torch back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A horse you can dispose",
                Prompt = """
                    Write a static class `Stable` with `Horses` starting at 2, and `Lend()` and `TakeBack()`. Write a class `Horse` that implements IDisposable: its constructor takes the rider's name, borrows a horse and prints `RIDER rides out.`; `Ride(string place)` prints `RIDER rides to the PLACE.`; and Dispose gives the horse back and prints `RIDER brings the horse home.`

                    Dain rides to the mill. Dispose the horse, then print the stable:

                    ```text
                    Dain rides out.
                    Dain rides to the mill.
                    Dain brings the horse home.
                    Horses in the stable: 2
                    ```
                    """,
                ExpectedOutput = """
                    Dain rides out.
                    Dain rides to the mill.
                    Dain brings the horse home.
                    Horses in the stable: 2
                    """,
                MustContain = ["class Horse : IDisposable", "public void Dispose()", ".Dispose();"],
                MustNotContain = ["stable: 2"],
                Hint = "It's the torch from the first example with new names. Dispose is public, void and takes nothing.",
                Solution = """
                    Horse horse = new Horse("Dain");
                    horse.Ride("mill");
                    horse.Dispose();
                    Console.WriteLine($"Horses in the stable: {Stable.Horses}");

                    static class Stable
                    {
                        public static int Horses { get; private set; } = 2;

                        public static void Lend() => Horses--;

                        public static void TakeBack() => Horses++;
                    }

                    class Horse : IDisposable
                    {
                        private readonly string _rider;

                        public Horse(string rider)
                        {
                            _rider = rider;
                            Stable.Lend();
                            Console.WriteLine($"{_rider} rides out.");
                        }

                        public void Ride(string place) => Console.WriteLine($"{_rider} rides to the {place}.");

                        public void Dispose()
                        {
                            Stable.TakeBack();
                            Console.WriteLine($"{_rider} brings the horse home.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Disposed in a finally block",
                Prompt = """
                    Write the `Rack` (3 torches) and the disposable `Torch` from the first example, with Search. Keep `string[] rooms = ["hall", "armoury"];`. Make a torch for Cora, and in a try block search `rooms[0]` and then `rooms[1]`. Dispose the torch in a finally block, then print the rack:

                    ```text
                    Cora lights a torch.
                    Cora searches the hall.
                    Cora searches the armoury.
                    Cora's torch goes out.
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Cora lights a torch.
                    Cora searches the hall.
                    Cora searches the armoury.
                    Cora's torch goes out.
                    On the rack: 3
                    """,
                MustContain = ["class Torch : IDisposable", "finally", "torch.Dispose();", "rooms[1]"],
                MustNotContain = ["rack: 3"],
                Hint = "Make the torch before try. The try block holds the two searches, and the finally block holds the Dispose.",
                Solution = """
                    string[] rooms = ["hall", "armoury"];

                    Torch torch = new Torch("Cora");
                    try
                    {
                        torch.Search(rooms[0]);
                        torch.Search(rooms[1]);
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Through the interface",
                Prompt = """
                    Write a static class `KeyHook` with `Keys` starting at 1, and a class `Key` that implements IDisposable: its constructor takes the holder's name, borrows the key and prints `HOLDER takes the vault key.`, and Dispose gives it back and prints `HOLDER hangs the key back.`

                    Keep Bram's key in a variable of the interface's type: `IDisposable key = new Key("Bram");`. Print the hook, dispose the key through that variable, and print the hook again:

                    ```text
                    Bram takes the vault key.
                    Keys on the hook: 0
                    Bram hangs the key back.
                    Keys on the hook: 1
                    ```
                    """,
                ExpectedOutput = """
                    Bram takes the vault key.
                    Keys on the hook: 0
                    Bram hangs the key back.
                    Keys on the hook: 1
                    """,
                MustContain = ["IDisposable key = new Key(\"Bram\");", "key.Dispose();", "class Key : IDisposable"],
                MustNotContain = ["hook: 0", "hook: 1"],
                Hint = "A variable of an interface type can hold any object that implements it (lesson 2.10.4), and Dispose is the one thing IDisposable promises.",
                Solution = """
                    IDisposable key = new Key("Bram");
                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");
                    key.Dispose();
                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend() => Keys--;

                        public static void TakeBack() => Keys++;
                    }

                    class Key : IDisposable
                    {
                        private readonly string _holder;

                        public Key(string holder)
                        {
                            _holder = holder;
                            KeyHook.Lend();
                            Console.WriteLine($"{_holder} takes the vault key.");
                        }

                        public void Dispose()
                        {
                            KeyHook.TakeBack();
                            Console.WriteLine($"{_holder} hangs the key back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One hatch for everything",
                Prompt = """
                    Write a static class `Quartermaster` with `Torches` starting at 2 and `Shovels` starting at 1, and methods to lend and take back each. Write two disposable classes:

                    - `Torch`: its constructor borrows a torch and prints `HOLDER lights a torch.`; Dispose gives it back and prints `HOLDER's torch goes out.`
                    - `Shovel`: its constructor borrows a shovel and prints `HOLDER shoulders a shovel.`; Dispose gives it back and prints `HOLDER hands back the shovel.`

                    Put a torch and a shovel for Dain in a `List<IDisposable>`, print the counts, dispose everything in the list with a foreach, and print the counts again:

                    ```text
                    Dain lights a torch.
                    Dain shoulders a shovel.
                    Torches: 1, shovels: 0
                    Dain's torch goes out.
                    Dain hands back the shovel.
                    Torches: 2, shovels: 1
                    ```
                    """,
                ExpectedOutput = """
                    Dain lights a torch.
                    Dain shoulders a shovel.
                    Torches: 1, shovels: 0
                    Dain's torch goes out.
                    Dain hands back the shovel.
                    Torches: 2, shovels: 1
                    """,
                MustContain = ["List<IDisposable>", "foreach (IDisposable", "class Shovel : IDisposable"],
                MustNotContain = ["shovels: 0", "shovels: 1"],
                Hint = "The list's type is the interface, so it can hold both classes, and the foreach calls Dispose on each without knowing which it is.",
                Solution = """
                    List<IDisposable> borrowed = [new Torch("Dain"), new Shovel("Dain")];
                    Console.WriteLine($"Torches: {Quartermaster.Torches}, shovels: {Quartermaster.Shovels}");

                    foreach (IDisposable thing in borrowed)
                    {
                        thing.Dispose();
                    }

                    Console.WriteLine($"Torches: {Quartermaster.Torches}, shovels: {Quartermaster.Shovels}");

                    static class Quartermaster
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int Shovels { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendShovel() => Shovels--;

                        public static void TakeBackShovel() => Shovels++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendTorch();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Dispose()
                        {
                            Quartermaster.TakeBackTorch();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }

                    class Shovel : IDisposable
                    {
                        private readonly string _holder;

                        public Shovel(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendShovel();
                            Console.WriteLine($"{_holder} shoulders a shovel.");
                        }

                        public void Dispose()
                        {
                            Quartermaster.TakeBackShovel();
                            Console.WriteLine($"{_holder} hands back the shovel.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Leave it to the owner",
                Prompt = """
                    Guide is only lent Ayla's torch, but it disposes it anyway. The torch goes out after the cellar, Ayla searches the crypt with a torch that's out, and the top-level code disposes it a second time, so the rack ends with 4. Fix it so only the owner disposes:

                    ```text
                    Ayla lights a torch.
                    Bram follows the light into the cellar.
                    Ayla searches the cellar.
                    Ayla searches the crypt.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        Guide(torch, "cellar");
                        torch.Search("crypt");
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Guide(Torch light, string room)
                    {
                        Console.WriteLine($"Bram follows the light into the {room}.");
                        light.Search(room);
                        light.Dispose();
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Bram follows the light into the cellar.
                    Ayla searches the cellar.
                    Ayla searches the crypt.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                MustNotContain = ["light.Dispose()"],
                Hint = "Who made the torch? Only that code owns it, so only that code disposes it.",
                Solution = """
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        Guide(torch, "cellar");
                        torch.Search("crypt");
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Guide(Torch light, string room)
                    {
                        Console.WriteLine($"Bram follows the light into the {room}.");
                        light.Search(room);
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the lantern down the well",
                Prompt = """
                    Without looking back, write a static class `Shed` with `Lanterns` starting at 2, and a disposable `Lantern`: its constructor takes the holder's name, borrows a lantern and prints `HOLDER lights a lantern.`; `Shine(string place, int feet)` prints `The lantern shows PLACE, FEET feet down.`; and Dispose gives it back and prints `HOLDER's lantern goes out.`

                    Keep `Dictionary<string, int> depth = new() { ["well"] = 30 };`. Inside an outer try block, make Bram's lantern, then in an inner try block shine it on `"the well"` at `depth["well"]` and on `"the pit"` at `depth["pit"]`, disposing it in the inner finally block. The outer try catches the KeyNotFoundException with `Nobody has measured the pit.` Last, print the shed:

                    ```text
                    Bram lights a lantern.
                    The lantern shows the well, 30 feet down.
                    Bram's lantern goes out.
                    Nobody has measured the pit.
                    Lanterns in the shed: 2
                    ```
                    """,
                ExpectedOutput = """
                    Bram lights a lantern.
                    The lantern shows the well, 30 feet down.
                    Bram's lantern goes out.
                    Nobody has measured the pit.
                    Lanterns in the shed: 2
                    """,
                MustContain = ["class Lantern : IDisposable", "finally", "catch (KeyNotFoundException)"],
                MustNotContain = ["shed: 2"],
                Hint = "Two try statements, one inside the other: the inner one's finally disposes the lantern, and the outer one's catch prints the message after the lantern has gone out.",
                Solution = """
                    Dictionary<string, int> depth = new() { ["well"] = 30 };

                    try
                    {
                        Lantern lantern = new Lantern("Bram");
                        try
                        {
                            lantern.Shine("the well", depth["well"]);
                            lantern.Shine("the pit", depth["pit"]);
                        }
                        finally
                        {
                            lantern.Dispose();
                        }
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("Nobody has measured the pit.");
                    }

                    Console.WriteLine($"Lanterns in the shed: {Shed.Lanterns}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 2;

                        public static void Lend() => Lanterns--;

                        public static void TakeBack() => Lanterns++;
                    }

                    class Lantern : IDisposable
                    {
                        private readonly string _holder;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.Lend();
                            Console.WriteLine($"{_holder} lights a lantern.");
                        }

                        public void Shine(string place, int feet) => Console.WriteLine($"The lantern shows {place}, {feet} feet down.");

                        public void Dispose()
                        {
                            Shed.TakeBack();
                            Console.WriteLine($"{_holder}'s lantern goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armoury",
                Prompt = """
                    Before the drill, each hero borrows a sword and a shield from the armoury, and everything goes back afterwards. Write:

                    - a static class `Armoury` with `Swords` and `Shields`, both starting at 2, and methods to lend and take back each;
                    - two disposable classes, `Sword` and `Shield`. Each constructor takes the hero's name, borrows one and prints `HERO takes a sword.` or `HERO takes a shield.`; each Dispose gives it back and prints `HERO returns the sword.` or `HERO returns the shield.`;
                    - a method `List<IDisposable> Arm(string hero)` that gives back a new list holding a new Sword and a new Shield for that hero.

                    Make one list of all the kit with spreads: `List<IDisposable> kit = [.. Arm("Ayla"), .. Arm("Bram")];`. In a try block, print the armoury and `Ayla and Bram drill in the yard.` In a finally block, dispose everything in the kit. Then print the armoury again:

                    ```text
                    Ayla takes a sword.
                    Ayla takes a shield.
                    Bram takes a sword.
                    Bram takes a shield.
                    Swords: 0, shields: 0
                    Ayla and Bram drill in the yard.
                    Ayla returns the sword.
                    Ayla returns the shield.
                    Bram returns the sword.
                    Bram returns the shield.
                    Swords: 2, shields: 2
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes a sword.
                    Ayla takes a shield.
                    Bram takes a sword.
                    Bram takes a shield.
                    Swords: 0, shields: 0
                    Ayla and Bram drill in the yard.
                    Ayla returns the sword.
                    Ayla returns the shield.
                    Bram returns the sword.
                    Bram returns the shield.
                    Swords: 2, shields: 2
                    """,
                MustContain = ["List<IDisposable> Arm(string hero)", "finally", "class Sword : IDisposable", "class Shield : IDisposable"],
                MustNotContain = ["Swords: 0", "Swords: 2"],
                Hint = "Arm can be one line: `=> [new Sword(hero), new Shield(hero)];`. The finally block is a foreach over the kit that calls Dispose on each.",
                Solution = """
                    List<IDisposable> kit = [.. Arm("Ayla"), .. Arm("Bram")];
                    try
                    {
                        Console.WriteLine($"Swords: {Armoury.Swords}, shields: {Armoury.Shields}");
                        Console.WriteLine("Ayla and Bram drill in the yard.");
                    }
                    finally
                    {
                        foreach (IDisposable item in kit)
                        {
                            item.Dispose();
                        }
                    }

                    Console.WriteLine($"Swords: {Armoury.Swords}, shields: {Armoury.Shields}");

                    List<IDisposable> Arm(string hero) => [new Sword(hero), new Shield(hero)];

                    static class Armoury
                    {
                        public static int Swords { get; private set; } = 2;
                        public static int Shields { get; private set; } = 2;

                        public static void LendSword() => Swords--;

                        public static void TakeBackSword() => Swords++;

                        public static void LendShield() => Shields--;

                        public static void TakeBackShield() => Shields++;
                    }

                    class Sword : IDisposable
                    {
                        private readonly string _hero;

                        public Sword(string hero)
                        {
                            _hero = hero;
                            Armoury.LendSword();
                            Console.WriteLine($"{_hero} takes a sword.");
                        }

                        public void Dispose()
                        {
                            Armoury.TakeBackSword();
                            Console.WriteLine($"{_hero} returns the sword.");
                        }
                    }

                    class Shield : IDisposable
                    {
                        private readonly string _hero;

                        public Shield(string hero)
                        {
                            _hero = hero;
                            Armoury.LendShield();
                            Console.WriteLine($"{_hero} takes a shield.");
                        }

                        public void Dispose()
                        {
                            Armoury.TakeBackShield();
                            Console.WriteLine($"{_hero} returns the shield.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.2.d1",
                Prompt = """
                    This should print the lines below, but it doesn't build. Sharpen reports **CS0737**: 'Torch' does not implement interface member 'IDisposable.Dispose()'. 'Torch.Dispose()' cannot implement an interface member because it is not public. Where Dispose is called, it also reports **CS0122**, because a private method can't be called from outside its class. Fix the cause:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                BrokenCode = """
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        torch.Search("cellar");
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                Hint = "A method with no access modifier is private. What must a method that implements an interface's member be?",
                Solution = """
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        torch.Search("cellar");
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `class Torch : IDisposable` promise?",
                null,
                ["That Torch has a public Dispose method that gives back what it holds", "That the garbage collector will dispose every Torch", "That a Torch can't be used after it's made", "That Torch frees its own memory"],
                0,
                "IDisposable lists one method, Dispose. Implementing it promises the method is there, and by custom, that calling it gives back what the object holds."),
            new QuizQuestion(
                "Who should call an object's Dispose?",
                null,
                ["Its owner: the code that made it, or was handed it to keep", "Any method it's passed to", "The garbage collector", "Nobody: .NET calls it when the program ends"],
                0,
                "The owner decides when it's finished with the object. A method that's only lent it mustn't dispose it, because the owner may still need it."),
            new QuizQuestion(
                "After `torch.Dispose();`, what has happened to the Torch object's memory?",
                null,
                ["Nothing yet: the garbage collector frees it later, once nothing refers to it", "It was freed by Dispose", "It's been set to null", "It's been copied back to the rack"],
                0,
                "Dispose gives back what the object borrowed. The object itself stays in memory like any other, until the garbage collector frees it."),
            new QuizQuestion(
                "Why is the object made before try, not inside it?",
                "Torch torch = new Torch(\"Bram\");\ntry\n{\n    torch.Search(\"crypt\");\n}\nfinally\n{\n    torch.Dispose();\n}",
                ["So the finally block only runs once there's a torch to dispose", "Because objects can't be made inside a try block", "So the torch is disposed twice", "It makes no difference where it's made"],
                0,
                "If the constructor throws, there's no torch, and nothing to give back. Made before try, a failed constructor skips the try statement, finally block and all."),
            new QuizQuestion(
                "A class says `: IDisposable` but its giving-back method is still called PutBack. What happens?",
                null,
                ["Error CS0535: it doesn't implement IDisposable.Dispose()", "It compiles, and PutBack is used as Dispose", "It compiles, and Dispose does nothing", "Error CS0737: PutBack isn't public"],
                0,
                "The compiler only accepts a method named Dispose, with no parameters, as the interface's member. With none, the promise isn't kept: CS0535."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.2.c1", "What does it mean to dispose an object?", "To give back what it holds, by calling its Dispose method, as soon as you've finished with it."),
            new RecapCard("4.6.2.c2", "What does IDisposable list?", "One method: public void Dispose(), with no parameters."),
            new RecapCard("4.6.2.c3", "Who disposes an object?", "Its owner, the code that made it or was handed it to keep. Code that was only lent it leaves it alone."),
            new RecapCard("4.6.2.c4", "Where does the call to Dispose go?", "In a finally block, after a try block that uses the object, with the object made before try."),
        ],
    };

    private static LessonContent UsingDisposingForYou() => new()
    {
        LessonId = "4.6.3",
        Concept = """
            The try and finally of lesson 4.6.2 are right, but they're seven lines of scaffolding around one line of work, every time something is borrowed. They're easy to get wrong, too: dispose the wrong variable, or put the work after the finally block instead of inside the try.

            A **using statement** is a using block or declaration that calls Dispose for you when the block or method ends, even if an exception is thrown.

            **Why you'd want it.** You write what you borrow once, where you borrow it, and C# makes sure it goes back. Nobody reading the code has to check the finally block, because there isn't one to get wrong.

            Think of a cellar door on a spring. However you leave, strolling out, running from a rat or thrown out by the innkeeper, it swings shut behind you. You never have to remember to close it.

            **The smallest program:**

            ```
            using (Torch torch = new Torch("Ayla"))
            {
                torch.Search("cellar");
            }

            Console.WriteLine($"On the rack: {Rack.Torches}");
            ```

            ```text
            Ayla lights a torch.
            Ayla searches the cellar.
            Ayla's torch goes out.
            On the rack: 3
            ```

            Rack and Torch are lesson 4.6.2's, unchanged.

            **Piece by piece:**

            - `using (...)` holds one variable, made there and then. Its type must implement IDisposable.
            - The block after it is where the torch is used.
            - At the closing brace, C# calls `torch.Dispose()`, however the block is left: by reaching the end, by return or break, or by an exception.
            - The variable only exists inside the block, so nothing after it can use a torch that's out.

            **The declaration.** Leave out the brackets and the block, and the variable lasts until the end of the block it's declared in, such as a method:

            ```
            void Explore(string hero, string room)
            {
                using Torch torch = new Torch(hero);
                torch.Search(room);
                Console.WriteLine($"{hero} heads back up.");
            }
            ```

            Here the torch goes out as Explore ends, after `heads back up`. The declaration saves a level of braces, which is why it's the usual choice.

            **Several at once.** Two using declarations in a row are disposed in reverse order: the last one made goes back first. Undoing happens in the opposite order to doing, like taking plates off a stack.

            **Not the using directive.** `using Xunit;` at the top of a file is a using directive (lesson 1.18.5): it names a namespace. A using statement, inside your code, disposes something. Same word, two jobs.

            **The rules:**

            1. `using (Type name = new Type(...)) { }` disposes at the closing brace.
            2. `using Type name = new Type(...);` disposes at the end of the enclosing block: the method, a loop's body, an if's braces, or the top-level statements.
            3. Either way, Dispose runs however the block is left, exceptions included.
            4. Several are disposed in reverse order of making.
            5. The type must implement IDisposable, and the variable can't be given a new value.
            6. Use the declaration when the object is needed until the block ends, and a block when it should go back sooner.

            **Common mistakes:**

            - A class with a Dispose method that doesn't say `: IDisposable`: **CS1674**, because the type in a using statement must implement IDisposable.
            - Giving the variable a new value, such as `torch = new Torch("Bram");`: **CS1656**, Cannot assign to 'torch' because it is a 'using variable'.
            - A using declaration at the top of a long method keeps the torch lit until the very end. Use a block, or a smaller method.
            - Mixing it up with the using directive at the top of the file.
            """,
        UnderTheHood = """
            **What it becomes.** The compiler turns the using block in the smallest program into the try and finally you wrote by hand in lesson 4.6.2, with one more pair of braces round all of it, so torch can't be used afterwards:

            ```
            {
                Torch torch = new Torch("Ayla");
                try
                {
                    torch.Search("cellar");
                }
                finally
                {
                    if (torch != null)
                    {
                        ((IDisposable)torch).Dispose();
                    }
                }
            }
            ```

            The check for null means a variable that holds null is simply skipped. The cast calls Dispose through the interface, so it works even when a class implements Dispose explicitly (lesson 2.10.7).

            **Declarations too.** `using Torch torch = ...;` becomes the same try and finally, with the try running to the end of the enclosing block. Two declarations become one try statement inside another, so the inner one, the second torch, is disposed first.

            **Top-level statements.** They're the body of Main (lesson 1.18.3), so a using declaration among them is disposed when they end, after their last line.

            **foreach does it too.** The compiler wraps a foreach loop in the same kind of try and finally, to dispose the enumerator (lesson 3.4.1).
            """,
        Examples =
        [
            new WorkedExample(
                "A using block",
                """
                using (Torch torch = new Torch("Ayla"))
                {
                    torch.Search("cellar");
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla searches the cellar.
                Ayla's torch goes out.
                On the rack: 3
                ```

                The using statement makes the torch, runs the block, and calls Dispose at the closing brace, before the rack is printed. Nowhere in the program does `Dispose()` appear as a call: C# writes it for you.

                **Try this:** add `torch.Search("well");` after the closing brace. It's error CS0103, The name 'torch' does not exist in the current context: the variable ended with its block, so a torch that's out can't be used by mistake.
                """),
            new WorkedExample(
                "A using declaration",
                """
                Explore("Ayla", "cellar");
                Explore("Bram", "crypt");
                Console.WriteLine($"On the rack: {Rack.Torches}");

                void Explore(string hero, string room)
                {
                    using Torch torch = new Torch(hero);
                    torch.Search(room);
                    Console.WriteLine($"{hero} heads back up.");
                }

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla searches the cellar.
                Ayla heads back up.
                Ayla's torch goes out.
                Bram lights a torch.
                Bram searches the crypt.
                Bram heads back up.
                Bram's torch goes out.
                On the rack: 3
                ```

                The declaration has no block of its own, so the torch lasts until the end of the block it's in: Explore's body. That's why `heads back up` comes before the torch goes out. Each call to Explore gets its own torch and gives it back as it returns.

                Compare it with lesson 4.6.1's second example, which dropped its torches: the same method, plus one word, and the rack ends full.

                **Try this:** call Explore a third time, for Cora. The rack still ends at 3, because each torch is back before the next is taken.
                """),
            new WorkedExample(
                "Thrown out, still put out",
                """
                try
                {
                    Descend("Ayla", 2);
                    Descend("Bram", 9);
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("The stairs end in darkness.");
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                void Descend(string hero, int floor)
                {
                    string[] floors = ["cellar", "crypt", "catacombs"];
                    using Torch torch = new Torch(hero);
                    torch.Search(floors[floor]);
                }

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla searches the catacombs.
                Ayla's torch goes out.
                Bram lights a torch.
                Bram's torch goes out.
                The stairs end in darkness.
                On the rack: 3
                ```

                There's no floor 9, so `floors[9]` throws an IndexOutOfRangeException before Bram can search. Descend doesn't catch it, but the using declaration's hidden finally block runs on the way out, so Bram's torch goes out before the top-level catch block prints its line.

                **Try this:** swap the two calls. Bram's descent throws first, so Ayla never goes down at all, but the rack still ends at 3.
                """),
            new WorkedExample(
                "Last made, first back",
                """
                using Torch first = new Torch("Ayla");
                using Torch second = new Torch("Bram");
                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Dispose()
                    {
                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Bram lights a torch.
                On the rack: 1
                Bram's torch goes out.
                Ayla's torch goes out.
                ```

                Two using declarations in the top-level statements. Both torches last until the top-level statements end, after the WriteLine, and then they're disposed in reverse order: Bram's, made last, goes out first.

                The order matters when one thing depends on another. If Bram's torch had been lit from Ayla's, hers should still be burning while his is put out.

                **Try this:** add a third declaration, for Cora. Work out the order of the last three lines before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Torch prints "HOLDER lights a torch." when it's made, and "HOLDER's torch goes out." when it's disposed.
                Camp();
                Console.WriteLine("Morning.");

                void Camp()
                {
                    using Torch torch = new Torch("Ayla");
                    using Torch spare = new Torch("Bram");
                    Console.WriteLine("Night falls.");
                }
                """,
                "What are the last three lines printed?",
                ["Bram's torch goes out., Ayla's torch goes out., Morning.", "Ayla's torch goes out., Bram's torch goes out., Morning.", "Morning., Bram's torch goes out., Ayla's torch goes out.", "Night falls., Morning., Ayla's torch goes out."],
                0,
                "Both torches last until Camp ends, so they go out before Morning. is printed, in reverse order of making: Bram's, then Ayla's."),
            new PredictQuestion(
                """
                // Torch prints "HOLDER lights a torch." when it's made, and "HOLDER's torch goes out." when it's disposed.
                try
                {
                    using (Torch torch = new Torch("Cora"))
                    {
                        Console.WriteLine("A trap springs!");
                        throw new InvalidOperationException("Trapped.");
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                """,
                "What are the last two lines printed?",
                ["Cora's torch goes out., then Trapped.", "Trapped., then Cora's torch goes out.", "A trap springs!, then Trapped.", "Trapped. only: the torch never goes out"],
                0,
                "The exception leaves the using block, and its hidden finally block disposes the torch on the way out. Only then does the catch block run."),
            new PredictQuestion(
                """
                using (Torch torch = new Torch("Ayla"))
                {
                    torch.Search("hall");
                }

                torch.Search("vault");
                """,
                "What happens?",
                ["Error CS0103: the name 'torch' doesn't exist after the block", "Both searches run", "The second search throws an exception", "The torch is lit again for the vault"],
                0,
                "A variable made in a using block's brackets only exists inside that block. That's on purpose: after the closing brace the torch is out, so code can't use it by mistake."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Let using write it",
                Prompt = """
                    Replace the try and finally with a using block, so the program never calls Dispose itself. The output stays the same:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla searches the well.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Torch torch = new Torch("Ayla");
                    try
                    {
                        torch.Search("cellar");
                        torch.Search("well");
                    }
                    finally
                    {
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla searches the well.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                MustContain = ["using (Torch torch = new Torch(\"Ayla\"))"],
                MustNotContain = ["finally", ".Dispose();"],
                Hint = "The making of the torch goes in the using statement's brackets, and the try block's two lines go in its block.",
                Solution = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                        torch.Search("well");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A declaration in a method",
                Prompt = """
                    Write the `Rack` (3 torches) and the disposable `Torch` with Search. Write a method `void Explore(string hero, string room)` that takes a torch with `using Torch torch = new Torch(hero);`, searches the room, and prints `HERO heads back up.` Explore the cellar with Ayla and the crypt with Bram, then print the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla heads back up.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram searches the crypt.
                    Bram heads back up.
                    Bram's torch goes out.
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla heads back up.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram searches the crypt.
                    Bram heads back up.
                    Bram's torch goes out.
                    On the rack: 3
                    """,
                MustContain = ["using Torch torch = new Torch(hero);"],
                MustNotContain = ["finally", ".Dispose();", "rack: 3"],
                Hint = "A using declaration lasts until the end of the block it's in, so the torch goes out as Explore ends, after its last line.",
                Solution = """
                    Explore("Ayla", "cellar");
                    Explore("Bram", "crypt");
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Explore(string hero, string room)
                    {
                        using Torch torch = new Torch(hero);
                        torch.Search(room);
                        Console.WriteLine($"{hero} heads back up.");
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The key in a using block",
                Prompt = """
                    Write a static class `KeyHook` with `Keys` starting at 1, and a disposable `Key`: its constructor takes the holder's name, borrows the key and prints `HOLDER takes the vault key.`; `Open(string door)` prints `HOLDER opens the DOOR.`; and Dispose gives the key back and prints `HOLDER hangs the key back.`

                    In a using block, Bram takes the key and opens the vault. After the block, print the hook:

                    ```text
                    Bram takes the vault key.
                    Bram opens the vault.
                    Bram hangs the key back.
                    Keys on the hook: 1
                    ```
                    """,
                ExpectedOutput = """
                    Bram takes the vault key.
                    Bram opens the vault.
                    Bram hangs the key back.
                    Keys on the hook: 1
                    """,
                MustContain = ["using (Key key = new Key(\"Bram\"))", "class Key : IDisposable"],
                MustNotContain = ["finally", ".Dispose();", "hook: 1"],
                Hint = "using, then the making of the key in brackets, then a block holding the call to Open. The key is back on the hook by the closing brace.",
                Solution = """
                    using (Key key = new Key("Bram"))
                    {
                        key.Open("vault");
                    }

                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend() => Keys--;

                        public static void TakeBack() => Keys++;
                    }

                    class Key : IDisposable
                    {
                        private readonly string _holder;

                        public Key(string holder)
                        {
                            _holder = holder;
                            KeyHook.Lend();
                            Console.WriteLine($"{_holder} takes the vault key.");
                        }

                        public void Open(string door) => Console.WriteLine($"{_holder} opens the {door}.");

                        public void Dispose()
                        {
                            KeyHook.TakeBack();
                            Console.WriteLine($"{_holder} hangs the key back.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "One torch is enough",
                Prompt = """
                    The rack holds a single torch, and its `Lend()` throws `new InvalidOperationException("The rack is empty.")` when there's none left. Write it, and the disposable `Torch` (without Search).

                    Keep `string[] party = ["Ayla", "Bram", "Cora"];`. In a foreach over the party, each hero takes the torch with a using declaration and prints `HERO crosses the bridge.` Because the torch goes back at the end of each pass, one is enough for all three. Then print the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla crosses the bridge.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram crosses the bridge.
                    Bram's torch goes out.
                    Cora lights a torch.
                    Cora crosses the bridge.
                    Cora's torch goes out.
                    On the rack: 1
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla crosses the bridge.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram crosses the bridge.
                    Bram's torch goes out.
                    Cora lights a torch.
                    Cora crosses the bridge.
                    Cora's torch goes out.
                    On the rack: 1
                    """,
                MustContain = ["using Torch torch = new Torch(hero);", "throw new InvalidOperationException(\"The rack is empty.\")"],
                MustNotContain = [".Dispose();", "rack: 1"],
                Hint = "A loop's body is a block, so a using declaration inside it is disposed at the end of every pass.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cora"];

                    foreach (string hero in party)
                    {
                        using Torch torch = new Torch(hero);
                        Console.WriteLine($"{hero} crosses the bridge.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Last made, first back",
                Prompt = """
                    Write a static class `Quartermaster` with `Torches` starting at 2 and `Ropes` starting at 1, with methods to lend and take back each, and two disposable classes: `Torch` (`HOLDER lights a torch.` and `HOLDER's torch goes out.`) and `Rope` (`HOLDER coils a rope over one shoulder.` and `HOLDER hands back the rope.`).

                    Write a method `void Climb(string hero)` with two using declarations, a torch and then a rope, that prints `HERO climbs down the shaft.` Climb with Cora, then print the counts:

                    ```text
                    Cora lights a torch.
                    Cora coils a rope over one shoulder.
                    Cora climbs down the shaft.
                    Cora hands back the rope.
                    Cora's torch goes out.
                    Torches: 2, ropes: 1
                    ```
                    """,
                ExpectedOutput = """
                    Cora lights a torch.
                    Cora coils a rope over one shoulder.
                    Cora climbs down the shaft.
                    Cora hands back the rope.
                    Cora's torch goes out.
                    Torches: 2, ropes: 1
                    """,
                MustContain = ["using Torch", "using Rope", "class Rope : IDisposable"],
                MustNotContain = ["finally", ".Dispose();", "ropes: 1"],
                Hint = "Several using declarations go back in reverse order: the rope was made last, so it goes back first.",
                Solution = """
                    Climb("Cora");
                    Console.WriteLine($"Torches: {Quartermaster.Torches}, ropes: {Quartermaster.Ropes}");

                    void Climb(string hero)
                    {
                        using Torch torch = new Torch(hero);
                        using Rope rope = new Rope(hero);
                        Console.WriteLine($"{hero} climbs down the shaft.");
                    }

                    static class Quartermaster
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int Ropes { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendRope() => Ropes--;

                        public static void TakeBackRope() => Ropes++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendTorch();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Dispose()
                        {
                            Quartermaster.TakeBackTorch();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }

                    class Rope : IDisposable
                    {
                        private readonly string _holder;

                        public Rope(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendRope();
                            Console.WriteLine($"{_holder} coils a rope over one shoulder.");
                        }

                        public void Dispose()
                        {
                            Quartermaster.TakeBackRope();
                            Console.WriteLine($"{_holder} hands back the rope.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Out before the rest",
                Prompt = """
                    Ayla's torch is still burning while she rests by the fire, because the using declaration lasts until Visit ends. Change Visit so the torch goes out straight after the search, and is back on the rack before she rests:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the crypt.
                    Ayla's torch goes out.
                    Ayla rests by the fire.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Visit("Ayla");

                    void Visit(string hero)
                    {
                        using Torch torch = new Torch(hero);
                        torch.Search("crypt");
                        Console.WriteLine($"{hero} rests by the fire.");
                        Console.WriteLine($"On the rack: {Rack.Torches}");
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the crypt.
                    Ayla's torch goes out.
                    Ayla rests by the fire.
                    On the rack: 3
                    """,
                MustContain = ["using (Torch torch = new Torch(hero))"],
                MustNotContain = [".Dispose();"],
                Hint = "A declaration lasts to the end of the method. Which form of using ends at a closing brace you choose?",
                Solution = """
                    Visit("Ayla");

                    void Visit(string hero)
                    {
                        using (Torch torch = new Torch(hero))
                        {
                            torch.Search("crypt");
                        }

                        Console.WriteLine($"{hero} rests by the fire.");
                        Console.WriteLine($"On the rack: {Rack.Torches}");
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the empty urn",
                Prompt = """
                    Without looking back, write the `Rack` (3 torches) and a disposable `Torch` that prints `HOLDER lights a torch.` and `HOLDER's torch goes out.`

                    Keep `Dictionary<string, int> goldIn = new() { ["chest"] = 25 };` and write a method `void Open(string hero, string thing)` that takes a torch with a using declaration and prints `HERO finds N gold in the THING.`, reading N with `goldIn[thing]`. In a try block, open the chest with Ayla and the urn with Bram. Catch the KeyNotFoundException with `The urn holds only dust.`, then print the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla finds 25 gold in the chest.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram's torch goes out.
                    The urn holds only dust.
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla finds 25 gold in the chest.
                    Ayla's torch goes out.
                    Bram lights a torch.
                    Bram's torch goes out.
                    The urn holds only dust.
                    On the rack: 3
                    """,
                MustContain = ["using Torch torch = new Torch(hero);", "catch (KeyNotFoundException)"],
                MustNotContain = ["finally", ".Dispose();", "rack: 3"],
                Hint = "Open needs no try of its own: the using declaration's hidden finally block puts Bram's torch out on the way to the catch block at the top.",
                Solution = """
                    Dictionary<string, int> goldIn = new() { ["chest"] = 25 };

                    try
                    {
                        Open("Ayla", "chest");
                        Open("Bram", "urn");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("The urn holds only dust.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Open(string hero, string thing)
                    {
                        using Torch torch = new Torch(hero);
                        Console.WriteLine($"{hero} finds {goldIn[thing]} gold in the {thing}.");
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The barrow delve",
                Prompt = """
                    Ayla delves room by room, with a fresh torch for each. Write the `Rack` (3 torches) and the disposable `Torch` with Search.

                    Keep `string[] rooms = ["gate", "hall", "pit", "vault"];` and `int searched = 0;`. Write a method `void Enter(string room)` that takes a torch for Ayla with a using declaration. In the pit, it throws `new InvalidOperationException("The floor gives way in the pit!")`; anywhere else, it searches the room and adds 1 to searched.

                    In a try block, enter each room in turn, then print `The delve is done.` Catch the InvalidOperationException and print `The delve ends: ` and its Message. Last, print the rooms searched and the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the gate.
                    Ayla's torch goes out.
                    Ayla lights a torch.
                    Ayla searches the hall.
                    Ayla's torch goes out.
                    Ayla lights a torch.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Rooms searched: 2
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the gate.
                    Ayla's torch goes out.
                    Ayla lights a torch.
                    Ayla searches the hall.
                    Ayla's torch goes out.
                    Ayla lights a torch.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Rooms searched: 2
                    On the rack: 3
                    """,
                MustContain = ["using Torch", "throw new InvalidOperationException(\"The floor gives way in the pit!\")", "catch (InvalidOperationException ex)"],
                MustNotContain = ["finally", ".Dispose();", "searched: 2", "rack: 3"],
                Hint = "Enter can see searched, because a method among the top-level statements can use their variables (lesson 1.13.6). The vault is never entered: the exception from the pit skips the rest of the try block.",
                Solution = """
                    string[] rooms = ["gate", "hall", "pit", "vault"];
                    int searched = 0;

                    try
                    {
                        foreach (string room in rooms)
                        {
                            Enter(room);
                        }

                        Console.WriteLine("The delve is done.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Rooms searched: {searched}");
                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    void Enter(string room)
                    {
                        using Torch torch = new Torch("Ayla");
                        if (room == "pit")
                        {
                            throw new InvalidOperationException("The floor gives way in the pit!");
                        }

                        torch.Search(room);
                        searched++;
                    }

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.3.d1",
                Prompt = """
                    This should print the lines below, but it doesn't build. Sharpen reports **CS1674** on the using statement: the type in it must implement IDisposable. Torch has a Dispose method, so what's missing?

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                BrokenCode = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                Hint = "A using statement calls Dispose through the interface. Having a method of the right name isn't enough: the class has to say it keeps IDisposable's promise.",
                Solution = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a using block dispose its object?",
                "using (Torch torch = new Torch(\"Ayla\"))\n{\n    torch.Search(\"hall\");\n}",
                ["At the closing brace, however the block is left, exceptions included", "Only if the block finishes without an exception", "When the garbage collector next runs", "When the program ends"],
                0,
                "A using statement becomes a try and finally, so Dispose runs as the block is left, whether it finished, returned or threw."),
            new QuizQuestion(
                "When is the torch from `using Torch torch = new Torch(\"Ayla\");` disposed?",
                null,
                ["At the end of the block it's declared in, such as the method", "At once, on the next line", "When the next using declaration is made", "Never: a declaration doesn't dispose"],
                0,
                "A using declaration has no block of its own, so it lasts until the end of the block around it: a method's body, a loop's body, or the top-level statements."),
            new QuizQuestion(
                "A method makes a torch with one using declaration, then a rope with another. Which is disposed first?",
                null,
                ["The rope, because the last one made goes back first", "The torch, because it was made first", "Both at exactly the same moment", "Whichever the garbage collector finds first"],
                0,
                "Several using declarations are disposed in reverse order of making, as one try statement nested inside another."),
            new QuizQuestion(
                "What is `using Xunit;` at the top of a file?",
                null,
                ["A using directive, naming a namespace, not a using statement", "A using statement that disposes Xunit", "A using declaration", "A mistake: using only works on disposable objects"],
                0,
                "The same word does two jobs. At the top of a file it's a using directive (lesson 1.18.5). Inside code, with a variable, it's a using statement."),
            new QuizQuestion(
                "What does the compiler say?",
                "using Torch torch = new Torch(\"Ayla\");\ntorch = new Torch(\"Bram\");",
                ["Error CS1656: a using variable can't be given a new value", "Nothing: Ayla's torch is disposed and Bram's kept", "Error CS1674: Torch isn't disposable", "Nothing: both torches are disposed at the end"],
                0,
                "A variable made by a using statement is read-only. Otherwise the using statement would dispose whatever it held at the end, and Ayla's torch would never go back."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.3.c1", "What does a using statement do?", "It calls Dispose for you when its block or method ends, even if an exception is thrown."),
            new RecapCard("4.6.3.c2", "What's the difference between a using block and a using declaration?", "A block disposes at its closing brace. A declaration, with no brackets or block, disposes at the end of the block it's in."),
            new RecapCard("4.6.3.c3", "In what order are several using declarations disposed?", "In reverse order of making: the last one made goes back first."),
            new RecapCard("4.6.3.c4", "What does the compiler turn a using block into?", "A try block holding the work, and a finally block that calls Dispose if the variable isn't null."),
        ],
    };

    private static LessonContent DisposingSafely() => new()
    {
        LessonId = "4.6.4",
        Concept = """
            Dispose usually runs once, at the end of a using. But nothing stops it running twice: a using plus a call by hand, or two pieces of code that both think they own the torch. And nothing stops code using a torch after it's gone out. With lesson 4.6.2's Torch, both go wrong without a sound:

            ```
            Torch torch = new Torch("Ayla");
            torch.Dispose();
            torch.Dispose();
            torch.Search("crypt");
            Console.WriteLine($"On the rack: {Rack.Torches}");
            ```

            ```text
            Ayla lights a torch.
            Ayla's torch goes out.
            Ayla's torch goes out.
            Ayla searches the crypt.
            On the rack: 4
            ```

            The rack now counts a torch it never had, and a torch that's out has searched a crypt. A disposable object has two lives, in use and disposed, and a safe class behaves well in both, however it's called.

            **Why you'd want it.** A class can't choose its callers. A disposable class in Emberfall may be used from many places, and one stray second Dispose shouldn't put the game's counts wrong. Using a save file after it's closed should fail loudly, at the line that did it, not write nothing and carry on.

            Think of a library book. Hand it back twice and the library doesn't gain a book: the second time, the desk just says "already back". Ask to read it after you've returned it, and the librarian says no.

            **The safe torch:**

            ```
            class Torch : IDisposable
            {
                private readonly string _holder;
                private bool _disposed;

                public Torch(string holder)
                {
                    _holder = holder;
                    Rack.Lend();
                    Console.WriteLine($"{_holder} lights a torch.");
                }

                public void Search(string room)
                {
                    ObjectDisposedException.ThrowIf(_disposed, this);
                    Console.WriteLine($"{_holder} searches the {room}.");
                }

                public void Dispose()
                {
                    if (_disposed)
                    {
                        return;
                    }

                    Rack.TakeBack();
                    Console.WriteLine($"{_holder}'s torch goes out.");
                    _disposed = true;
                }
            }
            ```

            Now the same steps, with the search in a try block in case it's refused:

            ```
            Torch torch = new Torch("Ayla");
            torch.Dispose();
            torch.Dispose();

            try
            {
                torch.Search("crypt");
            }
            catch (ObjectDisposedException ex)
            {
                Console.WriteLine($"Refused: this {ex.ObjectName} is out.");
            }

            Console.WriteLine($"On the rack: {Rack.Torches}");
            ```

            ```text
            Ayla lights a torch.
            Ayla's torch goes out.
            Refused: this Torch is out.
            On the rack: 3
            ```

            **Piece by piece:**

            - `_disposed` starts false, a bool field's default value (lesson 2.1.4), and Dispose sets it to true once everything's given back.
            - Dispose checks it first. A second call returns at once, a guard clause (lesson 1.12.5), so it gives back nothing more. Doing it again changes nothing: Dispose is now **idempotent**.
            - `ObjectDisposedException.ThrowIf(_disposed, this);` guards every other member. When the condition is true, it throws an ObjectDisposedException, the exception .NET's own classes throw when they're used after disposing. Passing `this` puts the class's full name in the exception's ObjectName property: here, `Torch`. It's the same kind of one-line check as ArgumentNullException.ThrowIfNull (lesson 4.2.2).

            **Dispose never throws.** It often runs in a finally block, on the way out from an exception, and a new exception thrown there replaces the one already on its way (lesson 4.1.4). So Dispose doesn't call ThrowIf: a second call is quietly ignored.

            **Owning a disposable.** A class that makes a disposable object and keeps it in a field owns it, so it has something to give back too: it implements IDisposable, and its Dispose passes the job on.

            ```
            class Expedition : IDisposable
            {
                private readonly Torch _torch;
                private bool _disposed;

                public Expedition(string leader)
                {
                    _torch = new Torch(leader);
                }

                public void Dispose()
                {
                    if (_disposed)
                    {
                        return;
                    }

                    _torch.Dispose();
                    _disposed = true;
                }
            }
            ```

            A disposable it was only lent, by code that's still using it, it leaves alone.

            **The rules:**

            1. Keep a private bool field, `_disposed`.
            2. In Dispose: return at once if it's already disposed; otherwise give everything back, then set the flag.
            3. Start every other member that needs what was borrowed with `ObjectDisposedException.ThrowIf(_disposed, this);`.
            4. Dispose never throws.
            5. A class that owns a disposable field is disposable too, and disposes the field in its own Dispose.

            **Common mistakes:**

            - No flag, so a second Dispose gives back twice.
            - ThrowIf in Dispose itself, so the second call throws, which Dispose must never do.
            - A flag in Dispose but no check anywhere else, so a torch that's out still searches.
            - A disposable field in a class that isn't disposable. Nobody can ever dispose the torch inside it.
            """,
        UnderTheHood = """
            **Microsoft's rule.** .NET's guidance says Dispose should be callable many times without throwing, and that every call after the first should do nothing. .NET's own disposable classes follow it, so code that disposes them again, just in case, is safe.

            **Why throw at all, afterwards?** A torch that's out can't light a room, and carrying on quietly would hide the bug that used it: the search would seem to work. Failing fast (lesson 4.2.1), with the exception every C# programmer recognises, points straight at the line that's wrong. The files of unit 4.7 do the same.

            **Before ThrowIf.** Older code writes the check out by hand, with an if statement and `throw new ObjectDisposedException(...)`, passing the class's name. ThrowIf does exactly that in one line.

            **The flag's order.** The flag is set last, once everything is given back, which is how Microsoft writes it. Either way, by the time Dispose returns, a second call finds the flag set and does nothing.
            """,
        Words =
        [
            new GlossaryWord("idempotent", "Safe to do more than once, because doing it again changes nothing. A Dispose that ignores every call after the first is idempotent."),
        ],
        Examples =
        [
            new WorkedExample(
                "Out once, however often you ask",
                """
                using (Torch torch = new Torch("Ayla"))
                {
                    torch.Search("cellar");
                    torch.Dispose();
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{_holder} searches the {room}.");
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla searches the cellar.
                Ayla's torch goes out.
                On the rack: 3
                ```

                Ayla puts her torch out by hand inside the using block, and the using statement disposes it again at the closing brace. The first call gives the torch back and sets the flag. The second finds the flag set and returns at once, so there's one line about going out, and the rack is right.

                **Try this:** delete the if statement at the top of Dispose. The torch goes out twice and the rack ends at 4.
                """),
            new WorkedExample(
                "A spent torch refuses",
                """
                Torch torch = new Torch("Bram");
                torch.Search("hall");
                torch.Dispose();

                try
                {
                    torch.Search("vault");
                }
                catch (ObjectDisposedException ex)
                {
                    Console.WriteLine($"Refused: this {ex.ObjectName} is out.");
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{_holder} searches the {room}.");
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram lights a torch.
                Bram searches the hall.
                Bram's torch goes out.
                Refused: this Torch is out.
                On the rack: 3
                ```

                The first search runs: the flag is still false. After Dispose it's true, so the second search's first line throws an ObjectDisposedException before anything is printed. Its ObjectName is the class's name, `Torch`.

                In a real game you wouldn't catch it here. Using a disposed object is a bug, and the exception is there to point at it. This program catches it only so you can see what it carries.

                **Try this:** move `torch.Dispose();` to after the try statement. Now both searches run, and nothing is refused.
                """),
            new WorkedExample(
                "An owner passes it on",
                """
                using (Expedition expedition = new Expedition("Cora"))
                {
                    expedition.Explore("barrow");
                }

                Console.WriteLine($"On the rack: {Rack.Torches}");

                static class Rack
                {
                    public static int Torches { get; private set; } = 3;

                    public static void Lend() => Torches--;

                    public static void TakeBack() => Torches++;
                }

                class Torch : IDisposable
                {
                    private readonly string _holder;
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Rack.Lend();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Search(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{_holder} searches the {room}.");
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Rack.TakeBack();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                        _disposed = true;
                    }
                }

                class Expedition : IDisposable
                {
                    private readonly string _leader;
                    private readonly Torch _torch;
                    private bool _disposed;

                    public Expedition(string leader)
                    {
                        _leader = leader;
                        _torch = new Torch(leader);
                        Console.WriteLine($"{_leader}'s expedition sets out.");
                    }

                    public void Explore(string place)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        _torch.Search(place);
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Console.WriteLine($"{_leader}'s expedition comes home.");
                        _torch.Dispose();
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Cora lights a torch.
                Cora's expedition sets out.
                Cora searches the barrow.
                Cora's expedition comes home.
                Cora's torch goes out.
                On the rack: 3
                ```

                The expedition makes its torch in its constructor and keeps it in a private field, so it owns it, and nobody outside can even reach it to dispose it. So Expedition is disposable too, and its Dispose disposes the torch. The top-level code only has to dispose the expedition, with a using block, and the torch goes back with it.

                Expedition follows the same safety rules as Torch: its own flag, a guard clause in Dispose, and ThrowIf in Explore.

                **Try this:** take `_torch.Dispose();` out of Expedition's Dispose. The expedition comes home, but the torch never goes out, and the rack ends at 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // The rack starts with 3, and Torch is the safe torch from this lesson.
                Torch torch = new Torch("Ayla");
                torch.Dispose();
                torch.Dispose();
                torch.Dispose();
                Console.WriteLine(Rack.Torches);
                """,
                "What number is printed?",
                ["3", "5", "2", "Nothing: the second Dispose throws an exception"],
                0,
                "The first Dispose gives the torch back and sets the flag. The other two find the flag set and return at once, so the rack is simply full again."),
            new PredictQuestion(
                """
                // Torch is the safe torch from this lesson.
                Torch torch = new Torch("Bram");
                torch.Dispose();

                try
                {
                    torch.Search("well");
                    Console.WriteLine("Searched.");
                }
                catch (ObjectDisposedException ex)
                {
                    Console.WriteLine(ex.ObjectName);
                }
                """,
                "What is the last line printed?",
                ["Torch", "Searched.", "Bram searches the well.", "well"],
                0,
                "Search's first line, ThrowIf, throws because the flag is set, so neither the search's line nor Searched. is printed. The exception's ObjectName is the name of the class passed to it with this: Torch."),
            new PredictQuestion(
                """
                // The rack starts with 3. Camp isn't disposable.
                Camp camp = new Camp("Ayla");
                camp.Rest();
                Console.WriteLine(Rack.Torches);

                class Camp
                {
                    private readonly Torch _torch;

                    public Camp(string leader)
                    {
                        _torch = new Torch(leader);
                    }

                    public void Rest() => _torch.Search("campfire");
                }
                """,
                "What number is printed, and why?",
                ["2: the camp's private torch is never disposed, and nothing outside can reach it", "3: the torch goes back when Rest ends", "3: the garbage collector gives it back", "It doesn't build, because a field can't hold something disposable"],
                0,
                "Camp owns a disposable torch but isn't disposable itself, so there's no way to tell it to give the torch back. Camp should implement IDisposable and dispose _torch."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Only once",
                Prompt = """
                    Ayla puts her torch out by hand, and the using block disposes it again, so the torch goes out twice and the rack ends at 4. Add a private bool `_disposed` to Torch, and make Dispose give back only the first time. The program should print:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                MustContain = ["private bool _disposed;", "if (_disposed)", "_disposed = true;"],
                Hint = "Dispose starts with a guard clause that returns when _disposed is true, and ends by setting it to true.",
                Solution = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room) => Console.WriteLine($"{_holder} searches the {room}.");

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Refuse after",
                Prompt = """
                    Bram's torch is out, but it still searches the vault. Make Search refuse with an ObjectDisposedException once the torch is disposed. The catch block is already there:

                    ```text
                    Bram lights a torch.
                    Bram searches the hall.
                    Bram's torch goes out.
                    Refused: Torch
                    On the rack: 3
                    ```
                    """,
                StarterCode = """
                    Torch torch = new Torch("Bram");
                    torch.Search("hall");
                    torch.Dispose();

                    try
                    {
                        torch.Search("vault");
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ObjectName}");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Bram lights a torch.
                    Bram searches the hall.
                    Bram's torch goes out.
                    Refused: Torch
                    On the rack: 3
                    """,
                MustContain = ["ObjectDisposedException.ThrowIf(_disposed, this);"],
                Hint = "One line at the top of Search: .NET's ready-made check, given the flag and the object itself.",
                Solution = """
                    Torch torch = new Torch("Bram");
                    torch.Search("hall");
                    torch.Dispose();

                    try
                    {
                        torch.Search("vault");
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ObjectName}");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A key that's safe both ways",
                Prompt = """
                    Write a static class `KeyHook` with `Keys` starting at 1, and a safe disposable `Key`: its constructor takes the holder's name, borrows the key and prints `HOLDER takes the vault key.`; `Open(string door)` refuses once the key is disposed, and otherwise prints `HOLDER opens the DOOR.`; and Dispose gives the key back only once, printing `HOLDER hangs the key back.`

                    Dain opens the vault, then disposes the key twice. In a try block he tries to open the tower; catch the ObjectDisposedException with `Dain has already hung the key back.` Then print the hook:

                    ```text
                    Dain takes the vault key.
                    Dain opens the vault.
                    Dain hangs the key back.
                    Dain has already hung the key back.
                    Keys on the hook: 1
                    ```
                    """,
                ExpectedOutput = """
                    Dain takes the vault key.
                    Dain opens the vault.
                    Dain hangs the key back.
                    Dain has already hung the key back.
                    Keys on the hook: 1
                    """,
                MustContain = ["private bool _disposed;", "ObjectDisposedException.ThrowIf(_disposed, this);", "catch (ObjectDisposedException)"],
                MustNotContain = ["hook: 1"],
                Hint = "The same two guards as the safe torch: a guard clause at the top of Dispose, and ThrowIf at the top of Open.",
                Solution = """
                    Key key = new Key("Dain");
                    key.Open("vault");
                    key.Dispose();
                    key.Dispose();

                    try
                    {
                        key.Open("tower");
                    }
                    catch (ObjectDisposedException)
                    {
                        Console.WriteLine("Dain has already hung the key back.");
                    }

                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend() => Keys--;

                        public static void TakeBack() => Keys++;
                    }

                    class Key : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Key(string holder)
                        {
                            _holder = holder;
                            KeyHook.Lend();
                            Console.WriteLine($"{_holder} takes the vault key.");
                        }

                        public void Open(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} opens the {door}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            KeyHook.TakeBack();
                            Console.WriteLine($"{_holder} hangs the key back.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Lent, not owned",
                Prompt = """
                    A scout is lent a torch to lead the way, but the torch isn't hers. Write the `Rack` (3 torches) and the safe `Torch` from this lesson. Then write a class `Scout` with a primary constructor `(string name, Torch torch)` and a method `Lead(string place)` that prints `NAME leads the way into the PLACE.` and searches the place with the torch. Scout doesn't own the torch, so it isn't disposable and never disposes it.

                    In a using block, Ayla takes a torch, makes a scout called Wren with it, and Wren leads into the ravine and then the cave. Then print the rack:

                    ```text
                    Ayla lights a torch.
                    Wren leads the way into the ravine.
                    Ayla searches the ravine.
                    Wren leads the way into the cave.
                    Ayla searches the cave.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Wren leads the way into the ravine.
                    Ayla searches the ravine.
                    Wren leads the way into the cave.
                    Ayla searches the cave.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                MustContain = ["class Scout(string name, Torch torch)", "using (Torch torch = new Torch(\"Ayla\"))"],
                MustNotContain = ["class Scout(string name, Torch torch) : IDisposable", "rack: 3"],
                Hint = "The top-level code made the torch, so its using block disposes it. The scout only uses what it's lent.",
                Solution = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        Scout scout = new Scout("Wren", torch);
                        scout.Lead("ravine");
                        scout.Lead("cave");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    class Scout(string name, Torch torch)
                    {
                        public void Lead(string place)
                        {
                            Console.WriteLine($"{name} leads the way into the {place}.");
                            torch.Search(place);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A camp that owns its lantern",
                Prompt = """
                    Write a static class `Shed` with `Lanterns` starting at 2, and a safe disposable `Lantern` (`HOLDER lights a lantern.` and `HOLDER's lantern goes out.`). Then write a safe disposable `Camp`:

                    - its constructor takes the leader's name, makes a Lantern for them, keeps it in a private field, and prints `LEADER pitches camp.`;
                    - `Rest()` refuses once the camp is disposed, and otherwise prints `LEADER rests by the lantern.`;
                    - Dispose, only the first time, prints `LEADER strikes camp.` and disposes the lantern.

                    In a using block, Bram's camp rests. Then print the shed:

                    ```text
                    Bram lights a lantern.
                    Bram pitches camp.
                    Bram rests by the lantern.
                    Bram strikes camp.
                    Bram's lantern goes out.
                    Lanterns in the shed: 2
                    ```
                    """,
                ExpectedOutput = """
                    Bram lights a lantern.
                    Bram pitches camp.
                    Bram rests by the lantern.
                    Bram strikes camp.
                    Bram's lantern goes out.
                    Lanterns in the shed: 2
                    """,
                MustContain = ["class Camp : IDisposable", "_lantern.Dispose();", "using (Camp camp = new Camp(\"Bram\"))"],
                MustNotContain = ["shed: 2"],
                Hint = "The camp made the lantern, so it owns it: Camp is disposable, and its Dispose disposes the lantern after printing its own line.",
                Solution = """
                    using (Camp camp = new Camp("Bram"))
                    {
                        camp.Rest();
                    }

                    Console.WriteLine($"Lanterns in the shed: {Shed.Lanterns}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 2;

                        public static void Lend() => Lanterns--;

                        public static void TakeBack() => Lanterns++;
                    }

                    class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.Lend();
                            Console.WriteLine($"{_holder} lights a lantern.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Shed.TakeBack();
                            Console.WriteLine($"{_holder}'s lantern goes out.");
                            _disposed = true;
                        }
                    }

                    class Camp : IDisposable
                    {
                        private readonly string _leader;
                        private readonly Lantern _lantern;
                        private bool _disposed;

                        public Camp(string leader)
                        {
                            _leader = leader;
                            _lantern = new Lantern(leader);
                            Console.WriteLine($"{_leader} pitches camp.");
                        }

                        public void Rest()
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_leader} rests by the lantern.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Console.WriteLine($"{_leader} strikes camp.");
                            _lantern.Dispose();
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the safe torch",
                Prompt = """
                    Without looking back, write the `Rack` (3 torches) and the safe disposable `Torch`, whose Search refuses after disposing and whose Dispose gives back only once.

                    Cora searches the tomb and disposes her torch twice. In a try block she tries to search the shrine; catch the ObjectDisposedException as `ex` and print `Refused: this Torch is out.`, taking the class's name from its ObjectName Then print the rack:

                    ```text
                    Cora lights a torch.
                    Cora searches the tomb.
                    Cora's torch goes out.
                    Refused: this Torch is out.
                    On the rack: 3
                    ```
                    """,
                ExpectedOutput = """
                    Cora lights a torch.
                    Cora searches the tomb.
                    Cora's torch goes out.
                    Refused: this Torch is out.
                    On the rack: 3
                    """,
                MustContain = ["private bool _disposed;", "ObjectDisposedException.ThrowIf(_disposed, this);", "catch (ObjectDisposedException ex)", "ex.ObjectName"],
                MustNotContain = ["rack: 3", "this Torch is"],
                Hint = "A flag, a guard clause at the top of Dispose that returns, and ThrowIf at the top of Search. The flag is set at the end of Dispose.",
                Solution = """
                    Torch torch = new Torch("Cora");
                    torch.Search("tomb");
                    torch.Dispose();
                    torch.Dispose();

                    try
                    {
                        torch.Search("shrine");
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"Refused: this {ex.ObjectName} is out.");
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prove it with tests",
                Prompt = """
                    Write the `Rack` (3 torches) and the safe `Torch`, then a test class `TorchTests` with two facts:

                    - `Disposing_twice_gives_back_one_torch`: make a torch, dispose it twice, and check the rack holds 3.
                    - `A_torch_that_is_out_refuses_to_search`: make a torch, dispose it, and check that searching the hall throws an ObjectDisposedException.

                    The report should say:

                    ```text
                    Passed: TorchTests.Disposing_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_search
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.Disposing_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_search
                    """,
                MustContain = ["using Xunit;", "Assert.Equal(3, Rack.Torches);", "Assert.Throws<ObjectDisposedException>"],
                Hint = "Each test disposes the torch it makes, so the rack is full again before the next test starts. Assert.Throws takes a lambda that does the search (lesson 4.4.7).",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void Disposing_twice_gives_back_one_torch()
                        {
                            Torch torch = new Torch("Ayla");

                            torch.Dispose();
                            torch.Dispose();

                            Assert.Equal(3, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_search()
                        {
                            Torch torch = new Torch("Bram");
                            torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => torch.Search("hall"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The climbing pack",
                Prompt = """
                    Write a static class `Quartermaster` with `Torches` starting at 2 and `Ropes` starting at 1, and safe disposable classes `Torch` (`HOLDER lights a torch.` and `HOLDER's torch goes out.`) and `Rope` (`HOLDER coils a rope over one shoulder.` and `HOLDER hands back the rope.`).

                    Then write a safe disposable `Pack` that owns both:

                    - its constructor takes the holder's name and makes a Torch and then a Rope for them;
                    - `Use(string place)` refuses once the pack is disposed, and otherwise prints `HOLDER climbs into the PLACE.`;
                    - Dispose, only the first time, prints `HOLDER packs up.`, then disposes the rope and then the torch: the reverse of making them.

                    In a using block, Dain's pack climbs into the chasm, then he disposes it by hand, then in a try block he tries to climb into the ravine. Catch the ObjectDisposedException as `ex` and print `Refused: the Pack is packed away.`, taking the class's name from its ObjectName After the block, print the counts:

                    ```text
                    Dain lights a torch.
                    Dain coils a rope over one shoulder.
                    Dain climbs into the chasm.
                    Dain packs up.
                    Dain hands back the rope.
                    Dain's torch goes out.
                    Refused: the Pack is packed away.
                    Torches: 2, ropes: 1
                    ```
                    """,
                ExpectedOutput = """
                    Dain lights a torch.
                    Dain coils a rope over one shoulder.
                    Dain climbs into the chasm.
                    Dain packs up.
                    Dain hands back the rope.
                    Dain's torch goes out.
                    Refused: the Pack is packed away.
                    Torches: 2, ropes: 1
                    """,
                MustContain = ["class Pack : IDisposable", "_rope.Dispose();", "_torch.Dispose();", "ex.ObjectName"],
                MustNotContain = ["ropes: 1", "the Pack is"],
                Hint = "The using block disposes the pack a second time at its closing brace. Pack's guard clause makes that call do nothing, so nothing is given back twice.",
                Solution = """
                    using (Pack pack = new Pack("Dain"))
                    {
                        pack.Use("chasm");
                        pack.Dispose();

                        try
                        {
                            pack.Use("ravine");
                        }
                        catch (ObjectDisposedException ex)
                        {
                            Console.WriteLine($"Refused: the {ex.ObjectName} is packed away.");
                        }
                    }

                    Console.WriteLine($"Torches: {Quartermaster.Torches}, ropes: {Quartermaster.Ropes}");

                    static class Quartermaster
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int Ropes { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendRope() => Ropes--;

                        public static void TakeBackRope() => Ropes++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendTorch();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Quartermaster.TakeBackTorch();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    class Rope : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Rope(string holder)
                        {
                            _holder = holder;
                            Quartermaster.LendRope();
                            Console.WriteLine($"{_holder} coils a rope over one shoulder.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Quartermaster.TakeBackRope();
                            Console.WriteLine($"{_holder} hands back the rope.");
                            _disposed = true;
                        }
                    }

                    class Pack : IDisposable
                    {
                        private readonly string _holder;
                        private readonly Torch _torch;
                        private readonly Rope _rope;
                        private bool _disposed;

                        public Pack(string holder)
                        {
                            _holder = holder;
                            _torch = new Torch(holder);
                            _rope = new Rope(holder);
                        }

                        public void Use(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} climbs into the {place}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Console.WriteLine($"{_holder} packs up.");
                            _rope.Dispose();
                            _torch.Dispose();
                            _disposed = true;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.4.d1",
                Prompt = """
                    This should print the lines below, but the run stops at the end of the using block with an unhandled ObjectDisposedException, thrown from Torch's Dispose. Someone made Dispose refuse a second call, as Search does. Fix Dispose so it's safe to call twice:

                    ```text
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    ```
                    """,
                BrokenCode = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla searches the cellar.
                    Ayla's torch goes out.
                    On the rack: 3
                    """,
                Hint = "Search should refuse after disposing, but Dispose never throws: a second call should quietly do nothing.",
                Solution = """
                    using (Torch torch = new Torch("Ayla"))
                    {
                        torch.Search("cellar");
                        torch.Dispose();
                    }

                    Console.WriteLine($"On the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 3;

                        public static void Lend() => Torches--;

                        public static void TakeBack() => Torches++;
                    }

                    class Torch : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            _holder = holder;
                            Rack.Lend();
                            Console.WriteLine($"{_holder} lights a torch.");
                        }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{_holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What should a second call to Dispose do?",
                null,
                ["Nothing at all", "Throw an ObjectDisposedException", "Give the resource back again", "Make the object usable again"],
                0,
                "Dispose should be idempotent: callable any number of times, with every call after the first doing nothing. It never throws."),
            new QuizQuestion(
                "What should a member such as Search do once its object is disposed?",
                null,
                ["Throw an ObjectDisposedException", "Quietly do nothing", "Borrow a new resource and carry on", "Print a warning and carry on"],
                0,
                "Using a disposed object is a bug. ObjectDisposedException.ThrowIf fails fast, at the line that made the mistake, with the exception .NET's own classes use."),
            new QuizQuestion(
                "Why must Dispose never throw?",
                null,
                ["It often runs in a finally block, where a new exception would replace the one already on its way", "Because the garbage collector calls it", "Because void methods can't throw", "Because exceptions can't be caught in Dispose"],
                0,
                "A using statement calls Dispose in a finally block, often while an exception is leaving. Throwing there would lose the first exception, which is usually the one that explains the problem."),
            new QuizQuestion(
                "A class makes a disposable torch in its constructor and keeps it in a private field. What should it do?",
                null,
                ["Implement IDisposable, and dispose the torch in its own Dispose", "Nothing: the torch disposes itself", "Dispose the torch at the end of the constructor", "Make the field public so its users can dispose it"],
                0,
                "It owns the torch, and nothing outside can reach it, so the class must be disposable itself and pass the job on."),
            new QuizQuestion(
                "What does idempotent mean?",
                null,
                ["Safe to do more than once, because doing it again changes nothing", "Done exactly once, and never again", "Done by the garbage collector", "Done in reverse order"],
                0,
                "Asking twice gets the same result as asking once. A Dispose with a guard clause on its flag is idempotent."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.4.c1", "How do you make Dispose safe to call twice?", "Keep a private bool _disposed. Dispose returns at once if it's true, and sets it once everything is given back."),
            new RecapCard("4.6.4.c2", "How does a member refuse to work after Dispose?", "Its first line is ObjectDisposedException.ThrowIf(_disposed, this);, which throws an ObjectDisposedException once the flag is set."),
            new RecapCard("4.6.4.c3", "What must Dispose never do?", "Throw. It often runs in a finally block, where a new exception would replace the one already on its way."),
            new RecapCard("4.6.4.c4", "What should a class that owns a disposable field do?", "Implement IDisposable itself, and dispose the field in its own Dispose."),
        ],
    };

    private static LessonContent TheDisposePattern() => new()
    {
        LessonId = "4.6.5",
        Concept = """
            Every disposable class so far stood alone. But classes are often derived from others (unit 2.8), and each level can hold something of its own to give back. A pitch torch is a torch that also borrows a pot of pitch to burn brighter. When it's disposed, both must go back: the pitch by the PitchTorch part, and the torch by the Torch part.

            A plain `public void Dispose()` in Torch can't be added to safely. If PitchTorch writes its own Dispose, it hides Torch's (lesson 2.8.5), and code that holds the pitch torch as a Torch, or as an IDisposable, runs Torch's version and never returns the pitch.

            The **dispose pattern** is the usual shape for classes that hold resources: Dispose calls a protected virtual Dispose(bool), so derived classes can tidy up too.

            **Why you'd want it.** Emberfall's classes often come in families, and a new kind of torch shouldn't mean rewriting the old one. With the pattern, each class gives back only what it borrowed itself, and the chain of calls makes sure every level gets its turn.

            Think of closing a shop at night. The assistant tidies their own counter first, then tells the owner, who locks the doors. Each tidies what's theirs, and the one who opened the shop has the last word.

            **The smallest program:**

            ```
            using (PitchTorch torch = new PitchTorch("Ayla"))
            {
                torch.Search("crypt");
            }

            Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

            static class Store
            {
                public static int Torches { get; private set; } = 2;
                public static int PitchPots { get; private set; } = 1;

                public static void LendTorch() => Torches--;

                public static void TakeBackTorch() => Torches++;

                public static void LendPitch() => PitchPots--;

                public static void TakeBackPitch() => PitchPots++;
            }

            class Torch : IDisposable
            {
                private bool _disposed;

                public Torch(string holder)
                {
                    Holder = holder;
                    Store.LendTorch();
                    Console.WriteLine($"{Holder} lights a torch.");
                }

                public string Holder { get; }

                public void Search(string room)
                {
                    ObjectDisposedException.ThrowIf(_disposed, this);
                    Console.WriteLine($"{Holder} searches the {room}.");
                }

                public void Dispose()
                {
                    Dispose(true);
                }

                protected virtual void Dispose(bool disposing)
                {
                    if (_disposed)
                    {
                        return;
                    }

                    if (disposing)
                    {
                        Console.WriteLine($"{Holder}'s torch goes out.");
                    }

                    Store.TakeBackTorch();
                    _disposed = true;
                }
            }

            class PitchTorch : Torch
            {
                private bool _disposed;

                public PitchTorch(string holder) : base(holder)
                {
                    Store.LendPitch();
                    Console.WriteLine($"{Holder} dips it in pitch.");
                }

                protected override void Dispose(bool disposing)
                {
                    if (!_disposed)
                    {
                        if (disposing)
                        {
                            Console.WriteLine($"{Holder} seals the pitch pot.");
                        }

                        Store.TakeBackPitch();
                        _disposed = true;
                    }

                    base.Dispose(disposing);
                }
            }
            ```

            ```text
            Ayla lights a torch.
            Ayla dips it in pitch.
            Ayla searches the crypt.
            Ayla seals the pitch pot.
            Ayla's torch goes out.
            Torches: 2, pitch pots: 1
            ```

            **Piece by piece:**

            - `public void Dispose()` is the only way in, and it isn't virtual. It just calls `Dispose(true)`.
            - `protected virtual void Dispose(bool disposing)` does the work. Protected (lesson 2.8.3), so only Torch and its derived classes can call it, and virtual (lesson 2.8.5), so they can add to it. It keeps lesson 4.6.4's safety: a private flag, and a guard clause.
            - The bool says who's calling. Dispose() passes true. There's one other possible caller, which passes false, and lesson 4.6.6 meets it; until then, disposing is always true. Work that uses other objects, such as disposing what the class owns, or printing, goes inside `if (disposing)`. Giving back the borrowed thing itself goes after it.
            - PitchTorch overrides Dispose(bool). Behind its own flag, it gives back its own pitch, then calls `base.Dispose(disposing)` so the Torch part gives back the torch.
            - PitchTorch has no `: IDisposable` and no Dispose() of its own: it inherits both from Torch.

            **The order.** A pitch torch is built base first: Torch's constructor runs before PitchTorch's (lesson 2.8.4). It's taken apart in reverse: PitchTorch's part first, then Torch's, the same order as using declarations.

            **Sealed classes skip it.** A sealed class (lesson 2.8.8) can't have derived classes, so the plain public Dispose of lesson 4.6.4 is all it needs. Microsoft's advice is to give the pattern to every disposable class that isn't sealed, because anyone could derive from it.

            **The rules:**

            1. Seal a disposable class unless it's meant to be a base class.
            2. In a base class, `public void Dispose()` calls `Dispose(true)`, and `protected virtual void Dispose(bool disposing)` does the work behind a private flag.
            3. Inside Dispose(bool): return if already disposed; inside `if (disposing)`, dispose what the class owns; after it, give back what it borrowed; set the flag last.
            4. In a derived class, override Dispose(bool), tidy your own part behind your own flag, then call `base.Dispose(disposing)`.
            5. Never make Dispose() virtual, and never write a second Dispose() in a derived class.

            **Common mistakes:**

            - Forgetting `base.Dispose(disposing)`. The base part's resource is never given back.
            - Calling base first. Undo in reverse: your part, then the base's, which your part may still need while it tidies.
            - `public override void Dispose()` in the derived class: **CS0506**, 'PitchTorch.Dispose()': cannot override inherited member 'Torch.Dispose()' because it is not marked virtual, abstract, or override.
            - `public void Dispose()` in the derived class: warning **CS0108**, because it hides Torch's Dispose, and disposing through a Torch or an IDisposable skips it.
            - Making Dispose(bool) public. Only Dispose() should be.

            Microsoft's version of Dispose() has one more line after `Dispose(true);`. It belongs with the other caller of Dispose(bool), so lesson 4.6.6 adds it.
            """,
        UnderTheHood = """
            **One way in.** Dispose() isn't virtual, so every disposal, whatever the variable's declared type, runs the same path: Dispose(), then the most derived override of Dispose(bool) (lesson 2.9.1), which calls each base's in turn, down to Torch's. A derived class can't skip the base's tidying by accident, because it never replaces the entrance, only its own step.

            **Each level's own flag.** Torch's `_disposed` is private, so PitchTorch can't see it, and keeps its own. Each level guards its own part, so a second Dispose gives back nothing at any level. The two fields share a name but are separate, like two people both called Ayla.

            **Why bool?** It's the oldest part of the pattern, and it only matters once a class has the other caller of lesson 4.6.6. Until then, every call passes true. Writing it the same way everywhere means a class can gain that caller later without changing its shape.

            **In .NET.** Stream, the base of .NET's streams (unit 4.7), has a protected virtual Dispose(bool), and FileStream and the other streams override it. When you write your own stream one day, you'll fill in exactly this shape.
            """,
        Examples =
        [
            new WorkedExample(
                "A torch and a pitch torch",
                """
                using (PitchTorch torch = new PitchTorch("Ayla"))
                {
                    torch.Search("crypt");
                }

                Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                static class Store
                {
                    public static int Torches { get; private set; } = 2;
                    public static int PitchPots { get; private set; } = 1;

                    public static void LendTorch() => Torches--;

                    public static void TakeBackTorch() => Torches++;

                    public static void LendPitch() => PitchPots--;

                    public static void TakeBackPitch() => PitchPots++;
                }

                class Torch : IDisposable
                {
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        Holder = holder;
                        Store.LendTorch();
                        Console.WriteLine($"{Holder} lights a torch.");
                    }

                    public string Holder { get; }

                    public void Search(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{Holder} searches the {room}.");
                    }

                    public void Dispose()
                    {
                        Dispose(true);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            Console.WriteLine($"{Holder}'s torch goes out.");
                        }

                        Store.TakeBackTorch();
                        _disposed = true;
                    }
                }

                class PitchTorch : Torch
                {
                    private bool _disposed;

                    public PitchTorch(string holder) : base(holder)
                    {
                        Store.LendPitch();
                        Console.WriteLine($"{Holder} dips it in pitch.");
                    }

                    protected override void Dispose(bool disposing)
                    {
                        if (!_disposed)
                        {
                            if (disposing)
                            {
                                Console.WriteLine($"{Holder} seals the pitch pot.");
                            }

                            Store.TakeBackPitch();
                            _disposed = true;
                        }

                        base.Dispose(disposing);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a torch.
                Ayla dips it in pitch.
                Ayla searches the crypt.
                Ayla seals the pitch pot.
                Ayla's torch goes out.
                Torches: 2, pitch pots: 1
                ```

                The program from the Concept. At the end of the using block, C# calls Dispose(), which Torch wrote. It calls Dispose(true), and because the object is a PitchTorch, PitchTorch's override runs: it seals the pitch pot and gives it back, then calls `base.Dispose(disposing)`, and Torch's version puts the torch out.

                Holder is a public property with only a getter, so PitchTorch can use the holder's name in its own messages.

                **Try this:** delete `base.Dispose(disposing);`. The torch never goes out, and the store ends with `Torches: 1`.
                """),
            new WorkedExample(
                "Disposed through the base",
                """
                List<Torch> torches = [new Torch("Bram"), new PitchTorch("Cora")];
                try
                {
                    Console.WriteLine("The pair explore the mine.");
                }
                finally
                {
                    foreach (Torch torch in torches)
                    {
                        torch.Dispose();
                    }
                }

                Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                static class Store
                {
                    public static int Torches { get; private set; } = 2;
                    public static int PitchPots { get; private set; } = 1;

                    public static void LendTorch() => Torches--;

                    public static void TakeBackTorch() => Torches++;

                    public static void LendPitch() => PitchPots--;

                    public static void TakeBackPitch() => PitchPots++;
                }

                class Torch : IDisposable
                {
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        Holder = holder;
                        Store.LendTorch();
                        Console.WriteLine($"{Holder} lights a torch.");
                    }

                    public string Holder { get; }

                    public void Dispose()
                    {
                        Dispose(true);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            Console.WriteLine($"{Holder}'s torch goes out.");
                        }

                        Store.TakeBackTorch();
                        _disposed = true;
                    }
                }

                class PitchTorch : Torch
                {
                    private bool _disposed;

                    public PitchTorch(string holder) : base(holder)
                    {
                        Store.LendPitch();
                        Console.WriteLine($"{Holder} dips it in pitch.");
                    }

                    protected override void Dispose(bool disposing)
                    {
                        if (!_disposed)
                        {
                            if (disposing)
                            {
                                Console.WriteLine($"{Holder} seals the pitch pot.");
                            }

                            Store.TakeBackPitch();
                            _disposed = true;
                        }

                        base.Dispose(disposing);
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram lights a torch.
                Cora lights a torch.
                Cora dips it in pitch.
                The pair explore the mine.
                Bram's torch goes out.
                Cora seals the pitch pot.
                Cora's torch goes out.
                Torches: 2, pitch pots: 1
                ```

                The list holds Torch, so the foreach sees two Torches and calls the same Dispose() on each. For Bram's, Dispose(true) runs Torch's version. For Cora's, it runs PitchTorch's override, because Dispose(bool) is virtual, and the pitch goes back too. The loop never needs to know which kind of torch it's holding.

                **Try this:** change PitchTorch so it writes `public new void Dispose()` that seals the pot and calls `base.Dispose()`, and delete its override. Cora's pitch is never returned: the loop calls Torch's Dispose, and the new one is hidden behind it.
                """),
            new WorkedExample(
                "Owned objects go inside if (disposing)",
                """
                using (ClimbingPack pack = new ClimbingPack("Dain"))
                {
                    pack.Climb("chasm");
                }

                Console.WriteLine($"Torches: {Quartermaster.Torches}, ropes: {Quartermaster.Ropes}");

                static class Quartermaster
                {
                    public static int Torches { get; private set; } = 2;
                    public static int Ropes { get; private set; } = 1;

                    public static void LendTorch() => Torches--;

                    public static void TakeBackTorch() => Torches++;

                    public static void LendRope() => Ropes--;

                    public static void TakeBackRope() => Ropes++;
                }

                sealed class Torch : IDisposable
                {
                    private readonly string _holder;
                    private bool _disposed;

                    public Torch(string holder)
                    {
                        _holder = holder;
                        Quartermaster.LendTorch();
                        Console.WriteLine($"{_holder} lights a torch.");
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Quartermaster.TakeBackTorch();
                        Console.WriteLine($"{_holder}'s torch goes out.");
                        _disposed = true;
                    }
                }

                sealed class Rope : IDisposable
                {
                    private readonly string _holder;
                    private bool _disposed;

                    public Rope(string holder)
                    {
                        _holder = holder;
                        Quartermaster.LendRope();
                        Console.WriteLine($"{_holder} coils a rope over one shoulder.");
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Quartermaster.TakeBackRope();
                        Console.WriteLine($"{_holder} hands back the rope.");
                        _disposed = true;
                    }
                }

                class Pack : IDisposable
                {
                    private readonly Torch _torch;
                    private bool _disposed;

                    public Pack(string holder)
                    {
                        Holder = holder;
                        _torch = new Torch(holder);
                    }

                    public string Holder { get; }

                    public void Dispose()
                    {
                        Dispose(true);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            _torch.Dispose();
                        }

                        _disposed = true;
                    }
                }

                class ClimbingPack : Pack
                {
                    private readonly Rope _rope;
                    private bool _disposed;

                    public ClimbingPack(string holder) : base(holder)
                    {
                        _rope = new Rope(holder);
                    }

                    public void Climb(string place)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{Holder} climbs into the {place}.");
                    }

                    protected override void Dispose(bool disposing)
                    {
                        if (!_disposed)
                        {
                            if (disposing)
                            {
                                _rope.Dispose();
                            }

                            _disposed = true;
                        }

                        base.Dispose(disposing);
                    }
                }
                """,
                """
                This prints:

                ```text
                Dain lights a torch.
                Dain coils a rope over one shoulder.
                Dain climbs into the chasm.
                Dain hands back the rope.
                Dain's torch goes out.
                Torches: 2, ropes: 1
                ```

                Two kinds of class work together here. Torch and Rope are sealed, so each has lesson 4.6.4's plain, safe Dispose. Pack is meant to be a base class, so it has the pattern, and ClimbingPack adds to it.

                Neither pack borrows anything itself: each owns a disposable object, and disposes it inside `if (disposing)`. There's nothing to give back after the if, so nothing goes there. The rope, made last, goes back first.

                **Try this:** add a second derived class, `LanternPack : Pack`, that owns nothing extra and has no override at all. It still disposes its torch, through Pack's Dispose(bool).
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // PitchTorch is the class from the first example.
                using (PitchTorch torch = new PitchTorch("Cora"))
                {
                }
                """,
                "Which of these lines is printed first, as the torch is disposed?",
                ["Cora seals the pitch pot.", "Cora's torch goes out.", "Cora dips it in pitch.", "Neither: an empty using block disposes nothing"],
                0,
                "PitchTorch's override runs first, because the object is a PitchTorch. It tidies its own part, and only then calls base.Dispose(disposing), which puts the torch out."),
            new PredictQuestion(
                """
                // The store starts with 2 torches and 1 pitch pot.
                class PitchTorch : Torch
                {
                    private bool _disposed;

                    public PitchTorch(string holder) : base(holder)
                    {
                        Store.LendPitch();
                    }

                    protected override void Dispose(bool disposing)
                    {
                        if (!_disposed)
                        {
                            Store.TakeBackPitch();
                            _disposed = true;
                        }
                    }
                }

                // Elsewhere:
                using (PitchTorch torch = new PitchTorch("Ayla"))
                {
                }

                Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");
                """,
                "What does the last line print?",
                ["Torches: 1, pitch pots: 1", "Torches: 2, pitch pots: 1", "Torches: 2, pitch pots: 0", "Torches: 1, pitch pots: 0"],
                0,
                "The override gives back the pitch, but never calls base.Dispose(disposing), so Torch's part never runs and the torch stays out."),
            new PredictQuestion(
                """
                class Torch : IDisposable
                {
                    public void Dispose()
                    {
                        Dispose(true);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        // gives back the torch
                    }
                }
                """,
                "A class derived from Torch borrows something of its own. What should it write to give it back?",
                ["protected override void Dispose(bool disposing), calling base.Dispose(disposing) at the end", "public override void Dispose()", "public new void Dispose()", "A second : IDisposable and its own Dispose()"],
                0,
                "Dispose() is the one entrance and isn't virtual. A derived class plugs into the protected virtual Dispose(bool), and passes on to the base afterwards."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Ready to be a base class",
                Prompt = """
                    Lantern isn't sealed, so other classes may derive from it. Give it the dispose pattern: keep `public void Dispose()`, but make it call `Dispose(true)`, and move the work into `protected virtual void Dispose(bool disposing)`, with the line it prints inside `if (disposing)`. The output stays the same:

                    ```text
                    Bram lights a lantern.
                    The lantern lights the stable.
                    Bram's lantern goes out.
                    Lanterns in the shed: 2
                    ```
                    """,
                StarterCode = """
                    using (Lantern lantern = new Lantern("Bram"))
                    {
                        lantern.Shine("stable");
                    }

                    Console.WriteLine($"Lanterns in the shed: {Shed.Lanterns}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 2;

                        public static void Lend() => Lanterns--;

                        public static void TakeBack() => Lanterns++;
                    }

                    class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.Lend();
                            Console.WriteLine($"{_holder} lights a lantern.");
                        }

                        public void Shine(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"The lantern lights the {place}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Shed.TakeBack();
                            Console.WriteLine($"{_holder}'s lantern goes out.");
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Bram lights a lantern.
                    The lantern lights the stable.
                    Bram's lantern goes out.
                    Lanterns in the shed: 2
                    """,
                MustContain = ["Dispose(true);", "protected virtual void Dispose(bool disposing)", "if (disposing)"],
                Hint = "Dispose() shrinks to one line. Dispose(bool) keeps the guard clause and the flag, prints inside if (disposing), and gives the lantern back after it.",
                Solution = """
                    using (Lantern lantern = new Lantern("Bram"))
                    {
                        lantern.Shine("stable");
                    }

                    Console.WriteLine($"Lanterns in the shed: {Shed.Lanterns}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 2;

                        public static void Lend() => Lanterns--;

                        public static void TakeBack() => Lanterns++;
                    }

                    class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.Lend();
                            Console.WriteLine($"{_holder} lights a lantern.");
                        }

                        public void Shine(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"The lantern lights the {place}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{_holder}'s lantern goes out.");
                            }

                            Shed.TakeBack();
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The oil goes back too",
                Prompt = """
                    An oil torch borrows a flask of oil as well as a torch, but it has no Dispose(bool) of its own, so the flask never goes back. Add the override to OilTorch, with its own flag: inside `if (disposing)` it prints `HOLDER pours the oil back.`, after that it gives back the flask, and last it calls the base:

                    ```text
                    Cora lights a torch.
                    Cora soaks it in oil.
                    Cora searches the mine.
                    Cora pours the oil back.
                    Cora's torch goes out.
                    Torches: 2, flasks: 1
                    ```
                    """,
                StarterCode = """
                    using (OilTorch torch = new OilTorch("Cora"))
                    {
                        torch.Search("mine");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, flasks: {Store.Flasks}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int Flasks { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendFlask() => Flasks--;

                        public static void TakeBackFlask() => Flasks++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class OilTorch : Torch
                    {
                        public OilTorch(string holder) : base(holder)
                        {
                            Store.LendFlask();
                            Console.WriteLine($"{Holder} soaks it in oil.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Cora lights a torch.
                    Cora soaks it in oil.
                    Cora searches the mine.
                    Cora pours the oil back.
                    Cora's torch goes out.
                    Torches: 2, flasks: 1
                    """,
                MustContain = ["protected override void Dispose(bool disposing)", "base.Dispose(disposing);"],
                Hint = "Copy the shape of PitchTorch's override from the first example: if (!_disposed) around your own part, then base.Dispose(disposing) after it.",
                Solution = """
                    using (OilTorch torch = new OilTorch("Cora"))
                    {
                        torch.Search("mine");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, flasks: {Store.Flasks}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int Flasks { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendFlask() => Flasks--;

                        public static void TakeBackFlask() => Flasks++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class OilTorch : Torch
                    {
                        private bool _disposed;

                        public OilTorch(string holder) : base(holder)
                        {
                            Store.LendFlask();
                            Console.WriteLine($"{Holder} soaks it in oil.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} pours the oil back.");
                                }

                                Store.TakeBackFlask();
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A boat from the harbour",
                Prompt = """
                    Write a static class `Harbour` with `Boats` starting at 2, and `Lend()` and `TakeBack()`. Write a class `Boat`, ready to be a base class, with the dispose pattern:

                    - its constructor takes the holder's name, keeps it in a public `Holder` property, borrows a boat and prints `HOLDER rows out in a boat.`;
                    - `Row(string place)` refuses once disposed, and otherwise prints `HOLDER rows to the PLACE.`;
                    - `Dispose()` calls `Dispose(true)`, and `Dispose(bool disposing)` prints `HOLDER ties the boat up.` inside `if (disposing)`, then gives the boat back.

                    In a using block, Wren rows to the island. Then print the harbour:

                    ```text
                    Wren rows out in a boat.
                    Wren rows to the island.
                    Wren ties the boat up.
                    Boats in the harbour: 2
                    ```
                    """,
                ExpectedOutput = """
                    Wren rows out in a boat.
                    Wren rows to the island.
                    Wren ties the boat up.
                    Boats in the harbour: 2
                    """,
                MustContain = ["class Boat : IDisposable", "Dispose(true);", "protected virtual void Dispose(bool disposing)", "if (disposing)"],
                MustNotContain = ["harbour: 2"],
                Hint = "It's the first example's Torch with new names: a private flag, a guard clause in Dispose(bool), the print inside if (disposing), and Harbour.TakeBack() after it.",
                Solution = """
                    using (Boat boat = new Boat("Wren"))
                    {
                        boat.Row("island");
                    }

                    Console.WriteLine($"Boats in the harbour: {Harbour.Boats}");

                    static class Harbour
                    {
                        public static int Boats { get; private set; } = 2;

                        public static void Lend() => Boats--;

                        public static void TakeBack() => Boats++;
                    }

                    class Boat : IDisposable
                    {
                        private bool _disposed;

                        public Boat(string holder)
                        {
                            Holder = holder;
                            Harbour.Lend();
                            Console.WriteLine($"{Holder} rows out in a boat.");
                        }

                        public string Holder { get; }

                        public void Row(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} rows to the {place}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder} ties the boat up.");
                            }

                            Harbour.TakeBack();
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A sealed key needs no pattern",
                Prompt = """
                    A key will never have derived classes, so seal it and keep its Dispose plain. Write a static class `KeyHook` with `Keys` starting at 1, and `sealed class Key : IDisposable` with no Dispose(bool) and nothing virtual: its constructor takes the holder's name, borrows the key and prints `HOLDER takes the crypt key.`; `Open(string door)` refuses once disposed, and otherwise prints `HOLDER opens the DOOR.`; and Dispose gives the key back once, printing `HOLDER hangs the key back.`

                    In a using block, Ayla opens the crypt. Then print the hook:

                    ```text
                    Ayla takes the crypt key.
                    Ayla opens the crypt.
                    Ayla hangs the key back.
                    Keys on the hook: 1
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes the crypt key.
                    Ayla opens the crypt.
                    Ayla hangs the key back.
                    Keys on the hook: 1
                    """,
                MustContain = ["sealed class Key : IDisposable", "if (_disposed)"],
                MustNotContain = ["virtual", "Dispose(bool", "hook: 1"],
                Hint = "This is lesson 4.6.4's safe class, with sealed in front. A class nobody can derive from has nobody to share Dispose with.",
                Solution = """
                    using (Key key = new Key("Ayla"))
                    {
                        key.Open("crypt");
                    }

                    Console.WriteLine($"Keys on the hook: {KeyHook.Keys}");

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend() => Keys--;

                        public static void TakeBack() => Keys++;
                    }

                    sealed class Key : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Key(string holder)
                        {
                            _holder = holder;
                            KeyHook.Lend();
                            Console.WriteLine($"{_holder} takes the crypt key.");
                        }

                        public void Open(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} opens the {door}.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            KeyHook.TakeBack();
                            Console.WriteLine($"{_holder} hangs the key back.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A fishing boat",
                Prompt = """
                    Write `Harbour` with `Boats` starting at 2 and `Nets` starting at 1, with `LendBoat()`, `TakeBackBoat()`, `LendNet()` and `TakeBackNet()`. Write the `Boat` base class from the last exercise but one, with the dispose pattern, then a derived class `FishingBoat : Boat`:

                    - its constructor borrows a net and prints `HOLDER takes a net aboard.`;
                    - `Fish()` refuses once disposed, and otherwise prints `HOLDER casts the net.`;
                    - it overrides Dispose(bool), with its own flag: inside `if (disposing)` it prints `HOLDER hangs the net to dry.`, after that it gives the net back, and last it calls the base.

                    In a using block, Wren's fishing boat rows to the bay and fishes. Then print the harbour:

                    ```text
                    Wren rows out in a boat.
                    Wren takes a net aboard.
                    Wren rows to the bay.
                    Wren casts the net.
                    Wren hangs the net to dry.
                    Wren ties the boat up.
                    Boats: 2, nets: 1
                    ```
                    """,
                ExpectedOutput = """
                    Wren rows out in a boat.
                    Wren takes a net aboard.
                    Wren rows to the bay.
                    Wren casts the net.
                    Wren hangs the net to dry.
                    Wren ties the boat up.
                    Boats: 2, nets: 1
                    """,
                MustContain = ["class FishingBoat : Boat", "protected virtual void Dispose(bool disposing)", "protected override void Dispose(bool disposing)", "base.Dispose(disposing);"],
                MustNotContain = ["nets: 1"],
                Hint = "FishingBoat's constructor passes the holder on with : base(holder). Its override tidies the net first, then lets Boat tie the boat up.",
                Solution = """
                    using (FishingBoat boat = new FishingBoat("Wren"))
                    {
                        boat.Row("bay");
                        boat.Fish();
                    }

                    Console.WriteLine($"Boats: {Harbour.Boats}, nets: {Harbour.Nets}");

                    static class Harbour
                    {
                        public static int Boats { get; private set; } = 2;
                        public static int Nets { get; private set; } = 1;

                        public static void LendBoat() => Boats--;

                        public static void TakeBackBoat() => Boats++;

                        public static void LendNet() => Nets--;

                        public static void TakeBackNet() => Nets++;
                    }

                    class Boat : IDisposable
                    {
                        private bool _disposed;

                        public Boat(string holder)
                        {
                            Holder = holder;
                            Harbour.LendBoat();
                            Console.WriteLine($"{Holder} rows out in a boat.");
                        }

                        public string Holder { get; }

                        public void Row(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} rows to the {place}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder} ties the boat up.");
                            }

                            Harbour.TakeBackBoat();
                            _disposed = true;
                        }
                    }

                    class FishingBoat : Boat
                    {
                        private bool _disposed;

                        public FishingBoat(string holder) : base(holder)
                        {
                            Harbour.LendNet();
                            Console.WriteLine($"{Holder} takes a net aboard.");
                        }

                        public void Fish()
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} casts the net.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} hangs the net to dry.");
                                }

                                Harbour.TakeBackNet();
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Your part first",
                Prompt = """
                    PitchTorch calls the base before tidying its own part, so the torch goes out while the pitch pot is still open. Undo in reverse: change the override so its own part comes first and the base comes last:

                    ```text
                    Ayla lights a torch.
                    Ayla dips it in pitch.
                    Ayla searches the crypt.
                    Ayla seals the pitch pot.
                    Ayla's torch goes out.
                    Torches: 2, pitch pots: 1
                    ```
                    """,
                StarterCode = """
                    using (PitchTorch torch = new PitchTorch("Ayla"))
                    {
                        torch.Search("crypt");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int PitchPots { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendPitch() => PitchPots--;

                        public static void TakeBackPitch() => PitchPots++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class PitchTorch : Torch
                    {
                        private bool _disposed;

                        public PitchTorch(string holder) : base(holder)
                        {
                            Store.LendPitch();
                            Console.WriteLine($"{Holder} dips it in pitch.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            base.Dispose(disposing);

                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} seals the pitch pot.");
                                }

                                Store.TakeBackPitch();
                                _disposed = true;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla dips it in pitch.
                    Ayla searches the crypt.
                    Ayla seals the pitch pot.
                    Ayla's torch goes out.
                    Torches: 2, pitch pots: 1
                    """,
                MustContain = ["base.Dispose(disposing);"],
                Hint = "The pitch torch was built base first, so it's taken apart derived first. Move one line.",
                Solution = """
                    using (PitchTorch torch = new PitchTorch("Ayla"))
                    {
                        torch.Search("crypt");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int PitchPots { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendPitch() => PitchPots--;

                        public static void TakeBackPitch() => PitchPots++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class PitchTorch : Torch
                    {
                        private bool _disposed;

                        public PitchTorch(string holder) : base(holder)
                        {
                            Store.LendPitch();
                            Console.WriteLine($"{Holder} dips it in pitch.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} seals the pitch pot.");
                                }

                                Store.TakeBackPitch();
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: carts for market",
                Prompt = """
                    Without looking back, write a static class `Yard` with `Carts` starting at 2 and `Tarps` starting at 1, with `LendCart()`, `TakeBackCart()`, `LendTarp()` and `TakeBackTarp()`. Then:

                    - `Cart`, a base class with the dispose pattern and a public `Holder` property: its constructor borrows a cart and prints `HOLDER takes a cart.`, and disposing prints `HOLDER brings the cart back.` and gives it back;
                    - `CoveredCart : Cart`: its constructor borrows a tarp and prints `HOLDER throws a tarp over it.`, and its override prints `HOLDER folds the tarp.`, gives the tarp back, then calls the base.

                    Make `List<Cart> carts = [new Cart("Ayla"), new CoveredCart("Bram")];`. In a try block print `The carts roll to market.`, and in a finally block dispose every cart. Then print the yard:

                    ```text
                    Ayla takes a cart.
                    Bram takes a cart.
                    Bram throws a tarp over it.
                    The carts roll to market.
                    Ayla brings the cart back.
                    Bram folds the tarp.
                    Bram brings the cart back.
                    Carts: 2, tarps: 1
                    ```
                    """,
                ExpectedOutput = """
                    Ayla takes a cart.
                    Bram takes a cart.
                    Bram throws a tarp over it.
                    The carts roll to market.
                    Ayla brings the cart back.
                    Bram folds the tarp.
                    Bram brings the cart back.
                    Carts: 2, tarps: 1
                    """,
                MustContain = ["List<Cart>", "protected virtual void Dispose(bool disposing)", "protected override void Dispose(bool disposing)", "base.Dispose(disposing);", "finally"],
                MustNotContain = ["tarps: 1"],
                Hint = "The finally block's foreach sees only Carts, but Bram's Dispose still runs CoveredCart's override, because Dispose(bool) is virtual.",
                Solution = """
                    List<Cart> carts = [new Cart("Ayla"), new CoveredCart("Bram")];
                    try
                    {
                        Console.WriteLine("The carts roll to market.");
                    }
                    finally
                    {
                        foreach (Cart cart in carts)
                        {
                            cart.Dispose();
                        }
                    }

                    Console.WriteLine($"Carts: {Yard.Carts}, tarps: {Yard.Tarps}");

                    static class Yard
                    {
                        public static int Carts { get; private set; } = 2;
                        public static int Tarps { get; private set; } = 1;

                        public static void LendCart() => Carts--;

                        public static void TakeBackCart() => Carts++;

                        public static void LendTarp() => Tarps--;

                        public static void TakeBackTarp() => Tarps++;
                    }

                    class Cart : IDisposable
                    {
                        private bool _disposed;

                        public Cart(string holder)
                        {
                            Holder = holder;
                            Yard.LendCart();
                            Console.WriteLine($"{Holder} takes a cart.");
                        }

                        public string Holder { get; }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder} brings the cart back.");
                            }

                            Yard.TakeBackCart();
                            _disposed = true;
                        }
                    }

                    class CoveredCart : Cart
                    {
                        private bool _disposed;

                        public CoveredCart(string holder) : base(holder)
                        {
                            Yard.LendTarp();
                            Console.WriteLine($"{Holder} throws a tarp over it.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} folds the tarp.");
                                }

                                Yard.TakeBackTarp();
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The miner's kit",
                Prompt = """
                    Write a static class `Shed` with `Lanterns` and `Picks`, both starting at 1, and methods to lend and take back each. Then:

                    - `sealed class Lantern : IDisposable` and `sealed class Pick : IDisposable`, each with a plain, safe Dispose. Lantern prints `HOLDER lights a lantern.` and `HOLDER's lantern goes out.`; Pick prints `HOLDER shoulders a pick.` and `HOLDER hangs up the pick.`
                    - `Kit`, a base class with the dispose pattern and a public `Holder` property, that makes a Lantern in its constructor and owns it, disposing it inside `if (disposing)`.
                    - `MinersKit : Kit`, which makes a Pick and owns it, with `Dig(string seam)` that refuses once disposed and otherwise prints `HOLDER digs at the SEAM seam.`, and an override that disposes the pick inside `if (disposing)`, then calls the base.

                    In a using block, Dain's miner's kit digs at the silver seam, then he disposes it by hand, then in a try block he tries the gold seam. Catch the ObjectDisposedException as `ex` and print `Refused: the MinersKit is packed away.`, taking the class's name from its ObjectName After the block, print the shed:

                    ```text
                    Dain lights a lantern.
                    Dain shoulders a pick.
                    Dain digs at the silver seam.
                    Dain hangs up the pick.
                    Dain's lantern goes out.
                    Refused: the MinersKit is packed away.
                    Lanterns: 1, picks: 1
                    ```
                    """,
                ExpectedOutput = """
                    Dain lights a lantern.
                    Dain shoulders a pick.
                    Dain digs at the silver seam.
                    Dain hangs up the pick.
                    Dain's lantern goes out.
                    Refused: the MinersKit is packed away.
                    Lanterns: 1, picks: 1
                    """,
                MustContain = ["sealed class Lantern : IDisposable", "sealed class Pick : IDisposable", "class MinersKit : Kit", "protected override void Dispose(bool disposing)", "ex.ObjectName"],
                MustNotContain = ["picks: 1", "the MinersKit is"],
                Hint = "The leaves, Lantern and Pick, are sealed with a plain Dispose. The kits own them and dispose them inside if (disposing), the pick first because it was made last. The using block's second Dispose finds every flag set.",
                Solution = """
                    using (MinersKit kit = new MinersKit("Dain"))
                    {
                        kit.Dig("silver");
                        kit.Dispose();

                        try
                        {
                            kit.Dig("gold");
                        }
                        catch (ObjectDisposedException ex)
                        {
                            Console.WriteLine($"Refused: the {ex.ObjectName} is packed away.");
                        }
                    }

                    Console.WriteLine($"Lanterns: {Shed.Lanterns}, picks: {Shed.Picks}");

                    static class Shed
                    {
                        public static int Lanterns { get; private set; } = 1;
                        public static int Picks { get; private set; } = 1;

                        public static void LendLantern() => Lanterns--;

                        public static void TakeBackLantern() => Lanterns++;

                        public static void LendPick() => Picks--;

                        public static void TakeBackPick() => Picks++;
                    }

                    sealed class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                            Shed.LendLantern();
                            Console.WriteLine($"{_holder} lights a lantern.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Shed.TakeBackLantern();
                            Console.WriteLine($"{_holder}'s lantern goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Pick : IDisposable
                    {
                        private readonly string _holder;
                        private bool _disposed;

                        public Pick(string holder)
                        {
                            _holder = holder;
                            Shed.LendPick();
                            Console.WriteLine($"{_holder} shoulders a pick.");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Shed.TakeBackPick();
                            Console.WriteLine($"{_holder} hangs up the pick.");
                            _disposed = true;
                        }
                    }

                    class Kit : IDisposable
                    {
                        private readonly Lantern _lantern;
                        private bool _disposed;

                        public Kit(string holder)
                        {
                            Holder = holder;
                            _lantern = new Lantern(holder);
                        }

                        public string Holder { get; }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                _lantern.Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    class MinersKit : Kit
                    {
                        private readonly Pick _pick;
                        private bool _disposed;

                        public MinersKit(string holder) : base(holder)
                        {
                            _pick = new Pick(holder);
                        }

                        public void Dig(string seam)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} digs at the {seam} seam.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    _pick.Dispose();
                                }

                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.5.d1",
                Prompt = """
                    The pitch goes back, but the last line says `Torches: 1, pitch pots: 1` and Ayla's torch never goes out. Find what PitchTorch's override forgets, and fix it:

                    ```text
                    Ayla lights a torch.
                    Ayla dips it in pitch.
                    Ayla searches the crypt.
                    Ayla seals the pitch pot.
                    Ayla's torch goes out.
                    Torches: 2, pitch pots: 1
                    ```
                    """,
                BrokenCode = """
                    using (PitchTorch torch = new PitchTorch("Ayla"))
                    {
                        torch.Search("crypt");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int PitchPots { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendPitch() => PitchPots--;

                        public static void TakeBackPitch() => PitchPots++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class PitchTorch : Torch
                    {
                        private bool _disposed;

                        public PitchTorch(string holder) : base(holder)
                        {
                            Store.LendPitch();
                            Console.WriteLine($"{Holder} dips it in pitch.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} seals the pitch pot.");
                                }

                                Store.TakeBackPitch();
                                _disposed = true;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla dips it in pitch.
                    Ayla searches the crypt.
                    Ayla seals the pitch pot.
                    Ayla's torch goes out.
                    Torches: 2, pitch pots: 1
                    """,
                Hint = "An override replaces the base's Dispose(bool) unless it hands on to it. Which line passes the job to the Torch part?",
                Solution = """
                    using (PitchTorch torch = new PitchTorch("Ayla"))
                    {
                        torch.Search("crypt");
                    }

                    Console.WriteLine($"Torches: {Store.Torches}, pitch pots: {Store.PitchPots}");

                    static class Store
                    {
                        public static int Torches { get; private set; } = 2;
                        public static int PitchPots { get; private set; } = 1;

                        public static void LendTorch() => Torches--;

                        public static void TakeBackTorch() => Torches++;

                        public static void LendPitch() => PitchPots--;

                        public static void TakeBackPitch() => PitchPots++;
                    }

                    class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Holder = holder;
                            Store.LendTorch();
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public void Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{Holder} searches the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"{Holder}'s torch goes out.");
                            }

                            Store.TakeBackTorch();
                            _disposed = true;
                        }
                    }

                    class PitchTorch : Torch
                    {
                        private bool _disposed;

                        public PitchTorch(string holder) : base(holder)
                        {
                            Store.LendPitch();
                            Console.WriteLine($"{Holder} dips it in pitch.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"{Holder} seals the pitch pot.");
                                }

                                Store.TakeBackPitch();
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the dispose pattern, why isn't the public Dispose() virtual?",
                null,
                ["So there's one way in, and every disposal runs the same chain of Dispose(bool) calls", "Because interface methods can't be virtual", "So derived classes can't be disposed", "Because virtual methods are slower"],
                0,
                "Dispose() is the single entrance. Derived classes plug into the protected virtual Dispose(bool) instead, so none of them can replace the entrance and skip a level."),
            new QuizQuestion(
                "What does a derived class write to give back something of its own?",
                null,
                ["protected override void Dispose(bool disposing), ending with base.Dispose(disposing)", "public override void Dispose()", "public new void Dispose()", "Its own : IDisposable and Dispose()"],
                0,
                "It inherits Dispose() and IDisposable from the base. It overrides Dispose(bool), tidies its own part, then hands on to the base."),
            new QuizQuestion(
                "In Dispose(bool), what goes inside if (disposing)?",
                null,
                ["Work that uses other objects, such as disposing the disposables the class owns", "The check of the _disposed flag", "Giving back the borrowed thing itself", "The call to base.Dispose(disposing)"],
                0,
                "Disposing owned objects and similar work goes inside the if. Giving back the borrowed thing goes after it, and lesson 4.6.6 shows why the two are kept apart."),
            new QuizQuestion(
                "Which disposable classes need the dispose pattern?",
                null,
                ["Those that aren't sealed, because another class may derive from them", "Every disposable class, sealed or not", "Only abstract classes", "Only classes that own other disposables"],
                0,
                "A sealed class has no derived classes to share Dispose with, so a plain safe Dispose is enough. Any other class could become a base class, so it gets the pattern."),
            new QuizQuestion(
                "What does the compiler say?",
                "class Torch : IDisposable\n{\n    public void Dispose() { }\n}\n\nclass PitchTorch : Torch\n{\n    public override void Dispose() { }\n}",
                ["Error CS0506: Torch's Dispose isn't virtual, so it can't be overridden", "Nothing: override works on any method", "Warning CS0108 only", "Error CS0535: PitchTorch doesn't implement IDisposable"],
                0,
                "override needs a virtual, abstract or override method in the base class. In the pattern, Dispose() is deliberately not virtual: derived classes override Dispose(bool) instead."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.5.c1", "What is the dispose pattern?", "Dispose() calls a protected virtual Dispose(bool disposing), which does the work, so derived classes can override it to tidy their own parts."),
            new RecapCard("4.6.5.c2", "What must a derived class's Dispose(bool) do last?", "Call base.Dispose(disposing), so the base part gives back what it borrowed."),
            new RecapCard("4.6.5.c3", "What does a sealed disposable class need instead of the pattern?", "Just a plain, safe public Dispose: with no derived classes, there's nobody to share it with."),
            new RecapCard("4.6.5.c4", "In what order is a derived disposable object taken apart?", "Derived part first, then the base: the reverse of how it was built."),
        ],
    };

    private static LessonContent FinalizersAndWhyYouRarelyNeedOne() => new()
    {
        LessonId = "4.6.6",
        Concept = """
            Everything so far relies on someone calling Dispose. using makes that hard to forget, but not impossible: an object can be made and dropped with no using at all. For memory, that's fine, because the garbage collector tidies up. For an unmanaged resource, nothing does, unless the class has a last resort of its own.

            A **finalizer** is a method written ~ClassName() that the garbage collector may run before freeing an object. A last resort for unmanaged resources.

            **Why you'd want one, rarely.** For a class that holds something straight from the operating system, a finalizer is a safety net: a forgotten object still gives back what it holds, some time after it's dropped. Real classes almost never hold such things directly, as you'll see.

            Think of a lost-property clerk on the night shift. Things left lying about do get back to their owners, eventually: nobody knows which night, and some are never found at all. You'd never rely on him instead of returning things yourself.

            **Handles.** The operating system lends things by number. A **handle** is a number the operating system gives a program to stand for something it lent, such as an open file. Handing the number back gives the thing back. In this lesson a static class called `Os` plays the operating system: it lends handles from 100 up and counts how many are open.

            **The smallest program:**

            ```
            using (Lamp lamp = new Lamp())
            {
                lamp.Shine("cellar");
            }

            Console.WriteLine($"Open handles: {Os.OpenHandles}");

            static class Os
            {
                private static int _nextHandle = 100;

                public static int OpenHandles { get; private set; }

                public static int Open()
                {
                    OpenHandles++;
                    return _nextHandle++;
                }

                public static void Close(int handle) => OpenHandles--;
            }

            class Lamp : IDisposable
            {
                private readonly int _handle;
                private bool _disposed;

                public Lamp()
                {
                    _handle = Os.Open();
                    Console.WriteLine($"Lamp {_handle} is lit.");
                }

                ~Lamp()
                {
                    Dispose(false);
                }

                public void Shine(string room)
                {
                    ObjectDisposedException.ThrowIf(_disposed, this);
                    Console.WriteLine($"Lamp {_handle} lights the {room}.");
                }

                public void Dispose()
                {
                    Dispose(true);
                    GC.SuppressFinalize(this);
                }

                protected virtual void Dispose(bool disposing)
                {
                    if (_disposed)
                    {
                        return;
                    }

                    if (disposing)
                    {
                        Console.WriteLine($"Lamp {_handle} goes out.");
                    }

                    Os.Close(_handle);
                    _disposed = true;
                }
            }
            ```

            ```text
            Lamp 100 is lit.
            Lamp 100 lights the cellar.
            Lamp 100 goes out.
            Open handles: 0
            ```

            **Piece by piece:**

            - `_handle` is the number Os lent. Lamp holds it directly, which makes Lamp the rare class that needs a finalizer. A real operating system looks the number up to know what to close; this pretend one only counts.
            - `~Lamp()` is the finalizer: a tilde, ~, and the class's name, with no access modifier, no parameters and no return type. Your code never calls it. The garbage collector does, if it finds the lamp unreachable while the finalizer still needs to run.
            - It calls `Dispose(false)`: false, because the garbage collector is calling, not your code. That's the other caller lesson 4.6.5 promised.
            - With disposing false, only the code after `if (disposing)` runs: closing the handle. By the time a finalizer runs, the other objects this one refers to may already have been finalized, in no particular order, so the false path touches nothing but its own handle. It doesn't print, either.
            - `GC.SuppressFinalize(this);` is the line lesson 4.6.5 left out of Dispose(). GC is .NET's class for talking to the garbage collector, and this tells it the lamp has been tidied up, so its finalizer needn't run.

            **When does it run?** The garbage collector decides: soon, after an hour of play, or never. .NET doesn't run finalizers when a program ends. So no program in this lesson can show one running, because the moment isn't yours to choose. They all dispose their lamps, and the safety net is never needed.

            **Never throw from one.** An exception that escapes a finalizer ends the whole process at once, with no chance to catch it. In Sharpen, that's the app itself.

            **Why you rarely need one:**

            - A class that holds only .NET objects, including other disposables, needs none. If it's never disposed, anything inside it that holds a handle has a finalizer of its own.
            - .NET wraps real handles for you. A FileStream (unit 4.7) keeps its handle in a SafeHandle, a small class from Microsoft whose one job is holding a handle, with a carefully written finalizer. Your classes own objects like that and dispose them. They never hold the raw number.
            - So Emberfall will be full of Dispose methods and almost free of finalizers. Microsoft's own guidance is to avoid them.

            **The rules:**

            1. Write a finalizer only in a class that itself holds an unmanaged resource, such as a raw handle. That's rare.
            2. Write it as `~ClassName()`, calling `Dispose(false)`.
            3. Dispose() calls `Dispose(true)`, then `GC.SuppressFinalize(this)`.
            4. With disposing false, give back the unmanaged resource and touch nothing else.
            5. Never let an exception escape a finalizer.
            6. Never rely on it: always dispose.

            **Common mistakes:**

            - A finalizer in a class that holds only .NET objects, or an empty one. It does nothing useful, and every object of the class costs more to free.
            - Using other objects with disposing false, such as printing or disposing what the class owns.
            - Leaving out GC.SuppressFinalize, so the finalizer runs later anyway, for nothing.
            - `public ~Lamp()`: **CS0106**, The modifier 'public' is not valid for this item.
            - Calling it yourself, even as `Finalize()` inside the class: **CS0245**, Destructors and object.Finalize cannot be called directly. Consider calling IDisposable.Dispose if available.
            """,
        UnderTheHood = """
            **What the compiler makes.** `~Lamp()` becomes an override of Finalize, a protected method every object inherits, with your code in a try block and a call to the base class's Finalize in the finally block. So a derived class's finalizer runs first, then its base's.

            **How the garbage collector handles it.** An object with a finalizer can't be freed straight away. When the garbage collector finds it unreachable, it queues it, runs its finalizer separately from your code, and frees it only on a later collection. So objects with finalizers cost more and live longer. GC.SuppressFinalize takes a disposed object out of that arrangement, so it's freed like any other.

            **The line every base class gets.** Microsoft's pattern puts `GC.SuppressFinalize(this);` in the Dispose() of every class that isn't sealed, even one with no finalizer, in case a derived class adds one. When there's no finalizer, it does nothing.

            **Derived classes.** A class derived from Lamp needs no finalizer of its own. Lamp's finalizer calls Dispose(false), which is virtual, so the derived class's override runs too, and closes whatever handle the derived class added.

            **Destructors.** C# used to call finalizers destructors, and you'll still see the word in older books and in error CS0245. C++ has destructors too, which run at a moment you can predict. C#'s finalizers never do.
            """,
        Words =
        [
            new GlossaryWord("handle", "A number the operating system gives a program to stand for something it lent, such as an open file. Handing the number back gives the thing back."),
        ],
        Examples =
        [
            new WorkedExample(
                "A lamp with a safety net",
                """
                using (Lamp lamp = new Lamp())
                {
                    lamp.Shine("cellar");
                }

                Console.WriteLine($"Open handles: {Os.OpenHandles}");

                static class Os
                {
                    private static int _nextHandle = 100;

                    public static int OpenHandles { get; private set; }

                    public static int Open()
                    {
                        OpenHandles++;
                        return _nextHandle++;
                    }

                    public static void Close(int handle) => OpenHandles--;
                }

                class Lamp : IDisposable
                {
                    private readonly int _handle;
                    private bool _disposed;

                    public Lamp()
                    {
                        _handle = Os.Open();
                        Console.WriteLine($"Lamp {_handle} is lit.");
                    }

                    ~Lamp()
                    {
                        Dispose(false);
                    }

                    public void Shine(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"Lamp {_handle} lights the {room}.");
                    }

                    public void Dispose()
                    {
                        Dispose(true);
                        GC.SuppressFinalize(this);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            Console.WriteLine($"Lamp {_handle} goes out.");
                        }

                        Os.Close(_handle);
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Lamp 100 is lit.
                Lamp 100 lights the cellar.
                Lamp 100 goes out.
                Open handles: 0
                ```

                The program from the Concept. The using block calls Dispose(), which closes the handle through Dispose(true) and then tells the garbage collector the finalizer isn't needed. So the finalizer never runs, and the program behaves exactly as if it weren't there.

                It's there for the day someone forgets the using. Then, at some moment the garbage collector chooses, `~Lamp()` would call Dispose(false), and the handle would be closed quietly, with nothing printed.

                **Try this:** add a second using block for another lamp, after the first. It gets handle 101, and the count is back to 0 at the end.
                """),
            new WorkedExample(
                "Two lamps, both disposed",
                """
                LightTheHall();
                Console.WriteLine($"Open handles: {Os.OpenHandles}");

                void LightTheHall()
                {
                    using Lamp left = new Lamp();
                    using Lamp right = new Lamp();
                    left.Shine("west wall");
                    right.Shine("east wall");
                    Console.WriteLine($"Open handles: {Os.OpenHandles}");
                }

                static class Os
                {
                    private static int _nextHandle = 100;

                    public static int OpenHandles { get; private set; }

                    public static int Open()
                    {
                        OpenHandles++;
                        return _nextHandle++;
                    }

                    public static void Close(int handle) => OpenHandles--;
                }

                class Lamp : IDisposable
                {
                    private readonly int _handle;
                    private bool _disposed;

                    public Lamp()
                    {
                        _handle = Os.Open();
                        Console.WriteLine($"Lamp {_handle} is lit.");
                    }

                    ~Lamp()
                    {
                        Dispose(false);
                    }

                    public void Shine(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"Lamp {_handle} lights the {room}.");
                    }

                    public void Dispose()
                    {
                        Dispose(true);
                        GC.SuppressFinalize(this);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            Console.WriteLine($"Lamp {_handle} goes out.");
                        }

                        Os.Close(_handle);
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Lamp 100 is lit.
                Lamp 101 is lit.
                Lamp 100 lights the west wall.
                Lamp 101 lights the east wall.
                Open handles: 2
                Lamp 101 goes out.
                Lamp 100 goes out.
                Open handles: 0
                ```

                Two using declarations, so both lamps last until LightTheHall ends, and go out in reverse order. Each Dispose() also calls GC.SuppressFinalize, so neither finalizer will ever run.

                The handles count up from 100 because Os keeps the next number in a static field. A real operating system's numbers look arbitrary, but they work the same way: each one names one thing it lent.

                **Try this:** move `Console.WriteLine($"Open handles: {Os.OpenHandles}");` from inside LightTheHall to its first line. It prints 0, because neither lamp has been lit yet.
                """),
            new WorkedExample(
                "No finalizer needed",
                """
                using (Lantern lantern = new Lantern("Ayla"))
                {
                    lantern.Carry("crypt");
                }

                Console.WriteLine($"Open handles: {Os.OpenHandles}");

                static class Os
                {
                    private static int _nextHandle = 100;

                    public static int OpenHandles { get; private set; }

                    public static int Open()
                    {
                        OpenHandles++;
                        return _nextHandle++;
                    }

                    public static void Close(int handle) => OpenHandles--;
                }

                class Lamp : IDisposable
                {
                    private readonly int _handle;
                    private bool _disposed;

                    public Lamp()
                    {
                        _handle = Os.Open();
                        Console.WriteLine($"Lamp {_handle} is lit.");
                    }

                    ~Lamp()
                    {
                        Dispose(false);
                    }

                    public void Shine(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"Lamp {_handle} lights the {room}.");
                    }

                    public void Dispose()
                    {
                        Dispose(true);
                        GC.SuppressFinalize(this);
                    }

                    protected virtual void Dispose(bool disposing)
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        if (disposing)
                        {
                            Console.WriteLine($"Lamp {_handle} goes out.");
                        }

                        Os.Close(_handle);
                        _disposed = true;
                    }
                }

                sealed class Lantern : IDisposable
                {
                    private readonly string _holder;
                    private readonly Lamp _lamp = new Lamp();
                    private bool _disposed;

                    public Lantern(string holder)
                    {
                        _holder = holder;
                    }

                    public void Carry(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        Console.WriteLine($"{_holder} carries the lantern in.");
                        _lamp.Shine(room);
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        _lamp.Dispose();
                        _disposed = true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Lamp 100 is lit.
                Ayla carries the lantern in.
                Lamp 100 lights the crypt.
                Lamp 100 goes out.
                Open handles: 0
                ```

                Lantern owns a Lamp, but holds no handle itself, so it needs no finalizer. If someone forgot to dispose the lantern, the lamp inside it would still have its own finalizer as a safety net. A finalizer in Lantern would add nothing but cost.

                This is how real code looks. Lamp plays the part of .NET's SafeHandle: one small class that holds the raw handle and carries the finalizer. Everything else, like Lantern, just owns one and disposes it. Lantern is sealed, so its Dispose is the plain one of lesson 4.6.4.

                **Try this:** make a second Lantern, for Bram, in the same using block, and check that both lamps go out.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Lamp is the class from the first example.
                using (Lamp lamp = new Lamp())
                {
                    lamp.Shine("hall");
                }
                """,
                "When does this lamp's finalizer, ~Lamp(), run?",
                ["Never: Dispose called GC.SuppressFinalize, so the garbage collector skips it", "At the closing brace, straight after Dispose", "When the program ends", "The next time the garbage collector runs"],
                0,
                "The using block calls Dispose(), which closes the handle and then calls GC.SuppressFinalize(this). The lamp is already tidied up, so its finalizer is never run."),
            new PredictQuestion(
                """
                class Ledger
                {
                    private readonly List<string> _entries = [];
                }

                class Lantern : IDisposable
                {
                    private readonly Lamp _lamp = new Lamp();

                    public void Dispose() => _lamp.Dispose();
                }

                class Lamp : IDisposable
                {
                    private readonly int _handle = Os.Open();

                    public void Dispose() => Os.Close(_handle);
                }
                """,
                "Which of these classes could need a finalizer?",
                ["Lamp, because it holds a raw handle from the operating system", "Lantern, because it's disposable", "Ledger, because it holds a list", "All three"],
                0,
                "Only a class that holds an unmanaged resource itself needs a safety net. Ledger holds nothing to give back, and Lantern only owns a Lamp, which has its own."),
            new PredictQuestion(
                """
                class Lamp : IDisposable
                {
                    public ~Lamp()
                    {
                        Dispose(false);
                    }

                    // The rest of Lamp, as in the first example.
                }
                """,
                "What does the compiler say?",
                ["Error CS0106: public isn't allowed on a finalizer", "Nothing: public just makes it easier to call", "Error CS0245: finalizers can't be called", "A warning that the finalizer is empty"],
                0,
                "A finalizer takes no access modifier at all, because no code ever calls it: only the garbage collector does."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Tell the garbage collector",
                Prompt = """
                    This lamp has a finalizer, but its Dispose() never tells the garbage collector that the finalizer isn't needed any more. Add the missing line. The output stays the same:

                    ```text
                    Lamp 100 is lit.
                    Lamp 100 lights the cellar.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                StarterCode = """
                    using (Lamp lamp = new Lamp())
                    {
                        lamp.Shine("cellar");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Lamp 100 lights the cellar.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                MustContain = ["GC.SuppressFinalize(this);"],
                Hint = "It's the second line of Dispose(), after Dispose(true): .NET's GC class, and the method that tells it to skip this object's finalizer.",
                Solution = """
                    using (Lamp lamp = new Lamp())
                    {
                        lamp.Shine("cellar");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A brazier with a safety net",
                Prompt = """
                    Copy this pretend operating system into an empty file:

                    ```
                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }
                    ```

                    Then write a class `Brazier` that holds a handle from Os, with the full pattern and a finalizer:

                    - its constructor takes a room, opens a handle and prints `A brazier burns in the ROOM.`;
                    - `Warm(string hero)` refuses once disposed, and otherwise prints `HERO warms their hands.`;
                    - `~Brazier()` calls `Dispose(false)`, and Dispose() calls `Dispose(true)` and then `GC.SuppressFinalize(this)`;
                    - `Dispose(bool disposing)` prints `The brazier in the ROOM is put out.` only when disposing, and always closes the handle.

                    In a using block, Bram warms his hands at a brazier in the guardroom. Then print the open handles:

                    ```text
                    A brazier burns in the guardroom.
                    Bram warms their hands.
                    The brazier in the guardroom is put out.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    A brazier burns in the guardroom.
                    Bram warms their hands.
                    The brazier in the guardroom is put out.
                    Open handles: 0
                    """,
                MustContain = ["~Brazier()", "Dispose(false);", "GC.SuppressFinalize(this);", "protected virtual void Dispose(bool disposing)"],
                MustNotContain = ["handles: 0"],
                Hint = "Keep the handle and the room in private readonly fields. The print goes inside if (disposing), and Os.Close(_handle) after it, so the finalizer's path only closes the handle.",
                Solution = """
                    using (Brazier brazier = new Brazier("guardroom"))
                    {
                        brazier.Warm("Bram");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Brazier : IDisposable
                    {
                        private readonly int _handle;
                        private readonly string _room;
                        private bool _disposed;

                        public Brazier(string room)
                        {
                            _room = room;
                            _handle = Os.Open();
                            Console.WriteLine($"A brazier burns in the {_room}.");
                        }

                        ~Brazier()
                        {
                            Dispose(false);
                        }

                        public void Warm(string hero)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{hero} warms their hands.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"The brazier in the {_room} is put out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A finalizer that does nothing",
                Prompt = """
                    Lantern holds no handle, only a Lamp, which has a finalizer of its own. Lantern's empty finalizer does nothing useful, and makes every lantern cost more to free. Delete it. The output stays the same:

                    ```text
                    Lamp 100 is lit.
                    Ayla carries the lantern in.
                    Lamp 100 lights the crypt.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                StarterCode = """
                    using (Lantern lantern = new Lantern("Ayla"))
                    {
                        lantern.Carry("crypt");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }

                    sealed class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private readonly Lamp _lamp = new Lamp();
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                        }

                        ~Lantern()
                        {
                        }

                        public void Carry(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} carries the lantern in.");
                            _lamp.Shine(room);
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            _lamp.Dispose();
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Ayla carries the lantern in.
                    Lamp 100 lights the crypt.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                MustContain = ["~Lamp()"],
                MustNotContain = ["~Lantern"],
                Hint = "Only the class that holds the raw handle keeps its finalizer. Which one is that?",
                Solution = """
                    using (Lantern lantern = new Lantern("Ayla"))
                    {
                        lantern.Carry("crypt");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }

                    sealed class Lantern : IDisposable
                    {
                        private readonly string _holder;
                        private readonly Lamp _lamp = new Lamp();
                        private bool _disposed;

                        public Lantern(string holder)
                        {
                            _holder = holder;
                        }

                        public void Carry(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{_holder} carries the lantern in.");
                            _lamp.Shine(room);
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            _lamp.Dispose();
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The night watch",
                Prompt = """
                    Copy the `Os` class from the first example into an empty file, and write the `Lamp` from the first example, finalizer and all.

                    Write a method `void Watch()` with two using declarations, a lamp called north and then one called south. North shines on the `north gate` and south on the `south gate`; then print the open handles. Call Watch, then print the open handles again:

                    ```text
                    Lamp 100 is lit.
                    Lamp 101 is lit.
                    Lamp 100 lights the north gate.
                    Lamp 101 lights the south gate.
                    Open handles: 2
                    Lamp 101 goes out.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Lamp 101 is lit.
                    Lamp 100 lights the north gate.
                    Lamp 101 lights the south gate.
                    Open handles: 2
                    Lamp 101 goes out.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                MustContain = ["~Lamp()", "GC.SuppressFinalize(this);", "using Lamp north = new Lamp();", "using Lamp south = new Lamp();"],
                MustNotContain = ["handles: 2", "handles: 0"],
                Hint = "Both lamps last until Watch ends, so the first count is inside Watch, after the shining, and the second is after the call.",
                Solution = """
                    Watch();
                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    void Watch()
                    {
                        using Lamp north = new Lamp();
                        using Lamp south = new Lamp();
                        north.Shine("north gate");
                        south.Shine("south gate");
                        Console.WriteLine($"Open handles: {Os.OpenHandles}");
                    }

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the beacon",
                Prompt = """
                    Without looking back, write the `Os` class and a class `Beacon` that holds a handle from Os, with the full pattern and a finalizer. Its constructor opens a handle and prints `Beacon N is ready.`; `Signal()` refuses once disposed, and otherwise prints `Beacon N flares on the hill.`; and disposing prints `Beacon N is doused.` only when disposing, and always closes the handle.

                    In a using block, signal with a beacon, dispose it by hand, then in a try block signal again. Catch the ObjectDisposedException with `The beacon is cold.` After the block, print the open handles:

                    ```text
                    Beacon 100 is ready.
                    Beacon 100 flares on the hill.
                    Beacon 100 is doused.
                    The beacon is cold.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    Beacon 100 is ready.
                    Beacon 100 flares on the hill.
                    Beacon 100 is doused.
                    The beacon is cold.
                    Open handles: 0
                    """,
                MustContain = ["~Beacon()", "Dispose(false);", "GC.SuppressFinalize(this);", "if (disposing)", "catch (ObjectDisposedException)"],
                MustNotContain = ["handles: 0"],
                Hint = "Dispose() is two lines: Dispose(true), then GC.SuppressFinalize(this). The finalizer is one: Dispose(false). The using block's second Dispose finds the flag set.",
                Solution = """
                    using (Beacon beacon = new Beacon())
                    {
                        beacon.Signal();
                        beacon.Dispose();

                        try
                        {
                            beacon.Signal();
                        }
                        catch (ObjectDisposedException)
                        {
                            Console.WriteLine("The beacon is cold.");
                        }
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Beacon : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Beacon()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Beacon {_handle} is ready.");
                        }

                        ~Beacon()
                        {
                            Dispose(false);
                        }

                        public void Signal()
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Beacon {_handle} flares on the hill.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Beacon {_handle} is doused.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which one needs it?",
                Prompt = """
                    Write the `Os` class, and two classes. Decide for yourself which one gets a finalizer:

                    - `Ward` holds a handle from Os. Its constructor opens one and prints `Ward N is raised.`; `Guard(string door)` refuses once disposed, and otherwise prints `Ward N guards the DOOR.`; disposing prints `Ward N is lifted.` and closes the handle.
                    - `sealed class Shrine` owns a Ward, made in a field initializer. `Pray(string hero)` refuses once disposed, and otherwise prints `HERO prays at the shrine.` and has the ward guard the `crypt door`. Its Dispose disposes the ward.

                    In a using block, Cora prays at the shrine. Then print the open handles:

                    ```text
                    Ward 100 is raised.
                    Cora prays at the shrine.
                    Ward 100 guards the crypt door.
                    Ward 100 is lifted.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    Ward 100 is raised.
                    Cora prays at the shrine.
                    Ward 100 guards the crypt door.
                    Ward 100 is lifted.
                    Open handles: 0
                    """,
                MustContain = ["~Ward()", "sealed class Shrine : IDisposable", "GC.SuppressFinalize(this);"],
                MustNotContain = ["~Shrine", "handles: 0"],
                Hint = "Which class holds the raw number? That one gets the full pattern and the finalizer. The other only owns a Ward, so it gets lesson 4.6.4's plain, safe Dispose.",
                Solution = """
                    using (Shrine shrine = new Shrine())
                    {
                        shrine.Pray("Cora");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Ward : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Ward()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Ward {_handle} is raised.");
                        }

                        ~Ward()
                        {
                            Dispose(false);
                        }

                        public void Guard(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Ward {_handle} guards the {door}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Ward {_handle} is lifted.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }

                    sealed class Shrine : IDisposable
                    {
                        private readonly Ward _ward = new Ward();
                        private bool _disposed;

                        public void Pray(string hero)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"{hero} prays at the shrine.");
                            _ward.Guard("crypt door");
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            _ward.Dispose();
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A lamp with a horn",
                Prompt = """
                    Write the `Os` class and the `Lamp` from the first example. Then write `class SignalLamp : Lamp`, which opens a second handle, for its horn:

                    - its constructor opens the horn's handle and prints `Horn N is ready.`;
                    - `Sound()` refuses once disposed, and otherwise prints `Horn N sounds across the valley.`;
                    - it overrides Dispose(bool), with its own flag: inside `if (disposing)` it prints `Horn N is stowed.`, after that it closes the horn's handle, and last it calls the base.

                    SignalLamp needs no finalizer of its own: Lamp's calls Dispose(false), which reaches the override. In a using block, a signal lamp shines on the `pass` and sounds its horn. Then print the open handles:

                    ```text
                    Lamp 100 is lit.
                    Horn 101 is ready.
                    Lamp 100 lights the pass.
                    Horn 101 sounds across the valley.
                    Horn 101 is stowed.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Horn 101 is ready.
                    Lamp 100 lights the pass.
                    Horn 101 sounds across the valley.
                    Horn 101 is stowed.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                MustContain = ["class SignalLamp : Lamp", "protected override void Dispose(bool disposing)", "base.Dispose(disposing);", "~Lamp()"],
                MustNotContain = ["~SignalLamp", "handles: 0"],
                Hint = "The horn's handle is a second private readonly int, set in SignalLamp's constructor. Closing it goes after if (disposing), so the finalizer's path closes it too.",
                Solution = """
                    using (SignalLamp lamp = new SignalLamp())
                    {
                        lamp.Shine("pass");
                        lamp.Sound();
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }

                    class SignalLamp : Lamp
                    {
                        private readonly int _horn;
                        private bool _disposed;

                        public SignalLamp()
                        {
                            _horn = Os.Open();
                            Console.WriteLine($"Horn {_horn} is ready.");
                        }

                        public void Sound()
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Horn {_horn} sounds across the valley.");
                        }

                        protected override void Dispose(bool disposing)
                        {
                            if (!_disposed)
                            {
                                if (disposing)
                                {
                                    Console.WriteLine($"Horn {_horn} is stowed.");
                                }

                                Os.Close(_horn);
                                _disposed = true;
                            }

                            base.Dispose(disposing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The lamp room",
                Prompt = """
                    Write the `Os` class and the `Lamp` from the first example, finalizer and all. Then write `sealed class LampRoom : IDisposable`, with no finalizer:

                    - its constructor takes a number of lamps and makes that many, keeping them in a private `List<Lamp>`;
                    - `LightAll(string room)` refuses once disposed, and otherwise has every lamp shine on the room, in order;
                    - Dispose, only the first time, disposes the lamps in reverse order, the last one made first.

                    In a using block, a room of 3 lamps lights the crypt, then print the open handles. After the block, print them again:

                    ```text
                    Lamp 100 is lit.
                    Lamp 101 is lit.
                    Lamp 102 is lit.
                    Lamp 100 lights the crypt.
                    Lamp 101 lights the crypt.
                    Lamp 102 lights the crypt.
                    Open handles: 3
                    Lamp 102 goes out.
                    Lamp 101 goes out.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Lamp 101 is lit.
                    Lamp 102 is lit.
                    Lamp 100 lights the crypt.
                    Lamp 101 lights the crypt.
                    Lamp 102 lights the crypt.
                    Open handles: 3
                    Lamp 102 goes out.
                    Lamp 101 goes out.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                MustContain = ["sealed class LampRoom : IDisposable", "List<Lamp>", "~Lamp()", "GC.SuppressFinalize(this);"],
                MustNotContain = ["~LampRoom", "handles: 3", "handles: 0"],
                Hint = "A for loop counting down from _lamps.Count - 1 to 0 disposes in reverse. LampRoom holds no handle, so it needs no finalizer: each Lamp has its own.",
                Solution = """
                    using (LampRoom room = new LampRoom(3))
                    {
                        room.LightAll("crypt");
                        Console.WriteLine($"Open handles: {Os.OpenHandles}");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }

                    sealed class LampRoom : IDisposable
                    {
                        private readonly List<Lamp> _lamps = [];
                        private bool _disposed;

                        public LampRoom(int count)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                _lamps.Add(new Lamp());
                            }
                        }

                        public void LightAll(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            foreach (Lamp lamp in _lamps)
                            {
                                lamp.Shine(room);
                            }
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _lamps.Count - 1; i >= 0; i--)
                            {
                                _lamps[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.6.d1",
                Prompt = """
                    This should print the lines below, but it doesn't build. Sharpen reports **CS0106**, The modifier 'public' is not valid for this item, on the finalizer. Fix it:

                    ```text
                    Lamp 100 is lit.
                    Lamp 100 lights the cellar.
                    Lamp 100 goes out.
                    Open handles: 0
                    ```
                    """,
                BrokenCode = """
                    using (Lamp lamp = new Lamp())
                    {
                        lamp.Shine("cellar");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        public ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Lamp 100 is lit.
                    Lamp 100 lights the cellar.
                    Lamp 100 goes out.
                    Open handles: 0
                    """,
                Hint = "No code ever calls a finalizer, only the garbage collector, so it takes no access modifier at all.",
                Solution = """
                    using (Lamp lamp = new Lamp())
                    {
                        lamp.Shine("cellar");
                    }

                    Console.WriteLine($"Open handles: {Os.OpenHandles}");

                    static class Os
                    {
                        private static int _nextHandle = 100;

                        public static int OpenHandles { get; private set; }

                        public static int Open()
                        {
                            OpenHandles++;
                            return _nextHandle++;
                        }

                        public static void Close(int handle) => OpenHandles--;
                    }

                    class Lamp : IDisposable
                    {
                        private readonly int _handle;
                        private bool _disposed;

                        public Lamp()
                        {
                            _handle = Os.Open();
                            Console.WriteLine($"Lamp {_handle} is lit.");
                        }

                        ~Lamp()
                        {
                            Dispose(false);
                        }

                        public void Shine(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            Console.WriteLine($"Lamp {_handle} lights the {room}.");
                        }

                        public void Dispose()
                        {
                            Dispose(true);
                            GC.SuppressFinalize(this);
                        }

                        protected virtual void Dispose(bool disposing)
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            if (disposing)
                            {
                                Console.WriteLine($"Lamp {_handle} goes out.");
                            }

                            Os.Close(_handle);
                            _disposed = true;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a finalizer?",
                null,
                ["A method written ~ClassName() that the garbage collector may run before freeing an object", "Another name for Dispose", "A method that runs when a using block ends", "The last line of a program"],
                0,
                "It's a last resort for unmanaged resources, run by the garbage collector at a moment it chooses, if at all."),
            new QuizQuestion(
                "When does .NET run an object's finalizer?",
                null,
                ["When the garbage collector chooses, possibly never, and not when the program ends", "As soon as the last reference to the object goes", "When the program ends", "When Dispose is called"],
                0,
                "The timing is the garbage collector's, and modern .NET doesn't run finalizers as a program ends. That's why a finalizer is only a safety net, never a replacement for Dispose."),
            new QuizQuestion(
                "In Dispose(bool), what may run when disposing is false?",
                null,
                ["Only the code that gives back the unmanaged resource", "Everything, the same as when it's true", "Only the printing", "Disposing the other objects the class owns"],
                0,
                "False means the garbage collector called, from the finalizer. Other objects may already have been finalized, so that path touches nothing but its own handle."),
            new QuizQuestion(
                "Why does Dispose() call GC.SuppressFinalize(this)?",
                null,
                ["The object is already tidied up, so the garbage collector can skip its finalizer and free it like any other", "To run the finalizer straight away", "To free the object's memory at once", "To stop the object from being used again"],
                0,
                "After Dispose, the finalizer would have nothing to do. Skipping it saves work and lets the object be freed sooner."),
            new QuizQuestion(
                "A sealed class owns a Lamp, which has its own finalizer. Does the class need a finalizer?",
                null,
                ["No: it holds no handle itself, and the Lamp has its own safety net", "Yes: every disposable class needs one", "Yes: sealed classes always need one", "Only if it owns more than one Lamp"],
                0,
                "Only a class that holds an unmanaged resource directly needs a finalizer. Classes that own such objects just dispose them."),
            new QuizQuestion(
                "What happens if an exception escapes a finalizer?",
                null,
                ["The whole process ends at once", "It's caught by the nearest catch block", "It's ignored", "The object is finalized again later"],
                0,
                "Nothing in your code is running to catch it, so .NET shuts the whole process down. A finalizer must never let an exception out."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.6.c1", "What is a finalizer?", "A method written ~ClassName() that the garbage collector may run before freeing an object: a last resort for unmanaged resources."),
            new RecapCard("4.6.6.c2", "Why do you rarely need a finalizer?", "Most classes hold only .NET objects, and real handles come wrapped in classes like SafeHandle that have their own."),
            new RecapCard("4.6.6.c3", "What are the two lines of Dispose() in the full dispose pattern?", "Dispose(true); then GC.SuppressFinalize(this);"),
            new RecapCard("4.6.6.c4", "What may the finalizer's path, Dispose(false), do?", "Only give back the unmanaged resource. It touches no other objects, prints nothing and never throws."),
        ],
    };

    private static LessonContent TestsThatCleanUpAfterThemselves() => new()
    {
        LessonId = "4.6.7",
        Concept = """
            Lesson 4.4.8's **test setup** runs before each test: the test class's constructor, and its field initializers. But some tests leave something behind that the next test would trip over: a torch taken from a shared rack, a static setting changed, and from unit 4.7, a file left on disk. Those need tidying after every test.

            **Teardown** is the code that tidies up after each test. xUnit calls Dispose after every test when the test class is IDisposable, and Sharpen's test runner does the same.

            **The smallest program:**

            ```
            using Xunit;

            static class Rack
            {
                public static int Torches { get; private set; } = 1;

                public static void Lend()
                {
                    if (Torches == 0)
                    {
                        throw new InvalidOperationException("The rack is empty.");
                    }

                    Torches--;
                }

                public static void TakeBack() => Torches++;
            }

            sealed class Torch : IDisposable
            {
                private bool _disposed;

                public Torch()
                {
                    Rack.Lend();
                }

                public string Light(string room)
                {
                    ObjectDisposedException.ThrowIf(_disposed, this);
                    return $"The torch lights the {room}.";
                }

                public void Dispose()
                {
                    if (_disposed)
                    {
                        return;
                    }

                    Rack.TakeBack();
                    _disposed = true;
                }
            }

            public class CellarTests : IDisposable
            {
                private readonly Torch _torch = new Torch();

                [Fact]
                public void The_torch_lights_the_cellar()
                {
                    Assert.Equal("The torch lights the cellar.", _torch.Light("cellar"));
                }

                [Fact]
                public void The_torch_lights_the_well()
                {
                    Assert.Equal("The torch lights the well.", _torch.Light("well"));
                }

                public void Dispose()
                {
                    _torch.Dispose();
                }
            }
            ```

            ```text
            Passed: CellarTests.The_torch_lights_the_cellar
            Passed: CellarTests.The_torch_lights_the_well
            ```

            **Piece by piece:**

            - The rack holds one torch, and it's static, so every test shares it, the way every test on a PC shares the same disk.
            - The field initializer is the setup: each new CellarTests object takes the torch.
            - `: IDisposable` on the test class, and its Dispose, are the teardown. After each test, the runner calls Dispose, and the torch goes back.
            - So each test runs as constructor, test, Dispose, and the next test finds the torch back on the rack.

            Take the teardown away, and the first test passes but keeps the only torch. The second fails before it starts, because its constructor can't take one:

            ```text
            Passed: CellarTests.The_torch_lights_the_cellar
            Failed: CellarTests.The_torch_lights_the_well
                InvalidOperationException: The rack is empty.
            ```

            **Why you'd want it.** Tests mustn't depend on each other (lesson 4.4.8). Anything outside the test object, such as static state, a shared rack or a file on disk, survives from one test to the next unless teardown puts it back. A leak like that is one of the worst bugs to chase: the test that fails isn't the one that caused it.

            Think of an inn again. The bed is made up before each guest arrives: that's setup. After each guest leaves, the room is cleared, the window opened and the borrowed lantern hung back on its hook: that's teardown. The next guest walks into a clean room, whatever the last one did.

            **The rules:**

            1. When a test class takes something it must give back, or changes something shared, make it IDisposable.
            2. In its Dispose, give back what setup took, and put back what the tests changed.
            3. Keep teardown short, and safe: like any Dispose, it never throws (lesson 4.6.4).
            4. When only one test needs something disposable, a using declaration inside that test is simpler than teardown.
            5. Best of all, write tests that need no teardown: fresh objects in fields, and nothing static.

            **Common mistakes:**

            - A Dispose method on a test class that doesn't say `: IDisposable`. It compiles, but it's just a method, and the runner never calls it.
            - Teardown that throws. The test that just ran is reported as failed.
            - Teardown that resets some static values but not all of them, so a setting one test changed is still there for the next.
            - A test that disposes the object setup made, with teardown disposing it again, and a Dispose that isn't safe to call twice: the rack ends with a torch it never had.
            """,
        UnderTheHood = """
            **What the runner does.** For every test, it makes a new object of the test class, which runs the field initializers and the constructor, calls the one test method, and then, if the object is IDisposable, calls its Dispose. A [Theory] row is a test of its own, so each row gets its own setup and its own teardown.

            **Why Dispose?** xUnit's makers chose IDisposable for the same reason they chose the constructor for setup: C# already has a place for code that runs when an object is made, and a promise for code that runs when it's finished with.

            **Other libraries.** NUnit, which Unity's tests are built on, marks setup and teardown with attributes instead, [SetUp] and [TearDown]. You'll meet them in unit 5.11, and the idea is the same.

            **Real teardown.** On a PC, a common teardown deletes the files a test wrote, so the next test starts with an empty folder. Unit 4.7's file tests will need exactly that. Sharpen gives each check a fresh, empty folder of its own, but one test file's tests all share it.
            """,
        Examples =
        [
            new WorkedExample(
                "Teardown gives the torch back",
                """
                using Xunit;

                static class Rack
                {
                    public static int Torches { get; private set; } = 1;

                    public static void Lend()
                    {
                        if (Torches == 0)
                        {
                            throw new InvalidOperationException("The rack is empty.");
                        }

                        Torches--;
                    }

                    public static void TakeBack() => Torches++;
                }

                sealed class Torch : IDisposable
                {
                    private bool _disposed;

                    public Torch()
                    {
                        Rack.Lend();
                    }

                    public string Light(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        return $"The torch lights the {room}.";
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Rack.TakeBack();
                        _disposed = true;
                    }
                }

                public class CellarTests : IDisposable
                {
                    private readonly Torch _torch = new Torch();

                    [Fact]
                    public void The_torch_lights_the_cellar()
                    {
                        Assert.Equal("The torch lights the cellar.", _torch.Light("cellar"));
                    }

                    [Fact]
                    public void The_torch_lights_the_well()
                    {
                        Assert.Equal("The torch lights the well.", _torch.Light("well"));
                    }

                    public void Dispose()
                    {
                        _torch.Dispose();
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: CellarTests.The_torch_lights_the_cellar
                Passed: CellarTests.The_torch_lights_the_well
                ```

                The program from the Concept. Torch gives back its light as text instead of printing it, so the tests can compare it (lesson 4.5.1). For the first test, a new CellarTests takes the rack's only torch, the test checks the light, and Dispose puts the torch back. The second test then gets a new object, which takes the same torch again.

                Torch is sealed with lesson 4.6.4's safe Dispose, and the test class owns the torch it made, so its teardown disposes it.

                **Try this:** add a third test, `The_rack_is_empty_while_the_torch_is_out`, that checks `Assert.Equal(0, Rack.Torches);`. It passes, because setup has just taken the torch.
                """),
            new WorkedExample(
                "Without teardown",
                """
                using Xunit;

                static class Rack
                {
                    public static int Torches { get; private set; } = 1;

                    public static void Lend()
                    {
                        if (Torches == 0)
                        {
                            throw new InvalidOperationException("The rack is empty.");
                        }

                        Torches--;
                    }

                    public static void TakeBack() => Torches++;
                }

                sealed class Torch : IDisposable
                {
                    private bool _disposed;

                    public Torch()
                    {
                        Rack.Lend();
                    }

                    public string Light(string room)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        return $"The torch lights the {room}.";
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Rack.TakeBack();
                        _disposed = true;
                    }
                }

                public class LeakyCellarTests
                {
                    private readonly Torch _torch = new Torch();

                    [Fact]
                    public void The_torch_lights_the_cellar()
                    {
                        Assert.Equal("The torch lights the cellar.", _torch.Light("cellar"));
                    }

                    [Fact]
                    public void The_torch_lights_the_well()
                    {
                        Assert.Equal("The torch lights the well.", _torch.Light("well"));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: LeakyCellarTests.The_torch_lights_the_cellar
                Failed: LeakyCellarTests.The_torch_lights_the_well
                    InvalidOperationException: The rack is empty.
                ```

                The same tests with no teardown. The first test's object takes the torch and nothing gives it back, so when the runner makes the second test's object, its field initializer throws. The test fails before its first line runs, and the message is the exception's, not an assert's.

                Nothing is wrong with the well test, or with Torch. The fault is in the class's setup, which takes and never gives back. On a PC, xUnit may run the two tests the other way round, and then it's the cellar test that fails.

                **Try this:** make LeakyCellarTests IDisposable, with a Dispose that disposes `_torch`. Both tests pass.
                """),
            new WorkedExample(
                "Putting a setting back",
                """
                using Xunit;

                static class Weather
                {
                    public static bool Raining { get; set; }
                }

                static class Road
                {
                    public static int DaysToTravel(int days) => Weather.Raining ? days * 2 : days;
                }

                public class RoadTests : IDisposable
                {
                    [Fact]
                    public void Rain_doubles_the_journey()
                    {
                        Weather.Raining = true;

                        Assert.Equal(6, Road.DaysToTravel(3));
                    }

                    [Fact]
                    public void A_dry_journey_takes_its_days()
                    {
                        Assert.Equal(3, Road.DaysToTravel(3));
                    }

                    public void Dispose()
                    {
                        Weather.Raining = false;
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: RoadTests.Rain_doubles_the_journey
                Passed: RoadTests.A_dry_journey_takes_its_days
                ```

                Lesson 4.5.1 met this road: the rain test left Raining set to true, and the dry journey failed after it. Here the teardown puts the weather back after every test, so the dry journey starts dry.

                The better fix is still lesson 4.5.2's: hand the road the weather, so nothing is static. Teardown is the fix for code you can't change, such as a library's static settings, or files on a disk.

                **Try this:** delete `: IDisposable` and leave the Dispose method where it is. The dry journey fails with `Actual: 6`: the runner only calls Dispose on a class that says it's IDisposable.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                public class CellarTests : IDisposable
                {
                    public CellarTests() { }

                    [Fact]
                    public void First() { }

                    [Fact]
                    public void Second() { }

                    public void Dispose() { }
                }
                """,
                "In what order does the runner run things?",
                ["Constructor, First, Dispose, then constructor, Second, Dispose", "Constructor, First, Second, then Dispose once", "First, Second, then Dispose twice", "Constructor, Dispose, First, Second"],
                0,
                "Every test gets a new object: setup, the test, then teardown. Nothing is shared between the two, except what's static."),
            new PredictQuestion(
                """
                // The rack holds 1 torch, and new Torch() throws when it's empty.
                public class CellarTests
                {
                    private readonly Torch _torch = new Torch();

                    [Fact]
                    public void First() { }

                    [Fact]
                    public void Second() { }

                    public void Dispose()
                    {
                        _torch.Dispose();
                    }
                }
                """,
                "What does the report say?",
                ["First passes, and Second fails with InvalidOperationException: The rack is empty.", "Both pass", "Both fail", "First fails, and Second passes"],
                0,
                "The class has a Dispose method but doesn't say : IDisposable, so the runner never calls it. First keeps the only torch, and Second's object can't take one."),
            new PredictQuestion(
                """
                public class RoomTests : IDisposable
                {
                    [Theory]
                    [InlineData("hall")]
                    [InlineData("crypt")]
                    [InlineData("vault")]
                    public void Lights(string room) { }

                    [Fact]
                    public void Rack_is_full() { }

                    public void Dispose() { }
                }
                """,
                "How many times does Dispose run?",
                ["4", "1", "2", "3"],
                0,
                "Each row of a theory is a test of its own, with its own object, so there are four tests: three rows and one fact. Each gets its own teardown."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Hang it back after each test",
                Prompt = """
                    The second test fails, because the first one never gives back the rack's only torch. Give CellarTests a teardown that disposes its torch. The report should say:

                    ```text
                    Passed: CellarTests.The_torch_lights_the_cellar
                    Passed: CellarTests.The_torch_lights_the_well
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class CellarTests
                    {
                        private readonly Torch _torch = new Torch();

                        [Fact]
                        public void The_torch_lights_the_cellar()
                        {
                            Assert.Equal("The torch lights the cellar.", _torch.Light("cellar"));
                        }

                        [Fact]
                        public void The_torch_lights_the_well()
                        {
                            Assert.Equal("The torch lights the well.", _torch.Light("well"));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: CellarTests.The_torch_lights_the_cellar
                    Passed: CellarTests.The_torch_lights_the_well
                    """,
                MustContain = ["public class CellarTests : IDisposable", "_torch.Dispose();"],
                Hint = "Two changes to the test class: say it's IDisposable, and add a public Dispose that disposes the field.",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class CellarTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch();

                        [Fact]
                        public void The_torch_lights_the_cellar()
                        {
                            Assert.Equal("The torch lights the cellar.", _torch.Light("cellar"));
                        }

                        [Fact]
                        public void The_torch_lights_the_well()
                        {
                            Assert.Equal("The torch lights the well.", _torch.Light("well"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The vault key, test by test",
                Prompt = """
                    Write a static class `KeyHook` with `Keys` starting at 1, whose `Lend()` throws `new InvalidOperationException("The hook is empty.")` when there's none. Write `sealed class Key : IDisposable` that borrows the key in its constructor, has `Open(string door)` giving back the text `The DOOR swings open.` (refusing once disposed), and a safe Dispose.

                    Then a test class `VaultTests` that makes a key in a field initializer, gives it back in teardown, and has two facts, `The_key_opens_the_vault` and `The_key_opens_the_tower`, each checking the text from Open:

                    ```text
                    Passed: VaultTests.The_key_opens_the_vault
                    Passed: VaultTests.The_key_opens_the_tower
                    ```
                    """,
                ExpectedOutput = """
                    Passed: VaultTests.The_key_opens_the_vault
                    Passed: VaultTests.The_key_opens_the_tower
                    """,
                MustContain = ["using Xunit;", "public class VaultTests : IDisposable", "_key.Dispose();"],
                Hint = "Copy the shape of the first example: the field initializer takes the key, and the test class's Dispose gives it back, so each test finds it on the hook.",
                Solution = """
                    using Xunit;

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Keys == 0)
                            {
                                throw new InvalidOperationException("The hook is empty.");
                            }

                            Keys--;
                        }

                        public static void TakeBack() => Keys++;
                    }

                    sealed class Key : IDisposable
                    {
                        private bool _disposed;

                        public Key()
                        {
                            KeyHook.Lend();
                        }

                        public string Open(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The {door} swings open.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            KeyHook.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class VaultTests : IDisposable
                    {
                        private readonly Key _key = new Key();

                        [Fact]
                        public void The_key_opens_the_vault()
                        {
                            Assert.Equal("The vault swings open.", _key.Open("vault"));
                        }

                        [Fact]
                        public void The_key_opens_the_tower()
                        {
                            Assert.Equal("The tower swings open.", _key.Open("tower"));
                        }

                        public void Dispose()
                        {
                            _key.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Put the clock back",
                Prompt = """
                    Write a static class `Clock` with `public static int Hour { get; set; } = 12;`, and a static class `Inn` with `public static bool IsOpen() => Clock.Hour >= 8 && Clock.Hour < 22;`.

                    Write a test class `InnTests` with two facts: `The_inn_is_shut_at_23`, which sets the hour to 23 and checks the inn is shut, and `The_inn_is_open_at_noon`, which sets nothing and checks it's open. Give the class a teardown that puts the hour back to 12, so the second test passes:

                    ```text
                    Passed: InnTests.The_inn_is_shut_at_23
                    Passed: InnTests.The_inn_is_open_at_noon
                    ```
                    """,
                ExpectedOutput = """
                    Passed: InnTests.The_inn_is_shut_at_23
                    Passed: InnTests.The_inn_is_open_at_noon
                    """,
                MustContain = ["public class InnTests : IDisposable", "Clock.Hour = 12;", "Clock.Hour = 23;"],
                Hint = "Teardown isn't only for Dispose calls: it puts back anything shared that a test changed. Here that's the static hour.",
                Solution = """
                    using Xunit;

                    static class Clock
                    {
                        public static int Hour { get; set; } = 12;
                    }

                    static class Inn
                    {
                        public static bool IsOpen() => Clock.Hour >= 8 && Clock.Hour < 22;
                    }

                    public class InnTests : IDisposable
                    {
                        [Fact]
                        public void The_inn_is_shut_at_23()
                        {
                            Clock.Hour = 23;

                            Assert.False(Inn.IsOpen());
                        }

                        [Fact]
                        public void The_inn_is_open_at_noon()
                        {
                            Assert.True(Inn.IsOpen());
                        }

                        public void Dispose()
                        {
                            Clock.Hour = 12;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e4",
                Tier = ExerciseTier.Core,
                Title = "One test, one using",
                Prompt = """
                    Only the first test needs a torch, and it never gives it back, so the second test finds the rack empty. The class needs no teardown: make the first test take its torch with a using declaration. The report should say:

                    ```text
                    Passed: RackTests.A_lit_torch_leaves_the_rack_empty
                    Passed: RackTests.The_rack_is_full_between_tests
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class RackTests
                    {
                        [Fact]
                        public void A_lit_torch_leaves_the_rack_empty()
                        {
                            Torch torch = new Torch();

                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void The_rack_is_full_between_tests()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: RackTests.A_lit_torch_leaves_the_rack_empty
                    Passed: RackTests.The_rack_is_full_between_tests
                    """,
                MustContain = ["using Torch torch = new Torch();"],
                MustNotContain = ["public class RackTests : IDisposable"],
                Hint = "A using declaration lasts until the end of its block: here, the test method. So the torch goes back as the test ends, after the assert.",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class RackTests
                    {
                        [Fact]
                        public void A_lit_torch_leaves_the_rack_empty()
                        {
                            using Torch torch = new Torch();

                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void The_rack_is_full_between_tests()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the stable's tests",
                Prompt = """
                    Without looking back, write a static class `Stable` with `Horses` starting at 1, whose `Lend()` throws `new InvalidOperationException("The stable is empty.")` when there's none, and `sealed class Horse : IDisposable` that borrows a horse in its constructor, has `Ride(string place)` giving back the text `The horse carries you to the PLACE.` (refusing once disposed), and a safe Dispose.

                    Write `StableTests`, with a horse made in setup and given back in teardown, and three facts:

                    - `The_horse_rides_to_the_mill` and `The_horse_rides_to_the_ford`, each checking the text from Ride;
                    - `The_stable_is_empty_while_the_horse_is_out`, checking that Horses is 0.

                    ```text
                    Passed: StableTests.The_horse_rides_to_the_mill
                    Passed: StableTests.The_horse_rides_to_the_ford
                    Passed: StableTests.The_stable_is_empty_while_the_horse_is_out
                    ```
                    """,
                ExpectedOutput = """
                    Passed: StableTests.The_horse_rides_to_the_mill
                    Passed: StableTests.The_horse_rides_to_the_ford
                    Passed: StableTests.The_stable_is_empty_while_the_horse_is_out
                    """,
                MustContain = ["public class StableTests : IDisposable", "_horse.Dispose();", "Assert.Equal(0, Stable.Horses);"],
                Hint = "Setup is a readonly field with an initializer; teardown is the test class's Dispose. The third test runs after the setup has taken the only horse.",
                Solution = """
                    using Xunit;

                    static class Stable
                    {
                        public static int Horses { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Horses == 0)
                            {
                                throw new InvalidOperationException("The stable is empty.");
                            }

                            Horses--;
                        }

                        public static void TakeBack() => Horses++;
                    }

                    sealed class Horse : IDisposable
                    {
                        private bool _disposed;

                        public Horse()
                        {
                            Stable.Lend();
                        }

                        public string Ride(string place)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The horse carries you to the {place}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Stable.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class StableTests : IDisposable
                    {
                        private readonly Horse _horse = new Horse();

                        [Fact]
                        public void The_horse_rides_to_the_mill()
                        {
                            Assert.Equal("The horse carries you to the mill.", _horse.Ride("mill"));
                        }

                        [Fact]
                        public void The_horse_rides_to_the_ford()
                        {
                            Assert.Equal("The horse carries you to the ford.", _horse.Ride("ford"));
                        }

                        [Fact]
                        public void The_stable_is_empty_while_the_horse_is_out()
                        {
                            Assert.Equal(0, Stable.Horses);
                        }

                        public void Dispose()
                        {
                            _horse.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Testing Dispose itself",
                Prompt = """
                    Write the `Rack` of 1 torch, which throws when empty, and the sealed, safe `Torch` with `Light(string room)` from the first example. Then write `TorchTests`, with a torch made in setup and disposed in teardown, and three facts:

                    - `Disposing_gives_the_torch_back`: dispose the torch, and check the rack holds 1.
                    - `Disposing_twice_gives_back_one_torch`: dispose it twice, and check the rack holds 1.
                    - `A_torch_that_is_out_refuses_to_light`: dispose it, and check that lighting the hall throws an ObjectDisposedException.

                    Each test disposes the torch, and so does the teardown afterwards. That's safe only because Torch's Dispose is:

                    ```text
                    Passed: TorchTests.Disposing_gives_the_torch_back
                    Passed: TorchTests.Disposing_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.Disposing_gives_the_torch_back
                    Passed: TorchTests.Disposing_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    """,
                MustContain = ["public class TorchTests : IDisposable", "Assert.Throws<ObjectDisposedException>", "Assert.Equal(1, Rack.Torches);"],
                Hint = "The teardown's Dispose is the torch's second or third call, and Torch's guard clause makes it do nothing. Assert.Throws takes a lambda that does the lighting.",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch();

                        [Fact]
                        public void Disposing_gives_the_torch_back()
                        {
                            _torch.Dispose();

                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void Disposing_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A teardown for every row",
                Prompt = """
                    Write the `Rack` of 1 torch, which throws when empty, and the sealed, safe `Torch` with `Light(string room)` from the first example. Then write `RoomTests`, with a torch made in setup and disposed in teardown, and one theory, `The_torch_lights_every_room(string room)`, with a row each for `"hall"`, `"crypt"` and `"vault"`, checking the text Light gives back. Every row needs the rack's only torch, so every row needs the teardown:

                    ```text
                    Passed: RoomTests.The_torch_lights_every_room("hall")
                    Passed: RoomTests.The_torch_lights_every_room("crypt")
                    Passed: RoomTests.The_torch_lights_every_room("vault")
                    ```
                    """,
                ExpectedOutput = """
                    Passed: RoomTests.The_torch_lights_every_room("hall")
                    Passed: RoomTests.The_torch_lights_every_room("crypt")
                    Passed: RoomTests.The_torch_lights_every_room("vault")
                    """,
                MustContain = ["public class RoomTests : IDisposable", "[Theory]", "[InlineData(\"vault\")]", "_torch.Dispose();"],
                Hint = "Build the expected text from the row's room with interpolation: $\"The torch lights the {room}.\"",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class RoomTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch();

                        [Theory]
                        [InlineData("hall")]
                        [InlineData("crypt")]
                        [InlineData("vault")]
                        public void The_torch_lights_every_room(string room)
                        {
                            Assert.Equal($"The torch lights the {room}.", _torch.Light(room));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party's tests",
                Prompt = """
                    Write a static class `Rack` with `Torches` starting at 2, whose `Lend()` throws `new InvalidOperationException("The rack is empty.")` when there's none, and a sealed, safe `Torch` that borrows one in its constructor.

                    Write `sealed class Party : IDisposable`. Its constructor takes the number of heroes, `int size`, and fails fast: if there are more heroes than torches on the rack, it throws `new InvalidOperationException("Not enough torches for the party.")` before taking any. Otherwise it makes a Torch for each hero and keeps them in a private list. Its safe Dispose disposes the torches in reverse order.

                    Write `PartyTests`, whose setup makes a party of 2 and whose teardown disposes it, with three facts:

                    - `A_party_takes_a_torch_each`: the rack holds 0.
                    - `A_third_hero_is_refused`: making another party, of 1, throws an InvalidOperationException.
                    - `Disposing_the_party_returns_every_torch`: dispose the party, and the rack holds 2.

                    ```text
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_third_hero_is_refused
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    ```
                    """,
                ExpectedOutput = """
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_third_hero_is_refused
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    """,
                MustContain = ["sealed class Party : IDisposable", "public class PartyTests : IDisposable", "Assert.Throws<InvalidOperationException>", "_party.Dispose();"],
                Hint = "The constructor checks size against Rack.Torches before its loop takes anything. A loop counting down from the last index disposes in reverse.",
                Solution = """
                    using Xunit;

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch()
                        {
                            Rack.Lend();
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(int size)
                        {
                            if (size > Rack.Torches)
                            {
                                throw new InvalidOperationException("Not enough torches for the party.");
                            }

                            for (int i = 0; i < size; i++)
                            {
                                _torches.Add(new Torch());
                            }
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    public class PartyTests : IDisposable
                    {
                        private readonly Party _party = new Party(2);

                        [Fact]
                        public void A_party_takes_a_torch_each()
                        {
                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void A_third_hero_is_refused()
                        {
                            Assert.Throws<InvalidOperationException>(() => new Party(1));
                        }

                        [Fact]
                        public void Disposing_the_party_returns_every_torch()
                        {
                            _party.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        public void Dispose()
                        {
                            _party.Dispose();
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.7.d1",
                Prompt = """
                    The test class has a Dispose that gives the key back, but the second test still fails with `InvalidOperationException: The hook is empty.` The runner never calls that Dispose. Find out why, and fix it:

                    ```text
                    Passed: VaultTests.The_key_opens_the_vault
                    Passed: VaultTests.The_key_opens_the_tower
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Keys == 0)
                            {
                                throw new InvalidOperationException("The hook is empty.");
                            }

                            Keys--;
                        }

                        public static void TakeBack() => Keys++;
                    }

                    sealed class Key : IDisposable
                    {
                        private bool _disposed;

                        public Key()
                        {
                            KeyHook.Lend();
                        }

                        public string Open(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The {door} swings open.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            KeyHook.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class VaultTests
                    {
                        private readonly Key _key = new Key();

                        [Fact]
                        public void The_key_opens_the_vault()
                        {
                            Assert.Equal("The vault swings open.", _key.Open("vault"));
                        }

                        [Fact]
                        public void The_key_opens_the_tower()
                        {
                            Assert.Equal("The tower swings open.", _key.Open("tower"));
                        }

                        public void Dispose()
                        {
                            _key.Dispose();
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: VaultTests.The_key_opens_the_vault
                    Passed: VaultTests.The_key_opens_the_tower
                    """,
                Hint = "The runner only calls Dispose on a test class that keeps IDisposable's promise. Does this one say it does?",
                Solution = """
                    using Xunit;

                    static class KeyHook
                    {
                        public static int Keys { get; private set; } = 1;

                        public static void Lend()
                        {
                            if (Keys == 0)
                            {
                                throw new InvalidOperationException("The hook is empty.");
                            }

                            Keys--;
                        }

                        public static void TakeBack() => Keys++;
                    }

                    sealed class Key : IDisposable
                    {
                        private bool _disposed;

                        public Key()
                        {
                            KeyHook.Lend();
                        }

                        public string Open(string door)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The {door} swings open.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            KeyHook.TakeBack();
                            _disposed = true;
                        }
                    }

                    public class VaultTests : IDisposable
                    {
                        private readonly Key _key = new Key();

                        [Fact]
                        public void The_key_opens_the_vault()
                        {
                            Assert.Equal("The vault swings open.", _key.Open("vault"));
                        }

                        [Fact]
                        public void The_key_opens_the_tower()
                        {
                            Assert.Equal("The tower swings open.", _key.Open("tower"));
                        }

                        public void Dispose()
                        {
                            _key.Dispose();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is teardown?",
                null,
                ["The code that tidies up after each test", "The code that prepares what every test needs", "A test that checks Dispose", "Deleting tests that no longer pass"],
                0,
                "Setup runs before each test, and teardown after it, giving back what was taken and putting back what was changed."),
            new QuizQuestion(
                "How does a test class get teardown in xUnit?",
                null,
                ["It implements IDisposable, and the runner calls its Dispose after every test", "It has a method named Teardown", "It marks a method with [Fact]", "It calls Dispose at the end of every test"],
                0,
                "The runner checks whether the test object is IDisposable, and if it is, calls Dispose once each test is done. Sharpen's runner does the same."),
            new QuizQuestion(
                "Why can a static field make tests need teardown?",
                null,
                ["It's shared by every test, so a change one test makes is still there for the next", "Static fields can't be read in tests", "The runner resets static fields after every test anyway", "Static fields make tests run slower"],
                0,
                "Each test gets a new object, so instance fields start fresh, but a static field belongs to the class and lasts for the whole run. Teardown has to put it back, or better, the code shouldn't use one."),
            new QuizQuestion(
                "Only one test in a class needs a torch. What's simplest?",
                null,
                ["A using declaration inside that test", "A field and a teardown for the whole class", "A static torch shared by every test", "Never giving it back"],
                0,
                "A using declaration gives the torch back as that one test ends. Teardown is for things every test, or most of them, take or change."),
            new QuizQuestion(
                "A test class has `public void Dispose()` but doesn't say `: IDisposable`. What happens?",
                null,
                ["It compiles, but the runner never calls Dispose, so nothing is tidied up", "Error CS0535", "The runner calls it anyway, because of its name", "Dispose runs once, after the last test"],
                0,
                "Without the interface it's just a method with a familiar name. The runner looks for IDisposable, not for the name."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.7.c1", "What is teardown?", "The code that tidies up after each test. In xUnit, the test class's Dispose, run after every test when the class is IDisposable."),
            new RecapCard("4.6.7.c2", "In what order does a test with setup and teardown run?", "Constructor and field initializers, then the test method, then Dispose, for every test."),
            new RecapCard("4.6.7.c3", "What does teardown usually do?", "Gives back what setup took, and puts back anything shared that the tests changed, such as static values or files."),
            new RecapCard("4.6.7.c4", "When is a using declaration inside a test better than teardown?", "When only that one test needs the disposable object."),
        ],
    };

    private static LessonContent ProjectTheTorchThatAlwaysGoesOut() => new()
    {
        LessonId = "4.6.8",
        Concept = """
            **What you'll build:** the delve into the Hollow Barrow. The quartermaster's rack at the barrow's gate holds two torches. Heroes borrow them, a party searches the barrow room by room, and whatever happens down there, a finished delve, a pit that gives way, a torch put out twice, every torch goes back on the rack. Then tests prove it, and tidy up after themselves.

            **A sample run.** Run the finished program, and the delve prints:

            ```text
            Ayla lights a torch.
            Bram lights a torch.
            The party searches the gate by the light of 2 torches.
            The party searches the hall by the light of 2 torches.
            Bram's torch goes out.
            Ayla's torch goes out.
            The delve ends: The floor gives way in the pit!
            Torches on the rack: 2
            ```

            Test it, and the report says:

            ```text
            Passed: TorchTests.A_torch_comes_from_the_rack
            Passed: TorchTests.A_torch_lights_a_room
            Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
            Passed: TorchTests.A_torch_that_is_out_refuses_to_light
            Passed: PartyTests.A_party_takes_a_torch_each
            Passed: PartyTests.A_full_rack_refuses_another_hero
            Passed: PartyTests.Disposing_the_party_returns_every_torch
            Passed: DelveTests.A_pit_still_puts_every_torch_out
            Passed: GateTests.A_refused_party_takes_no_torches
            ```

            **The parts:**

            - `Rack`, a static class playing the operating system: 2 torches, and a Lend that refuses with an InvalidOperationException when it's empty.
            - `Torch`, sealed and disposable. It takes a torch from the rack when it's made, lights rooms, and gives the torch back exactly once, refusing to light anything afterwards.
            - `Party`, sealed and disposable. It owns a torch for each hero, and gives them back last made, first.
            - `Delve`, a static class whose Explore makes a party, owns it with a using declaration, and searches room by room until a pit gives way.
            - Tests for every promise, with teardown wherever setup borrows.

            **Why sealed, and no finalizer.** Nothing derives from Torch or Party, so they're sealed, with lesson 4.6.4's plain, safe Dispose instead of the dispose pattern. Neither has a finalizer: the rack only plays the operating system, and its count is ordinary memory, so there's no raw handle to guard. In real code the handle would come wrapped in a SafeHandle, with its finalizer built in (lesson 4.6.6).

            **The plan:**

            1. The rack and a torch, used in a using block.
            2. A torch that goes out exactly once, and refuses after.
            3. The delve: one hero, a using declaration, and a pit.
            4. The party: an owner of torches.
            5. The party delves.
            6. Tests for the torch, with teardown.
            7. Tests for the party and the delve.
            8. A bug report, turned into a failing test, then fixed.

            Each step starts from your code for the step before, and the comment `// The torch that always goes out` stays at the top. In steps 1 to 5 the top-level statements show off the newest part, so they change each time, while the classes only grow. From step 6 the file has tests, so the checks run them, as the Test button does, and the Run button still runs the delve.
            """,
        UnderTheHood = """
            **Start with who owns what.** Before any code, a programmer maps the chain: the rack lends, each torch holds one, a party owns its torches, a delve owns its party, and a test class owns what its setup made. Every owner in that chain gets a Dispose, and every place that makes an owner disposes it, with using wherever it can.

            **Then list the promises.** A resource class makes four: it gives back what it took, it gives back only once, it refuses to work afterwards, and it gives back on every path, exceptions included. Each promise becomes a test. Teardown keeps the tests apart, because the rack is static and shared, as the files on a disk will be.

            **Constructors that throw.** A constructor that throws hands back no object, so nobody can call Dispose on it, and whatever it took before the throw is lost. Step 8's bug is exactly that. Party avoids it by checking first, before it takes anything. When a check isn't possible, a constructor can catch, dispose what it has taken so far, and rethrow (lesson 4.1.9).

            **What comes next.** Unit 4.7 opens real files, and they're disposable. Everything here carries straight over: a using for every file, an owner for everything that holds one, and teardown that deletes whatever a test wrote.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller delve: down the well",
                """
                // The well at the edge of the village
                try
                {
                    Well.Descend("Bram", [10, 20, 40]);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"The climb ends: {ex.Message}");
                }

                Console.WriteLine($"Lanterns in the shed: {Shed.Lanterns}");

                static class Shed
                {
                    public static int Lanterns { get; private set; } = 1;

                    public static void Lend()
                    {
                        if (Lanterns == 0)
                        {
                            throw new InvalidOperationException("The shed is empty.");
                        }

                        Lanterns--;
                    }

                    public static void TakeBack() => Lanterns++;
                }

                sealed class Lantern : IDisposable
                {
                    private bool _disposed;

                    public Lantern(string holder)
                    {
                        Shed.Lend();
                        Holder = holder;
                        Console.WriteLine($"{Holder} lights a lantern.");
                    }

                    public string Holder { get; }

                    public string Shine(int feet)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        return $"{Holder}'s lantern shows the wall at {feet} feet.";
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Shed.TakeBack();
                        Console.WriteLine($"{Holder}'s lantern goes out.");
                        _disposed = true;
                    }
                }

                static class Well
                {
                    public static void Descend(string hero, int[] depths)
                    {
                        using Lantern lantern = new Lantern(hero);
                        foreach (int feet in depths)
                        {
                            if (feet > 30)
                            {
                                throw new InvalidOperationException($"The rope runs out above {feet} feet.");
                            }

                            Console.WriteLine(lantern.Shine(feet));
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram lights a lantern.
                Bram's lantern shows the wall at 10 feet.
                Bram's lantern shows the wall at 20 feet.
                Bram's lantern goes out.
                The climb ends: The rope runs out above 40 feet.
                Lanterns in the shed: 1
                ```

                The same shape as steps 1 to 3, smaller. The shed lends one lantern, the sealed Lantern gives it back exactly once and refuses to shine afterwards, and Descend owns its lantern with a using declaration. At 40 feet it throws, and the lantern goes out on the way to the catch block at the top.

                **Try this:** call Descend twice in the try block, for Bram and then Wren. The shed holds only one lantern, but Wren gets it, because Bram's went back as his climb ended.
                """),
            new WorkedExample(
                "Tests that give the lantern back",
                """
                // Tests for the well's lantern
                using Xunit;

                static class Shed
                {
                    public static int Lanterns { get; private set; } = 1;

                    public static void Lend()
                    {
                        if (Lanterns == 0)
                        {
                            throw new InvalidOperationException("The shed is empty.");
                        }

                        Lanterns--;
                    }

                    public static void TakeBack() => Lanterns++;
                }

                sealed class Lantern : IDisposable
                {
                    private bool _disposed;

                    public Lantern(string holder)
                    {
                        Shed.Lend();
                        Holder = holder;
                    }

                    public string Holder { get; }

                    public string Shine(int feet)
                    {
                        ObjectDisposedException.ThrowIf(_disposed, this);
                        return $"{Holder}'s lantern shows the wall at {feet} feet.";
                    }

                    public void Dispose()
                    {
                        if (_disposed)
                        {
                            return;
                        }

                        Shed.TakeBack();
                        _disposed = true;
                    }
                }

                public class LanternTests : IDisposable
                {
                    private readonly Lantern _lantern = new Lantern("Bram");

                    [Fact]
                    public void The_lantern_comes_from_the_shed()
                    {
                        Assert.Equal(0, Shed.Lanterns);
                    }

                    [Fact]
                    public void A_lantern_shines_at_a_depth()
                    {
                        Assert.Equal("Bram's lantern shows the wall at 10 feet.", _lantern.Shine(10));
                    }

                    [Fact]
                    public void A_lantern_that_is_out_refuses_to_shine()
                    {
                        _lantern.Dispose();

                        Assert.Throws<ObjectDisposedException>(() => _lantern.Shine(10));
                    }

                    public void Dispose()
                    {
                        _lantern.Dispose();
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: LanternTests.The_lantern_comes_from_the_shed
                Passed: LanternTests.A_lantern_shines_at_a_depth
                Passed: LanternTests.A_lantern_that_is_out_refuses_to_shine
                ```

                The same shape as step 6. The shed holds a single lantern, so without teardown only the first test could get one. The setup borrows it, and the teardown gives it back, after every test. In the third test the lantern is disposed twice, once by the test and once by the teardown, which is safe because Lantern's Dispose is.

                **Try this:** add `Assert.Equal(1, Shed.Lanterns);` at the end of the third test. It passes: the test's own Dispose has already given the lantern back.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // The rack holds 2. Delve and Party are the finished project's.
                try
                {
                    Delve.Explore(["Ayla", "Bram"], ["pit"]);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                """,
                "What are the three lines printed after the two torches are lit?",
                ["Bram's torch goes out., Ayla's torch goes out., The floor gives way in the pit!", "The floor gives way in the pit!, Bram's torch goes out., Ayla's torch goes out.", "Ayla's torch goes out., Bram's torch goes out., The floor gives way in the pit!", "The floor gives way in the pit!, and no torch goes out"],
                0,
                "The pit throws inside Explore, and its using declaration disposes the party on the way out, before the catch block runs. The party puts its torches out in reverse order: Bram's, made last, first."),
            new PredictQuestion(
                """
                // The rack holds 2. This Party's constructor makes a Torch for each hero, with no check first.
                try
                {
                    using Party party = new Party(["Ayla", "Bram", "Cora"]);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine(Rack.Torches);
                """,
                "What is printed?",
                ["The rack is empty., then 0", "The rack is empty., then 2", "Nothing is caught, then 0", "The rack is empty., then 1"],
                0,
                "Ayla's and Bram's torches are taken, then Cora's Lend throws. The constructor never finishes, so there's no party for the using declaration to dispose, and the two torches are lost: that's step 8's bug."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.6.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the rack and a torch",
                Prompt = """
                    Without looking back, start the project from an empty file. Begin with the comment `// The torch that always goes out`, which stays at the top in every step. Then write:

                    - `Rack`, a static class with `Torches` starting at 2 and a private setter. `Lend()` throws `new InvalidOperationException("The rack is empty.")` when there are none, and otherwise takes one. `TakeBack()` puts one back.
                    - `sealed class Torch : IDisposable`. Its constructor takes the holder's name, borrows from the rack, keeps the name in a `Holder` property and prints `HOLDER lights a torch.` `Light(string room)` gives back the text `HOLDER's torch lights the ROOM.` Dispose gives the torch back and prints `HOLDER's torch goes out.`

                    In a using block, Ayla's torch lights the gate: print what Light gives back. Then print the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla's torch lights the gate.
                    Ayla's torch goes out.
                    Torches on the rack: 2
                    ```
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla's torch lights the gate.
                    Ayla's torch goes out.
                    Torches on the rack: 2
                    """,
                MustContain = ["// The torch that always goes out", "sealed class Torch : IDisposable", "using (Torch torch = new Torch(\"Ayla\"))", "throw new InvalidOperationException(\"The rack is empty.\")"],
                MustNotContain = ["rack: 2"],
                Hint = "Lend is a guard clause and then one less torch. Light is one line: an interpolated string. The using block disposes the torch at its closing brace, before the rack is printed.",
                Solution = """
                    // The torch that always goes out
                    using (Torch torch = new Torch("Ayla"))
                    {
                        Console.WriteLine(torch.Light("gate"));
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room) => $"{Holder}'s torch lights the {room}.";

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: out exactly once",
                Prompt = """
                    Make Torch safe: a private flag, a Dispose that gives back only the first time, and a Light that refuses once the torch is disposed.

                    Replace the top-level statements with a test drive. Bram's torch lights the hall, then he disposes it twice, then, in a try block, he tries to light the crypt. Catch the ObjectDisposedException as `ex` and print `Refused: the Torch is out.`, taking the class's name from its ObjectName Then print the rack:

                    ```text
                    Bram lights a torch.
                    Bram's torch lights the hall.
                    Bram's torch goes out.
                    Refused: the Torch is out.
                    Torches on the rack: 2
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    using (Torch torch = new Torch("Ayla"))
                    {
                        Console.WriteLine(torch.Light("gate"));
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room) => $"{Holder}'s torch lights the {room}.";

                        public void Dispose()
                        {
                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                        }
                    }
                    """,
                ExpectedOutput = """
                    Bram lights a torch.
                    Bram's torch lights the hall.
                    Bram's torch goes out.
                    Refused: the Torch is out.
                    Torches on the rack: 2
                    """,
                MustContain = ["// The torch that always goes out", "private bool _disposed;", "ObjectDisposedException.ThrowIf(_disposed, this);", "catch (ObjectDisposedException ex)"],
                MustNotContain = ["rack: 2", "the Torch is"],
                Hint = "Lesson 4.6.4's two guards: a guard clause at the top of Dispose that returns when the flag is set, and ThrowIf at the top of Light. Set the flag at the end of Dispose.",
                Solution = """
                    // The torch that always goes out
                    Torch torch = new Torch("Bram");
                    Console.WriteLine(torch.Light("hall"));
                    torch.Dispose();
                    torch.Dispose();

                    try
                    {
                        Console.WriteLine(torch.Light("crypt"));
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"Refused: the {ex.ObjectName} is out.");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the delve",
                Prompt = """
                    Write a static class `Delve`, after Torch, with `public static void Explore(string hero, string[] rooms)`. It takes a torch for the hero with a using declaration, then goes through the rooms in order: in the pit it throws `new InvalidOperationException("The floor gives way in the pit!")`, and anywhere else it prints what the torch's Light gives back.

                    Replace the top-level statements: in a try block, Ayla explores the gate, the hall, the pit and the vault. Catch the InvalidOperationException as `ex` and print `The delve ends: ` and its Message. Then print the rack:

                    ```text
                    Ayla lights a torch.
                    Ayla's torch lights the gate.
                    Ayla's torch lights the hall.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    Torch torch = new Torch("Bram");
                    Console.WriteLine(torch.Light("hall"));
                    torch.Dispose();
                    torch.Dispose();

                    try
                    {
                        Console.WriteLine(torch.Light("crypt"));
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"Refused: the {ex.ObjectName} is out.");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Ayla's torch lights the gate.
                    Ayla's torch lights the hall.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    """,
                MustContain = ["// The torch that always goes out", "static class Delve", "using Torch torch = new Torch(hero);", "throw new InvalidOperationException(\"The floor gives way in the pit!\")", "catch (InvalidOperationException ex)"],
                MustNotContain = ["rack: 2"],
                Hint = "Explore needs no try of its own. The using declaration's hidden finally block puts the torch out as the exception leaves, before the catch block at the top runs.",
                Solution = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore("Ayla", ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string hero, string[] rooms)
                        {
                            using Torch torch = new Torch(hero);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(torch.Light(room));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the party",
                Prompt = """
                    A party owns a torch for each hero. Write `sealed class Party : IDisposable`, after Torch:

                    - its constructor takes `string[] heroes` and makes a Torch for each, keeping them in a private `List<Torch>`;
                    - `Search(string room)` refuses once the party is disposed, and otherwise gives back `The party searches the ROOM by the light of N torches.`, with N the number of torches;
                    - Dispose, only the first time, disposes the torches in reverse order.

                    Replace the top-level statements: in a using block, a party of Ayla and Bram searches the hall. Print what Search gives back, then, after the block, the rack:

                    ```text
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    Torches on the rack: 2
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore("Ayla", ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string hero, string[] rooms)
                        {
                            using Torch torch = new Torch(hero);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(torch.Light(room));
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    Torches on the rack: 2
                    """,
                MustContain = ["// The torch that always goes out", "sealed class Party : IDisposable", "List<Torch>", "_torches[i].Dispose();"],
                MustNotContain = ["rack: 2", "2 torches"],
                Hint = "A for loop counting down from _torches.Count - 1 to 0 disposes the last torch first. The party made the torches, so it owns them, and its Dispose is the only one that disposes them.",
                Solution = """
                    // The torch that always goes out
                    using (Party party = new Party(["Ayla", "Bram"]))
                    {
                        Console.WriteLine(party.Search("hall"));
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string hero, string[] rooms)
                        {
                            using Torch torch = new Torch(hero);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(torch.Light(room));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the party delves",
                Prompt = """
                    Change Delve.Explore to take the party's heroes: `public static void Explore(string[] heroes, string[] rooms)`. It makes a Party with a using declaration, and for each room prints what the party's Search gives back, with the pit throwing as before.

                    Replace the top-level statements so Ayla and Bram explore the gate, the hall, the pit and the vault, with the same try and catch as step 3, and the rack printed after:

                    ```text
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the gate by the light of 2 torches.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    using (Party party = new Party(["Ayla", "Bram"]))
                    {
                        Console.WriteLine(party.Search("hall"));
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string hero, string[] rooms)
                        {
                            using Torch torch = new Torch(hero);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(torch.Light(room));
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the gate by the light of 2 torches.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    """,
                MustContain = ["// The torch that always goes out", "public static void Explore(string[] heroes, string[] rooms)", "using Party party = new Party(heroes);"],
                MustNotContain = ["rack: 2"],
                Hint = "Explore makes the party, so Explore owns it. Its using declaration gives every torch back on every path out, the pit's exception included, and the party puts them out last made, first.",
                Solution = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: tests for the torch",
                Prompt = """
                    Add `using Xunit;` under the comment, and a test class `TorchTests` after Delve. Its setup makes a torch for Ayla in a field, and its teardown disposes it. Four facts:

                    - `A_torch_comes_from_the_rack`: the rack holds 1.
                    - `A_torch_lights_a_room`: lighting the hall gives back `Ayla's torch lights the hall.`
                    - `Putting_it_out_twice_gives_back_one_torch`: dispose it twice, and the rack holds 2.
                    - `A_torch_that_is_out_refuses_to_light`: dispose it, and lighting the hall throws an ObjectDisposedException.

                    Now the file has tests, so the checks run them, as the Test button does. The Run button still runs the delve. The report:

                    ```text
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    """,
                MustContain = ["// The torch that always goes out", "using Xunit;", "public class TorchTests : IDisposable", "Assert.Throws<ObjectDisposedException>"],
                Hint = "The teardown's Dispose comes after each test's own, and Torch's guard clause makes it harmless. Without teardown, the second test's setup would find the rack one short.",
                Solution = """
                    // The torch that always goes out
                    using Xunit;

                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch("Ayla");

                        [Fact]
                        public void A_torch_comes_from_the_rack()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_lights_a_room()
                        {
                            Assert.Equal("Ayla's torch lights the hall.", _torch.Light("hall"));
                        }

                        [Fact]
                        public void Putting_it_out_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: tests for the party and the delve",
                Prompt = """
                    Add two more test classes after TorchTests:

                    - `PartyTests`. Its setup makes a party of Ayla and Bram, and its teardown disposes it. `A_party_takes_a_torch_each`: the rack holds 0. `A_full_rack_refuses_another_hero`: making a party of Cora throws an InvalidOperationException. `Disposing_the_party_returns_every_torch`: dispose the party, and the rack holds 2.
                    - `DelveTests`, with no setup or teardown, because Delve owns its party. `A_pit_still_puts_every_torch_out`: exploring the hall and the pit with Ayla and Bram throws an InvalidOperationException, and afterwards the rack holds 2.

                    The report:

                    ```text
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_full_rack_refuses_another_hero
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    Passed: DelveTests.A_pit_still_puts_every_torch_out
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    using Xunit;

                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch("Ayla");

                        [Fact]
                        public void A_torch_comes_from_the_rack()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_lights_a_room()
                        {
                            Assert.Equal("Ayla's torch lights the hall.", _torch.Light("hall"));
                        }

                        [Fact]
                        public void Putting_it_out_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_full_rack_refuses_another_hero
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    Passed: DelveTests.A_pit_still_puts_every_torch_out
                    """,
                MustContain = ["// The torch that always goes out", "public class PartyTests : IDisposable", "public class DelveTests", "_party.Dispose();"],
                Hint = "Assert.Throws takes a lambda, such as () => new Party([\"Cora\"]). DelveTests needs no teardown: if Explore gives every torch back there's nothing left to tidy, and if it doesn't, that's the bug the test is there to catch.",
                Solution = """
                    // The torch that always goes out
                    using Xunit;

                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch("Ayla");

                        [Fact]
                        public void A_torch_comes_from_the_rack()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_lights_a_room()
                        {
                            Assert.Equal("Ayla's torch lights the hall.", _torch.Light("hall"));
                        }

                        [Fact]
                        public void Putting_it_out_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }

                    public class PartyTests : IDisposable
                    {
                        private readonly Party _party = new Party(["Ayla", "Bram"]);

                        [Fact]
                        public void A_party_takes_a_torch_each()
                        {
                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void A_full_rack_refuses_another_hero()
                        {
                            Assert.Throws<InvalidOperationException>(() => new Party(["Cora"]));
                        }

                        [Fact]
                        public void Disposing_the_party_returns_every_torch()
                        {
                            _party.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        public void Dispose()
                        {
                            _party.Dispose();
                        }
                    }

                    public class DelveTests
                    {
                        [Fact]
                        public void A_pit_still_puts_every_torch_out()
                        {
                            Assert.Throws<InvalidOperationException>(() => Delve.Explore(["Ayla", "Bram"], ["hall", "pit"]));

                            Assert.Equal(2, Rack.Torches);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.6.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the bug report",
                Prompt = """
                    A tester writes: "Three of us came to the gate when the rack held two. We were turned away, which is right, but afterwards the rack was two torches short, and nobody could get one." Party's constructor took Ayla's and Bram's torches before Cora's Lend threw, and a constructor that throws hands back no object, so nothing could dispose them.

                    Write the regression test first, in a new class `GateTests` after DelveTests, with no setup. `A_refused_party_takes_no_torches` checks that making a party of Ayla, Bram and Cora throws an InvalidOperationException, and then that the rack holds 2. Run it, and see it fail: the rack holds 0. Then make Party fail fast: before taking anything, if there are more heroes than torches on the rack, throw `new InvalidOperationException("Not enough torches for the party.")`. Run everything. The finished project's report:

                    ```text
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_full_rack_refuses_another_hero
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    Passed: DelveTests.A_pit_still_puts_every_torch_out
                    Passed: GateTests.A_refused_party_takes_no_torches
                    ```
                    """,
                StarterCode = """
                    // The torch that always goes out
                    using Xunit;

                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch("Ayla");

                        [Fact]
                        public void A_torch_comes_from_the_rack()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_lights_a_room()
                        {
                            Assert.Equal("Ayla's torch lights the hall.", _torch.Light("hall"));
                        }

                        [Fact]
                        public void Putting_it_out_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }

                    public class PartyTests : IDisposable
                    {
                        private readonly Party _party = new Party(["Ayla", "Bram"]);

                        [Fact]
                        public void A_party_takes_a_torch_each()
                        {
                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void A_full_rack_refuses_another_hero()
                        {
                            Assert.Throws<InvalidOperationException>(() => new Party(["Cora"]));
                        }

                        [Fact]
                        public void Disposing_the_party_returns_every_torch()
                        {
                            _party.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        public void Dispose()
                        {
                            _party.Dispose();
                        }
                    }

                    public class DelveTests
                    {
                        [Fact]
                        public void A_pit_still_puts_every_torch_out()
                        {
                            Assert.Throws<InvalidOperationException>(() => Delve.Explore(["Ayla", "Bram"], ["hall", "pit"]));

                            Assert.Equal(2, Rack.Torches);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.A_torch_comes_from_the_rack
                    Passed: TorchTests.A_torch_lights_a_room
                    Passed: TorchTests.Putting_it_out_twice_gives_back_one_torch
                    Passed: TorchTests.A_torch_that_is_out_refuses_to_light
                    Passed: PartyTests.A_party_takes_a_torch_each
                    Passed: PartyTests.A_full_rack_refuses_another_hero
                    Passed: PartyTests.Disposing_the_party_returns_every_torch
                    Passed: DelveTests.A_pit_still_puts_every_torch_out
                    Passed: GateTests.A_refused_party_takes_no_torches
                    """,
                MustContain = ["// The torch that always goes out", "public class GateTests", "throw new InvalidOperationException(\"Not enough torches for the party.\")"],
                Hint = "Compare heroes.Length with Rack.Torches at the very top of the constructor, so the throw happens while nothing has been taken. GateTests has no setup because PartyTests' setup takes every torch, and this test needs a full rack.",
                Solution = """
                    // The torch that always goes out
                    using Xunit;

                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            if (heroes.Length > Rack.Torches)
                            {
                                throw new InvalidOperationException("Not enough torches for the party.");
                            }

                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }

                    public class TorchTests : IDisposable
                    {
                        private readonly Torch _torch = new Torch("Ayla");

                        [Fact]
                        public void A_torch_comes_from_the_rack()
                        {
                            Assert.Equal(1, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_lights_a_room()
                        {
                            Assert.Equal("Ayla's torch lights the hall.", _torch.Light("hall"));
                        }

                        [Fact]
                        public void Putting_it_out_twice_gives_back_one_torch()
                        {
                            _torch.Dispose();
                            _torch.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        [Fact]
                        public void A_torch_that_is_out_refuses_to_light()
                        {
                            _torch.Dispose();

                            Assert.Throws<ObjectDisposedException>(() => _torch.Light("hall"));
                        }

                        public void Dispose()
                        {
                            _torch.Dispose();
                        }
                    }

                    public class PartyTests : IDisposable
                    {
                        private readonly Party _party = new Party(["Ayla", "Bram"]);

                        [Fact]
                        public void A_party_takes_a_torch_each()
                        {
                            Assert.Equal(0, Rack.Torches);
                        }

                        [Fact]
                        public void A_full_rack_refuses_another_hero()
                        {
                            Assert.Throws<InvalidOperationException>(() => new Party(["Cora"]));
                        }

                        [Fact]
                        public void Disposing_the_party_returns_every_torch()
                        {
                            _party.Dispose();

                            Assert.Equal(2, Rack.Torches);
                        }

                        public void Dispose()
                        {
                            _party.Dispose();
                        }
                    }

                    public class DelveTests
                    {
                        [Fact]
                        public void A_pit_still_puts_every_torch_out()
                        {
                            Assert.Throws<InvalidOperationException>(() => Delve.Explore(["Ayla", "Bram"], ["hall", "pit"]));

                            Assert.Equal(2, Rack.Torches);
                        }
                    }

                    public class GateTests
                    {
                        [Fact]
                        public void A_refused_party_takes_no_torches()
                        {
                            Assert.Throws<InvalidOperationException>(() => new Party(["Ayla", "Bram", "Cora"]));

                            Assert.Equal(2, Rack.Torches);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.6.8.d1",
                Prompt = """
                    This is step 5's program, but someone rewrote Explore without a using declaration, disposing the party on its last line instead. The pit's exception skips that line, so no torch goes out, and the rack ends with `Torches on the rack: 0`. Fix Explore so every torch goes back, however the delve ends:

                    ```text
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the gate by the light of 2 torches.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    ```
                    """,
                BrokenCode = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }

                            party.Dispose();
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lights a torch.
                    Bram lights a torch.
                    The party searches the gate by the light of 2 torches.
                    The party searches the hall by the light of 2 torches.
                    Bram's torch goes out.
                    Ayla's torch goes out.
                    The delve ends: The floor gives way in the pit!
                    Torches on the rack: 2
                    """,
                Hint = "A line at the end of a method is skipped by any exception that leaves it. What disposes for you, however a block is left?",
                Solution = """
                    // The torch that always goes out
                    try
                    {
                        Delve.Explore(["Ayla", "Bram"], ["gate", "hall", "pit", "vault"]);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"The delve ends: {ex.Message}");
                    }

                    Console.WriteLine($"Torches on the rack: {Rack.Torches}");

                    static class Rack
                    {
                        public static int Torches { get; private set; } = 2;

                        public static void Lend()
                        {
                            if (Torches == 0)
                            {
                                throw new InvalidOperationException("The rack is empty.");
                            }

                            Torches--;
                        }

                        public static void TakeBack() => Torches++;
                    }

                    sealed class Torch : IDisposable
                    {
                        private bool _disposed;

                        public Torch(string holder)
                        {
                            Rack.Lend();
                            Holder = holder;
                            Console.WriteLine($"{Holder} lights a torch.");
                        }

                        public string Holder { get; }

                        public string Light(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"{Holder}'s torch lights the {room}.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            Rack.TakeBack();
                            Console.WriteLine($"{Holder}'s torch goes out.");
                            _disposed = true;
                        }
                    }

                    sealed class Party : IDisposable
                    {
                        private readonly List<Torch> _torches = [];
                        private bool _disposed;

                        public Party(string[] heroes)
                        {
                            foreach (string hero in heroes)
                            {
                                _torches.Add(new Torch(hero));
                            }
                        }

                        public string Search(string room)
                        {
                            ObjectDisposedException.ThrowIf(_disposed, this);
                            return $"The party searches the {room} by the light of {_torches.Count} torches.";
                        }

                        public void Dispose()
                        {
                            if (_disposed)
                            {
                                return;
                            }

                            for (int i = _torches.Count - 1; i >= 0; i--)
                            {
                                _torches[i].Dispose();
                            }

                            _disposed = true;
                        }
                    }

                    static class Delve
                    {
                        public static void Explore(string[] heroes, string[] rooms)
                        {
                            using Party party = new Party(heroes);
                            foreach (string room in rooms)
                            {
                                if (room == "pit")
                                {
                                    throw new InvalidOperationException("The floor gives way in the pit!");
                                }

                                Console.WriteLine(party.Search(room));
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are Torch and Party sealed, with a plain Dispose instead of the dispose pattern?",
                null,
                ["Nothing derives from them, so there's no derived class to share Dispose with", "Sealed classes can't use the dispose pattern's bool", "The dispose pattern only works with finalizers", "So that Dispose can be called more than once"],
                0,
                "The dispose pattern exists so derived classes can tidy their own parts. A sealed class can't have any, so lesson 4.6.4's plain, safe Dispose is all it needs."),
            new QuizQuestion(
                "Why does neither Torch nor Party need a finalizer?",
                null,
                ["Neither holds a raw handle: the rack's count is ordinary memory, and a real handle would come in a SafeHandle", "Because they're used with using statements", "Because sealed classes can't have finalizers", "Because finalizers only work in tests"],
                0,
                "A finalizer is a safety net for a raw unmanaged resource held directly. These classes hold no such thing, and in real code the handle would be wrapped in a class that brings its own finalizer."),
            new QuizQuestion(
                "In Delve.Explore, who disposes the party?",
                null,
                ["Explore itself, with a using declaration, because it made the party", "The caller, in its catch block", "The garbage collector", "Each Torch, as it goes out"],
                0,
                "The code that makes an object owns it. Explore makes the party, so its using declaration gives every torch back however Explore is left."),
            new QuizQuestion(
                "Why does step 8's regression test go in GateTests, with no setup, rather than in PartyTests?",
                null,
                ["PartyTests' setup takes every torch, so a refused party there couldn't show whether it took any", "Test classes can only hold three tests", "GateTests runs faster", "A regression test can't use teardown"],
                0,
                "The bug only shows when the rack is full and a party too big for it is refused. PartyTests always starts with an empty rack."),
            new QuizQuestion(
                "A constructor takes two torches from the rack, then throws. What happens to the two torches?",
                null,
                ["They're lost: the constructor hands back no object, so nothing can dispose them", "The using statement gives them back", "The garbage collector gives them back", "They're given back when the program ends"],
                0,
                "With no object, there's nothing to call Dispose on. A constructor that borrows several things should check first, or catch, give back what it took, and rethrow."),
        ],
        RecapCards =
        [
            new RecapCard("4.6.8.c1", "How do you plan a program that borrows resources?", "Map who owns what, make every owner disposable, and dispose each owner where it's made, with using wherever you can."),
            new RecapCard("4.6.8.c2", "What four promises does a resource class make?", "It gives back what it took, gives back only once, refuses to work afterwards, and gives back on every path, exceptions included."),
            new RecapCard("4.6.8.c3", "Why should a constructor that borrows several things check first?", "If it throws halfway, it hands back no object, so nothing can dispose what it already took."),
        ],
    };
}
