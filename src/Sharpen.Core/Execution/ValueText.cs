using System.Collections;
using System.Globalization;
using System.Reflection;

namespace Sharpen.Core.Execution;

/// <summary>
/// A program's values as the debugger shows them: text in quotes, numbers as C# writes them, a list by its first few
/// items, and an object by its own ToString or, if it hasn't one, its fields.
/// </summary>
internal static class ValueText
{
    private const int MaxLength = 120;
    private const int MaxItems = 5;
    private const int MaxDepth = 2;
    private const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static string Describe(object? value) => Describe(value, depth: 0);

    /// <summary>An object's fields, by the names the learner wrote: an auto-property's hidden field by the property's name.</summary>
    public static IEnumerable<(string Name, string Value)> Fields(object target) =>
        FieldsOf(target.GetType()).Select(field => (NameOf(field), Describe(field.GetValue(target), depth: 1)));

    private static string Describe(object? value, int depth)
    {
        try
        {
            var text = value switch
            {
                null => "null",
                string words => Quote(words, '"'),
                char letter => Quote(letter.ToString(), '\''),
                bool flag => flag ? "true" : "false",
                Enum choice => $"{choice.GetType().Name}.{choice}",
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ when HasOwnToString(value.GetType()) => value.ToString() ?? string.Empty,
                IEnumerable items => depth < MaxDepth ? Items(items, depth) : "[…]",
                _ => depth < MaxDepth ? Summary(value, depth) : $"{value.GetType().Name} {{…}}",
            };
            return text.Length <= MaxLength ? text : text[..(MaxLength - 1)] + "…";
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return $"({exception.GetType().Name} when read)";
        }
    }

    private static string Items(IEnumerable items, int depth)
    {
        var all = items.Cast<object?>().ToList();
        var shown = string.Join(", ", all.Take(MaxItems).Select(item => Describe(item, depth + 1)));
        return all.Count > MaxItems ? $"[{shown}, … {all.Count} in all]" : $"[{shown}]";
    }

    // An object with no ToString of its own, by its first few fields.
    private static string Summary(object value, int depth)
    {
        var fields = FieldsOf(value.GetType()).Take(MaxItems).Select(field => $"{NameOf(field)} = {Describe(field.GetValue(value), depth + 1)}");
        return $"{value.GetType().Name} {{ {string.Join(", ", fields)} }}";
    }

    private static IEnumerable<FieldInfo> FieldsOf(Type type) =>
        type.GetFields(InstanceFields).Where(field => !field.FieldType.IsByRefLike && (!field.Name.StartsWith('<') || field.Name.EndsWith(">k__BackingField", StringComparison.Ordinal)));

    private static string NameOf(FieldInfo field) =>
        field.Name.StartsWith('<') ? field.Name[1..field.Name.IndexOf('>', StringComparison.Ordinal)] : field.Name;

    // Records, tuples and classes that write themselves out are shown that way.
    private static bool HasOwnToString(Type type) =>
        type.GetMethod(nameof(ToString), Type.EmptyTypes)?.DeclaringType is { } declaring
        && declaring != typeof(object) && declaring != typeof(ValueType);

    private static string Quote(string text, char mark) =>
        mark + text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal).Replace("\r", "\\r", StringComparison.Ordinal) + mark;
}
