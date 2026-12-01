# Writing Sharpen lessons

This is the standard every lesson meets. The tests in `tests/Sharpen.Core.Tests/LearningTests.cs`
enforce the structural rules and run every program in every lesson, so a lesson that breaks a rule
fails CI and never ships.

## Where lessons live

- The course map, with every unit and lesson title, is `src/Sharpen.Core/Learning/Resources/curriculum.json`.
  `docs/curriculum.md` is the readable version, with each unit's teaching notes.
- One file per unit: `src/Sharpen.Core/Learning/Content/Unit_<part>_<unit>.cs`, holding
  `internal static class Unit_<part>_<unit>` with a `Lessons` list and one private method per lesson.
  `Unit_1_2.cs` is the model to copy.
- Register each unit in `CourseContent.All`, in course order.
- **Write lessons in course order with no gaps.** Finish the current unit before starting the next.
  The test `Written_lessons_follow_course_order_with_no_gaps` fails otherwise.
- `LessonId` must match the curriculum exactly, such as `"1.3.4"`.

## The eight steps

Every lesson has all eight steps. Text fields use a small Markdown subset: paragraphs, `- ` bullets,
`1. ` numbered lists, `**bold**`, `` `code` `` and fenced code blocks. There are no headings, tables,
links or images; use a bold line where a heading would go.

1. **Concept**: the idea in plain English. Open with what it is and why it matters, then an
   everyday analogy, then the rules, then the common errors by code (such as **CS0103**). Short
   paragraphs. Bold each new term the first time it appears. Aim for 300 to 600 words.
2. **UnderTheHood**: what the compiler and runtime actually do. This is for curious learners, so it
   can go deeper, but it must stay accurate. When you're not sure a detail is right, leave it out.
3. **Examples**: at least 2 `WorkedExample`s. Each is a complete program that runs and prints
   something, followed by a walkthrough that explains it line by line and suggests one experiment.
4. **Predictions**: at least 2 `PredictQuestion`s. Code, a question and 4 options.
5. **Exercises**: at least 8, with at least 3 `Core`, 2 `Stretch` and 1 `Challenge`.
   The app shows them Core first, whatever order they're written in.
6. **DebugDrills**: at least 1. Broken code, a prompt that quotes the real error, a hint, a fix.
7. **Quiz**: at least 4 `QuizQuestion`s, each with 4 options and an explanation.
8. **RecapCards**: at least 3 flashcards for the review deck. The front is a short question, the
   back a one- or two-sentence answer someone could check themselves against.

**Always put the correct option first** (`CorrectIndex` 0) in predictions and quizzes. The app
shuffles options for display. Wrong options should be mistakes a real beginner would make, not jokes.

## Ids

- Exercises: `<lesson>.e1`, `<lesson>.e2`, …
- Drills: `<lesson>.d1`, …
- Recap cards: `<lesson>.c1`, …

Ids must be unique across the whole course, and must never change once released: learners'
progress and review schedules are stored against them. To replace an exercise, give the new one a
new number.

## Exercises that check themselves

An exercise passes when the program compiles, runs within 10 seconds, prints exactly
`ExpectedOutput` and satisfies `MustContain` and `MustNotContain`.

- Output is compared line by line. Trailing spaces and line-ending style are ignored; everything
  else must match exactly.
- **The starter code must not pass.** The tests run it. Either it fails to compile, prints the
  wrong thing, or misses a `MustContain` requirement.
- Use `MustContain` to require the technique the lesson teaches, such as `"$\""` for string
  interpolation, and `MustNotContain` to block shortcuts, such as typing the answer (`"42"`).
  Check the checks against the solution: `MustNotContain` must not match the solution's own text.
- `Input` lines feed `Console.ReadLine()` in order; after the last one, `ReadLine` returns null.
  Prompts printed with `Console.WriteLine` are part of the output, but the typed input is not.
- `Solution` is one good, idiomatic answer, written the way a professional would want a beginner
  to learn it. It must pass.
- A drill's `BrokenCode` must fail and its `Solution` must pass. The tests check both.
- Hints nudge without giving the answer away. The solution is there for that.
- Prompts say exactly what to print, in backticks, so nobody fails on a typo they couldn't see.

## The environment programs run in

- Top-level statements, C# latest, nullable enabled, .NET 10 base library. Classes can follow
  top-level statements in the same file, and an explicit `Main` works when there are none.
- Implicit usings: `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`,
  `System.Net.Http`, `System.Threading` and `System.Threading.Tasks`. Anything else needs a
  `using`, which is worth teaching when it comes up.
- Culture is `en-US`, so `1234.5.ToString("N2")` is `1,234.50` and dates format the US way.
  Prefer explicit formats when output must be exact.
- `args` is empty. The exit code is shown on the Run screen but isn't checked.
- No network, no real files, no environment variables, no randomness or clock in checked output.
  Use `new Random(42)` when randomness matters, and fixed `DateTime` values instead of `DateTime.Now`.
- Never rely on `HashSet` or `Dictionary` enumeration order, `GetHashCode` values, or timing.

## Voice and accuracy

- Write for a smart beginner on a phone: short sentences, concrete examples, no jargon before it's
  explained. Address the learner as "you".
- Use the spelling already in the lessons (British: "behaviour", "practise" as a verb).
- Teach the modern, professional way first, and mention older styles they'll meet in real code.
- Every claim must be true for C# and .NET 10. Name errors by their real codes. When unsure whether
  something is an error or a warning, or how a feature behaves at an edge, don't state it.
- Cross-references must match the curriculum: `if` is unit 1.7, loops 1.8, methods 1.9, arrays
  1.11, classes 2.1, static members 2.5, `List` 3.1, LINQ 3.8. Check `curriculum.json` for others.
- Tie examples to the course's goal, building a CRM, whenever it fits naturally: customers,
  contacts, deals, invoices, follow-ups.
- No copyrighted text, no real people's personal details, nothing unkind.

## Checking your work

CI is the compiler. Push, then watch the run (see `CLAUDE.md`). When only lesson files change, CI
runs just those units' programs; set the same filter locally with `SHARPEN_LESSONS=1.3.` before
`dotnet test` if a .NET 10 SDK is available.
