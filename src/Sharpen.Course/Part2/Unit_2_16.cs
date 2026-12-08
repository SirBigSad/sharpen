namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.16, Extension methods and partial types: adding methods and properties to types you didn't write, writing one
/// class in several parts, types inside types, and the access levels that matter once code spreads over several files
/// and projects, ending with a small toolkit of text and dice helpers. It's for someone who has just finished unit 2.15.
/// Lessons' programs are one file each, so parts that would live in separate files are shown one after another.
/// </summary>
internal static class Unit_2_16
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ExtensionMethods(),
        ExtensionBlocks(),
        PartialClasses(),
        PartialMethods(),
        NestedTypes(),
        InternalAndFile(),
        ProjectHelpersForTextAndDice(),
    ];

    private static LessonContent ExtensionMethods() => new()
    {
        LessonId = "2.16.1",
        Concept = """
            You use types you didn't write all the time: string, int, arrays, DateTime. Each comes with methods of its own, such as ToUpper and Trim, and sooner or later you want one more. A game needs to shout a battle cry, put a capital at the start of a name, or turn a rarity into a colour word. You can't add a method to string, because its code isn't yours. So far you'd have written a static method and handed it the value: `TextTools.Shout(cry)`.

            An **extension method** is a static method that can be called as if it belonged to another type: `cry.Shout()`. It reads from left to right, like the type's own methods, and it chains with them: `name.Trim().Shout()` instead of `TextTools.Shout(name.Trim())`.

            Think of a clip-on lens for a phone's camera. It gives the phone something new to do, without opening the phone or asking its maker. But it only works with the outside of the phone: it can't change anything inside.

            **An extension method:**

            ```
            string cry = "for emberfall";
            Console.WriteLine(cry.Shout());

            static class TextExtensions
            {
                public static string Shout(this string text) => text.ToUpper() + "!";
            }
            ```

            ```text
            FOR EMBERFALL!
            ```

            **Piece by piece:**

            - `static class TextExtensions` is a static class, as in lesson 1.13.1. Its name says what it holds: extensions for text. Ending the name with Extensions is the usual habit.
            - `public static string Shout(...)` is an ordinary public static method that hands back a string.
            - `this string text` is what makes it an extension method. `this` in front of the first parameter says: this method can be called on a string, and that string arrives as text. The parameter's type, string, is the type being extended. It's the same keyword as lesson 2.1.8's this, with a related job: there it means the object the code is running for, and here it marks the parameter that gets the value the method is called on.
            - `cry.Shout()` is a value, a dot and the method's name, as if string had a Shout method of its own. The compiler hands cry to Shout as text. The brackets are empty because the first parameter is already filled.

            **More parameters.** Parameters after the first are written in the brackets as usual:

            ```
            static class NameExtensions
            {
                public static string WithTitle(this string name, string title) => $"{title} {name}";
            }
            ```

            `ayla.WithTitle("Ranger")` gives `Ranger Ayla` when ayla holds "Ayla": the value before the dot goes to name, and "Ranger" goes to title.

            **Still a static method.** `TextExtensions.Shout(cry)` works too, and runs exactly the same code. The `cry.Shout()` way is the one people write.

            **Any type at all.** You can extend string, int and DateTime; arrays, with `this int[] rolls`; your own records and classes; and enums, which can't hold methods of their own. Extend an interface (unit 2.10), and every type that implements it gets the method.

            **The rules:**

            1. Put it in a static class. The class can't be generic, and it can't be inside another class.
            2. Make the method public and static, and write this before its first parameter. That parameter's type is the type you're extending.
            3. Call it on a value of that type: the value, a dot, the name, and any other arguments in the brackets.
            4. The type's own methods come first. If the type already has a method that fits the call, yours is never used.
            5. An extension method is outside code. It can only use the type's public members, never its private ones.

            **Common mistakes:**

            - Leaving out this. Then Shout is just a static method, and `cry.Shout()` is **CS1061**: 'string' does not contain a definition for 'Shout' and no accessible extension method 'Shout' accepting a first argument of type 'string' could be found. A misspelt name gets the same error.
            - Leaving out static on the class: **CS1106**, Extension method must be defined in a non-generic static class.
            - Putting this on a parameter that isn't the first: **CS1100**, which says the method has a parameter modifier 'this' which is not on the first parameter.
            """,
        UnderTheHood = """
            **A static call in disguise.** The compiler turns `cry.Shout()` into `TextExtensions.Shout(cry)`. Nothing is added to string: no object changes, and the call costs exactly the same as the static method called the long way. The compiler also marks the method with an attribute (lesson 1.16.4) called Extension, which is how code in other projects finds your extension methods.

            **How the compiler finds one.** For `cry.Shout()`, it looks at string's own members first. Only if none of them fits does it look for extension methods, in the static classes it can see: the ones in your file, and the ones in namespaces you've brought in with using directives (lesson 1.18.5). That's why the type's own methods always win, and why an extension method in another namespace needs that namespace's using.

            **Chosen while compiling.** Like an overload (lesson 1.13.2), an extension method is picked from the declared type (lesson 2.9.3), before the program runs. It can't be virtual and can't be overridden. If one extension method is written for Monster and another for Goblin, a Goblin kept in a Monster variable gets the Monster one.

            **On null.** Because it's a static call, `text.Shout()` doesn't stop at the dot when text holds null, the way an instance method would. Shout is called with null, and only fails if it uses it.

            **You've had some all along.** One of Sharpen's implicit usings (lesson 1.18.6) is System.Linq, a library of extension methods for arrays and other collections. Part 3 teaches it as LINQ.
            """,
        Examples =
        [
            new WorkedExample(
                "A method for string",
                """
                string cry = "for emberfall";
                Console.WriteLine(cry.Shout());
                Console.WriteLine("hold the line".Shout());
                Console.WriteLine(TextExtensions.Shout("charge"));

                static class TextExtensions
                {
                    public static string Shout(this string text) => text.ToUpper() + "!";
                }
                """,
                """
                This prints:

                ```text
                FOR EMBERFALL!
                HOLD THE LINE!
                CHARGE!
                ```

                Line 2 calls Shout on a variable, and line 3 on a string written straight into the code: any string will do. Line 4 calls it the long way, as the static method it really is. All three run the same code: the compiler turns the first two into calls like the third.

                `this string text` is what makes the short way work. The method itself is one line written with =>, as in lesson 1.7.9.

                **Try this:** delete `this` and run it. Lines 2 and 3 now get CS1061, because string has no Shout and nothing extends it. Line 4 is still fine.
                """),
            new WorkedExample(
                "Methods for an enum",
                """
                Rarity[] finds = [Rarity.Common, Rarity.Rare, Rarity.Epic];

                foreach (Rarity rarity in finds)
                {
                    Console.WriteLine($"{rarity}: {rarity.Colour()}, budget x{rarity.Multiplier()}");
                }

                enum Rarity { Common, Uncommon, Rare, Epic }

                static class RarityExtensions
                {
                    public static string Colour(this Rarity rarity) => rarity switch
                    {
                        Rarity.Common => "white",
                        Rarity.Uncommon => "green",
                        Rarity.Rare => "blue",
                        _ => "purple",
                    };

                    public static double Multiplier(this Rarity rarity) => rarity switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        _ => 2.4,
                    };
                }
                """,
                """
                This prints:

                ```text
                Common: white, budget x1
                Rare: blue, budget x1.8
                Epic: purple, budget x2.4
                ```

                An enum (lesson 1.16.1) is a list of named choices, and it can't hold methods of its own. Extension methods give it some: `rarity.Colour()` reads as if Rarity had always had it. Each method is a switch expression (lesson 1.12.2) on the value before the dot.

                The multipliers are Emberfall's item budgets: a rare item gets 1.8 times the stats of a common one at the same level. Keeping them in one place, next to the enum, means there's one place to change them.

                **Try this:** add Uncommon to the finds array. It prints green and 1.35.
                """),
            new WorkedExample(
                "One method for every type with an interface",
                """
                var ayla = new Hero("Ayla", 54, 150);
                var wolf = new Wolf(20, 30);

                Console.WriteLine($"Ayla wounded: {ayla.IsWounded()}");
                Console.WriteLine($"Wolf wounded: {wolf.IsWounded()}");

                interface IHasHealth
                {
                    int Health { get; }
                    int MaxHealth { get; }
                }

                record Hero(string Name, int Health, int MaxHealth) : IHasHealth;

                record Wolf(int Health, int MaxHealth) : IHasHealth;

                static class HealthExtensions
                {
                    public static bool IsWounded(this IHasHealth target) => target.Health * 2 < target.MaxHealth;
                }
                """,
                """
                This prints `Ayla wounded: True` and then `Wolf wounded: False`.

                IsWounded extends the interface IHasHealth, so it works on anything that implements it: Hero and Wolf both do. Ayla's 54 health, doubled, is 108, which is less than her 150, so she's below half. The wolf's 20, doubled, is 40, which isn't less than 30.

                An interface with a default method (lesson 2.10.6) could do this too, if the interface were yours. An extension method works on interfaces you didn't write as well.

                **Try this:** add a third record, `Bear(int Health, int MaxHealth) : IHasHealth`, make one with 10 health out of 90, and print whether it's wounded. Nothing in HealthExtensions needs to change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string door = "the north gate";
                Console.WriteLine(door.Shout());

                static class TextExtensions
                {
                    public static string Shout(this string text) => text.ToUpper() + "!";
                }
                """,
                "What does this print?",
                ["THE NORTH GATE!", "the north gate!", "THE NORTH GATE", "Error CS1061: string has no Shout method"],
                0,
                "Shout is an extension method for string, so door.Shout() calls it with door as text. It hands back the text in capitals with ! on the end."),
            new PredictQuestion(
                """
                Console.WriteLine("ayla".ToUpper());

                static class TextExtensions
                {
                    public static string ToUpper(this string text) => "Never used";
                }
                """,
                "What does this print?",
                ["AYLA", "Never used", "ayla", "Error: ToUpper is declared twice"],
                0,
                "string has its own ToUpper, and it fits the call, so the compiler never looks for an extension method. The type's own methods always come first."),
            new PredictQuestion(
                """
                string name = "Bram";
                Console.WriteLine(name.WithTitle("Sir"));

                static class NameExtensions
                {
                    public static string WithTitle(this string name, string title) => $"{title} {name}";
                }
                """,
                "What does this print?",
                ["Sir Bram", "Bram Sir", "Sir", "Error: WithTitle needs two arguments"],
                0,
                "The value before the dot, Bram, fills the first parameter, name. The argument in the brackets, Sir, fills the second, title. The method puts the title first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A whisper",
                Prompt = """
                    Write a static class `TextExtensions` with an extension method `Whisper` for string, which hands back the text in small letters with `...` after it. Store `WHO GOES THERE` in a variable, and print it whispered:

                    ```text
                    who goes there...
                    ```
                    """,
                ExpectedOutput = "who goes there...",
                MustContain = ["this string", ".Whisper()"],
                MustNotContain = ["who goes there"],
                Hint = "Copy the shape of Shout: public static string Whisper(this string text), handing back text.ToLower() + \"...\".",
                Solution = """
                    string call = "WHO GOES THERE";
                    Console.WriteLine(call.Whisper());

                    static class TextExtensions
                    {
                        public static string Whisper(this string text) => text.ToLower() + "...";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From helper to extension",
                Prompt = """
                    This program calls a static helper the long way: `Money.AsGold(gold)`. Make AsGold an extension method for int, and change the call to `gold.AsGold()`. It should still print:

                    ```text
                    250 gold
                    ```
                    """,
                StarterCode = """
                    int gold = 250;
                    Console.WriteLine(Money.AsGold(gold));

                    static class Money
                    {
                        public static string AsGold(int amount) => $"{amount} gold";
                    }
                    """,
                ExpectedOutput = "250 gold",
                MustContain = ["this int", "gold.AsGold()"],
                MustNotContain = ["Money.AsGold("],
                Hint = "Two changes: this in front of the parameter, so it reads this int amount, and the call written as gold.AsGold().",
                Solution = """
                    int gold = 250;
                    Console.WriteLine(gold.AsGold());

                    static class Money
                    {
                        public static string AsGold(this int amount) => $"{amount} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A title for a name",
                Prompt = """
                    Write an extension method `WithTitle(this string name, string title)` that hands back the title, a space and the name. Store `Wren` and `Cole` in two variables, and use WithTitle on each to print:

                    ```text
                    Healer Wren
                    Captain Cole
                    ```
                    """,
                ExpectedOutput = "Healer Wren\nCaptain Cole",
                MustContain = ["this string", ".WithTitle("],
                MustNotContain = ["Healer Wren", "Captain Cole"],
                Hint = "The name comes from the value before the dot, and the title from the brackets: healer.WithTitle(\"Healer\").",
                Solution = """
                    string healer = "Wren";
                    string captain = "Cole";
                    Console.WriteLine(healer.WithTitle("Healer"));
                    Console.WriteLine(captain.WithTitle("Captain"));

                    static class NameExtensions
                    {
                        public static string WithTitle(this string name, string title) => $"{title} {name}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing word",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**: 'string' does not contain a definition for 'Tidy' and no accessible extension method 'Tidy' accepting a first argument of type 'string' could be found. Fix the method so it prints:

                    ```text
                    [north]
                    ```
                    """,
                StarterCode = """
                    string answer = "  North  ";
                    Console.WriteLine($"[{answer.Tidy()}]");

                    static class TextExtensions
                    {
                        public static string Tidy(string text) => text.Trim().ToLower();
                    }
                    """,
                ExpectedOutput = "[north]",
                MustContain = ["answer.Tidy()"],
                Hint = "Tidy is a static method, but nothing says it can be called on a string. Which word goes in front of its first parameter?",
                Solution = """
                    string answer = "  North  ";
                    Console.WriteLine($"[{answer.Tidy()}]");

                    static class TextExtensions
                    {
                        public static string Tidy(this string text) => text.Trim().ToLower();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Item budgets",
                Prompt = """
                    In Emberfall, an item's budget for stats is its level × its rarity's multiplier × its slot's weight. A weapon's slot weight is 1.6.

                    Write an enum `Rarity` with Common, Uncommon, Rare and Epic, and an extension method `Multiplier()` for it that hands back 1.0, 1.35, 1.8 and 2.4. Use it to work out the budget of a level 15 rare weapon and a level 10 epic weapon, keeping the whole number with a cast to int, and print:

                    ```text
                    Level 15 Rare weapon: 43 to spend
                    Level 10 Epic weapon: 38 to spend
                    ```
                    """,
                ExpectedOutput = "Level 15 Rare weapon: 43 to spend\nLevel 10 Epic weapon: 38 to spend",
                MustContain = ["this Rarity", ".Multiplier()"],
                MustNotContain = ["43", "38"],
                Hint = "A method PrintBudget(int level, Rarity rarity) can do one line: (int)(level * rarity.Multiplier() * 1.6) is the budget, and {rarity} prints its name.",
                Solution = """
                    PrintBudget(15, Rarity.Rare);
                    PrintBudget(10, Rarity.Epic);

                    void PrintBudget(int level, Rarity rarity)
                    {
                        int budget = (int)(level * rarity.Multiplier() * 1.6);
                        Console.WriteLine($"Level {level} {rarity} weapon: {budget} to spend");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    static class RarityExtensions
                    {
                        public static double Multiplier(this Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 1.0,
                            Rarity.Uncommon => 1.35,
                            Rarity.Rare => 1.8,
                            _ => 2.4,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a framed title",
                Prompt = """
                    Without looking back, write an extension method `Framed` for string that puts `== ` before the text and ` ==` after it. Store two place names in variables and print them framed:

                    ```text
                    == The Ember Road ==
                    == The Sleeping Fox ==
                    ```
                    """,
                ExpectedOutput = "== The Ember Road ==\n== The Sleeping Fox ==",
                MustContain = ["this string", ".Framed()"],
                MustNotContain = ["== The"],
                Hint = "A static class, a public static method, and this before the first parameter. The body can be $\"== {title} ==\".",
                Solution = """
                    string road = "The Ember Road";
                    string inn = "The Sleeping Fox";
                    Console.WriteLine(road.Framed());
                    Console.WriteLine(inn.Framed());

                    static class TitleExtensions
                    {
                        public static string Framed(this string title) => $"== {title} ==";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hits on the target",
                Prompt = """
                    Write an extension method for int arrays, `CountAtLeast(this int[] rolls, int target)`, that counts the rolls equal to or above the target. Use it on the rolls 4, 17, 9, 20 and 12 to print:

                    ```text
                    Rolls: 4, 17, 9, 20, 12
                    Hits on 10 or more: 3
                    Hits on 15 or more: 2
                    ```
                    """,
                ExpectedOutput = "Rolls: 4, 17, 9, 20, 12\nHits on 10 or more: 3\nHits on 15 or more: 2",
                MustContain = ["this int[]", ".CountAtLeast("],
                MustNotContain = [": 3", ": 2"],
                Hint = "Inside, a foreach goes through rolls and adds 1 to a count for each roll >= target. string.Join(\", \", rolls) prints the first line.",
                Solution = """
                    int[] rolls = [4, 17, 9, 20, 12];
                    Console.WriteLine($"Rolls: {string.Join(", ", rolls)}");
                    Console.WriteLine($"Hits on 10 or more: {rolls.CountAtLeast(10)}");
                    Console.WriteLine($"Hits on 15 or more: {rolls.CountAtLeast(15)}");

                    static class RollExtensions
                    {
                        public static int CountAtLeast(this int[] rolls, int target)
                        {
                            int hits = 0;
                            foreach (int roll in rolls)
                            {
                                if (roll >= target)
                                {
                                    hits++;
                                }
                            }

                            return hits;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The town crier",
                Prompt = """
                    The town crier reads out notices, and they're written in a hurry. Write two extension methods for string:

                    - `Capitalised()` hands back the text with its first letter in capitals.
                    - `AsSentence()` hands back the text with a full stop on the end, unless it already ends with `.`, `!` or `?`.

                    Go through these notices with a foreach, and print each one with the two methods chained: `notice.Capitalised().AsSentence()`.

                    ```
                    string[] notices = ["the gates close at dusk", "beware the wolves!", "who has seen the miller's cat?"];
                    ```

                    It should print:

                    ```text
                    The gates close at dusk.
                    Beware the wolves!
                    Who has seen the miller's cat?
                    ```
                    """,
                ExpectedOutput = "The gates close at dusk.\nBeware the wolves!\nWho has seen the miller's cat?",
                MustContain = ["this string", ".Capitalised().AsSentence()"],
                MustNotContain = ["The gates", "Beware", "Who has"],
                Hint = "char.ToUpper(text[0]) + text.Substring(1) capitalises the first letter. For AsSentence, check text.EndsWith(\".\") and the other two first, and hand back the text unchanged if any is true.",
                Solution = """
                    string[] notices = ["the gates close at dusk", "beware the wolves!", "who has seen the miller's cat?"];

                    foreach (string notice in notices)
                    {
                        Console.WriteLine(notice.Capitalised().AsSentence());
                    }

                    static class CrierExtensions
                    {
                        public static string Capitalised(this string text) => char.ToUpper(text[0]) + text.Substring(1);

                        public static string AsSentence(this string text)
                        {
                            if (text.EndsWith(".") || text.EndsWith("!") || text.EndsWith("?"))
                            {
                                return text;
                            }

                            return text + ".";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.16.1.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1106**: Extension method must be defined in a non-generic static class. Fix it so it prints:

                    ```text
                    FIREBALL!
                    ```
                    """,
                BrokenCode = """
                    string spell = "fireball";
                    Console.WriteLine(spell.Shout());

                    class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpper() + "!";
                    }
                    """,
                ExpectedOutput = "FIREBALL!",
                Hint = "The method is static, but read the message again: what must the class be?",
                Solution = """
                    string spell = "fireball";
                    Console.WriteLine(spell.Shout());

                    static class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpper() + "!";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.16.1.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS1100**, which says WithTitle has a parameter modifier 'this' which is not on the first parameter. Fix it so it prints:

                    ```text
                    Ranger Ayla
                    ```
                    """,
                BrokenCode = """
                    string name = "Ayla";
                    Console.WriteLine(name.WithTitle("Ranger"));

                    static class NameExtensions
                    {
                        public static string WithTitle(string title, this string name) => $"{title} {name}";
                    }
                    """,
                ExpectedOutput = "Ranger Ayla",
                Hint = "The value before the dot always goes to the first parameter. Which parameter should get name?",
                Solution = """
                    string name = "Ayla";
                    Console.WriteLine(name.WithTitle("Ranger"));

                    static class NameExtensions
                    {
                        public static string WithTitle(this string name, string title) => $"{title} {name}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a static method an extension method?",
                null,
                ["this in front of its first parameter", "The word Extension in its name", "Being in a class whose name ends with Extensions", "this in front of every parameter"],
                0,
                "this before the first parameter is what lets the method be called on a value of that parameter's type. The class's name is only a habit."),
            new QuizQuestion(
                "What does the compiler turn this call into?",
                "string cry = \"charge\";\nConsole.WriteLine(cry.Shout()); // Shout is in TextExtensions",
                ["TextExtensions.Shout(cry)", "A new method added to string", "cry.TextExtensions.Shout()", "Shout(this cry)"],
                0,
                "An extension method is a static method in disguise. The value before the dot becomes the first argument of an ordinary static call."),
            new QuizQuestion(
                "string already has a Trim method. You write an extension method Trim for string as well. Which one runs for name.Trim()?",
                null,
                ["string's own Trim", "Yours, because it was written more recently", "Neither: the program doesn't compile", "Both, one after the other"],
                0,
                "The compiler looks at the type's own members first. Only when none fits does it look for extension methods, so yours is never used."),
            new QuizQuestion(
                "Where must an extension method be declared?",
                null,
                ["In a static class that isn't generic and isn't inside another class", "In any class at all", "Inside the type it extends", "In a class called Extensions"],
                0,
                "Extension methods live in a non-generic static class at the top level. Inside the type it extends would mean owning that type's code, which is the whole problem."),
            new QuizQuestion(
                "Can an extension method for Hero use Hero's private fields?",
                null,
                ["No: it's outside code, so it only sees public members", "Yes, because it's called on a Hero", "Only if it's in the same file", "Only if Hero is a record"],
                0,
                "An extension method is a static method in another class. It sees exactly what any other outside code sees: the type's public members."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.1.c1", "What is an extension method?", "A static method with this before its first parameter, so it can be called on a value of that type, as in name.Shout()."),
            new RecapCard("2.16.1.c2", "Where does an extension method go?", "In a static class that isn't generic and isn't inside another class."),
            new RecapCard("2.16.1.c3", "What does name.Shout() really run?", "The static call TextExtensions.Shout(name). Nothing is added to string."),
            new RecapCard("2.16.1.c4", "Which wins: a type's own method, or an extension method with the same name?", "The type's own. An extension method is only used when nothing on the type fits the call."),
        ],
    };

    private static LessonContent ExtensionBlocks() => new()
    {
        LessonId = "2.16.2",
        Concept = """
            Lesson 2.16.1's extension methods can only add methods. But some questions read better as properties. A hero's Level is a property, not a method, because it's a fact about her; "is she wounded?" is a fact too, so `hero.IsWounded` reads better than `hero.IsWounded()`. And some helpers belong to a type rather than to a value, the way `TimeSpan.FromMinutes(10)` belongs to TimeSpan. C# 14, which came with .NET 10, added a way to write both. An **extension block** is an `extension(...)` block that adds methods, properties and more to a type you didn't write.

            **Why you'd want it.** Games are full of quick questions about values: is the player's answer blank? Is this level one that unlocks a talent? Is this rarity rare enough to keep? Properties say those as facts. And a game often wants its own way of making a value, such as a TimeSpan from a number of combat rounds.

            Think of the difference between sticky notes and a folder. Classic extension methods are notes stuck on a type one at a time, each saying again which type it's for, with this. An extension block is a folder with the type's name on its cover: everything for string goes inside, and the cover names string once.

            **An extension property:**

            ```
            string answer = "   ";
            Console.WriteLine(answer.IsBlank);
            Console.WriteLine("north".IsBlank);

            static class TextExtensions
            {
                extension(string text)
                {
                    public bool IsBlank => text.Trim().Length == 0;
                }
            }
            ```

            ```text
            True
            False
            ```

            **Piece by piece:**

            - The static class is the same kind as lesson 2.16.1's: extension blocks live where extension methods do.
            - `extension(string text)` opens the block. In the brackets go the type being extended, string, and a name, text, for the value a member is used on. That value is the **receiver**: in `answer.IsBlank`, the receiver is answer.
            - Inside the block's braces, members are written as they would be in a class. `public bool IsBlank => ...` is a computed property (lesson 2.3.6), with no this and no static in front. It uses text the way a class's property uses the class's own fields.
            - `answer.IsBlank` reads the property: no brackets, as with any property.

            **Methods go in blocks too.** A method in a block is written like a method in a class, and used exactly like lesson 2.16.1's:

            ```
            static class TextExtensions
            {
                extension(string text)
                {
                    public bool IsBlank => text.Trim().Length == 0;

                    public string Shout() => text.ToUpper() + "!";
                }
            }
            ```

            **Static members.** A block can also add static members, which are used on the type itself, not on a value. A static member has no receiver, so the block names only the type:

            ```
            static class CombatTime
            {
                extension(TimeSpan)
                {
                    public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                }
            }
            ```

            Now `TimeSpan.FromRounds(7)` works beside TimeSpan's own FromMinutes, and gives 42 seconds, at six seconds a round.

            **The rules:**

            1. A block goes in a static class that isn't generic and isn't inside another type, as extension methods do. One class can hold several blocks, for the same type or different ones, and classic extension methods as well.
            2. `extension(Type name)` names the receiver. Members without static use that name for the value they're used on.
            3. A block whose members are all static can leave the name out: `extension(Type)`.
            4. Static members are used on the type, as in `TimeSpan.FromRounds(7)`, never on a value.
            5. A block can't store anything. It has no fields, so every property works out its answer from the receiver each time it's read, and `{ get; set; }` won't compile.
            6. As before, the type's own members win, and only its public members can be used.

            **Common mistakes:**

            - A member without static in a block with no name: **CS9303**, Cannot declare instance members in an extension block with an unnamed receiver parameter. Give the receiver a name.
            - A block in a class that isn't static: **CS9283**, Extensions must be declared in a top-level, non-generic, static class.
            - Using a static member that nothing adds, often because of a typo: **CS0117**, as in 'TimeSpan' does not contain a definition for 'FromRound'.
            - Brackets on a property, as in `answer.IsBlank()`, or none on a method. An extension property is still a property, and an extension method is still a method.
            """,
        UnderTheHood = """
            **Still static methods.** The compiler turns every member of a block into a static method in your static class. A member without static gets the receiver as its first parameter, exactly like lesson 2.16.1's this parameter; a property becomes a method that takes the receiver and works out the answer. A static member gets no receiver at all. So the old way and the new way compile to the same thing, and a library can move from one to the other without breaking any code that uses it.

            **Why there are no fields.** A string or a TimeSpan has no room for your data, and a block can't add any. An extension property is a question asked of the receiver, worked out afresh every time it's read. Quick questions, such as "is it blank?", suit it well. Anything that needs remembering belongs in a class of your own.

            **How the compiler finds them.** For `answer.IsBlank`, it looks at string's own members first, then at extension members for string in the static classes it can see. For `TimeSpan.FromRounds`, it looks at TimeSpan's own static members first, then at static extension members for TimeSpan.

            **More in a block.** Operators (unit 2.14) are static, so a block with no name can add one to a type you don't own. And a block can have a type parameter (unit 2.13): `extension<T>(T[] items)` extends every kind of array at once, with T standing for the element type.
            """,
        Words =
        [
            new GlossaryWord("receiver", "The value an extension member is used on, such as answer in answer.IsBlank."),
        ],
        Examples =
        [
            new WorkedExample(
                "A property for string",
                """
                string[] answers = ["north", "   ", "", "rest"];

                foreach (string answer in answers)
                {
                    if (answer.IsBlank)
                    {
                        Console.WriteLine("You stand still.");
                    }
                    else
                    {
                        Console.WriteLine($"You choose: {answer}");
                    }
                }

                static class TextExtensions
                {
                    extension(string text)
                    {
                        public bool IsBlank => text.Trim().Length == 0;
                    }
                }
                """,
                """
                This prints:

                ```text
                You choose: north
                You stand still.
                You stand still.
                You choose: rest
                ```

                Each time round, `answer.IsBlank` reads the property with answer as the receiver. Inside the block, text is that answer: Trim takes off the spaces, and if nothing is left, the answer is blank. Three spaces and an empty string both count.

                `if (answer.IsBlank)` reads like a sentence, which is the point of making it a property.

                **Try this:** add a method to the same block, `public string Shout() => text.ToUpper() + "!";`, and print `answer.Shout()` for the answers that aren't blank.
                """),
            new WorkedExample(
                "A property and a method for a record",
                """
                var ayla = new Hero("Ayla", 54, 150);
                var bram = new Hero("Bram", 140, 160);

                Hero[] party = [ayla, bram];
                foreach (Hero hero in party)
                {
                    Console.WriteLine(hero.StateLine());
                    Console.WriteLine($"  Wounded: {hero.IsWounded}");
                }

                record Hero(string Name, int Health, int MaxHealth);

                static class HeroDisplay
                {
                    extension(Hero hero)
                    {
                        public bool IsWounded => hero.Health * 2 < hero.MaxHealth;

                        public string StateLine() => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla: 54/150 health
                  Wounded: True
                Bram: 140/160 health
                  Wounded: False
                ```

                `extension(Hero hero)` names Hero once, and both members use hero for the value they're used on. IsWounded is a property, so it's read without brackets; StateLine is a method, so it has them.

                Hero is your own record here, so why not put these inside it? Imagine Hero belongs to the game's rules, and these two are only about showing it on screen. Keeping them in HeroDisplay keeps Hero small, and keeps the screen's needs out of the rules.

                **Try this:** add a property `public bool IsDown => hero.Health <= 0;` to the block, and a third hero with 0 health.
                """),
            new WorkedExample(
                "Static and instance members for TimeSpan",
                """
                TimeSpan fight = TimeSpan.FromRounds(7);
                Console.WriteLine($"Seven rounds take {fight}");

                TimeSpan rest = TimeSpan.FromMinutes(10);
                Console.WriteLine($"A ten-minute rest lasts {rest.Rounds} rounds");

                static class CombatTime
                {
                    extension(TimeSpan)
                    {
                        public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                    }

                    extension(TimeSpan time)
                    {
                        public int Rounds => (int)(time.TotalSeconds / 6);
                    }
                }
                """,
                """
                This prints:

                ```text
                Seven rounds take 00:00:42
                A ten-minute rest lasts 100 rounds
                ```

                The first block names only the type, so it holds a static member. FromRounds is used on the type, `TimeSpan.FromRounds(7)`, just like TimeSpan's own FromMinutes (lesson 1.17.3). Seven rounds of six seconds is 42 seconds.

                The second block names its receiver, time, so Rounds is used on a value: `rest.Rounds`. Ten minutes is 600 seconds, which is 100 rounds.

                One static class holds both blocks. Six seconds a round is this game's own rule, and now it lives in one place.

                **Try this:** use `TimeSpan.FromRounds(10).Rounds`. It makes a TimeSpan from rounds and turns it straight back: 10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 30, 60);
                Console.WriteLine(wolf.IsWounded ? "It limps." : "It circles you.");

                record Foe(string Name, int Health, int MaxHealth);

                static class FoeExtensions
                {
                    extension(Foe foe)
                    {
                        public bool IsWounded => foe.Health * 2 < foe.MaxHealth;
                    }
                }
                """,
                "What does this print?",
                ["It circles you.", "It limps.", "Error: an extension can't be a property", "Error CS1061: Foe has no IsWounded"],
                0,
                "30 doubled is 60, which isn't less than 60, so IsWounded is false. By this rule, exactly half isn't wounded yet."),
            new PredictQuestion(
                """
                Console.WriteLine(TimeSpan.FromRounds(10));

                static class CombatTime
                {
                    extension(TimeSpan)
                    {
                        public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                    }
                }
                """,
                "What does this print?",
                ["00:01:00", "60", "00:00:10", "Error: TimeSpan has no FromRounds"],
                0,
                "The block adds a static member to TimeSpan, used on the type. Ten rounds of six seconds is 60 seconds, and a TimeSpan prints as hours, minutes and seconds."),
            new PredictQuestion(
                """
                string word = "ember";
                Console.WriteLine(word.Initial);

                static class TextExtensions
                {
                    extension(string text)
                    {
                        public char Initial => char.ToUpper(text[0]);
                    }
                }
                """,
                "What does this print?",
                ["E", "e", "Ember", "Error: a property needs brackets"],
                0,
                "Initial is an extension property, read without brackets. The receiver is word, so text[0] is 'e', and char.ToUpper makes it 'E'."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A question or not",
                Prompt = """
                    Write a static class with an extension block for string, holding a property `IsQuestion` that's true when the text ends with `?`. Go through the lines "Who goes there?" and "Halt." with a foreach, and print:

                    ```text
                    Who goes there? -> True
                    Halt. -> False
                    ```
                    """,
                ExpectedOutput = "Who goes there? -> True\nHalt. -> False",
                MustContain = ["extension(string", ".IsQuestion"],
                MustNotContain = ["IsQuestion()", "this string"],
                Hint = "Copy the shape of IsBlank: extension(string text) { public bool IsQuestion => text.EndsWith(\"?\"); }, and print $\"{line} -> {line.IsQuestion}\".",
                Solution = """
                    string[] lines = ["Who goes there?", "Halt."];

                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line} -> {line.IsQuestion}");
                    }

                    static class TextExtensions
                    {
                        extension(string text)
                        {
                            public bool IsQuestion => text.EndsWith("?");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e2",
                Tier = ExerciseTier.Core,
                Title = "From method to property",
                Prompt = """
                    IsWounded is a fact about a hero, so it should be a property. Move it into an extension block, with the receiver named hero, and read it as `ayla.IsWounded`, with no brackets. It should still print:

                    ```text
                    Wounded: True
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 40, 120);
                    Console.WriteLine($"Wounded: {ayla.IsWounded()}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        public static bool IsWounded(this Hero hero) => hero.Health * 2 < hero.MaxHealth;
                    }
                    """,
                ExpectedOutput = "Wounded: True",
                MustContain = ["extension(Hero hero)", "ayla.IsWounded"],
                MustNotContain = ["this Hero", "IsWounded()"],
                Hint = "Inside extension(Hero hero) { }, write public bool IsWounded => ... with the same sum. No static and no this: the block's receiver is hero.",
                Solution = """
                    var ayla = new Hero("Ayla", 40, 120);
                    Console.WriteLine($"Wounded: {ayla.IsWounded}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        extension(Hero hero)
                        {
                            public bool IsWounded => hero.Health * 2 < hero.MaxHealth;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Night watches",
                Prompt = """
                    A night watch at camp lasts 4 hours. Write an extension block that adds a static method `FromWatches(int watches)` to TimeSpan, using TimeSpan's own `FromHours`. Use it to make three watches, and print:

                    ```text
                    Three watches: 12:00:00
                    ```
                    """,
                ExpectedOutput = "Three watches: 12:00:00",
                MustContain = ["extension(TimeSpan)", "TimeSpan.FromWatches("],
                MustNotContain = ["12:00", "FromHours(12)"],
                Hint = "A block that holds only static members names only the type: extension(TimeSpan) { public static TimeSpan FromWatches(int watches) => ... }.",
                Solution = """
                    TimeSpan night = TimeSpan.FromWatches(3);
                    Console.WriteLine($"Three watches: {night}");

                    static class CampTime
                    {
                        extension(TimeSpan)
                        {
                            public static TimeSpan FromWatches(int watches) => TimeSpan.FromHours(watches * 4);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Talent levels",
                Prompt = """
                    In Emberfall, a hero chooses a new talent every 5 levels. Write an extension block for int with a property `IsTalentLevel` that's true when the number divides by 5 with nothing left over. Loop through levels 1 to 12 and print a line for each talent level:

                    ```text
                    Level 5: choose a talent
                    Level 10: choose a talent
                    ```
                    """,
                ExpectedOutput = "Level 5: choose a talent\nLevel 10: choose a talent",
                MustContain = ["extension(int", ".IsTalentLevel"],
                MustNotContain = ["Level 5", "Level 10"],
                Hint = "The property is number % 5 == 0, using % from lesson 1.10.1. In the loop, if (level.IsTalentLevel) decides whether to print.",
                Solution = """
                    for (int level = 1; level <= 12; level++)
                    {
                        if (level.IsTalentLevel)
                        {
                            Console.WriteLine($"Level {level}: choose a talent");
                        }
                    }

                    static class LevelExtensions
                    {
                        extension(int number)
                        {
                            public bool IsTalentLevel => number % 5 == 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a property and a method",
                Prompt = """
                    Without looking back, write an extension block for string holding two members:

                    - a property `Shouted`: the text in capitals with `!` after it;
                    - a method `Times(int count)`: the text written count times, with a space between each.

                    Use them to print:

                    ```text
                    HOLD THE GATE!
                    ho ho ho
                    ```
                    """,
                ExpectedOutput = "HOLD THE GATE!\nho ho ho",
                MustContain = ["extension(string", ".Shouted", ".Times("],
                MustNotContain = ["HOLD", "ho ho"],
                Hint = "Times can start with string result = text; and add \" \" + text in a loop that runs count - 1 times.",
                Solution = """
                    string order = "hold the gate";
                    string laugh = "ho";
                    Console.WriteLine(order.Shouted);
                    Console.WriteLine(laugh.Times(3));

                    static class TextExtensions
                    {
                        extension(string text)
                        {
                            public string Shouted => text.ToUpper() + "!";

                            public string Times(int count)
                            {
                                string result = text;
                                for (int i = 1; i < count; i++)
                                {
                                    result += " " + text;
                                }

                                return result;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rounds in a rest",
                Prompt = """
                    CombatTime can make a TimeSpan from rounds. Add a second block to it, with the receiver named time, holding a property `Rounds`: how many whole 6-second rounds fit in the time. Then make a 3-minute rest with `TimeSpan.FromMinutes(3)`, and print its rounds as well:

                    ```text
                    Five rounds: 00:00:30
                    A short rest: 30 rounds
                    ```
                    """,
                StarterCode = """
                    TimeSpan fight = TimeSpan.FromRounds(5);
                    Console.WriteLine($"Five rounds: {fight}");

                    static class CombatTime
                    {
                        extension(TimeSpan)
                        {
                            public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                        }
                    }
                    """,
                ExpectedOutput = "Five rounds: 00:00:30\nA short rest: 30 rounds",
                MustContain = ["extension(TimeSpan time)", ".Rounds"],
                MustNotContain = ["30 rounds"],
                Hint = "Rounds is (int)(time.TotalSeconds / 6). It needs its own block, because the first block has no receiver name.",
                Solution = """
                    TimeSpan fight = TimeSpan.FromRounds(5);
                    Console.WriteLine($"Five rounds: {fight}");

                    TimeSpan rest = TimeSpan.FromMinutes(3);
                    Console.WriteLine($"A short rest: {rest.Rounds} rounds");

                    static class CombatTime
                    {
                        extension(TimeSpan)
                        {
                            public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                        }

                        extension(TimeSpan time)
                        {
                            public int Rounds => (int)(time.TotalSeconds / 6);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Worth a second look",
                Prompt = """
                    Write an enum `Rarity` with Common, Uncommon, Rare and Epic, and an extension block for it with two properties:

                    - `Multiplier`: 1.0, 1.35, 1.8 or 2.4;
                    - `IsRareOrBetter`: true for Rare and Epic.

                    Go through Common, Rare and Epic with a foreach, and print:

                    ```text
                    Common: x1, worth a second look: False
                    Rare: x1.8, worth a second look: True
                    Epic: x2.4, worth a second look: True
                    ```
                    """,
                ExpectedOutput = "Common: x1, worth a second look: False\nRare: x1.8, worth a second look: True\nEpic: x2.4, worth a second look: True",
                MustContain = ["extension(Rarity", ".Multiplier", ".IsRareOrBetter"],
                MustNotContain = ["Multiplier()", "IsRareOrBetter()"],
                Hint = "Multiplier is a switch expression on the receiver. Enums can be compared with >=, so IsRareOrBetter can be rarity >= Rarity.Rare.",
                Solution = """
                    Rarity[] drops = [Rarity.Common, Rarity.Rare, Rarity.Epic];

                    foreach (Rarity rarity in drops)
                    {
                        Console.WriteLine($"{rarity}: x{rarity.Multiplier}, worth a second look: {rarity.IsRareOrBetter}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    static class RarityExtensions
                    {
                        extension(Rarity rarity)
                        {
                            public double Multiplier => rarity switch
                            {
                                Rarity.Common => 1.0,
                                Rarity.Uncommon => 1.35,
                                Rarity.Rare => 1.8,
                                _ => 2.4,
                            };

                            public bool IsRareOrBetter => rarity >= Rarity.Rare;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The status strip",
                Prompt = """
                    Emberfall shows the party's health in a status strip. The rules give you a record, `Hero(string Name, int Health, int MaxHealth)`, and the screen adds what it needs in an extension block:

                    - `HealthBar`: a property giving 10 characters in square brackets, a `#` for each whole tenth of health left and a `-` for the rest. The number of #s is Health * 10 / MaxHealth.
                    - `IsDown`: a property that's true when Health is 0 or less.
                    - `StatusLine()`: a method giving the name, the bar and the health, with ` (down)` on the end if the hero is down.

                    Print a status line for Ayla (120 of 150), Bram (45 of 160) and Wren (0 of 90):

                    ```text
                    Ayla [########--] 120/150
                    Bram [##--------] 45/160
                    Wren [----------] 0/90 (down)
                    ```
                    """,
                ExpectedOutput = "Ayla [########--] 120/150\nBram [##--------] 45/160\nWren [----------] 0/90 (down)",
                MustContain = ["extension(Hero", ".StatusLine()", "IsDown", "HealthBar"],
                MustNotContain = ["########", "120/150", "0/90"],
                Hint = "\"\".PadRight(filled, '#') makes a run of filled # signs (lesson 1.9.11). StatusLine can use the other two members on its own receiver: hero.HealthBar and hero.IsDown.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 120, 150), new Hero("Bram", 45, 160), new Hero("Wren", 0, 90)];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine(hero.StatusLine());
                    }

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroStatus
                    {
                        extension(Hero hero)
                        {
                            public string HealthBar
                            {
                                get
                                {
                                    int filled = hero.Health * 10 / hero.MaxHealth;
                                    return "[" + "".PadRight(filled, '#') + "".PadRight(10 - filled, '-') + "]";
                                }
                            }

                            public bool IsDown => hero.Health <= 0;

                            public string StatusLine()
                            {
                                string down = hero.IsDown ? " (down)" : "";
                                return $"{hero.Name} {hero.HealthBar} {hero.Health}/{hero.MaxHealth}{down}";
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
                Id = "2.16.2.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS9303**: Cannot declare instance members in an extension block with an unnamed receiver parameter, and **CS0103** because the name text doesn't exist. Fix the block so it prints:

                    ```text
                    Nothing typed.
                    ```
                    """,
                BrokenCode = """
                    string answer = "  ";
                    Console.WriteLine(answer.IsBlank ? "Nothing typed." : answer);

                    static class TextExtensions
                    {
                        extension(string)
                        {
                            public bool IsBlank => text.Trim().Length == 0;
                        }
                    }
                    """,
                ExpectedOutput = "Nothing typed.",
                Hint = "IsBlank isn't static, so it's used on a value. The block must name that value, the receiver, and the property already calls it text.",
                Solution = """
                    string answer = "  ";
                    Console.WriteLine(answer.IsBlank ? "Nothing typed." : answer);

                    static class TextExtensions
                    {
                        extension(string text)
                        {
                            public bool IsBlank => text.Trim().Length == 0;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can an extension block add that a classic extension method can't?",
                null,
                ["Properties and static members", "Fields that store data", "Access to the type's private members", "Nothing: the two are exactly the same"],
                0,
                "Classic extension methods can only add methods used on a value. Blocks add properties and static members too. Neither can store data or see private members."),
            new QuizQuestion(
                "When can a block leave out the receiver's name, as in extension(TimeSpan)?",
                null,
                ["When every member in it is static", "Always: the name is never needed", "When the type is a struct", "When the block has only one member"],
                0,
                "Static members have no receiver, so they don't need its name. A member that's used on a value does, and without a name you get CS9303."),
            new QuizQuestion(
                "Why can't an extension property be written { get; set; }?",
                null,
                ["A block has nowhere to store a value, so every property must work out its answer", "Extension properties can only be bool", "set is only allowed in records", "It can, but only for strings"],
                0,
                "{ get; set; } needs a backing field, and a block can't add fields to a type. An extension property works out its answer from the receiver each time it's read."),
            new QuizQuestion(
                "How is this static member used?",
                "static class CombatTime\n{\n    extension(TimeSpan)\n    {\n        public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);\n    }\n}",
                ["On the type: TimeSpan.FromRounds(3)", "On a value: fight.FromRounds(3)", "Through the class only: CombatTime.FromRounds(3)", "It can't be used until it's given a receiver name"],
                0,
                "A static extension member joins the type's own static members, so it's used on the type, the same way as TimeSpan.FromMinutes."),
            new QuizQuestion(
                "In answer.IsBlank, what is the receiver?",
                null,
                ["answer", "IsBlank", "string", "The static class that holds the block"],
                0,
                "The receiver is the value the member is used on: the one before the dot. Inside the block, it has the name given in extension(string text)."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.2.c1", "What is an extension block?", "An extension(...) block in a static class that adds methods, properties and static members to a type, as in extension(string text) { ... }."),
            new RecapCard("2.16.2.c2", "What is the receiver?", "The value an extension member is used on, such as answer in answer.IsBlank. extension(string text) names it text."),
            new RecapCard("2.16.2.c3", "How do you add a static member, such as TimeSpan.FromRounds?", "Put a static member in a block that names only the type: extension(TimeSpan) { public static ... }."),
            new RecapCard("2.16.2.c4", "Can an extension property store a value?", "No. A block has no fields, so an extension property works out its answer from the receiver every time it's read."),
        ],
    };

    private static LessonContent PartialClasses() => new()
    {
        LessonId = "2.16.3",
        Concept = """
            So far every class has been written in one piece, between one pair of braces. A **partial class** is a class written in several parts, often in different files, that C# joins into one. Each part starts with `partial class` and the class's name.

            **Why you'd want it.** There are two reasons, and the second is the big one.

            - A class with several jobs can keep each job in its own file. Emberfall's Hero will grow stats, gear, quests and display code: hundreds of lines. Hero.Stats.cs and Hero.Display.cs are each easy to find and read.
            - Some code isn't typed by people at all. A tool can read the game's table of items, or the layout of a screen, and write C# for it. That's **generated code**. If the tool writes one part of a class and you write the other, the tool can write its part again whenever the table changes, without wiping out a line of yours.

            Think of a board game whose rules come in two booklets: the basic rules and an expansion. They're separate to read, but on the table there's only one game, and the expansion can use anything in the basic rules.

            **A class in two parts:**

            ```
            var ayla = new Hero { Name = "Ayla", Health = 120 };
            ayla.Describe();

            partial class Hero
            {
                public string Name { get; set; } = "";
                public int Health { get; set; }
            }

            partial class Hero
            {
                public void Describe() => Console.WriteLine($"{Name} has {Health} health.");
            }
            ```

            ```text
            Ayla has 120 health.
            ```

            **Piece by piece:**

            - `partial class Hero` appears twice: two parts of one class. partial goes just before class, in every part.
            - The first part holds the data: two properties. The second holds the behaviour: Describe.
            - Describe uses Name and Health from the other part. Every part can use every member of the class, private ones included, because they're all members of one class.
            - The code at the top neither knows nor cares. It makes a Hero with an object initializer (lesson 2.4.5) and uses it like any other.

            **In files.** In a project of several files, which Sharpen's projects can have, each part usually gets a file of its own, with names like Hero.Stats.cs and Hero.Display.cs. In these lessons the parts sit one after another in a single file, and C# joins them in exactly the same way.

            **Not just classes.** Structs, records and interfaces can be partial too: `partial struct`, `partial record`, `partial interface`. A positional record's bracketed list of properties goes on one part only.

            **The rules:**

            1. Write partial before class in every part, with the same name.
            2. All the parts must be in the same project. C# joins them while it compiles that project.
            3. Each member is declared once, in one part. Every part can use all of them.
            4. The parts must agree: all of them classes, not a class and a struct, and if more than one names a base class, the same one. Interfaces can be listed on any part, and the class implements them all.
            5. A partial class is still one class: one type, one set of fields, one object for each new.

            **When to use it.** Mostly for generated code, and to split a type whose size really can't be helped. If a class feels too big for one file, first ask whether it's really two classes; unit 2.19 is about exactly that.

            **Common mistakes:**

            - One part without partial: **CS0260**, Missing partial modifier on declaration of type 'Hero'; another partial declaration of this type exists.
            - No part with partial: **CS0101**, The namespace '<global namespace>' already contains a definition for 'Hero'. Without partial, they're two classes with one name.
            - The same member in two parts: **CS0102**, The type 'Hero' already contains a definition for 'Name'.
            - Parts naming different base classes: **CS0263**, which says the partial declarations must not specify different base classes.
            """,
        UnderTheHood = """
            **Joined before anything else.** The compiler gathers every part with the same name and from then on works with one class. The compiled program has no idea there were parts: at run time there's one Hero type, exactly as if you'd written it in one piece. That's also why every part must be in the same project: they're joined while that project is compiled, and a finished project can't be opened up again by another.

            **Generated files in real projects.** Tools usually name their files ending in .g.cs or .Designer.cs, and start them with a comment saying not to edit them, because the tool will write over any changes. You keep your part in a file of your own, next to it.

            **Sharpen is built this way.** Sharpen's screens are Razor components: files of layout with a little code. A tool turns each one into C#, written as a partial class, so more code for the same screen can go in another part. Sharpen's own tests use partial classes too, for text patterns whose code .NET writes while the project compiles.
            """,
        Words =
        [
            new GlossaryWord("generated code", "Code written by a tool rather than by hand, usually kept in its own part of a partial class."),
        ],
        Examples =
        [
            new WorkedExample(
                "One class, two parts",
                """
                var ayla = new Hero { Name = "Ayla", Health = 120 };
                ayla.Describe();
                ayla.Health -= 30;
                ayla.Describe();

                partial class Hero
                {
                    public string Name { get; set; } = "";
                    public int Health { get; set; }
                }

                partial class Hero
                {
                    public void Describe() => Console.WriteLine($"{Name} has {Health} health.");
                }
                """,
                """
                This prints `Ayla has 120 health.` and then `Ayla has 90 health.`

                The compiler joins the two parts first, so by the time it reads the statements at the top, Hero is one class with two properties and a method. `ayla.Health -= 30` changes a property from the first part, and Describe, from the second, reads the new value.

                **Try this:** delete partial from the second part and run it. The error is CS0260: the first part says there are more, and the second doesn't agree.
                """),
            new WorkedExample(
                "A part written by a tool",
                """
                var draught = new Item { Name = "Healing draught", Price = 12, Weight = 1 };
                Console.WriteLine(draught.Label);
                Console.WriteLine($"Ten of them weigh {draught.WeightOf(10)}.");

                // Item.g.cs: written by a tool from the items table. Don't edit by hand.
                partial class Item
                {
                    public string Name { get; set; } = "";
                    public int Price { get; set; }
                    public int Weight { get; set; }
                }

                // Item.cs: written by you.
                partial class Item
                {
                    public string Label => $"{Name}, {Price} gold";

                    public int WeightOf(int count) => Weight * count;
                }
                """,
                """
                This prints `Healing draught, 12 gold` and then `Ten of them weigh 10.`

                Picture the first part coming from a tool that reads Emberfall's items table: a row for every item, with a column for each property. When a designer adds a Rarity column, the tool writes the first part again, with a new property. The second part, yours, is never touched, and its Label and WeightOf keep working.

                The comments stand in for the file names each part would have in a real project.

                **Try this:** add a property `public int Rarity { get; set; }` to the tool's part, as if the table had grown, and print it from your part's Label.
                """),
            new WorkedExample(
                "Interfaces from different parts",
                """
                var chest = new Chest();
                IOpenable lid = chest;
                ILootable loot = chest;

                Console.WriteLine(loot.Loot());
                lid.Open();
                Console.WriteLine(loot.Loot());

                interface IOpenable
                {
                    void Open();
                }

                interface ILootable
                {
                    string Loot();
                }

                partial class Chest : IOpenable
                {
                    private bool _open;

                    public void Open()
                    {
                        _open = true;
                        Console.WriteLine("The lid creaks open.");
                    }
                }

                partial class Chest : ILootable
                {
                    public string Loot() => _open ? "You find 40 gold." : "It's still shut.";
                }
                """,
                """
                This prints:

                ```text
                It's still shut.
                The lid creaks open.
                You find 40 gold.
                ```

                Each part lists one interface, and the joined Chest implements both, which is why a Chest can go in an IOpenable variable and an ILootable one (unit 2.10).

                The second part reads `_open`, a private field from the first. Private means "only this class", and both parts are this class.

                **Try this:** move `: ILootable` from the second part to the first, as `partial class Chest : IOpenable, ILootable`. Nothing changes: it doesn't matter which part lists an interface.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wren = new Companion { Name = "Wren" };
                wren.Greet();

                partial class Companion
                {
                    public string Name { get; set; } = "";
                }

                partial class Companion
                {
                    public void Greet() => Console.WriteLine($"{Name} nods to you.");
                }
                """,
                "What does this print?",
                ["Wren nods to you.", " nods to you.", "Error CS0101: Companion is declared twice", "Error: Greet can't see Name"],
                0,
                "The two parts are joined into one Companion class, so Greet can use Name, and the object initializer set Name to Wren."),
            new PredictQuestion(
                """
                var wolf = new Beast { Name = "Grey wolf" };
                Console.WriteLine(wolf.Name);

                partial class Beast
                {
                    public string Name { get; set; } = "";
                }

                class Beast
                {
                    public int Health { get; set; }
                }
                """,
                "What happens when you run this?",
                ["Error CS0260: the second part is missing partial", "It prints Grey wolf", "It prints an empty line", "Error CS0102: Beast already has a Name"],
                0,
                "Every part of a partial class must say partial. The second declaration doesn't, so the compiler can't tell whether it's meant to be a part or a second class."),
            new PredictQuestion(
                """
                var cole = new Mage();
                Console.WriteLine(cole.Mana);

                partial class Mage
                {
                    public int Mana { get; set; } = 80;
                }

                partial class Mage
                {
                    public int Mana { get; set; } = 100;
                }
                """,
                "What happens when you run this?",
                ["Error CS0102: Mage already contains a definition for Mana", "It prints 80", "It prints 100", "It prints 180"],
                0,
                "The parts make one class, and one class can't declare two members called Mana. Each member is declared once, in one part."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A companion in two parts",
                Prompt = """
                    Write a partial class `Companion` in two parts. The first part has two string properties, `Name` and `Role`. The second has a method `Join()` that prints the name, the role and a message. Make Wren the healer and have her join:

                    ```text
                    Wren the healer joins your party.
                    ```
                    """,
                ExpectedOutput = "Wren the healer joins your party.",
                MustContain = ["partial class Companion", ".Join()"],
                MustNotContain = ["Wren the healer"],
                Hint = "Copy the shape of the Hero example: two partial class Companion declarations, the properties in one and Join in the other.",
                Solution = """
                    var wren = new Companion { Name = "Wren", Role = "healer" };
                    wren.Join();

                    partial class Companion
                    {
                        public string Name { get; set; } = "";
                        public string Role { get; set; } = "";
                    }

                    partial class Companion
                    {
                        public void Join() => Console.WriteLine($"{Name} the {Role} joins your party.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Rooms and meals",
                Prompt = """
                    Split Inn into two parts: one for rooms, holding GoldPerNight and RoomCost, and one for meals, holding GoldPerMeal and MealCost. The output stays the same:

                    ```text
                    Two nights: 2 gold
                    Three meals: 6 gold
                    ```
                    """,
                StarterCode = """
                    var inn = new Inn();
                    Console.WriteLine($"Two nights: {inn.RoomCost(2)} gold");
                    Console.WriteLine($"Three meals: {inn.MealCost(3)} gold");

                    class Inn
                    {
                        private const int GoldPerNight = 1;
                        private const int GoldPerMeal = 2;

                        public int RoomCost(int nights) => nights * GoldPerNight;

                        public int MealCost(int meals) => meals * GoldPerMeal;
                    }
                    """,
                ExpectedOutput = "Two nights: 2 gold\nThree meals: 6 gold",
                MustContain = ["partial class Inn"],
                Hint = "Write partial class Inn twice, and move the meal constant and MealCost into the second part.",
                Solution = """
                    var inn = new Inn();
                    Console.WriteLine($"Two nights: {inn.RoomCost(2)} gold");
                    Console.WriteLine($"Three meals: {inn.MealCost(3)} gold");

                    partial class Inn
                    {
                        private const int GoldPerNight = 1;

                        public int RoomCost(int nights) => nights * GoldPerNight;
                    }

                    partial class Inn
                    {
                        private const int GoldPerMeal = 2;

                        public int MealCost(int meals) => meals * GoldPerMeal;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The missing word",
                Prompt = """
                    This program won't run. Sharpen reports **CS0260**: Missing partial modifier on declaration of type 'Beast'; another partial declaration of this type exists. Fix it so it prints:

                    ```text
                    Grey wolf (45 health)
                    ```
                    """,
                StarterCode = """
                    var wolf = new Beast { Name = "Grey wolf", Health = 45 };
                    Console.WriteLine(wolf.Describe());

                    partial class Beast
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }

                    class Beast
                    {
                        public string Describe() => $"{Name} ({Health} health)";
                    }
                    """,
                ExpectedOutput = "Grey wolf (45 health)",
                Hint = "Every part needs the same keyword in front of class. Which part is missing it?",
                Solution = """
                    var wolf = new Beast { Name = "Grey wolf", Health = 45 };
                    Console.WriteLine(wolf.Describe());

                    partial class Beast
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }

                    partial class Beast
                    {
                        public string Describe() => $"{Name} ({Health} health)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A partial record",
                Prompt = """
                    Write a positional record `Potion(string Name, int Heal)` as the first part of a partial record. In a second part, add a method `Describe()` that hands back the name and how much it heals. Put two potions in an array and print each with a foreach:

                    ```text
                    Healing draught heals 30.
                    Ember tonic heals 55.
                    ```
                    """,
                ExpectedOutput = "Healing draught heals 30.\nEmber tonic heals 55.",
                MustContain = ["partial record Potion(string Name, int Heal);", ".Describe()"],
                MustNotContain = ["heals 30", "heals 55"],
                Hint = "The first part is one line: partial record Potion(string Name, int Heal);. The second part has no brackets after the name: partial record Potion { ... }.",
                Solution = """
                    Potion[] shelf = [new Potion("Healing draught", 30), new Potion("Ember tonic", 55)];

                    foreach (Potion potion in shelf)
                    {
                        Console.WriteLine(potion.Describe());
                    }

                    partial record Potion(string Name, int Heal);

                    partial record Potion
                    {
                        public string Describe() => $"{Name} heals {Heal}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shop",
                Prompt = """
                    Without looking back, write a partial class `Shop` in two parts:

                    - The first part has `PriceOf(string item)`: 3 gold for a rope, 1 for a torch, 12 for a lantern, and 0 for anything else.
                    - The second has `Sell(string item, int gold)`, which prints what happened and hands back the gold left. If the price is more than the gold, it prints that you can't afford it and hands the gold back unchanged.

                    Start with 10 gold, buy a rope, then try to buy a lantern:

                    ```text
                    You buy a rope for 3 gold. 7 gold left.
                    You can't afford a lantern.
                    ```
                    """,
                ExpectedOutput = "You buy a rope for 3 gold. 7 gold left.\nYou can't afford a lantern.",
                MustContain = ["partial class Shop", "PriceOf("],
                MustNotContain = ["7 gold left"],
                Hint = "PriceOf is a switch expression on item. Sell calls PriceOf from the other part, checks the price against the gold, and returns gold - price after a purchase.",
                Solution = """
                    var shop = new Shop();
                    int gold = 10;
                    gold = shop.Sell("rope", gold);
                    gold = shop.Sell("lantern", gold);

                    partial class Shop
                    {
                        public int PriceOf(string item) => item switch
                        {
                            "rope" => 3,
                            "torch" => 1,
                            "lantern" => 12,
                            _ => 0,
                        };
                    }

                    partial class Shop
                    {
                        public int Sell(string item, int gold)
                        {
                            int price = PriceOf(item);
                            if (price > gold)
                            {
                                Console.WriteLine($"You can't afford a {item}.");
                                return gold;
                            }

                            Console.WriteLine($"You buy a {item} for {price} gold. {gold - price} gold left.");
                            return gold - price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The bestiary's generated part",
                Prompt = """
                    Write a partial class `Beast` as if a tool had written its first part from the bestiary table. Start that part with the comment `// Beast.g.cs: written by a tool from the bestiary table.`, and give it a string `Name` and an int `Level`.

                    In your own part, add a computed property `Threat`: "low" up to level 3, "medium" up to level 7, and "high" above that. Then override ToString (lesson 2.8.9) to give the line below. Print three beasts with a foreach:

                    ```text
                    Grey wolf, level 2: low threat
                    Tusked boar, level 5: medium threat
                    Cave bear, level 9: high threat
                    ```
                    """,
                ExpectedOutput = "Grey wolf, level 2: low threat\nTusked boar, level 5: medium threat\nCave bear, level 9: high threat",
                MustContain = ["// Beast.g.cs: written by a tool from the bestiary table.", "partial class Beast", "override string ToString"],
                MustNotContain = ["low threat", "medium threat", "high threat"],
                Hint = "Threat can be a switch expression with patterns from lesson 1.12.3: <= 3 => \"low\", <= 7 => \"medium\", _ => \"high\".",
                Solution = """
                    Beast[] bestiary =
                    [
                        new Beast { Name = "Grey wolf", Level = 2 },
                        new Beast { Name = "Tusked boar", Level = 5 },
                        new Beast { Name = "Cave bear", Level = 9 },
                    ];

                    foreach (Beast beast in bestiary)
                    {
                        Console.WriteLine(beast);
                    }

                    // Beast.g.cs: written by a tool from the bestiary table.
                    partial class Beast
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }

                    // Beast.cs: written by you.
                    partial class Beast
                    {
                        public string Threat => Level switch
                        {
                            <= 3 => "low",
                            <= 7 => "medium",
                            _ => "high",
                        };

                        public override string ToString() => $"{Name}, level {Level}: {Threat} threat";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A second interface",
                Prompt = """
                    This program won't run: the compiler can't turn a Lantern into an IDescribable, because Lantern doesn't say it implements one. Its Describe method is already in the second part. List the interface on that second part, so the program prints:

                    ```text
                    The lantern flares.
                    A brass lantern with 2 hours of oil.
                    ```
                    """,
                StarterCode = """
                    var lantern = new Lantern();
                    IUsable usable = lantern;
                    IDescribable described = lantern;
                    usable.Use();
                    Console.WriteLine(described.Describe());

                    interface IUsable
                    {
                        void Use();
                    }

                    interface IDescribable
                    {
                        string Describe();
                    }

                    partial class Lantern : IUsable
                    {
                        public int Oil { get; private set; } = 3;

                        public void Use()
                        {
                            Oil--;
                            Console.WriteLine("The lantern flares.");
                        }
                    }

                    partial class Lantern
                    {
                        public string Describe() => $"A brass lantern with {Oil} hours of oil.";
                    }
                    """,
                ExpectedOutput = "The lantern flares.\nA brass lantern with 2 hours of oil.",
                MustContain = ["partial class Lantern : IDescribable"],
                Hint = "Interfaces can be listed on any part. Add : IDescribable after the second part's name.",
                Solution = """
                    var lantern = new Lantern();
                    IUsable usable = lantern;
                    IDescribable described = lantern;
                    usable.Use();
                    Console.WriteLine(described.Describe());

                    interface IUsable
                    {
                        void Use();
                    }

                    interface IDescribable
                    {
                        string Describe();
                    }

                    partial class Lantern : IUsable
                    {
                        public int Oil { get; private set; } = 3;

                        public void Use()
                        {
                            Oil--;
                            Console.WriteLine("The lantern flares.");
                        }
                    }

                    partial class Lantern : IDescribable
                    {
                        public string Describe() => $"A brass lantern with {Oil} hours of oil.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero in three files",
                Prompt = """
                    Write a partial class `Hero` in three parts, each starting with a comment naming the file it would live in:

                    - `// Hero.Stats.cs`: string properties `Name` and `Class`, and int properties `Level` and `Vigour`.
                    - `// Hero.Health.cs`: a private constant `BaseHealth` of 30, and a computed property `MaxHealth`, using Emberfall's formula: base + level × 14 + Vigour × 10.
                    - `// Hero.Display.cs`: a method `Summary()` giving the line below.

                    Print a summary for Ayla, a level 5 ranger with 6 Vigour, and Bram, a level 3 guardian with 9 Vigour:

                    ```text
                    Ayla, level 5 ranger: 160 health
                    Bram, level 3 guardian: 162 health
                    ```
                    """,
                ExpectedOutput = "Ayla, level 5 ranger: 160 health\nBram, level 3 guardian: 162 health",
                MustContain = ["// Hero.Stats.cs", "// Hero.Health.cs", "// Hero.Display.cs", "partial class Hero"],
                MustNotContain = ["160", "162"],
                Hint = "Ayla's health is 30 + 5 × 14 + 6 × 10 = 160. MaxHealth in the second part uses Level and Vigour from the first, and Summary in the third uses all of them.",
                Solution = """
                    Hero[] party =
                    [
                        new Hero { Name = "Ayla", Class = "ranger", Level = 5, Vigour = 6 },
                        new Hero { Name = "Bram", Class = "guardian", Level = 3, Vigour = 9 },
                    ];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine(hero.Summary());
                    }

                    // Hero.Stats.cs
                    partial class Hero
                    {
                        public string Name { get; set; } = "";
                        public string Class { get; set; } = "";
                        public int Level { get; set; } = 1;
                        public int Vigour { get; set; }
                    }

                    // Hero.Health.cs
                    partial class Hero
                    {
                        private const int BaseHealth = 30;

                        public int MaxHealth => BaseHealth + Level * 14 + Vigour * 10;
                    }

                    // Hero.Display.cs
                    partial class Hero
                    {
                        public string Summary() => $"{Name}, level {Level} {Class}: {MaxHealth} health";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.16.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0102**: The type 'Mage' already contains a definition for 'Name'. Fix it so it prints:

                    ```text
                    Cole has 80 mana.
                    ```
                    """,
                BrokenCode = """
                    var cole = new Mage { Name = "Cole", Mana = 80 };
                    Console.WriteLine(cole.Describe());

                    partial class Mage
                    {
                        public string Name { get; set; } = "";
                        public int Mana { get; set; }
                    }

                    partial class Mage
                    {
                        public string Name { get; set; } = "";

                        public string Describe() => $"{Name} has {Mana} mana.";
                    }
                    """,
                ExpectedOutput = "Cole has 80 mana.",
                Hint = "Two parts, one class. How many times may one class declare Name?",
                Solution = """
                    var cole = new Mage { Name = "Cole", Mana = 80 };
                    Console.WriteLine(cole.Describe());

                    partial class Mage
                    {
                        public string Name { get; set; } = "";
                        public int Mana { get; set; }
                    }

                    partial class Mage
                    {
                        public string Describe() => $"{Name} has {Mana} mana.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does C# do with the parts of a partial class?",
                null,
                ["Joins them into one class when it compiles", "Makes one object from each part", "Runs the parts one after another", "Picks the last part and ignores the rest"],
                0,
                "The compiler gathers every part with the same name and treats them as one class. At run time there's just one type."),
            new QuizQuestion(
                "Can a method in one part use a private field declared in another part?",
                null,
                ["Yes: the parts are one class", "No: private means only that part", "Only if the field is static", "Only if both parts are in one file"],
                0,
                "private means only code inside the class, and every part is inside the same class."),
            new QuizQuestion(
                "Why are partial classes so useful for generated code?",
                null,
                ["A tool can write its part again without wiping out the part you wrote", "Generated code runs faster in a partial class", "Tools can only write partial classes", "It stops anyone from reading the generated code"],
                0,
                "The tool owns one part and you own another. When the tool writes its part again, your part is untouched, and the two are still joined into one class."),
            new QuizQuestion(
                "What's wrong here?",
                "partial class Hero { public int Level { get; set; } }\nclass Hero { public string Name { get; set; } = \"\"; }",
                ["The second part is missing partial, so it's error CS0260", "Nothing: one partial is enough", "Two parts can't both have properties", "Partial classes must be static"],
                0,
                "Every part must say partial. Without it on the second, the compiler sees a partial class and a separate class with the same name."),
            new QuizQuestion(
                "Your class is getting long. What should you ask before splitting it into partial parts?",
                null,
                ["Whether it's really two classes doing two jobs", "Whether it has more than ten properties", "Whether it's a record", "Nothing: always split long classes"],
                0,
                "Partial classes are mainly for generated code. A class that's long because it does two jobs is better as two classes."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.3.c1", "What is a partial class?", "A class written in several parts, each starting partial class and the same name, which C# joins into one class when it compiles."),
            new RecapCard("2.16.3.c2", "Can each part use the other parts' members?", "Yes, private ones too. The parts are all one class."),
            new RecapCard("2.16.3.c3", "What's the main reason partial classes exist?", "Generated code: a tool writes one part, you write another, and the tool can write its part again without touching yours."),
            new RecapCard("2.16.3.c4", "What does error CS0260 mean?", "One declaration of a type is missing partial, while another declaration of the same type has it."),
        ],
    };

    private static LessonContent PartialMethods() => new()
    {
        LessonId = "2.16.4",
        Concept = """
            In lesson 2.16.3, a tool wrote one part of a class and you wrote the other. Often the tool's part wants to give you a say in what happens: "when the hero levels up, run whatever you'd like to happen then". The tool can't write that code, because it's yours. A **partial method** is a method declared in one part of a partial class and written in another. One part says the method exists; another part gives it a body.

            **Why you'd want it.** A generated Hero knows when she levels up, but only your game knows what should happen then: a fanfare in the log, a new talent, a letter at the inn. The generated part calls a partial method at that moment, and your part fills it in. A method a class calls at a set moment, so other code can add what should happen then, is called a **hook**. Hooks are usually named On and what just happened: OnLevelUp, OnOpened, OnDamaged.

            Think of the running order for a wedding, with a line that says "The best man may say a few words here." The day works with or without it. If he's written a speech, it's given at exactly that point; if he hasn't, the line is skipped and nobody waits.

            **A hook:**

            ```
            var ayla = new Hero { Name = "Ayla" };
            ayla.LevelUp();
            ayla.LevelUp();

            partial class Hero
            {
                public string Name { get; set; } = "";
                public int Level { get; private set; } = 1;

                public void LevelUp()
                {
                    Level++;
                    OnLevelUp();
                }

                partial void OnLevelUp();
            }

            partial class Hero
            {
                partial void OnLevelUp() => Console.WriteLine($"{Name} reaches level {Level}!");
            }
            ```

            ```text
            Ayla reaches level 2!
            Ayla reaches level 3!
            ```

            **Piece by piece:**

            - `partial void OnLevelUp();` is the declaration: partial, the return type, the name and the parameters, then a semicolon where the body would go. It says "this method exists, and its body may be written in another part".
            - LevelUp calls OnLevelUp like any other method, at the moment that matters: just after the level goes up.
            - The second part has `partial void OnLevelUp() => ...`: the same signature, with partial in front, and this time a body. That's the method's implementation.

            **The optional kind.** Delete the second part and run the program again. There's no error, and no output. A partial method with no access modifier, a void return type and no out parameters doesn't need a body. If no part writes one, the compiler removes the method and every call to it. Even the arguments in those calls are never worked out.

            **The required kind.** Give a partial method an access modifier, such as public or private, and it can hand back a value or have out parameters like any method. But then some part must write its body. This suits the opposite job: you declare what a method looks like, and a tool writes its body.

            ```
            partial class Shop
            {
                public partial int PriceOf(string item);
            }

            partial class Shop
            {
                public partial int PriceOf(string item) => item == "rope" ? 3 : 1;
            }
            ```

            **The rules:**

            1. A partial method belongs to a partial class (or partial struct or record).
            2. Declare it once: partial, the signature and a semicolon. Write it once: partial, the same signature, and a body.
            3. With no access modifier, it must return void and have no out parameters. Its body is optional, and if there isn't one, every call to it disappears.
            4. With an access modifier, it can return a value or have out parameters, and its body is required.
            5. The two must match: the same return type and parameter types, and both static or neither.

            **Common mistakes:**

            - A body with no declaration: **CS0759**, No defining declaration found for implementing declaration of partial method 'Hero.OnLevelUp()'.
            - A return value with no access modifier: **CS8796**, which says the partial method must have accessibility modifiers because it has a non-void return type.
            - An access modifier, but no part writes the body: **CS8795**, which says it must have an implementation part because it has accessibility modifiers.
            - A partial method in a class that isn't partial: **CS0751**, which says a partial member must be declared in a partial class or partial struct.
            """,
        UnderTheHood = """
            **Removed, arguments and all.** When a partial method without an access modifier has no body, the compiler deletes it, and every call to it, before it makes the program. The arguments go with the call: in `OnRested(Report())`, Report is never called. So a hook nobody fills in costs nothing at all when the program runs.

            **Why there are two kinds.** The optional kind came in C# 3, made for tools that wrote code from designers, such as database tools: their generated code was full of hooks, and you filled in the few you needed. The required kind came in C# 9, for source generators: tools that run while the project compiles and write code for it. You declare a method, often with an attribute (lesson 1.16.4) saying what you want, and the generator writes the body. Sharpen's own tests do exactly that for their text patterns.

            **More partial members.** Since C# 13, properties can be partial too, and since C# 14, constructors and events (unit 3.7). They follow the required kind's rule: one part declares, and another must write the body.
            """,
        Words =
        [
            new GlossaryWord("hook", "A method a class calls at a set moment, such as OnLevelUp, so that other code can add what should happen then."),
        ],
        Examples =
        [
            new WorkedExample(
                "A hook, filled in",
                """
                var ayla = new Hero { Name = "Ayla" };
                ayla.LevelUp();
                ayla.LevelUp();
                Console.WriteLine($"{ayla.Name} is level {ayla.Level}.");

                partial class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; private set; } = 1;

                    public void LevelUp()
                    {
                        Level++;
                        OnLevelUp();
                    }

                    partial void OnLevelUp();
                }

                partial class Hero
                {
                    partial void OnLevelUp() => Console.WriteLine($"{Name} reaches level {Level}!");
                }
                """,
                """
                This prints:

                ```text
                Ayla reaches level 2!
                Ayla reaches level 3!
                Ayla is level 3.
                ```

                Each LevelUp adds 1 to Level, then calls the hook. The first part only declares OnLevelUp; the second part's body is what runs, and it sees the new Level.

                **Try this:** delete the whole second part. The program still runs, and only prints `Ayla is level 3.`: with no body, the calls to OnLevelUp were removed.
                """),
            new WorkedExample(
                "A hook nobody filled in",
                """
                var chest = new Chest();
                chest.Open();
                Console.WriteLine($"Open: {chest.IsOpen}");

                partial class Chest
                {
                    public bool IsOpen { get; private set; }

                    public void Open()
                    {
                        IsOpen = true;
                        OnOpened();
                    }

                    partial void OnOpened();
                }
                """,
                """
                This prints `Open: True`, and nothing else.

                Chest has one part, which is allowed: partial means "there may be other parts", not "there must be". OnOpened is declared and called, but never written, so the compiler removed the call. Open still does its own job, setting IsOpen.

                That's how hooks work in generated code: the tool adds them at every moment you might care about, and you write the few you need.

                **Try this:** add a second part, `partial class Chest { partial void OnOpened() => Console.WriteLine("The lid creaks open."); }`, and run it again.
                """),
            new WorkedExample(
                "The required kind: a declaration and your body",
                """
                var shop = new Shop();
                string[] wanted = ["rope", "torch", "lantern"];

                foreach (string item in wanted)
                {
                    Console.WriteLine($"{item}: {shop.PriceOf(item)} gold");
                }

                // Shop.g.cs: written by a tool. It promises PriceOf, and you write it.
                partial class Shop
                {
                    public partial int PriceOf(string item);
                }

                // Shop.cs: written by you.
                partial class Shop
                {
                    public partial int PriceOf(string item) => item switch
                    {
                        "rope" => 3,
                        "lantern" => 12,
                        _ => 1,
                    };
                }
                """,
                """
                This prints:

                ```text
                rope: 3 gold
                torch: 1 gold
                lantern: 12 gold
                ```

                PriceOf is public and hands back an int, so it's the required kind: some part must write its body, and yours does. The code at the top calls it like any public method, because once the parts are joined, that's all it is.

                **Try this:** delete your part. Now the program won't compile: CS8795, because a partial method with an access modifier must have a body somewhere.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var dummy = new Dummy();
                dummy.Hit(12);
                dummy.Hit(9);

                partial class Dummy
                {
                    public int Health { get; private set; } = 50;

                    public void Hit(int damage)
                    {
                        Health -= damage;
                        OnHit(damage);
                    }

                    partial void OnHit(int damage);
                }

                partial class Dummy
                {
                    partial void OnHit(int damage) => Console.WriteLine($"Thud: {damage}, {Health} left");
                }
                """,
                "What does this print?",
                ["Thud: 12, 38 left, then Thud: 9, 29 left", "Nothing: a partial method never runs", "Thud: 12, 50 left, then Thud: 9, 50 left", "Error CS0759: OnHit has no declaration"],
                0,
                "Hit takes the damage off first, then calls the hook, so the hook sees the new health: 50 - 12 is 38, and 38 - 9 is 29."),
            new PredictQuestion(
                """
                var door = new Door();
                door.Unlock();
                Console.WriteLine("You step through.");

                partial class Door
                {
                    public void Unlock()
                    {
                        OnUnlocked();
                    }

                    partial void OnUnlocked();
                }
                """,
                "What does this print?",
                ["You step through.", "Nothing: the program doesn't compile", "Error CS8795: OnUnlocked has no body", "OnUnlocked, then You step through."],
                0,
                "OnUnlocked has no access modifier and returns void, so its body is optional. Nobody wrote it, so the call is removed, and Unlock does nothing at all."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Rest();

                partial class Hero
                {
                    public void Rest()
                    {
                        OnRested(Report());
                        Console.WriteLine("You wake refreshed.");
                    }

                    private string Report()
                    {
                        Console.WriteLine("Counting the hours...");
                        return "8 hours";
                    }

                    partial void OnRested(string report);
                }
                """,
                "What does this print?",
                ["Only You wake refreshed.", "Counting the hours..., then You wake refreshed.", "Error CS8795: OnRested has no body", "Counting the hours..., then 8 hours, then You wake refreshed."],
                0,
                "OnRested has no body, so the compiler removes the whole call, argument included. Report is never called, so its line is never printed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The lid creaks",
                Prompt = """
                    Write a partial class `Chest` in two parts. The first has a bool property `IsOpen` with a private set, a method `Open()` that sets it to true and then calls a hook, and the declaration `partial void OnOpened();`. The second part writes OnOpened's body. Open the chest and print:

                    ```text
                    The lid creaks open.
                    Open: True
                    ```
                    """,
                ExpectedOutput = "The lid creaks open.\nOpen: True",
                MustContain = ["partial void OnOpened();", "partial class Chest"],
                MustNotContain = ["Open: True"],
                Hint = "Copy the shape of the Hero example. The second part needs partial void OnOpened() with a body that prints the first line.",
                Solution = """
                    var chest = new Chest();
                    chest.Open();
                    Console.WriteLine($"Open: {chest.IsOpen}");

                    partial class Chest
                    {
                        public bool IsOpen { get; private set; }

                        public void Open()
                        {
                            IsOpen = true;
                            OnOpened();
                        }

                        partial void OnOpened();
                    }

                    partial class Chest
                    {
                        partial void OnOpened() => Console.WriteLine("The lid creaks open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill in the hook",
                Prompt = """
                    A tool wrote the first part of Hero, with a hook called after every hit. Write the hook's body in your part, so the program prints:

                    ```text
                    Ayla takes 12 damage. 78 health left.
                    Ayla takes 30 damage. 48 health left.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero { Name = "Ayla", Health = 90 };
                    ayla.TakeDamage(12);
                    ayla.TakeDamage(30);

                    // Hero.g.cs: written by a tool. Don't edit by hand.
                    partial class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                            OnDamaged(amount);
                        }

                        partial void OnDamaged(int amount);
                    }

                    // Hero.cs: written by you.
                    partial class Hero
                    {
                    }
                    """,
                ExpectedOutput = "Ayla takes 12 damage. 78 health left.\nAyla takes 30 damage. 48 health left.",
                MustContain = ["partial void OnDamaged(int amount)"],
                MustNotContain = ["78", "48"],
                Hint = "In your part, write partial void OnDamaged(int amount) with a body. It can use Name and Health from the tool's part.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Health = 90 };
                    ayla.TakeDamage(12);
                    ayla.TakeDamage(30);

                    // Hero.g.cs: written by a tool. Don't edit by hand.
                    partial class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                            OnDamaged(amount);
                        }

                        partial void OnDamaged(int amount);
                    }

                    // Hero.cs: written by you.
                    partial class Hero
                    {
                        partial void OnDamaged(int amount) => Console.WriteLine($"{Name} takes {amount} damage. {Health} health left.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The missing declaration",
                Prompt = """
                    This program won't run. Sharpen reports **CS0759**: No defining declaration found for implementing declaration of partial method 'Camp.OnRest()'. The body is written, but the first part never declares the method. Add the declaration so it prints:

                    ```text
                    You sleep by the fire.
                    Health: 100
                    ```
                    """,
                StarterCode = """
                    var camp = new Camp();
                    camp.Rest();

                    partial class Camp
                    {
                        public int Health { get; private set; } = 40;

                        public void Rest()
                        {
                            Health = 100;
                            OnRest();
                            Console.WriteLine($"Health: {Health}");
                        }
                    }

                    partial class Camp
                    {
                        partial void OnRest() => Console.WriteLine("You sleep by the fire.");
                    }
                    """,
                ExpectedOutput = "You sleep by the fire.\nHealth: 100",
                MustContain = ["partial void OnRest();"],
                Hint = "A declaration is the signature with a semicolon where the body would be. It goes in the first part.",
                Solution = """
                    var camp = new Camp();
                    camp.Rest();

                    partial class Camp
                    {
                        public int Health { get; private set; } = 40;

                        public void Rest()
                        {
                            Health = 100;
                            OnRest();
                            Console.WriteLine($"Health: {Health}");
                        }

                        partial void OnRest();
                    }

                    partial class Camp
                    {
                        partial void OnRest() => Console.WriteLine("You sleep by the fire.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The inn's bill",
                Prompt = """
                    Write a partial class `Inn` whose first part declares `public partial int Bill(int nights, int meals);`, and whose second part writes it: 1 gold a night and 2 gold a meal. Print the bill for 2 nights and 3 meals:

                    ```text
                    2 nights, 3 meals: 8 gold
                    ```
                    """,
                ExpectedOutput = "2 nights, 3 meals: 8 gold",
                MustContain = ["public partial int Bill(int nights, int meals);"],
                MustNotContain = [": 8"],
                Hint = "Bill is public and returns an int, so it's the required kind: the second part must write public partial int Bill(int nights, int meals) with a body.",
                Solution = """
                    var inn = new Inn();
                    Console.WriteLine($"2 nights, 3 meals: {inn.Bill(2, 3)} gold");

                    partial class Inn
                    {
                        public partial int Bill(int nights, int meals);
                    }

                    partial class Inn
                    {
                        public partial int Bill(int nights, int meals) => nights + meals * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the door",
                Prompt = """
                    Without looking back, write a partial class `Door` with:

                    - a bool property `IsLocked`, true to start with, that only Door can set;
                    - a method `Unlock(string key)` that unlocks it and then calls a hook, `OnUnlocked(string key)`;
                    - a second part that writes the hook, printing which key turned.

                    Unlock it with the iron key, and print:

                    ```text
                    The iron key turns. The door swings open.
                    Locked: False
                    ```
                    """,
                ExpectedOutput = "The iron key turns. The door swings open.\nLocked: False",
                MustContain = ["partial void OnUnlocked(string key);", "partial class Door"],
                MustNotContain = ["The iron key turns"],
                Hint = "{ get; private set; } = true makes IsLocked. The hook's body can print $\"The {key} turns. The door swings open.\".",
                Solution = """
                    var door = new Door();
                    door.Unlock("iron key");
                    Console.WriteLine($"Locked: {door.IsLocked}");

                    partial class Door
                    {
                        public bool IsLocked { get; private set; } = true;

                        public void Unlock(string key)
                        {
                            IsLocked = false;
                            OnUnlocked(key);
                        }

                        partial void OnUnlocked(string key);
                    }

                    partial class Door
                    {
                        partial void OnUnlocked(string key) => Console.WriteLine($"The {key} turns. The door swings open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Counting hits",
                Prompt = """
                    A tool wrote the training dummy's first part. In your part, keep a count of hits in a private int field, `_hits`, and write the hook so each hit adds 1 to the count and prints a line:

                    ```text
                    Hit 1: 12 damage, 88 left
                    Hit 2: 9 damage, 79 left
                    Hit 3: 15 damage, 64 left
                    ```
                    """,
                StarterCode = """
                    var dummy = new TrainingDummy();
                    dummy.Strike(12);
                    dummy.Strike(9);
                    dummy.Strike(15);

                    // TrainingDummy.g.cs: written by a tool. Don't edit by hand.
                    partial class TrainingDummy
                    {
                        public int Health { get; private set; } = 100;

                        public void Strike(int damage)
                        {
                            Health -= damage;
                            OnStruck(damage, Health);
                        }

                        partial void OnStruck(int damage, int healthLeft);
                    }

                    // TrainingDummy.cs: written by you.
                    partial class TrainingDummy
                    {
                    }
                    """,
                ExpectedOutput = "Hit 1: 12 damage, 88 left\nHit 2: 9 damage, 79 left\nHit 3: 15 damage, 64 left",
                MustContain = ["private int _hits;", "partial void OnStruck(int damage, int healthLeft)"],
                MustNotContain = ["Hit 1", "88"],
                Hint = "Your part can have fields of its own: private int _hits;. The hook's body adds 1 to it and prints $\"Hit {_hits}: {damage} damage, {healthLeft} left\".",
                Solution = """
                    var dummy = new TrainingDummy();
                    dummy.Strike(12);
                    dummy.Strike(9);
                    dummy.Strike(15);

                    // TrainingDummy.g.cs: written by a tool. Don't edit by hand.
                    partial class TrainingDummy
                    {
                        public int Health { get; private set; } = 100;

                        public void Strike(int damage)
                        {
                            Health -= damage;
                            OnStruck(damage, Health);
                        }

                        partial void OnStruck(int damage, int healthLeft);
                    }

                    // TrainingDummy.cs: written by you.
                    partial class TrainingDummy
                    {
                        private int _hits;

                        partial void OnStruck(int damage, int healthLeft)
                        {
                            _hits++;
                            Console.WriteLine($"Hit {_hits}: {damage} damage, {healthLeft} left");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prices from a tool",
                Prompt = """
                    Write a partial class `Shop`. Its first part, as if a tool wrote it, declares `private partial int BasePrice(string item);` and has a public method `PriceFor(string item, int count)` that hands back the base price times the count. Your part writes BasePrice: 3 gold for a rope, 12 for a lantern, and 1 for anything else. Print:

                    ```text
                    3 x rope: 9 gold
                    2 x lantern: 24 gold
                    ```
                    """,
                ExpectedOutput = "3 x rope: 9 gold\n2 x lantern: 24 gold",
                MustContain = ["private partial int BasePrice(string item);", "PriceFor("],
                MustNotContain = [": 9", ": 24"],
                Hint = "BasePrice has an access modifier and returns an int, so your part must write private partial int BasePrice(string item) with a body. PriceFor can be BasePrice(item) * count.",
                Solution = """
                    var shop = new Shop();
                    Console.WriteLine($"3 x rope: {shop.PriceFor("rope", 3)} gold");
                    Console.WriteLine($"2 x lantern: {shop.PriceFor("lantern", 2)} gold");

                    partial class Shop
                    {
                        public int PriceFor(string item, int count) => BasePrice(item) * count;

                        private partial int BasePrice(string item);
                    }

                    partial class Shop
                    {
                        private partial int BasePrice(string item) => item switch
                        {
                            "rope" => 3,
                            "lantern" => 12,
                            _ => 1,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest journal",
                Prompt = """
                    Write a partial class `Quest` in two parts. The first, as if a tool wrote it from the quest table, has:

                    - an int property `Stage`, starting at 0, that only Quest can set;
                    - a method `Advance()` that adds 1 to Stage and calls a hook, `OnStageChanged(int stage)`;
                    - the hook's declaration, and the declaration `public partial string StageText(int stage);`.

                    Your part writes both. StageText gives "Speak to the miller." for stage 1, "Clear the wolves from the mill." for stage 2, "Return to the miller for your reward." for stage 3, and "Quest complete." for anything else. The hook prints the stage's text as a journal line. Advance the quest three times:

                    ```text
                    Journal: Speak to the miller.
                    Journal: Clear the wolves from the mill.
                    Journal: Return to the miller for your reward.
                    ```
                    """,
                ExpectedOutput = "Journal: Speak to the miller.\nJournal: Clear the wolves from the mill.\nJournal: Return to the miller for your reward.",
                MustContain = ["partial void OnStageChanged(int stage);", "public partial string StageText(int stage);"],
                MustNotContain = ["Journal: Speak"],
                Hint = "StageText is a switch expression on stage, like PriceOf. The hook's body can be Console.WriteLine($\"Journal: {StageText(stage)}\").",
                Solution = """
                    var quest = new Quest();
                    quest.Advance();
                    quest.Advance();
                    quest.Advance();

                    // Quest.g.cs: written by a tool from the quest table.
                    partial class Quest
                    {
                        public int Stage { get; private set; }

                        public void Advance()
                        {
                            Stage++;
                            OnStageChanged(Stage);
                        }

                        public partial string StageText(int stage);

                        partial void OnStageChanged(int stage);
                    }

                    // Quest.cs: written by you.
                    partial class Quest
                    {
                        public partial string StageText(int stage) => stage switch
                        {
                            1 => "Speak to the miller.",
                            2 => "Clear the wolves from the mill.",
                            3 => "Return to the miller for your reward.",
                            _ => "Quest complete.",
                        };

                        partial void OnStageChanged(int stage) => Console.WriteLine($"Journal: {StageText(stage)}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.16.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS8796**, which says PriceOf must have accessibility modifiers because it has a non-void return type. The code at the top needs to reach PriceOf, too. Fix both parts so it prints:

                    ```text
                    A torch costs 1 gold.
                    ```
                    """,
                BrokenCode = """
                    var shop = new Shop();
                    Console.WriteLine($"A torch costs {shop.PriceOf("torch")} gold.");

                    partial class Shop
                    {
                        partial int PriceOf(string item);
                    }

                    partial class Shop
                    {
                        partial int PriceOf(string item) => item == "torch" ? 1 : 5;
                    }
                    """,
                ExpectedOutput = "A torch costs 1 gold.",
                Hint = "A partial method that hands back a value needs an access modifier, and the code at the top is outside Shop. Which modifier goes in front of partial, in both parts?",
                Solution = """
                    var shop = new Shop();
                    Console.WriteLine($"A torch costs {shop.PriceOf("torch")} gold.");

                    partial class Shop
                    {
                        public partial int PriceOf(string item);
                    }

                    partial class Shop
                    {
                        public partial int PriceOf(string item) => item == "torch" ? 1 : 5;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.16.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS8795**: RepairCost has an access modifier, so it must have an implementation part. Add a second part of Smith that writes it. A repair costs 1 gold for every 10 points of damage, so it prints:

                    ```text
                    Repairs: 3 gold
                    ```
                    """,
                BrokenCode = """
                    var smith = new Smith();
                    Console.WriteLine($"Repairs: {smith.RepairCost(30)} gold");

                    partial class Smith
                    {
                        public partial int RepairCost(int damage);
                    }
                    """,
                ExpectedOutput = "Repairs: 3 gold",
                Hint = "The second part starts partial class Smith, and inside it, public partial int RepairCost(int damage) gets a body: damage / 10.",
                Solution = """
                    var smith = new Smith();
                    Console.WriteLine($"Repairs: {smith.RepairCost(30)} gold");

                    partial class Smith
                    {
                        public partial int RepairCost(int damage);
                    }

                    partial class Smith
                    {
                        public partial int RepairCost(int damage) => damage / 10;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a partial method?",
                null,
                ["A method declared in one part of a partial class and written in another", "A method that only runs part of the time", "A method with some of its parameters missing", "Any method in a partial class"],
                0,
                "One part declares the signature with a semicolon; another part writes the body. Ordinary methods in a partial class are just methods."),
            new QuizQuestion(
                "OnOpened is declared like this, and no part writes its body. What happens to the call OnOpened();?",
                "partial void OnOpened();",
                ["The compiler removes it, so nothing happens", "It fails with an exception when it runs", "The program doesn't compile", "It runs an empty method that C# writes for you"],
                0,
                "With no access modifier and a void return type, the body is optional. When there isn't one, the compiler removes the call completely."),
            new QuizQuestion(
                "Which of these partial methods must have a body somewhere?",
                null,
                ["public partial int Cost(int count);", "partial void OnOpened();", "partial void OnHit(int damage);", "partial void OnRest();"],
                0,
                "An access modifier makes a partial method the required kind, and only that kind can return a value. The other three are optional hooks."),
            new QuizQuestion(
                "What is a hook?",
                null,
                ["A method a class calls at a set moment, so other code can add what happens then", "A method that catches errors", "A field that holds another object", "A way to stop a loop early"],
                0,
                "A hook such as OnLevelUp is called at exactly the moment it names. In a partial class, it's often a partial method that you choose whether to fill in."),
            new QuizQuestion(
                "In OnDamaged(Describe()), OnDamaged is an optional partial method that nobody wrote. Does Describe run?",
                null,
                ["No: the whole call is removed, argument included", "Yes, but its answer is thrown away", "Yes, twice", "Only if Describe is public"],
                0,
                "When a partial method has no body, its calls are removed before the program is made, and their arguments go with them."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.4.c1", "What is a partial method?", "A method declared in one part of a partial class, with a semicolon for a body, and written with a body in another part."),
            new RecapCard("2.16.4.c2", "What happens to calls to an optional partial method with no body?", "The compiler removes them, arguments and all. Optional means no access modifier, a void return and no out parameters."),
            new RecapCard("2.16.4.c3", "When must a partial method have a body?", "When it has an access modifier such as public or private, which it needs if it returns a value or has out parameters."),
            new RecapCard("2.16.4.c4", "What is a hook?", "A method a class calls at a set moment, such as OnLevelUp, so other code can add what should happen then."),
        ],
    };

    private static LessonContent NestedTypes() => new()
    {
        LessonId = "2.16.5",
        Concept = """
            Every type you've written so far has stood on its own at the top level of the file. But a type can also go inside another type, among its members. A **nested type** is a type declared inside another type.

            **Why you'd want it.** Some types only make sense as part of another. A shop's offer, a dungeon's room, a quest's stage, a door's state: each belongs to one bigger type and is mostly used with it. Nesting says so in the code. Outside, the name `Shop.Offer` tells you exactly what it belongs to. And a nested type can be private, so it's a helper that nothing outside can see or come to depend on.

            Think of the pockets inside a rucksack. The map pocket is part of the rucksack, and it's where you'd look for the map. If you lend someone the map, you tell them "it's in the rucksack's map pocket", but you, wearing the rucksack, just say "the map pocket".

            **A nested type:**

            ```
            var offer = new Shop.Offer("Rope", 3);
            Console.WriteLine($"{offer.Item}: {offer.Price} gold");

            class Shop
            {
                public record Offer(string Item, int Price);
            }
            ```

            ```text
            Rope: 3 gold
            ```

            **Piece by piece:**

            - `public record Offer(...)` sits inside Shop's braces, where Shop's members go. That makes Offer a nested type, and Shop its outer type.
            - Outside Shop, its name is `Shop.Offer`: the outer type's name, a dot, and its own. It's the same idea as `Console.WriteLine`, the WriteLine that belongs to Console.
            - Inside Shop, its plain name, Offer, is enough.
            - public lets code outside Shop use it. Like any member, a nested type with no access modifier is private.

            **About names, not objects.** Nesting decides where a type's name lives and who may use it. It doesn't put one object inside another: making a Shop doesn't make an Offer. You still make each Offer with new, and if a Shop should hold some, it keeps them in a field, as in unit 2.7.

            **A private helper.** If only the outer type needs a type, nest it and leave it private:

            ```
            class Dungeon
            {
                private record Room(string Name, int Danger);

                private Room[] _rooms = [new Room("Gatehouse", 1), new Room("Crypt", 5)];
            }
            ```

            Code outside Dungeon can't name Room at all, so you can change Room however you like, and nothing else in the program can break.

            **Into the outer type.** A nested type can use its outer type's private members, because it's inside the type, like a method is. It reaches static ones by name, and instance ones through an object, as usual.

            **The rules:**

            1. Declare it inside the outer type's braces, like a member. Classes, records, structs, enums and interfaces can all be nested.
            2. Inside the outer type, use its plain name. Outside, write the outer name, a dot and its name.
            3. With no access modifier it's private, so only the outer type can use it. Add public to share it.
            4. It can use the outer type's private members.
            5. Extension methods and extension blocks can't go in a nested class: their static class must be at the top level.

            **When to nest.** Nest a type when it belongs to the outer type and is mostly used with it. If code all over the program uses it, it deserves to be a top-level type. .NET nests types the same way: `Environment.SpecialFolder` is an enum nested in the Environment class, listing folders such as MyDocuments.

            **Common mistakes:**

            - The plain name from outside: `new Offer("Rope", 3)` at the top of the file is **CS0246**, The type or namespace name 'Offer' could not be found (are you missing a using directive or an assembly reference?).
            - Using a private nested type from outside: **CS0122**, 'Shop.Offer' is inaccessible due to its protection level.
            - A public member whose type is a private nested type, such as a public property of type Offer when Offer is private: **CS0053**, Inconsistent accessibility. Outside code could see the property, but not its type.
            - An extension method in a nested static class: **CS1109**, which says extension methods must be defined in a top level static class.
            """,
        UnderTheHood = """
            **One type, a longer name.** A nested type is a type like any other: it's compiled the same way, and its objects live on the heap or the stack just as they would at the top level. Only its name and its access are different. In the compiled program, Shop.Offer's full name is written Shop+Offer, with a plus, which you'll see if you ever print a nested type's full name.

            **Through the type, never an object.** Like a static member, a nested type belongs to the outer type itself. You reach it as `Shop.Offer`; `shop.Offer`, through a Shop object, doesn't compile.

            **Why private nested types are popular.** A private nested type is the most hidden a type can be. Many .NET classes keep their helpers this way, which is why you never see them: they can be rewritten from one version of .NET to the next without breaking a line of your code.
            """,
        Examples =
        [
            new WorkedExample(
                "A shop's offers",
                """
                var bread = new Shop.Offer("Bread", 1);
                var rope = new Shop.Offer("Rope", 3);

                var shop = new Shop();
                shop.Show(bread);
                shop.Show(rope);

                class Shop
                {
                    public record Offer(string Item, int Price);

                    public void Show(Offer offer) => Console.WriteLine($"{offer.Item}: {offer.Price} gold");
                }
                """,
                """
                This prints `Bread: 1 gold` and then `Rope: 3 gold`.

                At the top, outside Shop, the record is `Shop.Offer`. Inside Shop, Show's parameter is just `Offer offer`, because Show is in the same type.

                Making the Shop didn't make any offers: each one is made with new, like any record.

                **Try this:** change the first line to `new Offer("Bread", 1)`, without Shop and a dot. It's CS0246: at the top level, there's no type called plain Offer.
                """),
            new WorkedExample(
                "A private helper",
                """
                var crypt = new Dungeon();
                crypt.Describe();

                class Dungeon
                {
                    private record Room(string Name, int Danger);

                    private readonly Room[] _rooms =
                    [
                        new Room("Gatehouse", 1),
                        new Room("Bone hall", 3),
                        new Room("Crypt", 5),
                    ];

                    public void Describe()
                    {
                        foreach (Room room in _rooms)
                        {
                            string warning = room.Danger >= 3 ? " (dangerous)" : "";
                            Console.WriteLine($"{room.Name}{warning}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Gatehouse
                Bone hall (dangerous)
                Crypt (dangerous)
                ```

                Room is private, so it's Dungeon's own business. The field and the loop inside Dungeon use it freely; the statements at the top only see Describe.

                Because nothing outside can name Room, you could add a property to it, rename its parts, or replace it with something else entirely, and only Dungeon would need to change.

                **Try this:** at the top, write `Dungeon.Room hall = new Dungeon.Room("Hall", 2);`. It's CS0122: the type exists, but it's private.
                """),
            new WorkedExample(
                "An enum inside a class",
                """
                var door = new Door();
                Console.WriteLine(door.Current);
                door.Unlock();
                door.Open();
                Console.WriteLine(door.Current);

                if (door.Current == Door.State.Open)
                {
                    Console.WriteLine("You step through.");
                }

                class Door
                {
                    public enum State { Locked, Closed, Open }

                    public State Current { get; private set; } = State.Locked;

                    public void Unlock()
                    {
                        if (Current == State.Locked)
                        {
                            Current = State.Closed;
                        }
                    }

                    public void Open()
                    {
                        if (Current == State.Closed)
                        {
                            Current = State.Open;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Locked
                Open
                You step through.
                ```

                The door's states only mean something for a door, so the enum lives inside Door. Inside, it's State; at the top, it's `Door.State`, and its values are `Door.State.Open` and so on.

                It's the same shape as .NET's own `Environment.SpecialFolder`: an enum nested in the class it belongs to.

                **Try this:** call Open before Unlock. The door stays Locked, because Open only works on a closed door.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quest = new Quest();
                var prize = new Quest.Reward(25, 120);
                Console.WriteLine($"{prize.Gold} gold and {prize.Xp} XP");

                class Quest
                {
                    public record Reward(int Gold, int Xp);
                }
                """,
                "What does this print?",
                ["25 gold and 120 XP", "Error CS0246: Reward could not be found", "Error: making a Quest makes a Reward", "0 gold and 0 XP"],
                0,
                "Quest.Reward is a public nested record, so code outside Quest can make one by its full name. The Quest object has nothing to do with it."),
            new PredictQuestion(
                """
                var offer = new Offer("Lantern", 12);
                Console.WriteLine(offer.Price);

                class Shop
                {
                    public record Offer(string Item, int Price);
                }
                """,
                "What happens when you run this?",
                ["Error CS0246: outside Shop, there's no type called plain Offer", "It prints 12", "Error CS0122: Offer is private", "It prints Lantern"],
                0,
                "Outside its outer type, a nested type is named with the outer type first: Shop.Offer. Offer on its own only works inside Shop."),
            new PredictQuestion(
                """
                var key = new Vault.Key("Iron");
                Console.WriteLine(key.Metal);

                class Vault
                {
                    record Key(string Metal);
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: Vault.Key is inaccessible", "It prints Iron", "Error CS0246: Key could not be found", "It prints Vault.Key"],
                0,
                "Key has no access modifier, so like any member it's private. Code outside Vault can't use it, even by its full name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A quest's reward",
                Prompt = """
                    Write a class `Quest` with a public nested record `Reward(int Gold, int Xp)`, a string property `Title`, and a Reward property `Prize` that starts as a reward of 0 gold and 0 XP. Make a quest with an object initializer, giving it a prize made with `new Quest.Reward(25, 120)`, and print:

                    ```text
                    Wolves at the mill: 25 gold, 120 XP
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill: 25 gold, 120 XP",
                MustContain = ["public record Reward(int Gold, int Xp);", "new Quest.Reward("],
                MustNotContain = ["25 gold"],
                Hint = "Inside Quest, the property can say just Reward: public Reward Prize { get; set; } = new Reward(0, 0);. Outside, it's Quest.Reward.",
                Solution = """
                    var quest = new Quest { Title = "Wolves at the mill", Prize = new Quest.Reward(25, 120) };
                    Console.WriteLine($"{quest.Title}: {quest.Prize.Gold} gold, {quest.Prize.Xp} XP");

                    class Quest
                    {
                        public record Reward(int Gold, int Xp);

                        public string Title { get; set; } = "";
                        public Reward Prize { get; set; } = new Reward(0, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Rooms belong to the inn",
                Prompt = """
                    Room is only ever used with Inn. Move the record inside Inn as a public nested type, and change the first line to make an `Inn.Room`. It should still print:

                    ```text
                    The Attic costs 1 gold a night.
                    ```
                    """,
                StarterCode = """
                    var room = new Room("Attic", 1);
                    var inn = new Inn();
                    Console.WriteLine(inn.Describe(room));

                    record Room(string Name, int GoldPerNight);

                    class Inn
                    {
                        public string Describe(Room room) => $"The {room.Name} costs {room.GoldPerNight} gold a night.";
                    }
                    """,
                ExpectedOutput = "The Attic costs 1 gold a night.",
                MustContain = ["new Inn.Room("],
                Hint = "Cut the record line, paste it inside Inn's braces with public in front, and write new Inn.Room(...) at the top. Describe's parameter can stay as Room.",
                Solution = """
                    var room = new Inn.Room("Attic", 1);
                    var inn = new Inn();
                    Console.WriteLine(inn.Describe(room));

                    class Inn
                    {
                        public record Room(string Name, int GoldPerNight);

                        public string Describe(Room room) => $"The {room.Name} costs {room.GoldPerNight} gold a night.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Share the enum",
                Prompt = """
                    This program won't run. Sharpen reports **CS0053**, Inconsistent accessibility: property type 'Torch.Flicker' is less accessible than property 'Torch.Flame', and **CS0122**, 'Torch.Flicker' is inaccessible due to its protection level. Both say the same thing: the enum is private. Fix it so it prints:

                    ```text
                    Flame: Bright
                    ```
                    """,
                StarterCode = """
                    var torch = new Torch();
                    torch.Flame = Torch.Flicker.Bright;
                    Console.WriteLine($"Flame: {torch.Flame}");

                    class Torch
                    {
                        enum Flicker { Dim, Steady, Bright }

                        public Flicker Flame { get; set; } = Flicker.Steady;
                    }
                    """,
                ExpectedOutput = "Flame: Bright",
                MustContain = ["public enum Flicker"],
                Hint = "A nested type with no access modifier is private. Which word lets code outside Torch use it?",
                Solution = """
                    var torch = new Torch();
                    torch.Flame = Torch.Flicker.Bright;
                    Console.WriteLine($"Flame: {torch.Flame}");

                    class Torch
                    {
                        public enum Flicker { Dim, Steady, Bright }

                        public Flicker Flame { get; set; } = Flicker.Steady;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Pockets",
                Prompt = """
                    Write a class `Bag` with a public nested enum `Pocket` holding Front, Side and Main, and a method `Stow(string item, Pocket pocket)` that prints where the item goes. Stow a rope in the side pocket and a map in the front one:

                    ```text
                    Rope goes in the Side pocket.
                    Map goes in the Front pocket.
                    ```
                    """,
                ExpectedOutput = "Rope goes in the Side pocket.\nMap goes in the Front pocket.",
                MustContain = ["public enum Pocket", "Bag.Pocket.Side", "Bag.Pocket.Front"],
                MustNotContain = ["Side pocket", "Front pocket"],
                Hint = "Inside Bag, Stow's parameter is just Pocket pocket. Outside, the values are Bag.Pocket.Side and Bag.Pocket.Front, and {pocket} prints the value's name.",
                Solution = """
                    var bag = new Bag();
                    bag.Stow("Rope", Bag.Pocket.Side);
                    bag.Stow("Map", Bag.Pocket.Front);

                    class Bag
                    {
                        public enum Pocket { Front, Side, Main }

                        public void Stow(string item, Pocket pocket) => Console.WriteLine($"{item} goes in the {pocket} pocket.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the deadliest room",
                Prompt = """
                    Without looking back, write a class `Dungeon` with a private nested record `Room(string Name, int Danger)`, a private array field of three rooms, and a public method `Describe()` that prints each room and then the most dangerous one:

                    ```text
                    Gatehouse: danger 1
                    Bone hall: danger 3
                    Crypt: danger 5
                    Deadliest: Crypt
                    ```
                    """,
                ExpectedOutput = "Gatehouse: danger 1\nBone hall: danger 3\nCrypt: danger 5\nDeadliest: Crypt",
                MustContain = ["private record Room(string Name, int Danger);", ".Describe()"],
                MustNotContain = ["Deadliest: Crypt", ": danger 1"],
                Hint = "Keep the best so far, as in lesson 1.5.5: start with the first room, and swap it for any room with more danger.",
                Solution = """
                    var dungeon = new Dungeon();
                    dungeon.Describe();

                    class Dungeon
                    {
                        private record Room(string Name, int Danger);

                        private readonly Room[] _rooms = [new Room("Gatehouse", 1), new Room("Bone hall", 3), new Room("Crypt", 5)];

                        public void Describe()
                        {
                            Room deadliest = _rooms[0];
                            foreach (Room room in _rooms)
                            {
                                Console.WriteLine($"{room.Name}: danger {room.Danger}");
                                if (room.Danger > deadliest.Danger)
                                {
                                    deadliest = room;
                                }
                            }

                            Console.WriteLine($"Deadliest: {deadliest.Name}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Guild cards",
                Prompt = """
                    Write a class `Guild` with a private static readonly array of rank names, Novice, Journeyman and Master, and a public nested class `Card` with a primary constructor taking a name and a rank number. Card's method `Describe()` uses Guild's private array to name the rank. From the top, make two cards and print:

                    ```text
                    Ayla, Journeyman of the guild
                    Bram, Novice of the guild
                    ```
                    """,
                ExpectedOutput = "Ayla, Journeyman of the guild\nBram, Novice of the guild",
                MustContain = ["private static readonly string[]", "public class Card", "new Guild.Card("],
                MustNotContain = ["Journeyman of", "Novice of"],
                Hint = "Card is inside Guild, so it can use Guild's private static array by its name, as RankNames[rank]. Ranks count from 0, so Journeyman is rank 1.",
                Solution = """
                    var ayla = new Guild.Card("Ayla", 1);
                    var bram = new Guild.Card("Bram", 0);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Guild
                    {
                        private static readonly string[] RankNames = ["Novice", "Journeyman", "Master"];

                        public class Card(string name, int rank)
                        {
                            public string Describe() => $"{name}, {RankNames[rank]} of the guild";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Out of the barracks",
                Prompt = """
                    This program won't run. Sharpen reports **CS1109**, which says extension methods must be defined in a top level static class, and TextExtensions is nested inside Barracks. Move it out to the top level, so the program prints:

                    ```text
                    TO ARMS!
                    ```
                    """,
                StarterCode = """
                    string cry = "to arms";
                    Console.WriteLine(cry.Shout());

                    class Barracks
                    {
                        public static class TextExtensions
                        {
                            public static string Shout(this string text) => text.ToUpper() + "!";
                        }
                    }
                    """,
                ExpectedOutput = "TO ARMS!",
                MustContain = ["static class TextExtensions"],
                MustNotContain = ["class Barracks"],
                Hint = "Barracks has nothing else in it, so the fix is to take TextExtensions out and delete the empty Barracks.",
                Solution = """
                    string cry = "to arms";
                    Console.WriteLine(cry.Shout());

                    static class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpper() + "!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A quest with stages",
                Prompt = """
                    Write a class `Quest` with two nested types:

                    - a public enum `Status` with NotStarted, InProgress and Complete;
                    - a private record `Stage(string Text, bool Done)`.

                    Quest's constructor takes a title and an array of step texts, and makes a Stage for each, not done. It has a `Status Progress` property that only Quest can set, starting at NotStarted. `Advance()` marks the next stage done, using `with` (lesson 2.12.3), and sets Progress to Complete after the last stage and InProgress before that. `Report()` prints the title, each stage with `[x]` or `[ ]`, and the progress.

                    Make the quest below, advance it once and report. Then advance it twice more, and if its Progress is `Quest.Status.Complete`, print `Reward claimed.`:

                    ```
                    var quest = new Quest("Wolves at the mill", ["Speak to the miller", "Clear the wolves", "Return for the reward"]);
                    ```

                    ```text
                    == Wolves at the mill ==
                    [x] Speak to the miller
                    [ ] Clear the wolves
                    [ ] Return for the reward
                    Progress: InProgress
                    Reward claimed.
                    ```
                    """,
                ExpectedOutput = "== Wolves at the mill ==\n[x] Speak to the miller\n[ ] Clear the wolves\n[ ] Return for the reward\nProgress: InProgress\nReward claimed.",
                MustContain = ["public enum Status", "private record Stage(string Text, bool Done);", "Quest.Status.Complete"],
                MustNotContain = ["[x] Speak", "Progress: InProgress"],
                Hint = "Keep a private int for the next stage to do. Advance replaces _stages[_next] with a copy that has Done = true, adds 1, and then sets Progress from whether _next has reached the end.",
                Solution = """
                    var quest = new Quest("Wolves at the mill", ["Speak to the miller", "Clear the wolves", "Return for the reward"]);
                    quest.Advance();
                    quest.Report();

                    quest.Advance();
                    quest.Advance();
                    if (quest.Progress == Quest.Status.Complete)
                    {
                        Console.WriteLine("Reward claimed.");
                    }

                    class Quest
                    {
                        public enum Status { NotStarted, InProgress, Complete }

                        private record Stage(string Text, bool Done);

                        private readonly string _title;
                        private readonly Stage[] _stages;
                        private int _next;

                        public Quest(string title, string[] steps)
                        {
                            _title = title;
                            _stages = new Stage[steps.Length];
                            for (int i = 0; i < steps.Length; i++)
                            {
                                _stages[i] = new Stage(steps[i], false);
                            }
                        }

                        public Status Progress { get; private set; } = Status.NotStarted;

                        public void Advance()
                        {
                            if (_next == _stages.Length)
                            {
                                return;
                            }

                            _stages[_next] = _stages[_next] with { Done = true };
                            _next++;
                            Progress = _next == _stages.Length ? Status.Complete : Status.InProgress;
                        }

                        public void Report()
                        {
                            Console.WriteLine($"== {_title} ==");
                            foreach (Stage stage in _stages)
                            {
                                string box = stage.Done ? "[x]" : "[ ]";
                                Console.WriteLine($"{box} {stage.Text}");
                            }

                            Console.WriteLine($"Progress: {Progress}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.16.5.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0246**: The type or namespace name 'Offer' could not be found (are you missing a using directive or an assembly reference?). Fix it so it prints:

                    ```text
                    Lantern for 12 gold
                    ```
                    """,
                BrokenCode = """
                    var offer = new Offer("Lantern", 12);
                    Console.WriteLine($"{offer.Item} for {offer.Price} gold");

                    class Shop
                    {
                        public record Offer(string Item, int Price);
                    }
                    """,
                ExpectedOutput = "Lantern for 12 gold",
                Hint = "Offer is nested inside Shop. Outside Shop, what's its full name?",
                Solution = """
                    var offer = new Shop.Offer("Lantern", 12);
                    Console.WriteLine($"{offer.Item} for {offer.Price} gold");

                    class Shop
                    {
                        public record Offer(string Item, int Price);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a nested type?",
                null,
                ["A type declared inside another type", "An object stored inside another object", "A class that inherits from another", "A type with a type parameter"],
                0,
                "Nesting is about where a type is declared: inside another type's braces. Objects inside objects are composition, from unit 2.7."),
            new QuizQuestion(
                "Offer is a public record nested in class Shop. How does code outside Shop name it?",
                null,
                ["Shop.Offer", "Offer", "shop.Offer, through a Shop object", "Offer.Shop"],
                0,
                "Outside, a nested type's name starts with its outer type's, as in Shop.Offer. Inside Shop, plain Offer is enough."),
            new QuizQuestion(
                "A nested type is written with no access modifier. Who can use it?",
                null,
                ["Only its outer type: it's private", "Any code in the program", "Only types that inherit from the outer type", "Nobody: it must have a modifier"],
                0,
                "A nested type is a member, and members are private unless they say otherwise."),
            new QuizQuestion(
                "Can a nested class use a private static field of its outer class?",
                null,
                ["Yes: it's inside the outer class, so private members are open to it", "No: private means only the outer class's own methods", "Only if the nested class is also private", "Only through an object of the outer class"],
                0,
                "Code inside a type can use its private members, and a nested type is inside. Static members are reached by name; instance ones still need an object."),
            new QuizQuestion(
                "When is nesting a type a good choice?",
                null,
                ["When it belongs to the outer type and is mostly used with it", "Whenever a class has more than one method", "When the type is used all over the program", "Always: it makes code faster"],
                0,
                "Nesting says \"this belongs to that\". A type used everywhere deserves to stand on its own at the top level."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.5.c1", "What is a nested type?", "A type declared inside another type, such as a record Offer inside class Shop."),
            new RecapCard("2.16.5.c2", "How do you name a nested type from outside?", "The outer name, a dot and its name: Shop.Offer. Inside Shop, Offer is enough."),
            new RecapCard("2.16.5.c3", "What access does a nested type have if you don't give one?", "Private, like any member: only the outer type can use it."),
            new RecapCard("2.16.5.c4", "Does making a Shop make a Shop.Offer?", "No. Nesting is about names and access, not objects. Each Offer is still made with new."),
        ],
    };

    private static LessonContent InternalAndFile() => new()
    {
        LessonId = "2.16.6",
        Concept = """
            Lesson 2.2.1 gave you public and private, and lesson 2.8.3 added protected. All three answer one question: which code outside a class may use its members? Once a program spreads over many files, and a game over several projects, two more questions come up. Which code in other projects may use this? And does any other file need it at all? **internal** is an access modifier: usable anywhere in the same project, but not from other projects. A **file-local type** is a type marked `file`, usable only inside the file it's declared in.

            **Projects.** A project is a set of code files built together into one program or library, such as a Sharpen project. A big game is usually several projects: the rules in one, the tests that check them in another, and the game itself in a third, with the game and the tests both using the rules.

            **Why you'd want it.** The rules project has types the other projects need, such as Hero, so those are public. It also has types that are its own business, such as a damage table the combat code uses inside: those are internal, so every file of the rules can use them, but the game and the tests can't come to depend on them. And a helper that one file needs, such as one that lays out the combat log's text, can be marked file, which keeps it out of every other file's way.

            Think of an inn. The common room is public: anyone can walk in. The kitchen is internal: everyone who works at the inn can go in, but guests can't. A note pinned up in the cellar is file-local: nobody outside the cellar will ever see it.

            **internal and file together:**

            ```
            Console.WriteLine(Combat.Damage(12, 4));
            Console.WriteLine(Combat.Damage(3, 9));

            internal static class Combat
            {
                public static int Damage(int attack, int armour) => Floor.AtLeastOne(attack - armour);
            }

            file static class Floor
            {
                public static int AtLeastOne(int value) => value < 1 ? 1 : value;
            }
            ```

            ```text
            8
            1
            ```

            **Piece by piece:**

            - `internal static class Combat`: internal goes where public would. Any file in this project can use Combat; other projects can't see it at all.
            - Damage is public, but a member is never more visible than its type. Code that can't see Combat can't reach Damage either.
            - `file static class Floor`: file goes in place of an access modifier. Only code in this file can use Floor. The statements at the top and Combat are in the same file, so they can.

            **You've written internal types all along.** A type with no access modifier, such as every `class Hero` you've written, is internal. A member with no access modifier is private. So `class Hero` and `internal class Hero` mean exactly the same, and writing internal out is a way of saying you chose it.

            **The whole family, from widest to narrowest:**

            - public: any code, in any project.
            - internal: any code in the same project.
            - protected: the type itself, and types derived from it.
            - private: the type's own code.
            - file, for types only: code in the same file.

            **Start small.** Widen access only when something really needs it: everything you make visible is something other code may come to rely on, and then it's hard to change.

            **The rules:**

            1. internal can go on types and on members, like public and private.
            2. A type with no access modifier is internal. A member with none is private.
            3. file goes only on a type at the top level of a file: never on a member or a nested type, and never with an access modifier.
            4. A file-local type can't appear in the signature of a type that isn't file-local: not as its base class, and not as a parameter, return or property type of its members. Other files couldn't know what it is. Inside method bodies, it can be used freely.
            5. Two files can each have a file-local type with the same name. They're different types.

            **In Sharpen's lessons.** Each program is one file in one project, so internal works just like leaving the modifier out, and every file-local type is in the only file there is. The compiler still checks the rules, as if there were more files.

            **Common mistakes:**

            - An access modifier with file, as in `public file class Floor`: **CS9052**, File-local type 'Floor' cannot use accessibility modifiers.
            - file on a nested type: **CS9054**, which says a file-local type must be defined in a top level type.
            - A file-local type in the signature of a type that isn't: **CS9051**, File-local type 'Hit' cannot be used in a member signature in non-file-local type 'Combat'.
            - A public member of a public type that uses an internal type: **CS0050** for a return type, **CS0051** for a parameter and **CS0053** for a property, all starting Inconsistent accessibility. Other projects could see the member, but not the type it uses.
            """,
        UnderTheHood = """
            **A project becomes an assembly.** When a project is built, the compiler makes one assembly (lesson 1.18.1): a .dll or .exe file holding its IL. So internal really means "the same assembly". A project can name another assembly that may see its internal types too, with an attribute called InternalsVisibleTo. That's usually its test project, so the tests can check the inside of a library without the library making everything public.

            **Two combinations.** C# also has protected internal, which means the family or the same project, and private protected, which means the family, but only inside the same project. You'll rarely need either.

            **What file does to names.** In the compiled program, a file-local type gets a longer, hidden name made from the file it's in, so two files' Floor types never clash. The feature arrived in C# 11, made mostly for tools that write code: a tool's file-local helpers can't clash with your types, whatever you name them.
            """,
        Examples =
        [
            new WorkedExample(
                "A rule and a one-file helper",
                """
                Console.WriteLine(Combat.Damage(12, 4));
                Console.WriteLine(Combat.Damage(3, 9));

                internal static class Combat
                {
                    public static int Damage(int attack, int armour) => Floor.AtLeastOne(attack - armour);
                }

                file static class Floor
                {
                    public static int AtLeastOne(int value) => value < 1 ? 1 : value;
                }
                """,
                """
                This prints `8` and then `1`.

                12 attack against 4 armour is 8 damage. 3 against 9 would be -6, but Floor makes every hit do at least 1, so even a weak blow counts.

                Combat is internal: picture it in the rules project, usable by every file there. Floor is file-local: only this file needs it, so no other file even knows it exists.

                **Try this:** write `public file static class Floor`. It's CS9052: file already says who can use the type, so it can't have an access modifier as well.
                """),
            new WorkedExample(
                "The access you get without asking",
                """
                var ayla = new Hero("Ayla");
                var bram = new Companion("Bram");
                Console.WriteLine(ayla.Greet());
                Console.WriteLine(bram.Greet());

                class Hero(string name)
                {
                    string Title() => "the ranger";

                    public string Greet() => $"{name} {Title()} salutes you.";
                }

                internal class Companion(string name)
                {
                    private string Title() => "the guardian";

                    public string Greet() => $"{name} {Title()} salutes you.";
                }
                """,
                """
                This prints `Ayla the ranger salutes you.` and then `Bram the guardian salutes you.`

                Hero and Companion are written two ways, but their access is identical. Hero has no access modifier, so it's internal, and its Title has none, so it's private. Companion just says both out loud.

                Most C# code leaves internal off types, and many teams write private on members anyway, so nobody has to remember the rule.

                **Try this:** at the top, call `ayla.Title()`. It's CS0122 for Hero's Title, exactly as it would be for Companion's: both are private.
                """),
            new WorkedExample(
                "A file-local type inside a method",
                """
                Console.WriteLine(Combat.Report("Ayla", 12, 4));
                Console.WriteLine(Combat.Report("The wolf", 5, 9));

                internal static class Combat
                {
                    public static string Report(string attacker, int attack, int armour)
                    {
                        var hit = new Hit(attacker, Floor.AtLeastOne(attack - armour));
                        return hit.Describe();
                    }
                }

                file record Hit(string Attacker, int Damage)
                {
                    public string Describe() => $"{Attacker} hits for {Damage}.";
                }

                file static class Floor
                {
                    public static int AtLeastOne(int value) => value < 1 ? 1 : value;
                }
                """,
                """
                This prints `Ayla hits for 8.` and then `The wolf hits for 1.`

                Combat isn't file-local, but it uses the file-local Hit inside Report's body, and that's fine. Report's signature, its parameters and its return type, only uses string and int, which every file knows.

                **Try this:** change Report to return the Hit itself: `public static Hit Report(...)`, returning hit, and print `.Describe()` at the top. It's CS9051: another file could call Report and get back a type it has never heard of.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Rules.MaxLevel);

                internal static class Rules
                {
                    public const int MaxLevel = 60;
                }
                """,
                "What happens when you run this?",
                ["It prints 60", "Error CS0122: Rules is internal", "Error: a const can't be public", "Nothing is printed"],
                0,
                "internal means any code in the same project, and the statements at the top are in the same project, in fact the same file."),
            new PredictQuestion(
                """
                Console.WriteLine(Dice.Average(6));

                public file static class Dice
                {
                    public static double Average(int sides) => (sides + 1) / 2.0;
                }
                """,
                "What happens when you run this?",
                ["Error CS9052: a file-local type can't have an access modifier", "It prints 3.5", "It prints 3", "Error CS0122: Dice is private"],
                0,
                "file already says who may use the type, so public, internal or private can't be added to it."),
            new PredictQuestion(
                """
                Console.WriteLine(Combat.Roll().Damage);

                internal static class Combat
                {
                    public static Hit Roll() => new Hit(7);
                }

                file record Hit(int Damage);
                """,
                "What happens when you run this?",
                ["Error CS9051: Hit can't be in the signature of Combat, which isn't file-local", "It prints 7", "It prints Hit { Damage = 7 }", "Error CS0122: Hit is private"],
                0,
                "Roll's return type is Hit, but Combat can be used from other files, which can't see Hit. A file-local type can only be in the signatures of other file-local types."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.6.e1",
                Tier = ExerciseTier.Core,
                Title = "The inn's rules",
                Prompt = """
                    Write an internal static class `Inn` with a private constant `GoldPerNight` of 1, and a public static method `Bill(int nights)`. Use it to print:

                    ```text
                    Three nights at the inn: 3 gold
                    A week at the inn: 7 gold
                    ```
                    """,
                ExpectedOutput = "Three nights at the inn: 3 gold\nA week at the inn: 7 gold",
                MustContain = ["internal static class Inn", "private const int GoldPerNight"],
                MustNotContain = [": 3 gold", ": 7 gold"],
                Hint = "internal goes in front of static class, where public would go. Bill can be nights * GoldPerNight.",
                Solution = """
                    Console.WriteLine($"Three nights at the inn: {Inn.Bill(3)} gold");
                    Console.WriteLine($"A week at the inn: {Inn.Bill(7)} gold");

                    internal static class Inn
                    {
                        private const int GoldPerNight = 1;

                        public static int Bill(int nights) => nights * GoldPerNight;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A bar for this file",
                Prompt = """
                    Write a file-local static class `Bar` with a method `Draw(int filled, int width)` that gives the bar in square brackets: filled # signs, then dashes up to the width. Use it from the top to print:

                    ```text
                    Health [#######---]
                    Mana   [####------]
                    ```
                    """,
                ExpectedOutput = "Health [#######---]\nMana   [####------]",
                MustContain = ["file static class Bar", "Bar.Draw("],
                MustNotContain = ["###"],
                Hint = "file goes where an access modifier would. \"\".PadRight(filled, '#') makes the # signs, and \"\".PadRight(width - filled, '-') the dashes.",
                Solution = """
                    Console.WriteLine($"Health {Bar.Draw(7, 10)}");
                    Console.WriteLine($"Mana   {Bar.Draw(4, 10)}");

                    file static class Bar
                    {
                        public static string Draw(int filled, int width) => "[" + "".PadRight(filled, '#') + "".PadRight(width - filled, '-') + "]";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e3",
                Tier = ExerciseTier.Core,
                Title = "One word too many",
                Prompt = """
                    This program won't run. Sharpen reports **CS9052**: File-local type 'Dice' cannot use accessibility modifiers. Fix it so it prints:

                    ```text
                    3.5
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Dice.Average(6));

                    public file static class Dice
                    {
                        public static double Average(int sides) => (sides + 1) / 2.0;
                    }
                    """,
                ExpectedOutput = "3.5",
                MustContain = ["file static class Dice"],
                MustNotContain = ["public file", "internal file"],
                Hint = "file already says who can use the type. Which word in front of it has to go?",
                Solution = """
                    Console.WriteLine(Dice.Average(6));

                    file static class Dice
                    {
                        public static double Average(int sides) => (sides + 1) / 2.0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep it in the file",
                Prompt = """
                    This program won't run. Sharpen reports **CS9051**: File-local type 'Hit' cannot be used in a member signature in non-file-local type 'Combat'. Nothing outside this file needs Combat, so make Combat file-local too. Then it prints:

                    ```text
                    9 damage
                    ```
                    """,
                StarterCode = """
                    var hit = Combat.Strike(14, 5);
                    Console.WriteLine($"{hit.Damage} damage");

                    internal static class Combat
                    {
                        public static Hit Strike(int attack, int armour) => new Hit(attack - armour);
                    }

                    file record Hit(int Damage);
                    """,
                ExpectedOutput = "9 damage",
                MustContain = ["file static class Combat", "file record Hit"],
                Hint = "A file-local type may use another file-local type in its signatures. Replace internal with file.",
                Solution = """
                    var hit = Combat.Strike(14, 5);
                    Console.WriteLine($"{hit.Damage} damage");

                    file static class Combat
                    {
                        public static Hit Strike(int attack, int armour) => new Hit(attack - armour);
                    }

                    file record Hit(int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest board",
                Prompt = """
                    Without looking back, write:

                    - an internal positional record `Quest(string Title, int Gold)`;
                    - a file-local static class `Board` with a method `Line(Quest quest)` that gives the title and a space, padded with dots to 30 characters, then a space and the reward.

                    Print two quests:

                    ```text
                    Wolves at the mill ........... 25 gold
                    The drowned bell ............. 40 gold
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill ........... 25 gold\nThe drowned bell ............. 40 gold",
                MustContain = ["internal record Quest(string Title, int Gold);", "file static class Board"],
                MustNotContain = ["....", "25 gold", "40 gold"],
                Hint = "$\"{quest.Title} \".PadRight(30, '.') makes the dotted part (lesson 1.9.11). Board can use Quest in its signature: a file-local type may use types that every file can see.",
                Solution = """
                    Console.WriteLine(Board.Line(new Quest("Wolves at the mill", 25)));
                    Console.WriteLine(Board.Line(new Quest("The drowned bell", 40)));

                    internal record Quest(string Title, int Gold);

                    file static class Board
                    {
                        public static string Line(Quest quest) => $"{quest.Title} ".PadRight(30, '.') + $" {quest.Gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tighten the purse",
                Prompt = """
                    Everything in this program is as open as it can be, and nothing needs to be. Make the class internal and its field private, so only Purse can touch its gold. Leave Gold, Add and Spend public: they're how other code uses a purse. It still prints:

                    ```text
                    Gold: 15
                    ```
                    """,
                StarterCode = """
                    var purse = new Purse();
                    purse.Add(25);
                    purse.Spend(10);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    public class Purse
                    {
                        public int _gold;

                        public int Gold => _gold;

                        public void Add(int amount) => _gold += amount;

                        public void Spend(int amount) => _gold -= amount;
                    }
                    """,
                ExpectedOutput = "Gold: 15",
                MustContain = ["internal class Purse", "private int _gold;"],
                MustNotContain = ["public class Purse", "public int _gold"],
                Hint = "Two words change: public becomes internal on the class, and public becomes private on the field.",
                Solution = """
                    var purse = new Purse();
                    purse.Add(25);
                    purse.Spend(10);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    internal class Purse
                    {
                        private int _gold;

                        public int Gold => _gold;

                        public void Add(int amount) => _gold += amount;

                        public void Spend(int amount) => _gold -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The rules and the log",
                Prompt = """
                    Write an internal static class `Combat` with a method `Damage(int attack, int armour)` that gives attack minus armour, but never less than 1. Then write a file-local static class `Log` with a method `Hit(string attacker, string target, int damage)` that prints a line of the combat log. Use them to print:

                    ```text
                    Ayla hits the wolf for 8.
                    The wolf hits Ayla for 1.
                    ```

                    Ayla attacks with 12 against the wolf's 4 armour; the wolf attacks with 5 against Ayla's 9.
                    """,
                ExpectedOutput = "Ayla hits the wolf for 8.\nThe wolf hits Ayla for 1.",
                MustContain = ["internal static class Combat", "file static class Log"],
                MustNotContain = ["for 8", "for 1."],
                Hint = "Damage can work out attack - armour into a variable and use ?: to make anything below 1 into 1. Log.Hit prints $\"{attacker} hits {target} for {damage}.\".",
                Solution = """
                    Log.Hit("Ayla", "the wolf", Combat.Damage(12, 4));
                    Log.Hit("The wolf", "Ayla", Combat.Damage(5, 9));

                    internal static class Combat
                    {
                        public static int Damage(int attack, int armour)
                        {
                            int damage = attack - armour;
                            return damage < 1 ? 1 : damage;
                        }
                    }

                    file static class Log
                    {
                        public static void Hit(string attacker, string target, int damage) =>
                            Console.WriteLine($"{attacker} hits {target} for {damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A page of the rules",
                Prompt = """
                    Write a small piece of Emberfall's rules project, choosing each access level on purpose:

                    - an internal record `Hero(string Name, int Level, int Vigour)`;
                    - an internal static class `Rules` with a private constant `BaseHealth` of 30, and a public method `MaxHealth(Hero hero)`: base + level × 14 + Vigour × 10;
                    - a file-local static class `Sheet` with a method `Print(Hero[] party)` that prints a table, using alignment (lesson 1.9.11): the name left-aligned in 8 characters, the level right-aligned in 6, and the health right-aligned in 8.

                    Print the sheet for Ayla (level 5, Vigour 6), Bram (level 3, Vigour 9) and Wren (level 7, Vigour 5):

                    ```text
                    Name     Level  Health
                    Ayla         5     160
                    Bram         3     162
                    Wren         7     178
                    ```
                    """,
                ExpectedOutput = "Name     Level  Health\nAyla         5     160\nBram         3     162\nWren         7     178",
                MustContain = ["internal record Hero(string Name, int Level, int Vigour);", "internal static class Rules", "private const int BaseHealth", "file static class Sheet"],
                MustNotContain = ["160", "162", "178"],
                Hint = "$\"{hero.Name,-8}{hero.Level,6}{Rules.MaxHealth(hero),8}\" lines up one row. The heading works the same way with strings: {\"Name\",-8} and so on.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 5, 6), new Hero("Bram", 3, 9), new Hero("Wren", 7, 5)];
                    Sheet.Print(party);

                    internal record Hero(string Name, int Level, int Vigour);

                    internal static class Rules
                    {
                        private const int BaseHealth = 30;

                        public static int MaxHealth(Hero hero) => BaseHealth + hero.Level * 14 + hero.Vigour * 10;
                    }

                    file static class Sheet
                    {
                        public static void Print(Hero[] party)
                        {
                            Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}");
                            foreach (Hero hero in party)
                            {
                                Console.WriteLine($"{hero.Name,-8}{hero.Level,6}{Rules.MaxHealth(hero),8}");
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
                Id = "2.16.6.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0050**: Inconsistent accessibility: return type 'Blade' is less accessible than method 'Armoury.Forge()'. Blade is internal, and nothing outside this project needs Armoury either. Fix it so it prints:

                    ```text
                    Ember blade
                    ```
                    """,
                BrokenCode = """
                    var armoury = new Armoury();
                    Console.WriteLine(armoury.Forge().Name);

                    public class Armoury
                    {
                        public Blade Forge() => new Blade("Ember blade");
                    }

                    internal record Blade(string Name);
                    """,
                ExpectedOutput = "Ember blade",
                Hint = "A public class's public method can be called from other projects, which can't see Blade. Make Armoury no more visible than Blade.",
                Solution = """
                    var armoury = new Armoury();
                    Console.WriteLine(armoury.Forge().Name);

                    internal class Armoury
                    {
                        public Blade Forge() => new Blade("Ember blade");
                    }

                    internal record Blade(string Name);
                    """,
            },
            new DebugDrill
            {
                Id = "2.16.6.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS9054**, which says the file-local type Prices must be defined in a top level type. Prices only matters to Tavern, so keep it nested, but hide it the way nested types are hidden. Then it prints:

                    ```text
                    2 gold for stew
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Tavern.Menu());

                    static class Tavern
                    {
                        public static string Menu() => Prices.Stew + " gold for stew";

                        file static class Prices
                        {
                            public const int Stew = 2;
                        }
                    }
                    """,
                ExpectedOutput = "2 gold for stew",
                Hint = "file only works on top-level types. For a nested type, the access modifier that means only its outer type can use it is the one from lesson 2.16.5.",
                Solution = """
                    Console.WriteLine(Tavern.Menu());

                    static class Tavern
                    {
                        public static string Menu() => Prices.Stew + " gold for stew";

                        private static class Prices
                        {
                            public const int Stew = 2;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Who can use an internal class?",
                null,
                ["Any code in the same project", "Only code in the same file", "Only the class's own code", "Any code in any project"],
                0,
                "internal is wider than private and narrower than public: the whole project can use it, and other projects can't."),
            new QuizQuestion(
                "What access do these get?",
                "class Hero\n{\n    int _gold;\n}",
                ["Hero is internal and _gold is private", "Both are public", "Both are private", "Hero is public and _gold is internal"],
                0,
                "With no access modifier, a type is internal and a member is private: the smallest sensible choice for each."),
            new QuizQuestion(
                "Where can a file-local type be used?",
                null,
                ["Only inside the file it's declared in", "Anywhere in the project", "Only inside methods of the same class", "Only in files with the same name"],
                0,
                "file limits a type to its own file. Other files can't see it, and can even declare their own type with the same name."),
            new QuizQuestion(
                "Why can't a public method of an ordinary class return a file-local type?",
                null,
                ["Code in other files could call it and get back a type they can't see", "File-local types can't be returned from anything", "Methods can only return public types", "It can, as long as the method is static"],
                0,
                "That's CS9051. A file-local type can appear in the signatures of other file-local types, and in method bodies, but not where other files could meet it."),
            new QuizQuestion(
                "A helper class is used by one file only. Which is the best choice for it?",
                null,
                ["file", "public", "internal", "protected"],
                0,
                "Start as narrow as possible. file keeps the helper out of every other file's way, and nothing else can come to depend on it."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.6.c1", "What does internal mean?", "Usable anywhere in the same project, but not from other projects. It's what a type gets when you don't give it an access modifier."),
            new RecapCard("2.16.6.c2", "What is a file-local type?", "A type marked file, as in file static class Floor. Only code in the same file can use it."),
            new RecapCard("2.16.6.c3", "What access do a type and a member get with no modifier?", "The type is internal, and the member is private."),
            new RecapCard("2.16.6.c4", "Where can't a file-local type appear?", "In the signature of a type that isn't file-local: as its base class, or as a parameter, return or property type of its members (CS9051)."),
        ],
    };

    private static LessonContent ProjectHelpersForTextAndDice() => new()
    {
        LessonId = "2.16.7",
        Concept = """
            **What you'll build:** a toolkit for Emberfall's dice. Helpers that tidy text and count things in words; Dice, a small value that prints as `2d6+3` and knows its lowest and highest totals; a dice tray that rolls them and keeps a tally; and the tray's screen, which reads each turn's dice from text and prints what happened.

            It uses the whole unit, and no new C#: an extension method and extension blocks for string and int, a partial class whose two parts meet at a partial method, a nested record, and internal and file to choose who can use what.

            **Dice notation.** `2d6+3` means: roll 2 six-sided dice and add 3. Its lowest total is 1 + 1 + 3 = 5, and its highest is 6 + 6 + 3 = 15. `1d8` is one eight-sided die with nothing added.

            **Loaded dice.** Real dice need randomness, which unit 6.5 covers. Until then, the tray is loaded: you give it the faces it will roll, in order, and when it runs out it starts again from the first. It's also how programmers check dice code. With the rolls chosen, every run gives the same result, so the code is **testable**.

            **A sample run.** The finished program loads the tray with the faces 4, 6, 7 and 2, and plays four turns: Ayla attacks with 2d6+3, Bram heals with 1d8, Cole tries "three dice", which isn't dice notation, and the wolf bites with 1d4+1:

            ```text
            == The dice tray ==
            Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)
            Bram heals with 1d8: [7] = 7 (range 1 to 8)
            Cole casts with three dice: that isn't dice.
            The wolf bites with 1d4+1: [2] +1 = 3 (range 2 to 5)
            3 rolls, 23 in total.
            ```

            **The plan:**

            1. Text helpers: Capitalised for string, and Of for int, which counts in words: 1 roll, 3 rolls.
            2. Dice: a readonly record struct that prints as 2d6+3 and knows its lowest and highest totals.
            3. Reading dice: TryReadDice, which turns text such as 2d6+3 into Dice, or says it can't.
            4. The tray: the first part of a partial class, which rolls the loaded faces, hands back a nested Result, and calls a hook after every roll.
            5. The tally: the second part, which fills in the hook to count the rolls and their totals.
            6. The line: a file-local helper that writes one roll as a line of text.
            7. Access: internal or file for each type.
            8. The finished tray.

            Each step starts from your code for the step before. Steps 1 to 7 test what they add with a few lines at the top of the program, which each step replaces; step 8 replaces them with the finished screen.
            """,
        UnderTheHood = """
            **Put each piece where it belongs.** For every helper, ask whose type it's about. Capitalised is about string and Of is about int: types you don't own, so they're extension members. Lowest and Highest are about Dice, which is yours, so they're Dice's own properties. TryReadDice turns text into dice; it lives with the text helpers, and reads well on the text itself: `turn.Text.TryReadDice(out Dice dice)`.

            **Two jobs, two parts.** The tray does two jobs: rolling, and keeping count. Each gets its own part of DiceTray, as if each were in its own file, and the partial method OnRolled is where they meet. The rolling part doesn't know or care what happens after a roll. Delete the tally part and the tray still rolls, because the call to OnRolled disappears.

            **Keep small types close, and narrow.** Result only means something as the answer to a tray's roll, so it's nested: DiceTray.Result. TrayText only serves this screen, so it's file-local. Everything else is internal: any file of the rules project could use it, and nothing outside needs it.

            **Test as you go.** Work out each answer by hand before you run a step. 2d6+3 with the faces 4 and 6 is 4 + 6 + 3 = 13. Then try the edges: dice with no bonus, text that isn't dice, text that starts with d, and a tray that runs out of faces and starts again from the first.
            """,
        Examples =
        [
            new WorkedExample(
                "The archery butt",
                """
                var butt = new ArcheryButt([7, 10, 3]);
                string[] archers = ["Ayla", "Bram", "Wren"];

                foreach (string archer in archers)
                {
                    ArcheryButt.Shot shot = butt.Shoot(archer);
                    Console.WriteLine($"{shot.Archer} scores {shot.Points}.");
                }

                Console.WriteLine($"Best: {butt.Best}");

                // ArcheryButt.cs: the shooting.
                partial class ArcheryButt(int[] scores)
                {
                    private int _next;

                    public record Shot(string Archer, int Points);

                    public Shot Shoot(string archer)
                    {
                        var shot = new Shot(archer, scores[_next % scores.Length]);
                        _next++;
                        OnShot(shot);
                        return shot;
                    }

                    partial void OnShot(Shot shot);
                }

                // ArcheryButt.Best.cs: remembering the best shot.
                partial class ArcheryButt
                {
                    private Shot _best = new Shot("nobody", 0);

                    public string Best => $"{_best.Archer} with {_best.Points}";

                    partial void OnShot(Shot shot)
                    {
                        if (shot.Points > _best.Points)
                        {
                            _best = shot;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla scores 7.
                Bram scores 10.
                Wren scores 3.
                Best: Bram with 10
                ```

                It's the tray's shape at a fair. The butt is loaded with chosen scores, so every run is the same. The first part does the shooting and hands back a nested Shot; the second remembers the best one, and the two parts meet at the hook, OnShot.

                The second part names Shot with no ArcheryButt in front: both parts are inside the class. The statements at the top are outside, so they write `ArcheryButt.Shot`.

                **Try this:** load the butt with `[7, 10, 3, 12]` and add a fourth archer. The best changes, and the shooting part doesn't need touching.
                """),
            new WorkedExample(
                "Reading a move from text",
                """
                string[] typed = ["north 3", "west", "east two"];

                foreach (string line in typed)
                {
                    if (line.TryReadMove(out string direction, out int hours))
                    {
                        Console.WriteLine($"You walk {direction} for {hours} hours.");
                    }
                    else
                    {
                        Console.WriteLine($"\"{line}\" isn't a move.");
                    }
                }

                static class CommandText
                {
                    extension(string text)
                    {
                        public bool TryReadMove(out string direction, out int hours)
                        {
                            direction = "";
                            hours = 0;
                            int space = text.IndexOf(' ');
                            if (space < 0)
                            {
                                return false;
                            }

                            direction = text.Substring(0, space);
                            return int.TryParse(text.Substring(space + 1), out hours);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                You walk north for 3 hours.
                "west" isn't a move.
                "east two" isn't a move.
                ```

                TryReadMove works like int.TryParse (lesson 1.4.8), as a method in an extension block for string: it hands back whether the text made sense, and the pieces through out parameters. Both out parameters get a value first, because each must be set before the method returns, whichever way it returns.

                "west" has no space, so it stops early. "east two" splits, but "two" isn't a number, so TryParse says no.

                **Try this:** add "south 12" to the array. It's read like the first one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var dice = new Dice(3, 4, 2);
                Console.WriteLine($"{dice}: {dice.Lowest} to {dice.Highest}");

                readonly record struct Dice(int Count, int Sides, int Bonus)
                {
                    public int Lowest => Count + Bonus;
                    public int Highest => Count * Sides + Bonus;

                    public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                }
                """,
                "What does this print?",
                ["3d4+2: 5 to 14", "3d4+2: 3 to 12", "Dice { Count = 3, Sides = 4, Bonus = 2 }: 5 to 14", "3d4+2: 2 to 14"],
                0,
                "Three dice rolling 1 each make 3, plus 2 is 5. Three rolling 4 make 12, plus 2 is 14. ToString is overridden, so the dice print in notation."),
            new PredictQuestion(
                """
                int[] faces = [5, 1];
                int next = 0;
                int total = 0;

                for (int i = 0; i < 3; i++)
                {
                    total += faces[next % faces.Length];
                    next++;
                }

                Console.WriteLine(total);
                """,
                "What does this print?",
                ["11", "6", "15", "Nothing: the index goes out of range"],
                0,
                "next counts 0, 1, 2, and % 2 turns those into 0, 1, 0, so the faces used are 5, 1 and 5 again. 5 + 1 + 5 is 11."),
            new PredictQuestion(
                """
                int none = 0;
                Console.WriteLine(none.Of("roll"));

                static class TextHelpers
                {
                    extension(int number)
                    {
                        public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                    }
                }
                """,
                "What does this print?",
                ["0 rolls", "0 roll", "no rolls", "Error: Of can't be used on 0"],
                0,
                "Only exactly 1 leaves the s off. English says 0 rolls, and so does Of."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.16.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: text helpers",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Emberfall's helpers for text and dice`. Below the statements, write a static class `TextHelpers` holding:

                    - an extension method `Capitalised()` for string, which hands back the text with its first letter in capitals, or the text unchanged if it's empty;
                    - an extension block for int, with the receiver named number, holding a method `Of(string noun)`: the number, a space and the noun, with an s on the end unless the number is 1.

                    Test it by printing "ayla attacks" capitalised, then `Of("roll")` on an int variable holding 1 and another holding 3:

                    ```text
                    Ayla attacks
                    1 roll
                    3 rolls
                    ```
                    """,
                ExpectedOutput = "Ayla attacks\n1 roll\n3 rolls",
                MustContain = ["// Emberfall's helpers for text and dice", "this string", "extension(int number)"],
                MustNotContain = ["Ayla attacks", "rolls"],
                Hint = "Capitalised is lesson 2.16.1's shape: char.ToUpper(text[0]) + text.Substring(1), with ?: to hand back an empty text as it is. Of goes in extension(int number) { ... }, and ?: picks the noun with or without an s.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    string who = "ayla attacks";
                    int one = 1;
                    int three = 3;
                    Console.WriteLine(who.Capitalised());
                    Console.WriteLine(one.Of("roll"));
                    Console.WriteLine(three.Of("roll"));

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: dice",
                Prompt = """
                    Add Dice below TextHelpers: a readonly record struct with three ints, `Count`, `Sides` and `Bonus`. Give it two computed properties: `Lowest`, the total if every die rolls a 1, and `Highest`, the total if every die rolls its top face, both with the bonus added. Override ToString to give dice notation, such as `2d6+3`, leaving off the + and the bonus when the bonus is 0.

                    Replace the test lines, after the comment, with these:

                    ```
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine($"{attack}: {attack.Lowest} to {attack.Highest}");
                    Console.WriteLine($"{heal}: {heal.Lowest} to {heal.Highest}");
                    ```

                    It should print:

                    ```text
                    2d6+3: 5 to 15
                    1d8: 1 to 8
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    string who = "ayla attacks";
                    int one = 1;
                    int three = 3;
                    Console.WriteLine(who.Capitalised());
                    Console.WriteLine(one.Of("roll"));
                    Console.WriteLine(three.Of("roll"));

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }
                    }
                    """,
                ExpectedOutput = "2d6+3: 5 to 15\n1d8: 1 to 8",
                MustContain = ["readonly record struct Dice(int Count, int Sides, int Bonus)", "Lowest", "Highest", "override string ToString"],
                MustNotContain = ["5 to 15", "1 to 8"],
                Hint = "Lowest is Count + Bonus, and Highest is Count * Sides + Bonus. ToString can use ?: to choose between $\"{Count}d{Sides}\" and $\"{Count}d{Sides}+{Bonus}\".",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine($"{attack}: {attack.Lowest} to {attack.Highest}");
                    Console.WriteLine($"{heal}: {heal.Lowest} to {heal.Highest}");

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: reading dice",
                Prompt = """
                    Add a second extension block to TextHelpers, for string with the receiver named text, holding a method `bool TryReadDice(out Dice dice)`. Like int.TryParse, it hands back true and the dice when the text is dice notation, and false when it isn't. The text is dice when:

                    - it has a d that isn't its first character;
                    - the part before the d is a whole number of at least 1, the count;
                    - the part after the d, up to a + if there is one, is a whole number of at least 2, the sides;
                    - the part after a +, if there is one, is a whole number, the bonus. With no +, the bonus is 0.

                    Replace the test lines with these:

                    ```
                    string[] texts = ["2d6+3", "1d8", "three dice", "d6"];

                    foreach (string text in texts)
                    {
                        if (text.TryReadDice(out Dice dice))
                        {
                            Console.WriteLine($"{text} -> {dice}, {dice.Lowest} to {dice.Highest}");
                        }
                        else
                        {
                            Console.WriteLine($"{text} -> not dice");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    2d6+3 -> 2d6+3, 5 to 15
                    1d8 -> 1d8, 1 to 8
                    three dice -> not dice
                    d6 -> not dice
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine($"{attack}: {attack.Lowest} to {attack.Highest}");
                    Console.WriteLine($"{heal}: {heal.Lowest} to {heal.Highest}");

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
                ExpectedOutput = "2d6+3 -> 2d6+3, 5 to 15\n1d8 -> 1d8, 1 to 8\nthree dice -> not dice\nd6 -> not dice",
                MustContain = ["extension(string text)", "TryReadDice(out Dice dice)"],
                MustNotContain = ["5 to 15", "1 to 8"],
                Hint = "text.IndexOf('d') finds the d, and Substring cuts the text around it (lesson 1.9.4). Give dice a value first, dice = new Dice(0, 0, 0);, because an out parameter must be set before every return. Then int.TryParse each part.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    string[] texts = ["2d6+3", "1d8", "three dice", "d6"];

                    foreach (string text in texts)
                    {
                        if (text.TryReadDice(out Dice dice))
                        {
                            Console.WriteLine($"{text} -> {dice}, {dice.Lowest} to {dice.Highest}");
                        }
                        else
                        {
                            Console.WriteLine($"{text} -> not dice");
                        }
                    }

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the tray",
                Prompt = """
                    Now the tray. Write the first part of a partial class `DiceTray`, starting with the comment `// DiceTray.cs: rolling the loaded dice.`. It has a primary constructor taking `int[] faces`, the loaded faces, and:

                    - a public nested record `Result(int[] Faces, int Total)`;
                    - a private int, `_next`, for the next face to use;
                    - a method `Result Roll(Dice dice)` that takes one face for each die, in order, starting again from the first face when they run out, adds them and the bonus, calls a hook, `OnRolled(result)`, and hands back the result;
                    - the hook's declaration, `partial void OnRolled(Result result);`.

                    Nobody writes OnRolled's body yet, so its call disappears. Replace the test lines with these:

                    ```
                    var tray = new DiceTray([4, 6, 7]);
                    DiceTray.Result first = tray.Roll(new Dice(2, 6, 3));
                    DiceTray.Result second = tray.Roll(new Dice(1, 8, 0));
                    Console.WriteLine($"[{string.Join(", ", first.Faces)}] = {first.Total}");
                    Console.WriteLine($"[{string.Join(", ", second.Faces)}] = {second.Total}");
                    ```

                    It should print:

                    ```text
                    [4, 6] = 13
                    [7] = 7
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    string[] texts = ["2d6+3", "1d8", "three dice", "d6"];

                    foreach (string text in texts)
                    {
                        if (text.TryReadDice(out Dice dice))
                        {
                            Console.WriteLine($"{text} -> {dice}, {dice.Lowest} to {dice.Highest}");
                        }
                        else
                        {
                            Console.WriteLine($"{text} -> not dice");
                        }
                    }

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
                ExpectedOutput = "[4, 6] = 13\n[7] = 7",
                MustContain = ["// DiceTray.cs: rolling the loaded dice.", "partial class DiceTray(int[] faces)", "public record Result(int[] Faces, int Total);", "partial void OnRolled(Result result);"],
                MustNotContain = ["= 13", "= 7"],
                Hint = "faces[_next % faces.Length] is the next face, starting again at 0 when _next passes the end (% from lesson 1.10.1). Fill an int[] of dice.Count faces in a for loop, starting the total at dice.Bonus.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    DiceTray.Result first = tray.Roll(new Dice(2, 6, 3));
                    DiceTray.Result second = tray.Roll(new Dice(1, 8, 0));
                    Console.WriteLine($"[{string.Join(", ", first.Faces)}] = {first.Total}");
                    Console.WriteLine($"[{string.Join(", ", second.Faces)}] = {second.Total}");

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the tally",
                Prompt = """
                    Write DiceTray's second part, starting with the comment `// DiceTray.Tally.cs: keeping count.`. It has two private ints, `_rolls` and `_total`; the body of OnRolled, which adds 1 to _rolls and the result's total to _total; and a property `Summary` that uses Of to give the line below.

                    Replace the test lines with these:

                    ```
                    var tray = new DiceTray([4, 6, 7, 2]);
                    tray.Roll(new Dice(2, 6, 3));
                    tray.Roll(new Dice(1, 8, 0));
                    tray.Roll(new Dice(1, 4, 1));
                    Console.WriteLine(tray.Summary);
                    ```

                    It should print:

                    ```text
                    3 rolls, 23 in total.
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    DiceTray.Result first = tray.Roll(new Dice(2, 6, 3));
                    DiceTray.Result second = tray.Roll(new Dice(1, 8, 0));
                    Console.WriteLine($"[{string.Join(", ", first.Faces)}] = {first.Total}");
                    Console.WriteLine($"[{string.Join(", ", second.Faces)}] = {second.Total}");

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }
                    """,
                ExpectedOutput = "3 rolls, 23 in total.",
                MustContain = ["// DiceTray.Tally.cs: keeping count.", "private int _rolls;", "private int _total;", ".Of(\"roll\")"],
                MustNotContain = ["3 rolls", "23 in total"],
                Hint = "The second part is partial class DiceTray, with no brackets after the name. Its partial void OnRolled(Result result) has a body, and Summary can be $\"{_rolls.Of(\"roll\")}, {_total} in total.\".",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7, 2]);
                    tray.Roll(new Dice(2, 6, 3));
                    tray.Roll(new Dice(1, 8, 0));
                    tray.Roll(new Dice(1, 4, 1));
                    Console.WriteLine(tray.Summary);

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the line",
                Prompt = """
                    At the end of the program, write a file-local static class `TrayText` with a method `Line(string who, Dice dice, DiceTray.Result result)` that gives one line of the tray: who, `with`, the dice, a colon, the faces in square brackets with commas between them, the bonus as ` +3` if there is one, ` = ` and the total, and the range in brackets.

                    Replace the test lines with these:

                    ```
                    var tray = new DiceTray([4, 6, 7]);
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine(TrayText.Line("Ayla attacks", attack, tray.Roll(attack)));
                    Console.WriteLine(TrayText.Line("Bram heals", heal, tray.Roll(heal)));
                    Console.WriteLine(tray.Summary);
                    ```

                    It should print:

                    ```text
                    Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)
                    Bram heals with 1d8: [7] = 7 (range 1 to 8)
                    2 rolls, 20 in total.
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7, 2]);
                    tray.Roll(new Dice(2, 6, 3));
                    tray.Roll(new Dice(1, 8, 0));
                    tray.Roll(new Dice(1, 4, 1));
                    Console.WriteLine(tray.Summary);

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)\nBram heals with 1d8: [7] = 7 (range 1 to 8)\n2 rolls, 20 in total.",
                MustContain = ["file static class TrayText", "DiceTray.Result result"],
                MustNotContain = ["[4, 6]", "range 5"],
                Hint = "Work out the bonus part first: string bonus = dice.Bonus == 0 ? \"\" : $\" +{dice.Bonus}\";. string.Join(\", \", result.Faces) gives 4, 6. {dice} uses Dice's ToString.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine(TrayText.Line("Ayla attacks", attack, tray.Roll(attack)));
                    Console.WriteLine(TrayText.Line("Bram heals", heal, tray.Roll(heal)));
                    Console.WriteLine(tray.Summary);

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }

                    file static class TrayText
                    {
                        public static string Line(string who, Dice dice, DiceTray.Result result)
                        {
                            string bonus = dice.Bonus == 0 ? "" : $" +{dice.Bonus}";
                            return $"{who} with {dice}: [{string.Join(", ", result.Faces)}]{bonus} = {result.Total} (range {dice.Lowest} to {dice.Highest})";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: access",
                Prompt = """
                    Choose each type's access. TextHelpers, Dice and DiceTray could be used by any file in Emberfall's rules project, and nothing outside it needs them, so mark them internal, writing it on both parts of DiceTray. TrayText is only for this file, so it stays file-local. Keep the test lines from step 6. The output doesn't change:

                    ```text
                    Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)
                    Bram heals with 1d8: [7] = 7 (range 1 to 8)
                    2 rolls, 20 in total.
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine(TrayText.Line("Ayla attacks", attack, tray.Roll(attack)));
                    Console.WriteLine(TrayText.Line("Bram heals", heal, tray.Roll(heal)));
                    Console.WriteLine(tray.Summary);

                    static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }

                    file static class TrayText
                    {
                        public static string Line(string who, Dice dice, DiceTray.Result result)
                        {
                            string bonus = dice.Bonus == 0 ? "" : $" +{dice.Bonus}";
                            return $"{who} with {dice}: [{string.Join(", ", result.Faces)}]{bonus} = {result.Total} (range {dice.Lowest} to {dice.Highest})";
                        }
                    }
                    """,
                ExpectedOutput = "Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)\nBram heals with 1d8: [7] = 7 (range 1 to 8)\n2 rolls, 20 in total.",
                MustContain = ["internal static class TextHelpers", "internal readonly record struct Dice", "internal partial class DiceTray(int[] faces)", "file static class TrayText"],
                Hint = "internal goes first: internal static class, internal readonly record struct, internal partial class. partial must stay right in front of class.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine(TrayText.Line("Ayla attacks", attack, tray.Roll(attack)));
                    Console.WriteLine(TrayText.Line("Bram heals", heal, tray.Roll(heal)));
                    Console.WriteLine(tray.Summary);

                    internal static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    internal readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    internal partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    internal partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }

                    file static class TrayText
                    {
                        public static string Line(string who, Dice dice, DiceTray.Result result)
                        {
                            string bonus = dice.Bonus == 0 ? "" : $" +{dice.Bonus}";
                            return $"{who} with {dice}: [{string.Join(", ", result.Faces)}]{bonus} = {result.Total} (range {dice.Lowest} to {dice.Highest})";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.16.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished tray",
                Prompt = """
                    Replace the test lines with the finished tray. It starts like this:

                    ```
                    var tray = new DiceTray([4, 6, 7, 2]);

                    (string Who, string Text)[] turns =
                    [
                        ("ayla attacks", "2d6+3"),
                        ("bram heals", "1d8"),
                        ("cole casts", "three dice"),
                        ("the wolf bites", "1d4+1"),
                    ];
                    ```

                    Then print the heading `== The dice tray ==`, and go through the turns. For each one, capitalise who's acting. If the text is dice, roll it on the tray and print its line with TrayText; if it isn't, print who, `with`, the text, and `: that isn't dice.`. Last, print the tray's summary:

                    ```text
                    == The dice tray ==
                    Ayla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)
                    Bram heals with 1d8: [7] = 7 (range 1 to 8)
                    Cole casts with three dice: that isn't dice.
                    The wolf bites with 1d4+1: [2] +1 = 3 (range 2 to 5)
                    3 rolls, 23 in total.
                    ```
                    """,
                StarterCode = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7]);
                    var attack = new Dice(2, 6, 3);
                    var heal = new Dice(1, 8, 0);
                    Console.WriteLine(TrayText.Line("Ayla attacks", attack, tray.Roll(attack)));
                    Console.WriteLine(TrayText.Line("Bram heals", heal, tray.Roll(heal)));
                    Console.WriteLine(tray.Summary);

                    internal static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    internal readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    internal partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    internal partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }

                    file static class TrayText
                    {
                        public static string Line(string who, Dice dice, DiceTray.Result result)
                        {
                            string bonus = dice.Bonus == 0 ? "" : $" +{dice.Bonus}";
                            return $"{who} with {dice}: [{string.Join(", ", result.Faces)}]{bonus} = {result.Total} (range {dice.Lowest} to {dice.Highest})";
                        }
                    }
                    """,
                ExpectedOutput = "== The dice tray ==\nAyla attacks with 2d6+3: [4, 6] +3 = 13 (range 5 to 15)\nBram heals with 1d8: [7] = 7 (range 1 to 8)\nCole casts with three dice: that isn't dice.\nThe wolf bites with 1d4+1: [2] +1 = 3 (range 2 to 5)\n3 rolls, 23 in total.",
                MustContain = ["TryReadDice(out Dice dice)", ".Capitalised()", "TrayText.Line(", "tray.Summary"],
                MustNotContain = ["Ayla attacks", "The wolf bites", "range 5"],
                Hint = "foreach (var turn in turns) gives each tuple, and turn.Who and turn.Text are its parts. Everything else is written already: Capitalised, TryReadDice, Roll, TrayText.Line and Summary.",
                Solution = """
                    // Emberfall's helpers for text and dice
                    var tray = new DiceTray([4, 6, 7, 2]);

                    (string Who, string Text)[] turns =
                    [
                        ("ayla attacks", "2d6+3"),
                        ("bram heals", "1d8"),
                        ("cole casts", "three dice"),
                        ("the wolf bites", "1d4+1"),
                    ];

                    Console.WriteLine("== The dice tray ==");
                    foreach (var turn in turns)
                    {
                        string who = turn.Who.Capitalised();
                        if (turn.Text.TryReadDice(out Dice dice))
                        {
                            Console.WriteLine(TrayText.Line(who, dice, tray.Roll(dice)));
                        }
                        else
                        {
                            Console.WriteLine($"{who} with {turn.Text}: that isn't dice.");
                        }
                    }

                    Console.WriteLine(tray.Summary);

                    internal static class TextHelpers
                    {
                        public static string Capitalised(this string text) =>
                            text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

                        extension(int number)
                        {
                            public string Of(string noun) => number == 1 ? $"{number} {noun}" : $"{number} {noun}s";
                        }

                        extension(string text)
                        {
                            public bool TryReadDice(out Dice dice)
                            {
                                dice = new Dice(0, 0, 0);
                                int d = text.IndexOf('d');
                                if (d < 1)
                                {
                                    return false;
                                }

                                string rest = text.Substring(d + 1);
                                int plus = rest.IndexOf('+');
                                string sidesText = plus < 0 ? rest : rest.Substring(0, plus);
                                string bonusText = plus < 0 ? "0" : rest.Substring(plus + 1);

                                if (!int.TryParse(text.Substring(0, d), out int count)
                                    || !int.TryParse(sidesText, out int sides)
                                    || !int.TryParse(bonusText, out int bonus)
                                    || count < 1 || sides < 2)
                                {
                                    return false;
                                }

                                dice = new Dice(count, sides, bonus);
                                return true;
                            }
                        }
                    }

                    internal readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }

                    // DiceTray.cs: rolling the loaded dice.
                    internal partial class DiceTray(int[] faces)
                    {
                        private int _next;

                        public record Result(int[] Faces, int Total);

                        public Result Roll(Dice dice)
                        {
                            int[] rolled = new int[dice.Count];
                            int total = dice.Bonus;
                            for (int i = 0; i < dice.Count; i++)
                            {
                                rolled[i] = faces[_next % faces.Length];
                                _next++;
                                total += rolled[i];
                            }

                            var result = new Result(rolled, total);
                            OnRolled(result);
                            return result;
                        }

                        partial void OnRolled(Result result);
                    }

                    // DiceTray.Tally.cs: keeping count.
                    internal partial class DiceTray
                    {
                        private int _rolls;
                        private int _total;

                        public string Summary => $"{_rolls.Of("roll")}, {_total} in total.";

                        partial void OnRolled(Result result)
                        {
                            _rolls++;
                            _total += result.Total;
                        }
                    }

                    file static class TrayText
                    {
                        public static string Line(string who, Dice dice, DiceTray.Result result)
                        {
                            string bonus = dice.Bonus == 0 ? "" : $" +{dice.Bonus}";
                            return $"{who} with {dice}: [{string.Join(", ", result.Faces)}]{bonus} = {result.Total} (range {dice.Lowest} to {dice.Highest})";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.16.7.d1",
                Prompt = """
                    This program runs, but it says 2d6+3 can roll 9 at most, and two sixes and 3 make 15. Fix it so it prints:

                    ```text
                    2d6+3: 5 to 15
                    ```
                    """,
                BrokenCode = """
                    var attack = new Dice(2, 6, 3);
                    Console.WriteLine($"{attack}: {attack.Lowest} to {attack.Highest}");

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
                ExpectedOutput = "2d6+3: 5 to 15",
                Hint = "Work out the highest total by hand: every die shows its top face. How many dice are there, and is Highest counting all of them?",
                Solution = """
                    var attack = new Dice(2, 6, 3);
                    Console.WriteLine($"{attack}: {attack.Lowest} to {attack.Highest}");

                    readonly record struct Dice(int Count, int Sides, int Bonus)
                    {
                        public int Lowest => Count + Bonus;
                        public int Highest => Count * Sides + Bonus;

                        public override string ToString() => Bonus == 0 ? $"{Count}d{Sides}" : $"{Count}d{Sides}+{Bonus}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are Capitalised and Of extension members, not methods of a class of your own?",
                null,
                ["They add to string and int, types you didn't write, and read best on the value", "Extension members run faster", "Classes of your own can't have methods about text", "So they can use string's private fields"],
                0,
                "You can't add members to string or int, but extensions let them read as if you had: who.Capitalised(), rolls.Of(\"roll\")."),
            new QuizQuestion(
                "Why is Result nested inside DiceTray?",
                null,
                ["It only means something as the answer to a tray's roll", "Records must be nested", "So that each DiceTray object holds one Result", "Because DiceTray is partial"],
                0,
                "Nesting says Result belongs to DiceTray, and outside code reads that in its name, DiceTray.Result. It doesn't put a Result inside every tray."),
            new QuizQuestion(
                "How does the tally part of DiceTray find out about each roll?",
                null,
                ["The rolling part calls the partial method OnRolled, and the tally part writes its body", "The tally part calls Roll itself", "Each part keeps its own copy of the faces", "The statements at the top tell it"],
                0,
                "OnRolled is the hook where the two parts meet. The rolling part calls it after every roll; the tally part decides what happens then."),
            new QuizQuestion(
                "Why does the tray roll faces you give it, instead of random ones?",
                null,
                ["So every run gives the same result, and the program can be checked", "Because C# can't make random numbers", "Because loaded dice are faster", "So the player can't cheat"],
                0,
                "Chosen rolls make the output the same every time, so you can work it out by hand and compare. Unit 6.5 adds real randomness."),
            new QuizQuestion(
                "Why is TrayText file-local while Dice is internal?",
                null,
                ["Only this file uses TrayText, but any file of the rules could use Dice", "File-local types are faster", "Dice is a struct, and structs can't be file-local", "TrayText has static methods"],
                0,
                "Each type gets the narrowest access that works. TrayText only serves this screen; Dice is useful to the whole project."),
        ],
        RecapCards =
        [
            new RecapCard("2.16.7.c1", "When should a helper be an extension member?", "When it adds to a type you didn't write, such as string or int, and reads best on the value: text.TryReadDice(out Dice dice)."),
            new RecapCard("2.16.7.c2", "What does a partial method give the two parts of a class?", "A place to meet: one part calls the hook at the right moment, and the other part decides what happens then."),
            new RecapCard("2.16.7.c3", "How can you check code that rolls dice?", "Give it the rolls to use, like a loaded tray, so every run gives the same result and you can work it out by hand."),
        ],
    };
}
