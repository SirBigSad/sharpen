namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.6, Lambdas and closures: methods with no name, written where they're needed. Lambdas in variables, arrays,
/// lists and records; lambdas handed straight to List&lt;T&gt;'s Sort, Find, FindAll, FindIndex, Exists, TrueForAll,
/// RemoveAll and ForEach; statement lambdas with blocks and return; parameters with types, ref, out and in (with C# 14's
/// modifiers without types), defaults and discards; natural types, so var can hold a lambda or a method group; closures,
/// which capture variables and keep them alive; the traps closures set, above all a for loop's single counter; and static
/// lambdas, ending with the spellbook. It's for someone who has finished Parts 1 and 2 and units 3.1 to 3.5. Lambdas use
/// only their own parameters until lesson 3.6.6 teaches capturing; events come in unit 3.7 and LINQ in 3.8. Every program
/// prints the same thing on every run.
/// </summary>
internal static class Unit_3_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        LambdasMethodsWithoutNames(),
        LambdasWithSortFindAndRemoveAll(),
        LongerLambdas(),
        LambdaParametersModifiersAndDefaults(),
        NaturalTypes(),
        ClosuresLambdasThatCapture(),
        ClosureGotchas(),
        StaticLambdas(),
        ProjectTheSpellbook(),
    ];

    private static LessonContent LambdasMethodsWithoutNames() => new()
    {
        LessonId = "3.6.1",
        Concept = """
            In unit 3.5, every delegate held a method with a name, written at the bottom of the file: `int Slash(int power) => power + 2;`, and then `Func<int, int> attack = Slash;`. For a method used in only one place, that's a lot of ceremony: a name to invent, a line far from where it's used, and a reader who has to scroll down to see what it does. C# has a shorter way. A **lambda expression** is a method with no name, written right where it's needed, such as `x => x * 2`.

            **Why you'd want it.** A game is full of tiny rules: a potion adds 20, a curse halves the damage, a stance adds 3. Each one is a short calculation, used in one place. With lambdas, each rule is written exactly where it's handed over, and the bottom of your file isn't a long list of one-line methods.

            Think of labels on jars. A recipe you use often gets a card with a name, filed in the recipe box. But "shake before use" is written straight on the jar it's for. Nobody files it under a name, because it's only for that jar.

            **The smallest program with a lambda:**

            ```
            Func<int, int> attack = power => power + 2;
            Console.WriteLine(attack(10));
            ```

            ```text
            12
            ```

            **Piece by piece:**

            - `power => power + 2` is the lambda. Read the arrow as "goes to": power goes to power + 2.
            - Before the arrow, `power` is the parameter, like the parameter in a method's brackets.
            - After the arrow, `power + 2` is the body. It's an expression, and its value is what the lambda gives back. There's no `return`: the value is given back as it is, just as in a method written with => (lesson 1.7.9).
            - There's no return type and no parameter type. C# works them out from the delegate type the lambda becomes: a Func<int, int> takes an int and gives back an int, so power is an int, and power + 2 must be an int.
            - `Func<int, int> attack = ...` turns the lambda into a delegate, the way a method group became one in lesson 3.5.3. From then on, attack is a delegate like any other, and `attack(10)` calls it.

            **A method with the parts taken away.** Compare the lambda with the named method that does the same job:

            ```
            int Slash(int power) => power + 2;
            ```

            Take away the return type, the name and the parameter's type, and the brackets around the one parameter, and what's left is the lambda: `power => power + 2`.

            **Any number of parameters:**

            - None: empty brackets. A Func<int> takes nothing and gives back an int, so `Func<int> roll = () => 6;`.
            - One: the brackets are optional, and most people leave them off: `power => power + 2`.
            - Two or more: brackets and commas. `Func<int, int, int> buy = (price, count) => price * count;`.

            **Lambdas for Actions.** An Action gives back nothing, so its lambda's body is something to do, usually a call: `Action<string> say = line => Console.WriteLine($"> {line}");`.

            **Anywhere a delegate is wanted.** Like a method group, a lambda works wherever C# knows which delegate type it needs: a variable, an array, a list, a record's property or an argument. The next lesson hands lambdas straight to Sort, Find and RemoveAll.

            You can write the types as well, as in `(int power) => power + 2`, but C# already knows them, so you rarely need to. Lessons 3.6.4 and 3.6.5 show when you do.

            **The rules:**

            1. A lambda is its parameters, the arrow `=>`, and a body: `power => power + 2`.
            2. The body's value is given back, with no `return`.
            3. No parameters: `()`. One: the brackets are optional. Two or more: brackets and commas.
            4. C# works out the parameter types and the return type from the delegate type the lambda becomes.
            5. A lambda can go anywhere C# knows the delegate type: a variable, an array, a list, a property or an argument.

            **Common mistakes:**

            - A lambda where no delegate is wanted: `int damage = power => power + 2;` is **CS1660**, Cannot convert lambda expression to type 'int' because it is not a delegate type.
            - The wrong number of parameters: `Func<int, int> trade = (price, count) => price * count;` is **CS1593**, Delegate 'Func<int, int>' does not take 2 arguments. A Func<int, int> has one parameter; two need a Func<int, int, int>.
            - Two parameters without brackets: `price, count => price * count` doesn't compile. Put them in brackets.
            - Writing return in a one-line lambda: `health => return health + 20` is **CS1525**, Invalid expression term 'return'. The value after the arrow is given back without it.
            """,
        UnderTheHood = """
            **A name after all.** The runtime only knows how to call methods with names. So the compiler gives each lambda a method of its own, with a made-up name containing characters you can't type, as it does for local functions (lesson 1.13.6). Then it makes a delegate that holds that method. By the time the program runs, `power => power + 2` and a method group for Slash are the same kind of thing: a delegate holding a method.

            **Checked like a method.** Because the delegate type gives the lambda its parameter types, the compiler checks the body against them, exactly as it checks a method's body. In a Func<int, int>, `power` is an int, so `power.Length` is an error: an int has no Length.

            **Where the name comes from.** In the 1930s, the mathematician Alonzo Church wrote functions with the Greek letter lambda, λ, in a system now called the lambda calculus. Programming languages borrowed the name for small functions written in place. C# has had lambdas since C# 3, in 2007, when they arrived together with LINQ (unit 3.8), which uses them everywhere.
            """,
        Examples =
        [
            new WorkedExample(
                "One rule, written in place",
                """
                Func<int, int> attack = power => power + 2;

                Console.WriteLine($"You slash for {attack(10)} damage.");
                Console.WriteLine($"You slash again for {attack(15)} damage.");
                """,
                """
                This prints:

                ```text
                You slash for 12 damage.
                You slash again for 17 damage.
                ```

                It's lesson 3.5.1's first example, without the Slash method at the bottom. The lambda `power => power + 2` is written right where the Func is made, and `attack(10)` calls it like any delegate: 10 + 2 is 12, and 15 + 2 is 17.

                **Try this:** change the lambda to `power => power * 3`. Both lines change, and neither call has to.
                """),
            new WorkedExample(
                "None, one and two parameters",
                """
                Func<int> roll = () => 6;
                Func<int, int> potion = health => health + 20;
                Func<int, int, int> buy = (price, count) => price * count;
                Action<string> say = line => Console.WriteLine($"> {line}");

                say($"You roll a {roll()}.");
                say($"The potion takes you from 30 to {potion(30)}.");
                say($"Three torches at 4 gold cost {buy(4, 3)} gold.");
                """,
                """
                This prints:

                ```text
                > You roll a 6.
                > The potion takes you from 30 to 50.
                > Three torches at 4 gold cost 12 gold.
                ```

                `roll` takes nothing, so its lambda starts with empty brackets, and `roll()` calls it with no arguments. `potion` takes one value, with no brackets needed. `buy` takes two, in brackets with a comma: the first argument, 4, is the price, and the second, 3, is the count. `say` is an Action, so its lambda's body is something to do: it prints the line it's handed, with `> ` in front.

                **Try this:** add a `Func<int, int> curse = damage => damage / 2;`, and say what a curse does to a hit of 15.
                """),
            new WorkedExample(
                "Abilities that carry a lambda",
                """
                List<Ability> bar =
                [
                    new Ability("Slash", power => power + 2),
                    new Ability("Stab", power => power * 2),
                    new Ability("Bash", power => power - 1)
                ];

                foreach (Ability ability in bar)
                {
                    Console.WriteLine($"{ability.Name}: {ability.Damage(10)} damage");
                }

                record Ability(string Name, Func<int, int> Damage);
                """,
                """
                This prints:

                ```text
                Slash: 12 damage
                Stab: 20 damage
                Bash: 9 damage
                ```

                Each ability is made with its effect written in place, as a lambda. The record's Damage property is a Func<int, int>, so C# knows each lambda takes an int and gives back an int. `ability.Damage(10)` calls whichever lambda that ability carries. Lesson 3.5.1 needed three named methods for this; here there are none.

                **Try this:** add a fourth ability, a Kick that deals `power + 5`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int> half = health => health / 2;
                Console.WriteLine(half(9) + half(4));
                """,
                "What does this print?",
                ["6", "6.5", "7", "13"],
                0,
                "half(9) is 9 / 2, which is 4 in whole-number division, and half(4) is 2. Then 4 + 2 is 6."),
            new PredictQuestion(
                """
                Func<int, int, int> trade = (price, count) => price - count;
                Console.WriteLine(trade(3, 10));
                """,
                "What does this print?",
                ["-7", "7", "13", "It doesn't compile: CS1593"],
                0,
                "The arguments go to the parameters in order, so price is 3 and count is 10. 3 - 10 is -7. The Func<int, int, int> has two parameters, so two are right."),
            new PredictQuestion(
                """
                Func<int, string> describe = level => level >= 10 ? "veteran" : "recruit";
                Console.WriteLine($"{describe(12)} and {describe(3)}");
                """,
                "What does this print?",
                ["veteran and recruit", "recruit and veteran", "veteran and veteran", "It doesn't compile: a lambda can't give back a string"],
                0,
                "A Func<int, string> takes an int and gives back a string. 12 is at least 10, so the first call gives back veteran; 3 isn't, so the second gives back recruit."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A healing potion, as a lambda",
                Prompt = """
                    Write a program that makes a `Func<int, int>` called `heal` from the lambda `health => health + 20`, and uses it to heal from 30 and then from 75:

                    ```text
                    From 30: 50
                    From 75: 95
                    ```
                    """,
                ExpectedOutput = "From 30: 50\nFrom 75: 95",
                MustContain = ["Func<int, int> heal", "health => health + 20", "heal(30)", "heal(75)"],
                MustNotContain = ["50", "95"],
                Hint = "It's one line to make it, as in the first example: the type, the name, = and the lambda. Then heal(30) calls it, like any delegate.",
                Solution = """
                    Func<int, int> heal = health => health + 20;

                    Console.WriteLine($"From 30: {heal(30)}");
                    Console.WriteLine($"From 75: {heal(75)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Out with the methods",
                Prompt = """
                    This program keeps two named methods in Funcs. Replace each method group with a lambda that does the same job, and delete the two methods at the bottom. It should still print:

                    ```text
                    Slash: 12
                    Stab: 20
                    ```
                    """,
                StarterCode = """
                    Func<int, int> slash = Slash;
                    Func<int, int> stab = Stab;

                    Console.WriteLine($"Slash: {slash(10)}");
                    Console.WriteLine($"Stab: {stab(10)}");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;
                    """,
                ExpectedOutput = "Slash: 12\nStab: 20",
                MustContain = ["=>"],
                MustNotContain = ["int Slash(", "int Stab(", "= Slash;", "= Stab;", "12", "20"],
                Hint = "Take each method apart: drop int, the name and the parameter's type. int Slash(int power) => power + 2; leaves power => power + 2, which goes where Slash was.",
                Solution = """
                    Func<int, int> slash = power => power + 2;
                    Func<int, int> stab = power => power * 2;

                    Console.WriteLine($"Slash: {slash(10)}");
                    Console.WriteLine($"Stab: {stab(10)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "No parameters, then two",
                Prompt = """
                    Write a program with three lambdas: a `Func<int>` called `roll` that always gives back 5, a `Func<int, int, int>` called `buy` that takes a price and a count and gives back price × count, and an `Action<string>` called `say` that prints the line it's handed with `> ` in front. Use say, roll and buy to print:

                    ```text
                    > You rolled 5.
                    > Four arrows at 3 gold: 12 gold.
                    ```
                    """,
                ExpectedOutput = "> You rolled 5.\n> Four arrows at 3 gold: 12 gold.",
                MustContain = ["() => 5", "(price, count) =>", "Action<string> say", "roll()", "buy(3, 4)"],
                MustNotContain = ["You rolled 5", "12 gold"],
                Hint = "No parameters means empty brackets before the arrow. Two parameters go in brackets with a comma. The Action's lambda calls Console.WriteLine with $\"> {line}\".",
                Solution = """
                    Func<int> roll = () => 5;
                    Func<int, int, int> buy = (price, count) => price * count;
                    Action<string> say = line => Console.WriteLine($"> {line}");

                    say($"You rolled {roll()}.");
                    say($"Four arrows at 3 gold: {buy(3, 4)} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Ranks",
                Prompt = """
                    Write a program with a `Func<int, string>` called `rank`, made from a lambda that gives back `Veteran` for a level of 10 or more and `Recruit` for anything less. Use it in a foreach loop over the levels 3, 10 and 14:

                    ```text
                    Level 3: Recruit
                    Level 10: Veteran
                    Level 14: Veteran
                    ```
                    """,
                ExpectedOutput = "Level 3: Recruit\nLevel 10: Veteran\nLevel 14: Veteran",
                MustContain = ["Func<int, string> rank", "=>", "foreach ("],
                MustNotContain = ["Level 3: Recruit", "string Rank("],
                Hint = "The body can be a conditional expression (lesson 1.12.1): level >= 10 ? \"Veteran\" : \"Recruit\". A Func<int, string> takes an int and gives back a string.",
                Solution = """
                    Func<int, string> rank = level => level >= 10 ? "Veteran" : "Recruit";
                    int[] levels = [3, 10, 14];

                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {rank(level)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Weapons with lambdas",
                Prompt = """
                    This rack gives each weapon its attack as a method group. Give each one its attack as a lambda instead, written right inside `new Weapon(...)`, and delete the three methods. Then add a fourth weapon, an `Axe`, whose attack is power + 7. It should print:

                    ```text
                    Sword: 12 damage
                    Spear: 20 damage
                    Maul: 25 damage
                    Axe: 17 damage
                    ```
                    """,
                StarterCode = """
                    List<Weapon> rack =
                    [
                        new Weapon("Sword", Slash),
                        new Weapon("Spear", Thrust),
                        new Weapon("Maul", Smash)
                    ];

                    foreach (Weapon weapon in rack)
                    {
                        Console.WriteLine($"{weapon.Name}: {weapon.Hit(10)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Thrust(int power) => power * 2;
                    int Smash(int power) => power * 3 - 5;

                    record Weapon(string Name, Func<int, int> Hit);
                    """,
                ExpectedOutput = "Sword: 12 damage\nSpear: 20 damage\nMaul: 25 damage\nAxe: 17 damage",
                MustContain = ["new Weapon(\"Sword\", ", "new Weapon(\"Axe\", ", "=>"],
                MustNotContain = ["int Slash(", "int Thrust(", "int Smash(", "Sword: 12"],
                Hint = "Each method's body moves into the call: new Weapon(\"Sword\", power => power + 2). The record's Hit is a Func<int, int>, so C# knows what the lambda takes and gives back.",
                Solution = """
                    List<Weapon> rack =
                    [
                        new Weapon("Sword", power => power + 2),
                        new Weapon("Spear", power => power * 2),
                        new Weapon("Maul", power => power * 3 - 5),
                        new Weapon("Axe", power => power + 7)
                    ];

                    foreach (Weapon weapon in rack)
                    {
                        Console.WriteLine($"{weapon.Name}: {weapon.Hit(10)} damage");
                    }

                    record Weapon(string Name, Func<int, int> Hit);
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the action bar",
                Prompt = """
                    Without looking back, write an array `Func<int, int>[] bar` holding three lambdas: power + 2, power × 2 and power − 1, in that order. Then, with a for loop, print each slot's damage at power 8, numbering the slots from 1:

                    ```text
                    Slot 1: 10 damage
                    Slot 2: 16 damage
                    Slot 3: 7 damage
                    ```
                    """,
                ExpectedOutput = "Slot 1: 10 damage\nSlot 2: 16 damage\nSlot 3: 7 damage",
                MustContain = ["Func<int, int>[] bar", "=>", "for ("],
                MustNotContain = ["Slot 1:", "int Slash("],
                Hint = "A collection expression can hold lambdas, as it held method groups: [power => power + 2, ...]. bar[slot] is a delegate, and bar[slot](8) calls it.",
                Solution = """
                    Func<int, int>[] bar = [power => power + 2, power => power * 2, power => power - 1];

                    for (int slot = 0; slot < bar.Length; slot++)
                    {
                        Console.WriteLine($"Slot {slot + 1}: {bar[slot](8)} damage");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Buffs in a row",
                Prompt = """
                    Write a program with a `List<Func<int, int>>` called `buffs`, holding three lambdas: add 5, double, and take away 3. Start a hero's might at 10, print it, then run it through each buff in turn, printing it after each one:

                    ```text
                    Start: 10
                    After buff 1: 15
                    After buff 2: 30
                    After buff 3: 27
                    ```
                    """,
                ExpectedOutput = "Start: 10\nAfter buff 1: 15\nAfter buff 2: 30\nAfter buff 3: 27",
                MustContain = ["List<Func<int, int>> buffs", "=>"],
                MustNotContain = ["15", "30", "27"],
                Hint = "Each buff takes the might so far and gives back the new might, so might = buffs[i](might); moves it along. A for loop gives you i for the buff's number.",
                Solution = """
                    List<Func<int, int>> buffs = [stat => stat + 5, stat => stat * 2, stat => stat - 3];
                    int might = 10;
                    Console.WriteLine($"Start: {might}");

                    for (int i = 0; i < buffs.Count; i++)
                    {
                        might = buffs[i](might);
                        Console.WriteLine($"After buff {i + 1}: {might}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ogre's pattern",
                Prompt = """
                    An ogre fights in a pattern. Write a record `Move(string Tell, Func<int, int> Hit)`, where Hit takes the ogre's strength and gives back the damage, and a `List<Move>` called `pattern` of three moves, each with a lambda:

                    - `The ogre raises its club.`, which deals strength × 2;
                    - `The ogre stamps.`, which deals strength + 1;
                    - `The ogre roars.`, which deals 0.

                    The ogre's strength is 7 and the hero has 50 health. Each round, the ogre uses the next move in the pattern, going back to the first after the last. Keep going while the hero's health is above 0, never letting it go below 0, and print each round, then how many rounds it took:

                    ```text
                    Round 1: The ogre raises its club. 14 damage, 36 left.
                    Round 2: The ogre stamps. 8 damage, 28 left.
                    Round 3: The ogre roars. 0 damage, 28 left.
                    Round 4: The ogre raises its club. 14 damage, 14 left.
                    Round 5: The ogre stamps. 8 damage, 6 left.
                    Round 6: The ogre roars. 0 damage, 6 left.
                    Round 7: The ogre raises its club. 14 damage, 0 left.
                    You are knocked down after 7 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: The ogre raises its club. 14 damage, 36 left.\nRound 2: The ogre stamps. 8 damage, 28 left.\nRound 3: The ogre roars. 0 damage, 28 left.\nRound 4: The ogre raises its club. 14 damage, 14 left.\nRound 5: The ogre stamps. 8 damage, 6 left.\nRound 6: The ogre roars. 0 damage, 6 left.\nRound 7: The ogre raises its club. 14 damage, 0 left.\nYou are knocked down after 7 rounds.",
                MustContain = ["record Move(string Tell, Func<int, int> Hit)", "=>", "while ("],
                MustNotContain = ["Round 1:", "7 rounds", "int Club("],
                Hint = "The roar's lambda still takes the strength, even though it ignores it: strength => 0. Count the rounds from 0; the move to use is pattern[round % pattern.Count]. Math.Max(0, health - damage) keeps the health at 0 or above.",
                Solution = """
                    List<Move> pattern =
                    [
                        new Move("The ogre raises its club.", strength => strength * 2),
                        new Move("The ogre stamps.", strength => strength + 1),
                        new Move("The ogre roars.", strength => 0)
                    ];

                    int ogreStrength = 7;
                    int health = 50;
                    int round = 0;

                    while (health > 0)
                    {
                        Move move = pattern[round % pattern.Count];
                        int damage = move.Hit(ogreStrength);
                        health = Math.Max(0, health - damage);
                        round++;
                        Console.WriteLine($"Round {round}: {move.Tell} {damage} damage, {health} left.");
                    }

                    Console.WriteLine($"You are knocked down after {round} rounds.");

                    record Move(string Tell, Func<int, int> Hit);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.1.d1",
                Prompt = """
                    This program should print `Buy 3 at 8: 24 gold`, but it doesn't compile: error **CS1593**, Delegate 'Func<int, int>' does not take 2 arguments. The lambda is right. Fix the delegate type.
                    """,
                BrokenCode = """
                    Func<int, int> buy = (price, count) => price * count;
                    Console.WriteLine($"Buy 3 at 8: {buy(8, 3)} gold");
                    """,
                ExpectedOutput = "Buy 3 at 8: 24 gold",
                Hint = "A Func's type arguments are its parameters and then its return type. Two ints in and an int back is three type arguments.",
                Solution = """
                    Func<int, int, int> buy = (price, count) => price * count;
                    Console.WriteLine($"Buy 3 at 8: {buy(8, 3)} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.1.d2",
                Prompt = """
                    This program should print `Healed to 50`, but it doesn't compile: error **CS1525**, Invalid expression term 'return'. Fix the lambda.
                    """,
                BrokenCode = """
                    Func<int, int> heal = health => return health + 20;
                    Console.WriteLine($"Healed to {heal(30)}");
                    """,
                ExpectedOutput = "Healed to 50",
                Hint = "In a one-line lambda, the expression after the arrow is what it gives back, just as in a method written with =>.",
                Solution = """
                    Func<int, int> heal = health => health + 20;
                    Console.WriteLine($"Healed to {heal(30)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a lambda expression?",
                null,
                ["A method with no name, written right where it's needed", "A method that calls itself", "A variable that can never change", "A delegate type declared with the delegate keyword"],
                0,
                "A lambda is a whole method, parameters and body, without a name, a return type or parameter types. It becomes a delegate where it's written."),
            new QuizQuestion(
                "What type is name in this lambda?",
                "Func<string, int> letters = name => name.Length;",
                ["string, because the Func's first type argument is string", "int, because the Func gives back an int", "var", "It has no type"],
                0,
                "A Func's type arguments are its parameters, then its return type. So name is a string, and name.Length, an int, is given back."),
            new QuizQuestion(
                "Which lambda fits a Func<int, int, int>?",
                null,
                ["(gold, bonus) => gold + bonus", "gold => gold + 1", "() => 3", "gold, bonus => gold + bonus"],
                0,
                "A Func<int, int, int> takes two ints, so the lambda needs two parameters, in brackets with a comma."),
            new QuizQuestion(
                "What's wrong with this line?",
                "int damage = power => power + 2;",
                ["An int can't hold a method: CS1660. A lambda needs a delegate type, such as Func<int, int>", "power needs a type", "The lambda needs a return", "Nothing: damage is 2"],
                0,
                "A lambda is a method, and only a delegate can hold a method. With nothing to turn it into, C# can't make it into an int."),
            new QuizQuestion(
                "How do you write a lambda that takes no parameters and gives back 6?",
                null,
                ["() => 6", "=> 6", "x => 6", "6 =>"],
                0,
                "No parameters still needs the brackets, empty. x => 6 takes one parameter and ignores it, so it would fit a Func<int, int>, not a Func<int>."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.1.c1", "What is a lambda expression?", "A method with no name, written where it's needed: its parameters, =>, and a body, such as power => power + 2."),
            new RecapCard("3.6.1.c2", "How does a one-line lambda give back a value?", "The expression after the arrow is what it gives back, with no return, as in a method written with =>."),
            new RecapCard("3.6.1.c3", "Where do a lambda's types come from?", "From the delegate type it becomes. In Func<int, int> f = power => power + 2;, power is an int and the result must be an int."),
            new RecapCard("3.6.1.c4", "How do you write no parameters, one, and two?", "() => 6, power => power + 2, and (price, count) => price * count."),
        ],
    };

    private static LessonContent LambdasWithSortFindAndRemoveAll() => new()
    {
        LessonId = "3.6.2",
        Concept = """
            Lesson 3.6.1 kept its lambdas in variables. Most lambdas never get a variable at all: they're written straight inside the brackets of a method call, as the argument. That's where they shine.

            In lesson 3.5.5, removing the fallen foes took a named predicate, written at the bottom of the file:

            ```
            foes.RemoveAll(IsDown);

            bool IsDown(Foe foe) => foe.Health <= 0;
            ```

            With a lambda, the rule goes right into the call:

            ```
            foes.RemoveAll(foe => foe.Health <= 0);
            ```

            Read it aloud: remove all foes where the foe's health is 0 or less. Everything you need to know is on one line, where it's used.

            **Why you'd want it.** A game asks its lists questions all the time. Which foes are still standing? What's the first potion under 10 gold? Who's highest level? Each question is one short rule, used once. As named methods, the rules pile up at the bottom of the file, far from the questions they answer. As lambdas, each rule sits inside its question.

            Think of asking a shopkeeper for something. You could write the rule in a ledger and say "follow rule 7", but for a one-off request you just say it: "anything under 10 gold, please".

            **How C# knows the types.** On a List<Foe>, RemoveAll takes a Predicate<Foe> (lesson 3.5.5). So C# knows the lambda takes a Foe and gives back a bool: `foe` is a Foe, and `foe.Health <= 0` must be a bool. You never write a type.

            **The searches of lesson 3.5.5, with lambdas:**

            ```
            List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

            int fallen = foes.RemoveAll(foe => foe.Health <= 0);
            Foe? strong = foes.Find(foe => foe.Health >= 20);
            bool anyWolves = foes.Exists(foe => foe.Name == "Wolf");

            Console.WriteLine($"{fallen} fell. First strong foe: {strong?.Name ?? "none"}. Wolves: {anyWolves}");

            record Foe(string Name, int Health);
            ```

            ```text
            2 fell. First strong foe: Bear. Wolves: True
            ```

            Each lambda is a predicate: a Foe in, a bool out. FindAll, FindIndex and TrueForAll take one too.

            **Sorting with a lambda.** Sort takes a Comparison<T> (lesson 3.5.3): two items in, an int out, negative when the first should come first. A lambda with two parameters fits:

            ```
            party.Sort((a, b) => a.Level.CompareTo(b.Level));
            ```

            That puts the lowest level first. For the highest first, swap a and b on the right: `(a, b) => b.Level.CompareTo(a.Level)`. For names from A to Z: `(a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal)`.

            **ForEach with a lambda.** ForEach takes an Action<T> (lesson 3.5.4): `party.ForEach(hero => Console.WriteLine(hero.Name));` prints every hero's name.

            **Naming the parameter.** Name it for one item: `foe`, `hero`, `price`. For Sort, `a` and `b` are the usual names: the first item and the second. Many programmers use a single letter in short lambdas, such as `f` for a foe. That's fine once you're used to it, but a word is easier to read while you're learning.

            **Lambda or named method?** Use a lambda when the rule is short and used once. Use a named method when it's long, when it's needed in several places, or when a good name explains what it means: `foes.RemoveAll(IsDown)` can say more than a lambda whose meaning you have to work out.

            **The rules:**

            1. Write the lambda inside the brackets of the call, where the method group used to go.
            2. C# works out its types from the method's delegate parameter: Find, FindAll, FindIndex, Exists, TrueForAll and RemoveAll want a predicate, Sort a Comparison, and ForEach an Action.
            3. Name the parameter for one item, or a and b for Sort.
            4. Short and used once: a lambda. Long, used again, or worth a name: a named method.

            **Common mistakes:**

            - Leaving out the parameter: `foes.RemoveAll(foe.Health <= 0)` is **CS0103**, The name 'foe' does not exist in the current context. `foe =>` is what brings the name in.
            - A body that doesn't answer the question: `foes.Find(foe => foe.Name)` gives back a string where a predicate must give back a bool, which is **CS0029**, Cannot implicitly convert type 'string' to 'bool'.
            - Sorting by one key when items can tie. Sort doesn't promise to keep tied items in the order they started in (lesson 3.1.6), so add a tie-breaker when the order matters. Lesson 3.6.3 shows a longer lambda that does.
            """,
        UnderTheHood = """
            **Worked out from the call.** For `foes.Find(foe => ...)`, C# first sees that foes is a List<Foe>, so Find wants a Predicate<Foe>, so foe is a Foe. That's type inference (lesson 1.11.2) at work again, one step at a time.

            **How C# picks a Sort.** List<T> has four Sorts: one that takes nothing, one that takes an IComparer<T>, one that takes a Comparison<T>, and one that sorts part of the list. A lambda can only become a delegate, and only one of the four takes a delegate, so C# picks that one.

            **A method all the same.** Each lambda here becomes a hidden method and a delegate, exactly as in lesson 3.6.1. Find can't tell whether it was handed IsStrong or `foe => foe.Health >= 20`: either way, it gets a Predicate<Foe> and calls it on each foe in turn.

            **Your own methods too.** Lambdas work with any method that takes a delegate, including your own. Lesson 3.5.6's `Count(rolls, IsHigh)` takes `Count(rolls, roll => roll >= 8)` just as happily. When the method is generic, C# works out T from the other arguments first, and then uses it for the lambda's parameter.

            **CompareTo, not subtraction.** You'll see `(a, b) => a.Level - b.Level` in some code. It works for small numbers, but with very large or very negative ones the subtraction can overflow (lesson 1.10.7) and give an answer with the wrong sign. CompareTo always gets the sign right.
            """,
        Examples =
        [
            new WorkedExample(
                "Clearing the battlefield",
                """
                List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                int fallen = foes.RemoveAll(foe => foe.Health <= 0);
                Console.WriteLine($"{fallen} fell.");

                foes.ForEach(foe => Console.WriteLine($"{foe.Name} still stands with {foe.Health} health."));

                record Foe(string Name, int Health);
                """,
                """
                This prints:

                ```text
                2 fell.
                Wolf still stands with 12 health.
                Bear still stands with 30 health.
                ```

                RemoveAll calls the lambda on every foe, removes the two whose health is 0 or less, and gives back 2. ForEach then calls its own lambda once for each foe left. That lambda gives back nothing, so it fits ForEach's Action<Foe>: it just prints a line.

                **Try this:** change the first lambda to remove every foe below 20 health, and see who's left.
                """),
            new WorkedExample(
                "Three orders for one party",
                """
                List<Hero> party = [new Hero("Cole", 5, 40), new Hero("Ayla", 7, 90), new Hero("Bram", 3, 15)];

                party.Sort((a, b) => a.Level.CompareTo(b.Level));
                Console.WriteLine($"By level: {Names(party)}");

                party.Sort((a, b) => b.Gold.CompareTo(a.Gold));
                Console.WriteLine($"Richest first: {Names(party)}");

                party.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));
                Console.WriteLine($"A to Z: {Names(party)}");

                string Names(List<Hero> heroes)
                {
                    List<string> names = [];
                    foreach (Hero hero in heroes)
                    {
                        names.Add(hero.Name);
                    }

                    return string.Join(", ", names);
                }

                record Hero(string Name, int Level, int Gold);
                """,
                """
                This prints:

                ```text
                By level: Bram, Cole, Ayla
                Richest first: Ayla, Cole, Bram
                A to Z: Ayla, Bram, Cole
                ```

                Three sorts, three lambdas, and no comparer classes or named methods. Each lambda takes two heroes and gives back an int, which fits Comparison<Hero>. The second swaps a and b on the right of the arrow, so the most gold comes first. The third compares names with StringComparison.Ordinal, so the order is the same on every device (lesson 3.1.6).

                **Try this:** add a fourth sort that puts the lowest gold first.
                """),
            new WorkedExample(
                "Questions for the shop",
                """
                List<Item> shop = [new Item("Torch", 2), new Item("Rope", 5), new Item("Lantern", 12), new Item("Potion", 8)];

                Item? cheap = shop.Find(item => item.Price < 3);
                int lanternAt = shop.FindIndex(item => item.Name == "Lantern");
                List<Item> affordable = shop.FindAll(item => item.Price <= 8);
                bool allPriced = shop.TrueForAll(item => item.Price > 0);

                Console.WriteLine($"Under 3 gold: {cheap?.Name ?? "none"}");
                Console.WriteLine($"The lantern is at index {lanternAt}");
                Console.WriteLine($"Up to 8 gold: {affordable.Count} items");
                Console.WriteLine($"Every item has a price: {allPriced}");

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                Under 3 gold: Torch
                The lantern is at index 2
                Up to 8 gold: 3 items
                Every item has a price: True
                ```

                Four questions, each with its rule written inside the call. Find gives back the first match or null, so its answer is an `Item?`. FindIndex gives back the Lantern's index, 2. FindAll gives back a new list of the Torch, the Rope and the Potion. TrueForAll checks every item and finds none at 0 gold.

                **Try this:** use Exists to ask whether anything costs more than 10 gold.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> rolls = [4, 9, 2, 11, 6];
                int removed = rolls.RemoveAll(roll => roll < 5);
                Console.WriteLine($"{removed} {rolls.Count}");
                """,
                "What does this print?",
                ["2 3", "3 2", "2 5", "3 3"],
                0,
                "The lambda says true for 4 and 2, so RemoveAll removes those two and gives back 2. Three rolls are left: 9, 11 and 6."),
            new PredictQuestion(
                """
                List<string> names = ["Cole", "Ayla", "Bram"];
                names.Sort((a, b) => string.Compare(b, a, StringComparison.Ordinal));
                Console.WriteLine(string.Join(", ", names));
                """,
                "What does this print?",
                ["Cole, Bram, Ayla", "Ayla, Bram, Cole", "Cole, Ayla, Bram", "Bram, Ayla, Cole"],
                0,
                "The lambda compares b with a, the other way round, so the order is Z to A."),
            new PredictQuestion(
                """
                List<int> prices = [12, 5, 30];
                int found = prices.Find(price => price > 50);
                Console.WriteLine(found);
                """,
                "What does this print?",
                ["0", "-1", "Nothing: an empty line", "It stops with an exception"],
                0,
                "No price is over 50, so Find gives back the default for an int, which is 0 (lesson 3.5.5). A lambda doesn't change what Find does when nothing matches."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap the method for a lambda",
                Prompt = """
                    This program removes the fallen foes with a named predicate. Write the rule as a lambda inside the call to RemoveAll instead, and delete IsDown. It should still print:

                    ```text
                    2 fell, 2 left.
                    ```
                    """,
                StarterCode = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                    int fallen = foes.RemoveAll(IsDown);
                    Console.WriteLine($"{fallen} fell, {foes.Count} left.");

                    bool IsDown(Foe foe) => foe.Health <= 0;

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "2 fell, 2 left.",
                MustContain = [".RemoveAll(", "=>"],
                MustNotContain = ["IsDown", "2 fell"],
                Hint = "The method's parameter and body become the lambda: foe => foe.Health <= 0, written where IsDown was.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                    int fallen = foes.RemoveAll(foe => foe.Health <= 0);
                    Console.WriteLine($"{fallen} fell, {foes.Count} left.");

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Lowest level first",
                Prompt = """
                    Write a record `Hero(string Name, int Level)` and a party of Cole (level 5), Ayla (level 7) and Bram (level 3). Sort the party with a lambda, lowest level first, then print each hero with ForEach and a lambda:

                    ```text
                    Bram, level 3
                    Cole, level 5
                    Ayla, level 7
                    ```
                    """,
                ExpectedOutput = "Bram, level 3\nCole, level 5\nAyla, level 7",
                MustContain = [".Sort((", ".ForEach(", "CompareTo("],
                MustNotContain = ["Bram, level 3", "int ByLevel("],
                Hint = "Sort's lambda takes two heroes, a and b, and gives back a.Level.CompareTo(b.Level). ForEach's lambda takes one hero and prints it.",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];

                    party.Sort((a, b) => a.Level.CompareTo(b.Level));
                    party.ForEach(hero => Console.WriteLine($"{hero.Name}, level {hero.Level}"));

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Questions for the shop",
                Prompt = """
                    Write a record `Item(string Name, int Price)` and a shop list of a Torch (2 gold), Rope (5), a Lantern (12) and a Shield (40). Using a lambda in each call, ask Find for the first item over 10 gold, FindIndex for where the Rope is, and Exists whether anything costs over 100 gold:

                    ```text
                    First over 10 gold: Lantern
                    Rope is at index 1
                    Anything over 100 gold: False
                    ```
                    """,
                ExpectedOutput = "First over 10 gold: Lantern\nRope is at index 1\nAnything over 100 gold: False",
                MustContain = [".Find(", ".FindIndex(", ".Exists(", "=>"],
                MustNotContain = ["First over 10 gold: Lantern", "index 1", "False"],
                Hint = "Each lambda takes an item and gives back a bool. Find's answer is an Item?, so print its Name with ?. and ??.",
                Solution = """
                    List<Item> shop = [new Item("Torch", 2), new Item("Rope", 5), new Item("Lantern", 12), new Item("Shield", 40)];

                    Item? pricey = shop.Find(item => item.Price > 10);
                    int ropeAt = shop.FindIndex(item => item.Name == "Rope");
                    bool anyHuge = shop.Exists(item => item.Price > 100);

                    Console.WriteLine($"First over 10 gold: {pricey?.Name ?? "none"}");
                    Console.WriteLine($"Rope is at index {ropeAt}");
                    Console.WriteLine($"Anything over 100 gold: {anyHuge}");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Who needs rest?",
                Prompt = """
                    Write a record `Hero(string Name, int Health)` and a party of Ayla (30 health), Bram (8), Cole (25) and Dara (5). Use FindAll with a lambda to find everyone below 10 health, and print their names. Then use TrueForAll with a lambda to ask whether everyone's health is above 0:

                    ```text
                    Needs rest: Bram, Dara
                    Everyone is standing: True
                    ```
                    """,
                ExpectedOutput = "Needs rest: Bram, Dara\nEveryone is standing: True",
                MustContain = [".FindAll(", ".TrueForAll(", "=>"],
                MustNotContain = ["Bram, Dara", "standing: True"],
                Hint = "FindAll gives back a new list of heroes. Collect their names in a List<string> with a foreach, and string.Join them. TrueForAll gives back a bool, which prints as True or False.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 30), new Hero("Bram", 8), new Hero("Cole", 25), new Hero("Dara", 5)];

                    List<Hero> tired = party.FindAll(hero => hero.Health < 10);
                    List<string> names = [];
                    foreach (Hero hero in tired)
                    {
                        names.Add(hero.Name);
                    }

                    Console.WriteLine($"Needs rest: {string.Join(", ", names)}");
                    Console.WriteLine($"Everyone is standing: {party.TrueForAll(hero => hero.Health > 0)}");

                    record Hero(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Three orders, no methods",
                Prompt = """
                    This program sorts a party with two named methods. Replace each with a lambda inside the call to Sort, and delete ByLevel and ByGold. Then add the third order where the comment is: names from A to Z, with StringComparison.Ordinal. It should print:

                    ```text
                    By level: Bram, Cole, Ayla
                    Richest first: Ayla, Cole, Bram
                    A to Z: Ayla, Bram, Cole
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Cole", 5, 40), new Hero("Ayla", 7, 90), new Hero("Bram", 3, 15)];

                    party.Sort(ByLevel);
                    Console.WriteLine($"By level: {Names(party)}");

                    party.Sort(ByGold);
                    Console.WriteLine($"Richest first: {Names(party)}");

                    // Add the third order here: names from A to Z.

                    int ByLevel(Hero a, Hero b) => a.Level.CompareTo(b.Level);
                    int ByGold(Hero a, Hero b) => b.Gold.CompareTo(a.Gold);

                    string Names(List<Hero> heroes)
                    {
                        List<string> names = [];
                        foreach (Hero hero in heroes)
                        {
                            names.Add(hero.Name);
                        }

                        return string.Join(", ", names);
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
                ExpectedOutput = "By level: Bram, Cole, Ayla\nRichest first: Ayla, Cole, Bram\nA to Z: Ayla, Bram, Cole",
                MustContain = ["StringComparison.Ordinal", ".Sort((", "=>"],
                MustNotContain = ["ByLevel", "ByGold", "A to Z: Ayla"],
                Hint = "Each method's parameters and body become a lambda with two parameters: (a, b) => a.Level.CompareTo(b.Level). For names, the body is string.Compare(a.Name, b.Name, StringComparison.Ordinal).",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5, 40), new Hero("Ayla", 7, 90), new Hero("Bram", 3, 15)];

                    party.Sort((a, b) => a.Level.CompareTo(b.Level));
                    Console.WriteLine($"By level: {Names(party)}");

                    party.Sort((a, b) => b.Gold.CompareTo(a.Gold));
                    Console.WriteLine($"Richest first: {Names(party)}");

                    party.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));
                    Console.WriteLine($"A to Z: {Names(party)}");

                    string Names(List<Hero> heroes)
                    {
                        List<string> names = [];
                        foreach (Hero hero in heroes)
                        {
                            names.Add(hero.Name);
                        }

                        return string.Join(", ", names);
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: after the battle",
                Prompt = """
                    Without looking back, write a record `Foe(string Name, int Health)` and a list of a Rat (0 health), a Wolf (12), a Bandit (0), a Bear (30) and a Boar (7). With a lambda in each call: remove the fallen with RemoveAll and print how many fell, sort the rest weakest first with Sort, and print them with ForEach:

                    ```text
                    2 fell.
                    Boar: 7
                    Wolf: 12
                    Bear: 30
                    ```
                    """,
                ExpectedOutput = "2 fell.\nBoar: 7\nWolf: 12\nBear: 30",
                MustContain = [".RemoveAll(", ".Sort((", ".ForEach(", "=>"],
                MustNotContain = ["2 fell", "Boar: 7", "bool IsDown("],
                Hint = "RemoveAll's lambda takes one foe and gives back a bool. Sort's takes two foes and gives back a.Health.CompareTo(b.Health). ForEach's takes one foe and prints it.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30), new Foe("Boar", 7)];

                    int fallen = foes.RemoveAll(foe => foe.Health <= 0);
                    Console.WriteLine($"{fallen} fell.");

                    foes.Sort((a, b) => a.Health.CompareTo(b.Health));
                    foes.ForEach(foe => Console.WriteLine($"{foe.Name}: {foe.Health}"));

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Your own method, a lambda's way",
                Prompt = """
                    Write a method `int Count(List<int> numbers, Predicate<int> test)` that counts the numbers the test says true to, as in lesson 3.5.6. Then call it three times on the rolls 3, 8, 6, 12, 7 and 1, each time with a lambda: one for rolls of 8 or more, one for even rolls and one for ones:

                    ```text
                    High rolls: 2
                    Even rolls: 3
                    Ones: 1
                    ```
                    """,
                ExpectedOutput = "High rolls: 2\nEven rolls: 3\nOnes: 1",
                MustContain = ["Predicate<int> test", "test(", "Count(rolls, "],
                MustNotContain = ["bool Is", "High rolls: 2"],
                Hint = "Count is the same as lesson 3.5.6's. Only the calls change: Count(rolls, roll => roll >= 8). C# knows from Predicate<int> that roll is an int.",
                Solution = """
                    List<int> rolls = [3, 8, 6, 12, 7, 1];

                    Console.WriteLine($"High rolls: {Count(rolls, roll => roll >= 8)}");
                    Console.WriteLine($"Even rolls: {Count(rolls, roll => roll % 2 == 0)}");
                    Console.WriteLine($"Ones: {Count(rolls, roll => roll == 1)}");

                    int Count(List<int> numbers, Predicate<int> test)
                    {
                        int count = 0;
                        foreach (int number in numbers)
                        {
                            if (test(number))
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot sorter",
                Prompt = """
                    Write a record `Item(string Name, string Rarity, int Price)` and a bag holding, in this order: a Broken cup (Common, 0 gold), a Wolf pelt (Common, 4), a Silver ring (Rare, 25), a Bent nail (Common, 0), an Iron dagger (Uncommon, 12), a Bone charm (Uncommon, 12) and a Moonstone (Rare, 25). With a lambda in every call:

                    1. Throw away the junk, worth 0 gold, with RemoveAll, and say how many pieces went.
                    2. Sort the rest by price, highest first, and items at the same price by name, A to Z, with StringComparison.Ordinal.
                    3. Print every item with ForEach.
                    4. Use Find for the first Rare item, and Exists to ask whether there's anything Epic.

                    ```text
                    Threw away 2 pieces of junk.
                    Moonstone (Rare): 25 gold
                    Silver ring (Rare): 25 gold
                    Bone charm (Uncommon): 12 gold
                    Iron dagger (Uncommon): 12 gold
                    Wolf pelt (Common): 4 gold
                    First rare: Moonstone
                    Any epic: False
                    ```
                    """,
                ExpectedOutput = "Threw away 2 pieces of junk.\nMoonstone (Rare): 25 gold\nSilver ring (Rare): 25 gold\nBone charm (Uncommon): 12 gold\nIron dagger (Uncommon): 12 gold\nWolf pelt (Common): 4 gold\nFirst rare: Moonstone\nAny epic: False",
                MustContain = [".RemoveAll(", ".Sort((", ".ForEach(", ".Find(", ".Exists(", "StringComparison.Ordinal"],
                MustNotContain = ["Threw away 2", "First rare: Moonstone"],
                Hint = "Sort's lambda can still be one expression, with the conditional operator: if the prices differ, compare them the other way round; if not, compare the names.",
                Solution = """
                    List<Item> bag =
                    [
                        new Item("Broken cup", "Common", 0),
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Silver ring", "Rare", 25),
                        new Item("Bent nail", "Common", 0),
                        new Item("Iron dagger", "Uncommon", 12),
                        new Item("Bone charm", "Uncommon", 12),
                        new Item("Moonstone", "Rare", 25)
                    ];

                    int junk = bag.RemoveAll(item => item.Price == 0);
                    Console.WriteLine($"Threw away {junk} pieces of junk.");

                    bag.Sort((a, b) => a.Price != b.Price ? b.Price.CompareTo(a.Price) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));
                    bag.ForEach(item => Console.WriteLine($"{item.Name} ({item.Rarity}): {item.Price} gold"));

                    Item? rare = bag.Find(item => item.Rarity == "Rare");
                    Console.WriteLine($"First rare: {rare?.Name ?? "none"}");
                    Console.WriteLine($"Any epic: {bag.Exists(item => item.Rarity == "Epic")}");

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.2.d1",
                Prompt = """
                    This program should print `2 fell, 2 left.`, but it doesn't compile: error **CS0103**, The name 'foe' does not exist in the current context. Fix the call to RemoveAll.
                    """,
                BrokenCode = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                    int fallen = foes.RemoveAll(foe.Health <= 0);
                    Console.WriteLine($"{fallen} fell, {foes.Count} left.");

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "2 fell, 2 left.",
                Hint = "RemoveAll needs a method, not a bool. A lambda's parameter, before the arrow, is what brings the name foe in.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                    int fallen = foes.RemoveAll(foe => foe.Health <= 0);
                    Console.WriteLine($"{fallen} fell, {foes.Count} left.");

                    record Foe(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.2.d2",
                Prompt = """
                    This program should print the party highest level first, `Ayla, Cole, Bram`, but it prints `Bram, Cole, Ayla`. Fix the lambda.
                    """,
                BrokenCode = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
                    party.Sort((a, b) => a.Level.CompareTo(b.Level));

                    List<string> names = [];
                    foreach (Hero hero in party)
                    {
                        names.Add(hero.Name);
                    }

                    Console.WriteLine(string.Join(", ", names));

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = "Ayla, Cole, Bram",
                Hint = "a.Level.CompareTo(b.Level) is negative when a is lower, so the lowest comes first. Comparing the other way round turns the order over.",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
                    party.Sort((a, b) => b.Level.CompareTo(a.Level));

                    List<string> names = [];
                    foreach (Hero hero in party)
                    {
                        names.Add(hero.Name);
                    }

                    Console.WriteLine(string.Join(", ", names));

                    record Hero(string Name, int Level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which line removes every foe whose health is 0 or less?",
                null,
                ["foes.RemoveAll(foe => foe.Health <= 0);", "foes.RemoveAll(foe.Health <= 0);", "foes.RemoveAll(foe => foe.Health > 0);", "foes.RemoveAll(Foe foe => foe.Health <= 0);"],
                0,
                "The lambda needs its parameter before the arrow, with no type needed, and must say true for the foes to remove."),
            new QuizQuestion(
                "How does C# know that foe is a Foe here?",
                "Foe? strong = foes.Find(foe => foe.Health >= 20);",
                ["foes is a List<Foe>, so Find wants a Predicate<Foe>, whose parameter is a Foe", "From the name foe", "It looks at the first item in the list", "It doesn't: foe is an object"],
                0,
                "C# works from the call: the list's type gives Find's delegate type, and the delegate type gives the lambda's parameter type."),
            new QuizQuestion(
                "Which line sorts heroes highest level first?",
                null,
                ["party.Sort((a, b) => b.Level.CompareTo(a.Level));", "party.Sort((a, b) => a.Level.CompareTo(b.Level));", "party.Sort(hero => hero.Level);", "party.Sort((a, b) => a.Level > b.Level);"],
                0,
                "Comparing b with a turns the order over. Sort's lambda takes two items and must give back an int, not a bool or a level."),
            new QuizQuestion(
                "When is a named method better than a lambda?",
                null,
                ["When the rule is long, used in several places, or its name explains what it means", "Never: lambdas are always better", "Whenever the list has more than ten items", "Only when sorting"],
                0,
                "Lambdas suit short rules used once. A rule that's long, shared, or worth naming reads better as a method."),
            new QuizQuestion(
                "What does ForEach want here?",
                "party.ForEach(hero => Console.WriteLine(hero.Name));",
                ["An Action<Hero>: a hero in, nothing back", "A Predicate<Hero>", "A Func<Hero, string>", "A Comparison<Hero>"],
                0,
                "ForEach does something with each item and expects nothing back, so its delegate type is an Action<T>."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.2.c1", "How do you hand Find a rule without writing a named method?", "Write a lambda in the brackets: foes.Find(foe => foe.Health >= 20). C# works out from the list that foe is a Foe."),
            new RecapCard("3.6.2.c2", "What does Sort's lambda take and give back?", "Two items, and an int that's negative when the first comes first. (a, b) => a.Level.CompareTo(b.Level) sorts lowest first."),
            new RecapCard("3.6.2.c3", "Lambda or named method?", "A lambda for a short rule used once. A named method for a long or shared rule, or one whose name explains it."),
        ],
    };

    private static LessonContent LongerLambdas() => new()
    {
        LessonId = "3.6.3",
        Concept = """
            Every lambda so far has had one expression after its arrow. Those are **expression lambdas**: the value of that one expression is what they give back. Some rules need more than one expression: a few steps, a variable, an if. A **statement lambda** is a lambda whose body is a block of statements in braces. It uses return to give a value back.

            **Why you'd want it.** Armour takes 4 off every hit, but a hit always does at least 1 damage. That's two steps and a choice. A sort that compares levels and then, for a tie, names, is two steps too. Rules like these don't fit after an arrow on one line, but they're still too small and too local to deserve a name.

            Think of a note pinned to a door. Usually it's one line: "back in five minutes". Sometimes it needs a few: "if it's raining, the key is under the mat; otherwise, ask next door". It's still a note on the door, not a chapter in a book.

            **The smallest statement lambda:**

            ```
            Func<int, int> armoured = damage =>
            {
                int blocked = damage - 4;
                if (blocked < 1)
                {
                    return 1;
                }

                return blocked;
            };

            Console.WriteLine(armoured(10));
            Console.WriteLine(armoured(3));
            ```

            ```text
            6
            1
            ```

            **Piece by piece:**

            - After the arrow comes a block in braces, like a method's body. It can hold as many statements as it needs.
            - Inside, it's ordinary code: variables, ifs, loops, calls.
            - `return` gives a value back, as in a method (lesson 1.7.5). In a Func's lambda, every path through the block must reach a return with a value.
            - `blocked` belongs to the lambda. It's made fresh on every call, and nothing outside the lambda can use it.
            - The block ends with `}`, and then the statement that holds the lambda ends with `;`. That `};` is easy to forget.

            **For an Action.** An Action's lambda has no value to give back, so its block just does its steps. A `return;` on its own ends it early, as in a void method:

            ```
            party.ForEach(hero =>
            {
                Console.WriteLine(hero.Name);
                if (hero.Health == 0)
                {
                    return;
                }

                Console.WriteLine($"  Health: {hero.Health}");
            });
            ```

            The `return;` ends that one call, for that one hero. ForEach carries on with the next.

            **Laying it out.** Put the opening brace on the line after the arrow, lined up with the start of the statement, and indent the body inside it, as you would a method's body. When the lambda is an argument, the call's closing bracket comes after the closing brace: `});`.

            **Keep them short.** A statement lambda is still a method with no name. If it grows past a few lines, or the same rule is needed in two places, give it a name: a named method is easier to read, test and reuse. And if the rule fits in one expression, write an expression lambda instead: `damage => Math.Max(1, damage - 4)` does the same job as the first example.

            **The rules:**

            1. A statement lambda's body is a block in braces after the arrow.
            2. In a Func's lambda, `return` gives the value back, and every path must reach one.
            3. In an Action's lambda, there's no value to give back. `return;` ends the call early.
            4. Variables declared in the block belong to the lambda, and are new on every call.
            5. If the rule fits in one expression, use an expression lambda.

            **Common mistakes:**

            - A path with no return: a Func's block that returns only inside an if is **CS1643**, Not all code paths return a value in lambda expression of type 'Func<int, int>'.
            - Giving back a value from an Action's lambda: `return line.Length;` in an Action<string> is **CS8030**, Anonymous function converted to a void returning delegate cannot return a value.
            - Forgetting the `;` after the closing brace: **CS1002**, ; expected.
            - Using the lambda's own variable outside it: **CS0103**, as for any variable outside its block (lesson 1.13.7).
            """,
        UnderTheHood = """
            **Same method underneath.** The compiler turns a statement lambda into a hidden method in exactly the same way as an expression lambda. In fact, `power => power + 2` is shorthand for `power => { return power + 2; }`: the compiler treats them the same.

            **return leaves the lambda, not the method around it.** A return inside a lambda ends that call of the lambda, and the code that called it carries on. It never ends the method the lambda was written in. In the same way, break and continue inside a lambda can only reach a loop that's also inside the lambda.

            **Not an iterator.** A lambda can't use `yield return` (lesson 3.4.4): that's **CS1621**, The yield statement cannot be used inside an anonymous method or lambda expression. Write a local function or a method when you need an iterator.

            **The older way: anonymous methods.** Before lambdas, C# 2, in 2005, had anonymous methods, written with the delegate keyword and the types in full:

            ```
            Func<int, int> armoured = delegate (int damage) { return Math.Max(1, damage - 4); };
            ```

            That does the same job as a statement lambda. Lambdas replaced them in C# 3, but you'll still meet them in older code.
            """,
        Words =
        [
            new GlossaryWord("expression lambda", "A lambda whose body is one expression after the =>, such as power => power + 2. Its value is given back without return."),
        ],
        Examples =
        [
            new WorkedExample(
                "Armour, in a block",
                """
                Func<int, int> armoured = damage =>
                {
                    int blocked = damage - 4;
                    if (blocked < 1)
                    {
                        return 1;
                    }

                    return blocked;
                };

                Console.WriteLine($"A hit of 10 does {armoured(10)}.");
                Console.WriteLine($"A hit of 3 does {armoured(3)}.");
                """,
                """
                This prints:

                ```text
                A hit of 10 does 6.
                A hit of 3 does 1.
                ```

                The lambda's body is a block. It works out what gets past the armour, and if that's less than 1, it gives back 1; otherwise it gives back what got through. For 10, that's 6. For 3, it would be -1, so the first return gives back 1. Note the `};` after the block: the brace closes the lambda, and the semicolon ends the statement.

                **Try this:** rewrite it as an expression lambda with `Math.Max(1, damage - 4)`. The output stays the same.
                """),
            new WorkedExample(
                "Two lines for every hero",
                """
                List<Hero> party = [new Hero("Ayla", 30, 40), new Hero("Bram", 8, 35)];

                party.ForEach(hero =>
                {
                    Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaxHealth}");
                    if (hero.Health * 4 < hero.MaxHealth)
                    {
                        Console.WriteLine("  Badly hurt!");
                        return;
                    }

                    Console.WriteLine("  Ready.");
                });

                record Hero(string Name, int Health, int MaxHealth);
                """,
                """
                This prints:

                ```text
                Ayla: 30/40
                  Ready.
                Bram: 8/35
                  Badly hurt!
                ```

                ForEach's lambda is an Action<Hero>, written as a block. For each hero, it prints the health, then checks whether it's below a quarter of the maximum. Bram's is (8 × 4 is 32, less than 35), so the lambda prints a warning and returns early, before `Ready.`. The return ends only that call: if there were a third hero, ForEach would carry on with them.

                **Try this:** give Ayla 9 health and run it again.
                """),
            new WorkedExample(
                "A sort with a tie-breaker",
                """
                List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 5), new Hero("Dara", 7)];

                party.Sort((a, b) =>
                {
                    int byLevel = b.Level.CompareTo(a.Level);
                    if (byLevel != 0)
                    {
                        return byLevel;
                    }

                    return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
                });

                party.ForEach(hero => Console.WriteLine($"{hero.Name}, level {hero.Level}"));

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                Ayla, level 7
                Dara, level 7
                Bram, level 5
                Cole, level 5
                ```

                The same steps as a comparer's Compare in lesson 3.1.6: compare the most important key first, highest level first here, and only if that's a tie, compare names. As a lambda, it's written right inside the call to Sort, so the order is on the page where the sorting happens. The closing `});` ends the block, then the call, then the statement.

                **Try this:** change the tie-breaker so names at the same level go from Z to A.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int> bonus = level =>
                {
                    if (level >= 10)
                    {
                        return 5;
                    }

                    return 1;
                };

                Console.WriteLine(bonus(12) + bonus(3));
                """,
                "What does this print?",
                ["6", "10", "2", "It doesn't compile: a lambda can't have two returns"],
                0,
                "bonus(12) reaches the first return and gives back 5. bonus(3) skips the if and gives back 1. 5 + 1 is 6. A lambda can have as many returns as a method."),
            new PredictQuestion(
                """
                List<int> rolls = [3, 0, 5];
                rolls.ForEach(roll =>
                {
                    if (roll == 0)
                    {
                        return;
                    }

                    Console.WriteLine(roll);
                });
                Console.WriteLine("Done");
                """,
                "What does this print?",
                ["3, 5 and Done, on three lines", "3, and nothing else", "3 and Done", "3, 0, 5 and Done"],
                0,
                "The return ends only that one call of the lambda, for the 0. ForEach carries on with 5, and then the program carries on to Done."),
            new PredictQuestion(
                """
                Func<int, int> armoured = damage =>
                {
                    if (damage > 4)
                    {
                        return damage - 4;
                    }
                };
                """,
                "What happens?",
                ["It doesn't compile: CS1643, because a damage of 4 or less reaches the end without a return", "It compiles, and gives back 0 for small hits", "It compiles, and gives back the damage unchanged for small hits", "It stops with an exception for small hits"],
                0,
                "A Func must give back a value on every path. When the if is false, there's no return at all, so the compiler refuses it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Armour as a block",
                Prompt = """
                    Write a program with a `Func<int, int>` called `armoured`, written as a statement lambda: it takes a hit's damage, takes 4 off, and gives back the result, but never less than 1. Use an if and two returns, not Math.Max. Use it in a foreach loop over the hits 10, 5 and 2:

                    ```text
                    A hit of 10 does 6.
                    A hit of 5 does 1.
                    A hit of 2 does 1.
                    ```
                    """,
                ExpectedOutput = "A hit of 10 does 6.\nA hit of 5 does 1.\nA hit of 2 does 1.",
                MustContain = ["Func<int, int> armoured", "=>", "return"],
                MustNotContain = ["Math.Max", "does 6", "int Armoured("],
                Hint = "After the arrow, open a block with {. Work out damage - 4 into a variable, return 1 if it's below 1, and return it otherwise. End with };.",
                Solution = """
                    Func<int, int> armoured = damage =>
                    {
                        int blocked = damage - 4;
                        if (blocked < 1)
                        {
                            return 1;
                        }

                        return blocked;
                    };

                    int[] hits = [10, 5, 2];
                    foreach (int hit in hits)
                    {
                        Console.WriteLine($"A hit of {hit} does {armoured(hit)}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Two lines each",
                Prompt = """
                    This program prints each hero's name. Change the lambda into a statement lambda that prints the name and then, on the next line, two spaces and the hero's gold:

                    ```text
                    Ayla
                      Gold: 40
                    Bram
                      Gold: 12
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 40), new Hero("Bram", 12)];

                    party.ForEach(hero => Console.WriteLine(hero.Name));

                    record Hero(string Name, int Gold);
                    """,
                ExpectedOutput = "Ayla\n  Gold: 40\nBram\n  Gold: 12",
                MustContain = [".ForEach(", "});"],
                MustNotContain = ["Gold: 40", "foreach ("],
                Hint = "Replace the one call after the arrow with a block holding two calls. The block's closing brace comes before ForEach's closing bracket: });.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 40), new Hero("Bram", 12)];

                    party.ForEach(hero =>
                    {
                        Console.WriteLine(hero.Name);
                        Console.WriteLine($"  Gold: {hero.Gold}");
                    });

                    record Hero(string Name, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A medal for every score",
                Prompt = """
                    Write a program with a `Func<int, string>` called `medal`, written as a statement lambda with ifs: it gives back `Gold` for a score of 90 or more, `Silver` for 60 or more, and `Bronze` for anything less. Use it on the scores 95, 70 and 40:

                    ```text
                    95: Gold
                    70: Silver
                    40: Bronze
                    ```
                    """,
                ExpectedOutput = "95: Gold\n70: Silver\n40: Bronze",
                MustContain = ["Func<int, string> medal", "return \"Gold\";", "=>"],
                MustNotContain = ["95: Gold", "switch"],
                Hint = "Check the highest bar first: if the score is at least 90, return \"Gold\". Then 60. Whatever is left reaches the last return, \"Bronze\".",
                Solution = """
                    Func<int, string> medal = score =>
                    {
                        if (score >= 90)
                        {
                            return "Gold";
                        }

                        if (score >= 60)
                        {
                            return "Silver";
                        }

                        return "Bronze";
                    };

                    int[] scores = [95, 70, 40];
                    foreach (int result in scores)
                    {
                        Console.WriteLine($"{result}: {medal(result)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "An early return",
                Prompt = """
                    Write a program with an `Action<int>` called `report`, written as a statement lambda. Handed the gold in a purse, it prints `Your purse is empty.` when the gold is 0 and stops there with `return;`. Otherwise it prints `You have N gold.`, and then, if the gold is 100 or more, `  Enough for a horse!` on a line of its own. Call it with 0, 40 and 120:

                    ```text
                    Your purse is empty.
                    You have 40 gold.
                    You have 120 gold.
                      Enough for a horse!
                    ```
                    """,
                ExpectedOutput = "Your purse is empty.\nYou have 40 gold.\nYou have 120 gold.\n  Enough for a horse!",
                MustContain = ["Action<int> report", "return;", "report(0)"],
                MustNotContain = ["You have 40", "void Report("],
                Hint = "An Action's lambda gives nothing back, so its return has no value: return; on its own ends the call early.",
                Solution = """
                    Action<int> report = gold =>
                    {
                        if (gold == 0)
                        {
                            Console.WriteLine("Your purse is empty.");
                            return;
                        }

                        Console.WriteLine($"You have {gold} gold.");
                        if (gold >= 100)
                        {
                            Console.WriteLine("  Enough for a horse!");
                        }
                    };

                    report(0);
                    report(40);
                    report(120);
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One expression is enough",
                Prompt = """
                    Both lambdas in this program are statement lambdas, but each rule fits in one expression. Rewrite both as expression lambdas, with no braces and no return. It should still print:

                    ```text
                    14
                    True
                    False
                    ```
                    """,
                StarterCode = """
                    Func<int, int> doubled = power =>
                    {
                        int result = power * 2;
                        return result;
                    };

                    Func<int, bool> isHeavy = weight =>
                    {
                        if (weight > 20)
                        {
                            return true;
                        }

                        return false;
                    };

                    Console.WriteLine(doubled(7));
                    Console.WriteLine(isHeavy(25));
                    Console.WriteLine(isHeavy(5));
                    """,
                ExpectedOutput = "14\nTrue\nFalse",
                MustContain = ["=> power * 2", "=> weight > 20"],
                MustNotContain = ["return"],
                Hint = "A comparison is already a bool, so there's no need for if, true and false: weight > 20 is the answer.",
                Solution = """
                    Func<int, int> doubled = power => power * 2;
                    Func<int, bool> isHeavy = weight => weight > 20;

                    Console.WriteLine(doubled(7));
                    Console.WriteLine(isHeavy(25));
                    Console.WriteLine(isHeavy(5));
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a sort with a tie-breaker",
                Prompt = """
                    Without looking back, write a record `Hero(string Name, int Level)` and a party of Cole (5), Ayla (7), Bram (5), Dara (7) and Eli (3). Sort it with a statement lambda: highest level first, and heroes at the same level by name, A to Z, with StringComparison.Ordinal. Print the party with ForEach:

                    ```text
                    Ayla, level 7
                    Dara, level 7
                    Bram, level 5
                    Cole, level 5
                    Eli, level 3
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7\nDara, level 7\nBram, level 5\nCole, level 5\nEli, level 3",
                MustContain = [".Sort((", "return", "StringComparison.Ordinal", ".ForEach("],
                MustNotContain = ["Ayla, level 7", "class ByLevel"],
                Hint = "Compare levels the other way round, b with a, into a variable. If it isn't 0, return it. Otherwise return the comparison of the names.",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 5), new Hero("Dara", 7), new Hero("Eli", 3)];

                    party.Sort((a, b) =>
                    {
                        int byLevel = b.Level.CompareTo(a.Level);
                        if (byLevel != 0)
                        {
                            return byLevel;
                        }

                        return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
                    });

                    party.ForEach(hero => Console.WriteLine($"{hero.Name}, level {hero.Level}"));

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The shopkeeper's price",
                Prompt = """
                    Write a record `Item(string Name, int BasePrice, bool Rare)` and a `Func<Item, int>` called `price`, written as a statement lambda. It starts from the base price. A rare item costs half as much again: multiply by 3 and divide by 2, in whole gold. Then anything costing over 50 gold gets 5 gold off. Print the price of a Torch (2, not rare), a Silver ring (30, rare), a Moonstone (40, rare) and Plate armour (80, not rare), with a foreach loop:

                    ```text
                    Torch: 2 gold
                    Silver ring: 45 gold
                    Moonstone: 55 gold
                    Plate armour: 75 gold
                    ```
                    """,
                ExpectedOutput = "Torch: 2 gold\nSilver ring: 45 gold\nMoonstone: 55 gold\nPlate armour: 75 gold",
                MustContain = ["Func<Item, int> price", "return", "foreach ("],
                MustNotContain = ["45 gold", "int Price("],
                Hint = "Keep the price so far in a variable, cost, and change it step by step with two ifs. Return it at the end. The Moonstone goes 40, then 60, then 55.",
                Solution = """
                    Func<Item, int> price = item =>
                    {
                        int cost = item.BasePrice;
                        if (item.Rare)
                        {
                            cost = cost * 3 / 2;
                        }

                        if (cost > 50)
                        {
                            cost -= 5;
                        }

                        return cost;
                    };

                    List<Item> stock = [new Item("Torch", 2, false), new Item("Silver ring", 30, true), new Item("Moonstone", 40, true), new Item("Plate armour", 80, false)];
                    foreach (Item ware in stock)
                    {
                        Console.WriteLine($"{ware.Name}: {price(ware)} gold");
                    }

                    record Item(string Name, int BasePrice, bool Rare);
                    """,
            },
            new Exercise
            {
                Id = "3.6.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Verb, number, consequence",
                Prompt = """
                    A good combat line gives a verb, then a number, then a consequence. Write a record `Attack(string Verb, int Power)` and a `Func<Attack, int, string>` called `resolve`, written as a statement lambda. Handed an attack and the foe's armour, it works out the damage as the power minus the armour, and gives back:

                    - `Your VERB glances off - no damage.` when the damage is 0 or less;
                    - `Your VERB lands - D damage - a crushing blow!` when it's 10 or more;
                    - `Your VERB lands - D damage.` otherwise.

                    Resolve an axe swing (power 16), a jab (3), a thrust (9) and a shield bash (4) against an armour of 4, in that order:

                    ```text
                    Your axe swing lands - 12 damage - a crushing blow!
                    Your jab glances off - no damage.
                    Your thrust lands - 5 damage.
                    Your shield bash glances off - no damage.
                    ```
                    """,
                ExpectedOutput = "Your axe swing lands - 12 damage - a crushing blow!\nYour jab glances off - no damage.\nYour thrust lands - 5 damage.\nYour shield bash glances off - no damage.",
                MustContain = ["Func<Attack, int, string> resolve", "return"],
                MustNotContain = ["12 damage", "string Resolve("],
                Hint = "A Func<Attack, int, string> takes two parameters, so its lambda starts (attack, armour) =>. Work out the damage first, then return the right line for each case, checking 0 or less first.",
                Solution = """
                    Func<Attack, int, string> resolve = (attack, armour) =>
                    {
                        int damage = attack.Power - armour;
                        if (damage <= 0)
                        {
                            return $"Your {attack.Verb} glances off - no damage.";
                        }

                        if (damage >= 10)
                        {
                            return $"Your {attack.Verb} lands - {damage} damage - a crushing blow!";
                        }

                        return $"Your {attack.Verb} lands - {damage} damage.";
                    };

                    List<Attack> attacks = [new Attack("axe swing", 16), new Attack("jab", 3), new Attack("thrust", 9), new Attack("shield bash", 4)];
                    foreach (Attack swing in attacks)
                    {
                        Console.WriteLine(resolve(swing, 4));
                    }

                    record Attack(string Verb, int Power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.3.d1",
                Prompt = """
                    A hit should never do less than 1 damage, so this program should print `6` and then `1`. It doesn't compile: error **CS1643**, Not all code paths return a value in lambda expression of type 'Func<int, int>'. Fix the lambda.
                    """,
                BrokenCode = """
                    Func<int, int> armoured = damage =>
                    {
                        if (damage > 4)
                        {
                            return damage - 4;
                        }
                    };

                    Console.WriteLine(armoured(10));
                    Console.WriteLine(armoured(3));
                    """,
                ExpectedOutput = "6\n1",
                Hint = "Follow the path for a damage of 3: the if is false, and then the block ends. What should it give back there?",
                Solution = """
                    Func<int, int> armoured = damage =>
                    {
                        if (damage > 4)
                        {
                            return damage - 4;
                        }

                        return 1;
                    };

                    Console.WriteLine(armoured(10));
                    Console.WriteLine(armoured(3));
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.3.d2",
                Prompt = """
                    This program should print `TO ARMS!`, but it doesn't compile: error **CS8030**, Anonymous function converted to a void returning delegate cannot return a value. Fix the lambda, not the delegate type.
                    """,
                BrokenCode = """
                    Action<string> shout = line =>
                    {
                        Console.WriteLine(line.ToUpper() + "!");
                        return line.Length;
                    };

                    shout("to arms");
                    """,
                ExpectedOutput = "TO ARMS!",
                Hint = "An Action gives nothing back, so its lambda can't return a value. Nothing uses the length anyway.",
                Solution = """
                    Action<string> shout = line =>
                    {
                        Console.WriteLine(line.ToUpper() + "!");
                    };

                    shout("to arms");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a statement lambda?",
                null,
                ["A lambda whose body is a block of statements in braces, using return to give a value back", "A lambda with no parameters", "A lambda that can only print", "A lambda written on one line"],
                0,
                "A statement lambda has a block after its arrow, like a method's body. An expression lambda has one expression instead."),
            new QuizQuestion(
                "What's missing from this lambda?",
                "Func<int, int> twice = power =>\n{\n    power * 2;\n};",
                ["A return: the block must say return power * 2;", "A semicolon after the arrow", "The parameter's type", "Nothing: it gives back power * 2"],
                0,
                "In a block, nothing is given back unless a return says so. Only an expression lambda gives back its expression without one."),
            new QuizQuestion(
                "In a lambda handed to ForEach, what does return; do?",
                null,
                ["It ends that one call of the lambda, and ForEach carries on with the next item", "It ends the whole program", "It stops ForEach", "It isn't allowed in a lambda"],
                0,
                "A return inside a lambda leaves the lambda, never the code around it. ForEach calls it again for the next item."),
            new QuizQuestion(
                "Which is the better way to write this rule?",
                "Func<int, int> twice = power => { return power * 2; };",
                ["power => power * 2: if it fits in one expression, use an expression lambda", "Keep the block: blocks are always clearer", "A named method", "A static class"],
                0,
                "Both work, but the block adds braces and a return for nothing. Save statement lambdas for rules that need several steps."),
            new QuizQuestion(
                "How does a statement that holds a statement lambda end?",
                "Func<int, int> armoured = damage =>\n{\n    return Math.Max(1, damage - 4);\n}",
                ["With }; : the brace closes the block, and the semicolon ends the statement", "With } alone, like a method", "With ;; after the return", "With ) after the brace"],
                0,
                "The lambda is part of a statement that declares a variable, and every such statement ends with a semicolon. Without it, it's CS1002."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.3.c1", "What is a statement lambda?", "A lambda whose body is a block in braces. In a Func's lambda, return gives the value back, and every path must reach one."),
            new RecapCard("3.6.3.c2", "What is an expression lambda?", "A lambda with one expression after the arrow, such as power => power * 2. The expression's value is given back without return."),
            new RecapCard("3.6.3.c3", "What does return do inside a lambda?", "It ends that call of the lambda only. The code that called the lambda carries on."),
            new RecapCard("3.6.3.c4", "When should a statement lambda become a named method?", "When it grows past a few lines, or the same rule is needed in more than one place."),
        ],
    };

    private static LessonContent LambdaParametersModifiersAndDefaults() => new()
    {
        LessonId = "3.6.4",
        Concept = """
            So far, every lambda parameter has been just a name, and C# has worked out the rest from the delegate type. A lambda's parameters can say as much as a method's: a type, a modifier such as ref or out (unit 1.13), and a default value. Most lambdas never need any of it. You need it when the delegate type has modifiers or defaults of its own.

            **Why you'd want it.** Reading what the player types is full of "try": try to read a number, a direction, a spell's name. `int.TryParse` (lesson 1.4.8) shows the pattern: a bool back, and what it read handed out through an out parameter. A delegate type for "try to read something" has an out parameter too, and so does every lambda it holds.

            Think of a form at the guild hall. Most boxes just say "name", but some say "in capitals" or "leave blank for none", and whatever goes in follows the box's rules. The delegate type is the form; the lambda fills it in.

            **Writing the types.** Put the parameters in brackets, with a type before each one, even if there's only one: `(int power) => power + 2`. With a Func<int, int>, that means exactly the same as `power => power + 2`. Write a type before every parameter, or before none.

            **ref, out and in.** Func and Action can't have parameters like these, so the delegate type is one of your own (lesson 3.5.1). Each of its lambdas then marks the same parameters with the same modifier:

            ```
            TryRead readGold = (text, out value) => int.TryParse(text, out value);

            if (readGold("25", out int gold))
            {
                Console.WriteLine($"You hand over {gold} gold.");
            }

            delegate bool TryRead(string text, out int value);
            ```

            ```text
            You hand over 25 gold.
            ```

            **Piece by piece:**

            - TryRead's second parameter is out, so the lambda's second parameter is marked out too: `out value`.
            - C# still works out the types from TryRead: text is a string, and value is an int.
            - Inside the lambda, value is an out parameter like any other (lesson 1.13.4): it must be given a value before the lambda finishes. Passing it on to int.TryParse does that.
            - The caller uses the delegate like a method with an out parameter: `readGold("25", out int gold)`.

            ref works the same way, and lets the lambda change the caller's variable (lesson 1.13.3). With `delegate void Hurt(ref int health);`, the lambda `(ref health) => health -= 3` takes 3 from whatever variable the caller hands it.

            Before C# 14, a modifier needed the type as well: `(string text, out int value)`. Sharpen uses the latest C#, where `(text, out value)` is enough. You'll meet both.

            **Defaults.** A delegate type of your own can give a parameter a default value, like a method's optional parameter (lesson 1.7.10). Every lambda it holds can then be called without that argument:

            ```
            Strike jab = power => power + 1;
            Strike smash = power => power * 3;

            Console.WriteLine($"{jab()} {smash()} {smash(10)}");

            delegate int Strike(int power = 4);
            ```

            prints `5 12 30`. Neither lambda mentions the 4: a call through a delegate goes through its delegate type, so the type's default is the one that counts.

            A lambda can write a default of its own when its types are written, `(int power = 4) => power * 3`, but through a delegate type it's never used. If it differs from the type's, or the type has none, as with Func and Action, C# warns you: **CS9099**. A lambda's own default comes into its own in the next lesson.

            **Parameters you don't use.** A lambda must take every parameter its delegate type hands it, even ones it ignores. Name them `_`, the discard of lesson 1.12.2: `Func<int, int, int> flatFee = (_, _) => 2;`. A single `_` is an ordinary parameter with that name, kept that way so older code still works.

            **The rules:**

            1. Write a type before every parameter, or before none.
            2. When the delegate type has ref, out or in on a parameter, the lambda's parameter needs the same modifier. Its type can be left to C#.
            3. An out parameter must be given a value before the lambda finishes.
            4. A default on the delegate type works for every lambda it holds. A lambda's own default needs its type written, and isn't used through a delegate type.
            5. Name a parameter you don't use `_`.

            **Common mistakes:**

            - Leaving the modifier off: `TryRead readGold = (text, value) => int.TryParse(text, out value);` is **CS1676**, Parameter 2 must be declared with the 'out' keyword.
            - A modifier the delegate type doesn't have: **CS1677**, Parameter 1 should not be declared with the 'ref' keyword.
            - Typing some parameters and not others: `(int price, count) => price * count` is **CS0748**, Inconsistent lambda parameter usage; parameter types must be all explicit or all implicit.
            - A default with no type: `(power = 4) => power * 3` is **CS9098**, Implicitly typed lambda parameter 'power' cannot have a default value.
            - Expecting a lambda's default to work through a Func: Func's parameters have no defaults, so a call that leaves the argument out doesn't compile.
            """,
        UnderTheHood = """
            **Why Func can't do it.** A type argument has to be a type, and `ref int` isn't one: ref, out and in say how a value is passed, not what it is. So there's no `Func<ref int, int>`, and a delegate with them needs its own declaration.

            **Defaults are filled in at the call.** When you write `jab()`, the compiler looks at jab's type, finds Strike's default, and writes `jab(4)` for you, just as it does for a method's optional parameters. The lambda never knows the argument was left out. That's why only the delegate type's default can count: the call is checked against the type, not against whichever lambda the variable happens to hold.

            **params too.** A lambda's last parameter can also be params (lesson 1.13.5), with its type written: `(params int[] rolls) => ...`. Like a default, it's only used if the delegate type has it too, and C# warns (**CS9100**) when the type doesn't.

            **Added over the years.** Lambda parameters have gained these powers one at a time: discards in C# 9, in 2020; defaults and params in C# 12, in 2023; and modifiers without types in C# 14, in 2025. So older code you meet may write every type out in full, and it still means the same.
            """,
        Examples =
        [
            new WorkedExample(
                "Trying to read gold",
                """
                TryRead readGold = (text, out value) => int.TryParse(text, out value);

                string[] offers = ["25", "lots", "7"];
                foreach (string offer in offers)
                {
                    if (readGold(offer, out int gold))
                    {
                        Console.WriteLine($"\"{offer}\": you hand over {gold} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"\"{offer}\": that isn't a number.");
                    }
                }

                delegate bool TryRead(string text, out int value);
                """,
                """
                This prints:

                ```text
                "25": you hand over 25 gold.
                "lots": that isn't a number.
                "7": you hand over 7 gold.
                ```

                TryRead's second parameter is out, so the lambda marks its own second parameter out, and passes it straight on to int.TryParse, which fills it in. The lambda gives back TryParse's bool. Each call in the loop hands over an out variable, gold, exactly as it would to a method.

                **Try this:** declare a second TryRead, `readHalf`, whose lambda reads the number and then halves it: it needs a block, `value /= 2;` and a return of the bool.
                """),
            new WorkedExample(
                "Poison and burn, by ref",
                """
                Hurt poison = (ref health) => health -= 3;
                Hurt burn = (ref health) => health -= 5;

                int heroHealth = 30;
                for (int turn = 1; turn <= 3; turn++)
                {
                    poison(ref heroHealth);
                    burn(ref heroHealth);
                    Console.WriteLine($"Turn {turn}: {heroHealth} health");
                }

                delegate void Hurt(ref int health);
                """,
                """
                This prints:

                ```text
                Turn 1: 22 health
                Turn 2: 14 health
                Turn 3: 6 health
                ```

                Hurt's parameter is ref, so each lambda marks its parameter ref, and `health -= 3` changes the caller's own variable, heroHealth. Each turn takes 3 and then 5, so 8 a turn. Without ref, each lambda would change its own copy, and heroHealth would stay at 30.

                **Try this:** add a third Hurt, `bleed`, which takes 1, and call it each turn too.
                """),
            new WorkedExample(
                "A default for every strike",
                """
                Strike jab = power => power + 1;
                Strike smash = power => power * 3;
                Strike feint = _ => 0;

                Console.WriteLine($"Jab: {jab()} or {jab(10)}");
                Console.WriteLine($"Smash: {smash()} or {smash(10)}");
                Console.WriteLine($"Feint: {feint()} or {feint(10)}");

                delegate int Strike(int power = 4);
                """,
                """
                This prints:

                ```text
                Jab: 5 or 11
                Smash: 12 or 30
                Feint: 0 or 0
                ```

                Strike says the power is 4 unless the caller says otherwise, so `jab()` hands the lambda 4, and `jab(10)` hands it 10. None of the lambdas mention the default. The feint ignores its power, so its parameter is called `_`.

                **Try this:** change Strike's default to 6 and run it again. Every lambda changes with it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hurt bleed = (ref health) => health -= 2;

                int ayla = 10;
                bleed(ref ayla);
                bleed(ref ayla);
                Console.WriteLine(ayla);

                delegate void Hurt(ref int health);
                """,
                "What does this print?",
                ["6", "10", "8", "It doesn't compile: a lambda can't have a ref parameter"],
                0,
                "The parameter is ref, so each call changes ayla itself: 10, then 8, then 6."),
            new PredictQuestion(
                """
                Heal potion = amount => amount * 2;
                Console.WriteLine(potion() + potion(1));

                delegate int Heal(int amount = 5);
                """,
                "What does this print?",
                ["12", "2", "It doesn't compile: potion() needs an argument", "11"],
                0,
                "Heal's default is 5, so potion() hands the lambda 5 and gets 10. potion(1) gets 2. 10 + 2 is 12."),
            new PredictQuestion(
                """
                TryRead read = (text, value) => int.TryParse(text, out value);

                delegate bool TryRead(string text, out int value);
                """,
                "What happens?",
                ["It doesn't compile: CS1676, because TryRead's second parameter is out, so the lambda's must be too", "It compiles, and value is always 0", "It compiles: C# adds the out for you", "It stops with an exception when it's called"],
                0,
                "C# works out the types for you, but not the modifiers. The lambda has to say out, as the delegate type does."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Read a level",
                Prompt = """
                    Write a program with the delegate type `delegate bool TryRead(string text, out int value);` and a TryRead called `readLevel`, made from the lambda `(text, out value) => int.TryParse(text, out value)`. Use it in a foreach loop over the typed lines `12`, `twelve` and `3`:

                    ```text
                    Level 12
                    twelve isn't a level.
                    Level 3
                    ```
                    """,
                ExpectedOutput = "Level 12\ntwelve isn't a level.\nLevel 3",
                MustContain = ["delegate bool TryRead(string text, out int value);", "(text, out value) =>", "readLevel("],
                MustNotContain = ["Level 12", "Level 3"],
                Hint = "Call it like int.TryParse: if (readLevel(entry, out int level)). The delegate type goes at the bottom of the file.",
                Solution = """
                    TryRead readLevel = (text, out value) => int.TryParse(text, out value);

                    string[] typed = ["12", "twelve", "3"];
                    foreach (string entry in typed)
                    {
                        if (readLevel(entry, out int level))
                        {
                            Console.WriteLine($"Level {level}");
                        }
                        else
                        {
                            Console.WriteLine($"{entry} isn't a level.");
                        }
                    }

                    delegate bool TryRead(string text, out int value);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Poison, by ref",
                Prompt = """
                    This program uses a Hurt called `poison` that doesn't exist yet. Make it where the comment is: a lambda that takes 3 from the health it's handed by ref. It should print:

                    ```text
                    Health: 14
                    ```
                    """,
                StarterCode = """
                    // Make a Hurt called poison here.

                    int heroHealth = 20;
                    poison(ref heroHealth);
                    poison(ref heroHealth);
                    Console.WriteLine($"Health: {heroHealth}");

                    delegate void Hurt(ref int health);
                    """,
                ExpectedOutput = "Health: 14",
                MustContain = ["Hurt poison = (ref "],
                MustNotContain = ["14"],
                Hint = "The delegate type's parameter is ref, so the lambda's must say ref too: (ref health) => ... The body can be health -= 3.",
                Solution = """
                    Hurt poison = (ref health) => health -= 3;

                    int heroHealth = 20;
                    poison(ref heroHealth);
                    poison(ref heroHealth);
                    Console.WriteLine($"Health: {heroHealth}");

                    delegate void Hurt(ref int health);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A default power",
                Prompt = """
                    Write a delegate type `Strike` that takes an int power, with a default of 4, and gives back an int. Make two Strikes from lambdas: `jab`, which gives back power + 1, and `smash`, which gives back power × 3. Print a jab and a smash with the default power, then a smash at power 10:

                    ```text
                    Jab: 5
                    Smash: 12
                    Big smash: 30
                    ```
                    """,
                ExpectedOutput = "Jab: 5\nSmash: 12\nBig smash: 30",
                MustContain = ["delegate int Strike(int power = 4);", "jab()", "smash()", "smash(10)"],
                MustNotContain = ["Jab: 5", "Smash: 12", "30"],
                Hint = "The default goes on the delegate type, as on a method: int power = 4. The lambdas don't need to mention it. jab() then hands the lambda 4.",
                Solution = """
                    Strike jab = power => power + 1;
                    Strike smash = power => power * 3;

                    Console.WriteLine($"Jab: {jab()}");
                    Console.WriteLine($"Smash: {smash()}");
                    Console.WriteLine($"Big smash: {smash(10)}");

                    delegate int Strike(int power = 4);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A flat fee",
                Prompt = """
                    A shop charges a fee on every sale. Write two `Func<int, int, int>` lambdas that take a price and a count: `perItem`, which gives back price × count / 10, and `flat`, which ignores both and gives back 2, with its parameters named `_`. Print both fees for 4 items at 30 gold:

                    ```text
                    Per-item fee: 12
                    Flat fee: 2
                    ```
                    """,
                ExpectedOutput = "Per-item fee: 12\nFlat fee: 2",
                MustContain = ["(_, _) => 2", "(price, count) =>", "perItem(30, 4)", "flat(30, 4)"],
                MustNotContain = ["fee: 12", "fee: 2"],
                Hint = "A Func<int, int, int> always hands over two ints, so even the flat fee's lambda takes two parameters. Two discards are written (_, _).",
                Solution = """
                    Func<int, int, int> perItem = (price, count) => price * count / 10;
                    Func<int, int, int> flat = (_, _) => 2;

                    Console.WriteLine($"Per-item fee: {perItem(30, 4)}");
                    Console.WriteLine($"Flat fee: {flat(30, 4)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Numbers or directions",
                Prompt = """
                    Write a generic delegate type `delegate bool TryRead<T>(string text, out T value);` and an enum `Direction` with North, East, South and West. Make two lambdas: a `TryRead<int>` called `readNumber`, with int.TryParse, and a `TryRead<Direction>` called `readWay`, with Enum.TryParse, ignoring case. For each of the commands `north`, `3`, `dance` and `WEST`, try the number first, then the direction:

                    ```text
                    You walk North.
                    You count 3 steps.
                    You don't know how to dance.
                    You walk West.
                    ```
                    """,
                ExpectedOutput = "You walk North.\nYou count 3 steps.\nYou don't know how to dance.\nYou walk West.",
                MustContain = ["delegate bool TryRead<T>(string text, out T value);", "TryRead<int> readNumber", "TryRead<Direction> readWay", "out value) =>"],
                MustNotContain = ["You walk North", "bool ReadWay("],
                Hint = "Enum.TryParse(text, ignoreCase: true, out value) fills in a Direction (lesson 1.16.3). Try the number first: Enum.TryParse would also accept \"3\", as the direction numbered 3.",
                Solution = """
                    TryRead<int> readNumber = (text, out value) => int.TryParse(text, out value);
                    TryRead<Direction> readWay = (text, out value) => Enum.TryParse(text, ignoreCase: true, out value);

                    string[] commands = ["north", "3", "dance", "WEST"];
                    foreach (string command in commands)
                    {
                        if (readNumber(command, out int steps))
                        {
                            Console.WriteLine($"You count {steps} steps.");
                        }
                        else if (readWay(command, out Direction way))
                        {
                            Console.WriteLine($"You walk {way}.");
                        }
                        else
                        {
                            Console.WriteLine($"You don't know how to {command}.");
                        }
                    }

                    enum Direction { North, East, South, West }

                    delegate bool TryRead<T>(string text, out T value);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: poison and burn",
                Prompt = """
                    Without looking back, declare `delegate void Hurt(ref int health);`, and make two Hurts from lambdas: `poison`, which takes 3, and `burn`, which takes 5. The hero's health, in a variable `heroHealth`, starts at 40. For 4 turns, poison and then burn the hero, and print the health after each turn:

                    ```text
                    Turn 1: 32 health
                    Turn 2: 24 health
                    Turn 3: 16 health
                    Turn 4: 8 health
                    ```
                    """,
                ExpectedOutput = "Turn 1: 32 health\nTurn 2: 24 health\nTurn 3: 16 health\nTurn 4: 8 health",
                MustContain = ["delegate void Hurt(ref int health);", "(ref ", "(ref heroHealth)"],
                MustNotContain = ["32", "Turn 1: "],
                Hint = "Each lambda's parameter is marked ref, like the delegate type's. Each call hands over the hero's variable with ref too: poison(ref heroHealth).",
                Solution = """
                    Hurt poison = (ref health) => health -= 3;
                    Hurt burn = (ref health) => health -= 5;

                    int heroHealth = 40;
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        poison(ref heroHealth);
                        burn(ref heroHealth);
                        Console.WriteLine($"Turn {turn}: {heroHealth} health");
                    }

                    delegate void Hurt(ref int health);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Defaults belong to the type",
                Prompt = """
                    This program wants `jab()` to use a power of 4, but a Func has no defaults, so it doesn't compile, and the lambda's default gets warning CS9099. Declare a delegate type `Strike` whose power has a default of 4, use it instead of the Func, and take the default off the lambda. It should print:

                    ```text
                    Jab: 5
                    Jab at 10: 11
                    ```
                    """,
                StarterCode = """
                    Func<int, int> jab = (int power = 4) => power + 1;

                    Console.WriteLine($"Jab: {jab()}");
                    Console.WriteLine($"Jab at 10: {jab(10)}");
                    """,
                ExpectedOutput = "Jab: 5\nJab at 10: 11",
                MustContain = ["delegate int Strike(int power = 4);", "Strike jab = "],
                MustNotContain = ["Func<int, int> jab", "(int power = 4) =>"],
                Hint = "A call through a delegate is checked against the delegate's type, so the default has to be there: delegate int Strike(int power = 4);. Then the lambda is just power => power + 1.",
                Solution = """
                    Strike jab = power => power + 1;

                    Console.WriteLine($"Jab: {jab()}");
                    Console.WriteLine($"Jab at 10: {jab(10)}");

                    delegate int Strike(int power = 4);
                    """,
            },
            new Exercise
            {
                Id = "3.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "To haggle or not",
                Prompt = """
                    Write a delegate type `delegate bool TryBuy(int price, ref int gold);` for a way of buying: given a price and the buyer's gold by ref, it takes the cost from the gold and gives back true, or gives back false and leaves the gold alone if the buyer can't afford it. Make two TryBuys from statement lambdas, written as `(price, ref gold) =>`:

                    - `normal`, where the cost is the price;
                    - `haggle`, where the cost is the price minus 2.

                    Then write a method `void GoShopping(string title, int[] items, TryBuy buy)` that prints the title, starts the buyer with 20 gold, and tries to buy each item in turn. Go shopping twice for items priced 8, 5, 12 and 3, once with each way of buying:

                    ```text
                    Without haggling:
                      Item at 8: bought, 12 gold left.
                      Item at 5: bought, 7 gold left.
                      Item at 12: can't afford it.
                      Item at 3: bought, 4 gold left.
                    With haggling:
                      Item at 8: bought, 14 gold left.
                      Item at 5: bought, 11 gold left.
                      Item at 12: bought, 1 gold left.
                      Item at 3: bought, 0 gold left.
                    ```
                    """,
                ExpectedOutput = "Without haggling:\n  Item at 8: bought, 12 gold left.\n  Item at 5: bought, 7 gold left.\n  Item at 12: can't afford it.\n  Item at 3: bought, 4 gold left.\nWith haggling:\n  Item at 8: bought, 14 gold left.\n  Item at 5: bought, 11 gold left.\n  Item at 12: bought, 1 gold left.\n  Item at 3: bought, 0 gold left.",
                MustContain = ["delegate bool TryBuy(int price, ref int gold);", "(price, ref gold) =>", "void GoShopping(string title, int[] items, TryBuy buy)", "buy(price, ref gold)"],
                MustNotContain = ["12 gold left", "bool Haggle("],
                Hint = "Inside each lambda: work out the cost, return false if gold < cost, otherwise gold -= cost and return true. In GoShopping, int gold = 20; and then if (buy(price, ref gold)) for each price.",
                Solution = """
                    TryBuy normal = (price, ref gold) =>
                    {
                        if (gold < price)
                        {
                            return false;
                        }

                        gold -= price;
                        return true;
                    };

                    TryBuy haggle = (price, ref gold) =>
                    {
                        int cost = price - 2;
                        if (gold < cost)
                        {
                            return false;
                        }

                        gold -= cost;
                        return true;
                    };

                    int[] prices = [8, 5, 12, 3];
                    GoShopping("Without haggling:", prices, normal);
                    GoShopping("With haggling:", prices, haggle);

                    void GoShopping(string title, int[] items, TryBuy buy)
                    {
                        Console.WriteLine(title);
                        int gold = 20;
                        foreach (int price in items)
                        {
                            if (buy(price, ref gold))
                            {
                                Console.WriteLine($"  Item at {price}: bought, {gold} gold left.");
                            }
                            else
                            {
                                Console.WriteLine($"  Item at {price}: can't afford it.");
                            }
                        }
                    }

                    delegate bool TryBuy(int price, ref int gold);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.4.d1",
                Prompt = """
                    This program should print `You hand over 40 gold.`, but it doesn't compile: error **CS1676**, Parameter 2 must be declared with the 'out' keyword. Fix the lambda.
                    """,
                BrokenCode = """
                    TryRead readGold = (text, value) => int.TryParse(text, out value);

                    if (readGold("40", out int gold))
                    {
                        Console.WriteLine($"You hand over {gold} gold.");
                    }

                    delegate bool TryRead(string text, out int value);
                    """,
                ExpectedOutput = "You hand over 40 gold.",
                Hint = "C# works out a lambda parameter's type from the delegate type, but not its modifier. Write out in front of value.",
                Solution = """
                    TryRead readGold = (text, out value) => int.TryParse(text, out value);

                    if (readGold("40", out int gold))
                    {
                        Console.WriteLine($"You hand over {gold} gold.");
                    }

                    delegate bool TryRead(string text, out int value);
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.4.d2",
                Prompt = """
                    A strike's power should be 6 unless the caller says otherwise, so this program should print `Strike: 12`. It prints `Strike: 8`, and Sharpen shows warning **CS9099**. Fix the default where it counts, and take the one that doesn't off the lambda.
                    """,
                BrokenCode = """
                    Strike strike = (int power = 6) => power * 2;
                    Console.WriteLine($"Strike: {strike()}");

                    delegate int Strike(int power = 4);
                    """,
                ExpectedOutput = "Strike: 12",
                Hint = "strike() is a call through the Strike type, so the default comes from Strike's declaration, not from the lambda.",
                Solution = """
                    Strike strike = power => power * 2;
                    Console.WriteLine($"Strike: {strike()}");

                    delegate int Strike(int power = 6);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a lambda's parameter need out?",
                null,
                ["When the delegate type's parameter is out", "Whenever the lambda gives back a bool", "Never: C# adds it for you", "When the parameter's type is written"],
                0,
                "The lambda must match the delegate type's modifiers exactly. C# works out the types, but you write the modifiers."),
            new QuizQuestion(
                "Which line compiles?",
                "delegate void Hurt(ref int health);",
                ["Hurt poison = (ref health) => health -= 3;", "Hurt poison = health => health -= 3;", "Hurt poison = (ref int health, x) => health -= 3;", "Func<ref int> poison = health => health -= 3;"],
                0,
                "The lambda needs ref, like Hurt's parameter, and exactly one parameter. Func can't have ref at all."),
            new QuizQuestion(
                "What does this print?",
                "Strike jab = power => power + 1;\nConsole.WriteLine(jab());\n\ndelegate int Strike(int power = 4);",
                ["5", "1", "4", "It doesn't compile: jab needs an argument"],
                0,
                "Strike's default fills in the missing power, 4, and the lambda adds 1. The lambda didn't need a default of its own."),
            new QuizQuestion(
                "Why can't a Func have a ref parameter?",
                null,
                ["ref isn't part of a type, and a type argument must be a type, so the delegate type must be your own", "Funcs are read-only", "ref only works inside classes", "It can: Func<ref int, int>"],
                0,
                "ref, out and in describe how a value is passed. Only a declared delegate type can say that about a parameter."),
            new QuizQuestion(
                "What does (_, _) => 2 mean?",
                null,
                ["A lambda that takes two parameters it doesn't use, and gives back 2", "A lambda with no parameters", "A lambda that gives back both its parameters", "It doesn't compile: two parameters can't share a name"],
                0,
                "With two or more, _ marks discards: parameters the delegate type hands over that the lambda ignores. They don't clash."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.4.c1", "How do you write a lambda for delegate bool TryRead(string text, out int value);?", "(text, out value) => int.TryParse(text, out value). The out must match the delegate type; the types can be left to C#."),
            new RecapCard("3.6.4.c2", "Where must a default value be, to be used through a delegate?", "On the delegate type, because calls are checked against it. A lambda's own default isn't used there, and a different one gets warning CS9099."),
            new RecapCard("3.6.4.c3", "Why do lambdas with ref or out need a delegate type of your own?", "Func and Action can't have them: ref and out aren't types, so they can't be type arguments."),
            new RecapCard("3.6.4.c4", "How do you write lambda parameters that you don't use?", "Name them _. With two or more, as in (_, _) => 2, they're discards."),
        ],
    };

    private static LessonContent NaturalTypes() => new()
    {
        LessonId = "3.6.5",
        Concept = """
            Every lambda so far went into something whose delegate type was written out: `Func<int, int> attack = ...`. But a lambda often says enough about itself for C# to work its delegate type out, and then var (lesson 1.11.2) can hold it. A lambda's **natural type** is the delegate type C# works out for a lambda or method group by itself, such as Func<int, int>, so var can hold it.

            **Why you'd want it.** Delegate types get long: `Func<string, int, string> label = ...` is a mouthful, and when the lambda's parameters already say what they are, writing it all out again on the left is just noise. With var, the line says only what's new.

            Think of a key. A key cut for one lock doesn't need a label saying which door it opens: its teeth already say it. When a lambda's parameter types are written, its shape says which delegate type it is, and C# reads it off.

            **The smallest program:**

            ```
            var attack = (int power) => power + 2;
            Console.WriteLine(attack(10));
            ```

            ```text
            12
            ```

            **Piece by piece:**

            - The parameter's type is written: `(int power)`. That's the part C# can't guess. With var on the left, nothing else says what power is.
            - The body, `power + 2`, is an int, so the lambda gives back an int.
            - An int in and an int out: C# picks Func<int, int>. So attack is a Func<int, int>, exactly as if you'd written that instead of var.

            **What C# picks.** A Func when the lambda gives back a value, and an Action when it doesn't, with the parameter types in order:

            - `var roll = () => 6;` is a Func<int>. With no parameters, there are no types to write.
            - `var say = (string line) => Console.WriteLine(line);` is an Action<string>.
            - `var buy = (int price, int count) => price * count;` is a Func<int, int, int>.

            **Method groups too.** `var describe = Describe;` works when there's only one method called Describe: its natural type comes from that method's parameters and return type. A name shared by several overloads has no single natural type, so `var write = Console.WriteLine;` doesn't compile.

            **When there's no natural type.** Without types on its parameters, a lambda gives C# nothing to work from: `var attack = power => power + 2;` doesn't compile. Write the types on the lambda, or the delegate type on the left.

            **Defaults, and ref and out.** When a lambda has a default value, or a ref or out parameter, no Func or Action fits it. So C# makes a delegate type for it, one with no name you could write, which keeps everything the lambda says, defaults included. This is where a lambda's own default counts, as lesson 3.6.4 promised:

            ```
            var strike = (int power = 4) => power * 2;
            Console.WriteLine($"{strike()} {strike(10)}");
            ```

            prints `8 20`.

            **When to use it.** var with a lambda suits a short helper inside a method. A field, a property, a parameter or a record's property needs its delegate type written anyway, and sometimes `Func<...>` on the left reads more clearly than types on every parameter. Use whichever reads better.

            **The rules:**

            1. A lambda with its parameter types written has a natural type: the Func or Action that fits, or a delegate type C# makes for it.
            2. var can hold it: `var attack = (int power) => power + 2;`.
            3. A method group with exactly one method has a natural type. One with overloads doesn't.
            4. A lambda with parameters but no types written has no natural type.
            5. Only a natural type keeps a lambda's own default.

            **Common mistakes:**

            - No types on the parameters: `var attack = power => power + 2;` is **CS8917**, The delegate type could not be inferred.
            - A name with overloads: `var write = Console.WriteLine;` is **CS8917** too.
            - Expecting var to choose your own delegate type: `var attack = (int power) => power + 2;` makes a Func<int, int>, not an Attack, so `Attack slot = attack;` is **CS0029**, as in lesson 3.5.4.
            """,
        UnderTheHood = """
            **How C# works it out.** It takes the parameter types you wrote, works out the type of what the body gives back (for a statement lambda, the type of its returns), and looks for a Func or Action of exactly that shape. If one fits, that's the natural type. If none does, because of a default, a modifier or more parameters than any Func has, it makes a delegate type of its own, with a made-up name, much as it gives lambdas made-up names for their methods.

            **A return type of your own.** Sometimes the body alone doesn't settle the return type. `rare ? "gem" : 0` mixes a string and an int, so C# can't pick a type for it, and the lambda has no natural type. Writing the return type before the brackets settles it: `var loot = object (bool rare) => rare ? "gem" : 0;` is a Func<bool, object>.

            **One type per variable.** var doesn't make attack a loose sort of delegate. Once C# has picked Func<int, int>, that's attack's type for good, checked like any other: `attack = (int power) => power * 3;` is fine, and `attack = (string name) => name.Length;` isn't.

            **New in C# 10.** Before C# 10, in 2021, a lambda never had a type of its own: every lambda had to go into something whose delegate type was written out. That's why older code and many tutorials always write Func<...> on the left.
            """,
        Examples =
        [
            new WorkedExample(
                "var, three ways",
                """
                var roll = () => 6;
                var heal = (int health) => health + 20;
                var announce = (string line) => Console.WriteLine($"> {line}");

                announce($"You roll a {roll()}.");
                announce($"The potion takes you from 30 to {heal(30)}.");
                """,
                """
                This prints:

                ```text
                > You roll a 6.
                > The potion takes you from 30 to 50.
                ```

                roll takes nothing and gives back an int, so it's a Func<int>. heal takes an int, written as `(int health)`, and gives back an int, so it's a Func<int, int>. announce takes a string and gives back nothing, so it's an Action<string>. Nowhere is a delegate type written, yet every variable has one.

                **Try this:** remove `int` from heal's parameter, and read the error. Then put it back.
                """),
            new WorkedExample(
                "Defaults that count",
                """
                var strike = (int power = 4) => power * 2;
                var greet = (string name = "traveller") => Console.WriteLine($"Well met, {name}.");

                Console.WriteLine($"Strike: {strike()} or {strike(10)}");
                greet();
                greet("Ayla");
                """,
                """
                This prints:

                ```text
                Strike: 8 or 20
                Well met, traveller.
                Well met, Ayla.
                ```

                No Func or Action has defaults, so C# makes a delegate type for each of these lambdas, defaults included. `strike()` uses the power of 4 from the lambda itself, and `greet()` the name traveller. Through a Func, as lesson 3.6.4 showed, those defaults would never be used.

                **Try this:** give strike a second parameter, `int bonus = 0`, and add it to the damage.
                """),
            new WorkedExample(
                "A method group with one method",
                """
                var describe = Describe;
                var slash = (int power) => power + 2;

                Console.WriteLine(describe("wolf", slash(10)));
                Console.WriteLine(describe("bear", slash(25)));

                string Describe(string foe, int damage) => $"You hit the {foe} for {damage}.";
                """,
                """
                This prints:

                ```text
                You hit the wolf for 12.
                You hit the bear for 27.
                ```

                There's only one Describe, so its method group has a natural type: a string and an int in, a string out, which is Func<string, int, string>. var holds it with no delegate type written. That only works because Describe has no overloads: add a second Describe with other parameters, and the first line no longer compiles.

                **Try this:** write describe's type out instead of var, `Func<string, int, string> describe = Describe;`, and check that the program runs the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var twice = (int gold) => gold * 2;
                var add = (int a, int b) => a + b;
                Console.WriteLine(add(twice(3), 1));
                """,
                "What does this print?",
                ["7", "8", "6", "It doesn't compile: var can't hold a lambda"],
                0,
                "twice is a Func<int, int> and add a Func<int, int, int>. twice(3) is 6, and add(6, 1) is 7."),
            new PredictQuestion(
                """
                var attack = power => power + 2;
                Console.WriteLine(attack(10));
                """,
                "What happens?",
                ["It doesn't compile: CS8917, because nothing says what type power is", "It prints 12", "It prints 10", "It compiles, and power is an object"],
                0,
                "With var on the left and no type on the parameter, C# has nothing to work out power's type from, so the lambda has no natural type."),
            new PredictQuestion(
                """
                var bonus = (int level = 3) => level * 10;
                Console.WriteLine(bonus() + bonus(1));
                """,
                "What does this print?",
                ["40", "30", "10", "It doesn't compile: bonus() needs an argument"],
                0,
                "bonus's natural type is a delegate type C# makes for it, and it keeps the default of 3. bonus() is 30, bonus(1) is 10, and 30 + 10 is 40."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Let var say it",
                Prompt = """
                    This program writes out every delegate type. Use var for all three instead, writing the types on the lambdas' parameters. It should still print:

                    ```text
                    > Healed to 50.
                    > Three torches cost 12 gold.
                    ```
                    """,
                StarterCode = """
                    Func<int, int> heal = health => health + 20;
                    Func<int, int, int> buy = (price, count) => price * count;
                    Action<string> say = line => Console.WriteLine($"> {line}");

                    say($"Healed to {heal(30)}.");
                    say($"Three torches cost {buy(4, 3)} gold.");
                    """,
                ExpectedOutput = "> Healed to 50.\n> Three torches cost 12 gold.",
                MustContain = ["var heal = (int ", "var buy = (int ", "var say = (string "],
                MustNotContain = ["Func<", "Action<"],
                Hint = "With var on the left, the lambda has to say its own types: var heal = (int health) => health + 20;. Two parameters each need one: (int price, int count).",
                Solution = """
                    var heal = (int health) => health + 20;
                    var buy = (int price, int count) => price * count;
                    var say = (string line) => Console.WriteLine($"> {line}");

                    say($"Healed to {heal(30)}.");
                    say($"Three torches cost {buy(4, 3)} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A roll and a rank",
                Prompt = """
                    Write a program with two lambdas held by var: `roll`, which takes nothing and always gives back 4, and `rank`, which takes an int level and gives back `Veteran` for 10 or more and `Recruit` otherwise. Work out a hero's level as roll() × 3, keep it in a variable called `heroLevel`, and print:

                    ```text
                    Rolled 4.
                    Level 12: Veteran
                    ```
                    """,
                ExpectedOutput = "Rolled 4.\nLevel 12: Veteran",
                MustContain = ["var roll = () =>", "var rank = (int ", "rank(heroLevel)"],
                MustNotContain = ["Func<", "Level 12: Veteran", "Rolled 4"],
                Hint = "roll has no parameters, so there's no type to write: var roll = () => 4;. rank's parameter needs its type: (int level).",
                Solution = """
                    var roll = () => 4;
                    var rank = (int level) => level >= 10 ? "Veteran" : "Recruit";

                    int heroLevel = roll() * 3;
                    Console.WriteLine($"Rolled {roll()}.");
                    Console.WriteLine($"Level {heroLevel}: {rank(heroLevel)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A potion with a default",
                Prompt = """
                    Write a lambda held by var called `heal`, which takes the hero's health and an amount to heal, with a default of 20, and gives back the health after healing. Print a potion from 30 with the default amount, and a bandage from 30 that heals 5:

                    ```text
                    Potion: 50
                    Bandage: 35
                    ```
                    """,
                ExpectedOutput = "Potion: 50\nBandage: 35",
                MustContain = ["var heal = (int health, int amount = 20) =>", "heal(30)", "heal(30, 5)"],
                MustNotContain = ["50", "35", "Func<"],
                Hint = "The default goes on the lambda's own parameter, with its type, as on a method: int amount = 20. With var, the delegate type C# makes keeps it.",
                Solution = """
                    var heal = (int health, int amount = 20) => health + amount;

                    Console.WriteLine($"Potion: {heal(30)}");
                    Console.WriteLine($"Bandage: {heal(30, 5)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "One method, no type written",
                Prompt = """
                    Write a method `string Label(string name, int level)` that gives back the name and then the level in brackets. Hold it in a variable with `var label = Label;`, and use label, not Label, to print:

                    ```text
                    Ayla (level 7)
                    Bram (level 3)
                    ```
                    """,
                ExpectedOutput = "Ayla (level 7)\nBram (level 3)",
                MustContain = ["var label = Label;", "label(\"Ayla\", 7)"],
                MustNotContain = ["Func<", "Ayla (level 7)", "Label(\"Ayla\""],
                Hint = "There's only one Label, so its method group has a natural type, Func<string, int, string>, and var can hold it. Call label like any delegate.",
                Solution = """
                    var label = Label;

                    Console.WriteLine(label("Ayla", 7));
                    Console.WriteLine(label("Bram", 3));

                    string Label(string name, int level) => $"{name} (level {level})";
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Give var something to go on",
                Prompt = """
                    Neither var in this program compiles: both are error CS8917. Make the first one compile by writing the type on the lambda's parameter. The second can't have a natural type, because WriteLine has many overloads, so give it a delegate type instead: `Action<string>`. It should print:

                    ```text
                    You hit for 12.
                    ```
                    """,
                StarterCode = """
                    var attack = power => power + 2;
                    var log = Console.WriteLine;

                    log($"You hit for {attack(10)}.");
                    """,
                ExpectedOutput = "You hit for 12.",
                MustContain = ["var attack = (int power) =>", "Action<string> log = Console.WriteLine;"],
                MustNotContain = ["You hit for 12"],
                Hint = "A lambda's natural type needs its parameter types. A method group's needs exactly one method to choose; WriteLine has many, so the delegate type must come from the left.",
                Solution = """
                    var attack = (int power) => power + 2;
                    Action<string> log = Console.WriteLine;

                    log($"You hit for {attack(10)}.");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the tavern's prices",
                Prompt = """
                    Without looking back, write two lambdas held by var, each with a default: `meal`, which takes a number of meals, 1 by default, and gives back 3 gold for each; and `room`, which takes a number of nights, 1 by default, and gives back 1 gold for each. Print:

                    ```text
                    One meal: 3 gold
                    Four meals: 12 gold
                    One night: 1 gold
                    Three nights: 3 gold
                    ```
                    """,
                ExpectedOutput = "One meal: 3 gold\nFour meals: 12 gold\nOne night: 1 gold\nThree nights: 3 gold",
                MustContain = ["var meal = (int ", "var room = (int ", "meal()", "room()", "meal(4)", "room(3)"],
                MustNotContain = ["Func<", "12 gold"],
                Hint = "Each lambda writes its parameter's type and default: (int count = 1) => count * 3. Call it with no argument for the default.",
                Solution = """
                    var meal = (int count = 1) => count * 3;
                    var room = (int nights = 1) => nights;

                    Console.WriteLine($"One meal: {meal()} gold");
                    Console.WriteLine($"Four meals: {meal(4)} gold");
                    Console.WriteLine($"One night: {room()} gold");
                    Console.WriteLine($"Three nights: {room(3)} gold");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The health formula",
                Prompt = """
                    A hero's maximum health is a base, plus 14 for every level, plus 10 for every point of Vigour. Write a lambda held by var called `maxHealth` that takes the level, the Vigour and the base, with a default base of 50. Print the health at level 1 with 3 Vigour, at level 10 with 8 Vigour, and at level 10 with 8 Vigour for a hardy race with a base of 80:

                    ```text
                    Level 1, Vigour 3: 94 health
                    Level 10, Vigour 8: 270 health
                    Level 10, Vigour 8, hardy: 300 health
                    ```
                    """,
                ExpectedOutput = "Level 1, Vigour 3: 94 health\nLevel 10, Vigour 8: 270 health\nLevel 10, Vigour 8, hardy: 300 health",
                MustContain = ["var maxHealth = (int level, int vigour, int baseHealth = 50) =>", "maxHealth(1, 3)", "maxHealth(10, 8, 80)"],
                MustNotContain = ["94", "270", "300", "Func<"],
                Hint = "A parameter with a default must come after those without, as in a method. The body is baseHealth + level * 14 + vigour * 10.",
                Solution = """
                    var maxHealth = (int level, int vigour, int baseHealth = 50) => baseHealth + level * 14 + vigour * 10;

                    Console.WriteLine($"Level 1, Vigour 3: {maxHealth(1, 3)} health");
                    Console.WriteLine($"Level 10, Vigour 8: {maxHealth(10, 8)} health");
                    Console.WriteLine($"Level 10, Vigour 8, hardy: {maxHealth(10, 8, 80)} health");
                    """,
            },
            new Exercise
            {
                Id = "3.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The experience curve",
                Prompt = """
                    The experience needed for the next level grows by about a tenth each level. Write a statement lambda held by var called `xpToNext`, which takes a level and a starting amount, with a default of 165, and gives back the experience needed to go from that level to the next: the starting amount for level 1, grown by a tenth (multiply by 110 and divide by 100, in whole numbers) once for each level after the first. Print the amounts for levels 1 to 5 and their total, then, for a gentler story mode, level 5 with a starting amount of 100:

                    ```text
                    Level 1 to 2: 165 XP
                    Level 2 to 3: 181 XP
                    Level 3 to 4: 199 XP
                    Level 4 to 5: 218 XP
                    Level 5 to 6: 239 XP
                    Total: 1002 XP
                    Level 5 to 6, story mode: 146 XP
                    ```
                    """,
                ExpectedOutput = "Level 1 to 2: 165 XP\nLevel 2 to 3: 181 XP\nLevel 3 to 4: 199 XP\nLevel 4 to 5: 218 XP\nLevel 5 to 6: 239 XP\nTotal: 1002 XP\nLevel 5 to 6, story mode: 146 XP",
                MustContain = ["var xpToNext = (int level, int start = 165) =>", "return", "xpToNext(5, 100)"],
                MustNotContain = ["1002", "Func<"],
                Hint = "Inside the block, start a variable at the starting amount, and use a for loop from 2 up to the level that grows it each time: xp = xp * 110 / 100;. Return it at the end. The natural type keeps the default.",
                Solution = """
                    var xpToNext = (int level, int start = 165) =>
                    {
                        int xp = start;
                        for (int step = 2; step <= level; step++)
                        {
                            xp = xp * 110 / 100;
                        }

                        return xp;
                    };

                    int total = 0;
                    for (int current = 1; current <= 5; current++)
                    {
                        int needed = xpToNext(current);
                        total += needed;
                        Console.WriteLine($"Level {current} to {current + 1}: {needed} XP");
                    }

                    Console.WriteLine($"Total: {total} XP");
                    Console.WriteLine($"Level 5 to 6, story mode: {xpToNext(5, 100)} XP");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.5.d1",
                Prompt = """
                    This program should print `Healed to 50`, but it doesn't compile: error **CS8917**, The delegate type could not be inferred. Keep the var, and fix the lambda.
                    """,
                BrokenCode = """
                    var heal = health => health + 20;
                    Console.WriteLine($"Healed to {heal(30)}");
                    """,
                ExpectedOutput = "Healed to 50",
                Hint = "With var on the left, the only place C# can learn health's type from is the lambda itself.",
                Solution = """
                    var heal = (int health) => health + 20;
                    Console.WriteLine($"Healed to {heal(30)}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.5.d2",
                Prompt = """
                    This program should print `Slot 1: 12`, but it doesn't compile: error **CS0029**, Cannot implicitly convert type 'System.Func<int, int>' to 'Attack'. Fix it so the lambda becomes an Attack.
                    """,
                BrokenCode = """
                    var attack = (int power) => power + 2;
                    Attack slot = attack;
                    Console.WriteLine($"Slot 1: {slot(10)}");

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Slot 1: 12",
                Hint = "var gave attack its natural type, Func<int, int>, and a Func isn't an Attack, even with the same shape. Give the lambda straight to an Attack variable instead.",
                Solution = """
                    Attack slot = power => power + 2;
                    Console.WriteLine($"Slot 1: {slot(10)}");

                    delegate int Attack(int power);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a lambda's natural type?",
                null,
                ["The delegate type C# works out for it by itself, so var can hold it", "The type of its first parameter", "Always object", "The type written on the left of the ="],
                0,
                "From the parameter types and what the body gives back, C# picks a Func or Action, or makes a delegate type, and var takes that."),
            new QuizQuestion(
                "What type is heal?",
                "var heal = (int health) => health + 20;",
                ["Func<int, int>", "Action<int>", "int", "It has none: CS8917"],
                0,
                "An int in and an int back is the shape of Func<int, int>, so that's what C# picks."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "var heal = health => health + 20;",
                ["Nothing says what type health is, so the lambda has no natural type: CS8917", "var can't hold delegates", "Lambdas held by var must be statement lambdas", "It needs a return"],
                0,
                "With var on the left and no type on the parameter, there's nothing for C# to work from. Write (int health)."),
            new QuizQuestion(
                "Which of these keeps the lambda's default, so strike() works?",
                null,
                ["var strike = (int power = 4) => power * 2;", "Func<int, int> strike = (int power = 4) => power * 2;", "Action<int> strike = (int power = 4) => power * 2;", "None of them"],
                0,
                "Func and Action have no defaults, so their calls must pass every argument. The delegate type C# makes for the var keeps the default."),
            new QuizQuestion(
                "Why is var write = Console.WriteLine; an error?",
                null,
                ["WriteLine has many overloads, so its method group has no single natural type", "Console's methods can't be held by delegates", "var only works with lambdas", "It needs brackets after WriteLine"],
                0,
                "A method group has a natural type only when there's exactly one method to choose. Write Action<string> to pick the one you want."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.5.c1", "What is a lambda's natural type?", "The delegate type C# works out for it, such as Func<int, int> for (int power) => power + 2. var can hold it."),
            new RecapCard("3.6.5.c2", "When does a lambda have no natural type?", "When it has parameters without types written, as in power => power + 2. var then gives CS8917."),
            new RecapCard("3.6.5.c3", "When does a lambda's own default value count?", "When var holds the lambda: the delegate type C# makes for it keeps the default, so it can be called without that argument."),
            new RecapCard("3.6.5.c4", "Which method groups have a natural type?", "Those with exactly one method. A name with overloads, such as Console.WriteLine, needs a delegate type written."),
        ],
    };

    private static LessonContent ClosuresLambdasThatCapture() => new()
    {
        LessonId = "3.6.6",
        Concept = """
            Every lambda so far has used only its own parameters. A lambda can also use variables from the code around it:

            ```
            int bonus = 3;
            Func<int, int> attack = power => power + bonus;
            Console.WriteLine(attack(10));
            ```

            ```text
            13
            ```

            bonus isn't the lambda's parameter, and the lambda didn't declare it: it belongs to the code around the lambda. A **captured variable** is a variable from outside a lambda that the lambda uses. The lambda sees its latest value, not a copy. A **closure** is a lambda together with the variables from outside it that it uses, which it keeps alive and shares.

            You've seen something like this before: a local function can use its method's variables (lesson 1.13.6). A lambda can do the same.

            **Why you'd want it.** In lesson 3.5.5, finding the hero whose name the player typed was awkward, because a predicate is handed only the item, and the typed name had to travel in an object of its own. With a closure, the lambda simply uses the variable:

            ```
            string wanted = "Bram";
            Hero? found = party.Find(hero => hero.Name == wanted);
            ```

            Think of a note on the barracks door: "take as many arrows as the quartermaster's slate says". The note doesn't copy the number down. It points at the slate, so whoever reads it gets whatever the slate says at that moment.

            **The latest value.** A closure doesn't copy the variable when the lambda is made: it uses the variable itself. Change the variable, and the lambda sees the change:

            ```
            int bonus = 3;
            Func<int, int> attack = power => power + bonus;
            Console.WriteLine(attack(10));

            bonus = 8;
            Console.WriteLine(attack(10));
            ```

            ```text
            13
            18
            ```

            **Changing it from inside.** A lambda can change a captured variable too, and the change is seen outside, because it's the same variable:

            ```
            int hits = 0;
            Action strike = () => hits++;
            strike();
            strike();
            Console.WriteLine(hits);
            ```

            prints 2.

            **Kept alive.** A captured variable lives as long as the lambda that uses it, even after the method that declared it has finished. That's how a method can hand back a lambda that remembers something:

            ```
            Func<int, int> weak = Empower(2);
            Func<int, int> strong = Empower(10);
            Console.WriteLine($"{weak(5)} {strong(5)}");

            Func<int, int> Empower(int bonus) => power => power + bonus;
            ```

            ```text
            7 15
            ```

            Read Empower's line carefully, because it has two arrows. The first is Empower's own, a method written with => (lesson 1.7.9). Everything after it is what Empower gives back: the lambda `power => power + bonus`. Each call to Empower has its own bonus, and the lambda it gives back keeps that bonus alive after Empower has finished. So weak remembers 2, and strong remembers 10.

            **Shared.** Two lambdas that capture the same variable share it. What one changes, the other sees.

            **The rules:**

            1. A lambda can use variables from the code around it. Those are its captured variables.
            2. It uses each variable itself, not a copy, so it always sees the latest value.
            3. It can change a captured variable, and the change is seen everywhere the variable is used.
            4. A captured variable lives as long as the lambdas that use it, even after its method has finished.
            5. Lambdas that capture the same variable share it.

            **Common mistakes:**

            - Expecting a copy. Changing a variable after making a lambda changes what the lambda does. Lesson 3.6.7 looks at the traps this sets.
            - Capturing a ref, out or in parameter of the method around the lambda: **CS1628**, which says such a parameter can't be used inside a lambda. Copy it into a local variable first.
            - Capturing a variable before it has a value: with `int bonus;` and no value yet, a lambda that uses bonus is **CS0165**, Use of unassigned local variable 'bonus'.
            """,
        UnderTheHood = """
            **Where the variable really lives.** A captured variable can't live in its method's short-lived memory, the stack frame of lesson 1.14.3, because the lambda might outlive the call. So the compiler moves it. It writes a hidden class with a field for each captured variable, makes one object of that class when the variable's block starts, and turns every use of the variable, inside the lambda and outside it, into a use of that field. The lambda's hidden method belongs to that object. That object is on the heap (unit 2.11), kept alive by the delegate that holds the lambda.

            **Why it's the latest value.** The lambda and the method around it both read and write that one field. There's only ever one variable, so there's nothing to copy and nothing to get out of date.

            **A new object for each run of the block.** The hidden object is made each time the block that declares the variable starts. Each call to Empower runs its body afresh, so each gets its own bonus. The next lesson shows why that matters in loops.

            **Local functions do it too.** A local function that uses its method's variables captures them the same way. One difference: when a local function is only ever called, and never turned into a delegate, the compiler can keep its variables in a struct on the stack instead of an object on the heap, which costs less.

            **Why "closure".** People say the lambda closes over the variables it uses: it wraps them up and takes them along. The name comes from mathematics, where an expression whose outside names have all been tied to values is said to be closed.
            """,
        Examples =
        [
            new WorkedExample(
                "Finding the name the player typed",
                """
                List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                string[] typed = ["bram", "Dara"];

                foreach (string name in typed)
                {
                    Hero? found = party.Find(hero => string.Equals(hero.Name, name, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine(found is null ? $"No one called {name}." : $"{found.Name} is level {found.Level}.");
                }

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                Bram is level 3.
                No one called Dara.
                ```

                The predicate is handed one hero at a time, but it also needs the typed name. It captures `name` from the loop around it, and compares each hero's name with it, ignoring case (lesson 1.9.7). No extra object, no extra class: the lambda just uses the variable.

                **Try this:** add `"COLE"` to the typed names.
                """),
            new WorkedExample(
                "The latest value",
                """
                int bonus = 3;
                Func<int, int> attack = power => power + bonus;

                Console.WriteLine($"With a bonus of {bonus}: {attack(10)}");
                bonus = 8;
                Console.WriteLine($"With a bonus of {bonus}: {attack(10)}");
                """,
                """
                This prints:

                ```text
                With a bonus of 3: 13
                With a bonus of 8: 18
                ```

                The lambda is made once, while bonus is 3. It doesn't keep the 3: it keeps the variable. When bonus becomes 8, the next call reads 8. The lambda and the line that changes bonus share one variable.

                **Try this:** add `bonus = 0;` and a third line.
                """),
            new WorkedExample(
                "Counters that live on",
                """
                Func<int> nextQuest = MakeCounter();
                Func<int> nextRumour = MakeCounter();

                Console.WriteLine($"Quest {nextQuest()}");
                Console.WriteLine($"Quest {nextQuest()}");
                Console.WriteLine($"Rumour {nextRumour()}");
                Console.WriteLine($"Quest {nextQuest()}");

                Func<int> MakeCounter()
                {
                    int count = 0;
                    return () =>
                    {
                        count++;
                        return count;
                    };
                }
                """,
                """
                This prints:

                ```text
                Quest 1
                Quest 2
                Rumour 1
                Quest 3
                ```

                Each call to MakeCounter makes a new count, starting at 0, and gives back a lambda that captures it. MakeCounter has finished both times, yet each count lives on inside its lambda. nextQuest and nextRumour each have their own, so the quest numbers carry on from 2 to 3 while the rumours start at 1.

                **Try this:** make a third counter for letters, and call it twice.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                Func<int> purse = () => gold;
                gold = 25;
                Console.WriteLine(purse());
                """,
                "What does this print?",
                ["25", "10", "0", "35"],
                0,
                "The lambda captures the variable, not its value when the lambda was made. By the time purse() is called, gold is 25."),
            new PredictQuestion(
                """
                int arrows = 5;
                Action shoot = () => arrows--;
                shoot();
                shoot();
                Console.WriteLine(arrows);
                """,
                "What does this print?",
                ["3", "5", "4", "It doesn't compile: a lambda can't change a variable from outside"],
                0,
                "The lambda changes the captured variable itself, so each call takes one arrow from the real arrows. 5, then 4, then 3."),
            new PredictQuestion(
                """
                Func<int, int> plusTwo = AddTo(2);
                Func<int, int> plusFive = AddTo(5);
                Console.WriteLine(plusTwo(1) + plusFive(1));

                Func<int, int> AddTo(int bonus) => power => power + bonus;
                """,
                "What does this print?",
                ["9", "12", "7", "11"],
                0,
                "Each call to AddTo has its own bonus, kept alive by its lambda. plusTwo(1) is 3 and plusFive(1) is 6, so 9."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A bonus from outside",
                Prompt = """
                    Write a program with a variable `bonus` set to 4, and a `Func<int, int>` called `attack` whose lambda adds bonus to the power it's handed. Print an attack at power 10, then set bonus to 9 and print the same attack again:

                    ```text
                    With bonus 4: 14
                    With bonus 9: 19
                    ```
                    """,
                ExpectedOutput = "With bonus 4: 14\nWith bonus 9: 19",
                MustContain = ["+ bonus", "bonus = 9;", "attack(10)"],
                MustNotContain = ["14", "19"],
                Hint = "The lambda can use bonus as if it were its own: power => power + bonus. After bonus = 9;, the same attack sees 9.",
                Solution = """
                    int bonus = 4;
                    Func<int, int> attack = power => power + bonus;

                    Console.WriteLine($"With bonus {bonus}: {attack(10)}");
                    bonus = 9;
                    Console.WriteLine($"With bonus {bonus}: {attack(10)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "No class needed",
                Prompt = """
                    This program finds the hero with the wanted name using a whole class, NameMatch, to carry the name. Pass Find a lambda that captures `wanted` instead, and delete the class. It should still print:

                    ```text
                    Cole is level 5.
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    string wanted = "Cole";

                    NameMatch match = new(wanted);
                    Hero? found = party.Find(match.IsMatch);
                    Console.WriteLine(found is null ? "No one by that name." : $"{found.Name} is level {found.Level}.");

                    record Hero(string Name, int Level);

                    class NameMatch(string name)
                    {
                        public bool IsMatch(Hero hero) => hero.Name == name;
                    }
                    """,
                ExpectedOutput = "Cole is level 5.",
                MustContain = ["== wanted", ".Find("],
                MustNotContain = ["NameMatch", "Cole is level"],
                Hint = "The lambda takes a hero and compares hero.Name with wanted, which it captures from the line above.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    string wanted = "Cole";

                    Hero? found = party.Find(hero => hero.Name == wanted);
                    Console.WriteLine(found is null ? "No one by that name." : $"{found.Name} is level {found.Level}.");

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the hits",
                Prompt = """
                    Write a program with a variable `hits` starting at 0, and an `Action<string>` called `strike`, written as a statement lambda: handed a foe, it adds 1 to hits and prints the line below. Strike a wolf, a bear and a boar, then print the total:

                    ```text
                    Hit 1: the wolf staggers.
                    Hit 2: the bear staggers.
                    Hit 3: the boar staggers.
                    3 hits in all.
                    ```
                    """,
                ExpectedOutput = "Hit 1: the wolf staggers.\nHit 2: the bear staggers.\nHit 3: the boar staggers.\n3 hits in all.",
                MustContain = ["Action<string> strike", "hits++", "strike(\"wolf\")"],
                MustNotContain = ["Hit 1:", "3 hits"],
                Hint = "The lambda changes the captured hits, and the line after the calls reads the same variable, so it sees all three.",
                Solution = """
                    int hits = 0;
                    Action<string> strike = foe =>
                    {
                        hits++;
                        Console.WriteLine($"Hit {hits}: the {foe} staggers.");
                    };

                    strike("wolf");
                    strike("bear");
                    strike("boar");
                    Console.WriteLine($"{hits} hits in all.");
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "What can I afford?",
                Prompt = """
                    Write a record `Item(string Name, int Price)` and a shop of a Torch (2 gold), Rope (5), a Lantern (12), a Shield (40) and a Potion (8). With a variable `gold` at 10, use FindAll with a lambda that captures gold to find what the hero can afford, and print the names. Then set gold to 30 and do the same again:

                    ```text
                    With 10 gold: Torch, Rope, Potion
                    With 30 gold: Torch, Rope, Lantern, Potion
                    ```
                    """,
                ExpectedOutput = "With 10 gold: Torch, Rope, Potion\nWith 30 gold: Torch, Rope, Lantern, Potion",
                MustContain = [".FindAll(", "<= gold", "gold = 30;"],
                MustNotContain = ["Torch, Rope"],
                Hint = "The lambda is item => item.Price <= gold. Write a method that joins the names of a list of items, and call it after each FindAll.",
                Solution = """
                    List<Item> shop = [new Item("Torch", 2), new Item("Rope", 5), new Item("Lantern", 12), new Item("Shield", 40), new Item("Potion", 8)];
                    int gold = 10;

                    Console.WriteLine($"With {gold} gold: {Names(shop.FindAll(item => item.Price <= gold))}");
                    gold = 30;
                    Console.WriteLine($"With {gold} gold: {Names(shop.FindAll(item => item.Price <= gold))}");

                    string Names(List<Item> items)
                    {
                        List<string> names = [];
                        foreach (Item item in items)
                        {
                            names.Add(item.Name);
                        }

                        return string.Join(", ", names);
                    }

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Weapons that remember",
                Prompt = """
                    Write a method `Func<int, int> Sharpened(int edge)` that gives back a lambda adding that edge to the power it's handed. Make a dagger with an edge of 1, a sword with 4 and a greataxe with 6, and print each at power 10:

                    ```text
                    Dagger: 11
                    Sword: 14
                    Greataxe: 16
                    ```
                    """,
                ExpectedOutput = "Dagger: 11\nSword: 14\nGreataxe: 16",
                MustContain = ["Func<int, int> Sharpened(int edge)", "+ edge", "Sharpened(4)"],
                MustNotContain = ["11", "14", "16"],
                Hint = "Sharpened can be one line with two arrows: its own, and the lambda's. The lambda captures edge, so each weapon keeps the edge it was made with.",
                Solution = """
                    Func<int, int> dagger = Sharpened(1);
                    Func<int, int> sword = Sharpened(4);
                    Func<int, int> greataxe = Sharpened(6);

                    Console.WriteLine($"Dagger: {dagger(10)}");
                    Console.WriteLine($"Sword: {sword(10)}");
                    Console.WriteLine($"Greataxe: {greataxe(10)}");

                    Func<int, int> Sharpened(int edge) => power => power + edge;
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: counters",
                Prompt = """
                    Without looking back, write a method `Func<int> MakeCounter()` that gives back a lambda counting 1, 2, 3 and so on, one more each time it's called, with a count of its own. Make one counter for quests and one for rumours, and print:

                    ```text
                    Quest 1
                    Quest 2
                    Rumour 1
                    Quest 3
                    Rumour 2
                    ```
                    """,
                ExpectedOutput = "Quest 1\nQuest 2\nRumour 1\nQuest 3\nRumour 2",
                MustContain = ["Func<int> MakeCounter()", "return () =>"],
                MustNotContain = ["Quest 1", "Rumour 2"],
                Hint = "Inside MakeCounter, declare the count, then return a lambda that adds 1 to it and gives it back. Each call to MakeCounter makes a new count.",
                Solution = """
                    Func<int> nextQuest = MakeCounter();
                    Func<int> nextRumour = MakeCounter();

                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Rumour {nextRumour()}");
                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Rumour {nextRumour()}");

                    Func<int> MakeCounter()
                    {
                        int count = 0;
                        return () =>
                        {
                            count++;
                            return count;
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rage, shared",
                Prompt = """
                    A guardian builds rage as they fight. Write a variable `rage` at 0 and two lambdas that both capture it: an `Action` called `build`, which adds 10, and a `Func<bool>` called `canFrenzy`, which says whether rage is 30 or more. Build rage four times, printing after each:

                    ```text
                    Rage 10, frenzy ready: False
                    Rage 20, frenzy ready: False
                    Rage 30, frenzy ready: True
                    Rage 40, frenzy ready: True
                    ```
                    """,
                ExpectedOutput = "Rage 10, frenzy ready: False\nRage 20, frenzy ready: False\nRage 30, frenzy ready: True\nRage 40, frenzy ready: True",
                MustContain = ["Action build", "Func<bool> canFrenzy", "build()", "canFrenzy()"],
                MustNotContain = ["Rage 10", "ready: True"],
                Hint = "Both lambdas use the same rage, so what build adds, canFrenzy sees. A Func<bool> with no parameters starts () =>.",
                Solution = """
                    int rage = 0;
                    Action build = () => rage += 10;
                    Func<bool> canFrenzy = () => rage >= 30;

                    for (int hit = 1; hit <= 4; hit++)
                    {
                        build();
                        Console.WriteLine($"Rage {rage}, frenzy ready: {canFrenzy()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest board",
                Prompt = """
                    Write a record `Quest(string Id, string Title, int Level, string Zone)` and a board of six quests:

                    - Z01-Q001, Wolves at the mill, level 4, Ashwood
                    - Z01-Q002, The miller's debt, level 6, Ashwood
                    - Z01-Q003, Smoke in the pines, level 9, Ashwood
                    - Z02-Q001, Salt for the dead, level 8, Saltmarsh
                    - Z02-Q002, The drowned bell, level 11, Saltmarsh
                    - Z02-Q003, Eel season, level 7, Saltmarsh

                    The hero is level 6, in Ashwood: keep these in variables `heroLevel` and `zone`. Make one `Predicate<Quest>` called `suitable`, capturing both: a quest suits the hero if it's in their zone and its level is within 2 of theirs. Write a method `Show` that prints the hero's level and zone, then every suitable quest, lowest level first. Call Show, then move the hero to level 9 in Saltmarsh, and call Show again. The same predicate should see the change:

                    ```text
                    Level 6 in Ashwood:
                      Z01-Q001 Wolves at the mill (level 4)
                      Z01-Q002 The miller's debt (level 6)
                    Level 9 in Saltmarsh:
                      Z02-Q003 Eel season (level 7)
                      Z02-Q001 Salt for the dead (level 8)
                      Z02-Q002 The drowned bell (level 11)
                    ```
                    """,
                ExpectedOutput = "Level 6 in Ashwood:\n  Z01-Q001 Wolves at the mill (level 4)\n  Z01-Q002 The miller's debt (level 6)\nLevel 9 in Saltmarsh:\n  Z02-Q003 Eel season (level 7)\n  Z02-Q001 Salt for the dead (level 8)\n  Z02-Q002 The drowned bell (level 11)",
                MustContain = ["Predicate<Quest> suitable", "== zone", "heroLevel = 9;", ".FindAll(suitable)"],
                MustNotContain = ["Level 6 in", "Z01-Q001 Wolves"],
                Hint = "Math.Abs(quest.Level - heroLevel) <= 2 is \"within 2\" (lesson 1.10.3). In Show, FindAll(suitable) gives the quests, and Sort and ForEach with lambdas do the rest.",
                Solution = """
                    List<Quest> board =
                    [
                        new Quest("Z01-Q001", "Wolves at the mill", 4, "Ashwood"),
                        new Quest("Z01-Q002", "The miller's debt", 6, "Ashwood"),
                        new Quest("Z01-Q003", "Smoke in the pines", 9, "Ashwood"),
                        new Quest("Z02-Q001", "Salt for the dead", 8, "Saltmarsh"),
                        new Quest("Z02-Q002", "The drowned bell", 11, "Saltmarsh"),
                        new Quest("Z02-Q003", "Eel season", 7, "Saltmarsh")
                    ];

                    int heroLevel = 6;
                    string zone = "Ashwood";
                    Predicate<Quest> suitable = quest => quest.Zone == zone && Math.Abs(quest.Level - heroLevel) <= 2;

                    Show();
                    heroLevel = 9;
                    zone = "Saltmarsh";
                    Show();

                    void Show()
                    {
                        Console.WriteLine($"Level {heroLevel} in {zone}:");
                        List<Quest> found = board.FindAll(suitable);
                        found.Sort((a, b) => a.Level.CompareTo(b.Level));
                        found.ForEach(quest => Console.WriteLine($"  {quest.Id} {quest.Title} (level {quest.Level})"));
                    }

                    record Quest(string Id, string Title, int Level, string Zone);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.6.d1",
                Prompt = """
                    This program should print `Gold left: 25`, but it doesn't compile: error **CS1628**, because a lambda can't use a ref parameter of the method around it. Keep the lambda: copy the purse into a local variable, let the lambda change that, and copy it back.
                    """,
                BrokenCode = """
                    int gold = 50;
                    Spend(ref gold, [10, 15]);
                    Console.WriteLine($"Gold left: {gold}");

                    void Spend(ref int purse, List<int> prices)
                    {
                        prices.ForEach(price => purse -= price);
                    }
                    """,
                ExpectedOutput = "Gold left: 25",
                Hint = "A ref parameter is really the caller's variable, which a closure can't keep alive. A local variable inside Spend can be captured; afterwards, purse = left; hands the result back.",
                Solution = """
                    int gold = 50;
                    Spend(ref gold, [10, 15]);
                    Console.WriteLine($"Gold left: {gold}");

                    void Spend(ref int purse, List<int> prices)
                    {
                        int left = purse;
                        prices.ForEach(price => left -= price);
                        purse = left;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.6.d2",
                Prompt = """
                    The old sword was made when the bonus was 2, and the blessed sword after it rose to 7, so this program should print `Old sword: 12` and `Blessed sword: 17`. It prints 17 for both. Give each sword a bonus variable of its own.
                    """,
                BrokenCode = """
                    int bonus = 2;
                    Func<int, int> oldSword = power => power + bonus;

                    bonus = 7;
                    Func<int, int> blessedSword = power => power + bonus;

                    Console.WriteLine($"Old sword: {oldSword(10)}");
                    Console.WriteLine($"Blessed sword: {blessedSword(10)}");
                    """,
                ExpectedOutput = "Old sword: 12\nBlessed sword: 17",
                Hint = "Both lambdas capture the same bonus, and see its latest value, 7. Two variables that never change, one for each sword, keep the two bonuses apart.",
                Solution = """
                    int oldBonus = 2;
                    Func<int, int> oldSword = power => power + oldBonus;

                    int blessedBonus = 7;
                    Func<int, int> blessedSword = power => power + blessedBonus;

                    Console.WriteLine($"Old sword: {oldSword(10)}");
                    Console.WriteLine($"Blessed sword: {blessedSword(10)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a captured variable?",
                null,
                ["A variable from outside a lambda that the lambda uses; it sees the variable's latest value", "A copy of a variable, taken when the lambda is made", "One of the lambda's parameters", "A variable that can't change once a lambda uses it"],
                0,
                "The lambda uses the variable itself. There's no copy, so changes either way are seen by both."),
            new QuizQuestion(
                "What does this print?",
                "int potions = 3;\nAction drink = () => potions--;\ndrink();\nConsole.WriteLine(potions);",
                ["2", "3", "It doesn't compile", "0"],
                0,
                "drink changes the captured potions itself, so the line after it sees 2."),
            new QuizQuestion(
                "What is a closure?",
                null,
                ["A lambda together with the variables from outside it that it uses, which it keeps alive and shares", "A lambda marked static", "The closing brace of a block", "A method that ends the program"],
                0,
                "The lambda and its captured variables travel together. As long as the delegate is kept, so are the variables."),
            new QuizQuestion(
                "How long does a captured variable live?",
                null,
                ["As long as the lambdas that use it, even after its method has finished", "Until the line after the lambda", "Until its method finishes, then it's gone", "Until the program ends, always"],
                0,
                "That's why a method can give back a lambda that remembers something, like MakeCounter's count."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "void Pay(ref int purse)\n{\n    Action pay = () => purse -= 5;\n}",
                ["A lambda can't capture a ref parameter of the method around it: CS1628", "An Action can't change a number", "purse needs a type in the lambda", "pay is never called"],
                0,
                "A ref parameter is the caller's own variable, which the lambda couldn't keep alive. Copy it into a local first."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.6.c1", "What is a captured variable?", "A variable from outside a lambda that the lambda uses. It's the variable itself, so the lambda always sees its latest value."),
            new RecapCard("3.6.6.c2", "What is a closure?", "A lambda together with the outside variables it uses, which it keeps alive and shares with everything else that uses them."),
            new RecapCard("3.6.6.c3", "How can a method give back a lambda that remembers something?", "Let the lambda capture a parameter or a local: Func<int, int> Empower(int bonus) => power => power + bonus;. Each call's bonus lives on in its lambda."),
            new RecapCard("3.6.6.c4", "Can two lambdas share one variable?", "Yes. If both capture it, a change made through one is seen by the other."),
        ],
    };

    private static LessonContent ClosureGotchas() => new()
    {
        LessonId = "3.6.7",
        Concept = """
            A closure captures variables, not values (lesson 3.6.6). Most of the time that's exactly what you want. A few times it isn't, and then the program compiles and runs without a word of complaint while doing the wrong thing. This lesson is about those times, and the most famous of them is a loop.

            **The classic trap.** Here's one label per slot on an action bar, each made by a lambda in a for loop and kept to be shown later:

            ```
            List<Func<string>> labels = [];
            for (int i = 0; i < 3; i++)
            {
                labels.Add(() => $"Slot {i}");
            }

            foreach (Func<string> label in labels)
            {
                Console.WriteLine(label());
            }
            ```

            ```text
            Slot 3
            Slot 3
            Slot 3
            ```

            Not 0, 1 and 2. A for loop's variable is declared once, before the first pass, and changed by `i++` after each one. There's only one `i`, and all three lambdas capture it. They don't run until the loop has finished, and by then i is 3: the value that stopped the loop.

            Think of three travellers each handed the same note: "your room is whatever number is on the board". They all read the board later, at the same moment, so they all go to the same room. To give each one their own room, write each number on a card of their own.

            **The fix: a fresh variable on each pass.** A variable declared inside the loop's block is new on every pass (lesson 1.13.7). Copy i into one, and capture that instead:

            ```
            for (int i = 0; i < 3; i++)
            {
                int slot = i;
                labels.Add(() => $"Slot {slot}");
            }
            ```

            Each lambda now has a slot of its own, and they print 0, 1 and 2.

            **foreach is safe.** A foreach loop's variable is new on every pass, so each lambda made inside it captures its own:

            ```
            string[] names = ["Slash", "Stab", "Bash"];
            foreach (string name in names)
            {
                labels.Add(() => $"Ready: {name}");
            }
            ```

            Each of those lambdas keeps its own name.

            **Called now, or called later?** The trap only bites when a lambda is kept and called after the variable has moved on. A lambda handed to Find, Exists or RemoveAll runs straight away, during the same pass, while i still has that pass's value, so capturing the counter there is fine.

            **Two more traps:**

            - **Shared by accident.** Lambdas that capture one variable share it. Two counters made in the same block with the same count variable count together. Give each its own, for example by making each in its own call to a method, as MakeCounter did in lesson 3.6.6.
            - **Kept alive.** A closure keeps everything it captures alive, and everything those variables refer to, for as long as the delegate is kept. A lambda stored for the whole game that captures a huge list keeps the whole list in memory. Capture only what you need. Unit 3.7 comes back to this.

            **The rules:**

            1. A lambda sees a captured variable's value when it's called, not when it was made.
            2. A for loop has one counter for all its passes. Every lambda made in the loop shares it.
            3. To give each lambda its own value, copy the counter into a variable declared inside the loop's block, and capture the copy.
            4. A foreach loop's variable is new on each pass, so it's safe to capture.
            5. Capture only what you need: whatever a closure captures stays alive with it.

            **Common mistakes:** none of these give an error or a warning, which is what makes them traps.

            - Capturing a for loop's counter in lambdas that run after the loop, and getting the counter's last value from every one. If the lambda also uses the counter as an index, the program stops with an IndexOutOfRangeException, because the last value is one past the end.
            - Copying the counter into a variable declared before the loop. That's still one variable for all the passes, so it's the same trap.
            - Expecting a lambda made earlier to keep an earlier value. If a value must stay as it was, keep it in a variable that never changes.
            """,
        UnderTheHood = """
            **Why one variable.** `for (int i = 0; i < 3; i++)` declares i once, outside the block that repeats, so the hidden object that holds it (lesson 3.6.6) is made once, before the first pass. The loop's block is a block of its own, which starts again on every pass, so the variables declared in it get a new hidden object each time. That's the whole difference between i and slot.

            **The foreach change.** Before C# 5, in 2012, a foreach loop's variable was also declared outside the repeating block, and capturing it set the same trap. So many programmers were caught out that the C# team changed the language, which they very rarely do: foreach's variable moved inside. The for loop kept its old behaviour, because its variable really is one variable that the loop changes: the `i++` changes the same i that the next test reads. You may still meet old articles warning about foreach.

            **Shared hidden objects.** When several lambdas in one block capture variables from it, the compiler gives them one hidden object between them. So a small lambda can keep a big list alive because a different lambda, made in the same block, captured that list. It's one more reason to keep lambdas that will be stored for a long time in small methods of their own.

            **Keep stored lambdas simple.** A lambda kept for later, in a list, a field or a record, is where all these traps wait. Before storing one, ask what it captures, and whether those variables will still hold what you expect when it runs.
            """,
        Examples =
        [
            new WorkedExample(
                "The trap, and the fix",
                """
                List<Func<string>> trapped = [];
                List<Func<string>> safe = [];

                for (int i = 0; i < 3; i++)
                {
                    trapped.Add(() => $"Slot {i}");

                    int slot = i;
                    safe.Add(() => $"Slot {slot}");
                }

                Console.WriteLine("Capturing i:");
                trapped.ForEach(show => Console.WriteLine($"  {show()}"));
                Console.WriteLine("Capturing a copy:");
                safe.ForEach(show => Console.WriteLine($"  {show()}"));
                """,
                """
                This prints:

                ```text
                Capturing i:
                  Slot 3
                  Slot 3
                  Slot 3
                Capturing a copy:
                  Slot 0
                  Slot 1
                  Slot 2
                ```

                Both lists are filled in the same loop. The trapped lambdas all capture the loop's one i, which is 3 by the time they run. The safe lambdas each capture a slot declared inside the block, a new variable on every pass, holding that pass's value.

                **Try this:** declare `int slot = 0;` before the loop instead, and keep `slot = i;` inside it. Now the safe list goes wrong too: there's only one slot, and every lambda prints the last value it was given, 2.
                """),
            new WorkedExample(
                "foreach gives each lambda its own",
                """
                (string Name, int Bonus)[] table = [("Slash", 2), ("Stab", 4), ("Bash", 6)];
                List<Ability> bar = [];

                foreach ((string name, int bonus) in table)
                {
                    bar.Add(new Ability(name, power => power + bonus));
                }

                foreach (Ability ability in bar)
                {
                    Console.WriteLine($"{ability.Name}: {ability.Damage(10)}");
                }

                record Ability(string Name, Func<int, int> Damage);
                """,
                """
                This prints:

                ```text
                Slash: 12
                Stab: 14
                Bash: 16
                ```

                The table is an array of tuples (lesson 1.16.5), and the foreach takes each one apart into name and bonus (lesson 1.16.6). Those are new variables on every pass, so each ability's lambda captures its own bonus. This is the safe way to build a list of lambdas from a table.

                **Try this:** add a Kick with a bonus of 8 to the table.
                """),
            new WorkedExample(
                "Called now is safe",
                """
                List<int> rolls = [3, 6, 2, 6, 5];

                for (int face = 1; face <= 6; face++)
                {
                    int count = rolls.FindAll(roll => roll == face).Count;
                    if (count > 0)
                    {
                        Console.WriteLine($"{face}: {count}");
                    }
                }
                """,
                """
                This prints:

                ```text
                2: 1
                3: 1
                5: 1
                6: 2
                ```

                The lambda captures the for loop's counter, face, and that's fine here. FindAll calls the lambda straight away, on every roll, during this pass, while face still has this pass's value. Nothing keeps the lambda afterwards, so it never sees face change.

                **Try this:** count only the rolls above face instead, with `roll > face`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Func<int>> rolls = [];
                for (int i = 1; i <= 3; i++)
                {
                    rolls.Add(() => i * 10);
                }

                Console.WriteLine(rolls[0]());
                """,
                "What does this print?",
                ["40", "10", "30", "0"],
                0,
                "Every lambda captures the loop's one i. The loop stops when i reaches 4, so when rolls[0] runs, i is 4, and 4 × 10 is 40."),
            new PredictQuestion(
                """
                List<Func<int>> rolls = [];
                int[] faces = [1, 2, 3];
                foreach (int face in faces)
                {
                    rolls.Add(() => face * 10);
                }

                Console.WriteLine(rolls[0]());
                """,
                "What does this print?",
                ["10", "30", "40", "0"],
                0,
                "A foreach loop's variable is new on every pass, so the first lambda keeps the first face, 1."),
            new PredictQuestion(
                """
                List<Func<int>> slots = [];
                int copy;
                for (int i = 0; i < 3; i++)
                {
                    copy = i;
                    slots.Add(() => copy);
                }

                Console.WriteLine(slots[0]());
                """,
                "What does this print?",
                ["2", "0", "3", "It doesn't compile: copy might not have a value"],
                0,
                "copy is declared before the loop, so it's one variable for every pass. The last pass sets it to 2, and every lambda sees that."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Fix the slots",
                Prompt = """
                    This program should label each slot of the action bar, but every lambda captures the loop's counter, so by the time they run it's past the end of the array, and the program stops with an IndexOutOfRangeException. Inside the loop, copy i into a variable called `slot`, and use that in the lambda instead. It should print:

                    ```text
                    Slot 1: Slash
                    Slot 2: Stab
                    Slot 3: Bash
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Slash", "Stab", "Bash"];
                    List<Func<string>> bar = [];

                    for (int i = 0; i < names.Length; i++)
                    {
                        bar.Add(() => $"Slot {i + 1}: {names[i]}");
                    }

                    foreach (Func<string> label in bar)
                    {
                        Console.WriteLine(label());
                    }
                    """,
                ExpectedOutput = "Slot 1: Slash\nSlot 2: Stab\nSlot 3: Bash",
                MustContain = ["for (int i = 0;", "int slot = i;"],
                MustNotContain = ["Slot 1: Slash"],
                Hint = "A variable declared inside the loop's braces is new on every pass. Declare it before the lambda, and let the lambda use only it, not i.",
                Solution = """
                    string[] names = ["Slash", "Stab", "Bash"];
                    List<Func<string>> bar = [];

                    for (int i = 0; i < names.Length; i++)
                    {
                        int slot = i;
                        bar.Add(() => $"Slot {slot + 1}: {names[slot]}");
                    }

                    foreach (Func<string> label in bar)
                    {
                        Console.WriteLine(label());
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e2",
                Tier = ExerciseTier.Core,
                Title = "foreach, safely",
                Prompt = """
                    Write a program with the moves Slash, Stab and Bash in an array, and an empty `List<Action>` called `moves`. In a foreach loop over the names, add a lambda to the list for each one, which prints `You use NAME.`. After the loop, call every action in the list:

                    ```text
                    You use Slash.
                    You use Stab.
                    You use Bash.
                    ```
                    """,
                ExpectedOutput = "You use Slash.\nYou use Stab.\nYou use Bash.",
                MustContain = ["List<Action> moves", "foreach (string ", "moves.Add(() =>"],
                MustNotContain = ["You use Slash", "for (int"],
                Hint = "The foreach loop's variable is new on every pass, so each lambda can capture it safely. To call them all afterwards, moves.ForEach(move => move()); works, or a second foreach.",
                Solution = """
                    string[] names = ["Slash", "Stab", "Bash"];
                    List<Action> moves = [];

                    foreach (string name in names)
                    {
                        moves.Add(() => Console.WriteLine($"You use {name}."));
                    }

                    moves.ForEach(move => move());
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Three swords, three edges",
                Prompt = """
                    Write a program with the edges 1, 3 and 5 in an array `edges`, and an empty `List<Func<int, int>>` called `swords`. With a for loop over the edges, add a lambda for each that adds its edge to the power it's handed: copy each edge into a variable declared inside the loop, and capture that. Then print each sword at power 10, with a second loop:

                    ```text
                    Sword 1: 11
                    Sword 2: 13
                    Sword 3: 15
                    ```
                    """,
                ExpectedOutput = "Sword 1: 11\nSword 2: 13\nSword 3: 15",
                MustContain = ["for (int ", "List<Func<int, int>> swords", "swords.Add("],
                MustNotContain = ["11", "13", "15", "foreach"],
                Hint = "Inside the first loop: int edge = edges[i];, then swords.Add(power => power + edge);. Capturing edges[i] directly would read i after the loop, when it's past the end.",
                Solution = """
                    int[] edges = [1, 3, 5];
                    List<Func<int, int>> swords = [];

                    for (int i = 0; i < edges.Length; i++)
                    {
                        int edge = edges[i];
                        swords.Add(power => power + edge);
                    }

                    for (int i = 0; i < swords.Count; i++)
                    {
                        Console.WriteLine($"Sword {i + 1}: {swords[i](10)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Count now, not later",
                Prompt = """
                    Capturing a for loop's counter is safe when the lambda runs straight away. Write a program with the rolls 4, 6, 1, 6, 6 and 3 in a List<int>. With a for loop over the faces 1 to 6, use FindAll with a lambda that captures the face to count how many rolls show it, and print the faces that were rolled at least once:

                    ```text
                    1: 1
                    3: 1
                    4: 1
                    6: 3
                    ```
                    """,
                ExpectedOutput = "1: 1\n3: 1\n4: 1\n6: 3",
                MustContain = ["for (int ", ".FindAll(", "=>"],
                MustNotContain = ["6: 3"],
                Hint = "rolls.FindAll(roll => roll == face).Count is how many rolls match this pass's face. FindAll calls the lambda during the pass, so it sees the right face.",
                Solution = """
                    List<int> rolls = [4, 6, 1, 6, 6, 3];

                    for (int face = 1; face <= 6; face++)
                    {
                        int count = rolls.FindAll(roll => roll == face).Count;
                        if (count > 0)
                        {
                            Console.WriteLine($"{face}: {count}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two counters, one count",
                Prompt = """
                    These two counters should count separately, quests and rumours, but they share one count, so the rumour comes out as 3. Write a method `Func<int> MakeCounter()` that gives each counter a count of its own, and make both counters with it. It should print:

                    ```text
                    Quest 1
                    Quest 2
                    Rumour 1
                    Quest 3
                    ```
                    """,
                StarterCode = """
                    int count = 0;
                    Func<int> nextQuest = () => ++count;
                    Func<int> nextRumour = () => ++count;

                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Rumour {nextRumour()}");
                    Console.WriteLine($"Quest {nextQuest()}");
                    """,
                ExpectedOutput = "Quest 1\nQuest 2\nRumour 1\nQuest 3",
                MustContain = ["Func<int> MakeCounter()", "MakeCounter();"],
                MustNotContain = ["Quest 1", "Rumour 1"],
                Hint = "Move the count into MakeCounter, and give back the lambda from there. Each call runs MakeCounter's body afresh, so each lambda captures a count of its own.",
                Solution = """
                    Func<int> nextQuest = MakeCounter();
                    Func<int> nextRumour = MakeCounter();

                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Quest {nextQuest()}");
                    Console.WriteLine($"Rumour {nextRumour()}");
                    Console.WriteLine($"Quest {nextQuest()}");

                    Func<int> MakeCounter()
                    {
                        int count = 0;
                        return () => ++count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the trap and the fix",
                Prompt = """
                    Without looking back, write a for loop, `for (int i = 1; i <= 3; i++)`, that adds two `Func<int>` lambdas on each pass: one to a list called `trapped`, which gives back i × 10, capturing i itself, and one to a list called `safe`, which gives back the same from a copy of i declared inside the loop. Then write a method `string Results(List<Func<int>> makers)` that calls each one and joins the answers with spaces, and print:

                    ```text
                    Trapped: 40 40 40
                    Safe: 10 20 30
                    ```
                    """,
                ExpectedOutput = "Trapped: 40 40 40\nSafe: 10 20 30",
                MustContain = ["for (int i = 1; i <= 3; i++)", "() => i * 10", "string Results(List<Func<int>> makers)"],
                MustNotContain = ["40 40 40", "10 20 30"],
                Hint = "The loop stops when i reaches 4, and that's what the trapped lambdas see. In Results, add each maker().ToString() to a List<string>, then string.Join(\" \", ...).",
                Solution = """
                    List<Func<int>> trapped = [];
                    List<Func<int>> safe = [];

                    for (int i = 1; i <= 3; i++)
                    {
                        trapped.Add(() => i * 10);

                        int copy = i;
                        safe.Add(() => copy * 10);
                    }

                    Console.WriteLine($"Trapped: {Results(trapped)}");
                    Console.WriteLine($"Safe: {Results(safe)}");

                    string Results(List<Func<int>> makers)
                    {
                        List<string> answers = [];
                        makers.ForEach(maker => answers.Add(maker().ToString()));
                        return string.Join(" ", answers);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Spells from a table",
                Prompt = """
                    Write a record `Spell(string Name, int Cost, Func<int, int> Effect)`, where Effect takes a target's health and gives back its health after the spell. Build a `List<Spell>` from this table of tuples with a foreach loop, giving each spell a lambda that takes its damage off the health, never going below 0:

                    ```
                    (string Name, int Cost, int Damage)[] table = [("Spark", 1, 4), ("Firebolt", 3, 9), ("Inferno", 6, 25)];
                    ```

                    Then cast each spell at a target with 20 health:

                    ```text
                    Spark (1 mana): 20 health becomes 16
                    Firebolt (3 mana): 20 health becomes 11
                    Inferno (6 mana): 20 health becomes 0
                    ```
                    """,
                ExpectedOutput = "Spark (1 mana): 20 health becomes 16\nFirebolt (3 mana): 20 health becomes 11\nInferno (6 mana): 20 health becomes 0",
                MustContain = ["record Spell(string Name, int Cost, Func<int, int> Effect)", "foreach (", "Math.Max(0, "],
                MustNotContain = ["becomes 16", "for (int"],
                Hint = "Take each tuple apart in the foreach, as in the second example. Its damage is a new variable on every pass, so the lambda health => Math.Max(0, health - damage) keeps the right one.",
                Solution = """
                    (string Name, int Cost, int Damage)[] table = [("Spark", 1, 4), ("Firebolt", 3, 9), ("Inferno", 6, 25)];
                    List<Spell> book = [];

                    foreach ((string name, int cost, int damage) in table)
                    {
                        book.Add(new Spell(name, cost, health => Math.Max(0, health - damage)));
                    }

                    foreach (Spell spell in book)
                    {
                        Console.WriteLine($"{spell.Name} ({spell.Cost} mana): 20 health becomes {spell.Effect(20)}");
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The volleys",
                Prompt = """
                    Archers plan three volleys before the battle, to fire later. The arrows for each volley are in an array, `[3, 5, 2]`, and the archers share one quiver of 9 arrows. Write a program with a `List<Action>` called `volleys`, filled by a for loop: each action fires its volley's arrows, or as many as are left in the quiver, takes them from the quiver, and prints the line below. Each volley must keep its own number and its own arrows, so copy them into variables declared inside the loop; the quiver is shared on purpose. Print `The archers take aim...`, fire every volley, then print what's left:

                    ```text
                    The archers take aim...
                    Volley 1: 3 of 3 arrows, 6 left
                    Volley 2: 5 of 5 arrows, 1 left
                    Volley 3: 1 of 2 arrows, 0 left
                    Quiver after the battle: 0
                    ```
                    """,
                ExpectedOutput = "The archers take aim...\nVolley 1: 3 of 3 arrows, 6 left\nVolley 2: 5 of 5 arrows, 1 left\nVolley 3: 1 of 2 arrows, 0 left\nQuiver after the battle: 0",
                MustContain = ["for (int ", "List<Action> volleys", "quiver -="],
                MustNotContain = ["Volley 1:", "6 left"],
                Hint = "Inside the loop, before the lambda: int round = i + 1; and int arrows = perRound[i];. The lambda is a statement lambda: Math.Min(arrows, quiver) is how many it can fire.",
                Solution = """
                    int[] perRound = [3, 5, 2];
                    int quiver = 9;
                    List<Action> volleys = [];

                    for (int i = 0; i < perRound.Length; i++)
                    {
                        int round = i + 1;
                        int arrows = perRound[i];
                        volleys.Add(() =>
                        {
                            int fired = Math.Min(arrows, quiver);
                            quiver -= fired;
                            Console.WriteLine($"Volley {round}: {fired} of {arrows} arrows, {quiver} left");
                        });
                    }

                    Console.WriteLine("The archers take aim...");
                    volleys.ForEach(volley => volley());
                    Console.WriteLine($"Quiver after the battle: {quiver}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.7.d1",
                Prompt = """
                    This program should print three shop buttons, but it stops with an IndexOutOfRangeException, Index was outside the bounds of the array. Fix the loop so each button keeps its own item:

                    ```text
                    Buy Torch for 2 gold
                    Buy Rope for 5 gold
                    Buy Lantern for 12 gold
                    ```
                    """,
                BrokenCode = """
                    string[] wares = ["Torch", "Rope", "Lantern"];
                    int[] prices = [2, 5, 12];
                    List<Func<string>> buttons = [];

                    for (int i = 0; i < wares.Length; i++)
                    {
                        buttons.Add(() => $"Buy {wares[i]} for {prices[i]} gold");
                    }

                    foreach (Func<string> button in buttons)
                    {
                        Console.WriteLine(button());
                    }
                    """,
                ExpectedOutput = "Buy Torch for 2 gold\nBuy Rope for 5 gold\nBuy Lantern for 12 gold",
                Hint = "The buttons run after the loop, when i is 3: one past the end. A variable declared inside the loop's block is new on every pass.",
                Solution = """
                    string[] wares = ["Torch", "Rope", "Lantern"];
                    int[] prices = [2, 5, 12];
                    List<Func<string>> buttons = [];

                    for (int i = 0; i < wares.Length; i++)
                    {
                        int item = i;
                        buttons.Add(() => $"Buy {wares[item]} for {prices[item]} gold");
                    }

                    foreach (Func<string> button in buttons)
                    {
                        Console.WriteLine(button());
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.7.d2",
                Prompt = """
                    This program should print `Slot 1`, `Slot 2` and `Slot 3`, but it prints `Slot 3` three times, even though it copies the counter. Fix where the copy is declared.
                    """,
                BrokenCode = """
                    List<Func<int>> slots = [];
                    int slot;
                    for (int i = 0; i < 3; i++)
                    {
                        slot = i + 1;
                        slots.Add(() => slot);
                    }

                    slots.ForEach(get => Console.WriteLine($"Slot {get()}"));
                    """,
                ExpectedOutput = "Slot 1\nSlot 2\nSlot 3",
                Hint = "slot is declared before the loop, so it's one variable that every pass changes. Declared inside the loop's braces, it would be new on every pass.",
                Solution = """
                    List<Func<int>> slots = [];
                    for (int i = 0; i < 3; i++)
                    {
                        int slot = i + 1;
                        slots.Add(() => slot);
                    }

                    slots.ForEach(get => Console.WriteLine($"Slot {get()}"));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why do all three lambdas print Slot 3?",
                "List<Func<string>> labels = [];\nfor (int i = 0; i < 3; i++)\n{\n    labels.Add(() => $\"Slot {i}\");\n}",
                ["There's one i for the whole loop, and every lambda captures it; when they run, the loop has finished and i is 3", "A list keeps only the last lambda added", "Lambdas can't be made in a loop", "$\"...\" is worked out after the loop"],
                0,
                "A for loop's counter is one variable. The lambdas read it when they're called, after the loop has left it at 3."),
            new QuizQuestion(
                "Which loop's variable is new on every pass?",
                null,
                ["foreach's", "for's", "A while loop's counter, declared before it", "None of them"],
                0,
                "Since C# 5, a foreach loop's variable is declared inside the repeating part, so each pass has its own."),
            new QuizQuestion(
                "How do you fix a for loop whose stored lambdas all see the counter's last value?",
                null,
                ["Copy the counter into a variable declared inside the loop's block, and capture the copy", "Copy it into a variable declared before the loop", "Write ++i instead of i++", "Store the lambdas in an array instead of a list"],
                0,
                "Only a variable declared inside the block is new on every pass. One declared before the loop is shared, like the counter."),
            new QuizQuestion(
                "Is capturing level here a bug?",
                "for (int level = 1; level <= 3; level++)\n{\n    Console.WriteLine(party.Exists(hero => hero.Level == level));\n}",
                ["No: Exists calls the lambda straight away, while level still has this pass's value", "Yes: every call sees 4", "Yes: it doesn't compile", "No: Exists copies the whole list first"],
                0,
                "The trap only bites lambdas that are kept and called later. This one runs and is finished within the pass."),
            new QuizQuestion(
                "What can a long-lived closure cost you?",
                null,
                ["Memory: everything it captures, and everything that refers to, stays alive as long as it does", "Speed: it runs again every frame", "Nothing at all", "It clears its captured variables when the method ends"],
                0,
                "A closure keeps its variables alive. Capture only what the lambda needs."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.7.c1", "Why do lambdas made in a for loop often all see the same value?", "The loop has one counter for all its passes, and they all capture it. When they run, after the loop, it holds its last value."),
            new RecapCard("3.6.7.c2", "How do you give each lambda made in a for loop its own value?", "Copy the counter into a variable declared inside the loop's block, and capture the copy: int slot = i;."),
            new RecapCard("3.6.7.c3", "Is a foreach loop's variable safe to capture?", "Yes. Since C# 5, it's a new variable on every pass."),
            new RecapCard("3.6.7.c4", "When is capturing a loop's counter safe?", "When the lambda runs straight away, during the same pass, as with Find, Exists or RemoveAll, and isn't kept."),
        ],
    };

    private static LessonContent StaticLambdas() => new()
    {
        LessonId = "3.6.8",
        Concept = """
            Captures are easy to make without noticing: mention one variable from outside, and the lambda captures it. Usually that's fine. But some lambdas are meant to depend only on what they're handed, such as a rule in the game's rule book, and for them a capture would be a bug waiting to happen. A **static lambda** is a lambda marked static, which can't use variables from outside it, so it can't capture one by accident.

            **The smallest program:**

            ```
            Func<int, int> stab = static power => power * 2;
            Console.WriteLine(stab(10));
            ```

            ```text
            20
            ```

            **Piece by piece:**

            - `static` goes in front of the lambda's parameters. That's the only change.
            - The lambda can still use its own parameters and its own variables, and anything that's static or constant: Console, Math, a const, or a static method or field of a class.
            - If it uses a local variable from outside, or a parameter of the method around it, it doesn't compile.

            **Why you'd want it.** It's a promise the compiler checks. A reader who sees static knows the lambda's answer depends only on what it's handed, so storing it, sharing it or calling it much later can't change what it does: none of lesson 3.6.7's traps can happen. And if someone later adds a capture by mistake, the compiler stops them on the spot.

            Think of a sealed recipe box: "use only what's in this box". A cook following it can't reach for whatever happens to be on the counter, so the dish comes out the same in any kitchen.

            **What it can and can't use:**

            ```
            const int Bonus = 3;
            int luck = 5;

            Func<int, int> steady = static power => power + Bonus;
            Func<int, int> lucky = power => power + luck;
            ```

            steady uses a const, which is fine: a const is a fixed value written into the code, not a variable (lesson 1.10.9), so there's nothing to capture. lucky captures the variable luck, so it can't be static: `static power => power + luck` is **CS8820**, A static anonymous function cannot contain a reference to 'luck'.

            **Inside a class.** A lambda in an instance method that uses the object's own fields or properties captures `this`, the object itself (lesson 2.1.8). A static lambda can't do that either: **CS8821**, A static anonymous function cannot contain a reference to 'this' or 'base'.

            **Pass it in instead.** When a static lambda needs a value that changes, make it a parameter, and hand it over at the call: `static (power, bonus) => power + bonus`, called as `attack(10, bonus)`. Now every value it uses is right there in the call.

            **When to use it.** On lambdas that are meant to be rules: worked out from their parameters alone. Some programmers write static on every lambda that doesn't need to capture, so a capture can never creep in; others leave it off short lambdas whose captures are easy to see. Either is fine. What matters is that a capture is always something you meant.

            **The rules:**

            1. Write static before a lambda's parameters: `static power => power * 2`.
            2. A static lambda can use its parameters, its own variables, consts and static members.
            3. It can't use local variables or parameters from outside it, or the object's own members.
            4. When it needs a value from outside, hand it in as a parameter.
            5. Taking static off a lambda that compiles never changes what it does.

            **Common mistakes:**

            - Capturing in a static lambda: **CS8820**. Hand the value in as a parameter, or take static off if the capture is meant.
            - Using the object's own members in a static lambda inside a class: **CS8821**.
            - Forgetting that a delegate in a local variable is a variable too. A static lambda can't call `halve(gold)` when halve is a Func held by a local variable.
            - Expecting static to make a lambda faster by itself. It only stops captures; the next section explains why that can still matter.
            """,
        UnderTheHood = """
            **What a capture costs.** A lambda that captures needs a hidden object to hold its variables (lesson 3.6.6), and a new delegate each time the code that makes it runs. A lambda that captures nothing needs neither: today's C# compiler makes its delegate once, keeps it in a hidden static field, and hands out the same delegate every time that line runs.

            **So what does static add?** Not speed by itself: a lambda that compiles with static captures nothing anyway, and the language promises that taking static off it changes nothing about what the program does. What static adds is the check. In code that runs over and over, every turn of a fight or every frame in a game engine, one accidental capture means a new object every time, and the garbage collector (lesson 2.11.2) has to clear them all away. A static lambda makes sure that can't creep in unnoticed.

            **Static local functions.** Local functions can be marked static too, with the same rule (lesson 1.13.6 mentioned it): `static int Halve(int gold) => gold / 2;` can use its own parameters and variables, consts and static members, but nothing else from the method around it. Static local functions came in C# 8, in 2019, and static lambdas a year later, in C# 9.

            **Lambdas inside a static lambda.** A lambda written inside a static lambda may capture the static lambda's own parameters and variables, but nothing from further out. The rule is about the world outside the static lambda, not about what happens inside it.
            """,
        Examples =
        [
            new WorkedExample(
                "Rules that stand alone",
                """
                Func<int, int> stab = static power => power * 2;
                Func<int, int, int> buy = static (price, count) => price * count;
                Action<string> announce = static line => Console.WriteLine($"> {line}");

                announce($"A stab at 10 deals {stab(10)}.");
                announce($"Three ropes at 5 cost {buy(5, 3)} gold.");
                """,
                """
                This prints:

                ```text
                > A stab at 10 deals 20.
                > Three ropes at 5 cost 15 gold.
                ```

                All three lambdas are static, and all three compile, because each uses only its own parameters and Console, which is static. static goes before the parameters, whether there's one without brackets or several in brackets.

                **Try this:** add `int bonus = 2;` at the top and `+ bonus` to stab's body. Read the error, then take the bonus out again.
                """),
            new WorkedExample(
                "Consts and static members are fine",
                """
                const int Armour = 4;
                List<int> hits = [10, 3, 7];

                hits.ForEach(static hit => Console.WriteLine($"A hit of {hit}: {Math.Max(1, hit - Armour)} gets through, {Rules.Describe(hit)}"));

                static class Rules
                {
                    public const int Heavy = 8;

                    public static string Describe(int hit) => hit >= Heavy ? "a heavy blow" : "a light blow";
                }
                """,
                """
                This prints:

                ```text
                A hit of 10: 6 gets through, a heavy blow
                A hit of 3: 1 gets through, a light blow
                A hit of 7: 3 gets through, a light blow
                ```

                The static lambda uses a const from the code around it, Armour, a static method of Math, and a static method of a static class, Rules (lesson 1.13.1). None of them is a variable, so nothing is captured, and static is happy.

                **Try this:** change `const int Armour = 4;` to `int Armour = 4;`. It's now a variable, and the static lambda can't use it.
                """),
            new WorkedExample(
                "Hand it in instead of capturing",
                """
                int bonus = 3;

                Func<int, int> captures = power => power + bonus;
                Func<int, int, int> handedIn = static (power, extra) => power + extra;

                Console.WriteLine(captures(10));
                Console.WriteLine(handedIn(10, bonus));

                bonus = 5;
                Console.WriteLine(captures(10));
                Console.WriteLine(handedIn(10, bonus));
                """,
                """
                This prints:

                ```text
                13
                13
                15
                15
                ```

                Both give the same answers, but in different ways. captures reads bonus from outside, so what it does depends on where bonus is when it runs. handedIn is static: it can't see bonus at all, so the caller hands it over, and every call says exactly what it uses.

                **Try this:** call `handedIn(10, 0)`. A static lambda can't be surprised by a variable it never sees.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int bonus = 3;
                Func<int, int> attack = static power => power + bonus;
                Console.WriteLine(attack(10));
                """,
                "What happens?",
                ["It doesn't compile: CS8820, because a static lambda can't use the variable bonus", "It prints 13", "It prints 10", "It compiles, and bonus is treated as 0"],
                0,
                "bonus is a local variable from outside the lambda, and static forbids capturing it."),
            new PredictQuestion(
                """
                const int Bonus = 3;
                Func<int, int> attack = static power => power + Bonus;
                Console.WriteLine(attack(10));
                """,
                "What does this print?",
                ["13", "10", "It doesn't compile: CS8820", "3"],
                0,
                "A const isn't a variable: it's a fixed value written into the code, so a static lambda can use it."),
            new PredictQuestion(
                """
                Func<int, int> halve = static gold => gold / 2;
                Func<int, int> sellPrice = static price => halve(price);
                """,
                "What happens?",
                ["It doesn't compile: halve is a local variable, so the static lambda sellPrice can't use it", "It compiles: halve is static, so sellPrice may use it", "It compiles, and sellPrice(10) is 5", "It doesn't compile: a static lambda can't call anything"],
                0,
                "halve's lambda is static, but halve itself is an ordinary local variable that holds a delegate. Using it would capture it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Mark them static",
                Prompt = """
                    Write a program with three static lambdas: a `Func<int, int>` called `heal` that adds 20 to the health it's handed, a `Func<int, int, int>` called `buy` that takes a price and a count and gives back price × count, and an `Action<string>` called `say` that prints its line with `> ` in front. Print:

                    ```text
                    > Healed to 50.
                    > Two potions cost 16 gold.
                    ```
                    """,
                ExpectedOutput = "> Healed to 50.\n> Two potions cost 16 gold.",
                MustContain = ["static health =>", "static (price, count) =>", "static line =>", "heal(30)", "buy(8, 2)"],
                MustNotContain = ["50", "16 gold"],
                Hint = "static goes in front of the parameters, before the arrow: static health => health + 20.",
                Solution = """
                    Func<int, int> heal = static health => health + 20;
                    Func<int, int, int> buy = static (price, count) => price * count;
                    Action<string> say = static line => Console.WriteLine($"> {line}");

                    say($"Healed to {heal(30)}.");
                    say($"Two potions cost {buy(8, 2)} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Keep it static",
                Prompt = """
                    This program doesn't compile: the static lambda uses bonus, which is error CS8820. Keep the lambda static. Make attack a `Func<int, int, int>` that's handed the bonus as a second parameter, and pass bonus in at the call. It should print:

                    ```text
                    Attack: 14
                    ```
                    """,
                StarterCode = """
                    int bonus = 4;
                    Func<int, int> attack = static power => power + bonus;

                    Console.WriteLine($"Attack: {attack(10)}");
                    """,
                ExpectedOutput = "Attack: 14",
                MustContain = ["Func<int, int, int> attack = static (", "attack(10, bonus)"],
                MustNotContain = ["14"],
                Hint = "Name the second parameter something other than bonus, such as extra: static (power, extra) => power + extra.",
                Solution = """
                    int bonus = 4;
                    Func<int, int, int> attack = static (power, extra) => power + extra;

                    Console.WriteLine($"Attack: {attack(10, bonus)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A rule book",
                Prompt = """
                    Write a static class `Rules` with a constant `public const int Armour = 4;`. Then write a static lambda, a `Func<int, int>` called `afterArmour`, that gives back the hit minus Rules.Armour, but never less than 1. Use it in a foreach loop over the hits 10, 3 and 7:

                    ```text
                    A hit of 10 does 6.
                    A hit of 3 does 1.
                    A hit of 7 does 3.
                    ```
                    """,
                ExpectedOutput = "A hit of 10 does 6.\nA hit of 3 does 1.\nA hit of 7 does 3.",
                MustContain = ["static class Rules", "public const int Armour = 4;", "static hit =>", "Rules.Armour"],
                MustNotContain = ["does 6"],
                Hint = "A const in a class is reached through the class's name, and a static lambda may use it: static hit => Math.Max(1, hit - Rules.Armour).",
                Solution = """
                    Func<int, int> afterArmour = static hit => Math.Max(1, hit - Rules.Armour);

                    int[] hits = [10, 3, 7];
                    foreach (int blow in hits)
                    {
                        Console.WriteLine($"A hit of {blow} does {afterArmour(blow)}.");
                    }

                    static class Rules
                    {
                        public const int Armour = 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Static with Sort and Find",
                Prompt = """
                    Write a record `Hero(string Name, int Level)` and a party of Cole (5), Ayla (7) and Bram (3). Sort the party lowest level first with a static lambda, print the names with ForEach, then use Find with a static lambda for the first hero of level 5 or more:

                    ```text
                    Bram
                    Cole
                    Ayla
                    First at level 5 or more: Cole
                    ```
                    """,
                ExpectedOutput = "Bram\nCole\nAyla\nFirst at level 5 or more: Cole",
                MustContain = [".Sort(static (", ".Find(static ", ".ForEach("],
                MustNotContain = ["level 5 or more: Cole"],
                Hint = "static goes straight after the opening bracket of the call: party.Sort(static (a, b) => ...).",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];

                    party.Sort(static (a, b) => a.Level.CompareTo(b.Level));
                    party.ForEach(static hero => Console.WriteLine(hero.Name));

                    Hero? first = party.Find(static hero => hero.Level >= 5);
                    Console.WriteLine($"First at level 5 or more: {first?.Name ?? "none"}");

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Which can be static?",
                Prompt = """
                    Two of these lambdas capture a variable and two don't. Mark static every lambda that can be, and leave the others as they are. It should still print:

                    ```text
                    Stab: 20
                    Lucky: 13
                    Buy: 15
                    Taxed: 55
                    ```
                    """,
                StarterCode = """
                    int luck = 3;
                    int taxRate = 10;

                    Func<int, int> stab = power => power * 2;
                    Func<int, int> lucky = power => power + luck;
                    Func<int, int, int> buy = (price, count) => price * count;
                    Func<int, int> taxed = price => price + price * taxRate / 100;

                    Console.WriteLine($"Stab: {stab(10)}");
                    Console.WriteLine($"Lucky: {lucky(10)}");
                    Console.WriteLine($"Buy: {buy(5, 3)}");
                    Console.WriteLine($"Taxed: {taxed(50)}");
                    """,
                ExpectedOutput = "Stab: 20\nLucky: 13\nBuy: 15\nTaxed: 55",
                MustContain = ["stab = static ", "buy = static "],
                MustNotContain = ["lucky = static", "taxed = static"],
                Hint = "Look for names inside each body that aren't the lambda's own parameters. luck and taxRate are local variables, so the lambdas that use them capture.",
                Solution = """
                    int luck = 3;
                    int taxRate = 10;

                    Func<int, int> stab = static power => power * 2;
                    Func<int, int> lucky = power => power + luck;
                    Func<int, int, int> buy = static (price, count) => price * count;
                    Func<int, int> taxed = price => price + price * taxRate / 100;

                    Console.WriteLine($"Stab: {stab(10)}");
                    Console.WriteLine($"Lucky: {lucky(10)}");
                    Console.WriteLine($"Buy: {buy(5, 3)}");
                    Console.WriteLine($"Taxed: {taxed(50)}");
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the damage formula",
                Prompt = """
                    Without looking back, write a static lambda, a `Func<int, int, int>` called `damage`, that takes a power and an armour and gives back the power minus the armour, but never less than 1. Use it on these hits, in a foreach loop that takes each tuple apart:

                    ```
                    (int Power, int Armour)[] hits = [(12, 4), (5, 9), (20, 0)];
                    ```

                    ```text
                    12 against 4: 8
                    5 against 9: 1
                    20 against 0: 20
                    ```
                    """,
                ExpectedOutput = "12 against 4: 8\n5 against 9: 1\n20 against 0: 20",
                MustContain = ["Func<int, int, int> damage = static (", "foreach ("],
                MustNotContain = ["against 4: 8"],
                Hint = "static (power, armour) => Math.Max(1, power - armour). The foreach can take each tuple apart into two variables, as in lesson 3.6.7's second example.",
                Solution = """
                    Func<int, int, int> damage = static (power, armour) => Math.Max(1, power - armour);

                    (int Power, int Armour)[] hits = [(12, 4), (5, 9), (20, 0)];
                    foreach ((int strength, int guard) in hits)
                    {
                        Console.WriteLine($"{strength} against {guard}: {damage(strength, guard)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rules on a list",
                Prompt = """
                    Write a record `Rule(string Name, Func<int, int> Apply)` and a list of three rules, each with a static lambda: `Sharpened` adds 3, `Blessed` doubles, and `Worn` takes 1 away. Start a weapon's damage at 10, print it, then apply each rule in turn, printing the damage after each:

                    ```text
                    Base: 10
                    Sharpened: 13
                    Blessed: 26
                    Worn: 25
                    ```
                    """,
                ExpectedOutput = "Base: 10\nSharpened: 13\nBlessed: 26\nWorn: 25",
                MustContain = ["record Rule(string Name, Func<int, int> Apply)", "new Rule(\"Sharpened\", static "],
                MustNotContain = ["13", "26", "25"],
                Hint = "Each rule takes the damage so far and gives back the new damage. damage = rule.Apply(damage); inside a foreach moves it along.",
                Solution = """
                    List<Rule> rules =
                    [
                        new Rule("Sharpened", static damage => damage + 3),
                        new Rule("Blessed", static damage => damage * 2),
                        new Rule("Worn", static damage => damage - 1)
                    ];

                    int weapon = 10;
                    Console.WriteLine($"Base: {weapon}");
                    foreach (Rule rule in rules)
                    {
                        weapon = rule.Apply(weapon);
                        Console.WriteLine($"{rule.Name}: {weapon}");
                    }

                    record Rule(string Name, Func<int, int> Apply);
                    """,
            },
            new Exercise
            {
                Id = "3.6.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The formula book",
                Prompt = """
                    A game's combat formulas belong in one place. Write a static class `Formulas` with two fields, each a static lambda: `public static readonly Func<int, int, int> Hit`, which deals might × 2 minus the armour, and `Crit`, which deals might × 3 minus the armour, both never less than 1. Then fight a foe with 30 health and 5 armour, with a might of 6, following the script `hit`, `crit`, `hit`, `hit`, `hit`. Each round, pick the formula with the conditional operator, take the damage off the foe's health, never going below 0, and print the round. Stop when the foe falls:

                    ```text
                    Round 1: hit for 7, foe at 23
                    Round 2: crit for 13, foe at 10
                    Round 3: hit for 7, foe at 3
                    Round 4: hit for 7, foe at 0
                    The foe falls.
                    ```
                    """,
                ExpectedOutput = "Round 1: hit for 7, foe at 23\nRound 2: crit for 13, foe at 10\nRound 3: hit for 7, foe at 3\nRound 4: hit for 7, foe at 0\nThe foe falls.",
                MustContain = ["static class Formulas", "public static readonly Func<int, int, int> Hit = static (", "public static readonly Func<int, int, int> Crit = static ("],
                MustNotContain = ["Round 1:", "foe at 23"],
                Hint = "A field can hold a lambda like any value: public static readonly Func<int, int, int> Hit = static (might, armour) => Math.Max(1, might * 2 - armour);. In the loop, Func<int, int, int> formula = move == \"crit\" ? Formulas.Crit : Formulas.Hit;.",
                Solution = """
                    string[] script = ["hit", "crit", "hit", "hit", "hit"];
                    int foeHealth = 30;
                    int round = 0;

                    foreach (string move in script)
                    {
                        round++;
                        Func<int, int, int> formula = move == "crit" ? Formulas.Crit : Formulas.Hit;
                        int damage = formula(6, 5);
                        foeHealth = Math.Max(0, foeHealth - damage);
                        Console.WriteLine($"Round {round}: {move} for {damage}, foe at {foeHealth}");
                        if (foeHealth == 0)
                        {
                            Console.WriteLine("The foe falls.");
                            break;
                        }
                    }

                    static class Formulas
                    {
                        public static readonly Func<int, int, int> Hit = static (might, armour) => Math.Max(1, might * 2 - armour);
                        public static readonly Func<int, int, int> Crit = static (might, armour) => Math.Max(1, might * 3 - armour);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.8.d1",
                Prompt = """
                    This program should print `6`, but it doesn't compile: error **CS8820**, A static anonymous function cannot contain a reference to 'armour'. Keep the lambda static: hand the armour in as a second parameter instead.
                    """,
                BrokenCode = """
                    int armour = 4;
                    Func<int, int> afterArmour = static hit => Math.Max(1, hit - armour);
                    Console.WriteLine(afterArmour(10));
                    """,
                ExpectedOutput = "6",
                Hint = "A Func<int, int, int> takes two ints. Give the second parameter its own name, such as block, and pass armour in at the call.",
                Solution = """
                    int armour = 4;
                    Func<int, int, int> afterArmour = static (hit, block) => Math.Max(1, hit - block);
                    Console.WriteLine(afterArmour(10, armour));
                    """,
            },
            new DebugDrill
            {
                Id = "3.6.8.d2",
                Prompt = """
                    This program should print `5`, but it doesn't compile: error **CS8821**, A static anonymous function cannot contain a reference to 'this' or 'base'. The lambda uses the bow's own Pull. Keep it static: hand the pull in as a parameter.
                    """,
                BrokenCode = """
                    Bow longbow = new(5);
                    Console.WriteLine(longbow.Damage(10));

                    class Bow(int pull)
                    {
                        public int Pull { get; } = pull;

                        public int Damage(int distance)
                        {
                            Func<int, int> shot = static range => Math.Max(1, Pull * 3 - range);
                            return shot(distance);
                        }
                    }
                    """,
                ExpectedOutput = "5",
                Hint = "Pull belongs to this bow, so using it would capture the object. Make shot a Func<int, int, int> that's handed the strength too, and call it with Pull.",
                Solution = """
                    Bow longbow = new(5);
                    Console.WriteLine(longbow.Damage(10));

                    class Bow(int pull)
                    {
                        public int Pull { get; } = pull;

                        public int Damage(int distance)
                        {
                            Func<int, int, int> shot = static (strength, range) => Math.Max(1, strength * 3 - range);
                            return shot(Pull, distance);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a static lambda?",
                null,
                ["A lambda marked static, which can't use variables from outside it, so it can't capture one by accident", "A lambda that belongs to a static class", "A lambda whose answer never changes", "A lambda that can only run once"],
                0,
                "static on a lambda is a promise, checked by the compiler, that it captures nothing."),
            new QuizQuestion(
                "Which of these can a static lambda use?",
                null,
                ["Its own parameters, consts and static members such as Math.Max", "Any local variable", "The object's own fields and properties", "Only its parameters: not even Console"],
                0,
                "Anything that isn't a variable from outside is fine: parameters, its own variables, consts and anything static."),
            new QuizQuestion(
                "What happens if you take static off a lambda that compiles with it?",
                null,
                ["Nothing changes: it does exactly the same", "It runs more slowly", "It starts capturing every variable around it", "It stops compiling"],
                0,
                "A lambda that compiles as static captures nothing either way. static only adds the check."),
            new QuizQuestion(
                "What's wrong here?",
                "int bonus = 2;\nFunc<int, int> attack = static power => power + bonus;",
                ["bonus is a local variable from outside, so a static lambda can't use it: CS8820", "static must go after the arrow", "power must have its type written", "Nothing: it compiles"],
                0,
                "Hand bonus in as a parameter, make it a const if it never changes, or take static off if the capture is meant."),
            new QuizQuestion(
                "Why would you mark a lambda static?",
                null,
                ["So the compiler stops any capture creeping in, and readers know it depends only on what it's handed", "To make it public", "So it can be called without a delegate", "So it runs before the program starts"],
                0,
                "A static lambda is safe to store and call much later: none of the closure traps can happen to it."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.8.c1", "What does static do on a lambda?", "It stops the lambda using variables from outside it: locals, the outer method's parameters or the object's own members. The compiler checks it: CS8820 and CS8821."),
            new RecapCard("3.6.8.c2", "What can a static lambda still use?", "Its parameters and its own variables, consts, and static members such as Console and Math."),
            new RecapCard("3.6.8.c3", "How do you keep a lambda static when it needs a value from outside?", "Hand the value in as a parameter, and pass it at the call: static (power, bonus) => power + bonus."),
        ],
    };

    private static LessonContent ProjectTheSpellbook() => new()
    {
        LessonId = "3.6.9",
        Concept = """
            **What you'll build:** a spellbook, for a mage practising on a training golem. Every spell carries its effect as a lambda. The player lists the book, asks which spells they have the mana for, casts spells by name, tears out pages they no longer want, and meditates to win mana back. Every idea in this unit has a job: lambdas in a record, lambdas handed to Sort, Find, FindAll and RemoveAll, statement lambdas, an out parameter, var with a default, closures that remember and closures that share, a safe loop, and static lambdas for rules that stand alone.

            **The practice yard.** The golem has 60 health, and the mage has 8 mana, at most 10. The book starts with five spells:

            - Three bolts, each dealing its own damage: Spark (1 mana, 4 damage), Firebolt (3 mana, 9) and Frost lance (4 mana, 12).
            - Echo (3 mana), which grows stronger with every cast: it deals 3 the first time, 6 the second, 9 the third, and so on.
            - Withering (5 mana), which halves whatever health the golem has left.

            The book is kept in order of cost, and spells of the same cost by name. A spell never takes the golem below 0, and once it reaches 0, it crumbles. Meditating gives back 3 mana.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `list`, `ready`, `cast withering`, `cast echo`, `cast echo`, `ready`, `rest`, `cast echo`, `cast frost lance`, `forget spark`, `cast spark`, `rest`, `rest`, `rest`, `cast frost lance`, `cast firebolt`, `cast echo`, `dance` and `done`, it prints:

            ```text
            Command?
            1. Spark (1 mana)
            2. Echo (3 mana)
            3. Firebolt (3 mana)
            4. Frost lance (4 mana)
            5. Withering (5 mana)
            Command?
            Ready: Spark, Echo, Firebolt, Frost lance, Withering
            Command?
            Withering: the golem goes from 60 to 30. Mana: 3.
            Command?
            Echo: the golem goes from 30 to 27. Mana: 0.
            Command?
            Not enough mana for Echo.
            Command?
            Ready: nothing
            Command?
            You meditate. Mana: 3.
            Command?
            Echo: the golem goes from 27 to 21. Mana: 0.
            Command?
            Not enough mana for Frost lance.
            Command?
            You forget Spark.
            Command?
            You don't know a spell called spark.
            Command?
            You meditate. Mana: 3.
            Command?
            You meditate. Mana: 6.
            Command?
            You meditate. Mana: 9.
            Command?
            Frost lance: the golem goes from 21 to 9. Mana: 5.
            Command?
            Firebolt: the golem goes from 9 to 0. Mana: 2.
            The golem crumbles! Practice complete.
            Command?
            The golem is already rubble.
            Command?
            Try list, ready, cast NAME, forget NAME, rest or done.
            Command?
            You close the book. 4 spells, 2 mana left.
            ```

            **The pieces:**

            - `record Spell(string Name, int Cost, Func<int, int> Effect)`: a spell's Effect takes the golem's health and gives back its health after the spell.
            - Bolt, a method that makes a bolt whose lambda captures its damage, used in a foreach loop over a table of bolts. Echo, a method whose spell captures a counter of its own. Withering, made with a static lambda.
            - A static lambda that keeps the book sorted, and a lambda held by var that describes a spell.
            - The golem's health and the mana, in variables that the lambdas and methods capture.
            - Methods to show the book, find a spell by name, cast it, show what's ready and forget a page, each with a lambda or two.
            - meditate: a lambda held by var, with a default amount of mana.
            - A delegate type with an out parameter, for reading commands such as `cast firebolt`, and the command loop.

            **The plan:**

            1. The spells: the record, the bolts, Withering, the order and the list.
            2. Casting: the golem, the mana, and what a cast does.
            3. Spells by name, and what's ready.
            4. Echo: a spell with a memory.
            5. Forgetting a page.
            6. Meditating.
            7. Reading commands.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask what it needs. `Ready: Spark, Echo, Firebolt, Frost lance, Withering` needs a test of each spell against the mana the mage has right now: a lambda that captures mana. `You don't know a spell called spark.` after `forget spark` needs the book to really lose the page: RemoveAll. `Echo: the golem goes from 27 to 21` needs Echo to remember it has been cast before: a counter that lives on inside its lambda.

            **Ask every lambda what it captures.** The sort needs only the two spells it's handed, so it's static, and can never be surprised. Withering needs only the health, so it's static too. A bolt needs its damage, so it captures Bolt's parameter. Ready needs the mana as it is now, so it captures the variable and sees every change. Echo needs a count of its own, so it captures one made fresh in each call to Echo. Each of those choices is deliberate, and each is visible in the code.

            **Mind the loops.** The bolts are built in a foreach loop, but the loop isn't what keeps each damage apart: each bolt's lambda captures the damage parameter of its own call to Bolt. Even with a for loop, no bolt could end up with another's damage (lesson 3.6.7).

            **Test the edges.** Each step's tests try more than the easy path: an empty book, too little mana, a golem that's already rubble, a name in capitals, a name that isn't in the book, a page torn out twice, mana that would go over the most it can be, and a command the program doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller book: the potion shelf",
                """
                List<Potion> shelf = [Healing("Minor healing", 10), Healing("Greater healing", 25)];
                shelf.Add(new Potion("Bitter tonic", static health => health - 1));
                shelf.Sort(static (a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                foreach (Potion potion in shelf)
                {
                    Console.WriteLine($"{potion.Name}: 50 health becomes {potion.Drink(50)}");
                }

                Potion Healing(string name, int amount) => new(name, health => Math.Min(100, health + amount));

                record Potion(string Name, Func<int, int> Drink);
                """,
                """
                This prints:

                ```text
                Bitter tonic: 50 health becomes 49
                Greater healing: 50 health becomes 75
                Minor healing: 50 health becomes 60
                ```

                The same shape as step 1. Healing makes a potion whose lambda captures the amount it heals, so each potion keeps its own. The tonic's lambda needs nothing from outside, so it's static, and so is the sort's. Drinking calls whichever lambda the potion carries.

                **Try this:** add a third healing potion, a Superior healing that heals 60, and see where it lands on the shelf. Its health stops at 100.
                """),
            new WorkedExample(
                "A smaller command reader: the trader",
                """
                TryCount readBuy = Counted("buy");
                TryCount readSell = Counted("sell");
                string[] lines = ["buy 3", "SELL 2", "buy lots", "dance"];

                foreach (string line in lines)
                {
                    if (readBuy(line, out int bought))
                    {
                        Console.WriteLine($"You buy {bought} torches.");
                    }
                    else if (readSell(line, out int sold))
                    {
                        Console.WriteLine($"You sell {sold} torches.");
                    }
                    else
                    {
                        Console.WriteLine($"The trader shrugs at \"{line}\".");
                    }
                }

                TryCount Counted(string word) => (text, out count) =>
                {
                    count = 0;
                    string start = word + " ";
                    return text.StartsWith(start, StringComparison.OrdinalIgnoreCase) && int.TryParse(text.Substring(start.Length), out count);
                };

                delegate bool TryCount(string text, out int count);
                """,
                """
                This prints:

                ```text
                You buy 3 torches.
                You sell 2 torches.
                The trader shrugs at "buy lots".
                The trader shrugs at "dance".
                ```

                The shape of step 7, reading a number instead of a name. Counted makes a reader for one word: its lambda captures the word, and has an out parameter, like TryCount's. It gives count a value first, because an out parameter must have one however the lambda ends, then checks the word and reads the number after it. `buy lots` starts with the right word, but the number doesn't read, so it's a shrug.

                **Try this:** add a third reader for `haggle`, and a branch that prints `You offer N gold.`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Func<int, int>> bolts = [];
                int[] damages = [4, 9];
                foreach (int damage in damages)
                {
                    bolts.Add(health => health - damage);
                }

                Console.WriteLine(bolts[0](20) + bolts[1](20));
                """,
                "What does this print?",
                ["27", "22", "16", "It stops with an IndexOutOfRangeException"],
                0,
                "Each pass of a foreach has its own damage, so the first lambda keeps 4 and the second 9. 16 + 11 is 27."),
            new PredictQuestion(
                """
                Func<int, int> echo = MakeEcho();
                Console.WriteLine(echo(30));
                Console.WriteLine(echo(30));

                Func<int, int> MakeEcho()
                {
                    int casts = 0;
                    return health =>
                    {
                        casts++;
                        return health - 3 * casts;
                    };
                }
                """,
                "What does this print?",
                ["27, then 24", "27, then 27", "30, then 27", "24, then 24"],
                0,
                "The lambda captures casts, which lives on after MakeEcho has finished. The first call makes it 1 and takes 3; the second makes it 2 and takes 6."),
            new PredictQuestion(
                """
                string typed = "FIREBOLT";
                List<string> book = ["Spark", "Firebolt"];
                int at = book.FindIndex(name => name.Equals(typed, StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(at);
                """,
                "What does this print?",
                ["1", "-1", "0", "2"],
                0,
                "The lambda captures typed and compares each name with it, ignoring case. Firebolt matches at index 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.6.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the spells",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The spellbook` and has:

                    - a record `Spell(string Name, int Cost, Func<int, int> Effect)`, where Effect takes the golem's health and gives back its health after the spell;
                    - this table of bolts, and a `var describe` holding a lambda that takes a Spell and gives back its name and then its cost, as in `Spark (1 mana)`:

                    ```
                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    ```

                    - a method `Spell Bolt(string name, int cost, int damage)`, which gives back a spell whose lambda takes the damage off the health, never going below 0;
                    - `book`, a `List<Spell>` filled by a foreach loop over the table, using Bolt, and then a Withering (5 mana) made with the static lambda `static health => health / 2`;
                    - the book sorted with a static lambda: cheapest first, and spells of the same cost by name, with StringComparison.Ordinal;
                    - a method `void ShowBook(List<Spell> spells)` that prints each spell, numbered from 1, with describe, or `The book is empty.` when there are none.

                    Test it with these lines:

                    ```
                    ShowBook(book);
                    ShowBook([]);
                    Console.WriteLine($"{book[1].Name} takes the golem from 60 to {book[1].Effect(60)}.");
                    Console.WriteLine($"{book[3].Name} takes the golem from 60 to {book[3].Effect(60)}.");
                    ```

                    ```text
                    1. Spark (1 mana)
                    2. Firebolt (3 mana)
                    3. Frost lance (4 mana)
                    4. Withering (5 mana)
                    The book is empty.
                    Firebolt takes the golem from 60 to 51.
                    Withering takes the golem from 60 to 30.
                    ```
                    """,
                ExpectedOutput = "1. Spark (1 mana)\n2. Firebolt (3 mana)\n3. Frost lance (4 mana)\n4. Withering (5 mana)\nThe book is empty.\nFirebolt takes the golem from 60 to 51.\nWithering takes the golem from 60 to 30.",
                MustContain = ["// The spellbook", "record Spell(string Name, int Cost, Func<int, int> Effect)", "Spell Bolt(string name, int cost, int damage)", "static health => health / 2", ".Sort(static (", "var describe = (Spell ", "void ShowBook(List<Spell> spells)"],
                MustNotContain = ["1. Spark (1 mana)", "from 60 to 51", "from 60 to 30"],
                Hint = "Bolt is one line: => new(name, cost, health => Math.Max(0, health - damage));. The lambda captures Bolt's own damage, so each bolt keeps its own. The sort's lambda compares costs if they differ, and names if they don't.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    ShowBook([]);
                    Console.WriteLine($"{book[1].Name} takes the golem from 60 to {book[1].Effect(60)}.");
                    Console.WriteLine($"{book[3].Name} takes the golem from 60 to {book[3].Effect(60)}.");

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: casting",
                Prompt = """
                    Add `int golem = 60;` and `int mana = 8;` after describe, and a method `void Cast(Spell spell)`:

                    - if the golem's health is already 0, it prints `The golem is already rubble.` and stops;
                    - if the spell costs more than the mana, it prints `Not enough mana for NAME.` and stops;
                    - otherwise it takes the cost from the mana, sets the golem's health to what the spell's Effect gives back, prints `NAME: the golem goes from BEFORE to AFTER. Mana: M.`, and, if the golem is now at 0, `The golem crumbles! Practice complete.`.

                    Replace the test lines with these:

                    ```
                    ShowBook(book);
                    Cast(book[1]);
                    Cast(book[3]);
                    Cast(book[0]);
                    golem = 3;
                    mana = 2;
                    Cast(book[0]);
                    Cast(book[0]);
                    ```

                    It should print:

                    ```text
                    1. Spark (1 mana)
                    2. Firebolt (3 mana)
                    3. Frost lance (4 mana)
                    4. Withering (5 mana)
                    Firebolt: the golem goes from 60 to 51. Mana: 5.
                    Withering: the golem goes from 51 to 25. Mana: 0.
                    Not enough mana for Spark.
                    Spark: the golem goes from 3 to 0. Mana: 1.
                    The golem crumbles! Practice complete.
                    The golem is already rubble.
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    ShowBook([]);
                    Console.WriteLine($"{book[1].Name} takes the golem from 60 to {book[1].Effect(60)}.");
                    Console.WriteLine($"{book[3].Name} takes the golem from 60 to {book[3].Effect(60)}.");

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "1. Spark (1 mana)\n2. Firebolt (3 mana)\n3. Frost lance (4 mana)\n4. Withering (5 mana)\nFirebolt: the golem goes from 60 to 51. Mana: 5.\nWithering: the golem goes from 51 to 25. Mana: 0.\nNot enough mana for Spark.\nSpark: the golem goes from 3 to 0. Mana: 1.\nThe golem crumbles! Practice complete.\nThe golem is already rubble.",
                MustContain = ["int golem = 60;", "int mana = 8;", "void Cast(Spell spell)", "spell.Effect(golem)"],
                MustNotContain = ["from 60 to 51", "Not enough mana for Spark"],
                Hint = "Cast uses golem and mana from the top of the program, as a local function can. Keep the health before the spell in a variable, so you can print both.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    Cast(book[1]);
                    Cast(book[3]);
                    Cast(book[0]);
                    golem = 3;
                    mana = 2;
                    Cast(book[0]);
                    Cast(book[0]);

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: spells by name",
                Prompt = """
                    Add four methods, each using a lambda:

                    - `Spell? Lookup(string typed)`, which gives back the spell whose name matches what was typed, ignoring case, using Find and StringComparison.OrdinalIgnoreCase;
                    - `void CastByName(string typed)`, which casts the spell it finds, or prints `You don't know a spell called TYPED.`;
                    - `string Names(List<Spell> spells)`, which gives back the names joined with commas, or `nothing` when there are none;
                    - `void ShowReady()`, which prints `Ready: ` and the names of the spells the mana can pay for, using FindAll with a lambda that captures mana.

                    Replace the test lines with these:

                    ```
                    ShowBook(book);
                    ShowReady();
                    CastByName("firebolt");
                    CastByName("Fireball");
                    CastByName("FROST LANCE");
                    ShowReady();
                    mana = 0;
                    ShowReady();
                    ```

                    It should print:

                    ```text
                    1. Spark (1 mana)
                    2. Firebolt (3 mana)
                    3. Frost lance (4 mana)
                    4. Withering (5 mana)
                    Ready: Spark, Firebolt, Frost lance, Withering
                    Firebolt: the golem goes from 60 to 51. Mana: 5.
                    You don't know a spell called Fireball.
                    Frost lance: the golem goes from 51 to 39. Mana: 1.
                    Ready: Spark
                    Ready: nothing
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    Cast(book[1]);
                    Cast(book[3]);
                    Cast(book[0]);
                    golem = 3;
                    mana = 2;
                    Cast(book[0]);
                    Cast(book[0]);

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "1. Spark (1 mana)\n2. Firebolt (3 mana)\n3. Frost lance (4 mana)\n4. Withering (5 mana)\nReady: Spark, Firebolt, Frost lance, Withering\nFirebolt: the golem goes from 60 to 51. Mana: 5.\nYou don't know a spell called Fireball.\nFrost lance: the golem goes from 51 to 39. Mana: 1.\nReady: Spark\nReady: nothing",
                MustContain = ["Spell? Lookup(string typed)", "StringComparison.OrdinalIgnoreCase", "void CastByName(string typed)", "string Names(List<Spell> spells)", "void ShowReady()", "<= mana"],
                MustNotContain = ["Ready: Spark", "called Fireball"],
                Hint = "Lookup's lambda captures typed: spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase). ShowReady's captures mana, so it always sees the mana as it is now.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    ShowReady();
                    CastByName("firebolt");
                    CastByName("Fireball");
                    CastByName("FROST LANCE");
                    ShowReady();
                    mana = 0;
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: Echo",
                Prompt = """
                    Add a method `Spell Echo()` that gives back a spell called Echo, costing 3 mana, whose statement lambda counts its own casts: each cast adds 1 to a counter declared in Echo, and deals 3 × the count, never taking the golem below 0. Add it to the book with `book.Add(Echo());`, straight after the foreach loop. Replace the test lines with these:

                    ```
                    ShowBook(book);
                    CastByName("echo");
                    CastByName("echo");
                    CastByName("echo");
                    ShowReady();
                    ```

                    It should print:

                    ```text
                    1. Spark (1 mana)
                    2. Echo (3 mana)
                    3. Firebolt (3 mana)
                    4. Frost lance (4 mana)
                    5. Withering (5 mana)
                    Echo: the golem goes from 60 to 57. Mana: 5.
                    Echo: the golem goes from 57 to 51. Mana: 2.
                    Not enough mana for Echo.
                    Ready: Spark
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    ShowReady();
                    CastByName("firebolt");
                    CastByName("Fireball");
                    CastByName("FROST LANCE");
                    ShowReady();
                    mana = 0;
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "1. Spark (1 mana)\n2. Echo (3 mana)\n3. Firebolt (3 mana)\n4. Frost lance (4 mana)\n5. Withering (5 mana)\nEcho: the golem goes from 60 to 57. Mana: 5.\nEcho: the golem goes from 57 to 51. Mana: 2.\nNot enough mana for Echo.\nReady: Spark",
                MustContain = ["Spell Echo()", "casts++", "book.Add(Echo());"],
                MustNotContain = ["from 60 to 57", "2. Echo"],
                Hint = "Declare int casts = 0; inside Echo, then return a new Spell whose lambda adds 1 to casts and returns Math.Max(0, health - 3 * casts). The count lives on in the lambda after Echo has finished.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    CastByName("echo");
                    CastByName("echo");
                    CastByName("echo");
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: forgetting a page",
                Prompt = """
                    Add a method `void Forget(string typed)`. It looks the spell up with Lookup; if there's none, it prints `You don't know a spell called TYPED.`. Otherwise it keeps the spell's real name in a variable, tears out every page with that name using RemoveAll and a lambda that captures it, and prints `You forget NAME.`. Replace the test lines with these:

                    ```
                    Forget("spark");
                    Forget("Spark");
                    ShowBook(book);
                    CastByName("withering");
                    ShowReady();
                    ```

                    It should print:

                    ```text
                    You forget Spark.
                    You don't know a spell called Spark.
                    1. Echo (3 mana)
                    2. Firebolt (3 mana)
                    3. Frost lance (4 mana)
                    4. Withering (5 mana)
                    Withering: the golem goes from 60 to 30. Mana: 3.
                    Ready: Echo, Firebolt
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    ShowBook(book);
                    CastByName("echo");
                    CastByName("echo");
                    CastByName("echo");
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "You forget Spark.\nYou don't know a spell called Spark.\n1. Echo (3 mana)\n2. Firebolt (3 mana)\n3. Frost lance (4 mana)\n4. Withering (5 mana)\nWithering: the golem goes from 60 to 30. Mana: 3.\nReady: Echo, Firebolt",
                MustContain = ["void Forget(string typed)", "book.RemoveAll(", "Lookup(typed)"],
                MustNotContain = ["You forget Spark", "1. Echo"],
                Hint = "string name = page.Name; then book.RemoveAll(spell => spell.Name == name);. Copying the name into a variable of its own means the lambda captures a string that's certainly there.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    Forget("spark");
                    Forget("Spark");
                    ShowBook(book);
                    CastByName("withering");
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: meditating",
                Prompt = """
                    Add `const int MaxMana = 10;` before golem and mana. Then, after the book is sorted, add a lambda held by var called `meditate`, which takes an amount of mana to gain, 3 by default, adds it to the mana but never above MaxMana, and prints `You meditate. Mana: M.`. Replace the test lines with these:

                    ```
                    CastByName("withering");
                    meditate();
                    meditate(1);
                    meditate(5);
                    Forget("spark");
                    ShowReady();
                    ShowBook(book);
                    ```

                    It should print:

                    ```text
                    Withering: the golem goes from 60 to 30. Mana: 3.
                    You meditate. Mana: 6.
                    You meditate. Mana: 7.
                    You meditate. Mana: 10.
                    You forget Spark.
                    Ready: Echo, Firebolt, Frost lance, Withering
                    1. Echo (3 mana)
                    2. Firebolt (3 mana)
                    3. Frost lance (4 mana)
                    4. Withering (5 mana)
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    Forget("spark");
                    Forget("Spark");
                    ShowBook(book);
                    CastByName("withering");
                    ShowReady();

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "Withering: the golem goes from 60 to 30. Mana: 3.\nYou meditate. Mana: 6.\nYou meditate. Mana: 7.\nYou meditate. Mana: 10.\nYou forget Spark.\nReady: Echo, Firebolt, Frost lance, Withering\n1. Echo (3 mana)\n2. Firebolt (3 mana)\n3. Frost lance (4 mana)\n4. Withering (5 mana)",
                MustContain = ["const int MaxMana = 10;", "var meditate = (int gain = 3) =>", "Math.Min(MaxMana, "],
                MustNotContain = ["Mana: 6", "Mana: 10"],
                Hint = "The lambda needs its parameter's type written, so it has a natural type, and that type keeps the default (lesson 3.6.5). It's a statement lambda that captures mana: mana = Math.Min(MaxMana, mana + gain);.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    const int MaxMana = 10;
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    var meditate = (int gain = 3) =>
                    {
                        mana = Math.Min(MaxMana, mana + gain);
                        Console.WriteLine($"You meditate. Mana: {mana}.");
                    };

                    CastByName("withering");
                    meditate();
                    meditate(1);
                    meditate(5);
                    Forget("spark");
                    ShowReady();
                    ShowBook(book);

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: reading commands",
                Prompt = """
                    Add a delegate type at the very bottom, `delegate bool TryRead(string text, out string rest);`, and a method `TryRead Command(string word)` that gives back a statement lambda, `(text, out rest) =>`: if the text starts with the word and a space, ignoring case, it hands out the rest of the text and gives back true; otherwise it hands out `""` and gives back false. After meditate, make `TryRead readCast = Command("cast");` and `TryRead readForget = Command("forget");`. Then add a method `void Run(string command)`:

                    - `list` shows the book, `ready` shows what's ready, and `rest` meditates;
                    - `cast NAME` casts the spell by name, and `forget NAME` forgets it;
                    - anything else prints `Try list, ready, cast NAME, forget NAME, rest or done.`

                    Replace the test lines with these:

                    ```
                    string[] script = ["list", "cast spark", "CAST Firebolt", "ready", "forget echo", "cast echo", "rest", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }
                    ```

                    It should print:

                    ```text
                    > list
                    1. Spark (1 mana)
                    2. Echo (3 mana)
                    3. Firebolt (3 mana)
                    4. Frost lance (4 mana)
                    5. Withering (5 mana)
                    > cast spark
                    Spark: the golem goes from 60 to 56. Mana: 7.
                    > CAST Firebolt
                    Firebolt: the golem goes from 56 to 47. Mana: 4.
                    > ready
                    Ready: Spark, Echo, Firebolt, Frost lance
                    > forget echo
                    You forget Echo.
                    > cast echo
                    You don't know a spell called echo.
                    > rest
                    You meditate. Mana: 7.
                    > sing
                    Try list, ready, cast NAME, forget NAME, rest or done.
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    const int MaxMana = 10;
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    var meditate = (int gain = 3) =>
                    {
                        mana = Math.Min(MaxMana, mana + gain);
                        Console.WriteLine($"You meditate. Mana: {mana}.");
                    };

                    CastByName("withering");
                    meditate();
                    meditate(1);
                    meditate(5);
                    Forget("spark");
                    ShowReady();
                    ShowBook(book);

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);
                    """,
                ExpectedOutput = "> list\n1. Spark (1 mana)\n2. Echo (3 mana)\n3. Firebolt (3 mana)\n4. Frost lance (4 mana)\n5. Withering (5 mana)\n> cast spark\nSpark: the golem goes from 60 to 56. Mana: 7.\n> CAST Firebolt\nFirebolt: the golem goes from 56 to 47. Mana: 4.\n> ready\nReady: Spark, Echo, Firebolt, Frost lance\n> forget echo\nYou forget Echo.\n> cast echo\nYou don't know a spell called echo.\n> rest\nYou meditate. Mana: 7.\n> sing\nTry list, ready, cast NAME, forget NAME, rest or done.",
                MustContain = ["delegate bool TryRead(string text, out string rest);", "TryRead Command(string word)", "(text, out rest) =>", "void Run(string command)", "readCast(command, out string ", "readForget(command, out string "],
                MustNotContain = ["You forget Echo", "Ready: Spark, Echo"],
                Hint = "Command's lambda captures word. An out parameter needs a value on every path, so set rest in both. In Run, else if (readCast(command, out string spellName)) gives you the name to cast; give the forget branch's out variable a different name.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    const int MaxMana = 10;
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    var meditate = (int gain = 3) =>
                    {
                        mana = Math.Min(MaxMana, mana + gain);
                        Console.WriteLine($"You meditate. Mana: {mana}.");
                    };

                    TryRead readCast = Command("cast");
                    TryRead readForget = Command("forget");

                    string[] script = ["list", "cast spark", "CAST Firebolt", "ready", "forget echo", "cast echo", "rest", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    TryRead Command(string word) => (text, out rest) =>
                    {
                        string start = word + " ";
                        if (text.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                        {
                            rest = text.Substring(start.Length);
                            return true;
                        }

                        rest = "";
                        return false;
                    };

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    void Run(string command)
                    {
                        if (command == "list")
                        {
                            ShowBook(book);
                        }
                        else if (command == "ready")
                        {
                            ShowReady();
                        }
                        else if (command == "rest")
                        {
                            meditate();
                        }
                        else if (readCast(command, out string spellName))
                        {
                            CastByName(spellName);
                        }
                        else if (readForget(command, out string pageName))
                        {
                            Forget(pageName);
                        }
                        else
                        {
                            Console.WriteLine("Try list, ready, cast NAME, forget NAME, rest or done.");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);

                    delegate bool TryRead(string text, out string rest);
                    """,
            },
            new Exercise
            {
                Id = "3.6.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. In a loop, print `Command?` and read a line, `done` if there's none. `done` leaves the loop; anything else goes to Run. After the loop, print `You close the book. N spells, M mana left.`. With the player typing `list`, `ready`, `cast withering`, `cast echo`, `cast echo`, `ready`, `rest`, `cast echo`, `cast frost lance`, `forget spark`, `cast spark`, `rest`, `rest`, `rest`, `cast frost lance`, `cast firebolt`, `cast echo`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    1. Spark (1 mana)
                    2. Echo (3 mana)
                    3. Firebolt (3 mana)
                    4. Frost lance (4 mana)
                    5. Withering (5 mana)
                    Command?
                    Ready: Spark, Echo, Firebolt, Frost lance, Withering
                    Command?
                    Withering: the golem goes from 60 to 30. Mana: 3.
                    Command?
                    Echo: the golem goes from 30 to 27. Mana: 0.
                    Command?
                    Not enough mana for Echo.
                    Command?
                    Ready: nothing
                    Command?
                    You meditate. Mana: 3.
                    Command?
                    Echo: the golem goes from 27 to 21. Mana: 0.
                    Command?
                    Not enough mana for Frost lance.
                    Command?
                    You forget Spark.
                    Command?
                    You don't know a spell called spark.
                    Command?
                    You meditate. Mana: 3.
                    Command?
                    You meditate. Mana: 6.
                    Command?
                    You meditate. Mana: 9.
                    Command?
                    Frost lance: the golem goes from 21 to 9. Mana: 5.
                    Command?
                    Firebolt: the golem goes from 9 to 0. Mana: 2.
                    The golem crumbles! Practice complete.
                    Command?
                    The golem is already rubble.
                    Command?
                    Try list, ready, cast NAME, forget NAME, rest or done.
                    Command?
                    You close the book. 4 spells, 2 mana left.
                    ```
                    """,
                StarterCode = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    const int MaxMana = 10;
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    var meditate = (int gain = 3) =>
                    {
                        mana = Math.Min(MaxMana, mana + gain);
                        Console.WriteLine($"You meditate. Mana: {mana}.");
                    };

                    TryRead readCast = Command("cast");
                    TryRead readForget = Command("forget");

                    string[] script = ["list", "cast spark", "CAST Firebolt", "ready", "forget echo", "cast echo", "rest", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    TryRead Command(string word) => (text, out rest) =>
                    {
                        string start = word + " ";
                        if (text.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                        {
                            rest = text.Substring(start.Length);
                            return true;
                        }

                        rest = "";
                        return false;
                    };

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    void Run(string command)
                    {
                        if (command == "list")
                        {
                            ShowBook(book);
                        }
                        else if (command == "ready")
                        {
                            ShowReady();
                        }
                        else if (command == "rest")
                        {
                            meditate();
                        }
                        else if (readCast(command, out string spellName))
                        {
                            CastByName(spellName);
                        }
                        else if (readForget(command, out string pageName))
                        {
                            Forget(pageName);
                        }
                        else
                        {
                            Console.WriteLine("Try list, ready, cast NAME, forget NAME, rest or done.");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);

                    delegate bool TryRead(string text, out string rest);
                    """,
                ExpectedOutput = "Command?\n1. Spark (1 mana)\n2. Echo (3 mana)\n3. Firebolt (3 mana)\n4. Frost lance (4 mana)\n5. Withering (5 mana)\nCommand?\nReady: Spark, Echo, Firebolt, Frost lance, Withering\nCommand?\nWithering: the golem goes from 60 to 30. Mana: 3.\nCommand?\nEcho: the golem goes from 30 to 27. Mana: 0.\nCommand?\nNot enough mana for Echo.\nCommand?\nReady: nothing\nCommand?\nYou meditate. Mana: 3.\nCommand?\nEcho: the golem goes from 27 to 21. Mana: 0.\nCommand?\nNot enough mana for Frost lance.\nCommand?\nYou forget Spark.\nCommand?\nYou don't know a spell called spark.\nCommand?\nYou meditate. Mana: 3.\nCommand?\nYou meditate. Mana: 6.\nCommand?\nYou meditate. Mana: 9.\nCommand?\nFrost lance: the golem goes from 21 to 9. Mana: 5.\nCommand?\nFirebolt: the golem goes from 9 to 0. Mana: 2.\nThe golem crumbles! Practice complete.\nCommand?\nThe golem is already rubble.\nCommand?\nTry list, ready, cast NAME, forget NAME, rest or done.\nCommand?\nYou close the book. 4 spells, 2 mana left.",
                Input = ["list", "ready", "cast withering", "cast echo", "cast echo", "ready", "rest", "cast echo", "cast frost lance", "forget spark", "cast spark", "rest", "rest", "rest", "cast frost lance", "cast firebolt", "cast echo", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "Run(command)"],
                MustNotContain = ["Ready: nothing", "4 spells"],
                Hint = "The loop is the same shape as every command loop so far: print the prompt, read with ?? \"done\", break on done. Run already knows every command; the count of spells is book.Count.",
                Solution = """
                    // The spellbook

                    (string Name, int Cost, int Damage)[] bolts = [("Frost lance", 4, 12), ("Spark", 1, 4), ("Firebolt", 3, 9)];
                    var describe = (Spell spell) => $"{spell.Name} ({spell.Cost} mana)";
                    const int MaxMana = 10;
                    int golem = 60;
                    int mana = 8;

                    List<Spell> book = [];
                    foreach ((string name, int cost, int damage) in bolts)
                    {
                        book.Add(Bolt(name, cost, damage));
                    }

                    book.Add(Echo());
                    book.Add(new Spell("Withering", 5, static health => health / 2));
                    book.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : string.Compare(a.Name, b.Name, StringComparison.Ordinal));

                    var meditate = (int gain = 3) =>
                    {
                        mana = Math.Min(MaxMana, mana + gain);
                        Console.WriteLine($"You meditate. Mana: {mana}.");
                    };

                    TryRead readCast = Command("cast");
                    TryRead readForget = Command("forget");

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

                    Console.WriteLine($"You close the book. {book.Count} spells, {mana} mana left.");

                    Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));

                    Spell Echo()
                    {
                        int casts = 0;
                        return new Spell("Echo", 3, health =>
                        {
                            casts++;
                            return Math.Max(0, health - 3 * casts);
                        });
                    }

                    TryRead Command(string word) => (text, out rest) =>
                    {
                        string start = word + " ";
                        if (text.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                        {
                            rest = text.Substring(start.Length);
                            return true;
                        }

                        rest = "";
                        return false;
                    };

                    void ShowBook(List<Spell> spells)
                    {
                        if (spells.Count == 0)
                        {
                            Console.WriteLine("The book is empty.");
                            return;
                        }

                        for (int i = 0; i < spells.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {describe(spells[i])}");
                        }
                    }

                    string Names(List<Spell> spells)
                    {
                        List<string> names = [];
                        spells.ForEach(spell => names.Add(spell.Name));
                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowReady() => Console.WriteLine($"Ready: {Names(book.FindAll(spell => spell.Cost <= mana))}");

                    Spell? Lookup(string typed) => book.Find(spell => spell.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));

                    void Cast(Spell spell)
                    {
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem is already rubble.");
                            return;
                        }

                        if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                            return;
                        }

                        mana -= spell.Cost;
                        int before = golem;
                        golem = spell.Effect(golem);
                        Console.WriteLine($"{spell.Name}: the golem goes from {before} to {golem}. Mana: {mana}.");
                        if (golem == 0)
                        {
                            Console.WriteLine("The golem crumbles! Practice complete.");
                        }
                    }

                    void CastByName(string typed)
                    {
                        Spell? spell = Lookup(typed);
                        if (spell is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        Cast(spell);
                    }

                    void Forget(string typed)
                    {
                        Spell? page = Lookup(typed);
                        if (page is null)
                        {
                            Console.WriteLine($"You don't know a spell called {typed}.");
                            return;
                        }

                        string name = page.Name;
                        book.RemoveAll(spell => spell.Name == name);
                        Console.WriteLine($"You forget {name}.");
                    }

                    void Run(string command)
                    {
                        if (command == "list")
                        {
                            ShowBook(book);
                        }
                        else if (command == "ready")
                        {
                            ShowReady();
                        }
                        else if (command == "rest")
                        {
                            meditate();
                        }
                        else if (readCast(command, out string spellName))
                        {
                            CastByName(spellName);
                        }
                        else if (readForget(command, out string pageName))
                        {
                            Forget(pageName);
                        }
                        else
                        {
                            Console.WriteLine("Try list, ready, cast NAME, forget NAME, rest or done.");
                        }
                    }

                    record Spell(string Name, int Cost, Func<int, int> Effect);

                    delegate bool TryRead(string text, out string rest);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.6.9.d1",
                Prompt = """
                    This program builds two spells from two arrays and should print the lines below, but it stops with an IndexOutOfRangeException, Index was outside the bounds of the array. Fix the loop so each spell keeps its own damage:

                    ```text
                    Spark: 30 becomes 26
                    Firebolt: 30 becomes 21
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Spark", "Firebolt"];
                    int[] damages = [4, 9];
                    List<Spell> book = [];

                    for (int i = 0; i < names.Length; i++)
                    {
                        book.Add(new Spell(names[i], health => Math.Max(0, health - damages[i])));
                    }

                    foreach (Spell spell in book)
                    {
                        Console.WriteLine($"{spell.Name}: 30 becomes {spell.Effect(30)}");
                    }

                    record Spell(string Name, Func<int, int> Effect);
                    """,
                ExpectedOutput = "Spark: 30 becomes 26\nFirebolt: 30 becomes 21",
                Hint = "The names are read straight away, but the lambdas read damages[i] later, after the loop, when i is 2. Copy the damage into a variable declared inside the loop.",
                Solution = """
                    string[] names = ["Spark", "Firebolt"];
                    int[] damages = [4, 9];
                    List<Spell> book = [];

                    for (int i = 0; i < names.Length; i++)
                    {
                        int damage = damages[i];
                        book.Add(new Spell(names[i], health => Math.Max(0, health - damage)));
                    }

                    foreach (Spell spell in book)
                    {
                        Console.WriteLine($"{spell.Name}: 30 becomes {spell.Effect(30)}");
                    }

                    record Spell(string Name, Func<int, int> Effect);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does each bolt keep its own damage?",
                "Spell Bolt(string name, int cost, int damage) => new(name, cost, health => Math.Max(0, health - damage));",
                ["Each call to Bolt has its own damage parameter, and the lambda captures that", "Records copy the lambdas they're given", "foreach makes a copy of the whole table", "Because damage is a const"],
                0,
                "A new call means a new damage, kept alive by the lambda made in that call. No two bolts share one."),
            new QuizQuestion(
                "How does Echo remember how many times it has been cast?",
                null,
                ["Its lambda captures a counter declared in Echo(), which lives on as long as the spell does", "The record has a Casts property", "A static field counts the casts", "Cast passes the count in each time"],
                0,
                "Echo has finished long before the spell is cast, but its casts variable lives on inside the closure."),
            new QuizQuestion(
                "Why can the sort's lambda be static?",
                null,
                ["It works only from the two spells it's handed, and captures nothing", "Sort only accepts static lambdas", "Because Spell is a record", "So that it runs only once"],
                0,
                "A rule that needs nothing from outside can promise so with static, and the compiler holds it to that."),
            new QuizQuestion(
                "Why does Ready always show what the mage can cast right now?",
                null,
                ["Its lambda captures mana, so it reads the variable's latest value every time", "FindAll copies mana when the program starts", "ShowReady is static", "Because mana is a const"],
                0,
                "A captured variable is the variable itself, so each call of ShowReady sees the mana as it is at that moment."),
        ],
        RecapCards =
        [
            new RecapCard("3.6.9.c1", "How did a bolt carry its damage?", "Bolt(name, cost, damage) gave back a Spell whose lambda captured damage: health => Math.Max(0, health - damage)."),
            new RecapCard("3.6.9.c2", "How did Echo grow stronger with each cast?", "Echo() declared a casts counter and gave back a spell whose lambda captured it. Each cast added 1 and dealt 3 × casts."),
            new RecapCard("3.6.9.c3", "How did the program read cast NAME?", "With a TryRead delegate, which has an out parameter, made by Command(\"cast\"): its lambda captured the word and handed out the rest of the text."),
        ],
    };
}
