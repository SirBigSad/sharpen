namespace Sharpen.Core.Compilation;

/// <summary>A named piece of C# source code to compile, such as <c>Program.cs</c>.</summary>
public sealed record SourceFile(string Name, string Text);
