namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.1, Classes and objects: the first unit of Part 2, for someone who has just finished Part 1. It starts from the
/// static classes of lesson 1.13.1 and the StringBuilder objects of lesson 1.9.12, and builds up, one idea at a time, to
/// classes of your own: their fields, their methods, many objects from one class, instance and static members, and this.
/// Until constructors (unit 2.4) and null (unit 2.5), objects get their values from field starting values, set after new.
/// </summary>
internal static class Unit_2_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyClasses(),
        YourFirstClass(),
        MakingObjectsWithNew(),
        Fields(),
        Methods(),
        ManyObjectsFromOneClass(),
        InstanceOrStatic(),
        TheObjectItself(),
        ProjectHeroSheet(),
    ];

    private static LessonContent WhyClasses() => new()
    {
        LessonId = "2.1.1",
        Concept = """
            Every program so far has kept its data in variables and its jobs in methods, apart from each other. That's fine for a small program. But a game is full of things, such as heroes, wolves, potions and chests, and each one has data about it and things it can do. Kept apart, the two get harder to manage with every thing you add.

            **Two halves of every thing.** Think about a hero. Part of what matters is what she's like right now: her name, 30 health, 12 gold. That's her **state**: the values she holds at this moment. The rest is what she can do: take damage, heal, spend gold. That's her **behaviour**. Behaviour works on state: when she takes damage, her health goes down.

            A lantern is the same. Whether it's lit, and how much oil is left, is its state. Lighting it and putting it out are its behaviour, and each one changes the state.

            **Objects keep both together.** You've used values that do this. Lesson 1.9.12 called them objects: values made with new that hold their own data and have methods. A StringBuilder's state is the text it holds so far, and its behaviour is Append, AppendLine and ToString:

            ```
            var aylaLog = new System.Text.StringBuilder();
            var bramLog = new System.Text.StringBuilder();

            aylaLog.Append("Ayla draws her bow. ");
            bramLog.Append("Bram raises his shield.");
            aylaLog.Append("Ayla fires.");

            Console.WriteLine(aylaLog.ToString());
            Console.WriteLine(bramLog.ToString());
            Console.WriteLine($"Ayla's log: {aylaLog.Length} characters");
            ```

            ```text
            Ayla draws her bow. Ayla fires.
            Bram raises his shield.
            Ayla's log: 31 characters
            ```

            **Piece by piece:**

            - Each `new System.Text.StringBuilder()` makes a separate object, with its own text, starting empty.
            - Append is behaviour. It changes the state of the object it's called on, and only that one: appending to aylaLog leaves bramLog alone.
            - Length reads the state: how many characters aylaLog holds right now.

            **A hero has no such type.** C# has StringBuilder, but nothing for a hero. So far you'd keep her state in loose variables, and her behaviour in a static class:

            ```
            string aylaName = "Ayla";
            int aylaHealth = 30;

            Combat.TakeDamage(ref aylaHealth, 7);
            Console.WriteLine($"{aylaName}: {aylaHealth} health");

            static class Combat
            {
                public static void TakeDamage(ref int health, int amount)
                {
                    health -= amount;
                }
            }
            ```

            It works, but look at what it costs as the game grows:

            - Nothing ties aylaHealth to aylaName except the names you chose. Three heroes with five values each is fifteen variables.
            - The behaviour lives far from the state, so every method needs each value handed to it, with ref to change it.
            - Pass bramHealth when Ayla was hit, and Bram takes the damage. That's a bug, and no error warns you.
            - Tuples and the parallel arrays of lesson 1.16.7 group the values, but they can't hold the behaviour, or stop anyone breaking a rule such as health going below 0.

            **What a class gives you.** A class lets you design a new kind of object for your game. You say once what state every hero holds, such as a name, health and gold, and what behaviour every hero has, such as taking damage. Then you make as many heroes as you need, each with her own state, and tell each one what to do. The code for taking damage lives with the health it changes, so it can't change the wrong hero's. The next lesson writes your first class.

            **Spotting state and behaviour.** For anything in your game, ask two questions:

            1. What does it know right now? Those values are its state. They're usually nouns and numbers: health, gold, whether a door is locked.
            2. What can it do, or have done to it? Those actions are its behaviour. They're usually verbs: take damage, open, spend.

            **Common mistakes.** The bugs in this lesson don't get error codes. Code that passes the wrong hero's variable, or changes one parallel array and forgets the other, runs without a word from the compiler. That's the best reason for classes: they make whole kinds of mistake hard to write at all.
            """,
        UnderTheHood = """
            Programmers call this way of building programs object-oriented: a program made of objects, each holding its own state and the behaviour that works on it. C# was designed for it from the start, and .NET's library is full of classes. Some are static classes, like Console and Math, which only hold methods. Many more describe kinds of object, like StringBuilder.

            A string is an object too. Its state is its characters, which Length counts. Its behaviour is ToUpper, Contains, Split and the rest. Strings are immutable (lesson 1.9.6), so their behaviour never changes their own state: ToUpper hands back a new string instead. A StringBuilder's behaviour does change its state, which is why `log.Append("Hit!");` works on a line of its own.

            Arrays are objects as well. That's why lesson 1.15.5 found that two array variables can refer to the same array. Objects made from your own classes work the same way, and unit 2.5 shows what that means.
            """,
        Examples =
        [
            new WorkedExample(
                "Two objects, two states",
                """
                var aylaLog = new System.Text.StringBuilder();
                var bramLog = new System.Text.StringBuilder();

                aylaLog.Append("Ayla draws her bow. ");
                bramLog.Append("Bram raises his shield.");
                aylaLog.Append("Ayla fires.");

                Console.WriteLine(aylaLog.ToString());
                Console.WriteLine(bramLog.ToString());
                Console.WriteLine($"Ayla's log: {aylaLog.Length} characters");
                """,
                """
                This prints Ayla's log, `Ayla draws her bow. Ayla fires.`, then Bram's, `Bram raises his shield.`, then `Ayla's log: 31 characters`.

                The first two lines make two objects. Each starts empty, and each keeps its own text: that's its state. The three Append calls are behaviour, and each one changes only the object before its dot. Ayla's two pieces end up in aylaLog, and Bram's one in bramLog.

                Length reads aylaLog's state at that moment: 20 characters from the first piece, with its space at the end, and 11 from the second.

                **Try this:** append `" He waits."` to bramLog, and print its Length too. Ayla's log doesn't change.
                """),
            new WorkedExample(
                "Two heroes, the old way",
                """
                string aylaName = "Ayla";
                int aylaHealth = 30;
                string bramName = "Bram";
                int bramHealth = 40;

                Combat.TakeDamage(ref aylaHealth, 7);
                Combat.TakeDamage(ref bramHealth, 12);

                Console.WriteLine(Combat.Status(aylaName, aylaHealth));
                Console.WriteLine(Combat.Status(bramName, bramHealth));

                static class Combat
                {
                    public static void TakeDamage(ref int health, int amount)
                    {
                        health = Math.Max(health - amount, 0);
                    }

                    public static string Status(string name, int health) => $"{name}: {health} health";
                }
                """,
                """
                This prints `Ayla: 23 health` and `Bram: 28 health`.

                Each hero's state is two loose variables, and the behaviour sits in the Combat class, far away. TakeDamage has to be handed the health by ref so it can change the caller's variable (lesson 1.13.3), and Math.Max stops health going below 0. Status needs the name and the health handed to it separately, because nothing holds them together.

                It works, but count what a third hero costs: two more variables, and the right two in every call. The next lessons replace all of this with a Hero class.

                **Try this:** give both heroes gold, and add a method `Spend(ref int gold, int price)` to Combat. Notice how many variables and arguments that takes.
                """),
            new WorkedExample(
                "A tuple keeps the state, not the rules",
                """
                (string Name, int Health, int Gold) ayla = ("Ayla", 30, 12);

                ayla.Health -= 7;
                ayla.Gold -= 5;
                Console.WriteLine($"{ayla.Name}: {ayla.Health} health, {ayla.Gold} gold");

                ayla.Health -= 40;
                Console.WriteLine($"{ayla.Name}: {ayla.Health} health");
                """,
                """
                This prints `Ayla: 23 health, 7 gold`, then `Ayla: -17 health`.

                The tuple from lesson 1.16.5 is an improvement: Ayla's state is in one variable, with named parts. But it holds only state. There's nowhere in it to put behaviour, so every line that changes Ayla's health has to remember the rule about not going below 0 itself. The last change forgot, and Ayla has -17 health.

                A class can hold the rule along with the health, so it's kept every time. That's lesson 2.1.5.

                **Try this:** change `ayla.Health -= 40;` to `ayla.Health = Math.Max(ayla.Health - 40, 0);`. The health stops at 0 now, but every other line that lowers it would need the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var first = new System.Text.StringBuilder();
                var second = new System.Text.StringBuilder();
                first.Append("Wolf");
                first.Append(" pelt");
                Console.WriteLine(second.Length);
                """,
                "What does this print?",
                ["0", "9", "4", "Nothing: second has no text, so it's an error"],
                0,
                "Each new makes a separate object with its own state. Both Appends change first, so second is still empty: its Length is 0."),
            new PredictQuestion(
                """
                var log = new System.Text.StringBuilder();
                log.Append("Hit!");
                log.Append(" Miss!");
                Console.WriteLine(log.Length);
                """,
                "What does this print?",
                ["10", "2", "4", "Hit! Miss!"],
                0,
                "Length reads the object's state as it is now: all the text appended so far. That's 4 characters, then 6 more, counting the space."),
            new PredictQuestion(
                """
                int aylaHealth = 30;
                int bramHealth = 40;
                Combat.Heal(ref bramHealth, 10);
                Console.WriteLine($"Ayla: {aylaHealth}, Bram: {bramHealth}");

                static class Combat
                {
                    public static void Heal(ref int health, int amount)
                    {
                        health += amount;
                    }
                }
                """,
                "The potion was meant for Ayla. What does this print?",
                ["Ayla: 30, Bram: 50", "Ayla: 40, Bram: 40", "Ayla: 40, Bram: 50", "Nothing: the compiler spots the wrong hero"],
                0,
                "The call hands over bramHealth, so Bram is healed. The compiler can't know which hero you meant, so there's no error: just a bug."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Two logs",
                Prompt = """
                    Write a program with two StringBuilder objects, one for Ayla and one for Bram. Append `Ayla draws her bow.` to Ayla's and `Bram raises his shield.` to Bram's, then print each one's text:

                    ```text
                    Ayla draws her bow.
                    Bram raises his shield.
                    ```
                    """,
                ExpectedOutput = "Ayla draws her bow.\nBram raises his shield.",
                MustContain = ["StringBuilder()", ".Append("],
                MustNotContain = ["WriteLine(\"Ayla", "WriteLine(\"Bram"],
                Hint = "Make each one with var and new, as in the first example. Then Append to each, and print each one's ToString().",
                Solution = """
                    var aylaLog = new System.Text.StringBuilder();
                    var bramLog = new System.Text.StringBuilder();

                    aylaLog.Append("Ayla draws her bow.");
                    bramLog.Append("Bram raises his shield.");

                    Console.WriteLine(aylaLog.ToString());
                    Console.WriteLine(bramLog.ToString());
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A string's state",
                Prompt = """
                    A string is an object too: its state is its characters, which Length counts, and its behaviour includes ToUpper. Write a program that keeps `Emberfall` in a variable, then prints its length and its upper-case version:

                    ```text
                    Emberfall has 9 characters.
                    EMBERFALL
                    ```
                    """,
                ExpectedOutput = "Emberfall has 9 characters.\nEMBERFALL",
                MustContain = [".Length", ".ToUpper()"],
                MustNotContain = ["9 characters", "\"EMBERFALL\""],
                Hint = "Put town.Length inside the braces of $\"...\" for the first line, and print town.ToUpper() for the second.",
                Solution = """
                    string town = "Emberfall";
                    Console.WriteLine($"{town} has {town.Length} characters.");
                    Console.WriteLine(town.ToUpper());
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Behaviour changes state",
                Prompt = """
                    This log holds one piece of text. Before the two WriteLines, use the log's behaviour to append `You strike back.` to it, so the program prints its new state:

                    ```text
                    The wolf bites. You strike back.
                    32
                    ```
                    """,
                StarterCode = """
                    var log = new System.Text.StringBuilder();
                    log.Append("The wolf bites. ");
                    Console.WriteLine(log.ToString());
                    Console.WriteLine(log.Length);
                    """,
                ExpectedOutput = "The wolf bites. You strike back.\n32",
                MustContain = [".Append(\"You strike back.\")"],
                Hint = "One new line: log.Append(\"You strike back.\");, placed after the first Append and before the WriteLines.",
                Solution = """
                    var log = new System.Text.StringBuilder();
                    log.Append("The wolf bites. ");
                    log.Append("You strike back.");
                    Console.WriteLine(log.ToString());
                    Console.WriteLine(log.Length);
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A hero in a tuple",
                Prompt = """
                    Without classes, a tuple can at least keep a hero's state in one place. Write a program that keeps Ayla's state in one tuple of type `(string Name, int Health, int Gold)`, starting as `("Ayla", 30, 12)`. She takes 7 damage and pays 5 gold for a room: change the tuple's parts with `-=`. Then print:

                    ```text
                    Ayla: 23 health, 7 gold
                    ```
                    """,
                ExpectedOutput = "Ayla: 23 health, 7 gold",
                MustContain = ["(string Name, int Health, int Gold)", "-="],
                MustNotContain = ["23", "7 gold"],
                Hint = "Declare it as (string Name, int Health, int Gold) ayla = (\"Ayla\", 30, 12);, then ayla.Health -= 7; and ayla.Gold -= 5;.",
                Solution = """
                    (string Name, int Health, int Gold) ayla = ("Ayla", 30, 12);
                    ayla.Health -= 7;
                    ayla.Gold -= 5;
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} health, {ayla.Gold} gold");
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the old way",
                Prompt = """
                    Without looking back, write the old way of handling a hero. Keep Bram's name (`Bram`) and health (40) in two variables, and write a static class `Combat` with a method `TakeDamage` that takes a health by ref and an amount, and takes the amount away. Hit Bram for 12, then for 9, and print:

                    ```text
                    Bram: 19 health
                    ```
                    """,
                ExpectedOutput = "Bram: 19 health",
                MustContain = ["static class Combat", "ref "],
                MustNotContain = ["19"],
                Hint = "The method is public static void TakeDamage(ref int health, int amount), and each call needs ref too: Combat.TakeDamage(ref health, 12);.",
                Solution = """
                    string name = "Bram";
                    int health = 40;

                    Combat.TakeDamage(ref health, 12);
                    Combat.TakeDamage(ref health, 9);
                    Console.WriteLine($"{name}: {health} health");

                    static class Combat
                    {
                        public static void TakeDamage(ref int health, int amount)
                        {
                            health -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The wrong hero",
                Prompt = """
                    Ayla drank the healing potion, but Bram got the health, and nothing warned anyone. Fix the program so it prints:

                    ```text
                    Ayla: 28 health
                    Bram: 35 health
                    ```
                    """,
                StarterCode = """
                    int aylaHealth = 18;
                    int bramHealth = 35;

                    // Ayla drinks a healing potion.
                    Combat.Heal(ref bramHealth, 10);

                    Console.WriteLine($"Ayla: {aylaHealth} health");
                    Console.WriteLine($"Bram: {bramHealth} health");

                    static class Combat
                    {
                        public static void Heal(ref int health, int amount)
                        {
                            health += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 28 health\nBram: 35 health",
                MustContain = ["ref aylaHealth"],
                Hint = "Heal changes whichever variable it's handed. Which one does the call hand it?",
                Solution = """
                    int aylaHealth = 18;
                    int bramHealth = 35;

                    // Ayla drinks a healing potion.
                    Combat.Heal(ref aylaHealth, 10);

                    Console.WriteLine($"Ayla: {aylaHealth} health");
                    Console.WriteLine($"Bram: {bramHealth} health");

                    static class Combat
                    {
                        public static void Heal(ref int health, int amount)
                        {
                            health += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A party in one array",
                Prompt = """
                    Write a program that keeps a party of three in one array of tuples, `(string Name, int Health)[]`: Ayla with 30 health, Bram with 40 and Cole with 25. A trap hits everyone for 8. Use a for loop to take 8 from each hero's Health, then print each hero:

                    ```text
                    Ayla: 22
                    Bram: 32
                    Cole: 17
                    ```
                    """,
                ExpectedOutput = "Ayla: 22\nBram: 32\nCole: 17",
                MustContain = ["(string Name, int Health)[]", "for ("],
                MustNotContain = ["22", "32", "17"],
                Hint = "party[i].Health -= 8; changes the element in the array, as in lesson 1.16.7. A foreach afterwards can print each one.",
                Solution = """
                    (string Name, int Health)[] party = [("Ayla", 30), ("Bram", 40), ("Cole", 25)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        party[i].Health -= 8;
                    }

                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Camp for the night",
                Prompt = """
                    The party makes camp. Keep three heroes in an array of tuples, `(string Name, int Health, int MaxHealth)[]`: Ayla with 12 of 30 health, Bram with 35 of 40, and Cole with 5 of 25. A night's rest heals each hero by 15, but never above their max.

                    Write a static class `Camp` with a method `Rest` that takes a health, a max and an amount, and hands back the new health. Then rest each hero and print them before and after:

                    ```text
                    Ayla: 12/30 -> 27/30
                    Bram: 35/40 -> 40/40
                    Cole: 5/25 -> 20/25
                    ```

                    Notice that Rest is behaviour and the tuples hold the state, and that everything Rest needs has to be handed to it. Classes, coming next, let each hero rest herself.
                    """,
                ExpectedOutput = "Ayla: 12/30 -> 27/30\nBram: 35/40 -> 40/40\nCole: 5/25 -> 20/25",
                MustContain = ["static class Camp", "Camp.Rest("],
                MustNotContain = ["27", "20/25", "40/40"],
                Hint = "Rest can be one line with Math.Min(health + amount, maxHealth). In the loop, keep the old health in a variable before you change it, so you can print both.",
                Solution = """
                    (string Name, int Health, int MaxHealth)[] party = [("Ayla", 12, 30), ("Bram", 35, 40), ("Cole", 5, 25)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        int before = party[i].Health;
                        party[i].Health = Camp.Rest(party[i].Health, party[i].MaxHealth, 15);
                        Console.WriteLine($"{party[i].Name}: {before}/{party[i].MaxHealth} -> {party[i].Health}/{party[i].MaxHealth}");
                    }

                    static class Camp
                    {
                        public static int Rest(int health, int maxHealth, int amount) => Math.Min(health + amount, maxHealth);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.1.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0165**, Use of unassigned local variable 'log'. Fix it so it prints:

                    ```text
                    The gate opens.
                    ```
                    """,
                BrokenCode = """
                    System.Text.StringBuilder log;
                    log.Append("The gate opens.");
                    Console.WriteLine(log.ToString());
                    """,
                ExpectedOutput = "The gate opens.",
                Hint = "The first line declares a variable that could hold a StringBuilder, but no object has been made. What makes one?",
                Solution = """
                    var log = new System.Text.StringBuilder();
                    log.Append("The gate opens.");
                    Console.WriteLine(log.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an object's state?",
                null,
                ["The values it holds right now, such as a hero's health and gold", "The methods it has, such as TakeDamage", "The class it was made from", "The text it prints when the program ends"],
                0,
                "State is what an object is like at a moment: the values it holds. Its methods are its behaviour."),
            new QuizQuestion(
                "Which of these is behaviour, not state?",
                null,
                ["Taking damage", "30 health", "The name Ayla", "Whether the door is locked"],
                0,
                "Behaviour is what something can do, or have done to it: usually a verb. The others are values it holds: state."),
            new QuizQuestion(
                "What is Append, for a StringBuilder?",
                "log.Append(\"Hit!\");",
                ["Behaviour: it changes the object's state by adding text to the end", "State: it's the text the object holds", "A variable that holds the text", "Something that makes a new StringBuilder"],
                0,
                "Append is something a StringBuilder can do, and doing it changes the text the object holds."),
            new QuizQuestion(
                "Two StringBuilders are made with new, and text is appended to the first. What happens to the second?",
                null,
                ["Nothing: each object has its own state", "It gets the same text", "It's emptied", "The program stops with an error"],
                0,
                "Every object made with new has its own state. Behaviour called on one object changes only that object."),
            new QuizQuestion(
                "Why do loose variables get harder to manage as a game grows?",
                null,
                ["Nothing ties each hero's values together, and every method needs each one handed to it", "Variables can only hold numbers", "C# only allows a few variables in each program", "Loose variables are slower than objects"],
                0,
                "With loose variables, only their names say which hero they belong to, so it's easy to hand a method the wrong one, and no error warns you."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.1.c1", "What is an object's state?", "The values it holds at a moment, such as a hero's health and gold right now."),
            new RecapCard("2.1.1.c2", "What is an object's behaviour?", "What it can do: the methods that act on its state, such as Append on a StringBuilder."),
            new RecapCard("2.1.1.c3", "What does a class of your own let you do?", "Design a new kind of object: say once what state each one holds and what it can do, then make as many as you need."),
            new RecapCard("2.1.1.c4", "Two StringBuilders: does appending to one change the other?", "No. Each object made with new has its own state."),
        ],
    };

    private static LessonContent YourFirstClass() => new()
    {
        LessonId = "2.1.2",
        Concept = """
            A class of your own describes a new kind of object: what state every object of that kind holds and, from lesson 2.1.5, what it can do. C# has no Hero type, no Wolf and no Potion. Emberfall needs all three, so you make them.

            Lesson 1.16.7 compared a type of your own to a printed form with labelled boxes. A class is the design of that form: it says which boxes every copy has, and what's written in them to start with.

            **Your first class:**

            ```
            Hero hero = new Hero();
            Console.WriteLine($"{hero.Name} has {hero.Health} health.");

            class Hero
            {
                public string Name = "Ayla";
                public int Health = 30;
            }
            ```

            ```text
            Ayla has 30 health.
            ```

            **The class, piece by piece:**

            - `class Hero` declares a class called Hero. There's no static in front this time. A static class, from lesson 1.13.1, only holds methods that you use through its name. A class without static describes objects.
            - The braces hold the class's **members**: everything declared inside a class. Hero has two.
            - `public string Name = "Ayla";` declares a member that's a variable. Every Hero holds a Name, which is a string, and it starts as "Ayla". It's written like the variables you know, with public in front.
            - `public int Health = 30;` is a second one: every Hero holds a Health, starting at 30.
            - `public` lets code outside the class use the member, as it did for methods in lesson 1.13.1.

            Members that are variables have a name of their own, which lesson 2.1.4 gives them, along with a closer look. A member can also be a method, as lesson 2.1.5 shows.

            **Using it, piece by piece:**

            - `new Hero()` makes a Hero object, the same way `new System.Text.StringBuilder()` made a StringBuilder in lesson 1.9.12. The next lesson looks closely at new.
            - `Hero hero` declares a variable whose type is Hero. A class is a type, like int or string, so you can declare variables of it.
            - `hero.Name` uses the dot to reach a member of the object, just as `log.Length` reached a StringBuilder's length.

            **Changing a member.** A member that's a variable can be changed through the object, like any variable: after `hero.Health -= 7;`, this hero has 23 health.

            **The rules:**

            1. Below your statements, write class, the class's name and braces.
            2. Name it in PascalCase (lesson 1.18.8), after one thing of its kind: Hero, Potion, QuestLog, not Heroes.
            3. Inside the braces, declare its members, each with public in front for now. Unit 2.2 shows when to leave public off.
            4. Make an object with new and the class's name, then reach its members with a dot.

            **Common mistakes:**

            - Leaving out public: **CS0122**, 'Hero.Name' is inaccessible due to its protection level. Without public, only code inside Hero can use Name.
            - A misspelled member: `hero.Nmae` is **CS1061**, 'Hero' does not contain a definition for 'Nmae'. The message goes on about extension methods, which unit 2.16 covers; its first part is what matters.
            - The class's name instead of an object: `Hero.Name` is **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Name'. Name belongs to each Hero object, not to the class, so reach it through an object. Lesson 2.1.7 explains why.
            - A misspelled class name: `new Hreo()` is **CS0246**, The type or namespace name 'Hreo' could not be found.
            - A statement below a class: **CS8803**, as in lesson 1.13.1. Classes go after all your statements.
            """,
        UnderTheHood = """
            Declaring a class makes a new type. To the compiler, Hero is now as real as int: it checks that every `hero.Name` names a member Hero really has, and that only a string goes into Name. That's why a misspelling is caught before the program runs.

            Declaring a class doesn't make any objects, or run any code. The class is only a description, and nothing happens until new uses it. A program can declare a class and never make an object of it.

            An object always knows which class it was made from. Print one of your own, with `Console.WriteLine(hero);`, and you get `Hero`. Given something that isn't a string, WriteLine asks it for its text with ToString, as lesson 1.9.12 said of StringBuilder. A StringBuilder answers with the text it holds; an object of your own class answers with its class's name, until lesson 2.8.9 shows you how to give it a better answer.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first class",
                """
                Hero hero = new Hero();
                Console.WriteLine($"{hero.Name} has {hero.Health} health.");

                class Hero
                {
                    public string Name = "Ayla";
                    public int Health = 30;
                }
                """,
                """
                This prints `Ayla has 30 health.`

                The statements come first, as always, and the class sits below them. Line 1 makes a Hero object with new and keeps it in a variable called hero, whose type is Hero. Line 2 reaches two of the object's members with a dot: `hero.Name` is "Ayla" and `hero.Health` is 30, their starting values.

                Inside the class, each member is declared like a variable, with public in front so the statements at the top can use it.

                **Try this:** add a third member, `public int Gold = 12;`, and print `hero.Gold` on a line of its own.
                """),
            new WorkedExample(
                "Changing members through the object",
                """
                Potion potion = new Potion();
                Console.WriteLine($"{potion.Name}: heals {potion.Heal}, costs {potion.Price} gold");

                potion.Name = "Greater healing draught";
                potion.Heal += 15;
                potion.Price *= 3;
                Console.WriteLine($"{potion.Name}: heals {potion.Heal}, costs {potion.Price} gold");

                class Potion
                {
                    public string Name = "Healing draught";
                    public int Heal = 20;
                    public int Price = 8;
                }
                """,
                """
                This prints `Healing draught: heals 20, costs 8 gold`, then `Greater healing draught: heals 35, costs 24 gold`.

                The potion starts with the values written in the class. The three lines in the middle change its members through the object, with = and the shortcuts from lesson 1.2.9, exactly as they'd change ordinary variables. The second WriteLine shows the object's new state.

                **Try this:** add `potion.Price -= 4;` before the last line, as if the shopkeeper gave you a discount.
                """),
            new WorkedExample(
                "Two classes in one file",
                """
                Wolf wolf = new Wolf();
                Chest chest = new Chest();

                Console.WriteLine($"A {wolf.Name} guards the chest. It has {wolf.Health} health.");
                Console.WriteLine($"Inside the chest: {chest.Gold} gold and a {chest.Item}.");

                class Wolf
                {
                    public string Name = "grey wolf";
                    public int Health = 40;
                }

                class Chest
                {
                    public int Gold = 25;
                    public string Item = "silver ring";
                }
                """,
                """
                This prints `A grey wolf guards the chest. It has 40 health.` and `Inside the chest: 25 gold and a silver ring.`

                A file can hold as many classes as you need, one after another below the statements. Each is a type of its own, with its own members: a Wolf has a Name and a Health, and a Chest has Gold and an Item. Their order doesn't matter.

                **Try this:** add a third class, `Door`, with a member `public bool IsLocked = true;`, make one, and print whether it's locked.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Lantern lantern = new Lantern();
                lantern.Oil -= 3;
                Console.WriteLine($"Oil left: {lantern.Oil}");

                class Lantern
                {
                    public int Oil = 10;
                }
                """,
                "What does this print?",
                ["Oil left: 7", "Oil left: 10", "Oil left: 3", "Nothing: Oil can't be changed from outside the class"],
                0,
                "The lantern starts with 10 oil. Oil is public, so the statements at the top can change it through the object, and -= 3 leaves 7."),
            new PredictQuestion(
                """
                Hero hero = new Hero();
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    int Gold = 12;
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: Gold has no public, so only Hero's own code can use it", "It prints 12", "It prints 0", "Error CS1061: Hero has no member called Gold"],
                0,
                "Gold exists, but without public it can only be used by code inside Hero. The statement at the top is outside the class."),
            new PredictQuestion(
                """
                Hero hero = new Hero();
                Console.WriteLine(hero);

                class Hero
                {
                    public string Name = "Ayla";
                }
                """,
                "What does this print?",
                ["Hero", "Ayla", "Name = Ayla", "Nothing: WriteLine can't print an object of your own class"],
                0,
                "Printing the object itself asks it for its text. An object of your own class answers with its class's name. To print the name, use hero.Name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your own potion",
                Prompt = """
                    Write a class called `Potion` with two members: `Name`, a string starting as `Healing draught`, and `Heal`, an int starting at 20. Make a Potion, and print:

                    ```text
                    Healing draught restores 20 health.
                    ```
                    """,
                ExpectedOutput = "Healing draught restores 20 health.",
                MustContain = ["class Potion", "new Potion()"],
                MustNotContain = ["draught restores", "20 health"],
                Hint = "Copy the shape of the first example: the statements at the top, then class Potion with two public members. Print potion.Name and potion.Heal inside $\"...\".",
                Solution = """
                    Potion potion = new Potion();
                    Console.WriteLine($"{potion.Name} restores {potion.Heal} health.");

                    class Potion
                    {
                        public string Name = "Healing draught";
                        public int Heal = 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Add a member",
                Prompt = """
                    Add a member to Hero called `Gold`, an int starting at 15, and print it on a second line:

                    ```text
                    Bram has 40 health.
                    Bram has 15 gold.
                    ```
                    """,
                StarterCode = """
                    Hero hero = new Hero();
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");

                    class Hero
                    {
                        public string Name = "Bram";
                        public int Health = 40;
                    }
                    """,
                ExpectedOutput = "Bram has 40 health.\nBram has 15 gold.",
                MustContain = ["public int Gold = 15;", "hero.Gold"],
                Hint = "The new member goes inside the class's braces, written like the other two. The new WriteLine goes at the top, with the other statements.",
                Solution = """
                    Hero hero = new Hero();
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name = "Bram";
                        public int Health = 40;
                        public int Gold = 15;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Open the chest",
                Prompt = """
                    This program won't run. Sharpen reports **CS0122**, 'Chest.Gold' is inaccessible due to its protection level. Fix it so it prints:

                    ```text
                    The chest holds 25 gold.
                    ```
                    """,
                StarterCode = """
                    Chest chest = new Chest();
                    Console.WriteLine($"The chest holds {chest.Gold} gold.");

                    class Chest
                    {
                        int Gold = 25;
                    }
                    """,
                ExpectedOutput = "The chest holds 25 gold.",
                MustContain = ["public int Gold"],
                Hint = "The statement at the top is outside the class. Which word lets code outside a class use a member?",
                Solution = """
                    Chest chest = new Chest();
                    Console.WriteLine($"The chest holds {chest.Gold} gold.");

                    class Chest
                    {
                        public int Gold = 25;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A wolf appears",
                Prompt = """
                    Write a class `Wolf` with three members: `Name` (`grey wolf`), `Health` (40) and `Bite` (6). Make a wolf, and print:

                    ```text
                    A grey wolf appears!
                    It has 40 health and bites for 6.
                    ```
                    """,
                ExpectedOutput = "A grey wolf appears!\nIt has 40 health and bites for 6.",
                MustContain = ["class Wolf"],
                MustNotContain = ["40 health", "for 6"],
                Hint = "Name is a string member and the other two are ints, each with public in front. Print them through the object: wolf.Name, wolf.Health and wolf.Bite.",
                Solution = """
                    Wolf wolf = new Wolf();
                    Console.WriteLine($"A {wolf.Name} appears!");
                    Console.WriteLine($"It has {wolf.Health} health and bites for {wolf.Bite}.");

                    class Wolf
                    {
                        public string Name = "grey wolf";
                        public int Health = 40;
                        public int Bite = 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the inn",
                Prompt = """
                    Without looking back, write a class `Inn` with members `Name` (`The Sleeping Fox`), `Rooms` (5) and `PricePerNight` (1). Make one, and print its sign:

                    ```text
                    The Sleeping Fox
                    Rooms: 5 | 1 gold a night
                    ```
                    """,
                ExpectedOutput = "The Sleeping Fox\nRooms: 5 | 1 gold a night",
                MustContain = ["class Inn"],
                MustNotContain = ["Rooms: 5", "| 1 gold", "\"The Sleeping Fox\")"],
                Hint = "The statements go first: make the Inn with new, then print inn.Name, then a line built from inn.Rooms and inn.PricePerNight.",
                Solution = """
                    Inn inn = new Inn();
                    Console.WriteLine(inn.Name);
                    Console.WriteLine($"Rooms: {inn.Rooms} | {inn.PricePerNight} gold a night");

                    class Inn
                    {
                        public string Name = "The Sleeping Fox";
                        public int Rooms = 5;
                        public int PricePerNight = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The wolf takes a hit",
                Prompt = """
                    Ayla's arrows hit the wolf for 12, then for 9. After the first line, change the wolf's Health through the object with `-=`, and print it after each hit:

                    ```text
                    The wolf has 40 health.
                    The wolf has 28 health.
                    The wolf has 19 health.
                    ```
                    """,
                StarterCode = """
                    Wolf wolf = new Wolf();
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    class Wolf
                    {
                        public int Health = 40;
                    }
                    """,
                ExpectedOutput = "The wolf has 40 health.\nThe wolf has 28 health.\nThe wolf has 19 health.",
                MustContain = ["wolf.Health -="],
                MustNotContain = ["28", "19"],
                Hint = "wolf.Health -= 12; changes the member, just like a variable. Then print the same line again, and do the same for 9.",
                Solution = """
                    Wolf wolf = new Wolf();
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    wolf.Health -= 12;
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    wolf.Health -= 9;
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    class Wolf
                    {
                        public int Health = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sword and shield",
                Prompt = """
                    Write two classes. `Sword` has `Name` (`Iron sword`) and `Damage` (7). `Shield` has `Name` (`Oak shield`) and `Armour` (3). Make one of each, and print:

                    ```text
                    Iron sword: 7 damage
                    Oak shield: 3 armour
                    A hit of 7 against the shield does 4 damage.
                    ```

                    Work out the 4 from the two objects: the sword's damage minus the shield's armour.
                    """,
                ExpectedOutput = "Iron sword: 7 damage\nOak shield: 3 armour\nA hit of 7 against the shield does 4 damage.",
                MustContain = ["class Sword", "class Shield"],
                MustNotContain = ["4 damage", "7 damage", "3 armour"],
                Hint = "Both classes go below the statements, one after the other. The last line can use sword.Damage - shield.Armour inside the braces of $\"...\".",
                Solution = """
                    Sword sword = new Sword();
                    Shield shield = new Shield();

                    Console.WriteLine($"{sword.Name}: {sword.Damage} damage");
                    Console.WriteLine($"{shield.Name}: {shield.Armour} armour");
                    Console.WriteLine($"A hit of {sword.Damage} against the shield does {sword.Damage - shield.Armour} damage.");

                    class Sword
                    {
                        public string Name = "Iron sword";
                        public int Damage = 7;
                    }

                    class Shield
                    {
                        public string Name = "Oak shield";
                        public int Armour = 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's lantern",
                Prompt = """
                    Write a class `Item` with `Name` (`Lantern`), `Price` (12) and `Weight`, a double, (1.5). Make one and print its label. Then ask how much gold the hero has, and say whether she can buy it:

                    - if the answer isn't a whole number, print `That isn't a number.`;
                    - if she has enough, print a line like `You buy the Lantern. Gold left: 3`, with what's really left;
                    - otherwise, print a line like `You can't afford the Lantern. You need 4 more gold.`, with how much more she really needs.

                    If the player types `15`:

                    ```text
                    Lantern | 12 gold | 1.5 kg
                    How much gold do you have?
                    You buy the Lantern. Gold left: 3
                    ```
                    """,
                Input = ["15"],
                ExpectedOutput = "Lantern | 12 gold | 1.5 kg\nHow much gold do you have?\nYou buy the Lantern. Gold left: 3",
                MustContain = ["class Item"],
                MustNotContain = ["Gold left: 3", "12 gold"],
                Hint = "Read the answer into a string with ReadLine() ?? \"\", then use int.TryParse with if, else if and else. Use lantern.Price and lantern.Name in each message, rather than typing 12 and Lantern.",
                Solution = """
                    Item lantern = new Item();
                    Console.WriteLine($"{lantern.Name} | {lantern.Price} gold | {lantern.Weight} kg");

                    Console.WriteLine("How much gold do you have?");
                    string text = Console.ReadLine() ?? "";

                    if (!int.TryParse(text, out int gold))
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    else if (gold >= lantern.Price)
                    {
                        Console.WriteLine($"You buy the {lantern.Name}. Gold left: {gold - lantern.Price}");
                    }
                    else
                    {
                        Console.WriteLine($"You can't afford the {lantern.Name}. You need {lantern.Price - gold} more gold.");
                    }

                    class Item
                    {
                        public string Name = "Lantern";
                        public int Price = 12;
                        public double Weight = 1.5;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.2.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**, 'Hero' does not contain a definition for 'Gild'. Fix it so it prints:

                    ```text
                    Cole carries 9 gold.
                    ```
                    """,
                BrokenCode = """
                    Hero hero = new Hero();
                    Console.WriteLine($"{hero.Name} carries {hero.Gild} gold.");

                    class Hero
                    {
                        public string Name = "Cole";
                        public int Gold = 9;
                    }
                    """,
                ExpectedOutput = "Cole carries 9 gold.",
                Hint = "The message quotes the member's name as you typed it. Compare it with the members the class really declares.",
                Solution = """
                    Hero hero = new Hero();
                    Console.WriteLine($"{hero.Name} carries {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name = "Cole";
                        public int Gold = 9;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.2.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120**, An object reference is required for the non-static field, method, or property 'Potion.Heal'. Fix it so it prints:

                    ```text
                    The potion heals 20.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"The potion heals {Potion.Heal}.");

                    class Potion
                    {
                        public int Heal = 20;
                    }
                    """,
                ExpectedOutput = "The potion heals 20.",
                Hint = "Potion isn't a static class: Heal belongs to each Potion object. Make an object with new first, and reach Heal through it.",
                Solution = """
                    Potion potion = new Potion();
                    Console.WriteLine($"The potion heals {potion.Heal}.");

                    class Potion
                    {
                        public int Heal = 20;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a member of a class?",
                null,
                ["Anything declared inside the class, such as a variable every object holds", "Any object made from the class", "A class written inside another class", "The class's name"],
                0,
                "Members are what a class declares inside its braces. So far they're variables each object holds; lesson 2.1.5 adds methods."),
            new QuizQuestion(
                "What's the difference between these two classes?",
                "static class Combat { }\nclass Hero { }",
                ["Combat only holds members used through its name; Hero describes objects you make with new", "There's no difference", "Hero can't have members", "Combat can be made with new, and Hero can't"],
                0,
                "A static class is a holder for methods, as in lesson 1.13.1. A class without static describes a kind of object."),
            new QuizQuestion(
                "In this line, what is the first Hero?",
                "Hero hero = new Hero();",
                ["The variable's type: a class is a type, like int", "The variable's name", "A method that makes heroes", "A string"],
                0,
                "Declaring a class makes a new type, so you can declare variables of it. hero is the variable's name."),
            new QuizQuestion(
                "Why does each member in this lesson start with public?",
                null,
                ["So code outside the class, such as the statements at the top, can use it", "So the member can be changed", "Because every member must be public", "So every object shares one copy of it"],
                0,
                "Without public, a member can only be used by code inside its own class, and the statements at the top get CS0122."),
            new QuizQuestion(
                "Where does a class go in a file of top-level statements?",
                null,
                ["Below all the statements", "Above all the statements", "Anywhere, even between two statements", "In a separate file: classes can't share a file with statements"],
                0,
                "Statements come first and classes after them, as with static classes. A statement below a class gets CS8803."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.2.c1", "What is a member of a class?", "Anything declared inside it, such as a variable that each object holds, or a method."),
            new RecapCard("2.1.2.c2", "How do you make a Hero and read its Name?", "Hero hero = new Hero(); and then hero.Name: an object, a dot and the member."),
            new RecapCard("2.1.2.c3", "What does public do on a member?", "It lets code outside the class use the member. Without it, using it from outside is CS0122."),
            new RecapCard("2.1.2.c4", "Why is Hero.Name an error when Name isn't static?", "Name belongs to each Hero object, so you reach it through an object, like hero.Name. Through the class's name it's CS0120."),
        ],
    };

    private static LessonContent MakingObjectsWithNew() => new()
    {
        LessonId = "2.1.3",
        Concept = """
            `new Hero()` makes an object from the Hero class. An object made from a class is called an **instance** of that class: the hero you made in the last lesson is an instance of Hero. Making one is to **instantiate** the class. Object and instance mean the same thing; say instance when you want to say which class it came from.

            You'll often want more than one. A wolf pack is three wolves, and each needs its own health, so that an arrow in one doesn't wound the others.

            Think of the printed form from the last lesson. The class is the form's design. Each new prints a fresh copy, with the starting values already filled in, and writing on one copy leaves every other copy as it was.

            **Two instances of one class:**

            ```
            Wolf first = new Wolf();
            Wolf second = new Wolf();
            first.Health -= 15;

            Console.WriteLine($"First wolf: {first.Health} health");
            Console.WriteLine($"Second wolf: {second.Health} health");

            class Wolf
            {
                public int Health = 40;
            }
            ```

            ```text
            First wolf: 25 health
            Second wolf: 40 health
            ```

            **Piece by piece:**

            - `new Wolf()` instantiates Wolf: it makes a new Wolf object, with every member at its starting value, and hands it back.
            - The brackets after Wolf are needed, even when they're empty. Unit 2.4 shows what can go inside them.
            - `Wolf first = ...` keeps the new instance in a variable, so you can use it.
            - The second line runs new again, so it makes a second instance, with its own Health, also starting at 40.
            - `first.Health -= 15;` changes the first wolf's Health. The second wolf's Health is a different variable, and it's still 40.

            **Shorter ways to write it.** `Wolf first = new Wolf();` says Wolf twice. Two shorter forms make exactly the same thing:

            - `var first = new Wolf();` uses var, from lesson 1.11.2: the type is plain from the line. This is the usual style, and the one this course uses from here on.
            - `Wolf first = new();` writes the type on the left and leaves it off the right. With the type already there, C# knows what new should make. You'll meet it in other people's code.

            **Declaring isn't instantiating.** `Wolf third;` declares a variable that can hold a Wolf, but no wolf exists until new makes one. A variable on its own is an empty kennel, not a wolf.

            **The rules:**

            1. Each new makes one new instance, with every member at its starting value.
            2. Keep each instance in a variable, so you can use it.
            3. Each instance has its own copy of the class's variables, so changing one instance never changes another.
            4. Make as many as you need.

            **Common mistakes:**

            - Using a variable before giving it an instance: `Wolf third;` and then `third.Health -= 5;` is **CS0165**, Use of unassigned local variable 'third'. Give it one first: `var third = new Wolf();`.
            - Leaving off the brackets: `new Wolf;` is error **CS1526**, which says that a new expression needs brackets after the type.
            - Instantiating a static class: `new Combat()` is **CS0712**, Cannot create an instance of the static class 'Combat'. A static class can't make objects; a class that should make objects is written without static.
            """,
        UnderTheHood = """
            When new runs, three things happen. First, .NET finds room in memory for one Wolf: enough for every variable the class declares. Second, each of those variables gets its starting value; the `= 40` in the class runs again for every new instance. Third, new hands back a reference to the instance, and that's what goes in your variable.

            A reference is where something is in memory, as lesson 1.15.5 showed for arrays. So first doesn't hold the wolf itself: it holds where to find it, like a cloakroom ticket. Unit 2.5 shows what that means when you copy such a variable or pass it to a method. Until then, give each instance its own variable, made with its own new.

            Instances don't last for ever. Once nothing in the program refers to an instance any more, as when the only variable holding it reaches the end of its block, .NET is free to take the memory back. You never have to throw an object away yourself.
            """,
        Examples =
        [
            new WorkedExample(
                "Two wolves from one class",
                """
                Wolf first = new Wolf();
                Wolf second = new Wolf();
                first.Health -= 15;

                Console.WriteLine($"First wolf: {first.Health} health");
                Console.WriteLine($"Second wolf: {second.Health} health");

                class Wolf
                {
                    public int Health = 40;
                }
                """,
                """
                This prints `First wolf: 25 health` and `Second wolf: 40 health`.

                Each of the first two lines runs new, so there are two instances of Wolf, each with its own Health starting at 40. The third line changes only the first wolf's Health, so the second keeps its 40.

                **Try this:** make a third wolf, take 40 from its health, and print it. The other two don't change.
                """),
            new WorkedExample(
                "Three ways to write new",
                """
                Hero first = new Hero();
                var second = new Hero();
                Hero third = new();

                first.Name = "Ayla";
                second.Name = "Bram";
                third.Name = "Cole";

                Console.WriteLine($"{first.Name}, {second.Name} and {third.Name} set out from Ashford.");

                class Hero
                {
                    public string Name = "Hero";
                }
                """,
                """
                This prints `Ayla, Bram and Cole set out from Ashford.`

                The first three lines each instantiate Hero, written three ways. The first names the type twice; the second uses var; the third writes the type on the left and a bare new() on the right. All three make the same kind of object, each with its Name starting as "Hero".

                Each hero is then given a name of its own. Each instance has its own Name, so setting one doesn't touch the others.

                **Try this:** take out the line that sets Cole's name. The third hero is still called Hero, the class's starting value.
                """),
            new WorkedExample(
                "A fresh dummy every round",
                """
                for (int round = 1; round <= 3; round++)
                {
                    var dummy = new Dummy();
                    dummy.Health -= round * 10;
                    Console.WriteLine($"Round {round}: the dummy has {dummy.Health} health.");
                }

                class Dummy
                {
                    public int Health = 50;
                }
                """,
                """
                This prints `Round 1: the dummy has 40 health.`, then 30, then 20.

                The new is inside the loop, so it runs on every trip: each round makes a brand-new dummy at 50 health and hits it for 10 times the round number. When a trip ends, its dummy is left behind, and the next trip starts with another.

                **Try this:** move `var dummy = new Dummy();` above the loop. Now one dummy takes every hit, and it prints 40, 20 and -10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Chest();
                var b = new Chest();
                a.Gold += 10;
                b.Gold -= 5;
                Console.WriteLine($"{a.Gold} {b.Gold}");

                class Chest
                {
                    public int Gold = 20;
                }
                """,
                "What does this print?",
                ["30 15", "25 25", "30 25", "15 30"],
                0,
                "a and b are two instances, each with its own Gold starting at 20. One gains 10 and the other loses 5."),
            new PredictQuestion(
                """
                for (int i = 0; i < 3; i++)
                {
                    var coin = new Coin();
                    coin.Count++;
                    Console.Write(coin.Count);
                }
                Console.WriteLine();

                class Coin
                {
                    public int Count = 0;
                }
                """,
                "What does this print?",
                ["111", "123", "012", "333"],
                0,
                "The new is inside the loop, so every trip makes a fresh Coin starting at 0, and adds 1 to it."),
            new PredictQuestion(
                """
                Wolf wolf;
                wolf.Health -= 5;
                Console.WriteLine(wolf.Health);

                class Wolf
                {
                    public int Health = 40;
                }
                """,
                "What happens when you run this?",
                ["Error CS0165: wolf has no instance in it yet", "It prints 35", "It prints -5", "It prints 40"],
                0,
                "Wolf wolf; only declares a variable. No instance exists until new makes one, so the compiler refuses to let you use it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Two goblins",
                Prompt = """
                    Write a class `Goblin` with a member `Health`, starting at 30. Make two goblins. Ayla's arrow hits the first for 12. Print both:

                    ```text
                    First goblin: 18 health
                    Second goblin: 30 health
                    ```
                    """,
                ExpectedOutput = "First goblin: 18 health\nSecond goblin: 30 health",
                MustContain = ["class Goblin"],
                MustNotContain = ["18 health", ": 30 health"],
                Hint = "Two lines with var and new Goblin() make two instances. Then first.Health -= 12; changes only the first.",
                Solution = """
                    var first = new Goblin();
                    var second = new Goblin();
                    first.Health -= 12;

                    Console.WriteLine($"First goblin: {first.Health} health");
                    Console.WriteLine($"Second goblin: {second.Health} health");

                    class Goblin
                    {
                        public int Health = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "An empty variable",
                Prompt = """
                    This program won't run. Sharpen reports **CS0165**, Use of unassigned local variable 'chest'. Fix it so it prints:

                    ```text
                    The chest now holds 25 gold.
                    ```
                    """,
                StarterCode = """
                    Chest chest;
                    chest.Gold += 15;
                    Console.WriteLine($"The chest now holds {chest.Gold} gold.");

                    class Chest
                    {
                        public int Gold = 10;
                    }
                    """,
                ExpectedOutput = "The chest now holds 25 gold.",
                MustContain = ["new"],
                Hint = "The first line declares a variable, but no chest exists yet. Which word makes an instance?",
                Solution = """
                    var chest = new Chest();
                    chest.Gold += 15;
                    Console.WriteLine($"The chest now holds {chest.Gold} gold.");

                    class Chest
                    {
                        public int Gold = 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Three torches, three ways",
                Prompt = """
                    Write a class `Torch` with a member `Fuel`, starting at 10. Make three torches, writing new a different way each time: `Torch first = new Torch();`, `var second = new Torch();` and `Torch third = new();`. The second torch burns for 4 hours (take 4 from its fuel) and the third for 7. Print:

                    ```text
                    Fuel: 10, 6, 3
                    ```
                    """,
                ExpectedOutput = "Fuel: 10, 6, 3",
                MustContain = ["new Torch()", "var ", "new();"],
                MustNotContain = ["10, 6, 3"],
                Hint = "Copy the three lines from the prompt, then use -= on second.Fuel and third.Fuel. One WriteLine prints all three.",
                Solution = """
                    Torch first = new Torch();
                    var second = new Torch();
                    Torch third = new();

                    second.Fuel -= 4;
                    third.Fuel -= 7;

                    Console.WriteLine($"Fuel: {first.Fuel}, {second.Fuel}, {third.Fuel}");

                    class Torch
                    {
                        public int Fuel = 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a pack of wolves",
                Prompt = """
                    Without looking back, write a class `Wolf` with members `Name` (`Wolf`) and `Health` (40). Make three wolves, and name them `Grey`, `Black` and `Scar`. Scar takes 25 damage. Print each:

                    ```text
                    Grey: 40
                    Black: 40
                    Scar: 15
                    ```
                    """,
                ExpectedOutput = "Grey: 40\nBlack: 40\nScar: 15",
                MustContain = ["class Wolf"],
                MustNotContain = ["15", "\"Grey: 40"],
                Hint = "Three instances, each in its own variable. Set each one's Name after new, then take 25 from scar.Health.",
                Solution = """
                    var grey = new Wolf();
                    var black = new Wolf();
                    var scar = new Wolf();

                    grey.Name = "Grey";
                    black.Name = "Black";
                    scar.Name = "Scar";
                    scar.Health -= 25;

                    Console.WriteLine($"{grey.Name}: {grey.Health}");
                    Console.WriteLine($"{black.Name}: {black.Health}");
                    Console.WriteLine($"{scar.Name}: {scar.Health}");

                    class Wolf
                    {
                        public string Name = "Wolf";
                        public int Health = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Breaking dummies",
                Prompt = """
                    The training yard puts up a fresh dummy for each of 4 rounds. Write a class `Dummy` with `Health` (50). In a for loop, make a new dummy each round and hit it for 13 times the round number. Print what's left, or that it breaks when its health is 0 or less:

                    ```text
                    Round 1: 37 left
                    Round 2: 24 left
                    Round 3: 11 left
                    Round 4: the dummy breaks!
                    ```
                    """,
                ExpectedOutput = "Round 1: 37 left\nRound 2: 24 left\nRound 3: 11 left\nRound 4: the dummy breaks!",
                MustContain = ["class Dummy", "for ("],
                MustNotContain = ["37", "24", "11"],
                Hint = "Put var dummy = new Dummy(); inside the loop, so each round gets its own. Then dummy.Health -= 13 * round;, and an if to choose the line.",
                Solution = """
                    for (int round = 1; round <= 4; round++)
                    {
                        var dummy = new Dummy();
                        dummy.Health -= 13 * round;

                        if (dummy.Health > 0)
                        {
                            Console.WriteLine($"Round {round}: {dummy.Health} left");
                        }
                        else
                        {
                            Console.WriteLine($"Round {round}: the dummy breaks!");
                        }
                    }

                    class Dummy
                    {
                        public int Health = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One dummy, or three?",
                Prompt = """
                    Every round should hit a fresh dummy, but this program hits the same one each time. Change it so each round makes its own instance, and it prints:

                    ```text
                    Round 1: 30 left
                    Round 2: 30 left
                    Round 3: 30 left
                    ```
                    """,
                StarterCode = """
                    var dummy = new Dummy();
                    for (int round = 1; round <= 3; round++)
                    {
                        dummy.Health -= 20;
                        Console.WriteLine($"Round {round}: {dummy.Health} left");
                    }

                    class Dummy
                    {
                        public int Health = 50;
                    }
                    """,
                ExpectedOutput = "Round 1: 30 left\nRound 2: 30 left\nRound 3: 30 left",
                Hint = "How many times does new run? A line inside the loop runs once per round.",
                Solution = """
                    for (int round = 1; round <= 3; round++)
                    {
                        var dummy = new Dummy();
                        dummy.Health -= 20;
                        Console.WriteLine($"Round {round}: {dummy.Health} left");
                    }

                    class Dummy
                    {
                        public int Health = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two purses",
                Prompt = """
                    Write a class `Purse` with `Gold`, starting at 0. Ayla and Bram each get their own purse. In a for loop over 3 days, Ayla earns 5 gold a day and Bram earns 8. Then Bram buys a shield for 12 gold. Print:

                    ```text
                    Ayla's purse: 15 gold
                    Bram's purse: 12 gold
                    ```
                    """,
                ExpectedOutput = "Ayla's purse: 15 gold\nBram's purse: 12 gold",
                MustContain = ["class Purse", "for ("],
                MustNotContain = ["15 gold", ": 12 gold"],
                Hint = "Make both purses before the loop, so they last all three days. Inside the loop, add to each one's Gold.",
                Solution = """
                    var aylaPurse = new Purse();
                    var bramPurse = new Purse();

                    for (int day = 1; day <= 3; day++)
                    {
                        aylaPurse.Gold += 5;
                        bramPurse.Gold += 8;
                    }

                    bramPurse.Gold -= 12;

                    Console.WriteLine($"Ayla's purse: {aylaPurse.Gold} gold");
                    Console.WriteLine($"Bram's purse: {bramPurse.Gold} gold");

                    class Purse
                    {
                        public int Gold = 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Waves of wolves",
                Prompt = """
                    Wolves come one at a time. Ask `How many wolves?`, then fight them in turn. For each one, make a new `Wolf`, whose class gives it 40 health, and add 10 for each place in the wave: the first wolf has 50 health, the second 60, and so on. Strike it for 15 at a time until its health is 0 or less, counting the strikes. Print a line for each wolf and the total at the end.

                    If the player types `3`:

                    ```text
                    How many wolves?
                    Wolf 1 (50 health) falls after 4 strikes.
                    Wolf 2 (60 health) falls after 4 strikes.
                    Wolf 3 (70 health) falls after 5 strikes.
                    You struck 13 times in all.
                    ```
                    """,
                Input = ["3"],
                ExpectedOutput = "How many wolves?\nWolf 1 (50 health) falls after 4 strikes.\nWolf 2 (60 health) falls after 4 strikes.\nWolf 3 (70 health) falls after 5 strikes.\nYou struck 13 times in all.",
                MustContain = ["class Wolf", "while ("],
                MustNotContain = ["13 times", "(50 health)"],
                Hint = "A for loop over the wolves makes a new Wolf each trip and adds 10 times its number to its Health. Inside it, a while loop strikes until Health is 0 or less, counting as it goes.",
                Solution = """
                    Console.WriteLine("How many wolves?");
                    int count = int.Parse(Console.ReadLine() ?? "0");
                    int totalStrikes = 0;

                    for (int number = 1; number <= count; number++)
                    {
                        var wolf = new Wolf();
                        wolf.Health += 10 * number;
                        int startHealth = wolf.Health;
                        int strikes = 0;

                        while (wolf.Health > 0)
                        {
                            wolf.Health -= 15;
                            strikes++;
                        }

                        totalStrikes += strikes;
                        Console.WriteLine($"Wolf {number} ({startHealth} health) falls after {strikes} strikes.");
                    }

                    Console.WriteLine($"You struck {totalStrikes} times in all.");

                    class Wolf
                    {
                        public int Health = 40;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1526**: a new expression needs brackets after the type. Fix it so it prints:

                    ```text
                    It heals 20.
                    ```
                    """,
                BrokenCode = """
                    var potion = new Potion;
                    Console.WriteLine($"It heals {potion.Heal}.");

                    class Potion
                    {
                        public int Heal = 20;
                    }
                    """,
                ExpectedOutput = "It heals 20.",
                Hint = "Look at the end of the first line. What always follows the class's name after new, even when it's empty?",
                Solution = """
                    var potion = new Potion();
                    Console.WriteLine($"It heals {potion.Heal}.");

                    class Potion
                    {
                        public int Heal = 20;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.3.d2",
                Prompt = """
                    This program won't run. Among its errors, Sharpen reports **CS0712**, Cannot create an instance of the static class 'Shop'. Shop should describe objects. Fix it so it prints:

                    ```text
                    A rope costs 3 gold.
                    ```
                    """,
                BrokenCode = """
                    var shop = new Shop();
                    Console.WriteLine($"A rope costs {shop.RopePrice} gold.");

                    static class Shop
                    {
                        public int RopePrice = 3;
                    }
                    """,
                ExpectedOutput = "A rope costs 3 gold.",
                Hint = "A static class can't make instances, and can't hold members that belong to each object. One word is in the way.",
                Solution = """
                    var shop = new Shop();
                    Console.WriteLine($"A rope costs {shop.RopePrice} gold.");

                    class Shop
                    {
                        public int RopePrice = 3;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an instance?",
                null,
                ["An object made from a class, such as one Wolf made with new Wolf()", "The class itself", "A variable with no object in it yet", "A member of a class"],
                0,
                "An instance is an object, described by saying which class it was made from: an instance of Wolf."),
            new QuizQuestion(
                "What does it mean to instantiate a class?",
                null,
                ["To make an instance of it, with new", "To declare it with the word class", "To give its members starting values in the class", "To make it static"],
                0,
                "Instantiating is making an instance. Every new Wolf() instantiates Wolf once."),
            new QuizQuestion(
                "Which line makes a new instance?",
                null,
                ["var wolf = new Wolf();", "Wolf wolf;", "class Wolf { }", "wolf.Health -= 5;"],
                0,
                "Only new makes an instance. Wolf wolf; declares an empty variable, and class Wolf { } declares the class."),
            new QuizQuestion(
                "Wolf's Health starts at 40. What is b.Health after this code?",
                "var a = new Wolf();\nvar b = new Wolf();\na.Health -= 10;",
                ["40, because b is a separate instance with its own Health", "30, because both wolves share one Health", "0", "Nothing: b can't be read until it's changed"],
                0,
                "Each new makes another instance, with its own copy of every variable the class declares. Changing a's Health leaves b's alone."),
            new QuizQuestion(
                "Which line makes the same kind of instance as var wolf = new Wolf();?",
                null,
                ["Wolf wolf = new();", "Wolf wolf;", "var wolf = Wolf;", "var wolf = new Wolf;"],
                0,
                "With the type written on the left, new() knows what to make. The others make no instance, or don't compile."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.3.c1", "What is an instance?", "An object made from a class. Each new Wolf() makes another instance of Wolf."),
            new RecapCard("2.1.3.c2", "What does instantiate mean?", "To make an instance of a class, with new."),
            new RecapCard("2.1.3.c3", "Do two instances of one class share their variables?", "No. Each instance has its own copy, starting at the class's starting values."),
            new RecapCard("2.1.3.c4", "What's wrong with Wolf wolf; followed by wolf.Health -= 5;?", "No instance has been made, so it's CS0165. Write var wolf = new Wolf(); first."),
        ],
    };

    private static LessonContent Fields() => new()
    {
        LessonId = "2.1.4",
        Concept = """
            The members you've declared so far, such as `public int Health = 40;`, are **fields**. A field is a variable declared inside a class. Every instance gets its own copy of each field, and together an object's fields hold its state.

            Fields are how an object remembers. A hero's health after the wolf fight is still her health when she reaches the inn, and her gold keeps adding up across a whole adventure, because both live in her fields for as long as she exists.

            Think of a traveller's pack. The pattern says every pack has a pocket for coins and one for a map. Each traveller's pack has its own pockets, and what's in them stays there, wherever the pack goes.

            **A field, piece by piece:**

            ```
            public int Gold = 12;
            ```

            - `public` lets code outside the class use it.
            - `int` is its type. A field can be of any type: int, double, bool, string, an enum, even an array.
            - `Gold` is its name. Public fields are named in PascalCase, like methods: Gold, MaxHealth, IsLocked.
            - `= 12` is its starting value, which every new instance gets.

            **Default values.** You can leave the starting value out:

            ```
            public int Gold;
            ```

            Then the field starts at its type's **default value**: 0 for numbers, false for bool, and null for strings and other objects. An enum field starts at the value whose number is 0 (lesson 1.16.3), which is the first one unless you said otherwise.

            ```
            var chest = new Chest();
            Console.WriteLine($"Gold: {chest.Gold}, locked: {chest.IsLocked}");

            chest.Gold = 40;
            chest.IsLocked = true;
            Console.WriteLine($"Gold: {chest.Gold}, locked: {chest.IsLocked}");

            class Chest
            {
                public int Gold;
                public bool IsLocked;
            }
            ```

            ```text
            Gold: 0, locked: False
            Gold: 40, locked: True
            ```

            **Strings need a starting value.** A string field's default is null: no string at all (lesson 1.3.1). Sharpen compiles programs with C#'s null checks turned on, so `public string Name;` gets warning **CS8618**, Non-nullable field 'Name' must contain a non-null value when exiting constructor. Give every string field a starting value, such as `= ""`. Unit 2.5 explains null and these checks.

            **Fields and local variables.** Both are variables, but they live differently:

            - A local variable belongs to a method. It lives while its block runs (lesson 1.13.7), and it must be given a value before it's used.
            - A field belongs to an object. It lives as long as the object does, and it always has a value: its starting value, or its default.

            **The rules:**

            1. Declare fields inside the class, usually at the top, each with public, a type and a name in PascalCase.
            2. Give each one a starting value, or let it start at its default. Always give strings one.
            3. Read and change a field through an instance and a dot: `chest.Gold += 5;`.

            **Common mistakes:**

            - Two fields with the same name: **CS0102**, The type 'Chest' already contains a definition for 'Gold'.
            - var instead of a type: `public var Gold = 0;` is **CS0825**, The contextual keyword 'var' may only appear within a local variable declaration or in script code. A field always needs its type written out.
            - A starting value made from another field: `public int Health = MaxHealth;` is **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Hero.MaxHealth'. A field initializer is a field's starting value, and it can't read other fields, because the object isn't finished yet. Write the number itself, or set the field after new.
            - A value of the wrong type: `chest.Gold = "lots";` is **CS0029**, Cannot implicitly convert type 'string' to 'int'.
            """,
        UnderTheHood = """
            When new makes an instance, .NET clears its memory first, so every field starts as all zeros: 0 for numbers, false for bool, and null for strings and other objects. Then the starting values written in the class run, in the order the fields are written, and replace those zeros. A field with no starting value just keeps its zero. That's where default values come from.

            Local variables are different on purpose. C# makes you give one a value before you read it (CS0165), because reading a local you never set is almost always a mistake. A field's default is part of the language, so reading one is always allowed.

            Behind the scenes, a field is a fixed slot in the object's memory, at the same place in every instance of the class. Reading `chest.Gold` means: find the object that chest refers to, then read its Gold slot. That's quick, which is one reason a game can give its objects plenty of fields.

            You'll see string fields without starting values in older C# code. The null checks were added to C# long after it was first made, and older projects had them turned off, so nothing warned about the null.
            """,
        Examples =
        [
            new WorkedExample(
                "Default values",
                """
                var chest = new Chest();
                Console.WriteLine($"Gold: {chest.Gold}, locked: {chest.IsLocked}");

                chest.Gold = 40;
                chest.IsLocked = true;
                Console.WriteLine($"Gold: {chest.Gold}, locked: {chest.IsLocked}");

                class Chest
                {
                    public int Gold;
                    public bool IsLocked;
                }
                """,
                """
                This prints `Gold: 0, locked: False`, then `Gold: 40, locked: True`.

                Neither field has a starting value, so a new Chest starts with each at its default: 0 for the int, false for the bool. You can read them straight away; a field always has a value. Then the program sets both through the object, and the second line shows the new state.

                **Try this:** give Gold a starting value of 25 in the class. The first line changes; the second doesn't, because the program sets it to 40 anyway.
                """),
            new WorkedExample(
                "Fields remember",
                """
                var ayla = new Hero();

                for (int fight = 1; fight <= 3; fight++)
                {
                    int loot = fight * 4;
                    ayla.Gold += loot;
                    ayla.Health -= 6;
                    Console.WriteLine($"Fight {fight}: +{loot} gold");
                }

                Console.WriteLine($"{ayla.Name} ends the day with {ayla.Health} health and {ayla.Gold} gold.");

                class Hero
                {
                    public string Name = "Ayla";
                    public int Health = 30;
                    public int Gold;
                }
                """,
                """
                This prints a line for each fight, `+4`, `+8` and `+12` gold, then `Ayla ends the day with 12 health and 24 gold.`

                loot is a local variable: it's made fresh on every trip round the loop and is gone when the trip ends. Gold and Health are fields of ayla, which was made before the loop, so they last through all three fights and keep adding up. Gold starts at its default, 0.

                **Try this:** move `var ayla = new Hero();` inside the loop. Every fight now gets a brand-new Ayla, and the last line won't compile, because ayla only exists inside the loop.
                """),
            new WorkedExample(
                "Fields of every type",
                """
                var wren = new Hero();
                wren.Level += 2;
                wren.Speed = 1.25;
                wren.IsResting = true;
                wren.Bag = ["rope", "torch"];

                Console.WriteLine($"{wren.Name}, level {wren.Level} {wren.Role}");
                Console.WriteLine($"Speed {wren.Speed}, resting: {wren.IsResting}");
                Console.WriteLine($"Bag: {string.Join(", ", wren.Bag)}");

                enum HeroClass
                {
                    Warrior,
                    Ranger,
                    Mage,
                }

                class Hero
                {
                    public string Name = "Wren";
                    public HeroClass Role = HeroClass.Ranger;
                    public int Level = 1;
                    public double Speed;
                    public bool IsResting;
                    public string[] Bag = [];
                }
                """,
                """
                This prints `Wren, level 3 Ranger`, then `Speed 1.25, resting: True`, then `Bag: rope, torch`.

                Hero's fields use six different types. Role is a HeroClass, the enum declared above the class, and prints as its value's name. Speed and IsResting start at their defaults, 0 and false, until the program sets them. Bag is an array of strings, starting empty with `[]`, and the program gives it a new array of two items.

                **Try this:** take `= HeroClass.Ranger` off Role. The first line now says Warrior, the enum's first value, whose number is 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var door = new Door();
                Console.WriteLine($"{door.Keys} {door.IsOpen}");
                door.Keys = 1;
                door.IsOpen = true;

                class Door
                {
                    public int Keys;
                    public bool IsOpen;
                }
                """,
                "What does this print?",
                ["0 False", "1 True", "Nothing: error, because Keys has no value yet", "null null"],
                0,
                "Fields without starting values begin at their defaults: 0 for an int and false for a bool. The program only changes them after printing."),
            new PredictQuestion(
                """
                var hero = new Hero();
                for (int day = 1; day <= 3; day++)
                {
                    int found = 2;
                    hero.Gold += found;
                }
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    public int Gold = 10;
                }
                """,
                "What does this print?",
                ["16", "12", "6", "2"],
                0,
                "found is a local variable, made fresh each day. Gold is a field of the hero made before the loop, so it keeps adding up: 10, 12, 14, 16."),
            new PredictQuestion(
                """
                class Hero
                {
                    public int MaxHealth = 30;
                    public int Health = MaxHealth;
                }
                """,
                "What does the compiler say about this class?",
                ["Error CS0236: a field's starting value can't read another field", "Nothing: Health starts at 30", "Nothing: Health starts at 0", "Warning CS8618"],
                0,
                "A starting value can't use another field, because the object isn't finished being made. Write 30 for both."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Starting from defaults",
                Prompt = """
                    Write a class `Quest` with two fields and no starting values: `Reward`, an int, and `IsDone`, a bool. Make a quest and print its fields. Then set the reward to 50, mark it done, and print them again:

                    ```text
                    Reward 0, done: False
                    Reward 50, done: True
                    ```
                    """,
                ExpectedOutput = "Reward 0, done: False\nReward 50, done: True",
                MustContain = ["public int Reward;", "public bool IsDone;"],
                MustNotContain = ["Reward 0", "Reward 50"],
                Hint = "Copy the shape of the chest example. Print the same line twice, with the two changes between.",
                Solution = """
                    var quest = new Quest();
                    Console.WriteLine($"Reward {quest.Reward}, done: {quest.IsDone}");

                    quest.Reward = 50;
                    quest.IsDone = true;
                    Console.WriteLine($"Reward {quest.Reward}, done: {quest.IsDone}");

                    class Quest
                    {
                        public int Reward;
                        public bool IsDone;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Name the hero",
                Prompt = """
                    Sharpen warns about Name: **CS8618**, Non-nullable field 'Name' must contain a non-null value when exiting constructor. Its default is null, so the output starts with nothing at all. Give Name the starting value `Ayla`, so the program prints:

                    ```text
                    Ayla has 5 gold.
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Gold += 5;
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name;
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Ayla has 5 gold.",
                MustContain = ["public string Name = \"Ayla\";"],
                Hint = "A starting value goes after the field's name, before the semicolon, as in public int Health = 30;.",
                Solution = """
                    var hero = new Hero();
                    hero.Gold += 5;
                    Console.WriteLine($"{hero.Name} has {hero.Gold} gold.");

                    class Hero
                    {
                        public string Name = "Ayla";
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The hero remembers",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`Bram`), `Health` (40) and `Xp`, an int with no starting value. In a for loop over 3 fights, Bram takes 5 damage and earns 30 XP each time. Then print:

                    ```text
                    Bram: 25 health, 90 XP
                    ```
                    """,
                ExpectedOutput = "Bram: 25 health, 90 XP",
                MustContain = ["public int Xp;", "for ("],
                MustNotContain = ["25 health", "90 XP"],
                Hint = "Make Bram before the loop, so his fields last through all three fights. Inside the loop, change bram.Health and bram.Xp.",
                Solution = """
                    var bram = new Hero();

                    for (int fight = 1; fight <= 3; fight++)
                    {
                        bram.Health -= 5;
                        bram.Xp += 30;
                    }

                    Console.WriteLine($"{bram.Name}: {bram.Health} health, {bram.Xp} XP");

                    class Hero
                    {
                        public string Name = "Bram";
                        public int Health = 40;
                        public int Xp;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a shop item",
                Prompt = """
                    Without looking back, write a class `Item` with fields `Name` (`Lantern`), `Price` (an int, 12), `Weight` (a double, 1.5) and `IsMagic` (a bool with no starting value). Make one and print it. Then enchant it: set IsMagic to true and add 30 to its price, and print it again:

                    ```text
                    Lantern: 12 gold, 1.5 kg, magic: False
                    Lantern: 42 gold, 1.5 kg, magic: True
                    ```
                    """,
                ExpectedOutput = "Lantern: 12 gold, 1.5 kg, magic: False\nLantern: 42 gold, 1.5 kg, magic: True",
                MustContain = ["class Item", "public double Weight"],
                MustNotContain = ["12 gold", "42"],
                Hint = "Four fields, each with public, a type and a name; IsMagic ends straight after its name. Print the same line before and after the two changes.",
                Solution = """
                    var lantern = new Item();
                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold, {lantern.Weight} kg, magic: {lantern.IsMagic}");

                    lantern.IsMagic = true;
                    lantern.Price += 30;
                    Console.WriteLine($"{lantern.Name}: {lantern.Price} gold, {lantern.Weight} kg, magic: {lantern.IsMagic}");

                    class Item
                    {
                        public string Name = "Lantern";
                        public int Price = 12;
                        public double Weight = 1.5;
                        public bool IsMagic;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A bear's mood",
                Prompt = """
                    Write an enum `Mood` with the values `Calm`, `Wary` and `Angry`, and a class `Bear` with two fields: `Name` (`Old Bruin`), and `Mood`, of type Mood, with no starting value. A field can share its type's name, so `public Mood Mood;` is fine.

                    Make a bear and print its mood. Then the hero steps on a branch: set its mood to Wary, and print again:

                    ```text
                    Old Bruin is Calm.
                    A branch snaps. Old Bruin is Wary.
                    ```
                    """,
                ExpectedOutput = "Old Bruin is Calm.\nA branch snaps. Old Bruin is Wary.",
                MustContain = ["enum Mood", "public Mood Mood;"],
                MustNotContain = ["is Calm", "is Wary"],
                Hint = "An enum field with no starting value starts at the enum's first value. To change it, write bear.Mood = Mood.Wary;.",
                Solution = """
                    var bear = new Bear();
                    Console.WriteLine($"{bear.Name} is {bear.Mood}.");

                    bear.Mood = Mood.Wary;
                    Console.WriteLine($"A branch snaps. {bear.Name} is {bear.Mood}.");

                    enum Mood
                    {
                        Calm,
                        Wary,
                        Angry,
                    }

                    class Bear
                    {
                        public string Name = "Old Bruin";
                        public Mood Mood;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Full health from the start",
                Prompt = """
                    This program won't run. Sharpen reports **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Hero.MaxHealth'. A new hero should start at full health. Fix it so it prints:

                    ```text
                    Health: 21/30
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 9;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth = 30;
                        public int Health = MaxHealth;
                    }
                    """,
                ExpectedOutput = "Health: 21/30",
                MustNotContain = ["= MaxHealth"],
                Hint = "A starting value can't read another field. What number should Health start at?",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 9;
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");

                    class Hero
                    {
                        public int MaxHealth = 30;
                        public int Health = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Volleys",
                Prompt = """
                    Write a class `Quiver` with fields `Arrows` (20) and `Volleys`, an int with no starting value. A volley shoots 3 arrows. With a while loop, shoot volleys for as long as there are at least 3 arrows, counting each volley in the quiver's Volleys field, and print each one. Then print how many there were:

                    ```text
                    Volley 1: 17 arrows left
                    Volley 2: 14 arrows left
                    Volley 3: 11 arrows left
                    Volley 4: 8 arrows left
                    Volley 5: 5 arrows left
                    Volley 6: 2 arrows left
                    Out of arrows after 6 volleys.
                    ```
                    """,
                ExpectedOutput = "Volley 1: 17 arrows left\nVolley 2: 14 arrows left\nVolley 3: 11 arrows left\nVolley 4: 8 arrows left\nVolley 5: 5 arrows left\nVolley 6: 2 arrows left\nOut of arrows after 6 volleys.",
                MustContain = ["public int Volleys;", "while ("],
                MustNotContain = ["6 volleys", "17"],
                Hint = "The loop's condition is quiver.Arrows >= 3. Inside, take 3 arrows, add 1 to quiver.Volleys with ++, and print.",
                Solution = """
                    var quiver = new Quiver();

                    while (quiver.Arrows >= 3)
                    {
                        quiver.Arrows -= 3;
                        quiver.Volleys++;
                        Console.WriteLine($"Volley {quiver.Volleys}: {quiver.Arrows} arrows left");
                    }

                    Console.WriteLine($"Out of arrows after {quiver.Volleys} volleys.");

                    class Quiver
                    {
                        public int Arrows = 20;
                        public int Volleys;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The chest's lock",
                Prompt = """
                    Write a class `Chest` with fields `Gold` (30), `IsLocked` (true) and `Tries`, an int with no starting value. The lock's code is `7`, and the player gets 3 tries. While the chest is locked and fewer than 3 tries have been used, print `Guess the code:` and read a guess. Every guess counts as a try. A right guess unlocks the chest; a wrong one prints `Wrong.`.

                    Afterwards, if the chest is still locked, print `The lock holds. The chest stays shut.`. Otherwise say how many tries it took, and how much gold is inside.

                    If the player types `4`, `9` and `7`:

                    ```text
                    Guess the code:
                    Wrong.
                    Guess the code:
                    Wrong.
                    Guess the code:
                    The lock clicks open after 3 tries! You take 30 gold.
                    ```
                    """,
                Input = ["4", "9", "7"],
                ExpectedOutput = "Guess the code:\nWrong.\nGuess the code:\nWrong.\nGuess the code:\nThe lock clicks open after 3 tries! You take 30 gold.",
                MustContain = ["class Chest", "public int Tries;"],
                MustNotContain = ["3 tries", "30 gold"],
                Hint = "The while condition uses two fields: chest.IsLocked && chest.Tries < 3. Read the guess as a string and compare it with \"7\". After the loop, an if on chest.IsLocked picks the message.",
                Solution = """
                    var chest = new Chest();

                    while (chest.IsLocked && chest.Tries < 3)
                    {
                        Console.WriteLine("Guess the code:");
                        string guess = Console.ReadLine() ?? "";
                        chest.Tries++;

                        if (guess == "7")
                        {
                            chest.IsLocked = false;
                        }
                        else
                        {
                            Console.WriteLine("Wrong.");
                        }
                    }

                    if (chest.IsLocked)
                    {
                        Console.WriteLine("The lock holds. The chest stays shut.");
                    }
                    else
                    {
                        Console.WriteLine($"The lock clicks open after {chest.Tries} tries! You take {chest.Gold} gold.");
                    }

                    class Chest
                    {
                        public int Gold = 30;
                        public bool IsLocked = true;
                        public int Tries;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0825**, The contextual keyword 'var' may only appear within a local variable declaration or in script code. Fix it so it prints:

                    ```text
                    Potions: 3
                    ```
                    """,
                BrokenCode = """
                    var bag = new Bag();
                    bag.Potions += 2;
                    Console.WriteLine($"Potions: {bag.Potions}");

                    class Bag
                    {
                        public var Potions = 1;
                    }
                    """,
                ExpectedOutput = "Potions: 3",
                Hint = "var is fine for the local variable bag at the top. Inside the class, a field needs its type written out.",
                Solution = """
                    var bag = new Bag();
                    bag.Potions += 2;
                    Console.WriteLine($"Potions: {bag.Potions}");

                    class Bag
                    {
                        public int Potions = 1;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0102**, The type 'Hero' already contains a definition for 'Gold'. The hero starts with 5 gold. Fix it so it prints:

                    ```text
                    Gold: 15
                    ```
                    """,
                BrokenCode = """
                    var hero = new Hero();
                    hero.Gold += 10;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold = 5;
                        public string Name = "Ayla";
                        public int Gold = 0;
                    }
                    """,
                ExpectedOutput = "Gold: 15",
                Hint = "A class can have only one member with each name. Which of the two Gold fields gives the starting value the prompt asks for?",
                Solution = """
                    var hero = new Hero();
                    hero.Gold += 10;
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold = 5;
                        public string Name = "Ayla";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a field?",
                null,
                ["A variable declared inside a class, which each instance has its own copy of", "A method that belongs to a class", "A variable declared inside a method", "The starting value of a variable"],
                0,
                "Fields are the variables a class declares. Every instance gets its own set, and together they hold its state."),
            new QuizQuestion(
                "A new object's IsOpen field is declared like this. What does it start as?",
                "public bool IsOpen;",
                ["false", "true", "null", "Nothing: it can't be read until it's set"],
                0,
                "A field with no starting value begins at its type's default value, and a bool's default is false."),
            new QuizQuestion(
                "Why give every string field a starting value, such as \"\"?",
                null,
                ["Otherwise it starts as null, and C# warns with CS8618", "Strings can't be changed after new", "Without one, the class won't compile", "It makes the string public"],
                0,
                "A string's default is null: no string at all. With C#'s null checks on, that gets warning CS8618, and printing it shows nothing."),
            new QuizQuestion(
                "How long does a field last?",
                null,
                ["As long as its object does", "While the method that set it is running", "Until the end of the line it was set on", "Until another object of the class is made"],
                0,
                "A field belongs to its object, so it lasts as long as the object. Local variables only last while their block runs."),
            new QuizQuestion(
                "What's the usual name for a public field holding the most health a hero can have?",
                null,
                ["MaxHealth", "maxHealth", "max_health", "MAXHEALTH"],
                0,
                "Public fields are named in PascalCase, like methods and types. camelCase is for local variables and parameters."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.4.c1", "What is a field?", "A variable declared inside a class. Each instance has its own copy, and together they hold the object's state."),
            new RecapCard("2.1.4.c2", "What are the default values of fields?", "0 for numbers, false for bool, null for strings and other objects, and the value numbered 0 for an enum."),
            new RecapCard("2.1.4.c3", "Why give a string field a starting value?", "Its default is null, which C# warns about with CS8618. A starting value such as \"\" avoids it."),
            new RecapCard("2.1.4.c4", "Field or local variable: which lasts longer?", "A field lives as long as its object. A local variable lives only while its block runs."),
        ],
    };

    private static LessonContent Methods() => new()
    {
        LessonId = "2.1.5",
        Concept = """
            Fields give an object its state. Methods give it behaviour. An **instance method** is a method declared in a class without static. It belongs to each object, and works with that object's own fields.

            Taking damage is something a hero does, so the code for it belongs with the hero. Then every place in the game that hurts a hero says so in one line, `ayla.TakeDamage(7)`, and the rules for damage live in one place.

            Think of the lanterns along a street. Each has a little shutter for dimming it, and every shutter works the same way. Slide the shutter on one lantern, and that lantern dims; the others don't notice.

            **An instance method:**

            ```
            var ayla = new Hero();
            ayla.TakeDamage(7);
            Console.WriteLine($"Ayla has {ayla.Health} health.");

            class Hero
            {
                public int Health = 30;

                public void TakeDamage(int amount)
                {
                    Health -= amount;
                }
            }
            ```

            ```text
            Ayla has 23 health.
            ```

            **Piece by piece:**

            - `public void TakeDamage(int amount)` is a method like the ones in unit 1.7, written inside the class, with public in front and no static.
            - Inside it, `Health` means the Health field of the object the method was called on. There's no need to hand the health in, or to use ref: the method can already reach its object's fields.
            - `ayla.TakeDamage(7);` calls the method on ayla: an instance, a dot, the method's name and its arguments. While it runs, Health means ayla's Health.

            **Everything from unit 1.7 still works.** Instance methods take parameters, hand back values with return, can be written with =>, and can be overloaded (lesson 1.13.2). Most of them do one of three jobs:

            - Change the state: `TakeDamage`, `Heal`, `Spend`. These are usually void.
            - Answer a question about the state, without changing it: `public bool IsDefeated() => Health <= 0;`.
            - Describe the object: `public string Describe() => $"{Name}: {Health} health";`.

            **Rules in one place.** If every change to Health goes through Hero's methods, a rule written there is kept everywhere. This TakeDamage never lets health fall below 0, wherever it's called from:

            ```
            public void TakeDamage(int amount)
            {
                Health = Math.Max(Health - amount, 0);
            }
            ```

            Code outside the class can still change the field directly, as in `ayla.Health -= 50;`. Unit 2.2 shows how a class can stop that.

            **The rules:**

            1. Write the method inside the class, with public and no static.
            2. Inside the class, use the fields and the other methods by name alone.
            3. Outside the class, call it through an instance: `ayla.Heal(10)`.

            **Common mistakes:**

            - A misspelled method: `ayla.TakeDamge(7)` is **CS1061**, 'Hero' does not contain a definition for 'TakeDamge'.
            - Leaving off the brackets: `bool down = ayla.IsDefeated;` is **CS0428**, from lesson 1.7.1. A method needs its brackets to run.
            - Calling it through the class's name: `Hero.TakeDamage(7)` is **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.TakeDamage(int)'. Which hero should take the damage? Call it through one. Lesson 2.1.7 says more.
            - Using a variable from the top of the file: inside a class, the statements' variables don't exist, so using one is **CS0103**. Hand it to the method as an argument instead.
            """,
        UnderTheHood = """
            There's only one copy of TakeDamage's code, however many heroes there are. So how does Health know whose health to change? When you call `ayla.TakeDamage(7)`, C# quietly hands the method one extra thing besides the 7: the instance it was called on. Inside the method, every field's name is looked up in that instance. Call `bram.TakeDamage(7)`, and the same code runs with bram handed in instead. Lesson 2.1.8 shows how to use that hidden extra yourself.

            That's also why CS0120 happens. `Hero.TakeDamage(7)` names the class, not an instance, so there's nothing to hand in, and no Health to change.

            You've been calling instance methods since Part 1. `log.Append("Hit!")` runs Append for the StringBuilder in log, and `name.ToUpper()` runs ToUpper for the string in name. The people who made .NET wrote those classes the same way you're writing Hero.
            """,
        Examples =
        [
            new WorkedExample(
                "An object takes damage",
                """
                var ayla = new Hero();
                ayla.TakeDamage(7);
                Console.WriteLine($"Ayla has {ayla.Health} health.");

                class Hero
                {
                    public int Health = 30;

                    public void TakeDamage(int amount)
                    {
                        Health -= amount;
                    }
                }
                """,
                """
                This prints `Ayla has 23 health.`

                Line 2 calls TakeDamage on ayla, with 7 as its argument. Inside the method, `Health -= amount;` changes the Health of the object it was called on: ayla's, from 30 to 23. Line 3 reads the field to show the new state.

                Compare it with the Combat class of lesson 2.1.1: no ref, no health handed in, and no way to change the wrong hero by passing the wrong variable.

                **Try this:** call `ayla.TakeDamage(10);` a second time before printing. Ayla ends with 13 health.
                """),
            new WorkedExample(
                "Three jobs a method can do",
                """
                var wolf = new Wolf();
                Console.WriteLine(wolf.Describe());

                wolf.TakeDamage(25);
                Console.WriteLine(wolf.Describe());

                wolf.TakeDamage(25);
                Console.WriteLine(wolf.Describe());
                Console.WriteLine($"Defeated: {wolf.IsDefeated()}");

                class Wolf
                {
                    public string Name = "Grey wolf";
                    public int Health = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public bool IsDefeated() => Health == 0;

                    public string Describe() => $"{Name}: {Health} health";
                }
                """,
                """
                This prints `Grey wolf: 40 health`, `Grey wolf: 15 health`, `Grey wolf: 0 health` and `Defeated: True`.

                Wolf has one method for each job. TakeDamage changes the state, and its Math.Max keeps health from going below 0: the second hit would take it to -10. IsDefeated answers a question without changing anything. Describe hands back a line about the wolf, built from its own fields.

                IsDefeated and Describe are written with =>, as in lesson 1.7.9.

                **Try this:** add a method `public void Heal(int amount)` that adds to Health, and heal the wolf for 5 before the last Describe.
                """),
            new WorkedExample(
                "A method that uses another",
                """
                var purse = new Purse();
                Console.WriteLine(purse.Spend(8) ? "You buy a potion." : "Not enough gold.");
                Console.WriteLine(purse.Spend(8) ? "You buy a potion." : "Not enough gold.");
                Console.WriteLine($"Gold left: {purse.Gold}");

                class Purse
                {
                    public int Gold = 12;

                    public bool CanAfford(int price) => Gold >= price;

                    public bool Spend(int price)
                    {
                        if (!CanAfford(price))
                        {
                            return false;
                        }

                        Gold -= price;
                        return true;
                    }
                }
                """,
                """
                This prints `You buy a potion.`, then `Not enough gold.`, then `Gold left: 4`.

                Spend calls CanAfford by its name alone: it's in the same class, and it runs for the same purse. The first 8 is affordable, so Spend takes it and hands back true. The second time only 4 is left, so CanAfford says no, Spend takes nothing, and hands back false. The rule "never spend gold you don't have" lives inside Purse, so no caller can forget it.

                The calls at the top use the conditional operator from lesson 1.12.1 to pick a line from Spend's answer.

                **Try this:** start the purse with 16 gold. Both potions are bought, and 0 is left.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var potion = new Potion();
                potion.Sip();
                potion.Sip();
                Console.WriteLine(potion.Sips);

                class Potion
                {
                    public int Sips = 3;

                    public void Sip()
                    {
                        Sips--;
                    }
                }
                """,
                "What does this print?",
                ["1", "3", "2", "Nothing: Sip can't change a field"],
                0,
                "Each call to Sip takes 1 from the Sips field of the potion it was called on. Two calls take 3 down to 1."),
            new PredictQuestion(
                """
                var torch = new Torch();
                bool lit = torch.IsLit;
                Console.WriteLine(lit);

                class Torch
                {
                    public int Fuel = 5;

                    public bool IsLit() => Fuel > 0;
                }
                """,
                "What happens when you run this?",
                ["Error CS0428: IsLit is a method, so it needs brackets", "It prints True", "It prints 5", "It prints False"],
                0,
                "IsLit is a method, not a field. Without brackets it isn't called, and C# can't turn the method itself into a bool. torch.IsLit() would print True."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                var bram = new Hero();
                bram.Heal(15);
                Console.WriteLine($"{ayla.Health} {bram.Health}");

                class Hero
                {
                    public int Health = 20;

                    public void Heal(int amount)
                    {
                        Health += amount;
                    }
                }
                """,
                "What does this print?",
                ["20 35", "35 35", "35 20", "20 20"],
                0,
                "Heal was called on bram, so inside it Health meant bram's Health. ayla's is untouched."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first instance method",
                Prompt = """
                    Write a class `Hero` with a field `Health` (30) and an instance method `Heal` that takes an amount and adds it to Health. Make a hero, take 12 from her health directly, then heal her for 8 with your method, and print:

                    ```text
                    Health: 26
                    ```
                    """,
                ExpectedOutput = "Health: 26",
                MustContain = ["public void Heal(int", ".Heal(8)"],
                MustNotContain = ["26"],
                Hint = "Copy the shape of TakeDamage from the first example, with += instead of -=. Call it as hero.Heal(8);.",
                Solution = """
                    var hero = new Hero();
                    hero.Health -= 12;
                    hero.Heal(8);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 30;

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Into the object",
                Prompt = """
                    This program keeps a lantern's oil in a loose variable and burns it with a static method and ref. Rewrite it with a class `Lantern` that has a field `Oil` (10) and an instance method `Burn(int hours)`. It should still print:

                    ```text
                    Oil left: 6
                    ```
                    """,
                StarterCode = """
                    int lanternOil = 10;
                    Lamp.Burn(ref lanternOil, 4);
                    Console.WriteLine($"Oil left: {lanternOil}");

                    static class Lamp
                    {
                        public static void Burn(ref int oil, int hours)
                        {
                            oil -= hours;
                        }
                    }
                    """,
                ExpectedOutput = "Oil left: 6",
                MustContain = ["class Lantern", ".Burn(4)"],
                MustNotContain = ["ref ", "static"],
                Hint = "The oil becomes a field of Lantern, so Burn only needs the hours: Oil -= hours;. Make a lantern with new and call lantern.Burn(4);.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn(4);
                    Console.WriteLine($"Oil left: {lantern.Oil}");

                    class Lantern
                    {
                        public int Oil = 10;

                        public void Burn(int hours)
                        {
                            Oil -= hours;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Is it down?",
                Prompt = """
                    Write a class `Wolf` with a field `Health` (40) and two methods: `TakeDamage(int amount)`, and `IsDefeated()`, which answers true when Health is 0 or less. Hit the wolf for 25 and print IsDefeated, then hit it for 25 again and print it again:

                    ```text
                    Defeated: False
                    Defeated: True
                    ```
                    """,
                ExpectedOutput = "Defeated: False\nDefeated: True",
                MustContain = ["public bool IsDefeated()", "IsDefeated()}"],
                MustNotContain = ["Defeated: True", "Defeated: False"],
                Hint = "IsDefeated can be one line: public bool IsDefeated() => Health <= 0;. Call it with its brackets inside $\"...\".",
                Solution = """
                    var wolf = new Wolf();

                    wolf.TakeDamage(25);
                    Console.WriteLine($"Defeated: {wolf.IsDefeated()}");

                    wolf.TakeDamage(25);
                    Console.WriteLine($"Defeated: {wolf.IsDefeated()}");

                    class Wolf
                    {
                        public int Health = 40;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }

                        public bool IsDefeated() => Health <= 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: describe a potion",
                Prompt = """
                    Without looking back, write a class `Potion` with fields `Name` (`Healing draught`), `Heal` (20) and `Price` (8), and a method `Describe` that hands back a line about it, built from its fields. Print it:

                    ```text
                    Healing draught: heals 20, 8 gold
                    ```
                    """,
                ExpectedOutput = "Healing draught: heals 20, 8 gold",
                MustContain = ["public string Describe()", ".Describe()"],
                MustNotContain = ["heals 20", "8 gold"],
                Hint = "Describe hands back a string, so its return type is string. Written with =>, it's one line: the $\"...\" text using Name, Heal and Price.",
                Solution = """
                    var potion = new Potion();
                    Console.WriteLine(potion.Describe());

                    class Potion
                    {
                        public string Name = "Healing draught";
                        public int Heal = 20;
                        public int Price = 8;

                        public string Describe() => $"{Name}: heals {Heal}, {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the rule",
                Prompt = """
                    This hero's health goes below 0. Change TakeDamage, and only TakeDamage, so health never falls below 0, wherever it's called from. It should print:

                    ```text
                    Health: 8
                    Health: 0
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(12);
                    Console.WriteLine($"Health: {hero.Health}");
                    hero.TakeDamage(12);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 20;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 8\nHealth: 0",
                MustContain = ["Math.Max("],
                Hint = "Math.Max hands back the larger of two numbers. The larger of Health - amount and 0 is never below 0.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(12);
                    Console.WriteLine($"Health: {hero.Health}");
                    hero.TakeDamage(12);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 20;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Healing, up to the max",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`Ayla`), `Health` (30) and `MaxHealth` (30), and three methods:

                    - `TakeDamage(int amount)`, which never takes health below 0;
                    - `Heal(int amount)`, which never takes health above MaxHealth;
                    - `Describe()`, which hands back the name and health, as below.

                    Ayla takes 15 damage, then heals 7, then heals 20. Print her after each:

                    ```text
                    Ayla: 15/30
                    Ayla: 22/30
                    Ayla: 30/30
                    ```
                    """,
                ExpectedOutput = "Ayla: 15/30\nAyla: 22/30\nAyla: 30/30",
                MustContain = ["public void Heal(", "Math.Min("],
                MustNotContain = ["15/30", "22/30", "30/30"],
                Hint = "Math.Min hands back the smaller of two numbers, so Math.Min(Health + amount, MaxHealth) can't go above the max.",
                Solution = """
                    var ayla = new Hero();

                    ayla.TakeDamage(15);
                    Console.WriteLine(ayla.Describe());

                    ayla.Heal(7);
                    Console.WriteLine(ayla.Describe());

                    ayla.Heal(20);
                    Console.WriteLine(ayla.Describe());

                    class Hero
                    {
                        public string Name = "Ayla";
                        public int Health = 30;
                        public int MaxHealth = 30;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                        }

                        public void Heal(int amount)
                        {
                            Health = Math.Min(Health + amount, MaxHealth);
                        }

                        public string Describe() => $"{Name}: {Health}/{MaxHealth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A shield that wears out",
                Prompt = """
                    Write a class `Shield` with fields `Durability` (2) and `Armour` (4), and two methods:

                    - `IsBroken()`, which answers true when Durability is 0;
                    - `Block(int damage)`, which uses IsBroken. If the shield is broken, it hands back the full damage. Otherwise it uses up 1 durability and hands back the damage minus the Armour, but never less than 0.

                    Block three hits, of 6, 3 and 6, and print how much gets through each time:

                    ```text
                    Hit for 6: 2 gets through
                    Hit for 3: 0 gets through
                    Hit for 6: 6 gets through
                    ```
                    """,
                ExpectedOutput = "Hit for 6: 2 gets through\nHit for 3: 0 gets through\nHit for 6: 6 gets through",
                MustContain = ["public int Block(", "IsBroken()"],
                MustNotContain = ["2 gets", "0 gets", "6 gets"],
                Hint = "Block starts with a guard clause: if (IsBroken()) return the damage. After that, Durability--; and return Math.Max(damage - Armour, 0);. An array of the three hits and a foreach keep the top short.",
                Solution = """
                    var shield = new Shield();
                    int[] hits = [6, 3, 6];

                    foreach (int hit in hits)
                    {
                        Console.WriteLine($"Hit for {hit}: {shield.Block(hit)} gets through");
                    }

                    class Shield
                    {
                        public int Durability = 2;
                        public int Armour = 4;

                        public bool IsBroken() => Durability == 0;

                        public int Block(int damage)
                        {
                            if (IsBroken())
                            {
                                return damage;
                            }

                            Durability--;
                            return Math.Max(damage - Armour, 0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The training dummy, as an object",
                Prompt = """
                    Write a class `Dummy` with fields `Health` (60) and `Hits`, an int with no starting value, and three methods:

                    - `Strike(int damage)`: takes the damage, never below 0, and counts the hit;
                    - `IsBroken()`: true when Health is 0;
                    - `Describe()`: hands back a line like `Dummy: 45 health | hits: 1`.

                    Until the dummy breaks, print `Strike for how much?` and read a number. If it isn't a number, print `That isn't a number.` and ask again. Otherwise strike the dummy and print its description. When it breaks, say how many hits it took.

                    If the player types `15`, `abc`, `20` and `30`:

                    ```text
                    Strike for how much?
                    Dummy: 45 health | hits: 1
                    Strike for how much?
                    That isn't a number.
                    Strike for how much?
                    Dummy: 25 health | hits: 2
                    Strike for how much?
                    Dummy: 0 health | hits: 3
                    The dummy breaks after 3 hits!
                    ```
                    """,
                Input = ["15", "abc", "20", "30"],
                ExpectedOutput = "Strike for how much?\nDummy: 45 health | hits: 1\nStrike for how much?\nThat isn't a number.\nStrike for how much?\nDummy: 25 health | hits: 2\nStrike for how much?\nDummy: 0 health | hits: 3\nThe dummy breaks after 3 hits!",
                MustContain = ["class Dummy", "public void Strike("],
                MustNotContain = ["3 hits"],
                Hint = "Loop with while (!dummy.IsBroken()). Use int.TryParse to read the number, and continue when it fails. Strike uses Math.Max and Hits++.",
                Solution = """
                    var dummy = new Dummy();

                    while (!dummy.IsBroken())
                    {
                        Console.WriteLine("Strike for how much?");
                        string text = Console.ReadLine() ?? "";
                        if (!int.TryParse(text, out int damage))
                        {
                            Console.WriteLine("That isn't a number.");
                            continue;
                        }

                        dummy.Strike(damage);
                        Console.WriteLine(dummy.Describe());
                    }

                    Console.WriteLine($"The dummy breaks after {dummy.Hits} hits!");

                    class Dummy
                    {
                        public int Health = 60;
                        public int Hits;

                        public void Strike(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                            Hits++;
                        }

                        public bool IsBroken() => Health == 0;

                        public string Describe() => $"Dummy: {Health} health | hits: {Hits}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.5.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Heal(int)'. Fix it so it prints:

                    ```text
                    Cole has 25 health.
                    ```
                    """,
                BrokenCode = """
                    var cole = new Hero();
                    Hero.Heal(10);
                    Console.WriteLine($"Cole has {cole.Health} health.");

                    class Hero
                    {
                        public int Health = 15;

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Cole has 25 health.",
                Hint = "Heal is an instance method: it heals one particular hero. Which hero should it be called on?",
                Solution = """
                    var cole = new Hero();
                    cole.Heal(10);
                    Console.WriteLine($"Cole has {cole.Health} health.");

                    class Hero
                    {
                        public int Health = 15;

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.5.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0103**, The name 'potionStrength' does not exist in the current context. The method can't see the variable at the top of the file. Give DrinkPotion a parameter instead, so it prints:

                    ```text
                    Health: 30
                    ```
                    """,
                BrokenCode = """
                    int potionStrength = 20;
                    var hero = new Hero();
                    hero.DrinkPotion();
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 10;

                        public void DrinkPotion()
                        {
                            Health += potionStrength;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 30",
                Hint = "Add a parameter, such as int strength, to DrinkPotion, use it inside, and pass potionStrength in the call.",
                Solution = """
                    int potionStrength = 20;
                    var hero = new Hero();
                    hero.DrinkPotion(potionStrength);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 10;

                        public void DrinkPotion(int strength)
                        {
                            Health += strength;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an instance method?",
                null,
                ["A method declared in a class without static, which works with its own object's fields", "A method that makes a new instance", "Any method in a static class", "A method that can only be called once"],
                0,
                "An instance method belongs to each object. It's called through an instance, and works with that instance's fields."),
            new QuizQuestion(
                "While this call runs, whose Health does the name Health mean inside TakeDamage?",
                "ayla.TakeDamage(7);",
                ["ayla's", "Every hero's", "The class's own Health, shared by all heroes", "Nobody's, until it's passed in"],
                0,
                "Inside an instance method, a field's name means that field of the object the method was called on: here, ayla."),
            new QuizQuestion(
                "Why doesn't Hero's TakeDamage need the health handed in with ref, as Combat.TakeDamage did?",
                null,
                ["It can already reach the Health field of the object it was called on", "Fields can't be passed with ref", "Instance methods can't have parameters", "Health is static"],
                0,
                "The state lives in the object, and the method runs for that object, so it can change the field directly."),
            new QuizQuestion(
                "Which line calls the instance method Heal on the hero in bram?",
                null,
                ["bram.Heal(10);", "Hero.Heal(10);", "Heal(bram, 10);", "bram.Heal;"],
                0,
                "An instance method is called through an instance: the variable, a dot, the method and its arguments. Through the class's name it's CS0120."),
            new QuizQuestion(
                "What does this method do?",
                "public bool IsDefeated() => Health <= 0;",
                ["Answers whether the object's health is 0 or less, without changing anything", "Sets the health to 0", "Defeats the object", "Changes Health to a bool"],
                0,
                "It's a question method: it reads the object's state and hands back true or false. Nothing is changed."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.5.c1", "What is an instance method?", "A method declared in a class without static. You call it through an instance, and it works with that instance's fields."),
            new RecapCard("2.1.5.c2", "Inside Hero's TakeDamage, what does Health mean?", "The Health field of the object the method was called on, such as ayla's in ayla.TakeDamage(7)."),
            new RecapCard("2.1.5.c3", "Why put a rule, like health never below 0, inside a method?", "Then every change made through the method keeps the rule, wherever it's called from."),
            new RecapCard("2.1.5.c4", "What's wrong with Hero.TakeDamage(7) when TakeDamage isn't static?", "It doesn't say which hero, so it's CS0120. Call it through an instance: ayla.TakeDamage(7)."),
        ],
    };

    private static LessonContent ManyObjectsFromOneClass() => new()
    {
        LessonId = "2.1.6",
        Concept = """
            One class can make as many objects as your game needs: a party of heroes, a pack of wolves, a shelf of potions. This lesson puts the last few together. Each object keeps its own state in its own fields, and every object shares the class's behaviour.

            Emberfall's first fight already has two heroes and three wolves. You write the Wolf class once and make three wolves from it. When one wolf takes an arrow, the other two are untouched, and all three fight in exactly the same way.

            Think of a lantern maker's pattern. Every lantern made from it has the same shutter and the same wick, and lights in the same way. But each lantern burns its own oil.

            **A party from one class:**

            ```
            var ayla = new Hero();
            ayla.Name = "Ayla";

            var bram = new Hero();
            bram.Name = "Bram";
            bram.Health = 40;

            ayla.TakeDamage(12);
            bram.TakeDamage(12);

            Console.WriteLine(ayla.Describe());
            Console.WriteLine(bram.Describe());

            class Hero
            {
                public string Name = "Hero";
                public int Health = 30;

                public void TakeDamage(int amount)
                {
                    Health = Math.Max(Health - amount, 0);
                }

                public string Describe() => $"{Name}: {Health} health";
            }
            ```

            ```text
            Ayla: 18 health
            Bram: 28 health
            ```

            **What each object has, and what they share:**

            - Each instance has its own fields. ayla and bram each have a Name and a Health, and setting one never touches the other.
            - Every instance shares the class's methods. There's one TakeDamage, and it works on whichever object it's called on: `ayla.TakeDamage(12)` changes ayla's Health, and `bram.TakeDamage(12)` changes bram's.
            - Every instance starts with the class's starting values. To make one different, change its fields after new, as Bram's health is changed here. Unit 2.4 shows a shorter way, with constructors.

            **Better than parallel arrays.** Lesson 1.16.7 kept foes in parallel arrays, held in step only by their index. Objects can't get out of step: Bram's name and Bram's health are in the same object, so they always go together.

            **A new object each time round.** A loop can make a fresh object on every trip. Each one is used, then left behind when its trip ends:

            ```
            for (int wave = 1; wave <= 3; wave++)
            {
                var wolf = new Wolf();
                wolf.Health += wave * 10;
                Console.WriteLine($"Wave {wave}: a wolf with {wolf.Health} health");
            }
            ```

            **The rules:**

            1. Write the class once, and make an instance with new for each thing in the game.
            2. Give each instance its own variable, with a name that says which one it is.
            3. After new, set the fields that make this one different from the rest.
            4. Call each method through the instance it should act on.

            **Common mistakes:**

            - Two variables with the same name: a second `var wolf = new Wolf();` in the same block is **CS0128**, A local variable or function named 'wolf' is already defined in this scope. Name each one for what makes it different: grey and scar, or firstWolf and secondWolf.
            - Calling a method on the wrong object: `bram.TakeDamage(12)` when Ayla was hit runs without an error, and hurts Bram. Read which instance each call names as carefully as its arguments.
            - Forgetting to set what makes each one different: every hero is called Hero until you give each one its name.
            """,
        UnderTheHood = """
            In memory, each instance is a block of its own, with a slot for each of its fields: ayla's block holds her Name and Health, and bram's holds his. Making a hundred wolves makes a hundred blocks.

            The methods aren't copied. TakeDamage's code is stored once, for the whole class, however many heroes there are. When it runs, it's handed the instance it's working for (lesson 2.1.5's hidden extra), and it reads and writes the fields in that instance's block. So more objects cost memory for their fields, but never for their methods.

            Every instance also carries a little hidden information of its own, including which class it was made from. That's how `Console.WriteLine(ayla)` knows to print Hero, and it's what lets C#, in unit 2.9, pick the right method for an object whose class you only find out while the program runs.
            """,
        Examples =
        [
            new WorkedExample(
                "A party from one class",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";

                var bram = new Hero();
                bram.Name = "Bram";
                bram.Health = 40;

                ayla.TakeDamage(12);
                bram.TakeDamage(12);

                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());

                class Hero
                {
                    public string Name = "Hero";
                    public int Health = 30;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public string Describe() => $"{Name}: {Health} health";
                }
                """,
                """
                This prints `Ayla: 18 health` and `Bram: 28 health`.

                Two instances of Hero, each made with new and then given its own name. Bram's health is set to 40 as well; Ayla keeps the class's 30. Both take 12 damage through the same TakeDamage method, but each call changes the Health of its own object. Describe, also shared, builds each line from its own object's fields.

                **Try this:** add a third hero, Cole, with 25 health, hit him for 30, and print him. He stops at 0, because the rule is in the method every hero shares.
                """),
            new WorkedExample(
                "Heroes and wolves",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                ayla.Might = 14;

                var bram = new Hero();
                bram.Name = "Bram";
                bram.Might = 18;

                var grey = new Wolf();
                var black = new Wolf();

                grey.TakeDamage(ayla.Might);
                black.TakeDamage(bram.Might);
                black.TakeDamage(bram.Might);

                Console.WriteLine($"{ayla.Name} hits the grey wolf: {grey.Health} health left.");
                Console.WriteLine($"{bram.Name} hits the black wolf twice: {black.Health} health left.");

                class Hero
                {
                    public string Name = "Hero";
                    public int Might = 10;
                }

                class Wolf
                {
                    public int Health = 40;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }
                }
                """,
                """
                This prints `Ayla hits the grey wolf: 26 health left.` and `Bram hits the black wolf twice: 4 health left.`

                Four objects from two classes. Each hero's Might is a field, and it goes in as the argument to a wolf's TakeDamage: the grey wolf loses Ayla's 14, and the black wolf loses Bram's 18, twice. Each wolf keeps its own Health, so the two results are independent.

                **Try this:** make Ayla hit the black wolf once more. It drops to 0, not -10, because Wolf's TakeDamage keeps the rule.
                """),
            new WorkedExample(
                "A wolf for each wave",
                """
                for (int wave = 1; wave <= 3; wave++)
                {
                    var wolf = new Wolf();
                    wolf.Health += wave * 10;

                    int arrows = 0;
                    while (!wolf.IsDefeated())
                    {
                        wolf.TakeDamage(15);
                        arrows++;
                    }

                    Console.WriteLine($"Wave {wave}: the wolf falls to {arrows} arrows.");
                }

                class Wolf
                {
                    public int Health = 30;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                    }

                    public bool IsDefeated() => Health == 0;
                }
                """,
                """
                This prints that the wolf in wave 1 falls to 3 arrows, and those in waves 2 and 3 to 4 arrows each.

                Each trip round the for loop makes a new wolf and gives it 10 more health per wave: 40, then 50, then 60. The while loop asks that wolf whether it's defeated and shoots it until it is. When the trip ends, that wolf is left behind, and the next wave brings a fresh one.

                **Try this:** shoot for 20 instead of 15. Now the waves take 2, 3 and 3 arrows.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Lantern();
                var b = new Lantern();
                var c = new Lantern();
                a.Burn(2);
                b.Burn(5);
                a.Burn(1);
                Console.WriteLine($"{a.Oil} {b.Oil} {c.Oil}");

                class Lantern
                {
                    public int Oil = 8;

                    public void Burn(int hours)
                    {
                        Oil -= hours;
                    }
                }
                """,
                "What does this print?",
                ["5 3 8", "0 0 0", "8 8 8", "0 3 8"],
                0,
                "Each lantern burns its own oil. a burns 2 and then 1, b burns 5, and c never burns at all."),
            new PredictQuestion(
                """
                var first = new Hero();
                var second = new Hero();
                second.Name = "Bram";
                Console.WriteLine($"{first.Name} and {second.Name}");

                class Hero
                {
                    public string Name = "Hero";
                }
                """,
                "What does this print?",
                ["Hero and Bram", "Bram and Bram", "Hero and Hero", "Nothing: first has no name"],
                0,
                "Only the second hero's Name was changed. The first keeps the class's starting value."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    var chest = new Chest();
                    chest.Gold += i;
                    Console.Write($"{chest.Gold} ");
                }
                Console.WriteLine();

                class Chest
                {
                    public int Gold = 10;
                }
                """,
                "What does this print?",
                ["11 12 13", "11 13 16", "10 10 10", "1 2 3"],
                0,
                "Each trip makes a new chest with 10 gold and adds that trip's i. With one chest made before the loop, it would print 11 13 16."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A party of three",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`Hero`) and `Health` (30), and a method `Describe` that hands back the name and health. Make three heroes, Ayla, Bram and Cole, setting each one's name after new. Bram has 40 health. Print each:

                    ```text
                    Ayla: 30 health
                    Bram: 40 health
                    Cole: 30 health
                    ```
                    """,
                ExpectedOutput = "Ayla: 30 health\nBram: 40 health\nCole: 30 health",
                MustContain = ["class Hero", ".Describe()"],
                MustNotContain = ["30 health", "40 health"],
                Hint = "Three instances, each in its own variable. After each new, set its Name; for Bram, set Health too. Then print each one's Describe().",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Health = 40;

                    var cole = new Hero();
                    cole.Name = "Cole";

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(cole.Describe());

                    class Hero
                    {
                        public string Name = "Hero";
                        public int Health = 30;

                        public string Describe() => $"{Name}: {Health} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Hit the right wolf",
                Prompt = """
                    Ayla's arrow hits the black wolf, but the program hurts the grey one, and nothing warns you. Fix it so it prints:

                    ```text
                    Grey wolf: 40
                    Black wolf: 25
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf();
                    var black = new Wolf();

                    // Ayla's arrow hits the black wolf.
                    grey.TakeDamage(15);

                    Console.WriteLine($"Grey wolf: {grey.Health}");
                    Console.WriteLine($"Black wolf: {black.Health}");

                    class Wolf
                    {
                        public int Health = 40;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40\nBlack wolf: 25",
                MustContain = ["black.TakeDamage(15)"],
                Hint = "A method changes the object it's called through. Which wolf is named before the dot?",
                Solution = """
                    var grey = new Wolf();
                    var black = new Wolf();

                    // Ayla's arrow hits the black wolf.
                    black.TakeDamage(15);

                    Console.WriteLine($"Grey wolf: {grey.Health}");
                    Console.WriteLine($"Black wolf: {black.Health}");

                    class Wolf
                    {
                        public int Health = 40;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A shelf of potions",
                Prompt = """
                    Write a class `Potion` with fields `Name` (`Potion`) and `Heal` (10), and a method `Describe`. Make three potions: a `Minor draught` that heals 10, a `Healing draught` that heals 20 and a `Greater draught` that heals 35. Print each:

                    ```text
                    Minor draught heals 10.
                    Healing draught heals 20.
                    Greater draught heals 35.
                    ```
                    """,
                ExpectedOutput = "Minor draught heals 10.\nHealing draught heals 20.\nGreater draught heals 35.",
                MustContain = ["class Potion", ".Describe()"],
                MustNotContain = ["heals 10", "heals 20", "heals 35"],
                Hint = "The minor draught only needs its Name set, because 10 is the class's starting value. The other two need their Heal set as well.",
                Solution = """
                    var minor = new Potion();
                    minor.Name = "Minor draught";

                    var healing = new Potion();
                    healing.Name = "Healing draught";
                    healing.Heal = 20;

                    var greater = new Potion();
                    greater.Name = "Greater draught";
                    greater.Heal = 35;

                    Console.WriteLine(minor.Describe());
                    Console.WriteLine(healing.Describe());
                    Console.WriteLine(greater.Describe());

                    class Potion
                    {
                        public string Name = "Potion";
                        public int Heal = 10;

                        public string Describe() => $"{Name} heals {Heal}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: two purses",
                Prompt = """
                    Without looking back, write a class `Purse` with fields `Owner` (`""`) and `Gold` (0), and methods `Earn(int amount)` and `Describe()`. Make a purse for Ayla and one for Wren. Ayla earns 15 and then 7; Wren earns 20. Print:

                    ```text
                    Ayla: 22 gold
                    Wren: 20 gold
                    ```
                    """,
                ExpectedOutput = "Ayla: 22 gold\nWren: 20 gold",
                MustContain = ["class Purse", "public void Earn("],
                MustNotContain = ["22 gold", "20 gold"],
                Hint = "Each purse is its own instance with its own Owner and Gold. Earn adds to Gold; Describe hands back the owner and the gold.",
                Solution = """
                    var aylaPurse = new Purse();
                    aylaPurse.Owner = "Ayla";

                    var wrenPurse = new Purse();
                    wrenPurse.Owner = "Wren";

                    aylaPurse.Earn(15);
                    aylaPurse.Earn(7);
                    wrenPurse.Earn(20);

                    Console.WriteLine(aylaPurse.Describe());
                    Console.WriteLine(wrenPurse.Describe());

                    class Purse
                    {
                        public string Owner = "";
                        public int Gold = 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }

                        public string Describe() => $"{Owner}: {Gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two heroes, one dummy",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`""`), `Might` (10) and `Swings`, an int with no starting value, and a class `Dummy` with a field `Health` (100) and methods `TakeHit(int damage)` (never below 0) and `IsBroken()`. Ayla has 12 Might and Bram 18.

                    They take turns, Ayla first, each hitting the dummy for their Might and counting their swings, until it breaks. Remember who struck last. Then print:

                    ```text
                    Ayla swings 4 times, Bram 3.
                    Ayla breaks the dummy!
                    ```
                    """,
                ExpectedOutput = "Ayla swings 4 times, Bram 3.\nAyla breaks the dummy!",
                MustContain = ["class Hero", "class Dummy", "IsBroken()"],
                MustNotContain = ["4 times", "Ayla breaks"],
                Hint = "Loop while the dummy isn't broken. Inside, Ayla hits and her Swings goes up; if that broke it, break out of the loop. Otherwise Bram hits. Keep the last hitter's name in a string variable.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Might = 12;

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Might = 18;

                    var dummy = new Dummy();
                    string lastBlow = "";

                    while (!dummy.IsBroken())
                    {
                        dummy.TakeHit(ayla.Might);
                        ayla.Swings++;
                        lastBlow = ayla.Name;

                        if (dummy.IsBroken())
                        {
                            break;
                        }

                        dummy.TakeHit(bram.Might);
                        bram.Swings++;
                        lastBlow = bram.Name;
                    }

                    Console.WriteLine($"{ayla.Name} swings {ayla.Swings} times, {bram.Name} {bram.Swings}.");
                    Console.WriteLine($"{lastBlow} breaks the dummy!");

                    class Hero
                    {
                        public string Name = "";
                        public int Might = 10;
                        public int Swings;
                    }

                    class Dummy
                    {
                        public int Health = 100;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                        }

                        public bool IsBroken() => Health == 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From parallel arrays to objects",
                Prompt = """
                    This program keeps two wolves in parallel arrays. Rewrite it with a class `Wolf`, with fields `Name` (`""`) and `Health` (40), and one instance for each wolf, with no arrays at all. Scar starts with 25 health. It should still print:

                    ```text
                    Grey: 40
                    Scar: 15
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Grey", "Scar"];
                    int[] healths = [40, 25];

                    healths[1] -= 10;

                    Console.WriteLine($"{names[0]}: {healths[0]}");
                    Console.WriteLine($"{names[1]}: {healths[1]}");
                    """,
                ExpectedOutput = "Grey: 40\nScar: 15",
                MustContain = ["class Wolf"],
                MustNotContain = ["[]", "names"],
                Hint = "Make grey and scar with new, set each one's Name, and set scar.Health to 25. Then scar.Health -= 10; takes the place of healths[1] -= 10;.",
                Solution = """
                    var grey = new Wolf();
                    grey.Name = "Grey";

                    var scar = new Wolf();
                    scar.Name = "Scar";
                    scar.Health = 25;

                    scar.Health -= 10;

                    Console.WriteLine($"{grey.Name}: {grey.Health}");
                    Console.WriteLine($"{scar.Name}: {scar.Health}");

                    class Wolf
                    {
                        public string Name = "";
                        public int Health = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Levelling up",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`""`), `Level` (1) and `Xp` (0), and two methods:

                    - `GainXp(int amount)`: adds the XP. Then, while XP is at least 100, takes 100 away and adds a level.
                    - `Describe()`: hands back a line like the ones below.

                    Make Ayla and Bram. Ayla gains 150 XP and then 80; Bram gains 90. Print both:

                    ```text
                    Ayla: level 3, 30 XP
                    Bram: level 1, 90 XP
                    ```
                    """,
                ExpectedOutput = "Ayla: level 3, 30 XP\nBram: level 1, 90 XP",
                MustContain = ["public void GainXp("],
                MustNotContain = ["level 3", "level 1,", "30 XP", "90 XP"],
                Hint = "Inside GainXp, a while loop with the condition Xp >= 100 handles a gain big enough for more than one level.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";

                    var bram = new Hero();
                    bram.Name = "Bram";

                    ayla.GainXp(150);
                    ayla.GainXp(80);
                    bram.GainXp(90);

                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Xp = 0;

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            while (Xp >= 100)
                            {
                                Xp -= 100;
                                Level++;
                            }
                        }

                        public string Describe() => $"{Name}: level {Level}, {Xp} XP";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pick a target",
                Prompt = """
                    Two wolves circle the camp: Grey, with 30 health, and Scar, with 45. Write a class `Wolf` with fields `Name` (`""`) and `Health` (30), and methods `IsDefeated()` and `TakeShot(int damage)`. TakeShot takes the damage, never below 0, and hands back the line to print: `Grey falls!` if that shot defeated the wolf, or otherwise its name and health, like `Grey: 15 health`.

                    While either wolf is still standing, ask `Shoot which wolf? (grey/scar)`. A shot does 15 damage. For any other answer, print `No such wolf.`. At the end, say how many shots it took.

                    If the player types `grey`, `scar`, `fox`, `grey`, `scar` and `scar`:

                    ```text
                    Shoot which wolf? (grey/scar)
                    Grey: 15 health
                    Shoot which wolf? (grey/scar)
                    Scar: 30 health
                    Shoot which wolf? (grey/scar)
                    No such wolf.
                    Shoot which wolf? (grey/scar)
                    Grey falls!
                    Shoot which wolf? (grey/scar)
                    Scar: 15 health
                    Shoot which wolf? (grey/scar)
                    Scar falls!
                    The pack is beaten in 5 shots.
                    ```
                    """,
                Input = ["grey", "scar", "fox", "grey", "scar", "scar"],
                ExpectedOutput = "Shoot which wolf? (grey/scar)\nGrey: 15 health\nShoot which wolf? (grey/scar)\nScar: 30 health\nShoot which wolf? (grey/scar)\nNo such wolf.\nShoot which wolf? (grey/scar)\nGrey falls!\nShoot which wolf? (grey/scar)\nScar: 15 health\nShoot which wolf? (grey/scar)\nScar falls!\nThe pack is beaten in 5 shots.",
                MustContain = ["class Wolf", "TakeShot("],
                MustNotContain = ["5 shots", "Grey falls"],
                Hint = "The loop's condition is !grey.IsDefeated() || !scar.IsDefeated(). Inside, an if, else if and else pick the wolf from the answer, print what its TakeShot hands back, and count the shot.",
                Solution = """
                    var grey = new Wolf();
                    grey.Name = "Grey";

                    var scar = new Wolf();
                    scar.Name = "Scar";
                    scar.Health = 45;

                    int shots = 0;
                    while (!grey.IsDefeated() || !scar.IsDefeated())
                    {
                        Console.WriteLine("Shoot which wolf? (grey/scar)");
                        string choice = Console.ReadLine() ?? "";

                        if (choice == "grey")
                        {
                            Console.WriteLine(grey.TakeShot(15));
                            shots++;
                        }
                        else if (choice == "scar")
                        {
                            Console.WriteLine(scar.TakeShot(15));
                            shots++;
                        }
                        else
                        {
                            Console.WriteLine("No such wolf.");
                        }
                    }

                    Console.WriteLine($"The pack is beaten in {shots} shots.");

                    class Wolf
                    {
                        public string Name = "";
                        public int Health = 30;

                        public bool IsDefeated() => Health == 0;

                        public string TakeShot(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                            return IsDefeated() ? $"{Name} falls!" : $"{Name}: {Health} health";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.6.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0128**, A local variable or function named 'wolf' is already defined in this scope. Fix it so it prints:

                    ```text
                    Grey and Scar circle the camp.
                    ```
                    """,
                BrokenCode = """
                    var wolf = new Wolf();
                    wolf.Name = "Grey";

                    var wolf = new Wolf();
                    wolf.Name = "Scar";

                    Console.WriteLine($"{wolf.Name} and {wolf.Name} circle the camp.");

                    class Wolf
                    {
                        public string Name = "";
                    }
                    """,
                ExpectedOutput = "Grey and Scar circle the camp.",
                Hint = "Each instance needs its own variable, with its own name. Name them after the wolves, and use both names in the last line.",
                Solution = """
                    var grey = new Wolf();
                    grey.Name = "Grey";

                    var scar = new Wolf();
                    scar.Name = "Scar";

                    Console.WriteLine($"{grey.Name} and {scar.Name} circle the camp.");

                    class Wolf
                    {
                        public string Name = "";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.6.d2",
                Prompt = """
                    Wren should earn 10 gold a day and keep it, but her purse is empty again every morning. Fix the program so it prints:

                    ```text
                    Day 1: 10 gold
                    Day 2: 20 gold
                    Day 3: 30 gold
                    ```
                    """,
                BrokenCode = """
                    for (int day = 1; day <= 3; day++)
                    {
                        var purse = new Purse();
                        purse.Earn(10);
                        Console.WriteLine($"Day {day}: {purse.Gold} gold");
                    }

                    class Purse
                    {
                        public int Gold = 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Day 1: 10 gold\nDay 2: 20 gold\nDay 3: 30 gold",
                Hint = "How many purses does this program make? A new inside the loop makes a fresh one every day.",
                Solution = """
                    var purse = new Purse();
                    for (int day = 1; day <= 3; day++)
                    {
                        purse.Earn(10);
                        Console.WriteLine($"Day {day}: {purse.Gold} gold");
                    }

                    class Purse
                    {
                        public int Gold = 0;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Three Wolf objects are made from one class. How many copies of TakeDamage's code are there?",
                null,
                ["One, shared by every wolf", "Three, one in each wolf", "None until TakeDamage is called", "One for each time it's called"],
                0,
                "A class's methods are stored once. Each call is handed the wolf it's working for."),
            new QuizQuestion(
                "Three Wolf objects are made from one class with a Health field. How many Health fields are there?",
                null,
                ["Three, one in each wolf", "One, shared by every wolf", "None until Health is set", "Two"],
                0,
                "Every instance has its own copy of each field. That's how each wolf keeps its own health."),
            new QuizQuestion(
                "So far, how do you make two heroes start with different names?",
                null,
                ["Make each with new, then set its Name field", "Write two Hero classes", "Pass the name to new Hero()", "Change the starting value in the class between the two news"],
                0,
                "Every instance starts with the class's starting values; you then set the fields that make it different. Unit 2.4's constructors will let new take the name."),
            new QuizQuestion(
                "Why are objects better than parallel arrays for a party of heroes?",
                null,
                ["Each hero's values live together in one object, so they can't get out of step", "Objects use less memory than arrays", "Arrays can't hold names", "Parallel arrays can only hold three heroes"],
                0,
                "Parallel arrays are only held together by their index, and one slip breaks them. An object keeps all of one hero's values together."),
            new QuizQuestion(
                "Why does this print 1 gold on every day?",
                "for (int day = 1; day <= 3; day++)\n{\n    var purse = new Purse();\n    purse.Earn(1);\n    Console.WriteLine(purse.Gold);\n}",
                ["new is inside the loop, so each day makes a fresh, empty purse", "Earn only works once", "Gold is reset by Console.WriteLine", "day is never used"],
                0,
                "Every trip round the loop runs new again. To keep one purse for all three days, make it before the loop."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.6.c1", "What does each object made from a class get its own copy of?", "Its fields, so each one keeps its own state."),
            new RecapCard("2.1.6.c2", "What do all the objects of a class share?", "The class's methods. One copy of each, working on whichever object it's called on."),
            new RecapCard("2.1.6.c3", "How do you make one instance different from the others, so far?", "Set its fields after new, such as bram.Health = 40;. Constructors, in unit 2.4, make this shorter."),
            new RecapCard("2.1.6.c4", "What happens when new is inside a loop?", "Every trip makes a fresh instance with the class's starting values. Make it before the loop to keep one object throughout."),
        ],
    };

    private static LessonContent InstanceOrStatic() => new()
    {
        LessonId = "2.1.7",
        Concept = """
            Every member of a class belongs either to each object or to the class as a whole. An **instance member** belongs to each object: the fields and methods you've written in this unit, used through an instance, as in `ayla.Heal(10)`. A **static member** is marked static. It belongs to the class itself, shared by every object, and you use it through the class's name, as in `Math.Max(3, 9)`.

            You've used both kinds since Part 1:

            - `Console.WriteLine(...)`, `Math.Max(...)`, `int.Parse(...)` and `string.Join(...)` are static: you call them through a type's name.
            - `name.ToUpper()`, `log.Append(...)`, `line.Split(...)` and `party.Length` are instance members: you use them through a value.

            Think of a guild. The guild's rule book belongs to the guild: there's one, and every member reads the same rules. Each member's purse belongs to that member alone. The rules are static; the purses are instance members.

            **One class, both kinds:**

            ```
            var ayla = new Hero();
            ayla.Vigour = 4;
            ayla.Health = Hero.MaxHealthFor(3, ayla.Vigour);
            Console.WriteLine($"Ayla starts with {ayla.Health} health.");

            class Hero
            {
                public int Vigour = 1;
                public int Health = 50;

                public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
            }
            ```

            ```text
            Ayla starts with 132 health.
            ```

            **Piece by piece:**

            - Vigour and Health have no static, so they're instance members: every hero has her own.
            - `MaxHealthFor` is static. It works its answer out from its parameters alone, so it doesn't need any particular hero. It's the game's rule for health, and it belongs to the class.
            - `Hero.MaxHealthFor(3, ayla.Vigour)` calls it through the class's name, just as you call `Math.Max`.

            **How to choose.** Ask: does the job need one particular object's state?

            - Yes: make it an instance method. TakeDamage changes one hero's health, and Describe reads one hero's fields.
            - No, everything it needs comes in through its parameters: make it static. A formula, a conversion or a check that works for any values is a rule of the class.

            **Static methods have no object.** A static method runs for the class, not for an instance, so there's no Health for it to use. Inside a static method, an instance field's name on its own is an error: which hero's health would it be?

            **Instance methods can use both.** Inside an instance method, the object's own fields and the class's static methods can both be used by name alone, as in `Health = MaxHealthFor(Level, Vigour);`.

            A field can be static too: then there's one for the whole class, shared by every object, instead of one in each. Unit 2.6 is about those. And the static classes of lesson 1.13.1 are classes whose members must all be static, and which can't make objects at all.

            **The rules:**

            1. Members without static are instance members. Use them through an instance: `ayla.Health`.
            2. Members with static are static members. Use them through the class's name: `Hero.MaxHealthFor(3, 4)`.
            3. Inside the class, use either kind by name alone, except that a static method can't use instance members.

            **Common mistakes:**

            - An instance member through the class's name: `Hero.Health` is **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Health'. It needs an object, as in `ayla.Health`.
            - A static member through an instance: `ayla.MaxHealthFor(3, 4)` is **CS0176**, Member 'Hero.MaxHealthFor(int, int)' cannot be accessed with an instance reference; qualify it with a type name instead. Use the class's name: `Hero.MaxHealthFor(3, 4)`.
            - An instance field inside a static method: `public static bool IsWeak() => Health < 10;` is **CS0120** too. Either make it an instance method, or hand it the value as a parameter.
            """,
        UnderTheHood = """
            Lesson 2.1.5 said that an instance method is quietly handed the object it was called on. A static method isn't handed anything but its arguments. That's the whole difference, and it explains both errors. `Hero.Health`, or an instance field inside a static method, has no object to look in: CS0120. `ayla.MaxHealthFor(3, 4)` offers an object the method has no use for, and C# refuses rather than let you think it matters: CS0176.

            Your top-level statements run inside a static method too: the Main that the compiler writes for you (lesson 1.18.3) is static. That's why the statements at the top of the file always need an instance, such as ayla, before they can use an instance member.

            .NET's own types are full of both kinds, side by side. string has the static Join and the instance Split; int has the static Parse and the instance ToString. Each was made static or instance by asking the same question you now ask: does it need one particular value to work on?
            """,
        Examples =
        [
            new WorkedExample(
                "A rule of the class",
                """
                var ayla = new Hero();
                ayla.Vigour = 4;
                ayla.Health = Hero.MaxHealthFor(3, ayla.Vigour);
                Console.WriteLine($"Ayla starts with {ayla.Health} health.");

                class Hero
                {
                    public int Vigour = 1;
                    public int Health = 50;

                    public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
                }
                """,
                """
                This prints `Ayla starts with 132 health.`

                MaxHealthFor is Emberfall's health formula: 50, plus 14 for each level, plus 10 for each point of Vigour. For level 3 and Vigour 4 that's 50 + 42 + 40. It needs no hero to work, so it's static, and it's called through the class's name. Its answer goes into ayla's Health, an instance field.

                **Try this:** print `Hero.MaxHealthFor(10, 6)` on a line of its own, without making a hero at all. It's 250.
                """),
            new WorkedExample(
                "Both kinds working together",
                """
                var cole = new Hero();
                cole.Name = "Cole";
                cole.Level = 2;
                cole.Vigour = 3;
                cole.Rest();
                Console.WriteLine(cole.Describe());

                cole.Level++;
                cole.Rest();
                Console.WriteLine(cole.Describe());

                Console.WriteLine($"A level 10 hero with Vigour 5 has {Hero.MaxHealthFor(10, 5)} health.");

                class Hero
                {
                    public string Name = "";
                    public int Level = 1;
                    public int Vigour = 1;
                    public int Health = 1;

                    public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                    public void Rest()
                    {
                        Health = MaxHealthFor(Level, Vigour);
                    }

                    public string Describe() => $"{Name}, level {Level}: {Health} health";
                }
                """,
                """
                This prints `Cole, level 2: 108 health`, then `Cole, level 3: 122 health`, then `A level 10 hero with Vigour 5 has 240 health.`

                Rest is an instance method, because it changes one hero. Inside it, `MaxHealthFor(Level, Vigour)` calls the static rule by its name alone, and hands it this hero's own Level and Vigour. When Cole goes up a level and rests again, the rule gives him more health.

                The last line uses the rule with no hero at all, through the class's name.

                **Try this:** give Cole 6 Vigour instead of 3. Both of his lines go up by 30.
                """),
            new WorkedExample(
                "Static and instance in .NET",
                """
                string party = "Ayla,Bram,Cole";
                string[] names = party.Split(',');
                Console.WriteLine(string.Join(" and ", names));

                int level = int.Parse("12");
                Console.WriteLine(level.ToString().PadLeft(5, '.'));
                Console.WriteLine(Math.Max(names.Length, level));
                """,
                """
                This prints `Ayla and Bram and Cole`, then `...12`, then `12`.

                Read each call and ask which kind it is. `party.Split(',')` is an instance method, run for the string in party. `string.Join` is static, called through the type's name. `int.Parse` is static. `level.ToString()` and `.PadLeft` are instance methods, run for the number in level and then for the string it hands back. `Math.Max` is static, and `names.Length` is an instance member of the array.

                **Try this:** add `Console.WriteLine(party.ToUpper());`. ToUpper is an instance method: it needs a particular string to work on.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Dice.Double(6));

                class Dice
                {
                    public static int Double(int roll) => roll * 2;
                }
                """,
                "Dice isn't a static class, but Double is a static method. What happens?",
                ["It prints 12", "Error CS0120: Dice needs an instance first", "Error CS0712: Dice can't be used without new", "It prints 6"],
                0,
                "A static member is used through the class's name, whether or not the class itself is static. No Dice object is needed."),
            new PredictQuestion(
                """
                var wolf = new Wolf();
                Console.WriteLine(Wolf.Health);

                class Wolf
                {
                    public int Health = 40;
                }
                """,
                "What happens when you run this?",
                ["Error CS0120: Health belongs to each wolf, so it needs an instance", "It prints 40", "It prints 0", "Error CS0176"],
                0,
                "Health is an instance field, so it's reached through an instance: wolf.Health. Wolf.Health names the class, which has no Health of its own."),
            new PredictQuestion(
                """
                var bram = new Hero();
                Console.WriteLine(bram.MaxHealthFor(1, 2));

                class Hero
                {
                    public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
                }
                """,
                "What happens when you run this?",
                ["Error CS0176: call it through the class's name, Hero.MaxHealthFor", "It prints 84", "Error CS0120", "It prints 0"],
                0,
                "MaxHealthFor is static, so it belongs to the class, and C# refuses to call it through an instance. Hero.MaxHealthFor(1, 2) would print 84."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A rule with no hero",
                Prompt = """
                    Write a class `Hero` with a static method `MaxHealthFor(int level, int vigour)` that hands back 50 + level × 14 + vigour × 10. Without making any hero, print the max health for levels 1, 5 and 10, all with Vigour 2:

                    ```text
                    Level 1: 84
                    Level 5: 140
                    Level 10: 210
                    ```
                    """,
                ExpectedOutput = "Level 1: 84\nLevel 5: 140\nLevel 10: 210",
                MustContain = ["public static int MaxHealthFor(", "Hero.MaxHealthFor("],
                MustNotContain = ["new Hero", "84", "140", "210"],
                Hint = "Call it through the class's name: Hero.MaxHealthFor(level, 2). An array of the three levels and a foreach make the three lines.",
                Solution = """
                    int[] levels = [1, 5, 10];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Hero.MaxHealthFor(level, 2)}");
                    }

                    class Hero
                    {
                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Through the class's name",
                Prompt = """
                    This program won't run. Sharpen reports **CS0176**, Member 'Companion.HireCost(int)' cannot be accessed with an instance reference; qualify it with a type name instead. Fix it so it prints:

                    ```text
                    Hiring Wren for 3 days costs 12 gold.
                    ```
                    """,
                StarterCode = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    int cost = wren.HireCost(3);
                    Console.WriteLine($"Hiring {wren.Name} for 3 days costs {cost} gold.");

                    class Companion
                    {
                        public string Name = "";

                        public static int HireCost(int days) => days * 4;
                    }
                    """,
                ExpectedOutput = "Hiring Wren for 3 days costs 12 gold.",
                MustContain = ["Companion.HireCost(3)"],
                Hint = "HireCost is static: it belongs to the class. Call it through the class's name, not through wren.",
                Solution = """
                    var wren = new Companion();
                    wren.Name = "Wren";
                    int cost = Companion.HireCost(3);
                    Console.WriteLine($"Hiring {wren.Name} for 3 days costs {cost} gold.");

                    class Companion
                    {
                        public string Name = "";

                        public static int HireCost(int days) => days * 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "It needs a hero",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120** inside IsBadlyHurt, An object reference is required for the non-static field, method, or property 'Hero.Health'. IsBadlyHurt needs one particular hero's Health, so it should be an instance method. Fix it so it prints:

                    ```text
                    Bram is badly hurt: True
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero();
                    bram.Health -= 32;
                    Console.WriteLine($"Bram is badly hurt: {bram.IsBadlyHurt()}");

                    class Hero
                    {
                        public int Health = 40;

                        public static bool IsBadlyHurt() => Health < 10;
                    }
                    """,
                ExpectedOutput = "Bram is badly hurt: True",
                MustNotContain = ["static"],
                Hint = "One word turns the method from the class's into each hero's. The call already goes through bram.",
                Solution = """
                    var bram = new Hero();
                    bram.Health -= 32;
                    Console.WriteLine($"Bram is badly hurt: {bram.IsBadlyHurt()}");

                    class Hero
                    {
                        public int Health = 40;

                        public bool IsBadlyHurt() => Health < 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: both kinds",
                Prompt = """
                    Without looking back, write a class `Potion` with an instance field `Heal` (20), an instance method `Describe()`, and a static method `PriceFor(int heal)` that hands back heal / 2 + 3. Make a potion, and print its description and the price the rule gives for its Heal:

                    ```text
                    A potion that heals 20.
                    Price: 13 gold
                    ```
                    """,
                ExpectedOutput = "A potion that heals 20.\nPrice: 13 gold",
                MustContain = ["public static int PriceFor(", "Potion.PriceFor("],
                MustNotContain = ["13 gold", "heals 20"],
                Hint = "Describe is called through the potion; PriceFor through the class's name, with the potion's Heal as its argument: Potion.PriceFor(potion.Heal).",
                Solution = """
                    var potion = new Potion();
                    Console.WriteLine(potion.Describe());
                    Console.WriteLine($"Price: {Potion.PriceFor(potion.Heal)} gold");

                    class Potion
                    {
                        public int Heal = 20;

                        public string Describe() => $"A potion that heals {Heal}.";

                        public static int PriceFor(int heal) => heal / 2 + 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rest at the inn",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`""`), `Level` (1), `Vigour` (1) and `Health` (1), the static method `MaxHealthFor(int level, int vigour)` from before, and an instance method `Rest()` that sets Health to the max for the hero's own level and Vigour.

                    Make Bram at level 4 with Vigour 5, let him rest, and print. Then he goes up a level and rests again:

                    ```text
                    Bram rests: 156 health
                    Bram reaches level 5 and rests: 170 health
                    ```
                    """,
                ExpectedOutput = "Bram rests: 156 health\nBram reaches level 5 and rests: 170 health",
                MustContain = ["public void Rest()", "public static int MaxHealthFor("],
                MustNotContain = ["156", "170"],
                Hint = "Inside Rest, call the static rule by its name alone, and hand it this hero's fields: Health = MaxHealthFor(Level, Vigour);.",
                Solution = """
                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Level = 4;
                    bram.Vigour = 5;

                    bram.Rest();
                    Console.WriteLine($"{bram.Name} rests: {bram.Health} health");

                    bram.Level++;
                    bram.Rest();
                    Console.WriteLine($"{bram.Name} reaches level {bram.Level} and rests: {bram.Health} health");

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health = 1;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public void Rest()
                        {
                            Health = MaxHealthFor(Level, Vigour);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A code and a chest",
                Prompt = """
                    Write a class `Chest` with a field `Gold` (40) and two methods:

                    - a static method `IsValidCode(string code)`, which answers true when the code is 4 characters long and every character is a digit (char.IsDigit, from lesson 1.9.8). It only needs its parameter, so it's static.
                    - an instance method `TakeGold()`, which hands back the chest's gold and leaves the chest empty.

                    Check the codes `12a4` and `1234` without making a chest, then make one and take its gold twice:

                    ```text
                    12a4 valid: False
                    1234 valid: True
                    You take 40 gold.
                    You take 0 gold.
                    ```
                    """,
                ExpectedOutput = "12a4 valid: False\n1234 valid: True\nYou take 40 gold.\nYou take 0 gold.",
                MustContain = ["public static bool IsValidCode(", "public int TakeGold()"],
                MustNotContain = ["40 gold", "valid: True"],
                Hint = "IsValidCode can return false straight away if the length isn't 4, then check each character with a foreach. TakeGold keeps Gold in a local variable, sets Gold to 0, and returns the local.",
                Solution = """
                    string badCode = "12a4";
                    string goodCode = "1234";
                    Console.WriteLine($"{badCode} valid: {Chest.IsValidCode(badCode)}");
                    Console.WriteLine($"{goodCode} valid: {Chest.IsValidCode(goodCode)}");

                    var chest = new Chest();
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");
                    Console.WriteLine($"You take {chest.TakeGold()} gold.");

                    class Chest
                    {
                        public int Gold = 40;

                        public static bool IsValidCode(string code)
                        {
                            if (code.Length != 4)
                            {
                                return false;
                            }

                            foreach (char character in code)
                            {
                                if (!char.IsDigit(character))
                                {
                                    return false;
                                }
                            }

                            return true;
                        }

                        public int TakeGold()
                        {
                            int taken = Gold;
                            Gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No hero needed",
                Prompt = """
                    XpToReach works its answer out from its parameter alone, so making a hero just to call it is a waste. Make it a static method, and call it through the class's name without making any hero. It should still print:

                    ```text
                    Level 6 needs 500 XP.
                    ```
                    """,
                StarterCode = """
                    var anyHero = new Hero();
                    Console.WriteLine($"Level 6 needs {anyHero.XpToReach(6)} XP.");

                    class Hero
                    {
                        public int XpToReach(int level) => (level - 1) * 100;
                    }
                    """,
                ExpectedOutput = "Level 6 needs 500 XP.",
                MustContain = ["public static int XpToReach(", "Hero.XpToReach(6)"],
                MustNotContain = ["new Hero"],
                Hint = "Add static in front of the method's return type, delete the line that makes anyHero, and call Hero.XpToReach(6).",
                Solution = """
                    Console.WriteLine($"Level 6 needs {Hero.XpToReach(6)} XP.");

                    class Hero
                    {
                        public static int XpToReach(int level) => (level - 1) * 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The recruiting board",
                Prompt = """
                    The guild's board signs up recruits. Write a class `Recruit` with fields `Name` (`""`), `Level` (1) and `Health` (1), and:

                    - a static method `IsValidName(string name)`: true when the name has 2 to 12 characters and starts with a capital letter (char.IsUpper);
                    - a static method `MaxHealthFor(int level)`: 50 + level × 14;
                    - an instance method `Describe()`, handing back a line like the last one below.

                    Ask `Name?` until the player types a valid name, printing `That name won't fit on the board.` after each one that isn't. Then ask `Level?`, make the recruit, give it the health the rule says, and print it.

                    If the player types `x`, `Wren` and `4`:

                    ```text
                    Name?
                    That name won't fit on the board.
                    Name?
                    Level?
                    Wren, level 4, 106 health
                    ```
                    """,
                Input = ["x", "Wren", "4"],
                ExpectedOutput = "Name?\nThat name won't fit on the board.\nName?\nLevel?\nWren, level 4, 106 health",
                MustContain = ["public static bool IsValidName(", "public static int MaxHealthFor("],
                MustNotContain = ["106"],
                Hint = "Check the length first, so name[0] is only read when there's a character to read: name.Length >= 2 && name.Length <= 12 && char.IsUpper(name[0]). A while loop asks again until IsValidName says yes.",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";
                    while (!Recruit.IsValidName(name))
                    {
                        Console.WriteLine("That name won't fit on the board.");
                        Console.WriteLine("Name?");
                        name = Console.ReadLine() ?? "";
                    }

                    Console.WriteLine("Level?");
                    int level = int.Parse(Console.ReadLine() ?? "1");

                    var recruit = new Recruit();
                    recruit.Name = name;
                    recruit.Level = level;
                    recruit.Health = Recruit.MaxHealthFor(level);
                    Console.WriteLine(recruit.Describe());

                    class Recruit
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Health = 1;

                        public static bool IsValidName(string name) => name.Length >= 2 && name.Length <= 12 && char.IsUpper(name[0]);

                        public static int MaxHealthFor(int level) => 50 + level * 14;

                        public string Describe() => $"{Name}, level {Level}, {Health} health";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.7.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Health'. Fix it so it prints:

                    ```text
                    Ayla has 24 health.
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero();
                    ayla.Health -= 6;
                    Console.WriteLine($"Ayla has {Hero.Health} health.");

                    class Hero
                    {
                        public int Health = 30;
                    }
                    """,
                ExpectedOutput = "Ayla has 24 health.",
                Hint = "Health is an instance field. Whose health should the last line print?",
                Solution = """
                    var ayla = new Hero();
                    ayla.Health -= 6;
                    Console.WriteLine($"Ayla has {ayla.Health} health.");

                    class Hero
                    {
                        public int Health = 30;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.7.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120** inside Howl: it uses Name, an instance field, but Howl is static. A howl belongs to a particular wolf, so make Howl an instance method and call it on a wolf. It should print:

                    ```text
                    Grey howls at the moon.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Wolf.Howl());

                    class Wolf
                    {
                        public string Name = "Grey";

                        public static string Howl() => $"{Name} howls at the moon.";
                    }
                    """,
                ExpectedOutput = "Grey howls at the moon.",
                Hint = "Take static off Howl. Then it needs an instance to run for: make one with new, and call Howl through it.",
                Solution = """
                    var wolf = new Wolf();
                    Console.WriteLine(wolf.Howl());

                    class Wolf
                    {
                        public string Name = "Grey";

                        public string Howl() => $"{Name} howls at the moon.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an instance member?",
                null,
                ["A field or method that belongs to each object, used through an instance", "A member that can only be used once", "A member marked static", "A member that makes new instances"],
                0,
                "Members without static belong to each object. ayla.Health and ayla.Heal(10) are instance members."),
            new QuizQuestion(
                "What is a static member?",
                null,
                ["A field or method that belongs to the class itself, used through the class's name", "A member whose value never changes", "A member that only static classes can have", "A member each object has its own copy of"],
                0,
                "Static members belong to the class, shared by every object, like Math.Max or Hero.MaxHealthFor. Any class can have them."),
            new QuizQuestion(
                "Which of these is a call to a static method?",
                null,
                ["int.Parse(\"7\")", "name.ToUpper()", "log.Append(\"Hit\")", "line.Split(',')"],
                0,
                "int.Parse is called through the type's name. The others are called through a value, so they're instance methods."),
            new QuizQuestion(
                "When should a method be static?",
                null,
                ["When it needs nothing but its parameters, so no particular object", "When it changes a field", "When it's called often", "When the class has more than one field"],
                0,
                "If a method needs one object's state, it's an instance method. If everything comes in through its parameters, it's a rule of the class: static."),
            new QuizQuestion(
                "What's wrong with this method inside Hero, where Health is an instance field?",
                "public static bool IsWeak() => Health < 10;",
                ["A static method has no object, so it can't use Health: CS0120", "Nothing", "It needs a return statement", "bool methods can't be static"],
                0,
                "A static method runs for the class, not for a hero, so there's no Health for it to read. Make it an instance method, or pass the health in."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.7.c1", "What is an instance member?", "A field or method that belongs to each object. Use it through an instance: ayla.Heal(10)."),
            new RecapCard("2.1.7.c2", "What is a static member?", "A field or method marked static, which belongs to the class itself. Use it through the class's name: Hero.MaxHealthFor(3, 4)."),
            new RecapCard("2.1.7.c3", "How do you choose between instance and static for a method?", "Does it need one particular object's state? Instance. Does it only need its parameters? Static."),
            new RecapCard("2.1.7.c4", "What do CS0120 and CS0176 mean?", "CS0120: an instance member was used without an object. CS0176: a static member was used through an instance instead of the class's name."),
        ],
    };

    private static LessonContent TheObjectItself() => new()
    {
        LessonId = "2.1.8",
        Concept = """
            Inside an instance method, the keyword **this** means the object the method is running for. When `ayla.Heal(10)` runs, this is ayla; when `bram.Heal(10)` runs, this is bram. Lesson 2.1.5 said that C# quietly hands every instance method the object it was called on. this is that object, and you can use it by name.

            Think of the word "my". When Ayla says "my bow", it means Ayla's bow; when Bram says "my bow", it means Bram's. The word is the same, but what it points at depends on who's speaking. this is an object's way of saying "my".

            **You've been using it all along.** Inside an instance method, a field's name on its own is short for this, a dot and the name:

            ```
            public void Heal(int amount)
            {
                this.Health += amount;
            }
            ```

            That means exactly the same as `Health += amount;`. When you write a field's name alone, C# looks it up in this for you.

            **A program that writes it out:**

            ```
            var ayla = new Hero();
            ayla.Name = "Ayla";
            ayla.Heal(5);
            Console.WriteLine(ayla.Describe());

            class Hero
            {
                public string Name = "";
                public int Health = 20;

                public void Heal(int amount)
                {
                    this.Health += amount;
                }

                public string Describe() => $"{this.Name}: {this.Health} health";
            }
            ```

            ```text
            Ayla: 25 health
            ```

            While `ayla.Heal(5)` runs, this is ayla, so `this.Health` is ayla's Health. While `ayla.Describe()` runs, this is ayla again.

            **When to write it.** Most of the time, you don't need to. These are the times you do:

            1. When another object of the same class is involved. A method that compares two heroes reads more clearly when it says whose field is whose: `public bool IsTougherThan(Hero other) => this.Health > other.Health;`.
            2. When the method needs the whole object, not just one field. this is a value like any other, so it can be an argument, as in `Herald.Announce(this);`, or a return value.
            3. When a parameter has the same name as a field. Inside the method, the plain name means the parameter, and this is the only way to reach the field. C#'s naming keeps the two apart, with PascalCase for public fields and camelCase for parameters, so you'll mostly meet this in code that names its fields differently.

            **Static methods have no this.** A static method runs for the class, with no object, so there's nothing for this to be.

            **The rules:**

            1. Inside an instance method, this is the object the method was called on.
            2. A field's name on its own means that field of this: `Health` is `this.Health`.
            3. Write this when it makes the code clearer, or when you need the object itself.
            4. Never use it in a static method.

            **Common mistakes:**

            - this in a static method: **CS0026**, Keyword 'this' is not valid in a static property, static method, or static field initializer.
            - A parameter with the same name as a field: in `public void SetGold(int Gold) { Gold = Gold; }`, both Golds mean the parameter, so the field never changes. The compiler warns with **CS1717**, Assignment made to same variable; did you mean to assign something else? Name the parameter in camelCase, `gold`, and write `Gold = gold;`, or reach the field with `this.Gold = Gold;`.
            """,
        UnderTheHood = """
            this is the hidden extra from lesson 2.1.5. When you write `ayla.Heal(10)`, the compiled program calls Heal with two things: the reference in ayla, and 10. Inside the method, that reference is this, and every field you use by name alone is read through it.

            That's why a static method can't use this. It's called with its arguments and nothing else, so there's no hidden extra for this to name.

            Inside a class, this always means the object the method was called on, from the first line of the method to the last; you can't make it mean a different object. It can be handed out, though, as an argument or a return value, which is how an object can introduce itself to other code.

            You'll meet the word again in unit 2.4, where `this(...)` lets one constructor use another, and in unit 2.16, where it marks extension methods. Same word, different jobs.
            """,
        Examples =
        [
            new WorkedExample(
                "this, written out",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                var bram = new Hero();
                bram.Name = "Bram";

                ayla.Heal(5);
                bram.Heal(12);
                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());

                class Hero
                {
                    public string Name = "";
                    public int Health = 20;

                    public void Heal(int amount)
                    {
                        this.Health += amount;
                    }

                    public string Describe() => $"{this.Name}: {this.Health} health";
                }
                """,
                """
                This prints `Ayla: 25 health` and `Bram: 32 health`.

                The same Heal runs twice. The first time it's called on ayla, so this is ayla, and `this.Health` is her Health. The second time this is bram. Describe works the same way: each call builds its line from this's own fields.

                **Try this:** delete every `this.` from the class. Nothing changes in the output, because a field's name on its own already means this's field.
                """),
            new WorkedExample(
                "This hero and the other",
                """
                var ayla = new Hero();
                ayla.Name = "Ayla";
                ayla.Health = 26;

                var bram = new Hero();
                bram.Name = "Bram";
                bram.Health = 34;

                Console.WriteLine(ayla.Compare(bram));
                Console.WriteLine(bram.Compare(ayla));

                class Hero
                {
                    public string Name = "";
                    public int Health = 30;

                    public string Compare(Hero other)
                    {
                        if (this.Health > other.Health)
                        {
                            return $"{this.Name} is tougher than {other.Name}.";
                        }

                        return $"{other.Name} is at least as tough as {this.Name}.";
                    }
                }
                """,
                """
                This prints `Bram is at least as tough as Ayla.`, then `Bram is tougher than Ayla.`

                Compare involves two heroes: the one it was called on, and the one handed to it. Writing this for the first and other for the second makes every line say whose field it means. In `ayla.Compare(bram)`, this is ayla and other is bram; in `bram.Compare(ayla)`, they swap.

                A parameter's type can be a class, as Hero is here, just like int or string.

                **Try this:** give Ayla 40 health. Now the first line says Ayla is tougher.
                """),
            new WorkedExample(
                "Handing over the whole object",
                """
                var cole = new Hero();
                cole.Name = "Cole";
                cole.Level = 4;
                cole.Introduce();

                class Hero
                {
                    public string Name = "";
                    public int Level = 1;

                    public void Introduce()
                    {
                        Console.WriteLine($"{Name} steps forward.");
                        Herald.Announce(this);
                    }
                }

                static class Herald
                {
                    public static void Announce(Hero hero)
                    {
                        Console.WriteLine($"Hear ye! {hero.Name}, level {hero.Level}, has joined the guild!");
                    }
                }
                """,
                """
                This prints `Cole steps forward.` and then `Hear ye! Cole, level 4, has joined the guild!`

                Announce is a static method in a static class, and it takes a whole Hero as its parameter. Inside Introduce, the hero needs to hand over itself, not one of its fields. this is exactly that: the object Introduce was called on. So `Herald.Announce(this)` passes cole along, and Announce reads his Name and Level.

                **Try this:** make a second hero and call Introduce on her too. Each time, this is whichever hero is introducing herself.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Tally();
                var b = new Tally();
                a.Add(3);
                b.Add(5);
                a.Add(1);
                Console.WriteLine($"{a.Total} {b.Total}");

                class Tally
                {
                    public int Total = 0;

                    public void Add(int amount)
                    {
                        this.Total += amount;
                    }
                }
                """,
                "What does this print?",
                ["4 5", "9 9", "4 9", "9 5"],
                0,
                "this is whichever tally Add was called on. a gets 3 and then 1; b gets 5."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.SetGold(50);
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    public int Gold = 10;

                    public void SetGold(int Gold)
                    {
                        Gold = Gold;
                    }
                }
                """,
                "What does this print?",
                ["10, with warning CS1717", "50", "0", "Nothing: error, because Gold is declared twice"],
                0,
                "Inside SetGold, the name Gold means the parameter, so Gold = Gold; copies the parameter into itself. The field keeps its 10. this.Gold = Gold; would set the field."),
            new PredictQuestion(
                """
                Console.WriteLine(Hero.Describe());

                class Hero
                {
                    public string Name = "Ayla";

                    public static string Describe() => $"Hero: {this.Name}";
                }
                """,
                "What happens when you run this?",
                ["Error CS0026: a static method has no this", "It prints Hero: Ayla", "It prints Hero: ", "Error CS0176"],
                0,
                "Describe is static, so it runs for the class, not for an object, and there's no this inside it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Write this out",
                Prompt = """
                    Write a class `Lantern` with a field `Oil` (10) and a method `Burn(int hours)` that takes the hours from `this.Oil`, writing this out. Burn a lantern for 3 hours, and print:

                    ```text
                    Oil left: 7
                    ```
                    """,
                ExpectedOutput = "Oil left: 7",
                MustContain = ["this.Oil"],
                MustNotContain = ["Oil left: 7"],
                Hint = "Inside Burn: this.Oil -= hours;. Outside, call it through the lantern: lantern.Burn(3);.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn(3);
                    Console.WriteLine($"Oil left: {lantern.Oil}");

                    class Lantern
                    {
                        public int Oil = 10;

                        public void Burn(int hours)
                        {
                            this.Oil -= hours;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The name that wouldn't change",
                Prompt = """
                    Rename doesn't rename. The compiler warns with **CS1717**, Assignment made to same variable; did you mean to assign something else? Fix it by giving the parameter a camelCase name, so it prints:

                    ```text
                    The hero is now called Wren.
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero();
                    hero.Rename("Wren");
                    Console.WriteLine($"The hero is now called {hero.Name}.");

                    class Hero
                    {
                        public string Name = "Nameless";

                        public void Rename(string Name)
                        {
                            Name = Name;
                        }
                    }
                    """,
                ExpectedOutput = "The hero is now called Wren.",
                MustContain = ["string name"],
                Hint = "Inside Rename, Name means the parameter, not the field. Call the parameter name instead, and write Name = name;.",
                Solution = """
                    var hero = new Hero();
                    hero.Rename("Wren");
                    Console.WriteLine($"The hero is now called {hero.Name}.");

                    class Hero
                    {
                        public string Name = "Nameless";

                        public void Rename(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Which wolf is stronger?",
                Prompt = """
                    Write a class `Wolf` with fields `Name` (`""`) and `Health` (0), and a method `IsStrongerThan(Wolf other)` that answers whether this wolf has more health than the other, using `this.Health` and `other.Health`. Make Grey with 40 health and Scar with 55, and print:

                    ```text
                    Grey is stronger than Scar: False
                    Scar is stronger than Grey: True
                    ```
                    """,
                ExpectedOutput = "Grey is stronger than Scar: False\nScar is stronger than Grey: True",
                MustContain = ["this.Health", "other.Health"],
                MustNotContain = [": True", ": False"],
                Hint = "The method can be one line: public bool IsStrongerThan(Wolf other) => this.Health > other.Health;. Call it as grey.IsStrongerThan(scar).",
                Solution = """
                    var grey = new Wolf();
                    grey.Name = "Grey";
                    grey.Health = 40;

                    var scar = new Wolf();
                    scar.Name = "Scar";
                    scar.Health = 55;

                    Console.WriteLine($"{grey.Name} is stronger than {scar.Name}: {grey.IsStrongerThan(scar)}");
                    Console.WriteLine($"{scar.Name} is stronger than {grey.Name}: {scar.IsStrongerThan(grey)}");

                    class Wolf
                    {
                        public string Name = "";
                        public int Health = 0;

                        public bool IsStrongerThan(Wolf other) => this.Health > other.Health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: introduce yourself",
                Prompt = """
                    Without looking back, write a class `Hero` with fields `Name` (`""`) and `Level` (1), and a static class `Herald` with a method `Announce(Hero hero)` that prints the line below about the hero. Give Hero a method `Introduce()` that prints that the hero steps forward, and then hands the whole hero to Herald.Announce with this. Make Ayla, level 3, and introduce her:

                    ```text
                    Ayla steps forward.
                    Hear ye! Ayla, level 3, has joined the guild!
                    ```
                    """,
                ExpectedOutput = "Ayla steps forward.\nHear ye! Ayla, level 3, has joined the guild!",
                MustContain = ["Herald.Announce(this)", "static class Herald"],
                MustNotContain = ["level 3", "Ayla steps"],
                Hint = "Announce takes a parameter of type Hero and reads its Name and Level. Inside Introduce, this is the hero being introduced.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Level = 3;
                    ayla.Introduce();

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;

                        public void Introduce()
                        {
                            Console.WriteLine($"{Name} steps forward.");
                            Herald.Announce(this);
                        }
                    }

                    static class Herald
                    {
                        public static void Announce(Hero hero)
                        {
                            Console.WriteLine($"Hear ye! {hero.Name}, level {hero.Level}, has joined the guild!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e5",
                Tier = ExerciseTier.Core,
                Title = "Out of hiding",
                Prompt = """
                    Inside this class, every field is used by its name alone. Write `this.` in front of each of them: Health in Heal, and Name and Health in Describe. The output stays the same:

                    ```text
                    Wren: 26 health
                    ```
                    """,
                StarterCode = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Heal(6);
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Health = 20;

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }

                        public string Describe() => $"{Name}: {Health} health";
                    }
                    """,
                ExpectedOutput = "Wren: 26 health",
                MustContain = ["this.Health += amount", "this.Name", "this.Health}"],
                Hint = "Three places: this.Health += amount; in Heal, and {this.Name} and {this.Health} in Describe.",
                Solution = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.Heal(6);
                    Console.WriteLine(wren.Describe());

                    class Hero
                    {
                        public string Name = "";
                        public int Health = 20;

                        public void Heal(int amount)
                        {
                            this.Health += amount;
                        }

                        public string Describe() => $"{this.Name}: {this.Health} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who leads?",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`""`) and `Might` (10), and a method `Stronger(Hero other)` that hands back whichever of the two heroes has more Might: this one, or the other. If they're equal, it hands back this one. Make Ayla (14 Might), Bram (18) and Cole (14), and print:

                    ```text
                    Ayla or Bram: Bram leads.
                    Ayla or Cole: Ayla leads.
                    Cole or Ayla: Cole leads.
                    ```
                    """,
                ExpectedOutput = "Ayla or Bram: Bram leads.\nAyla or Cole: Ayla leads.\nCole or Ayla: Cole leads.",
                MustContain = ["this"],
                MustNotContain = ["Bram leads", "Ayla leads", "Cole leads"],
                Hint = "Stronger's return type is Hero. The conditional operator picks one: this.Might >= other.Might ? this : other. Print the Name of the hero it hands back.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Might = 14;

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Might = 18;

                    var cole = new Hero();
                    cole.Name = "Cole";
                    cole.Might = 14;

                    Console.WriteLine($"Ayla or Bram: {ayla.Stronger(bram).Name} leads.");
                    Console.WriteLine($"Ayla or Cole: {ayla.Stronger(cole).Name} leads.");
                    Console.WriteLine($"Cole or Ayla: {cole.Stronger(ayla).Name} leads.");

                    class Hero
                    {
                        public string Name = "";
                        public int Might = 10;

                        public Hero Stronger(Hero other) => this.Might >= other.Might ? this : other;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The chronicle",
                Prompt = """
                    Write a class `Hero` with fields `Name` (`""`) and `Kills` (0), and a static class `Chronicle` with a method `Record(Hero hero, string deed)` that prints the hero's name and kills in square brackets, then the deed. Give Hero a method `Slay(string foe)` that adds 1 to Kills and then records the deed, handing itself to the chronicle with this. Ayla slays a wolf and then a boar:

                    ```text
                    [Ayla, kills: 1] slays the wolf
                    [Ayla, kills: 2] slays the boar
                    ```
                    """,
                ExpectedOutput = "[Ayla, kills: 1] slays the wolf\n[Ayla, kills: 2] slays the boar",
                MustContain = ["Chronicle.Record(this", "static class Chronicle"],
                MustNotContain = ["kills: 1", "kills: 2"],
                Hint = "Inside Slay: Kills++; and then Chronicle.Record(this, $\"slays the {foe}\");. Record reads hero.Name and hero.Kills.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Slay("wolf");
                    ayla.Slay("boar");

                    class Hero
                    {
                        public string Name = "";
                        public int Kills = 0;

                        public void Slay(string foe)
                        {
                            Kills++;
                            Chronicle.Record(this, $"slays the {foe}");
                        }
                    }

                    static class Chronicle
                    {
                        public static void Record(Hero hero, string deed)
                        {
                            Console.WriteLine($"[{hero.Name}, kills: {hero.Kills}] {deed}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The sparring match",
                Prompt = """
                    Ayla and Bram spar in the yard. Write a class `Fighter` with fields `Name` (`""`), `Health` (30), `Might` (5) and `Armour` (0), and three methods:

                    - `DamageAgainst(Fighter target)`: this fighter's Might minus the target's Armour, but at least 1. Use `this.Might` and `target.Armour`.
                    - `TakeHit(int damage)`: takes the damage, never below 0.
                    - `IsDown()`: true when Health is 0.

                    Ayla has 30 health, 9 Might and 2 Armour. Bram has 36 health, 8 Might and 4 Armour. Each round Ayla strikes first, and Bram strikes back only if he's still standing. Print each round on one line until one of them is down, then say who won:

                    ```text
                    Round 1: Ayla hits Bram for 5 (31 left). Bram hits Ayla for 6 (24 left).
                    Round 2: Ayla hits Bram for 5 (26 left). Bram hits Ayla for 6 (18 left).
                    Round 3: Ayla hits Bram for 5 (21 left). Bram hits Ayla for 6 (12 left).
                    Round 4: Ayla hits Bram for 5 (16 left). Bram hits Ayla for 6 (6 left).
                    Round 5: Ayla hits Bram for 5 (11 left). Bram hits Ayla for 6 (0 left).
                    Ayla is down. Bram wins the match.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla hits Bram for 5 (31 left). Bram hits Ayla for 6 (24 left).\nRound 2: Ayla hits Bram for 5 (26 left). Bram hits Ayla for 6 (18 left).\nRound 3: Ayla hits Bram for 5 (21 left). Bram hits Ayla for 6 (12 left).\nRound 4: Ayla hits Bram for 5 (16 left). Bram hits Ayla for 6 (6 left).\nRound 5: Ayla hits Bram for 5 (11 left). Bram hits Ayla for 6 (0 left).\nAyla is down. Bram wins the match.",
                MustContain = ["this.Might", "DamageAgainst("],
                MustNotContain = ["Bram wins", "for 5", "for 6"],
                Hint = "Loop while neither fighter is down. Build each round's line in a string: Ayla's half first, then add Bram's half with += if he's still standing. After the loop, an if on ayla.IsDown() picks the winner.",
                Solution = """
                    var ayla = new Fighter();
                    ayla.Name = "Ayla";
                    ayla.Might = 9;
                    ayla.Armour = 2;

                    var bram = new Fighter();
                    bram.Name = "Bram";
                    bram.Health = 36;
                    bram.Might = 8;
                    bram.Armour = 4;

                    int round = 0;
                    while (!ayla.IsDown() && !bram.IsDown())
                    {
                        round++;
                        int aylaHit = ayla.DamageAgainst(bram);
                        bram.TakeHit(aylaHit);
                        string line = $"Round {round}: {ayla.Name} hits {bram.Name} for {aylaHit} ({bram.Health} left).";

                        if (!bram.IsDown())
                        {
                            int bramHit = bram.DamageAgainst(ayla);
                            ayla.TakeHit(bramHit);
                            line += $" {bram.Name} hits {ayla.Name} for {bramHit} ({ayla.Health} left).";
                        }

                        Console.WriteLine(line);
                    }

                    if (ayla.IsDown())
                    {
                        Console.WriteLine($"{ayla.Name} is down. {bram.Name} wins the match.");
                    }
                    else
                    {
                        Console.WriteLine($"{bram.Name} is down. {ayla.Name} wins the match.");
                    }

                    class Fighter
                    {
                        public string Name = "";
                        public int Health = 30;
                        public int Might = 5;
                        public int Armour = 0;

                        public int DamageAgainst(Fighter target) => Math.Max(this.Might - target.Armour, 1);

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                        }

                        public bool IsDown() => Health == 0;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.8.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0026**, Keyword 'this' is not valid in a static property, static method, or static field initializer. A label belongs to a particular potion, so make Label an instance method and call it on a potion. It should print:

                    ```text
                    ~ Healing draught ~
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Potion.Label());

                    class Potion
                    {
                        public string Name = "Healing draught";

                        public static string Label() => $"~ {this.Name} ~";
                    }
                    """,
                ExpectedOutput = "~ Healing draught ~",
                Hint = "Take static off Label, so it has a this. Then make a potion with new, and call Label through it.",
                Solution = """
                    var potion = new Potion();
                    Console.WriteLine(potion.Label());

                    class Potion
                    {
                        public string Name = "Healing draught";

                        public string Label() => $"~ {this.Name} ~";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.1.8.d2",
                Prompt = """
                    Bram has more health than Ayla, but both answers come out False. Fix IsTougherThan so it prints:

                    ```text
                    Bram is tougher than Ayla: True
                    Ayla is tougher than Bram: False
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 26;

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Health = 34;

                    Console.WriteLine($"{bram.Name} is tougher than {ayla.Name}: {bram.IsTougherThan(ayla)}");
                    Console.WriteLine($"{ayla.Name} is tougher than {bram.Name}: {ayla.IsTougherThan(bram)}");

                    class Hero
                    {
                        public string Name = "";
                        public int Health = 30;

                        public bool IsTougherThan(Hero other) => other.Health > other.Health;
                    }
                    """,
                ExpectedOutput = "Bram is tougher than Ayla: True\nAyla is tougher than Bram: False",
                Hint = "The method compares the other hero's health with itself. One side should be this hero's health.",
                Solution = """
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Health = 26;

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Health = 34;

                    Console.WriteLine($"{bram.Name} is tougher than {ayla.Name}: {bram.IsTougherThan(ayla)}");
                    Console.WriteLine($"{ayla.Name} is tougher than {bram.Name}: {ayla.IsTougherThan(bram)}");

                    class Hero
                    {
                        public string Name = "";
                        public int Health = 30;

                        public bool IsTougherThan(Hero other) => this.Health > other.Health;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this mean inside an instance method?",
                null,
                ["The object the method was called on", "The class the method is in", "The method itself", "The last object that was made"],
                0,
                "this is the object the method is running for: in ayla.Heal(10), this is ayla."),
            new QuizQuestion(
                "While this call runs, what is this inside Heal?",
                "bram.Heal(5);",
                ["bram", "Every hero", "The Hero class", "5"],
                0,
                "The object before the dot is the one the method runs for, so this is bram."),
            new QuizQuestion(
                "Inside a Hero method, what's the difference between Health and this.Health?",
                null,
                ["None, unless a parameter or local variable is also called Health", "this.Health is shared by every hero", "Health is the class's and this.Health is the object's", "this.Health only works in static methods"],
                0,
                "A field's name on its own is short for this and a dot. Only when a parameter or local has the same name does the plain name mean something else."),
            new QuizQuestion(
                "Why can't a static method use this?",
                null,
                ["It runs for the class, not for an object, so there's no object for this to be", "this is only allowed in constructors", "Static methods can't use fields at all", "this is a static keyword already"],
                0,
                "A static method is called with its arguments and nothing else. With no object, writing this is CS0026."),
            new QuizQuestion(
                "Which of these needs this, rather than just being clearer with it?",
                null,
                ["Handing the whole object to another method, as in Herald.Announce(this)", "Reading a field in a method with no parameters", "Calling another method of the same object", "Changing a field with +="],
                0,
                "To pass the object itself, there's no other way to name it. In the other cases, the name on its own already means this's member."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.8.c1", "What is this?", "Inside an instance method, the object the method was called on. In ayla.Heal(10), this is ayla."),
            new RecapCard("2.1.8.c2", "Inside a class, what does Health on its own mean?", "this.Health: the Health field of the object the method is running for."),
            new RecapCard("2.1.8.c3", "When do you write this?", "To make whose field clear when another object of the class is involved, to hand over the object itself, or to reach a field hidden by a parameter with the same name."),
            new RecapCard("2.1.8.c4", "Can a static method use this?", "No. It runs for the class, not an object, so this is CS0026 there."),
        ],
    };

    private static LessonContent ProjectHeroSheet() => new()
    {
        LessonId = "2.1.9",
        Concept = """
            **What you'll build:** a hero sheet for Emberfall. A Hero class remembers each hero's state in its fields, knows its own behaviour in its methods, and keeps the game's rules for health and levels as static methods. Two heroes, Ayla and Bram, are made from it. The program shows their sheets, plays out a short day on the road, and shows the sheets again. Every idea in this unit has a job to do.

            **A sample run:**

            ```text
            == Ayla, level 3 Ranger ==
            Health 132/132 | Gold 12 | XP 0/300
            == Bram, level 2 Warrior ==
            Health 138/138 | Gold 30 | XP 0/200
            Bram leads the way.

            Ayla takes 40 damage.
            Bram takes 25 damage.
            Ayla heals 25.
            Ayla buys a lantern for 8 gold.
            Ayla can't afford a horse (60 gold).
            Bram buys a whetstone for 5 gold.
            Ayla earns 350 XP.
            Ayla reaches level 4!
            Bram earns 350 XP.
            Bram reaches level 3!

            == Ayla, level 4 Ranger ==
            Health 117/146 | Gold 4 | XP 50/400
            == Bram, level 3 Warrior ==
            Health 113/152 | Gold 25 | XP 150/300
            Ayla leads the way.
            ```

            **The Hero class:**

            - Fields: Name, Role (an enum: Warrior, Ranger or Mage), Level, Vigour, Health, Gold and Xp.
            - Static rules: `MaxHealthFor(level, vigour)` is 50 + level × 14 + vigour × 10, and `XpToNext(level)` is level × 100.
            - Instance methods: MaxHealth, Rest, TakeDamage, Heal, CanAfford, Buy, GainXp, Healthier and ShowSheet.

            Each hero is set up by setting her fields after new, then calling Rest() to fill her health from the rule. Unit 2.4's constructors will do all of that in one step.

            **The plan:**

            1. Ayla's fields, and the start of her sheet, printed from the top of the file.
            2. The sheet as an instance method, ShowSheet.
            3. Health by the rule: Vigour, the static MaxHealthFor, MaxHealth() and Rest().
            4. A day on the road: TakeDamage and Heal, each keeping its rule.
            5. Gold: CanAfford and Buy.
            6. Experience: the static XpToNext, and GainXp with its level-ups.
            7. A second hero, Bram, made from the same class.
            8. The marching order: Healthier, which hands back this hero or the other.

            Each step is one exercise, and each starts from your code from the step before, so by the last one you have the whole program. Run it after every step and check the new lines against the plan.
            """,
        UnderTheHood = """
            Programmers turn a thing in a game into a class by asking the questions from lesson 2.1.1. What does a hero know right now? Her name, class, level, Vigour, health, gold and experience: those become fields. What can she do, or have done to her? Take damage, heal, buy, gain experience, rest: those become instance methods. Which rules work for any hero, from numbers alone? The health formula and the experience a level needs: those become static methods.

            **Build the smallest piece first.** A sheet that prints a few fields needs nothing else, so it comes first. Then each step adds one kind of behaviour, and the lines that show it working.

            **Check the numbers by hand.** Before running a step, work out what it should print. Level 3 and Vigour 4 give 50 + 42 + 40 = 132 health. 40 damage and a 25-point potion leave 117. 350 experience at level 3 is one level's worth (300) with 50 left over, so Ayla reaches level 4, and her max health rises to 146. If the program disagrees with your sums, one of you is wrong, and finding out which is how bugs get caught.

            **Test the awkward cases on purpose.** The sample run includes a purchase Ayla can't afford, so both paths through Buy run. A hit bigger than a hero's health, or a potion bigger than the health she's missing, would test the rules in TakeDamage and Heal: try them yourself once the program works.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller sheet: the wolf's card",
                """
                var wolf = new Wolf();
                wolf.Name = "grey wolf";
                wolf.Level = 2;
                wolf.Health = Wolf.MaxHealthFor(wolf.Level);
                wolf.ShowCard();

                wolf.TakeDamage(30);
                wolf.ShowCard();

                class Wolf
                {
                    public string Name = "";
                    public int Level = 1;
                    public int Health;

                    public static int MaxHealthFor(int level) => 30 + level * 10;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Console.WriteLine($"The {Name} takes {amount} damage.");
                    }

                    public void ShowCard()
                    {
                        Console.WriteLine($"[{Name}, level {Level}: {Health}/{MaxHealthFor(Level)} health]");
                    }
                }
                """,
                """
                This prints `[grey wolf, level 2: 50/50 health]`, then `The grey wolf takes 30 damage.`, then `[grey wolf, level 2: 20/50 health]`.

                It has the shape of the hero sheet, only smaller: fields for the wolf's state, a static rule for its health that needs only a level, and instance methods that change the wolf and show its card. The statements at the top set the wolf up after new, then fill its health from the rule.

                **Try this:** add a method `IsDefeated()` and hit the wolf for 30 again. Its health stops at 0, and IsDefeated says True.
                """),
            new WorkedExample(
                "Two lanterns, and the brighter one",
                """
                var hall = new Lantern();
                hall.Place = "hall";
                hall.Oil = 6;

                var cellar = new Lantern();
                cellar.Place = "cellar";
                cellar.Oil = 9;

                Console.WriteLine($"Brighter: the {hall.Brighter(cellar).Place} lantern");
                cellar.Burn(5);
                Console.WriteLine($"Brighter: the {hall.Brighter(cellar).Place} lantern");

                class Lantern
                {
                    public string Place = "";
                    public int Oil;

                    public void Burn(int hours)
                    {
                        Oil = Math.Max(Oil - hours, 0);
                    }

                    public Lantern Brighter(Lantern other) => other.Oil > this.Oil ? other : this;
                }
                """,
                """
                This prints `Brighter: the cellar lantern`, then `Brighter: the hall lantern`.

                Two instances of one class, and a method that compares them. Brighter hands back a whole Lantern: the other one if it has more oil, or otherwise this one, the lantern Brighter was called on. At first the cellar has 9 oil to the hall's 6. After burning for 5 hours it has 4, so the hall wins.

                **Try this:** burn the cellar for 3 hours instead. They tie at 6, and Brighter hands back this: the hall.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Health = 25;
                hero.Heal(10);
                Console.WriteLine(hero.Health);

                class Hero
                {
                    public int Health;
                    public int MaxHealth = 30;

                    public void Heal(int amount)
                    {
                        Health = Math.Min(Health + amount, MaxHealth);
                    }
                }
                """,
                "What does this print?",
                ["30", "35", "25", "10"],
                0,
                "25 + 10 is 35, but Math.Min hands back the smaller of 35 and the max, 30. The rule in Heal stops health going over the top."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.GainXp(320);
                Console.WriteLine($"Level {hero.Level}, XP {hero.Xp}");

                class Hero
                {
                    public int Level = 1;
                    public int Xp;

                    public void GainXp(int amount)
                    {
                        Xp += amount;
                        while (Xp >= Level * 100)
                        {
                            Xp -= Level * 100;
                            Level++;
                        }
                    }
                }
                """,
                "What does this print?",
                ["Level 3, XP 20", "Level 2, XP 220", "Level 4, XP 0", "Level 1, XP 320"],
                0,
                "Level 1 needs 100, leaving 220 at level 2. Level 2 needs 200, leaving 20 at level 3. Level 3 needs 300, so the loop stops."),
            new PredictQuestion(
                """
                var a = new Hero();
                a.Name = "Ayla";
                var b = new Hero();
                b.Name = "Bram";
                Console.WriteLine(a.Healthier(b).Name);
                Console.WriteLine(b.Healthier(a).Name);

                class Hero
                {
                    public string Name = "";
                    public int Health = 30;

                    public Hero Healthier(Hero other) => other.Health > this.Health ? other : this;
                }
                """,
                "Both heroes have 30 health. What does this print?",
                ["Ayla, then Bram", "Bram, then Ayla", "Ayla, then Ayla", "Nothing: a method can't hand back this"],
                0,
                "Neither has more health than the other, so each call hands back this: the hero it was called on. a.Healthier(b) is Ayla, and b.Healthier(a) is Bram."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.1.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Ayla's fields",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The hero sheet`. Declare an enum `HeroClass` with `Warrior`, `Ranger` and `Mage`, and a class `Hero` with four fields: `Name` (`""`), `Role`, a HeroClass starting as Warrior, `Level` (1), and `Gold`, an int with no starting value.

                    Make Ayla, a level 3 Ranger with 12 gold, by setting her fields after new. Then print the start of her sheet from the top of the file:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Gold 12
                    ```
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nGold 12",
                MustContain = ["// The hero sheet", "enum HeroClass", "class Hero"],
                MustNotContain = ["\"== Ayla", "Gold 12"],
                Hint = "Statements first: make Ayla with var and new, and set four of her fields. Then the enum and the class below them. The sheet's first line is $\"== {ayla.Name}, level {ayla.Level} {ayla.Role} ==\".",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Gold = 12;

                    Console.WriteLine($"== {ayla.Name}, level {ayla.Level} {ayla.Role} ==");
                    Console.WriteLine($"Gold {ayla.Gold}");

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the sheet as a method",
                Prompt = """
                    Move the printing into the class. Give Hero an instance method `ShowSheet()` that prints the same two lines from its own fields, and call it on Ayla. The output doesn't change:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Gold 12
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Gold = 12;

                    Console.WriteLine($"== {ayla.Name}, level {ayla.Level} {ayla.Role} ==");
                    Console.WriteLine($"Gold {ayla.Gold}");

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nGold 12",
                MustContain = ["public void ShowSheet()", "ayla.ShowSheet();"],
                MustNotContain = ["{ayla."],
                Hint = "Inside the class, the fields are used by name alone: {Name}, {Level}, {Role} and {Gold}. The two WriteLines at the top become one call: ayla.ShowSheet();.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Gold = 12;

                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Gold;

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Gold {Gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: health by the rule",
                Prompt = """
                    Now the sheet shows health, worked out by Emberfall's rule. Add:

                    - a field `Vigour` (1), and a field `Health`, an int with no starting value;
                    - a static method `MaxHealthFor(int level, int vigour)`, handing back 50 + level × 14 + vigour × 10;
                    - an instance method `MaxHealth()`, handing back the rule's answer for this hero's own Level and Vigour;
                    - an instance method `Rest()`, which fills Health up to MaxHealth().

                    Give Ayla 4 Vigour, call Rest() once she's set up, and show her health on the sheet's second line:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Gold = 12;

                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Gold;

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Gold {Gold}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12",
                MustContain = ["public static int MaxHealthFor(", "public int MaxHealth()", "public void Rest()"],
                MustNotContain = ["132"],
                Hint = "MaxHealth() can be one line: => MaxHealthFor(Level, Vigour);. Rest sets Health = MaxHealth();. Call ayla.Rest(); after her Level and Vigour are set, or it fills her health for the wrong level.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: a day on the road",
                Prompt = """
                    Ayla sets out. Add two instance methods, each printing what happened:

                    - `TakeDamage(int amount)` takes the damage, never below 0, and prints a line like `Ayla takes 40 damage.`
                    - `Heal(int amount)` adds the amount, never above MaxHealth(), and prints how much she really healed, like `Ayla heals 25.`

                    After the first sheet, print a blank line. A wolf bites Ayla for 40, and she drinks a potion that heals 25. Then print a blank line and her sheet again:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12

                    Ayla takes 40 damage.
                    Ayla heals 25.

                    == Ayla, level 3 Ranger ==
                    Health 117/132 | Gold 12
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12\n\nAyla takes 40 damage.\nAyla heals 25.\n\n== Ayla, level 3 Ranger ==\nHealth 117/132 | Gold 12",
                MustContain = ["public void TakeDamage(", "public void Heal(", "Math.Max(", "Math.Min("],
                MustNotContain = ["117"],
                Hint = "In Heal, keep the health in a local variable before you change it; the amount really healed is the new health minus the old. The blank lines are Console.WriteLine(); at the top.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: gold",
                Prompt = """
                    Ayla goes shopping. Add an instance method `CanAfford(int price)`, which answers whether her gold covers a price, and `Buy(string item, int price)`, which uses CanAfford. If she can afford the item, Buy takes the gold and prints a line like `Ayla buys a lantern for 8 gold.` If not, it takes nothing and prints a line like `Ayla can't afford a horse (60 gold).`

                    After the potion, she tries to buy a lantern for 8 gold and a horse for 60:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12

                    Ayla takes 40 damage.
                    Ayla heals 25.
                    Ayla buys a lantern for 8 gold.
                    Ayla can't afford a horse (60 gold).

                    == Ayla, level 3 Ranger ==
                    Health 117/132 | Gold 4
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12\n\nAyla takes 40 damage.\nAyla heals 25.\nAyla buys a lantern for 8 gold.\nAyla can't afford a horse (60 gold).\n\n== Ayla, level 3 Ranger ==\nHealth 117/132 | Gold 4",
                MustContain = ["public bool CanAfford(", "public void Buy("],
                MustNotContain = ["8 gold.\")", "60 gold)"],
                Hint = "Buy can start with a guard clause: if (!CanAfford(price)), print the can't-afford line and return. After it, take the price from Gold and print the line for buying.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: experience",
                Prompt = """
                    The wolves are driven off, and Ayla earns experience. Add a field `Xp` with no starting value, a static method `XpToNext(int level)` handing back level × 100, and an instance method `GainXp(int amount)`. GainXp adds the XP and prints a line like `Ayla earns 350 XP.` Then, while her XP is at least XpToNext(Level), it takes that much away, adds a level, and prints a line like `Ayla reaches level 4!`

                    Show the XP on the sheet as well, as below. After the shopping, Ayla gains 350 XP:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12 | XP 0/300

                    Ayla takes 40 damage.
                    Ayla heals 25.
                    Ayla buys a lantern for 8 gold.
                    Ayla can't afford a horse (60 gold).
                    Ayla earns 350 XP.
                    Ayla reaches level 4!

                    == Ayla, level 4 Ranger ==
                    Health 117/146 | Gold 4 | XP 50/400
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12 | XP 0/300\n\nAyla takes 40 damage.\nAyla heals 25.\nAyla buys a lantern for 8 gold.\nAyla can't afford a horse (60 gold).\nAyla earns 350 XP.\nAyla reaches level 4!\n\n== Ayla, level 4 Ranger ==\nHealth 117/146 | Gold 4 | XP 50/400",
                MustContain = ["public static int XpToNext(", "public void GainXp(", "while ("],
                MustNotContain = ["50/400", "level 4!"],
                Hint = "The while loop's condition is Xp >= XpToNext(Level). Inside it, take XpToNext(Level) away before adding the level, so the right amount comes off. MaxHealth() rises with the level by itself, because it's worked out each time.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);
                    ayla.GainXp(350);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;
                        public int Xp;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int XpToNext(int level) => level * 100;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");

                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold} | XP {Xp}/{XpToNext(Level)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: a second hero",
                Prompt = """
                    Bram joins, made from the same class: a level 2 Warrior with 6 Vigour and 30 gold, who rests once he's set up. Show both sheets at the start and at the end. During the day, the wolf bites Bram for 25 straight after it bites Ayla; Bram buys a whetstone for 5 gold after Ayla's shopping; and he gains 350 XP straight after Ayla does:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12 | XP 0/300
                    == Bram, level 2 Warrior ==
                    Health 138/138 | Gold 30 | XP 0/200

                    Ayla takes 40 damage.
                    Bram takes 25 damage.
                    Ayla heals 25.
                    Ayla buys a lantern for 8 gold.
                    Ayla can't afford a horse (60 gold).
                    Bram buys a whetstone for 5 gold.
                    Ayla earns 350 XP.
                    Ayla reaches level 4!
                    Bram earns 350 XP.
                    Bram reaches level 3!

                    == Ayla, level 4 Ranger ==
                    Health 117/146 | Gold 4 | XP 50/400
                    == Bram, level 3 Warrior ==
                    Health 113/152 | Gold 25 | XP 150/300
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    ayla.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);
                    ayla.GainXp(350);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;
                        public int Xp;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int XpToNext(int level) => level * 100;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");

                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold} | XP {Xp}/{XpToNext(Level)}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12 | XP 0/300\n== Bram, level 2 Warrior ==\nHealth 138/138 | Gold 30 | XP 0/200\n\nAyla takes 40 damage.\nBram takes 25 damage.\nAyla heals 25.\nAyla buys a lantern for 8 gold.\nAyla can't afford a horse (60 gold).\nBram buys a whetstone for 5 gold.\nAyla earns 350 XP.\nAyla reaches level 4!\nBram earns 350 XP.\nBram reaches level 3!\n\n== Ayla, level 4 Ranger ==\nHealth 117/146 | Gold 4 | XP 50/400\n== Bram, level 3 Warrior ==\nHealth 113/152 | Gold 25 | XP 150/300",
                MustContain = ["bram.ShowSheet();", "bram.GainXp(350);"],
                MustNotContain = ["138", "level 3!"],
                Hint = "Set Bram up just like Ayla, below her. Warrior is Role's starting value, so his Role needs no line of its own. Each of his calls goes straight after the matching one of hers.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Level = 2;
                    bram.Vigour = 6;
                    bram.Gold = 30;
                    bram.Rest();

                    ayla.ShowSheet();
                    bram.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    bram.TakeDamage(25);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);
                    bram.Buy("whetstone", 5);
                    ayla.GainXp(350);
                    bram.GainXp(350);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();
                    bram.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;
                        public int Xp;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int XpToNext(int level) => level * 100;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");

                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold} | XP {Xp}/{XpToNext(Level)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.1.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the marching order",
                Prompt = """
                    The healthier hero leads the way. Add an instance method `Healthier(Hero other)` that hands back the other hero if they have more health than this one, and this hero otherwise. After each pair of sheets, print who leads, using Healthier. That's the whole project:

                    ```text
                    == Ayla, level 3 Ranger ==
                    Health 132/132 | Gold 12 | XP 0/300
                    == Bram, level 2 Warrior ==
                    Health 138/138 | Gold 30 | XP 0/200
                    Bram leads the way.

                    Ayla takes 40 damage.
                    Bram takes 25 damage.
                    Ayla heals 25.
                    Ayla buys a lantern for 8 gold.
                    Ayla can't afford a horse (60 gold).
                    Bram buys a whetstone for 5 gold.
                    Ayla earns 350 XP.
                    Ayla reaches level 4!
                    Bram earns 350 XP.
                    Bram reaches level 3!

                    == Ayla, level 4 Ranger ==
                    Health 117/146 | Gold 4 | XP 50/400
                    == Bram, level 3 Warrior ==
                    Health 113/152 | Gold 25 | XP 150/300
                    Ayla leads the way.
                    ```
                    """,
                StarterCode = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Level = 2;
                    bram.Vigour = 6;
                    bram.Gold = 30;
                    bram.Rest();

                    ayla.ShowSheet();
                    bram.ShowSheet();

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    bram.TakeDamage(25);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);
                    bram.Buy("whetstone", 5);
                    ayla.GainXp(350);
                    bram.GainXp(350);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();
                    bram.ShowSheet();

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;
                        public int Xp;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int XpToNext(int level) => level * 100;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");

                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold} | XP {Xp}/{XpToNext(Level)}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla, level 3 Ranger ==\nHealth 132/132 | Gold 12 | XP 0/300\n== Bram, level 2 Warrior ==\nHealth 138/138 | Gold 30 | XP 0/200\nBram leads the way.\n\nAyla takes 40 damage.\nBram takes 25 damage.\nAyla heals 25.\nAyla buys a lantern for 8 gold.\nAyla can't afford a horse (60 gold).\nBram buys a whetstone for 5 gold.\nAyla earns 350 XP.\nAyla reaches level 4!\nBram earns 350 XP.\nBram reaches level 3!\n\n== Ayla, level 4 Ranger ==\nHealth 117/146 | Gold 4 | XP 50/400\n== Bram, level 3 Warrior ==\nHealth 113/152 | Gold 25 | XP 150/300\nAyla leads the way.",
                MustContain = ["public Hero Healthier(", "this"],
                MustNotContain = ["Bram leads", "Ayla leads"],
                Hint = "Healthier's return type is Hero, and it can be one line with the conditional operator: other.Health > this.Health ? other : this. Print ayla.Healthier(bram).Name.",
                Solution = """
                    // The hero sheet
                    var ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Role = HeroClass.Ranger;
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    ayla.Gold = 12;
                    ayla.Rest();

                    var bram = new Hero();
                    bram.Name = "Bram";
                    bram.Level = 2;
                    bram.Vigour = 6;
                    bram.Gold = 30;
                    bram.Rest();

                    ayla.ShowSheet();
                    bram.ShowSheet();
                    Console.WriteLine($"{ayla.Healthier(bram).Name} leads the way.");

                    // The day on the road
                    Console.WriteLine();
                    ayla.TakeDamage(40);
                    bram.TakeDamage(25);
                    ayla.Heal(25);
                    ayla.Buy("lantern", 8);
                    ayla.Buy("horse", 60);
                    bram.Buy("whetstone", 5);
                    ayla.GainXp(350);
                    bram.GainXp(350);

                    // Back at the inn
                    Console.WriteLine();
                    ayla.ShowSheet();
                    bram.ShowSheet();
                    Console.WriteLine($"{ayla.Healthier(bram).Name} leads the way.");

                    enum HeroClass
                    {
                        Warrior,
                        Ranger,
                        Mage,
                    }

                    class Hero
                    {
                        public string Name = "";
                        public HeroClass Role = HeroClass.Warrior;
                        public int Level = 1;
                        public int Vigour = 1;
                        public int Health;
                        public int Gold;
                        public int Xp;

                        public static int MaxHealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;

                        public static int XpToNext(int level) => level * 100;

                        public int MaxHealth() => MaxHealthFor(Level, Vigour);

                        public void Rest()
                        {
                            Health = MaxHealth();
                        }

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(Health - amount, 0);
                            Console.WriteLine($"{Name} takes {amount} damage.");
                        }

                        public void Heal(int amount)
                        {
                            int before = Health;
                            Health = Math.Min(Health + amount, MaxHealth());
                            Console.WriteLine($"{Name} heals {Health - before}.");
                        }

                        public bool CanAfford(int price) => Gold >= price;

                        public void Buy(string item, int price)
                        {
                            if (!CanAfford(price))
                            {
                                Console.WriteLine($"{Name} can't afford a {item} ({price} gold).");
                                return;
                            }

                            Gold -= price;
                            Console.WriteLine($"{Name} buys a {item} for {price} gold.");
                        }

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            Console.WriteLine($"{Name} earns {amount} XP.");

                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }

                        public Hero Healthier(Hero other) => other.Health > this.Health ? other : this;

                        public void ShowSheet()
                        {
                            Console.WriteLine($"== {Name}, level {Level} {Role} ==");
                            Console.WriteLine($"Health {Health}/{MaxHealth()} | Gold {Gold} | XP {Xp}/{XpToNext(Level)}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.1.9.d1",
                Prompt = """
                    Wren earns 450 XP at level 1. That's enough for two levels, but she only goes up one, and is left with more XP than her level needs. Fix GainXp so it prints:

                    ```text
                    Wren reaches level 2!
                    Wren reaches level 3!
                    Level 3, XP 150/300
                    ```
                    """,
                BrokenCode = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.GainXp(450);
                    Console.WriteLine($"Level {wren.Level}, XP {wren.Xp}/{Hero.XpToNext(wren.Level)}");

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Xp;

                        public static int XpToNext(int level) => level * 100;

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            if (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Wren reaches level 2!\nWren reaches level 3!\nLevel 3, XP 150/300",
                Hint = "An if checks once. What keeps checking, and levelling up, for as long as there's enough XP?",
                Solution = """
                    var wren = new Hero();
                    wren.Name = "Wren";
                    wren.GainXp(450);
                    Console.WriteLine($"Level {wren.Level}, XP {wren.Xp}/{Hero.XpToNext(wren.Level)}");

                    class Hero
                    {
                        public string Name = "";
                        public int Level = 1;
                        public int Xp;

                        public static int XpToNext(int level) => level * 100;

                        public void GainXp(int amount)
                        {
                            Xp += amount;
                            while (Xp >= XpToNext(Level))
                            {
                                Xp -= XpToNext(Level);
                                Level++;
                                Console.WriteLine($"{Name} reaches level {Level}!");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the hero sheet, why is MaxHealthFor static?",
                null,
                ["It works its answer out from its parameters alone, for any level and Vigour", "Static methods run faster", "So it can change a hero's Health", "Because it's called from Rest"],
                0,
                "MaxHealthFor needs no particular hero: it's a rule of the game. A method that only needs its parameters belongs to the class."),
            new QuizQuestion(
                "Why is MaxHealth() an instance method?",
                null,
                ["It uses this hero's own Level and Vigour", "Instance methods can call static ones, and static ones can't call anything", "It changes the hero's health", "Every method that returns an int must be an instance method"],
                0,
                "MaxHealth() answers for one particular hero, so it needs that hero's fields. It hands them to the static rule."),
            new QuizQuestion(
                "Which part of a hero belongs in a field?",
                null,
                ["How much gold she has", "Buying a lantern", "The rule for max health", "Printing her sheet"],
                0,
                "Fields hold state: what she knows right now. Buying and printing are behaviour, and the rule is a static method."),
            new QuizQuestion(
                "Why does GainXp level up in a while loop, not an if?",
                null,
                ["One big reward can be worth more than one level", "if can't change fields", "while runs faster than if", "So it prints the level twice"],
                0,
                "An if levels up at most once. The while keeps going for as long as there's enough XP for the next level."),
            new QuizQuestion(
                "Ayla and Bram both have 117 health. What does ayla.Healthier(bram) hand back?",
                "public Hero Healthier(Hero other) => other.Health > this.Health ? other : this;",
                ["Ayla: on a tie, it hands back this", "Bram", "Nothing: it's an error when they're equal", "A new hero with 117 health"],
                0,
                "other.Health > this.Health is false when they're equal, so the conditional operator picks this: the hero Healthier was called on."),
        ],
        RecapCards =
        [
            new RecapCard("2.1.9.c1", "How do you turn a thing in your game into a class?", "Its state becomes fields, what it does becomes instance methods, and rules that need no particular object become static methods."),
            new RecapCard("2.1.9.c2", "Why does each hero call Rest() after being set up?", "Her health comes from the rule, which needs her Level and Vigour, so it's filled once those are set. Unit 2.4's constructors will do this as she's made."),
            new RecapCard("2.1.9.c3", "Why build a program one step at a time?", "Each step adds a little and is checked before the next, so when something breaks, the mistake is almost always in the newest part."),
        ],
    };
}
