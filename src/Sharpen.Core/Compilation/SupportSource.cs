namespace Sharpen.Core.Compilation;

/// <summary>
/// Extra source compiled alongside every program: the same implicit usings a new .NET console app has, the guard
/// that lets the Stop button end loops that would otherwise run forever, and Sharpen's console, which stands in
/// for the parts of System.Console that only a real terminal has.
/// </summary>
internal static class SupportSource
{
    public const string FileName = "Sharpen.Support.g.cs";

    /// <summary>
    /// Whether a file is code Sharpen adds to programs (this, <see cref="TestingSource"/>, <see cref="PagesSource"/>,
    /// <see cref="EngineSource"/> or <see cref="DebugSource"/>), not the learner's.
    /// </summary>
    public static bool IsSupportFile(string? path) =>
        path is FileName or TestingSource.FileName or TestingSource.EntryPointFileName or NUnitSource.FileName or PagesSource.FileName
            or EngineSource.FileName or EngineUiSource.FileName or DebugSource.FileName or MapsSource.FileName or MapsSource.PagesFileName;

    public const string GuardTypeName = "__SharpenGuard";

    public const string StopFieldName = "StopRequested";

    public const string ConsoleTypeName = "__SharpenConsole";

    // The hooks Sharpen's console calls, which ConsoleBridge connects to the program's RunSession.
    public const string ColorsChangedHook = "ColorsChanged";
    public const string ScreenClearedHook = "ScreenCleared";
    public const string KeyReaderHook = "KeyReader";
    public const string KeyCheckerHook = "KeyChecker";
    public const string CursorReaderHook = "CursorReader";
    public const string CursorMoverHook = "CursorMover";
    public const string WindowSizeReaderHook = "WindowSizeReader";
    public const string TitleChangedHook = "TitleChanged";
    public const string BeeperHook = "Beeper";

    /// <summary>
    /// The System.Console members that programs reach through Sharpen's console instead (see ConsoleRedirectRewriter).
    /// Each has exactly the same signature there, so any code that uses them compiles unchanged.
    /// </summary>
    public static readonly IReadOnlySet<string> RedirectedConsoleMembers = new HashSet<string>(StringComparer.Ordinal)
    {
        "ForegroundColor", "BackgroundColor", "ResetColor", "Clear",
        "ReadKey", "KeyAvailable",
        "CursorLeft", "CursorTop", "SetCursorPosition", "GetCursorPosition", "CursorVisible",
        "WindowWidth", "WindowHeight", "BufferWidth", "BufferHeight", "SetWindowSize", "SetBufferSize",
        "Title", "Beep", "OutputEncoding", "InputEncoding",
    };

