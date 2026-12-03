namespace Sharpen.Core.Compilation;

/// <summary>
/// The debugger's half inside a program, compiled in only when it runs with breakpoints. Before every statement,
/// <see cref="DebugRewriter"/> asks whether to stop there, and if so hands over the variables, which waits until
/// the learner steps on (see ProgramHooks and Execution/DebugSession).
/// </summary>
internal static class DebugSource
{
    public const string FileName = "Sharpen.Debug.g.cs";

    public const string HostTypeName = "__SharpenDebug";

    /// <summary>Asked before each statement, by its debug point's id: whether to stop there.</summary>
    public const string StopperField = "Stopper";

    /// <summary>Given the variables at a stop, and returns when the learner steps on.</summary>
    public const string StoppedField = "Stopped";

    public const string Text = """
        internal static class __SharpenDebug
        {
            internal static global::System.Func<int, bool>? Stopper;
            internal static global::System.Action<int, object?[]>? Stopped;

            internal static bool ShouldStop(int point) => Stopper?.Invoke(point) == true;

            internal static void Stop(int point, object?[] values) => Stopped?.Invoke(point, values);
        }
        """;
}
