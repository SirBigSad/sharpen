namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.19, Designing objects: the five SOLID principles one at a time, composition over inheritance and tell,
/// don't ask, then refactoring a messy class and tidying the tavern with all of them. It's for someone who has just
/// finished unit 2.18, and it uses no collections beyond arrays, no lambdas and no exceptions, which come in Parts 3
/// and 4.
/// </summary>
internal static class Unit_2_19
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        SingleResponsibility(),
        OpenForExtension(),
        SubstitutingADerivedClass(),
        InterfaceSegregation(),
        DependingOnAbstractions(),
        CompositionOverInheritance(),
        TellDontAsk(),
        RefactoringAMessyClass(),
        ProjectTidyTheTavern(),
    ];

    private static LessonContent SingleResponsibility() => new()
    {
        LessonId = "2.19.1",
        Concept = """
            You can now write classes, families of classes, interfaces, structs and records. Every program in Part 2 has had to decide where each piece of code goes, and so far the lessons have decided for you. This unit is about deciding for yourself, so that a game which grows for months stays easy to change.

            Programmers have gathered what they've learned about this into design principles. Five of the best known are called **SOLID**, after their first letters: single responsibility, open-closed, Liskov substitution, interface segregation and dependency inversion. Lessons 2.19.1 to 2.19.5 take them one at a time. Then come two more habits, composition over inheritance and tell, don't ask, and the unit ends by tidying messy code with all of them.

            None of them is a rule the compiler checks. Code that ignores them builds and runs. They're about what happens next month, when you need to change it.

            **One class, one job.** The first is the **single responsibility principle**: a class should have one job, so it has only one reason to change.

            Picture a Hero class that keeps the hero's health, works out damage, prints the character sheet and writes the save line. That's several jobs, and each changes for its own reason: the combat rules change, the sheet gets a new look, the save format gains a field. Every one of those changes means opening Hero, and a slip while changing the sheet can break the combat.

            Think of a busy tavern. The cook cooks, the brewer brews and the innkeeper keeps the rooms. When the menu changes, only the cook's work changes, and the beds stay made. If one person did everything, every change would disturb all the rest.

            **A hero, and a sheet that shows one:**

            ```
            var ayla = new Hero("Ayla", 120);
            ayla.TakeDamage(35);
            HeroSheet.Print(ayla);

            class Hero(string name, int maxHealth)
            {
                public string Name { get; } = name;
                public int MaxHealth { get; } = maxHealth;
                public int Health { get; private set; } = maxHealth;

                public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
            }

            static class HeroSheet
            {
                public static void Print(Hero hero)
                {
                    Console.WriteLine($"== {hero.Name} ==");
                    Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                }
            }
            ```

            ```text
            == Ayla ==
            Health: 85/120
            ```

            **Piece by piece:**

            - Hero's job is the hero's state and its rules: how much health it has, and what damage does to it. It never prints.
            - HeroSheet's job is how a hero looks on the screen. It reads Hero's public properties and prints them, and changes nothing.
            - A new look for the sheet, such as a box around it, changes only HeroSheet. A new damage rule, such as armour, changes only Hero.
            - HeroSheet is a static class, like the ones in lesson 1.13.1, because it has nothing of its own to remember.

            **Finding the jobs.** Three questions help:

            1. Can you say what the class does in one sentence, without "and"? "It keeps a hero's health and prints the sheet and writes the save line" is three jobs.
            2. Who would ask for a change? The combat rules, the look of a screen and the save files are three different askers, so three reasons to change.
            3. Which members belong together? Methods that use the same fields usually share a job. A method that only reads data to print it or save it often belongs somewhere else.

            **One job isn't one method.** A Hero with TakeDamage, Heal and IsDown has one job, the hero's health, and needs all three. Splitting every method into a class of its own is the opposite mistake: a job spread across several classes is just as hard to change as several jobs in one.

            **The rules:**

            1. Give each class one job that you can describe in one sentence.
            2. Keep each reason to change inside one class.
            3. Keep the game's rules apart from how they're shown and how they're saved.
            4. A job can need many members: keep them together.

            **Common mistakes:**

            - A class called something like Game or Manager that does everything. Its name is vague because its job is.
            - Moving a method out and leaving an old call behind: `ayla.PrintSheet()` is **CS1061**, 'Hero' does not contain a definition for 'PrintSheet'. Call `HeroSheet.Print(ayla)` instead.
            - Reaching for a private field from the new class: `hero._health` is **CS0122**, 'Hero._health' is inaccessible due to its protection level. Don't make the field public. Give Hero a read-only property for what may be shown.
            """,
        UnderTheHood = """
            The five principles were gathered by the programmer Robert C. Martin around 2000, from ideas that were already older; the name SOLID, made from their first letters, came a few years later. They're written about classes, but they work at every size: a method, a class, a folder of classes or a whole game.

            A reason to change usually means a person, or a part of the project, that asks for changes. In Emberfall that's the combat rules, the screens, the save files and the shops. When two of them share a class, a change asked for by one can break what the other relies on, and checking one means running the other too.

            Splitting a class costs nothing when the program runs: calling HeroSheet.Print is a call like any other. The cost is in reading, because there are more types to find your way around. That's why the principle says one job, not one method.

            It's also Emberfall's plan for Unity. The game's rules, such as Hero, stay in plain C# classes that never print. In Part 5, Unity's screens read those classes and show them, just as HeroSheet does here.
            """,
        Examples =
        [
            new WorkedExample(
                "One class, one job",
                """
                var ayla = new Hero("Ayla", 120);
                ayla.TakeDamage(35);
                HeroSheet.Print(ayla);

                class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }

                static class HeroSheet
                {
                    public static void Print(Hero hero)
                    {
                        Console.WriteLine($"== {hero.Name} ==");
                        Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    }
                }
                """,
                """
                This prints `== Ayla ==` and then `Health: 85/120`.

                The top makes a hero, hurts her for 35, and hands her to HeroSheet to print. Hero holds the rules: TakeDamage takes the amount off, but never below 0. HeroSheet holds the look: two lines, built from Hero's public properties.

                Neither class knows what the other does inside. HeroSheet only reads; Hero never prints.

                **Try this:** give the sheet a line of dashes under the name. Only HeroSheet changes.
                """),
            new WorkedExample(
                "Three jobs, three classes",
                """
                var ayla = new Hero("Ayla", 120);
                ayla.TakeDamage(35);
                ayla.Heal(10);

                HeroSheet.Print(ayla);
                Console.WriteLine(HeroSave.ToLine(ayla));

                class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                    public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                }

                static class HeroSheet
                {
                    public static void Print(Hero hero)
                    {
                        Console.WriteLine($"== {hero.Name} ==");
                        Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    }
                }

                static class HeroSave
                {
                    public static string ToLine(Hero hero) => $"{hero.Name}|{hero.Health}|{hero.MaxHealth}";
                }
                """,
                """
                This prints:

                ```text
                == Ayla ==
                Health: 95/120
                Ayla|95|120
                ```

                Three classes, three reasons to change. Hero changes when the rules do: it now has Heal as well, and both methods are part of one job, the hero's health. HeroSheet changes when the screen does. HeroSave changes when the save format does: its line keeps each value apart with a |, so Split from lesson 1.9.5 could read it back.

                **Try this:** change the save line to use commas instead. Run it: the sheet is exactly the same, because nothing about it was touched.
                """),
            new WorkedExample(
                "Spotting the jobs",
                """
                var quest = new Quest("Wolves at the mill", 3, 40);
                quest.RecordKill();
                quest.RecordKill();
                quest.PrintPoster();
                Console.WriteLine(quest.ToSaveLine());

                class Quest(string title, int wolvesNeeded, int reward)
                {
                    public int Kills { get; private set; } = 0;

                    public void RecordKill() => Kills = Math.Min(Kills + 1, wolvesNeeded);

                    public void PrintPoster()
                    {
                        Console.WriteLine($"** {title} **");
                        Console.WriteLine($"Wolves: {Kills}/{wolvesNeeded}. Reward: {reward} gold");
                    }

                    public string ToSaveLine() => $"{title};{Kills}";
                }
                """,
                """
                This prints:

                ```text
                ** Wolves at the mill **
                Wolves: 2/3. Reward: 40 gold
                Wolves at the mill;2
                ```

                It works, and it's short, but read it as a designer would. RecordKill is the quest's rule: a kill counts, up to the number needed. PrintPoster is the screen. ToSaveLine is the save format. Describing it takes two "and"s: "it counts kills and prints a poster and writes a save line".

                Today that's fine. The day the poster gets a border, the save line gets a date and kills of other creatures start to count, three people's changes land in one class.

                **Try this:** say out loud who would ask for each change. That's the list of classes it could become, and exercise 2.19.1.e7 asks you to make them.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Shop
                {
                    public int Gold { get; private set; } = 100;

                    public int PriceOf(string item) => item == "rope" ? 3 : 10;

                    public void Sell(string item) => Gold += PriceOf(item);

                    public void PrintSign() => Console.WriteLine("== Bram's Goods ==");

                    public string ToSaveLine() => $"shop|{Gold}";
                }
                """,
                "By the single responsibility principle, how many jobs does this class have?",
                ["Three: trading, its sign on the screen and its save line", "One: everything a shop does", "Five: one for each member", "Two: its property and its methods"],
                0,
                "PriceOf and Sell are both the shop's trading rules, which is one job. PrintSign belongs to the screen, and ToSaveLine to the save format. Each changes for a different reason."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", 120);
                ayla.TakeDamage(50);
                ayla.Heal(80);
                Console.WriteLine(HeroSave.ToLine(ayla));

                class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                    public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                }

                static class HeroSave
                {
                    public static string ToLine(Hero hero) => $"{hero.Name}|{hero.Health}|{hero.MaxHealth}";
                }
                """,
                "What does this print?",
                ["Ayla|120|120", "Ayla|150|120", "Ayla|70|120", "Ayla|90|120"],
                0,
                "50 damage leaves 70. Healing 80 would make 150, but Heal never goes above MaxHealth, so it stops at 120. HeroSave only reads the result."),
            new PredictQuestion(
                """
                class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }

                static class HeroSheet
                {
                    public static void Print(Hero hero)
                    {
                        Console.WriteLine($"== {hero.Name} ==");
                        Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                    }
                }
                """,
                "The designer wants the sheet to show health as a bar of # signs. Which class has to change?",
                ["Only HeroSheet", "Only Hero", "Both Hero and HeroSheet", "Neither: you'd add a third class"],
                0,
                "How the hero looks is HeroSheet's job, so the bar goes there. Hero's health and rules don't change at all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Move the sheet out",
                Prompt = """
                    Hero does two jobs: the hero's rules, and printing the sheet. Move PrintSheet into a static class called `HeroSheet`, as a method `public static void Print(Hero hero)`, and call it from the top. The output stays the same:

                    ```text
                    == Ayla ==
                    Health: 85/120
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(35);
                    ayla.PrintSheet();

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void PrintSheet()
                        {
                            Console.WriteLine($"== {Name} ==");
                            Console.WriteLine($"Health: {Health}/{MaxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla ==\nHealth: 85/120",
                MustContain = ["static class HeroSheet", "HeroSheet.Print(ayla)"],
                MustNotContain = ["PrintSheet"],
                Hint = "Outside Hero, the names need the hero in front: hero.Name, hero.Health and hero.MaxHealth.",
                Solution = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(35);
                    HeroSheet.Print(ayla);

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero)
                        {
                            Console.WriteLine($"== {hero.Name} ==");
                            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A potion and its label",
                Prompt = """
                    Write a class `Potion` that keeps a name and how much it heals, as the properties `Name` and `Heals`. Then write a static class `PotionLabel` with a method `public static string Describe(Potion potion)` that gives the potion's label. The potion keeps the data; the label decides how it reads. Print the labels of two potions:

                    ```text
                    Healing draught: restores 30 health
                    Troll's brew: restores 75 health
                    ```
                    """,
                ExpectedOutput = "Healing draught: restores 30 health\nTroll's brew: restores 75 health",
                MustContain = ["class Potion", "static class PotionLabel", "PotionLabel.Describe("],
                MustNotContain = ["restores 30", "restores 75"],
                Hint = "Potion is two properties set from its constructor. Describe builds the text from potion.Name and potion.Heals with $\"...\".",
                Solution = """
                    var draught = new Potion("Healing draught", 30);
                    var brew = new Potion("Troll's brew", 75);
                    Console.WriteLine(PotionLabel.Describe(draught));
                    Console.WriteLine(PotionLabel.Describe(brew));

                    class Potion(string name, int heals)
                    {
                        public string Name { get; } = name;
                        public int Heals { get; } = heals;
                    }

                    static class PotionLabel
                    {
                        public static string Describe(Potion potion) => $"{potion.Name}: restores {potion.Heals} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse and its display",
                Prompt = """
                    Write a class `Purse` that starts with some gold, with a property `Gold` (private set) and two methods: `Earn(int amount)`, which adds gold, and `Lose(int amount)`, which takes it away but never below 0, for when a pickpocket strikes. Then write a static class `PurseDisplay` with `public static void Show(Purse purse)`, which prints the purse.

                    Start with 20 gold, earn 40, lose 15 and show the purse. Then lose 100 and show it again:

                    ```text
                    Purse: 45 gold
                    Purse: 0 gold
                    ```
                    """,
                ExpectedOutput = "Purse: 45 gold\nPurse: 0 gold",
                MustContain = ["class Purse", "static class PurseDisplay", "PurseDisplay.Show(purse)"],
                MustNotContain = ["45", "Purse: 0"],
                Hint = "The purse's rules go in Purse: Math.Max keeps Lose from going below 0. Show only reads purse.Gold and prints it.",
                Solution = """
                    var purse = new Purse(20);
                    purse.Earn(40);
                    purse.Lose(15);
                    PurseDisplay.Show(purse);
                    purse.Lose(100);
                    PurseDisplay.Show(purse);

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += amount;

                        public void Lose(int amount) => Gold = Math.Max(Gold - amount, 0);
                    }

                    static class PurseDisplay
                    {
                        public static void Show(Purse purse) => Console.WriteLine($"Purse: {purse.Gold} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Split the save line",
                Prompt = """
                    The save format is a job of its own. Move ToSaveLine out of Hero into a static class called `HeroSave`, as a method `public static string ToLine(Hero hero)`, and use it at the top. The output stays the same:

                    ```text
                    Bram|120|140
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram", 140);
                    bram.TakeDamage(20);
                    Console.WriteLine(bram.ToSaveLine());

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public string ToSaveLine() => $"{Name}|{Health}|{MaxHealth}";
                    }
                    """,
                ExpectedOutput = "Bram|120|140",
                MustContain = ["static class HeroSave", "HeroSave.ToLine(bram)"],
                MustNotContain = ["ToSaveLine"],
                Hint = "It's the same move as in exercise 2.19.1.e1: a static class, a static method that takes the hero, and hero. in front of each property.",
                Solution = """
                    var bram = new Hero("Bram", 140);
                    bram.TakeDamage(20);
                    Console.WriteLine(HeroSave.ToLine(bram));

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class HeroSave
                    {
                        public static string ToLine(Hero hero) => $"{hero.Name}|{hero.Health}|{hero.MaxHealth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a wolf and its sheet",
                Prompt = """
                    Without looking back, write a class `Wolf`, made with a name and a maximum health, that keeps its health (starting full) and has a method `TakeDamage(int amount)` that never takes it below 0. Then write a static class `WolfSheet` with `public static void Print(Wolf wolf)`. Wolf never prints; WolfSheet never changes anything.

                    Make a wolf called Grey wolf with 45 health. Hit it for 12 and print its sheet, then hit it for 40 and print it again:

                    ```text
                    Grey wolf: 33/45
                    Grey wolf: 0/45
                    ```
                    """,
                ExpectedOutput = "Grey wolf: 33/45\nGrey wolf: 0/45",
                MustContain = ["class Wolf", "static class WolfSheet", "WolfSheet.Print(wolf)"],
                MustNotContain = ["33/45", "0/45"],
                Hint = "Wolf needs public Name, MaxHealth and Health properties, so WolfSheet can read them. Math.Max(Health - amount, 0) keeps the health from going below 0.",
                Solution = """
                    var wolf = new Wolf("Grey wolf", 45);
                    wolf.TakeDamage(12);
                    WolfSheet.Print(wolf);
                    wolf.TakeDamage(40);
                    WolfSheet.Print(wolf);

                    class Wolf(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class WolfSheet
                    {
                        public static void Print(Wolf wolf) => Console.WriteLine($"{wolf.Name}: {wolf.Health}/{wolf.MaxHealth}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three jobs, three classes",
                Prompt = """
                    Write three classes, one for each job:

                    - `Hero`, made with a name and a maximum health, with `TakeDamage(int amount)`, which never goes below 0, and `Heal(int amount)`, which never goes above the maximum.
                    - `HeroSheet`, a static class with `Print(Hero hero)`, which prints the two lines of the sheet.
                    - `HeroSave`, a static class with `ToLine(Hero hero)`, which gives the save line.

                    Make Wren with 100 health, hurt her for 50, heal her for 30, then print her sheet and her save line:

                    ```text
                    == Wren ==
                    Health: 80/100
                    Wren|80|100
                    ```
                    """,
                ExpectedOutput = "== Wren ==\nHealth: 80/100\nWren|80|100",
                MustContain = ["class Hero", "static class HeroSheet", "static class HeroSave"],
                MustNotContain = ["80"],
                Hint = "Math.Min(Health + amount, MaxHealth) keeps Heal under the maximum. The save line puts a | between the name, the health and the maximum.",
                Solution = """
                    var wren = new Hero("Wren", 100);
                    wren.TakeDamage(50);
                    wren.Heal(30);

                    HeroSheet.Print(wren);
                    Console.WriteLine(HeroSave.ToLine(wren));

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero)
                        {
                            Console.WriteLine($"== {hero.Name} ==");
                            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                        }
                    }

                    static class HeroSave
                    {
                        public static string ToLine(Hero hero) => $"{hero.Name}|{hero.Health}|{hero.MaxHealth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The quest that did everything",
                Prompt = """
                    This Quest counts kills, prints its poster and writes its save line. Split it into three classes:

                    - `Quest` keeps the rules, with the public read-only properties `Title`, `WolvesNeeded` and `Reward`, plus `Kills` and `RecordKill`.
                    - `QuestPoster`, a static class with `Print(Quest quest)`.
                    - `QuestSave`, a static class with `ToLine(Quest quest)`.

                    The output stays the same:

                    ```text
                    ** Wolves at the mill **
                    Wolves: 2/3. Reward: 40 gold
                    Wolves at the mill;2
                    ```
                    """,
                StarterCode = """
                    var quest = new Quest("Wolves at the mill", 3, 40);
                    quest.RecordKill();
                    quest.RecordKill();
                    quest.PrintPoster();
                    Console.WriteLine(quest.ToSaveLine());

                    class Quest(string title, int wolvesNeeded, int reward)
                    {
                        public int Kills { get; private set; } = 0;

                        public void RecordKill() => Kills = Math.Min(Kills + 1, wolvesNeeded);

                        public void PrintPoster()
                        {
                            Console.WriteLine($"** {title} **");
                            Console.WriteLine($"Wolves: {Kills}/{wolvesNeeded}. Reward: {reward} gold");
                        }

                        public string ToSaveLine() => $"{title};{Kills}";
                    }
                    """,
                ExpectedOutput = "** Wolves at the mill **\nWolves: 2/3. Reward: 40 gold\nWolves at the mill;2",
                MustContain = ["static class QuestPoster", "static class QuestSave", "QuestPoster.Print(quest)", "QuestSave.ToLine(quest)"],
                MustNotContain = ["PrintPoster", "ToSaveLine"],
                Hint = "The other classes can't see Quest's constructor parameters, so Quest needs properties for them. Inside Quest, use the property WolvesNeeded in RecordKill, not the parameter.",
                Solution = """
                    var quest = new Quest("Wolves at the mill", 3, 40);
                    quest.RecordKill();
                    quest.RecordKill();
                    QuestPoster.Print(quest);
                    Console.WriteLine(QuestSave.ToLine(quest));

                    class Quest(string title, int wolvesNeeded, int reward)
                    {
                        public string Title { get; } = title;
                        public int WolvesNeeded { get; } = wolvesNeeded;
                        public int Reward { get; } = reward;
                        public int Kills { get; private set; } = 0;

                        public void RecordKill() => Kills = Math.Min(Kills + 1, WolvesNeeded);
                    }

                    static class QuestPoster
                    {
                        public static void Print(Quest quest)
                        {
                            Console.WriteLine($"** {quest.Title} **");
                            Console.WriteLine($"Wolves: {quest.Kills}/{quest.WolvesNeeded}. Reward: {quest.Reward} gold");
                        }
                    }

                    static class QuestSave
                    {
                        public static string ToLine(Quest quest) => $"{quest.Title};{quest.Kills}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's night",
                Prompt = """
                    An inn's evening has three jobs: the rules for what a stay costs, the takings for the night, and the receipt each guest is given. Write a class for each:

                    - `Stay`, made with a guest's name, a number of nights and a number of meals, with the read-only properties `Guest`, `Nights` and `Meals`, and a computed property `Cost`. A night is 1 gold and a meal is 2; give both a name with const.
                    - `Till`, with a property `Takings` (private set) and a method `Add(Stay stay)`.
                    - `Receipt`, a static class with `Print(Stay stay)`.

                    Ayla stays 2 nights with 3 meals, and Bram 1 night with no meals. Print each receipt and add each stay to the till, then print the takings:

                    ```text
                    Ayla | nights: 2 | meals: 3 | 8 gold
                    Bram | nights: 1 | meals: 0 | 1 gold
                    Takings: 9 gold
                    ```
                    """,
                ExpectedOutput = "Ayla | nights: 2 | meals: 3 | 8 gold\nBram | nights: 1 | meals: 0 | 1 gold\nTakings: 9 gold",
                MustContain = ["class Stay", "class Till", "static class Receipt", "const int"],
                MustNotContain = ["8 gold", "9 gold"],
                Hint = "Cost is Nights * NightPrice + Meals * MealPrice. The till only adds what each stay says it costs; the receipt only reads the stay and prints.",
                Solution = """
                    var till = new Till();
                    var ayla = new Stay("Ayla", 2, 3);
                    var bram = new Stay("Bram", 1, 0);

                    Receipt.Print(ayla);
                    till.Add(ayla);
                    Receipt.Print(bram);
                    till.Add(bram);
                    Console.WriteLine($"Takings: {till.Takings} gold");

                    class Stay(string guest, int nights, int meals)
                    {
                        private const int NightPrice = 1;
                        private const int MealPrice = 2;

                        public string Guest { get; } = guest;
                        public int Nights { get; } = nights;
                        public int Meals { get; } = meals;
                        public int Cost => Nights * NightPrice + Meals * MealPrice;
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(Stay stay) => Takings += stay.Cost;
                    }

                    static class Receipt
                    {
                        public static void Print(Stay stay) =>
                            Console.WriteLine($"{stay.Guest} | nights: {stay.Nights} | meals: {stay.Meals} | {stay.Cost} gold");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.1.d1",
                Prompt = """
                    PrintSheet was moved out of Hero into HeroSheet, and now the program won't build: **CS1061**, 'Hero' does not contain a definition for 'PrintSheet'. Fix it so it prints:

                    ```text
                    == Ayla ==
                    Health: 85/120
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(35);
                    ayla.PrintSheet();

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero)
                        {
                            Console.WriteLine($"== {hero.Name} ==");
                            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "== Ayla ==\nHealth: 85/120",
                Hint = "The method moved, so the call has to go where it went: the class's name, a dot, the method, and the hero to print.",
                Solution = """
                    var ayla = new Hero("Ayla", 120);
                    ayla.TakeDamage(35);
                    HeroSheet.Print(ayla);

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero)
                        {
                            Console.WriteLine($"== {hero.Name} ==");
                            Console.WriteLine($"Health: {hero.Health}/{hero.MaxHealth}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.1.d2",
                Prompt = """
                    The sheet now lives in its own class, but it can't see the hero's health: **CS0122**, 'Hero._health' is inaccessible due to its protection level. Fix it without making the field public, so it prints:

                    ```text
                    Bram: 110/140
                    ```
                    """,
                BrokenCode = """
                    var bram = new Hero("Bram", 140);
                    bram.TakeDamage(30);
                    HeroSheet.Print(bram);

                    class Hero(string name, int maxHealth)
                    {
                        private int _health = maxHealth;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;

                        public void TakeDamage(int amount) => _health = Math.Max(_health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero) => Console.WriteLine($"{hero.Name}: {hero._health}/{hero.MaxHealth}");
                    }
                    """,
                ExpectedOutput = "Bram: 110/140",
                Hint = "Give Hero a public read-only property that hands back the field, such as public int Health => _health;, and have the sheet read that.",
                Solution = """
                    var bram = new Hero("Bram", 140);
                    bram.TakeDamage(30);
                    HeroSheet.Print(bram);

                    class Hero(string name, int maxHealth)
                    {
                        private int _health = maxHealth;

                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health => _health;

                        public void TakeDamage(int amount) => _health = Math.Max(_health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static void Print(Hero hero) => Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaxHealth}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the single responsibility principle say?",
                null,
                ["A class should have one job, so it has only one reason to change", "A class should have only one method", "A program should have only one class", "Each object should be made only once"],
                0,
                "One job, one reason to change. A job can need many methods, and a program has as many classes as it has jobs."),
            new QuizQuestion(
                "Which of these is the clearest sign that a class has more than one job?",
                null,
                ["Describing it needs \"and\": it keeps the health and prints the sheet and writes the save line", "It has more than three methods", "It has a constructor", "It uses another class"],
                0,
                "Many methods can all serve one job, and using other classes is normal. A description that needs several \"and\"s usually means several reasons to change."),
            new QuizQuestion(
                "A class breaks the single responsibility principle. What does the compiler do?",
                null,
                ["Nothing: code that ignores a design principle still builds and runs", "It reports an error", "It gives a warning", "It splits the class for you"],
                0,
                "SOLID is about how easy code is to change later. The compiler only checks C#'s rules, and a class with five jobs follows them all."),
            new QuizQuestion(
                "Why keep the hero's rules apart from the code that prints the sheet?",
                null,
                ["A new look for the sheet can't break the rules, and the same rules can be shown on any screen", "Printing is faster from a static class", "A class that prints can't have properties", "The compiler doesn't allow printing inside a class"],
                0,
                "Separate jobs change separately. That's also why Emberfall's rules stay in plain C#, ready for Unity's screens to show them."),
            new QuizQuestion(
                "What do the letters of SOLID stand for?",
                null,
                ["Single responsibility, open-closed, Liskov substitution, interface segregation and dependency inversion", "Simple, organised, light, isolated and direct", "Static, object, list, interface and default", "Safe, open, linked, inherited and derived"],
                0,
                "Five principles, one per letter. This lesson is the first; lessons 2.19.2 to 2.19.5 take the other four."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.1.c1", "What is SOLID?", "Five design principles: single responsibility, open-closed, Liskov substitution, interface segregation and dependency inversion."),
            new RecapCard("2.19.1.c2", "What is the single responsibility principle?", "A class should have one job, so it has only one reason to change."),
            new RecapCard("2.19.1.c3", "How can you spot a class with more than one job?", "Describing it needs \"and\", different parts of the game would ask it to change, or some members only read its data to show or save it."),
            new RecapCard("2.19.1.c4", "Does one job mean one method?", "No. A job can need many methods. Keep them together in one class, and give other jobs their own classes."),
        ],
    };

    private static LessonContent OpenForExtension() => new()
    {
        LessonId = "2.19.2",
        Concept = """
            Games grow by adding things: new weapons, new spells, new effects, new monsters. Each addition should be easy, and it should never break what already works.

            The **open-closed principle** says how: add features by adding code, not by changing code that already works. Code should be open for extension, so new behaviour can be plugged in, and closed for modification, so the code that uses it doesn't need editing every time.

            Here's where it matters. A blow's damage passes through modifiers: a sharpened blade adds 3, a blessing doubles it, rust takes 2 off. Every week the designers invent another. If they all live in one method, every new modifier means editing that method:

            ```
            int Modify(int damage, string modifier) => modifier switch
            {
                "sharpened" => damage + 3,
                "blessed" => damage * 2,
                _ => damage,
            };
            ```

            Each edit risks breaking the arms that worked, and a misspelt name such as "blesed" falls quietly to the `_` arm. Lesson 2.9.6 fixed the same problem for kinds of monster. This lesson gives the fix its name and uses it wherever things keep being added.

            Think of the noticeboard in the guild hall. A new job is a new notice pinned to the board. Nobody rebuilds the board to add one, and the other notices stay where they are.

            **A door left open:**

            ```
            var calculator = new DamageCalculator([new Sharpened(), new Blessed()]);
            Console.WriteLine($"The blow lands for {calculator.Total(10)}.");

            interface IDamageModifier
            {
                int Modify(int damage);
            }

            class Sharpened : IDamageModifier
            {
                public int Modify(int damage) => damage + 3;
            }

            class Blessed : IDamageModifier
            {
                public int Modify(int damage) => damage * 2;
            }

            class DamageCalculator(IDamageModifier[] modifiers)
            {
                public int Total(int baseDamage)
                {
                    int damage = baseDamage;
                    foreach (IDamageModifier modifier in modifiers)
                    {
                        damage = modifier.Modify(damage);
                    }

                    return damage;
                }
            }
            ```

            ```text
            The blow lands for 26.
            ```

            **Piece by piece:**

            - IDamageModifier is the open door: one method that takes the damage so far and gives back the changed damage.
            - Each modifier is a small class with its own rule, and nothing else.
            - DamageCalculator is the closed part. It runs every modifier in turn, in the array's order, and knows nothing about any of them except the interface: 10 + 3 is 13, and 13 × 2 is 26.
            - `[new Sharpened(), new Blessed()]` is the only place that says which modifiers apply.

            **Adding rust.** It's one new class, and `new Rusty()` in the list:

            ```
            class Rusty : IDamageModifier
            {
                public int Modify(int damage) => Math.Max(damage - 2, 1);
            }
            ```

            DamageCalculator, Sharpened and Blessed aren't touched, so they can't break.

            **Where to leave doors open.** You can't make code open to every change, and you shouldn't try. Look for what keeps growing. In a game, that's kinds of thing: items, effects, spells, monsters, quests. Leave everything else plain until a change shows you need a door. The second time you open the same method to add another kind is a good moment to make one.

            **The rules:**

            1. Find what keeps growing.
            2. Give it an interface, or an abstract class, with a class for each kind.
            3. Write the code that uses them against the interface, and then leave it alone.
            4. A new kind is a new class, plus one line where kinds are listed or chosen.
            5. Don't build doors for changes that never come.

            **Common mistakes:**

            - A switch on names that grows with every feature. There's no error, and a misspelt name falls to `_`.
            - A new class that doesn't keep the promise: **CS0535**, 'Rusty' does not implement interface member 'IDamageModifier.Modify(int)'.
            - A new class that forgets to name the interface. Passing it to a method that asks for an IDamageModifier is **CS1503**, Argument 1: cannot convert from 'Rusty' to 'IDamageModifier'.
            - Special cases in the closed code, such as `if (modifier is Rusty)` inside DamageCalculator. The rule belongs inside Rusty.
            """,
        UnderTheHood = """
            The principle was named by Bertrand Meyer, in a 1988 book about building software from objects. The version used today, with an interface or abstract class as the open door, came later, and it's the one in this lesson.

            Why does it pay? Code you don't edit keeps working. DamageCalculator was written, run and checked once; every modifier added after that is new code in a new class, and if it has a bug, the bug is in the new class. Nothing that worked last week has been touched.

            .NET is built this way. Array.Sort, from lesson 1.8.8, was written long before your classes existed, yet it sorts your own objects once they implement IComparable<T>, as lesson 2.15.5 showed. Array.Sort is closed; IComparable<T> is its open door.

            The closed code still decides some things: here, the order. Modifiers run in the array's order, so `[new Blessed(), new Sharpened()]` gives 10 × 2 + 3 = 23, not 26. Order is part of what DamageCalculator promises, and part of what the line that lists them chooses.

            Remember lesson 2.9.6's trade-off. Classes make a new kind easy and a new job harder: if every modifier later needs a description for the log, every class changes. Choose your doors for the changes you expect most.
            """,
        Examples =
        [
            new WorkedExample(
                "A blow through two modifiers",
                """
                var calculator = new DamageCalculator([new Sharpened(), new Blessed()]);
                Console.WriteLine($"The blow lands for {calculator.Total(10)}.");

                interface IDamageModifier
                {
                    int Modify(int damage);
                }

                class Sharpened : IDamageModifier
                {
                    public int Modify(int damage) => damage + 3;
                }

                class Blessed : IDamageModifier
                {
                    public int Modify(int damage) => damage * 2;
                }

                class DamageCalculator(IDamageModifier[] modifiers)
                {
                    public int Total(int baseDamage)
                    {
                        int damage = baseDamage;
                        foreach (IDamageModifier modifier in modifiers)
                        {
                            damage = modifier.Modify(damage);
                        }

                        return damage;
                    }
                }
                """,
                """
                This prints `The blow lands for 26.`

                The first line builds the calculator with two modifiers, in order. Total starts from 10 and hands the damage to each modifier in turn: Sharpened makes it 13, Blessed makes it 26.

                DamageCalculator only ever says `modifier.Modify(damage)`. It has no idea which classes it's been given, which is exactly why it never needs to change.

                **Try this:** swap the two modifiers in the list. Work out the answer before you run it.
                """),
            new WorkedExample(
                "A third modifier, nothing else touched",
                """
                var calculator = new DamageCalculator([new Rusty(), new Sharpened(), new Blessed()]);
                int[] swings = [10, 2];

                foreach (int swing in swings)
                {
                    Console.WriteLine($"A swing of {swing} lands for {calculator.Total(swing)}.");
                }

                interface IDamageModifier
                {
                    int Modify(int damage);
                }

                class Sharpened : IDamageModifier
                {
                    public int Modify(int damage) => damage + 3;
                }

                class Blessed : IDamageModifier
                {
                    public int Modify(int damage) => damage * 2;
                }

                class Rusty : IDamageModifier
                {
                    public int Modify(int damage) => Math.Max(damage - 2, 1);
                }

                class DamageCalculator(IDamageModifier[] modifiers)
                {
                    public int Total(int baseDamage)
                    {
                        int damage = baseDamage;
                        foreach (IDamageModifier modifier in modifiers)
                        {
                            damage = modifier.Modify(damage);
                        }

                        return damage;
                    }
                }
                """,
                """
                This prints:

                ```text
                A swing of 10 lands for 22.
                A swing of 2 lands for 8.
                ```

                Compared with the first example, there's one new class, Rusty, and one change to the list. Everything else is word for word the same.

                Follow the second swing: Rusty takes 2 off 2, which would be 0, but its rule never goes below 1. Sharpened makes it 4, and Blessed 8. Rusty's rule, including its floor of 1, lives entirely inside Rusty.

                **Try this:** add a `Cursed` modifier that halves the damage, with integer division, and put it last.
                """),
            new WorkedExample(
                "Effects at the start of each turn",
                """
                var hero = new Hero(40, 50);
                IStatusEffect[] effects = [new Poison(), new Regeneration()];

                for (int turn = 1; turn <= 2; turn++)
                {
                    foreach (IStatusEffect effect in effects)
                    {
                        effect.Apply(hero);
                    }

                    Console.WriteLine($"Turn {turn}: {hero.Health} health");
                }

                interface IStatusEffect
                {
                    void Apply(Hero hero);
                }

                class Poison : IStatusEffect
                {
                    public void Apply(Hero hero)
                    {
                        Console.WriteLine("Poison burns: -5");
                        hero.TakeDamage(5);
                    }
                }

                class Regeneration : IStatusEffect
                {
                    public void Apply(Hero hero)
                    {
                        Console.WriteLine("Wounds knit: +3");
                        hero.Heal(3);
                    }
                }

                class Hero(int health, int maxHealth)
                {
                    public int Health { get; private set; } = health;
                    public int MaxHealth { get; } = maxHealth;

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                    public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                }
                """,
                """
                This prints:

                ```text
                Poison burns: -5
                Wounds knit: +3
                Turn 1: 38 health
                Poison burns: -5
                Wounds knit: +3
                Turn 2: 36 health
                ```

                The same shape, for a different thing that keeps growing: status effects. The loop at the top is closed: it tells each effect to apply itself, and never asks which effect it is. Each effect decides what it does to the hero, through the hero's own methods.

                **Try this:** add a `Bleeding` effect that takes 1 health. The loop doesn't change; only the class and the array do.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var calculator = new DamageCalculator([new Blessed(), new Sharpened()]);
                Console.WriteLine(calculator.Total(10));

                interface IDamageModifier
                {
                    int Modify(int damage);
                }

                class Sharpened : IDamageModifier
                {
                    public int Modify(int damage) => damage + 3;
                }

                class Blessed : IDamageModifier
                {
                    public int Modify(int damage) => damage * 2;
                }

                class DamageCalculator(IDamageModifier[] modifiers)
                {
                    public int Total(int baseDamage)
                    {
                        int damage = baseDamage;
                        foreach (IDamageModifier modifier in modifiers)
                        {
                            damage = modifier.Modify(damage);
                        }

                        return damage;
                    }
                }
                """,
                "What does this print?",
                ["23", "26", "13", "20"],
                0,
                "The modifiers run in the array's order. Blessed doubles 10 to 20, then Sharpened adds 3."),
            new PredictQuestion(
                """
                interface IDamageModifier
                {
                    int Modify(int damage);
                }

                class Frozen : IDamageModifier
                {
                    public int Change(int damage) => damage - 1;
                }
                """,
                "What does the compiler say?",
                ["Error CS0535: Frozen does not implement IDamageModifier.Modify(int)", "Nothing: Change does the same job as Modify", "Error CS1061: Frozen has no Change", "Nothing until Frozen is used"],
                0,
                "A class that names an interface must implement every member it lists, with the same name and parameters. Change is just another method; Modify is still missing."),
            new PredictQuestion(
                """
                Console.WriteLine(Modify(10, "blesed"));

                int Modify(int damage, string modifier) => modifier switch
                {
                    "sharpened" => damage + 3,
                    "blessed" => damage * 2,
                    _ => damage,
                };
                """,
                "What does this print?",
                ["10", "20", "13", "Nothing: blesed is an error"],
                0,
                "\"blesed\" matches no arm, so it falls to _, which gives the damage back unchanged. No error, no warning: that's the quiet failure classes avoid."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Poison on the blade",
                Prompt = """
                    Add a modifier called `Poisoned` that adds 4 damage, and put it last in the list. Don't change DamageCalculator, Sharpened or Blessed. It should print:

                    ```text
                    The blow lands for 30.
                    ```
                    """,
                StarterCode = """
                    var calculator = new DamageCalculator([new Sharpened(), new Blessed()]);
                    Console.WriteLine($"The blow lands for {calculator.Total(10)}.");

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Blessed : IDamageModifier
                    {
                        public int Modify(int damage) => damage * 2;
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                damage = modifier.Modify(damage);
                            }

                            return damage;
                        }
                    }
                    """,
                ExpectedOutput = "The blow lands for 30.",
                MustContain = ["class Poisoned : IDamageModifier", "new Poisoned()"],
                Hint = "Copy the shape of Sharpened for the new class. Then add new Poisoned() at the end of the list in the first line.",
                Solution = """
                    var calculator = new DamageCalculator([new Sharpened(), new Blessed(), new Poisoned()]);
                    Console.WriteLine($"The blow lands for {calculator.Total(10)}.");

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Blessed : IDamageModifier
                    {
                        public int Modify(int damage) => damage * 2;
                    }

                    class Poisoned : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 4;
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                damage = modifier.Modify(damage);
                            }

                            return damage;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Armour that soaks",
                Prompt = """
                    Write an interface `IArmour` with a method `int Absorb(int damage)`, and two classes that implement it: `Leather`, which takes 2 off, and `Plate`, which takes 6 off. Neither goes below 0.

                    Then write a method `int Hit(int damage, IArmour[] layers)` that passes the damage through every layer in turn and gives back what's left. Hit for 10 through leather alone, then through leather and plate:

                    ```text
                    Through leather: 8
                    Through leather and plate: 2
                    ```
                    """,
                ExpectedOutput = "Through leather: 8\nThrough leather and plate: 2",
                MustContain = ["interface IArmour", "class Leather : IArmour", "class Plate : IArmour", "IArmour[] layers"],
                MustNotContain = ["leather: 8", "plate: 2"],
                Hint = "Hit is the closed part: a foreach over the layers, each one's Absorb turning the damage into what gets through. Math.Max(damage - 2, 0) keeps leather from going below 0.",
                Solution = """
                    IArmour[] jerkin = [new Leather()];
                    IArmour[] knight = [new Leather(), new Plate()];
                    Console.WriteLine($"Through leather: {Hit(10, jerkin)}");
                    Console.WriteLine($"Through leather and plate: {Hit(10, knight)}");

                    int Hit(int damage, IArmour[] layers)
                    {
                        foreach (IArmour layer in layers)
                        {
                            damage = layer.Absorb(damage);
                        }

                        return damage;
                    }

                    interface IArmour
                    {
                        int Absorb(int damage);
                    }

                    class Leather : IArmour
                    {
                        public int Absorb(int damage) => Math.Max(damage - 2, 0);
                    }

                    class Plate : IArmour
                    {
                        public int Absorb(int damage) => Math.Max(damage - 6, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Effects each turn",
                Prompt = """
                    Write an interface `IStatusEffect` with a method `void Apply(Hero hero)`, and two effects: `Poison`, which takes 4 health, and `Regeneration`, which heals 2. Write a `Hero` made with a health and a maximum health, with `TakeDamage` (never below 0) and `Heal` (never above the maximum).

                    The hero has 30 of 40 health. For two turns, apply poison and then regeneration, and print the health after each turn:

                    ```text
                    Turn 1: 28 health
                    Turn 2: 26 health
                    ```
                    """,
                ExpectedOutput = "Turn 1: 28 health\nTurn 2: 26 health",
                MustContain = ["interface IStatusEffect", "class Poison : IStatusEffect", "class Regeneration : IStatusEffect"],
                MustNotContain = ["28", "26"],
                Hint = "Put both effects in an IStatusEffect[] array. A for loop counts the turns, and a foreach inside it tells each effect to apply itself.",
                Solution = """
                    var hero = new Hero(30, 40);
                    IStatusEffect[] effects = [new Poison(), new Regeneration()];

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        foreach (IStatusEffect effect in effects)
                        {
                            effect.Apply(hero);
                        }

                        Console.WriteLine($"Turn {turn}: {hero.Health} health");
                    }

                    interface IStatusEffect
                    {
                        void Apply(Hero hero);
                    }

                    class Poison : IStatusEffect
                    {
                        public void Apply(Hero hero) => hero.TakeDamage(4);
                    }

                    class Regeneration : IStatusEffect
                    {
                        public void Apply(Hero hero) => hero.Heal(2);
                    }

                    class Hero(int health, int maxHealth)
                    {
                        public int Health { get; private set; } = health;
                        public int MaxHealth { get; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);

                        public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Out of the switch",
                Prompt = """
                    Every new modifier means another arm in this switch. Rebuild it the open-closed way: an interface `IDamageModifier` with `int Modify(int damage)`, the classes `Sharpened` and `Blessed`, and a `DamageCalculator` made with an array of modifiers, with a method `Total(int baseDamage)`. No switch and no modifier names in strings. It still prints:

                    ```text
                    The blow lands for 18.
                    ```
                    """,
                StarterCode = """
                    string[] modifiers = ["sharpened", "blessed"];
                    int total = 6;
                    foreach (string modifier in modifiers)
                    {
                        total = Modify(total, modifier);
                    }

                    Console.WriteLine($"The blow lands for {total}.");

                    int Modify(int damage, string modifier) => modifier switch
                    {
                        "sharpened" => damage + 3,
                        "blessed" => damage * 2,
                        _ => damage,
                    };
                    """,
                ExpectedOutput = "The blow lands for 18.",
                MustContain = ["interface IDamageModifier", "class Sharpened : IDamageModifier", "class Blessed : IDamageModifier", "class DamageCalculator"],
                MustNotContain = ["switch", "\"sharpened\"", "\"blessed\""],
                Hint = "Each arm of the switch becomes a class with its own Modify. The foreach moves into DamageCalculator's Total, over IDamageModifier instead of strings.",
                Solution = """
                    var calculator = new DamageCalculator([new Sharpened(), new Blessed()]);
                    Console.WriteLine($"The blow lands for {calculator.Total(6)}.");

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Blessed : IDamageModifier
                    {
                        public int Modify(int damage) => damage * 2;
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                damage = modifier.Modify(damage);
                            }

                            return damage;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the damage calculator",
                Prompt = """
                    Without looking back, write the damage calculator: an interface `IDamageModifier` with `int Modify(int damage)`, a `DamageCalculator` made with an array of modifiers and a method `Total(int baseDamage)`, and three modifiers: `Sharpened` adds 3, `Blessed` doubles, and `Rusty` takes 2 off but never goes below 1.

                    Use Rusty, Sharpened and Blessed, in that order, for swings of 7 and 1:

                    ```text
                    A swing of 7 lands for 16.
                    A swing of 1 lands for 8.
                    ```
                    """,
                ExpectedOutput = "A swing of 7 lands for 16.\nA swing of 1 lands for 8.",
                MustContain = ["interface IDamageModifier", "class DamageCalculator", "class Rusty : IDamageModifier"],
                MustNotContain = ["16", "for 8"],
                Hint = "Keep the swings in an int array and loop over it, asking the calculator for each total. Rusty's floor is Math.Max(damage - 2, 1).",
                Solution = """
                    var calculator = new DamageCalculator([new Rusty(), new Sharpened(), new Blessed()]);
                    int[] swings = [7, 1];

                    foreach (int swing in swings)
                    {
                        Console.WriteLine($"A swing of {swing} lands for {calculator.Total(swing)}.");
                    }

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Blessed : IDamageModifier
                    {
                        public int Modify(int damage) => damage * 2;
                    }

                    class Rusty : IDamageModifier
                    {
                        public int Modify(int damage) => Math.Max(damage - 2, 1);
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                damage = modifier.Modify(damage);
                            }

                            return damage;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Quest rewards",
                Prompt = """
                    Quests keep inventing new kinds of reward, so give them an open door. Write:

                    - An interface `IReward` with `void Give(Hero hero)`.
                    - Three rewards: `GoldReward` and `XpReward`, each made with an amount, and `ItemReward`, made with an item's name, which prints what the hero receives.
                    - A `Hero` made with a name, with `Gold` and `Xp` (both private set, starting at 0), and the methods `EarnGold` and `GainXp`.
                    - A static class `QuestBoard` with `PayOut(IReward[] rewards, Hero hero)`, which gives every reward in turn.

                    Pay Ayla 25 gold, 120 XP and a Wolf-tooth charm, then print her purse and experience:

                    ```text
                    Ayla receives a Wolf-tooth charm.
                    Ayla: 25 gold, 120 XP
                    ```
                    """,
                ExpectedOutput = "Ayla receives a Wolf-tooth charm.\nAyla: 25 gold, 120 XP",
                MustContain = ["interface IReward", "class GoldReward", "class XpReward", "class ItemReward", ": IReward", "QuestBoard.PayOut("],
                MustNotContain = ["25 gold", "120 XP"],
                Hint = "Each reward class keeps its amount or item from its constructor, and its Give tells the hero what to do: hero.EarnGold(amount), hero.GainXp(amount). PayOut never asks which reward it has.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    IReward[] rewards = [new GoldReward(25), new XpReward(120), new ItemReward("Wolf-tooth charm")];
                    QuestBoard.PayOut(rewards, ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, {ayla.Xp} XP");

                    interface IReward
                    {
                        void Give(Hero hero);
                    }

                    class GoldReward(int amount) : IReward
                    {
                        public void Give(Hero hero) => hero.EarnGold(amount);
                    }

                    class XpReward(int amount) : IReward
                    {
                        public void Give(Hero hero) => hero.GainXp(amount);
                    }

                    class ItemReward(string item) : IReward
                    {
                        public void Give(Hero hero) => Console.WriteLine($"{hero.Name} receives a {item}.");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = 0;
                        public int Xp { get; private set; } = 0;

                        public void EarnGold(int amount) => Gold += amount;

                        public void GainXp(int amount) => Xp += amount;
                    }

                    static class QuestBoard
                    {
                        public static void PayOut(IReward[] rewards, Hero hero)
                        {
                            foreach (IReward reward in rewards)
                            {
                                reward.Give(hero);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No special cases",
                Prompt = """
                    Someone added Rusty the wrong way: its Modify does nothing, and DamageCalculator checks for it with `is` and does Rusty's job itself. Move the rule (take 2 off, never below 1) into Rusty, so DamageCalculator treats every modifier the same. It still prints:

                    ```text
                    The blow lands for 10.
                    ```
                    """,
                StarterCode = """
                    var calculator = new DamageCalculator([new Rusty(), new Sharpened()]);
                    Console.WriteLine($"The blow lands for {calculator.Total(9)}.");

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Rusty : IDamageModifier
                    {
                        public int Modify(int damage) => damage;
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                if (modifier is Rusty)
                                {
                                    damage = Math.Max(damage - 2, 1);
                                }
                                else
                                {
                                    damage = modifier.Modify(damage);
                                }
                            }

                            return damage;
                        }
                    }
                    """,
                ExpectedOutput = "The blow lands for 10.",
                MustContain = ["class Rusty : IDamageModifier"],
                MustNotContain = ["is Rusty"],
                Hint = "Rusty's Modify should hold the rule that's in the if. Then the loop body is one line, the same for every modifier.",
                Solution = """
                    var calculator = new DamageCalculator([new Rusty(), new Sharpened()]);
                    Console.WriteLine($"The blow lands for {calculator.Total(9)}.");

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Sharpened : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 3;
                    }

                    class Rusty : IDamageModifier
                    {
                        public int Modify(int damage) => Math.Max(damage - 2, 1);
                    }

                    class DamageCalculator(IDamageModifier[] modifiers)
                    {
                        public int Total(int baseDamage)
                        {
                            int damage = baseDamage;
                            foreach (IDamageModifier modifier in modifiers)
                            {
                                damage = modifier.Modify(damage);
                            }

                            return damage;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Flames that die down",
                Prompt = """
                    Some effects only last a while. Write an interface `IStatusEffect` with `void Apply(Hero hero)`, and two effects:

                    - `Burning`, made with a number of turns. Each turn it still has, it takes 6 health and uses up one turn. Once its turns run out, it does nothing.
                    - `Poison`, which takes 2 health every turn.

                    Write a `Hero` made with a health, with `TakeDamage` (never below 0). The hero has 50 health and is burning for 2 turns and poisoned. For three turns, apply both effects and print the health after each turn:

                    ```text
                    Turn 1: 42 health
                    Turn 2: 34 health
                    Turn 3: 32 health
                    ```

                    The loop that runs the turns mustn't know which effects it has, or how long any of them lasts.
                    """,
                ExpectedOutput = "Turn 1: 42 health\nTurn 2: 34 health\nTurn 3: 32 health",
                MustContain = ["interface IStatusEffect", "class Burning", ") : IStatusEffect", "class Poison : IStatusEffect"],
                MustNotContain = ["42", "34", "32", "is Burning"],
                Hint = "Burning keeps its own count of turns left in a private field, set from its constructor. Its Apply checks the count first, and returns early once it reaches 0.",
                Solution = """
                    var hero = new Hero(50);
                    IStatusEffect[] effects = [new Burning(2), new Poison()];

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        foreach (IStatusEffect effect in effects)
                        {
                            effect.Apply(hero);
                        }

                        Console.WriteLine($"Turn {turn}: {hero.Health} health");
                    }

                    interface IStatusEffect
                    {
                        void Apply(Hero hero);
                    }

                    class Burning(int turns) : IStatusEffect
                    {
                        private int _turnsLeft = turns;

                        public void Apply(Hero hero)
                        {
                            if (_turnsLeft == 0)
                            {
                                return;
                            }

                            hero.TakeDamage(6);
                            _turnsLeft--;
                        }
                    }

                    class Poison : IStatusEffect
                    {
                        public void Apply(Hero hero) => hero.TakeDamage(2);
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.2.d1",
                Prompt = """
                    A new modifier was added, but the program won't build: **CS1503**, Argument 1: cannot convert from 'Poisoned' to 'IDamageModifier'. Fix it so it prints:

                    ```text
                    The blow lands for 14.
                    ```
                    """,
                BrokenCode = """
                    int total = Apply(new Poisoned(), 10);
                    Console.WriteLine($"The blow lands for {total}.");

                    int Apply(IDamageModifier modifier, int damage) => modifier.Modify(damage);

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Poisoned
                    {
                        public int Modify(int damage) => damage + 4;
                    }
                    """,
                ExpectedOutput = "The blow lands for 14.",
                Hint = "Having a Modify method isn't enough. A class only counts as an IDamageModifier when its first line says so.",
                Solution = """
                    int total = Apply(new Poisoned(), 10);
                    Console.WriteLine($"The blow lands for {total}.");

                    int Apply(IDamageModifier modifier, int damage) => modifier.Modify(damage);

                    interface IDamageModifier
                    {
                        int Modify(int damage);
                    }

                    class Poisoned : IDamageModifier
                    {
                        public int Modify(int damage) => damage + 4;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the open-closed principle say?",
                null,
                ["Add features by adding code, not by changing code that already works", "Make every member public, so classes are open to everyone", "Mark a class sealed once it works", "Every method should open and close what it uses"],
                0,
                "Open for extension, closed for modification: new behaviour arrives as new classes, and the code that uses them stays as it was."),
            new QuizQuestion(
                "A designer invents a new damage modifier. With this lesson's design, what has to change?",
                null,
                ["A new class, and the one line that lists which modifiers apply", "DamageCalculator and every modifier class", "Only DamageCalculator", "Nothing: the calculator finds new classes by itself"],
                0,
                "The new rule lives in its own class. Something still has to say it applies, and that's the list, the one place kinds are chosen."),
            new QuizQuestion(
                "Why does a switch on modifier names get risky as the game grows?",
                null,
                ["Every new modifier means editing it, and a misspelt name falls silently to the _ arm", "Switches are slower than classes", "A switch can only have ten arms", "C# doesn't allow strings in a switch"],
                0,
                "Editing working code can break it, and the compiler can't tell \"blesed\" is a mistake. A class per kind turns both problems into compiler checks."),
            new QuizQuestion(
                "Which of these most needs an open door?",
                null,
                ["Kinds of status effect, which the designers keep adding", "The number of days in a week", "The game's name on the title screen", "How a for loop counts"],
                0,
                "Doors belong where things keep being added. The others never grow, so plain code is right for them."),
            new QuizQuestion(
                "Should every class be open to every possible change?",
                null,
                ["No: leave doors where things keep growing, and keep the rest plain until a change shows the need", "Yes: give every class an interface", "Yes: make every method virtual", "No: interfaces should be avoided"],
                0,
                "Doors cost reading time. Put them where you expect change, and add one when the same method needs editing for a second new kind."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.2.c1", "What is the open-closed principle?", "Add features by adding code, not by changing code that already works: open for extension, closed for modification."),
            new RecapCard("2.19.2.c2", "How does an interface leave a door open?", "Code written against the interface works with any class that implements it, so a new kind is a new class and the code that uses it doesn't change."),
            new RecapCard("2.19.2.c3", "Where should you leave doors open?", "Where things keep being added, such as items, effects, spells and monsters. Keep the rest plain until a change shows you need one."),
        ],
    };

    private static LessonContent SubstitutingADerivedClass() => new()
    {
        LessonId = "2.19.3",
        Concept = """
            Polymorphism, from unit 2.9, lets a Door variable hold any kind of door, so code written for doors works with kinds of door that don't even exist yet. That only works if every kind of door behaves like a door.

            The **Liskov substitution principle** says so: a derived class must work anywhere its base class does, without surprises. Code written for the base class should keep working, unchanged, whatever derived object it's handed.

            Here's how it goes wrong. The dungeon code opens a door and walks the hero through. Then someone adds a jammed door, derived from Door, whose Open does nothing. Nothing in the dungeon code changed, and yet the hero now walks through a closed door.

            Think of an understudy in a play. When the lead actor is ill, the understudy steps in and the play goes on: the same lines, the same cues. An understudy who won't sing in a musical isn't a stand-in, whatever it says in the programme.

            **A door that breaks the promise:**

            ```
            Door[] doors = [new Door("oak door"), new JammedDoor("iron door")];

            foreach (Door door in doors)
            {
                door.Open();
                Console.WriteLine($"You step through the {door.Name}. Is it open? {door.IsOpen}");
            }

            class Door(string name)
            {
                public string Name { get; } = name;
                public bool IsOpen { get; protected set; } = false;

                public virtual void Open() => IsOpen = true;
            }

            class JammedDoor(string name) : Door(name)
            {
                public override void Open()
                {
                }
            }
            ```

            ```text
            You step through the oak door. Is it open? True
            You step through the iron door. Is it open? False
            ```

            **Piece by piece:**

            - The loop is written for Door. It relies on what Open promises: afterwards, the door is open.
            - As far as the compiler can tell, JammedDoor is a fine Door: it inherits, it overrides, it builds. But its Open breaks the promise.
            - Nothing points at the bug. The surprise turns up in the loop, code that never mentions JammedDoor at all.

            **What a base class promises.** Everything that code using it relies on:

            1. What each member does: Open opens.
            2. What it accepts: if the base takes any amount of damage, a derived class can't refuse some.
            3. What it gives back: if a price is never below 0, no derived class gives back -5.
            4. Its invariants, from lesson 2.2.3: if health never goes below 0 in the base, it never does in a derived class either.

            A derived class can do more: add members, or print a creak as the door opens. It can't do less, and it can't do something else.

            **Three ways to fix it:**

            1. Keep the promise. A jammed door can still open, with effort: it prints a line about the struggle, then does what every door does.
            2. If it can't keep the promise, it isn't that kind of thing. A door painted on a wall isn't a Door: give it a class of its own, as lesson 2.8.10's first question asks.
            3. If some doors really can stay shut, the base class must say so, so every caller is ready. Make it `bool TryOpen()`, which gives back whether it opened, like int.TryParse in lesson 1.4.8. Then a door that stays shut keeps the promise.

            The first fix, in JammedDoor:

            ```
            public override void Open()
            {
                Console.WriteLine("The door sticks. You shoulder it open.");
                base.Open();
            }
            ```

            **The test.** Read the code that uses the base type and ask: would it work, unchanged, with every derived class? If you find yourself writing `if (door is JammedDoor)` in code meant for any door, the family breaks the principle.

            **The compiler checks the shape, not the behaviour.** An override must have the same parameters as the method it replaces, a return type that fits, and it can't be less public. That's the part of the promise the compiler can see. What the method does is up to you.

            **The rules:**

            1. A derived class does what the base promises, accepts what it accepts and keeps its invariants.
            2. It may add, but never take away.
            3. If it can't keep the promise, don't inherit.
            4. If some objects can fail, put the failure into the base's promise, such as a bool that says whether it worked.
            5. Code written for the base type never needs to check for derived types.

            **Common mistakes:**

            - An override that does nothing, or the opposite of what its name says.
            - Patching the surprise from outside, with type checks everywhere the family is used.
            - Making an override less public: `protected override void Open()` is **CS0507**, 'JammedDoor.Open()': cannot change access modifiers when overriding 'public' inherited member 'Door.Open()'.
            - Changing the return type: `public override bool Open()` is **CS0508**, 'JammedDoor.Open()': return type must be 'void' to match overridden member 'Door.Open()'.
            """,
        UnderTheHood = """
            The principle is named after Barbara Liskov, a computer scientist who described it in a talk in 1987. She later wrote it down precisely with Jeannette Wing. It's the L in SOLID.

            It applies to interfaces as much as to base classes. A class that implements IOpenable promises to open, and every method that takes an IOpenable relies on that.

            The compiler can't check it, because it would need to know what "open" means. It checks names and types; the meaning lives in your head, in the code that relies on it, and, at best, in the base class's doc comment from lesson 1.18.7. Writing the promise there, such as "Opens the door. Afterwards, IsOpen is true.", tells everyone who writes a derived class exactly what to keep.

            .NET uses the third fix. Stream, the base of .NET's streams that lesson 2.10.5 mentioned, has properties called CanRead, CanWrite and CanSeek. Some streams can't jump about inside their data, so the base class says that up front, and code checks CanSeek before it tries. Failing is part of the promise, so no stream surprises anyone.
            """,
        Examples =
        [
            new WorkedExample(
                "The door that won't open",
                """
                Door[] doors = [new Door("oak door"), new JammedDoor("iron door")];

                foreach (Door door in doors)
                {
                    door.Open();
                    Console.WriteLine($"You step through the {door.Name}. Is it open? {door.IsOpen}");
                }

                class Door(string name)
                {
                    public string Name { get; } = name;
                    public bool IsOpen { get; protected set; } = false;

                    public virtual void Open() => IsOpen = true;
                }

                class JammedDoor(string name) : Door(name)
                {
                    public override void Open()
                    {
                    }
                }
                """,
                """
                This prints:

                ```text
                You step through the oak door. Is it open? True
                You step through the iron door. Is it open? False
                ```

                The loop treats every door the same: open it, step through. For the oak door, Door's own Open runs and sets IsOpen. For the iron door, JammedDoor's empty override runs instead, so IsOpen stays false, and the hero walks through a closed door.

                The program builds and runs without a single warning. Breaking the principle is a bug the compiler can't see.

                **Try this:** add a third door, a plain `new Door("cellar door")`, to the array. Only the jammed one surprises.
                """),
            new WorkedExample(
                "Keeping the promise",
                """
                Door[] doors = [new Door("oak door"), new JammedDoor("iron door")];

                foreach (Door door in doors)
                {
                    door.Open();
                    Console.WriteLine($"You step through the {door.Name}. Is it open? {door.IsOpen}");
                }

                class Door(string name)
                {
                    public string Name { get; } = name;
                    public bool IsOpen { get; protected set; } = false;

                    public virtual void Open() => IsOpen = true;
                }

                class JammedDoor(string name) : Door(name)
                {
                    public override void Open()
                    {
                        Console.WriteLine($"The {Name} sticks. You shoulder it open.");
                        base.Open();
                    }
                }
                """,
                """
                This prints:

                ```text
                You step through the oak door. Is it open? True
                The iron door sticks. You shoulder it open.
                You step through the iron door. Is it open? True
                ```

                JammedDoor now does more than a plain door, a line about the struggle, and then does everything a door promises, by calling `base.Open()` from lesson 2.8.6. The loop didn't change, and now it's right for both doors.

                Adding is allowed. Taking away isn't.

                **Try this:** remove the `base.Open();` line, run it, and watch the promise break again.
                """),
            new WorkedExample(
                "An honest promise",
                """
                Chest[] chests = [new Chest("oak chest"), new LockedChest("iron chest")];

                foreach (Chest chest in chests)
                {
                    if (chest.TryOpen())
                    {
                        Console.WriteLine($"You open the {chest.Name}.");
                    }
                    else
                    {
                        Console.WriteLine($"The {chest.Name} won't open.");
                    }
                }

                class Chest(string name)
                {
                    public string Name { get; } = name;

                    // Opens the chest if it can, and gives back whether it did.
                    public virtual bool TryOpen() => true;
                }

                class LockedChest(string name) : Chest(name)
                {
                    public override bool TryOpen() => false;
                }
                """,
                """
                This prints:

                ```text
                You open the oak chest.
                The iron chest won't open.
                ```

                Here, failing is part of the promise: TryOpen gives back whether it opened, and the comment above it says so. The loop is ready for either answer, so a locked chest surprises nobody, and the loop never has to ask what kind of chest it has.

                **Try this:** add a `Mimic` chest whose TryOpen prints `The chest bites!` and gives back false. The loop still doesn't change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Potion[] potions = [new Potion(), new BitterPotion()];

                foreach (Potion potion in potions)
                {
                    int after = potion.Heal(40);
                    Console.WriteLine(after > 40 ? "Better" : "Worse");
                }

                class Potion
                {
                    // Heals some health. Never makes health lower.
                    public virtual int Heal(int health) => health + 20;
                }

                class BitterPotion : Potion
                {
                    public override int Heal(int health) => health - 5;
                }
                """,
                "What does this print?",
                ["Better, then Worse", "Better, then Better", "Worse, then Worse", "Error CS0508: Heal must give back the same value"],
                0,
                "BitterPotion builds, but it breaks Potion's promise that healing never makes health lower. Code that drinks a potion when health is low now makes things worse."),
            new PredictQuestion(
                """
                class Door
                {
                    public bool IsOpen { get; protected set; } = false;

                    public virtual void Open() => IsOpen = true;
                }

                class JammedDoor : Door
                {
                    protected override void Open() => IsOpen = true;
                }
                """,
                "What does the compiler say?",
                ["Error CS0507: an override can't change public to protected", "Nothing: the family can still use it", "Error CS0506: Open isn't virtual", "Warning CS0108: Open hides Door.Open"],
                0,
                "Code holding a Door may call Open, so every override must stay as public as the original. This part of the promise the compiler can check."),
            new PredictQuestion(
                """
                Bag bag = new Quiver();
                Console.WriteLine(bag.TryAdd("arrow"));
                Console.WriteLine(bag.TryAdd("apple"));

                class Bag
                {
                    // Adds the item and gives back true, or gives back false if it can't.
                    public virtual bool TryAdd(string item) => true;
                }

                class Quiver : Bag
                {
                    public override bool TryAdd(string item) => item == "arrow";
                }
                """,
                "What does this print, and does Quiver keep Bag's promise?",
                ["True, then False, and it keeps the promise", "True, then False, and it breaks the promise", "True, then True", "False, then False"],
                0,
                "Bag's promise already says TryAdd may give back false, so every caller checks. A quiver that refuses apples is a surprise to nobody."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Shoulder it open",
                Prompt = """
                    JammedDoor breaks Door's promise: after Open, the door is still shut. Fix JammedDoor's Open so it prints a line about the struggle and then really opens the door. Don't change Door or the loop. It should print:

                    ```text
                    You step through the oak door. Is it open? True
                    The iron door sticks. You shoulder it open.
                    You step through the iron door. Is it open? True
                    ```
                    """,
                StarterCode = """
                    Door[] doors = [new Door("oak door"), new JammedDoor("iron door")];

                    foreach (Door door in doors)
                    {
                        door.Open();
                        Console.WriteLine($"You step through the {door.Name}. Is it open? {door.IsOpen}");
                    }

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class JammedDoor(string name) : Door(name)
                    {
                        public override void Open()
                        {
                        }
                    }
                    """,
                ExpectedOutput = "You step through the oak door. Is it open? True\nThe iron door sticks. You shoulder it open.\nYou step through the iron door. Is it open? True",
                MustContain = ["override void Open()"],
                MustNotContain = ["is JammedDoor"],
                Hint = "Print the line with Name, then let the base class do what every door does: base.Open().",
                Solution = """
                    Door[] doors = [new Door("oak door"), new JammedDoor("iron door")];

                    foreach (Door door in doors)
                    {
                        door.Open();
                        Console.WriteLine($"You step through the {door.Name}. Is it open? {door.IsOpen}");
                    }

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class JammedDoor(string name) : Door(name)
                    {
                        public override void Open()
                        {
                            Console.WriteLine($"The {Name} sticks. You shoulder it open.");
                            base.Open();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Potions that keep their promise",
                Prompt = """
                    Write a class `Potion` with a virtual property `Name`, which is `Potion`, and a virtual method `int Heal(int health, int maxHealth)` that adds 30 but never goes above the maximum. Then write `GreaterPotion`, derived from Potion, whose Name is `Greater potion` and whose Heal adds 60, keeping the same promise: never above the maximum.

                    Loop over both potions in a `Potion[]`, healing from 50 of 100:

                    ```text
                    Potion: 80/100
                    Greater potion: 100/100
                    ```
                    """,
                ExpectedOutput = "Potion: 80/100\nGreater potion: 100/100",
                MustContain = ["class GreaterPotion : Potion", "override int Heal(", "Potion[]"],
                MustNotContain = ["80/100", "100/100"],
                Hint = "A virtual property can be written public virtual string Name => \"Potion\"; and overridden the same way. Math.Min(health + 60, maxHealth) keeps the promise.",
                Solution = """
                    Potion[] potions = [new Potion(), new GreaterPotion()];

                    foreach (Potion potion in potions)
                    {
                        Console.WriteLine($"{potion.Name}: {potion.Heal(50, 100)}/100");
                    }

                    class Potion
                    {
                        public virtual string Name => "Potion";

                        public virtual int Heal(int health, int maxHealth) => Math.Min(health + 30, maxHealth);
                    }

                    class GreaterPotion : Potion
                    {
                        public override string Name => "Greater potion";

                        public override int Heal(int health, int maxHealth) => Math.Min(health + 60, maxHealth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e3",
                Tier = ExerciseTier.Core,
                Title = "An honest door",
                Prompt = """
                    Some doors stay shut, so make the promise honest. Write a class `Door`, made with a name, with a virtual method `bool TryOpen()` that gives back true. Then write `BarredDoor`, derived from Door, whose TryOpen gives back false.

                    Loop over an oak door and a barred door in a `Door[]`, and print what happens using what TryOpen gives back, without checking which kind of door it is:

                    ```text
                    The oak door opens.
                    The barred door stays shut.
                    ```
                    """,
                ExpectedOutput = "The oak door opens.\nThe barred door stays shut.",
                MustContain = ["virtual bool TryOpen()", "override bool TryOpen()", "Door[]"],
                MustNotContain = ["is BarredDoor", "oak door opens", "barred door stays"],
                Hint = "if (door.TryOpen()) chooses between the two lines. Build each line from door.Name.",
                Solution = """
                    Door[] doors = [new Door("oak door"), new BarredDoor("barred door")];

                    foreach (Door door in doors)
                    {
                        if (door.TryOpen())
                        {
                            Console.WriteLine($"The {door.Name} opens.");
                        }
                        else
                        {
                            Console.WriteLine($"The {door.Name} stays shut.");
                        }
                    }

                    class Door(string name)
                    {
                        public string Name { get; } = name;

                        public virtual bool TryOpen() => true;
                    }

                    class BarredDoor(string name) : Door(name)
                    {
                        public override bool TryOpen() => false;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e4",
                Tier = ExerciseTier.Core,
                Title = "No checks needed",
                Prompt = """
                    Weapon promises that Damage is never below 0, but TrainingSword gives back -3, which would heal the target. So the loop patches it with a type check. Make TrainingSword keep the promise, then take the check out of the loop. It still prints:

                    ```text
                    Iron sword: 9 damage
                    Wooden sword: 0 damage
                    ```
                    """,
                StarterCode = """
                    Weapon[] rack = [new Weapon("Iron sword", 9), new TrainingSword()];

                    foreach (Weapon weapon in rack)
                    {
                        int damage = weapon.Damage;
                        if (weapon is TrainingSword)
                        {
                            damage = 0;
                        }

                        Console.WriteLine($"{weapon.Name}: {damage} damage");
                    }

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public virtual int Damage { get; } = damage;
                    }

                    class TrainingSword : Weapon
                    {
                        public TrainingSword() : base("Wooden sword", 0)
                        {
                        }

                        public override int Damage => -3;
                    }
                    """,
                ExpectedOutput = "Iron sword: 9 damage\nWooden sword: 0 damage",
                MustContain = ["class TrainingSword : Weapon"],
                MustNotContain = ["is TrainingSword", "-3"],
                Hint = "TrainingSword already passes 0 to the base constructor. Without its override, Damage is that 0. Once nothing overrides Damage, it needn't be virtual either.",
                Solution = """
                    Weapon[] rack = [new Weapon("Iron sword", 9), new TrainingSword()];

                    foreach (Weapon weapon in rack)
                    {
                        Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                    }

                    class Weapon(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }

                    class TrainingSword : Weapon
                    {
                        public TrainingSword() : base("Wooden sword", 0)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a door that sticks",
                Prompt = """
                    Without looking back, write a class `Door`, made with a name, with a property `IsOpen` (protected set, starting false) and a virtual method `Open` that opens it. Then write `JammedDoor`, derived from Door, whose Open prints a line and then really opens the door.

                    Loop over a garden gate (a plain Door) and a cellar door (a JammedDoor) in a `Door[]`, opening each and printing whether it's open:

                    ```text
                    The garden gate is open: True
                    The cellar door sticks. You kick it open.
                    The cellar door is open: True
                    ```
                    """,
                ExpectedOutput = "The garden gate is open: True\nThe cellar door sticks. You kick it open.\nThe cellar door is open: True",
                MustContain = [": Door", "override void Open()", "base.Open()"],
                MustNotContain = ["is JammedDoor", "open: True"],
                Hint = "The loop prints $\"The {door.Name} is open: {door.IsOpen}\". JammedDoor's Open prints its line with Name, then calls base.Open().",
                Solution = """
                    Door[] doors = [new Door("garden gate"), new JammedDoor("cellar door")];

                    foreach (Door door in doors)
                    {
                        door.Open();
                        Console.WriteLine($"The {door.Name} is open: {door.IsOpen}");
                    }

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class JammedDoor(string name) : Door(name)
                    {
                        public override void Open()
                        {
                            Console.WriteLine($"The {Name} sticks. You kick it open.");
                            base.Open();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A quiver that may refuse",
                Prompt = """
                    Write a class `Bag`, made with a number of slots, with a virtual method `bool TryAdd(string item)`. Its promise: it adds the item and gives back true, or gives back false if it can't, here because every slot is used. Then write `Quiver`, derived from Bag, that only takes arrows: anything else is refused, and an arrow still needs a free slot.

                    Keep a 2-slot quiver in a variable of type Bag, `Bag quiver = new Quiver(2);`, and try to pack these, in order: arrow, apple, arrow, arrow.

                    ```text
                    arrow: packed
                    apple: left behind
                    arrow: packed
                    arrow: left behind
                    ```
                    """,
                ExpectedOutput = "arrow: packed\napple: left behind\narrow: packed\narrow: left behind",
                MustContain = ["Bag quiver = new Quiver(", "override bool TryAdd(", "base.TryAdd("],
                MustNotContain = ["is Quiver"],
                Hint = "Bag counts the slots it has used in a private field. Quiver's TryAdd can be one line: item == \"arrow\" && base.TryAdd(item). Because of &&, an apple never takes a slot.",
                Solution = """
                    Bag quiver = new Quiver(2);
                    string[] found = ["arrow", "apple", "arrow", "arrow"];

                    foreach (string item in found)
                    {
                        string result = quiver.TryAdd(item) ? "packed" : "left behind";
                        Console.WriteLine($"{item}: {result}");
                    }

                    class Bag(int slots)
                    {
                        private int _used = 0;

                        public virtual bool TryAdd(string item)
                        {
                            if (_used == slots)
                            {
                                return false;
                            }

                            _used++;
                            return true;
                        }
                    }

                    class Quiver(int slots) : Bag(slots)
                    {
                        public override bool TryAdd(string item) => item == "arrow" && base.TryAdd(item);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A door that isn't one",
                Prompt = """
                    PaintedDoor can never open, so it can never keep Door's promise, and the hero walks straight into a wall. It isn't a kind of door at all. Make PaintedDoor a class of its own, not derived from Door, with a method `Look()` that describes it. Take it out of the array, and look at it after the loop:

                    ```text
                    You step through the oak door.
                    On the wall: a painted door. It's only paint.
                    ```
                    """,
                StarterCode = """
                    Door[] doors = [new Door("oak door"), new PaintedDoor("painted door")];

                    foreach (Door door in doors)
                    {
                        door.Open();
                        Console.WriteLine($"You step through the {door.Name}.");
                    }

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class PaintedDoor(string name) : Door(name)
                    {
                        public override void Open() => Console.WriteLine("It's only paint.");
                    }
                    """,
                ExpectedOutput = "You step through the oak door.\nOn the wall: a painted door. It's only paint.",
                MustContain = ["Look()"],
                MustNotContain = ["PaintedDoor(string name) : Door", "class PaintedDoor : Door"],
                Hint = "PaintedDoor keeps its name from its primary constructor and needs nothing from Door. The array then holds just the oak door.",
                Solution = """
                    Door[] doors = [new Door("oak door")];

                    foreach (Door door in doors)
                    {
                        door.Open();
                        Console.WriteLine($"You step through the {door.Name}.");
                    }

                    var painting = new PaintedDoor("painted door");
                    painting.Look();

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class PaintedDoor(string name)
                    {
                        public void Look() => Console.WriteLine($"On the wall: a {name}. It's only paint.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Armour that never heals",
                Prompt = """
                    Write a class `Monster`, made with a name and a health, with a virtual method `TakeDamage(int amount)`. Its promise: health never goes up, and never below 0. Then write `Skeleton`, derived from Monster, always called Skeleton with 30 health, whose armour takes 3 off every hit. A hit smaller than the armour does nothing: it must never heal the skeleton.

                    Hit a grey wolf (30 health) and a skeleton with 2 and then 10, using a `Monster[]`, and print each hit:

                    ```text
                    Grey wolf is hit for 2: 28 left
                    Grey wolf is hit for 10: 18 left
                    Skeleton is hit for 2: 30 left
                    Skeleton is hit for 10: 23 left
                    ```
                    """,
                ExpectedOutput = "Grey wolf is hit for 2: 28 left\nGrey wolf is hit for 10: 18 left\nSkeleton is hit for 2: 30 left\nSkeleton is hit for 10: 23 left",
                MustContain = [": Monster", "base.TakeDamage(", "Monster[]"],
                MustNotContain = ["is Skeleton", "28 left", "23 left"],
                Hint = "Skeleton's override works out what gets through the armour, Math.Max(amount - 3, 0), and passes that to base.TakeDamage. Without the Math.Max, a hit of 2 would pass -1, and taking -1 damage adds 1 health.",
                Solution = """
                    Monster[] monsters = [new Monster("Grey wolf", 30), new Skeleton()];
                    int[] hits = [2, 10];

                    foreach (Monster monster in monsters)
                    {
                        foreach (int hit in hits)
                        {
                            monster.TakeDamage(hit);
                            Console.WriteLine($"{monster.Name} is hit for {hit}: {monster.Health} left");
                        }
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        // Takes the damage. Health never goes up, and never below 0.
                        public virtual void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Skeleton : Monster
                    {
                        private const int Armour = 3;

                        public Skeleton() : base("Skeleton", 30)
                        {
                        }

                        public override void TakeDamage(int amount) => base.TakeDamage(Math.Max(amount - Armour, 0));
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.3.d1",
                Prompt = """
                    The skeleton's armour breaks Monster's promise: a small hit heals it. It should print:

                    ```text
                    Skeleton is hit for 2: 30 left
                    Skeleton is hit for 10: 23 left
                    ```
                    """,
                BrokenCode = """
                    Monster skeleton = new Skeleton();
                    int[] hits = [2, 10];

                    foreach (int hit in hits)
                    {
                        skeleton.TakeDamage(hit);
                        Console.WriteLine($"{skeleton.Name} is hit for {hit}: {skeleton.Health} left");
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        // Takes the damage. Health never goes up, and never below 0.
                        public virtual void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Skeleton : Monster
                    {
                        private const int Armour = 3;

                        public Skeleton() : base("Skeleton", 30)
                        {
                        }

                        public override void TakeDamage(int amount) => base.TakeDamage(amount - Armour);
                    }
                    """,
                ExpectedOutput = "Skeleton is hit for 2: 30 left\nSkeleton is hit for 10: 23 left",
                Hint = "Trace the first hit: 2 - 3 is -1, and taking -1 damage adds 1. What should get through the armour when the hit is smaller than it?",
                Solution = """
                    Monster skeleton = new Skeleton();
                    int[] hits = [2, 10];

                    foreach (int hit in hits)
                    {
                        skeleton.TakeDamage(hit);
                        Console.WriteLine($"{skeleton.Name} is hit for {hit}: {skeleton.Health} left");
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        // Takes the damage. Health never goes up, and never below 0.
                        public virtual void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Skeleton : Monster
                    {
                        private const int Armour = 3;

                        public Skeleton() : base("Skeleton", 30)
                        {
                        }

                        public override void TakeDamage(int amount) => base.TakeDamage(Math.Max(amount - Armour, 0));
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.3.d2",
                Prompt = """
                    This won't build: **CS0507**, 'JammedDoor.Open()': cannot change access modifiers when overriding 'public' inherited member 'Door.Open()'. Fix it so it prints:

                    ```text
                    The iron door sticks. You shoulder it open.
                    Is it open? True
                    ```
                    """,
                BrokenCode = """
                    Door door = new JammedDoor("iron door");
                    door.Open();
                    Console.WriteLine($"Is it open? {door.IsOpen}");

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class JammedDoor(string name) : Door(name)
                    {
                        protected override void Open()
                        {
                            Console.WriteLine($"The {Name} sticks. You shoulder it open.");
                            base.Open();
                        }
                    }
                    """,
                ExpectedOutput = "The iron door sticks. You shoulder it open.\nIs it open? True",
                Hint = "Code holding a Door can call Open, so every override must be as public as Door's.",
                Solution = """
                    Door door = new JammedDoor("iron door");
                    door.Open();
                    Console.WriteLine($"Is it open? {door.IsOpen}");

                    class Door(string name)
                    {
                        public string Name { get; } = name;
                        public bool IsOpen { get; protected set; } = false;

                        public virtual void Open() => IsOpen = true;
                    }

                    class JammedDoor(string name) : Door(name)
                    {
                        public override void Open()
                        {
                            Console.WriteLine($"The {Name} sticks. You shoulder it open.");
                            base.Open();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the Liskov substitution principle say?",
                null,
                ["A derived class must work anywhere its base class does, without surprises", "A derived class must override every method of its base class", "A base class can always be replaced by an interface", "A derived object can't be kept in a base-class variable"],
                0,
                "Code written for the base class relies on its promise. Every derived class has to keep it, so that code works unchanged."),
            new QuizQuestion(
                "A JammedDoor's Open does nothing, so the hero walks through a closed door. What does the compiler say?",
                null,
                ["Nothing: it checks names and types, not what a method does", "Error CS0507", "Error CS0534", "A warning that Open is empty"],
                0,
                "The override has the right shape, so it builds. Keeping the promise is up to you."),
            new QuizQuestion(
                "Some doors really can stay shut. What's the honest fix?",
                null,
                ["Make the base's promise say so: a TryOpen that gives back whether it opened, which every caller checks", "Check for each kind of door with is, wherever doors are opened", "Leave Open empty in the doors that stay shut", "Make Open private in those doors"],
                0,
                "If failing is part of the promise, a door that fails keeps it. Type checks spread the problem into every caller instead."),
            new QuizQuestion(
                "A skeleton's armour takes 3 off each hit. Which override keeps the promise that a hit never heals?",
                null,
                ["base.TakeDamage(Math.Max(amount - 3, 0))", "base.TakeDamage(amount - 3)", "base.TakeDamage(amount + 3)", "An empty override, so hits do nothing"],
                0,
                "amount - 3 goes below 0 for small hits, and negative damage heals. Math.Max stops it at 0. An empty override breaks the promise the other way: the skeleton could never be hurt."),
            new QuizQuestion(
                "What can a derived class do and still keep its base's promise?",
                null,
                ["Add members, or do extra work such as printing a line, as long as the base's job still gets done", "Refuse some values the base accepts", "Give back values the base promised never to give", "Skip the job when it can't do it"],
                0,
                "Adding is fine. Doing less, refusing more or breaking an invariant surprises the code that relies on the base."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.3.c1", "What is the Liskov substitution principle?", "A derived class must work anywhere its base class does, without surprises."),
            new RecapCard("2.19.3.c2", "What does a base class promise?", "What each member does, what it accepts, what it gives back, and the invariants it keeps. Every derived class must keep all of it."),
            new RecapCard("2.19.3.c3", "What's a sign that a family breaks the principle?", "Code written for the base type has to check for a derived type, such as if (door is JammedDoor)."),
            new RecapCard("2.19.3.c4", "What if some derived objects really can't do the job?", "Put failure into the base's promise, such as bool TryOpen(), or don't inherit at all."),
        ],
    };

    private static LessonContent InterfaceSegregation() => new()
    {
        LessonId = "2.19.4",
        Concept = """
            Lesson 2.10.8 split one big interface into small, focused ones, so a rock never has to pretend it can talk. That idea is the I in SOLID: the **interface segregation principle**. It says small interfaces beat big ones, so no class has to implement what it doesn't need. To segregate is to keep apart.

            This lesson looks at the other side: the code that uses an interface. The principle also means no code should depend on members it doesn't use. So shape each interface around the code that needs it.

            Here's why. The hero is one big class: a name, gold, health, a bag, a level. A shop only needs to take payment, and a trap only needs to hurt. If Sell asks for a Hero, the shop can do anything to a hero: hurt her by mistake, or come to rely on how her levels work. And only heroes can shop, so a companion with her own purse can't buy a thing.

            Think of the keys at an inn. You're given the key to your own room, not the innkeeper's master key, and the stable lad gets the stable key. Each key opens what its holder needs, and nothing more.

            **One hero, two small views:**

            ```
            var ayla = new Hero("Ayla", 50);
            var shop = new Shop();
            var trap = new Trap();

            shop.Sell("rope", 3, ayla);
            trap.Spring(ayla);
            Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, {ayla.Health} health");

            interface IPayer
            {
                bool TryPay(int amount);
            }

            interface IDamageable
            {
                void TakeDamage(int amount);
            }

            class Shop
            {
                public void Sell(string item, int price, IPayer buyer)
                {
                    if (buyer.TryPay(price))
                    {
                        Console.WriteLine($"Sold: {item} for {price} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"You can't afford the {item}.");
                    }
                }
            }

            class Trap
            {
                public void Spring(IDamageable victim)
                {
                    Console.WriteLine("A dart flies from the wall!");
                    victim.TakeDamage(12);
                }
            }

            class Hero(string name, int gold) : IPayer, IDamageable
            {
                public string Name { get; } = name;
                public int Gold { get; private set; } = gold;
                public int Health { get; private set; } = 100;

                public bool TryPay(int amount)
                {
                    if (amount > Gold)
                    {
                        return false;
                    }

                    Gold -= amount;
                    return true;
                }

                public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
            }
            ```

            ```text
            Sold: rope for 3 gold.
            A dart flies from the wall!
            Ayla: 47 gold, 88 health
            ```

            **Piece by piece:**

            - IPayer is shaped around the shop: the one thing a shop needs from a buyer. IDamageable is shaped around the trap.
            - Hero implements both. It's still one object; each piece of code sees it through the interface it asked for.
            - Inside Sell, the buyer can only pay. `buyer.TakeDamage(5)` there wouldn't compile, so the shop can't hurt anyone, even by mistake.
            - Anything that can pay can shop: a companion, a guild's account. Shop never needs to change for them.

            **Name it for the need.** Name each interface for what its user needs, such as IPayer, IDamageable or INamed, not after the class that happens to implement it. An IHero tends to grow until it lists everything a hero does, and then every piece of code that uses it depends on all of it.

            **Splitting one that's already in use.** When lots of code uses a big interface, split it without breaking anything. Make the small interfaces, then turn the big one into a name for them all, as lesson 2.10.8 showed: `interface IHero : IPayer, IDamageable { }`. The old code still works. Then move each user across to the small interface it needs, one at a time.

            **The rules:**

            1. Shape each interface around what one kind of user needs.
            2. Name it for that need.
            3. A class implements as many as it can keep, and each user sees only its own.
            4. A method asks for the smallest interface that has what it uses.
            5. To split a big interface that's in use, first make it a combination of the small ones.

            **Common mistakes:**

            - Asking for the class when an interface would do, as in `Sell(string item, int price, Hero buyer)`. It compiles, and that's the trouble: the shop now depends on all of Hero.
            - Using a member the small interface doesn't have: `buyer.TakeDamage(5)` inside Sell is **CS1061**, 'IPayer' does not contain a definition for 'TakeDamage'.
            - Forgetting to name the interface on the class: passing the hero to Sell is then **CS1503**, Argument 3: cannot convert from 'Hero' to 'IPayer'.
            - Splitting too far. Members that are always used together, such as a door's Open and Close, belong in one interface.
            """,
        UnderTheHood = """
            Seeing an object through an interface doesn't copy it or change it, as lesson 2.10.4 showed. Inside Sell, `buyer` and the `ayla` at the top refer to the very same object; the interface only decides which of its members the shop is allowed to use.

            Code holding an IPayer could still write `if (buyer is Hero hero)` and reach the whole hero. The compiler allows it. It's a back door that undoes the design, and it quietly breaks the day a companion pays instead.

            Small views keep changes small. When Hero changes how levelling works, Shop isn't affected, because it never depended on levelling in the first place. In a big project, that means fewer files to check after every change, and, in Part 4, smaller stand-ins when you test: a pretend IPayer is a few lines, while a pretend Hero would need everything a hero has.

            .NET does the same with collections. Unit 3.4 shows read-only interfaces that let code look at a collection without being able to change it, a smaller view for code that only needs to read.
            """,
        Examples =
        [
            new WorkedExample(
                "One hero, two small views",
                """
                var ayla = new Hero("Ayla", 50);
                var shop = new Shop();
                var trap = new Trap();

                shop.Sell("rope", 3, ayla);
                trap.Spring(ayla);
                Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, {ayla.Health} health");

                interface IPayer
                {
                    bool TryPay(int amount);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                class Shop
                {
                    public void Sell(string item, int price, IPayer buyer)
                    {
                        if (buyer.TryPay(price))
                        {
                            Console.WriteLine($"Sold: {item} for {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"You can't afford the {item}.");
                        }
                    }
                }

                class Trap
                {
                    public void Spring(IDamageable victim)
                    {
                        Console.WriteLine("A dart flies from the wall!");
                        victim.TakeDamage(12);
                    }
                }

                class Hero(string name, int gold) : IPayer, IDamageable
                {
                    public string Name { get; } = name;
                    public int Gold { get; private set; } = gold;
                    public int Health { get; private set; } = 100;

                    public bool TryPay(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }
                """,
                """
                This prints:

                ```text
                Sold: rope for 3 gold.
                A dart flies from the wall!
                Ayla: 47 gold, 88 health
                ```

                Ayla is passed to the shop as an IPayer and to the trap as an IDamageable. Each sees a different, small face of the same hero, and each changes her only through that face: the shop takes 3 gold, the trap 12 health.

                The top of the program holds a Hero variable, so it can read everything, including Name and Health. The views limit the shop and the trap, not the code that owns the hero.

                **Try this:** inside Sell, type `buyer.` and look at the editor's suggestions. TryPay is the only member there.
                """),
            new WorkedExample(
                "Any payer will do",
                """
                var ayla = new Hero("Ayla", 50);
                var wren = new Companion("Wren", 4);
                var shop = new Shop();

                shop.Sell("lantern", 12, ayla);
                shop.Sell("lantern", 12, wren);

                interface IPayer
                {
                    string Name { get; }
                    bool TryPay(int amount);
                }

                class Shop
                {
                    public void Sell(string item, int price, IPayer buyer)
                    {
                        if (buyer.TryPay(price))
                        {
                            Console.WriteLine($"{buyer.Name} buys a {item}.");
                        }
                        else
                        {
                            Console.WriteLine($"{buyer.Name} can't afford a {item}.");
                        }
                    }
                }

                class Hero(string name, int gold) : IPayer
                {
                    public string Name { get; } = name;
                    public int Gold { get; private set; } = gold;

                    public bool TryPay(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }

                class Companion(string name, int coins) : IPayer
                {
                    public string Name { get; } = name;
                    public int Coins { get; private set; } = coins;

                    public bool TryPay(int amount)
                    {
                        if (amount > Coins)
                        {
                            return false;
                        }

                        Coins -= amount;
                        return true;
                    }
                }
                """,
                """
                This prints `Ayla buys a lantern.` and then `Wren can't afford a lantern.`

                The shop's receipt needs the buyer's name, so Name is part of IPayer: the interface is shaped around what the shop really uses. A companion keeps coins rather than gold, but she can pay, so she's an IPayer, and Shop serves her without a change.

                If Sell had asked for a Hero, Wren couldn't shop at all.

                **Try this:** give Wren 20 coins and run it again.
                """),
            new WorkedExample(
                "Splitting without breaking",
                """
                var ayla = new Hero("Ayla", 50);
                Shop.Sell("rope", 3, ayla);
                Trap.Spring(ayla);
                OldReport.Print(ayla);

                interface IPayer
                {
                    int Gold { get; }
                    bool TryPay(int amount);
                }

                interface IDamageable
                {
                    int Health { get; }
                    void TakeDamage(int amount);
                }

                // The old, big interface, now only a name for the two small ones.
                interface IHero : IPayer, IDamageable
                {
                }

                static class Shop
                {
                    public static void Sell(string item, int price, IPayer buyer)
                    {
                        if (buyer.TryPay(price))
                        {
                            Console.WriteLine($"Sold: {item} for {price} gold.");
                        }
                    }
                }

                static class Trap
                {
                    public static void Spring(IDamageable victim)
                    {
                        Console.WriteLine("A dart flies from the wall!");
                        victim.TakeDamage(12);
                    }
                }

                // Not moved across yet: it still asks for the whole IHero.
                static class OldReport
                {
                    public static void Print(IHero hero) => Console.WriteLine($"Gold: {hero.Gold}, health: {hero.Health}");
                }

                class Hero(string name, int gold) : IHero
                {
                    public string Name { get; } = name;
                    public int Gold { get; private set; } = gold;
                    public int Health { get; private set; } = 100;

                    public bool TryPay(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }

                    public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                }
                """,
                """
                This prints:

                ```text
                Sold: rope for 3 gold.
                A dart flies from the wall!
                Gold: 47, health: 88
                ```

                Midway through a split. IHero used to list everything; now its body is empty and it only names IPayer and IDamageable together. Hero still implements IHero, so it's also an IPayer and an IDamageable, and every user works: the shop and the trap already ask for their small views, and OldReport, not moved yet, still gets the whole hero.

                **Try this:** move OldReport across too. It reads gold and health, so it needs both; is IHero still the smallest interface that fits?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                interface IPayer
                {
                    bool TryPay(int amount);
                }

                class Shop
                {
                    public void Sell(string item, int price, IPayer buyer)
                    {
                        Console.WriteLine($"Buyer's health: {buyer.Health}");
                        buyer.TryPay(price);
                    }
                }
                """,
                "Every object passed to Sell will be a Hero with a Health property. What does the compiler say?",
                ["Error CS1061: IPayer does not contain a definition for Health", "Nothing: the hero really has Health", "A warning that buyer might not be a hero", "Error CS0535: Shop doesn't implement IPayer"],
                0,
                "Through an IPayer, you can use only what IPayer lists. What the object really is doesn't matter to the compiler, which is the whole point of a small view."),
            new PredictQuestion(
                """
                var bram = new Hero(10);
                var shop = new Shop();
                shop.Sell("rope", 3, bram);
                shop.Sell("lantern", 12, bram);
                Console.WriteLine(bram.Gold);

                interface IPayer
                {
                    bool TryPay(int amount);
                }

                class Shop
                {
                    public void Sell(string item, int price, IPayer buyer)
                    {
                        if (!buyer.TryPay(price))
                        {
                            Console.WriteLine($"No {item} for you.");
                        }
                    }
                }

                class Hero(int gold) : IPayer
                {
                    public int Gold { get; private set; } = gold;

                    public bool TryPay(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["No lantern for you., then 7", "No lantern for you., then -5", "No rope for you., then 10", "7, with nothing before it"],
                0,
                "The rope costs 3 of Bram's 10, leaving 7. The lantern costs 12, more than 7, so TryPay refuses and changes nothing."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                Pay(ayla, 5);

                void Pay(IPayer payer, int amount) => Console.WriteLine(payer.TryPay(amount));

                interface IPayer
                {
                    bool TryPay(int amount);
                }

                interface IDamageable
                {
                    void TakeDamage(int amount);
                }

                interface IHero : IPayer, IDamageable
                {
                }

                class Hero : IHero
                {
                    public bool TryPay(int amount) => true;

                    public void TakeDamage(int amount)
                    {
                    }
                }
                """,
                "What happens?",
                ["It prints True: a Hero is an IHero, and every IHero is an IPayer", "Error CS1503: Hero names IHero, not IPayer", "Error CS0535: Hero is missing IHero's members", "It prints False"],
                0,
                "IHero names IPayer and IDamageable, so a class that implements IHero counts as all three. That's what lets a big interface become a combination without breaking anything."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The shop only needs payment",
                Prompt = """
                    Sell asks for a whole Hero, but all it does is take payment. Write an interface `IPayer` with `bool TryPay(int amount)`, have Hero implement it, and change Sell's last parameter to `IPayer buyer`. It still prints:

                    ```text
                    Sold: rope for 3 gold.
                    Gold left: 47
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 50);
                    var shop = new Shop();
                    shop.Sell("rope", 3, ayla);
                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    class Shop
                    {
                        public void Sell(string item, int price, Hero buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
                ExpectedOutput = "Sold: rope for 3 gold.\nGold left: 47",
                MustContain = ["interface IPayer", "IPayer buyer", ": IPayer"],
                MustNotContain = ["Hero buyer"],
                Hint = "The interface lists the one member the shop uses. Then the class line becomes class Hero(string name, int gold) : IPayer.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    var shop = new Shop();
                    shop.Sell("rope", 3, ayla);
                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    class Hero(string name, int gold) : IPayer
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Who's there?",
                Prompt = """
                    Write an interface `INamed` with a read-only property `string Name`, and two classes that implement it, `Hero` and `Wolf`, each made with a name. Then write a method `void Announce(INamed who)` that announces anything with a name. Announce Ayla and a grey wolf:

                    ```text
                    Enter Ayla.
                    Enter grey wolf.
                    ```
                    """,
                ExpectedOutput = "Enter Ayla.\nEnter grey wolf.",
                MustContain = ["interface INamed", "void Announce(INamed ", ": INamed"],
                MustNotContain = ["Enter Ayla", "Enter grey"],
                Hint = "An interface property is written string Name { get; }. Each class keeps it with public string Name { get; } = name;.",
                Solution = """
                    Announce(new Hero("Ayla"));
                    Announce(new Wolf("grey wolf"));

                    void Announce(INamed who) => Console.WriteLine($"Enter {who.Name}.");

                    interface INamed
                    {
                        string Name { get; }
                    }

                    class Hero(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A shop and a trap",
                Prompt = """
                    Write two small interfaces, `IPayer` with `bool TryPay(int amount)` and `IDamageable` with `void TakeDamage(int amount)`, and a `Hero` made with a name and some gold, with 100 health, that implements both. Then write a `Shop` whose `Sell(string item, int price, IPayer buyer)` prints a line when the sale goes through, and a `Trap` whose `Spring(IDamageable victim)` prints a line and deals 15 damage.

                    Bram has 20 gold. Sell him a torch for 2 gold, spring the trap on him, then print him:

                    ```text
                    Sold: torch for 2 gold.
                    A dart flies from the wall!
                    Bram: 18 gold, 85 health
                    ```
                    """,
                ExpectedOutput = "Sold: torch for 2 gold.\nA dart flies from the wall!\nBram: 18 gold, 85 health",
                MustContain = ["interface IPayer", "interface IDamageable", "IPayer buyer", "IDamageable victim"],
                MustNotContain = ["18 gold", "85 health"],
                Hint = "Hero names both interfaces after a colon, separated by a comma. TryPay refuses when the amount is more than the gold, and otherwise takes it.",
                Solution = """
                    var bram = new Hero("Bram", 20);
                    var shop = new Shop();
                    var trap = new Trap();

                    shop.Sell("torch", 2, bram);
                    trap.Spring(bram);
                    Console.WriteLine($"{bram.Name}: {bram.Gold} gold, {bram.Health} health");

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    class Trap
                    {
                        public void Spring(IDamageable victim)
                        {
                            Console.WriteLine("A dart flies from the wall!");
                            victim.TakeDamage(15);
                        }
                    }

                    class Hero(string name, int gold) : IPayer, IDamageable
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The shrine's blessing",
                Prompt = """
                    A shrine heals anything that can be healed. Write an interface `IHealable` with `void Heal(int amount)`, and two classes that implement it:

                    - `Hero`, made with a name, a health and a maximum health, whose Heal never goes above the maximum.
                    - `Mule`, whose Heal prints `The mule brays happily.`

                    Then write a static class `Shrine` with `Bless(IHealable[] party)`, which heals everyone in the party by 10. Bless Ayla (40 of 60 health) and the mule, then print Ayla:

                    ```text
                    The mule brays happily.
                    Ayla: 50/60
                    ```
                    """,
                ExpectedOutput = "The mule brays happily.\nAyla: 50/60",
                MustContain = ["interface IHealable", "IHealable[] party", "static class Shrine", "class Mule : IHealable"],
                MustNotContain = ["50/60"],
                Hint = "The party is an IHealable[] holding Ayla and a new Mule(). Bless doesn't know or care which is which: it calls Heal(10) on each.",
                Solution = """
                    var ayla = new Hero("Ayla", 40, 60);
                    IHealable[] party = [ayla, new Mule()];
                    Shrine.Bless(party);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    class Hero(string name, int health, int maxHealth) : IHealable
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int MaxHealth { get; } = maxHealth;

                        public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                    }

                    class Mule : IHealable
                    {
                        public void Heal(int amount) => Console.WriteLine("The mule brays happily.");
                    }

                    static class Shrine
                    {
                        public static void Bless(IHealable[] party)
                        {
                            foreach (IHealable member in party)
                            {
                                member.Heal(10);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three small views",
                Prompt = """
                    Without looking back, write three small interfaces, `INamed` (a `Name`), `IPayer` (`TryPay`) and `IDamageable` (`TakeDamage`), and a `Hero` made with a name and some gold, with 100 health, that implements all three. Then write three users, each asking for only what it uses:

                    - `void Announce(INamed who)`, which prints `Enter` and the name.
                    - A `Shop` with `Sell(string item, int price, IPayer buyer)`, which prints `Sold: ...` or `You can't afford the ...`.
                    - A `Trap` with `Spring(IDamageable victim)`, which prints a line and deals 20 damage.

                    Cole has 5 gold. Announce him, try to sell him a lantern for 8, spring the trap, then print him:

                    ```text
                    Enter Cole.
                    You can't afford the lantern.
                    A dart flies from the wall!
                    Cole: 5 gold, 80 health
                    ```
                    """,
                ExpectedOutput = "Enter Cole.\nYou can't afford the lantern.\nA dart flies from the wall!\nCole: 5 gold, 80 health",
                MustContain = ["interface INamed", "interface IPayer", "interface IDamageable", "void Announce(INamed ", "IPayer buyer", "IDamageable victim"],
                MustNotContain = ["5 gold", "80 health", "Enter Cole"],
                Hint = "Hero names all three interfaces: class Hero(string name, int gold) : INamed, IPayer, IDamageable. Each user's parameter is the one interface it needs.",
                Solution = """
                    var cole = new Hero("Cole", 5);
                    var shop = new Shop();
                    var trap = new Trap();

                    Announce(cole);
                    shop.Sell("lantern", 8, cole);
                    trap.Spring(cole);
                    Console.WriteLine($"{cole.Name}: {cole.Gold} gold, {cole.Health} health");

                    void Announce(INamed who) => Console.WriteLine($"Enter {who.Name}.");

                    interface INamed
                    {
                        string Name { get; }
                    }

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                            else
                            {
                                Console.WriteLine($"You can't afford the {item}.");
                            }
                        }
                    }

                    class Trap
                    {
                        public void Spring(IDamageable victim)
                        {
                            Console.WriteLine("A dart flies from the wall!");
                            victim.TakeDamage(20);
                        }
                    }

                    class Hero(string name, int gold) : INamed, IPayer, IDamageable
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Split the big interface",
                Prompt = """
                    IHero lists everything, so the shop and the trap depend on all of it. Split it without breaking anything:

                    - Make `IPayer`, with `TryPay`, and `IDamageable`, with `TakeDamage`.
                    - Turn IHero into a combination of the two, with nothing of its own: `interface IHero : IPayer, IDamageable`.
                    - Change Sell to ask for `IPayer buyer`, and Spring for `IDamageable victim`.

                    Hero doesn't change. It still prints:

                    ```text
                    Sold: rope for 3 gold.
                    A dart flies from the wall!
                    Ayla: 47 gold, 88 health
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 50);
                    Shop.Sell("rope", 3, ayla);
                    Trap.Spring(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, {ayla.Health} health");

                    interface IHero
                    {
                        string Name { get; }
                        int Gold { get; }
                        int Health { get; }
                        bool TryPay(int amount);
                        void TakeDamage(int amount);
                    }

                    static class Shop
                    {
                        public static void Sell(string item, int price, IHero buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    static class Trap
                    {
                        public static void Spring(IHero victim)
                        {
                            Console.WriteLine("A dart flies from the wall!");
                            victim.TakeDamage(12);
                        }
                    }

                    class Hero(string name, int gold) : IHero
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
                ExpectedOutput = "Sold: rope for 3 gold.\nA dart flies from the wall!\nAyla: 47 gold, 88 health",
                MustContain = ["interface IPayer", "interface IDamageable", "interface IHero : IPayer, IDamageable", "IPayer buyer", "IDamageable victim"],
                MustNotContain = ["IHero buyer", "IHero victim"],
                Hint = "The top of the program uses a Hero variable, not an IHero, so it can still read Name, Gold and Health after IHero stops listing them.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    Shop.Sell("rope", 3, ayla);
                    Trap.Spring(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} gold, {ayla.Health} health");

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    interface IDamageable
                    {
                        void TakeDamage(int amount);
                    }

                    interface IHero : IPayer, IDamageable
                    {
                    }

                    static class Shop
                    {
                        public static void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    static class Trap
                    {
                        public static void Spring(IDamageable victim)
                        {
                            Console.WriteLine("A dart flies from the wall!");
                            victim.TakeDamage(12);
                        }
                    }

                    class Hero(string name, int gold) : IHero
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = 100;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A companion pays her own way",
                Prompt = """
                    Write an interface `IPayer` with a read-only `string Name` and `bool TryPay(int amount)`, and two classes that implement it, each paying by its own rule:

                    - `Hero`, made with a name and gold, pays whenever she has enough.
                    - `Companion`, made with a name and coins, always keeps 1 coin back for luck, so she only pays if she'd still have at least 1 left.

                    Write a `Shop` whose `Sell(string item, int price, IPayer buyer)` prints `... buys a ...` or `... can't afford a ...`. Ayla has 50 gold and Wren 12 coins. Sell each a lantern for 12, then print what they have left:

                    ```text
                    Ayla buys a lantern.
                    Wren can't afford a lantern.
                    Ayla has 38 gold. Wren has 12 coins.
                    ```
                    """,
                ExpectedOutput = "Ayla buys a lantern.\nWren can't afford a lantern.\nAyla has 38 gold. Wren has 12 coins.",
                MustContain = ["interface IPayer", "class Companion", "IPayer buyer"],
                MustNotContain = ["38", "Ayla buys", "Wren can't", "is Companion"],
                Hint = "Each class has its own TryPay. The companion refuses when amount > Coins - 1. The shop never asks which kind of payer it has.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    var wren = new Companion("Wren", 12);
                    var shop = new Shop();

                    shop.Sell("lantern", 12, ayla);
                    shop.Sell("lantern", 12, wren);
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold. {wren.Name} has {wren.Coins} coins.");

                    interface IPayer
                    {
                        string Name { get; }
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"{buyer.Name} buys a {item}.");
                            }
                            else
                            {
                                Console.WriteLine($"{buyer.Name} can't afford a {item}.");
                            }
                        }
                    }

                    class Hero(string name, int gold) : IPayer
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    class Companion(string name, int coins) : IPayer
                    {
                        private const int LuckyCoins = 1;

                        public string Name { get; } = name;
                        public int Coins { get; private set; } = coins;

                        public bool TryPay(int amount)
                        {
                            if (amount > Coins - LuckyCoins)
                            {
                                return false;
                            }

                            Coins -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rooms and stables",
                Prompt = """
                    An inn serves two kinds of visitor. Write two small interfaces, `IPayer` with `bool TryPay(int amount)` and `IRestable` with `void Rest()`, and a combination for anyone who takes a room: `interface IGuest : IPayer, IRestable`. Then write:

                    - `Hero`, an IGuest, made with a name, gold and health. Rest restores 30 health, up to 100.
                    - `Mule`, only an IRestable. Its Rest prints `The mule dozes in the stable.`
                    - A static class `Inn` with `Room(IGuest guest)`, where a room costs 1 gold: if the guest pays, they rest and it prints `A night in a room.`, and if not, `No gold, no room.`. And `Stable(IRestable animal)`, which is free: the animal just rests.

                    Ayla has 1 gold and 50 health; Bram has no gold and 40 health. Give each a room and the mule the stable, then print both heroes:

                    ```text
                    A night in a room.
                    No gold, no room.
                    The mule dozes in the stable.
                    Ayla: 0 gold, 80 health
                    Bram: 0 gold, 40 health
                    ```
                    """,
                ExpectedOutput = "A night in a room.\nNo gold, no room.\nThe mule dozes in the stable.\nAyla: 0 gold, 80 health\nBram: 0 gold, 40 health",
                MustContain = ["interface IGuest : IPayer, IRestable", "Room(IGuest ", "Stable(IRestable ", "class Mule : IRestable"],
                MustNotContain = ["80 health", "40 health"],
                Hint = "Room needs both paying and resting, so it asks for an IGuest; Stable only needs resting. Keep both heroes in a Hero[] to print them with one loop.",
                Solution = """
                    var ayla = new Hero("Ayla", 1, 50);
                    var bram = new Hero("Bram", 0, 40);

                    Inn.Room(ayla);
                    Inn.Room(bram);
                    Inn.Stable(new Mule());

                    Hero[] heroes = [ayla, bram];
                    foreach (Hero hero in heroes)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold, {hero.Health} health");
                    }

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    interface IRestable
                    {
                        void Rest();
                    }

                    interface IGuest : IPayer, IRestable
                    {
                    }

                    class Hero(string name, int gold, int health) : IGuest
                    {
                        private const int MaxHealth = 100;
                        private const int RestHealing = 30;

                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;
                        public int Health { get; private set; } = health;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void Rest() => Health = Math.Min(Health + RestHealing, MaxHealth);
                    }

                    class Mule : IRestable
                    {
                        public void Rest() => Console.WriteLine("The mule dozes in the stable.");
                    }

                    static class Inn
                    {
                        private const int RoomPrice = 1;

                        public static void Room(IGuest guest)
                        {
                            if (guest.TryPay(RoomPrice))
                            {
                                guest.Rest();
                                Console.WriteLine("A night in a room.");
                            }
                            else
                            {
                                Console.WriteLine("No gold, no room.");
                            }
                        }

                        public static void Stable(IRestable animal) => animal.Rest();
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.4.d1",
                Prompt = """
                    This won't build: **CS1503**, Argument 3: cannot convert from 'Hero' to 'IPayer'. Hero has a TryPay method. Fix it so it prints:

                    ```text
                    Sold: rope for 3 gold.
                    Gold left: 47
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 50);
                    var shop = new Shop();
                    shop.Sell("rope", 3, ayla);
                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Sold: rope for 3 gold.\nGold left: 47",
                Hint = "Having the right method isn't enough. A class keeps an interface's promise only when its first line names it.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    var shop = new Shop();
                    shop.Sell("rope", 3, ayla);
                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"Sold: {item} for {price} gold.");
                            }
                        }
                    }

                    class Hero(string name, int gold) : IPayer
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.4.d2",
                Prompt = """
                    The shop's receipt needs the buyer's name, but the program won't build: **CS1061**, 'IPayer' does not contain a definition for 'Name'. Every payer has a name, and the shop really needs it, so the fix belongs in the interface. It should print:

                    ```text
                    Ayla buys a rope.
                    ```
                    """,
                BrokenCode = """
                    var shop = new Shop();
                    shop.Sell("rope", 3, new Hero("Ayla", 50));

                    interface IPayer
                    {
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"{buyer.Name} buys a {item}.");
                            }
                        }
                    }

                    class Hero(string name, int gold) : IPayer
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla buys a rope.",
                Hint = "An interface is shaped around what its user needs. Add a read-only Name property to IPayer; Hero already has one.",
                Solution = """
                    var shop = new Shop();
                    shop.Sell("rope", 3, new Hero("Ayla", 50));

                    interface IPayer
                    {
                        string Name { get; }
                        bool TryPay(int amount);
                    }

                    class Shop
                    {
                        public void Sell(string item, int price, IPayer buyer)
                        {
                            if (buyer.TryPay(price))
                            {
                                Console.WriteLine($"{buyer.Name} buys a {item}.");
                            }
                        }
                    }

                    class Hero(string name, int gold) : IPayer
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TryPay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the interface segregation principle say?",
                null,
                ["Small interfaces beat big ones, so no class implements, and no code depends on, what it doesn't need", "Every class should implement exactly one interface", "Interfaces must be kept in a separate file", "An interface may never have more than one member"],
                0,
                "Small, focused interfaces keep classes honest and keep each piece of code tied only to what it really uses."),
            new QuizQuestion(
                "A shop only takes payment from its buyers. What should Sell's buyer parameter be?",
                null,
                ["An IPayer, with just what paying needs", "A Hero, so the shop can use anything it might want", "An IHero that lists everything a hero does", "A string with the buyer's name"],
                0,
                "Ask for the smallest interface that has what you use. Then anything that can pay can shop, and the shop can't do anything else to its buyers."),
            new QuizQuestion(
                "Inside Sell(string item, int price, IPayer buyer), what does buyer.TakeDamage(5) do?",
                null,
                ["It doesn't compile: error CS1061, IPayer has no TakeDamage", "It works if the buyer is really a hero", "It works, with a warning", "It compiles, then stops the program when it runs"],
                0,
                "Through an IPayer, only IPayer's members can be used. That's how a small view stops the shop doing things it shouldn't."),
            new QuizQuestion(
                "Lots of code uses a big IHero interface. How do you split it without breaking anything?",
                null,
                ["Make the small interfaces, make IHero a combination of them, then move each user to the one it needs", "Delete IHero and fix every error at once", "Copy IHero under a new name and change both", "Mark IHero's members as optional"],
                0,
                "With IHero : IPayer, IDamageable, every class that implemented IHero still does, so old code keeps working while you move users across one at a time."),
            new QuizQuestion(
                "What's the best name for an interface that a trap uses to hurt things?",
                null,
                ["IDamageable, for what the trap needs", "IHero, after the class that implements it", "ITrapThing, after the file it's in", "IInterface1"],
                0,
                "Name an interface for the need it meets. IDamageable fits heroes, wolves and barrels alike; IHero would suggest only heroes belong."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.4.c1", "What is the interface segregation principle?", "Small interfaces beat big ones, so no class has to implement what it doesn't need, and no code depends on members it doesn't use."),
            new RecapCard("2.19.4.c2", "Who should shape an interface?", "The code that uses it. Give each kind of user an interface with just what it needs, named for that need, such as IPayer."),
            new RecapCard("2.19.4.c3", "How can one object show different faces?", "Its class implements several small interfaces, and each piece of code sees it through the one it asked for."),
            new RecapCard("2.19.4.c4", "How do you split a big interface that's in use?", "Make the small interfaces, turn the big one into a combination of them, then move each user to the small one it needs."),
        ],
    };

    private static LessonContent DependingOnAbstractions() => new()
    {
        LessonId = "2.19.5",
        Concept = """
            Lesson 2.7.4 called the other objects a class needs its dependencies, and passed them in through the constructor. This lesson asks what type they should be.

            The **dependency inversion principle** says: code should depend on abstractions such as interfaces, not on particular classes. Above all, the important code, the game's rules, shouldn't depend on details such as where text is shown or where dice rolls come from. The rules say what they need with an interface, and the details implement it.

            Here's why it matters. Combat needs dice. Real dice roll at random (unit 6.5 makes them), so every fight comes out differently and you can never check the sums. If Combat makes its own dice inside, nothing else can ever be given to it. If Combat asks for an IDice in its constructor, the game can hand it random dice, and a check can hand it loaded dice that roll numbers you choose. Combat's code is the same either way.

            How tightly two pieces of code are tied together is called **coupling**: how much one piece of code depends on another. Combat that makes its own dice is tightly coupled to them: you can't have one without the other. Combat that asks for an IDice is loosely coupled: it depends only on the promise "I can roll". Less coupling makes code easier to change.

            Think of a tavern that needs a cook. It advertises for "a cook", not for "Bram". If Bram leaves, any cook can step in. The job description is the interface; Bram is one class that fits it.

            **Dice you can load:**

            ```
            var combat = new Combat(new LoadedDice([4, 6, 1]));
            combat.Attack("Ayla", 10);
            combat.Attack("Ayla", 10);
            combat.Attack("Ayla", 10);

            interface IDice
            {
                int Roll();
            }

            class LoadedDice(int[] rolls) : IDice
            {
                private int _next = 0;

                public int Roll()
                {
                    int roll = rolls[_next];
                    _next = (_next + 1) % rolls.Length;
                    return roll;
                }
            }

            class Combat(IDice dice)
            {
                public void Attack(string attacker, int baseDamage)
                {
                    int roll = dice.Roll();
                    Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                }
            }
            ```

            ```text
            Ayla rolls 4: 14 damage.
            Ayla rolls 6: 16 damage.
            Ayla rolls 1: 11 damage.
            ```

            **Piece by piece:**

            - IDice is the abstraction: anything that can roll.
            - Combat asks for an IDice in its primary constructor and calls `dice.Roll()`. It never says new, so it never chooses which dice.
            - LoadedDice rolls the numbers it was given, in order, and `%` from lesson 1.10.1 starts it again at the first after the last. Every run is the same, so you can work out each line by hand.
            - The top of the program is where the choice is made. When unit 6.5 brings real randomness, that one line changes, and Combat doesn't.

            **Why "inversion"?** Without the interface, the rules depend on a detail: Combat needs RandomDice. With it, both depend on IDice, and IDice is written for what Combat needs. The details now have to fit the rules' interface, instead of the rules being built around the details. The dependency points the other way.

            **The rules:**

            1. The rules say what they need with an interface, named for the need, such as IDice or IBattleLog.
            2. They take it in the constructor, as in lesson 2.7.4, and never make a detail with new themselves.
            3. The details implement the interface.
            4. The real objects are made in one place, at the top of the program, and handed in.

            **Common mistakes:**

            - Making the detail inside: `private readonly IDice _dice = new LoadedDice([4, 6, 1]);`. The field's type is an interface, but the class still chose the dice, and nobody can hand it others.
            - Forgetting to hand it in: `new Combat()` is **CS7036**, There is no argument given that corresponds to the required parameter 'dice' of 'Combat.Combat(IDice)'.
            - Handing in a class that doesn't implement the interface: **CS1503**, Argument 1: cannot convert from 'FairDice' to 'IDice'.
            - An interface shaped like one detail, such as a log interface with a method for console colours. Shape it for what the rules need: a log that can write a line.
            """,
        UnderTheHood = """
            Robert C. Martin described the principle in the 1990s. It's the D in SOLID.

            When the program runs, the calls still go the same way: Combat calls Roll, and LoadedDice's code runs. What turns round is which code needs which. Combat's code mentions only IDice. You could delete LoadedDice and Combat would still compile; only the line at the top that makes the dice would need changing.

            Handing a class what it needs through its constructor is often called constructor injection. Unit 11.6 wires a whole game together this way, and Part 4's tests rely on it: a test hands a class stand-ins, such as loaded dice or a log that only remembers its lines, and checks what the class did with them.

            You've met this before. TimeProvider, from lesson 1.17.7, is .NET's abstraction for the clock: code that asks for a TimeProvider can be handed the real clock, or a pretend one stopped at a time you choose.

            Not everything needs an interface. Math.Max and string are details too, but they never change and never need swapping, so depending on them directly is fine. Abstract what varies, or what stops you checking your code: dice, clocks, files, screens. That's also how Emberfall's rules will stay plain C# in Part 5: combat asks for an IBattleLog, and Unity hands it one that shows lines on the screen.
            """,
        Examples =
        [
            new WorkedExample(
                "Dice you can load",
                """
                var combat = new Combat(new LoadedDice([4, 6, 1]));
                combat.Attack("Ayla", 10);
                combat.Attack("Ayla", 10);
                combat.Attack("Ayla", 10);

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Combat(IDice dice)
                {
                    public void Attack(string attacker, int baseDamage)
                    {
                        int roll = dice.Roll();
                        Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla rolls 4: 14 damage.
                Ayla rolls 6: 16 damage.
                Ayla rolls 1: 11 damage.
                ```

                The first line makes the loaded dice and hands them to Combat. Each Attack rolls once: LoadedDice gives back the number at `_next`, then moves `_next` along, wrapping round to 0 after the last.

                Combat only knows it has something that can roll. Whether the numbers are chosen or random is decided at the top of the program, and nowhere else.

                **Try this:** make a fourth attack. Which number does it roll, and why?
                """),
            new WorkedExample(
                "Two logs, one combat",
                """
                var loud = new Combat(new ConsoleLog());
                loud.Attack("Ayla", "grey wolf", 12);

                var counter = new CountingLog();
                var quiet = new Combat(counter);
                quiet.Attack("Bram", "bandit", 9);
                quiet.Attack("Bram", "bandit", 9);
                Console.WriteLine($"The quiet fight wrote {counter.Lines} lines.");

                interface IBattleLog
                {
                    void Write(string line);
                }

                class ConsoleLog : IBattleLog
                {
                    public void Write(string line) => Console.WriteLine($"> {line}");
                }

                class CountingLog : IBattleLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string line) => Lines++;
                }

                class Combat(IBattleLog log)
                {
                    public void Attack(string attacker, string target, int damage) =>
                        log.Write($"{attacker} hits the {target} for {damage}.");
                }
                """,
                """
                This prints:

                ```text
                > Ayla hits the grey wolf for 12.
                The quiet fight wrote 2 lines.
                ```

                One Combat class, two logs. The loud fight's lines go to the console. The quiet fight's lines are only counted: a fight resolved in the background, or a check that wants to know how much was written.

                The top keeps the counting log in its own variable, `counter`, so it can read Lines afterwards. It's the same object Combat writes to, as in lesson 2.5.2.

                **Try this:** write a log that prints each line in capitals, with ToUpper, and hand it to a third Combat.
                """),
            new WorkedExample(
                "Prices the shop doesn't choose",
                """
                var winter = new Shop(new WinterPrices());
                var summer = new Shop(new SummerPrices());
                winter.Quote("firewood");
                summer.Quote("firewood");

                interface IPriceList
                {
                    int PriceOf(string item);
                }

                class WinterPrices : IPriceList
                {
                    public int PriceOf(string item) => item == "firewood" ? 6 : 3;
                }

                class SummerPrices : IPriceList
                {
                    public int PriceOf(string item) => item == "firewood" ? 2 : 3;
                }

                class Shop(IPriceList prices)
                {
                    public void Quote(string item) => Console.WriteLine($"{item}: {prices.PriceOf(item)} gold");
                }
                """,
                """
                This prints `firewood: 6 gold` and then `firewood: 2 gold`.

                Shop's job is serving customers; where its prices come from is a detail it asks for. The same Shop class serves both seasons, and a festival price list next month is one more class that implements IPriceList.

                **Try this:** add `FestivalPrices`, where everything costs 1, and a third shop that uses it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var combat = new Combat(new LoadedDice([2, 5]));
                combat.Attack("Ayla", 10);
                combat.Attack("Ayla", 10);
                combat.Attack("Ayla", 10);

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Combat(IDice dice)
                {
                    public void Attack(string attacker, int baseDamage)
                    {
                        int roll = dice.Roll();
                        Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                    }
                }
                """,
                "What is the last line it prints?",
                ["Ayla rolls 2: 12 damage.", "Ayla rolls 5: 15 damage.", "Nothing: the program stops when the dice run out", "Ayla rolls 0: 10 damage."],
                0,
                "After the second roll, _next is (1 + 1) % 2, which is 0, so the third roll starts the list again."),
            new PredictQuestion(
                """
                var combat = new Combat();
                combat.Attack("Ayla", 10);

                interface IDice
                {
                    int Roll();
                }

                class Combat(IDice dice)
                {
                    public void Attack(string attacker, int baseDamage) =>
                        Console.WriteLine($"{attacker}: {baseDamage + dice.Roll()} damage.");
                }
                """,
                "What does the compiler say?",
                ["Error CS7036: no argument for the required parameter 'dice'", "Nothing: Combat makes its own dice", "Error CS0144: can't make an IDice with new", "It builds, and the roll is 0"],
                0,
                "Combat's constructor needs an IDice, and nothing was handed in. Combat can't make one itself, which is exactly the point: the dice are chosen outside."),
            new PredictQuestion(
                """
                class Combat(IBattleLog log)
                {
                    public void Attack(string attacker, string target, int damage) =>
                        log.Write($"{attacker} hits the {target} for {damage}.");
                }

                interface IBattleLog
                {
                    void Write(string line);
                }
                """,
                "The game should now show battle lines in a scrolling window instead of the console. What changes in Combat?",
                ["Nothing: a new class that implements IBattleLog is handed in at the top", "Its Attack, to call the window", "Its constructor, to make the window", "IBattleLog needs a new method for windows"],
                0,
                "Combat depends only on IBattleLog. Where the lines end up is a detail, chosen where the objects are made."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Hand in the log",
                Prompt = """
                    Combat makes its own ConsoleLog, so it can never write anywhere else. Write an interface `IBattleLog` with `void Write(string line)`, have ConsoleLog implement it, and make Combat take an `IBattleLog log` in its constructor instead. The top of the program hands it a ConsoleLog. It still prints:

                    ```text
                    > Ayla hits the grey wolf for 12.
                    ```
                    """,
                StarterCode = """
                    var combat = new Combat();
                    combat.Attack("Ayla", "grey wolf", 12);

                    class ConsoleLog
                    {
                        public void Write(string line) => Console.WriteLine($"> {line}");
                    }

                    class Combat
                    {
                        private readonly ConsoleLog _log = new ConsoleLog();

                        public void Attack(string attacker, string target, int damage) =>
                            _log.Write($"{attacker} hits the {target} for {damage}.");
                    }
                    """,
                ExpectedOutput = "> Ayla hits the grey wolf for 12.",
                MustContain = ["interface IBattleLog", "class ConsoleLog : IBattleLog", "IBattleLog log"],
                MustNotContain = ["= new ConsoleLog()"],
                Hint = "Give Combat a primary constructor, class Combat(IBattleLog log), and call log.Write. The top becomes new Combat(new ConsoleLog()).",
                Solution = """
                    var combat = new Combat(new ConsoleLog());
                    combat.Attack("Ayla", "grey wolf", 12);

                    interface IBattleLog
                    {
                        void Write(string line);
                    }

                    class ConsoleLog : IBattleLog
                    {
                        public void Write(string line) => Console.WriteLine($"> {line}");
                    }

                    class Combat(IBattleLog log)
                    {
                        public void Attack(string attacker, string target, int damage) =>
                            log.Write($"{attacker} hits the {target} for {damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Loaded dice",
                Prompt = """
                    Write an interface `IDice` with `int Roll()`, and a class `LoadedDice`, made with an int array, that rolls those numbers in order and starts again from the first after the last. Keep the dice in a variable of type IDice, load them with 3 and 5, and roll three times:

                    ```text
                    Rolled 3
                    Rolled 5
                    Rolled 3
                    ```
                    """,
                ExpectedOutput = "Rolled 3\nRolled 5\nRolled 3",
                MustContain = ["interface IDice", "class LoadedDice", "IDice dice"],
                MustNotContain = ["Rolled 3", "Rolled 5"],
                Hint = "LoadedDice keeps the index of the next roll in a private field. After each roll, (_next + 1) % rolls.Length moves it on and wraps it round.",
                Solution = """
                    IDice dice = new LoadedDice([3, 5]);
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Rolled {dice.Roll()}");
                    }

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Combat with dice it didn't choose",
                Prompt = """
                    Write `IDice` and `LoadedDice` as in exercise 2.19.5.e2, and a class `Combat` made with an IDice, with a method `Attack(string attacker, int baseDamage)` that rolls once, adds the roll to the base damage and prints the result. Combat must never make its own dice.

                    Load the dice with 3 and 5, and have Ayla attack twice with a base damage of 8:

                    ```text
                    Ayla rolls 3: 11 damage.
                    Ayla rolls 5: 13 damage.
                    ```
                    """,
                ExpectedOutput = "Ayla rolls 3: 11 damage.\nAyla rolls 5: 13 damage.",
                MustContain = ["interface IDice", "class LoadedDice", "class Combat", "new Combat(new LoadedDice("],
                MustNotContain = ["11 damage", "13 damage"],
                Hint = "class Combat(IDice dice) keeps the dice it's handed. The top of the program is the only place that says new LoadedDice.",
                Solution = """
                    var combat = new Combat(new LoadedDice([3, 5]));
                    combat.Attack("Ayla", 8);
                    combat.Attack("Ayla", 8);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Combat(IDice dice)
                    {
                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = dice.Roll();
                            Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A numbered log",
                Prompt = """
                    Write an interface `IBattleLog` with `void Write(string line)`, a class `NumberedLog` that implements it by printing each line with its number in front, and a `Combat` made with an IBattleLog, whose `Attack(string attacker, string target, int damage)` writes one line. Ayla and then Bram attack the grey wolf:

                    ```text
                    1. Ayla hits the grey wolf for 12.
                    2. Bram hits the grey wolf for 9.
                    ```
                    """,
                ExpectedOutput = "1. Ayla hits the grey wolf for 12.\n2. Bram hits the grey wolf for 9.",
                MustContain = ["interface IBattleLog", "class NumberedLog : IBattleLog", "IBattleLog log"],
                MustNotContain = ["1. Ayla", "2. Bram"],
                Hint = "NumberedLog counts its lines in a private field, adding 1 before it prints each one. Combat doesn't know about the numbers at all.",
                Solution = """
                    var combat = new Combat(new NumberedLog());
                    combat.Attack("Ayla", "grey wolf", 12);
                    combat.Attack("Bram", "grey wolf", 9);

                    interface IBattleLog
                    {
                        void Write(string line);
                    }

                    class NumberedLog : IBattleLog
                    {
                        private int _count = 0;

                        public void Write(string line)
                        {
                            _count++;
                            Console.WriteLine($"{_count}. {line}");
                        }
                    }

                    class Combat(IBattleLog log)
                    {
                        public void Attack(string attacker, string target, int damage) =>
                            log.Write($"{attacker} hits the {target} for {damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: dice and a log",
                Prompt = """
                    Without looking back, write `IDice` with `LoadedDice`, and `IBattleLog` with a `ConsoleLog` that prints each line as it is. Then write a `Combat` made with both, whose `Attack(string attacker, int baseDamage)` rolls once and writes the result through the log.

                    Load the dice with 6 and 2, and have Wren attack twice with a base damage of 10:

                    ```text
                    Wren rolls 6: 16 damage.
                    Wren rolls 2: 12 damage.
                    ```
                    """,
                ExpectedOutput = "Wren rolls 6: 16 damage.\nWren rolls 2: 12 damage.",
                MustContain = ["interface IDice", "interface IBattleLog", "class Combat", "log.Write("],
                MustNotContain = ["16 damage", "12 damage"],
                Hint = "A primary constructor can take both: class Combat(IDice dice, IBattleLog log). Attack builds the line and hands it to log.Write instead of printing it.",
                Solution = """
                    var combat = new Combat(new LoadedDice([6, 2]), new ConsoleLog());
                    combat.Attack("Wren", 10);
                    combat.Attack("Wren", 10);

                    interface IDice
                    {
                        int Roll();
                    }

                    interface IBattleLog
                    {
                        void Write(string line);
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class ConsoleLog : IBattleLog
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Combat(IDice dice, IBattleLog log)
                    {
                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = dice.Roll();
                            log.Write($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A log that only counts",
                Prompt = """
                    Write an interface `IBattleLog` with `void Write(string line)` and two logs: `ConsoleLog`, which prints each line, and `CountingLog`, which prints nothing but counts the lines it's given, in a property `Lines`. Then write a `Combat` made with an IBattleLog, whose `Attack(string attacker, string target, int damage)` writes one line.

                    First, run a quiet fight with a counting log: Bram hits a bandit three times for 9. Print how many lines it wrote. Then a loud fight with a console log: Ayla hits the bandit once for 9.

                    ```text
                    Lines written: 3
                    Ayla hits the bandit for 9.
                    ```
                    """,
                ExpectedOutput = "Lines written: 3\nAyla hits the bandit for 9.",
                MustContain = ["class CountingLog : IBattleLog", "class ConsoleLog : IBattleLog", "IBattleLog log"],
                MustNotContain = ["Lines written: 3", "Ayla hits"],
                Hint = "Keep the counting log in a variable of its own before handing it to Combat, so you can read its Lines afterwards. It's the same object Combat writes to.",
                Solution = """
                    var counter = new CountingLog();
                    var quiet = new Combat(counter);
                    for (int i = 0; i < 3; i++)
                    {
                        quiet.Attack("Bram", "bandit", 9);
                    }

                    Console.WriteLine($"Lines written: {counter.Lines}");

                    var loud = new Combat(new ConsoleLog());
                    loud.Attack("Ayla", "bandit", 9);

                    interface IBattleLog
                    {
                        void Write(string line);
                    }

                    class ConsoleLog : IBattleLog
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class CountingLog : IBattleLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string line) => Lines++;
                    }

                    class Combat(IBattleLog log)
                    {
                        public void Attack(string attacker, string target, int damage) =>
                            log.Write($"{attacker} hits the {target} for {damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prices for every season",
                Prompt = """
                    Shop can only ever use winter prices, because it asks for a WinterPrices. Write an interface `IPriceList` with `int PriceOf(string item)`, have WinterPrices implement it, and make Shop ask for an `IPriceList prices`. Then add `SummerPrices`, where firewood costs 2 and everything else 3.

                    Quote firewood in a winter shop, then firewood and rope in a summer shop:

                    ```text
                    firewood: 6 gold
                    firewood: 2 gold
                    rope: 3 gold
                    ```
                    """,
                StarterCode = """
                    var shop = new Shop(new WinterPrices());
                    shop.Quote("firewood");

                    class WinterPrices
                    {
                        public int PriceOf(string item) => item == "firewood" ? 6 : 3;
                    }

                    class Shop(WinterPrices prices)
                    {
                        public void Quote(string item) => Console.WriteLine($"{item}: {prices.PriceOf(item)} gold");
                    }
                    """,
                ExpectedOutput = "firewood: 6 gold\nfirewood: 2 gold\nrope: 3 gold",
                MustContain = ["interface IPriceList", "class WinterPrices : IPriceList", "class SummerPrices : IPriceList", "IPriceList prices"],
                MustNotContain = ["WinterPrices prices"],
                Hint = "Shop's code doesn't change at all, only the type in its first line. Then make two shops at the top, one with each price list.",
                Solution = """
                    var winter = new Shop(new WinterPrices());
                    var summer = new Shop(new SummerPrices());
                    winter.Quote("firewood");
                    summer.Quote("firewood");
                    summer.Quote("rope");

                    interface IPriceList
                    {
                        int PriceOf(string item);
                    }

                    class WinterPrices : IPriceList
                    {
                        public int PriceOf(string item) => item == "firewood" ? 6 : 3;
                    }

                    class SummerPrices : IPriceList
                    {
                        public int PriceOf(string item) => item == "firewood" ? 2 : 3;
                    }

                    class Shop(IPriceList prices)
                    {
                        public void Quote(string item) => Console.WriteLine($"{item}: {prices.PriceOf(item)} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A duel you can check",
                Prompt = """
                    Write a duel whose every line you can work out by hand:

                    - `IDice` and `LoadedDice`, and `IBattleLog` with a `ConsoleLog` that prints each line as it is.
                    - `Fighter`, made with a name and a health, with `TakeDamage` (never below 0) and a computed property `IsDown`, true when health is 0.
                    - `Duel`, made with an IDice and an IBattleLog, with a method `Fight(Fighter first, Fighter second)`. The fighters take turns, first going first. Each hit does 5 plus one roll. After each hit, write the line; if the one hit is down, write who wins and stop.

                    Ayla and Bram both have 20 health. Load the dice with 4, 1, 6, 2 and 5:

                    ```text
                    Ayla hits Bram for 9. Bram has 11 left.
                    Bram hits Ayla for 6. Ayla has 14 left.
                    Ayla hits Bram for 11. Bram has 0 left.
                    Ayla wins.
                    ```
                    """,
                ExpectedOutput = "Ayla hits Bram for 9. Bram has 11 left.\nBram hits Ayla for 6. Ayla has 14 left.\nAyla hits Bram for 11. Bram has 0 left.\nAyla wins.",
                MustContain = ["interface IDice", "interface IBattleLog", "IDice dice", "IBattleLog log"],
                MustNotContain = ["Ayla wins", "11 left", "14 left"],
                Hint = "Keep two variables, attacker and defender, and swap them after each hit that doesn't end the fight: (attacker, defender) = (defender, attacker); from lesson 1.16.6 does it in one line.",
                Solution = """
                    var duel = new Duel(new LoadedDice([4, 1, 6, 2, 5]), new ConsoleLog());
                    duel.Fight(new Fighter("Ayla", 20), new Fighter("Bram", 20));

                    interface IDice
                    {
                        int Roll();
                    }

                    interface IBattleLog
                    {
                        void Write(string line);
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class ConsoleLog : IBattleLog
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Fighter(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public bool IsDown => Health == 0;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    class Duel(IDice dice, IBattleLog log)
                    {
                        private const int BaseDamage = 5;

                        public void Fight(Fighter first, Fighter second)
                        {
                            Fighter attacker = first;
                            Fighter defender = second;

                            while (true)
                            {
                                int damage = BaseDamage + dice.Roll();
                                defender.TakeDamage(damage);
                                log.Write($"{attacker.Name} hits {defender.Name} for {damage}. {defender.Name} has {defender.Health} left.");

                                if (defender.IsDown)
                                {
                                    log.Write($"{attacker.Name} wins.");
                                    return;
                                }

                                (attacker, defender) = (defender, attacker);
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
                Id = "2.19.5.d1",
                Prompt = """
                    This won't build: **CS7036**, There is no argument given that corresponds to the required parameter 'dice' of 'Combat.Combat(IDice)'. Hand Combat dice loaded with 4 and 2, so it prints:

                    ```text
                    Ayla rolls 4: 14 damage.
                    Ayla rolls 2: 12 damage.
                    ```
                    """,
                BrokenCode = """
                    var combat = new Combat();
                    combat.Attack("Ayla", 10);
                    combat.Attack("Ayla", 10);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Combat(IDice dice)
                    {
                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = dice.Roll();
                            Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla rolls 4: 14 damage.\nAyla rolls 2: 12 damage.",
                Hint = "Combat needs its dice handed in where it's made. Make the loaded dice inside the brackets of new Combat(...).",
                Solution = """
                    var combat = new Combat(new LoadedDice([4, 2]));
                    combat.Attack("Ayla", 10);
                    combat.Attack("Ayla", 10);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Combat(IDice dice)
                    {
                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = dice.Roll();
                            Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.5.d2",
                Prompt = """
                    The top of the program loads dice that roll 6, but Combat ignores them: it builds and runs, and always rolls 1. Fix Combat so it uses the dice it's handed, and prints:

                    ```text
                    Ayla rolls 6: 16 damage.
                    ```
                    """,
                BrokenCode = """
                    var dice = new LoadedDice([6]);
                    var combat = new Combat();
                    combat.Attack("Ayla", 10);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Combat
                    {
                        private readonly IDice _dice = new LoadedDice([1]);

                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = _dice.Roll();
                            Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla rolls 6: 16 damage.",
                Hint = "The field's type is an interface, but Combat still chooses its own dice with new. Let the constructor take an IDice instead, and hand it the dice from the top.",
                Solution = """
                    var dice = new LoadedDice([6]);
                    var combat = new Combat(dice);
                    combat.Attack("Ayla", 10);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Combat(IDice dice)
                    {
                        public void Attack(string attacker, int baseDamage)
                        {
                            int roll = dice.Roll();
                            Console.WriteLine($"{attacker} rolls {roll}: {baseDamage + roll} damage.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the dependency inversion principle say?",
                null,
                ["Code should depend on abstractions such as interfaces, not on particular classes", "Each class should make its own dependencies with new", "A class should never use another class", "Derived classes should be written before base classes"],
                0,
                "The rules say what they need with an interface; the details implement it and are handed in from outside."),
            new QuizQuestion(
                "What is coupling?",
                null,
                ["How much one piece of code depends on another", "Joining two strings with +", "Two variables referring to the same object", "A class with two base classes"],
                0,
                "Tightly coupled code can't change or be used apart. Depending on a small interface instead of a class loosens the tie."),
            new QuizQuestion(
                "Why hand Combat loaded dice in a check?",
                null,
                ["Every run rolls the same numbers, so each line of the fight can be worked out by hand", "Loaded dice make the hero win", "They make the program run faster", "Combat won't compile with any other dice"],
                0,
                "A check needs the same answer every time. Because Combat asks for an IDice, the check can choose the rolls without changing Combat."),
            new QuizQuestion(
                "Combat has the field private readonly IDice _dice = new LoadedDice([1]);. What's wrong with it?",
                null,
                ["Combat still chooses its own dice, so nothing outside can hand it others", "Nothing: the field's type is an interface", "It won't compile: an interface field can't be set with new", "LoadedDice can't be kept in an IDice field"],
                0,
                "Depending on an abstraction means the choice of class is made outside. A new inside the class makes the choice for ever."),
            new QuizQuestion(
                "Should Combat ask for an interface instead of using Math.Max?",
                null,
                ["No: abstract what varies or stops you checking your code, such as dice, logs and clocks", "Yes: every class Combat uses needs an interface", "Yes: Math must always be handed in", "No: Combat should never use Math"],
                0,
                "Math.Max never changes and never needs swapping. Interfaces earn their place where you'd want to hand in something different."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.5.c1", "What is the dependency inversion principle?", "Code should depend on abstractions such as interfaces, not on particular classes: the rules say what they need, and the details implement it."),
            new RecapCard("2.19.5.c2", "What is coupling?", "How much one piece of code depends on another. Less coupling makes code easier to change and to check."),
            new RecapCard("2.19.5.c3", "Where are the real objects chosen?", "In one place, usually the top of the program, which makes them and hands them in through constructors."),
            new RecapCard("2.19.5.c4", "Which dependencies deserve an interface?", "Ones that vary, or that stop you checking your code: dice, logs, clocks, files and screens."),
        ],
    };

    private static LessonContent CompositionOverInheritance() => new()
    {
        LessonId = "2.19.6",
        Concept = """
            Lesson 2.8.10 asked when not to inherit, and answered with composition: a hero has a weapon, kept in a field. The habit has a name, **composition over inheritance**: preferring to build objects from parts they hold over making deep families of classes. This lesson takes it a step further, to parts that carry behaviour.

            Here's the problem it solves. Monsters differ in more than one way. Some bite, some sting, some breathe fire. Some walk, some fly, some burrow. With inheritance you'd need a class for every mix: FlyingBiter, WalkingBiter, FlyingFireBreather and the rest. Three attacks and three ways of moving make nine classes, and a fourth attack makes twelve. C# won't even let a drake inherit from both a Flyer and a FireBreather.

            With composition, each way monsters differ becomes a part: an attack and a movement. A monster holds one of each and passes the job on to them. Three attacks and three movements are six small classes, and they combine into all nine monsters. A fourth attack is one more class.

            Think of a smith's hammer with heads that swap. One handle; a flat head for nails, a round one for shaping. She doesn't forge a whole new hammer for each job. She changes the head.

            **Monsters built from parts:**

            ```
            var bat = new Monster("cave bat", new Bite(), new Flying());
            var drake = new Monster("ember drake", new FireBreath(), new Flying());
            var wolf = new Monster("grey wolf", new Bite(), new Walking());
            bat.Act();
            drake.Act();
            wolf.Act();

            interface IAttack
            {
                string Verb { get; }
                int Damage { get; }
            }

            interface IMovement
            {
                string Verb { get; }
            }

            class Bite : IAttack
            {
                public string Verb => "bites";
                public int Damage => 6;
            }

            class FireBreath : IAttack
            {
                public string Verb => "breathes fire";
                public int Damage => 15;
            }

            class Flying : IMovement
            {
                public string Verb => "swoops down";
            }

            class Walking : IMovement
            {
                public string Verb => "pads closer";
            }

            class Monster(string name, IAttack attack, IMovement movement)
            {
                public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
            }
            ```

            ```text
            The cave bat swoops down and bites for 6.
            The ember drake swoops down and breathes fire for 15.
            The grey wolf pads closer and bites for 6.
            ```

            **Piece by piece:**

            - IAttack and IMovement are the two ways monsters differ. Each has a small class for each way of doing it.
            - Monster isn't a family at all. It's one class that holds an attack and a movement, handed in through its constructor.
            - Act passes each part of the job to the part that knows it: the movement's words, the attack's words and damage. That passing on is the heart of composition.
            - The bat and the drake share Flying without sharing a base class, and the bat and the wolf share Bite.

            **Swapping a part while the game runs.** A part is just a field, so it can change. An enraged troll can swap its club for a frenzy, with a field `private IAttack _attack = attack;` and a method that sets it:

            ```
            public void Enrage(IAttack frenzy) => _attack = frenzy;
            ```

            That's lesson 2.8.10's third question, answered for behaviour: anything that changes while the game runs belongs in a field, not in a class, because an object's class never changes.

            **Inherit or compose?**

            - Inherit for a true, lasting is-a, with shared data and code, and keep the family shallow: every monster has a name and health.
            - Compose for behaviour that varies, that combines in many ways, or that changes while the game runs.
            - Both together is common: a small Monster base class can still hold its attack and movement as parts.

            **The rules:**

            1. Find each way the objects differ.
            2. Make an interface for each, with a small class for each way of doing it.
            3. Give the object a field of each interface type, set from its constructor.
            4. The object passes each job on to its part.
            5. To change behaviour while the game runs, swap the part.
            6. Keep inheritance for a true, lasting is-a, and keep it shallow.

            **Common mistakes:**

            - A class for every mix: FlyingBiter, WalkingBiter, FlyingFireBreather, and nine more when the burrowers arrive.
            - Trying to inherit twice: `class Drake : Flyer, FireBreather` is **CS1721**, Class 'Drake' cannot have multiple base classes: 'Flyer' and 'FireBreather'.
            - Giving the part's field a class type. With `private Club _attack`, `_attack = new Frenzy();` is **CS0029**, Cannot implicitly convert type 'Frenzy' to 'Club'. Use the interface.
            - Making the part public with a public set, so any code can swap it at any time. Give the holder a method that says what happened, such as Enrage.
            """,
        UnderTheHood = """
            Design Patterns, the 1994 book that lesson 2.8.10 mentioned, put it as "favour object composition over class inheritance". An object that holds a swappable part for one of its jobs is one of that book's patterns, which unit 11.4 calls the strategy pattern.

            Why are parts so flexible? Inheritance is fixed when the program is compiled, and a class has only one base class. Parts are chosen while it runs, one per field, and a class can hold as many as it likes. Nine kinds of monster come from six parts and one class, and every new part works with all the others straight away.

            The cost is small: one more object for each part, and one more call when the holder passes a job on. The holder also needs a line for each job it passes on, usually a short method. That's a fair price for never needing FlyingFireBreather.

            Unity is built this way. In Part 5, a thing in a scene is mostly a holder for components, parts such as one for health and one for movement, and you build different things by attaching different parts. The habit you practise here, choosing parts instead of families, is the one Unity expects.
            """,
        Examples =
        [
            new WorkedExample(
                "Monsters built from parts",
                """
                var bat = new Monster("cave bat", new Bite(), new Flying());
                var drake = new Monster("ember drake", new FireBreath(), new Flying());
                var wolf = new Monster("grey wolf", new Bite(), new Walking());
                bat.Act();
                drake.Act();
                wolf.Act();

                interface IAttack
                {
                    string Verb { get; }
                    int Damage { get; }
                }

                interface IMovement
                {
                    string Verb { get; }
                }

                class Bite : IAttack
                {
                    public string Verb => "bites";
                    public int Damage => 6;
                }

                class FireBreath : IAttack
                {
                    public string Verb => "breathes fire";
                    public int Damage => 15;
                }

                class Flying : IMovement
                {
                    public string Verb => "swoops down";
                }

                class Walking : IMovement
                {
                    public string Verb => "pads closer";
                }

                class Monster(string name, IAttack attack, IMovement movement)
                {
                    public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                }
                """,
                """
                This prints:

                ```text
                The cave bat swoops down and bites for 6.
                The ember drake swoops down and breathes fire for 15.
                The grey wolf pads closer and bites for 6.
                ```

                Each monster is made by choosing its parts. Act builds its sentence from them: the movement's Verb, then the attack's Verb and Damage. Monster never asks which parts it has.

                Four parts can make four kinds of monster, two attacks times two movements, and this program uses three of them. A family of classes would need a class for each.

                **Try this:** make a fourth monster, a fire wolf, from parts that already exist. It needs no new class at all.
                """),
            new WorkedExample(
                "The troll loses its temper",
                """
                var troll = new Monster("hill troll", new Club());
                troll.Attack();
                troll.Enrage(new Frenzy());
                troll.Attack();

                interface IAttack
                {
                    string Verb { get; }
                    int Damage { get; }
                }

                class Club : IAttack
                {
                    public string Verb => "swings its club";
                    public int Damage => 12;
                }

                class Frenzy : IAttack
                {
                    public string Verb => "flails wildly";
                    public int Damage => 20;
                }

                class Monster(string name, IAttack attack)
                {
                    private IAttack _attack = attack;

                    public void Enrage(IAttack frenzy)
                    {
                        Console.WriteLine($"The {name} roars with rage!");
                        _attack = frenzy;
                    }

                    public void Attack() => Console.WriteLine($"The {name} {_attack.Verb} for {_attack.Damage}.");
                }
                """,
                """
                This prints:

                ```text
                The hill troll swings its club for 12.
                The hill troll roars with rage!
                The hill troll flails wildly for 20.
                ```

                The troll keeps its attack in a field, `_attack`, set from the constructor. Enrage puts a different part in it. It's the same troll object, with the same health and name; only its way of attacking has changed.

                With inheritance, an enraged troll would have to be a new EnragedTroll object, and a new object starts with full health.

                **Try this:** add a method `CalmDown(IAttack club)` and use it to put the club back after one wild swing.
                """),
            new WorkedExample(
                "A hero's stance",
                """
                var ayla = new Hero("Ayla", 100, new Steady());
                ayla.TakeHit(20);
                ayla.ChangeStance(new Guarded());
                ayla.TakeHit(20);

                interface IStance
                {
                    string Name { get; }
                    int Reduce(int damage);
                }

                class Steady : IStance
                {
                    public string Name => "steady";
                    public int Reduce(int damage) => damage;
                }

                class Guarded : IStance
                {
                    public string Name => "guarded";
                    public int Reduce(int damage) => damage / 2;
                }

                class Hero(string name, int health, IStance stance)
                {
                    private IStance _stance = stance;

                    public int Health { get; private set; } = health;

                    public void ChangeStance(IStance newStance) => _stance = newStance;

                    public void TakeHit(int damage)
                    {
                        int taken = _stance.Reduce(damage);
                        Health = Math.Max(Health - taken, 0);
                        Console.WriteLine($"{name}, {_stance.Name}, takes {taken}: {Health} left");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla, steady, takes 20: 80 left
                Ayla, guarded, takes 10: 70 left
                ```

                Parts aren't just for monsters. A stance is a part the player swaps between fights, or in the middle of one. Hero passes the question "how much of this hit gets through?" to whichever stance it holds.

                A new stance is a new class, and Hero never changes: composition and the open-closed principle working together.

                **Try this:** add a `Reckless` stance that takes 5 more than every hit, and switch to it for a third hit.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wasp = new Monster("marsh wasp", new Sting(), new Flying());
                wasp.Act();

                interface IAttack
                {
                    string Verb { get; }
                    int Damage { get; }
                }

                interface IMovement
                {
                    string Verb { get; }
                }

                class Sting : IAttack
                {
                    public string Verb => "stings";
                    public int Damage => 4;
                }

                class Flying : IMovement
                {
                    public string Verb => "swoops down";
                }

                class Monster(string name, IAttack attack, IMovement movement)
                {
                    public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                }
                """,
                "What does this print?",
                ["The marsh wasp swoops down and stings for 4.", "The marsh wasp stings and swoops down for 4.", "The marsh wasp Flying and Sting for 4.", "The marsh wasp swoops down and stings for Damage."],
                0,
                "Act asks the movement for its Verb, then the attack for its Verb and Damage, and builds the sentence in that order."),
            new PredictQuestion(
                """
                var troll = new Monster("hill troll", new Club());
                troll.Enrage(new Frenzy());
                troll.Enrage(new Club());
                troll.Attack();

                interface IAttack
                {
                    string Verb { get; }
                    int Damage { get; }
                }

                class Club : IAttack
                {
                    public string Verb => "swings its club";
                    public int Damage => 12;
                }

                class Frenzy : IAttack
                {
                    public string Verb => "flails wildly";
                    public int Damage => 20;
                }

                class Monster(string name, IAttack attack)
                {
                    private IAttack _attack = attack;

                    public void Enrage(IAttack frenzy) => _attack = frenzy;

                    public void Attack() => Console.WriteLine($"The {name} {_attack.Verb} for {_attack.Damage}.");
                }
                """,
                "What does this print?",
                ["The hill troll swings its club for 12.", "The hill troll flails wildly for 20.", "Both lines, one after the other", "Nothing: Enrage can only be used once"],
                0,
                "The field holds whichever part was put in it last. The second call put a club back, so the troll attacks with the club."),
            new PredictQuestion(
                """
                class Flyer
                {
                    public string Move() => "swoops down";
                }

                class FireBreather
                {
                    public int Damage => 15;
                }

                class Drake : Flyer, FireBreather
                {
                }
                """,
                "What does the compiler say?",
                ["Error CS1721: Drake can't have more than one base class", "Nothing: Drake gets both sets of members", "Error CS0535: Drake doesn't implement FireBreather", "A warning that Move is hidden"],
                0,
                "A class has exactly one base class. To combine abilities, a drake holds parts that do each job."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A new part, a new monster",
                Prompt = """
                    Add an attack part called `Sting`, whose Verb is `stings` and whose Damage is 4, and a fourth monster: a marsh wasp that stings and flies. Act it after the others. Monster doesn't change. It should print:

                    ```text
                    The cave bat swoops down and bites for 6.
                    The ember drake swoops down and breathes fire for 15.
                    The grey wolf pads closer and bites for 6.
                    The marsh wasp swoops down and stings for 4.
                    ```
                    """,
                StarterCode = """
                    var bat = new Monster("cave bat", new Bite(), new Flying());
                    var drake = new Monster("ember drake", new FireBreath(), new Flying());
                    var wolf = new Monster("grey wolf", new Bite(), new Walking());
                    bat.Act();
                    drake.Act();
                    wolf.Act();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    interface IMovement
                    {
                        string Verb { get; }
                    }

                    class Bite : IAttack
                    {
                        public string Verb => "bites";
                        public int Damage => 6;
                    }

                    class FireBreath : IAttack
                    {
                        public string Verb => "breathes fire";
                        public int Damage => 15;
                    }

                    class Flying : IMovement
                    {
                        public string Verb => "swoops down";
                    }

                    class Walking : IMovement
                    {
                        public string Verb => "pads closer";
                    }

                    class Monster(string name, IAttack attack, IMovement movement)
                    {
                        public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                    }
                    """,
                ExpectedOutput = "The cave bat swoops down and bites for 6.\nThe ember drake swoops down and breathes fire for 15.\nThe grey wolf pads closer and bites for 6.\nThe marsh wasp swoops down and stings for 4.",
                MustContain = ["class Sting : IAttack", "new Sting()"],
                Hint = "Copy the shape of Bite for the new part. The wasp is new Monster(\"marsh wasp\", new Sting(), new Flying()).",
                Solution = """
                    var bat = new Monster("cave bat", new Bite(), new Flying());
                    var drake = new Monster("ember drake", new FireBreath(), new Flying());
                    var wolf = new Monster("grey wolf", new Bite(), new Walking());
                    var wasp = new Monster("marsh wasp", new Sting(), new Flying());
                    bat.Act();
                    drake.Act();
                    wolf.Act();
                    wasp.Act();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    interface IMovement
                    {
                        string Verb { get; }
                    }

                    class Bite : IAttack
                    {
                        public string Verb => "bites";
                        public int Damage => 6;
                    }

                    class FireBreath : IAttack
                    {
                        public string Verb => "breathes fire";
                        public int Damage => 15;
                    }

                    class Sting : IAttack
                    {
                        public string Verb => "stings";
                        public int Damage => 4;
                    }

                    class Flying : IMovement
                    {
                        public string Verb => "swoops down";
                    }

                    class Walking : IMovement
                    {
                        public string Verb => "pads closer";
                    }

                    class Monster(string name, IAttack attack, IMovement movement)
                    {
                        public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e2",
                Tier = ExerciseTier.Core,
                Title = "One part each",
                Prompt = """
                    Write an interface `IAttack` with a read-only `string Verb` and `int Damage`, and two parts: `Bite` (bites, 6) and `Claw` (rakes with its claws, 8). Then write a `Monster` made with a name and an `IAttack attack`, with a method `Attack()` that passes the job to its part. A grey wolf bites and a cave bear claws:

                    ```text
                    The grey wolf bites for 6.
                    The cave bear rakes with its claws for 8.
                    ```
                    """,
                ExpectedOutput = "The grey wolf bites for 6.\nThe cave bear rakes with its claws for 8.",
                MustContain = ["interface IAttack", "class Bite : IAttack", "class Claw : IAttack", "IAttack attack"],
                MustNotContain = ["for 6", "for 8"],
                Hint = "Monster is one class, not a family: class Monster(string name, IAttack attack). Attack builds its line from attack.Verb and attack.Damage.",
                Solution = """
                    var wolf = new Monster("grey wolf", new Bite());
                    var bear = new Monster("cave bear", new Claw());
                    wolf.Attack();
                    bear.Attack();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Bite : IAttack
                    {
                        public string Verb => "bites";
                        public int Damage => 6;
                    }

                    class Claw : IAttack
                    {
                        public string Verb => "rakes with its claws";
                        public int Damage => 8;
                    }

                    class Monster(string name, IAttack attack)
                    {
                        public void Attack() => Console.WriteLine($"The {name} {attack.Verb} for {attack.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Light to see by",
                Prompt = """
                    An explorer carries a light, and the light decides how far she can see. Write an interface `ILight` with a read-only `string Name` and `int Reach`, and two parts: `Torch` (a torch, reach 2) and `Lantern` (a lantern, reach 4). Then write an `Explorer` made with a name and an `ILight light`, with a method `LookAround()`. Wren carries a torch and Cole a lantern:

                    ```text
                    Wren lifts a torch and sees 2 rooms ahead.
                    Cole lifts a lantern and sees 4 rooms ahead.
                    ```
                    """,
                ExpectedOutput = "Wren lifts a torch and sees 2 rooms ahead.\nCole lifts a lantern and sees 4 rooms ahead.",
                MustContain = ["interface ILight", "class Torch : ILight", "class Lantern : ILight", "ILight light"],
                MustNotContain = ["sees 2", "sees 4"],
                Hint = "Same shape as the monsters: the light is a part, handed in through the constructor, and LookAround reads its Name and Reach.",
                Solution = """
                    var wren = new Explorer("Wren", new Torch());
                    var cole = new Explorer("Cole", new Lantern());
                    wren.LookAround();
                    cole.LookAround();

                    interface ILight
                    {
                        string Name { get; }
                        int Reach { get; }
                    }

                    class Torch : ILight
                    {
                        public string Name => "a torch";
                        public int Reach => 2;
                    }

                    class Lantern : ILight
                    {
                        public string Name => "a lantern";
                        public int Reach => 4;
                    }

                    class Explorer(string name, ILight light)
                    {
                        public void LookAround() => Console.WriteLine($"{name} lifts {light.Name} and sees {light.Reach} rooms ahead.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The ogre finds a boulder",
                Prompt = """
                    Write an interface `IAttack` with a read-only `string Verb` and `int Damage`, and two parts: `Fists` (punches, 7) and `Boulder` (hurls a boulder, 18). Write a `Monster` made with a name and an IAttack, that keeps its attack in a private field, with `Attack()` and `Swap(IAttack newAttack)`, which puts a new part in the field.

                    The ogre punches, tears up a boulder (print that line from the top of the program), swaps, and attacks again:

                    ```text
                    The ogre punches for 7.
                    The ogre tears up a boulder!
                    The ogre hurls a boulder for 18.
                    ```
                    """,
                ExpectedOutput = "The ogre punches for 7.\nThe ogre tears up a boulder!\nThe ogre hurls a boulder for 18.",
                MustContain = ["interface IAttack", "class Fists : IAttack", "class Boulder : IAttack", "private IAttack", "Swap("],
                MustNotContain = ["for 7", "for 18"],
                Hint = "The field is private IAttack _attack = attack;, set from the constructor. Swap assigns the new part to it, and Attack always reads the field.",
                Solution = """
                    var ogre = new Monster("ogre", new Fists());
                    ogre.Attack();
                    Console.WriteLine("The ogre tears up a boulder!");
                    ogre.Swap(new Boulder());
                    ogre.Attack();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Fists : IAttack
                    {
                        public string Verb => "punches";
                        public int Damage => 7;
                    }

                    class Boulder : IAttack
                    {
                        public string Verb => "hurls a boulder";
                        public int Damage => 18;
                    }

                    class Monster(string name, IAttack attack)
                    {
                        private IAttack _attack = attack;

                        public void Swap(IAttack newAttack) => _attack = newAttack;

                        public void Attack() => Console.WriteLine($"The {name} {_attack.Verb} for {_attack.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two kinds of part",
                Prompt = """
                    Without looking back, write two interfaces, `IAttack` (a `Verb` and a `Damage`) and `IMovement` (a `Verb`), and a single `Monster` class made with a name, an attack and a movement, whose `Act()` builds its line from both parts. Write the parts you need for these three monsters:

                    ```text
                    The marsh wasp buzzes in and stings for 4.
                    The ember drake swoops down and breathes fire for 15.
                    The sand wyrm bursts from the ground and stings for 4.
                    ```
                    """,
                ExpectedOutput = "The marsh wasp buzzes in and stings for 4.\nThe ember drake swoops down and breathes fire for 15.\nThe sand wyrm bursts from the ground and stings for 4.",
                MustContain = ["interface IAttack", "interface IMovement", "IAttack attack", "IMovement movement"],
                MustNotContain = ["for 4", "for 15", ": Monster"],
                Hint = "Two attacks (Sting and FireBreath) and three movements (Buzzing, Flying and Burrowing). The wasp and the wyrm share the Sting part.",
                Solution = """
                    var wasp = new Monster("marsh wasp", new Sting(), new Buzzing());
                    var drake = new Monster("ember drake", new FireBreath(), new Flying());
                    var wyrm = new Monster("sand wyrm", new Sting(), new Burrowing());
                    wasp.Act();
                    drake.Act();
                    wyrm.Act();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    interface IMovement
                    {
                        string Verb { get; }
                    }

                    class Sting : IAttack
                    {
                        public string Verb => "stings";
                        public int Damage => 4;
                    }

                    class FireBreath : IAttack
                    {
                        public string Verb => "breathes fire";
                        public int Damage => 15;
                    }

                    class Buzzing : IMovement
                    {
                        public string Verb => "buzzes in";
                    }

                    class Flying : IMovement
                    {
                        public string Verb => "swoops down";
                    }

                    class Burrowing : IMovement
                    {
                        public string Verb => "bursts from the ground";
                    }

                    class Monster(string name, IAttack attack, IMovement movement)
                    {
                        public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From a family to parts",
                Prompt = """
                    Every mix of attack and movement here has its own class, and the next burrower will need three more. Rebuild it with parts: interfaces `IAttack` and `IMovement`, a part class for each way of attacking and moving, and one `Monster` class, not abstract and with no derived classes. It still prints:

                    ```text
                    The cave bat swoops down and bites for 6.
                    The grey wolf pads closer and bites for 6.
                    The ember drake swoops down and breathes fire for 15.
                    ```
                    """,
                StarterCode = """
                    Monster[] monsters = [new FlyingBiter("cave bat"), new WalkingBiter("grey wolf"), new FlyingBreather("ember drake")];
                    foreach (Monster monster in monsters)
                    {
                        monster.Act();
                    }

                    abstract class Monster(string name)
                    {
                        public string Name { get; } = name;

                        public abstract void Act();
                    }

                    class FlyingBiter(string name) : Monster(name)
                    {
                        public override void Act() => Console.WriteLine($"The {Name} swoops down and bites for 6.");
                    }

                    class WalkingBiter(string name) : Monster(name)
                    {
                        public override void Act() => Console.WriteLine($"The {Name} pads closer and bites for 6.");
                    }

                    class FlyingBreather(string name) : Monster(name)
                    {
                        public override void Act() => Console.WriteLine($"The {Name} swoops down and breathes fire for 15.");
                    }
                    """,
                ExpectedOutput = "The cave bat swoops down and bites for 6.\nThe grey wolf pads closer and bites for 6.\nThe ember drake swoops down and breathes fire for 15.",
                MustContain = ["interface IAttack", "interface IMovement"],
                MustNotContain = ["FlyingBiter", "WalkingBiter", "FlyingBreather", "abstract", ": Monster"],
                Hint = "Two attacks (Bite and FireBreath) and two movements (Flying and Walking) make every monster here. The array can stay a Monster[], filled with new Monster(...) for each.",
                Solution = """
                    Monster[] monsters =
                    [
                        new Monster("cave bat", new Bite(), new Flying()),
                        new Monster("grey wolf", new Bite(), new Walking()),
                        new Monster("ember drake", new FireBreath(), new Flying()),
                    ];

                    foreach (Monster monster in monsters)
                    {
                        monster.Act();
                    }

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    interface IMovement
                    {
                        string Verb { get; }
                    }

                    class Bite : IAttack
                    {
                        public string Verb => "bites";
                        public int Damage => 6;
                    }

                    class FireBreath : IAttack
                    {
                        public string Verb => "breathes fire";
                        public int Damage => 15;
                    }

                    class Flying : IMovement
                    {
                        public string Verb => "swoops down";
                    }

                    class Walking : IMovement
                    {
                        public string Verb => "pads closer";
                    }

                    class Monster(string name, IAttack attack, IMovement movement)
                    {
                        public void Act() => Console.WriteLine($"The {name} {movement.Verb} and {attack.Verb} for {attack.Damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Orders for a companion",
                Prompt = """
                    Between fights, the player gives a companion standing orders. Write an interface `IDoctrine` with a read-only `string Order` and `int Bonus`, and two doctrines: `Protect` (guards your back, bonus 0) and `Unleash` (charges in, bonus 5).

                    Write a `Companion` made with a name, a base damage and a doctrine, that keeps the doctrine in a private field, with `SetDoctrine(IDoctrine newDoctrine)` and `Act()`, which adds the doctrine's bonus to the base damage. Wren has a base damage of 6 and starts out protecting:

                    ```text
                    Wren guards your back and strikes for 6.
                    Wren charges in and strikes for 11.
                    ```
                    """,
                ExpectedOutput = "Wren guards your back and strikes for 6.\nWren charges in and strikes for 11.",
                MustContain = ["interface IDoctrine", "class Protect : IDoctrine", "class Unleash : IDoctrine", "SetDoctrine("],
                MustNotContain = ["for 6", "for 11", "is Unleash"],
                Hint = "Act passes two questions to the doctrine: what's the order, and what's the bonus? Companion itself never knows which doctrine it holds.",
                Solution = """
                    var wren = new Companion("Wren", 6, new Protect());
                    wren.Act();
                    wren.SetDoctrine(new Unleash());
                    wren.Act();

                    interface IDoctrine
                    {
                        string Order { get; }
                        int Bonus { get; }
                    }

                    class Protect : IDoctrine
                    {
                        public string Order => "guards your back";
                        public int Bonus => 0;
                    }

                    class Unleash : IDoctrine
                    {
                        public string Order => "charges in";
                        public int Bonus => 5;
                    }

                    class Companion(string name, int baseDamage, IDoctrine doctrine)
                    {
                        private IDoctrine _doctrine = doctrine;

                        public void SetDoctrine(IDoctrine newDoctrine) => _doctrine = newDoctrine;

                        public void Act() => Console.WriteLine($"{name} {_doctrine.Order} and strikes for {baseDamage + _doctrine.Bonus}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Hide, shell and pincers",
                Prompt = """
                    Build monsters from two kinds of part, an attack and a defence, and let them fight:

                    - `IAttack`, with a `Verb` and a `Damage`: `Bite` (bites, 6) and `Pincers` (pinches, 8).
                    - `IDefence`, with `int Reduce(int damage)`: `Shell` halves the damage (integer division), `Hide` takes 2 off but never below 0, and `Bare` takes nothing off.
                    - `Monster`, made with a name, a health, an attack and a defence, keeping the defence in a private field. `Strike(Monster target)` tells the target to defend against its attack's damage and prints what happened. `Defend(int damage)` lets the defence reduce the damage, takes it off the health (never below 0) and gives back how much got through. `ChangeDefence(IDefence newDefence)` swaps the defence.

                    A grey wolf (25 health, bite, hide) and an armoured beetle (30 health, pincers, shell): the wolf strikes the beetle, the beetle strikes the wolf, the wolf's hide is torn away (print that from the top and change its defence to Bare), and the beetle strikes again:

                    ```text
                    The grey wolf bites the armoured beetle: 3 damage, 27 left.
                    The armoured beetle pinches the grey wolf: 6 damage, 19 left.
                    The grey wolf's hide is torn away!
                    The armoured beetle pinches the grey wolf: 8 damage, 11 left.
                    ```
                    """,
                ExpectedOutput = "The grey wolf bites the armoured beetle: 3 damage, 27 left.\nThe armoured beetle pinches the grey wolf: 6 damage, 19 left.\nThe grey wolf's hide is torn away!\nThe armoured beetle pinches the grey wolf: 8 damage, 11 left.",
                MustContain = ["interface IAttack", "interface IDefence", "class Shell : IDefence", "class Hide : IDefence", "class Bare : IDefence", "ChangeDefence("],
                MustNotContain = ["27 left", "19 left", "11 left", "is Shell", "is Hide"],
                Hint = "Strike doesn't change the target's health itself: it calls target.Defend(attack.Damage) and prints using what Defend gives back and the target's Health afterwards.",
                Solution = """
                    var wolf = new Monster("grey wolf", 25, new Bite(), new Hide());
                    var beetle = new Monster("armoured beetle", 30, new Pincers(), new Shell());

                    wolf.Strike(beetle);
                    beetle.Strike(wolf);
                    Console.WriteLine("The grey wolf's hide is torn away!");
                    wolf.ChangeDefence(new Bare());
                    beetle.Strike(wolf);

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    interface IDefence
                    {
                        int Reduce(int damage);
                    }

                    class Bite : IAttack
                    {
                        public string Verb => "bites";
                        public int Damage => 6;
                    }

                    class Pincers : IAttack
                    {
                        public string Verb => "pinches";
                        public int Damage => 8;
                    }

                    class Shell : IDefence
                    {
                        public int Reduce(int damage) => damage / 2;
                    }

                    class Hide : IDefence
                    {
                        public int Reduce(int damage) => Math.Max(damage - 2, 0);
                    }

                    class Bare : IDefence
                    {
                        public int Reduce(int damage) => damage;
                    }

                    class Monster(string name, int health, IAttack attack, IDefence defence)
                    {
                        private IDefence _defence = defence;

                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void ChangeDefence(IDefence newDefence) => _defence = newDefence;

                        public void Strike(Monster target)
                        {
                            int dealt = target.Defend(attack.Damage);
                            Console.WriteLine($"The {Name} {attack.Verb} the {target.Name}: {dealt} damage, {target.Health} left.");
                        }

                        public int Defend(int damage)
                        {
                            int taken = _defence.Reduce(damage);
                            Health = Math.Max(Health - taken, 0);
                            return taken;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.6.d1",
                Prompt = """
                    The troll's attack is kept in a field of class type, so it can only ever hold a club: **CS0029**, Cannot implicitly convert type 'Frenzy' to 'Club'. Fix the types so any attack fits, and it prints:

                    ```text
                    The hill troll swings its club for 12.
                    The hill troll roars with rage!
                    The hill troll flails wildly for 20.
                    ```
                    """,
                BrokenCode = """
                    var troll = new Monster("hill troll", new Club());
                    troll.Attack();
                    troll.Enrage(new Frenzy());
                    troll.Attack();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Club : IAttack
                    {
                        public string Verb => "swings its club";
                        public int Damage => 12;
                    }

                    class Frenzy : IAttack
                    {
                        public string Verb => "flails wildly";
                        public int Damage => 20;
                    }

                    class Monster(string name, Club club)
                    {
                        private Club _attack = club;

                        public void Enrage(Frenzy frenzy)
                        {
                            Console.WriteLine($"The {name} roars with rage!");
                            _attack = frenzy;
                        }

                        public void Attack() => Console.WriteLine($"The {name} {_attack.Verb} for {_attack.Damage}.");
                    }
                    """,
                ExpectedOutput = "The hill troll swings its club for 12.\nThe hill troll roars with rage!\nThe hill troll flails wildly for 20.",
                Hint = "A part's field, and the parameters that fill it, should have the interface's type: IAttack. Then a club, a frenzy or any attack written later fits.",
                Solution = """
                    var troll = new Monster("hill troll", new Club());
                    troll.Attack();
                    troll.Enrage(new Frenzy());
                    troll.Attack();

                    interface IAttack
                    {
                        string Verb { get; }
                        int Damage { get; }
                    }

                    class Club : IAttack
                    {
                        public string Verb => "swings its club";
                        public int Damage => 12;
                    }

                    class Frenzy : IAttack
                    {
                        public string Verb => "flails wildly";
                        public int Damage => 20;
                    }

                    class Monster(string name, IAttack attack)
                    {
                        private IAttack _attack = attack;

                        public void Enrage(IAttack frenzy)
                        {
                            Console.WriteLine($"The {name} roars with rage!");
                            _attack = frenzy;
                        }

                        public void Attack() => Console.WriteLine($"The {name} {_attack.Verb} for {_attack.Damage}.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does composition over inheritance mean?",
                null,
                ["Preferring to build objects from parts they hold over making deep families of classes", "Never using inheritance at all", "Writing every class inside another class", "Giving every class at least one interface"],
                0,
                "It's a preference, not a ban. Parts are the first choice for behaviour; inheritance stays for a true, lasting is-a."),
            new QuizQuestion(
                "Monsters have three ways to attack and three ways to move. To make every mix, how many classes does each approach need?",
                null,
                ["Nine derived classes with inheritance, or six parts and one Monster with composition", "Nine either way", "Three either way", "Six derived classes with inheritance, or nine parts with composition"],
                0,
                "Inheritance needs a class per mix: 3 × 3. Parts need a class per way of doing each job: 3 + 3, and they combine freely."),
            new QuizQuestion(
                "A troll becomes enraged mid-fight. Why is a part better than a class called EnragedTroll?",
                null,
                ["A part in a field can be swapped while the game runs, but an object's class can never change", "C# doesn't allow class names that start with Enraged", "Parts make the program faster", "EnragedTroll couldn't override Attack"],
                0,
                "With a class, enraging means making a new object, which loses the old one's health. Swapping a part keeps the same troll."),
            new QuizQuestion(
                "Flyer and FireBreather are both classes. What does class Drake : Flyer, FireBreather do?",
                null,
                ["It doesn't compile: error CS1721, a class can't have two base classes", "It makes a drake that can both fly and breathe fire", "It compiles with a warning", "It makes FireBreather an interface"],
                0,
                "C# allows one base class. Combine abilities by holding parts, or by implementing several interfaces."),
            new QuizQuestion(
                "When is inheritance still the right choice?",
                null,
                ["For a true, lasting is-a, with shared data and code, in a shallow family", "Whenever two classes share one method", "Whenever you want to reuse any code at all", "Never: composition always wins"],
                0,
                "Every monster really is a monster, and they share a name and health. How each one attacks is what varies, and that's a part."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.6.c1", "What is composition over inheritance?", "Preferring to build objects from parts they hold over making deep families of classes."),
            new RecapCard("2.19.6.c2", "How does an object use a behaviour part?", "It keeps the part in a field of an interface type, set from its constructor, and passes each job on to it."),
            new RecapCard("2.19.6.c3", "How do you change an object's behaviour while the game runs?", "Swap the part in its field, through a method such as Enrage. An object's class can never change."),
            new RecapCard("2.19.6.c4", "When is inheritance still right?", "For a true, lasting is-a with shared data and code, kept to a shallow family."),
        ],
    };

    private static LessonContent TellDontAsk() => new()
    {
        LessonId = "2.19.7",
        Concept = """
            Lesson 2.7.4 said that when one object needs another to change, it should tell it what happened, as in TakeDamage, and let it change itself. This lesson makes that a habit for decisions too. The habit is called **tell, don't ask**: tell an object what you want done, instead of asking for its data and deciding for it.

            Here's a shop that asks:

            ```
            if (hero.Gold >= price)
            {
                hero.Gold -= price;
                Console.WriteLine("Sold!");
            }
            ```

            The rule "you can't spend gold you don't have" lives in the shop. The inn needs it too, and the trainer, and the stable, so it gets copied. One day the trainer's copy forgets the check, and a hero's gold goes below 0. And Gold needs a public set, so any code anywhere can change it.

            Tell the hero instead: `if (hero.TrySpend(price))`. The rule lives in one place, Gold keeps its private set, and every shop, inn and trainer just tells the hero to pay.

            Think of arriving at an inn. You tell the innkeeper "a room for two nights, please". You don't walk behind the counter, read the ledger, choose a free room and write your own name in. The innkeeper knows the rules of the house, and keeps them.

            **A chest that keeps its own lock:**

            ```
            var chest = new Chest("brass key", 40);
            chest.Unlock("iron key");
            chest.Unlock("brass key");
            Console.WriteLine($"You find {chest.TakeGold()} gold.");
            Console.WriteLine($"You find {chest.TakeGold()} gold.");

            class Chest(string keyName, int gold)
            {
                private bool _locked = true;
                private int _gold = gold;

                public void Unlock(string key)
                {
                    if (key == keyName)
                    {
                        _locked = false;
                        Console.WriteLine("The lock clicks open.");
                    }
                    else
                    {
                        Console.WriteLine($"The {key} doesn't fit.");
                    }
                }

                public int TakeGold()
                {
                    if (_locked)
                    {
                        return 0;
                    }

                    int taken = _gold;
                    _gold = 0;
                    return taken;
                }
            }
            ```

            ```text
            The iron key doesn't fit.
            The lock clicks open.
            You find 40 gold.
            You find 0 gold.
            ```

            **Piece by piece:**

            - The chest keeps its lock and its gold private. Nothing outside can read which key fits, or set `_locked`.
            - Unlock is told which key the hero tries, and the chest decides, because only the chest knows its own key.
            - TakeGold is told to hand over the gold, and the chest decides how much: none while it's locked, and none the second time.
            - The code at the top never reads the chest's data to make a decision. It only tells.

            **Signs you're asking when you should tell:**

            - An if that reads an object's properties and then changes that same object.
            - The same check copied into several places, such as `gold >= price`.
            - A public set that exists only so outside code can apply a rule.
            - A chain of dots that reaches deep inside, such as `hero.Bag.Potions[0]`.

            **When asking is fine.** To show something: a character sheet reads Health to print it. To report: a leaderboard reads scores to sort them. And when the decision is the asker's own: in lesson 2.9.6, the guild decides a bounty from a monster's type, because the bounty is the guild's rule, not the monster's.

            **The rules:**

            1. Before reading an object's data to decide something, ask whose rule it is.
            2. If it's the object's own rule, give the object a method that does the whole job, such as TrySpend, Unlock or Drink.
            3. Keep setters private, so that method is the only way to change the data.
            4. A method that might not manage it gives back a bool saying whether it did, like int.TryParse.
            5. Reading data to show it or report on it is fine.

            **Common mistakes:**

            - Changing an object from outside: `hero.Gold -= price;` with a private set is **CS0272**, The property or indexer 'Hero.Gold' cannot be used in this context because the set accessor is inaccessible. The fix isn't a public set. It's a method that does the job.
            - Asking, then telling, in two steps: `if (hero.CanAfford(price)) { hero.Spend(price); }`. Every caller must remember the check. TrySpend does both in one call, so nobody can forget it.
            - A Spend that never checks, trusting every caller to have asked first.
            """,
        UnderTheHood = """
            Telling keeps the invariants of lesson 2.2.3 in one place. If gold can only change through TrySpend and Earn, then gold below 0 can only come from a bug in those two methods: two places to look, instead of every shop in the game.

            A related rule of thumb, sometimes called the Law of Demeter, says a method should only call methods on its own object, its fields, its parameters and objects it makes, not on the objects those objects hold. `hero.Bag.Potions[0].Uses--` breaks it three dots deep; `hero.DrinkPotion()` keeps it, and leaves the hero to deal with its own bag.

            Telling also makes the game easier to change. If gold one day sits in a bank as well as a purse, only TrySpend changes, and every shop keeps saying `hero.TrySpend(price)`.

            The Try pattern is .NET's own. int.TryParse, from lesson 1.4.8, tries the job and gives back whether it worked, and unit 3.2's dictionaries have TryGetValue, built the same way.
            """,
        Examples =
        [
            new WorkedExample(
                "A chest that keeps its own lock",
                """
                var chest = new Chest("brass key", 40);
                chest.Unlock("iron key");
                chest.Unlock("brass key");
                Console.WriteLine($"You find {chest.TakeGold()} gold.");
                Console.WriteLine($"You find {chest.TakeGold()} gold.");

                class Chest(string keyName, int gold)
                {
                    private bool _locked = true;
                    private int _gold = gold;

                    public void Unlock(string key)
                    {
                        if (key == keyName)
                        {
                            _locked = false;
                            Console.WriteLine("The lock clicks open.");
                        }
                        else
                        {
                            Console.WriteLine($"The {key} doesn't fit.");
                        }
                    }

                    public int TakeGold()
                    {
                        if (_locked)
                        {
                            return 0;
                        }

                        int taken = _gold;
                        _gold = 0;
                        return taken;
                    }
                }
                """,
                """
                This prints:

                ```text
                The iron key doesn't fit.
                The lock clicks open.
                You find 40 gold.
                You find 0 gold.
                ```

                The top only tells: try this key, try that one, give me the gold. Every decision happens inside the chest, with its own private data: whether a key fits, whether it's still locked, how much gold is left.

                **Try this:** move the two TakeGold lines above the Unlock lines. The chest hands over nothing while it's locked, and the top didn't need a single if to make that happen.
                """),
            new WorkedExample(
                "One rule, every shop",
                """
                var ayla = new Hero("Ayla", 10);
                Shop.Sell(ayla, "rope", 3);
                Inn.Rent(ayla, 2);
                Shop.Sell(ayla, "lantern", 12);
                Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold left.");

                class Hero(string name, int gold)
                {
                    public string Name { get; } = name;
                    public int Gold { get; private set; } = gold;

                    public bool TrySpend(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }

                static class Shop
                {
                    public static void Sell(Hero buyer, string item, int price)
                    {
                        string result = buyer.TrySpend(price) ? $"buys a {item}" : $"can't afford a {item}";
                        Console.WriteLine($"{buyer.Name} {result}.");
                    }
                }

                static class Inn
                {
                    private const int NightPrice = 1;

                    public static void Rent(Hero guest, int nights)
                    {
                        string result = guest.TrySpend(nights * NightPrice) ? $"rents a room for {nights} nights" : "sleeps in the stable";
                        Console.WriteLine($"{guest.Name} {result}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla buys a rope.
                Ayla rents a room for 2 nights.
                Ayla can't afford a lantern.
                Ayla has 5 gold left.
                ```

                The rule about spending is written once, in TrySpend. The shop and the inn each tell the hero to pay and act on the answer. Neither can change her gold any other way, because its set is private.

                The last line reads Gold, and that's fine: it's showing it, not deciding anything.

                **Try this:** add a `Trainer` that charges 4 gold to learn a move. It's one more class that says `TrySpend`, and Hero doesn't change.
                """),
            new WorkedExample(
                "Each object keeps its own rule",
                """
                var ayla = new Hero(30, 100);
                var flask = new Potion(25, 2);

                for (int i = 0; i < 3; i++)
                {
                    ayla.Drink(flask);
                }

                class Potion(int heals, int uses)
                {
                    private int _usesLeft = uses;

                    public int Heals { get; } = heals;

                    public bool TryUse()
                    {
                        if (_usesLeft == 0)
                        {
                            return false;
                        }

                        _usesLeft--;
                        return true;
                    }
                }

                class Hero(int health, int maxHealth)
                {
                    public int Health { get; private set; } = health;
                    public int MaxHealth { get; } = maxHealth;

                    public void Drink(Potion potion)
                    {
                        if (!potion.TryUse())
                        {
                            Console.WriteLine("The flask is empty.");
                            return;
                        }

                        Health = Math.Min(Health + potion.Heals, MaxHealth);
                        Console.WriteLine($"You drink: {Health}/{MaxHealth}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You drink: 55/100
                You drink: 80/100
                The flask is empty.
                ```

                Two objects, two rules. The potion decides whether it can be used, because it knows how many uses it has left. The hero decides how much health she gains, because she knows her maximum. The top just tells the hero to drink.

                Hero does read potion.Heals. That's fine: it's the hero's own rule, healing up to her maximum, that needs the number.

                **Try this:** make the flask hold 3 uses, and work out the three lines before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero(10);
                Console.WriteLine(hero.TrySpend(4));
                Console.WriteLine(hero.TrySpend(7));
                Console.WriteLine(hero.TrySpend(6));
                Console.WriteLine(hero.Gold);

                class Hero(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public bool TrySpend(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["True, False, True, then 0", "True, True, False, then -1", "True, False, False, then 6", "False, False, True, then 4"],
                0,
                "10 - 4 leaves 6. 7 is more than 6, so that's refused and nothing changes. 6 is not more than 6, so it's paid, leaving 0."),
            new PredictQuestion(
                """
                var hero = new Hero(12);
                hero.Gold -= 5;

                class Hero(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public bool TrySpend(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0272: Gold's set accessor is inaccessible", "Nothing: -= only reads Gold", "Error CS0200: Gold is read-only", "Nothing until the program runs"],
                0,
                "-= reads Gold and then sets it, and the set is private. The private set is what makes TrySpend the only way to spend."),
            new PredictQuestion(
                """
                class Door(string keyName)
                {
                    public bool IsLocked { get; private set; } = true;

                    public bool Unlock(string key)
                    {
                        if (key == keyName)
                        {
                            IsLocked = false;
                        }

                        return !IsLocked;
                    }
                }
                """,
                "The hero tries an iron key on this door. Which line belongs in the code that uses it?",
                ["bool opened = door.Unlock(\"iron key\");", "door.IsLocked = false;", "if (door.KeyName == \"iron key\") { door.IsLocked = false; }", "door.keyName = \"iron key\";"],
                0,
                "Tell the door, and let it decide. IsLocked's set is private, KeyName doesn't exist, and keyName is the door's own: each of the others tries to make the door's decision for it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Tell the hero to pay",
                Prompt = """
                    The top of this program asks for Ayla's gold, decides, and sets it, which is why Gold needs a public set. Give Hero a method `bool TrySpend(int amount)` that does the whole job, make Gold's set private, and have the top tell the hero to pay. It still prints:

                    ```text
                    Sold: rope.
                    Gold left: 7
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 10);
                    int price = 3;

                    if (ayla.Gold >= price)
                    {
                        ayla.Gold -= price;
                        Console.WriteLine("Sold: rope.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold.");
                    }

                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; } = gold;
                    }
                    """,
                ExpectedOutput = "Sold: rope.\nGold left: 7",
                MustContain = ["TrySpend(", "private set"],
                MustNotContain = [".Gold -=", ".Gold >="],
                Hint = "TrySpend gives back false when the amount is more than the gold; otherwise it takes the gold and gives back true. The top's if then becomes if (ayla.TrySpend(price)).",
                Solution = """
                    var ayla = new Hero("Ayla", 10);
                    int price = 3;

                    if (ayla.TrySpend(price))
                    {
                        Console.WriteLine("Sold: rope.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold.");
                    }

                    Console.WriteLine($"Gold left: {ayla.Gold}");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A purse that decides",
                Prompt = """
                    Write a class `Purse`, made with some gold, with a property `Gold` (private set), a method `Earn(int amount)` and a method `bool TrySpend(int amount)` that only spends when there's enough. Start with 5 gold. Buy bread for 3, try to buy a map for 4, earn 10, buy the map, then print the gold:

                    ```text
                    Bought bread: True
                    Bought a map: False
                    Bought a map: True
                    Gold: 8
                    ```
                    """,
                ExpectedOutput = "Bought bread: True\nBought a map: False\nBought a map: True\nGold: 8",
                MustContain = ["class Purse", "bool TrySpend(int amount)", "private set"],
                MustNotContain = [".Gold -=", "Gold: 8"],
                Hint = "Print what TrySpend gives back: $\"Bought bread: {purse.TrySpend(3)}\". A bool prints as True or False.",
                Solution = """
                    var purse = new Purse(5);
                    Console.WriteLine($"Bought bread: {purse.TrySpend(3)}");
                    Console.WriteLine($"Bought a map: {purse.TrySpend(4)}");
                    purse.Earn(10);
                    Console.WriteLine($"Bought a map: {purse.TrySpend(4)}");
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += amount;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A torch that burns down",
                Prompt = """
                    Write a class `Torch`, made with an amount of fuel kept in a private field, with a method `Burn()`. While there's fuel, Burn uses 1 and says how much is left; when there's none, it says the torch has gone out. Nothing outside the torch reads or changes the fuel. Burn a torch with 2 fuel three times:

                    ```text
                    The torch burns. Fuel left: 1
                    The torch burns. Fuel left: 0
                    The torch has gone out.
                    ```
                    """,
                ExpectedOutput = "The torch burns. Fuel left: 1\nThe torch burns. Fuel left: 0\nThe torch has gone out.",
                MustContain = ["class Torch", "Burn()"],
                MustNotContain = ["Fuel left: 1", ".Fuel"],
                Hint = "Burn checks the fuel first. If it's 0, it prints the last line and returns; otherwise it takes 1 off and prints what's left.",
                Solution = """
                    var torch = new Torch(2);
                    for (int i = 0; i < 3; i++)
                    {
                        torch.Burn();
                    }

                    class Torch(int fuel)
                    {
                        private int _fuel = fuel;

                        public void Burn()
                        {
                            if (_fuel == 0)
                            {
                                Console.WriteLine("The torch has gone out.");
                                return;
                            }

                            _fuel--;
                            Console.WriteLine($"The torch burns. Fuel left: {_fuel}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e4",
                Tier = ExerciseTier.Core,
                Title = "A door that knows its key",
                Prompt = """
                    Write a class `Door`, made with the name of the key that fits, with a method `Unlock(string key)`. The door keeps whether it's locked in a private field, starting locked, and decides everything itself: a key that doesn't fit, the right key, or a door that's already open. Try an iron key, then a brass key, then the brass key again:

                    ```text
                    The iron key doesn't fit.
                    The brass key turns. The door is unlocked.
                    The door is already unlocked.
                    ```
                    """,
                ExpectedOutput = "The iron key doesn't fit.\nThe brass key turns. The door is unlocked.\nThe door is already unlocked.",
                MustContain = ["class Door", "Unlock(string key)"],
                MustNotContain = ["iron key doesn't", "brass key turns", "{ get; set; }"],
                Hint = "Check the already-unlocked case first, then whether the key matches the one the door was made with. Build the messages from key with $\"...\".",
                Solution = """
                    var door = new Door("brass key");
                    door.Unlock("iron key");
                    door.Unlock("brass key");
                    door.Unlock("brass key");

                    class Door(string keyName)
                    {
                        private bool _locked = true;

                        public void Unlock(string key)
                        {
                            if (!_locked)
                            {
                                Console.WriteLine("The door is already unlocked.");
                            }
                            else if (key == keyName)
                            {
                                _locked = false;
                                Console.WriteLine($"The {key} turns. The door is unlocked.");
                            }
                            else
                            {
                                Console.WriteLine($"The {key} doesn't fit.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the chest",
                Prompt = """
                    Without looking back, write a class `Chest`, made with the name of its key and an amount of gold, both kept private, with `Unlock(string key)` and `int TakeGold()`. TakeGold hands over nothing while the chest is locked, and nothing once it's empty. Try a bone key, then the silver key, then take the gold twice:

                    ```text
                    The bone key doesn't fit.
                    The lock clicks open.
                    You find 25 gold.
                    You find 0 gold.
                    ```
                    """,
                ExpectedOutput = "The bone key doesn't fit.\nThe lock clicks open.\nYou find 25 gold.\nYou find 0 gold.",
                MustContain = ["class Chest", "Unlock(", "TakeGold()"],
                MustNotContain = ["25 gold", "{ get; set; }"],
                Hint = "TakeGold returns 0 if the chest is locked. Otherwise it remembers the gold in a local variable, sets the field to 0, and returns what it remembered.",
                Solution = """
                    var chest = new Chest("silver key", 25);
                    chest.Unlock("bone key");
                    chest.Unlock("silver key");
                    Console.WriteLine($"You find {chest.TakeGold()} gold.");
                    Console.WriteLine($"You find {chest.TakeGold()} gold.");

                    class Chest(string keyName, int gold)
                    {
                        private bool _locked = true;
                        private int _gold = gold;

                        public void Unlock(string key)
                        {
                            if (key == keyName)
                            {
                                _locked = false;
                                Console.WriteLine("The lock clicks open.");
                            }
                            else
                            {
                                Console.WriteLine($"The {key} doesn't fit.");
                            }
                        }

                        public int TakeGold()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Use the flask, don't count its uses",
                Prompt = """
                    The loop asks the flask how many uses it has, decides, and takes one off itself, which is why Uses has a public set. Give Potion a method `bool TryUse()` that does that job, make the set private, and have the loop tell the flask to be used. It still prints:

                    ```text
                    You drink: 55/100
                    You drink: 80/100
                    The flask is empty.
                    ```
                    """,
                StarterCode = """
                    var flask = new Potion(25, 2);
                    int health = 30;

                    for (int i = 0; i < 3; i++)
                    {
                        if (flask.Uses > 0)
                        {
                            flask.Uses--;
                            health = Math.Min(health + flask.Heals, 100);
                            Console.WriteLine($"You drink: {health}/100");
                        }
                        else
                        {
                            Console.WriteLine("The flask is empty.");
                        }
                    }

                    class Potion(int heals, int uses)
                    {
                        public int Heals { get; } = heals;
                        public int Uses { get; set; } = uses;
                    }
                    """,
                ExpectedOutput = "You drink: 55/100\nYou drink: 80/100\nThe flask is empty.",
                MustContain = ["TryUse()"],
                MustNotContain = [".Uses--", ".Uses >", "Uses { get; set; }"],
                Hint = "TryUse is like TrySpend: give back false when there are no uses left; otherwise take one off and give back true. The loop's if becomes if (flask.TryUse()).",
                Solution = """
                    var flask = new Potion(25, 2);
                    int health = 30;

                    for (int i = 0; i < 3; i++)
                    {
                        if (flask.TryUse())
                        {
                            health = Math.Min(health + flask.Heals, 100);
                            Console.WriteLine($"You drink: {health}/100");
                        }
                        else
                        {
                            Console.WriteLine("The flask is empty.");
                        }
                    }

                    class Potion(int heals, int uses)
                    {
                        public int Heals { get; } = heals;
                        public int Uses { get; private set; } = uses;

                        public bool TryUse()
                        {
                            if (Uses == 0)
                            {
                                return false;
                            }

                            Uses--;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A quest that counts for itself",
                Prompt = """
                    Write a class `Quest`, made with the creature to hunt and how many are needed, with a method `RecordKill(string killed)`. The game tells the quest about every kill, and the quest decides: kills of other creatures don't count, and once it's complete, nothing more counts. Each kill that counts prints the progress, and the one that completes it also prints `Quest complete!`.

                    Hunt 3 wolves, and tell the quest about these kills, in order: wolf, boar, wolf, wolf, wolf.

                    ```text
                    Progress: 1/3
                    Progress: 2/3
                    Progress: 3/3
                    Quest complete!
                    ```
                    """,
                ExpectedOutput = "Progress: 1/3\nProgress: 2/3\nProgress: 3/3\nQuest complete!",
                MustContain = ["class Quest", "RecordKill("],
                MustNotContain = ["Progress: 1", ".Kills", "{ get; set; }"],
                Hint = "Keep the count in a private field. RecordKill returns straight away if the creature is wrong or the count has reached what's needed; otherwise it counts, prints, and checks whether that finished it.",
                Solution = """
                    var quest = new Quest("wolf", 3);
                    string[] kills = ["wolf", "boar", "wolf", "wolf", "wolf"];

                    foreach (string killed in kills)
                    {
                        quest.RecordKill(killed);
                    }

                    class Quest(string creature, int needed)
                    {
                        private int _kills = 0;

                        public void RecordKill(string killed)
                        {
                            if (killed != creature || _kills == needed)
                            {
                                return;
                            }

                            _kills++;
                            Console.WriteLine($"Progress: {_kills}/{needed}");
                            if (_kills == needed)
                            {
                                Console.WriteLine("Quest complete!");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Booking rooms",
                Prompt = """
                    Write a `Purse`, made with some gold, with `Gold` (private set) and `bool TrySpend(int amount)`. Then write an `Inn`, made with a number of free rooms, with a property `FreeRooms` (private set) and a method `Book(string guest, int nights, Purse purse)`. A night costs 1 gold. Book decides everything:

                    - If no room is free, it prints `No rooms left for ...` and stops.
                    - Otherwise it tells the purse to pay. If it can't, it prints `... can't pay.` and stops.
                    - Otherwise it takes a room and prints `... books ... nights.`

                    The inn never reads or sets the purse's gold. An inn with 2 rooms: Ayla (3 gold) books 2 nights, Bram (1 gold) 3 nights, Cole (5 gold) 2 nights and Wren (9 gold) 1 night. Then print the free rooms and Ayla's gold:

                    ```text
                    Ayla books 2 nights.
                    Bram can't pay.
                    Cole books 2 nights.
                    No rooms left for Wren.
                    Rooms free: 0
                    Ayla has 1 gold left.
                    ```
                    """,
                ExpectedOutput = "Ayla books 2 nights.\nBram can't pay.\nCole books 2 nights.\nNo rooms left for Wren.\nRooms free: 0\nAyla has 1 gold left.",
                MustContain = ["class Purse", "class Inn", "TrySpend(", "Book("],
                MustNotContain = [".Gold -=", ".Gold >=", ".Gold <", "books 2", "Rooms free: 0"],
                Hint = "Keep Ayla's purse in a variable, so you can show its gold at the end. Inside Book, check the rooms first, then if (!purse.TrySpend(nights * NightPrice)).",
                Solution = """
                    var inn = new Inn(2);
                    var ayla = new Purse(3);

                    inn.Book("Ayla", 2, ayla);
                    inn.Book("Bram", 3, new Purse(1));
                    inn.Book("Cole", 2, new Purse(5));
                    inn.Book("Wren", 1, new Purse(9));

                    Console.WriteLine($"Rooms free: {inn.FreeRooms}");
                    Console.WriteLine($"Ayla has {ayla.Gold} gold left.");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    class Inn(int rooms)
                    {
                        private const int NightPrice = 1;

                        public int FreeRooms { get; private set; } = rooms;

                        public void Book(string guest, int nights, Purse purse)
                        {
                            if (FreeRooms == 0)
                            {
                                Console.WriteLine($"No rooms left for {guest}.");
                                return;
                            }

                            if (!purse.TrySpend(nights * NightPrice))
                            {
                                Console.WriteLine($"{guest} can't pay.");
                                return;
                            }

                            FreeRooms--;
                            Console.WriteLine($"{guest} books {nights} nights.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.7.d1",
                Prompt = """
                    This won't build: **CS0272**, The property or indexer 'Hero.Gold' cannot be used in this context because the set accessor is inaccessible. Don't make the set public: tell the hero to pay. It should print:

                    ```text
                    Bram pays the ferryman. 7 gold left.
                    ```
                    """,
                BrokenCode = """
                    var bram = new Hero("Bram", 12);
                    bram.Gold -= 5;
                    Console.WriteLine($"{bram.Name} pays the ferryman. {bram.Gold} gold left.");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Bram pays the ferryman. 7 gold left.",
                Hint = "Hero already has the method for this job. Print the line only if it says the payment worked.",
                Solution = """
                    var bram = new Hero("Bram", 12);
                    if (bram.TrySpend(5))
                    {
                        Console.WriteLine($"{bram.Name} pays the ferryman. {bram.Gold} gold left.");
                    }

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.7.d2",
                Prompt = """
                    Hero offers CanAfford and Spend, and the trainer forgot to ask first, so Ayla's gold goes below 0. Replace them with a single TrySpend that checks and spends in one call, and have the trainer use it. It should print:

                    ```text
                    Ayla can't afford training.
                    Ayla has 15 gold.
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 15);
                    Trainer.Train(ayla, 20);
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool CanAfford(int amount) => amount <= Gold;

                        public void Spend(int amount) => Gold -= amount;
                    }

                    static class Trainer
                    {
                        public static void Train(Hero student, int price)
                        {
                            student.Spend(price);
                            Console.WriteLine($"{student.Name} learns a new move.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla can't afford training.\nAyla has 15 gold.",
                Hint = "TrySpend gives back false, and changes nothing, when the amount is more than the gold. Train then chooses its line from what TrySpend gives back.",
                Solution = """
                    var ayla = new Hero("Ayla", 15);
                    Trainer.Train(ayla, 20);
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    static class Trainer
                    {
                        public static void Train(Hero student, int price)
                        {
                            if (student.TrySpend(price))
                            {
                                Console.WriteLine($"{student.Name} learns a new move.");
                            }
                            else
                            {
                                Console.WriteLine($"{student.Name} can't afford training.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does tell, don't ask mean?",
                null,
                ["Tell an object what you want done, instead of asking for its data and deciding for it", "Never read another object's properties", "Always print a message before changing an object", "Ask the player before every change"],
                0,
                "The object that owns the data owns the rules about it. Telling it lets it apply them, in one place."),
            new QuizQuestion(
                "Which of these is a sign of asking where you should tell?",
                null,
                ["An if that reads an object's properties and then changes that same object", "A method that prints a character sheet", "A constructor with parameters", "A foreach over an array"],
                0,
                "Reading, deciding and changing from outside means the decision is in the wrong class. Move it into a method on the object."),
            new QuizQuestion(
                "Why is one TrySpend better than CanAfford followed by Spend?",
                null,
                ["It checks and spends in one call, so no caller can forget the check", "It runs faster", "It doesn't give anything back", "CanAfford can't be written in C#"],
                0,
                "With two methods, every caller has to remember to ask first. With TrySpend, the rule is applied every time, by the object itself."),
            new QuizQuestion(
                "When is it fine to read another object's data?",
                null,
                ["To show or report it, or when the decision is the reader's own rule", "Never", "Only inside a constructor", "Only when the data is a number"],
                0,
                "A sheet showing health and a guild deciding its bounty are fine. Deciding something that's the object's own business isn't."),
            new QuizQuestion(
                "hero.Gold -= price; won't compile, because Gold has a private set. What's the right fix?",
                null,
                ["Give Hero a method, such as TrySpend, that does the job", "Make the set public", "Add a cast to int", "Copy Gold into a local variable and change that"],
                0,
                "The private set is doing its job. A public set would let every part of the game break the rule; a method keeps it in one place."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.7.c1", "What is tell, don't ask?", "Telling an object what to do, instead of asking for its data and deciding for it."),
            new RecapCard("2.19.7.c2", "How do you spot asking that should be telling?", "An if reads an object's data and then changes the same object, the same check is copied around, or a public set exists only so outside code can apply a rule."),
            new RecapCard("2.19.7.c3", "What does a Try method do?", "It tries the job and gives back a bool saying whether it worked, like TrySpend or int.TryParse, so the check can never be forgotten."),
            new RecapCard("2.19.7.c4", "When is asking fine?", "When you read data to show or report it, or when the decision is the asker's own rule."),
        ],
    };

    private static LessonContent RefactoringAMessyClass() => new()
    {
        LessonId = "2.19.8",
        Concept = """
            Most of the time you won't be designing a class from nothing. You'll come back to code that grew in a hurry, often your own, and make it better. Lesson 1.19.4 called that refactoring: improving how code is written without changing what it does. This unit has given you the principles that say what "better" means. This lesson puts them to work on a messy class.

            The first step is noticing what's wrong. A **code smell** is a sign in code that something may be badly designed, such as a very long method. A smell isn't a bug: the code may work perfectly. It's a hint to look closer, and each smell points at a fix you already know.

            Think of smells in a kitchen. A smell doesn't tell you exactly what's wrong, only where to look: burnt sends you to the oven, sour to the milk. Code smells work the same way.

            **A smithy that works, and smells:**

            ```
            var smithy = new Smithy();
            smithy.Job("repair", "Iron sword", 12);
            smithy.Job("sharpen", "Iron sword", 0);
            smithy.Job("repair", "Oak shield", 30);
            smithy.Job("polish", "Helmet", 0);
            Console.WriteLine("Earned: " + smithy.Earned);

            class Smithy
            {
                public int Earned;

                public void Job(string kind, string item, int dmg)
                {
                    if (kind == "repair")
                    {
                        int c = dmg / 2 + 1;
                        Earned += c;
                        Console.WriteLine("Repaired " + item + " for " + c + " gold");
                    }
                    else if (kind == "sharpen")
                    {
                        Earned += 5;
                        Console.WriteLine("Sharpened " + item + " for 5 gold");
                    }
                    else
                    {
                        Console.WriteLine("The smith can't " + kind + " that.");
                    }
                }
            }
            ```

            ```text
            Repaired Iron sword for 7 gold
            Sharpened Iron sword for 5 gold
            Repaired Oak shield for 16 gold
            The smith can't polish that.
            Earned: 28
            ```

            **The smells, and the fix each points to:**

            - A public field, Earned, that any code anywhere can change. Fix: a property with a private set, changed only by the smithy, as lessons 2.2.2 and 2.19.7 showed.
            - One method that does every kind of job, chosen by an if on a string, and grows with every new one. Fix: a class for each kind of job, from lesson 2.19.2, and a factory, from lesson 2.9.6, to turn the word into a job.
            - Rules mixed with printing. Fix: each job works out its own price and describes itself, and the smithy's one job is taking the work and the money.
            - A parameter, dmg, that sharpening ignores: a sign that two jobs share one method.
            - Magic numbers, 2, 1 and 5, and names that say little: c, dmg and Job.

            Other smells you've met in this unit: the same code copied into several places, a class for every mix, type checks on a family, a new for a detail inside the rules, and a parameter of a whole class when only one member is used. Example 1 shows the smithy tidied.

            **How to refactor safely:**

            1. Run the program and keep its output.
            2. Pick one smell, and make one small change.
            3. Run it again, and compare the output line by line. It mustn't change at all.
            4. Repeat until nothing smells.

            Don't tidy and add features in the same step. Tidy first, with the output unchanged, then add the feature to the tidy code.

            **The rules:**

            1. Keep the output before you start, and compare after every change.
            2. One smell, one small change, at a time.
            3. Match each smell to the principle that fixes it.
            4. Tidy first; add features afterwards.
            5. Stop when the code is clear. Smells are hints, not laws.

            **Common mistakes:**

            - Changing what the program does while tidying, such as `dmg / 2 + 1` becoming `(dmg + 1) / 2`. No error warns you; only comparing the output does.
            - Changing everything at once. When the output differs, there's no telling which change did it.
            - Leaving an old call behind after replacing a method: **CS1061**, 'Smithy' does not contain a definition for 'Job'.
            - Making fields public to get code moving. **CS0122** is often a hint that the job belongs in the class that has the data.
            - Tidying too far: an interface for something that never varies, or a class for every line.
            """,
        UnderTheHood = """
            The name code smell comes from the programmer Kent Beck, and it became famous through Martin Fowler's 1999 book Refactoring, which lists dozens of smells, each with the steps that fix it. Unit 11.1 comes back to them, in bigger code.

            Why keep the output? Refactoring promises the player that nothing has changed. The only way to keep that promise is to check it, every time. In this course, the exercise checks do it for you: they compare every line. Part 4 shows you how to write tests of your own, so you can refactor big programs with the same confidence.

            Why small steps? A rewrite from scratch throws away working code, along with every fix that went into it, and for a long while nothing runs. Small steps keep the program working at every moment. If one goes wrong, undo just that step.

            The tidy smithy in example 1 is longer than the messy one, and that's normal. Each piece is now small and named, and the change that's most likely next, a new kind of job, is one new class and one line in the factory. Sharpen's Rename everywhere, from lesson 1.19.4, does the dullest part, giving c, dmg and Job names that say what they are.
            """,
        Examples =
        [
            new WorkedExample(
                "The smithy, tidied",
                """
                (string Kind, string Item, int Damage)[] requests =
                [
                    ("repair", "Iron sword", 12),
                    ("sharpen", "Iron sword", 0),
                    ("repair", "Oak shield", 30),
                    ("polish", "Helmet", 0),
                ];

                var smithy = new Smithy();
                foreach (var (kind, item, damage) in requests)
                {
                    ISmithJob? job = SmithJobs.For(kind, item, damage);
                    if (job is null)
                    {
                        Console.WriteLine($"The smith can't {kind} that.");
                    }
                    else
                    {
                        smithy.Take(job);
                    }
                }

                Console.WriteLine($"Earned: {smithy.Earned}");

                interface ISmithJob
                {
                    int Price { get; }
                    string Describe();
                }

                class Repair(string item, int damage) : ISmithJob
                {
                    private const int CallOutFee = 1;

                    public int Price => damage / 2 + CallOutFee;

                    public string Describe() => $"Repaired {item} for {Price} gold";
                }

                class Sharpening(string item) : ISmithJob
                {
                    private const int Fee = 5;

                    public int Price => Fee;

                    public string Describe() => $"Sharpened {item} for {Price} gold";
                }

                static class SmithJobs
                {
                    public static ISmithJob? For(string kind, string item, int damage) => kind switch
                    {
                        "repair" => new Repair(item, damage),
                        "sharpen" => new Sharpening(item),
                        _ => null,
                    };
                }

                class Smithy
                {
                    public int Earned { get; private set; } = 0;

                    public void Take(ISmithJob job)
                    {
                        Earned += job.Price;
                        Console.WriteLine(job.Describe());
                    }
                }
                """,
                """
                This prints exactly what the messy smithy did:

                ```text
                Repaired Iron sword for 7 gold
                Sharpened Iron sword for 5 gold
                Repaired Oak shield for 16 gold
                The smith can't polish that.
                Earned: 28
                ```

                Each smell has gone. Earned has a private set, so only Take changes it. Each kind of job is a class that knows its own price and words, and Sharpening no longer carries a damage it ignores. The only switch left is in the factory, SmithJobs.For, the one place a word becomes a job; a word it doesn't know gives null. The numbers have names, and the requests are a tidy array of tuples, from lesson 1.16.5.

                **Try this:** add a `Polish` job that costs 2 gold. It's one class and one arm in the factory, and the last line becomes `Polished Helmet for 2 gold`.
                """),
            new WorkedExample(
                "Spot the smells",
                """
                var healer = new Healer();
                healer.Treat("Ayla", 40, 100, true);
                healer.Treat("Bram", 90, 120, false);

                class Healer
                {
                    public void Treat(string n, int h, int m, bool p)
                    {
                        int nh = h + 25;
                        if (nh > m)
                        {
                            nh = m;
                        }

                        if (p)
                        {
                            Console.WriteLine(n + " is cured of poison.");
                        }

                        Console.WriteLine(n + ": " + nh + "/" + m);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla is cured of poison.
                Ayla: 65/100
                Bram: 115/120
                ```

                It works. Now read it for smells:

                - Names that say nothing: n, h, m, p and nh.
                - `healer.Treat("Ayla", 40, 100, true)`: what does true mean? A bool that switches part of a method on or off is a sign of two jobs in one.
                - The healer works out the hero's new health from numbers it was handed. Healing up to a maximum is the hero's own rule, so it belongs in a Hero class.
                - 25 is a magic number.
                - The hero's health is never stored: work it out again next turn and the treatment is lost.

                **Try this:** before you look at the next example, write down the classes and methods you'd make.
                """),
            new WorkedExample(
                "The healer, tidied",
                """
                var ayla = new Hero("Ayla", 40, 100, isPoisoned: true);
                var bram = new Hero("Bram", 90, 120, isPoisoned: false);
                Healer.Treat(ayla);
                Healer.Treat(bram);

                class Hero(string name, int health, int maxHealth, bool isPoisoned)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;
                    public int MaxHealth { get; } = maxHealth;
                    public bool IsPoisoned { get; private set; } = isPoisoned;

                    public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);

                    public bool TryCurePoison()
                    {
                        if (!IsPoisoned)
                        {
                            return false;
                        }

                        IsPoisoned = false;
                        return true;
                    }
                }

                static class Healer
                {
                    private const int Healing = 25;

                    public static void Treat(Hero patient)
                    {
                        if (patient.TryCurePoison())
                        {
                            Console.WriteLine($"{patient.Name} is cured of poison.");
                        }

                        patient.Heal(Healing);
                        Console.WriteLine($"{patient.Name}: {patient.Health}/{patient.MaxHealth}");
                    }
                }
                """,
                """
                This prints the same three lines as before.

                The hero now keeps her own numbers and her own rules: Heal never goes above the maximum, and TryCurePoison only cures what's there. The healer tells her what to do and reports what happened. The mystery true is gone: whether a hero is poisoned is part of the hero, set by name with `isPoisoned: true` from lesson 1.7.10.

                Every change kept the output the same, so this is a refactoring.

                **Try this:** treat Ayla a second time. She isn't cured again, because she's no longer poisoned, and she can't go above 100.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int oldPrice = 12 / 2 + 1;
                int newPrice = (12 + 1) / 2;
                Console.WriteLine($"{oldPrice} {newPrice}");
                """,
                "Someone tidied the repair price from the first line's form to the second's. What does this print?",
                ["7 6", "7 7", "6 6", "7 6.5"],
                0,
                "Integer division drops the remainder: 13 / 2 is 6. The tidy-up changed the price, so it wasn't a refactoring at all. Only comparing the output catches it."),
            new PredictQuestion(
                """
                var shop = new Shop();
                shop.Gold -= 30;
                Console.WriteLine(shop.Gold);

                class Shop
                {
                    public int Gold = 20;
                }
                """,
                "This prints -10. Which fix does the smell point to?",
                ["Tell, don't ask: a property with a private set, and a method such as TrySpend", "Liskov substitution: a derived Shop", "Interface segregation: an IShop", "Composition: a Gold part"],
                0,
                "A public field lets any code break the shop's rules. Keep the gold private to the shop, and give it a method that applies the rule."),
            new PredictQuestion(
                """
                string Describe(string spell) => spell switch
                {
                    "fire" => "Flames engulf the target.",
                    "frost" => "Ice grips the target.",
                    _ => "Nothing happens.",
                };

                int Damage(string spell) => spell switch
                {
                    "fire" => 12,
                    "frost" => 8,
                    _ => 0,
                };
                """,
                "The same switch on spell names is in both methods, and more are coming. Which fix does this smell point to?",
                ["A class for each spell, with the open-closed principle", "A third switch for the next job", "A longer method that does both", "Making the methods public"],
                0,
                "Repeated switches on the same kinds mean every new spell touches every switch. A class per spell keeps everything about one spell in one place."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.8.e1",
                Tier = ExerciseTier.Core,
                Title = "One line, written once",
                Prompt = """
                    The same long line is written twice, so a change to how heroes are shown means changing it in two places. Move it into a static class `HeroSheet`, as a method `public static string Line(Hero hero)`, and use it in both places. The output stays the same:

                    ```text
                    Ayla: 120/120
                    Ayla: 25/120 (badly hurt)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 120);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}" + (ayla.Health * 4 < ayla.MaxHealth ? " (badly hurt)" : ""));
                    ayla.TakeDamage(95);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}" + (ayla.Health * 4 < ayla.MaxHealth ? " (badly hurt)" : ""));

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }
                    """,
                ExpectedOutput = "Ayla: 120/120\nAyla: 25/120 (badly hurt)",
                MustContain = ["static class HeroSheet", "HeroSheet.Line(ayla)"],
                MustNotContain = ["ayla.Health * 4"],
                Hint = "Line takes the hero and gives back the text, built from hero.Name, hero.Health and hero.MaxHealth. Then both statements become Console.WriteLine(HeroSheet.Line(ayla));.",
                Solution = """
                    var ayla = new Hero("Ayla", 120);
                    Console.WriteLine(HeroSheet.Line(ayla));
                    ayla.TakeDamage(95);
                    Console.WriteLine(HeroSheet.Line(ayla));

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(Health - amount, 0);
                    }

                    static class HeroSheet
                    {
                        public static string Line(Hero hero)
                        {
                            string note = hero.Health * 4 < hero.MaxHealth ? " (badly hurt)" : "";
                            return $"{hero.Name}: {hero.Health}/{hero.MaxHealth}{note}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e2",
                Tier = ExerciseTier.Core,
                Title = "No more public gold",
                Prompt = """
                    Stash has a public field, so the top of the program does all its sums and checks. Give Stash a primary constructor with the starting gold, a property `Gold` with a private set, and a method `bool TryTake(int amount)` that only takes gold that's there. The top then just tells the stash: take 8, then try to take 15. It still prints:

                    ```text
                    Stash: 12 gold
                    ```
                    """,
                StarterCode = """
                    var stash = new Stash();
                    stash.Gold = 20;
                    stash.Gold = stash.Gold - 8;
                    if (stash.Gold - 15 >= 0)
                    {
                        stash.Gold = stash.Gold - 15;
                    }

                    Console.WriteLine($"Stash: {stash.Gold} gold");

                    class Stash
                    {
                        public int Gold;
                    }
                    """,
                ExpectedOutput = "Stash: 12 gold",
                MustContain = ["TryTake(", "private set"],
                MustNotContain = ["public int Gold;", ".Gold =", ".Gold -"],
                Hint = "TryTake is shaped like TrySpend from lesson 2.19.7. The top becomes three statements: make the stash with 20, TryTake(8), TryTake(15).",
                Solution = """
                    var stash = new Stash(20);
                    stash.TryTake(8);
                    stash.TryTake(15);
                    Console.WriteLine($"Stash: {stash.Gold} gold");

                    class Stash(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TryTake(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A class for every spell",
                Prompt = """
                    Here's a messy way to cast spells:

                    ```
                    Cast("fire", "goblin");
                    Cast("frost", "goblin");
                    Cast("light", "goblin");

                    void Cast(string spell, string target)
                    {
                        if (spell == "fire")
                        {
                            Console.WriteLine("Flames engulf the " + target + ": 12 damage.");
                        }
                        else if (spell == "frost")
                        {
                            Console.WriteLine("Ice grips the " + target + ": 8 damage, and it slows.");
                        }
                        else
                        {
                            Console.WriteLine("You don't know that spell.");
                        }
                    }
                    ```

                    Write it again, tidy, from an empty file. Make an interface `ISpell` with `void Cast(string target)`, the classes `FireSpell` and `FrostSpell`, and a static class `Spellbook` with a factory, `ISpell? Find(string name)`, that gives null for a spell it doesn't know. Cast fire, frost and light at a goblin. It must print exactly what the messy version does:

                    ```text
                    Flames engulf the goblin: 12 damage.
                    Ice grips the goblin: 8 damage, and it slows.
                    You don't know that spell.
                    ```
                    """,
                ExpectedOutput = "Flames engulf the goblin: 12 damage.\nIce grips the goblin: 8 damage, and it slows.\nYou don't know that spell.",
                MustContain = ["interface ISpell", "class FireSpell : ISpell", "class FrostSpell : ISpell", "Spellbook.Find("],
                MustNotContain = ["== \"fire\"", "== \"frost\""],
                Hint = "Find is a switch expression from a name to a new spell, with _ => null. At the top, loop over the three names; if Find gives null, print the last line, otherwise tell the spell to cast.",
                Solution = """
                    string[] names = ["fire", "frost", "light"];

                    foreach (string name in names)
                    {
                        ISpell? spell = Spellbook.Find(name);
                        if (spell is null)
                        {
                            Console.WriteLine("You don't know that spell.");
                        }
                        else
                        {
                            spell.Cast("goblin");
                        }
                    }

                    interface ISpell
                    {
                        void Cast(string target);
                    }

                    class FireSpell : ISpell
                    {
                        public void Cast(string target) => Console.WriteLine($"Flames engulf the {target}: 12 damage.");
                    }

                    class FrostSpell : ISpell
                    {
                        public void Cast(string target) => Console.WriteLine($"Ice grips the {target}: 8 damage, and it slows.");
                    }

                    static class Spellbook
                    {
                        public static ISpell? Find(string name) => name switch
                        {
                            "fire" => new FireSpell(),
                            "frost" => new FrostSpell(),
                            _ => null,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e4",
                Tier = ExerciseTier.Core,
                Title = "What does true mean?",
                Prompt = """
                    Reading `fighter.Attack(true)`, nobody can tell what true means. A bool that picks between two behaviours is a smell: two jobs in one method.

                    ```
                    var fighter = new Fighter("Bram");
                    fighter.Attack(true);
                    fighter.Attack(false);

                    class Fighter(string name)
                    {
                        public void Attack(bool heavy)
                        {
                            if (heavy)
                            {
                                Console.WriteLine(name + " winds up a heavy blow: 14 damage.");
                            }
                            else
                            {
                                Console.WriteLine(name + " jabs quickly: 5 damage.");
                            }
                        }
                    }
                    ```

                    Write it again from an empty file, with two methods whose names say what they do, `HeavyAttack()` and `QuickAttack()`, and no bool at all. It must print the same:

                    ```text
                    Bram winds up a heavy blow: 14 damage.
                    Bram jabs quickly: 5 damage.
                    ```
                    """,
                ExpectedOutput = "Bram winds up a heavy blow: 14 damage.\nBram jabs quickly: 5 damage.",
                MustContain = ["HeavyAttack()", "QuickAttack()"],
                MustNotContain = ["bool", "Attack(true)", "Attack(false)"],
                Hint = "Each branch of the if becomes a method of its own. The calls at the top then read like sentences.",
                Solution = """
                    var fighter = new Fighter("Bram");
                    fighter.HeavyAttack();
                    fighter.QuickAttack();

                    class Fighter(string name)
                    {
                        public void HeavyAttack() => Console.WriteLine($"{name} winds up a heavy blow: 14 damage.");

                        public void QuickAttack() => Console.WriteLine($"{name} jabs quickly: 5 damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a night's rest",
                Prompt = """
                    Without looking back at the examples, tidy this from an empty file:

                    ```
                    Rest("Ayla", 40, 100, 2);
                    Rest("Bram", 50, 80, 0);

                    void Rest(string n, int h, int m, int g)
                    {
                        if (g >= 1)
                        {
                            g = g - 1;
                            h = h + 30;
                            if (h > m) h = m;
                            Console.WriteLine(n + " sleeps in a bed: " + h + "/" + m + ", " + g + " gold left");
                        }
                        else
                        {
                            h = h + 10;
                            if (h > m) h = m;
                            Console.WriteLine(n + " sleeps in the stable: " + h + "/" + m + ", " + g + " gold left");
                        }
                    }
                    ```

                    Write a `Hero` class that keeps its own numbers, with private sets, and its own rules: `bool TrySpend(int amount)` and `Heal(int amount)`, which never goes above the maximum. Then write a static class `Inn` whose `Rest(Hero guest)` tells the hero what to do. A bed costs 1 gold and heals 30; the stable is free and heals 10. Name those numbers with const. It must print exactly the same:

                    ```text
                    Ayla sleeps in a bed: 70/100, 1 gold left
                    Bram sleeps in the stable: 60/80, 0 gold left
                    ```
                    """,
                ExpectedOutput = "Ayla sleeps in a bed: 70/100, 1 gold left\nBram sleeps in the stable: 60/80, 0 gold left",
                MustContain = ["class Hero", "static class Inn", "TrySpend(", "Heal(", "const int"],
                MustNotContain = ["int g)", "h = h +", "70/100", "60/80"],
                Hint = "Rest asks the hero to pay for a bed. If that works, it heals 30 and the place is a bed; otherwise it heals 10 and the place is the stable. Then one line prints, built from the hero's properties.",
                Solution = """
                    var ayla = new Hero("Ayla", 40, 100, 2);
                    var bram = new Hero("Bram", 50, 80, 0);
                    Inn.Rest(ayla);
                    Inn.Rest(bram);

                    class Hero(string name, int health, int maxHealth, int gold)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int MaxHealth { get; } = maxHealth;
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }

                        public void Heal(int amount) => Health = Math.Min(Health + amount, MaxHealth);
                    }

                    static class Inn
                    {
                        private const int BedPrice = 1;
                        private const int BedHealing = 30;
                        private const int StableHealing = 10;

                        public static void Rest(Hero guest)
                        {
                            string place;
                            if (guest.TrySpend(BedPrice))
                            {
                                guest.Heal(BedHealing);
                                place = "a bed";
                            }
                            else
                            {
                                guest.Heal(StableHealing);
                                place = "the stable";
                            }

                            Console.WriteLine($"{guest.Name} sleeps in {place}: {guest.Health}/{guest.MaxHealth}, {guest.Gold} gold left");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Comments into names",
                Prompt = """
                    Fight is one long method, split into parts by comments. A comment that labels a block of code is often a method waiting for its name. Move the first two parts into private static methods, `Through(int damage, int armour)` and `Remaining(int health, int through)`, each a single line using Math.Max, and delete the comments. The output stays the same:

                    ```text
                    Ayla hits the bandit for 9. The bandit staggers with 21 health.
                    Bram hits the skeleton for 0. The skeleton staggers with 10 health.
                    Cole hits the rat for 25. The rat falls with 0 health.
                    ```
                    """,
                StarterCode = """
                    Duel.Fight("Ayla", 12, "bandit", 30, 3);
                    Duel.Fight("Bram", 2, "skeleton", 10, 4);
                    Duel.Fight("Cole", 25, "rat", 5, 0);

                    static class Duel
                    {
                        public static void Fight(string attacker, int damage, string target, int health, int armour)
                        {
                            // Work out what gets through the armour
                            int through = damage - armour;
                            if (through < 0)
                            {
                                through = 0;
                            }

                            // Take it off the target's health
                            int left = health - through;
                            if (left < 0)
                            {
                                left = 0;
                            }

                            // Say what happened
                            string state = left == 0 ? "falls" : "staggers";
                            Console.WriteLine($"{attacker} hits the {target} for {through}. The {target} {state} with {left} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla hits the bandit for 9. The bandit staggers with 21 health.\nBram hits the skeleton for 0. The skeleton staggers with 10 health.\nCole hits the rat for 25. The rat falls with 0 health.",
                MustContain = ["Through(", "Remaining("],
                MustNotContain = ["// Work out", "// Take it off", "if (through < 0)", "if (left < 0)"],
                Hint = "Through is Math.Max(damage - armour, 0). Fight then starts with int through = Through(damage, armour); and int left = Remaining(health, through);.",
                Solution = """
                    Duel.Fight("Ayla", 12, "bandit", 30, 3);
                    Duel.Fight("Bram", 2, "skeleton", 10, 4);
                    Duel.Fight("Cole", 25, "rat", 5, 0);

                    static class Duel
                    {
                        public static void Fight(string attacker, int damage, string target, int health, int armour)
                        {
                            int through = Through(damage, armour);
                            int left = Remaining(health, through);
                            string state = left == 0 ? "falls" : "staggers";
                            Console.WriteLine($"{attacker} hits the {target} for {through}. The {target} {state} with {left} health.");
                        }

                        private static int Through(int damage, int armour) => Math.Max(damage - armour, 0);

                        private static int Remaining(int health, int through) => Math.Max(health - through, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A ladder of type checks",
                Prompt = """
                    This code asks each monster what it is, and decides for it:

                    ```
                    Monster[] monsters = [new Wolf(), new Bat(), new Wolf()];

                    foreach (Monster monster in monsters)
                    {
                        if (monster is Wolf)
                        {
                            Console.WriteLine("The wolf howls.");
                        }
                        else if (monster is Bat)
                        {
                            Console.WriteLine("The bat screeches.");
                        }
                    }

                    abstract class Monster
                    {
                    }

                    class Wolf : Monster
                    {
                    }

                    class Bat : Monster
                    {
                    }
                    ```

                    Write it again from an empty file, so each monster makes its own cry: give Monster an abstract method `Cry()`, override it in Wolf and Bat, and have the loop just tell each monster to cry. It must print the same:

                    ```text
                    The wolf howls.
                    The bat screeches.
                    The wolf howls.
                    ```
                    """,
                ExpectedOutput = "The wolf howls.\nThe bat screeches.\nThe wolf howls.",
                MustContain = ["abstract void Cry()", "override void Cry()"],
                MustNotContain = ["is Wolf", "is Bat"],
                Hint = "This is lesson 2.9.6's change, made as a refactoring: the arms of the if become overrides, and the loop's body becomes monster.Cry();.",
                Solution = """
                    Monster[] monsters = [new Wolf(), new Bat(), new Wolf()];

                    foreach (Monster monster in monsters)
                    {
                        monster.Cry();
                    }

                    abstract class Monster
                    {
                        public abstract void Cry();
                    }

                    class Wolf : Monster
                    {
                        public override void Cry() => Console.WriteLine("The wolf howls.");
                    }

                    class Bat : Monster
                    {
                        public override void Cry() => Console.WriteLine("The bat screeches.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The alchemist's bench",
                Prompt = """
                    The alchemist's code works, and it smells:

                    ```
                    var shop = new Alchemist();
                    shop.Herbs = 5;
                    shop.Brew("healing");
                    shop.Brew("fire");
                    shop.Brew("healing");
                    shop.Brew("invisibility");
                    Console.WriteLine("Herbs left: " + shop.Herbs);

                    class Alchemist
                    {
                        public int Herbs;

                        public void Brew(string p)
                        {
                            if (p == "healing")
                            {
                                if (Herbs < 2) { Console.WriteLine("Not enough herbs."); return; }
                                Herbs -= 2;
                                Console.WriteLine("Brewed a healing potion: heals 30");
                            }
                            else if (p == "fire")
                            {
                                if (Herbs < 3) { Console.WriteLine("Not enough herbs."); return; }
                                Herbs -= 3;
                                Console.WriteLine("Brewed a fire potion: burns for 12");
                            }
                            else
                            {
                                Console.WriteLine("No recipe for " + p + ".");
                            }
                        }
                    }
                    ```

                    Write it again from an empty file, tidy:

                    - An interface `IRecipe` with a read-only `int Herbs` (how many it needs) and a method `string Result()`, and the classes `HealingRecipe` and `FireRecipe`.
                    - A static class `Recipes` with a factory, `IRecipe? For(string name)`, that gives null for a name it doesn't know.
                    - An `Alchemist`, made with its herbs, with `Herbs` (private set) and `Brew(IRecipe recipe)`, which checks the herbs, uses them and prints the result, or says there aren't enough.

                    Brew healing, fire, healing and invisibility with 5 herbs. It must print exactly the same:

                    ```text
                    Brewed a healing potion: heals 30
                    Brewed a fire potion: burns for 12
                    Not enough herbs.
                    No recipe for invisibility.
                    Herbs left: 0
                    ```
                    """,
                ExpectedOutput = "Brewed a healing potion: heals 30\nBrewed a fire potion: burns for 12\nNot enough herbs.\nNo recipe for invisibility.\nHerbs left: 0",
                MustContain = ["interface IRecipe", "class HealingRecipe : IRecipe", "class FireRecipe : IRecipe", "Recipes.For(", "private set"],
                MustNotContain = ["public int Herbs;", "== \"healing\"", "== \"fire\"", ".Herbs ="],
                Hint = "Brew is the only place herbs are checked and used: if recipe.Herbs is more than the alchemist has, say so and return. At the top, loop over the four names, and print the no-recipe line when For gives null.",
                Solution = """
                    var alchemist = new Alchemist(5);
                    string[] orders = ["healing", "fire", "healing", "invisibility"];

                    foreach (string name in orders)
                    {
                        IRecipe? recipe = Recipes.For(name);
                        if (recipe is null)
                        {
                            Console.WriteLine($"No recipe for {name}.");
                        }
                        else
                        {
                            alchemist.Brew(recipe);
                        }
                    }

                    Console.WriteLine($"Herbs left: {alchemist.Herbs}");

                    interface IRecipe
                    {
                        int Herbs { get; }
                        string Result();
                    }

                    class HealingRecipe : IRecipe
                    {
                        public int Herbs => 2;
                        public string Result() => "a healing potion: heals 30";
                    }

                    class FireRecipe : IRecipe
                    {
                        public int Herbs => 3;
                        public string Result() => "a fire potion: burns for 12";
                    }

                    static class Recipes
                    {
                        public static IRecipe? For(string name) => name switch
                        {
                            "healing" => new HealingRecipe(),
                            "fire" => new FireRecipe(),
                            _ => null,
                        };
                    }

                    class Alchemist(int herbs)
                    {
                        public int Herbs { get; private set; } = herbs;

                        public void Brew(IRecipe recipe)
                        {
                            if (recipe.Herbs > Herbs)
                            {
                                Console.WriteLine("Not enough herbs.");
                                return;
                            }

                            Herbs -= recipe.Herbs;
                            Console.WriteLine($"Brewed {recipe.Result()}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.19.8.d1",
                Prompt = """
                    This tidy Repair should give exactly the prices the messy smithy did, but someone changed the sum while tidying, and two prices are wrong. It should print:

                    ```text
                    Repaired Iron sword for 7 gold
                    Repaired Oak shield for 16 gold
                    ```
                    """,
                BrokenCode = """
                    ISmithJob[] jobs = [new Repair("Iron sword", 12), new Repair("Oak shield", 30)];

                    foreach (ISmithJob job in jobs)
                    {
                        Console.WriteLine(job.Describe());
                    }

                    interface ISmithJob
                    {
                        int Price { get; }
                        string Describe();
                    }

                    class Repair(string item, int damage) : ISmithJob
                    {
                        private const int CallOutFee = 1;

                        public int Price => (damage + CallOutFee) / 2;

                        public string Describe() => $"Repaired {item} for {Price} gold";
                    }
                    """,
                ExpectedOutput = "Repaired Iron sword for 7 gold\nRepaired Oak shield for 16 gold",
                Hint = "The messy smithy worked it out as dmg / 2 + 1: half the damage, then the fee. Integer division makes the order matter.",
                Solution = """
                    ISmithJob[] jobs = [new Repair("Iron sword", 12), new Repair("Oak shield", 30)];

                    foreach (ISmithJob job in jobs)
                    {
                        Console.WriteLine(job.Describe());
                    }

                    interface ISmithJob
                    {
                        int Price { get; }
                        string Describe();
                    }

                    class Repair(string item, int damage) : ISmithJob
                    {
                        private const int CallOutFee = 1;

                        public int Price => damage / 2 + CallOutFee;

                        public string Describe() => $"Repaired {item} for {Price} gold";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.8.d2",
                Prompt = """
                    Job was replaced by Take, but one old call was left behind: **CS1061**, 'Smithy' does not contain a definition for 'Job'. Fix the call so it prints:

                    ```text
                    Repaired Iron sword for 7 gold
                    Earned: 7
                    ```
                    """,
                BrokenCode = """
                    var smithy = new Smithy();
                    smithy.Job("repair", "Iron sword", 12);
                    Console.WriteLine($"Earned: {smithy.Earned}");

                    interface ISmithJob
                    {
                        int Price { get; }
                        string Describe();
                    }

                    class Repair(string item, int damage) : ISmithJob
                    {
                        private const int CallOutFee = 1;

                        public int Price => damage / 2 + CallOutFee;

                        public string Describe() => $"Repaired {item} for {Price} gold";
                    }

                    class Smithy
                    {
                        public int Earned { get; private set; } = 0;

                        public void Take(ISmithJob job)
                        {
                            Earned += job.Price;
                            Console.WriteLine(job.Describe());
                        }
                    }
                    """,
                ExpectedOutput = "Repaired Iron sword for 7 gold\nEarned: 7",
                Hint = "Take wants a job object, not three loose values. Make a new Repair with the item and the damage, and hand it over.",
                Solution = """
                    var smithy = new Smithy();
                    smithy.Take(new Repair("Iron sword", 12));
                    Console.WriteLine($"Earned: {smithy.Earned}");

                    interface ISmithJob
                    {
                        int Price { get; }
                        string Describe();
                    }

                    class Repair(string item, int damage) : ISmithJob
                    {
                        private const int CallOutFee = 1;

                        public int Price => damage / 2 + CallOutFee;

                        public string Describe() => $"Repaired {item} for {Price} gold";
                    }

                    class Smithy
                    {
                        public int Earned { get; private set; } = 0;

                        public void Take(ISmithJob job)
                        {
                            Earned += job.Price;
                            Console.WriteLine(job.Describe());
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a code smell?",
                null,
                ["A sign in code that something may be badly designed, worth a closer look", "A bug that stops the program", "A compiler warning", "Code that runs slowly"],
                0,
                "A smell can sit in code that works perfectly. It's a hint about how hard the code will be to change, not proof of a bug."),
            new QuizQuestion(
                "One method picks what to do with an if on a string, and grows with every new kind. Which principle does that smell point to?",
                null,
                ["Open-closed: a class for each kind", "Liskov substitution", "Interface segregation", "Single responsibility for the if"],
                0,
                "Kinds that keep growing want an open door: an interface, a class per kind, and a factory as the one place a word becomes an object."),
            new QuizQuestion(
                "What do you do before you start refactoring?",
                null,
                ["Run the program and keep its output, to compare after every change", "Delete the messy class", "Add the new feature first", "Make every field public"],
                0,
                "Refactoring mustn't change what the program does. The kept output is how you prove it hasn't."),
            new QuizQuestion(
                "A tidy-up turns damage / 2 + 1 into (damage + 1) / 2. Is it a refactoring?",
                null,
                ["No: for 12 damage it gives 6 instead of 7, so the program now does something different", "Yes: it's shorter", "Yes: it still compiles", "Only once the comments are updated"],
                0,
                "Anything that changes the output is a change in behaviour, not a refactoring, however tidy it looks."),
            new QuizQuestion(
                "Should every smell be fixed, every time?",
                null,
                ["No: smells are hints. Fix the ones that make code hard to read or change, and stop when it's clear", "Yes: a smell is always a bug", "Yes: the compiler won't build smelly code", "No: tidying is never worth the time"],
                0,
                "An interface for something that never varies, or a class for every line, is tidying too far. Aim for code that's clear and easy to change."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.8.c1", "What is a code smell?", "A sign in code that something may be badly designed, such as a very long method. It's a hint to look closer, not a bug."),
            new RecapCard("2.19.8.c2", "How do you refactor safely?", "Keep the output, make one small change, run it and compare every line, and repeat."),
            new RecapCard("2.19.8.c3", "Name three smells and their fixes.", "A switch on kinds: a class per kind. A public field: a property with a private set and methods. Copied code: one method, used everywhere."),
            new RecapCard("2.19.8.c4", "Why tidy first, then add features?", "So every tidying step can be checked against the old output. A new feature changes the output, so it comes after, added to the tidy code."),
        ],
    };

    private static LessonContent ProjectTidyTheTavern() => new()
    {
        LessonId = "2.19.9",
        Concept = """
            **What you'll build:** Emberfall's tavern, tidied. Someone wrote the tavern in a hurry, all in one class. It works, but it's a mess:

            ```
            var tavern = new Tavern();
            tavern.Gold = 30;
            tavern.Serve("Ayla", "ale", 2);
            tavern.Serve("Bram", "stew", 1);
            tavern.Serve("Ayla", "room", 2);
            tavern.Serve("Cole", "wine", 1);
            tavern.Serve("Cole", "mead", 1);
            tavern.Report();

            class Tavern
            {
                public int Gold;
                public int Takings;
                public int Rooms = 3;

                public void Serve(string guest, string what, int n)
                {
                    int p = 0;
                    if (what == "ale") p = 2;
                    else if (what == "wine") p = 5;
                    else if (what == "stew") p = 3;
                    else if (what == "room") { if (Rooms < 1) { Console.WriteLine("No rooms left."); return; } p = 1; Rooms--; }
                    else { Console.WriteLine("We don't serve " + what + "."); return; }
                    Takings += p * n;
                    Console.WriteLine(guest + ": " + n + " x " + what + " = " + p * n + " gold");
                }

                public void Report()
                {
                    Console.WriteLine("Takings: " + Takings + " gold. Rooms free: " + Rooms);
                }
            }
            ```

            It prints:

            ```text
            Ayla: 2 x ale = 4 gold
            Bram: 1 x stew = 3 gold
            Ayla: 2 x room = 2 gold
            Cole: 1 x wine = 5 gold
            We don't serve mead.
            Takings: 14 gold. Rooms free: 2
            ```

            You'll write it again from an empty file, the tidy way, a part at a time, until it prints exactly the same. Then, because tidy code is easy to change, you'll add mead, a bath house and a tally of the night, each without touching the code that already works.

            **What's wrong with it.** Read it the way this unit has taught you:

            - Serve does every job: it knows the prices, checks the rooms, keeps the takings and prints. That's several reasons to change in one method.
            - An if-chain on names that every new drink has to join, and a misspelt one falls through to "We don't serve".
            - Public fields that any code can change, and one, Gold, that nothing even uses.
            - Rules and words mixed together, with magic numbers and names that say little: p, n, 2, 5, 3 and 1.

            **A sample run of the finished program:**

            ```text
            Ayla: 2 x ale = 4 gold
            Bram: 1 x stew = 3 gold
            Ayla: 2 x room = 2 gold
            Cole: 1 x wine = 5 gold
            Cole: 1 x mead = 4 gold
            Bram: 1 x bath = 4 gold
            Not enough hot water.
            Orders served: 6. Turned away: 1.
            Takings: 22 gold. Rooms free: 2
            ```

            **The plan:**

            1. What the tavern sells: an IService interface, a result for each order (Served or Refused), and MenuItem for food and drink.
            2. Rooms: a second kind of service, with its own rule.
            3. The till, which is told what to add.
            4. The tavern's words: an ITavernLog interface, and a ConsoleLog.
            5. The tavern itself, which serves the evening's orders.
            6. The report, and the check: the output now matches the messy tavern's, line for line.
            7. Mead and a bath house: one new line, and one new class.
            8. A tally of the night, wrapped around the log.

            Each step is one exercise, and each starts from your code for the step before. Steps 1 to 4 test what they add with a few lines at the top of the program, which the next step replaces. From step 5, the top of the program is the tavern's evening itself.
            """,
        UnderTheHood = """
            **Start from the jobs, not the code.** Before writing anything, list what the messy class does, and who would ask for each change: the menu's prices, the rule about rooms, the money, the words on the screen. That list is the list of types. Each one gets a class, and the tavern's own job shrinks to taking an order and sending each part of it where it belongs.

            **Decide what varies.** Kinds of service keep growing, so they get an interface, and the tavern only ever sees IService. Where the words go might change, so the tavern asks for an ITavernLog. The till never varies, so it's a plain class. Everything the tavern needs comes in through its constructor, so the top of the program is the one place the real objects are chosen.

            **Build from the bottom up.** Small pieces first, each tested with a few lines of its own, before the tavern that uses them. A wrong line in step 2 can only be in Rooms. By step 5, every piece the tavern uses has already worked on its own.

            **Keep the old output, and compare.** Steps 1 to 6 change how the tavern is written, not what it does, and step 6 proves it, line by line. Only steps 7 and 8 change what it does, and they're the payoff: each is a new class, or a new line, and nothing that already worked is opened again. Every service keeps IService's promise, Served with a cost or Refused with a reason, so the tavern never needs to ask which kind it has.
            """,
        Examples =
        [
            new WorkedExample(
                "The ferry crossing",
                """
                var boat = new Boat(2);
                var box = new FareBox();
                string[] passengers = ["Ayla", "Bram", "Cole"];

                foreach (string passenger in passengers)
                {
                    Ticket ticket = boat.Board();
                    if (ticket is Aboard(var fare))
                    {
                        box.Add(fare);
                        Console.WriteLine($"{passenger} boards for {fare} gold.");
                    }
                    else if (ticket is LeftOnShore(var reason))
                    {
                        Console.WriteLine($"{passenger}: {reason}");
                    }
                }

                Console.WriteLine($"Fares: {box.Total} gold");

                abstract record Ticket;
                sealed record Aboard(int Fare) : Ticket;
                sealed record LeftOnShore(string Reason) : Ticket;

                class Boat(int seats)
                {
                    private const int Fare = 2;
                    private int _seatsLeft = seats;

                    public Ticket Board()
                    {
                        if (_seatsLeft == 0)
                        {
                            return new LeftOnShore("The boat is full.");
                        }

                        _seatsLeft--;
                        return new Aboard(Fare);
                    }
                }

                class FareBox
                {
                    public int Total { get; private set; } = 0;

                    public void Add(int gold) => Total += gold;
                }
                """,
                """
                This prints:

                ```text
                Ayla boards for 2 gold.
                Bram boards for 2 gold.
                Cole: The boat is full.
                Fares: 4 gold
                ```

                A smaller program of the same shape. The boat keeps its own rule about seats and gives back a result: Aboard with a fare, or LeftOnShore with a reason. The fare box is told what to add. The loop takes each result apart with a positional pattern and sends each part where it belongs.

                **Try this:** give the boat 3 seats, and work out the four lines before you run it.
                """),
            new WorkedExample(
                "A log around a log",
                """
                var counter = new CountingLog(new ConsoleLog());
                counter.Write("The gates open.");
                counter.Write("A cart rolls in.");
                Console.WriteLine($"Lines: {counter.Count}");

                interface ILog
                {
                    void Write(string line);
                }

                class ConsoleLog : ILog
                {
                    public void Write(string line) => Console.WriteLine(line);
                }

                class CountingLog(ILog inner) : ILog
                {
                    public int Count { get; private set; } = 0;

                    public void Write(string line)
                    {
                        Count++;
                        inner.Write(line);
                    }
                }
                """,
                """
                This prints:

                ```text
                The gates open.
                A cart rolls in.
                Lines: 2
                ```

                CountingLog is a log, and it holds a log. Each Write counts the line, then passes it on to the log inside, which prints it. Code that writes to an ILog can't tell it's been handed a counting one. Composition, from lesson 2.19.6, lets a new job wrap around an old one without changing it.

                **Try this:** wrap a CountingLog around another CountingLog. Both count every line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5)];
                IService? found = Find("mead");
                Console.WriteLine(found is null ? "We don't serve mead." : $"Found {found.Name}.");

                IService? Find(string what)
                {
                    foreach (IService service in menu)
                    {
                        if (service.Name == what)
                        {
                            return service;
                        }
                    }

                    return null;
                }

                interface IService
                {
                    string Name { get; }
                }

                class MenuItem(string name, int price) : IService
                {
                    public string Name { get; } = name;
                    public int Price { get; } = price;
                }
                """,
                "What does this print?",
                ["We don't serve mead.", "Found mead.", "Found ale.", "Nothing: Find stops the program"],
                0,
                "Find checks every service's name, and none is mead, so the loop ends and it gives back null."),
            new PredictQuestion(
                """
                var rooms = new Rooms(2);
                Console.WriteLine(rooms.Take(1));
                Console.WriteLine(rooms.Take(4));
                Console.WriteLine(rooms.Take(2));

                abstract record Order;
                sealed record Served(int Cost) : Order;
                sealed record Refused(string Reason) : Order;

                class Rooms(int free)
                {
                    public int Free { get; private set; } = free;

                    public Order Take(int nights)
                    {
                        if (Free == 0)
                        {
                            return new Refused("No rooms left.");
                        }

                        Free--;
                        return new Served(nights);
                    }
                }
                """,
                "What is the third line it prints?",
                ["Refused { Reason = No rooms left. }", "Served { Cost = 2 }", "Served { Cost = 4 }", "Refused { Reason = No rooms left. } on the second line, then nothing"],
                0,
                "Each Take uses one room, however many nights. Two rooms are gone after two orders, so the third is refused."),
            new PredictQuestion(
                """
                var tally = new TallyLog(new QuietLog());
                tally.Sale("Ayla", "ale", 2, 4);
                tally.Refusal("We don't serve mead.");
                tally.Sale("Bram", "stew", 1, 3);
                Console.WriteLine($"{tally.Sales} {tally.Refusals}");

                interface ITavernLog
                {
                    void Sale(string guest, string what, int count, int cost);
                    void Refusal(string reason);
                }

                class QuietLog : ITavernLog
                {
                    public void Sale(string guest, string what, int count, int cost)
                    {
                    }

                    public void Refusal(string reason)
                    {
                    }
                }

                class TallyLog(ITavernLog inner) : ITavernLog
                {
                    public int Sales { get; private set; } = 0;
                    public int Refusals { get; private set; } = 0;

                    public void Sale(string guest, string what, int count, int cost)
                    {
                        Sales++;
                        inner.Sale(guest, what, count, cost);
                    }

                    public void Refusal(string reason)
                    {
                        Refusals++;
                        inner.Refusal(reason);
                    }
                }
                """,
                "What does this print?",
                ["2 1", "3 0", "1 2", "The three lines, then 2 1"],
                0,
                "Two sales and one refusal are counted. The inner log is a quiet one that prints nothing, so the tally's line is all there is."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.19.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: what the tavern sells",
                Prompt = """
                    Without looking back, start the tidy tavern with what it sells. Write:

                    - An interface `IService`, for anything the tavern can serve, with a read-only `string Name` and a method `Order Take(int count)`.
                    - The result of taking an order, as record cases: an abstract record `Order`, with two sealed cases, `Served`, holding an int `Cost`, and `Refused`, holding a string `Reason`.
                    - A class `MenuItem`, made with a name and a price, that implements IService. Food and drink can always be served, so Take gives back a Served costing the price times the count.

                    Test it at the top: keep ale at 2 gold and wine at 5 in IService variables, and take 2 ales and 1 wine:

                    ```text
                    ale: Served { Cost = 4 }
                    wine: Served { Cost = 5 }
                    ```
                    """,
                ExpectedOutput = "ale: Served { Cost = 4 }\nwine: Served { Cost = 5 }",
                MustContain = ["interface IService", "abstract record Order", "sealed record Served(int Cost) : Order", "sealed record Refused(string Reason) : Order", "class MenuItem"],
                MustNotContain = ["Cost = 4", "Cost = 5"],
                Hint = "Records print themselves, so Console.WriteLine($\"{ale.Name}: {ale.Take(2)}\") shows the case and its cost. MenuItem keeps its name in a property and uses its price inside Take.",
                Solution = """
                    IService ale = new MenuItem("ale", 2);
                    IService wine = new MenuItem("wine", 5);
                    Console.WriteLine($"{ale.Name}: {ale.Take(2)}");
                    Console.WriteLine($"{wine.Name}: {wine.Take(1)}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: rooms",
                Prompt = """
                    Rooms are a second kind of service, with a rule of their own. Add a class `Rooms`, made with the number of free rooms, that implements IService. Its Name is `room`, and it has a property `Free` with a private set. `Take(int nights)` gives back Refused, with the reason `No rooms left.`, when no room is free; otherwise it takes a room and gives back Served for the nights, at 1 gold a night. Name the price with const.

                    Replace the test lines at the top: make Rooms with 1 room, take it for 2 nights, try again for 3, then print how many are free:

                    ```text
                    Served { Cost = 2 }
                    Refused { Reason = No rooms left. }
                    Rooms free: 0
                    ```
                    """,
                StarterCode = """
                    IService ale = new MenuItem("ale", 2);
                    IService wine = new MenuItem("wine", 5);
                    Console.WriteLine($"{ale.Name}: {ale.Take(2)}");
                    Console.WriteLine($"{wine.Name}: {wine.Take(1)}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }
                    """,
                ExpectedOutput = "Served { Cost = 2 }\nRefused { Reason = No rooms left. }\nRooms free: 0",
                MustContain = ["class Rooms", "const int", "No rooms left."],
                MustNotContain = ["Rooms free: 0", "Cost = 2"],
                Hint = "Check for the refusal first and return it; only then take a room with Free-- and return what was served. A parameter called nights still implements Take(int count): only the types have to match.",
                Solution = """
                    var rooms = new Rooms(1);
                    Console.WriteLine(rooms.Take(2));
                    Console.WriteLine(rooms.Take(3));
                    Console.WriteLine($"Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the till",
                Prompt = """
                    Add a class `Till`, with a property `Takings` (private set) and a method `Add(int gold)`. The tavern will tell the till what to add, and nothing else will ever change the takings.

                    Replace the test lines at the top: add 4 and then 3, and print the takings:

                    ```text
                    Takings: 7 gold
                    ```
                    """,
                StarterCode = """
                    var rooms = new Rooms(1);
                    Console.WriteLine(rooms.Take(2));
                    Console.WriteLine(rooms.Take(3));
                    Console.WriteLine($"Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }
                    """,
                ExpectedOutput = "Takings: 7 gold",
                MustContain = ["class Till", "Add(int "],
                MustNotContain = ["Takings: 7"],
                Hint = "Add is one line: Takings += gold. The private set means only Till's own methods can change it.",
                Solution = """
                    var till = new Till();
                    till.Add(4);
                    till.Add(3);
                    Console.WriteLine($"Takings: {till.Takings} gold");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the tavern's words",
                Prompt = """
                    The tavern's words get a class of their own, behind an interface, so the tavern never needs to know where they go. Add an interface `ITavernLog` with two methods, `Sale(string guest, string what, int count, int cost)` and `Refusal(string reason)`, and a class `ConsoleLog` that implements it. A sale prints the way the messy tavern printed it, and a refusal prints its reason as it is.

                    Replace the test lines at the top with a sale and a refusal, through a variable `ITavernLog log`:

                    ```text
                    Ayla: 2 x ale = 4 gold
                    We don't serve mead.
                    ```
                    """,
                StarterCode = """
                    var till = new Till();
                    till.Add(4);
                    till.Add(3);
                    Console.WriteLine($"Takings: {till.Takings} gold");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 2 x ale = 4 gold\nWe don't serve mead.",
                MustContain = ["interface ITavernLog", "class ConsoleLog : ITavernLog", "ITavernLog log"],
                MustNotContain = ["Ayla: 2 x ale"],
                Hint = "A sale's line is $\"{guest}: {count} x {what} = {cost} gold\". The test calls log.Sale(\"Ayla\", \"ale\", 2, 4) and log.Refusal(...).",
                Solution = """
                    ITavernLog log = new ConsoleLog();
                    log.Sale("Ayla", "ale", 2, 4);
                    log.Refusal("We don't serve mead.");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the tavern",
                Prompt = """
                    Now the tavern itself. Add a class `Tavern`, made with an `IService[] menu`, a `Till` and an `ITavernLog`, with two methods:

                    - A private `IService? Find(string what)`, which looks through the menu for a service with that name, and gives back null if there isn't one.
                    - `Serve(string guest, string what, int count)`. If Find gives null, it writes the refusal `We don't serve ...`. Otherwise it tells the service to take the order: if the order is Served, it tells the till to add the cost and writes the sale; if it's Refused, it writes the reason.

                    Replace the test lines at the top with the messy tavern's evening. Keep the rooms (3 of them) and the till in variables of their own, and make the menu ale (2), wine (5), stew (3) and the rooms. Then serve the five orders: Ayla 2 ales, Bram 1 stew, Ayla a room for 2 nights, Cole 1 wine and Cole 1 mead:

                    ```text
                    Ayla: 2 x ale = 4 gold
                    Bram: 1 x stew = 3 gold
                    Ayla: 2 x room = 2 gold
                    Cole: 1 x wine = 5 gold
                    We don't serve mead.
                    ```
                    """,
                StarterCode = """
                    ITavernLog log = new ConsoleLog();
                    log.Sale("Ayla", "ale", 2, 4);
                    log.Refusal("We don't serve mead.");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }
                    """,
                ExpectedOutput = "Ayla: 2 x ale = 4 gold\nBram: 1 x stew = 3 gold\nAyla: 2 x room = 2 gold\nCole: 1 x wine = 5 gold\nWe don't serve mead.",
                MustContain = ["class Tavern", "IService[] menu", "IService? Find(string what)"],
                MustNotContain = ["== \"ale\"", "== \"room\"", "is MenuItem", "is Rooms", "Ayla: 2 x"],
                Hint = "Positional patterns from lesson 2.17.5 take the order apart: if (order is Served(var cost)) ... else if (order is Refused(var reason)) .... Tavern never asks which kind of service it found.",
                Solution = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5), new MenuItem("stew", 3), rooms];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e6",
                Tier = ExerciseTier.Core,
                Title = "Step 6: the report, and the check",
                Prompt = """
                    Add the report as the last line of the program, reading the takings from the till and the free rooms from the rooms. Then compare your output with the messy tavern's, line by line: it should be exactly the same, because tidying never changes what a program does.

                    ```text
                    Ayla: 2 x ale = 4 gold
                    Bram: 1 x stew = 3 gold
                    Ayla: 2 x room = 2 gold
                    Cole: 1 x wine = 5 gold
                    We don't serve mead.
                    Takings: 14 gold. Rooms free: 2
                    ```
                    """,
                StarterCode = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5), new MenuItem("stew", 3), rooms];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 2 x ale = 4 gold\nBram: 1 x stew = 3 gold\nAyla: 2 x room = 2 gold\nCole: 1 x wine = 5 gold\nWe don't serve mead.\nTakings: 14 gold. Rooms free: 2",
                MustContain = ["till.Takings", "rooms.Free"],
                MustNotContain = ["Takings: 14", "Rooms free: 2"],
                Hint = "One line: $\"Takings: {till.Takings} gold. Rooms free: {rooms.Free}\". The rooms in the menu and the rooms variable are the same object, so the report sees the room Ayla took.",
                Solution = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5), new MenuItem("stew", 3), rooms];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);

                    Console.WriteLine($"Takings: {till.Takings} gold. Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: mead and a bath house",
                Prompt = """
                    Tidy code is easy to change. The tavern now serves mead at 4 gold: add it to the menu, after the stew.

                    Then open a bath house. Add a class `Bath`, made with how many baths' worth of hot water there is, that implements IService. Its Name is `bath`, a bath costs 4 gold (a const), and `Take(int count)` gives back Refused, with `Not enough hot water.`, when there isn't enough for that many baths; otherwise it uses up the water and gives back Served. Put a Bath with water for 2 at the end of the menu, and add two orders after Cole's mead: Bram, 1 bath, and Wren, 2 baths.

                    Tavern, MenuItem, Rooms, Till and ConsoleLog don't change at all:

                    ```text
                    Ayla: 2 x ale = 4 gold
                    Bram: 1 x stew = 3 gold
                    Ayla: 2 x room = 2 gold
                    Cole: 1 x wine = 5 gold
                    Cole: 1 x mead = 4 gold
                    Bram: 1 x bath = 4 gold
                    Not enough hot water.
                    Takings: 22 gold. Rooms free: 2
                    ```
                    """,
                StarterCode = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5), new MenuItem("stew", 3), rooms];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);

                    Console.WriteLine($"Takings: {till.Takings} gold. Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 2 x ale = 4 gold\nBram: 1 x stew = 3 gold\nAyla: 2 x room = 2 gold\nCole: 1 x wine = 5 gold\nCole: 1 x mead = 4 gold\nBram: 1 x bath = 4 gold\nNot enough hot water.\nTakings: 22 gold. Rooms free: 2",
                MustContain = ["class Bath", "new MenuItem(\"mead\", 4)", "new Bath(2)"],
                MustNotContain = ["is Bath", "Takings: 22", "== \"bath\""],
                Hint = "Bath is shaped like Rooms, with its own rule: it refuses when count is more than the water left. A long menu reads better with one service per line inside the [ ].",
                Solution = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu =
                    [
                        new MenuItem("ale", 2),
                        new MenuItem("wine", 5),
                        new MenuItem("stew", 3),
                        new MenuItem("mead", 4),
                        rooms,
                        new Bath(2),
                    ];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);
                    tavern.Serve("Bram", "bath", 1);
                    tavern.Serve("Wren", "bath", 2);

                    Console.WriteLine($"Takings: {till.Takings} gold. Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Bath(int hotWater) : IService
                    {
                        private const int Price = 4;
                        private int _hotWater = hotWater;

                        public string Name => "bath";

                        public Order Take(int count)
                        {
                            if (count > _hotWater)
                            {
                                return new Refused("Not enough hot water.");
                            }

                            _hotWater -= count;
                            return new Served(count * Price);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.19.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the night's tally",
                Prompt = """
                    The landlord wants a tally of the night, how many orders were served and how many turned away, as well as every line. Without changing Tavern or ConsoleLog, add a class `TallyLog` that implements ITavernLog and is made with another log, `ITavernLog inner`, to pass the lines on to. It counts sales and refusals in the properties `Sales` and `Refusals` (private set), and passes each one on to the inner log.

                    Keep a TallyLog wrapped around a ConsoleLog in a variable at the top, hand it to the tavern, and print the tally before the report. This is the finished tavern:

                    ```text
                    Ayla: 2 x ale = 4 gold
                    Bram: 1 x stew = 3 gold
                    Ayla: 2 x room = 2 gold
                    Cole: 1 x wine = 5 gold
                    Cole: 1 x mead = 4 gold
                    Bram: 1 x bath = 4 gold
                    Not enough hot water.
                    Orders served: 6. Turned away: 1.
                    Takings: 22 gold. Rooms free: 2
                    ```
                    """,
                StarterCode = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    IService[] menu =
                    [
                        new MenuItem("ale", 2),
                        new MenuItem("wine", 5),
                        new MenuItem("stew", 3),
                        new MenuItem("mead", 4),
                        rooms,
                        new Bath(2),
                    ];
                    var tavern = new Tavern(menu, till, new ConsoleLog());

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);
                    tavern.Serve("Bram", "bath", 1);
                    tavern.Serve("Wren", "bath", 2);

                    Console.WriteLine($"Takings: {till.Takings} gold. Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Bath(int hotWater) : IService
                    {
                        private const int Price = 4;
                        private int _hotWater = hotWater;

                        public string Name => "bath";

                        public Order Take(int count)
                        {
                            if (count > _hotWater)
                            {
                                return new Refused("Not enough hot water.");
                            }

                            _hotWater -= count;
                            return new Served(count * Price);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 2 x ale = 4 gold\nBram: 1 x stew = 3 gold\nAyla: 2 x room = 2 gold\nCole: 1 x wine = 5 gold\nCole: 1 x mead = 4 gold\nBram: 1 x bath = 4 gold\nNot enough hot water.\nOrders served: 6. Turned away: 1.\nTakings: 22 gold. Rooms free: 2",
                MustContain = ["class TallyLog", "ITavernLog inner", "new TallyLog(new ConsoleLog())"],
                MustNotContain = ["Orders served: 6", "Turned away: 1", "is TallyLog"],
                Hint = "Each of TallyLog's methods does two things: counts, then calls the same method on inner. The tavern can't tell the difference: it's handed an ITavernLog either way.",
                Solution = """
                    var rooms = new Rooms(3);
                    var till = new Till();
                    var tally = new TallyLog(new ConsoleLog());
                    IService[] menu =
                    [
                        new MenuItem("ale", 2),
                        new MenuItem("wine", 5),
                        new MenuItem("stew", 3),
                        new MenuItem("mead", 4),
                        rooms,
                        new Bath(2),
                    ];
                    var tavern = new Tavern(menu, till, tally);

                    tavern.Serve("Ayla", "ale", 2);
                    tavern.Serve("Bram", "stew", 1);
                    tavern.Serve("Ayla", "room", 2);
                    tavern.Serve("Cole", "wine", 1);
                    tavern.Serve("Cole", "mead", 1);
                    tavern.Serve("Bram", "bath", 1);
                    tavern.Serve("Wren", "bath", 2);

                    Console.WriteLine($"Orders served: {tally.Sales}. Turned away: {tally.Refusals}.");
                    Console.WriteLine($"Takings: {till.Takings} gold. Rooms free: {rooms.Free}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }

                    class Rooms(int free) : IService
                    {
                        private const int NightPrice = 1;

                        public string Name => "room";
                        public int Free { get; private set; } = free;

                        public Order Take(int nights)
                        {
                            if (Free == 0)
                            {
                                return new Refused("No rooms left.");
                            }

                            Free--;
                            return new Served(nights * NightPrice);
                        }
                    }

                    class Bath(int hotWater) : IService
                    {
                        private const int Price = 4;
                        private int _hotWater = hotWater;

                        public string Name => "bath";

                        public Order Take(int count)
                        {
                            if (count > _hotWater)
                            {
                                return new Refused("Not enough hot water.");
                            }

                            _hotWater -= count;
                            return new Served(count * Price);
                        }
                    }

                    class Till
                    {
                        public int Takings { get; private set; } = 0;

                        public void Add(int gold) => Takings += gold;
                    }

                    interface ITavernLog
                    {
                        void Sale(string guest, string what, int count, int cost);
                        void Refusal(string reason);
                    }

                    class ConsoleLog : ITavernLog
                    {
                        public void Sale(string guest, string what, int count, int cost) =>
                            Console.WriteLine($"{guest}: {count} x {what} = {cost} gold");

                        public void Refusal(string reason) => Console.WriteLine(reason);
                    }

                    class TallyLog(ITavernLog inner) : ITavernLog
                    {
                        public int Sales { get; private set; } = 0;
                        public int Refusals { get; private set; } = 0;

                        public void Sale(string guest, string what, int count, int cost)
                        {
                            Sales++;
                            inner.Sale(guest, what, count, cost);
                        }

                        public void Refusal(string reason)
                        {
                            Refusals++;
                            inner.Refusal(reason);
                        }
                    }

                    class Tavern(IService[] menu, Till till, ITavernLog log)
                    {
                        public void Serve(string guest, string what, int count)
                        {
                            IService? service = Find(what);
                            if (service is null)
                            {
                                log.Refusal($"We don't serve {what}.");
                                return;
                            }

                            Order order = service.Take(count);
                            if (order is Served(var cost))
                            {
                                till.Add(cost);
                                log.Sale(guest, what, count, cost);
                            }
                            else if (order is Refused(var reason))
                            {
                                log.Refusal(reason);
                            }
                        }

                        private IService? Find(string what)
                        {
                            foreach (IService service in menu)
                            {
                                if (service.Name == what)
                                {
                                    return service;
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
                Id = "2.19.9.d1",
                Prompt = """
                    The menu has ale and wine, but only ale can ever be found: the program says it doesn't serve wine. Fix Find so it prints:

                    ```text
                    ale: Served { Cost = 2 }
                    wine: Served { Cost = 5 }
                    We don't serve mead.
                    ```
                    """,
                BrokenCode = """
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5)];
                    string[] orders = ["ale", "wine", "mead"];

                    foreach (string order in orders)
                    {
                        IService? service = Find(order);
                        Console.WriteLine(service is null ? $"We don't serve {order}." : $"{order}: {service.Take(1)}");
                    }

                    IService? Find(string what)
                    {
                        foreach (IService service in menu)
                        {
                            if (service.Name == what)
                            {
                                return service;
                            }

                            return null;
                        }

                        return null;
                    }

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }
                    """,
                ExpectedOutput = "ale: Served { Cost = 2 }\nwine: Served { Cost = 5 }\nWe don't serve mead.",
                Hint = "Trace Find for wine. The first service is ale, which doesn't match, so what happens next? \"Not found\" can only be known once every service has been checked.",
                Solution = """
                    IService[] menu = [new MenuItem("ale", 2), new MenuItem("wine", 5)];
                    string[] orders = ["ale", "wine", "mead"];

                    foreach (string order in orders)
                    {
                        IService? service = Find(order);
                        Console.WriteLine(service is null ? $"We don't serve {order}." : $"{order}: {service.Take(1)}");
                    }

                    IService? Find(string what)
                    {
                        foreach (IService service in menu)
                        {
                            if (service.Name == what)
                            {
                                return service;
                            }
                        }

                        return null;
                    }

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;

                    class MenuItem(string name, int price) : IService
                    {
                        public string Name { get; } = name;

                        public Order Take(int count) => new Served(price * count);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.19.9.d2",
                Prompt = """
                    The new bath house won't build: **CS0535**, 'Bath' does not implement interface member 'IService.Name'. Fix it so it prints:

                    ```text
                    bath: Served { Cost = 4 }
                    ```
                    """,
                BrokenCode = """
                    IService bath = new Bath(2);
                    Console.WriteLine($"{bath.Name}: {bath.Take(1)}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class Bath(int hotWater) : IService
                    {
                        private const int Price = 4;
                        private int _hotWater = hotWater;

                        public Order Take(int count)
                        {
                            if (count > _hotWater)
                            {
                                return new Refused("Not enough hot water.");
                            }

                            _hotWater -= count;
                            return new Served(count * Price);
                        }
                    }
                    """,
                ExpectedOutput = "bath: Served { Cost = 4 }",
                Hint = "Every service needs the name the tavern finds it by. Rooms has public string Name => \"room\";.",
                Solution = """
                    IService bath = new Bath(2);
                    Console.WriteLine($"{bath.Name}: {bath.Take(1)}");

                    interface IService
                    {
                        string Name { get; }
                        Order Take(int count);
                    }

                    abstract record Order;
                    sealed record Served(int Cost) : Order;
                    sealed record Refused(string Reason) : Order;

                    class Bath(int hotWater) : IService
                    {
                        private const int Price = 4;
                        private int _hotWater = hotWater;

                        public string Name => "bath";

                        public Order Take(int count)
                        {
                            if (count > _hotWater)
                            {
                                return new Refused("Not enough hot water.");
                            }

                            _hotWater -= count;
                            return new Served(count * Price);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "By step 6, why must the tidy tavern print exactly what the messy one did?",
                null,
                ["Tidying must never change what a program does, and matching the old output proves it didn't", "Because the compiler copies the old output", "Because records always print the same text", "It doesn't need to: tidy code is allowed to print differently"],
                0,
                "Steps 1 to 6 are a refactoring. Comparing the output line by line is how you know nothing changed for the player."),
            new QuizQuestion(
                "In the tidy tavern, what does adding mead take?",
                null,
                ["One new line in the menu", "A new arm in an if-chain inside Serve", "A new class and a change to Tavern", "A new interface"],
                0,
                "MenuItem already knows how to serve anything with a price. Tavern only ever sees IService, so it doesn't change."),
            new QuizQuestion(
                "Why does Tavern take its menu, till and log in its constructor?",
                null,
                ["It depends only on what it's handed, so any of them can be swapped without changing Tavern", "Constructors make the program faster", "Fields can't hold interfaces", "So the tavern can make its own with new"],
                0,
                "That's the dependency inversion principle at work: step 8 swaps in a TallyLog, and Tavern never notices."),
            new QuizQuestion(
                "Why is Till a plain class, with no interface?",
                null,
                ["Nothing about it varies or needs swapping, so an interface would add nothing", "Classes with properties can't implement interfaces", "Interfaces can't have methods that add numbers", "Because it was written in step 3"],
                0,
                "Interfaces earn their place where things vary. The till only ever adds up gold."),
            new QuizQuestion(
                "The bath house refuses Wren for lack of hot water. Why doesn't Tavern need to know about baths at all?",
                null,
                ["Bath keeps IService's promise, Served or Refused, so Tavern treats it like any other service", "Tavern checks for baths with is Bath", "Bath is derived from Rooms", "The refusal is printed by Bath itself"],
                0,
                "Every service gives back a result Tavern already understands. That's the Liskov substitution principle keeping the open-closed door open."),
        ],
        RecapCards =
        [
            new RecapCard("2.19.9.c1", "How do you start tidying a messy class?", "Keep its output, list its jobs and what varies, then build small tested pieces and compare the output at the end."),
            new RecapCard("2.19.9.c2", "In the tidy tavern, what makes a new kind of service cheap to add?", "Tavern depends only on IService, so a new kind is one new class and one line in the menu."),
            new RecapCard("2.19.9.c3", "How can you add a job around an existing object without changing it?", "Wrap it: a new class implements the same interface, holds the old object, does its extra job and passes the work on."),
        ],
    };
}
