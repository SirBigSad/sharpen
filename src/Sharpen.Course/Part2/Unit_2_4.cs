namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.4, Constructors: getting objects ready as they're made, with parameters, several constructors, chaining,
/// object initializers, required members and primary constructors, for someone who has just met properties in unit 2.3.
/// Until unit 2.5 explains references and null, objects aren't stored inside other objects or shared between variables,
/// and string members get their values from a constructor, a starting value or required.
/// </summary>
internal static class Unit_2_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ObjectsReadyToUse(),
        ConstructorParameters(),
        MoreThanOneConstructor(),
        ChainingConstructors(),
        ObjectInitializers(),
        RequiredMembers(),
        PrimaryConstructors(),
        ProjectTheCharacterCreator(),
    ];

    private static LessonContent ObjectsReadyToUse() => new()
    {
        LessonId = "2.4.1",
        Concept = """
            So far, every object starts the same way. new makes it, and each field gets the starting value written beside it. Anything more has to be done by the code that made the object, after new. In lesson 2.1.9, every hero had to call Rest() once she was set up, or she set out on 0 health. Forget that line once, and the bug is in the game.

            A **constructor** is a special method that runs when new makes an object. Its job is to give the object a good starting state, so it's ready to use the moment new hands it back. Nobody has to remember an extra step, because new does it every time.

            Think of an inn. Before a guest arrives, the staff make the bed, light the fire and fill the jug. The guest doesn't ask for any of it: they walk into a room that's ready. A constructor is the staff getting the room ready.

            **A class with a constructor:**

            ```
            var wolf = new Wolf();
            wolf.Describe();

            class Wolf
            {
                private readonly int _maxHealth = 40;
                private int _health;

                public Wolf()
                {
                    _health = _maxHealth;
                }

                public void Describe()
                {
                    Console.WriteLine($"Wolf: {_health}/{_maxHealth} health");
                }
            }
            ```

            ```text
            Wolf: 40/40 health
            ```

            **Piece by piece:**

            - `public Wolf()` starts the constructor. Its name is exactly the class's name, which is how C# knows it's the constructor and not an ordinary method.
            - There's no return type, not even void. new hands back the object; the constructor only gets it ready.
            - `public` lets code outside the class make wolves.
            - The brackets are empty, so this constructor takes nothing. The next lesson puts parameters in them.
            - The body is the set-up. Here it fills the wolf's health from its maximum. Lesson 2.2.4 showed that a starting value can't do that: `private int _health = _maxHealth;` is CS0236. In a constructor, it's fine.
            - `_health` has no starting value of its own, because the constructor always gives it one.

            **When it runs.** `new Wolf()` does three things, in order. It makes the object and gives every field its starting value, or its default value if it has none. Then it runs the constructor's body. Only then does it hand the object back. So when the body runs, `_maxHealth` is already 40, and when your code gets the wolf, its health is already full.

            You never call a constructor by its name. new calls it, exactly once for each object it makes.

            **You've used one all along.** A class with no constructor gets an empty one from C#, public and with no parameters. That's why `new Hero()` has worked since unit 2.1. Write a constructor of your own, and C# doesn't add one.

            **The rules:**

            1. Give the constructor exactly the class's name.
            2. Give it no return type, not even void.
            3. Make it public, so code outside the class can make objects.
            4. Put in its body whatever an object needs before it can be used.
            5. It runs once per object, inside new, after the fields get their starting values.

            **Common mistakes:**

            - Writing void, as in `public void Wolf()`: **CS0542**, 'Wolf': member names cannot be the same as their enclosing type. With void, it's an ordinary method, and no method may share its class's name. Take void out.
            - A name that doesn't match the class, as in `public Wolfe()` or `public wolf()`: **CS1520**, Method must have a return type. C# reads it as a method with its return type missing. Make the name match the class exactly, capital letter included.
            - Leaving out public. A constructor with no access modifier is private, like any member, so `new Wolf()` outside the class is **CS0122**, 'Wolf.Wolf()' is inaccessible due to its protection level.
            """,
        UnderTheHood = """
            In the compiled program, a constructor is a method like any other, with a special name: in the IL (lesson 1.18.1) it's called .ctor, short for constructor. new finds room in memory for the object, calls .ctor on it, and hands the object back once .ctor has finished.

            The starting values you write beside fields aren't kept somewhere else. The compiler copies them into the start of the constructor, in the order the fields are declared, ahead of your own lines. That's why they always come first, and why every object gets fresh ones.

            The empty constructor C# adds to a class with none is a real .ctor too, with nothing in it but the starting values. As soon as you write a constructor yourself, the compiler leaves it out.

            A constructor can do anything a method can: use if and loops, call the class's own methods, print. Keep it to set-up, though. Code that writes new expects a quick, ready object, not a constructor that wanders off and plays a turn of the game.

            You'll meet one exception in Part 5. Unity makes its script objects itself, not with your new, so scripts are set up in other methods that Unity calls. The plain C# classes that hold Emberfall's rules use constructors exactly as here.
            """,
        Examples =
        [
            new WorkedExample(
                "Full health from the start",
                """
                var wolf = new Wolf();
                wolf.Describe();

                class Wolf
                {
                    private readonly int _maxHealth = 40;
                    private int _health;

                    public Wolf()
                    {
                        _health = _maxHealth;
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"Wolf: {_health}/{_maxHealth} health");
                    }
                }
                """,
                """
                This prints `Wolf: 40/40 health`.

                Line 1 runs new. It makes the wolf, gives `_maxHealth` its starting value of 40 and `_health` its default value of 0, and then runs the constructor's body, which copies 40 into `_health`. Only then does the wolf go into the variable, so line 2 finds it at full health.

                The code at the top never mentions health. It can't forget to fill it, because new always does.

                **Try this:** delete the whole constructor, from `public Wolf()` to its closing brace, and run it again. The wolf starts on `0/40`, because nothing fills its health any more.
                """),
            new WorkedExample(
                "When the constructor runs",
                """
                Console.WriteLine("You walk into the clearing.");
                var camp = new Camp();
                Console.WriteLine("You sit by the fire.");
                camp.Describe();

                class Camp
                {
                    private int _logs = 2;

                    public Camp()
                    {
                        Console.WriteLine("Someone has set up camp here.");
                        _logs += 4;
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"Logs on the fire: {_logs}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You walk into the clearing.
                Someone has set up camp here.
                You sit by the fire.
                Logs on the fire: 6
                ```

                The constructor's line comes second, because the constructor runs inside `new Camp()`, on line 2. new makes the camp, gives `_logs` its starting value of 2, then runs the body, which prints and adds 4. Only then does line 3 run.

                The 6 shows the order: the starting value came first, and the constructor added to it.

                **Try this:** add a second camp under the first, with `var other = new Camp();`. The constructor's line appears twice: once for each new.
                """),
            new WorkedExample(
                "Set-up that needs a loop",
                """
                var corridor = new Corridor();
                corridor.Show();

                class Corridor
                {
                    private readonly string[] _rooms = new string[5];

                    public Corridor()
                    {
                        for (int i = 0; i < _rooms.Length; i++)
                        {
                            _rooms[i] = i % 2 == 0 ? "torch" : "dark";
                        }
                    }

                    public void Show()
                    {
                        Console.WriteLine(string.Join(" | ", _rooms));
                    }
                }
                """,
                """
                This prints `torch | dark | torch | dark | torch`.

                The field's starting value makes an array of 5 empty slots. The constructor then fills them with a for loop: even positions get a torch, odd ones are dark. A starting value can only be one expression, but a constructor's body can run as many lines as the set-up needs.

                The array is readonly, so no method can swap it for another array, but its elements can be filled, as lesson 2.2.4 said.

                **Try this:** change the rule so every third room has a torch, with `i % 3 == 0`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("The gate creaks open.");
                var left = new Guard();
                var right = new Guard();
                Console.WriteLine("You may pass.");

                class Guard
                {
                    public Guard()
                    {
                        Console.WriteLine("A guard steps forward.");
                    }
                }
                """,
                "What does this print?",
                ["The gate creaks open. / A guard steps forward. / A guard steps forward. / You may pass.", "The gate creaks open. / You may pass.", "A guard steps forward. / A guard steps forward. / The gate creaks open. / You may pass.", "The gate creaks open. / A guard steps forward. / You may pass."],
                0,
                "The statements run from the top. Each new runs the constructor once, so two guards means the guard's line twice, in between the other two lines."),
            new PredictQuestion(
                """
                var purse = new Purse();
                purse.Show();

                class Purse
                {
                    private int _gold = 10;

                    public Purse()
                    {
                        _gold = 25;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"Gold: {_gold}");
                    }
                }
                """,
                "What does this print?",
                ["Gold: 25", "Gold: 10", "Gold: 35", "Error: _gold is given a value twice"],
                0,
                "The starting value of 10 comes first, then the constructor's body sets 25. The constructor has the last word."),
            new PredictQuestion(
                """
                var chest = new Chest();

                class Chest
                {
                    private int _gold;

                    public void Chest()
                    {
                        _gold = 25;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0542: with void, Chest is an ordinary method, and it can't have its class's name", "It makes a chest with 25 gold", "It makes a chest with 0 gold, because the constructor is never called", "Error CS1520: the constructor has no return type"],
                0,
                "A constructor has no return type at all. Writing void makes it a method, and a method can't share its class's name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Full health from the start",
                Prompt = "This troll starts on 0 health, because nothing fills it, so the program prints `Troll: 0/90 health`. Add a constructor, `public Troll()`, that sets `_health` to `_maxHealth`, so it prints `Troll: 90/90 health`.",
                StarterCode = """
                    var troll = new Troll();
                    troll.Describe();

                    class Troll
                    {
                        private readonly int _maxHealth = 90;
                        private int _health = 0;

                        public void Describe()
                        {
                            Console.WriteLine($"Troll: {_health}/{_maxHealth} health");
                        }
                    }
                    """,
                ExpectedOutput = "Troll: 90/90 health",
                MustContain = ["public Troll()", "_health = _maxHealth;"],
                MustNotContain = ["_health = 90"],
                Hint = "Copy the shape of the Wolf's constructor: public, the class's name, empty brackets, and one line in its body.",
                Solution = """
                    var troll = new Troll();
                    troll.Describe();

                    class Troll
                    {
                        private readonly int _maxHealth = 90;
                        private int _health;

                        public Troll()
                        {
                            _health = _maxHealth;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"Troll: {_health}/{_maxHealth} health");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A lantern, lit as it's made",
                Prompt = """
                    Write a class `Lantern` with a private int field `_oil`, and a constructor that sets `_oil` to 3 and prints `The lantern is lit.`. Give it a public method `Burn` that takes one away from `_oil` and prints what's left. Make a lantern, then burn it once:

                    ```text
                    The lantern is lit.
                    Oil left: 2
                    ```
                    """,
                ExpectedOutput = "The lantern is lit.\nOil left: 2",
                MustContain = ["public Lantern()", "private int _oil"],
                MustNotContain = ["Oil left: 2"],
                Hint = "The constructor has two lines: one sets the field, the other prints. Burn uses -- and then a $ string.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn();

                    class Lantern
                    {
                        private int _oil;

                        public Lantern()
                        {
                            _oil = 3;
                            Console.WriteLine("The lantern is lit.");
                        }

                        public void Burn()
                        {
                            _oil--;
                            Console.WriteLine($"Oil left: {_oil}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Two torches",
                Prompt = """
                    Write a class `Torch` whose constructor sets a private field `_hours` to 4 and prints `A torch flares into life.`. Give it a public method `Burn` that takes a number of hours, takes them away from `_hours`, and prints how many are left. Make two torches, then burn the first for 1 hour and the second for 3:

                    ```text
                    A torch flares into life.
                    A torch flares into life.
                    Hours left: 3
                    Hours left: 1
                    ```

                    Each new runs the constructor once, so the first line appears twice.
                    """,
                ExpectedOutput = "A torch flares into life.\nA torch flares into life.\nHours left: 3\nHours left: 1",
                MustContain = ["public Torch()", "new Torch()"],
                MustNotContain = ["Hours left: 3", "Hours left: 1"],
                Hint = "Make both torches first, each with its own variable and its own new. Then call Burn on each, with 1 and then 3.",
                Solution = """
                    var first = new Torch();
                    var second = new Torch();
                    first.Burn(1);
                    second.Burn(3);

                    class Torch
                    {
                        private int _hours;

                        public Torch()
                        {
                            _hours = 4;
                            Console.WriteLine("A torch flares into life.");
                        }

                        public void Burn(int hours)
                        {
                            _hours -= hours;
                            Console.WriteLine($"Hours left: {_hours}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "No more forgetting to rest",
                Prompt = "In lesson 2.1.9, every hero had to call Rest() after being made, or she started on 0 health. This hero was never rested, so the program prints `Health: 0/132`. Add a constructor that calls `Rest()`, so every new hero starts at full health and the program prints `Health: 132/132`. Don't change the code at the top.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Describe();

                    class Hero
                    {
                        private readonly int _level = 3;
                        private readonly int _vigour = 4;
                        private int _health;

                        public void Rest()
                        {
                            _health = MaxHealth();
                        }

                        public int MaxHealth() => 50 + _level * 14 + _vigour * 10;

                        public void Describe()
                        {
                            Console.WriteLine($"Health: {_health}/{MaxHealth()}");
                        }
                    }
                    """,
                ExpectedOutput = "Health: 132/132",
                MustContain = ["public Hero()", "Rest();"],
                MustNotContain = ["hero.Rest()"],
                Hint = "A constructor can call the class's own methods by name, just like any other method in the class.",
                Solution = """
                    var hero = new Hero();
                    hero.Describe();

                    class Hero
                    {
                        private readonly int _level = 3;
                        private readonly int _vigour = 4;
                        private int _health;

                        public Hero()
                        {
                            Rest();
                        }

                        public void Rest()
                        {
                            _health = MaxHealth();
                        }

                        public int MaxHealth() => 50 + _level * 14 + _vigour * 10;

                        public void Describe()
                        {
                            Console.WriteLine($"Health: {_health}/{MaxHealth()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quiver",
                Prompt = """
                    Without looking back, write a class `Quiver` with a private readonly field `_capacity` of 12, and a private field `_arrows`, which a constructor fills from `_capacity`. Give it a public method `Show`, which prints the arrows and the capacity, and a public method `Shoot`, which takes one arrow and prints `Twang!` and the count. Make a quiver, show it, then shoot twice:

                    ```text
                    Arrows: 12/12
                    Twang! Arrows: 11/12
                    Twang! Arrows: 10/12
                    ```
                    """,
                ExpectedOutput = "Arrows: 12/12\nTwang! Arrows: 11/12\nTwang! Arrows: 10/12",
                MustContain = ["public Quiver()", "private readonly int _capacity", "_arrows = _capacity;"],
                MustNotContain = ["_arrows = 12", "11/12"],
                Hint = "The readonly field gets 12 as its starting value. The constructor's one line copies it into _arrows, which a starting value couldn't do.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Show();
                    quiver.Shoot();
                    quiver.Shoot();

                    class Quiver
                    {
                        private readonly int _capacity = 12;
                        private int _arrows;

                        public Quiver()
                        {
                            _arrows = _capacity;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Arrows: {_arrows}/{_capacity}");
                        }

                        public void Shoot()
                        {
                            _arrows--;
                            Console.WriteLine($"Twang! Arrows: {_arrows}/{_capacity}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A dungeon built by a loop",
                Prompt = """
                    Write a class `Dungeon` with a private readonly field `_rooms`, a string array of 6 slots. Its constructor fills the rooms with a for loop: counting the rooms from 1, every third room is a `trap` and the others are `safe`. Give it a public method `Map` that prints each room with its number. Make a dungeon and print its map:

                    ```text
                    Room 1: safe
                    Room 2: safe
                    Room 3: trap
                    Room 4: safe
                    Room 5: safe
                    Room 6: trap
                    ```
                    """,
                ExpectedOutput = "Room 1: safe\nRoom 2: safe\nRoom 3: trap\nRoom 4: safe\nRoom 5: safe\nRoom 6: trap",
                MustContain = ["public Dungeon()", "private readonly string[] _rooms"],
                MustNotContain = ["Room 3: trap"],
                Hint = "Position i holds room number i + 1. A room is a trap when its number % 3 is 0, and ?: picks the word.",
                Solution = """
                    var dungeon = new Dungeon();
                    dungeon.Map();

                    class Dungeon
                    {
                        private readonly string[] _rooms = new string[6];

                        public Dungeon()
                        {
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                int number = i + 1;
                                _rooms[i] = number % 3 == 0 ? "trap" : "safe";
                            }
                        }

                        public void Map()
                        {
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                Console.WriteLine($"Room {i + 1}: {_rooms[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The world clock",
                Prompt = """
                    Emberfall's world clock decides the season. Write an enum `Season` with `Spring`, `Summer`, `Autumn` and `Winter`, and a class `WorldClock` with two private readonly fields: `_day`, which starts at 200, and `_season`, which the constructor works out from `_day` with a switch expression. Days up to 90 are Spring, up to 180 Summer, up to 270 Autumn, and the rest Winter. Give it a public method `Describe`. Make a clock and describe it:

                    ```text
                    Day 200: Autumn
                    ```

                    A starting value can't work out `_season`, because it would read another field: that's CS0236. The constructor can.
                    """,
                ExpectedOutput = "Day 200: Autumn",
                MustContain = ["public WorldClock()", "private readonly Season _season", "switch"],
                MustNotContain = ["\"Day 200", ": Autumn"],
                Hint = "The switch expression's arms can use patterns such as <= 90 (lesson 1.12.3), tried from the top. Put the enum after the class.",
                Solution = """
                    var clock = new WorldClock();
                    clock.Describe();

                    class WorldClock
                    {
                        private readonly int _day = 200;
                        private readonly Season _season;

                        public WorldClock()
                        {
                            _season = _day switch
                            {
                                <= 90 => Season.Spring,
                                <= 180 => Season.Summer,
                                <= 270 => Season.Autumn,
                                _ => Season.Winter,
                            };
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"Day {_day}: {_season}");
                        }
                    }

                    enum Season
                    {
                        Spring,
                        Summer,
                        Autumn,
                        Winter,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The campfire",
                Prompt = """
                    Write a class `Campfire` that keeps the rule 0 <= warmth <= the maximum. It has:

                    - a private readonly field `_maxWarmth` of 5, and a private field `_warmth`;
                    - a constructor that fills `_warmth` to the maximum, prints `You strike a spark. The fire catches.` and then shows the fire;
                    - a public method `Wait`, which takes a number of hours, lowers the warmth by that much but never below 0, and shows the fire;
                    - a public method `Tend`, which prints `The fire is out. You need a new spark.` if the warmth is 0, and otherwise adds 1, never going above the maximum, and shows the fire;
                    - a private method `Show`, which prints the warmth, the maximum and a word for the fire: `blazing` at the maximum, `out` at 0, `embers` at 1, and `warm` otherwise.

                    Make a campfire, wait 2 hours, tend it, wait 5 hours and tend it again:

                    ```text
                    You strike a spark. The fire catches.
                    Warmth: 5/5 (blazing)
                    Warmth: 3/5 (warm)
                    Warmth: 4/5 (warm)
                    Warmth: 0/5 (out)
                    The fire is out. You need a new spark.
                    ```
                    """,
                ExpectedOutput = "You strike a spark. The fire catches.\nWarmth: 5/5 (blazing)\nWarmth: 3/5 (warm)\nWarmth: 4/5 (warm)\nWarmth: 0/5 (out)\nThe fire is out. You need a new spark.",
                MustContain = ["public Campfire()", "private readonly int _maxWarmth"],
                MustNotContain = ["5/5", "0/5"],
                Hint = "Math.Max and Math.Min keep the rule, as in lesson 2.2.3. A private helper that picks the word, checking the maximum first, keeps Show to one line.",
                Solution = """
                    var fire = new Campfire();
                    fire.Wait(2);
                    fire.Tend();
                    fire.Wait(5);
                    fire.Tend();

                    class Campfire
                    {
                        // Rule: 0 <= _warmth <= _maxWarmth
                        private readonly int _maxWarmth = 5;
                        private int _warmth;

                        public Campfire()
                        {
                            _warmth = _maxWarmth;
                            Console.WriteLine("You strike a spark. The fire catches.");
                            Show();
                        }

                        public void Wait(int hours)
                        {
                            _warmth = Math.Max(_warmth - hours, 0);
                            Show();
                        }

                        public void Tend()
                        {
                            if (_warmth == 0)
                            {
                                Console.WriteLine("The fire is out. You need a new spark.");
                                return;
                            }

                            _warmth = Math.Min(_warmth + 1, _maxWarmth);
                            Show();
                        }

                        private void Show()
                        {
                            Console.WriteLine($"Warmth: {_warmth}/{_maxWarmth} ({Mood()})");
                        }

                        private string Mood()
                        {
                            if (_warmth == _maxWarmth)
                            {
                                return "blazing";
                            }

                            return _warmth switch
                            {
                                0 => "out",
                                1 => "embers",
                                _ => "warm",
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.1.d1",
                Prompt = "This should print `The chest holds 25 gold.`, but Sharpen reports **CS0542**: 'Chest': member names cannot be the same as their enclosing type. The constructor has one word too many. Fix it.",
                BrokenCode = """
                    var chest = new Chest();
                    chest.Open();

                    class Chest
                    {
                        private int _gold;

                        public void Chest()
                        {
                            _gold = 25;
                        }

                        public void Open()
                        {
                            Console.WriteLine($"The chest holds {_gold} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "The chest holds 25 gold.",
                Hint = "A constructor has no return type at all, not even void.",
                Solution = """
                    var chest = new Chest();
                    chest.Open();

                    class Chest
                    {
                        private int _gold;

                        public Chest()
                        {
                            _gold = 25;
                        }

                        public void Open()
                        {
                            Console.WriteLine($"The chest holds {_gold} gold.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.1.d2",
                Prompt = "This should print `Hours of light: 4`, but Sharpen reports **CS1520**: Method must have a return type. The constructor looks right at first glance. Fix it.",
                BrokenCode = """
                    var torch = new Torch();
                    torch.Show();

                    class Torch
                    {
                        private int _hours;

                        public torch()
                        {
                            _hours = 4;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Hours of light: {_hours}");
                        }
                    }
                    """,
                ExpectedOutput = "Hours of light: 4",
                Hint = "C# is case-sensitive. A constructor's name must match its class exactly, or C# thinks it's a method with no return type.",
                Solution = """
                    var torch = new Torch();
                    torch.Show();

                    class Torch
                    {
                        private int _hours;

                        public Torch()
                        {
                            _hours = 4;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Hours of light: {_hours}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a constructor run?",
                null,
                ["Each time new makes an object, before new hands it back", "Once, when the program starts", "Only when you call it by its name", "The first time one of the object's methods is called"],
                0,
                "new calls the constructor once for every object it makes, and the object only comes back once the constructor has finished."),
            new QuizQuestion(
                "Which line starts a constructor for a class called Shield?",
                null,
                ["public Shield()", "public void Shield()", "public Shield Shield()", "public shield()"],
                0,
                "A constructor has the class's exact name and no return type. void or a type in front makes it a method; a small s makes it a different name."),
            new QuizQuestion(
                "How much gold does a new Hero have?",
                """
                class Hero
                {
                    private int _gold = 5;

                    public Hero()
                    {
                        _gold += 10;
                    }

                    public int GetGold() => _gold;
                }
                """,
                ["15", "10", "5", "0"],
                0,
                "The starting value comes first, so _gold is 5 when the constructor's body runs. The body adds 10."),
            new QuizQuestion(
                "A class has no constructor. What does new do with it?",
                null,
                ["It uses the empty public constructor C# adds for you", "It's an error: every class needs a constructor", "It makes the object, but its fields don't get their starting values", "It asks for arguments"],
                0,
                "C# adds an empty constructor with no parameters to any class that has none. That's how new Hero() has always worked."),
            new QuizQuestion(
                "Why can a constructor set _health from _maxHealth, when a starting value can't?",
                null,
                ["The constructor runs after every field has its starting value, so the object is ready to be read", "Constructors are allowed to break the compiler's rules", "Only constructors can read readonly fields", "Starting values run after the constructor"],
                0,
                "A starting value runs while the object is still being made, so it can't read other fields (CS0236). By the time the constructor's body runs, every field has its value."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.1.c1", "What is a constructor?", "A special method that runs when new makes an object, to give it a good starting state."),
            new RecapCard("2.4.1.c2", "How is a constructor written?", "With the class's exact name, no return type, not even void, and usually public: public Wolf() { ... }."),
            new RecapCard("2.4.1.c3", "In what order does new set up an object?", "The fields get their starting values, then the constructor's body runs, then new hands the object back."),
            new RecapCard("2.4.1.c4", "What does C# do for a class with no constructor?", "It adds an empty public one with no parameters, so new Hero() works."),
        ],
    };

    private static LessonContent ConstructorParameters() => new()
    {
        LessonId = "2.4.2",
        Concept = """
            A constructor with empty brackets makes every object the same: every wolf gets 40 health, and every chest the same key. But Ayla and Bram aren't the same hero, and a wolf pup isn't an old grey wolf. Until now, the only way to make objects different was to change them after new, one line at a time, from outside.

            A constructor can have parameters, exactly like a method (lesson 1.7.3). The arguments you put in the brackets after new go into them, and the constructor uses them to set the object up. So `new Hero("Ayla", 12)` makes a hero who is Ayla, with 12 gold, from the moment she exists.

            Think of ordering a sword from a smith. You don't take a standard sword and reshape it yourself. You say how long the blade should be and what name to carve on it, and the smith makes that sword.

            **A constructor with parameters:**

            ```
            var ayla = new Hero("Ayla", 12);
            var bram = new Hero("Bram", 30);
            ayla.Earn(5);
            ayla.Describe();
            bram.Describe();

            class Hero
            {
                private readonly string _name;
                private int _gold;

                public Hero(string name, int gold)
                {
                    _name = name;
                    _gold = gold;
                }

                public void Earn(int amount)
                {
                    _gold += amount;
                }

                public void Describe()
                {
                    Console.WriteLine($"{_name} has {_gold} gold.");
                }
            }
            ```

            ```text
            Ayla has 17 gold.
            Bram has 30 gold.
            ```

            **Piece by piece:**

            - `public Hero(string name, int gold)` is a constructor with two parameters, written the way a method's are.
            - `new Hero("Ayla", 12)` passes two arguments. "Ayla" goes into name and 12 into gold, in order, and then the body runs.
            - `_name = name;` copies the parameter into a field. A parameter only lasts while the constructor runs; the field lasts as long as the object. Keeping what the object needs is the constructor's main job.
            - The parameters are camelCase and the private fields start with an underscore, so `_name = name` can't be mixed up.
            - `_name` is readonly. Before constructors, a readonly field had to be the same for every object. Now each hero gets her own name, fixed from the start.
            - `_name` has no starting value and needs none, because the constructor always gives it one. If a constructor forgets a string field, you get warning **CS8618** again.

            **Read-only properties work the same way.** A property with only get (lesson 2.3.4) can be given its value in a constructor, and after that nothing can change it:

            ```
            class Sword
            {
                public string Name { get; }
                public int Damage { get; }

                public Sword(string name, int damage)
                {
                    Name = name;
                    Damage = damage;
                }
            }
            ```

            Code outside can read `sword.Damage`, but `sword.Damage = 99;` is **CS0200**, Property or indexer 'Sword.Damage' cannot be assigned to -- it is read only.

            **Keep the rules from the first moment.** The constructor is the first code to see the values, so that's where an object's invariants (lesson 2.2.3) start. Fix anything that would break them, so no object is ever made broken:

            ```
            public Hero(string name, int gold)
            {
                string trimmed = name.Trim();
                _name = trimmed == "" ? "Stranger" : trimmed;
                _gold = Math.Max(gold, 0);
            }
            ```

            Unit 4.1 shows the other choice: refusing to make the object at all.

            **new must now pass the arguments.** C# only adds its free empty constructor to a class that has none. Once Hero has this one, `new Hero()` is **CS7036**, There is no argument given that corresponds to the required parameter 'name' of 'Hero.Hero(string, int)'. That's usually what you want: no hero without a name. The next lesson shows how to offer more than one way to make an object.

            **The rules:**

            1. Put parameters in the constructor's brackets, as you would for a method.
            2. Put the arguments in the brackets after new, in the same order.
            3. Copy what the object needs into its fields or properties, because parameters vanish when the constructor ends.
            4. readonly fields and read-only properties can be set here, so each object can have its own fixed facts.
            5. Fix values that would break the class's rules before keeping them.

            **Common mistakes:**

            - An argument missing, as in `new Hero("Ayla")`: **CS7036**, naming the parameter that got nothing.
            - Too many, as in `new Hero("Ayla", 12, 3)`: **CS1729**, 'Hero' does not contain a constructor that takes 3 arguments.
            - Arguments in the wrong order, as in `new Hero(12, "Ayla")`: **CS1503**, Argument 1: cannot convert from 'int' to 'string'.
            - A field with the same name as the parameter, as in `name = name;`. Both names mean the parameter, so the field never changes, and the compiler warns with **CS1717**, Assignment made to same variable; did you mean to assign something else? Start private field names with an underscore, as here.
            """,
        UnderTheHood = """
            When the compiler meets `new Hero("Ayla", 12)`, it looks for a constructor whose parameters fit the arguments, the same way it picks among a method's overloads (lesson 1.13.2). That's settled before the program runs. When it runs, the arguments are worked out first, then new makes the object, the starting values go in, and the constructor runs with its parameters holding the arguments.

            Inside the constructor, the parameters are local variables, like any method's. They're gone when it ends, which is why everything worth keeping is copied into the object.

            The compiler also checks each constructor for the null rules from lesson 2.1.4. It follows the constructor's code to the end, and if a string field or property could still be without a string there, it gives warning CS8618. That's why the message says "when exiting constructor": it's about the moment the constructor finishes.

            Why does C#'s free constructor vanish when you write one? Because writing a constructor says "this is how objects of this class are made". If an empty one were still there as well, any code could make a hero with no name and get round your rules.
            """,
        Examples =
        [
            new WorkedExample(
                "Two heroes, each with her own",
                """
                var ayla = new Hero("Ayla", 12);
                var bram = new Hero("Bram", 30);
                ayla.Earn(5);
                ayla.Describe();
                bram.Describe();

                class Hero
                {
                    private readonly string _name;
                    private int _gold;

                    public Hero(string name, int gold)
                    {
                        _name = name;
                        _gold = gold;
                    }

                    public void Earn(int amount)
                    {
                        _gold += amount;
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{_name} has {_gold} gold.");
                    }
                }
                """,
                """
                This prints `Ayla has 17 gold.` and then `Bram has 30 gold.`

                Each new passes its own arguments, so each hero starts with her own name and gold. Ayla's 12 grows to 17 when she earns 5; Bram's 30 is untouched, because he's a different object.

                Lesson 2.2.1 had to hand the name to ShowGold every time, because the class had nowhere to keep it. Now the hero keeps her own name, from the moment she's made.

                **Try this:** make a third hero, Cole, with 50 gold, and describe him too.
                """),
            new WorkedExample(
                "Read-only properties set as the object is made",
                """
                var blade = new Sword("Emberbrand", 14);
                var dagger = new Sword("Thorn", 6);
                Console.WriteLine($"{blade.Name}: {blade.Damage} damage");
                Console.WriteLine($"{dagger.Name}: {dagger.Damage} damage");

                class Sword
                {
                    public string Name { get; }
                    public int Damage { get; }

                    public Sword(string name, int damage)
                    {
                        Name = name;
                        Damage = damage;
                    }
                }
                """,
                """
                This prints `Emberbrand: 14 damage` and `Thorn: 6 damage`.

                Name and Damage have only get, so code outside can read them but never change them. The constructor is the one place they can be set, and it sets them from its parameters, so each sword has its own.

                Properties are PascalCase and parameters camelCase, so `Name = name` is clear: the property on the left, the parameter on the right.

                **Try this:** add `blade.Damage = 99;` at the end of the statements at the top. Read the error, CS0200, then take the line out.
                """),
            new WorkedExample(
                "Rules kept from the start",
                """
                var stranger = new Hero("   ", -20);
                var bram = new Hero("  Bram ", 30);
                stranger.Describe();
                bram.Describe();

                class Hero
                {
                    // Rules: a hero always has a name, and never less than 0 gold.
                    private readonly string _name;
                    private int _gold;

                    public Hero(string name, int gold)
                    {
                        string trimmed = name.Trim();
                        _name = trimmed == "" ? "Stranger" : trimmed;
                        _gold = Math.Max(gold, 0);
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"{_name} has {_gold} gold.");
                    }
                }
                """,
                """
                This prints `Stranger has 0 gold.` and then `Bram has 30 gold.`

                The first hero is made with a blank name and -20 gold, both of which break the rules in the comment. The constructor fixes them before keeping them: a blank name becomes Stranger, and Math.Max turns -20 into 0. The second hero's name loses its spaces.

                Whatever the code at the top passes in, every hero starts out keeping the rules. Methods that change the hero later keep them too, as in lesson 2.2.3.

                **Try this:** add a rule that names are at most 12 characters, cutting longer ones down with Substring (lesson 1.9.4).
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var tonic = new Potion("Ember Tonic", 40);
                var draught = new Potion("Mint Draught", 15);
                draught.Show();

                class Potion
                {
                    private readonly string _name;
                    private readonly int _heal;

                    public Potion(string name, int heal)
                    {
                        _name = name;
                        _heal = heal;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_name} heals {_heal}.");
                    }
                }
                """,
                "What does this print?",
                ["Mint Draught heals 15.", "Ember Tonic heals 40.", "Mint Draught heals 40.", "Ember Tonic heals 40. and then Mint Draught heals 15."],
                0,
                "Each potion keeps its own fields, set from its own arguments. Only the draught is shown."),
            new PredictQuestion(
                """
                var lantern = new Lantern();

                class Lantern
                {
                    private readonly int _oil;

                    public Lantern(int oil)
                    {
                        _oil = oil;
                    }

                    public int GetOil() => _oil;
                }
                """,
                "What happens when you run this?",
                ["Error CS7036: the only constructor needs an oil argument", "It makes a lantern with 0 oil", "It makes a lantern with C#'s free empty constructor", "Error CS1729: Lantern has no constructors"],
                0,
                "C# only adds its empty constructor to a class with no constructor. Lantern has one, and it needs oil."),
            new PredictQuestion(
                """
                var sword = new Sword(14, "Emberbrand");

                class Sword
                {
                    public string Name { get; }
                    public int Damage { get; }

                    public Sword(string name, int damage)
                    {
                        Name = name;
                        Damage = damage;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS1503: the arguments are in the wrong order, so 14 can't go into name", "It makes Emberbrand, with 14 damage", "It makes a sword called 14", "Error CS1729: no constructor takes 2 arguments"],
                0,
                "Arguments go into parameters by position. The first parameter is a string, and 14 isn't one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Every wolf its own health",
                Prompt = """
                    Every wolf this class makes has 40 health. Change the constructor to `public Wolf(int health)`, so each wolf is made with its own, then make the grey wolf with 40 and the pup with 15:

                    ```text
                    A wolf with 40 health.
                    A wolf with 15 health.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf();
                    var pup = new Wolf();
                    grey.Describe();
                    pup.Describe();

                    class Wolf
                    {
                        private readonly int _health;

                        public Wolf()
                        {
                            _health = 40;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"A wolf with {_health} health.");
                        }
                    }
                    """,
                ExpectedOutput = "A wolf with 40 health.\nA wolf with 15 health.",
                MustContain = ["public Wolf(int health)", "new Wolf(15)"],
                Hint = "Inside the constructor, copy the parameter into the field instead of writing 40. Then each new needs its number in the brackets.",
                Solution = """
                    var grey = new Wolf(40);
                    var pup = new Wolf(15);
                    grey.Describe();
                    pup.Describe();

                    class Wolf
                    {
                        private readonly int _health;

                        public Wolf(int health)
                        {
                            _health = health;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"A wolf with {_health} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Potions from scratch",
                Prompt = """
                    Write a class `Potion` with two private readonly fields, `_name` and `_heal`, set by a constructor that takes a name and an amount of healing. Give it a public method `Show`. Make the Ember Tonic, which heals 40, and the Mint Draught, which heals 15, and show both:

                    ```text
                    Ember Tonic heals 40.
                    Mint Draught heals 15.
                    ```
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 15.",
                MustContain = ["public Potion(string", "private readonly int _heal"],
                MustNotContain = ["heals 40", "heals 15"],
                Hint = "The constructor's parameters are a string and an int. Its body copies each one into its field.",
                Solution = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught", 15);
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Shields with read-only properties",
                Prompt = """
                    Write a class `Shield` with two read-only properties, `Name` and `Armour`, which have only get, and a constructor that sets them. Make an Oak buckler with 4 armour and an Iron kite with 9, and print each from the top of the program, reading the properties:

                    ```text
                    Oak buckler: 4 armour
                    Iron kite: 9 armour
                    ```
                    """,
                ExpectedOutput = "Oak buckler: 4 armour\nIron kite: 9 armour",
                MustContain = ["public Shield(string", "{ get; }"],
                MustNotContain = ["set;", "4 armour", "9 armour"],
                Hint = "Write each property as public, its type, its name and { get; }. The constructor sets them with Name = name; and Armour = armour;.",
                Solution = """
                    var buckler = new Shield("Oak buckler", 4);
                    var kite = new Shield("Iron kite", 9);
                    Console.WriteLine($"{buckler.Name}: {buckler.Armour} armour");
                    Console.WriteLine($"{kite.Name}: {kite.Armour} armour");

                    class Shield
                    {
                        public string Name { get; }
                        public int Armour { get; }

                        public Shield(string name, int armour)
                        {
                            Name = name;
                            Armour = armour;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A quest needs its ID",
                Prompt = "This won't run. Sharpen reports **CS7036**: There is no argument given that corresponds to the required parameter 'title' of 'Quest.Quest(string, string)'. Every quest needs an ID as well as a title. Pass the ID `Z01-Q003` first, so the program prints `Z01-Q003: The Drowned Bell`.",
                StarterCode = """
                    var quest = new Quest("The Drowned Bell");
                    quest.Show();

                    class Quest
                    {
                        private readonly string _id;
                        private readonly string _title;

                        public Quest(string id, string title)
                        {
                            _id = id;
                            _title = title;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_id}: {_title}");
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q003: The Drowned Bell",
                MustContain = ["new Quest(\"Z01-Q003\", \"The Drowned Bell\")"],
                Hint = "Arguments go into parameters in order. The constructor wants the ID first, then the title.",
                Solution = """
                    var quest = new Quest("Z01-Q003", "The Drowned Bell");
                    quest.Show();

                    class Quest
                    {
                        private readonly string _id;
                        private readonly string _title;

                        public Quest(string id, string title)
                        {
                            _id = id;
                            _title = title;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_id}: {_title}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: companions",
                Prompt = """
                    Without looking back, write a class `Companion` with a private readonly `_name` and a private `_loyalty`, both set by a constructor. Give it a public method `Witness`, which takes a change and adds it to the loyalty, and a public method `Describe`. Make Wren with 10 loyalty and Tobin with 5. Wren witnesses a choice worth 5, and Tobin one worth -3. Then describe both:

                    ```text
                    Wren's loyalty: 15
                    Tobin's loyalty: 2
                    ```
                    """,
                ExpectedOutput = "Wren's loyalty: 15\nTobin's loyalty: 2",
                MustContain = ["public Companion(string", "private readonly string _name"],
                MustNotContain = ["loyalty: 15", "loyalty: 2"],
                Hint = "Loyalty changes, so it isn't readonly; the name never does. Witness is one line with +=.",
                Solution = """
                    var wren = new Companion("Wren", 10);
                    var tobin = new Companion("Tobin", 5);
                    wren.Witness(5);
                    tobin.Witness(-3);
                    wren.Describe();
                    tobin.Describe();

                    class Companion
                    {
                        private readonly string _name;
                        private int _loyalty;

                        public Companion(string name, int loyalty)
                        {
                            _name = name;
                            _loyalty = loyalty;
                        }

                        public void Witness(int change)
                        {
                            _loyalty += change;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}'s loyalty: {_loyalty}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tidy items for the shop",
                Prompt = """
                    Items reach the shop from all over, and some arrive untidy. Write a class `Item` whose constructor takes a name and a price and keeps two rules: the name is trimmed, and a blank one becomes `Unknown item`; and a price below 0 becomes 0. Give it a public method `Show`. Make three items, `"  rope "` at 2 gold, `"lantern"` at -5 and `"   "` at 7, and show them:

                    ```text
                    rope: 2 gold
                    lantern: 0 gold
                    Unknown item: 7 gold
                    ```
                    """,
                ExpectedOutput = "rope: 2 gold\nlantern: 0 gold\nUnknown item: 7 gold",
                MustContain = ["public Item(string", "Trim()"],
                MustNotContain = ["\"rope\"", "0 gold"],
                Hint = "Trim the name into a local variable first, then use ?: to choose between it and Unknown item. Math.Max keeps the price at 0 or more.",
                Solution = """
                    var rope = new Item("  rope ", 2);
                    var lantern = new Item("lantern", -5);
                    var mystery = new Item("   ", 7);
                    rope.Show();
                    lantern.Show();
                    mystery.Show();

                    class Item
                    {
                        // Rules: an item always has a name, and its price is never below 0.
                        private readonly string _name;
                        private readonly int _price;

                        public Item(string name, int price)
                        {
                            string trimmed = name.Trim();
                            _name = trimmed == "" ? "Unknown item" : trimmed;
                            _price = Math.Max(price, 0);
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_price} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every chest its own key",
                Prompt = """
                    The chest from lesson 2.2.6 always had the key `ember` and 40 gold. Give Chest a constructor, `public Chest(string key, int gold)`, that sets both readonly fields, and take their starting values away. Make the crypt chest with `ember` and 40 gold, and the tower chest with `bone` and 15. Try `ember` on both, then `bone` on the tower chest:

                    ```text
                    The lid opens. Inside: 40 gold.
                    The key won't turn.
                    The lid opens. Inside: 15 gold.
                    ```
                    """,
                StarterCode = """
                    var crypt = new Chest();
                    var tower = new Chest();
                    Console.WriteLine(crypt.TryKey("ember"));
                    Console.WriteLine(tower.TryKey("ember"));

                    class Chest
                    {
                        private readonly string _key = "ember";
                        private readonly int _gold = 40;

                        public string TryKey(string key)
                        {
                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            return $"The lid opens. Inside: {_gold} gold.";
                        }
                    }
                    """,
                ExpectedOutput = "The lid opens. Inside: 40 gold.\nThe key won't turn.\nThe lid opens. Inside: 15 gold.",
                MustContain = ["public Chest(string key, int gold)", "new Chest(\"bone\", 15)"],
                MustNotContain = ["_key = \"ember\""],
                Hint = "The parameter key and the field _key have different names, so _key = key; is clear. Add a third line at the top that tries bone on the tower chest.",
                Solution = """
                    var crypt = new Chest("ember", 40);
                    var tower = new Chest("bone", 15);
                    Console.WriteLine(crypt.TryKey("ember"));
                    Console.WriteLine(tower.TryKey("ember"));
                    Console.WriteLine(tower.TryKey("bone"));

                    class Chest
                    {
                        private readonly string _key;
                        private readonly int _gold;

                        public Chest(string key, int gold)
                        {
                            _key = key;
                            _gold = gold;
                        }

                        public string TryKey(string key)
                        {
                            if (key != _key)
                            {
                                return "The key won't turn.";
                            }

                            return $"The lid opens. Inside: {_gold} gold.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Foes by level",
                Prompt = """
                    Write a class `Foe` for the wilds near town, where foes are level 1 to 9. Its constructor takes a name and a level, and:

                    - keeps the level between 1 and 9 with Math.Clamp;
                    - works out the maximum health as 30 + level × 10, from the level it kept;
                    - starts the foe at full health.

                    Give it a public method `Describe`, and a public method `TakeHit`, which takes damage, never lets health go below 0, prints the hit, and prints that the foe falls when its health reaches 0. Make a grey wolf at level 2 and a tusked boar at level 12. Describe both, hit the wolf twice for 28, then hit the boar for 20:

                    ```text
                    Grey wolf, level 2: 50/50 health
                    Tusked boar, level 9: 120/120 health
                    Grey wolf takes 28 damage. Health: 22/50
                    Grey wolf takes 28 damage. Health: 0/50
                    Grey wolf falls.
                    Tusked boar takes 20 damage. Health: 100/120
                    ```
                    """,
                ExpectedOutput = "Grey wolf, level 2: 50/50 health\nTusked boar, level 9: 120/120 health\nGrey wolf takes 28 damage. Health: 22/50\nGrey wolf takes 28 damage. Health: 0/50\nGrey wolf falls.\nTusked boar takes 20 damage. Health: 100/120",
                MustContain = ["public Foe(string", "Math.Clamp("],
                MustNotContain = ["120", "50/50"],
                Hint = "Order matters in the constructor: clamp the level first, then work out the maximum from the clamped level, then fill the health from the maximum.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 2);
                    var boar = new Foe("Tusked boar", 12);
                    wolf.Describe();
                    boar.Describe();
                    wolf.TakeHit(28);
                    wolf.TakeHit(28);
                    boar.TakeHit(20);

                    class Foe
                    {
                        // Rules: 1 <= _level <= 9, and 0 <= _health <= _maxHealth.
                        private readonly string _name;
                        private readonly int _level;
                        private readonly int _maxHealth;
                        private int _health;

                        public Foe(string name, int level)
                        {
                            _name = name;
                            _level = Math.Clamp(level, 1, 9);
                            _maxHealth = 30 + _level * 10;
                            _health = _maxHealth;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}, level {_level}: {_health}/{_maxHealth} health");
                        }

                        public void TakeHit(int damage)
                        {
                            _health = Math.Max(_health - damage, 0);
                            Console.WriteLine($"{_name} takes {damage} damage. Health: {_health}/{_maxHealth}");
                            if (_health == 0)
                            {
                                Console.WriteLine($"{_name} falls.");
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
                Id = "2.4.2.d1",
                Prompt = "This should print `Well met, Ayla!`, but it prints `Well met, !`, and Sharpen warns **CS1717**: Assignment made to same variable; did you mean to assign something else? Fix it by naming the field the way private fields are named.",
                BrokenCode = """
                    var hero = new Hero("Ayla");
                    hero.Greet();

                    class Hero
                    {
                        private string name = "";

                        public Hero(string name)
                        {
                            name = name;
                        }

                        public void Greet()
                        {
                            Console.WriteLine($"Well met, {name}!");
                        }
                    }
                    """,
                ExpectedOutput = "Well met, Ayla!",
                Hint = "Inside the constructor, name means the parameter both times. Give the field a different name, starting with an underscore, everywhere it's used.",
                Solution = """
                    var hero = new Hero("Ayla");
                    hero.Greet();

                    class Hero
                    {
                        private readonly string _name;

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public void Greet()
                        {
                            Console.WriteLine($"Well met, {_name}!");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.2.d2",
                Prompt = "This should print `Emberbrand: 14 damage`, but Sharpen reports **CS1503**: Argument 1: cannot convert from 'int' to 'string'. Fix the line that makes the sword.",
                BrokenCode = """
                    var sword = new Sword(14, "Emberbrand");
                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");

                    class Sword
                    {
                        public string Name { get; }
                        public int Damage { get; }

                        public Sword(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                        }
                    }
                    """,
                ExpectedOutput = "Emberbrand: 14 damage",
                Hint = "Arguments go into parameters in order. Which parameter comes first?",
                Solution = """
                    var sword = new Sword("Emberbrand", 14);
                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");

                    class Sword
                    {
                        public string Name { get; }
                        public int Damage { get; }

                        public Sword(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In new Hero(\"Ayla\", 12), where do \"Ayla\" and 12 go?",
                null,
                ["Into the constructor's parameters, in order", "Straight into the fields with the same names", "Into the class's first two fields", "Nowhere, until a method is called"],
                0,
                "Arguments after new go into the constructor's parameters by position, just as with a method. The constructor then decides what to keep."),
            new QuizQuestion(
                "Why does a constructor copy its parameters into fields?",
                null,
                ["A parameter only lasts while the constructor runs; a field lasts as long as the object", "Parameters can't be read inside a constructor", "Fields are quicker to read than parameters", "The compiler won't allow a constructor without fields"],
                0,
                "Parameters are local variables of the constructor. Anything the object needs later has to be kept in the object."),
            new QuizQuestion(
                "The only constructor is public Hero(string name). What does new Hero() do?",
                null,
                ["Error CS7036: there's no argument for name", "It makes a hero with an empty name", "It uses C#'s free empty constructor", "Error CS0542"],
                0,
                "C# only adds its empty constructor to a class with no constructor at all. This one needs a name."),
            new QuizQuestion(
                "Where can a readonly field get its value?",
                null,
                ["In its declaration, or in a constructor", "Anywhere inside its class", "Only in its declaration", "Only from the code at the top of the program"],
                0,
                "readonly allows a value as the object is made: a starting value, or a constructor. After that, nothing can change it."),
            new QuizQuestion(
                "A constructor is given a level of 75, but levels only go up to 60. What should it do?",
                null,
                ["Fix it, for example with Math.Clamp, so the object starts out keeping its rules", "Keep 75: the caller must know best", "Keep 75 and print a warning", "Nothing: the next method that uses the level can fix it"],
                0,
                "The constructor is where an object's rules start. If it keeps a bad value, every method afterwards has to cope with a broken object."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.2.c1", "How do you give each object its own starting values?", "Give the constructor parameters, and pass arguments with new, as in new Hero(\"Ayla\", 12)."),
            new RecapCard("2.4.2.c2", "Where can a readonly field or a read-only property get its value?", "In its declaration, or in a constructor. Nowhere else."),
            new RecapCard("2.4.2.c3", "What happens to C#'s empty constructor once you write one with parameters?", "C# doesn't add it, so new Hero() is CS7036 unless you write an empty one yourself."),
            new RecapCard("2.4.2.c4", "Where should a class first keep its rules?", "In its constructor, fixing bad values before keeping them, so no object is ever made broken."),
        ],
    };

    private static LessonContent MoreThanOneConstructor() => new()
    {
        LessonId = "2.4.3",
        Concept = """
            Some objects are nearly always made the same way, with a detail that's different now and then. The alchemist sells hundreds of ordinary potions, which all heal 25, and the odd strong one. Making everyone write the 25 every time is tiresome, and one day someone types 52.

            A class can have more than one constructor, as long as their parameters are different. It's overloading (lesson 1.13.2), done with constructors: each one is a different way to make the object, and new picks the one whose parameters fit its arguments.

            Think of a tailor. You can ask for a cloak in the usual size, or hand over your measurements. Either way you walk out with a cloak; you've just given different amounts of information.

            **Two constructors:**

            ```
            var tonic = new Potion("Ember Tonic", 40);
            var draught = new Potion("Mint Draught");
            tonic.Show();
            draught.Show();

            class Potion
            {
                private readonly string _name;
                private readonly int _heal;

                public Potion(string name, int heal)
                {
                    _name = name;
                    _heal = heal;
                }

                public Potion(string name)
                {
                    _name = name;
                    _heal = 25;
                }

                public void Show()
                {
                    Console.WriteLine($"{_name} heals {_heal}.");
                }
            }
            ```

            ```text
            Ember Tonic heals 40.
            Mint Draught heals 25.
            ```

            **Piece by piece:**

            - Both constructors are called Potion, because every constructor has its class's name. What tells them apart is their parameters: a string and an int, or just a string.
            - `new Potion("Ember Tonic", 40)` has two arguments, so C# picks the first constructor.
            - `new Potion("Mint Draught")` has one string, so C# picks the second, which sets the usual 25 itself.
            - Each constructor sets every field. Whichever one new picks, the object comes out complete.

            **The same rules as overloads.** Constructors are told apart by their signatures: the types of their parameters, in order. The parameters' names don't count, so `Potion(string name)` and `Potion(string colour)` can't both be in the class.

            **Empty brackets, if you want them.** Once a class has any constructor, C# stops adding its free empty one. If `new Torch()` should still work next to `new Torch(8)`, write the empty one yourself:

            ```
            public Torch()
            {
                _hours = 4;
            }
            ```

            **Overloads or an optional parameter?** One constructor with an optional parameter (lesson 1.7.10), `public Potion(string name, int heal = 25)`, does the same job as the two above. When the only difference is a value that's usually the same, that's simpler, and callers can even name it: `new Potion("Dragon Blood", heal: 60)`. Write separate constructors when the ways of making the object really differ, such as a room made from a name alone, or from a name and an array of exits.

            **Notice the repeat.** Both Potion constructors say `_name = name;`. If every name had to be trimmed one day, you'd have to remember to change both. The next lesson fixes that.

            **The rules:**

            1. A class can have as many constructors as it needs, as long as each has a different signature.
            2. new picks the constructor whose parameters fit its arguments.
            3. Each constructor must leave the object complete: every field set, every rule kept.
            4. If you still want new with empty brackets, write that constructor yourself.
            5. When the only difference is a usual value, prefer one constructor with an optional parameter.

            **Common mistakes:**

            - Two constructors with the same parameter types: **CS0111**, Type 'Potion' already defines a member called 'Potion' with the same parameter types. Remember that the names don't count.
            - A call that no constructor fits: **CS1729** when none takes that many arguments, and usually **CS1503** when one does but an argument's type doesn't fit.
            - A constructor that forgets a field. A number is quietly left at 0, and a string gets warning **CS8618**.
            - An optional parameter before a required one, as in `public Potion(int heal = 25, string name)`: **CS1737**, Optional parameters must appear after all required parameters.
            """,
        UnderTheHood = """
            Every constructor becomes its own .ctor in the compiled program, each with its own parameters, just as overloaded methods are separate methods that share a name. The compiler picks one for each new before the program runs, from the arguments, the way lesson 1.13.2 described.

            The starting values written beside fields are copied into the start of every constructor, so they're set whichever one runs. That makes them a good home for values that are the same however the object is made.

            An optional parameter works differently. There's only one constructor, and when a call leaves the argument out, the compiler writes the default value into the call for you. `new Potion("Mint Draught")` is compiled as if you'd written `new Potion("Mint Draught", 25)`.

            Having both, an optional parameter and another constructor that fits the same call, is allowed, but then a reader needs to know C#'s tie-breaking rules to tell which one runs. Pick one style for each job.
            """,
        Examples =
        [
            new WorkedExample(
                "The usual potion, or a strong one",
                """
                var tonic = new Potion("Ember Tonic", 40);
                var draught = new Potion("Mint Draught");
                tonic.Show();
                draught.Show();

                class Potion
                {
                    private readonly string _name;
                    private readonly int _heal;

                    public Potion(string name, int heal)
                    {
                        _name = name;
                        _heal = heal;
                    }

                    public Potion(string name)
                    {
                        _name = name;
                        _heal = 25;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_name} heals {_heal}.");
                    }
                }
                """,
                """
                This prints `Ember Tonic heals 40.` and then `Mint Draught heals 25.`

                The first new has a string and an int, which only the first constructor fits. The second has just a string, which only the second fits. C# works that out from the arguments; you never say which constructor you mean.

                The second constructor is the shop's usual potion. Code that makes one doesn't need to know that usual means 25.

                **Try this:** make a third potion with `new Potion(40)`, and read the error. No constructor takes just an int.
                """),
            new WorkedExample(
                "Empty brackets, written by hand",
                """
                var torch = new Torch();
                var lamp = new Torch(8);
                torch.Show();
                lamp.Show();

                class Torch
                {
                    private readonly int _hours;

                    public Torch()
                    {
                        _hours = 4;
                    }

                    public Torch(int hours)
                    {
                        _hours = hours;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"This torch burns for {_hours} hours.");
                    }
                }
                """,
                """
                This prints `This torch burns for 4 hours.` and then `This torch burns for 8 hours.`

                `new Torch()` only works because the class has a constructor with empty brackets, written by hand. C# won't add one once there's `Torch(int hours)`.

                **Try this:** delete the empty-bracket constructor and run it. The first line now fails with CS7036, because the only constructor left needs hours.
                """),
            new WorkedExample(
                "One constructor, an optional parameter",
                """
                var tonic = new Potion("Ember Tonic", 40);
                var draught = new Potion("Mint Draught");
                var blood = new Potion("Dragon Blood", heal: 60);
                tonic.Show();
                draught.Show();
                blood.Show();

                class Potion
                {
                    private readonly string _name;
                    private readonly int _heal;

                    public Potion(string name, int heal = 25)
                    {
                        _name = name;
                        _heal = heal;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_name} heals {_heal}.");
                    }
                }
                """,
                """
                This prints `Ember Tonic heals 40.`, `Mint Draught heals 25.` and `Dragon Blood heals 60.`

                There's only one constructor. `heal = 25` makes the second parameter optional, so the Mint Draught can leave it out and gets 25. The Dragon Blood names its argument, `heal: 60`, which reads clearly when a number on its own wouldn't say what it's for.

                **Try this:** change the usual healing to 30. Only the Mint Draught changes, because only it left the argument out.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var kite = new Shield(9);
                var plain = new Shield();
                kite.Show();
                plain.Show();

                class Shield
                {
                    private readonly int _armour;

                    public Shield()
                    {
                        _armour = 3;
                    }

                    public Shield(int armour)
                    {
                        _armour = armour;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"Armour: {_armour}");
                    }
                }
                """,
                "What does this print?",
                ["Armour: 9, then Armour: 3", "Armour: 3, then Armour: 3", "Armour: 9, then Armour: 0", "Error CS0111: two constructors called Shield"],
                0,
                "new Shield(9) fits the constructor that takes an int; new Shield() fits the empty one, which sets 3. Different parameters, so two constructors are fine."),
            new PredictQuestion(
                """
                var banner = new Banner("Ashford");

                class Banner
                {
                    private readonly string _text;

                    public Banner(string town)
                    {
                        _text = $"The {town} banner";
                    }

                    public Banner(string motto)
                    {
                        _text = motto;
                    }

                    public string GetText() => _text;
                }
                """,
                "What happens when you run this?",
                ["Error CS0111: both constructors take one string, and parameter names don't count", "It uses the first constructor, because it comes first", "It uses the constructor whose parameter name fits the argument best", "It makes a banner with empty text"],
                0,
                "A signature is the parameters' types, in order. Both are one string, so the class can't have both."),
            new PredictQuestion(
                """
                var draught = new Potion("Mint Draught");
                draught.Show();

                class Potion
                {
                    private readonly string _name;
                    private readonly int _heal;

                    public Potion(string name, int heal = 25)
                    {
                        _name = name;
                        _heal = heal;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_name} heals {_heal}.");
                    }
                }
                """,
                "What does this print?",
                ["Mint Draught heals 25.", "Mint Draught heals 0.", "Error CS7036: there's no argument for heal", "Error CS1737"],
                0,
                "heal has a default, so the call can leave it out, and the constructor gets 25."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The usual potion",
                Prompt = """
                    This won't run: Sharpen reports **CS7036** for the Mint Draught, because the only constructor needs an amount of healing. Add a second constructor, `public Potion(string name)`, which makes the shop's usual potion, healing 25:

                    ```text
                    Ember Tonic heals 40.
                    Mint Draught heals 25.
                    ```
                    """,
                StarterCode = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught");
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 25.",
                MustContain = ["public Potion(string name)"],
                Hint = "The new constructor sets both fields too: the name from its parameter, and the healing to 25.",
                Solution = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught");
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public Potion(string name)
                        {
                            _name = name;
                            _heal = 25;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Rations, one or many",
                Prompt = """
                    Write a class `Ration` with a private readonly field `_meals` and two constructors: one with empty brackets, which makes a single meal, and one that takes the number of meals. Give it a public method `Show`. Make one ration with `new Ration()` and one with `new Ration(3)`, and show both:

                    ```text
                    Meals: 1
                    Meals: 3
                    ```
                    """,
                ExpectedOutput = "Meals: 1\nMeals: 3",
                MustContain = ["public Ration()", "public Ration(int"],
                MustNotContain = ["Meals: 1", "Meals: 3"],
                Hint = "Copy the Torch example's shape: an empty-bracket constructor that sets the usual value, and one that copies its parameter.",
                Solution = """
                    var snack = new Ration();
                    var pack = new Ration(3);
                    snack.Show();
                    pack.Show();

                    class Ration
                    {
                        private readonly int _meals;

                        public Ration()
                        {
                            _meals = 1;
                        }

                        public Ration(int meals)
                        {
                            _meals = meals;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Meals: {_meals}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "New heroes start at level 1",
                Prompt = """
                    Write a class `Hero` with private readonly fields `_name` and `_level`, and two constructors: `public Hero(string name, int level)`, and `public Hero(string name)`, which starts the hero at level 1. Give it a public method `Describe`. Make Ayla with just a name and Bram at level 4, and describe both:

                    ```text
                    Ayla, level 1
                    Bram, level 4
                    ```
                    """,
                ExpectedOutput = "Ayla, level 1\nBram, level 4",
                MustContain = ["public Hero(string name)", "public Hero(string name, int level)"],
                MustNotContain = ["level 1", "level 4"],
                Hint = "Both constructors set both fields. The one-parameter constructor writes the 1 itself.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram", 4);
                    ayla.Describe();
                    bram.Describe();

                    class Hero
                    {
                        private readonly string _name;
                        private readonly int _level;

                        public Hero(string name, int level)
                        {
                            _name = name;
                            _level = level;
                        }

                        public Hero(string name)
                        {
                            _name = name;
                            _level = 1;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}, level {_level}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "One constructor will do",
                Prompt = """
                    Write a class `Potion` with private readonly fields `_name` and `_heal` and just one constructor, whose second parameter is optional: `int heal = 25`. Give it a public method `Show`. Make the Ember Tonic, healing 40, and the Mint Draught, which leaves the healing out:

                    ```text
                    Ember Tonic heals 40.
                    Mint Draught heals 25.
                    ```
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 25.",
                MustContain = ["int heal = 25"],
                MustNotContain = ["heals 40", "heals 25"],
                Hint = "An optional parameter has = and its usual value after its name, and it comes after the parameters that aren't optional.",
                Solution = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught");
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal = 25)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three shields",
                Prompt = """
                    Without looking back, write a class `Shield` with private readonly fields `_name` and `_armour`, a public method `Show`, and three constructors:

                    - `public Shield()`, which makes a Wooden shield with 3 armour;
                    - `public Shield(string name)`, which gives the shield 5 armour;
                    - `public Shield(string name, int armour)`.

                    Make a shield with each, in that order: the wooden one, an Oak buckler, and an Iron kite with 9 armour. Show all three:

                    ```text
                    Wooden shield: 3 armour
                    Oak buckler: 5 armour
                    Iron kite: 9 armour
                    ```
                    """,
                ExpectedOutput = "Wooden shield: 3 armour\nOak buckler: 5 armour\nIron kite: 9 armour",
                MustContain = ["public Shield()", "public Shield(string name)", "public Shield(string name, int armour)"],
                MustNotContain = ["3 armour", "5 armour", "9 armour"],
                Hint = "Each of the three constructors sets both fields, from its parameters or from the usual values.",
                Solution = """
                    var wooden = new Shield();
                    var buckler = new Shield("Oak buckler");
                    var kite = new Shield("Iron kite", 9);
                    wooden.Show();
                    buckler.Show();
                    kite.Show();

                    class Shield
                    {
                        private readonly string _name;
                        private readonly int _armour;

                        public Shield()
                        {
                            _name = "Wooden shield";
                            _armour = 3;
                        }

                        public Shield(string name)
                        {
                            _name = name;
                            _armour = 5;
                        }

                        public Shield(string name, int armour)
                        {
                            _name = name;
                            _armour = armour;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_armour} armour");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rooms with and without exits",
                Prompt = """
                    Write a class `Room` with private readonly fields `_name` and `_exits`, a string array, and two constructors: `public Room(string name)`, for a room with no way on, which sets `_exits` to an empty array; and `public Room(string name, string[] exits)`. The second keeps a copy of the array, made with `[.. exits]` (lesson 1.15.1), so the code that made the room can't change its exits later. Give it a public method `Describe` that prints the exits joined with commas, or `none`:

                    ```text
                    Cellar. Exits: none
                    Great hall. Exits: north, east, down
                    ```

                    Make the cellar with just its name, and the great hall with the exits `["north", "east", "down"]`.
                    """,
                ExpectedOutput = "Cellar. Exits: none\nGreat hall. Exits: north, east, down",
                MustContain = ["public Room(string name)", "public Room(string name, string[] exits)", "[.. exits]"],
                MustNotContain = ["north, east"],
                Hint = "An empty collection expression, [], makes an empty array. In Describe, check the array's Length, and use string.Join for the rest.",
                Solution = """
                    var cellar = new Room("Cellar");
                    var hall = new Room("Great hall", ["north", "east", "down"]);
                    cellar.Describe();
                    hall.Describe();

                    class Room
                    {
                        private readonly string _name;
                        private readonly string[] _exits;

                        public Room(string name)
                        {
                            _name = name;
                            _exits = [];
                        }

                        public Room(string name, string[] exits)
                        {
                            _name = name;
                            _exits = [.. exits];
                        }

                        public void Describe()
                        {
                            string exits = _exits.Length == 0 ? "none" : string.Join(", ", _exits);
                            Console.WriteLine($"{_name}. Exits: {exits}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The forgotten field",
                Prompt = "Wren was made with just a name, and the program says she's level 0, which no hero should ever be. One of the constructors doesn't leave the object complete. Fix it so a hero made with just a name starts at level 1, and the program prints `Ayla, level 3` and then `Wren, level 1`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 3);
                    var wren = new Hero("Wren");
                    ayla.Describe();
                    wren.Describe();

                    class Hero
                    {
                        private readonly string _name;
                        private readonly int _level;

                        public Hero(string name, int level)
                        {
                            _name = name;
                            _level = level;
                        }

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}, level {_level}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, level 3\nWren, level 1",
                Hint = "A field a constructor doesn't set keeps its default value, which for an int is 0. Which constructor forgets _level?",
                Solution = """
                    var ayla = new Hero("Ayla", 3);
                    var wren = new Hero("Wren");
                    ayla.Describe();
                    wren.Describe();

                    class Hero
                    {
                        private readonly string _name;
                        private readonly int _level;

                        public Hero(string name, int level)
                        {
                            _name = name;
                            _level = level;
                        }

                        public Hero(string name)
                        {
                            _name = name;
                            _level = 1;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}, level {_level}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Packing for the road",
                Prompt = """
                    Write a class `Supply` for a hero's pack, with private readonly fields for its name, its quantity and the weight of each one. It keeps one rule: quantity and weight are always at least 1. It has three constructors:

                    - `public Supply(string name)`: one of them, weighing 1;
                    - `public Supply(string name, int quantity)`: each weighing 1;
                    - `public Supply(string name, int quantity, int weight)`.

                    Give it a public method `TotalWeight`, which returns the quantity times the weight, and a public method `Show`. Pack 4 bread, 2 rope weighing 3 each, a lantern, and 1 tent weighing 8. Show each, then the pack's total weight, and `Too heavy! Leave something behind.` if it's over 15:

                    ```text
                    4 x bread (4 kg)
                    2 x rope (6 kg)
                    1 x lantern (1 kg)
                    1 x tent (8 kg)
                    Pack weight: 19 kg
                    Too heavy! Leave something behind.
                    ```

                    Each constructor has to set every field itself, keeping the rule each time. It's a lot of repeating, and the next lesson shows how to stop it.
                    """,
                ExpectedOutput = "4 x bread (4 kg)\n2 x rope (6 kg)\n1 x lantern (1 kg)\n1 x tent (8 kg)\nPack weight: 19 kg\nToo heavy! Leave something behind.",
                MustContain = ["public Supply(string name)", "public Supply(string name, int quantity)", "public Supply(string name, int quantity, int weight)"],
                MustNotContain = ["19", "4 x bread"],
                Hint = "Math.Max(quantity, 1) keeps the rule. At the top, add up the four TotalWeight() results in an int before printing it.",
                Solution = """
                    var bread = new Supply("bread", 4);
                    var rope = new Supply("rope", 2, 3);
                    var lantern = new Supply("lantern");
                    var tent = new Supply("tent", 1, 8);
                    bread.Show();
                    rope.Show();
                    lantern.Show();
                    tent.Show();

                    int total = bread.TotalWeight() + rope.TotalWeight() + lantern.TotalWeight() + tent.TotalWeight();
                    Console.WriteLine($"Pack weight: {total} kg");
                    if (total > 15)
                    {
                        Console.WriteLine("Too heavy! Leave something behind.");
                    }

                    class Supply
                    {
                        // Rule: _quantity and _weight are always at least 1.
                        private readonly string _name;
                        private readonly int _quantity;
                        private readonly int _weight;

                        public Supply(string name)
                        {
                            _name = name;
                            _quantity = 1;
                            _weight = 1;
                        }

                        public Supply(string name, int quantity)
                        {
                            _name = name;
                            _quantity = Math.Max(quantity, 1);
                            _weight = 1;
                        }

                        public Supply(string name, int quantity, int weight)
                        {
                            _name = name;
                            _quantity = Math.Max(quantity, 1);
                            _weight = Math.Max(weight, 1);
                        }

                        public int TotalWeight() => _quantity * _weight;

                        public void Show()
                        {
                            Console.WriteLine($"{_quantity} x {_name} ({TotalWeight()} kg)");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.3.d1",
                Prompt = """
                    This won't run. Sharpen reports **CS0111**: Type 'Banner' already defines a member called 'Banner' with the same parameter types. The second constructor was meant to take a town and a motto. Fix it so the program prints:

                    ```text
                    The Ashford banner
                    The Ashford banner: Stand fast
                    ```
                    """,
                BrokenCode = """
                    var plain = new Banner("Ashford");
                    var proud = new Banner("Ashford", "Stand fast");
                    plain.Show();
                    proud.Show();

                    class Banner
                    {
                        private readonly string _town;
                        private readonly string _motto;

                        public Banner(string town)
                        {
                            _town = town;
                            _motto = "";
                        }

                        public Banner(string motto)
                        {
                            _town = "Ashford";
                            _motto = motto;
                        }

                        public void Show()
                        {
                            Console.WriteLine(_motto == "" ? $"The {_town} banner" : $"The {_town} banner: {_motto}");
                        }
                    }
                    """,
                ExpectedOutput = "The Ashford banner\nThe Ashford banner: Stand fast",
                Hint = "Parameter names don't tell constructors apart; their types do. Give the second constructor both parameters, and set both fields from them.",
                Solution = """
                    var plain = new Banner("Ashford");
                    var proud = new Banner("Ashford", "Stand fast");
                    plain.Show();
                    proud.Show();

                    class Banner
                    {
                        private readonly string _town;
                        private readonly string _motto;

                        public Banner(string town)
                        {
                            _town = town;
                            _motto = "";
                        }

                        public Banner(string town, string motto)
                        {
                            _town = town;
                            _motto = motto;
                        }

                        public void Show()
                        {
                            Console.WriteLine(_motto == "" ? $"The {_town} banner" : $"The {_town} banner: {_motto}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.3.d2",
                Prompt = "This should print `Mint Draught heals 25.`, but Sharpen reports **CS1737**: Optional parameters must appear after all required parameters. Fix the constructor without changing the line that makes the potion.",
                BrokenCode = """
                    var draught = new Potion("Mint Draught");
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(int heal = 25, string name)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
                ExpectedOutput = "Mint Draught heals 25.",
                Hint = "Parameters that can be left out go last. Swap the two parameters round.",
                Solution = """
                    var draught = new Potion("Mint Draught");
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal = 25)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How does C# choose between a class's constructors?",
                null,
                ["From the arguments after new: it picks the one whose parameters fit", "It always uses the first one in the class", "It uses the one with the most parameters", "It runs all of them, in order"],
                0,
                "Constructors are overloads. The compiler matches the arguments against each constructor's parameters and picks the one that fits."),
            new QuizQuestion(
                "Can a class have both Hero(string name) and Hero(string title)?",
                null,
                ["No: they have the same signature, so it's CS0111", "Yes: their parameter names are different", "Yes, as long as one of them is private", "Only if they set different fields"],
                0,
                "A signature is the parameters' types in order. One string and one string are the same, whatever the parameters are called."),
            new QuizQuestion(
                "A class has only public Torch(int hours). How do you make new Torch() work as well?",
                null,
                ["Write a constructor with empty brackets yourself", "Nothing: C# always adds one", "Give every field a starting value", "Make the existing constructor private"],
                0,
                "C# stops adding its empty constructor as soon as a class has one of its own. If you want it, write it."),
            new QuizQuestion(
                "When is one constructor with an optional parameter better than two constructors?",
                null,
                ["When the only difference is a value that's usually the same", "When the two ways of making the object take different types", "Never: constructors can't have optional parameters", "When the class has more than two fields"],
                0,
                "An optional parameter covers \"usually this value\" with one constructor. Constructors that take different kinds of information are clearer as separate ones."),
            new QuizQuestion(
                "What level does new Hero(\"Wren\") get?",
                """
                class Hero
                {
                    private readonly string _name;
                    private readonly int _level;

                    public Hero(string name, int level)
                    {
                        _name = name;
                        _level = level;
                    }

                    public Hero(string name)
                    {
                        _name = name;
                    }
                }
                """,
                ["0, because that constructor never sets _level", "1", "None: it's an error to leave _level unset", "The same level as the last hero made"],
                0,
                "Only the constructor that new picks runs. This one never sets _level, so it keeps its default value, 0. Every constructor must set every field."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.3.c1", "Can a class have more than one constructor?", "Yes, as long as each has different parameter types. new picks the one that fits its arguments."),
            new RecapCard("2.4.3.c2", "What must every constructor do?", "Leave the object complete: every field set and every rule kept, whichever constructor ran."),
            new RecapCard("2.4.3.c3", "A class has a constructor with parameters. How do you keep new with empty brackets?", "Write a constructor with empty brackets yourself; C# won't add one."),
            new RecapCard("2.4.3.c4", "Two constructors, or one with an optional parameter?", "An optional parameter when only a usual value differs; separate constructors when the ways of making the object really differ."),
        ],
    };

    private static LessonContent ChainingConstructors() => new()
    {
        LessonId = "2.4.4",
        Concept = """
            The last lesson left a repeat. Every constructor sets every field itself, so a rule such as "names are trimmed" has to be written in each one, and a constructor that forgets it makes a broken object. With three constructors, that's three places to keep in step.

            **Constructor chaining** is one constructor calling another, with `: this(...)`, so the shared set-up is written once. The usual pattern: one main constructor, often the one with the most parameters, does all the work and keeps all the rules. Every other constructor chains to it, filling in the values it wasn't given.

            Think of a kitchen with one cook. The waiters take orders in all sorts of ways: the set meal, the meal without onions, the meal exactly as you like it. But every order goes to the same cook, who makes the food the same way every time.

            **A constructor that chains:**

            ```
            var tonic = new Potion("Ember Tonic", 40);
            var draught = new Potion("  Mint Draught ");
            tonic.Show();
            draught.Show();

            class Potion
            {
                private readonly string _name;
                private readonly int _heal;

                public Potion(string name, int heal)
                {
                    _name = name.Trim();
                    _heal = Math.Max(heal, 0);
                }

                public Potion(string name) : this(name, 25)
                {
                }

                public void Show()
                {
                    Console.WriteLine($"{_name} heals {_heal}.");
                }
            }
            ```

            ```text
            Ember Tonic heals 40.
            Mint Draught heals 25.
            ```

            **Piece by piece:**

            - `Potion(string name, int heal)` is the main constructor. The rules live here, and only here: names are trimmed, and healing is never below 0.
            - `: this(name, 25)` comes after the second constructor's brackets and before its body. It means "first, run this class's constructor that fits these arguments". Here, this means a constructor of this same class.
            - The arguments are worked out like any call's: `name` is the second constructor's own parameter, and 25 is the usual healing.
            - The body, `{ }`, is empty, because there's nothing left to do. That's normal for a chaining constructor.
            - The Mint Draught's spaces are trimmed, although its constructor says nothing about trimming. The rule is kept because the work went to the main constructor.

            **Which runs first.** The constructor named in `: this(...)` runs first, all the way through. Then the chaining constructor's own body runs. So a body can add to what the main constructor did, but the main one has always finished first.

            **Chains can be longer.** `Torch()` can chain to `Torch(int hours)`, which chains to `Torch(int hours, string fuel)`. Each step fills in one more usual value, and the work still ends up in one place.

            **The rules:**

            1. Pick one main constructor, usually the one with the most parameters, and put all the set-up and rules there.
            2. Make the others chain to it: `: this(...)` after the brackets, before the body.
            3. Pass the chained constructor every argument it needs: your own parameters, and the usual values for the rest.
            4. The chained constructor runs first, then the chaining one's body.
            5. A constructor can chain to only one other, and only in that place, before its body.

            **Common mistakes:**

            - A constructor that chains to itself, as in `public Camp() : this() { }`: **CS0516**, Constructor 'Camp.Camp()' cannot call itself.
            - Two constructors that chain to each other, so neither ever gets to the work: **CS0768**, which says a constructor cannot call itself through another constructor.
            - Arguments that fit no constructor: the usual **CS1729** or **CS1503**, because `: this(...)` is matched like any call.
            """,
        UnderTheHood = """
            In the compiled program, a chaining constructor's code starts with a call to the other .ctor, passing the arguments, and only then carries on with its own body. That's why the chained one always finishes first.

            Starting values are copied only into constructors that don't chain with `: this(...)`. The main constructor runs them, and the chaining ones reach them through it, so they still run exactly once for each object, whichever constructor new picked.

            readonly fields and read-only properties can be set in any constructor's body, chaining or not, because every constructor runs while the object is being made.

            The compiler checks the chains before the program runs. If they could ever go round in a circle, it refuses with CS0516 or CS0768, so a chain that never ends can't even start.

            You'll meet the same shape in lesson 2.8.4, where `: base(...)` hands the work to a constructor of a different class in a family.
            """,
        Examples =
        [
            new WorkedExample(
                "Every potion through one constructor",
                """
                var tonic = new Potion("Ember Tonic", 40);
                var draught = new Potion("  Mint Draught ");
                tonic.Show();
                draught.Show();

                class Potion
                {
                    private readonly string _name;
                    private readonly int _heal;

                    public Potion(string name, int heal)
                    {
                        _name = name.Trim();
                        _heal = Math.Max(heal, 0);
                    }

                    public Potion(string name) : this(name, 25)
                    {
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_name} heals {_heal}.");
                    }
                }
                """,
                """
                This prints `Ember Tonic heals 40.` and then `Mint Draught heals 25.`

                The Mint Draught is made with one string, so new picks the second constructor. Before its empty body runs, `: this(name, 25)` runs the main constructor with the name and 25. That trims the name, so the spaces are gone.

                Both rules are written once. A third constructor added tomorrow only has to chain to the main one to keep them.

                **Try this:** make a potion with `new Potion("Bad Batch", -10)`. The main constructor's rule turns the healing into 0.
                """),
            new WorkedExample(
                "Which body runs first",
                """
                var camp = new Camp();

                class Camp
                {
                    private readonly int _tents;

                    public Camp(int tents)
                    {
                        _tents = tents;
                        Console.WriteLine($"Pitching {_tents} tents.");
                    }

                    public Camp() : this(2)
                    {
                        Console.WriteLine("A small camp, then.");
                    }
                }
                """,
                """
                This prints `Pitching 2 tents.` and then `A small camp, then.`

                new picks `Camp()`, because there are no arguments. Its `: this(2)` sends 2 to `Camp(int tents)`, whose body runs completely, printing the first line. Only then does the body of `Camp()` run and print the second.

                **Try this:** change the second line at the top to make the camp with `new Camp(5)`. Now only the main constructor runs, so you get one line.
                """),
            new WorkedExample(
                "A chain of three",
                """
                var plain = new Torch();
                var tall = new Torch(6);
                var lamp = new Torch(9, "lamp oil");
                plain.Show();
                tall.Show();
                lamp.Show();

                class Torch
                {
                    private readonly int _hours;
                    private readonly string _fuel;

                    public Torch(int hours, string fuel)
                    {
                        _hours = Math.Max(hours, 1);
                        _fuel = fuel;
                    }

                    public Torch(int hours) : this(hours, "pitch")
                    {
                    }

                    public Torch() : this(4)
                    {
                    }

                    public void Show()
                    {
                        Console.WriteLine($"{_hours} hours of {_fuel}");
                    }
                }
                """,
                """
                This prints `4 hours of pitch`, `6 hours of pitch` and `9 hours of lamp oil`.

                `Torch()` fills in the usual 4 hours and passes them on. `Torch(int hours)` fills in the usual fuel and passes both on. Every torch ends up in `Torch(int hours, string fuel)`, the only constructor that sets fields.

                The order in the file doesn't matter. The main constructor comes first here only because it's the one to read first.

                **Try this:** change the usual fuel to `tallow`. Both of the first two torches change, because the fuel is written in one place.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var gate = new Gate();

                class Gate
                {
                    public Gate(string word)
                    {
                        Console.WriteLine($"The guard says: {word}.");
                    }

                    public Gate() : this("Halt")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                }
                """,
                "What does this print?",
                ["The guard says: Halt. and then The gate swings open.", "The gate swings open. and then The guard says: Halt.", "Only The gate swings open.", "Only The guard says: Halt."],
                0,
                "new picks Gate(), which chains to Gate(string word). The chained constructor runs all the way through first, then the body of Gate()."),
            new PredictQuestion(
                """
                var wren = new Hero("  Wren ");
                wren.Describe();

                class Hero
                {
                    private readonly string _name;
                    private readonly int _level;

                    public Hero(string name, int level)
                    {
                        _name = name.Trim();
                        _level = Math.Clamp(level, 1, 60);
                    }

                    public Hero(string name) : this(name, 0)
                    {
                    }

                    public void Describe()
                    {
                        Console.WriteLine($"[{_name}], level {_level}");
                    }
                }
                """,
                "What does this print?",
                ["[Wren], level 1", "[  Wren ], level 0", "[Wren], level 0", "[  Wren ], level 1"],
                0,
                "The one-string constructor passes the name and 0 to the main constructor, which trims the name and clamps the level up to 1."),
            new PredictQuestion(
                """
                var camp = new Camp();

                class Camp
                {
                    private readonly int _tents;

                    public Camp(int tents)
                    {
                        _tents = tents;
                    }

                    public Camp() : this()
                    {
                    }

                    public int Tents() => _tents;
                }
                """,
                "What happens when you run this?",
                ["Error CS0516: Camp() chains to itself", "It makes a camp with 0 tents", "It runs for ever, chaining again and again", "It makes a camp with C#'s free empty constructor"],
                0,
                "this() with no arguments fits Camp() itself. The compiler spots that the chain could never end and refuses before anything runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Chain the usual potion",
                Prompt = "Both constructors set both fields, so the work is written twice. Change `public Potion(string name)` so it chains to the main constructor with `: this(name, 25)` and has an empty body. The output stays `Ember Tonic heals 40.` and then `Mint Draught heals 25.`",
                StarterCode = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught");
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public Potion(string name)
                        {
                            _name = name;
                            _heal = 25;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 25.",
                MustContain = [": this(name, 25)"],
                Hint = "The chain goes between the constructor's closing bracket and its opening brace. Delete the two lines in its body.",
                Solution = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught");
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        private readonly string _name;
                        private readonly int _heal;

                        public Potion(string name, int heal)
                        {
                            _name = name;
                            _heal = heal;
                        }

                        public Potion(string name) : this(name, 25)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} heals {_heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Torches by the chain",
                Prompt = """
                    Write a class `Torch` with a private readonly field `_hours`, a main constructor that takes the hours, and a constructor with empty brackets that chains to it with `: this(4)`. Give it a public method `Show`. Make one torch with empty brackets and one with 10 hours:

                    ```text
                    This torch burns for 4 hours.
                    This torch burns for 10 hours.
                    ```
                    """,
                ExpectedOutput = "This torch burns for 4 hours.\nThis torch burns for 10 hours.",
                MustContain = [": this(4)", "public Torch(int"],
                MustNotContain = ["for 4 hours", "for 10 hours"],
                Hint = "Only the main constructor sets _hours. The empty-bracket one has : this(4) and an empty body.",
                Solution = """
                    var torch = new Torch();
                    var lamp = new Torch(10);
                    torch.Show();
                    lamp.Show();

                    class Torch
                    {
                        private readonly int _hours;

                        public Torch(int hours)
                        {
                            _hours = hours;
                        }

                        public Torch() : this(4)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"This torch burns for {_hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Heroes, ruled in one place",
                Prompt = """
                    Write a class `Hero` with private readonly fields `_name` and `_level`. Its main constructor takes a name and a level, trims the name, and keeps the level between 1 and 60 with Math.Clamp. A second constructor takes just a name and chains to the main one with `: this(name, 1)`. Give it a public method `Describe`. Make Ayla with just her name, and Bram at level 75:

                    ```text
                    Ayla, level 1
                    Bram, level 60
                    ```
                    """,
                ExpectedOutput = "Ayla, level 1\nBram, level 60",
                MustContain = [": this(name, 1)", "Math.Clamp("],
                MustNotContain = ["level 1", "level 60"],
                Hint = "Both rules go in the main constructor only. Bram's 75 is clamped down to 60 there.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram", 75);
                    ayla.Describe();
                    bram.Describe();

                    class Hero
                    {
                        private readonly string _name;
                        private readonly int _level;

                        public Hero(string name, int level)
                        {
                            _name = name.Trim();
                            _level = Math.Clamp(level, 1, 60);
                        }

                        public Hero(string name) : this(name, 1)
                        {
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}, level {_level}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The bell tolls",
                Prompt = """
                    Write a class `Bell` with a main constructor that takes a number of rings and prints `Ding!` that many times, with a for loop. Add a constructor with empty brackets that chains to it with `: this(3)` and then, in its own body, prints `The bell falls silent.`. Make one bell with empty brackets:

                    ```text
                    Ding!
                    Ding!
                    Ding!
                    The bell falls silent.
                    ```

                    The chained constructor runs first, so the rings come before the silence.
                    """,
                ExpectedOutput = "Ding!\nDing!\nDing!\nThe bell falls silent.",
                MustContain = [": this(3)", "public Bell(int", "for ("],
                Hint = "The main constructor's body is the loop. The empty-bracket constructor's body is one WriteLine.",
                Solution = """
                    var bell = new Bell();

                    class Bell
                    {
                        public Bell(int rings)
                        {
                            for (int i = 0; i < rings; i++)
                            {
                                Console.WriteLine("Ding!");
                            }
                        }

                        public Bell() : this(3)
                        {
                            Console.WriteLine("The bell falls silent.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: shields in a chain",
                Prompt = """
                    Without looking back, write a class `Shield` with private readonly fields `_name` and `_armour`, a public method `Show`, and three constructors that chain:

                    - `public Shield(string name, int armour)`, the main one, which keeps armour at 0 or more;
                    - `public Shield(string name)`, which chains with `: this(name, 5)`;
                    - `public Shield()`, which chains with `: this("Wooden shield", 3)`.

                    Make the wooden shield, an Oak buckler, an Iron kite with 9 armour and a Cracked board with -2, and show them:

                    ```text
                    Wooden shield: 3 armour
                    Oak buckler: 5 armour
                    Iron kite: 9 armour
                    Cracked board: 0 armour
                    ```
                    """,
                ExpectedOutput = "Wooden shield: 3 armour\nOak buckler: 5 armour\nIron kite: 9 armour\nCracked board: 0 armour",
                MustContain = [": this(\"Wooden shield\", 3)", ": this(name, 5)"],
                MustNotContain = ["3 armour", "0 armour"],
                Hint = "Only the main constructor sets the fields, using Math.Max for the armour. The other two have empty bodies.",
                Solution = """
                    var wooden = new Shield();
                    var buckler = new Shield("Oak buckler");
                    var kite = new Shield("Iron kite", 9);
                    var board = new Shield("Cracked board", -2);
                    wooden.Show();
                    buckler.Show();
                    kite.Show();
                    board.Show();

                    class Shield
                    {
                        private readonly string _name;
                        private readonly int _armour;

                        public Shield(string name, int armour)
                        {
                            _name = name;
                            _armour = Math.Max(armour, 0);
                        }

                        public Shield(string name) : this(name, 5)
                        {
                        }

                        public Shield() : this("Wooden shield", 3)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_armour} armour");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Item budgets",
                Prompt = """
                    Emberfall works out how many stat points an item can carry, its budget, as its level times a rarity multiplier: 1.0 for Common, 1.35 for Uncommon and 1.8 for Rare, cut down to a whole number with a cast.

                    Write an enum `Rarity` with `Common`, `Uncommon` and `Rare`, and a class `Item` with private readonly fields for the name, level, rarity and budget. Its main constructor takes a name, a level and a rarity, and works out the budget with a switch expression. A second constructor takes a name and a level, and chains with `: this(name, level, Rarity.Common)`. Give it a public method `Show`. Make an Iron sword at level 10, a Hunter's bow at level 10 that's Uncommon, and a Sea-glass ring at level 12 that's Rare:

                    ```text
                    Iron sword (level 10, Common): budget 10
                    Hunter's bow (level 10, Uncommon): budget 13
                    Sea-glass ring (level 12, Rare): budget 21
                    ```
                    """,
                ExpectedOutput = "Iron sword (level 10, Common): budget 10\nHunter's bow (level 10, Uncommon): budget 13\nSea-glass ring (level 12, Rare): budget 21",
                MustContain = [": this(name, level, Rarity.Common)", "enum Rarity"],
                MustNotContain = ["budget 13", "budget 21"],
                Hint = "Keep the multiplier in a local double, chosen by a switch expression on the rarity, then cast level * multiplier to int.",
                Solution = """
                    var sword = new Item("Iron sword", 10);
                    var bow = new Item("Hunter's bow", 10, Rarity.Uncommon);
                    var ring = new Item("Sea-glass ring", 12, Rarity.Rare);
                    sword.Show();
                    bow.Show();
                    ring.Show();

                    class Item
                    {
                        private readonly string _name;
                        private readonly int _level;
                        private readonly Rarity _rarity;
                        private readonly int _budget;

                        public Item(string name, int level, Rarity rarity)
                        {
                            _name = name;
                            _level = level;
                            _rarity = rarity;
                            double multiplier = rarity switch
                            {
                                Rarity.Common => 1.0,
                                Rarity.Uncommon => 1.35,
                                _ => 1.8,
                            };
                            _budget = (int)(level * multiplier);
                        }

                        public Item(string name, int level) : this(name, level, Rarity.Common)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name} (level {_level}, {_rarity}): budget {_budget}");
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Pack the chain",
                Prompt = "The Supply class from the last lesson writes its rule in three places. Make `Supply(string name, int quantity, int weight)` the main constructor, and change the other two so they chain: `Supply(string name)` with `: this(name, 1)`, and `Supply(string name, int quantity)` with `: this(name, quantity, 1)`. Both get empty bodies. The output stays the same.",
                StarterCode = """
                    var bread = new Supply("bread", 4);
                    var rope = new Supply("rope", 2, 3);
                    var lantern = new Supply("lantern");
                    bread.Show();
                    rope.Show();
                    lantern.Show();

                    class Supply
                    {
                        // Rule: _quantity and _weight are always at least 1.
                        private readonly string _name;
                        private readonly int _quantity;
                        private readonly int _weight;

                        public Supply(string name)
                        {
                            _name = name;
                            _quantity = 1;
                            _weight = 1;
                        }

                        public Supply(string name, int quantity)
                        {
                            _name = name;
                            _quantity = Math.Max(quantity, 1);
                            _weight = 1;
                        }

                        public Supply(string name, int quantity, int weight)
                        {
                            _name = name;
                            _quantity = Math.Max(quantity, 1);
                            _weight = Math.Max(weight, 1);
                        }

                        public int TotalWeight() => _quantity * _weight;

                        public void Show()
                        {
                            Console.WriteLine($"{_quantity} x {_name} ({TotalWeight()} kg)");
                        }
                    }
                    """,
                ExpectedOutput = "4 x bread (4 kg)\n2 x rope (6 kg)\n1 x lantern (1 kg)",
                MustContain = [": this(name, 1)", ": this(name, quantity, 1)"],
                Hint = "Supply(string name) can chain to the two-parameter constructor, which chains on to the main one. Two steps, and the rule is written once.",
                Solution = """
                    var bread = new Supply("bread", 4);
                    var rope = new Supply("rope", 2, 3);
                    var lantern = new Supply("lantern");
                    bread.Show();
                    rope.Show();
                    lantern.Show();

                    class Supply
                    {
                        // Rule: _quantity and _weight are always at least 1.
                        private readonly string _name;
                        private readonly int _quantity;
                        private readonly int _weight;

                        public Supply(string name, int quantity, int weight)
                        {
                            _name = name;
                            _quantity = Math.Max(quantity, 1);
                            _weight = Math.Max(weight, 1);
                        }

                        public Supply(string name, int quantity) : this(name, quantity, 1)
                        {
                        }

                        public Supply(string name) : this(name, 1)
                        {
                        }

                        public int TotalWeight() => _quantity * _weight;

                        public void Show()
                        {
                            Console.WriteLine($"{_quantity} x {_name} ({TotalWeight()} kg)");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Recruiting companions",
                Prompt = """
                    Write a class `Companion` with private readonly fields `_name` and `_role`, and a private `_loyalty`, which is always between 0 and 100. It has three constructors that chain:

                    - `public Companion(string name, string role, int loyalty)`, the main one, which keeps the loyalty in range with Math.Clamp;
                    - `public Companion(string name, string role)`, which starts loyalty at 20 with `: this(name, role, 20)`;
                    - `public Companion(string name)`, which makes a scout with `: this(name, "Scout")`.

                    Give it a public method `Describe`, and a public method `Witness`, which takes what the companion saw you do and a change in loyalty, keeps the loyalty in range, prints it, and prints that the companion leaves the company if it reaches 0. Recruit Wren with just a name, Tobin as a Healer, and Maeve as a Guardian with 150 loyalty. Describe all three, then Wren sees you spare the thief (15), and Tobin sees you burn the shrine (-25):

                    ```text
                    Wren the Scout, loyalty 20
                    Tobin the Healer, loyalty 20
                    Maeve the Guardian, loyalty 100
                    Wren saw you spare the thief. Loyalty: 35
                    Tobin saw you burn the shrine. Loyalty: 0
                    Tobin leaves the company.
                    ```
                    """,
                ExpectedOutput = "Wren the Scout, loyalty 20\nTobin the Healer, loyalty 20\nMaeve the Guardian, loyalty 100\nWren saw you spare the thief. Loyalty: 35\nTobin saw you burn the shrine. Loyalty: 0\nTobin leaves the company.",
                MustContain = [": this(name, role, 20)", ": this(name, \"Scout\")", "Math.Clamp("],
                MustNotContain = ["loyalty 20", "Loyalty: 35"],
                Hint = "Wren's constructor chains twice: to the name-and-role constructor, which chains to the main one. Witness uses Math.Clamp just as the main constructor does.",
                Solution = """
                    var wren = new Companion("Wren");
                    var tobin = new Companion("Tobin", "Healer");
                    var maeve = new Companion("Maeve", "Guardian", 150);
                    wren.Describe();
                    tobin.Describe();
                    maeve.Describe();
                    wren.Witness("spare the thief", 15);
                    tobin.Witness("burn the shrine", -25);

                    class Companion
                    {
                        // Rule: 0 <= _loyalty <= 100
                        private readonly string _name;
                        private readonly string _role;
                        private int _loyalty;

                        public Companion(string name, string role, int loyalty)
                        {
                            _name = name;
                            _role = role;
                            _loyalty = Math.Clamp(loyalty, 0, 100);
                        }

                        public Companion(string name, string role) : this(name, role, 20)
                        {
                        }

                        public Companion(string name) : this(name, "Scout")
                        {
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name} the {_role}, loyalty {_loyalty}");
                        }

                        public void Witness(string deed, int change)
                        {
                            _loyalty = Math.Clamp(_loyalty + change, 0, 100);
                            Console.WriteLine($"{_name} saw you {deed}. Loyalty: {_loyalty}");
                            if (_loyalty == 0)
                            {
                                Console.WriteLine($"{_name} leaves the company.");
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
                Id = "2.4.4.d1",
                Prompt = "A camp made with empty brackets should have 2 tents, so this should print `A camp with 2 tents.` Sharpen reports **CS0516**: Constructor 'Camp.Camp()' cannot call itself. Fix the chain.",
                BrokenCode = """
                    var camp = new Camp();
                    camp.Describe();

                    class Camp
                    {
                        private readonly int _tents;

                        public Camp(int tents)
                        {
                            _tents = tents;
                        }

                        public Camp() : this()
                        {
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"A camp with {_tents} tents.");
                        }
                    }
                    """,
                ExpectedOutput = "A camp with 2 tents.",
                Hint = "this() with empty brackets fits Camp() itself. Which constructor should it hand the work to, and with what argument?",
                Solution = """
                    var camp = new Camp();
                    camp.Describe();

                    class Camp
                    {
                        private readonly int _tents;

                        public Camp(int tents)
                        {
                            _tents = tents;
                        }

                        public Camp() : this(2)
                        {
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"A camp with {_tents} tents.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.4.d2",
                Prompt = """
                    This won't run. Sharpen reports **CS0768**: a constructor cannot call itself through another constructor. Each constructor chains to the other, so neither ever does the work. Make `Ration(int meals)` the main constructor, so the program prints:

                    ```text
                    Meals: 1
                    Meals: 3
                    ```
                    """,
                BrokenCode = """
                    var snack = new Ration();
                    var pack = new Ration(3);
                    snack.Show();
                    pack.Show();

                    class Ration
                    {
                        private readonly int _meals;

                        public Ration(int meals) : this()
                        {
                            _meals = meals;
                        }

                        public Ration() : this(1)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Meals: {_meals}");
                        }
                    }
                    """,
                ExpectedOutput = "Meals: 1\nMeals: 3",
                Hint = "The main constructor is the one that doesn't chain. Which : this(...) has to go?",
                Solution = """
                    var snack = new Ration();
                    var pack = new Ration(3);
                    snack.Show();
                    pack.Show();

                    class Ration
                    {
                        private readonly int _meals;

                        public Ration(int meals)
                        {
                            _meals = meals;
                        }

                        public Ration() : this(1)
                        {
                        }

                        public void Show()
                        {
                            Console.WriteLine($"Meals: {_meals}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does : this(name, 25) do, written on a constructor?",
                null,
                ["Runs the class's constructor that fits (name, 25) first, then this constructor's body", "Calls a method named this", "Sets two fields called name and 25", "Makes a second object"],
                0,
                "It's constructor chaining: before its own body, the constructor hands the work to another constructor of the same class."),
            new QuizQuestion(
                "In a chain, which body runs first?",
                null,
                ["The constructor named in : this(...), then the one that chained to it", "The one new picked, then the one it names", "They take turns, a line each", "Only the one new picked; the other is skipped"],
                0,
                "The chained constructor runs all the way through first. That's why a chaining constructor can rely on the work already being done."),
            new QuizQuestion(
                "Where should a class's rules live when it has several constructors?",
                null,
                ["In one main constructor, which the others chain to", "Copied into every constructor", "In the code at the top of the program", "In the constructor with the fewest parameters"],
                0,
                "Written once, in the main constructor, a rule can't be forgotten by a new constructor: it only has to chain."),
            new QuizQuestion(
                "What's wrong with these two constructors?",
                """
                public Ration(int meals) : this()
                {
                    _meals = meals;
                }

                public Ration() : this(1)
                {
                }
                """,
                ["They chain to each other in a circle: CS0768", "Nothing: it's a normal chain", "A chaining constructor must have an empty body", "Ration() needs a parameter"],
                0,
                "Ration() hands the work to Ration(int), which hands it straight back. The compiler refuses a chain that could never end."),
            new QuizQuestion(
                "Do starting values run twice when one constructor chains to another?",
                null,
                ["No: they run once, in the constructor that doesn't chain", "Yes, once for each constructor in the chain", "Only if the fields are readonly", "They don't run at all when constructors chain"],
                0,
                "The compiler copies starting values only into constructors without : this(...). The chain always reaches one of those, exactly once."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.4.c1", "What is constructor chaining?", "One constructor calling another of the same class with : this(...), so shared set-up is written once."),
            new RecapCard("2.4.4.c2", "Where does : this(...) go?", "After the constructor's brackets and before its body: public Potion(string name) : this(name, 25) { }."),
            new RecapCard("2.4.4.c3", "Which runs first in a chain?", "The constructor named in : this(...), all the way through; then the chaining constructor's own body."),
            new RecapCard("2.4.4.c4", "What do CS0516 and CS0768 mean?", "CS0516: a constructor chains to itself. CS0768: constructors chain round in a circle."),
        ],
    };

    private static LessonContent ObjectInitializers() => new()
    {
        LessonId = "2.4.5",
        Concept = """
            Some objects have lots of settings, and most of them are usually left as they are. A quest has an ID, a title, a giver, a level and a reward. A constructor that takes them all is hard to read where it's called: in `new Quest("Z01-Q003", "The Drowned Bell", "Old Marta", 3, 120)`, which number is the level and which the reward? And a constructor for every mix of settings would be dozens of constructors.

            An **object initializer** sets properties by name as the object is made. It's a pair of braces after new, with a `Name = value` for each property you want to set. Everything you leave out keeps its starting value.

            Think of a form with labelled boxes, each with the usual answer already printed in it. You only write in the boxes you want to change, and the label beside each box says what it's for.

            **An object initializer:**

            ```
            var tonic = new Potion { Name = "Ember Tonic", Heal = 40 };
            var draught = new Potion { Name = "Mint Draught" };
            Console.WriteLine($"{tonic.Name} heals {tonic.Heal}.");
            Console.WriteLine($"{draught.Name} heals {draught.Heal}.");

            class Potion
            {
                public string Name { get; set; } = "Potion";
                public int Heal { get; set; } = 25;
            }
            ```

            ```text
            Ember Tonic heals 40.
            Mint Draught heals 25.
            ```

            **Piece by piece:**

            - `new Potion` makes the object with its constructor, here the empty one C# adds. When an initializer follows, empty brackets can be left off: `new Potion { ... }` means `new Potion() { ... }`.
            - The braces are the object initializer. Each `Name = value` inside sets one property, with commas between them.
            - They're set in order, after the constructor has finished.
            - The Mint Draught doesn't mention Heal, so it keeps its starting value, 25.
            - Every property has a starting value, so even a potion made with nothing set is a sensible potion.

            **What it's short for.** The first line does the same job as these three:

            ```
            var tonic = new Potion();
            tonic.Name = "Ember Tonic";
            tonic.Heal = 40;
            ```

            But it's one step, so `tonic` never holds a half-made potion, and each value sits right beside the name of what it's for.

            **init properties belong here.** An init accessor (lesson 2.3.5) lets a property be set only while the object is being made, and an object initializer is part of making it. So a `{ get; init; }` property can be set in an initializer, or in a constructor, and never again. That's the difference between init and get-only that lesson 2.3.5 promised: a `{ get; }` property can only be given its value by its own class, in its starting value or a constructor, while an init property can also be given one by the code that makes the object.

            **With a constructor too.** Arguments and an initializer can go together: `new Hero("Ayla") { Gold = 12 }`. The constructor runs first, with "Ayla", and then Gold is set. Use constructor parameters for what every object must have and the class must check, and the initializer for the extras.

            **One per line.** With more than two or three properties, put each on its own line, and give the last one a comma too, so adding a line later touches only that line:

            ```
            var quest = new Quest
            {
                Id = "Z01-Q003",
                Title = "The Drowned Bell",
                Reward = 120,
            };
            ```

            **The rules:**

            1. Write the braces after `new Type()` or `new Type`, with `Name = value` pairs separated by commas.
            2. The constructor runs first; then the properties are set, top to bottom.
            3. Anything you leave out keeps its starting value, so give every property a sensible one. Strings need one too, such as `= ""`.
            4. From outside the class, an initializer can set public properties that have set or init, and public fields.
            5. A property with init can be set in an initializer or a constructor, then never again.

            **Common mistakes:**

            - Setting a property that has only get: **CS0200**, Property or indexer 'Sword.Damage' cannot be assigned to -- it is read only. If it should be set as the object is made, give it init.
            - Setting an init property after the object is made, as in `quest.Reward = 50;` on a line of its own: **CS8852**, Init-only property or indexer 'Quest.Reward' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Move it into the initializer.
            - Expecting the constructor to see the initializer's values. The constructor runs first, so while it runs, those properties still hold their starting values.
            - Leaving out a property that has no good starting value, such as a quest's ID. Nothing stops you, and the quest's ID is quietly "". The next lesson fixes that.
            """,
        UnderTheHood = """
            The compiler turns an object initializer into ordinary code. It runs the constructor, keeps the new object in a hidden variable, sets each property in order, and only then puts the object in your variable. So your variable never holds an object that's half set up.

            An init accessor is a real setter in the compiled program. What makes it special is a mark the compiler checks: calls are allowed only while the object is being made, which means in an object initializer, in the class's own constructors, or in another init accessor. Anywhere else is CS8852. Like readonly, it's all checked before the program runs, so it costs nothing while it runs.

            Because the constructor runs before the initializer, a constructor can't use the values an initializer will set. Anything worked out from them, such as a label made from a name and a level, belongs in a computed property (lesson 2.3.6), which works it out each time it's read.

            You'll see the same braces again in lesson 2.12.3, where `with` copies a record and changes a few of its properties.
            """,
        Examples =
        [
            new WorkedExample(
                "Only the boxes you need",
                """
                var tonic = new Potion { Name = "Ember Tonic", Heal = 40 };
                var draught = new Potion { Name = "Mint Draught" };
                Console.WriteLine($"{tonic.Name} heals {tonic.Heal}.");
                Console.WriteLine($"{draught.Name} heals {draught.Heal}.");

                class Potion
                {
                    public string Name { get; set; } = "Potion";
                    public int Heal { get; set; } = 25;
                }
                """,
                """
                This prints `Ember Tonic heals 40.` and then `Mint Draught heals 25.`

                Potion has no constructor of its own, so new uses the empty one C# adds. Then each initializer sets the properties it names. The tonic sets both; the draught sets only its name and keeps the usual 25.

                **Try this:** make a third potion with `new Potion { Heal = 60 }`, and print it. With no name set, it's called Potion, its starting value.
                """),
            new WorkedExample(
                "A quest whose facts never change",
                """
                var quest = new Quest
                {
                    Id = "Z01-Q003",
                    Title = "The Drowned Bell",
                    Giver = "Old Marta",
                    Reward = 120,
                };
                quest.Show();

                class Quest
                {
                    public string Id { get; init; } = "";
                    public string Title { get; init; } = "";
                    public string Giver { get; init; } = "";
                    public int Level { get; init; } = 1;
                    public int Reward { get; init; } = 50;

                    public void Show()
                    {
                        Console.WriteLine($"{Id}: {Title} (level {Level})");
                        Console.WriteLine($"From {Giver}. Reward: {Reward} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Z01-Q003: The Drowned Bell (level 1)
                From Old Marta. Reward: 120 gold.
                ```

                Every property is `{ get; init; }`, so the initializer can set them while the quest is being made, and nothing can change them afterwards. The initializer sets four of the five, each on its own line, with a comma after every one. Level isn't mentioned, so the quest keeps its starting level, 1.

                Each value sits beside its name, so nobody has to remember which number is the reward.

                **Try this:** add `quest.Reward = 500;` after the initializer, and read the error, CS8852. Then put `Level = 3,` inside the initializer instead, and run it.
                """),
            new WorkedExample(
                "A constructor and an initializer together",
                """
                var ayla = new Hero("Ayla") { Gold = 12, Title = "the Bold" };
                var bram = new Hero("Bram");
                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());

                class Hero
                {
                    public string Name { get; }
                    public string Title { get; init; } = "";
                    public int Gold { get; set; }

                    public Hero(string name)
                    {
                        Name = name;
                    }

                    public string Describe() => Title == "" ? $"{Name}: {Gold} gold" : $"{Name} {Title}: {Gold} gold";
                }
                """,
                """
                This prints `Ayla the Bold: 12 gold` and then `Bram: 0 gold`.

                Every hero must have a name, so it's a constructor parameter, and Name has only get. The title and gold are extras, so they're properties an initializer can set. For Ayla, the constructor runs with "Ayla" first, then Gold and Title are set. Bram sets neither, so he keeps no title and 0 gold.

                Gold has set rather than init, because a hero's gold changes as she plays.

                **Try this:** add `ayla.Gold += 8;` before the WriteLines. It works for Gold, which has set; try the same with Title, which has init, and read the error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var lantern = new Lantern { Colour = "green" };
                Console.WriteLine($"A {lantern.Colour} lantern with {lantern.Oil} oil.");

                class Lantern
                {
                    public string Colour { get; set; } = "yellow";
                    public int Oil { get; set; } = 3;
                }
                """,
                "What does this print?",
                ["A green lantern with 3 oil.", "A yellow lantern with 3 oil.", "A green lantern with 0 oil.", "Error CS7036: Oil wasn't given"],
                0,
                "The initializer sets Colour and nothing else, so Oil keeps its starting value, 3."),
            new PredictQuestion(
                """
                var purse = new Purse { Gold = 50 };
                Console.WriteLine(purse.Gold);

                class Purse
                {
                    public int Gold { get; set; }

                    public Purse()
                    {
                        Gold = 10;
                    }
                }
                """,
                "What does this print?",
                ["50", "10", "60", "Error: Gold is set twice"],
                0,
                "The constructor runs first and sets 10. Then the initializer sets 50, so it has the last word."),
            new PredictQuestion(
                """
                var quest = new Quest { Title = "Wolves at the Mill" };
                quest.Reward = 80;

                class Quest
                {
                    public string Title { get; init; } = "";
                    public int Reward { get; init; } = 50;
                }
                """,
                "What happens when you run this?",
                ["Error CS8852: Reward can only be set while the quest is being made", "Reward becomes 80", "Reward quietly stays 50", "Error CS0200: Reward has only get"],
                0,
                "An init property can be set in an initializer or a constructor. The second line is after the quest is made, so the compiler refuses it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "One step, not three",
                Prompt = "This sets the potion's properties one at a time, after new. Make it with an object initializer instead, in one statement. The output stays `Ember Tonic heals 40.`",
                StarterCode = """
                    var potion = new Potion();
                    potion.Name = "Ember Tonic";
                    potion.Heal = 40;
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");

                    class Potion
                    {
                        public string Name { get; set; } = "Potion";
                        public int Heal { get; set; } = 25;
                    }
                    """,
                ExpectedOutput = "Ember Tonic heals 40.",
                MustContain = ["Heal = 40"],
                MustNotContain = ["potion.Heal = 40", "potion.Name ="],
                Hint = "Braces after new Potion, with Name = ... and Heal = ... inside, separated by a comma.",
                Solution = """
                    var potion = new Potion { Name = "Ember Tonic", Heal = 40 };
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");

                    class Potion
                    {
                        public string Name { get; set; } = "Potion";
                        public int Heal { get; set; } = 25;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Lanterns of every colour",
                Prompt = """
                    Write a class `Lantern` with two properties with get and set: `Colour`, which starts as `yellow`, and `Oil`, which starts at 3. Give it a public method `Show`. Make a green lantern, setting only its colour, and a red one with 5 oil, both with object initializers, and show them:

                    ```text
                    A green lantern with 3 oil.
                    A red lantern with 5 oil.
                    ```
                    """,
                ExpectedOutput = "A green lantern with 3 oil.\nA red lantern with 5 oil.",
                MustContain = ["Colour = \"green\"", "Oil = 5"],
                MustNotContain = [".Colour =", ".Oil ="],
                Hint = "The green lantern's initializer has one property in it, and the red one's has two.",
                Solution = """
                    var green = new Lantern { Colour = "green" };
                    var red = new Lantern { Colour = "red", Oil = 5 };
                    green.Show();
                    red.Show();

                    class Lantern
                    {
                        public string Colour { get; set; } = "yellow";
                        public int Oil { get; set; } = 3;

                        public void Show()
                        {
                            Console.WriteLine($"A {Colour} lantern with {Oil} oil.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A quest, one line each",
                Prompt = """
                    Write a class `Quest` with three `{ get; init; }` properties: `Id` and `Title`, which start as `""`, and `Reward`, which starts at 50. Give it a public method `Show`. Make a quest with an object initializer, one property per line, with the ID `Z02-Q001`, the title `Wolves at the Mill` and a reward of 80, and show it:

                    ```text
                    Z02-Q001: Wolves at the Mill
                    Reward: 80 gold
                    ```
                    """,
                ExpectedOutput = "Z02-Q001: Wolves at the Mill\nReward: 80 gold",
                MustContain = ["{ get; init; }", "Reward = 80"],
                MustNotContain = [".Reward =", "80 gold"],
                Hint = "Each line inside the braces is Name = value, followed by a comma. The statement ends with }; after the last one.",
                Solution = """
                    var quest = new Quest
                    {
                        Id = "Z02-Q001",
                        Title = "Wolves at the Mill",
                        Reward = 80,
                    };
                    quest.Show();

                    class Quest
                    {
                        public string Id { get; init; } = "";
                        public string Title { get; init; } = "";
                        public int Reward { get; init; } = 50;

                        public void Show()
                        {
                            Console.WriteLine($"{Id}: {Title}");
                            Console.WriteLine($"Reward: {Reward} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A name to start, gold as an extra",
                Prompt = """
                    Write a class `Hero` with a read-only property `Name`, set by a constructor that takes the name, and a property `Gold` with get and set. Make Ayla with 25 gold, using her constructor and an object initializer together, and Bram with just his name. Print each from the top of the program:

                    ```text
                    Ayla has 25 gold.
                    Bram has 0 gold.
                    ```
                    """,
                ExpectedOutput = "Ayla has 25 gold.\nBram has 0 gold.",
                MustContain = ["public Hero(string", "Gold = 25"],
                MustNotContain = [".Gold = 25", "25 gold"],
                Hint = "The argument goes in the brackets and the initializer in braces straight after them: new Hero(\"Ayla\") { ... }.",
                Solution = """
                    var ayla = new Hero("Ayla") { Gold = 25 };
                    var bram = new Hero("Bram");
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");
                    Console.WriteLine($"{bram.Name} has {bram.Gold} gold.");

                    class Hero
                    {
                        public string Name { get; }
                        public int Gold { get; set; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bestiary page",
                Prompt = """
                    Without looking back, write a class `Foe` with four `{ get; init; }` properties: `Name` and `Family`, which start as `""`, `Health`, which starts at 40, and `Tell`, which starts as `none`. Give it a public method `Show`. Make a grey wolf, a Beast with 50 health whose tell is `The wolf lowers its head.`, and a marsh wisp, a Spirit that keeps the usual health and tell. Show both:

                    ```text
                    Grey wolf (Beast): 50 health. Tell: The wolf lowers its head.
                    Marsh wisp (Spirit): 40 health. Tell: none
                    ```
                    """,
                ExpectedOutput = "Grey wolf (Beast): 50 health. Tell: The wolf lowers its head.\nMarsh wisp (Spirit): 40 health. Tell: none",
                MustContain = ["{ get; init; }", "Family = \"Spirit\""],
                MustNotContain = [".Health =", "40 health"],
                Hint = "The wolf's initializer sets all four properties; the wisp's sets two. Show builds its line from all four.",
                Solution = """
                    var wolf = new Foe
                    {
                        Name = "Grey wolf",
                        Family = "Beast",
                        Health = 50,
                        Tell = "The wolf lowers its head.",
                    };
                    var wisp = new Foe { Name = "Marsh wisp", Family = "Spirit" };
                    wolf.Show();
                    wisp.Show();

                    class Foe
                    {
                        public string Name { get; init; } = "";
                        public string Family { get; init; } = "";
                        public int Health { get; init; } = 40;
                        public string Tell { get; init; } = "none";

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Family}): {Health} health. Tell: {Tell}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Too late for a title",
                Prompt = "This won't run. Sharpen reports **CS8852**: Init-only property or indexer 'Hero.Title' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. A hero's title is fixed as she's made. Move it into the object initializer, so the program prints `Ayla Wolfbane`.",
                StarterCode = """
                    var hero = new Hero { Name = "Ayla" };
                    hero.Title = "Wolfbane";
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Ayla Wolfbane",
                MustNotContain = ["hero.Title ="],
                Hint = "An init property can only be set while the object is being made. Add Title = \"Wolfbane\" inside the braces, after a comma.",
                Solution = """
                    var hero = new Hero { Name = "Ayla", Title = "Wolfbane" };
                    Console.WriteLine($"{hero.Name} {hero.Title}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The spell book",
                Prompt = """
                    Write an enum `MagicSchool` with `Fire`, `Frost` and `Storm`, and a class `Spell` with three `{ get; init; }` properties: `Name`, which starts as `""`, `Cost`, which starts at 10, and `School`, which starts as `MagicSchool.Fire`. Add a computed property `Label` (lesson 2.3.6) that gives the name, the school and the cost. Make an Ember Dart that keeps the usual school and cost, and a Frost Lance of the Frost school costing 25, and print each one's Label:

                    ```text
                    Ember Dart (Fire, 10 mana)
                    Frost Lance (Frost, 25 mana)
                    ```
                    """,
                ExpectedOutput = "Ember Dart (Fire, 10 mana)\nFrost Lance (Frost, 25 mana)",
                MustContain = ["School = MagicSchool.Frost", "{ get; init; }", "public string Label"],
                MustNotContain = ["10 mana", "25 mana"],
                Hint = "Label is public string Label => followed by a $ string built from the other three properties. Put the enum after the class.",
                Solution = """
                    var dart = new Spell { Name = "Ember Dart" };
                    var lance = new Spell { Name = "Frost Lance", School = MagicSchool.Frost, Cost = 25 };
                    Console.WriteLine(dart.Label);
                    Console.WriteLine(lance.Label);

                    class Spell
                    {
                        public string Name { get; init; } = "";
                        public int Cost { get; init; } = 10;
                        public MagicSchool School { get; init; } = MagicSchool.Fire;

                        public string Label => $"{Name} ({School}, {Cost} mana)";
                    }

                    enum MagicSchool
                    {
                        Fire,
                        Frost,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest board",
                Prompt = """
                    Write a class `Quest` for the board in the town square. Every quest must have an ID, so it's a constructor parameter: the constructor trims it and makes it upper case, and keeps it in a read-only property `Id`. The rest are `{ get; init; }` properties: `Title` and `Giver`, starting as `""`, `Level`, starting at 1, and `Reward`, starting at 50.

                    Give it a public method `Line`, which takes the hero's level and returns the quest's line on the board. A quest more than 2 levels above the hero only shows its ID, title, level and `too dangerous`.

                    Make three quests, with a constructor and an initializer each: Z01-Q003, The Drowned Bell, from Old Marta, level 3, 120 gold; `" z01-q004 "`, Wolves at the Mill, from Miller Tam, level 2, with the usual reward; and Z01-Q009, The Sealed Crypt, from Sister Ven, level 7, 300 gold. Print the board for a level 3 hero:

                    ```text
                    QUEST BOARD (for level 3)
                    Z01-Q003 The Drowned Bell, level 3, 120 gold, from Old Marta
                    Z01-Q004 Wolves at the Mill, level 2, 50 gold, from Miller Tam
                    Z01-Q009 The Sealed Crypt, level 7: too dangerous
                    ```
                    """,
                ExpectedOutput = "QUEST BOARD (for level 3)\nZ01-Q003 The Drowned Bell, level 3, 120 gold, from Old Marta\nZ01-Q004 Wolves at the Mill, level 2, 50 gold, from Miller Tam\nZ01-Q009 The Sealed Crypt, level 7: too dangerous",
                MustContain = ["public Quest(string", "Title = \"The Drowned Bell\"", "ToUpper()"],
                MustNotContain = ["Z01-Q004", "50 gold"],
                Hint = "Keep the hero's level in a variable at the top and pass it to Line. Inside Line, a guard clause handles the dangerous quests first.",
                Solution = """
                    int heroLevel = 3;
                    var bell = new Quest("Z01-Q003") { Title = "The Drowned Bell", Giver = "Old Marta", Level = 3, Reward = 120 };
                    var mill = new Quest(" z01-q004 ") { Title = "Wolves at the Mill", Giver = "Miller Tam", Level = 2 };
                    var crypt = new Quest("Z01-Q009") { Title = "The Sealed Crypt", Giver = "Sister Ven", Level = 7, Reward = 300 };

                    Console.WriteLine($"QUEST BOARD (for level {heroLevel})");
                    Console.WriteLine(bell.Line(heroLevel));
                    Console.WriteLine(mill.Line(heroLevel));
                    Console.WriteLine(crypt.Line(heroLevel));

                    class Quest
                    {
                        public string Id { get; }
                        public string Title { get; init; } = "";
                        public string Giver { get; init; } = "";
                        public int Level { get; init; } = 1;
                        public int Reward { get; init; } = 50;

                        public Quest(string id)
                        {
                            Id = id.Trim().ToUpper();
                        }

                        public string Line(int heroLevel)
                        {
                            if (Level > heroLevel + 2)
                            {
                                return $"{Id} {Title}, level {Level}: too dangerous";
                            }

                            return $"{Id} {Title}, level {Level}, {Reward} gold, from {Giver}";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.5.d1",
                Prompt = "This should print `Thorn: 6 damage`, but Sharpen reports **CS0200**: Property or indexer 'Sword.Damage' cannot be assigned to -- it is read only. A sword's damage is fixed as it's made and never changes after. Let the object initializer set it.",
                BrokenCode = """
                    var thorn = new Sword { Name = "Thorn", Damage = 6 };
                    Console.WriteLine($"{thorn.Name}: {thorn.Damage} damage");

                    class Sword
                    {
                        public string Name { get; init; } = "";
                        public int Damage { get; }
                    }
                    """,
                ExpectedOutput = "Thorn: 6 damage",
                Hint = "A property with only get can't be set by an initializer. Which accessor allows setting while the object is made, and never after?",
                Solution = """
                    var thorn = new Sword { Name = "Thorn", Damage = 6 };
                    Console.WriteLine($"{thorn.Name}: {thorn.Damage} damage");

                    class Sword
                    {
                        public string Name { get; init; } = "";
                        public int Damage { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.5.d2",
                Prompt = "This should print `A hero named Ayla joins the party.`, but the name is missing from the line. The constructor runs before the object initializer sets Name. Make the name a constructor parameter instead, kept in a read-only property, so the constructor has it when it prints.",
                BrokenCode = """
                    var hero = new Hero { Name = "Ayla" };

                    class Hero
                    {
                        public string Name { get; init; } = "";

                        public Hero()
                        {
                            Console.WriteLine($"A hero named {Name} joins the party.");
                        }
                    }
                    """,
                ExpectedOutput = "A hero named Ayla joins the party.",
                Hint = "Give the constructor a string parameter, set Name from it before the WriteLine, and pass \"Ayla\" in the brackets after new.",
                Solution = """
                    var hero = new Hero("Ayla");

                    class Hero
                    {
                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                            Console.WriteLine($"A hero named {Name} joins the party.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does new Potion { Name = \"Ember Tonic\" } do?",
                null,
                ["Makes a potion with its constructor, then sets Name", "Sets Name, then runs the constructor", "Calls a constructor that takes a name", "Makes a potion whose other properties are all 0 or empty"],
                0,
                "The constructor always runs first. The initializer then sets the properties it names; the rest keep their starting values."),
            new QuizQuestion(
                "An initializer doesn't mention a property. What value does it have?",
                null,
                ["Whatever its starting value or the constructor gave it", "Always 0 or an empty string", "None: leaving one out is an error", "The value from the last object made"],
                0,
                "Leaving a property out of an initializer leaves it as it was after the constructor: its starting value, or what the constructor set."),
            new QuizQuestion(
                "Which properties can an object initializer set, from outside the class?",
                null,
                ["Public ones with set or init", "Any property at all", "Only ones with init", "Only ones the constructor didn't set"],
                0,
                "A property with only get can't be set (CS0200), and a private one can't be reached. Both set and init are allowed."),
            new QuizQuestion(
                "What does CS8852 tell you?",
                null,
                ["An init property was set after the object was made", "A property with only get was set", "The initializer has a semicolon instead of a comma", "The class has no constructor"],
                0,
                "init allows setting only while the object is being made: in an initializer or a constructor. A line after that is too late."),
            new QuizQuestion(
                "When should a value be a constructor parameter rather than set in an initializer?",
                null,
                ["When every object must have it, and the class needs to check or use it as the object is made", "Whenever it's a string", "Never: initializers are always better", "When the property already has a starting value"],
                0,
                "A constructor can't be skipped and runs first, so it's right for what every object needs and must check. An initializer suits the optional extras."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.5.c1", "What is an object initializer?", "Braces after new that set properties by name as the object is made: new Potion { Name = \"Ember Tonic\", Heal = 40 }."),
            new RecapCard("2.4.5.c2", "Which runs first, the constructor or the initializer?", "The constructor. Then the initializer's assignments, top to bottom."),
            new RecapCard("2.4.5.c3", "Where can an init property be set?", "In an object initializer or a constructor, while the object is being made. Never afterwards: that's CS8852."),
            new RecapCard("2.4.5.c4", "What happens to properties an initializer leaves out?", "They keep their starting values, so every property needs a sensible one."),
        ],
    };

    private static LessonContent RequiredMembers() => new()
    {
        LessonId = "2.4.6",
        Concept = """
            An object initializer lets you leave out whatever you like, and that's also its weakness. `new Quest { Title = "The Drowned Bell" }` compiles happily and makes a quest whose ID is "". The journal, the saves and the quest log all find quests by ID, so that quest is lost before anyone has played it. A constructor parameter would force the ID to be given, but then you're back to long lists of arguments with no names.

            A **required member** is a property or field marked `required`. Every new must set it in its object initializer, or the program won't compile. You keep the names, and nobody can forget.

            Think of a form where some boxes are marked with a star. The clerk hands the form back if a starred box is empty, but the other boxes are fine to leave blank.

            **Two required properties:**

            ```
            var quest = new Quest
            {
                Id = "Z01-Q003",
                Title = "The Drowned Bell",
            };
            quest.Show();

            class Quest
            {
                public required string Id { get; init; }
                public required string Title { get; init; }
                public int Reward { get; init; } = 50;

                public void Show()
                {
                    Console.WriteLine($"{Id}: {Title}, {Reward} gold");
                }
            }
            ```

            ```text
            Z01-Q003: The Drowned Bell, 50 gold
            ```

            **Piece by piece:**

            - `required` goes after the access modifier and before the type.
            - Id and Title have no `= ""`, and need none. Every quest gets them from its initializer, so the compiler knows they're never left without a string, and there's no warning CS8618.
            - `init` is required's usual partner: the value is given once, as the quest is made, and never changes. A required property with set works too, for a value given at the start that can change later.
            - Reward isn't required, so it keeps its 50 unless an initializer sets it.

            **Leave one out.** In `new Quest { Title = "The Drowned Bell" }`, the ID is missing, and the program won't run: **CS9035**, Required member 'Quest.Id' must be set in the object initializer or attribute constructor. The mistake is caught where the quest is made, before anyone plays.

            **It checks that a value is given, not that it's sensible.** `Id = ""` gives one, so the compiler is satisfied. When a value needs checking, such as an ID that mustn't be blank, a constructor parameter (lesson 2.4.2) or a setter that checks (lesson 2.3.7) is the place for it.

            **With a constructor.** A class can have both. But calling a constructor doesn't count as setting a required member, even if its body sets it, so code that calls the constructor must still set every required member in an initializer. Give each value one way in: a constructor parameter, or a required member, not both.

            **Which to choose.** Use constructor parameters when the class must check the values, or work things out from them, as the object is made. Use required members when the object mostly keeps what it's given, and there are several values, so the names make each new easy to read.

            **The rules:**

            1. Write required after the access modifier: `public required string Id { get; init; }`.
            2. Every new must set every required member in its object initializer.
            3. A required member needs no starting value.
            4. Only mark what the code making the object can set: a public property with init or set, or a public field.
            5. required means "must be given", not "must be sensible".

            **Common mistakes:**

            - Leaving a required member out of the initializer: **CS9035**, naming the member.
            - Setting it on a line of its own after new. That's still CS9035, at the new: the value has to be given as the object is made.
            - Expecting a constructor that sets the member to count. It doesn't, so it's CS9035 again.
            """,
        UnderTheHood = """
            The compiler checks required members at every new. It knows the class's list of required members, and if any of them isn't set in that object initializer, it stops with CS9035. Nothing is checked while the program runs: a program that builds has given every required member a value, everywhere it makes one of these objects.

            The list travels with the compiled class, as a hidden mark on each required member, so even code in another project that makes your objects is checked the same way.

            That's also why a required member doesn't get warning CS8618. The warning is about a constructor finishing with a string still missing. With required, giving the value is the job of the code that makes the object, and the compiler makes sure every one of them does it.

            In other people's code you may meet the attribute `[SetsRequiredMembers]` on a constructor. It's a promise that the constructor sets every required member itself, so code that uses that constructor doesn't have to.

            required arrived in C# 11. Before that, the only way to force a value to be given was a constructor parameter, and you'll see plenty of code written that way.
            """,
        Examples =
        [
            new WorkedExample(
                "A quest that can't lose its ID",
                """
                var quest = new Quest
                {
                    Id = "Z01-Q003",
                    Title = "The Drowned Bell",
                };
                quest.Show();

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                    public int Reward { get; init; } = 50;

                    public void Show()
                    {
                        Console.WriteLine($"{Id}: {Title}, {Reward} gold");
                    }
                }
                """,
                """
                This prints `Z01-Q003: The Drowned Bell, 50 gold`.

                Id and Title are required, so this initializer has to set both, and it does. Reward isn't, so leaving it out gives the usual 50.

                Neither required property has a starting value, and there's no warning: the compiler knows every quest gets both from its initializer.

                **Try this:** delete the line `Id = "Z01-Q003",` and read the error, CS9035. Then put it back, and add `Reward = 120,` as well.
                """),
            new WorkedExample(
                "Required, but free to change",
                """
                var wren = new Companion { Name = "Wren", Role = "Scout" };
                Console.WriteLine(wren.Describe());
                wren.Role = "Pathfinder";
                wren.Loyalty += 15;
                Console.WriteLine(wren.Describe());

                class Companion
                {
                    public required string Name { get; init; }
                    public required string Role { get; set; }
                    public int Loyalty { get; set; } = 20;

                    public string Describe() => $"{Name} the {Role}, loyalty {Loyalty}";
                }
                """,
                """
                This prints `Wren the Scout, loyalty 20` and then `Wren the Pathfinder, loyalty 35`.

                Name is required with init: it must be given and never changes. Role is required with set: it must be given at the start, but a companion can take on a new role later, so line 3 is allowed. Loyalty isn't required, and starts at 20.

                **Try this:** add `wren.Name = "Robin";` and read the error. Name has init, so it can't change after the companion is made.
                """),
            new WorkedExample(
                "One way in for each value",
                """
                var ayla = new Hero("  Ayla ") { Calling = "Ranger" };
                Console.WriteLine($"{ayla.Name}, {ayla.Calling}");

                class Hero
                {
                    public string Name { get; }
                    public required string Calling { get; init; }

                    public Hero(string name)
                    {
                        Name = name.Trim();
                    }
                }
                """,
                """
                This prints `Ayla, Ranger`.

                The name needs tidying as the hero is made, so it comes in through the constructor, which trims it. The calling is kept as it's given, so it's a required property, set by the initializer. Each value has exactly one way in.

                Making a hero with `new Hero("Ayla")` alone wouldn't compile: the constructor runs, but Calling is still required, so it's CS9035.

                **Try this:** try `new Hero("Ayla")` without the braces, and read the error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var potion = new Potion { Heal = 40 };
                Console.WriteLine(potion.Name);

                class Potion
                {
                    public required string Name { get; init; }
                    public int Heal { get; init; } = 25;
                }
                """,
                "What happens when you run this?",
                ["Error CS9035: Name is required, but the initializer doesn't set it", "It prints an empty line", "It prints Potion", "Warning CS8618, and then it prints an empty line"],
                0,
                "required means every new must set it. This one doesn't, so the program never runs."),
            new PredictQuestion(
                """
                var quest = new Quest { Id = "", Title = "The Drowned Bell" };
                Console.WriteLine($"[{quest.Id}] {quest.Title}");

                class Quest
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                }
                """,
                "What does this print?",
                ["[] The Drowned Bell", "Nothing: error CS9035, because Id is empty", "[Z01-Q001] The Drowned Bell", "Nothing: error CS8618"],
                0,
                "Id is set, to an empty string, and that's all required asks for. Checking the value is a job for a constructor or a setter."),
            new PredictQuestion(
                """
                var ring = new Item { Name = "Sea-glass ring" };
                Console.WriteLine($"{ring.Name}: level {ring.Level}");

                class Item
                {
                    public required string Name { get; init; }
                    public int Level { get; init; } = 1;
                }
                """,
                "What does this print?",
                ["Sea-glass ring: level 1", "Error CS9035: Level isn't set", "Sea-glass ring: level 0", "Error CS8852"],
                0,
                "Only Name is required. Level isn't, so leaving it out keeps its starting value, 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "No quest without an ID",
                Prompt = "This quest was made without its ID, and nothing stopped it, so it prints `: The Drowned Bell`. Mark Id and Title as required, and take away their starting values. Sharpen then reports **CS9035** for the missing ID. Give the quest the ID `Z01-Q003`, so it prints `Z01-Q003: The Drowned Bell`.",
                StarterCode = """
                    var quest = new Quest { Title = "The Drowned Bell" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public string Id { get; init; } = "";
                        public string Title { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "Z01-Q003: The Drowned Bell",
                MustContain = ["public required string Id", "public required string Title"],
                MustNotContain = ["= \"\""],
                Hint = "required goes between public and string. Then add Id = \"Z01-Q003\" to the initializer, with a comma.",
                Solution = """
                    var quest = new Quest { Id = "Z01-Q003", Title = "The Drowned Bell" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Every potion has a name",
                Prompt = """
                    Write a class `Potion` with a required `{ get; init; }` property `Name`, and a `{ get; init; }` property `Heal` that starts at 25. Give it a public method `Show`. Make the Ember Tonic, healing 40, and the Mint Draught, which keeps the usual healing, and show both:

                    ```text
                    Ember Tonic heals 40.
                    Mint Draught heals 25.
                    ```
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 25.",
                MustContain = ["public required string Name"],
                MustNotContain = ["heals 40", "heals 25"],
                Hint = "Name has no starting value; Heal does. Each initializer sets Name, and only the tonic's sets Heal.",
                Solution = """
                    var tonic = new Potion { Name = "Ember Tonic", Heal = 40 };
                    var draught = new Potion { Name = "Mint Draught" };
                    tonic.Show();
                    draught.Show();

                    class Potion
                    {
                        public required string Name { get; init; }
                        public int Heal { get; init; } = 25;

                        public void Show()
                        {
                            Console.WriteLine($"{Name} heals {Heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A companion signs on",
                Prompt = """
                    Write a class `Companion` with two required `{ get; init; }` properties, `Name` and `Role`, and a property `Loyalty` with get and set that starts at 20. Give it a public method `Describe`. Make Wren the Scout, describe her, add 10 to her loyalty with `+=`, and describe her again:

                    ```text
                    Wren the Scout, loyalty 20
                    Wren the Scout, loyalty 30
                    ```
                    """,
                ExpectedOutput = "Wren the Scout, loyalty 20\nWren the Scout, loyalty 30",
                MustContain = ["public required string Name", "public required string Role", "Loyalty += 10"],
                MustNotContain = ["loyalty 20", "loyalty 30"],
                Hint = "Loyalty has set, so wren.Loyalty += 10; works after she's made. Name and Role have init, so they're set only in the initializer.",
                Solution = """
                    var wren = new Companion { Name = "Wren", Role = "Scout" };
                    wren.Describe();
                    wren.Loyalty += 10;
                    wren.Describe();

                    class Companion
                    {
                        public required string Name { get; init; }
                        public required string Role { get; init; }
                        public int Loyalty { get; set; } = 20;

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} the {Role}, loyalty {Loyalty}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Names instead of a long list",
                Prompt = "Which number is the wolf's health, and which its damage? You can't tell where the wolf is made. Replace the constructor with four required `{ get; init; }` properties, and make the wolf with an object initializer instead, one property per line. The output stays `Grey wolf (Beast): 50 health, hits for 8`.",
                StarterCode = """
                    var wolf = new Foe("Grey wolf", "Beast", 50, 8);
                    Console.WriteLine($"{wolf.Name} ({wolf.Family}): {wolf.Health} health, hits for {wolf.Damage}");

                    class Foe
                    {
                        public string Name { get; }
                        public string Family { get; }
                        public int Health { get; }
                        public int Damage { get; }

                        public Foe(string name, string family, int health, int damage)
                        {
                            Name = name;
                            Family = family;
                            Health = health;
                            Damage = damage;
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf (Beast): 50 health, hits for 8",
                MustContain = ["public required string Name", "public required int Damage", "Damage = 8"],
                MustNotContain = ["public Foe("],
                Hint = "Each property becomes public required, its type, its name and { get; init; }. Then delete the constructor, and give new an initializer with four lines.",
                Solution = """
                    var wolf = new Foe
                    {
                        Name = "Grey wolf",
                        Family = "Beast",
                        Health = 50,
                        Damage = 8,
                    };
                    Console.WriteLine($"{wolf.Name} ({wolf.Family}): {wolf.Health} health, hits for {wolf.Damage}");

                    class Foe
                    {
                        public required string Name { get; init; }
                        public required string Family { get; init; }
                        public required int Health { get; init; }
                        public required int Damage { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: gear",
                Prompt = """
                    Without looking back, write an enum `GearSlot` with `Weapon`, `Chest` and `Head`, and a class `Gear` with a required `{ get; init; }` property `Name`, a required `{ get; init; }` property `Slot` of type GearSlot, and a `{ get; init; }` property `Level` that starts at 1. Give it a public method `Show`. Make an Iron sword for the Weapon slot at level 10, and a Leather cap for the Head slot at the usual level:

                    ```text
                    Iron sword: Weapon, level 10
                    Leather cap: Head, level 1
                    ```
                    """,
                ExpectedOutput = "Iron sword: Weapon, level 10\nLeather cap: Head, level 1",
                MustContain = ["public required string Name", "public required GearSlot Slot"],
                MustNotContain = ["level 10", "Head, level"],
                Hint = "Slot = GearSlot.Weapon sets the enum property in the initializer. The enum goes after the class.",
                Solution = """
                    var sword = new Gear { Name = "Iron sword", Slot = GearSlot.Weapon, Level = 10 };
                    var cap = new Gear { Name = "Leather cap", Slot = GearSlot.Head };
                    sword.Show();
                    cap.Show();

                    class Gear
                    {
                        public required string Name { get; init; }
                        public required GearSlot Slot { get; init; }
                        public int Level { get; init; } = 1;

                        public void Show()
                        {
                            Console.WriteLine($"{Name}: {Slot}, level {Level}");
                        }
                    }

                    enum GearSlot
                    {
                        Weapon,
                        Chest,
                        Head,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A name to tidy, a calling to keep",
                Prompt = """
                    Write a class `Hero` with a read-only property `Name`, set by a constructor that trims the name it's given, a required `{ get; init; }` property `Calling`, and a property `Gold` with get and set. Give it a public method `Describe`. Make `"  Ayla "` a Ranger with 12 gold, and Bram a Guardian, each with the constructor and an initializer:

                    ```text
                    Ayla the Ranger, 12 gold
                    Bram the Guardian, 0 gold
                    ```
                    """,
                ExpectedOutput = "Ayla the Ranger, 12 gold\nBram the Guardian, 0 gold",
                MustContain = ["public Hero(string", "public required string Calling"],
                MustNotContain = ["12 gold", "0 gold"],
                Hint = "The name goes in the brackets after new, and Calling and Gold in the braces after them.",
                Solution = """
                    var ayla = new Hero("  Ayla ") { Calling = "Ranger", Gold = 12 };
                    var bram = new Hero("Bram") { Calling = "Guardian" };
                    ayla.Describe();
                    bram.Describe();

                    class Hero
                    {
                        public string Name { get; }
                        public required string Calling { get; init; }
                        public int Gold { get; set; }

                        public Hero(string name)
                        {
                            Name = name.Trim();
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} the {Calling}, {Gold} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "IDs that tell the truth",
                Prompt = """
                    In Emberfall, a quest's ID says where it is: Z01-Q003 is zone 1, quest 3. Write a class `Quest` with three required `{ get; init; }` properties, `Zone` and `Number`, which are ints, and `Title`, and a computed property `Id` that builds the ID with the D2 and D3 formats (lesson 1.11.9). Give it a public method `Show`. Make The Drowned Bell, zone 1, quest 3, and Ashes on the Wind, zone 4, quest 12:

                    ```text
                    Z01-Q003: The Drowned Bell
                    Z04-Q012: Ashes on the Wind
                    ```

                    Because the ID is worked out from the zone and number, it can never disagree with them.
                    """,
                ExpectedOutput = "Z01-Q003: The Drowned Bell\nZ04-Q012: Ashes on the Wind",
                MustContain = ["public required int Zone", "public string Id =>", ":D2}"],
                MustNotContain = ["Z01-Q003", "Z04-Q012"],
                Hint = "Id is public string Id => followed by a $ string with {Zone:D2} and {Number:D3} in it.",
                Solution = """
                    var bell = new Quest { Zone = 1, Number = 3, Title = "The Drowned Bell" };
                    var ashes = new Quest { Zone = 4, Number = 12, Title = "Ashes on the Wind" };
                    bell.Show();
                    ashes.Show();

                    class Quest
                    {
                        public required int Zone { get; init; }
                        public required int Number { get; init; }
                        public required string Title { get; init; }

                        public string Id => $"Z{Zone:D2}-Q{Number:D3}";

                        public void Show()
                        {
                            Console.WriteLine($"{Id}: {Title}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's guest book",
                Prompt = """
                    At every inn in Emberfall a night costs 1 gold, and a meal costs 1 gold too. A guest who stays 3 nights or more gets one meal free.

                    Write a class `Guest` with two required `{ get; init; }` properties, `Name` and `Room`, and two more `{ get; init; }` properties, `Nights`, which starts at 1, and `Meals`, which starts at 0. Add a computed property `Bill` that keeps the inn's prices and its free meal, and a public method `Line` that returns the guest's line in the book, with `night` or `nights` and `meal` or `meals` to fit the numbers.

                    Make three guests: Ayla in room 1 for 2 nights with 1 meal, Bram in room 2 with the usual stay, and Wren in room 4 for 3 nights with 3 meals. Print the book and the inn's takings:

                    ```text
                    THE EMBER AND ASH: GUEST BOOK
                    Room 1: Ayla, 2 nights, 1 meal: 3 gold
                    Room 2: Bram, 1 night, 0 meals: 1 gold
                    Room 4: Wren, 3 nights, 3 meals: 5 gold
                    Takings: 9 gold
                    ```
                    """,
                ExpectedOutput = "THE EMBER AND ASH: GUEST BOOK\nRoom 1: Ayla, 2 nights, 1 meal: 3 gold\nRoom 2: Bram, 1 night, 0 meals: 1 gold\nRoom 4: Wren, 3 nights, 3 meals: 5 gold\nTakings: 9 gold",
                MustContain = ["public required string Name", "public required int Room", "public int Bill =>"],
                MustNotContain = ["Takings: 9", "5 gold"],
                Hint = "In Bill, the meals that are paid for are Meals - 1 for a long stay, but never below 0: Math.Max helps. ?: picks each word in Line.",
                Solution = """
                    var ayla = new Guest { Name = "Ayla", Room = 1, Nights = 2, Meals = 1 };
                    var bram = new Guest { Name = "Bram", Room = 2 };
                    var wren = new Guest { Name = "Wren", Room = 4, Nights = 3, Meals = 3 };

                    Console.WriteLine("THE EMBER AND ASH: GUEST BOOK");
                    Console.WriteLine(ayla.Line());
                    Console.WriteLine(bram.Line());
                    Console.WriteLine(wren.Line());
                    Console.WriteLine($"Takings: {ayla.Bill + bram.Bill + wren.Bill} gold");

                    class Guest
                    {
                        public required string Name { get; init; }
                        public required int Room { get; init; }
                        public int Nights { get; init; } = 1;
                        public int Meals { get; init; }

                        public int Bill => Nights + (Nights >= 3 ? Math.Max(Meals - 1, 0) : Meals);

                        public string Line()
                        {
                            string nights = Nights == 1 ? "night" : "nights";
                            string meals = Meals == 1 ? "meal" : "meals";
                            return $"Room {Room}: {Name}, {Nights} {nights}, {Meals} {meals}: {Bill} gold";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.6.d1",
                Prompt = "This should print `Z02-Q001: Wolves at the Mill`, but Sharpen reports **CS9035**: Required member 'Quest.Title' must be set in the object initializer or attribute constructor. Fix it.",
                BrokenCode = """
                    var quest = new Quest { Id = "Z02-Q001" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
                ExpectedOutput = "Z02-Q001: Wolves at the Mill",
                Hint = "Every required member must be set in the initializer. Which one is missing?",
                Solution = """
                    var quest = new Quest { Id = "Z02-Q001", Title = "Wolves at the Mill" };
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.6.d2",
                Prompt = "This should print `Ember Tonic heals 40.` Sharpen reports **CS9035**: Required member 'Potion.Name' must be set in the object initializer or attribute constructor, although the very next line sets it. Fix it.",
                BrokenCode = """
                    var potion = new Potion { Heal = 40 };
                    potion.Name = "Ember Tonic";
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");

                    class Potion
                    {
                        public required string Name { get; set; }
                        public int Heal { get; set; } = 25;
                    }
                    """,
                ExpectedOutput = "Ember Tonic heals 40.",
                Hint = "A required member has to be given as the object is made, in the initializer. A line afterwards is too late, even with set.",
                Solution = """
                    var potion = new Potion { Name = "Ember Tonic", Heal = 40 };
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");

                    class Potion
                    {
                        public required string Name { get; set; }
                        public int Heal { get; set; } = 25;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does required on a property mean?",
                null,
                ["Every new must set it in its object initializer, or the program won't compile", "It must have a starting value", "It can never change", "The constructor must set it"],
                0,
                "required makes the code that creates the object give the value, by name, in its initializer. Leaving it out is CS9035."),
            new QuizQuestion(
                "Why doesn't a required string property need = \"\"?",
                null,
                ["Every object gets it from its initializer, so it's never left without a string", "required properties can't be strings", "The compiler fills in \"\" for you", "It does need one, or you get CS9035"],
                0,
                "The compiler checks every new, so no object can be made without the value. That's why there's no CS8618 warning."),
            new QuizQuestion(
                "Does Id = \"\" in an initializer satisfy required?",
                null,
                ["Yes: required checks that it's set, not what it's set to", "No: a required string can't be empty", "Only if Id also has a starting value", "No: it's warning CS8618"],
                0,
                "required only makes sure a value is given. To refuse a blank ID, check it in a constructor or a setter."),
            new QuizQuestion(
                "Name is required, and Hero's constructor sets it too. Does new Hero(\"Ayla\") compile?",
                null,
                ["No: the initializer must still set Name, because calling a constructor doesn't count", "Yes: the constructor set it", "Yes, but Name ends up empty", "Only if Name has init"],
                0,
                "Calling a constructor doesn't count as setting a required member, so it's CS9035. Give each value one way in."),
            new QuizQuestion(
                "When are required members a better choice than constructor parameters?",
                null,
                ["When the object mostly keeps several values as they're given, and names make each new easier to read", "When the values need checking as the object is made", "When there's only one value", "Never: a constructor is always better"],
                0,
                "Required members give you names at every new and still guarantee each value is given. Constructors suit values that need checking or working out."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.6.c1", "What is a required member?", "A property or field marked required. Every new must set it in its object initializer, or it won't compile: CS9035."),
            new RecapCard("2.4.6.c2", "Does a required property need a starting value?", "No. Every object gets it from its initializer, so there's no CS8618 warning."),
            new RecapCard("2.4.6.c3", "Does required check that the value makes sense?", "No, only that it's given. Checks belong in a constructor or a setter."),
            new RecapCard("2.4.6.c4", "Constructor parameters or required members?", "Parameters when the class must check values or work things out; required members when it mostly keeps several named values."),
        ],
    };

    private static LessonContent PrimaryConstructors() => new()
    {
        LessonId = "2.4.7",
        Concept = """
            Many constructors do nothing but copy their parameters into properties: `Name = name; Damage = damage;`. With three or four values, that's a lot of lines saying very little. A **primary constructor** puts the parameters right after the class's name, as in `class Sword(string name, int damage)`, and the whole class can use them. There's no constructor body to write.

            Think of a recipe card that lists its ingredients at the top. Every step below can use them by name, without first saying "take the flour you were given and put it in a bowl".

            **A class with a primary constructor:**

            ```
            var blade = new Sword("Emberbrand", 14);
            Console.WriteLine(blade.Describe());

            class Sword(string name, int damage)
            {
                public string Name { get; } = name;
                public int Damage { get; } = damage;

                public string Describe() => $"{Name}: {Damage} damage";
            }
            ```

            ```text
            Emberbrand: 14 damage
            ```

            **Piece by piece:**

            - `(string name, int damage)` after the class's name are its constructor's parameters. Every new must pass them, just as before: `new Sword("Emberbrand", 14)`.
            - `= name` gives the property its starting value from the parameter. An ordinary starting value can't read other members (CS0236), but it can read these parameters, because they're what new was given.
            - There's no constructor body. C# writes the constructor for you: it takes the parameters, and the starting values do the rest.
            - It does the same job as the Sword in lesson 2.4.2, in four fewer lines.

            **Parameters in methods.** A method can use the parameters directly, too:

            ```
            class Lantern(int oil)
            {
                public void Burn()
                {
                    oil--;
                    Console.WriteLine($"Oil left: {oil}");
                }
            }
            ```

            When a method uses a parameter, C# keeps it for as long as the object lives, so each lantern remembers its own oil. And it can change, as `oil--` shows. That's handy for state, but it means a parameter can't promise to stay the same. If a value must never change, copy it into a read-only property or a readonly field, and use that.

            **Parameters, not members.** Code outside the class can't see them: `lantern.oil` is **CS1061**, 'Lantern' does not contain a definition for 'oil'. To let other code read a value, give the class a property made from the parameter, as Sword does.

            **Checks go in the starting values.** With no body, there's nowhere for an if, so work the check into the starting value: `public int Level { get; } = Math.Clamp(level, 1, 60);`.

            **Other constructors must chain to it.** A class with a primary constructor can have more constructors, but each must chain to the primary one with `: this(...)`, so its parameters always get values. There's no free empty constructor either. `public Sword() : this("Rusty blade", 3) { }` is fine.

            **One job for each parameter.** Use a parameter for starting values or in methods, not both. If it does both, the object ends up with two copies, the property and the one the methods change, and they drift apart. The compiler warns with **CS9124**, which says the parameter is captured into the state of the enclosing type and its value is also used to initialize a field, property, or event.

            **When to use one.** Primary constructors suit small classes that mostly keep what they're given. When making an object takes several steps of checking and working out, an ordinary constructor's body is clearer. Records, in unit 2.12, put brackets after the name too, with one difference that unit explains.

            **The rules:**

            1. Write the parameters after the class's name: `class Sword(string name, int damage)`.
            2. Use them in starting values or in methods, anywhere in the class, but give each one only one of those jobs.
            3. Every new must pass them; there's no free empty constructor.
            4. Any other constructor must chain to the primary one with `: this(...)`.
            5. They're parameters, not members: code outside can't see them, and methods can change them. Copy into a read-only property whatever others need to read, or whatever must never change.

            **Common mistakes:**

            - Using a parameter from outside the class: **CS1061**. Add a property.
            - Another constructor that doesn't chain: **CS8862**, A constructor declared in a type with parameter list must have 'this' constructor initializer.
            - new without the arguments: **CS7036**, as for any constructor that needs them.
            - A parameter used for a starting value and in a method: warning **CS9124**.
            - A parameter that nothing uses: warning **CS9113**, Parameter 'level' is unread.
            """,
        UnderTheHood = """
            The compiler turns a primary constructor into an ordinary constructor with the same parameters. What happens to each parameter depends on how the class uses it.

            - Used only in starting values: nothing extra. The starting values run inside that constructor, where the parameter is at hand, exactly like an ordinary constructor's parameter.
            - Used in a method or a property's code: the compiler adds a hidden private field to the class, with a name you can't type, and copies the parameter into it as the object is made. Every use in a method reads or changes that field.

            That's why a parameter used in a method can change and remember the change: it's really a field. It's also why CS9124 exists. A parameter used both ways is copied twice, once into the hidden field and once into the property, and from then on the two copies are separate.

            Primary constructors came to classes in C# 12. Records, in unit 2.12, had them first; there, each parameter also becomes a public property, which is the difference that unit explains.
            """,
        Examples =
        [
            new WorkedExample(
                "A sword in five lines",
                """
                var blade = new Sword("Emberbrand", 14);
                Console.WriteLine(blade.Describe());

                class Sword(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;

                    public string Describe() => $"{Name}: {Damage} damage";
                }
                """,
                """
                This prints `Emberbrand: 14 damage`.

                new passes "Emberbrand" and 14 to the primary constructor's parameters. The properties' starting values copy them, so Name and Damage are set before new hands the sword back. Describe uses the properties, not the parameters.

                Each parameter has one job here: it gives a property its starting value, and nothing else uses it.

                **Try this:** add `Console.WriteLine(blade.name);` at the top, and read the error, CS1061. name is a parameter, not a member.
                """),
            new WorkedExample(
                "A parameter that changes",
                """
                var lantern = new Lantern(3);
                lantern.Burn();
                lantern.Burn();

                class Lantern(int oil)
                {
                    public void Burn()
                    {
                        oil--;
                        Console.WriteLine($"Oil left: {oil}");
                    }
                }
                """,
                """
                This prints `Oil left: 2` and then `Oil left: 1`.

                Burn uses oil, so C# keeps it for as long as the lantern lives. The first Burn takes it from 3 to 2, and the second finds 2 and takes it to 1. The lantern remembers, just as it would with a field.

                **Try this:** make a second lantern with 10 oil and burn it once. Each lantern keeps its own oil.
                """),
            new WorkedExample(
                "A check, and a second constructor",
                """
                var ayla = new Hero("Ayla", 75);
                var stranger = new Hero();
                Console.WriteLine(ayla.Describe());
                Console.WriteLine(stranger.Describe());

                class Hero(string name, int level)
                {
                    public string Name { get; } = name.Trim();
                    public int Level { get; } = Math.Clamp(level, 1, 60);

                    public Hero() : this("Stranger", 1)
                    {
                    }

                    public string Describe() => $"{Name}, level {Level}";
                }
                """,
                """
                This prints `Ayla, level 60` and then `Stranger, level 1`.

                The checks are in the starting values: the name is trimmed, and the level is clamped, so 75 becomes 60. There's no body to put an if in, so a value that needs checking is checked as it's copied.

                `Hero()` chains to the primary constructor with `: this("Stranger", 1)`. It has to: every Hero must go through the primary constructor, so name and level always get values.

                **Try this:** delete `: this("Stranger", 1)` and read the error, CS8862.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var torch = new Torch(4);
                torch.Burn(1);
                torch.Burn(2);

                class Torch(int hours)
                {
                    public void Burn(int used)
                    {
                        hours -= used;
                        Console.WriteLine($"Hours left: {hours}");
                    }
                }
                """,
                "What does this print?",
                ["Hours left: 3, then Hours left: 1", "Hours left: 3, then Hours left: 2", "Nothing: a parameter can't be changed", "Hours left: 4, then Hours left: 4"],
                0,
                "Burn uses hours, so C# keeps it for the torch's whole life, and it remembers each change: 4, then 3, then 1."),
            new PredictQuestion(
                """
                var sword = new Sword("Thorn", 6);
                Console.WriteLine(sword.name);

                class Sword(string name, int damage)
                {
                    public string Name { get; } = name;
                    public int Damage { get; } = damage;
                }
                """,
                "What happens when you run this?",
                ["Error CS1061: name is a parameter, not a member of Sword", "It prints Thorn", "It prints an empty line", "Error CS0122: name is private"],
                0,
                "Primary constructor parameters belong to the class's code, not to its objects. Code outside reads the property Name instead."),
            new PredictQuestion(
                """
                var purse = new Purse(100);
                purse.Spend(30);
                Console.WriteLine(purse.Gold);

                class Purse(int gold)
                {
                    public int Gold { get; } = gold;

                    public void Spend(int price)
                    {
                        gold -= price;
                    }
                }
                """,
                "What does this print? (The compiler also gives warning CS9124.)",
                ["100", "70", "130", "Nothing: error CS9124"],
                0,
                "gold has two jobs, so there are two copies. Gold copied it once, at the start. Spend changes the other copy, which Gold never sees."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Shorten the sword",
                Prompt = "This Sword's constructor only copies its parameters. Rewrite the class with a primary constructor, `class Sword(string name, int damage)`, giving each property its starting value from a parameter, and delete the old constructor. The output stays `Emberbrand: 14 damage`.",
                StarterCode = """
                    var blade = new Sword("Emberbrand", 14);
                    Console.WriteLine($"{blade.Name}: {blade.Damage} damage");

                    class Sword
                    {
                        public string Name { get; }
                        public int Damage { get; }

                        public Sword(string name, int damage)
                        {
                            Name = name;
                            Damage = damage;
                        }
                    }
                    """,
                ExpectedOutput = "Emberbrand: 14 damage",
                MustContain = ["class Sword(string name, int damage)"],
                MustNotContain = ["public Sword("],
                Hint = "Move the parameters up beside the class's name, then end each property with = and its parameter.",
                Solution = """
                    var blade = new Sword("Emberbrand", 14);
                    Console.WriteLine($"{blade.Name}: {blade.Damage} damage");

                    class Sword(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Potions, the short way",
                Prompt = """
                    Write a class `Potion` with a primary constructor that takes a name and an amount of healing, read-only properties `Name` and `Heal` made from them, and a public method `Show`. Make the Ember Tonic, healing 40, and the Mint Draught, healing 15:

                    ```text
                    Ember Tonic heals 40.
                    Mint Draught heals 15.
                    ```
                    """,
                ExpectedOutput = "Ember Tonic heals 40.\nMint Draught heals 15.",
                MustContain = ["class Potion(string name, int heal)"],
                MustNotContain = ["public Potion(", "heals 40"],
                Hint = "class Potion(string name, int heal), then each property gets = name or = heal. Show reads the properties.",
                Solution = """
                    var tonic = new Potion("Ember Tonic", 40);
                    var draught = new Potion("Mint Draught", 15);
                    tonic.Show();
                    draught.Show();

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;

                        public void Show()
                        {
                            Console.WriteLine($"{Name} heals {Heal}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A lantern that remembers",
                Prompt = """
                    Write a class `Lantern` with a primary constructor that takes its oil, and no fields of its own. Give it a public method `Burn`: if the oil is 0, it prints `The lantern is dark.`; otherwise it takes one away, using the parameter, and prints what's left. Make a lantern with 2 oil and burn it three times:

                    ```text
                    Oil left: 1
                    Oil left: 0
                    The lantern is dark.
                    ```
                    """,
                ExpectedOutput = "Oil left: 1\nOil left: 0\nThe lantern is dark.",
                MustContain = ["class Lantern(int oil)", "oil--"],
                MustNotContain = ["_oil", "Oil left: 1"],
                Hint = "Burn uses oil directly, so C# keeps it for the lantern's life. A guard clause handles the dark lantern first.",
                Solution = """
                    var lantern = new Lantern(2);
                    lantern.Burn();
                    lantern.Burn();
                    lantern.Burn();

                    class Lantern(int oil)
                    {
                        public void Burn()
                        {
                            if (oil == 0)
                            {
                                Console.WriteLine("The lantern is dark.");
                                return;
                            }

                            oil--;
                            Console.WriteLine($"Oil left: {oil}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Foes, checked as they're copied",
                Prompt = """
                    Write a class `Foe` with a primary constructor that takes a name and a level. Give it a read-only property `Name`, a read-only property `Level` whose starting value keeps the level between 1 and 9 with Math.Clamp, and a computed property `MaxHealth` that's 30 + Level × 10. Make a grey wolf at level 2 and a tusked boar at level 12, and print each from the top of the program:

                    ```text
                    Grey wolf, level 2: 50 health
                    Tusked boar, level 9: 120 health
                    ```
                    """,
                ExpectedOutput = "Grey wolf, level 2: 50 health\nTusked boar, level 9: 120 health",
                MustContain = ["class Foe(string name, int level)", "Math.Clamp(level, 1, 9)"],
                MustNotContain = ["120", "50 health"],
                Hint = "MaxHealth is public int MaxHealth => followed by the sum. It reads the Level property, which already holds the clamped level.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 2);
                    var boar = new Foe("Tusked boar", 12);
                    Console.WriteLine($"{wolf.Name}, level {wolf.Level}: {wolf.MaxHealth} health");
                    Console.WriteLine($"{boar.Name}, level {boar.Level}: {boar.MaxHealth} health");

                    class Foe(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = Math.Clamp(level, 1, 9);
                        public int MaxHealth => 30 + Level * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the companion who always comes",
                Prompt = """
                    Without looking back, write a class `Companion` with a primary constructor that takes a name and a role, read-only properties `Name` and `Role` made from them, and a public method `Describe`. Add a second constructor with empty brackets that chains with `: this("Wren", "Scout")`, for the companion who always comes along. Make Tobin the Healer, and a companion with empty brackets:

                    ```text
                    Tobin the Healer
                    Wren the Scout
                    ```
                    """,
                ExpectedOutput = "Tobin the Healer\nWren the Scout",
                MustContain = ["class Companion(string name, string role)", ": this(\"Wren\", \"Scout\")"],
                MustNotContain = ["Tobin the", "Wren the"],
                Hint = "The second constructor is public Companion(), then the chain, then an empty body.",
                Solution = """
                    var tobin = new Companion("Tobin", "Healer");
                    var wren = new Companion();
                    tobin.Describe();
                    wren.Describe();

                    class Companion(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;

                        public Companion() : this("Wren", "Scout")
                        {
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} the {Role}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One purse, one copy",
                Prompt = "This should print `Gold: 70`, but it prints `Gold: 100`, and Sharpen warns **CS9124**: the parameter is captured into the state of the enclosing type and its value is also used to initialize a field, property, or event. gold has two jobs, so the purse has two copies of its gold, and Spend changes the one Gold never reads. Give it one job: make Gold a computed property, `public int Gold => gold;`, so it reads the copy Spend changes.",
                StarterCode = """
                    var purse = new Purse(100);
                    purse.Spend(30);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; } = gold;

                        public void Spend(int price)
                        {
                            gold -= price;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 70",
                MustContain = ["public int Gold => gold;"],
                MustNotContain = ["= gold;"],
                Hint = "A computed property works its value out each time it's read, so it always sees what Spend left behind.",
                Solution = """
                    var purse = new Purse(100);
                    purse.Spend(30);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold => gold;

                        public void Spend(int price)
                        {
                            gold -= price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mounts and their ground",
                Prompt = """
                    Write an enum `MountKind` with `Horse`, `Ram` and `Strider`, and a class `Mount` with a primary constructor that takes a name and a kind. It has four read-only properties: `Name` and `Kind`, made from the parameters, and `Speed` and `Ground`, whose starting values are switch expressions on the kind. A horse has speed 3 and is best on roads, a ram speed 2 on mountains, and a strider speed 4 in marshes. Give it a public method `Describe`. Make Bramble the horse and Crag the ram:

                    ```text
                    Bramble the Horse: speed 3, best on roads
                    Crag the Ram: speed 2, best on mountains
                    ```
                    """,
                ExpectedOutput = "Bramble the Horse: speed 3, best on roads\nCrag the Ram: speed 2, best on mountains",
                MustContain = ["class Mount(string name, MountKind kind)", "switch"],
                MustNotContain = ["speed 3", "speed 2"],
                Hint = "A starting value can be a whole switch expression: public int Speed { get; } = kind switch { ... };. The enum goes after the class.",
                Solution = """
                    var bramble = new Mount("Bramble", MountKind.Horse);
                    var crag = new Mount("Crag", MountKind.Ram);
                    bramble.Describe();
                    crag.Describe();

                    class Mount(string name, MountKind kind)
                    {
                        public string Name { get; } = name;
                        public MountKind Kind { get; } = kind;

                        public int Speed { get; } = kind switch
                        {
                            MountKind.Horse => 3,
                            MountKind.Ram => 2,
                            _ => 4,
                        };

                        public string Ground { get; } = kind switch
                        {
                            MountKind.Horse => "roads",
                            MountKind.Ram => "mountains",
                            _ => "marshes",
                        };

                        public void Describe()
                        {
                            Console.WriteLine($"{Name} the {Kind}: speed {Speed}, best on {Ground}");
                        }
                    }

                    enum MountKind
                    {
                        Horse,
                        Ram,
                        Strider,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    Write a class `Fighter` with a primary constructor that takes a name, a might and a health. Give each parameter one job:

                    - `name` and `might` give the read-only properties `Name` and `Might` their starting values, with might at least 1;
                    - `health` is used only in the class's code: a computed property `IsStanding`, true while health is above 0, and a public method `TakeHit`, which takes damage, never lets health go below 0, prints the hit, and prints that the fighter falls when it reaches 0.

                    At the top, Ayla, with 12 might and 40 health, duels a grey wolf with 9 might and 30 health. Each round, print the round's number; Ayla strikes the wolf with her might, and then, if it's still standing, the wolf strikes her with its own. Keep going while both stand, then print who wins:

                    ```text
                    Round 1
                    Grey wolf takes 12. Health: 18
                    Ayla takes 9. Health: 31
                    Round 2
                    Grey wolf takes 12. Health: 6
                    Ayla takes 9. Health: 22
                    Round 3
                    Grey wolf takes 12. Health: 0
                    Grey wolf falls.
                    Ayla wins.
                    ```
                    """,
                ExpectedOutput = "Round 1\nGrey wolf takes 12. Health: 18\nAyla takes 9. Health: 31\nRound 2\nGrey wolf takes 12. Health: 6\nAyla takes 9. Health: 22\nRound 3\nGrey wolf takes 12. Health: 0\nGrey wolf falls.\nAyla wins.",
                MustContain = ["class Fighter(string name, int might, int health)", "IsStanding"],
                MustNotContain = ["_health", "Health: 18"],
                Hint = "The loop at the top reads ayla.Might and passes it to wolf.TakeHit, and the other way round. A while loop with && keeps going while both stand.",
                Solution = """
                    var ayla = new Fighter("Ayla", 12, 40);
                    var wolf = new Fighter("Grey wolf", 9, 30);

                    int round = 1;
                    while (ayla.IsStanding && wolf.IsStanding)
                    {
                        Console.WriteLine($"Round {round}");
                        wolf.TakeHit(ayla.Might);
                        if (wolf.IsStanding)
                        {
                            ayla.TakeHit(wolf.Might);
                        }

                        round++;
                    }

                    Console.WriteLine(ayla.IsStanding ? $"{ayla.Name} wins." : $"{wolf.Name} wins.");

                    class Fighter(string name, int might, int health)
                    {
                        public string Name { get; } = name;
                        public int Might { get; } = Math.Max(might, 1);
                        public bool IsStanding => health > 0;

                        public void TakeHit(int damage)
                        {
                            health = Math.Max(health - damage, 0);
                            Console.WriteLine($"{Name} takes {damage}. Health: {health}");
                            if (health == 0)
                            {
                                Console.WriteLine($"{Name} falls.");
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
                Id = "2.4.7.d1",
                Prompt = "A hero made with empty brackets should be a level 1 Stranger, so this should print `Stranger, level 1`. Sharpen reports **CS8862**: A constructor declared in a type with parameter list must have 'this' constructor initializer. Fix the second constructor.",
                BrokenCode = """
                    var stranger = new Hero();
                    Console.WriteLine(stranger.Describe());

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public Hero()
                        {
                        }

                        public string Describe() => $"{Name}, level {Level}";
                    }
                    """,
                ExpectedOutput = "Stranger, level 1",
                Hint = "Every constructor in this class has to go through the primary one, passing it a name and a level.",
                Solution = """
                    var stranger = new Hero();
                    Console.WriteLine(stranger.Describe());

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public Hero() : this("Stranger", 1)
                        {
                        }

                        public string Describe() => $"{Name}, level {Level}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.7.d2",
                Prompt = "This should print `Oil: 2`, but Sharpen reports **CS1061**: 'Lantern' does not contain a definition for 'oil'. Add a computed property `Oil` that gives the lantern's oil, and use it at the top.",
                BrokenCode = """
                    var lantern = new Lantern(3);
                    lantern.Burn();
                    Console.WriteLine($"Oil: {lantern.oil}");

                    class Lantern(int oil)
                    {
                        public void Burn()
                        {
                            oil--;
                        }
                    }
                    """,
                ExpectedOutput = "Oil: 2",
                Hint = "oil is a parameter, so only the class's own code can use it. public int Oil => oil; lets other code read it.",
                Solution = """
                    var lantern = new Lantern(3);
                    lantern.Burn();
                    Console.WriteLine($"Oil: {lantern.Oil}");

                    class Lantern(int oil)
                    {
                        public int Oil => oil;

                        public void Burn()
                        {
                            oil--;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does class Sword(string name, int damage) declare?",
                null,
                ["A class with a primary constructor: every new must pass a name and a damage", "A class with two public fields, name and damage", "A method called Sword", "A class that can't be made with new"],
                0,
                "The brackets after the class's name are its primary constructor's parameters. new Sword(\"Thorn\", 6) passes them."),
            new QuizQuestion(
                "Where can a primary constructor's parameters be used?",
                null,
                ["Anywhere in the class: in starting values and in methods", "Only in a constructor's body", "Anywhere in the program", "Only in properties with init"],
                0,
                "They're in scope across the whole class. Code outside the class can't see them at all."),
            new QuizQuestion(
                "Hero is class Hero(string name). What does hero.name give, from outside the class?",
                null,
                ["Error CS1061: name is a parameter, not a member", "The hero's name", "An empty string", "The name, but it can't be changed"],
                0,
                "Parameters aren't members of the object. Give the class a property, such as public string Name { get; } = name;, for other code to read."),
            new QuizQuestion(
                "A class is declared class Hero(string name), and has public Hero() { } as well. What's wrong?",
                null,
                ["Hero() must chain to the primary constructor with : this(...): CS8862", "Nothing: a class can have two constructors", "A class with a primary constructor can't have other constructors", "Hero() needs a parameter"],
                0,
                "Every way of making a Hero has to go through the primary constructor, so its parameters always get values."),
            new QuizQuestion(
                "Why does CS9124 warn about a parameter that sets a property and is also changed in a method?",
                null,
                ["The object gets two copies of the value, which drift apart once the method changes one", "Parameters can never be changed", "Properties can't get starting values from parameters", "It's only a warning about speed"],
                0,
                "The property copies the value once, at the start; the method changes C#'s hidden copy. Give each parameter one job."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.7.c1", "What is a primary constructor?", "Parameters written right after the class's name, as in class Sword(string name, int damage). The whole class can use them."),
            new RecapCard("2.4.7.c2", "How does code outside read a primary constructor parameter?", "It can't. Give the class a property made from it, such as public string Name { get; } = name;."),
            new RecapCard("2.4.7.c3", "What must any other constructor in such a class do?", "Chain to the primary constructor with : this(...), or it's CS8862."),
            new RecapCard("2.4.7.c4", "Can a primary constructor parameter change?", "Yes, if a method changes it: C# keeps it in a hidden field. Copy values that must never change into read-only properties."),
        ],
    };

    private static LessonContent ProjectTheCharacterCreator() => new()
    {
        LessonId = "2.4.8",
        Concept = """
            **What you'll build:** a character creator for Emberfall. The player names their hero, then picks a race and a calling, which is Emberfall's word for a character's class, so it's never mixed up with a C# class. The creator builds the hero, works out their health and shows their sheet. If the player doesn't like it, they start again. Then a companion joins, made in one line.

            It uses the whole unit, and no new C#: a primary constructor for races, required members and object initializers for callings, and a Character class whose constructors keep its rules, with a chain for the usual starting level.

            **A sample run.** The questions are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `Ayla`, `elf`, `ranger`, `no`, `Ayla`, `Dwarf`, `LEY-MAGE` and `yes`, it prints:

            ```text
            EMBERFALL: CREATE YOUR HERO
            Name your hero:
            Choose a race: human, dwarf or elf
            Elf: sees in the dark (+0 Vigour)
            Choose a calling: guardian, ranger or ley-mage
            Ranger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3

            == Ayla, level 1 Elf Ranger ==
            Health 94 | Resource: focus | Weakness: fragile up close
            Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3
            Trait: sees in the dark
            Is this your hero? (yes or no)
            Name your hero:
            Choose a race: human, dwarf or elf
            Dwarf: hardy (+2 Vigour)
            Choose a calling: guardian, ranger or ley-mage
            Ley-mage (mana): Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 2

            == Ayla, level 1 Dwarf Ley-mage ==
            Health 104 | Resource: mana | Weakness: overheats
            Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 4
            Trait: hardy
            Is this your hero? (yes or no)

            Welcome to Emberfall, Ayla.
            A companion joins you:

            == Bram, level 3 Dwarf Guardian ==
            Health 162 | Resource: rage | Weakness: slow to start
            Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7
            Trait: hardy
            ```

            **The pieces:**

            - A race has a name, a trait and a bonus to Vigour: Human, quick to learn, +1; Dwarf, hardy, +2; Elf, sees in the dark, +0.
            - A calling has a name, a resource, a weakness and five stats, each 2 unless the calling says otherwise: the Guardian (rage, slow to start, Might 6, Vigour 5), the Ranger (focus, fragile up close, Finesse 6, Vigour 3) and the Ley-mage (mana, overheats, Lore 6, Will 4).
            - A character is made from a name, a race, a calling and a level. Its Vigour is the calling's plus the race's bonus, and its health follows Emberfall's rule from lesson 2.1.9: 50 + level × 14 + Vigour × 10. Its constructor takes the race and the calling as parameters, the way `IsTougherThan(Hero other)` took a hero in lesson 2.1.8, and copies what it needs from them.

            **The plan:**

            1. Races, with a primary constructor.
            2. Callings, with required members and object initializers.
            3. The Character class, whose constructor copies what it needs and works out the health.
            4. The character's rules: a tidy name, and a level from 1 to 60.
            5. A second constructor that chains, for a new hero at level 1.
            6. Choosing a race and a calling by a word, in a static class.
            7. The player's choices, read from the keyboard.
            8. Starting again until the player is happy, and the companion.

            Steps 3 to 6 test the classes with a few calls written at the top of the program, each chosen to try something on purpose. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Pick the right tool for each kind of object.** A race keeps three values and never changes, so a primary constructor fits. A calling has eight values, most of them usually the same, so required members for the ones that must be given, and init properties with starting values for the rest, read best at every new. A character must check its name and level and work out its health as it's made, so it gets an ordinary constructor with a body, and a chain for the usual level.

            **Copy, for now.** Character's constructor copies what it needs from the race and the calling into its own read-only properties. That's a lot of lines. Unit 2.7 shows how an object can hold others whole, as parts, so a character could keep its calling instead of copying from it.

            **Test before the player arrives.** Steps 3 to 6 make characters with fixed calls, chosen to try the awkward cases: a blank name, levels of 0 and 75, and words that aren't on the lists. Work each number out by hand first. A dwarf guardian at level 3 has Vigour 5 + 2 = 7, so 50 + 42 + 70 = 162 health. If the program disagrees with your sum, one of you is wrong, and finding out which is how bugs get caught.

            **Then the player.** The top of the program only asks, passes the answers on and prints. It never trims a name or clamps a level: Character does that, so the rules hold for the player's hero, for the companion, and for any character made later.
            """,
        Examples =
        [
            new WorkedExample(
                "Choosing by a word",
                """
                Console.WriteLine("THE STABLES");
                Console.WriteLine("Which mount? horse or ram");
                Mount mount = Stables.MountFor((Console.ReadLine() ?? "").Trim().ToLower());
                Console.WriteLine($"You ride out on {mount.Name}, speed {mount.Speed}.");

                static class Stables
                {
                    public static Mount MountFor(string word) => word switch
                    {
                        "ram" => new Mount { Name = "Crag", Speed = 2 },
                        _ => new Mount { Name = "Bramble", Speed = 3 },
                    };
                }

                class Mount
                {
                    public required string Name { get; init; }
                    public required int Speed { get; init; }
                }
                """,
                """
                If you type `RAM`, it prints:

                ```text
                THE STABLES
                Which mount? horse or ram
                You ride out on Crag, speed 2.
                ```

                The word is tidied with Trim and ToLower, then handed to MountFor, a static method that returns a new Mount for it. Each arm of the switch expression makes its mount with an object initializer, and the `_` arm means any other word gets the horse.

                **Try this:** add a strider, Reedstep, with speed 4, as another arm above `_`.
                """),
            new WorkedExample(
                "Asking until the answer is yes",
                """
                Horse horse;
                string answer;
                do
                {
                    Console.WriteLine("Name your horse:");
                    horse = new Horse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Your horse is called {horse.Name}. Keep it? (yes or no)");
                    answer = (Console.ReadLine() ?? "yes").Trim().ToLower();
                }
                while (answer != "yes");

                Console.WriteLine($"{horse.Name} trots out of the stable.");

                class Horse(string name)
                {
                    public string Name { get; } = name.Trim() == "" ? "Nag" : name.Trim();
                }
                """,
                """
                If you type `Pickle`, `no`, `Bramble` and `yes`, it prints:

                ```text
                Name your horse:
                Your horse is called Pickle. Keep it? (yes or no)
                Name your horse:
                Your horse is called Bramble. Keep it? (yes or no)
                Bramble trots out of the stable.
                ```

                The do-while loop (lesson 1.5.7) always runs once, then again while the answer isn't yes. Each time round, new makes a fresh horse and the variable takes it. horse is declared before the loop, so it can still be used after it.

                Reading the answer with `?? "yes"` means that when there's nothing more to read, the loop ends instead of asking for ever.

                **Try this:** type a blank name. The primary constructor's starting value calls the horse Nag.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 2;
                int vigour = 3 + 2;
                Console.WriteLine(50 + level * 14 + vigour * 10);
                """,
                "What does this print?",
                ["128", "108", "778", "98"],
                0,
                "Multiplying comes before adding: 2 × 14 is 28 and 5 × 10 is 50, so 50 + 28 + 50 is 128. 108 forgets the race's +2."),
            new PredictQuestion(
                """
                string word = "giant";
                string race = word switch
                {
                    "dwarf" => "Dwarf",
                    "elf" => "Elf",
                    _ => "Human",
                };
                Console.WriteLine(race);
                """,
                "What does this print?",
                ["Human", "giant", "Nothing: no arm matches", "Dwarf"],
                0,
                "giant matches neither word, so the _ arm, which catches everything else, gives Human."),
            new PredictQuestion(
                """
                string answer;
                int asked = 0;
                do
                {
                    asked++;
                    answer = (Console.ReadLine() ?? "yes").Trim().ToLower();
                }
                while (answer != "yes");
                Console.WriteLine(asked);
                """,
                "The player types no, then No, then YES. What does this print?",
                ["3", "2", "1", "Nothing: it asks for ever"],
                0,
                "YES becomes yes after ToLower, so the third answer ends the loop, and asked has counted three times round."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the races",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The character creator`. Write a class `Race` with a primary constructor that takes a name, a trait and a Vigour bonus: `class Race(string name, string trait, int vigourBonus)`. Give it read-only properties `Name`, `Trait` and `VigourBonus` made from them, and a public method `Describe` that returns the race's line. Make the three races and print each one's line:

                    ```text
                    Human: quick to learn (+1 Vigour)
                    Dwarf: hardy (+2 Vigour)
                    Elf: sees in the dark (+0 Vigour)
                    ```
                    """,
                ExpectedOutput = "Human: quick to learn (+1 Vigour)\nDwarf: hardy (+2 Vigour)\nElf: sees in the dark (+0 Vigour)",
                MustContain = ["// The character creator", "class Race(string name, string trait, int vigourBonus)", "public string Describe()"],
                MustNotContain = ["(+1 Vigour)"],
                Hint = "Each property's starting value is its parameter. Describe can be one line with => and a $ string.",
                Solution = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    Console.WriteLine(human.Describe());
                    Console.WriteLine(dwarf.Describe());
                    Console.WriteLine(elf.Describe());

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the callings",
                Prompt = """
                    Add a class `Calling` with three required `{ get; init; }` properties, `Name`, `Resource` and `Weakness`, and five `{ get; init; }` stats that each start at 2: `Might`, `Finesse`, `Lore`, `Will` and `Vigour`. Give it a public method `Describe` that returns its line. Under the races, make the three callings with object initializers, setting only the stats that aren't 2: the Guardian (rage, slow to start, Might 6, Vigour 5), the Ranger (focus, fragile up close, Finesse 6, Vigour 3) and the Ley-mage (mana, overheats, Lore 6, Will 4). Call the variables `guardian`, `ranger` and `leyMage`, and print each calling's line after the races':

                    ```text
                    Human: quick to learn (+1 Vigour)
                    Dwarf: hardy (+2 Vigour)
                    Elf: sees in the dark (+0 Vigour)
                    Guardian (rage): Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 5
                    Ranger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3
                    Ley-mage (mana): Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 2
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    Console.WriteLine(human.Describe());
                    Console.WriteLine(dwarf.Describe());
                    Console.WriteLine(elf.Describe());

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }
                    """,
                ExpectedOutput = "Human: quick to learn (+1 Vigour)\nDwarf: hardy (+2 Vigour)\nElf: sees in the dark (+0 Vigour)\nGuardian (rage): Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 5\nRanger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\nLey-mage (mana): Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 2",
                MustContain = ["public required string Resource", "public int Might { get; init; } = 2;", "Finesse = 6"],
                MustNotContain = ["Finesse 6"],
                Hint = "The required properties have no starting values; the stats have = 2. Each initializer sets the three required ones and the stats that differ.",
                Solution = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };
                    Console.WriteLine(human.Describe());
                    Console.WriteLine(dwarf.Describe());
                    Console.WriteLine(elf.Describe());
                    Console.WriteLine(guardian.Describe());
                    Console.WriteLine(ranger.Describe());
                    Console.WriteLine(leyMage.Describe());

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the character",
                Prompt = """
                    Add a class `Character` with read-only properties `Name`, `Level`, `RaceName`, `Trait`, `CallingName`, `Resource`, `Weakness`, `Might`, `Finesse`, `Lore`, `Will` and `Vigour`, and a computed property `MaxHealth`: 50 + Level × 14 + Vigour × 10. Its constructor, `public Character(string name, Race race, Calling calling, int level)`, copies what the character needs from the race and the calling, and its Vigour is the calling's plus the race's bonus. Add a public method `ShowSheet`.

                    Then replace the six WriteLines at the top with a test: make Ayla, an elf ranger, at level 1, and show her sheet:

                    ```text
                    == Ayla, level 1 Elf Ranger ==
                    Health 94 | Resource: focus | Weakness: fragile up close
                    Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3
                    Trait: sees in the dark
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };
                    Console.WriteLine(human.Describe());
                    Console.WriteLine(dwarf.Describe());
                    Console.WriteLine(elf.Describe());
                    Console.WriteLine(guardian.Describe());
                    Console.WriteLine(ranger.Describe());
                    Console.WriteLine(leyMage.Describe());

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "== Ayla, level 1 Elf Ranger ==\nHealth 94 | Resource: focus | Weakness: fragile up close\nMight 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\nTrait: sees in the dark",
                MustContain = ["public Character(string name, Race race, Calling calling, int level)", "public int MaxHealth =>"],
                MustNotContain = ["Health 94"],
                Hint = "Read the race's and the calling's properties through the parameters, as in RaceName = race.Name;. MaxHealth reads Level and Vigour, so make it computed rather than a starting value.",
                Solution = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var ayla = new Character("Ayla", elf, ranger, 1);
                    ayla.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            Name = name;
                            Level = level;
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the character's rules",
                Prompt = """
                    A character always has a name, and its level is from 1 to 60. Write those rules as a comment at the top of the Character class, then keep them in its constructor: trim the name, and make a blank one `Nameless`; and clamp the level with Math.Clamp.

                    Replace Ayla's test with two awkward ones: a human guardian with the name `"   "` at level 0, and `"  Bram "`, a dwarf guardian, at level 75. Show both sheets, with an empty line between them:

                    ```text
                    == Nameless, level 1 Human Guardian ==
                    Health 124 | Resource: rage | Weakness: slow to start
                    Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 6
                    Trait: quick to learn

                    == Bram, level 60 Dwarf Guardian ==
                    Health 960 | Resource: rage | Weakness: slow to start
                    Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7
                    Trait: hardy
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var ayla = new Character("Ayla", elf, ranger, 1);
                    ayla.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            Name = name;
                            Level = level;
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
                ExpectedOutput = "== Nameless, level 1 Human Guardian ==\nHealth 124 | Resource: rage | Weakness: slow to start\nMight 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 6\nTrait: quick to learn\n\n== Bram, level 60 Dwarf Guardian ==\nHealth 960 | Resource: rage | Weakness: slow to start\nMight 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7\nTrait: hardy",
                MustContain = ["Math.Clamp(level, 1, 60)", "\"Nameless\""],
                Hint = "Trim the name into a local variable first, then choose between it and Nameless with ?:, as in lesson 2.4.2.",
                Solution = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var nameless = new Character("   ", human, guardian, 0);
                    var bram = new Character("  Bram ", dwarf, guardian, 75);
                    nameless.ShowSheet();
                    Console.WriteLine();
                    bram.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: new heroes start at level 1",
                Prompt = """
                    Every new hero starts at level 1, so the creator shouldn't have to say so. Add a second constructor, `public Character(string name, Race race, Calling calling)`, that chains to the main one with `: this(name, race, calling, 1)`.

                    Test both: replace the two awkward heroes with Wren, a human ley-mage made with the new constructor, and Bram, a dwarf guardian at level 3 made with the main one, with an empty line between their sheets:

                    ```text
                    == Wren, level 1 Human Ley-mage ==
                    Health 94 | Resource: mana | Weakness: overheats
                    Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 3
                    Trait: quick to learn

                    == Bram, level 3 Dwarf Guardian ==
                    Health 162 | Resource: rage | Weakness: slow to start
                    Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7
                    Trait: hardy
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var nameless = new Character("   ", human, guardian, 0);
                    var bram = new Character("  Bram ", dwarf, guardian, 75);
                    nameless.ShowSheet();
                    Console.WriteLine();
                    bram.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
                ExpectedOutput = "== Wren, level 1 Human Ley-mage ==\nHealth 94 | Resource: mana | Weakness: overheats\nMight 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 3\nTrait: quick to learn\n\n== Bram, level 3 Dwarf Guardian ==\nHealth 162 | Resource: rage | Weakness: slow to start\nMight 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7\nTrait: hardy",
                MustContain = [": this(name, race, calling, 1)"],
                Hint = "The new constructor's body is empty: the main constructor already does everything, including the rules.",
                Solution = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var wren = new Character("Wren", human, leyMage);
                    var bram = new Character("Bram", dwarf, guardian, 3);
                    wren.ShowSheet();
                    Console.WriteLine();
                    bram.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: choosing by a word",
                Prompt = """
                    The player will choose by typing a word. Write a static class `Choices` with two static methods, each a switch expression that makes a new object for the word:

                    - `public static Race RaceFor(string word)`: `dwarf` and `elf` give those races, and any other word gives Human;
                    - `public static Calling CallingFor(string word)`: `guardian` and `ley-mage` give those callings, and any other word gives the Ranger.

                    Move the races and callings into them, and delete the six variables at the top. Then test with Bram, a dwarf guardian at level 3, and Tam, made from the words `giant` and `bard`, which aren't on the lists, both made through Choices:

                    ```text
                    == Bram, level 3 Dwarf Guardian ==
                    Health 162 | Resource: rage | Weakness: slow to start
                    Might 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7
                    Trait: hardy

                    == Tam, level 1 Human Ranger ==
                    Health 104 | Resource: focus | Weakness: fragile up close
                    Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 4
                    Trait: quick to learn
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var human = new Race("Human", "quick to learn", 1);
                    var dwarf = new Race("Dwarf", "hardy", 2);
                    var elf = new Race("Elf", "sees in the dark", 0);
                    var guardian = new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 };
                    var ranger = new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 };
                    var leyMage = new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 };

                    var wren = new Character("Wren", human, leyMage);
                    var bram = new Character("Bram", dwarf, guardian, 3);
                    wren.ShowSheet();
                    Console.WriteLine();
                    bram.ShowSheet();

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
                ExpectedOutput = "== Bram, level 3 Dwarf Guardian ==\nHealth 162 | Resource: rage | Weakness: slow to start\nMight 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7\nTrait: hardy\n\n== Tam, level 1 Human Ranger ==\nHealth 104 | Resource: focus | Weakness: fragile up close\nMight 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 4\nTrait: quick to learn",
                MustContain = ["static class Choices", "public static Race RaceFor(string word)", "public static Calling CallingFor(string word)"],
                MustNotContain = ["var guardian"],
                Hint = "Each arm of the switch expression makes its object with new, exactly as the variables did. The _ arm comes last and gives the default.",
                Solution = """
                    // The character creator
                    var bram = new Character("Bram", Choices.RaceFor("dwarf"), Choices.CallingFor("guardian"), 3);
                    var tam = new Character("Tam", Choices.RaceFor("giant"), Choices.CallingFor("bard"));
                    bram.ShowSheet();
                    Console.WriteLine();
                    tam.ShowSheet();

                    static class Choices
                    {
                        public static Race RaceFor(string word) => word switch
                        {
                            "dwarf" => new Race("Dwarf", "hardy", 2),
                            "elf" => new Race("Elf", "sees in the dark", 0),
                            _ => new Race("Human", "quick to learn", 1),
                        };

                        public static Calling CallingFor(string word) => word switch
                        {
                            "guardian" => new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 },
                            "ley-mage" => new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 },
                            _ => new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 },
                        };
                    }

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the player's choices",
                Prompt = """
                    Now the player chooses. Replace the code at the top so it prints the title, asks for a name, a race and a calling with WriteLine, and reads each answer. Tidy the race and calling words with Trim and ToLower, turn them into a Race and a Calling with Choices, and print each one's Describe line straight after it's chosen, so the player sees what they got. Then make the hero with the level 1 constructor, print an empty line, and show the sheet.

                    If the player types `Ayla`, `  ELF ` and `ranger`, it prints:

                    ```text
                    EMBERFALL: CREATE YOUR HERO
                    Name your hero:
                    Choose a race: human, dwarf or elf
                    Elf: sees in the dark (+0 Vigour)
                    Choose a calling: guardian, ranger or ley-mage
                    Ranger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3

                    == Ayla, level 1 Elf Ranger ==
                    Health 94 | Resource: focus | Weakness: fragile up close
                    Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3
                    Trait: sees in the dark
                    ```
                    """,
                StarterCode = """
                    // The character creator
                    var bram = new Character("Bram", Choices.RaceFor("dwarf"), Choices.CallingFor("guardian"), 3);
                    var tam = new Character("Tam", Choices.RaceFor("giant"), Choices.CallingFor("bard"));
                    bram.ShowSheet();
                    Console.WriteLine();
                    tam.ShowSheet();

                    static class Choices
                    {
                        public static Race RaceFor(string word) => word switch
                        {
                            "dwarf" => new Race("Dwarf", "hardy", 2),
                            "elf" => new Race("Elf", "sees in the dark", 0),
                            _ => new Race("Human", "quick to learn", 1),
                        };

                        public static Calling CallingFor(string word) => word switch
                        {
                            "guardian" => new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 },
                            "ley-mage" => new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 },
                            _ => new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 },
                        };
                    }

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
                ExpectedOutput = "EMBERFALL: CREATE YOUR HERO\nName your hero:\nChoose a race: human, dwarf or elf\nElf: sees in the dark (+0 Vigour)\nChoose a calling: guardian, ranger or ley-mage\nRanger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\n\n== Ayla, level 1 Elf Ranger ==\nHealth 94 | Resource: focus | Weakness: fragile up close\nMight 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\nTrait: sees in the dark",
                Input = ["Ayla", "  ELF ", "ranger"],
                MustContain = ["Console.ReadLine()", "race.Describe()", "calling.Describe()"],
                Hint = "Read each answer with (Console.ReadLine() ?? \"\"), as in lesson 1.3.1. Keep the race and calling in variables, Race race and Calling calling, so you can print them and then pass them to the constructor.",
                Solution = """
                    // The character creator
                    Console.WriteLine("EMBERFALL: CREATE YOUR HERO");
                    Console.WriteLine("Name your hero:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Choose a race: human, dwarf or elf");
                    Race race = Choices.RaceFor((Console.ReadLine() ?? "").Trim().ToLower());
                    Console.WriteLine(race.Describe());
                    Console.WriteLine("Choose a calling: guardian, ranger or ley-mage");
                    Calling calling = Choices.CallingFor((Console.ReadLine() ?? "").Trim().ToLower());
                    Console.WriteLine(calling.Describe());

                    var hero = new Character(name, race, calling);
                    Console.WriteLine();
                    hero.ShowSheet();

                    static class Choices
                    {
                        public static Race RaceFor(string word) => word switch
                        {
                            "dwarf" => new Race("Dwarf", "hardy", 2),
                            "elf" => new Race("Elf", "sees in the dark", 0),
                            _ => new Race("Human", "quick to learn", 1),
                        };

                        public static Calling CallingFor(string word) => word switch
                        {
                            "guardian" => new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 },
                            "ley-mage" => new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 },
                            _ => new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 },
                        };
                    }

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished creator",
                Prompt = """
                    Finish the creator. Put the questions, the new hero and the sheet inside a do-while loop. After the sheet, ask `Is this your hero? (yes or no)`, and go round again until the answer, trimmed and in lower case, is `yes`. Read the answer with `?? "yes"`, so the loop ends when there's nothing more to read. Declare the hero and the answer before the loop, so you can use them after it.

                    After the loop, print an empty line, welcome the hero by name, say that a companion joins, print another empty line, and show the sheet of Bram, a dwarf guardian at level 3, made through Choices.

                    If the player types `Ayla`, `elf`, `ranger`, `no`, `Ayla`, `Dwarf`, `LEY-MAGE` and `yes`, it prints the sample run from the start of this lesson.
                    """,
                StarterCode = """
                    // The character creator
                    Console.WriteLine("EMBERFALL: CREATE YOUR HERO");
                    Console.WriteLine("Name your hero:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Choose a race: human, dwarf or elf");
                    Race race = Choices.RaceFor((Console.ReadLine() ?? "").Trim().ToLower());
                    Console.WriteLine(race.Describe());
                    Console.WriteLine("Choose a calling: guardian, ranger or ley-mage");
                    Calling calling = Choices.CallingFor((Console.ReadLine() ?? "").Trim().ToLower());
                    Console.WriteLine(calling.Describe());

                    var hero = new Character(name, race, calling);
                    Console.WriteLine();
                    hero.ShowSheet();

                    static class Choices
                    {
                        public static Race RaceFor(string word) => word switch
                        {
                            "dwarf" => new Race("Dwarf", "hardy", 2),
                            "elf" => new Race("Elf", "sees in the dark", 0),
                            _ => new Race("Human", "quick to learn", 1),
                        };

                        public static Calling CallingFor(string word) => word switch
                        {
                            "guardian" => new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 },
                            "ley-mage" => new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 },
                            _ => new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 },
                        };
                    }

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
                ExpectedOutput = "EMBERFALL: CREATE YOUR HERO\nName your hero:\nChoose a race: human, dwarf or elf\nElf: sees in the dark (+0 Vigour)\nChoose a calling: guardian, ranger or ley-mage\nRanger (focus): Might 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\n\n== Ayla, level 1 Elf Ranger ==\nHealth 94 | Resource: focus | Weakness: fragile up close\nMight 2 | Finesse 6 | Lore 2 | Will 2 | Vigour 3\nTrait: sees in the dark\nIs this your hero? (yes or no)\nName your hero:\nChoose a race: human, dwarf or elf\nDwarf: hardy (+2 Vigour)\nChoose a calling: guardian, ranger or ley-mage\nLey-mage (mana): Might 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 2\n\n== Ayla, level 1 Dwarf Ley-mage ==\nHealth 104 | Resource: mana | Weakness: overheats\nMight 2 | Finesse 2 | Lore 6 | Will 4 | Vigour 4\nTrait: hardy\nIs this your hero? (yes or no)\n\nWelcome to Emberfall, Ayla.\nA companion joins you:\n\n== Bram, level 3 Dwarf Guardian ==\nHealth 162 | Resource: rage | Weakness: slow to start\nMight 6 | Finesse 2 | Lore 2 | Will 2 | Vigour 7\nTrait: hardy",
                Input = ["Ayla", "elf", "ranger", "no", "Ayla", "Dwarf", "LEY-MAGE", "yes"],
                MustContain = ["while (answer != \"yes\")", "Choices.CallingFor(\"guardian\"), 3)"],
                Hint = "Write Character hero; and string answer; above do { ... }. Inside the loop, hero = new Character(...), without var, so it's the variable from outside the loop that gets the new hero.",
                Solution = """
                    // The character creator
                    Console.WriteLine("EMBERFALL: CREATE YOUR HERO");
                    Character hero;
                    string answer;
                    do
                    {
                        Console.WriteLine("Name your hero:");
                        string name = Console.ReadLine() ?? "";
                        Console.WriteLine("Choose a race: human, dwarf or elf");
                        Race race = Choices.RaceFor((Console.ReadLine() ?? "").Trim().ToLower());
                        Console.WriteLine(race.Describe());
                        Console.WriteLine("Choose a calling: guardian, ranger or ley-mage");
                        Calling calling = Choices.CallingFor((Console.ReadLine() ?? "").Trim().ToLower());
                        Console.WriteLine(calling.Describe());

                        hero = new Character(name, race, calling);
                        Console.WriteLine();
                        hero.ShowSheet();
                        Console.WriteLine("Is this your hero? (yes or no)");
                        answer = (Console.ReadLine() ?? "yes").Trim().ToLower();
                    }
                    while (answer != "yes");

                    Console.WriteLine();
                    Console.WriteLine($"Welcome to Emberfall, {hero.Name}.");
                    Console.WriteLine("A companion joins you:");
                    Console.WriteLine();
                    var bram = new Character("Bram", Choices.RaceFor("dwarf"), Choices.CallingFor("guardian"), 3);
                    bram.ShowSheet();

                    static class Choices
                    {
                        public static Race RaceFor(string word) => word switch
                        {
                            "dwarf" => new Race("Dwarf", "hardy", 2),
                            "elf" => new Race("Elf", "sees in the dark", 0),
                            _ => new Race("Human", "quick to learn", 1),
                        };

                        public static Calling CallingFor(string word) => word switch
                        {
                            "guardian" => new Calling { Name = "Guardian", Resource = "rage", Weakness = "slow to start", Might = 6, Vigour = 5 },
                            "ley-mage" => new Calling { Name = "Ley-mage", Resource = "mana", Weakness = "overheats", Lore = 6, Will = 4 },
                            _ => new Calling { Name = "Ranger", Resource = "focus", Weakness = "fragile up close", Finesse = 6, Vigour = 3 },
                        };
                    }

                    class Race(string name, string trait, int vigourBonus)
                    {
                        public string Name { get; } = name;
                        public string Trait { get; } = trait;
                        public int VigourBonus { get; } = vigourBonus;

                        public string Describe() => $"{Name}: {Trait} (+{VigourBonus} Vigour)";
                    }

                    class Calling
                    {
                        public required string Name { get; init; }
                        public required string Resource { get; init; }
                        public required string Weakness { get; init; }
                        public int Might { get; init; } = 2;
                        public int Finesse { get; init; } = 2;
                        public int Lore { get; init; } = 2;
                        public int Will { get; init; } = 2;
                        public int Vigour { get; init; } = 2;

                        public string Describe() => $"{Name} ({Resource}): Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}";
                    }

                    class Character
                    {
                        // Rules: a character always has a name, and 1 <= Level <= 60.
                        public string Name { get; }
                        public int Level { get; }
                        public string RaceName { get; }
                        public string Trait { get; }
                        public string CallingName { get; }
                        public string Resource { get; }
                        public string Weakness { get; }
                        public int Might { get; }
                        public int Finesse { get; }
                        public int Lore { get; }
                        public int Will { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, Race race, Calling calling, int level)
                        {
                            string trimmed = name.Trim();
                            Name = trimmed == "" ? "Nameless" : trimmed;
                            Level = Math.Clamp(level, 1, 60);
                            RaceName = race.Name;
                            Trait = race.Trait;
                            CallingName = calling.Name;
                            Resource = calling.Resource;
                            Weakness = calling.Weakness;
                            Might = calling.Might;
                            Finesse = calling.Finesse;
                            Lore = calling.Lore;
                            Will = calling.Will;
                            Vigour = calling.Vigour + race.VigourBonus;
                        }

                        public Character(string name, Race race, Calling calling) : this(name, race, calling, 1)
                        {
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {RaceName} {CallingName} ==");
                            Console.WriteLine($"Health {MaxHealth} | Resource: {Resource} | Weakness: {Weakness}");
                            Console.WriteLine($"Might {Might} | Finesse {Finesse} | Lore {Lore} | Will {Will} | Vigour {Vigour}");
                            Console.WriteLine($"Trait: {Trait}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.8.d1",
                Prompt = "This should print `Ayla: 94 health`, but Sharpen reports **CS0236**: A field initializer cannot reference the non-static field, method, or property 'Character.Level'. A starting value runs before the constructor, so Level and Vigour aren't set yet. Make MaxHealth a computed property, worked out each time it's read.",
                BrokenCode = """
                    var hero = new Character("Ayla", 1, 3);
                    Console.WriteLine($"{hero.Name}: {hero.MaxHealth} health");

                    class Character
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Vigour { get; }
                        public int MaxHealth { get; } = 50 + Level * 14 + Vigour * 10;

                        public Character(string name, int level, int vigour)
                        {
                            Name = name;
                            Level = level;
                            Vigour = vigour;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 94 health",
                Hint = "A computed property is written with => and no { get; }, so its sum runs each time it's read, long after the constructor has finished.",
                Solution = """
                    var hero = new Character("Ayla", 1, 3);
                    Console.WriteLine($"{hero.Name}: {hero.MaxHealth} health");

                    class Character
                    {
                        public string Name { get; }
                        public int Level { get; }
                        public int Vigour { get; }
                        public int MaxHealth => 50 + Level * 14 + Vigour * 10;

                        public Character(string name, int level, int vigour)
                        {
                            Name = name;
                            Level = level;
                            Vigour = vigour;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.8.d2",
                Prompt = """
                    The player typed `Elf`, but the creator chose Human. It should print:

                    ```text
                    Choose a race: human, dwarf or elf
                    Elf
                    ```

                    Fix the line that reads the word, so it matches however the player types it.
                    """,
                BrokenCode = """
                    Console.WriteLine("Choose a race: human, dwarf or elf");
                    string word = (Console.ReadLine() ?? "").Trim();
                    Console.WriteLine(Choices.RaceFor(word));

                    static class Choices
                    {
                        public static string RaceFor(string word) => word switch
                        {
                            "dwarf" => "Dwarf",
                            "elf" => "Elf",
                            _ => "Human",
                        };
                    }
                    """,
                Input = ["Elf"],
                ExpectedOutput = "Choose a race: human, dwarf or elf\nElf",
                Hint = "The switch compares with lower-case words, and string comparisons care about capitals. Which method from lesson 1.4.9 helps?",
                Solution = """
                    Console.WriteLine("Choose a race: human, dwarf or elf");
                    string word = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine(Choices.RaceFor(word));

                    static class Choices
                    {
                        public static string RaceFor(string word) => word switch
                        {
                            "dwarf" => "Dwarf",
                            "elf" => "Elf",
                            _ => "Human",
                        };
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why do races use a primary constructor, while callings use required members and an object initializer?",
                null,
                ["A race just keeps three values; a calling has eight, mostly left as usual, so names and starting values read better", "Primary constructors only work with strings", "required doesn't work with ints", "There's no reason: either way would read just as well"],
                0,
                "Pick the tool by the shape of the object. A short, fixed list of values suits a primary constructor; many named values, most of them usual, suit an initializer."),
            new QuizQuestion(
                "Why does Character's constructor trim the name and clamp the level, rather than the code that reads the keyboard?",
                null,
                ["So every character keeps the rules however it's made: from the keyboard, in a test, or as a companion", "Because the top of the program can't use Trim", "Because it's quicker", "So the level can change later"],
                0,
                "Rules kept in the constructor hold for every object. A check in the input code would protect only the characters made there."),
            new QuizQuestion(
                "What does Choices.CallingFor(\"bard\") give?",
                null,
                ["A new Ranger, because the _ arm catches any word that isn't listed", "Nothing: bard isn't on the list", "Error CS9035", "A calling with an empty name"],
                0,
                "A switch expression tries its arms from the top. bard matches none of the words, so the _ arm makes the Ranger."),
            new QuizQuestion(
                "What is : this(name, race, calling, 1) for?",
                null,
                ["It lets a new hero be made without saying the level, while the main constructor still does all the work", "It makes four characters", "It sets every character's level to 1, even Bram's", "It calls ShowSheet"],
                0,
                "The shorter constructor fills in the usual level and hands everything to the main one, so the rules are written once."),
            new QuizQuestion(
                "Why test the classes with fixed calls before reading the player's input?",
                null,
                ["Known calls give known output, so each rule can be tried on purpose, awkward cases included", "The compiler needs it", "Input can't be read until every class is finished", "Fixed calls make the program faster"],
                0,
                "With fixed calls, you can work the numbers out by hand and see at once whether a rule held."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.8.c1", "Which way of making objects fits which job?", "A constructor with a body to check values or work things out; a primary constructor for a small class that keeps what it's given; required members and initializers for many named values."),
            new RecapCard("2.4.8.c2", "Why did Character copy values from its race and calling?", "To keep what it needs in its own read-only properties. Unit 2.7 shows how an object can hold others whole, as parts."),
            new RecapCard("2.4.8.c3", "How did the creator cope with words it didn't know?", "Each switch expression's _ arm gave a sensible default, and the Describe line showed the player what they got."),
        ],
    };
}
