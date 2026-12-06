namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.17, Dates and times: a moment with DateTime, a day or a time of day on its own with DateOnly and TimeOnly, a
/// length of time with TimeSpan, one exact moment with DateTimeOffset, the rules of time zones, dates as text and back,
/// code that's told the time so it can be checked, and the bugs that hide on awkward days, ending with the in-game
/// calendar project. Each lesson adds one idea, and the practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_17
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DateTimeBasics(),
        DateOnlyAndTimeOnly(),
        TimeSpans(),
        DateTimeOffsets(),
        TimeZones(),
        ParsingAndFormattingDates(),
        TestableTime(),
        CommonDateBugs(),
        InGameCalendarProject(),
    ];

    private static LessonContent DateTimeBasics() => new()
    {
        LessonId = "1.17.1",
        Concept = """
            A **DateTime** is C#'s type for a date and a time of day together: a year, a month, a day, an hour, a minute and a second, all in one value.

            Games are full of dates and times. A save remembers when it was made. A festival falls on a set day, a quest has a deadline, and the inn opens at eight in the morning. Later in the course, Emberfall gets a world clock of its own (unit 8.8), with days, nights and a calendar of festivals.

            Think of the stamp a post office presses on a letter: the day, the month, the year and the hour, in one mark. Once it's pressed, it never changes. If the letter is held up for three days, nobody carves the old stamp into a new date; they press a new stamp.

            **A whole program:**

            ```
            DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
            Console.WriteLine($"Lantern Night: {festival:yyyy-MM-dd HH:mm}");
            ```

            ```text
            Lantern Night: 2026-10-31 21:05
            ```

            **Piece by piece:**

            - `DateTime` is the type, like `int` or `string`. Its values are moments on the calendar.
            - `new DateTime(...)` makes one, with `new` from lesson 1.9.12. The numbers go from the biggest part to the smallest: year, month, day, hour, minute, second.
            - Months are counted the way people count them, from 1 for January to 12 for December. Hours go from 0 to 23, so 21 is nine in the evening.
            - Leave off the last three numbers, as in `new DateTime(2026, 10, 31)`, and the time is midnight at the start of that day: 00:00.
            - `{festival:yyyy-MM-dd HH:mm}` is a format specifier, like `{price:F2}` from lesson 1.3.4. Its letters stand for parts of the date: `yyyy` is the four-digit year, `MM` the month, `dd` the day, `HH` the hour from 00 to 23 and `mm` the minutes. Everything else, the dashes, the space and the colon, is printed as it is. Capital `MM` is the month and small `mm` is minutes. Lesson 1.17.6 shows every letter.

            **Printing without a format.** You get the culture's style (lesson 1.11.10). Sharpen runs programs in en-US, so that's `10/31/2026 9:05:00 PM`. A format puts you in charge of exactly what's printed.

            **Reading the parts.** Each part has a name after a dot. `festival.Year` is 2026, `festival.Month` is 10 and `festival.Day` is 31, and `Hour`, `Minute` and `Second` give the time. `festival.DayOfWeek` is a value of the enum `DayOfWeek` (lesson 1.16.1), `DayOfWeek.Saturday`, which prints as `Saturday`. `festival.DayOfYear` is 304, because 31 October is the 304th day of 2026. `festival.Date` is the same day at midnight.

            **Changing a date gives a new one.** A DateTime is **immutable**, like a string (lesson 1.9.6). Its methods never change it: they give back a new DateTime, which you keep with `=`:

            ```
            festival = festival.AddDays(1);
            ```

            `AddDays`, `AddHours`, `AddMinutes`, `AddMonths` and `AddYears` move a date forwards, or backwards with a minus number: `AddHours(-2)` is two hours earlier. The calendar is taken care of for you. One day after 31 October is 1 November, and an hour after 23:30 on 31 December is 00:30 on 1 January of the next year.

            **Comparing.** The comparison operators work on dates the way they do on numbers, and earlier counts as smaller. `deadline < festival` is true when the deadline comes first.

            **The time right now.** `DateTime.Now` is the date and time on the device's clock as that line runs, and `DateTime.Today` is today at midnight. They're different every time the program runs, so the checks in this course use fixed dates made with `new`. Lesson 1.17.7 shows how to write code that uses the real time and can still be checked.

            **The rules:**

            1. Make a DateTime with `new DateTime(year, month, day)`, and add the hour, minute and second when you need a time.
            2. Months go from 1 to 12, days from 1 to the last day of that month, and hours from 0 to 23.
            3. Show it with a format, such as `{when:yyyy-MM-dd HH:mm}`.
            4. The `Add` methods give back a new DateTime. Keep it with `=`.

            **Common mistakes:**

            - A date that doesn't exist, such as `new DateTime(2026, 2, 30)`, or month 13, or the day and year swapped round, as in `new DateTime(31, 10, 2026)`. It compiles, but when it runs, it stops with an ArgumentOutOfRangeException: `Year, Month, and Day parameters describe an un-representable DateTime.`
            - Calling `festival.AddDays(1);` on its own. There's no error, but nothing changes: the new date is made and thrown away.
            - `mm` for the month. `{festival:yyyy-mm-dd}` prints the minutes where the month should be: `2026-05-31`.
            """,
        UnderTheHood = """
            Inside, a DateTime is one whole number of the long type (lesson 1.10.4): the count of ticks since midnight at the start of 1 January in the year 1. A tick is a ten-millionth of a second, so there are 10,000,000 ticks in a second and 864,000,000,000 in a day. `festival.Ticks` shows the count.

            That's why dates are quick to work with. Comparing two dates compares two numbers, and `AddDays(1)` adds 864,000,000,000. The year, month and day are worked out from the count when you ask for them, using the rules of the Gregorian calendar, the one most of the world uses, leap years and all. `DateTime.IsLeapYear(2028)` is true, and `DateTime.DaysInMonth(2026, 2)` is 28.

            The count can't go below the start of year 1 or past the end of year 9999. `DateTime.MinValue` and `DateTime.MaxValue` are the two ends of that range, and adding past either end throws an exception.

            A DateTime also remembers a Kind: whether it's the device's local time, UTC (the world's reference clock), or unspecified. `new DateTime(...)` makes unspecified ones. Lesson 1.17.4 shows why that's sometimes not enough.

            Like an int, and unlike an array (lesson 1.15.5), a DateTime is copied when you assign it to another variable. After `DateTime start = festival;` and then `festival = festival.AddDays(1);`, start still holds the old date.
            """,
        Examples =
        [
            new WorkedExample(
                "Lantern Night",
                """
                DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);

                Console.WriteLine($"Lantern Night: {festival:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Year {festival.Year}, month {festival.Month}, day {festival.Day}");
                Console.WriteLine($"It falls on a {festival.DayOfWeek}, day {festival.DayOfYear} of the year.");
                """,
                """
                This prints:

                ```text
                Lantern Night: 2026-10-31 21:05
                Year 2026, month 10, day 31
                It falls on a Saturday, day 304 of the year.
                ```

                Line 1 makes the DateTime: the year, month and day, then 21 hours, 5 minutes and 0 seconds. Line 3 shows it with a format. Lines 4 and 5 read its parts, each with its own name after the dot. `DayOfWeek` is worked out from the date: nobody had to tell C# that 31 October 2026 is a Saturday.

                **Try this:** change the day from 31 to 32 and run it. The program compiles, then stops with an ArgumentOutOfRangeException, because October has no 32nd day.
                """),
            new WorkedExample(
                "A day later, two hours earlier",
                """
                DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
                DateTime nextDay = festival.AddDays(1);
                DateTime lanternsLit = festival.AddHours(-2);

                Console.WriteLine($"Festival:     {festival:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Next day:     {nextDay:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Lanterns lit: {lanternsLit:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Lit before the festival? {lanternsLit < festival}");
                """,
                """
                This prints:

                ```text
                Festival:     2026-10-31 21:05
                Next day:     2026-11-01 21:05
                Lanterns lit: 2026-10-31 19:05
                Lit before the festival? True
                ```

                `AddDays(1)` gives back a new DateTime one day on. October has 31 days, so the day after the 31st is 1 November: the month changes by itself. `AddHours(-2)` goes back two hours. `festival` itself never changes: each method made a new date, kept in a new variable.

                The last line compares two dates with `<`. Earlier is smaller, so it's true.

                **Try this:** change `AddDays(1)` to `AddMonths(2)`, and see the date move into the next year.
                """),
            new WorkedExample(
                "Five nights on watch",
                """
                DateTime watch = new DateTime(2026, 12, 28, 22, 0, 0);

                for (int night = 1; night <= 5; night++)
                {
                    Console.WriteLine($"Night {night}: {watch.DayOfWeek} {watch:yyyy-MM-dd HH:mm}");
                    watch = watch.AddDays(1);
                }
                """,
                """
                This prints:

                ```text
                Night 1: Monday 2026-12-28 22:00
                Night 2: Tuesday 2026-12-29 22:00
                Night 3: Wednesday 2026-12-30 22:00
                Night 4: Thursday 2026-12-31 22:00
                Night 5: Friday 2027-01-01 22:00
                ```

                The loop prints the watch, then moves it on a day with `watch = watch.AddDays(1);`. Without the `watch =`, every night would print the same date. On the fifth night the year changes too, and the day of the week keeps up.

                **Try this:** make the watch every other night by changing `AddDays(1)` to `AddDays(2)`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime day = new DateTime(2026, 3, 31);
                day.AddDays(1);
                Console.WriteLine($"{day:yyyy-MM-dd}");
                """,
                "What does this print?",
                ["2026-03-31", "2026-04-01", "2026-03-32", "Nothing: it doesn't compile"],
                0,
                "AddDays gives back a new DateTime, but line 2 doesn't keep it, so day is still 31 March."),
            new PredictQuestion(
                """
                DateTime dawn = new DateTime(2026, 6, 21, 4, 45, 0);
                Console.WriteLine($"{dawn:yyyy-mm-dd}");
                """,
                "What does this print?",
                ["2026-45-21", "2026-06-21", "2026-04-21", "Nothing: it stops with an exception"],
                0,
                "Small mm is minutes, not the month, so the 45 minutes are printed where the month should be."),
            new PredictQuestion(
                """
                DateTime eve = new DateTime(2026, 12, 31, 23, 0, 0);
                DateTime later = eve.AddHours(2);
                Console.WriteLine($"{later.Year} {later.Month} {later.Day} {later.Hour}");
                """,
                "What does this print?",
                ["2027 1 1 1", "2026 12 31 25", "2026 12 32 1", "2026 12 31 1"],
                0,
                "Two hours after 23:00 on 31 December is 01:00 on 1 January. The day, month and year all move on together."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The harvest fair",
                Prompt = """
                    The harvest fair opens on 12 September 2026 at 10:30. Write a program that makes a DateTime for it and prints it with a format:

                    ```text
                    Harvest Fair: 2026-09-12 10:30
                    ```
                    """,
                ExpectedOutput = "Harvest Fair: 2026-09-12 10:30",
                MustContain = ["new DateTime(", "yyyy-MM-dd HH:mm"],
                MustNotContain = ["2026-09-12"],
                Hint = "new DateTime(2026, 9, 12, 10, 30, 0), then print it with {fair:yyyy-MM-dd HH:mm} inside $\"...\".",
                Solution = """
                    DateTime fair = new DateTime(2026, 9, 12, 10, 30, 0);
                    Console.WriteLine($"Harvest Fair: {fair:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Take the date apart",
                Prompt = """
                    Print the parts of `fair`, one on each line, reading each from the date with its name after a dot:

                    ```text
                    Year: 2026
                    Month: 9
                    Day: 12
                    Day of the week: Saturday
                    ```
                    """,
                StarterCode = """
                    DateTime fair = new DateTime(2026, 9, 12, 10, 30, 0);

                    // Print the parts of the date here.
                    """,
                ExpectedOutput = "Year: 2026\nMonth: 9\nDay: 12\nDay of the week: Saturday",
                MustContain = [".Year", ".Month", ".DayOfWeek"],
                MustNotContain = ["Saturday"],
                Hint = "fair.Year, fair.Month, fair.Day and fair.DayOfWeek, each inside { } in an interpolated string.",
                Solution = """
                    DateTime fair = new DateTime(2026, 9, 12, 10, 30, 0);

                    Console.WriteLine($"Year: {fair.Year}");
                    Console.WriteLine($"Month: {fair.Month}");
                    Console.WriteLine($"Day: {fair.Day}");
                    Console.WriteLine($"Day of the week: {fair.DayOfWeek}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Three days' march",
                Prompt = """
                    The army leaves at 06:00 on 30 October 2026 and marches for 3 days. Write a program that makes the leaving time, works out the arrival with `AddDays`, and prints both:

                    ```text
                    Leave: 2026-10-30 06:00
                    Arrive: 2026-11-02 06:00
                    ```
                    """,
                ExpectedOutput = "Leave: 2026-10-30 06:00\nArrive: 2026-11-02 06:00",
                MustContain = ["AddDays(3)"],
                MustNotContain = ["2026-11-02", "2026, 11"],
                Hint = "DateTime arrive = leave.AddDays(3); October has 31 days, and AddDays knows that.",
                Solution = """
                    DateTime leave = new DateTime(2026, 10, 30, 6, 0, 0);
                    DateTime arrive = leave.AddDays(3);

                    Console.WriteLine($"Leave: {leave:yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"Arrive: {arrive:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Too late for the bridge",
                Prompt = """
                    The bridge closes at 18:00 on 5 November 2026, and the caravan arrives at 19:15 the same day. Write a program that makes both dates, prints their times with the format `HH:mm`, and compares them to say whether the caravan is too late:

                    ```text
                    Bridge closes: 18:00
                    Caravan arrives: 19:15
                    Too late: True
                    ```
                    """,
                ExpectedOutput = "Bridge closes: 18:00\nCaravan arrives: 19:15\nToo late: True",
                MustContain = ["HH:mm"],
                MustNotContain = ["True", "18:00", "19:15"],
                Hint = "{closing:HH:mm} shows just the time. The caravan is too late when arrival > closing.",
                Solution = """
                    DateTime closing = new DateTime(2026, 11, 5, 18, 0, 0);
                    DateTime arrival = new DateTime(2026, 11, 5, 19, 15, 0);

                    Console.WriteLine($"Bridge closes: {closing:HH:mm}");
                    Console.WriteLine($"Caravan arrives: {arrival:HH:mm}");
                    Console.WriteLine($"Too late: {arrival > closing}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: into the new year",
                Prompt = """
                    Without looking back, write a program that makes the moment 23:30 on 31 December 2026, adds 45 minutes with `AddMinutes`, and prints both:

                    ```text
                    Old year: 2026-12-31 23:30
                    New year: 2027-01-01 00:15
                    ```
                    """,
                ExpectedOutput = "Old year: 2026-12-31 23:30\nNew year: 2027-01-01 00:15",
                MustContain = ["AddMinutes(45)"],
                MustNotContain = ["2027"],
                Hint = "new DateTime(2026, 12, 31, 23, 30, 0), then .AddMinutes(45) kept in a second variable. The format is yyyy-MM-dd HH:mm.",
                Solution = """
                    DateTime late = new DateTime(2026, 12, 31, 23, 30, 0);
                    DateTime later = late.AddMinutes(45);

                    Console.WriteLine($"Old year: {late:yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"New year: {later:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Market every Tuesday",
                Prompt = """
                    This loop should print four market days, a week apart, but it prints the same date four times. Add one line so it prints:

                    ```text
                    Market 1: 2026-11-03 (Tuesday)
                    Market 2: 2026-11-10 (Tuesday)
                    Market 3: 2026-11-17 (Tuesday)
                    Market 4: 2026-11-24 (Tuesday)
                    ```
                    """,
                StarterCode = """
                    DateTime market = new DateTime(2026, 11, 3, 9, 0, 0);

                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"Market {i}: {market:yyyy-MM-dd} ({market.DayOfWeek})");
                    }
                    """,
                ExpectedOutput = "Market 1: 2026-11-03 (Tuesday)\nMarket 2: 2026-11-10 (Tuesday)\nMarket 3: 2026-11-17 (Tuesday)\nMarket 4: 2026-11-24 (Tuesday)",
                MustContain = ["AddDays(7)"],
                Hint = "After printing, move market on a week, and keep the new date: market = market.AddDays(7);",
                Solution = """
                    DateTime market = new DateTime(2026, 11, 3, 9, 0, 0);

                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"Market {i}: {market:yyyy-MM-dd} ({market.DayOfWeek})");
                        market = market.AddDays(7);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hand it in by six",
                Prompt = """
                    A quest must be handed in by 18:00, two days after the day it's given, whatever time of day it was given. Write a method `DateTime Deadline(DateTime given)` that uses `.Date` to go back to midnight, then adds 2 days and 18 hours. Call it for a quest given at 09:15 and one given at 23:50, both on 4 May 2026:

                    ```text
                    Given 2026-05-04 09:15, due 2026-05-06 18:00
                    Given 2026-05-04 23:50, due 2026-05-06 18:00
                    ```
                    """,
                ExpectedOutput = "Given 2026-05-04 09:15, due 2026-05-06 18:00\nGiven 2026-05-04 23:50, due 2026-05-06 18:00",
                MustContain = ["DateTime Deadline(DateTime ", ".Date", "AddDays(2)", "AddHours(18)"],
                Hint = "given.Date is midnight on the same day. Chain the rest: given.Date.AddDays(2).AddHours(18).",
                Solution = """
                    DateTime morning = new DateTime(2026, 5, 4, 9, 15, 0);
                    DateTime night = new DateTime(2026, 5, 4, 23, 50, 0);

                    Console.WriteLine($"Given {morning:yyyy-MM-dd HH:mm}, due {Deadline(morning):yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"Given {night:yyyy-MM-dd HH:mm}, due {Deadline(night):yyyy-MM-dd HH:mm}");

                    DateTime Deadline(DateTime given) => given.Date.AddDays(2).AddHours(18);
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Count the market days",
                Prompt = """
                    In Ashford, the market is held every Wednesday. Write a program that starts at 1 December 2026, steps through the month a day at a time with a while loop, and counts the days whose `DayOfWeek` is `DayOfWeek.Wednesday`. Stop when the month is no longer 12:

                    ```text
                    Market days in December 2026: 5
                    ```
                    """,
                ExpectedOutput = "Market days in December 2026: 5",
                MustContain = ["DayOfWeek.Wednesday", "AddDays(1)"],
                MustNotContain = ["2026: 5"],
                Hint = "while (day.Month == 12) { if the day is a Wednesday, count it; then day = day.AddDays(1); }",
                Solution = """
                    DateTime day = new DateTime(2026, 12, 1);
                    int markets = 0;

                    while (day.Month == 12)
                    {
                        if (day.DayOfWeek == DayOfWeek.Wednesday)
                        {
                            markets++;
                        }
                        day = day.AddDays(1);
                    }

                    Console.WriteLine($"Market days in December 2026: {markets}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Day and night on the road",
                Prompt = """
                    The hero sets out at 05:00 on 14 March 2026. The road has 5 legs of 4 hours each. Write a method `bool IsDaytime(DateTime when)` that's true from 06:00 up to, but not including, 20:00, using `when.Hour`. Then, after each leg, print the time and whether it's day or time to camp:

                    ```text
                    Set out: 2026-03-14 05:00
                    Leg 1 ends 2026-03-14 09:00: day
                    Leg 2 ends 2026-03-14 13:00: day
                    Leg 3 ends 2026-03-14 17:00: day
                    Leg 4 ends 2026-03-14 21:00: night, make camp
                    Leg 5 ends 2026-03-15 01:00: night, make camp
                    ```
                    """,
                ExpectedOutput = "Set out: 2026-03-14 05:00\nLeg 1 ends 2026-03-14 09:00: day\nLeg 2 ends 2026-03-14 13:00: day\nLeg 3 ends 2026-03-14 17:00: day\nLeg 4 ends 2026-03-14 21:00: night, make camp\nLeg 5 ends 2026-03-15 01:00: night, make camp",
                MustContain = ["bool IsDaytime(DateTime ", "AddHours(4)", ".Hour"],
                Hint = "Keep one DateTime for the clock. In a for loop, move it on with clock = clock.AddHours(4); then pick \"day\" or \"night, make camp\" with IsDaytime(clock) ? ... : ...",
                Solution = """
                    DateTime clock = new DateTime(2026, 3, 14, 5, 0, 0);
                    Console.WriteLine($"Set out: {clock:yyyy-MM-dd HH:mm}");

                    for (int leg = 1; leg <= 5; leg++)
                    {
                        clock = clock.AddHours(4);
                        string part = IsDaytime(clock) ? "day" : "night, make camp";
                        Console.WriteLine($"Leg {leg} ends {clock:yyyy-MM-dd HH:mm}: {part}");
                    }

                    bool IsDaytime(DateTime when) => when.Hour >= 6 && when.Hour < 20;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.1.d1",
                Prompt = """
                    This program compiles, but when it runs it stops with an ArgumentOutOfRangeException: `Year, Month, and Day parameters describe an un-representable DateTime.` Fix it so it prints:

                    ```text
                    Gates open: 2026-04-01 08:00
                    ```
                    """,
                BrokenCode = """
                    DateTime gates = new DateTime(1, 4, 2026, 8, 0, 0);
                    Console.WriteLine($"Gates open: {gates:yyyy-MM-dd HH:mm}");
                    """,
                ExpectedOutput = "Gates open: 2026-04-01 08:00",
                Hint = "The numbers go from the biggest part to the smallest. Which one is the year?",
                Solution = """
                    DateTime gates = new DateTime(2026, 4, 1, 8, 0, 0);
                    Console.WriteLine($"Gates open: {gates:yyyy-MM-dd HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.1.d2",
                Prompt = """
                    A potion lasts 90 minutes, but this program says it wears off at 13:00, the moment it's drunk. Fix it so it prints:

                    ```text
                    Potion drunk: 13:00
                    Wears off: 14:30
                    ```
                    """,
                BrokenCode = """
                    DateTime drunk = new DateTime(2026, 5, 1, 13, 0, 0);
                    DateTime wearsOff = drunk;
                    wearsOff.AddMinutes(90);

                    Console.WriteLine($"Potion drunk: {drunk:HH:mm}");
                    Console.WriteLine($"Wears off: {wearsOff:HH:mm}");
                    """,
                ExpectedOutput = "Potion drunk: 13:00\nWears off: 14:30",
                Hint = "A DateTime is immutable. AddMinutes gives back a new date: where does it go?",
                Solution = """
                    DateTime drunk = new DateTime(2026, 5, 1, 13, 0, 0);
                    DateTime wearsOff = drunk.AddMinutes(90);

                    Console.WriteLine($"Potion drunk: {drunk:HH:mm}");
                    Console.WriteLine($"Wears off: {wearsOff:HH:mm}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this DateTime hold?",
                "new DateTime(2026, 10, 31)",
                ["31 October 2026 at midnight, 00:00", "31 October 2026 at noon", "The 31st day of the 10th week of 2026", "31 October 2026 at whatever time the program runs"],
                0,
                "With only the year, month and day, the time is midnight at the start of that day."),
            new QuizQuestion(
                "Why does this print 2026-03-31, not 2026-04-01?",
                "DateTime day = new DateTime(2026, 3, 31);\nday.AddDays(1);\nConsole.WriteLine($\"{day:yyyy-MM-dd}\");",
                ["AddDays gives back a new DateTime, and the code doesn't keep it", "AddDays can't go past the end of a month", "AddDays needs a minus number", "The format leaves out the day"],
                0,
                "A DateTime is immutable. day = day.AddDays(1); keeps the new date."),
            new QuizQuestion(
                "In a date format, what's the difference between MM and mm?",
                null,
                ["MM is the month; mm is the minutes", "MM is the minutes; mm is the month", "There's no difference", "MM is the month's name; mm is its number"],
                0,
                "Capital M is for months and small m for minutes. Mixing them up prints the wrong number in the wrong place, with no error."),
            new QuizQuestion(
                "Why do the checks in this course use new DateTime(...) instead of DateTime.Now?",
                null,
                ["DateTime.Now is different every run, so the output would never match", "DateTime.Now doesn't work on phones", "DateTime.Now is always midnight", "new DateTime(...) runs faster"],
                0,
                "A check compares the output with what's expected. A program that prints the real time prints something different every time."),
            new QuizQuestion(
                "What happens when this line runs?",
                "DateTime d = new DateTime(2026, 13, 1);",
                ["It stops with an ArgumentOutOfRangeException", "It makes 1 January 2027", "It makes 1 December 2026", "It doesn't compile"],
                0,
                "There's no 13th month. The compiler doesn't check the numbers, so the problem shows up when the line runs."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.1.c1", "What is a DateTime?", "C#'s type for a date and a time of day together, made like new DateTime(2026, 10, 31, 21, 5, 0)."),
            new RecapCard("1.17.1.c2", "How do you move a DateTime three days on?", "date = date.AddDays(3); AddDays gives back a new DateTime, so keep it with =."),
            new RecapCard("1.17.1.c3", "Which format prints 2026-10-31 21:05?", "yyyy-MM-dd HH:mm. Capital MM is the month and small mm is the minutes."),
            new RecapCard("1.17.1.c4", "Which day of the week is a DateTime?", "Its DayOfWeek, such as DayOfWeek.Saturday, worked out from the date."),
        ],
    };

    private static LessonContent DateOnlyAndTimeOnly() => new()
    {
        LessonId = "1.17.2",
        Concept = """
            A DateTime always holds both a date and a time, even when you only care about one of them. C# has a type for each half. A **DateOnly** is a calendar date with no time of day, and a **TimeOnly** is a time of day with no date.

            A festival falls on a day, not at a moment, and so does a birthday or the last day of a siege. The inn opens at 08:00 every day: that's a time with no date. Squeezed into a DateTime, each carries a part that means nothing, a made-up midnight or a made-up day, and that part gets in the way. Two DateTimes on the same day aren't equal if their times differ, even when the time was never meant to be there.

            Think of a wall calendar and a clock. The calendar tells you which day it is, and the clock tells you the time. A DateTime is the two glued together; DateOnly is the calendar on its own, and TimeOnly is the clock.

            **A whole program:**

            ```
            DateOnly festival = new DateOnly(2026, 10, 31);
            TimeOnly opening = new TimeOnly(8, 0);

            Console.WriteLine($"Festival day: {festival:yyyy-MM-dd}");
            Console.WriteLine($"The inn opens at {opening:HH:mm}");
            ```

            ```text
            Festival day: 2026-10-31
            The inn opens at 08:00
            ```

            **Piece by piece:**

            - `new DateOnly(2026, 10, 31)` makes a date from a year, a month and a day, in the same order as a DateTime, with nothing after them.
            - `new TimeOnly(8, 0)` makes a time from an hour and a minute. Add a third number for seconds: `new TimeOnly(8, 0, 30)`.
            - The formats work as before, but each type only has its own letters: a DateOnly has `yyyy`, `MM` and `dd`, and a TimeOnly has `HH` and `mm`.

            **What a DateOnly can do.** It has `Year`, `Month`, `Day`, `DayOfWeek` and `DayOfYear`, like a DateTime. It moves with `AddDays`, `AddMonths` and `AddYears`, and like a DateTime it's immutable, so keep the new date with `=`. To count the days between two dates, use `DayNumber`, a whole number that counts the days since the start of the calendar. Take one from the other:

            ```
            int daysLeft = festival.DayNumber - today.DayNumber;
            ```

            **What a TimeOnly can do.** It has `Hour`, `Minute` and `Second`, and moves with `AddHours` and `AddMinutes`. It goes round like a clock face: two hours after 23:00 is 01:00, because a TimeOnly has no date to move on to the next day. `IsBetween(start, end)` asks whether a time falls in a range. The start counts as inside and the end doesn't, so a shop open from 08:00 to 22:00 is closed at 22:00 exactly. A range can cross midnight, too: a watch from 22:00 to 06:00 includes 03:00.

            **Splitting and joining.** `DateOnly.FromDateTime(when)` and `TimeOnly.FromDateTime(when)` take the two halves out of a DateTime. `day.ToDateTime(time)` puts them back together into a DateTime, when you need a real moment, such as fireworks 90 minutes after an opening at 23:10, which land on the next day.

            **Which one to use:**

            1. Something that happens on a whole day: DateOnly.
            2. A time that's the same every day, such as opening hours: TimeOnly.
            3. One moment, on one day, at one time: DateTime.

            **Common mistakes:**

            - Asking a DateOnly for hours. `festival.AddHours(3)` is **CS1061**, `'DateOnly' does not contain a definition for 'AddHours'`. A date has no hours: join it to a TimeOnly with `ToDateTime` first.
            - Putting a DateOnly where a DateTime should go. `DateTime day = new DateOnly(2026, 10, 31);` is **CS0029**, `Cannot implicitly convert type 'System.DateOnly' to 'System.DateTime'`.
            - A time letter in a DateOnly's format, such as `{festival:yyyy-MM-dd HH:mm}`. It compiles, but stops with a FormatException when it runs, because there's no time to show.
            - Writing midnight as `new TimeOnly(24, 0)`. Hours go from 0 to 23, so it stops with an ArgumentOutOfRangeException. Midnight is `new TimeOnly(0, 0)`.
            """,
        UnderTheHood = """
            DateOnly and TimeOnly arrived in .NET 6, in 2021. Before that, programs used a DateTime at midnight for a date, and for a time of day they kept the hours and minutes some other way. You'll still meet plenty of that code.

            Inside, a DateOnly is one int: its DayNumber, the count of days since 1 January in the year 1. For 31 October 2026, that's 739,919. That's why taking one DayNumber from another gives the days between two dates, and why AddDays is just adding to a number. `DateOnly.FromDayNumber(739919)` turns the number back into the date.

            A TimeOnly is the count of ticks since midnight, the same ticks a DateTime counts (lesson 1.17.1). When an AddHours goes past the end of the day, the count is wrapped back round to the start, the way the remainder from `%` wraps a number round (lesson 1.10.1). That's how 23:00 plus 2 hours becomes 01:00.

            Each type knows which format letters make sense for it. A DateOnly checks its format string and refuses any letter for a time, and a TimeOnly refuses letters for a date. Without a format, they're shown the culture's way: in en-US, `10/31/2026` and `8:00 AM`.
            """,
        Examples =
        [
            new WorkedExample(
                "A day and a time",
                """
                DateOnly festival = new DateOnly(2026, 10, 31);
                TimeOnly opening = new TimeOnly(8, 0);
                TimeOnly closing = new TimeOnly(22, 30);

                Console.WriteLine($"Festival day: {festival:yyyy-MM-dd}, a {festival.DayOfWeek}");
                Console.WriteLine($"The inn opens at {opening:HH:mm} and closes at {closing:HH:mm}.");
                Console.WriteLine($"The day after: {festival.AddDays(1):yyyy-MM-dd}");
                """,
                """
                This prints:

                ```text
                Festival day: 2026-10-31, a Saturday
                The inn opens at 08:00 and closes at 22:30.
                The day after: 2026-11-01
                ```

                The festival is a DateOnly, because it lasts the whole day. The opening and closing times are TimeOnly values, because they're the same every day. A DateOnly knows its day of the week and moves with AddDays, just like a DateTime.

                **Try this:** add `{opening.Hour}` to the second line and see the hour on its own, 8.
                """),
            new WorkedExample(
                "Round the clock",
                """
                TimeOnly watch = new TimeOnly(20, 0);

                for (int shift = 1; shift <= 4; shift++)
                {
                    Console.WriteLine($"Shift {shift} starts at {watch:HH:mm}");
                    watch = watch.AddHours(3);
                }
                """,
                """
                This prints:

                ```text
                Shift 1 starts at 20:00
                Shift 2 starts at 23:00
                Shift 3 starts at 02:00
                Shift 4 starts at 05:00
                ```

                Each trip round the loop moves the watch on 3 hours. After 23:00, it goes round past midnight to 02:00, like the hands of a clock. A TimeOnly has no date, so nothing records that a new day has begun.

                **Try this:** change `AddHours(3)` to `AddHours(8)`, and see the shifts come back round to 20:00.
                """),
            new WorkedExample(
                "Days until the fair",
                """
                DateOnly today = new DateOnly(2026, 10, 20);
                DateOnly fair = new DateOnly(2026, 11, 7);

                int daysLeft = fair.DayNumber - today.DayNumber;
                Console.WriteLine($"{daysLeft} days until the fair.");
                Console.WriteLine($"Is the fair later than today? {fair > today}");
                """,
                """
                This prints:

                ```text
                18 days until the fair.
                Is the fair later than today? True
                ```

                Each DayNumber counts days from the start of the calendar, so the difference between two of them is the number of days between the dates: 11 left in October after the 20th, and 7 in November. Dates compare with `>` and `<`, just like DateTimes.

                **Try this:** swap `fair` and `today` in the subtraction. The answer is -18: the fair was 18 days before.
                """),
            new WorkedExample(
                "Open or closed",
                """
                TimeOnly opens = new TimeOnly(8, 0);
                TimeOnly closes = new TimeOnly(22, 0);
                TimeOnly[] visits = [new TimeOnly(7, 59), new TimeOnly(8, 0), new TimeOnly(21, 59), new TimeOnly(22, 0)];

                foreach (TimeOnly visit in visits)
                {
                    string state = visit.IsBetween(opens, closes) ? "open" : "closed";
                    Console.WriteLine($"{visit:HH:mm} {state}");
                }
                """,
                """
                This prints:

                ```text
                07:59 closed
                08:00 open
                21:59 open
                22:00 closed
                ```

                `IsBetween` counts the start of the range as inside and the end as outside. So 08:00 is open, and 22:00, the moment the door shuts, is closed.

                **Try this:** swap the arguments, to `visit.IsBetween(closes, opens)`. Now the range runs from 22:00 round past midnight to 08:00, and every answer flips.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeOnly late = new TimeOnly(23, 30);
                Console.WriteLine($"{late.AddMinutes(45):HH:mm}");
                """,
                "What does this print?",
                ["00:15", "24:15", "23:75", "Nothing: it stops with an exception"],
                0,
                "A TimeOnly goes round like a clock. 45 minutes after 23:30 is 00:15, and there's no date to move on."),
            new PredictQuestion(
                """
                TimeOnly now = new TimeOnly(22, 0);
                Console.WriteLine(now.IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0)));
                """,
                "What does this print?",
                ["False", "True", "22:00", "Nothing: it doesn't compile"],
                0,
                "IsBetween counts the start as inside but not the end, so 22:00 is just outside a range ending at 22:00."),
            new PredictQuestion(
                """
                DateOnly christmas = new DateOnly(2026, 12, 25);
                DateOnly lastDay = new DateOnly(2026, 12, 31);
                Console.WriteLine(lastDay.DayNumber - christmas.DayNumber);
                """,
                "What does this print?",
                ["6", "7", "31", "25"],
                0,
                "31 take away 25 is 6. Taking one DayNumber from another counts the days from one date to the other."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The Midwinter Feast",
                Prompt = """
                    The Midwinter Feast lasts all day on 21 December 2026. Write a program that makes it as a DateOnly and prints it with its day of the week:

                    ```text
                    Midwinter Feast: 2026-12-21 (Monday)
                    ```
                    """,
                ExpectedOutput = "Midwinter Feast: 2026-12-21 (Monday)",
                MustContain = ["new DateOnly(", ".DayOfWeek"],
                MustNotContain = ["Monday", "2026-12-21"],
                Hint = "new DateOnly(2026, 12, 21), then {feast:yyyy-MM-dd} and {feast.DayOfWeek} in one interpolated string.",
                Solution = """
                    DateOnly feast = new DateOnly(2026, 12, 21);
                    Console.WriteLine($"Midwinter Feast: {feast:yyyy-MM-dd} ({feast.DayOfWeek})");
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The morning ferry",
                Prompt = """
                    The ferry leaves at 06:45 every morning and the crossing takes 50 minutes. Write a program with a TimeOnly for the time it leaves, and work out when it lands with `AddMinutes`:

                    ```text
                    Ferry leaves: 06:45
                    Ferry lands: 07:35
                    ```
                    """,
                ExpectedOutput = "Ferry leaves: 06:45\nFerry lands: 07:35",
                MustContain = ["new TimeOnly(", "AddMinutes(50)"],
                MustNotContain = ["07:35", "7, 35"],
                Hint = "TimeOnly leaves = new TimeOnly(6, 45); then TimeOnly lands = leaves.AddMinutes(50); and print both with HH:mm.",
                Solution = """
                    TimeOnly leaves = new TimeOnly(6, 45);
                    TimeOnly lands = leaves.AddMinutes(50);

                    Console.WriteLine($"Ferry leaves: {leaves:HH:mm}");
                    Console.WriteLine($"Ferry lands: {lands:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Split the save time",
                Prompt = """
                    `saved` is when the game was last saved. Take out its date as a `DateOnly day` and its time as a `TimeOnly time`, and print them:

                    ```text
                    Day: 2026-08-09
                    Time: 19:42
                    ```
                    """,
                StarterCode = """
                    DateTime saved = new DateTime(2026, 8, 9, 19, 42, 0);

                    // Split saved into a DateOnly and a TimeOnly here.
                    """,
                ExpectedOutput = "Day: 2026-08-09\nTime: 19:42",
                MustContain = ["DateOnly.FromDateTime(saved)", "TimeOnly.FromDateTime(saved)"],
                Hint = "DateOnly day = DateOnly.FromDateTime(saved); and the same with TimeOnly. Then print day with yyyy-MM-dd and time with HH:mm.",
                Solution = """
                    DateTime saved = new DateTime(2026, 8, 9, 19, 42, 0);

                    DateOnly day = DateOnly.FromDateTime(saved);
                    TimeOnly time = TimeOnly.FromDateTime(saved);

                    Console.WriteLine($"Day: {day:yyyy-MM-dd}");
                    Console.WriteLine($"Time: {time:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Is the forge open?",
                Prompt = """
                    The forge is open from 07:00 to 19:00. Write a program with an array of three visits, 06:30, 12:00 and 19:00, and use `IsBetween` in a foreach loop to say whether the forge is open at each:

                    ```text
                    06:30: closed
                    12:00: open
                    19:00: closed
                    ```
                    """,
                ExpectedOutput = "06:30: closed\n12:00: open\n19:00: closed",
                MustContain = [".IsBetween(", "foreach"],
                Hint = "TimeOnly[] visits = [new TimeOnly(6, 30), ...]; then visit.IsBetween(opens, closes) ? \"open\" : \"closed\" for each.",
                Solution = """
                    TimeOnly opens = new TimeOnly(7, 0);
                    TimeOnly closes = new TimeOnly(19, 0);
                    TimeOnly[] visits = [new TimeOnly(6, 30), new TimeOnly(12, 0), new TimeOnly(19, 0)];

                    foreach (TimeOnly visit in visits)
                    {
                        string state = visit.IsBetween(opens, closes) ? "open" : "closed";
                        Console.WriteLine($"{visit:HH:mm}: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: days until the feast",
                Prompt = """
                    Without looking back, write a program that makes two DateOnly values, 20 November 2026 for today and 21 December 2026 for the feast, and works out the days between them from their DayNumbers:

                    ```text
                    31 days until the Midwinter Feast.
                    ```
                    """,
                ExpectedOutput = "31 days until the Midwinter Feast.",
                MustContain = [".DayNumber"],
                MustNotContain = ["31 days"],
                Hint = "int days = feast.DayNumber - today.DayNumber; The later date comes first, so the answer is positive.",
                Solution = """
                    DateOnly today = new DateOnly(2026, 11, 20);
                    DateOnly feast = new DateOnly(2026, 12, 21);

                    int days = feast.DayNumber - today.DayNumber;
                    Console.WriteLine($"{days} days until the Midwinter Feast.");
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The night watch",
                Prompt = """
                    The night watch runs from 22:00 to 06:00, across midnight. Write a method `bool OnWatch(TimeOnly time)` that uses `IsBetween`, and use it to report on 21:00, 23:30, 03:00 and 06:00:

                    ```text
                    21:00: off duty
                    23:30: on watch
                    03:00: on watch
                    06:00: off duty
                    ```
                    """,
                ExpectedOutput = "21:00: off duty\n23:30: on watch\n03:00: on watch\n06:00: off duty",
                MustContain = ["bool OnWatch(TimeOnly ", ".IsBetween("],
                Hint = "time.IsBetween(new TimeOnly(22, 0), new TimeOnly(6, 0)) handles the range across midnight for you. Loop over an array of the four times.",
                Solution = """
                    TimeOnly[] times = [new TimeOnly(21, 0), new TimeOnly(23, 30), new TimeOnly(3, 0), new TimeOnly(6, 0)];

                    foreach (TimeOnly time in times)
                    {
                        string duty = OnWatch(time) ? "on watch" : "off duty";
                        Console.WriteLine($"{time:HH:mm}: {duty}");
                    }

                    bool OnWatch(TimeOnly time) => time.IsBetween(new TimeOnly(22, 0), new TimeOnly(6, 0));
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fireworks after midnight",
                Prompt = """
                    The festival opens at 23:10 on 31 October 2026, and the fireworks start 90 minutes later. A TimeOnly would lose the date when the time goes past midnight, so join the two halves with `ToDateTime` and add the minutes to the DateTime:

                    ```text
                    Opens: 2026-10-31 23:10
                    Fireworks: 2026-11-01 00:40
                    ```
                    """,
                StarterCode = """
                    DateOnly festival = new DateOnly(2026, 10, 31);
                    TimeOnly start = new TimeOnly(23, 10);

                    // Join them, then work out the fireworks.
                    """,
                ExpectedOutput = "Opens: 2026-10-31 23:10\nFireworks: 2026-11-01 00:40",
                MustContain = [".ToDateTime(start)", "AddMinutes(90)"],
                Hint = "DateTime opens = festival.ToDateTime(start); then DateTime fireworks = opens.AddMinutes(90); Print both with yyyy-MM-dd HH:mm.",
                Solution = """
                    DateOnly festival = new DateOnly(2026, 10, 31);
                    TimeOnly start = new TimeOnly(23, 10);

                    DateTime opens = festival.ToDateTime(start);
                    DateTime fireworks = opens.AddMinutes(90);

                    Console.WriteLine($"Opens: {opens:yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"Fireworks: {fireworks:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Four days of the fair",
                Prompt = """
                    The summer fair starts on 30 July 2026 and lasts 4 days. Write a program with a for loop that prints each day of the fair as a DateOnly, with its day of the week:

                    ```text
                    Fair day 1: 2026-07-30 Thursday
                    Fair day 2: 2026-07-31 Friday
                    Fair day 3: 2026-08-01 Saturday
                    Fair day 4: 2026-08-02 Sunday
                    ```
                    """,
                ExpectedOutput = "Fair day 1: 2026-07-30 Thursday\nFair day 2: 2026-07-31 Friday\nFair day 3: 2026-08-01 Saturday\nFair day 4: 2026-08-02 Sunday",
                MustContain = ["new DateOnly(", "AddDays("],
                MustNotContain = ["Thursday", "2026-08"],
                Hint = "Make the first day, then in the loop print it and move it on with day = day.AddDays(1);",
                Solution = """
                    DateOnly day = new DateOnly(2026, 7, 30);

                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"Fair day {i}: {day:yyyy-MM-dd} {day.DayOfWeek}");
                        day = day.AddDays(1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.2.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The innkeeper's sign",
                Prompt = """
                    The Sleeping Fox is open from 08:00 to 22:00, and its kitchen serves from 11:00 to 21:00. Write a method `string Sign(TimeOnly time)` that gives back what the sign says at that time:

                    - Outside the inn's hours: `closed, ring the night bell`
                    - Open, and the kitchen is serving: `open, kitchen serving`
                    - Open, but the kitchen isn't serving: `open, kitchen closed`

                    Use it for 07:00, 08:00, 12:30, 21:30 and 23:15:

                    ```text
                    07:00 closed, ring the night bell
                    08:00 open, kitchen closed
                    12:30 open, kitchen serving
                    21:30 open, kitchen closed
                    23:15 closed, ring the night bell
                    ```
                    """,
                ExpectedOutput = "07:00 closed, ring the night bell\n08:00 open, kitchen closed\n12:30 open, kitchen serving\n21:30 open, kitchen closed\n23:15 closed, ring the night bell",
                MustContain = ["string Sign(TimeOnly ", ".IsBetween("],
                Hint = "Check the inn's hours first, with a guard clause that returns the closed message. Then check the kitchen's hours.",
                Solution = """
                    TimeOnly[] times = [new TimeOnly(7, 0), new TimeOnly(8, 0), new TimeOnly(12, 30), new TimeOnly(21, 30), new TimeOnly(23, 15)];

                    foreach (TimeOnly time in times)
                    {
                        Console.WriteLine($"{time:HH:mm} {Sign(time)}");
                    }

                    string Sign(TimeOnly time)
                    {
                        if (!time.IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0)))
                        {
                            return "closed, ring the night bell";
                        }

                        bool serving = time.IsBetween(new TimeOnly(11, 0), new TimeOnly(21, 0));
                        return serving ? "open, kitchen serving" : "open, kitchen closed";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.2.d1",
                Prompt = """
                    The compiler reports **CS1061**: `'DateOnly' does not contain a definition for 'AddHours'`. The bonfire is lit 3 hours after the festival opens. Fix it so it prints:

                    ```text
                    Bonfire: 2026-10-31 21:00
                    ```
                    """,
                BrokenCode = """
                    DateOnly festival = new DateOnly(2026, 10, 31);
                    TimeOnly opens = new TimeOnly(18, 0);

                    DateOnly bonfire = festival.AddHours(3);
                    Console.WriteLine($"Bonfire: {bonfire:yyyy-MM-dd HH:mm}");
                    """,
                ExpectedOutput = "Bonfire: 2026-10-31 21:00",
                Hint = "A date has no hours. Join the day and the opening time into a DateTime with ToDateTime, then add the hours to that.",
                Solution = """
                    DateOnly festival = new DateOnly(2026, 10, 31);
                    TimeOnly opens = new TimeOnly(18, 0);

                    DateTime bonfire = festival.ToDateTime(opens).AddHours(3);
                    Console.WriteLine($"Bonfire: {bonfire:yyyy-MM-dd HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.2.d2",
                Prompt = """
                    This program compiles, but stops with an ArgumentOutOfRangeException when it runs. Fix it so it prints:

                    ```text
                    The bells ring at 00:00
                    ```
                    """,
                BrokenCode = """
                    TimeOnly midnight = new TimeOnly(24, 0);
                    Console.WriteLine($"The bells ring at {midnight:HH:mm}");
                    """,
                ExpectedOutput = "The bells ring at 00:00",
                Hint = "Hours go from 0 to 23. Which hour does a new day start at?",
                Solution = """
                    TimeOnly midnight = new TimeOnly(0, 0);
                    Console.WriteLine($"The bells ring at {midnight:HH:mm}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The Harvest Fair lasts all day on 12 September. Which type fits it best?",
                null,
                ["DateOnly", "TimeOnly", "DateTime at midnight", "int"],
                0,
                "It's a whole day with no time attached, which is exactly what a DateOnly holds."),
            new QuizQuestion(
                "What does this give?",
                "new TimeOnly(23, 0).AddHours(2)",
                ["01:00", "25:00", "23:00 on the next day", "It stops with an exception"],
                0,
                "A TimeOnly goes round like a clock face, so two hours after 23:00 is 01:00. It has no date to change."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "DateOnly festival = new DateOnly(2026, 10, 31);\nfestival = festival.AddHours(3);",
                ["A DateOnly has no time of day, so it has no AddHours", "AddHours needs a minus number", "DateOnly needs the hour as well", "AddHours only works on Saturdays"],
                0,
                "The compiler reports CS1061: DateOnly doesn't have AddHours. Join it to a TimeOnly with ToDateTime to work with hours."),
            new QuizQuestion(
                "How do you count the days between two DateOnly values?",
                null,
                ["Take one's DayNumber from the other's", "Take one's Day from the other's", "Add them together", "Compare them with <"],
                0,
                "DayNumber counts days from the start of the calendar, so the difference is the days between. Day is only the day of the month, so it goes wrong across months."),
            new QuizQuestion(
                "With IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0)), which time is inside the range?",
                null,
                ["08:00", "22:00", "07:59", "22:30"],
                0,
                "The start of the range counts as inside and the end doesn't, so 08:00 is in and 22:00 is out."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.2.c1", "When do you use DateOnly, TimeOnly or DateTime?", "DateOnly for a whole day, TimeOnly for a time that's the same every day, DateTime for one moment on one day."),
            new RecapCard("1.17.2.c2", "How do you count the days from today to fair?", "fair.DayNumber - today.DayNumber, with both as DateOnly values."),
            new RecapCard("1.17.2.c3", "Does IsBetween include the start and the end?", "The start, but not the end. A range can also cross midnight, such as 22:00 to 06:00."),
            new RecapCard("1.17.2.c4", "How do you join a DateOnly day and a TimeOnly time?", "day.ToDateTime(time), which gives a DateTime."),
        ],
    };

    private static LessonContent TimeSpans() => new()
    {
        LessonId = "1.17.3",
        Concept = """
            A **TimeSpan** is a length of time, such as 2 hours and 30 minutes, rather than a moment. A DateTime says when; a TimeSpan says how long.

            Games measure lengths of time all the time. A spell has a 12-second cooldown. A potion lasts an hour and a quarter. The road to the next town takes five and a half hours, and the game says the player has been away for two days since the last save. Each of those is a TimeSpan.

            Think of a ruler. A DateTime is one mark on it, such as the 10 cm mark. A TimeSpan is a distance along it, such as 3 cm, which you can measure from any mark. Take one mark from another and you get a distance; add a distance to a mark and you get a new mark.

            **A whole program:**

            ```
            TimeSpan journey = new TimeSpan(2, 30, 0);
            Console.WriteLine($"The journey takes {journey}");
            Console.WriteLine($"That's {journey.TotalMinutes} minutes.");
            ```

            ```text
            The journey takes 02:30:00
            That's 150 minutes.
            ```

            **Piece by piece:**

            - `new TimeSpan(2, 30, 0)` makes a length of 2 hours, 30 minutes and 0 seconds. With four numbers, the first is days: `new TimeSpan(1, 2, 30, 0)` is a day, 2 hours and 30 minutes.
            - Printed without a format, a TimeSpan shows hours, minutes and seconds with colons: `02:30:00`. With days, they come first, before a dot: `1.02:30:00`. This way of showing it is the same in every culture.
            - `TotalMinutes` is the whole length counted in minutes: 150.

            **More ways to make one.** `TimeSpan.FromMinutes(90)`, `TimeSpan.FromHours(1.5)`, `TimeSpan.FromSeconds(12)` and `TimeSpan.FromDays(3)` each make a TimeSpan from one number, which often reads better. `TimeSpan.Zero` is no time at all.

            **Lengths from dates.** Take one DateTime from another and the answer is a TimeSpan: the time between them.

            ```
            TimeSpan away = returned - lastSave;
            ```

            It works the other way too. A DateTime plus a TimeSpan is a new DateTime, and a DateTime minus a TimeSpan is an earlier one. TimeOnly values can be taken from each other as well: `opens - now` is how long until the inn opens, counted forwards round the clock, so from 23:30 to 08:00 is 8 hours and 30 minutes.

            **Parts and totals.** This is where most mistakes happen. A TimeSpan of 1 day, 2 hours and 30 minutes has:

            - parts, which are whole numbers: `Days` is 1, `Hours` is 2, `Minutes` is 30. Each part is what's left over after the bigger parts, like the numbers on a clock.
            - totals, which are doubles: `TotalHours` is 26.5, and `TotalMinutes` is 1590. Each total is the whole length, measured in that unit.

            Use the parts to show a length the way people read it, and the totals to do sums with it.

            **Sums with lengths.** TimeSpans can be added and taken away, compared with `<` and `>`, multiplied by a number (`bake * 7` is seven bakes) and divided by one. Like dates, they're immutable: each sum gives a new TimeSpan.

            **The rules:**

            1. Make a TimeSpan with `new TimeSpan(hours, minutes, seconds)` or one of the From methods.
            2. Later date minus earlier date gives the TimeSpan between them.
            3. A date plus a TimeSpan gives a new date.
            4. Hours, Minutes and the other parts are what's left over; TotalHours, TotalMinutes and the other totals are the whole length.

            **Common mistakes:**

            - Reading `Hours` when you meant `TotalHours`. For 33 hours and 20 minutes, `Hours` is 9, because the other 24 hours are counted in `Days`.
            - Taking the dates away the wrong way round. Earlier minus later is a negative TimeSpan, printed as `-01:45:00`.
            - Adding two dates. `start + delay`, with both as DateTimes, is **CS0019**, `Operator '+' cannot be applied to operands of type 'DateTime' and 'DateTime'`. Two moments can't be added; a moment and a length can.
            - Putting a total into an int. `int minutes = journey.TotalMinutes;` is **CS0266**, `Cannot implicitly convert type 'double' to 'int'`. Cast it, with `(int)` from lesson 1.11.4, which drops anything after the decimal point.
            - `new TimeSpan(90)` with one number. That number counts ticks, ten-millionths of a second, so it's far shorter than you meant. Use `TimeSpan.FromMinutes(90)`.
            """,
        UnderTheHood = """
            A TimeSpan is one long number, like a DateTime: a count of ticks. The difference is that the count can be negative, and it doesn't count from any starting point. It's just a length.

            That makes date sums simple. A DateTime minus a DateTime takes one tick count from the other, and the difference is the TimeSpan. A DateTime plus a TimeSpan adds the ticks on. The parts are worked out from the count when you ask: Days is how many whole days fit, Hours is how many whole hours fit in what's left, and so on down.

            The totals are doubles because a length rarely fits a unit exactly. 90 seconds is 1.5 minutes, and 20 minutes is 0.333... hours. If you print a total, give it a format, such as `{span.TotalHours:F1}`, so you don't see the tail of a floating-point number (lesson 1.10.6).

            The longest TimeSpan is over 10 million days, about 29,000 years, in either direction, so a game won't run out. `TimeSpan.MaxValue` holds it.

            A TimeOnly minus a TimeOnly is never negative. A TimeOnly is a point on a clock face, so the answer is how far forwards round the clock it is from the second time to the first, wrapping past midnight when it needs to.
            """,
        Examples =
        [
            new WorkedExample(
                "The journey and a rest",
                """
                TimeSpan journey = new TimeSpan(2, 30, 0);
                TimeSpan rest = TimeSpan.FromMinutes(45);
                TimeSpan total = journey + rest;

                Console.WriteLine($"Journey: {journey}");
                Console.WriteLine($"With a rest: {total}");
                Console.WriteLine($"That's {total.TotalMinutes} minutes in all.");
                """,
                """
                This prints:

                ```text
                Journey: 02:30:00
                With a rest: 03:15:00
                That's 195 minutes in all.
                ```

                Line 1 makes 2 hours and 30 minutes, and line 2 makes 45 minutes from a single number. Line 3 adds the two lengths into a new TimeSpan. Printed without a format, each shows as hours, minutes and seconds.

                **Try this:** change the rest to `TimeSpan.FromHours(22)`. The total goes over a day, and shows as `1.00:30:00`.
                """),
            new WorkedExample(
                "Away since the last save",
                """
                DateTime lastSave = new DateTime(2026, 10, 30, 18, 20, 0);
                DateTime returned = new DateTime(2026, 10, 31, 21, 5, 0);
                TimeSpan away = returned - lastSave;

                Console.WriteLine($"Away for {away}");
                Console.WriteLine($"Days {away.Days}, hours {away.Hours}, minutes {away.Minutes}");
                Console.WriteLine($"Total hours: {away.TotalHours:F2}");
                """,
                """
                This prints:

                ```text
                Away for 1.02:45:00
                Days 1, hours 2, minutes 45
                Total hours: 26.75
                ```

                The later date minus the earlier one is the time between them: a day, 2 hours and 45 minutes. The parts in line 6 are what you'd say out loud. The total in line 7 is the same length counted only in hours: 24 for the day, plus 2.75.

                **Try this:** swap `returned` and `lastSave` in line 3. Everything comes out negative.
                """),
            new WorkedExample(
                "A spell's cooldown",
                """
                TimeSpan cooldown = TimeSpan.FromSeconds(12);
                DateTime lastCast = new DateTime(2026, 3, 1, 20, 0, 0);
                DateTime[] tries = [lastCast.AddSeconds(5), lastCast.AddSeconds(12), lastCast.AddSeconds(30)];

                foreach (DateTime attempt in tries)
                {
                    TimeSpan waited = attempt - lastCast;
                    string result = waited >= cooldown ? "Fireball!" : "Not ready yet.";
                    Console.WriteLine($"After {waited.TotalSeconds} s: {result}");
                }
                """,
                """
                This prints:

                ```text
                After 5 s: Not ready yet.
                After 12 s: Fireball!
                After 30 s: Fireball!
                ```

                Each attempt works out how long it's been since the last cast, and compares that TimeSpan with the cooldown. Lengths compare just like numbers, so at exactly 12 seconds, `>=` says the spell is ready.

                **Try this:** make the cooldown `TimeSpan.FromSeconds(12.5)`, and see the 12-second attempt fail.
                """),
            new WorkedExample(
                "Until the inn opens",
                """
                TimeOnly opens = new TimeOnly(8, 0);
                TimeOnly[] arrivals = [new TimeOnly(23, 30), new TimeOnly(6, 15)];

                foreach (TimeOnly arrival in arrivals)
                {
                    TimeSpan wait = opens - arrival;
                    Console.WriteLine($"Arrive {arrival:HH:mm}: wait {wait.Hours} h {wait.Minutes} min");
                }
                """,
                """
                This prints:

                ```text
                Arrive 23:30: wait 8 h 30 min
                Arrive 06:15: wait 1 h 45 min
                ```

                Taking one TimeOnly from another gives a TimeSpan, counted forwards round the clock. From 23:30, it goes past midnight to 08:00: 8 and a half hours. There's no date, so it can never be negative.

                **Try this:** add an arrival at 08:00. The wait is 0 h 0 min.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeSpan span = new TimeSpan(1, 2, 30, 0);
                Console.WriteLine(span.Hours);
                """,
                "What does this print?",
                ["2", "26", "26.5", "1"],
                0,
                "With four numbers, the first is days. Hours is the part left after the whole days, 2. TotalHours would be 26.5."),
            new PredictQuestion(
                """
                Console.WriteLine(TimeSpan.FromMinutes(90));
                """,
                "What does this print?",
                ["01:30:00", "90", "00:90:00", "1.5"],
                0,
                "90 minutes is an hour and a half. A TimeSpan prints as hours, minutes and seconds."),
            new PredictQuestion(
                """
                DateTime early = new DateTime(2026, 1, 1, 10, 0, 0);
                DateTime late = early.AddHours(3);
                Console.WriteLine(early - late);
                """,
                "What does this print?",
                ["-03:00:00", "03:00:00", "13:00:00", "Nothing: it doesn't compile"],
                0,
                "Earlier minus later is a negative length. Take the earlier date from the later one to get 03:00:00."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.3.e1",
                Tier = ExerciseTier.Core,
                Title = "How long the potion lasts",
                Prompt = """
                    A potion of strength lasts 1 hour and 15 minutes. Write a program that makes it as a TimeSpan with `new TimeSpan`, prints it, and prints its TotalMinutes:

                    ```text
                    Potion lasts: 01:15:00
                    That's 75 minutes.
                    ```
                    """,
                ExpectedOutput = "Potion lasts: 01:15:00\nThat's 75 minutes.",
                MustContain = ["new TimeSpan(", ".TotalMinutes"],
                MustNotContain = ["75", "01:15"],
                Hint = "new TimeSpan(1, 15, 0) is 1 hour, 15 minutes and 0 seconds. Print the TimeSpan itself on the first line.",
                Solution = """
                    TimeSpan potion = new TimeSpan(1, 15, 0);

                    Console.WriteLine($"Potion lasts: {potion}");
                    Console.WriteLine($"That's {potion.TotalMinutes} minutes.");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e2",
                Tier = ExerciseTier.Core,
                Title = "In the dungeon",
                Prompt = """
                    The hero went into the dungeon at 13:40 on 10 April 2026 and came out at 17:05 the same day. Write a program that makes both dates and takes one from the other to print how long they were inside:

                    ```text
                    Inside for 03:25:00
                    ```
                    """,
                ExpectedOutput = "Inside for 03:25:00",
                MustContain = ["TimeSpan", " - "],
                MustNotContain = ["03:25"],
                Hint = "TimeSpan inside = cameOut - wentIn; The later date comes first.",
                Solution = """
                    DateTime wentIn = new DateTime(2026, 4, 10, 13, 40, 0);
                    DateTime cameOut = new DateTime(2026, 4, 10, 17, 5, 0);

                    TimeSpan inside = cameOut - wentIn;
                    Console.WriteLine($"Inside for {inside}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e3",
                Tier = ExerciseTier.Core,
                Title = "When the caravan arrives",
                Prompt = """
                    Add the travel time to the time the caravan sets off, and print when it arrives:

                    ```text
                    Set off: 2026-06-01 21:30
                    Arrive: 2026-06-02 03:10
                    ```
                    """,
                StarterCode = """
                    DateTime setOff = new DateTime(2026, 6, 1, 21, 30, 0);
                    TimeSpan travel = new TimeSpan(5, 40, 0);

                    Console.WriteLine($"Set off: {setOff:yyyy-MM-dd HH:mm}");
                    // Work out and print the arrival here.
                    """,
                ExpectedOutput = "Set off: 2026-06-01 21:30\nArrive: 2026-06-02 03:10",
                MustNotContain = ["AddHours", "AddMinutes", "03:10"],
                Hint = "A DateTime plus a TimeSpan is a DateTime: DateTime arrive = setOff + travel;",
                Solution = """
                    DateTime setOff = new DateTime(2026, 6, 1, 21, 30, 0);
                    TimeSpan travel = new TimeSpan(5, 40, 0);

                    Console.WriteLine($"Set off: {setOff:yyyy-MM-dd HH:mm}");
                    DateTime arrive = setOff + travel;
                    Console.WriteLine($"Arrive: {arrive:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The long siege",
                Prompt = """
                    The siege of Harrow Keep began at 06:00 on 3 February 2026 and ended at 18:00 on 5 February. Write a program that works out the TimeSpan between them, then prints its parts and its total in hours:

                    ```text
                    The siege lasted 2 days and 12 hours.
                    That's 60 hours in all.
                    ```
                    """,
                ExpectedOutput = "The siege lasted 2 days and 12 hours.\nThat's 60 hours in all.",
                MustContain = [".Days", ".Hours", ".TotalHours"],
                MustNotContain = ["60"],
                Hint = "Days and Hours are the parts; TotalHours is the whole length in hours.",
                Solution = """
                    DateTime began = new DateTime(2026, 2, 3, 6, 0, 0);
                    DateTime ended = new DateTime(2026, 2, 5, 18, 0, 0);
                    TimeSpan siege = ended - began;

                    Console.WriteLine($"The siege lasted {siege.Days} days and {siege.Hours} hours.");
                    Console.WriteLine($"That's {siege.TotalHours} hours in all.");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: is it ready?",
                Prompt = """
                    Without looking back, write a program with a cooldown of 8 seconds made with `TimeSpan.FromSeconds`, a last use at 12:00:00 on 1 May 2026, and two tries, 6 and 9 seconds later. For each try, work out the TimeSpan since the last use and compare it with the cooldown:

                    ```text
                    After 6 s: not ready
                    After 9 s: ready
                    ```
                    """,
                ExpectedOutput = "After 6 s: not ready\nAfter 9 s: ready",
                MustContain = ["TimeSpan.FromSeconds(8)"],
                Hint = "Make the tries with lastUse.AddSeconds(6) and AddSeconds(9). For each, TimeSpan waited = attempt - lastUse; then waited >= cooldown.",
                Solution = """
                    TimeSpan cooldown = TimeSpan.FromSeconds(8);
                    DateTime lastUse = new DateTime(2026, 5, 1, 12, 0, 0);
                    DateTime[] tries = [lastUse.AddSeconds(6), lastUse.AddSeconds(9)];

                    foreach (DateTime attempt in tries)
                    {
                        TimeSpan waited = attempt - lastUse;
                        string state = waited >= cooldown ? "ready" : "not ready";
                        Console.WriteLine($"After {waited.TotalSeconds} s: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Seven loaves",
                Prompt = """
                    A loaf takes 40 minutes to bake, and the baker bakes 7, one after another, starting at 06:00 on 2 January 2026. Write a program that multiplies the TimeSpan for one loaf by 7, prints the total, and adds it to the start to print when the last loaf is done:

                    ```text
                    Baking takes 04:40:00
                    Done at 10:40
                    ```
                    """,
                ExpectedOutput = "Baking takes 04:40:00\nDone at 10:40",
                MustContain = ["* 7"],
                MustNotContain = ["04:40", "10:40", "280"],
                Hint = "TimeSpan all = loaf * 7; then DateTime done = start + all; and print done with HH:mm.",
                Solution = """
                    TimeSpan loaf = TimeSpan.FromMinutes(40);
                    DateTime start = new DateTime(2026, 1, 2, 6, 0, 0);

                    TimeSpan all = loaf * 7;
                    DateTime done = start + all;

                    Console.WriteLine($"Baking takes {all}");
                    Console.WriteLine($"Done at {done:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hours played",
                Prompt = """
                    The save file says the hero has played for 2000 minutes, but this program prints `Played: 9 h 20 min`, which is far too little. Fix it so it prints:

                    ```text
                    Played: 33 h 20 min
                    ```
                    """,
                StarterCode = """
                    TimeSpan played = TimeSpan.FromMinutes(2000);
                    Console.WriteLine($"Played: {played.Hours} h {played.Minutes} min");
                    """,
                ExpectedOutput = "Played: 33 h 20 min",
                MustContain = ["TotalHours"],
                MustNotContain = ["33"],
                Hint = "Hours is only what's left after the whole days. TotalHours counts all of it, as a double, so cast it with (int).",
                Solution = """
                    TimeSpan played = TimeSpan.FromMinutes(2000);
                    Console.WriteLine($"Played: {(int)played.TotalHours} h {played.Minutes} min");
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Waiting at the gate",
                Prompt = """
                    The town gate opens at 07:00. Write a program with an array of three arrival times as TimeOnly values, 22:40, 05:30 and 06:55, and for each, take the arrival from the opening time to print how long the traveller waits:

                    ```text
                    22:40: wait 8 h 20 min
                    05:30: wait 1 h 30 min
                    06:55: wait 0 h 5 min
                    ```
                    """,
                ExpectedOutput = "22:40: wait 8 h 20 min\n05:30: wait 1 h 30 min\n06:55: wait 0 h 5 min",
                MustContain = ["new TimeOnly(", "TimeSpan", " - "],
                Hint = "TimeSpan wait = opens - arrival; counts forwards round the clock, so it's never negative. Then print wait.Hours and wait.Minutes.",
                Solution = """
                    TimeOnly opens = new TimeOnly(7, 0);
                    TimeOnly[] arrivals = [new TimeOnly(22, 40), new TimeOnly(5, 30), new TimeOnly(6, 55)];

                    foreach (TimeOnly arrival in arrivals)
                    {
                        TimeSpan wait = opens - arrival;
                        Console.WriteLine($"{arrival:HH:mm}: wait {wait.Hours} h {wait.Minutes} min");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.3.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Rested at the inn",
                Prompt = """
                    While the hero sleeps at the inn, they earn rested XP: 5 for every full hour asleep, but never more than 40 for one night. Write a method `int RestedXp(TimeSpan asleep)` that uses `(int)asleep.TotalHours` and `Math.Min`. Then, for each of these three nights, work out how long the hero slept and print it with the XP:

                    - Slept 22:00 on 31 October 2026, woke 07:30 on 1 November.
                    - Slept 23:45 on 1 November, woke 05:00 on 2 November.
                    - Slept 13:00 on 2 November, woke 14:50 the same day.

                    ```text
                    Slept 09:30:00: +40 rested XP
                    Slept 05:15:00: +25 rested XP
                    Slept 01:50:00: +5 rested XP
                    ```
                    """,
                ExpectedOutput = "Slept 09:30:00: +40 rested XP\nSlept 05:15:00: +25 rested XP\nSlept 01:50:00: +5 rested XP",
                MustContain = ["int RestedXp(TimeSpan ", "TotalHours", "Math.Min("],
                Hint = "Keep the times in two arrays, slept and woke, and loop with an index. asleep = woke[i] - slept[i]; then RestedXp(asleep). 9 full hours would be 45, so the cap brings it down to 40.",
                Solution = """
                    DateTime[] slept =
                    [
                        new DateTime(2026, 10, 31, 22, 0, 0),
                        new DateTime(2026, 11, 1, 23, 45, 0),
                        new DateTime(2026, 11, 2, 13, 0, 0),
                    ];
                    DateTime[] woke =
                    [
                        new DateTime(2026, 11, 1, 7, 30, 0),
                        new DateTime(2026, 11, 2, 5, 0, 0),
                        new DateTime(2026, 11, 2, 14, 50, 0),
                    ];

                    for (int i = 0; i < slept.Length; i++)
                    {
                        TimeSpan asleep = woke[i] - slept[i];
                        Console.WriteLine($"Slept {asleep}: +{RestedXp(asleep)} rested XP");
                    }

                    int RestedXp(TimeSpan asleep) => Math.Min((int)asleep.TotalHours * 5, 40);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.3.d1",
                Prompt = """
                    The compiler reports **CS0019**: `Operator '+' cannot be applied to operands of type 'DateTime' and 'DateTime'`. The tournament has been put back by 2 hours. Fix it so it prints:

                    ```text
                    The tournament now starts at 11:00
                    ```
                    """,
                BrokenCode = """
                    DateTime start = new DateTime(2026, 7, 4, 9, 0, 0);
                    DateTime delay = new DateTime(2026, 7, 4, 2, 0, 0);

                    DateTime newStart = start + delay;
                    Console.WriteLine($"The tournament now starts at {newStart:HH:mm}");
                    """,
                ExpectedOutput = "The tournament now starts at 11:00",
                Hint = "A delay isn't a moment, it's a length of time. Which type holds a length?",
                Solution = """
                    DateTime start = new DateTime(2026, 7, 4, 9, 0, 0);
                    TimeSpan delay = new TimeSpan(2, 0, 0);

                    DateTime newStart = start + delay;
                    Console.WriteLine($"The tournament now starts at {newStart:HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.3.d2",
                Prompt = """
                    The caravan was due at 14:45 and arrived at 16:30, but this program prints a negative time. Fix it so it prints:

                    ```text
                    The caravan is 01:45:00 late.
                    ```
                    """,
                BrokenCode = """
                    DateTime due = new DateTime(2026, 9, 19, 14, 45, 0);
                    DateTime arrived = new DateTime(2026, 9, 19, 16, 30, 0);

                    TimeSpan late = due - arrived;
                    Console.WriteLine($"The caravan is {late} late.");
                    """,
                ExpectedOutput = "The caravan is 01:45:00 late.",
                Hint = "Earlier minus later is negative. Which of the two times is later?",
                Solution = """
                    DateTime due = new DateTime(2026, 9, 19, 14, 45, 0);
                    DateTime arrived = new DateTime(2026, 9, 19, 16, 30, 0);

                    TimeSpan late = arrived - due;
                    Console.WriteLine($"The caravan is {late} late.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between a DateTime and a TimeSpan?",
                null,
                ["A DateTime is a moment; a TimeSpan is a length of time", "A DateTime is a length of time; a TimeSpan is a moment", "A TimeSpan is a DateTime with no date", "There's none: they're two names for one type"],
                0,
                "A DateTime says when, such as 21:05 on 31 October. A TimeSpan says how long, such as 2 hours and 30 minutes."),
            new QuizQuestion(
                "span is 1 day, 2 hours and 30 minutes. What's span.TotalHours?",
                null,
                ["26.5", "2", "26", "2.5"],
                0,
                "TotalHours is the whole length in hours: 24 for the day, plus 2.5. Hours, the part, would be 2."),
            new QuizQuestion(
                "What does a DateTime minus a DateTime give?",
                null,
                ["A TimeSpan: the time between them", "A DateTime", "An int: the days between them", "Nothing: dates can't be taken from each other"],
                0,
                "Taking one moment from another gives the length of time between them, as a TimeSpan."),
            new QuizQuestion(
                "What does new TimeSpan(90) make?",
                null,
                ["90 ticks: a tiny fraction of a second", "90 minutes", "90 seconds", "90 hours"],
                0,
                "With a single number, TimeSpan counts ticks, ten-millionths of a second. TimeSpan.FromMinutes(90) makes 90 minutes."),
            new QuizQuestion(
                "How is a TimeSpan of 1 day and 3 hours printed, with no format?",
                null,
                ["1.03:00:00", "27:00:00", "1 day 3 hours", "03:00:00"],
                0,
                "Days come first, then a dot, then hours, minutes and seconds."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.3.c1", "What is a TimeSpan?", "A length of time, such as 2 hours and 30 minutes, rather than a moment."),
            new RecapCard("1.17.3.c2", "What's the difference between Hours and TotalHours?", "Hours is the part left after the whole days. TotalHours is the whole length in hours, as a double."),
            new RecapCard("1.17.3.c3", "How do you get the time between two DateTimes?", "Take the earlier from the later: TimeSpan gap = later - earlier;"),
            new RecapCard("1.17.3.c4", "Name two ways to make 90 minutes.", "new TimeSpan(1, 30, 0) or TimeSpan.FromMinutes(90)."),
        ],
    };

    private static LessonContent DateTimeOffsets() => new()
    {
        LessonId = "1.17.4",
        Concept = """
            A DateTime made with `new` holds a clock reading, such as 21:05 on 31 October. It doesn't say whose clock. When it's 21:05 in London, it's already 06:05 the next morning in Tokyo, so two people reading "21:05" off their own clocks are talking about different moments. A **DateTimeOffset** is a date and time together with its **offset**: how far that clock is ahead of or behind **UTC**. With the offset attached, it names one exact moment.

            **UTC** is Coordinated Universal Time, the world's reference clock. Every other clock is described as UTC plus or minus some hours: London in winter is UTC+00:00, Paris in winter is UTC+01:00, and Tokyo is UTC+09:00. UTC itself never changes for summer time, so it never jumps.

            Why you'd want it: Emberfall writes the time into every save. Say you save at 01:50 on the night in autumn when the clocks go back. Half an hour later you save again. At 02:00 the phone's clock jumped back to 01:00, so the second save reads 01:20. It was made later, but its clock reading is earlier, so a list of saves sorted by DateTime would put it first. A DateTimeOffset keeps the offset with the reading, and sorts by the real moment.

            Think of a postcard that says "posted at 8 in the evening". Posted where? Now picture one that says "posted at 8 in the evening, Lisbon time". With the place named, anyone, anywhere, can work out when that was on their own clock.

            **A whole program:**

            ```
            DateTimeOffset saved = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));

            Console.WriteLine($"Saved: {saved:yyyy-MM-dd HH:mm zzz}");
            Console.WriteLine($"In UTC: {saved.UtcDateTime:yyyy-MM-dd HH:mm}");
            ```

            ```text
            Saved: 2026-10-31 21:05 +01:00
            In UTC: 2026-10-31 20:05
            ```

            **Piece by piece:**

            - The first six numbers are the clock reading, as for a DateTime. The last argument is the offset, as a TimeSpan (lesson 1.17.3): `TimeSpan.FromHours(1)` means this clock is an hour ahead of UTC. Use `TimeSpan.Zero` for UTC itself, and a minus number for clocks behind it, such as `TimeSpan.FromHours(-5)`.
            - `zzz` in a format shows the offset, as `+01:00`.
            - `saved.UtcDateTime` is the same moment as a DateTime on the UTC clock. 21:05 on a clock an hour ahead is 20:05 in UTC.

            **The same moment on another clock.** `saved.ToOffset(TimeSpan.FromHours(9))` gives the same moment as read off a clock nine hours ahead of UTC: 05:05 on 1 November, `+09:00`. `saved.Offset` is the offset itself, as a TimeSpan.

            **Comparing compares moments.** `==`, `<` and `>` look at the real moment, not the clock reading. 21:05 at `+01:00` and 20:05 at `+00:00` are the same moment, so `==` says true. 21:05 at `+01:00` and 21:05 at `+00:00` are an hour apart, so it says false. Taking one DateTimeOffset from another gives the TimeSpan between the two moments, offsets and all.

            **The time right now.** `DateTimeOffset.UtcNow` is now, on the UTC clock. It's what professional code uses to record when something happened, such as a save. `DateTimeOffset.Now` is now with the device's own offset.

            **The rules:**

            1. Record when something happened as a DateTimeOffset, made with its offset, or from `DateTimeOffset.UtcNow`.
            2. Compare and subtract DateTimeOffset values freely: the offsets are taken into account.
            3. To show a moment on a particular clock, use `ToOffset`.

            **Common mistakes:**

            - The offset as a plain number. `new DateTimeOffset(2026, 10, 31, 21, 5, 0, 1)` is **CS1503**, `Argument 7: cannot convert from 'int' to 'System.TimeSpan'`. Write `TimeSpan.FromHours(1)`.
            - Reading `saved.Hour` and thinking it's UTC. Hour, Minute and the other parts are the clock reading at the value's own offset. For UTC, read `saved.UtcDateTime.Hour`.
            - Expecting the same clock reading to mean the same moment. It only does when the offsets match too.
            """,
        UnderTheHood = """
            Inside, a DateTimeOffset holds two things: the moment as a UTC DateTime, and the offset, counted in minutes. The clock reading you see is worked out by adding the offset to the UTC time. That's why comparing two DateTimeOffsets is about moments: `==`, `<` and `>` compare only the UTC parts. If you need to know whether two values also show the same clock reading, `EqualsExact` compares the offsets as well.

            An offset has to be a whole number of minutes, no further than 14 hours either side of UTC. The real world's clocks all fit: most offsets are whole hours, a few are half or three-quarter hours, and they run from -12:00 to +14:00.

            A plain DateTime does remember a Kind: Utc, Local or Unspecified. But Local only means "this device's clock", whichever that is, and a DateTime made with `new` is Unspecified. Comparing two DateTimes ignores the Kind and compares the ticks, so a UTC time and a local one compare as if they were on the same clock. That's the gap DateTimeOffset fills.

            An offset is not the same as a place. `+01:00` is Paris in winter, but also London in summer. Places change their offset during the year, and those rules are what the next lesson's time zones hold.

            UTC is kept by atomic clocks around the world. It's almost the same as Greenwich Mean Time, the winter time in Britain, which is why you'll see the two names used for the same thing.
            """,
        Words =
        [
            new GlossaryWord("offset", "How far a clock is ahead of or behind UTC, such as +01:00 for a clock one hour ahead."),
        ],
        Examples =
        [
            new WorkedExample(
                "One moment, three clocks",
                """
                DateTimeOffset saved = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));

                Console.WriteLine($"Saved:     {saved:yyyy-MM-dd HH:mm zzz}");
                Console.WriteLine($"UTC:       {saved.ToOffset(TimeSpan.Zero):yyyy-MM-dd HH:mm zzz}");
                Console.WriteLine($"At +09:00: {saved.ToOffset(TimeSpan.FromHours(9)):yyyy-MM-dd HH:mm zzz}");
                """,
                """
                This prints:

                ```text
                Saved:     2026-10-31 21:05 +01:00
                UTC:       2026-10-31 20:05 +00:00
                At +09:00: 2026-11-01 05:05 +09:00
                ```

                All three lines are the same moment, read off three different clocks. `ToOffset` doesn't change the moment, only the clock it's shown on. On the clock nine hours ahead of UTC, the moment is already early on the next day.

                **Try this:** add a line with `saved.ToOffset(TimeSpan.FromHours(-7))`, a clock seven hours behind UTC.
                """),
            new WorkedExample(
                "Saves in the right order",
                """
                DateTimeOffset first = new DateTimeOffset(2026, 12, 4, 18, 0, 0, TimeSpan.Zero);
                DateTimeOffset second = new DateTimeOffset(2026, 12, 4, 15, 30, 0, TimeSpan.FromHours(-5));

                Console.WriteLine($"First save:  {first:HH:mm zzz}");
                Console.WriteLine($"Second save: {second:HH:mm zzz}");
                Console.WriteLine($"Second is later: {second > first}");
                Console.WriteLine($"Time between: {second - first}");
                """,
                """
                This prints:

                ```text
                First save:  18:00 +00:00
                Second save: 15:30 -05:00
                Second is later: True
                Time between: 02:30:00
                ```

                The first save's clock reads 18:00, at UTC. The second save's clock reads 15:30, on a clock five hours behind UTC. Its reading is earlier, but 15:30 at -05:00 is 20:30 in UTC, so it's the later moment. Comparing and subtracting both use the real moments.

                **Try this:** change the second save's offset to `TimeSpan.Zero`. Now it's 15:30 in UTC, and it really is earlier.
                """),
            new WorkedExample(
                "Equal moments, different clocks",
                """
                DateTimeOffset a = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.FromHours(2));
                DateTimeOffset b = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero);
                DateTimeOffset c = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

                Console.WriteLine($"a == b: {a == b}");
                Console.WriteLine($"a == c: {a == c}");
                Console.WriteLine($"Clocks: a {a.Hour}, b {b.Hour}; in UTC: a {a.UtcDateTime.Hour}, b {b.UtcDateTime.Hour}");
                """,
                """
                This prints:

                ```text
                a == b: True
                a == c: False
                Clocks: a 12, b 10; in UTC: a 10, b 10
                ```

                `a` and `b` show different clock readings, but they're the same moment, so `==` is true. `a` and `c` show the same reading, 12:00, at different offsets, so they're two hours apart. `Hour` gives the clock reading; `UtcDateTime.Hour` gives the hour in UTC.

                **Try this:** print `a.Offset` and `c.Offset` to see the two offsets as TimeSpans.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTimeOffset sent = new DateTimeOffset(2026, 3, 1, 9, 0, 0, TimeSpan.FromHours(3));
                Console.WriteLine($"{sent.UtcDateTime:HH:mm}");
                """,
                "What does this print?",
                ["06:00", "12:00", "09:00", "03:00"],
                0,
                "A clock three hours ahead of UTC reads 09:00 when UTC reads 06:00."),
            new PredictQuestion(
                """
                DateTimeOffset x = new DateTimeOffset(2026, 3, 1, 14, 0, 0, TimeSpan.FromHours(2));
                DateTimeOffset y = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);
                Console.WriteLine(x == y);
                """,
                "What does this print?",
                ["True", "False", "02:00:00", "Nothing: it doesn't compile"],
                0,
                "14:00 at +02:00 and 12:00 at UTC are the same moment, and == compares moments."),
            new PredictQuestion(
                """
                DateTimeOffset dawn = new DateTimeOffset(2026, 7, 15, 5, 0, 0, TimeSpan.Zero);
                Console.WriteLine($"{dawn.ToOffset(TimeSpan.FromHours(-8)):yyyy-MM-dd HH:mm}");
                """,
                "What does this print?",
                ["2026-07-14 21:00", "2026-07-15 13:00", "2026-07-15 -03:00", "2026-07-15 05:00"],
                0,
                "A clock eight hours behind UTC still shows the evening before when UTC reaches 05:00."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A stamped letter",
                Prompt = """
                    A letter was stamped at 14:20 on 3 May 2026, on a clock two hours ahead of UTC. Write a program that makes it as a DateTimeOffset and prints it with its offset, and then in UTC:

                    ```text
                    Stamped: 2026-05-03 14:20 +02:00
                    In UTC: 2026-05-03 12:20
                    ```
                    """,
                ExpectedOutput = "Stamped: 2026-05-03 14:20 +02:00\nIn UTC: 2026-05-03 12:20",
                MustContain = ["new DateTimeOffset(", "zzz", ".UtcDateTime"],
                MustNotContain = ["12:20", "+02:00"],
                Hint = "The offset is TimeSpan.FromHours(2). The format for the first line is yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    DateTimeOffset stamped = new DateTimeOffset(2026, 5, 3, 14, 20, 0, TimeSpan.FromHours(2));

                    Console.WriteLine($"Stamped: {stamped:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"In UTC: {stamped.UtcDateTime:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Across the sea",
                Prompt = """
                    A ship leaves an eastern harbour at 07:00 on 12 August 2026, where the clocks are 8 hours ahead of UTC. Write a program that shows the moment on the harbour's clock, then uses `ToOffset` to show it on the capital's clock, 1 hour ahead of UTC:

                    ```text
                    Harbour: 2026-08-12 07:00 +08:00
                    Capital: 2026-08-12 00:00 +01:00
                    ```
                    """,
                ExpectedOutput = "Harbour: 2026-08-12 07:00 +08:00\nCapital: 2026-08-12 00:00 +01:00",
                MustContain = ["ToOffset(TimeSpan.FromHours(1))"],
                MustNotContain = ["00:00 +01:00"],
                Hint = "Make the DateTimeOffset with TimeSpan.FromHours(8), then call .ToOffset(TimeSpan.FromHours(1)) on it. Print both with yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    DateTimeOffset leaves = new DateTimeOffset(2026, 8, 12, 7, 0, 0, TimeSpan.FromHours(8));
                    DateTimeOffset inCapital = leaves.ToOffset(TimeSpan.FromHours(1));

                    Console.WriteLine($"Harbour: {leaves:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"Capital: {inCapital:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Which save is newer?",
                Prompt = """
                    This program decides which save is newer by comparing the hours on their clocks, and gets it wrong. The autosave is 22:10 in UTC, and the manual save is 22:40 in UTC. Fix it so it compares the moments themselves, and prints:

                    ```text
                    Newest: manual save
                    ```
                    """,
                StarterCode = """
                    DateTimeOffset autosave = new DateTimeOffset(2026, 12, 4, 23, 10, 0, TimeSpan.FromHours(1));
                    DateTimeOffset manual = new DateTimeOffset(2026, 12, 4, 22, 40, 0, TimeSpan.Zero);

                    string newest = manual.Hour > autosave.Hour ? "manual save" : "autosave";
                    Console.WriteLine($"Newest: {newest}");
                    """,
                ExpectedOutput = "Newest: manual save",
                MustNotContain = [".Hour", "\"manual save\";"],
                Hint = "DateTimeOffset values compare by their real moments, offsets and all. Compare manual and autosave directly.",
                Solution = """
                    DateTimeOffset autosave = new DateTimeOffset(2026, 12, 4, 23, 10, 0, TimeSpan.FromHours(1));
                    DateTimeOffset manual = new DateTimeOffset(2026, 12, 4, 22, 40, 0, TimeSpan.Zero);

                    string newest = manual > autosave ? "manual save" : "autosave";
                    Console.WriteLine($"Newest: {newest}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Tower to coast",
                Prompt = """
                    On 20 June 2026, the hero left the tower at 09:15 on a clock 2 hours ahead of UTC, and reached the coast at 10:45 on a UTC clock. Write a program that takes one DateTimeOffset from the other to print how long the journey took:

                    ```text
                    Journey: 03:30:00
                    ```
                    """,
                ExpectedOutput = "Journey: 03:30:00",
                MustContain = ["new DateTimeOffset(", " - "],
                MustNotContain = ["03:30", "3, 30"],
                Hint = "TimeSpan journey = reached - left; The offsets are taken into account for you.",
                Solution = """
                    DateTimeOffset left = new DateTimeOffset(2026, 6, 20, 9, 15, 0, TimeSpan.FromHours(2));
                    DateTimeOffset reached = new DateTimeOffset(2026, 6, 20, 10, 45, 0, TimeSpan.Zero);

                    TimeSpan journey = reached - left;
                    Console.WriteLine($"Journey: {journey}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one moment, two clocks",
                Prompt = """
                    Without looking back, write a program that makes 21:05 on 31 October 2026 at an offset of one hour ahead of UTC, then prints it, its Offset, and the same moment at UTC with `ToOffset(TimeSpan.Zero)`:

                    ```text
                    Local: 2026-10-31 21:05 +01:00
                    Offset: 01:00:00
                    UTC: 2026-10-31 20:05 +00:00
                    ```
                    """,
                ExpectedOutput = "Local: 2026-10-31 21:05 +01:00\nOffset: 01:00:00\nUTC: 2026-10-31 20:05 +00:00",
                MustContain = ["ToOffset(TimeSpan.Zero)", ".Offset"],
                MustNotContain = ["20:05", "01:00:00"],
                Hint = "new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1)). Print Offset with no format; it's a TimeSpan.",
                Solution = """
                    DateTimeOffset moment = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));

                    Console.WriteLine($"Local: {moment:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"Offset: {moment.Offset}");
                    Console.WriteLine($"UTC: {moment.ToOffset(TimeSpan.Zero):yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who rang first?",
                Prompt = """
                    Four temple bells were rung on 1 April 2026, and each ringer wrote the time on their own clock:

                    - 12:00 at +02:00
                    - 10:30 at +00:00
                    - 06:45 at -03:00
                    - 18:50 at +09:00

                    Write a program that keeps them in an array of DateTimeOffset values and finds the earliest moment with a loop. Print it on its own clock, and in UTC:

                    ```text
                    Earliest: 2026-04-01 06:45 -03:00
                    In UTC: 09:45
                    ```
                    """,
                ExpectedOutput = "Earliest: 2026-04-01 06:45 -03:00\nIn UTC: 09:45",
                MustContain = ["DateTimeOffset[]", " < "],
                MustNotContain = ["09:45", "bells[2]"],
                Hint = "Start with earliest = bells[0], then loop: if a bell is < earliest, keep it instead. DateTimeOffset values compare by moment.",
                Solution = """
                    DateTimeOffset[] bells =
                    [
                        new DateTimeOffset(2026, 4, 1, 12, 0, 0, TimeSpan.FromHours(2)),
                        new DateTimeOffset(2026, 4, 1, 10, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 4, 1, 6, 45, 0, TimeSpan.FromHours(-3)),
                        new DateTimeOffset(2026, 4, 1, 18, 50, 0, TimeSpan.FromHours(9)),
                    ];

                    DateTimeOffset earliest = bells[0];
                    foreach (DateTimeOffset bell in bells)
                    {
                        if (bell < earliest)
                        {
                            earliest = bell;
                        }
                    }

                    Console.WriteLine($"Earliest: {earliest:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"In UTC: {earliest.UtcDateTime:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A save log in UTC",
                Prompt = """
                    This save log prints each save's clock reading, so it looks as if save 3 came long after the others. Write a method `string Stamp(DateTimeOffset moment)` that gives back the moment in UTC, as `2026-12-04 18:00 UTC`, and use it so the log prints:

                    ```text
                    Save 1: 2026-12-04 18:00 UTC
                    Save 2: 2026-12-04 20:30 UTC
                    Save 3: 2026-12-04 23:15 UTC
                    ```
                    """,
                StarterCode = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 12, 4, 18, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 4, 15, 30, 0, TimeSpan.FromHours(-5)),
                        new DateTimeOffset(2026, 12, 5, 8, 15, 0, TimeSpan.FromHours(9)),
                    ];

                    for (int i = 0; i < saves.Length; i++)
                    {
                        Console.WriteLine($"Save {i + 1}: {saves[i]:yyyy-MM-dd HH:mm}");
                    }
                    """,
                ExpectedOutput = "Save 1: 2026-12-04 18:00 UTC\nSave 2: 2026-12-04 20:30 UTC\nSave 3: 2026-12-04 23:15 UTC",
                MustContain = ["string Stamp(DateTimeOffset ", "UtcDateTime"],
                Hint = "string Stamp(DateTimeOffset moment) => $\"{moment.UtcDateTime:yyyy-MM-dd HH:mm} UTC\"; then print Stamp(saves[i]) in the loop.",
                Solution = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 12, 4, 18, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 4, 15, 30, 0, TimeSpan.FromHours(-5)),
                        new DateTimeOffset(2026, 12, 5, 8, 15, 0, TimeSpan.FromHours(9)),
                    ];

                    for (int i = 0; i < saves.Length; i++)
                    {
                        Console.WriteLine($"Save {i + 1}: {Stamp(saves[i])}");
                    }

                    string Stamp(DateTimeOffset moment) => $"{moment.UtcDateTime:yyyy-MM-dd HH:mm} UTC";
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A blessing into the new year",
                Prompt = """
                    A priest casts a blessing at 22:30 on 31 December 2026, on a clock one hour ahead of UTC. It lasts 6 hours. Write a program that works out when it ends with `AddHours`, and prints the cast, the end, and the end in UTC:

                    ```text
                    Cast: 2026-12-31 22:30 +01:00
                    Ends: 2027-01-01 04:30 +01:00
                    Ends in UTC: 2027-01-01 03:30
                    ```
                    """,
                ExpectedOutput = "Cast: 2026-12-31 22:30 +01:00\nEnds: 2027-01-01 04:30 +01:00\nEnds in UTC: 2027-01-01 03:30",
                MustContain = ["new DateTimeOffset(", "AddHours(6)"],
                MustNotContain = ["2027"],
                Hint = "A DateTimeOffset has the same Add methods as a DateTime, and keeps its offset. UtcDateTime gives the end in UTC.",
                Solution = """
                    DateTimeOffset cast = new DateTimeOffset(2026, 12, 31, 22, 30, 0, TimeSpan.FromHours(1));
                    DateTimeOffset ends = cast.AddHours(6);

                    Console.WriteLine($"Cast: {cast:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"Ends: {ends:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"Ends in UTC: {ends.UtcDateTime:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.4.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The beacon chain",
                Prompt = """
                    A chain of four beacons carries a warning east. The first is lit at 20:00 on 20 March 2026, at UTC. Each next beacon is lit 40 minutes after the one before, and each keeper's clock is one hour further ahead of UTC than the last: +00:00, +01:00, +02:00, +03:00.

                    Write a program that, for each beacon, works out the moment it's lit and prints it on that keeper's clock with `ToOffset`. Then print how long the whole chain took, from the first beacon to the last:

                    ```text
                    Beacon 1 lit at 2026-03-20 20:00 +00:00
                    Beacon 2 lit at 2026-03-20 21:40 +01:00
                    Beacon 3 lit at 2026-03-20 23:20 +02:00
                    Beacon 4 lit at 2026-03-21 01:00 +03:00
                    The chain took 02:00:00
                    ```
                    """,
                ExpectedOutput = "Beacon 1 lit at 2026-03-20 20:00 +00:00\nBeacon 2 lit at 2026-03-20 21:40 +01:00\nBeacon 3 lit at 2026-03-20 23:20 +02:00\nBeacon 4 lit at 2026-03-21 01:00 +03:00\nThe chain took 02:00:00",
                MustContain = ["ToOffset(", "AddMinutes("],
                MustNotContain = ["02:00:00", "21:40"],
                Hint = "Keep the first moment. Beacon i (from 0) is lit at first.AddMinutes(40 * i), shown with ToOffset(TimeSpan.FromHours(i)). Keep the last moment from the loop, then print last - first.",
                Solution = """
                    DateTimeOffset first = new DateTimeOffset(2026, 3, 20, 20, 0, 0, TimeSpan.Zero);
                    DateTimeOffset last = first;

                    for (int i = 0; i < 4; i++)
                    {
                        DateTimeOffset lit = first.AddMinutes(40 * i);
                        DateTimeOffset onKeepersClock = lit.ToOffset(TimeSpan.FromHours(i));
                        Console.WriteLine($"Beacon {i + 1} lit at {onKeepersClock:yyyy-MM-dd HH:mm zzz}");
                        last = lit;
                    }

                    Console.WriteLine($"The chain took {last - first}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.4.d1",
                Prompt = """
                    The compiler reports **CS1503**: `Argument 7: cannot convert from 'int' to 'System.TimeSpan'`. Fix it so it prints:

                    ```text
                    Gate opened: 2026-05-01 06:00 +02:00
                    ```
                    """,
                BrokenCode = """
                    DateTimeOffset opened = new DateTimeOffset(2026, 5, 1, 6, 0, 0, 2);
                    Console.WriteLine($"Gate opened: {opened:yyyy-MM-dd HH:mm zzz}");
                    """,
                ExpectedOutput = "Gate opened: 2026-05-01 06:00 +02:00",
                Hint = "The offset is a length of time, so it has to be a TimeSpan, not a plain number.",
                Solution = """
                    DateTimeOffset opened = new DateTimeOffset(2026, 5, 1, 6, 0, 0, TimeSpan.FromHours(2));
                    Console.WriteLine($"Gate opened: {opened:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.4.d2",
                Prompt = """
                    The save log should show every time in UTC, but this line prints the clock reading, 21:05. Fix it so it prints:

                    ```text
                    Saved at 20:05 UTC
                    ```
                    """,
                BrokenCode = """
                    DateTimeOffset saved = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));
                    Console.WriteLine($"Saved at {saved:HH:mm} UTC");
                    """,
                ExpectedOutput = "Saved at 20:05 UTC",
                Hint = "Formatting saved shows its own clock. Which property gives the same moment in UTC?",
                Solution = """
                    DateTimeOffset saved = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));
                    Console.WriteLine($"Saved at {saved.UtcDateTime:HH:mm} UTC");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a DateTimeOffset hold that a DateTime made with new doesn't?",
                null,
                ["Its offset from UTC, so it names one exact moment", "The name of the town it was made in", "Seconds as well as minutes", "Nothing: they hold the same things"],
                0,
                "A clock reading alone could be any of many moments. With the offset from UTC, there's only one."),
            new QuizQuestion(
                "What is UTC?",
                null,
                ["The world's reference clock, which never changes for summer time", "The clock of whichever device runs the program", "A format letter for the offset", "A kind of TimeSpan"],
                0,
                "Coordinated Universal Time. Every other clock is described as UTC plus or minus some hours."),
            new QuizQuestion(
                "What does this print?",
                "DateTimeOffset a = new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.FromHours(1));\nDateTimeOffset b = new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);\nConsole.WriteLine(a == b);",
                ["True", "False", "01:00:00", "It doesn't compile"],
                0,
                "10:00 on a clock an hour ahead of UTC is 09:00 in UTC. Same moment, so == is true."),
            new QuizQuestion(
                "What does zzz show in a format?",
                null,
                ["The offset, such as +01:00", "The time zone's name", "The seconds", "The year with three digits"],
                0,
                "zzz is the offset from UTC, in hours and minutes with a sign."),
            new QuizQuestion(
                "Which is the best way to record when a save was made?",
                null,
                ["DateTimeOffset.UtcNow", "DateTime.Now", "The hour as an int", "The date as a string"],
                0,
                "DateTimeOffset.UtcNow names one exact moment that compares and sorts properly, wherever the device is."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.4.c1", "What is a DateTimeOffset?", "A date and time with its offset from UTC, such as 21:05 at +01:00, so it names one exact moment."),
            new RecapCard("1.17.4.c2", "What is UTC?", "Coordinated Universal Time: the world's reference clock, which never changes for summer time."),
            new RecapCard("1.17.4.c3", "How do you show a DateTimeOffset on a clock 9 hours ahead of UTC?", "moment.ToOffset(TimeSpan.FromHours(9)). It's the same moment, read off another clock."),
            new RecapCard("1.17.4.c4", "Are 21:05 at +01:00 and 20:05 at +00:00 equal?", "Yes. == compares the real moments, and these are the same one."),
        ],
    };

    private static LessonContent TimeZones() => new()
    {
        LessonId = "1.17.5",
        Concept = """
            An offset is one number, right for one moment. London is at +00:00 in winter, but at +01:00 in summer, when its clocks go forward an hour. A **time zone** is a region that uses the same clock time, with its own rules for summer time: which offset it uses on every date, and when its clocks change. In C#, a `TimeZoneInfo` holds one time zone and all its rules.

            Why you'd want it: Emberfall shows when each save was made, on the player's own clock. A save from July and one from December need different offsets, even in the same town. Or the game says the Midsummer bell rings at noon on the player's clock, and has to work out which moment that is. A single offset gets one of those wrong; the zone's rules get both right.

            Think of a town's rulebook for its clocks: "We use UTC in winter, and go an hour ahead from the last Sunday in March to the last Sunday in October." An offset is what the town's clock says today. The time zone is the rulebook, which tells you the offset for any day you ask about.

            **A whole program:**

            ```
            TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
            DateTimeOffset festival = new DateTimeOffset(2026, 7, 1, 19, 0, 0, TimeSpan.Zero);

            DateTimeOffset local = TimeZoneInfo.ConvertTime(festival, london);
            Console.WriteLine($"In London: {local:yyyy-MM-dd HH:mm zzz}");
            ```

            ```text
            In London: 2026-07-01 20:00 +01:00
            ```

            **Piece by piece:**

            - `TimeZoneInfo` is the type for a time zone and its rules.
            - `TimeZoneInfo.FindSystemTimeZoneById("Europe/London")` finds a zone by its ID. Every phone and computer keeps a list of the world's zones, and the IDs are an area and a city with a slash between them: `America/New_York`, `Asia/Tokyo`, `Australia/Sydney`. Spaces in city names become underscores.
            - `TimeZoneInfo.ConvertTime(festival, london)` gives the same moment on that zone's clock, with the right offset for that date. On 1 July London is on summer time, so 19:00 in UTC is 20:00 at `+01:00`. The moment doesn't change, only the clock it's read from.

            **What else a zone can tell you:**

            - `zone.GetUtcOffset(moment)` is the zone's offset at that moment, as a TimeSpan.
            - `zone.BaseUtcOffset` is its offset when summer time isn't on.
            - `zone.IsDaylightSavingTime(moment)` is true when the zone is on summer time at that moment.
            - `zone.Id` is the ID it was found by.
            - `TimeZoneInfo.Utc` is UTC itself, and `TimeZoneInfo.Local` is the device's own zone. Local is different on every device, so checks never print anything that depends on it.

            **The other way round.** When the player types a time on their own clock, such as an alarm at 18:00 on 21 December in Sydney, `TimeZoneInfo.ConvertTimeToUtc(alarm, sydney)` takes that DateTime and gives back the moment as a DateTime in UTC: 07:00.

            **The rules:**

            1. Keep moments in UTC, or as DateTimeOffset values.
            2. Turn a moment into a zone's clock reading only to show it, with `ConvertTime`.
            3. Find zones by their area and city ID.

            **Common mistakes:**

            - A misspelt ID, such as `"Europe/Londen"` or `"New York"`. It compiles, but stops with a TimeZoneNotFoundException when it runs: `The time zone ID 'Europe/Londen' was not found on the local computer.`
            - One fixed offset for a whole year, such as `TimeSpan.FromHours(1)` for London. It's right in summer and an hour out in winter. Use the zone, and let it pick the offset for the date.
            - Printing something that comes from `TimeZoneInfo.Local` or `DateTime.Now` in a program that's checked. It changes with the device.
            """,
        UnderTheHood = """
            The rules for every zone, and their whole history, are kept in a public list called the IANA time zone database. Volunteers look after it, and it's updated several times a year, whenever a government somewhere changes its clocks. Android and Linux carry a copy; on Linux, it's the files under `/usr/share/zoneinfo`. Because the history is kept too, converting a moment from 1990 uses the rules from 1990.

            Windows keeps its own list, with IDs such as `GMT Standard Time` for London. Since .NET 6, `FindSystemTimeZoneById` accepts the area and city IDs on recent versions of Windows as well, and `TimeZoneInfo.TryConvertIanaIdToWindowsId` translates one kind of ID into the other. So the area and city IDs are the ones that work everywhere.

            `TimeZoneInfo.Local` is read from the device's settings once, then kept. If the player changes zone while the game runs, `TimeZoneInfo.ClearCachedData()` makes .NET read it again.

            A game world can have a zone of its own. `TimeZoneInfo.CreateCustomTimeZone("Ember", TimeSpan.FromHours(2), "Ember Time", "Ember Time")` makes a zone with a fixed offset of +02:00 and no summer time, which works with ConvertTime like any other.

            Under all of this, a zone's rules are a list of dates when the offset changes. ConvertTime finds which part of the list the moment falls in, and uses that part's offset. Lesson 1.17.8 looks at what happens to clock readings at the moments the offset changes.
            """,
        Examples =
        [
            new WorkedExample(
                "Summer and winter in London",
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                DateTimeOffset winter = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
                DateTimeOffset summer = new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero);

                Console.WriteLine($"Offset in January: {london.GetUtcOffset(winter)}");
                Console.WriteLine($"Offset in July: {london.GetUtcOffset(summer)}");
                Console.WriteLine($"Summer time in July? {london.IsDaylightSavingTime(summer)}");
                Console.WriteLine($"Base offset: {london.BaseUtcOffset}");
                """,
                """
                This prints:

                ```text
                Offset in January: 00:00:00
                Offset in July: 01:00:00
                Summer time in July? True
                Base offset: 00:00:00
                ```

                One zone, two offsets. `GetUtcOffset` looks up the zone's rules for the date it's given. In July, London is on summer time, an hour ahead of its base offset.

                **Try this:** change `"Europe/London"` to `"Asia/Tokyo"`. Tokyo has no summer time, so both offsets are 09:00:00.
                """),
            new WorkedExample(
                "One moment on four clocks",
                """
                DateTimeOffset festival = new DateTimeOffset(2026, 10, 31, 20, 0, 0, TimeSpan.Zero);
                string[] ids = ["Europe/London", "America/New_York", "Asia/Tokyo", "Australia/Sydney"];

                foreach (string id in ids)
                {
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                    DateTimeOffset local = TimeZoneInfo.ConvertTime(festival, zone);
                    Console.WriteLine($"{id,-17} {local:yyyy-MM-dd HH:mm zzz}");
                }
                """,
                """
                This prints:

                ```text
                Europe/London     2026-10-31 20:00 +00:00
                America/New_York  2026-10-31 16:00 -04:00
                Asia/Tokyo        2026-11-01 05:00 +09:00
                Australia/Sydney  2026-11-01 07:00 +11:00
                ```

                The same moment, read off four clocks. London's clocks went back on 25 October, so it's on +00:00. New York's don't go back until 1 November, so it's still at -04:00. Sydney is in the southern half of the world, where summer is in December, so in October it's on summer time, at +11:00. `{id,-17}` pads each ID to 17 characters, as in lesson 1.9.11, so the times line up.

                **Try this:** move the festival to 2026-11-02. New York's offset changes to -05:00.
                """),
            new WorkedExample(
                "A time typed on the player's clock",
                """
                TimeZoneInfo sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");
                DateTime alarm = new DateTime(2026, 12, 21, 18, 0, 0);

                DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, sydney);
                Console.WriteLine($"On the Sydney clock: {alarm:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Kept as: {utc:yyyy-MM-dd HH:mm} UTC");
                """,
                """
                This prints:

                ```text
                On the Sydney clock: 2026-12-21 18:00
                Kept as: 2026-12-21 07:00 UTC
                ```

                The alarm is a clock reading with no offset, typed by a player in Sydney. `ConvertTimeToUtc` uses Sydney's rules for that date, +11:00 in December, to work out the moment, and gives it back in UTC, ready to store.

                **Try this:** change the month to 6. Sydney is on its winter offset in June, +10:00, so the alarm is kept as 08:00 UTC.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
                DateTimeOffset july = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);
                Console.WriteLine(tokyo.GetUtcOffset(july));
                """,
                "Tokyo has no summer time. What does this print?",
                ["09:00:00", "10:00:00", "00:00:00", "08:00:00"],
                0,
                "With no summer time, Tokyo's offset is +09:00 on every date."),
            new PredictQuestion(
                """
                TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                DateTimeOffset noon = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
                Console.WriteLine($"{TimeZoneInfo.ConvertTime(noon, newYork):HH:mm zzz}");
                """,
                "In January, New York is five hours behind UTC. What does this print?",
                ["07:00 -05:00", "17:00 +05:00", "12:00 -05:00", "12:00 +00:00"],
                0,
                "ConvertTime keeps the moment and reads it off New York's clock: five hours behind 12:00 is 07:00."),
            new PredictQuestion(
                """
                TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Londen");
                Console.WriteLine(zone.Id);
                """,
                "What happens when this runs?",
                ["It stops with a TimeZoneNotFoundException", "It prints Europe/Londen", "It prints Europe/London", "It doesn't compile"],
                0,
                "The compiler can't check the ID inside the string. When the line runs, no zone has that ID, so it throws."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Midwinter in Tokyo",
                Prompt = """
                    The Midwinter Feast starts at 18:00 on 21 December 2026, UTC. Write a program that finds the `Asia/Tokyo` zone and converts the moment to it with `TimeZoneInfo.ConvertTime`:

                    ```text
                    In Tokyo: 2026-12-22 03:00 +09:00
                    ```
                    """,
                ExpectedOutput = "In Tokyo: 2026-12-22 03:00 +09:00",
                MustContain = ["FindSystemTimeZoneById(\"Asia/Tokyo\")", "TimeZoneInfo.ConvertTime("],
                MustNotContain = ["03:00", "FromHours(9)"],
                Hint = "Make the moment with TimeSpan.Zero as its offset. Then TimeZoneInfo.ConvertTime(feast, tokyo), printed with yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
                    DateTimeOffset feast = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);

                    DateTimeOffset local = TimeZoneInfo.ConvertTime(feast, tokyo);
                    Console.WriteLine($"In Tokyo: {local:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e2",
                Tier = ExerciseTier.Core,
                Title = "New York in winter and summer",
                Prompt = """
                    Write a program that finds the `America/New_York` zone and prints its offset at noon UTC on 15 January 2026 and on 15 July 2026, with `GetUtcOffset`:

                    ```text
                    New York in January: -05:00:00
                    New York in July: -04:00:00
                    ```
                    """,
                ExpectedOutput = "New York in January: -05:00:00\nNew York in July: -04:00:00",
                MustContain = ["FindSystemTimeZoneById(\"America/New_York\")", ".GetUtcOffset("],
                MustNotContain = ["-05:00", "-04:00"],
                Hint = "Make two DateTimeOffset values at 12:00 with TimeSpan.Zero, and pass each to newYork.GetUtcOffset(...). It gives a TimeSpan.",
                Solution = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTimeOffset january = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
                    DateTimeOffset july = new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero);

                    Console.WriteLine($"New York in January: {newYork.GetUtcOffset(january)}");
                    Console.WriteLine($"New York in July: {newYork.GetUtcOffset(july)}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e3",
                Tier = ExerciseTier.Core,
                Title = "What the zone says",
                Prompt = """
                    Print the zone's Id and its BaseUtcOffset, its offset when summer time isn't on:

                    ```text
                    Australia/Sydney: base offset 10:00:00
                    ```
                    """,
                StarterCode = """
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

                    // Print the zone's Id and BaseUtcOffset here.
                    """,
                ExpectedOutput = "Australia/Sydney: base offset 10:00:00",
                MustContain = ["zone.Id", "zone.BaseUtcOffset"],
                MustNotContain = ["10:00:00", "Sydney: base"],
                Hint = "Both are properties: {zone.Id} and {zone.BaseUtcOffset} inside an interpolated string.",
                Solution = """
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

                    Console.WriteLine($"{zone.Id}: base offset {zone.BaseUtcOffset}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Is London on summer time?",
                Prompt = """
                    Write a program that finds the `Europe/London` zone and asks `IsDaylightSavingTime` whether it's on summer time at noon UTC on 1 March 2026 and on 1 June 2026:

                    ```text
                    1 March: summer time False
                    1 June: summer time True
                    ```
                    """,
                ExpectedOutput = "1 March: summer time False\n1 June: summer time True",
                MustContain = ["FindSystemTimeZoneById(\"Europe/London\")", ".IsDaylightSavingTime("],
                MustNotContain = ["False", "True"],
                Hint = "Make the two moments as DateTimeOffset values at UTC, and print london.IsDaylightSavingTime(...) for each.",
                Solution = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTimeOffset march = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);
                    DateTimeOffset june = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

                    Console.WriteLine($"1 March: summer time {london.IsDaylightSavingTime(march)}");
                    Console.WriteLine($"1 June: summer time {london.IsDaylightSavingTime(june)}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two clocks",
                Prompt = """
                    Without looking back, write a program that shows the moment 20:00 UTC on 31 October 2026 on the clocks of `Europe/London` and `Asia/Tokyo`. Keep the two IDs in an array and use a foreach loop:

                    ```text
                    Europe/London: 2026-10-31 20:00 +00:00
                    Asia/Tokyo: 2026-11-01 05:00 +09:00
                    ```
                    """,
                ExpectedOutput = "Europe/London: 2026-10-31 20:00 +00:00\nAsia/Tokyo: 2026-11-01 05:00 +09:00",
                MustContain = ["foreach", "FindSystemTimeZoneById(", "TimeZoneInfo.ConvertTime("],
                MustNotContain = ["05:00", "+09:00"],
                Hint = "In the loop: find the zone by its ID, convert the moment with ConvertTime, and print the ID and the result with yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    DateTimeOffset moment = new DateTimeOffset(2026, 10, 31, 20, 0, 0, TimeSpan.Zero);
                    string[] ids = ["Europe/London", "Asia/Tokyo"];

                    foreach (string id in ids)
                    {
                        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                        DateTimeOffset local = TimeZoneInfo.ConvertTime(moment, zone);
                        Console.WriteLine($"{id}: {local:yyyy-MM-dd HH:mm zzz}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "An alarm set in New York",
                Prompt = """
                    A player in New York sets an in-game alarm for 07:30 on 14 March 2026, on their own clock. The game keeps every time in UTC. Write a program that makes the alarm as a DateTime and converts it with `TimeZoneInfo.ConvertTimeToUtc`:

                    ```text
                    Alarm on the player's clock: 2026-03-14 07:30
                    Alarm in UTC: 2026-03-14 11:30
                    ```
                    """,
                ExpectedOutput = "Alarm on the player's clock: 2026-03-14 07:30\nAlarm in UTC: 2026-03-14 11:30",
                MustContain = ["TimeZoneInfo.ConvertTimeToUtc(", "\"America/New_York\""],
                MustNotContain = ["11:30", "AddHours"],
                Hint = "DateTime alarm = new DateTime(2026, 3, 14, 7, 30, 0); then TimeZoneInfo.ConvertTimeToUtc(alarm, newYork). New York is already on summer time by 14 March.",
                Solution = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTime alarm = new DateTime(2026, 3, 14, 7, 30, 0);

                    DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, newYork);
                    Console.WriteLine($"Alarm on the player's clock: {alarm:yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"Alarm in UTC: {utc:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Saves on the player's clock",
                Prompt = """
                    The game stores saves in UTC. This program prints them that way, but the player lives in Paris. Write a method `string OnClock(DateTimeOffset moment, TimeZoneInfo zone)` that gives back the moment on the zone's clock, as `2026-03-28 23:30 +01:00`, and use it with the `Europe/Paris` zone so the program prints:

                    ```text
                    Save 1: 2026-03-28 23:30 +01:00
                    Save 2: 2026-03-29 11:00 +02:00
                    ```

                    Paris goes on to summer time early on 29 March, so the two saves have different offsets.
                    """,
                StarterCode = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 3, 28, 22, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 3, 29, 9, 0, 0, TimeSpan.Zero),
                    ];

                    for (int i = 0; i < saves.Length; i++)
                    {
                        Console.WriteLine($"Save {i + 1}: {saves[i]:yyyy-MM-dd HH:mm zzz}");
                    }
                    """,
                ExpectedOutput = "Save 1: 2026-03-28 23:30 +01:00\nSave 2: 2026-03-29 11:00 +02:00",
                MustContain = ["string OnClock(DateTimeOffset ", "TimeZoneInfo zone", "\"Europe/Paris\""],
                MustNotContain = ["FromHours"],
                Hint = "Inside OnClock, convert with TimeZoneInfo.ConvertTime(moment, zone) and give back the result formatted with yyyy-MM-dd HH:mm zzz. Find the Paris zone once, before the loop.",
                Solution = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 3, 28, 22, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 3, 29, 9, 0, 0, TimeSpan.Zero),
                    ];
                    TimeZoneInfo paris = TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");

                    for (int i = 0; i < saves.Length; i++)
                    {
                        Console.WriteLine($"Save {i + 1}: {OnClock(saves[i], paris)}");
                    }

                    string OnClock(DateTimeOffset moment, TimeZoneInfo zone) =>
                        $"{TimeZoneInfo.ConvertTime(moment, zone):yyyy-MM-dd HH:mm zzz}";
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Is the shop open there?",
                Prompt = """
                    The in-game shop is open from 09:00 up to 17:00 on the player's own clock. Write a program that takes the moment 14:00 UTC on 5 May 2026 and, for players in `Europe/London`, `America/New_York` and `Asia/Tokyo`, converts it to their clock and checks the hour:

                    ```text
                    Europe/London 15:00: open
                    America/New_York 10:00: open
                    Asia/Tokyo 23:00: closed
                    ```
                    """,
                ExpectedOutput = "Europe/London 15:00: open\nAmerica/New_York 10:00: open\nAsia/Tokyo 23:00: closed",
                MustContain = ["TimeZoneInfo.ConvertTime(", ".Hour"],
                MustNotContain = ["15:00", "23:00"],
                Hint = "For each ID, convert the moment, then check local.Hour >= 9 && local.Hour < 17.",
                Solution = """
                    DateTimeOffset moment = new DateTimeOffset(2026, 5, 5, 14, 0, 0, TimeSpan.Zero);
                    string[] ids = ["Europe/London", "America/New_York", "Asia/Tokyo"];

                    foreach (string id in ids)
                    {
                        DateTimeOffset local = TimeZoneInfo.ConvertTime(moment, TimeZoneInfo.FindSystemTimeZoneById(id));
                        string state = local.Hour >= 9 && local.Hour < 17 ? "open" : "closed";
                        Console.WriteLine($"{id} {local:HH:mm}: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The Midsummer bell",
                Prompt = """
                    On 21 June 2026, the Midsummer bell rings at 12:00 noon on every player's own clock. Write a method `DateTime NoonInUtc(string id)` that finds the zone and converts noon on that day, read off its clock, to UTC. Print the result for `Europe/London`, `America/New_York`, `Asia/Tokyo` and `Australia/Sydney`, then find which bell rings first, which is the earliest UTC time:

                    ```text
                    Europe/London: noon is 11:00 UTC
                    America/New_York: noon is 16:00 UTC
                    Asia/Tokyo: noon is 03:00 UTC
                    Australia/Sydney: noon is 02:00 UTC
                    First to ring: Australia/Sydney
                    ```
                    """,
                ExpectedOutput = "Europe/London: noon is 11:00 UTC\nAmerica/New_York: noon is 16:00 UTC\nAsia/Tokyo: noon is 03:00 UTC\nAustralia/Sydney: noon is 02:00 UTC\nFirst to ring: Australia/Sydney",
                MustContain = ["DateTime NoonInUtc(string ", "TimeZoneInfo.ConvertTimeToUtc("],
                MustNotContain = ["11:00", "ids[3]"],
                Hint = "In NoonInUtc: TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 6, 21, 12, 0, 0), zone). In the loop, keep the earliest UTC time so far and the ID it came from, starting from the first ID.",
                Solution = """
                    string[] ids = ["Europe/London", "America/New_York", "Asia/Tokyo", "Australia/Sydney"];
                    string first = ids[0];
                    DateTime earliest = NoonInUtc(first);

                    foreach (string id in ids)
                    {
                        DateTime noon = NoonInUtc(id);
                        Console.WriteLine($"{id}: noon is {noon:HH:mm} UTC");
                        if (noon < earliest)
                        {
                            earliest = noon;
                            first = id;
                        }
                    }

                    Console.WriteLine($"First to ring: {first}");

                    DateTime NoonInUtc(string id)
                    {
                        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                        return TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 6, 21, 12, 0, 0), zone);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.5.d1",
                Prompt = """
                    This program compiles, but when it runs it stops with a TimeZoneNotFoundException: `The time zone ID 'Europe/Londen' was not found on the local computer.` Fix it so it prints:

                    ```text
                    In London: 20:00
                    ```
                    """,
                BrokenCode = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 7, 1, 19, 0, 0, TimeSpan.Zero);
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/Londen");

                    Console.WriteLine($"In London: {TimeZoneInfo.ConvertTime(festival, london):HH:mm}");
                    """,
                ExpectedOutput = "In London: 20:00",
                Hint = "The error message quotes the ID it couldn't find. Check its spelling, letter by letter.",
                Solution = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 7, 1, 19, 0, 0, TimeSpan.Zero);
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

                    Console.WriteLine($"In London: {TimeZoneInfo.ConvertTime(festival, london):HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.5.d2",
                Prompt = """
                    The lanterns are lit at 20:00 UTC on 1 August 2026. This program shows that moment in London with a fixed offset of +00:00, which is an hour out in summer. Use the `Europe/London` zone instead, so it prints:

                    ```text
                    Lanterns in London: 2026-08-01 21:00 +01:00
                    ```
                    """,
                BrokenCode = """
                    DateTimeOffset lanterns = new DateTimeOffset(2026, 8, 1, 20, 0, 0, TimeSpan.Zero);
                    DateTimeOffset inLondon = lanterns.ToOffset(TimeSpan.Zero);

                    Console.WriteLine($"Lanterns in London: {inLondon:yyyy-MM-dd HH:mm zzz}");
                    """,
                ExpectedOutput = "Lanterns in London: 2026-08-01 21:00 +01:00",
                Hint = "Find the zone with FindSystemTimeZoneById, and let TimeZoneInfo.ConvertTime pick the offset for the date.",
                Solution = """
                    DateTimeOffset lanterns = new DateTimeOffset(2026, 8, 1, 20, 0, 0, TimeSpan.Zero);
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTimeOffset inLondon = TimeZoneInfo.ConvertTime(lanterns, london);

                    Console.WriteLine($"Lanterns in London: {inLondon:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a time zone hold that a single offset doesn't?",
                null,
                ["Its rules: which offset it uses on every date, summer time included", "The name of the device it runs on", "A list of every DateTime in the year", "Nothing: a time zone is just an offset"],
                0,
                "An offset is right for one moment. A time zone's rules give the right offset for any date you ask about."),
            new QuizQuestion(
                "Which of these is an ID that FindSystemTimeZoneById finds?",
                null,
                ["America/New_York", "New York", "NYC time", "-05:00"],
                0,
                "Zone IDs are an area and a city with a slash, and spaces in city names become underscores."),
            new QuizQuestion(
                "Why don't checked programs print anything from TimeZoneInfo.Local?",
                null,
                ["It's the device's own zone, so it's different on different devices", "It doesn't exist on phones", "It's always UTC", "It only works in summer"],
                0,
                "Local comes from the device's settings. A check needs output that's the same everywhere."),
            new QuizQuestion(
                "What does TimeZoneInfo.ConvertTime(moment, zone) change?",
                null,
                ["Only the clock the moment is read from, not the moment itself", "The moment, by the zone's offset", "The zone's rules", "Nothing: it only checks the zone exists"],
                0,
                "The converted value is the same moment, shown with the zone's clock reading and offset for that date."),
            new QuizQuestion(
                "Tokyo has no summer time. What's its offset in July?",
                null,
                ["+09:00", "+10:00", "+08:00", "+00:00"],
                0,
                "Without summer time, a zone keeps its base offset all year. Tokyo's is +09:00."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.5.c1", "What is a time zone?", "A region that uses the same clock time, with its own rules for which offset applies on each date, summer time included."),
            new RecapCard("1.17.5.c2", "How do you find the zone for London?", "TimeZoneInfo.FindSystemTimeZoneById(\"Europe/London\"). IDs are an area and a city."),
            new RecapCard("1.17.5.c3", "How do you show a moment on a zone's clock?", "TimeZoneInfo.ConvertTime(moment, zone). It picks the right offset for that date."),
            new RecapCard("1.17.5.c4", "How do you turn a time read off a zone's clock into UTC?", "TimeZoneInfo.ConvertTimeToUtc(reading, zone), with the reading as a DateTime."),
        ],
    };

    private static LessonContent ParsingAndFormattingDates() => new()
    {
        LessonId = "1.17.6",
        Concept = """
            Dates have to become text, and text has to become dates. Formatting turns a date into text in exactly the shape you choose, with a format string (lesson 1.11.9). Parsing does the opposite: it reads text and turns it back into a date, as `int.Parse` does for numbers (lesson 1.3.2).

            Emberfall does both all the time. It shows the player "Saturday 31 October", writes the time of every save into a file, and reads those times back when the game loads. Sometimes the player types a date, and the game has to check it's one it can read.

            Think of a paper form with boxes: day, month, year. The form's layout is the format. Filling it in is formatting. Reading a filled-in form back is parsing, and it only works if whoever filled it in used the same boxes in the same order.

            **A whole program:**

            ```
            DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
            Console.WriteLine(festival.ToString("dddd d MMMM yyyy"));

            var invariant = System.Globalization.CultureInfo.InvariantCulture;
            DateTime loaded = DateTime.ParseExact("2026-11-01 09:30", "yyyy-MM-dd HH:mm", invariant);
            Console.WriteLine($"Loaded {loaded:dddd} at {loaded:HH:mm}");
            ```

            ```text
            Saturday 31 October 2026
            Loaded Sunday at 09:30
            ```

            **The format letters.** Each letter stands for a part, and the number of times you repeat it picks the style:

            - `d` is the day: `d` gives 1, `dd` gives 01, `ddd` gives Sun and `dddd` gives Sunday.
            - `M` is the month: `M` gives 1, `MM` 01, `MMM` Nov and `MMMM` November.
            - `yy` is the year in two digits, 26, and `yyyy` in four, 2026.
            - `H` and `HH` are the hour on the 24-hour clock, 0 to 23. `h` and `hh` are the hour on the 12-hour clock, 1 to 12, and `tt` adds AM or PM.
            - `m` and `mm` are minutes, `s` and `ss` seconds, and `zzz` is a DateTimeOffset's offset.

            Any other character, such as a space, a dash or a comma, is printed as it is. A word needs single quotes round it, because its letters might be format letters: `HH:mm 'on' dddd` gives `21:05 on Saturday`.

            **One letter on its own is different.** A format of just one letter is a standard format, chosen by the culture. `{festival:d}` is the culture's short date, `10/31/2026`, not the day. `D` is the long date, `Saturday, October 31, 2026`, and `o` is the round-trip format, `2026-10-31T21:05:00.0000000`, which keeps every part of the date so it can be read back exactly.

            **Dates for programs.** Names of months and days come from the culture (lesson 1.11.10), so text that a program will read back should use the invariant culture, made with `var` as in lesson 1.11.10. The best format for that text is **ISO 8601**, the world standard: biggest part first, such as `2026-10-31` or `2026-10-31T21:05:00`. It means the same everywhere, and sorting the text sorts the dates.

            **Parsing exactly.** `DateTime.ParseExact(text, format, invariant)` reads text that's in exactly that format, and stops with a FormatException if it isn't. For text a player typed, use `TryParseExact`, which gives back true or false like `int.TryParse` (lesson 1.4.8):

            ```
            bool ok = DateOnly.TryParseExact(text, "yyyy-MM-dd", invariant, System.Globalization.DateTimeStyles.None, out DateOnly day);
            ```

            The fourth argument says how much leeway to allow, such as extra spaces; `None` allows none. DateTime, DateOnly, TimeOnly and DateTimeOffset all have ParseExact and TryParseExact.

            **Why not just Parse?** `DateTime.Parse(text)` guesses the layout from the culture. In en-US, `01/02/2026` is 2 January; in Britain, it's 1 February. Guessing is fine for a quick test, and wrong for a save file.

            **The rules:**

            1. To show a date to a person, choose a format with the parts they need.
            2. To store a date as text, use ISO 8601 and the invariant culture.
            3. To read it back, use ParseExact with the same format, or TryParseExact for anything typed.

            **Common mistakes:**

            - `hh` where you meant `HH`. `{festival:hh:mm}` gives 09:05, with nothing to say it's evening.
            - A word without quotes. `{festival:d MMMM at HH:mm}` gives `31 October aP 21:05`, because `t` is the first letter of AM or PM.
            - Text that doesn't match the format exactly. `DateTime.ParseExact("31/10/2026", "yyyy-MM-dd", invariant)` stops with a FormatException: `String '31/10/2026' was not recognized as a valid DateTime.`
            """,
        UnderTheHood = """
            The formatter reads a format string from left to right. It counts how many times each letter repeats, swaps that run for the matching part of the date, and copies everything else across. Text in single quotes is copied without being looked at, which is how a word gets through safely. A backslash does the same for one character, but in an ordinary C# string a backslash starts an escape sequence (lesson 1.9.9), so quotes are simpler.

            Two characters in a custom format belong to the culture: `/` is the culture's date separator and `:` its time separator. In en-US and the invariant culture they're `/` and `:`, but a culture that writes dates with dots turns `dd/MM/yyyy` into `31.10.2026`. That's another reason to give the invariant culture to anything a program reads back.

            The names come from the culture too. `invariant.DateTimeFormat.MonthNames` holds the invariant culture's month names, which are English.

            The `o` format writes seven digits after the seconds, so not a single tick is lost, and for a DateTimeOffset it adds the offset, as `+01:00`. `ParseExact(text, "o", invariant)` reads it back to exactly the same value.

            Parse without a format tries many patterns the culture knows, one after another, until one fits. That's slower than ParseExact, and when two patterns fit, as `01/02/2026` does, it picks the culture's favourite. ParseExact tries only the one you gave, so there's nothing to guess.
            """,
        Words =
        [
            new GlossaryWord("ISO 8601", "The international standard way of writing dates and times, biggest part first, such as 2026-10-31T21:05:00."),
        ],
        Examples =
        [
            new WorkedExample(
                "One date, five formats",
                """
                DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);

                Console.WriteLine(festival.ToString("dddd d MMMM yyyy"));
                Console.WriteLine(festival.ToString("ddd dd MMM"));
                Console.WriteLine(festival.ToString("h:mm tt"));
                Console.WriteLine(festival.ToString("yyyy-MM-dd'T'HH:mm"));
                Console.WriteLine(festival.ToString("HH:mm 'on' dddd"));
                """,
                """
                This prints:

                ```text
                Saturday 31 October 2026
                Sat 31 Oct
                9:05 PM
                2026-10-31T21:05
                21:05 on Saturday
                ```

                Each line is the same DateTime with a different format string. Four letters give names in full and three give them short. `h` is the 12-hour clock, so 21:05 is 9:05, and `tt` adds PM. In the last two, the quoted `T` and `on` are printed as they are.

                **Try this:** change the third format to `hh:mm`, and see the 0 in front of the 9, with no PM to tell you it's evening.
                """),
            new WorkedExample(
                "Reading a saved date",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                string saved = "2026-11-01 09:30";

                DateTime loaded = DateTime.ParseExact(saved, "yyyy-MM-dd HH:mm", invariant);
                Console.WriteLine($"Loaded: {loaded:dddd d MMMM}, at {loaded:HH:mm}");
                Console.WriteLine($"Next day: {loaded.AddDays(1):yyyy-MM-dd}");
                """,
                """
                This prints:

                ```text
                Loaded: Sunday 1 November, at 09:30
                Next day: 2026-11-02
                ```

                ParseExact reads the text using the same format it was written with, and gives back a real DateTime, which can be formatted and moved on like any other.

                **Try this:** change the text to `2026-11-01 9:30`. `HH` wants two digits, so the program stops with a FormatException.
                """),
            new WorkedExample(
                "Checking a typed date",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                string[] typed = ["2026-12-21", "21/12/2026", "2026-02-30"];

                foreach (string text in typed)
                {
                    if (DateOnly.TryParseExact(text, "yyyy-MM-dd", invariant, System.Globalization.DateTimeStyles.None, out DateOnly day))
                    {
                        Console.WriteLine($"{text}: {day:dddd d MMMM yyyy}");
                    }
                    else
                    {
                        Console.WriteLine($"{text}: not a date I can read");
                    }
                }
                """,
                """
                This prints:

                ```text
                2026-12-21: Monday 21 December 2026
                21/12/2026: not a date I can read
                2026-02-30: not a date I can read
                ```

                TryParseExact gives back true and fills in `day` when the text is a real date in the right format. The second text is in another layout, and the third is in the right layout but isn't a real date, as February has no 30th. Neither crashes the program: TryParseExact just says false.

                **Try this:** add `"2028-02-29"`. 2028 is a leap year, so it's a real date.
                """),
            new WorkedExample(
                "Saving with the o format",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                DateTimeOffset saved = new DateTimeOffset(2026, 10, 31, 21, 5, 0, TimeSpan.FromHours(1));

                string text = saved.ToString("o", invariant);
                DateTimeOffset loaded = DateTimeOffset.ParseExact(text, "o", invariant);

                Console.WriteLine(text);
                Console.WriteLine($"Same moment: {loaded == saved}, same offset: {loaded.Offset == saved.Offset}");
                """,
                """
                This prints:

                ```text
                2026-10-31T21:05:00.0000000+01:00
                Same moment: True, same offset: True
                ```

                The `o` format is ISO 8601 with every digit and the offset, which is what a save file wants: nothing is lost, and ParseExact with `o` reads back exactly what was written.

                **Try this:** format with `"yyyy-MM-dd HH:mm"` instead, and parse with the same. The moment comes back, but the offset is gone, so ParseExact uses the device's own offset, and the moment can come back wrong.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime feast = new DateTime(2026, 12, 21, 21, 5, 0);
                Console.WriteLine($"{feast:hh:mm}");
                """,
                "What does this print?",
                ["09:05", "21:05", "9:05 PM", "21:5"],
                0,
                "hh is the hour on the 12-hour clock with two digits. For the 24-hour clock, use HH."),
            new PredictQuestion(
                """
                DateTime feast = new DateTime(2026, 10, 31, 21, 5, 0);
                Console.WriteLine($"{feast:d MMMM at HH:mm}");
                """,
                "What does this print?",
                ["31 October aP 21:05", "31 October at 21:05", "31 10 at 21:05", "Nothing: it stops with a FormatException"],
                0,
                "a isn't a format letter, so it's printed as it is, but t is: the first letter of AM or PM. Quote the word: 'at'."),
            new PredictQuestion(
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                bool ok = DateOnly.TryParseExact("2026-02-30", "yyyy-MM-dd", invariant, System.Globalization.DateTimeStyles.None, out DateOnly day);
                Console.WriteLine(ok);
                """,
                "What does this print?",
                ["False", "True", "2026-03-02", "Nothing: it stops with a FormatException"],
                0,
                "The layout is right, but February has no 30th day. TryParseExact gives back false instead of crashing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A date in words",
                Prompt = """
                    Write a program that makes a DateTime for 31 October 2026 and prints it with a format, with the names of the day and the month in full:

                    ```text
                    Saturday 31 October 2026
                    ```
                    """,
                ExpectedOutput = "Saturday 31 October 2026",
                MustContain = ["dddd", "MMMM"],
                MustNotContain = ["Saturday", "October"],
                Hint = "Four d's give the day's name, and four M's give the month's name. The format is dddd d MMMM yyyy.",
                Solution = """
                    DateTime festival = new DateTime(2026, 10, 31);
                    Console.WriteLine(festival.ToString("dddd d MMMM yyyy"));
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The night market",
                Prompt = """
                    The night market opens at 19:30 on 6 March 2026. Write a program that prints the time on the 12-hour clock, with AM or PM:

                    ```text
                    Opens at 7:30 PM
                    ```
                    """,
                ExpectedOutput = "Opens at 7:30 PM",
                MustContain = ["tt"],
                MustNotContain = ["7:30", " PM"],
                Hint = "h is the hour on the 12-hour clock, with no 0 in front, and tt is AM or PM: h:mm tt.",
                Solution = """
                    DateTime opens = new DateTime(2026, 3, 6, 19, 30, 0);
                    Console.WriteLine($"Opens at {opens:h:mm tt}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Load the save time",
                Prompt = """
                    `text` is the save time, read from a save file. Turn it into a DateTime with `DateTime.ParseExact` and the invariant culture, then print it in words, and the time 5 hours later:

                    ```text
                    Saved: Tuesday 14 July, 06:45
                    Five hours on: 11:45
                    ```
                    """,
                StarterCode = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string text = "2026-07-14 06:45";

                    // Parse text, then print it.
                    """,
                ExpectedOutput = "Saved: Tuesday 14 July, 06:45\nFive hours on: 11:45",
                MustContain = ["DateTime.ParseExact(text, \"yyyy-MM-dd HH:mm\", invariant)"],
                MustNotContain = ["Tuesday", "11:45"],
                Hint = "DateTime saved = DateTime.ParseExact(text, \"yyyy-MM-dd HH:mm\", invariant); then format it with dddd d MMMM, HH:mm.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string text = "2026-07-14 06:45";

                    DateTime saved = DateTime.ParseExact(text, "yyyy-MM-dd HH:mm", invariant);
                    Console.WriteLine($"Saved: {saved:dddd d MMMM, HH:mm}");
                    Console.WriteLine($"Five hours on: {saved.AddHours(5):HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A line for the save file",
                Prompt = """
                    Write a program that makes the save time 08:07 on 5 March 2026 and prints a line for the save file in ISO 8601, with the invariant culture. The `T` between the date and the time is a letter to print, so put it in single quotes:

                    ```text
                    saved=2026-03-05T08:07:00
                    ```
                    """,
                ExpectedOutput = "saved=2026-03-05T08:07:00",
                MustContain = ["'T'", "InvariantCulture"],
                MustNotContain = ["2026-03-05"],
                Hint = "The format is yyyy-MM-dd'T'HH:mm:ss. Pass invariant as the second argument to ToString.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTime saved = new DateTime(2026, 3, 5, 8, 7, 0);

                    Console.WriteLine("saved=" + saved.ToString("yyyy-MM-dd'T'HH:mm:ss", invariant));
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: read it, then say it",
                Prompt = """
                    Without looking back, write a program that reads the text `2026-12-21 18:00` into a DateTime with `DateTime.ParseExact` and the invariant culture, and prints it like this:

                    ```text
                    Monday 21 December at 18:00
                    ```
                    """,
                ExpectedOutput = "Monday 21 December at 18:00",
                MustContain = ["DateTime.ParseExact("],
                MustNotContain = ["Monday", "December"],
                Hint = "var invariant = System.Globalization.CultureInfo.InvariantCulture; The format to read is yyyy-MM-dd HH:mm. To print, either quote the word, as in dddd d MMMM 'at' HH:mm, or keep it outside the braces.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTime feast = DateTime.ParseExact("2026-12-21 18:00", "yyyy-MM-dd HH:mm", invariant);

                    Console.WriteLine(feast.ToString("dddd d MMMM 'at' HH:mm"));
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ask until it's a date",
                Prompt = """
                    Write a program that asks for the festival's date and keeps asking until the player types a real date in the form `yyyy-MM-dd`. Read each answer with `Console.ReadLine() ?? ""` and check it with `DateOnly.TryParseExact`. When it's right, print the date in words.

                    The check types `31/10/2026`, then `2026-10-32`, then `2026-10-31`:

                    ```text
                    Festival date (yyyy-MM-dd)?
                    That's not a date in the form yyyy-MM-dd.
                    Festival date (yyyy-MM-dd)?
                    That's not a date in the form yyyy-MM-dd.
                    Festival date (yyyy-MM-dd)?
                    The festival is on Saturday 31 October 2026.
                    ```
                    """,
                ExpectedOutput = "Festival date (yyyy-MM-dd)?\nThat's not a date in the form yyyy-MM-dd.\nFestival date (yyyy-MM-dd)?\nThat's not a date in the form yyyy-MM-dd.\nFestival date (yyyy-MM-dd)?\nThe festival is on Saturday 31 October 2026.",
                Input = ["31/10/2026", "2026-10-32", "2026-10-31"],
                MustContain = ["DateOnly.TryParseExact(", "Console.ReadLine()"],
                MustNotContain = ["Saturday"],
                Hint = "Inside a while (true) loop: print the prompt, read the text, and if TryParseExact gives true, print the date with dddd d MMMM yyyy and break. Otherwise print the message and go round again.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    while (true)
                    {
                        Console.WriteLine("Festival date (yyyy-MM-dd)?");
                        string text = Console.ReadLine() ?? "";

                        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", invariant, System.Globalization.DateTimeStyles.None, out DateOnly day))
                        {
                            Console.WriteLine($"The festival is on {day:dddd d MMMM yyyy}.");
                            break;
                        }

                        Console.WriteLine("That's not a date in the form yyyy-MM-dd.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "There and back again",
                Prompt = """
                    This program saves a DateTimeOffset as text with the `o` format. Read the text back with `DateTimeOffset.ParseExact`, using the same format and culture, then print the loaded value and whether it's the same moment:

                    ```text
                    Saved as: 2026-04-02T23:40:00.0000000+02:00
                    Loaded: 2026-04-02 23:40 +02:00
                    Same moment: True
                    ```
                    """,
                StarterCode = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTimeOffset saved = new DateTimeOffset(2026, 4, 2, 23, 40, 0, TimeSpan.FromHours(2));

                    string text = saved.ToString("o", invariant);
                    Console.WriteLine($"Saved as: {text}");

                    // Read text back here.
                    """,
                ExpectedOutput = "Saved as: 2026-04-02T23:40:00.0000000+02:00\nLoaded: 2026-04-02 23:40 +02:00\nSame moment: True",
                MustContain = ["DateTimeOffset.ParseExact(text, \"o\", invariant)"],
                MustNotContain = ["True"],
                Hint = "DateTimeOffset loaded = DateTimeOffset.ParseExact(text, \"o\", invariant); then print loaded with yyyy-MM-dd HH:mm zzz, and loaded == saved.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTimeOffset saved = new DateTimeOffset(2026, 4, 2, 23, 40, 0, TimeSpan.FromHours(2));

                    string text = saved.ToString("o", invariant);
                    Console.WriteLine($"Saved as: {text}");

                    DateTimeOffset loaded = DateTimeOffset.ParseExact(text, "o", invariant);
                    Console.WriteLine($"Loaded: {loaded:yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"Same moment: {loaded == saved}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The quest log",
                Prompt = """
                    Each line of the quest log starts with a time in the form `HH:mm`, then a space, then what happened. Write a program with this array:

                    ```
                    string[] log = ["08:15 Took the quest", "11:40 Found the cave", "13:05 Slew the wolf"];
                    ```

                    For each line, take the first 5 characters with Substring and read them with `TimeOnly.ParseExact` and the invariant culture. Print each line, and after every line but the first, how long it's been since the line before:

                    ```text
                    08:15 Took the quest
                    11:40 Found the cave (+3 h 25 min)
                    13:05 Slew the wolf (+1 h 25 min)
                    ```
                    """,
                ExpectedOutput = "08:15 Took the quest\n11:40 Found the cave (+3 h 25 min)\n13:05 Slew the wolf (+1 h 25 min)",
                MustContain = ["TimeOnly.ParseExact(", "Substring(0, 5)"],
                Hint = "Keep the previous time in a variable. For i from 1 on, TimeSpan gap = time - previous; then print the line with gap.Hours and gap.Minutes.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] log = ["08:15 Took the quest", "11:40 Found the cave", "13:05 Slew the wolf"];
                    TimeOnly previous = TimeOnly.ParseExact(log[0].Substring(0, 5), "HH:mm", invariant);
                    Console.WriteLine(log[0]);

                    for (int i = 1; i < log.Length; i++)
                    {
                        TimeOnly time = TimeOnly.ParseExact(log[i].Substring(0, 5), "HH:mm", invariant);
                        TimeSpan gap = time - previous;
                        Console.WriteLine($"{log[i]} (+{gap.Hours} h {gap.Minutes} min)");
                        previous = time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.6.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The notice board",
                Prompt = """
                    The village notice board is kept as lines of text, each a date in ISO 8601 and an event, with a `|` between them:

                    ```
                    string[] notices = ["2026-12-21|Midwinter Feast", "2026-12-31|Year's End", "2027-01-06|Frost Fair"];
                    ```

                    Today is 6 December 2026. Write a program that prints a heading with today's date in words, then, for each notice, splits it at the `|`, reads the date with `DateOnly.ParseExact` and the invariant culture, and prints it with a short day and month name and the days until it:

                    ```text
                    Notice board, Sunday 6 December 2026
                    Mon 21 Dec: Midwinter Feast (in 15 days)
                    Thu 31 Dec: Year's End (in 25 days)
                    Wed 6 Jan: Frost Fair (in 31 days)
                    ```
                    """,
                ExpectedOutput = "Notice board, Sunday 6 December 2026\nMon 21 Dec: Midwinter Feast (in 15 days)\nThu 31 Dec: Year's End (in 25 days)\nWed 6 Jan: Frost Fair (in 31 days)",
                MustContain = ["DateOnly.ParseExact(", "Split('|')", "DayNumber"],
                MustNotContain = ["Sunday", "Mon 21"],
                Hint = "string[] parts = notice.Split('|'); parts[0] is the date and parts[1] the event. The days until it are day.DayNumber - today.DayNumber, and the short names are ddd d MMM.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] notices = ["2026-12-21|Midwinter Feast", "2026-12-31|Year's End", "2027-01-06|Frost Fair"];
                    DateOnly today = new DateOnly(2026, 12, 6);

                    Console.WriteLine($"Notice board, {today:dddd d MMMM yyyy}");
                    foreach (string notice in notices)
                    {
                        string[] parts = notice.Split('|');
                        DateOnly day = DateOnly.ParseExact(parts[0], "yyyy-MM-dd", invariant);
                        int daysLeft = day.DayNumber - today.DayNumber;
                        Console.WriteLine($"{day:ddd d MMM}: {parts[1]} (in {daysLeft} days)");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.6.d1",
                Prompt = """
                    This should print `Saturday at 21:05`, but it prints `Saturday aP 21:05`. Fix the format:

                    ```text
                    Saturday at 21:05
                    ```
                    """,
                BrokenCode = """
                    DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
                    Console.WriteLine(festival.ToString("dddd at HH:mm"));
                    """,
                ExpectedOutput = "Saturday at 21:05",
                Hint = "t is a format letter: the first letter of AM or PM. How do you make a word print as it is?",
                Solution = """
                    DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
                    Console.WriteLine(festival.ToString("dddd 'at' HH:mm"));
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.6.d2",
                Prompt = """
                    This program stops with a FormatException: `String '31/10/2026' was not recognized as a valid DateTime.` The text is day, month, year, with slashes. Fix the format so it prints:

                    ```text
                    Loaded: 2026-10-31
                    ```
                    """,
                BrokenCode = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTime loaded = DateTime.ParseExact("31/10/2026", "yyyy-MM-dd", invariant);
                    Console.WriteLine($"Loaded: {loaded:yyyy-MM-dd}");
                    """,
                ExpectedOutput = "Loaded: 2026-10-31",
                Hint = "ParseExact needs the format the text is really in. Which letters, in which order, with which separator?",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    DateTime loaded = DateTime.ParseExact("31/10/2026", "dd/MM/yyyy", invariant);
                    Console.WriteLine($"Loaded: {loaded:yyyy-MM-dd}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which format prints Saturday 31 October 2026?",
                null,
                ["dddd d MMMM yyyy", "dd d MM yyyy", "ddd dd MMM yy", "D"],
                0,
                "Four d's give the day's full name, d the day's number, four M's the month's full name and yyyy the year. D is the culture's long date, Saturday, October 31, 2026."),
            new QuizQuestion(
                "Why use ParseExact rather than Parse to read a date from a save file?",
                null,
                ["Parse guesses the layout from the culture, so text like 01/02/2026 can mean two dates", "Parse can't read dates at all", "ParseExact is the only one that works on phones", "Parse always gives today's date"],
                0,
                "ParseExact reads exactly the format you give it, so the same text always means the same date."),
            new QuizQuestion(
                "What does TryParseExact do with text that isn't in the format?",
                null,
                ["Gives back false, without crashing", "Stops with a FormatException", "Gives back today's date", "Fixes the text and reads it"],
                0,
                "Like int.TryParse, it says true or false, and only fills in the out variable when the text can be read."),
            new QuizQuestion(
                "What does {when:d} show, where when is a DateTime?",
                null,
                ["The culture's short date, such as 10/31/2026", "The day of the month on its own, such as 31", "The day's name, such as Saturday", "Nothing: it's a FormatException"],
                0,
                "A format of one letter alone is a standard format. d on its own is the short date; inside a longer format, d is the day."),
            new QuizQuestion(
                "Why put 'on' in single quotes in the format HH:mm 'on' dddd?",
                null,
                ["So its letters are printed as they are, not read as format letters", "So the compiler knows it's a string", "To make it print in capitals", "Quotes make the format run faster"],
                0,
                "Letters in a format can be format letters. Text in single quotes is copied exactly."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.6.c1", "What do d, dd, ddd and dddd give for Saturday the 31st?", "31, 31, Sat and Saturday. M, MM, MMM and MMMM do the same for the month."),
            new RecapCard("1.17.6.c2", "How do you read text a player typed as a date, safely?", "DateOnly.TryParseExact(text, \"yyyy-MM-dd\", invariant, System.Globalization.DateTimeStyles.None, out DateOnly day)."),
            new RecapCard("1.17.6.c3", "How should a program store a date as text?", "In ISO 8601, such as yyyy-MM-dd or the o format, with the invariant culture, and read it back with ParseExact."),
            new RecapCard("1.17.6.c4", "How do you put a word inside a date format?", "In single quotes, such as HH:mm 'on' dddd, so its letters aren't read as format letters."),
        ],
    };

    private static LessonContent TestableTime() => new()
    {
        LessonId = "1.17.7",
        Concept = """
            A method that reads the clock itself, with `DateTime.Now` somewhere inside it, gives a different answer depending on when it runs. You can't try its night-time branch without staying up late, and a check that passes at noon fails at midnight. Code is **testable** when a check can run it with chosen inputs, including a chosen time, and get the same answer every time. For time, that means the code doesn't find out what time it is: it's told.

            Emberfall is full of rules about time. The inn closes at 22:00, a blessing wears off after an hour, the daily quest resets at dawn, and rested XP builds up while the player is away. Every one of those rules needs checking, and none of the checks should have to wait for the real clock.

            Think of a play set at midnight. The actors don't wait for real midnight: the stage manager dims the lights, the bell rings twelve, and everyone acts as if it's midnight. At a rehearsal at two in the afternoon, it's still midnight on stage, because the stage manager says so.

            **Step one: pass the time in.** Most rules only need to know the time, not where it came from. Give them the time as a parameter:

            ```
            Console.WriteLine(IsInnOpen(new TimeOnly(9, 0)));
            Console.WriteLine(IsInnOpen(new TimeOnly(23, 30)));

            bool IsInnOpen(TimeOnly time) => time.IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0));
            ```

            ```text
            True
            False
            ```

            `IsInnOpen` never looks at a clock, so it gives the same answer every run, and a check can try any time it likes. The real game reads the clock once, at the start of whatever it's doing, and passes the answer in: `IsInnOpen(TimeOnly.FromDateTime(DateTime.Now))`.

            **Step two: pass a clock in.** Some code has to ask the time itself, at the moment it decides: the save system stamping a save, or a cooldown checked whenever the player presses a key. Give that code a clock to ask, a **TimeProvider**. It's .NET's type for a source of the current time, and code that's handed one works with any clock it's given:

            - `TimeProvider.System` is the real clock, the device's own.
            - `clock.GetUtcNow()` asks a clock for the moment now, as a DateTimeOffset at UTC (lesson 1.17.4).
            - `clock.GetLocalNow()` asks for now on the clock's own time zone.
            - `clock.GetTimestamp()` and `clock.GetElapsedTime(start)` measure how long something takes.

            ```
            string Stamp(TimeProvider clock) => $"Saved at {clock.GetUtcNow():yyyy-MM-dd HH:mm} UTC";
            ```

            The game calls `Stamp(TimeProvider.System)`. A check can hand it a fake clock instead: a TimeProvider that says whatever time the check chooses, and only moves when it's told to. Making a fake clock means writing a class of your own, which unit 2.1 teaches, and test projects use a ready-made one in unit 4.5. Until then, the way to check a rule is step one: a method that takes the time, called with chosen times.

            **The rules:**

            1. Game rules take the time they need as a parameter: a DateTime, DateOnly, TimeOnly or DateTimeOffset.
            2. Code that has to ask the time itself takes a TimeProvider, and asks it once for each decision.
            3. Only the outside of the program reads the real clock, with `TimeProvider.System` or `DateTime.Now`, and passes it in.

            **Common mistakes:**

            - A `DateTime.Now` hidden inside a rule. The rule ignores the time a check gives it, and the check passes or fails depending on the hour.
            - Asking the clock twice in one decision. If midnight comes between the two, half the decision uses one day and half the next. Read it once into a variable.
            - `new TimeProvider()` is **CS0144**, `Cannot create an instance of the abstract type or interface 'TimeProvider'`. A TimeProvider on its own is only the idea of a clock; use `TimeProvider.System`.
            - Passing a time where a clock is wanted. `Stamp(DateTime.Now)` is **CS1503**, `Argument 1: cannot convert from 'System.DateTime' to 'System.TimeProvider'`.
            """,
        UnderTheHood = """
            TimeProvider was added in .NET 8, in 2023. It's an abstract class (unit 2.6): a type that describes what a clock can do, but can't be made on its own. `TimeProvider.System` is the one real clock that comes with .NET, and its GetUtcNow gives the same answer as `DateTimeOffset.UtcNow`. A fake clock is a class built on TimeProvider that gives its own answer to GetUtcNow instead.

            GetLocalNow isn't a separate clock. It calls GetUtcNow and converts the answer to the clock's LocalTimeZone, which for the real clock is the device's zone (lesson 1.17.5). So a fake clock only has to answer GetUtcNow, and local time follows it.

            GetTimestamp reads a different counter: one that ticks very fast from no particular starting point, the same one a stopwatch uses. A single timestamp means nothing, but the difference between two is exactly how long passed, and GetElapsedTime turns it into a TimeSpan. Unlike GetUtcNow, the counter never jumps when someone changes the device's clock, which is what you want when measuring.

            Waiting can use a clock too: timers can be made from one, and the waits of unit 9.2 can be given one, so a check with a fake clock can skip an hour of waiting in a moment.

            Handing code the things it depends on, such as a clock, instead of letting it reach out and grab them, is called dependency injection. It's how professional code stays testable, and unit 11.6 builds a whole game this way.
            """,
        Words =
        [
            new GlossaryWord("testable", "Written so that a check can run it with chosen inputs, such as a chosen time, and get the same answer every time."),
        ],
        Examples =
        [
            new WorkedExample(
                "Pass the time in",
                """
                TimeOnly[] times = [new TimeOnly(7, 59), new TimeOnly(9, 0), new TimeOnly(21, 59), new TimeOnly(23, 30)];

                foreach (TimeOnly time in times)
                {
                    string state = IsInnOpen(time) ? "open" : "closed";
                    Console.WriteLine($"{time:HH:mm}: the inn is {state}");
                }

                bool IsInnOpen(TimeOnly now) => now.IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0));
                """,
                """
                This prints:

                ```text
                07:59: the inn is closed
                09:00: the inn is open
                21:59: the inn is open
                23:30: the inn is closed
                ```

                The rule is checked at four times, including a minute before opening and a minute before closing, in a fraction of a second. It never looks at a clock, so it prints the same thing at any hour of the day.

                **Try this:** add `new TimeOnly(22, 0)` to the times. That's the moment of closing, and the rule says closed.
                """),
            new WorkedExample(
                "A rule, and a clock at the edge",
                """
                DateTimeOffset lastCast = new DateTimeOffset(2026, 3, 1, 20, 0, 0, TimeSpan.Zero);
                TimeSpan fireballCooldown = TimeSpan.FromSeconds(12);

                // Checks: the rule, at chosen moments.
                Console.WriteLine(IsReady(lastCast.AddSeconds(5), lastCast, fireballCooldown));
                Console.WriteLine(IsReady(lastCast.AddSeconds(12), lastCast, fireballCooldown));

                // The game: ask the real clock, and pass its answer to the rule.
                Console.WriteLine(IsReadyNow(TimeProvider.System, lastCast, fireballCooldown));

                bool IsReady(DateTimeOffset now, DateTimeOffset lastUsed, TimeSpan cooldown) => now - lastUsed >= cooldown;

                bool IsReadyNow(TimeProvider clock, DateTimeOffset lastUsed, TimeSpan cooldown) =>
                    IsReady(clock.GetUtcNow(), lastUsed, cooldown);
                """,
                """
                This prints:

                ```text
                False
                True
                True
                ```

                `IsReady` is the rule, and it's told the time, so the first two lines check it at 5 and 12 seconds after the cast. `IsReadyNow` is what the game would call: it asks the clock it's given once, and hands the answer to the rule. Given the real clock, it's true, because the real time is long after 1 March 2026.

                **Try this:** change the cooldown to `TimeSpan.FromSeconds(4)`, and check the first line becomes true.
                """),
            new WorkedExample(
                "Measuring with the real clock",
                """
                TimeProvider clock = TimeProvider.System;

                long start = clock.GetTimestamp();
                long total = 0;
                for (int i = 1; i <= 1_000_000; i++)
                {
                    total += i;
                }
                TimeSpan took = clock.GetElapsedTime(start);

                Console.WriteLine($"Total: {total}");
                Console.WriteLine($"Measured a time: {took >= TimeSpan.Zero}");
                Console.WriteLine($"The real clock answers at UTC: {clock.GetUtcNow().Offset == TimeSpan.Zero}");
                """,
                """
                This prints:

                ```text
                Total: 500000500000
                Measured a time: True
                The real clock answers at UTC: True
                ```

                `GetTimestamp` reads the counter before the loop, and `GetElapsedTime(start)` gives the time since then as a TimeSpan. The last line shows that `GetUtcNow` always answers at UTC, with an offset of zero.

                **Try this:** print `took.TotalMilliseconds`. It's different every run, which is exactly why a check never prints it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(IsNight(new DateTime(2026, 1, 1, 23, 0, 0)));

                bool IsNight(DateTime when) => when.Hour >= 20 || when.Hour < 6;
                """,
                "What does this print, whatever time it is when it runs?",
                ["True", "False", "It depends on the real time", "Nothing: it doesn't compile"],
                0,
                "IsNight only looks at the time it's given, 23:00, and 23 is at least 20. The real time doesn't come into it."),
            new PredictQuestion(
                """
                TimeProvider clock = TimeProvider.System;
                DateTimeOffset now = clock.GetUtcNow();
                Console.WriteLine(now.Offset);
                """,
                "What does this print?",
                ["00:00:00", "The device's offset from UTC", "The time right now", "Nothing: it doesn't compile"],
                0,
                "GetUtcNow always answers at UTC, so the offset is always zero, wherever the device is."),
            new PredictQuestion(
                """
                TimeProvider clock = new TimeProvider();
                Console.WriteLine(clock.GetUtcNow());
                """,
                "What happens?",
                ["It doesn't compile: TimeProvider is abstract, error CS0144", "It prints the time right now", "It prints midnight on 1 January in the year 1", "It prints nothing, because the new clock is stopped"],
                0,
                "TimeProvider describes what a clock can do, but can't be made with new. Use TimeProvider.System for the real clock."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Night or day",
                Prompt = """
                    Write a method `bool IsNight(TimeOnly time)` that's true from 20:00 up to 06:00, using `IsBetween`. Check it at four chosen times:

                    ```text
                    05:59 night
                    06:00 day
                    19:59 day
                    20:00 night
                    ```
                    """,
                ExpectedOutput = "05:59 night\n06:00 day\n19:59 day\n20:00 night",
                MustContain = ["bool IsNight(TimeOnly ", ".IsBetween("],
                MustNotContain = ["DateTime.Now", "TimeProvider.System"],
                Hint = "time.IsBetween(new TimeOnly(20, 0), new TimeOnly(6, 0)) crosses midnight. Loop over an array of the four times.",
                Solution = """
                    TimeOnly[] checks = [new TimeOnly(5, 59), new TimeOnly(6, 0), new TimeOnly(19, 59), new TimeOnly(20, 0)];

                    foreach (TimeOnly check in checks)
                    {
                        string part = IsNight(check) ? "night" : "day";
                        Console.WriteLine($"{check:HH:mm} {part}");
                    }

                    bool IsNight(TimeOnly time) => time.IsBetween(new TimeOnly(20, 0), new TimeOnly(6, 0));
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Tell it the time",
                Prompt = """
                    This greeting reads the real clock inside the method, so it can't be checked. Change `Greeting` to take a `DateTime now` parameter and use its Hour, then check it at 09:00 and 21:00 on 1 May 2026:

                    ```text
                    Good morning, traveller.
                    Good evening, traveller.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Greeting());

                    string Greeting()
                    {
                        int hour = DateTime.Now.Hour;
                        return hour < 12 ? "Good morning, traveller." : "Good evening, traveller.";
                    }
                    """,
                ExpectedOutput = "Good morning, traveller.\nGood evening, traveller.",
                MustContain = ["string Greeting(DateTime "],
                MustNotContain = ["DateTime.Now"],
                Hint = "string Greeting(DateTime now), with now.Hour inside. Call it twice, with new DateTime(2026, 5, 1, 9, 0, 0) and one at 21:00.",
                Solution = """
                    Console.WriteLine(Greeting(new DateTime(2026, 5, 1, 9, 0, 0)));
                    Console.WriteLine(Greeting(new DateTime(2026, 5, 1, 21, 0, 0)));

                    string Greeting(DateTime now)
                    {
                        int hour = now.Hour;
                        return hour < 12 ? "Good morning, traveller." : "Good evening, traveller.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The daily quest",
                Prompt = """
                    The daily quest can be taken again once a new day has begun. Write a method `bool CanTakeDaily(DateTime lastTaken, DateTime now)` that's true when now's date is later than lastTaken's date, using `.Date`. The quest was last taken at 23:50 on 1 May 2026. Check three moments:

                    ```text
                    2026-05-01 23:59: False
                    2026-05-02 00:01: True
                    2026-05-03 12:00: True
                    ```
                    """,
                ExpectedOutput = "2026-05-01 23:59: False\n2026-05-02 00:01: True\n2026-05-03 12:00: True",
                MustContain = ["bool CanTakeDaily(DateTime ", ".Date"],
                MustNotContain = ["DateTime.Now", "DateTime.Today"],
                Hint = "now.Date > lastTaken.Date compares the two days at midnight. Keep the three moments in an array and print each with yyyy-MM-dd HH:mm.",
                Solution = """
                    DateTime taken = new DateTime(2026, 5, 1, 23, 50, 0);
                    DateTime[] moments =
                    [
                        new DateTime(2026, 5, 1, 23, 59, 0),
                        new DateTime(2026, 5, 2, 0, 1, 0),
                        new DateTime(2026, 5, 3, 12, 0, 0),
                    ];

                    foreach (DateTime moment in moments)
                    {
                        Console.WriteLine($"{moment:yyyy-MM-dd HH:mm}: {CanTakeDaily(taken, moment)}");
                    }

                    bool CanTakeDaily(DateTime lastTaken, DateTime now) => now.Date > lastTaken.Date;
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Ask the real clock",
                Prompt = """
                    Write a program that keeps `TimeProvider.System` in a variable called `clock`, asks it for the time once with `GetUtcNow`, and prints two things about the answer that are true whenever it runs: that its offset is zero, and that it's later than the start of 2026 at UTC:

                    ```text
                    Offset is zero: True
                    After 2026 began: True
                    ```
                    """,
                ExpectedOutput = "Offset is zero: True\nAfter 2026 began: True",
                MustContain = ["TimeProvider clock = TimeProvider.System", ".GetUtcNow()"],
                MustNotContain = ["True"],
                Hint = "DateTimeOffset now = clock.GetUtcNow(); then now.Offset == TimeSpan.Zero, and now > new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).",
                Solution = """
                    TimeProvider clock = TimeProvider.System;
                    DateTimeOffset now = clock.GetUtcNow();
                    DateTimeOffset yearStart = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

                    Console.WriteLine($"Offset is zero: {now.Offset == TimeSpan.Zero}");
                    Console.WriteLine($"After 2026 began: {now > yearStart}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the stamp and the clock",
                Prompt = """
                    Without looking back, write two methods. `string Stamp(DateTimeOffset when)` gives back `Saved ` and the moment at UTC in the format `yyyy-MM-dd HH:mm`, then ` UTC`. `string StampNow(TimeProvider clock)` asks the clock for the time and passes it to Stamp.

                    Check Stamp with 20:05 UTC on 31 October 2026, and check that StampNow, given the real clock, gives back text that starts with `Saved `:

                    ```text
                    Saved 2026-10-31 20:05 UTC
                    StampNow works: True
                    ```
                    """,
                ExpectedOutput = "Saved 2026-10-31 20:05 UTC\nStampNow works: True",
                MustContain = ["string Stamp(DateTimeOffset ", "string StampNow(TimeProvider ", ".GetUtcNow()", "TimeProvider.System"],
                MustNotContain = ["True"],
                Hint = "Stamp can use $\"Saved {when.UtcDateTime:yyyy-MM-dd HH:mm} UTC\". StampNow is one line: Stamp(clock.GetUtcNow()). Then StampNow(TimeProvider.System).StartsWith(\"Saved \").",
                Solution = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 10, 31, 20, 5, 0, TimeSpan.Zero);

                    Console.WriteLine(Stamp(festival));
                    Console.WriteLine($"StampNow works: {StampNow(TimeProvider.System).StartsWith("Saved ")}");

                    string Stamp(DateTimeOffset when) => $"Saved {when.UtcDateTime:yyyy-MM-dd HH:mm} UTC";

                    string StampNow(TimeProvider clock) => Stamp(clock.GetUtcNow());
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Is the blessing still on?",
                Prompt = """
                    A blessing lasts 30 minutes from when it's cast. Write a method `string BlessingState(DateTimeOffset cast, DateTimeOffset now)` that works out the TimeSpan left. If there's time left, it gives back `active, ` and the minutes left; otherwise `worn off`. The blessing is cast at 10:00 UTC on 1 June 2026. Check it at four moments:

                    ```text
                    10:05: active, 25 min left
                    10:29: active, 1 min left
                    10:30: worn off
                    11:00: worn off
                    ```
                    """,
                ExpectedOutput = "10:05: active, 25 min left\n10:29: active, 1 min left\n10:30: worn off\n11:00: worn off",
                MustContain = ["string BlessingState(DateTimeOffset ", "TimeSpan"],
                MustNotContain = ["DateTime.Now", "DateTimeOffset.Now", "DateTimeOffset.UtcNow"],
                Hint = "TimeSpan left = cast + TimeSpan.FromMinutes(30) - now; then left > TimeSpan.Zero decides, and left.TotalMinutes gives the minutes.",
                Solution = """
                    DateTimeOffset cast = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero);
                    int[] minutesLater = [5, 29, 30, 60];

                    foreach (int minutes in minutesLater)
                    {
                        DateTimeOffset moment = cast.AddMinutes(minutes);
                        Console.WriteLine($"{moment:HH:mm}: {BlessingState(cast, moment)}");
                    }

                    string BlessingState(DateTimeOffset castAt, DateTimeOffset now)
                    {
                        TimeSpan left = castAt + TimeSpan.FromMinutes(30) - now;
                        return left > TimeSpan.Zero ? $"active, {left.TotalMinutes} min left" : "worn off";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Is it festival day?",
                Prompt = """
                    This method looks at today's real date, so its answer changes from day to day. Change `IsFestivalDay` to take a `DateOnly day` parameter, and check it with 30 and 31 October 2026:

                    ```text
                    2026-10-30: False
                    2026-10-31: True
                    ```
                    """,
                StarterCode = """
                    DateOnly festival = new DateOnly(2026, 10, 31);

                    Console.WriteLine(IsFestivalDay());

                    bool IsFestivalDay() => DateOnly.FromDateTime(DateTime.Today) == festival;
                    """,
                ExpectedOutput = "2026-10-30: False\n2026-10-31: True",
                MustContain = ["bool IsFestivalDay(DateOnly "],
                MustNotContain = ["DateTime.Today", "DateTime.Now"],
                Hint = "bool IsFestivalDay(DateOnly day) => day == festival; then call it with two chosen days, printing each with yyyy-MM-dd.",
                Solution = """
                    DateOnly festival = new DateOnly(2026, 10, 31);
                    DateOnly[] checks = [new DateOnly(2026, 10, 30), new DateOnly(2026, 10, 31)];

                    foreach (DateOnly check in checks)
                    {
                        Console.WriteLine($"{check:yyyy-MM-dd}: {IsFestivalDay(check)}");
                    }

                    bool IsFestivalDay(DateOnly day) => day == festival;
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Time the count",
                Prompt = """
                    Write a program that keeps `TimeProvider.System` in a variable, reads a timestamp with `GetTimestamp`, adds up the whole numbers from 1 to 100,000 in a long, then works out the time taken with `GetElapsedTime`. The time itself changes every run, so print only the total and whether the time measured is at least zero:

                    ```text
                    Total: 5000050000
                    Measured: True
                    ```
                    """,
                ExpectedOutput = "Total: 5000050000\nMeasured: True",
                MustContain = ["GetTimestamp()", "GetElapsedTime("],
                MustNotContain = ["5000050000", "True"],
                Hint = "long start = clock.GetTimestamp(); before the loop, TimeSpan took = clock.GetElapsedTime(start); after it, then took >= TimeSpan.Zero.",
                Solution = """
                    TimeProvider clock = TimeProvider.System;

                    long start = clock.GetTimestamp();
                    long total = 0;
                    for (int i = 1; i <= 100_000; i++)
                    {
                        total += i;
                    }
                    TimeSpan took = clock.GetElapsedTime(start);

                    Console.WriteLine($"Total: {total}");
                    Console.WriteLine($"Measured: {took >= TimeSpan.Zero}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.7.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The dawn shrine",
                Prompt = """
                    The dawn shrine gives one blessing a day, and the day starts again at 06:00 UTC every morning. Write `bool CanPray(DateTimeOffset lastPrayer, DateTimeOffset now)`, where both times are at UTC. Inside it, find the most recent 06:00 at or before now: 06:00 on now's date, or the day before if now is earlier than that. The player can pray if the last prayer came before that reset.

                    Then write `bool CanPrayNow(TimeProvider clock, DateTimeOffset lastPrayer)`, which asks the clock once and passes the answer to CanPray.

                    Check CanPray with these pairs, all in 2026 at UTC, then check CanPrayNow with the real clock and a prayer at 07:00 on 1 January 2026:

                    ```text
                    Last 05-01 07:00, now 05-01 20:00: wait
                    Last 05-01 07:00, now 05-02 05:59: wait
                    Last 05-01 07:00, now 05-02 06:00: pray
                    Last 05-01 05:30, now 05-01 06:30: pray
                    With the real clock: True
                    ```
                    """,
                ExpectedOutput = "Last 05-01 07:00, now 05-01 20:00: wait\nLast 05-01 07:00, now 05-02 05:59: wait\nLast 05-01 07:00, now 05-02 06:00: pray\nLast 05-01 05:30, now 05-01 06:30: pray\nWith the real clock: True",
                MustContain = ["bool CanPray(DateTimeOffset ", "bool CanPrayNow(TimeProvider ", ".GetUtcNow()", "TimeProvider.System"],
                MustNotContain = ["DateTimeOffset.UtcNow", "DateTime.Now"],
                Hint = "DateTimeOffset reset = new DateTimeOffset(now.Year, now.Month, now.Day, 6, 0, 0, TimeSpan.Zero); if now < reset, move reset back a day with AddDays(-1). Then return lastPrayer < reset. Keep the pairs in two arrays.",
                Solution = """
                    DateTimeOffset[] lastPrayers =
                    [
                        new DateTimeOffset(2026, 5, 1, 7, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 1, 7, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 1, 7, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 1, 5, 30, 0, TimeSpan.Zero),
                    ];
                    DateTimeOffset[] moments =
                    [
                        new DateTimeOffset(2026, 5, 1, 20, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 2, 5, 59, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 2, 6, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 5, 1, 6, 30, 0, TimeSpan.Zero),
                    ];

                    for (int i = 0; i < moments.Length; i++)
                    {
                        string answer = CanPray(lastPrayers[i], moments[i]) ? "pray" : "wait";
                        Console.WriteLine($"Last {lastPrayers[i]:MM-dd HH:mm}, now {moments[i]:MM-dd HH:mm}: {answer}");
                    }

                    DateTimeOffset newYear = new DateTimeOffset(2026, 1, 1, 7, 0, 0, TimeSpan.Zero);
                    Console.WriteLine($"With the real clock: {CanPrayNow(TimeProvider.System, newYear)}");

                    bool CanPray(DateTimeOffset lastPrayer, DateTimeOffset now)
                    {
                        DateTimeOffset reset = new DateTimeOffset(now.Year, now.Month, now.Day, 6, 0, 0, TimeSpan.Zero);
                        if (now < reset)
                        {
                            reset = reset.AddDays(-1);
                        }

                        return lastPrayer < reset;
                    }

                    bool CanPrayNow(TimeProvider clock, DateTimeOffset lastPrayer) => CanPray(lastPrayer, clock.GetUtcNow());
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.7.d1",
                Prompt = """
                    The compiler reports **CS0144**: `Cannot create an instance of the abstract type or interface 'TimeProvider'`. Fix it so the program uses the real clock and prints:

                    ```text
                    Offset: 00:00:00
                    ```
                    """,
                BrokenCode = """
                    TimeProvider clock = new TimeProvider();
                    Console.WriteLine($"Offset: {clock.GetUtcNow().Offset}");
                    """,
                ExpectedOutput = "Offset: 00:00:00",
                Hint = "A TimeProvider can't be made with new. Which TimeProvider is the device's real clock?",
                Solution = """
                    TimeProvider clock = TimeProvider.System;
                    Console.WriteLine($"Offset: {clock.GetUtcNow().Offset}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.7.d2",
                Prompt = """
                    IsNight is given a time, but whatever time it's given, it prints the same answer twice. Fix it so the check prints:

                    ```text
                    True
                    False
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(IsNight(new DateTime(2026, 1, 1, 23, 0, 0)));
                    Console.WriteLine(IsNight(new DateTime(2026, 1, 1, 12, 0, 0)));

                    bool IsNight(DateTime when) => DateTime.Now.Hour >= 20 || DateTime.Now.Hour < 6;
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "The method has a parameter for the time, but which time does it really look at?",
                Solution = """
                    Console.WriteLine(IsNight(new DateTime(2026, 1, 1, 23, 0, 0)));
                    Console.WriteLine(IsNight(new DateTime(2026, 1, 1, 12, 0, 0)));

                    bool IsNight(DateTime when) => when.Hour >= 20 || when.Hour < 6;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is a method with DateTime.Now inside it hard to check?",
                null,
                ["Its answer depends on when it runs, and a check can't choose the time", "DateTime.Now doesn't compile inside a method", "DateTime.Now is always midnight", "Methods can't use dates"],
                0,
                "A check needs the same answer every time. With the real clock inside, the answer changes with the hour."),
            new QuizQuestion(
                "What is TimeProvider.System?",
                null,
                ["The real clock, the device's own", "A clock stopped at midnight", "A fake clock for checks", "The time zone of the device"],
                0,
                "TimeProvider.System is the real clock that comes with .NET. Checks can use a fake TimeProvider instead."),
            new QuizQuestion(
                "What does clock.GetUtcNow() give?",
                null,
                ["The moment now, as a DateTimeOffset at UTC", "Today's date as a DateOnly", "The time on the device's own clock as text", "The time since the program started"],
                0,
                "GetUtcNow answers with a DateTimeOffset whose offset is zero. GetLocalNow gives the clock's local time instead."),
            new QuizQuestion(
                "Where should a program read the real clock?",
                null,
                ["Once, outside the rules, passing the time or a clock in", "Inside every method that needs the time", "Nowhere: programs can't read the clock", "Only inside loops"],
                0,
                "The rules are told the time, so they can be checked. Only the outside of the program asks the real clock."),
            new QuizQuestion(
                "Why ask the clock only once for each decision?",
                null,
                ["So the time can't change halfway through, such as at midnight", "Because a clock can only be asked once", "To save memory", "Because the second answer is always zero"],
                0,
                "Two reads can land either side of a change of day. Read the time into a variable and use that."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.7.c1", "What makes code that uses the time testable?", "It's told the time, as a parameter or through a TimeProvider, instead of reading the real clock itself."),
            new RecapCard("1.17.7.c2", "What is a TimeProvider?", "A source of the current time. TimeProvider.System is the real clock; checks can pass a fake clock instead."),
            new RecapCard("1.17.7.c3", "How do you ask a TimeProvider called clock for the time?", "clock.GetUtcNow(), which gives a DateTimeOffset at UTC. Ask once per decision."),
            new RecapCard("1.17.7.c4", "How do you measure how long some code takes?", "long start = clock.GetTimestamp(); then clock.GetElapsedTime(start) afterwards, which gives a TimeSpan."),
        ],
    };

    private static LessonContent CommonDateBugs() => new()
    {
        LessonId = "1.17.8",
        Concept = """
            Most date bugs aren't errors the compiler can catch. The program compiles, runs, and gives the right answer almost every day. Then, on one particular day, it doesn't: the last day of a month, the 29th of February, a minute before midnight, or the night the clocks change. This lesson gathers the classic ones, so you'll recognise them before your players do.

            Emberfall's calendar, its daily quests, its inn bills and its saves all run on dates. A bug that only shows up twice a year can hide through every test you didn't think to write.

            Think of a bridge that holds every day except the one day a year when the river floods. An engineer doesn't test it on a sunny afternoon. They test it on purpose for the flood, and date code needs the same: checks on the awkward days.

            **Daylight saving time.** Many places move their clocks forward an hour in spring and back an hour in autumn, to have lighter evenings in summer. That's **daylight saving time**, and it bends local clock readings. In London on 29 March 2026, the clocks jump from 01:00 straight to 02:00, so 01:30 that night never happens. On 25 October 2026, they go back from 02:00 to 01:00, so 01:30 happens twice. A time zone can tell you which readings those are:

            ```
            TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
            Console.WriteLine(london.IsInvalidTime(new DateTime(2026, 3, 29, 1, 30, 0)));
            Console.WriteLine(london.IsAmbiguousTime(new DateTime(2026, 10, 25, 1, 30, 0)));
            ```

            ```text
            True
            True
            ```

            `IsInvalidTime` is true for a reading that's skipped, and `IsAmbiguousTime` for one that happens twice. Because of the change, 24 hours after 19:00 on 28 March, a London clock reads 20:00, not 19:00: that night was only 23 hours long. The cure is the rule from lesson 1.17.5: keep moments in UTC or as DateTimeOffset values, do sums with those, and convert to a zone only to show the answer.

            **The other usual suspects:**

            1. The end of a month. `AddMonths(1)` from 31 January gives 28 February, the last day there is. Add another month to that and you get 28 March, not 31 March. To step through months, add to the first date each time: `first.AddMonths(i)`.
            2. The whole last day. `new DateTime(2026, 10, 31)` is midnight at the start of the 31st, so `handedIn <= deadline` turns away everything handed in on the day itself. Compare with `handedIn < deadline.AddDays(1)`, or compare DateOnly values.
            3. Counting days with times attached. From 23:00 on 1 May to 01:00 on 3 May is 26 hours, so `Days` is 1, though the calendar moved on 2 days. To count calendar days, take the DayNumbers of the dates.
            4. Ages and anniversaries. `today.Year - born.Year` is a year too many until the birthday has come round. Take one off if this year's birthday is still to come.
            5. Leap days. `AddYears(1)` from 29 February 2028 gives 28 February 2029.
            6. Format letters. `mm` for the month, or `hh` where you meant `HH` (lesson 1.17.6).
            7. The clock read twice. If midnight comes between two reads, half a decision uses one day and half the next (lesson 1.17.7).

            **How to catch them.** Check your date code on the awkward days on purpose: the first and last day of a month, 29 February, one minute either side of midnight, the exact start and end of every range, and the nights the clocks change. Because your rules take the time as a parameter (lesson 1.17.7), each of those is one line of a check.
            """,
        UnderTheHood = """
            Daylight saving time is set by each country's law, so the rules differ. In the UK and the EU, clocks change at 01:00 UTC on the last Sunday in March and the last Sunday in October. In the US, they change at 02:00 local time, on the second Sunday in March and the first Sunday in November. South of the equator it's the other way round, because summer comes in December, and many countries don't use it at all. All of it is in the time zone database of lesson 1.17.5, which is why a zone, not a fixed offset, is what gets these nights right.

            A skipped reading can't be turned into a moment. `TimeZoneInfo.ConvertTimeToUtc` throws an ArgumentException if it's given one, so check with IsInvalidTime first when the reading came from a player. A reading that happens twice is ambiguous, and ConvertTimeToUtc quietly picks one: it treats it as the zone's standard time, the one without the extra hour.

            Months are a ragged unit: 28, 29, 30 or 31 days. AddMonths keeps the day of the month when it can and uses the month's last day when it can't, so information is lost on the way and can't be got back. That's why stepping from the original date each time works, and stepping from the last answer drifts.

            DateTime doesn't count leap seconds, the odd extra second the world's timekeepers sometimes add. Every day is exactly 86,400 seconds to .NET, which keeps the sums simple.
            """,
        Examples =
        [
            new WorkedExample(
                "The short night",
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                DateTimeOffset evening = TimeZoneInfo.ConvertTime(new DateTimeOffset(2026, 3, 28, 19, 0, 0, TimeSpan.Zero), london);
                DateTimeOffset dayLater = TimeZoneInfo.ConvertTime(evening.AddHours(24), london);

                Console.WriteLine($"Saturday evening: {evening:ddd HH:mm zzz}");
                Console.WriteLine($"24 hours later:   {dayLater:ddd HH:mm zzz}");
                Console.WriteLine($"Clocks went forward: {london.IsDaylightSavingTime(dayLater)}");
                """,
                """
                This prints:

                ```text
                Saturday evening: Sat 19:00 +00:00
                24 hours later:   Sun 20:00 +01:00
                Clocks went forward: True
                ```

                The sum is done on the moment: exactly 24 hours later. Converted to London's clock, that moment reads 20:00, because the clocks jumped forward an hour during the night. If the game had added a day to the clock reading instead, it would have scheduled something an hour earlier than "24 hours later".

                **Try this:** change the date to 24 October. London is still on summer time that evening, so the first line reads 20:00 at +01:00. The clocks go back in the night, so 24 hours later reads 19:00 at +00:00.
                """),
            new WorkedExample(
                "Months that drift",
                """
                DateTime first = new DateTime(2026, 1, 31);
                DateTime chained = first;

                for (int i = 0; i < 4; i++)
                {
                    Console.WriteLine($"Chained: {chained:yyyy-MM-dd}   From the first: {first.AddMonths(i):yyyy-MM-dd}");
                    chained = chained.AddMonths(1);
                }
                """,
                """
                This prints:

                ```text
                Chained: 2026-01-31   From the first: 2026-01-31
                Chained: 2026-02-28   From the first: 2026-02-28
                Chained: 2026-03-28   From the first: 2026-03-31
                Chained: 2026-04-28   From the first: 2026-04-30
                ```

                February has no 31st, so both columns use 28 February. The chained date has forgotten it ever was the 31st, so it stays on the 28th from then on. The right column always starts from 31 January, so each month gets its own last day.

                **Try this:** start on 28 January. Every month has a 28th, so the two columns agree all the way down.
                """),
            new WorkedExample(
                "The whole last day",
                """
                DateTime deadline = new DateTime(2026, 10, 31);
                DateTime handedIn = new DateTime(2026, 10, 31, 15, 0, 0);

                Console.WriteLine($"Wrong, <= deadline: {handedIn <= deadline}");
                Console.WriteLine($"Right, < the next day: {handedIn < deadline.AddDays(1)}");
                Console.WriteLine($"Right, as dates: {DateOnly.FromDateTime(handedIn) <= DateOnly.FromDateTime(deadline)}");
                """,
                """
                This prints:

                ```text
                Wrong, <= deadline: False
                Right, < the next day: True
                Right, as dates: True
                ```

                The deadline is midnight at the start of 31 October, and 15:00 that day is after it. "By the end of 31 October" means "before the start of 1 November", which is the second line. The third line drops the times and compares days.

                **Try this:** hand it in at 00:00 on 1 November. All three lines say false.
                """),
            new WorkedExample(
                "How old is the innkeeper?",
                """
                DateOnly born = new DateOnly(1990, 11, 20);
                DateOnly today = new DateOnly(2026, 10, 31);

                int yearsApart = today.Year - born.Year;
                int age = yearsApart;
                if (today < born.AddYears(age))
                {
                    age--;
                }

                Console.WriteLine($"Year minus year: {yearsApart}");
                Console.WriteLine($"Real age: {age}");
                """,
                """
                This prints:

                ```text
                Year minus year: 36
                Real age: 35
                ```

                2026 minus 1990 is 36, but the innkeeper's birthday this year is on 20 November, which hasn't come yet. `born.AddYears(age)` is this year's birthday, and today is before it, so one year comes off.

                **Try this:** change today to 2026-11-20, the birthday itself. Both lines say 36.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime rentDay = new DateTime(2026, 1, 31);
                Console.WriteLine($"{rentDay.AddMonths(1):yyyy-MM-dd}");
                """,
                "What does this print?",
                ["2026-02-28", "2026-03-03", "2026-02-31", "Nothing: it stops with an exception"],
                0,
                "February 2026 has 28 days, so AddMonths uses the last day there is."),
            new PredictQuestion(
                """
                DateTime left = new DateTime(2026, 5, 1, 23, 0, 0);
                DateTime arrived = new DateTime(2026, 5, 3, 1, 0, 0);
                Console.WriteLine((arrived - left).Days);
                """,
                "What does this print?",
                ["1", "2", "26", "3"],
                0,
                "The gap is 26 hours: one whole day and 2 hours. Days counts whole days in the gap, not dates on the calendar."),
            new PredictQuestion(
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                Console.WriteLine(london.IsInvalidTime(new DateTime(2026, 3, 29, 1, 30, 0)));
                """,
                "On 29 March 2026, London's clocks jump from 01:00 to 02:00. What does this print?",
                ["True", "False", "01:30", "Nothing: it stops with an exception"],
                0,
                "01:30 is skipped that night, so it's an invalid reading for London, and IsInvalidTime says true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Skipped and doubled",
                Prompt = """
                    Write a program that finds the `Europe/London` zone and asks it about two readings: 01:15 on 29 March 2026, which `IsInvalidTime` should call skipped, and 01:15 on 25 October 2026, which `IsAmbiguousTime` should say happens twice:

                    ```text
                    01:15 on 29 March is skipped: True
                    01:15 on 25 October happens twice: True
                    ```
                    """,
                ExpectedOutput = "01:15 on 29 March is skipped: True\n01:15 on 25 October happens twice: True",
                MustContain = [".IsInvalidTime(", ".IsAmbiguousTime("],
                MustNotContain = ["True"],
                Hint = "Make each reading with new DateTime(2026, 3, 29, 1, 15, 0) and so on, and print london.IsInvalidTime(...) and london.IsAmbiguousTime(...).",
                Solution = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTime spring = new DateTime(2026, 3, 29, 1, 15, 0);
                    DateTime autumn = new DateTime(2026, 10, 25, 1, 15, 0);

                    Console.WriteLine($"01:15 on 29 March is skipped: {london.IsInvalidTime(spring)}");
                    Console.WriteLine($"01:15 on 25 October happens twice: {london.IsAmbiguousTime(autumn)}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e2",
                Tier = ExerciseTier.Core,
                Title = "By the end of the day",
                Prompt = """
                    The tax collector takes payments until the end of 15 April 2026. Write a program with `DateTime deadline = new DateTime(2026, 4, 15);` and two payments, at 16:20 on 15 April and at 00:05 on 16 April. Decide for each whether it's in time, counting the whole of the last day:

                    ```text
                    2026-04-15 16:20: in time
                    2026-04-16 00:05: late
                    ```
                    """,
                ExpectedOutput = "2026-04-15 16:20: in time\n2026-04-16 00:05: late",
                MustContain = ["new DateTime(2026, 4, 15)"],
                Hint = "The deadline is midnight at the start of the 15th. A payment is in time when it's before the start of the next day: paid < deadline.AddDays(1).",
                Solution = """
                    DateTime deadline = new DateTime(2026, 4, 15);
                    DateTime[] payments = [new DateTime(2026, 4, 15, 16, 20, 0), new DateTime(2026, 4, 16, 0, 5, 0)];

                    foreach (DateTime paid in payments)
                    {
                        string verdict = paid < deadline.AddDays(1) ? "in time" : "late";
                        Console.WriteLine($"{paid:yyyy-MM-dd HH:mm}: {verdict}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The guild fee",
                Prompt = """
                    The guild fee is due on the last day of each month, starting on 31 January 2026. This program chains AddMonths, so the dates drift to the 28th. Fix it so each date is worked out from the first one, with `first.AddMonths(i)`:

                    ```text
                    Fee due 2026-01-31
                    Fee due 2026-02-28
                    Fee due 2026-03-31
                    Fee due 2026-04-30
                    Fee due 2026-05-31
                    ```
                    """,
                StarterCode = """
                    DateTime first = new DateTime(2026, 1, 31);
                    DateTime due = first;

                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine($"Fee due {due:yyyy-MM-dd}");
                        due = due.AddMonths(1);
                    }
                    """,
                ExpectedOutput = "Fee due 2026-01-31\nFee due 2026-02-28\nFee due 2026-03-31\nFee due 2026-04-30\nFee due 2026-05-31",
                MustContain = ["first.AddMonths(i)"],
                Hint = "Inside the loop, work out the date fresh each time: DateTime due = first.AddMonths(i); and drop the line that changes due.",
                Solution = """
                    DateTime first = new DateTime(2026, 1, 31);

                    for (int i = 0; i < 5; i++)
                    {
                        DateTime due = first.AddMonths(i);
                        Console.WriteLine($"Fee due {due:yyyy-MM-dd}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Calendar days on the road",
                Prompt = """
                    The hero left at 23:00 on 1 May 2026 and arrived at 01:00 on 3 May. Write a program that prints the time on the road as a TimeSpan, then counts how many calendar days later they arrived, using the DayNumbers of the two dates:

                    ```text
                    Time on the road: 1.02:00:00
                    Arrived 2 days later by the calendar
                    ```
                    """,
                ExpectedOutput = "Time on the road: 1.02:00:00\nArrived 2 days later by the calendar",
                MustContain = [".DayNumber", "DateOnly.FromDateTime("],
                MustNotContain = ["2 days"],
                Hint = "DateOnly.FromDateTime(arrived).DayNumber - DateOnly.FromDateTime(left).DayNumber counts the dates, whatever the times.",
                Solution = """
                    DateTime left = new DateTime(2026, 5, 1, 23, 0, 0);
                    DateTime arrived = new DateTime(2026, 5, 3, 1, 0, 0);

                    int calendarDays = DateOnly.FromDateTime(arrived).DayNumber - DateOnly.FromDateTime(left).DayNumber;
                    Console.WriteLine($"Time on the road: {arrived - left}");
                    Console.WriteLine($"Arrived {calendarDays} days later by the calendar");
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a proper age",
                Prompt = """
                    Without looking back, write `int AgeOn(DateOnly born, DateOnly day)`, which gives back the age in whole years on that day: the difference in years, less one if that year's birthday hasn't come yet. For someone born on 15 June 2001, check the day before and the day of their birthday in 2026:

                    ```text
                    On 2026-06-14: 24
                    On 2026-06-15: 25
                    ```
                    """,
                ExpectedOutput = "On 2026-06-14: 24\nOn 2026-06-15: 25",
                MustContain = ["int AgeOn(DateOnly "],
                MustNotContain = ["24", "25"],
                Hint = "int age = day.Year - born.Year; then if day < born.AddYears(age), take one off.",
                Solution = """
                    DateOnly birthday = new DateOnly(2001, 6, 15);
                    DateOnly[] checks = [new DateOnly(2026, 6, 14), new DateOnly(2026, 6, 15)];

                    foreach (DateOnly check in checks)
                    {
                        Console.WriteLine($"On {check:yyyy-MM-dd}: {AgeOn(birthday, check)}");
                    }

                    int AgeOn(DateOnly born, DateOnly day)
                    {
                        int age = day.Year - born.Year;
                        if (day < born.AddYears(age))
                        {
                            age--;
                        }

                        return age;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The 23-hour night",
                Prompt = """
                    New York's clocks go forward early on 8 March 2026. A daily reward was claimed at 09:00 on 7 March, on a New York clock, which is 14:00 UTC. Write a program that:

                    1. Makes that moment as a DateTimeOffset at UTC and shows it on New York's clock with `TimeZoneInfo.ConvertTime`.
                    2. Adds 24 hours to the moment and shows that on New York's clock too.
                    3. Turns the reading 09:00 on 8 March into UTC with `TimeZoneInfo.ConvertTimeToUtc`, and prints how many hours that is after the first moment.

                    ```text
                    Claimed: 2026-03-07 09:00 -05:00
                    24 hours later: 2026-03-08 10:00 -04:00
                    09:00 the next morning is 23 hours later
                    ```
                    """,
                ExpectedOutput = "Claimed: 2026-03-07 09:00 -05:00\n24 hours later: 2026-03-08 10:00 -04:00\n09:00 the next morning is 23 hours later",
                MustContain = ["\"America/New_York\"", "TimeZoneInfo.ConvertTime(", "TimeZoneInfo.ConvertTimeToUtc(", "AddHours(24)"],
                MustNotContain = ["23 hours", "10:00"],
                Hint = "For step 3, DateTime nextMorning = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 3, 8, 9, 0, 0), newYork); then (nextMorning - claimed.UtcDateTime).TotalHours.",
                Solution = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTimeOffset claimed = new DateTimeOffset(2026, 3, 7, 14, 0, 0, TimeSpan.Zero);

                    Console.WriteLine($"Claimed: {TimeZoneInfo.ConvertTime(claimed, newYork):yyyy-MM-dd HH:mm zzz}");
                    Console.WriteLine($"24 hours later: {TimeZoneInfo.ConvertTime(claimed.AddHours(24), newYork):yyyy-MM-dd HH:mm zzz}");

                    DateTime nextMorning = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 3, 8, 9, 0, 0), newYork);
                    TimeSpan gap = nextMorning - claimed.UtcDateTime;
                    Console.WriteLine($"09:00 the next morning is {gap.TotalHours} hours later");
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mixed-up letters",
                Prompt = """
                    This save line should print the date and the time on the 24-hour clock, but two pairs of letters are mixed up and it prints `2026-42-09 07:08`. Fix the format so it prints:

                    ```text
                    Saved 2026-08-09 19:42
                    ```
                    """,
                StarterCode = """
                    DateTime saved = new DateTime(2026, 8, 9, 19, 42, 0);
                    Console.WriteLine($"Saved {saved:yyyy-mm-dd hh:MM}");
                    """,
                ExpectedOutput = "Saved 2026-08-09 19:42",
                MustContain = ["yyyy-MM-dd HH:mm"],
                Hint = "Capital MM is the month and small mm the minutes. HH is the 24-hour clock; hh is the 12-hour one.",
                Solution = """
                    DateTime saved = new DateTime(2026, 8, 9, 19, 42, 0);
                    Console.WriteLine($"Saved {saved:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A leap-day knight",
                Prompt = """
                    Sir Bram was knighted on 29 February 2028. Write a program that prints the next four anniversaries of the day, working each one out from the knighting date with `AddYears`. Only leap years have a 29 February:

                    ```text
                    Anniversary 1: 2029-02-28
                    Anniversary 2: 2030-02-28
                    Anniversary 3: 2031-02-28
                    Anniversary 4: 2032-02-29
                    ```
                    """,
                ExpectedOutput = "Anniversary 1: 2029-02-28\nAnniversary 2: 2030-02-28\nAnniversary 3: 2031-02-28\nAnniversary 4: 2032-02-29",
                MustContain = ["new DateOnly(2028, 2, 29)", "AddYears("],
                MustNotContain = ["2029", "2032"],
                Hint = "In a for loop from 1 to 4, knighted.AddYears(i) uses the 28th in years without a 29 February.",
                Solution = """
                    DateOnly knighted = new DateOnly(2028, 2, 29);

                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"Anniversary {i}: {knighted.AddYears(i):yyyy-MM-dd}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.8.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's bill",
                Prompt = """
                    A night at the inn costs 1 gold. Write `int Nights(DateTime checkIn, DateTime checkOut)` that counts nights by the calendar, not by hours:

                    - The nights are the days between the check-in date and the check-out date, using DayNumber.
                    - Leaving after 11:00 counts as one more night.
                    - Every stay costs at least 1 night, with `Math.Max`.

                    Check these three stays:

                    - In at 23:30 on 30 December 2026, out at 08:00 on 2 January 2027.
                    - In at 14:00 on 1 June 2026, out at 12:30 on 2 June.
                    - In at 01:00 on 5 June 2026, out at 09:00 the same day.

                    ```text
                    Stay 1: 3 nights, 3 gold
                    Stay 2: 2 nights, 2 gold
                    Stay 3: 1 night, 1 gold
                    ```
                    """,
                ExpectedOutput = "Stay 1: 3 nights, 3 gold\nStay 2: 2 nights, 2 gold\nStay 3: 1 night, 1 gold",
                MustContain = ["int Nights(DateTime ", ".DayNumber", "Math.Max("],
                Hint = "Inside Nights: count = DateOnly.FromDateTime(checkOut).DayNumber - DateOnly.FromDateTime(checkIn).DayNumber; if TimeOnly.FromDateTime(checkOut) > new TimeOnly(11, 0), add one; then return Math.Max(count, 1). Keep the stays in two arrays, and say night for 1 and nights otherwise.",
                Solution = """
                    DateTime[] ins =
                    [
                        new DateTime(2026, 12, 30, 23, 30, 0),
                        new DateTime(2026, 6, 1, 14, 0, 0),
                        new DateTime(2026, 6, 5, 1, 0, 0),
                    ];
                    DateTime[] outs =
                    [
                        new DateTime(2027, 1, 2, 8, 0, 0),
                        new DateTime(2026, 6, 2, 12, 30, 0),
                        new DateTime(2026, 6, 5, 9, 0, 0),
                    ];

                    const int GoldPerNight = 1;

                    for (int i = 0; i < ins.Length; i++)
                    {
                        int nights = Nights(ins[i], outs[i]);
                        string word = nights == 1 ? "night" : "nights";
                        Console.WriteLine($"Stay {i + 1}: {nights} {word}, {nights * GoldPerNight} gold");
                    }

                    int Nights(DateTime checkIn, DateTime checkOut)
                    {
                        int count = DateOnly.FromDateTime(checkOut).DayNumber - DateOnly.FromDateTime(checkIn).DayNumber;
                        if (TimeOnly.FromDateTime(checkOut) > new TimeOnly(11, 0))
                        {
                            count++;
                        }

                        return Math.Max(count, 1);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.8.d1",
                Prompt = """
                    The quest is due by the end of 31 October 2026, but a hand-in at 15:00 that day is called late. Fix the check so it prints:

                    ```text
                    Handed in 2026-10-31 15:00: in time
                    ```
                    """,
                BrokenCode = """
                    DateTime deadline = new DateTime(2026, 10, 31);
                    DateTime handedIn = new DateTime(2026, 10, 31, 15, 0, 0);

                    string verdict = handedIn <= deadline ? "in time" : "late";
                    Console.WriteLine($"Handed in {handedIn:yyyy-MM-dd HH:mm}: {verdict}");
                    """,
                ExpectedOutput = "Handed in 2026-10-31 15:00: in time",
                Hint = "The deadline is midnight at the start of the 31st. Which moment really ends the 31st?",
                Solution = """
                    DateTime deadline = new DateTime(2026, 10, 31);
                    DateTime handedIn = new DateTime(2026, 10, 31, 15, 0, 0);

                    string verdict = handedIn < deadline.AddDays(1) ? "in time" : "late";
                    Console.WriteLine($"Handed in {handedIn:yyyy-MM-dd HH:mm}: {verdict}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.8.d2",
                Prompt = """
                    The innkeeper was born on 20 November 1990. On 31 October 2026 she's 35, but this program says 36. Fix it so it prints:

                    ```text
                    The innkeeper is 35.
                    ```
                    """,
                BrokenCode = """
                    DateOnly born = new DateOnly(1990, 11, 20);
                    DateOnly today = new DateOnly(2026, 10, 31);

                    int age = today.Year - born.Year;
                    Console.WriteLine($"The innkeeper is {age}.");
                    """,
                ExpectedOutput = "The innkeeper is 35.",
                Hint = "Year minus year is right only once this year's birthday has come. Has it, on 31 October?",
                Solution = """
                    DateOnly born = new DateOnly(1990, 11, 20);
                    DateOnly today = new DateOnly(2026, 10, 31);

                    int age = today.Year - born.Year;
                    if (today < born.AddYears(age))
                    {
                        age--;
                    }
                    Console.WriteLine($"The innkeeper is {age}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is daylight saving time?",
                null,
                ["Moving clocks forward in spring and back in autumn, so some local times are skipped or happen twice", "Saving the game at the same time every day", "The time a program takes to save a file", "Keeping every time in UTC"],
                0,
                "It gives lighter summer evenings, and it means a local clock reading can be missing on one night and doubled on another."),
            new QuizQuestion(
                "What does new DateTime(2026, 1, 31).AddMonths(1) give?",
                null,
                ["28 February 2026", "3 March 2026", "31 February 2026", "It throws an exception"],
                0,
                "February 2026 has no 31st, so AddMonths uses the last day it has, the 28th."),
            new QuizQuestion(
                "The deadline is new DateTime(2026, 10, 31). Is 15:00 on 31 October before it?",
                null,
                ["No: the deadline is midnight at the start of the 31st", "Yes: it's the same day", "Yes: DateTime ignores the time", "It depends on the time zone"],
                0,
                "A DateTime made from a date alone is midnight at the start of that day, so anything later that day is after it."),
            new QuizQuestion(
                "In London, the clocks go back from 02:00 to 01:00 on 25 October 2026. What happens to 01:30 that night?",
                null,
                ["It happens twice, so the reading is ambiguous", "It never happens", "It happens once, as usual", "It becomes 02:30"],
                0,
                "The hour from 01:00 to 02:00 is lived through twice, so 01:30 on its own could be either moment."),
            new QuizQuestion(
                "What's the best way to catch date bugs early?",
                null,
                ["Check the code on the awkward days on purpose: month ends, 29 February, around midnight, the clock-change nights", "Only run the program on weekdays", "Use DateTime.Now in every check", "Avoid dates in games"],
                0,
                "Date bugs hide on particular days. Rules that take the time as a parameter can be checked on all of them in seconds."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.8.c1", "What is daylight saving time, and what does it do to clock readings?", "Moving clocks forward in spring and back in autumn. Some local times are skipped, and some happen twice."),
            new RecapCard("1.17.8.c2", "How do you check that something happened by the end of a day?", "when < deadline.AddDays(1), where deadline is that day at midnight, or compare DateOnly values."),
            new RecapCard("1.17.8.c3", "Why does chaining AddMonths drift, and what's the fix?", "From 31 January it stops on the 28th and stays there. Add months to the first date each time: first.AddMonths(i)."),
            new RecapCard("1.17.8.c4", "Which days should date checks always try?", "The first and last days of months, 29 February, either side of midnight, the ends of ranges and the nights the clocks change."),
        ],
    };

    private static LessonContent InGameCalendarProject() => new()
    {
        LessonId = "1.17.9",
        Concept = """
            Time to put the whole unit to work. In this project you'll build Emberfall's calendar: the world clock that the rest of the game will run on, with days and nights, a road that takes hours to travel, an inn with opening times, a bed until dawn and a list of festivals.

            **What you'll build.** The world clock starts at dawn on 1 March 2026. The program describes the time, then reads commands until the player quits:

            - `wait` and a number of hours, such as `wait 3`, moves the clock on that many hours.
            - `travel` takes the road to Ashford, which is 7 hours and 30 minutes long.
            - `inn` says whether the Sleeping Fox is open, from 08:00 to 22:00.
            - `rest` sleeps until the next dawn, at 06:00.
            - `festivals` lists the festivals still to come, and how many days away each one is.
            - `save` prints the world time in ISO 8601, ready for a save file.
            - Anything else gets `The calendar doesn't know that command.`

            When the player quits, it says how much world time has passed.

            **A sample run.** If you type `inn`, `wait 3`, `travel`, `inn`, `rest`, `festivals`, `wait two`, `save`, `dance` and then `quit`, the program prints:

            ```text
            THE EMBERFALL CALENDAR
            Day 1, Sunday 1 March, 06:00 (dawn)
            Command?
            The Sleeping Fox is closed. It opens at 08:00.
            Command?
            Day 1, Sunday 1 March, 09:00 (day)
            Command?
            You travel for 7 h 30 min.
            Day 1, Sunday 1 March, 16:30 (day)
            Command?
            The Sleeping Fox is open until 22:00.
            Command?
            You sleep for 13 h 30 min.
            Day 2, Monday 2 March, 06:00 (dawn)
            Command?
            Coming festivals:
              Lantern Walk, Wednesday 4 March: in 2 days
              Spring Fair, Friday 20 March: in 18 days
              Ember Fires, Thursday 30 April: in 59 days
            Command?
            How many hours? Try wait 3.
            Command?
            Saved world time: 2026-03-02T06:00:00
            Command?
            The calendar doesn't know that command.
            Command?
            World time passed: 1.00:00:00
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. The world clock: a DateTime for the start and one for now, and the day counted by the calendar.
            2. Move the description into methods, with the part of the day from a switch expression.
            3. The command loop, with `wait`, `quit` and a reply for anything else.
            4. `travel`, adding a TimeSpan to the clock.
            5. `inn`, checking the time of day as a TimeOnly with IsBetween.
            6. `rest`, finding the next dawn with a method that's told the time.
            7. `festivals`, parsed from text as DateOnly values and counted in days.
            8. `save` in ISO 8601, and the time passed at the end.

            Every step uses something from this unit or earlier, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            This project is built the way programmers build real programs: the smallest piece that runs, then one change at a time, running it after every change.

            **One clock.** The whole program keeps the time in one DateTime, `now`. Every command that takes time moves it on, and everything that needs the time reads it from there. There's no `DateTime.Now` anywhere: game time isn't real time, and it only moves when the player does something.

            **Rules that are told the time.** Describe, PartOfDay, NextDawn and ShowFestivals never look at a clock. Each is given the time it needs, as in lesson 1.17.7, so each could be checked on its own with any time you choose, and the checks in each step are exactly that.

            **The right type for each idea.** The clock is a moment, so it's a DateTime. The road is a length of time, so it's a TimeSpan. The inn's hours are the same every day, so they're TimeOnly values, and the festivals fill whole days, so they're DateOnly values. With the right types, the sums are one line each.

            **Test the edges.** The checks look at the inn at exactly 08:00 and exactly 22:00, and rest at exactly 06:00, because that's where date bugs live (lesson 1.17.8). They type a command that doesn't exist and a wait that isn't a number, too. A program that only works when the player does everything right isn't finished.

            **Count days by the calendar.** The day number comes from the DayNumbers of the dates, not from the hours that have passed. A night's sleep from 22:00 to 06:00 is only 8 hours, but it's a new day.
            """,
        Examples =
        [
            new WorkedExample(
                "The ship's bells",
                """
                TimeOnly clock = new TimeOnly(20, 0);
                string[] orders = ["look", "watch", "look", "watch", "watch", "look", "nap"];

                foreach (string order in orders)
                {
                    if (order == "watch")
                    {
                        clock = clock.AddHours(4);
                        Console.WriteLine($"Four hours on watch. It's {clock:HH:mm}.");
                    }
                    else if (order == "look")
                    {
                        Console.WriteLine($"The sky: {Sky(clock)}");
                    }
                    else
                    {
                        Console.WriteLine($"No such order: {order}");
                    }
                }

                string Sky(TimeOnly time) => time.Hour switch
                {
                    < 6 => "stars",
                    < 19 => "sun",
                    _ => "stars",
                };
                """,
                """
                A smaller program with the project's shape: one clock, commands that move it, and a method that's told the time.

                This prints:

                ```text
                The sky: stars
                Four hours on watch. It's 00:00.
                The sky: stars
                Four hours on watch. It's 04:00.
                Four hours on watch. It's 08:00.
                The sky: sun
                No such order: nap
                ```

                The orders come from an array instead of the player, so the run is the same every time. The clock is a TimeOnly, because a ship's watch is the same every day, and it goes round past midnight on its own.

                **Try this:** add `"watch"` three more times and a `"look"`, and check the stars come back at 20:00.
                """),
            new WorkedExample(
                "The moon over Emberfall",
                """
                DateOnly lastFull = new DateOnly(2026, 3, 3);
                DateOnly[] nights = [new DateOnly(2026, 3, 3), new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 17), new DateOnly(2026, 3, 24), new DateOnly(2026, 3, 31)];

                foreach (DateOnly night in nights)
                {
                    Console.WriteLine($"{night:ddd d MMM}: {Moon(night, lastFull)}");
                }

                string Moon(DateOnly night, DateOnly full)
                {
                    int age = (night.DayNumber - full.DayNumber) % 28;
                    return age switch
                    {
                        0 => "full moon",
                        14 => "new moon",
                        < 14 => "waning",
                        _ => "waxing",
                    };
                }
                """,
                """
                In Emberfall's world, the moon is full every 28 days. This prints:

                ```text
                Tue 3 Mar: full moon
                Tue 10 Mar: waning
                Tue 17 Mar: new moon
                Tue 24 Mar: waxing
                Tue 31 Mar: full moon
                ```

                The days since the last full moon come from DayNumbers, so they count calendar days. The remainder from `%` (lesson 1.10.1) starts again at 0 every 28 days, and a switch expression turns it into words.

                **Try this:** add 2026-04-14 to the nights. It's 42 days after the full moon, and 42 % 28 is 14: a new moon.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(PartOfDay(new TimeOnly(20, 0)));

                string PartOfDay(TimeOnly time) => time.Hour switch
                {
                    < 5 => "night",
                    < 8 => "dawn",
                    < 18 => "day",
                    < 21 => "dusk",
                    _ => "night",
                };
                """,
                "What does this print?",
                ["dusk", "night", "day", "dawn"],
                0,
                "20 isn't below 5, 8 or 18, but it is below 21, so the fourth arm matches. The arms are tried from the top."),
            new PredictQuestion(
                """
                DateTime when = new DateTime(2026, 3, 1, 5, 0, 0);
                DateTime dawn = when.Date.AddHours(6);
                DateTime next = dawn > when ? dawn : dawn.AddDays(1);
                Console.WriteLine($"{next:yyyy-MM-dd HH:mm}");
                """,
                "What does this print?",
                ["2026-03-01 06:00", "2026-03-02 06:00", "2026-03-01 05:00", "2026-03-01 11:00"],
                0,
                "At 05:00, today's dawn is still to come, so it's the next one. After 06:00, it would be tomorrow's."),
            new PredictQuestion(
                """
                DateTime start = new DateTime(2026, 3, 1, 23, 0, 0);
                DateTime now = start.AddHours(2);
                int day = DateOnly.FromDateTime(now).DayNumber - DateOnly.FromDateTime(start).DayNumber + 1;
                Console.WriteLine($"Day {day}");
                """,
                "What does this print?",
                ["Day 2", "Day 1", "Day 3", "Day 0"],
                0,
                "Only 2 hours have passed, but they cross midnight, so the date has moved on by one. Counting by DayNumber counts calendar days."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.17.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the world clock",
                Prompt = """
                    Without looking back, start the calendar. Make the world clock: a DateTime `start` for 06:00 on 1 March 2026, and a DateTime `now` that starts out the same. Print the title, then which day of the game it is and the date. The day is counted by the calendar: the DayNumber of now's date, take away the DayNumber of start's date, plus one. Show the date with the format `dddd d MMMM, HH:mm`:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00
                    ```
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00",
                MustContain = ["new DateTime(2026, 3, 1, 6, 0, 0)", "DayNumber"],
                MustNotContain = ["Sunday", "Day 1,"],
                Hint = "DateOnly.FromDateTime(now).DayNumber gives the day's number. Then Console.WriteLine($\"Day {day}, {now:dddd d MMMM, HH:mm}\");",
                Solution = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    int day = DateOnly.FromDateTime(now).DayNumber - DateOnly.FromDateTime(start).DayNumber + 1;
                    Console.WriteLine($"Day {day}, {now:dddd d MMMM, HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the description in methods",
                Prompt = """
                    Move the description into two methods at the bottom of the file. `string Describe(DateTime when, DateTime first)` works out the day and gives back the whole line. `string PartOfDay(TimeOnly time)` is a switch expression on the hour: `night` before 05:00, `dawn` before 08:00, `day` before 18:00, `dusk` before 21:00, and `night` after that. Describe adds the part of the day in brackets at the end:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    int day = DateOnly.FromDateTime(now).DayNumber - DateOnly.FromDateTime(start).DayNumber + 1;
                    Console.WriteLine($"Day {day}, {now:dddd d MMMM, HH:mm}");
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)",
                MustContain = ["string Describe(DateTime ", "string PartOfDay(TimeOnly ", "switch"],
                MustNotContain = ["(dawn)"],
                Hint = "PartOfDay is time.Hour switch { < 5 => \"night\", < 8 => \"dawn\", ... }. In Describe, PartOfDay(TimeOnly.FromDateTime(when)) gives the part for the line.",
                Solution = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: waiting",
                Prompt = """
                    Add the command loop after the description. Again and again, print `Command?` and read a command, with `?? "quit"` so the loop ends if the input runs out, then trim it and make it lower case. `quit` leaves the loop. `wait` and a number of hours, such as `wait 3`, moves the clock on with AddHours and describes the new time; if what comes after `wait ` isn't a whole number above 0, print `How many hours? Try wait 3.` Anything else prints `The calendar doesn't know that command.`

                    The check types `wait 3`, `wait 10`, `wait two`, `dance` and `quit`:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    Day 1, Sunday 1 March, 09:00 (day)
                    Command?
                    Day 1, Sunday 1 March, 19:00 (dusk)
                    Command?
                    How many hours? Try wait 3.
                    Command?
                    The calendar doesn't know that command.
                    Command?
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nDay 1, Sunday 1 March, 09:00 (day)\nCommand?\nDay 1, Sunday 1 March, 19:00 (dusk)\nCommand?\nHow many hours? Try wait 3.\nCommand?\nThe calendar doesn't know that command.\nCommand?",
                Input = ["wait 3", "wait 10", "wait two", "dance", "quit"],
                MustContain = ["StartsWith(\"wait \")", "int.TryParse(", "AddHours("],
                Hint = "command.Substring(5) is the text after \"wait \". int.TryParse(..., out int hours) && hours > 0 checks it, then now = now.AddHours(hours);",
                Solution = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the road to Ashford",
                Prompt = """
                    The road to Ashford takes 7 hours and 30 minutes. Keep it at the top of the program as a TimeSpan called `roadToAshford`. Add a `travel` command that moves the clock on with `now += roadToAshford;`, says how long the journey took from the TimeSpan's Hours and Minutes, and describes the new time.

                    The check types `travel`, `travel` and `quit`:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    You travel for 7 h 30 min.
                    Day 1, Sunday 1 March, 13:30 (day)
                    Command?
                    You travel for 7 h 30 min.
                    Day 1, Sunday 1 March, 21:00 (night)
                    Command?
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nYou travel for 7 h 30 min.\nDay 1, Sunday 1 March, 13:30 (day)\nCommand?\nYou travel for 7 h 30 min.\nDay 1, Sunday 1 March, 21:00 (night)\nCommand?",
                Input = ["travel", "travel", "quit"],
                MustContain = ["TimeSpan roadToAshford", "now += roadToAshford"],
                MustNotContain = ["7 h 30"],
                Hint = "Add an else if (command == \"travel\") before the last else. The message is $\"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.\"",
                Solution = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: is the inn open?",
                Prompt = """
                    The Sleeping Fox is open from 08:00 to 22:00. Keep those times at the top as two TimeOnly values, `innOpens` and `innCloses`. Add an `inn` command that takes the time of day from the clock with `TimeOnly.FromDateTime` and checks it with `IsBetween`, then prints the closing time or the opening time, formatted from those two values.

                    The check tries the edges, 08:00 and 22:00 exactly. It types `inn`, `wait 2`, `inn`, `wait 14`, `inn` and `quit`:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    The Sleeping Fox is closed. It opens at 08:00.
                    Command?
                    Day 1, Sunday 1 March, 08:00 (day)
                    Command?
                    The Sleeping Fox is open until 22:00.
                    Command?
                    Day 1, Sunday 1 March, 22:00 (night)
                    Command?
                    The Sleeping Fox is closed. It opens at 08:00.
                    Command?
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nThe Sleeping Fox is closed. It opens at 08:00.\nCommand?\nDay 1, Sunday 1 March, 08:00 (day)\nCommand?\nThe Sleeping Fox is open until 22:00.\nCommand?\nDay 1, Sunday 1 March, 22:00 (night)\nCommand?\nThe Sleeping Fox is closed. It opens at 08:00.\nCommand?",
                Input = ["inn", "wait 2", "inn", "wait 14", "inn", "quit"],
                MustContain = ["TimeOnly.FromDateTime(now)", ".IsBetween("],
                MustNotContain = ["22:00.", "08:00."],
                Hint = "TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses) is true while it's open. Print {innCloses:HH:mm} or {innOpens:HH:mm} in the message, rather than typing the times.",
                Solution = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: rest until dawn",
                Prompt = """
                    Add a `rest` command that sleeps until the next dawn, at 06:00. Write `DateTime NextDawn(DateTime when)`: 06:00 on when's date if that's later than when, and otherwise 06:00 the next day. In the command, work out the sleep as a TimeSpan, move the clock to dawn, say how long the sleep was in whole hours and minutes, and describe the new time.

                    The check travels, then rests twice. The second rest starts at 06:00 exactly, so it sleeps round the clock:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    You travel for 7 h 30 min.
                    Day 1, Sunday 1 March, 13:30 (day)
                    Command?
                    You sleep for 16 h 30 min.
                    Day 2, Monday 2 March, 06:00 (dawn)
                    Command?
                    You sleep for 24 h 0 min.
                    Day 3, Tuesday 3 March, 06:00 (dawn)
                    Command?
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nYou travel for 7 h 30 min.\nDay 1, Sunday 1 March, 13:30 (day)\nCommand?\nYou sleep for 16 h 30 min.\nDay 2, Monday 2 March, 06:00 (dawn)\nCommand?\nYou sleep for 24 h 0 min.\nDay 3, Tuesday 3 March, 06:00 (dawn)\nCommand?",
                Input = ["travel", "rest", "rest", "quit"],
                MustContain = ["DateTime NextDawn(DateTime ", ".Date", "TimeSpan sleep"],
                Hint = "In NextDawn: DateTime dawn = when.Date.AddHours(6); then dawn > when ? dawn : dawn.AddDays(1). In the command, TimeSpan sleep = dawn - now; and (int)sleep.TotalHours for the hours.",
                Solution = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else if (command == "rest")
                        {
                            DateTime dawn = NextDawn(now);
                            TimeSpan sleep = dawn - now;
                            now = dawn;
                            Console.WriteLine($"You sleep for {(int)sleep.TotalHours} h {sleep.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };

                    DateTime NextDawn(DateTime when)
                    {
                        DateTime dawn = when.Date.AddHours(6);
                        return dawn > when ? dawn : dawn.AddDays(1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the festivals",
                Prompt = """
                    The festivals are kept as lines of text, a date in ISO 8601 and a name with a `|` between them. Add these at the top of the program:

                    ```
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] festivals = ["2026-02-14|Frost Market", "2026-03-04|Lantern Walk", "2026-03-20|Spring Fair", "2026-04-30|Ember Fires"];
                    ```

                    Add a `festivals` command that calls a method `void ShowFestivals(string[] lines, DateOnly today)`, passing today's date from the clock. For each line, split it at `|` and read the date with `DateOnly.ParseExact` and the invariant culture. Skip festivals that are already over, and show the others with a switch expression on the days left: `today!`, `tomorrow`, or `in` and the number of days.

                    The check types `festivals`, `wait 48`, `festivals`, `wait 24`, `festivals` and `quit`:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    Coming festivals:
                      Lantern Walk, Wednesday 4 March: in 3 days
                      Spring Fair, Friday 20 March: in 19 days
                      Ember Fires, Thursday 30 April: in 60 days
                    Command?
                    Day 3, Tuesday 3 March, 06:00 (dawn)
                    Command?
                    Coming festivals:
                      Lantern Walk, Wednesday 4 March: tomorrow
                      Spring Fair, Friday 20 March: in 17 days
                      Ember Fires, Thursday 30 April: in 58 days
                    Command?
                    Day 4, Wednesday 4 March, 06:00 (dawn)
                    Command?
                    Coming festivals:
                      Lantern Walk, Wednesday 4 March: today!
                      Spring Fair, Friday 20 March: in 16 days
                      Ember Fires, Thursday 30 April: in 57 days
                    Command?
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else if (command == "rest")
                        {
                            DateTime dawn = NextDawn(now);
                            TimeSpan sleep = dawn - now;
                            now = dawn;
                            Console.WriteLine($"You sleep for {(int)sleep.TotalHours} h {sleep.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };

                    DateTime NextDawn(DateTime when)
                    {
                        DateTime dawn = when.Date.AddHours(6);
                        return dawn > when ? dawn : dawn.AddDays(1);
                    }
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nComing festivals:\n  Lantern Walk, Wednesday 4 March: in 3 days\n  Spring Fair, Friday 20 March: in 19 days\n  Ember Fires, Thursday 30 April: in 60 days\nCommand?\nDay 3, Tuesday 3 March, 06:00 (dawn)\nCommand?\nComing festivals:\n  Lantern Walk, Wednesday 4 March: tomorrow\n  Spring Fair, Friday 20 March: in 17 days\n  Ember Fires, Thursday 30 April: in 58 days\nCommand?\nDay 4, Wednesday 4 March, 06:00 (dawn)\nCommand?\nComing festivals:\n  Lantern Walk, Wednesday 4 March: today!\n  Spring Fair, Friday 20 March: in 16 days\n  Ember Fires, Thursday 30 April: in 57 days\nCommand?",
                Input = ["festivals", "wait 48", "festivals", "wait 24", "festivals", "quit"],
                MustContain = ["void ShowFestivals(string[] ", "DateOnly.ParseExact(", "DayNumber"],
                MustNotContain = ["Wednesday", "in 3 days"],
                Hint = "int daysLeft = day.DayNumber - today.DayNumber; if it's below 0, continue. Then daysLeft switch { 0 => \"today!\", 1 => \"tomorrow\", _ => $\"in {daysLeft} days\" }.",
                Solution = """
                    // Emberfall's calendar

                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] festivals = ["2026-02-14|Frost Market", "2026-03-04|Lantern Walk", "2026-03-20|Spring Fair", "2026-04-30|Ember Fires"];
                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else if (command == "rest")
                        {
                            DateTime dawn = NextDawn(now);
                            TimeSpan sleep = dawn - now;
                            now = dawn;
                            Console.WriteLine($"You sleep for {(int)sleep.TotalHours} h {sleep.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "festivals")
                        {
                            ShowFestivals(festivals, DateOnly.FromDateTime(now));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };

                    DateTime NextDawn(DateTime when)
                    {
                        DateTime dawn = when.Date.AddHours(6);
                        return dawn > when ? dawn : dawn.AddDays(1);
                    }

                    void ShowFestivals(string[] lines, DateOnly today)
                    {
                        Console.WriteLine("Coming festivals:");
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split('|');
                            DateOnly day = DateOnly.ParseExact(parts[0], "yyyy-MM-dd", invariant);
                            int daysLeft = day.DayNumber - today.DayNumber;
                            if (daysLeft < 0)
                            {
                                continue;
                            }

                            string due = daysLeft switch
                            {
                                0 => "today!",
                                1 => "tomorrow",
                                _ => $"in {daysLeft} days",
                            };
                            Console.WriteLine($"  {parts[1]}, {day:dddd d MMMM}: {due}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.17.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: save, and the time passed",
                Prompt = """
                    Finish the calendar. Add a `save` command that prints the world time in ISO 8601, formatted with `yyyy-MM-dd'T'HH:mm:ss` and the invariant culture. After the loop ends, print how much world time has passed since the start, as a TimeSpan. This is the sample run from the brief:

                    ```text
                    THE EMBERFALL CALENDAR
                    Day 1, Sunday 1 March, 06:00 (dawn)
                    Command?
                    The Sleeping Fox is closed. It opens at 08:00.
                    Command?
                    Day 1, Sunday 1 March, 09:00 (day)
                    Command?
                    You travel for 7 h 30 min.
                    Day 1, Sunday 1 March, 16:30 (day)
                    Command?
                    The Sleeping Fox is open until 22:00.
                    Command?
                    You sleep for 13 h 30 min.
                    Day 2, Monday 2 March, 06:00 (dawn)
                    Command?
                    Coming festivals:
                      Lantern Walk, Wednesday 4 March: in 2 days
                      Spring Fair, Friday 20 March: in 18 days
                      Ember Fires, Thursday 30 April: in 59 days
                    Command?
                    How many hours? Try wait 3.
                    Command?
                    Saved world time: 2026-03-02T06:00:00
                    Command?
                    The calendar doesn't know that command.
                    Command?
                    World time passed: 1.00:00:00
                    ```
                    """,
                StarterCode = """
                    // Emberfall's calendar

                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] festivals = ["2026-02-14|Frost Market", "2026-03-04|Lantern Walk", "2026-03-20|Spring Fair", "2026-04-30|Ember Fires"];
                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else if (command == "rest")
                        {
                            DateTime dawn = NextDawn(now);
                            TimeSpan sleep = dawn - now;
                            now = dawn;
                            Console.WriteLine($"You sleep for {(int)sleep.TotalHours} h {sleep.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "festivals")
                        {
                            ShowFestivals(festivals, DateOnly.FromDateTime(now));
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };

                    DateTime NextDawn(DateTime when)
                    {
                        DateTime dawn = when.Date.AddHours(6);
                        return dawn > when ? dawn : dawn.AddDays(1);
                    }

                    void ShowFestivals(string[] lines, DateOnly today)
                    {
                        Console.WriteLine("Coming festivals:");
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split('|');
                            DateOnly day = DateOnly.ParseExact(parts[0], "yyyy-MM-dd", invariant);
                            int daysLeft = day.DayNumber - today.DayNumber;
                            if (daysLeft < 0)
                            {
                                continue;
                            }

                            string due = daysLeft switch
                            {
                                0 => "today!",
                                1 => "tomorrow",
                                _ => $"in {daysLeft} days",
                            };
                            Console.WriteLine($"  {parts[1]}, {day:dddd d MMMM}: {due}");
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBERFALL CALENDAR\nDay 1, Sunday 1 March, 06:00 (dawn)\nCommand?\nThe Sleeping Fox is closed. It opens at 08:00.\nCommand?\nDay 1, Sunday 1 March, 09:00 (day)\nCommand?\nYou travel for 7 h 30 min.\nDay 1, Sunday 1 March, 16:30 (day)\nCommand?\nThe Sleeping Fox is open until 22:00.\nCommand?\nYou sleep for 13 h 30 min.\nDay 2, Monday 2 March, 06:00 (dawn)\nCommand?\nComing festivals:\n  Lantern Walk, Wednesday 4 March: in 2 days\n  Spring Fair, Friday 20 March: in 18 days\n  Ember Fires, Thursday 30 April: in 59 days\nCommand?\nHow many hours? Try wait 3.\nCommand?\nSaved world time: 2026-03-02T06:00:00\nCommand?\nThe calendar doesn't know that command.\nCommand?\nWorld time passed: 1.00:00:00",
                Input = ["inn", "wait 3", "travel", "inn", "rest", "festivals", "wait two", "save", "dance", "quit"],
                MustContain = ["'T'", "invariant)", "now - start"],
                MustNotContain = ["2026-03-02T"],
                Hint = "The save line is now.ToString(\"yyyy-MM-dd'T'HH:mm:ss\", invariant). After the loop, now - start is a TimeSpan, and printing it gives days, hours, minutes and seconds.",
                Solution = """
                    // Emberfall's calendar

                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string[] festivals = ["2026-02-14|Frost Market", "2026-03-04|Lantern Walk", "2026-03-20|Spring Fair", "2026-04-30|Ember Fires"];
                    TimeSpan roadToAshford = new TimeSpan(7, 30, 0);
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);

                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = start;

                    Console.WriteLine("THE EMBERFALL CALENDAR");
                    Console.WriteLine(Describe(now, start));

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            break;
                        }

                        if (command.StartsWith("wait "))
                        {
                            if (int.TryParse(command.Substring(5), out int hours) && hours > 0)
                            {
                                now = now.AddHours(hours);
                                Console.WriteLine(Describe(now, start));
                            }
                            else
                            {
                                Console.WriteLine("How many hours? Try wait 3.");
                            }
                        }
                        else if (command == "travel")
                        {
                            now += roadToAshford;
                            Console.WriteLine($"You travel for {roadToAshford.Hours} h {roadToAshford.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "inn")
                        {
                            string sign = TimeOnly.FromDateTime(now).IsBetween(innOpens, innCloses)
                                ? $"The Sleeping Fox is open until {innCloses:HH:mm}."
                                : $"The Sleeping Fox is closed. It opens at {innOpens:HH:mm}.";
                            Console.WriteLine(sign);
                        }
                        else if (command == "rest")
                        {
                            DateTime dawn = NextDawn(now);
                            TimeSpan sleep = dawn - now;
                            now = dawn;
                            Console.WriteLine($"You sleep for {(int)sleep.TotalHours} h {sleep.Minutes} min.");
                            Console.WriteLine(Describe(now, start));
                        }
                        else if (command == "festivals")
                        {
                            ShowFestivals(festivals, DateOnly.FromDateTime(now));
                        }
                        else if (command == "save")
                        {
                            string stamp = now.ToString("yyyy-MM-dd'T'HH:mm:ss", invariant);
                            Console.WriteLine($"Saved world time: {stamp}");
                        }
                        else
                        {
                            Console.WriteLine("The calendar doesn't know that command.");
                        }
                    }

                    Console.WriteLine($"World time passed: {now - start}");

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm} ({PartOfDay(TimeOnly.FromDateTime(when))})";
                    }

                    string PartOfDay(TimeOnly time) => time.Hour switch
                    {
                        < 5 => "night",
                        < 8 => "dawn",
                        < 18 => "day",
                        < 21 => "dusk",
                        _ => "night",
                    };

                    DateTime NextDawn(DateTime when)
                    {
                        DateTime dawn = when.Date.AddHours(6);
                        return dawn > when ? dawn : dawn.AddDays(1);
                    }

                    void ShowFestivals(string[] lines, DateOnly today)
                    {
                        Console.WriteLine("Coming festivals:");
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split('|');
                            DateOnly day = DateOnly.ParseExact(parts[0], "yyyy-MM-dd", invariant);
                            int daysLeft = day.DayNumber - today.DayNumber;
                            if (daysLeft < 0)
                            {
                                continue;
                            }

                            string due = daysLeft switch
                            {
                                0 => "today!",
                                1 => "tomorrow",
                                _ => $"in {daysLeft} days",
                            };
                            Console.WriteLine($"  {parts[1]}, {day:dddd d MMMM}: {due}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.17.9.d1",
                Prompt = """
                    At 05:00 on 2 March, the calendar should say it's day 2, but it says day 1. Fix the way Describe counts the days so it prints:

                    ```text
                    Day 2, Monday 2 March, 05:00
                    ```
                    """,
                BrokenCode = """
                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = new DateTime(2026, 3, 2, 5, 0, 0);

                    Console.WriteLine(Describe(now, start));

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = (when - first).Days + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm}";
                    }
                    """,
                ExpectedOutput = "Day 2, Monday 2 March, 05:00",
                Hint = "Only 23 hours have passed, so Days is 0. Count calendar days instead, from the DayNumbers of the two dates.",
                Solution = """
                    DateTime start = new DateTime(2026, 3, 1, 6, 0, 0);
                    DateTime now = new DateTime(2026, 3, 2, 5, 0, 0);

                    Console.WriteLine(Describe(now, start));

                    string Describe(DateTime when, DateTime first)
                    {
                        int day = DateOnly.FromDateTime(when).DayNumber - DateOnly.FromDateTime(first).DayNumber + 1;
                        return $"Day {day}, {when:dddd d MMMM, HH:mm}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.17.9.d2",
                Prompt = """
                    The inn opens at 08:00, but this check says it's closed at 08:00 exactly. Fix it so it prints:

                    ```text
                    08:00: open
                    21:59: open
                    22:00: closed
                    ```
                    """,
                BrokenCode = """
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);
                    TimeOnly[] checks = [new TimeOnly(8, 0), new TimeOnly(21, 59), new TimeOnly(22, 0)];

                    foreach (TimeOnly time in checks)
                    {
                        string state = time > innOpens && time < innCloses ? "open" : "closed";
                        Console.WriteLine($"{time:HH:mm}: {state}");
                    }
                    """,
                ExpectedOutput = "08:00: open\n21:59: open\n22:00: closed",
                Hint = "The opening time itself should count as open, and the closing time as closed. IsBetween does exactly that.",
                Solution = """
                    TimeOnly innOpens = new TimeOnly(8, 0);
                    TimeOnly innCloses = new TimeOnly(22, 0);
                    TimeOnly[] checks = [new TimeOnly(8, 0), new TimeOnly(21, 59), new TimeOnly(22, 0)];

                    foreach (TimeOnly time in checks)
                    {
                        string state = time.IsBetween(innOpens, innCloses) ? "open" : "closed";
                        Console.WriteLine($"{time:HH:mm}: {state}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why do Describe, NextDawn and the other methods take the time as a parameter, instead of reading DateTime.Now?",
                null,
                ["So each can be checked with any time you choose, and game time can run apart from real time", "Because methods can't read DateTime.Now", "To make the program run faster", "Because DateTime.Now doesn't work in loops"],
                0,
                "Rules that are told the time are testable, and the game's clock only moves when the player acts."),
            new QuizQuestion(
                "Why does the calendar count the day with DayNumber, not with (now - start).Days?",
                null,
                ["DayNumber counts calendar days; Days only counts whole 24-hour spans", "Days doesn't exist on a TimeSpan", "DayNumber is faster to type", "They always give the same answer"],
                0,
                "From 06:00 to 05:00 the next day is 23 hours, so Days is 0, but it's a new day on the calendar."),
            new QuizQuestion(
                "Which checks of the inn matter most?",
                null,
                ["Exactly 08:00 and exactly 22:00, the edges of its hours", "Only noon, when it's surely open", "Only midnight", "None: IsBetween can't go wrong"],
                0,
                "Bugs live at the edges. Checking the exact opening and closing times shows whether each end counts as open."),
            new QuizQuestion(
                "Why does the inn keep its hours as TimeOnly values, and the festivals their dates as DateOnly values?",
                null,
                ["The hours are the same every day, and a festival fills a whole day", "TimeOnly and DateOnly use less memory than strings", "DateTime can't hold a festival", "So they print in capitals"],
                0,
                "Each type says exactly what the value is, so there's no made-up date or time to get in the way."),
            new QuizQuestion(
                "What does now += roadToAshford; do?",
                null,
                ["Moves the world clock on by the TimeSpan, 7 hours and 30 minutes", "Adds the date of Ashford to now", "Makes roadToAshford longer", "Nothing: a DateTime can't be added to"],
                0,
                "A DateTime plus a TimeSpan is a later DateTime, and += keeps the answer in now."),
        ],
        RecapCards =
        [
            new RecapCard("1.17.9.c1", "How does the calendar keep game time?", "In one DateTime, now, which commands move on with AddHours or a TimeSpan. It never reads the real clock."),
            new RecapCard("1.17.9.c2", "How does the calendar count which day of the game it is?", "From the DayNumbers of the dates of now and the start, plus one, so a new day starts at midnight."),
            new RecapCard("1.17.9.c3", "How does rest find the next dawn?", "06:00 on today's date if that's still to come, otherwise 06:00 the next day."),
        ],
    };
}
