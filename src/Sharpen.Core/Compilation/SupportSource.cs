namespace Sharpen.Core.Compilation;

/// <summary>
/// Extra source compiled alongside every program: the same implicit usings a new .NET console app has,
/// and the guard that lets the Stop button end loops that would otherwise run forever.
/// </summary>
internal static class SupportSource
{
    public const string FileName = "Sharpen.Support.g.cs";

    public const string GuardTypeName = "__SharpenGuard";

    public const string StopFieldName = "StopRequested";

    public const string Text = """
        global using global::System;
        global using global::System.Collections.Generic;
        global using global::System.IO;
        global using global::System.Linq;
        global using global::System.Net.Http;
        global using global::System.Threading;
        global using global::System.Threading.Tasks;

        internal static class __SharpenGuard
        {
            internal static volatile bool StopRequested;

            internal static void Tick()
            {
                if (StopRequested)
                {
                    throw new global::System.OperationCanceledException("The program was stopped.");
                }
            }
        }
        """;
}
