using System.Diagnostics;
using System.Reflection;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

/// <summary>
/// The call stack at a stop, as the learner wrote it: each of the program's own methods that's running, newest first,
/// with the line it has reached. Sharpen's code, .NET's and the code compiled into every program are left out, and
/// methods go by the names in the code (Hero.Attack, Roll, a lambda in Main), never the ones the compiler makes up.
/// </summary>
internal static class CallStack
{
    private const string TopLevelMain = "<Main>$";

    /// <summary>Read on the program's thread, at the stop at <paramref name="where"/>, which is the newest frame.</summary>
    public static IReadOnlyList<DebugFrame> Read(DebugLines lines, DebugPoint where)
    {
        var frames = new List<DebugFrame>();
        foreach (var frame in new StackTrace(fNeedFileInfo: false).GetFrames())
        {
            if (frame.GetMethod() is { } method
                && IsTheProgram(method)
                && lines.At(method.MetadataToken, frame.GetILOffset()) is { } at
                && !SupportSource.IsSupportFile(at.FileName))
            {
                frames.Add(new DebugFrame(NameOf(method), at.FileName, at.Line));
            }
        }

        // The newest frame is where it stopped, whatever an instruction's offset says.
        if (frames.Count > 0)
        {
            frames[0] = frames[0] with { FileName = where.FileName, Line = where.Line };
        }

        return frames;
    }

    /// <summary>The name a method has in the learner's code.</summary>
    public static string NameOf(MethodBase method)
    {
        ArgumentNullException.ThrowIfNull(method);
        var type = method.DeclaringType;
        var name = method.Name;

        // An iterator's or async method's body is MoveNext in a class the compiler makes for it, like <Walk>d__3.
        if (name == "MoveNext" && type is { DeclaringType: not null } && Inside(type.Name) is { } stateMachine)
        {
            name = stateMachine;
            type = type.DeclaringType;
        }

        // Lambdas and the variables they capture live in classes like <>c and <>c__DisplayClass0_0, inside the real one.
        while (type is { DeclaringType: { } outer } && IsMadeUp(type.Name))
        {
            type = outer;
        }

        // A local function is <Main>g__Roll|0_0, or <<Main>$>g__Roll|0_0 in top-level statements.
        if (Between(name, "g__", "|") is { } local)
        {
            return local;
        }

        // A lambda is <Main>b__0_0, named after the method it's written in.
        if (name.Contains("b__", StringComparison.Ordinal) && Inside(name) is { } owner)
        {
            return $"lambda in {MemberName(type, owner)}";
        }

        return MemberName(type, name);
    }

    private static bool IsTheProgram(MethodBase method) =>
        method.Module.Assembly.GetName().Name == CompilationFactory.AssemblyName;

    private static string MemberName(Type? type, string name)
    {
        if (name == TopLevelMain)
        {
            return "top-level statements";
        }

        var owner = type is null ? string.Empty : TypeName(type);
        var member = name switch
        {
            ".ctor" => null,
            ".cctor" => "static constructor",
            _ when name.StartsWith("get_", StringComparison.Ordinal) || name.StartsWith("set_", StringComparison.Ordinal) => name[4..],
            _ when name.StartsWith("add_", StringComparison.Ordinal) => name[4..],
            _ when name.StartsWith("remove_", StringComparison.Ordinal) => name[7..],
            _ when name.StartsWith("op_", StringComparison.Ordinal) => "operator " + OperatorSymbol(name[3..]),
            _ => name,
        };
        return member switch
        {
            null => $"new {owner}",
            _ when owner.Length == 0 => member,
            _ => $"{owner}.{member}",
        };
    }

    // A type as it's written: nested ones after the type they're in, and no `1 on a generic one.
    private static string TypeName(Type type)
    {
        var name = type.Name.Split('`')[0];
        return type.DeclaringType is { } outer && !IsMadeUp(outer.Name) ? $"{TypeName(outer)}.{name}" : name;
    }

    private static string OperatorSymbol(string name) => name switch
    {
        "Addition" or "UnaryPlus" => "+",
        "Subtraction" or "UnaryNegation" => "-",
        "Multiply" => "*",
        "Division" => "/",
        "Modulus" => "%",
        "Equality" => "==",
        "Inequality" => "!=",
        "LessThan" => "<",
        "GreaterThan" => ">",
        "LessThanOrEqual" => "<=",
        "GreaterThanOrEqual" => ">=",
        "LogicalNot" => "!",
        "Increment" => "++",
        "Decrement" => "--",
        "Implicit" => "implicit",
        "Explicit" => "explicit",
        _ => name,
    };

    private static bool IsMadeUp(string name) => name.StartsWith('<');

    // What's inside the first <...>, counting nested ones: Walk in <Walk>d__3, and <Main>$ in <<Main>$>b__0_0.
    private static string? Inside(string name)
    {
        if (!name.StartsWith('<'))
        {
            return null;
        }

        var depth = 0;
        for (var i = 0; i < name.Length; i++)
        {
            depth += name[i] switch { '<' => 1, '>' => -1, _ => 0 };
            if (depth == 0)
            {
                return name[1..i];
            }
        }

        return null;
    }

    private static string? Between(string text, string start, string end)
    {
        var from = text.IndexOf(start, StringComparison.Ordinal);
        if (from < 0)
        {
            return null;
        }

        from += start.Length;
        var to = text.IndexOf(end, from, StringComparison.Ordinal);
        return to > from ? text[from..to] : null;
    }
}
