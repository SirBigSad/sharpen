# Sharpen

Write and run C# on your Android phone, and learn it from your first line of code to building your own big RPG, with systems as deep as a world like World of Warcraft's, made for one player and offline.

## Install it on your phone

1. On your phone, open **[the latest release](https://github.com/SirBigSad/sharpen/releases/latest)**.
2. Tap **Sharpen.apk** to download it.
3. Open the download. If Android asks, allow your browser to install apps, then tap **Install**.

New versions install over the old one and keep your projects and progress.

## What's in it

**Code**
- An editor with C# colours, line numbers, auto-indent, undo and redo, and a row of code keys (`{ }`, `( )`, `;`, `=>`…) above the keyboard.
- Suggestions as you type, from the real compiler: members after a dot, your own classes and variables, keywords. Tap one or press Tab.
- Live error checking: problems are marked in the margin a moment after you stop typing, and the status bar lists them.
- Projects with several files and folders, saved automatically.
- **Run** compiles with Roslyn, the real C# compiler, inside the app. No internet needed.
- A console that shows output and accepts typed input, plus a Stop button that ends even infinite loops.
- Every compiler error and crash explained in plain English, with a fix and a link to the lesson that teaches it.
- Copy a program's output, and see its exit code.
- Settings: editor text size, a one-file backup of every project and all progress (save it to Drive, restore it on a new phone), and a course reset.

**Learn**
- The full course map: 14 Parts, 125 units, 982 lessons, a 17-stage capstone that builds Emberfall (a big single-player text RPG) and 8 game-engine and graphics electives, about 3,850 hours. See [docs/curriculum.md](docs/curriculum.md).
- Every lesson has eight steps: concept, under the hood, worked examples, predict, practice, debug drill, quick check and recap.
- Practice exercises in Core, Stretch and Challenge tiers, checked automatically by running your code.
- A spaced-repetition review deck built from each lesson's recap cards.
- Search every lesson by topic.
- Units 1.1 and 1.2 are written so far. New lessons are written and tested automatically twice a day, in course order, and arrive as app updates.

## How it's built

| Project | What it holds |
| --- | --- |
| `src/Sharpen.Core` | Everything that isn't UI: the compiler service, program runner, error explanations, projects, curriculum, lessons, progress and review scheduling. Plain .NET 10, fully unit tested. |
| `src/Sharpen.App` | The Android app: .NET MAUI hosting a Blazor UI. The editor's typing and highlighting run in `wwwroot/js/editor.js` for speed. |
| `tests/Sharpen.Core.Tests` | xUnit tests, including running every exercise solution and debug drill. |

Key design points:

- **Compiling on the phone.** User code is compiled against .NET reference assemblies embedded in the app (`Basic.Reference.Assemblies.Net100`), so it works offline.
- **Running safely.** Programs run one at a time on their own thread, with the console redirected into the app. Before running, a syntax rewriter adds a stop check to every loop body. It never changes your code or its line numbers.
- **No trimming.** The app ships the whole .NET library and keeps it JIT-compiled, so your programs can use any API.
- **Lessons are code.** Each lesson is a C# object, so the compiler checks its structure and the tests run every solution.

## Building

GitHub Actions does everything on each push to `main`: it runs the tests, builds and signs the APK, and publishes a release. See `.github/workflows/android.yml`.

To build locally you need the .NET 10 SDK with the MAUI Android workload (`dotnet workload install maui-android`):

```
dotnet test tests/Sharpen.Core.Tests
dotnet publish src/Sharpen.App -f net10.0-android -c Release
```

The release signing key is created on the first build and kept in the repository's private Actions cache. GitHub deletes a cache after 7 days without a build, and then the next build gets a new key; the twice-daily lesson builds keep it alive. If it's ever lost, uninstall the old app (back up first, in Settings) before installing the new one. To keep one key permanently, store it as a repository secret.

Lessons are written to the standard in [docs/LESSON_GUIDE.md](docs/LESSON_GUIDE.md).

## Known limits (for now)

- `Environment.Exit` and stack overflows end the whole app, because .NET can't catch them. Your work is saved before every run.
- `Console.ReadKey` and console colours aren't supported. `ReadLine` is.
- The course targets C# 15. The app runs programs on .NET 10 for now, so C# 15's union types won't run until it moves to .NET 11.
