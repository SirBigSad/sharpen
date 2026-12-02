using Sharpen.Core.Projects;

namespace Sharpen.App.Services;

/// <summary>How the code editor treats a file: C# gets colours and suggestions, JSON gets colours, the rest is plain text.</summary>
public static class EditorLanguage
{
    public const string CSharp = "csharp";
    public const string Json = "json";
    public const string Text = "text";

    public static string For(string fileName) =>
        ProjectFiles.IsCode(fileName) ? CSharp
        : fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? Json
        : Text;
}
