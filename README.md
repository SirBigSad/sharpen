# Sharpen

Write and run C# on your Android phone or Windows PC, and learn it from your first line of code to building your own big RPG, with systems as deep as a world like World of Warcraft's, made for one player and offline.

## Install it on your phone

1. On your phone, open **[the latest release](https://github.com/SirBigSad/sharpen/releases/latest)**.
2. Tap **Sharpen.apk** to download it.
3. Open the download. If Android asks, allow your browser to install apps, then tap **Install**.

New versions install over the old one and keep your projects and progress.

## Install it on Windows

1. On your PC, open **[the latest release](https://github.com/SirBigSad/sharpen/releases/latest)** and download **Sharpen-Windows.zip**.
2. Right-click the zip, choose **Extract All**, and pick a folder you'll keep, such as `Documents\Sharpen`.
3. Open the folder and run **Sharpen.App.exe**. Windows may warn that the app is from an unknown publisher: choose **More info**, then **Run anyway**.

To update, extract the new zip over the old folder. Your projects and progress live separately and stay.

On a PC, Sharpen is laid out like a code editor: your files down the left, the code in the middle, and your program's output underneath as it runs. Press **F5** to run, **Shift+F5** to stop and **Ctrl+/** to comment out lines; **Settings** lists every shortcut.

## Sync your phone and PC

Sync keeps projects and course progress the same on every device, through a private GitHub repository of yours. Every change is a commit, so you also get a full history of your code.

1. [Create a private repository](https://github.com/new), for example `sharpen-sync`. Leave it empty.
2. [Create a fine-grained token](https://github.com/settings/personal-access-tokens/new). Under **Repository access**, choose **Only select repositories** and pick `sharpen-sync`. Under **Permissions**, set **Contents** to **Read and write**. Copy the token.
3. In Sharpen, open **Settings** (the gear on Home, or the side bar on a PC), enter the repository name and the token, and tap **Connect**. Do the same on your other device.

Sharpen then syncs when it opens, when you switch back to it or away from it, every couple of minutes, and shortly after you change something. If the same project is changed on both devices before they sync, nothing is lost: the other device's version is kept as a copy.

## What's in it

**Code**
- An editor with C# colours, line numbers, auto-indent, undo and redo, and a row of code keys (`{ }`, `( )`, `;`, `=>`…) above the keyboard.
- Suggestions as you type, from the real compiler: members after a dot, your own classes and variables, keywords. Tap one or press Tab.
- Live error checking: problems are marked in the margin a moment after you stop typing, and the status bar lists them.
- Projects with several files and folders, saved automatically.
- **Run** compiles with Roslyn, the real C# compiler, inside the app. No internet needed.
- A console that shows output and accepts typed input, plus a Stop button that ends even infinite loops.
- Saved input: answers typed into `Console.ReadLine()` for you each time you run, so testing a game doesn't mean typing the same answers again. Save what you typed last run in one tap.
- Everything a console game needs, with the standard `System.Console` API: colours, `Clear()`, drawing anywhere with `SetCursorPosition`, single key presses with `ReadKey()` and `KeyAvailable` (on a phone, a key pad appears), `Title` and `Beep()`.
- Games the Unity way: `using Sharpen.Engine;` gives text games Unity's game objects and components, MonoBehaviour scripts with Awake, Start and Update, coroutines, Invoke, prefabs, ScriptableObjects, scenes, Time, Input, Debug, Mathf, vectors and Random, all with Unity's names, so the habits carry straight over to Unity. While a game runs, its live Hierarchy shows every game object, and the Inspector shows each one's components and fields as they change.
- Pages: `using Sharpen.UI;` gives a program real pages, such as a character sheet, an inventory and a map, with titles, text, health bars, buttons, text boxes, tables, panels, logs and a status strip on every page. Words can have their own colours and tips, like a beast's name in yellow that explains what it is when you hover over it on a PC or tap it on a phone.
- Data files as tables: a JSON list of records (like `Data/items.json`) or a CSV file opens as a table to edit cell by cell, with numbers and true/false checked as you type. JSON is checked as you type, like code, and Tidy lays it out.
- Files: each project's program saves into its own folder (`File.WriteAllText("save.json", …)`), and projects can hold data files such as `Data/items.json` for the game to read.
- NuGet packages: search nuget.org and add packages to a project from **Packages** (the package icon above the files on a PC, or the project menu on a phone). Each package downloads once and then works offline. Databases work on Android too: SQLite with `Microsoft.Data.Sqlite`, and Entity Framework Core, with SQLite built into the app. Exported games carry their packages.
- Tests: write xUnit tests (`[Fact]`, `[Theory]`, `[InlineData]`, `Assert`) in any project and run them with **Test**. They run unchanged in Visual Studio later.
- An editor that helps as you type: suggestions, brackets and quotes that close themselves, the matching bracket marked, snippets (`for`, `prop`, `ctor` and more), parameter hints inside a call's brackets, and quick fixes on problems, such as adding a missing `using` or fixing a misspelt name.
- What a name is: rest the mouse on it on a PC, or tap the info key on a phone, to see what kind of thing it is, how it's written, where it's declared and its `///` summary.
- Find and replace, search across the whole project, Go to definition (F12 or Ctrl+click) and Go to line.
- Tidy my code (Shift+Alt+F, the tidy key on a phone, or the menu): indents, spaces and braces laid out the way Visual Studio does, as one change Undo takes back.
- A debugger: tap a line number (or press F9) for a breakpoint, and Run stops there. See every variable's value, then continue, step over, step into or step out, as in Visual Studio.
- Rename everywhere (F2, or **Rename everywhere** in the menu): a variable, method or class changes wherever it's used, in every file, with overrides and constructors kept in step. A new name that would clash, or quietly change what the code means, is refused.
- On Windows, **Export as a Windows game** builds a folder and a zip with `YourGame.exe` that runs on any Windows PC, with nothing to install. It opens a window that shows the game exactly as Sharpen does, pages and tips included. **Export as a console game** makes a much smaller download that runs in a console and shows pages as numbered menus.
- Every compiler error and crash explained in plain English, with a fix and a link to the lesson that teaches it.
- Copy a program's output, and see its exit code.
- Sync with GitHub between your phone and PC.
- Settings: text size for the whole app, the editor's code size, a one-file backup of every project and all progress (save it to Drive, restore it on a new phone), and a course reset.

**Learn**
- The full course map: 15 Parts, 151 units, 1,207 lessons, a 21-stage capstone that builds Emberfall (a big single-player text RPG, made in Unity for PC) and 6 electives, about 4,424 hours. Parts 1 to 4 teach C# on your phone; from Part 5 the game is built in Unity, with Unity's way of working practised on your phone in Sharpen Engine first. The systems follow the design bible summarised in [docs/EMBERFALL_DESIGN.md](docs/EMBERFALL_DESIGN.md). See [docs/curriculum.md](docs/curriculum.md).
- Bookmarks and your own notes on any lesson, all gathered under Learn, Notes, and synced with your progress.
- A daily goal and a streak on Home: exercises passed and cards reviewed both count. On a phone, a reminder can come at a time you pick, with the cards waiting to be reviewed.
- Every lesson has eight steps: concept, under the hood, worked examples, predict, practice, debug drill, quick check and recap.
- Practice exercises in Core, Stretch and Challenge tiers, checked automatically by running your code.
- A spaced-repetition review deck built from each lesson's recap cards.
- Search every lesson by topic.
- Units 1.1 and 1.2 and lessons 1.3.1 to 1.3.5 are written so far. New lessons are written and tested automatically every 3 hours, in course order, and arrive as app updates.

## How it's built

| Project | What it holds |
| --- | --- |
| `src/Sharpen.Core` | Everything that isn't UI: the compiler service, program runner, error explanations, projects, curriculum, lessons, progress and review scheduling. Plain .NET 10, fully unit tested. |
| `src/Sharpen.App` | The Android and Windows app: .NET MAUI hosting a Blazor UI. The editor's typing and highlighting run in `wwwroot/js/editor.js` for speed. |
| `tests/Sharpen.Core.Tests` | xUnit tests, including running every exercise solution and debug drill. |

Key design points:

- **Compiling on the phone.** User code is compiled against .NET reference assemblies embedded in the app (`Basic.Reference.Assemblies.Net100`), so it works offline.
- **Running safely.** Programs run one at a time on their own thread, with the console redirected into the app. Before running, a syntax rewriter adds a stop check to every loop body, and a semantic one points the parts of `Console` that need a terminal (colours, the cursor, keys) at Sharpen's own console. Neither changes your code or its line numbers.
- **Exporting.** The Windows app carries its own .NET runtime, so an exported game carries the same one, with the .NET launcher (`apphost.exe`) renamed after it.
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
