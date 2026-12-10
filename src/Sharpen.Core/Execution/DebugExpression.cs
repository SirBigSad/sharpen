using System.Globalization;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CSharp.RuntimeBinder;

namespace Sharpen.Core.Execution;

/// <summary>What a stop can see: its variables by name, the object its method belongs to, and the program's types.</summary>
internal sealed record DebugScope(IReadOnlyDictionary<string, object?> Variables, object? This, Assembly? Program);

/// <summary>A watch's or a condition's value, or, if it couldn't be worked out, why not.</summary>
internal sealed record DebugResult(object? Value, string? Error);

/// <summary>
/// Works out a watch or a breakpoint's condition at a stop, written as C#: variables, this and its fields and
/// properties (private ones too, as a debugger shows them), static members of a type, indexes, method calls, casts to
/// a built-in type, and C#'s operators with their usual rules. It reads the program's objects as they are, so nothing
/// is compiled; a method or property it calls runs for real, as it would in Visual Studio's watch window.
/// </summary>
public static class DebugExpression
{
    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    internal static DebugResult Evaluate(string text, DebugScope scope)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(scope);
        if (Parse(text) is not { } expression)
        {
            return new DebugResult(null, ProblemWith(text));
        }

        try
        {
            return new DebugResult(new Evaluator(scope).Value(expression), null);
        }
        catch (EvaluationException failure)
        {
            return new DebugResult(null, failure.Message);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var thrown = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            return new DebugResult(null, $"It threw {thrown.GetType().Name}: {thrown.Message}");
        }
    }

    /// <summary>Why the text can't be a watch or condition, or null when it reads as one.</summary>
    public static string? ProblemWith(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(text))
        {
            return "Write something to work out, such as gold > 100.";
        }

        return SyntaxFactory.ParseExpression(text).GetDiagnostics().FirstOrDefault() is { } error
            ? $"That isn't C# the debugger can read: {error.GetMessage(CultureInfo.InvariantCulture)}."
            : null;
    }

    private static ExpressionSyntax? Parse(string text) => ProblemWith(text) is null ? SyntaxFactory.ParseExpression(text) : null;

    /// <summary>A problem with the expression itself, as opposed to an exception the program threw.</summary>
    private sealed class EvaluationException(string message) : Exception(message);

    /// <summary>A type named in an expression, before a dot: Math in Math.Max, or Rules in Rules.MaxLevel.</summary>
    private sealed record TypeName(Type Type);

    private sealed class Evaluator(DebugScope scope)
    {
        // The value a ?. found to be there, for the member or index after it.
        private object? _bound;

        public object? Value(ExpressionSyntax expression) => Evaluate(expression) switch
        {
            TypeName type => throw new EvaluationException($"{NameOf(type.Type)} is a type. Write {NameOf(type.Type)}.Something to read from it."),
            var value => value,
        };

        private object? Evaluate(ExpressionSyntax expression) => expression switch
        {
            ParenthesizedExpressionSyntax parenthesized => Value(parenthesized.Expression),
            LiteralExpressionSyntax literal => literal.Token.Value,
            ThisExpressionSyntax => scope.This ?? throw new EvaluationException("There's no this here: the code is in a static method."),
            IdentifierNameSyntax identifier => Name(identifier.Identifier.ValueText),
            PredefinedTypeSyntax predefined => new TypeName(BuiltIn(predefined.Keyword.ValueText)),
            MemberAccessExpressionSyntax access => Member(Evaluate(access.Expression), access.Name.Identifier.ValueText, access.Expression),
            ConditionalAccessExpressionSyntax conditional => Conditional(conditional),
            MemberBindingExpressionSyntax binding => Member(_bound, binding.Name.Identifier.ValueText, binding),
            ElementAccessExpressionSyntax element => Index(Value(element.Expression), Arguments(element.ArgumentList.Arguments)),
            ElementBindingExpressionSyntax binding => Index(_bound, Arguments(binding.ArgumentList.Arguments)),
            InvocationExpressionSyntax invocation => Invoke(invocation),
            PrefixUnaryExpressionSyntax unary => Unary(unary),
            BinaryExpressionSyntax binary => Binary(binary),
            ConditionalExpressionSyntax choice => Truth(choice.Condition) ? Value(choice.WhenTrue) : Value(choice.WhenFalse),
            CastExpressionSyntax { Type: PredefinedTypeSyntax type } cast => Cast(Value(cast.Expression), type.Keyword.ValueText),
            AssignmentExpressionSyntax or PostfixUnaryExpressionSyntax => throw new EvaluationException("A watch can't change a variable."),
            _ => throw new EvaluationException(
                "A watch can use variables, fields, properties, indexes, method calls and operators, but not that. Try something simpler."),
        };

        // A variable, then a field or property of this, then a type in the program or in .NET's System namespace.
        private object? Name(string name)
        {
            if (scope.Variables.TryGetValue(name, out var value))
            {
                return value;
            }

            if (scope.This is { } self && TryRead(self.GetType(), self, name, out value))
            {
                return value;
            }

            return FindType(name) is { } type
                ? new TypeName(type)
                : throw new EvaluationException($"There's no variable called {name} here.");
        }

        private object? Member(object? target, string name, SyntaxNode before)
        {
            if (target is TypeName { Type: var type })
            {
                if (TryRead(type, null, name, out var value))
                {
                    return value;
                }

                return type.GetNestedType(name, BindingFlags.Public | BindingFlags.NonPublic) is { } nested
                    ? new TypeName(nested)
                    : throw new EvaluationException($"{NameOf(type)} has no static field or property called {name}.");
            }

            if (target is null)
            {
                throw new EvaluationException($"{before} is null, so it has no {name}.");
            }

            return TryRead(target.GetType(), target, name, out var read)
                ? read
                : throw new EvaluationException($"{NameOf(target.GetType())} has no field or property called {name}.{(HasMethod(target.GetType(), name) ? $" To call the method, write {name}()." : string.Empty)}");
        }

        private object? Conditional(ConditionalAccessExpressionSyntax conditional)
        {
            var target = Value(conditional.Expression);
            if (target is null)
            {
                return null;
            }

            var outer = _bound;
            _bound = target;
            try
            {
                return Value(conditional.WhenNotNull);
            }
            finally
            {
                _bound = outer;
            }
        }

        private object?[] Arguments(SeparatedSyntaxList<ArgumentSyntax> arguments) =>
            [.. arguments.Select(argument => argument.RefKindKeyword.IsKind(SyntaxKind.None) && argument.NameColon is null
                ? Value(argument.Expression)
                : throw new EvaluationException("A watch can't pass ref, out or named arguments."))];

        private static object? Index(object? target, object?[] arguments)
        {
            switch (target)
            {
                case null:
                    throw new EvaluationException("That's null, so it can't be indexed.");
                case TypeName type:
                    throw new EvaluationException($"{NameOf(type.Type)} is a type, so it can't be indexed.");
                case Array array:
                    long[] indices = [.. arguments.Select(argument => (long)ConvertTo(argument, typeof(long))!)];
                    return array.GetValue(indices);
                case string text when arguments is [var at]:
                    return text[(int)ConvertTo(at, typeof(int))!];
            }

            var indexers = Hierarchy(target.GetType())
                .SelectMany(type => type.GetProperties(Members | BindingFlags.Instance))
                .Where(property => property.GetMethod is not null)
                .Select(property => (Member: property, Parameters: property.GetIndexParameters()));
            return Best(indexers, arguments) is { } found
                ? found.Member.GetValue(target, found.Arguments)
                : throw new EvaluationException($"{NameOf(target.GetType())} can't be indexed with that.");
        }

        private object? Invoke(InvocationExpressionSyntax invocation)
        {
            var arguments = Arguments(invocation.ArgumentList.Arguments);
            var (target, name) = invocation.Expression switch
            {
                MemberAccessExpressionSyntax access => (Evaluate(access.Expression), access.Name.Identifier.ValueText),
                MemberBindingExpressionSyntax binding => (_bound, binding.Name.Identifier.ValueText),
                IdentifierNameSyntax identifier when scope.This is { } self => (self, identifier.Identifier.ValueText),
                _ => throw new EvaluationException("A watch can call a method on an object or a type, such as hero.IsAlive() or Math.Max(a, b)."),
            };
            var (type, instance) = target switch
            {
                null => throw new EvaluationException($"{invocation.Expression} is called on something that's null."),
                TypeName named => (named.Type, (object?)null),
                _ => (target.GetType(), target),
            };

            var flags = Members | (instance is null ? BindingFlags.Static : BindingFlags.Instance | BindingFlags.Static);
            var methods = Hierarchy(type)
                .SelectMany(level => level.GetMethods(flags))
                .Where(method => method.Name == name && !method.ContainsGenericParameters)
                .Select(method => (Member: method, Parameters: method.GetParameters()));
            return Best(methods, arguments) is { } found
                ? found.Member.Invoke(found.Member.IsStatic ? null : instance, found.Arguments)
                : throw new EvaluationException($"{NameOf(type)} has no method {name} that takes {Plural(arguments.Length)} like those. A watch can't use extension methods, such as LINQ's.");
        }

        private object? Unary(PrefixUnaryExpressionSyntax unary)
        {
            dynamic? operand = Value(unary.Operand);
            return Operate(() => unary.Kind() switch
            {
                SyntaxKind.LogicalNotExpression => !operand,
                SyntaxKind.UnaryMinusExpression => -operand,
                SyntaxKind.UnaryPlusExpression => +operand,
                SyntaxKind.BitwiseNotExpression => ~operand,
                _ => throw new EvaluationException("A watch can't change a variable, so ++ and -- aren't allowed."),
            });
        }

        private object? Binary(BinaryExpressionSyntax binary)
        {
            switch (binary.Kind())
            {
                case SyntaxKind.LogicalAndExpression:
                    return Truth(binary.Left) && Truth(binary.Right);
                case SyntaxKind.LogicalOrExpression:
                    return Truth(binary.Left) || Truth(binary.Right);
                case SyntaxKind.CoalesceExpression:
                    return Value(binary.Left) ?? Value(binary.Right);
            }

            dynamic? left = Value(binary.Left);
            dynamic? right = Value(binary.Right);
            return Operate(() => binary.Kind() switch
            {
                SyntaxKind.AddExpression => left + right,
                SyntaxKind.SubtractExpression => left - right,
                SyntaxKind.MultiplyExpression => left * right,
                SyntaxKind.DivideExpression => left / right,
                SyntaxKind.ModuloExpression => left % right,
                SyntaxKind.EqualsExpression => left == right,
                SyntaxKind.NotEqualsExpression => left != right,
                SyntaxKind.LessThanExpression => left < right,
                SyntaxKind.LessThanOrEqualExpression => left <= right,
                SyntaxKind.GreaterThanExpression => left > right,
                SyntaxKind.GreaterThanOrEqualExpression => left >= right,
                SyntaxKind.BitwiseAndExpression => left & right,
                SyntaxKind.BitwiseOrExpression => left | right,
                SyntaxKind.ExclusiveOrExpression => left ^ right,
                SyntaxKind.LeftShiftExpression => left << right,
                SyntaxKind.RightShiftExpression => left >> right,
                _ => throw new EvaluationException($"A watch can't use {binary.OperatorToken.Text}."),
            });
        }

        private bool Truth(ExpressionSyntax expression) => Value(expression) switch
        {
            bool truth => truth,
            var other => throw new EvaluationException($"{expression} gives {ValueText.Describe(other)}, which isn't true or false."),
        };

        // C#'s own rules for an operator, the ones the program itself would follow, user-defined operators included.
        private static object? Operate(Func<dynamic?> operation)
        {
            try
            {
                return operation();
            }
            catch (RuntimeBinderException problem)
            {
                throw new EvaluationException(problem.Message + ".");
            }
        }

        private static object? Cast(object? value, string keyword)
        {
            dynamic? operand = value;
            return Operate(() => keyword switch
            {
                "int" => (int)operand!,
                "long" => (long)operand!,
                "short" => (short)operand!,
                "byte" => (byte)operand!,
                "double" => (double)operand!,
                "float" => (float)operand!,
                "decimal" => (decimal)operand!,
                "char" => (char)operand!,
                "bool" => (bool)operand!,
                "string" => (string?)operand,
                "object" => (object?)operand,
                _ => throw new EvaluationException($"A watch can't cast to {keyword}."),
            });
        }

        private Type? FindType(string name) =>
            scope.Program?.GetTypes().FirstOrDefault(type => type.Name == name && type.DeclaringType is null && !type.Name.StartsWith('<'))
            ?? typeof(object).Assembly.GetType($"System.{name}");

        private static Type BuiltIn(string keyword) => keyword switch
        {
            "int" => typeof(int),
            "long" => typeof(long),
            "short" => typeof(short),
            "byte" => typeof(byte),
            "double" => typeof(double),
            "float" => typeof(float),
            "decimal" => typeof(decimal),
            "char" => typeof(char),
            "bool" => typeof(bool),
            "string" => typeof(string),
            _ => throw new EvaluationException($"A watch can't use {keyword} there."),
        };
    }

    // A field or property by name, the type's own first and then its base types', private ones included.
    private static bool TryRead(Type type, object? target, string name, out object? value)
    {
        var flags = Members | (target is null ? BindingFlags.Static : BindingFlags.Instance | BindingFlags.Static);
        foreach (var level in Hierarchy(type))
        {
            if (level.GetProperty(name, flags) is { } property && property.GetIndexParameters().Length == 0 && property.GetMethod is not null)
            {
                value = property.GetValue(property.GetMethod.IsStatic ? null : target);
                return true;
            }

            if (level.GetField(name, flags) is { } field)
            {
                value = field.GetValue(field.IsStatic ? null : target);
                return true;
            }
        }

        value = null;
        return false;
    }

    private static bool HasMethod(Type type, string name) =>
        Hierarchy(type).Any(level => level.GetMethods(Members | BindingFlags.Instance | BindingFlags.Static).Any(m => m.Name == name));

    private static IEnumerable<Type> Hierarchy(Type type)
    {
        for (var level = type; level is not null; level = level.BaseType)
        {
            yield return level;
        }
    }

    // The method or indexer C# would most likely pick: of those the arguments can be passed to, the one that needs the
    // fewest conversions, so Math.Max(3, 5) is the int one.
    private static (T Member, object?[] Arguments)? Best<T>(IEnumerable<(T Member, ParameterInfo[] Parameters)> candidates, object?[] arguments)
    {
        (T Member, object?[] Arguments)? best = null;
        var fewest = int.MaxValue;
        foreach (var (member, parameters) in candidates)
        {
            if (parameters.Length != arguments.Length)
            {
                continue;
            }

            var converted = new object?[arguments.Length];
            var conversions = 0;
            var fits = true;
            for (var i = 0; i < arguments.Length && fits; i++)
            {
                fits = TryConvert(arguments[i], parameters[i].ParameterType, out converted[i], out var changed);
                conversions += changed ? 1 : 0;
            }

            if (fits && conversions < fewest)
            {
                best = (member, converted);
                fewest = conversions;
            }
        }

        return best;
    }

    // As C# would pass it: as it is if it fits, or a number turned into a bigger kind of number, as int goes to long.
    private static bool TryConvert(object? value, Type wanted, out object? converted, out bool changed)
    {
        converted = value;
        changed = false;
        if (value is null)
        {
            return !wanted.IsValueType || Nullable.GetUnderlyingType(wanted) is not null;
        }

        if (wanted.IsInstanceOfType(value))
        {
            return true;
        }

        var target = Nullable.GetUnderlyingType(wanted) ?? wanted;
        if (!Widens(Type.GetTypeCode(value.GetType()), Type.GetTypeCode(target)))
        {
            return false;
        }

        converted = System.Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
        changed = true;
        return true;
    }

    private static object? ConvertTo(object? value, Type wanted) =>
        TryConvert(value, wanted, out var converted, out _) ? converted : throw new EvaluationException("An index must be a whole number.");

    // C#'s implicit numeric conversions: the ones that never lose a whole number's value.
    private static bool Widens(TypeCode from, TypeCode to) => from switch
    {
        TypeCode.SByte => to is TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.Byte => to is TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64
            or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.Int16 => to is TypeCode.Int32 or TypeCode.Int64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.UInt16 or TypeCode.Char => to is TypeCode.Int32 or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64
            or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.Int32 => to is TypeCode.Int64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.UInt32 => to is TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.Int64 or TypeCode.UInt64 => to is TypeCode.Single or TypeCode.Double or TypeCode.Decimal,
        TypeCode.Single => to is TypeCode.Double,
        _ => false,
    };

    private static string Plural(int count) => count == 1 ? "1 argument" : $"{count} arguments";

    // A type as the learner knows it: List rather than List`1.
    private static string NameOf(Type type) => type.Name.Split('`')[0];
}