    public static readonly string Text = $$"""
        global using global::System;
        global using global::System.Collections.Generic;
        global using global::System.IO;
        global using global::System.Linq;
        global using global::System.Net.Http;
        global using global::System.Threading;
        global using global::System.Threading.Tasks;

        internal static class {{GuardTypeName}}
        {
            internal static volatile bool {{StopFieldName}};

            internal static void Tick()
            {
                if ({{StopFieldName}})
                {
                    throw new global::System.OperationCanceledException("The program was stopped.");
                }
            }
        }

        internal static class {{ConsoleTypeName}}
        {
            // Connected to the app when the program starts. Until then they behave like a quiet 80 by 25 console.
            internal static global::System.Action<global::System.ConsoleColor, global::System.ConsoleColor> {{ColorsChangedHook}} = static (_, _) => { };
            internal static global::System.Action<global::System.ConsoleColor> {{ScreenClearedHook}} = static _ => { };
            internal static global::System.Func<bool, global::System.ConsoleKeyInfo> {{KeyReaderHook}} = static _ => throw new global::System.InvalidOperationException("There is no keyboard to read from.");
            internal static global::System.Func<bool> {{KeyCheckerHook}} = static () => false;
            internal static global::System.Func<(int Left, int Top)> {{CursorReaderHook}} = static () => (0, 0);
            internal static global::System.Action<int, int> {{CursorMoverHook}} = static (_, _) => { };
            internal static global::System.Func<(int Width, int Height)> {{WindowSizeReaderHook}} = static () => (80, 25);
            internal static global::System.Action<string> {{TitleChangedHook}} = static _ => { };
            internal static global::System.Action<int, int> {{BeeperHook}} = static (_, _) => { };

            private static global::System.ConsoleColor s_foreground = global::System.ConsoleColor.Gray;
            private static global::System.ConsoleColor s_background = global::System.ConsoleColor.Black;
            private static string s_title = string.Empty;
            private static bool s_cursorVisible = true;
            private static global::System.Text.Encoding s_outputEncoding = global::System.Text.Encoding.UTF8;
            private static global::System.Text.Encoding s_inputEncoding = global::System.Text.Encoding.UTF8;

            public static global::System.ConsoleColor ForegroundColor
            {
                get => s_foreground;
                set
                {
                    s_foreground = value;
                    {{ColorsChangedHook}}(s_foreground, s_background);
                }
            }

            public static global::System.ConsoleColor BackgroundColor
            {
                get => s_background;
                set
                {
                    s_background = value;
                    {{ColorsChangedHook}}(s_foreground, s_background);
                }
            }

            public static void ResetColor()
            {
                s_foreground = global::System.ConsoleColor.Gray;
                s_background = global::System.ConsoleColor.Black;
                {{ColorsChangedHook}}(s_foreground, s_background);
            }

            public static void Clear() => {{ScreenClearedHook}}(s_background);

            public static global::System.ConsoleKeyInfo ReadKey() => {{KeyReaderHook}}(false);

            public static global::System.ConsoleKeyInfo ReadKey(bool intercept) => {{KeyReaderHook}}(intercept);

            public static bool KeyAvailable => {{KeyCheckerHook}}();

            public static int CursorLeft
            {
                get => {{CursorReaderHook}}().Left;
                set => {{CursorMoverHook}}(value, {{CursorReaderHook}}().Top);
            }

            public static int CursorTop
            {
                get => {{CursorReaderHook}}().Top;
                set => {{CursorMoverHook}}({{CursorReaderHook}}().Left, value);
            }

            public static void SetCursorPosition(int left, int top) => {{CursorMoverHook}}(left, top);

            public static (int Left, int Top) GetCursorPosition() => {{CursorReaderHook}}();

            public static bool CursorVisible
            {
                get => s_cursorVisible;
                set => s_cursorVisible = value;
            }

            // The size of the app's console in characters. It can't be changed from code, so setting it does nothing.
            public static int WindowWidth
            {
                get => {{WindowSizeReaderHook}}().Width;
                set { }
            }

            public static int WindowHeight
            {
                get => {{WindowSizeReaderHook}}().Height;
                set { }
            }

            public static int BufferWidth
            {
                get => {{WindowSizeReaderHook}}().Width;
                set { }
            }

            public static int BufferHeight
            {
                get => {{WindowSizeReaderHook}}().Height;
                set { }
            }

            public static void SetWindowSize(int width, int height)
            {
            }

            public static void SetBufferSize(int width, int height)
            {
            }

            public static string Title
            {
                get => s_title;
                set
                {
                    s_title = value ?? throw new global::System.ArgumentNullException(nameof(value));
                    {{TitleChangedHook}}(s_title);
                }
            }

            public static void Beep() => Beep(800, 200);

            public static void Beep(int frequency, int duration)
            {
                {{BeeperHook}}(frequency, duration);
                global::System.Threading.Thread.Sleep(duration);
            }

            public static global::System.Text.Encoding OutputEncoding
            {
                get => s_outputEncoding;
                set => s_outputEncoding = value ?? throw new global::System.ArgumentNullException(nameof(value));
            }

            public static global::System.Text.Encoding InputEncoding
            {
                get => s_inputEncoding;
                set => s_inputEncoding = value ?? throw new global::System.ArgumentNullException(nameof(value));
            }
        }
        """;
}
