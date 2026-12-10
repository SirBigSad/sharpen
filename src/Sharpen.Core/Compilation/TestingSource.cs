using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Compilation;

/// <summary>
/// The part of xUnit that learners write tests with, compiled into every program: [Fact], [Theory], [InlineData]
/// and Assert, with the same names and signatures, so tests written here run unchanged in Visual Studio later.
/// Sharpen finds and runs the tests itself (see TestDiscovery and TestHarness).
/// </summary>
internal static class TestingSource
{
    public const string FileName = "Sharpen.Testing.g.cs";

    /// <summary>The exception a failed assertion throws. Its message is the plain description of what went wrong.</summary>
    public const string FailureTypeName = "Xunit.Sdk.XunitException";

    public const string FactTypeName = "Xunit.FactAttribute";

    public const string InlineDataTypeName = "Xunit.InlineDataAttribute";

    /// <summary>
    /// An empty Main for a program that's only tests, as a test project is: without top-level statements or a Main of
    /// its own, C# would refuse to build it (CS5001). Run does nothing; Test runs the tests.
    /// </summary>
    public const string EntryPointFileName = "Sharpen.Testing.Main.g.cs";

    public const string EntryPointText = "internal static class __SharpenTestsOnly { private static void Main() { } }";

    public const string Text = """
        namespace Xunit.Sdk
        {
            /// <summary>Thrown when an assertion fails.</summary>
            public class XunitException : global::System.Exception
            {
                public XunitException(string message)
                    : base(message)
                {
                }
            }
        }

        namespace Xunit
        {
            // Inside the namespace, so a learner's own class called Exception or List can't get in the way.
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.Linq;
            using System.Threading.Tasks;
            using Xunit.Sdk;

            /// <summary>Marks a method as a test.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public class FactAttribute : Attribute
            {
                public string? DisplayName { get; set; }

                /// <summary>Set to a reason to skip the test.</summary>
                public string? Skip { get; set; }
            }

            /// <summary>Marks a method as a test that runs once for each [InlineData].</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public class TheoryAttribute : FactAttribute
            {
            }

            /// <summary>One set of arguments for a [Theory].</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
            public sealed class InlineDataAttribute : Attribute
            {
                public InlineDataAttribute(params object?[] data) => Data = data;

                public object?[] Data { get; }
            }

            public static class Assert
            {
                private const int ShownItems = 10;

                public static void Equal<T>(T expected, T actual)
                {
                    if (!Matches(expected, actual))
                    {
                        throw new XunitException($"Assert.Equal() failed\nExpected: {Show(expected)}\nActual:   {Show(actual)}");
                    }
                }

                public static void Equal<T>(IEnumerable<T>? expected, IEnumerable<T>? actual)
                {
                    if (!Matches(expected, actual))
                    {
                        throw new XunitException($"Assert.Equal() failed\nExpected: {Show(expected)}\nActual:   {Show(actual)}");
                    }
                }

                public static void Equal(double expected, double actual, int precision)
                {
                    if (Math.Round(expected, precision) != Math.Round(actual, precision))
                    {
                        throw new XunitException($"Assert.Equal() failed to {precision} decimal places\nExpected: {Show(expected)}\nActual:   {Show(actual)}");
                    }
                }

                public static void NotEqual<T>(T expected, T actual)
                {
                    if (Matches(expected, actual))
                    {
                        throw new XunitException($"Assert.NotEqual() failed\nBoth were: {Show(actual)}");
                    }
                }

                public static void True(bool condition) => True(condition, null);

                public static void True(bool condition, string? userMessage)
                {
                    if (!condition)
                    {
                        throw new XunitException(userMessage ?? "Assert.True() failed: it was false.");
                    }
                }

                public static void False(bool condition) => False(condition, null);

                public static void False(bool condition, string? userMessage)
                {
                    if (condition)
                    {
                        throw new XunitException(userMessage ?? "Assert.False() failed: it was true.");
                    }
                }

                public static void Null(object? @object)
                {
                    if (@object is not null)
                    {
                        throw new XunitException($"Assert.Null() failed\nIt was: {Show(@object)}");
                    }
                }

                public static void NotNull(object? @object)
                {
                    if (@object is null)
                    {
                        throw new XunitException("Assert.NotNull() failed: it was null.");
                    }
                }

                public static void Same(object? expected, object? actual)
                {
                    if (!ReferenceEquals(expected, actual))
                    {
                        throw new XunitException("Assert.Same() failed: they are different objects.");
                    }
                }

                public static void NotSame(object? expected, object? actual)
                {
                    if (ReferenceEquals(expected, actual))
                    {
                        throw new XunitException("Assert.NotSame() failed: they are the same object.");
                    }
                }

                public static void Empty(IEnumerable collection)
                {
                    var count = Count(collection);
                    if (count != 0)
                    {
                        throw new XunitException($"Assert.Empty() failed: it has {count} items\nItems: {Show(collection)}");
                    }
                }

                public static void NotEmpty(IEnumerable collection)
                {
                    if (Count(collection) == 0)
                    {
                        throw new XunitException("Assert.NotEmpty() failed: it's empty.");
                    }
                }

                public static T Single<T>(IEnumerable<T> collection)
                {
                    var items = collection.ToList();
                    if (items.Count != 1)
                    {
                        throw new XunitException($"Assert.Single() failed: it has {items.Count} items, not 1\nItems: {Show(items)}");
                    }

                    return items[0];
                }

                public static void Contains(string expectedSubstring, string? actualString)
                {
                    if (actualString is null || !actualString.Contains(expectedSubstring, StringComparison.Ordinal))
                    {
                        throw new XunitException($"Assert.Contains() failed\nLooked for: {Show(expectedSubstring)}\nIn:         {Show(actualString)}");
                    }
                }

                public static void DoesNotContain(string expectedSubstring, string? actualString)
                {
                    if (actualString is not null && actualString.Contains(expectedSubstring, StringComparison.Ordinal))
                    {
                        throw new XunitException($"Assert.DoesNotContain() failed\nFound: {Show(expectedSubstring)}\nIn:    {Show(actualString)}");
                    }
                }

                public static void Contains<T>(T expected, IEnumerable<T> collection)
                {
                    if (!collection.Any(item => Matches(expected, item)))
                    {
                        throw new XunitException($"Assert.Contains() failed\nLooked for: {Show(expected)}\nIn:         {Show(collection)}");
                    }
                }

                public static void DoesNotContain<T>(T expected, IEnumerable<T> collection)
                {
                    if (collection.Any(item => Matches(expected, item)))
                    {
                        throw new XunitException($"Assert.DoesNotContain() failed\nFound: {Show(expected)}\nIn:    {Show(collection)}");
                    }
                }

                public static void Contains<T>(IEnumerable<T> collection, Predicate<T> filter)
                {
                    if (!collection.Any(item => filter(item)))
                    {
                        throw new XunitException($"Assert.Contains() failed: nothing matched\nIn: {Show(collection)}");
                    }
                }

                public static void DoesNotContain<T>(IEnumerable<T> collection, Predicate<T> filter)
                {
                    if (collection.Any(item => filter(item)))
                    {
                        throw new XunitException($"Assert.DoesNotContain() failed: something matched\nIn: {Show(collection)}");
                    }
                }

                public static void All<T>(IEnumerable<T> collection, Action<T> action)
                {
                    var index = 0;
                    foreach (var item in collection)
                    {
                        try
                        {
                            action(item);
                        }
                        catch (XunitException failure)
                        {
                            throw new XunitException($"Assert.All() failed at item {index}, {Show(item)}\n{failure.Message}");
                        }

                        index++;
                    }
                }

                public static void StartsWith(string? expectedStartString, string? actualString)
                {
                    if (expectedStartString is null || actualString is null || !actualString.StartsWith(expectedStartString, StringComparison.Ordinal))
                    {
                        throw new XunitException($"Assert.StartsWith() failed\nExpected start: {Show(expectedStartString)}\nActual:         {Show(actualString)}");
                    }
                }

                public static void EndsWith(string? expectedEndString, string? actualString)
                {
                    if (expectedEndString is null || actualString is null || !actualString.EndsWith(expectedEndString, StringComparison.Ordinal))
                    {
                        throw new XunitException($"Assert.EndsWith() failed\nExpected end: {Show(expectedEndString)}\nActual:       {Show(actualString)}");
                    }
                }

                public static void InRange<T>(T actual, T low, T high)
                    where T : IComparable
                {
                    if (low.CompareTo(actual) > 0 || high.CompareTo(actual) < 0)
                    {
                        throw new XunitException($"Assert.InRange() failed\nRange:  {Show(low)} to {Show(high)}\nActual: {Show(actual)}");
                    }
                }

                public static T IsType<T>(object? @object)
                {
                    if (@object is null || @object.GetType() != typeof(T))
                    {
                        throw new XunitException($"Assert.IsType() failed\nExpected: {typeof(T).Name}\nActual:   {(@object is null ? "null" : @object.GetType().Name)}");
                    }

                    return (T)@object;
                }

                public static T Throws<T>(Action testCode)
                    where T : Exception
                {
                    try
                    {
                        testCode();
                    }
                    catch (Exception exception)
                    {
                        return Thrown<T>(exception);
                    }

                    throw NothingThrown<T>();
                }

                public static T Throws<T>(Func<object?> testCode)
                    where T : Exception
                {
                    try
                    {
                        testCode();
                    }
                    catch (Exception exception)
                    {
                        return Thrown<T>(exception);
                    }

                    throw NothingThrown<T>();
                }

                public static async Task<T> ThrowsAsync<T>(Func<Task> testCode)
                    where T : Exception
                {
                    try
                    {
                        await testCode();
                    }
                    catch (Exception exception)
                    {
                        return Thrown<T>(exception);
                    }

                    throw NothingThrown<T>();
                }

                public static void Fail(string message) => throw new XunitException(message);

                private static T Thrown<T>(Exception exception)
                    where T : Exception
                {
                    if (exception.GetType() == typeof(T))
                    {
                        return (T)exception;
                    }

                    throw new XunitException($"Assert.Throws() failed\nExpected: {typeof(T).Name}\nActual:   {exception.GetType().Name}: {exception.Message}");
                }

                private static XunitException NothingThrown<T>() =>
                    new($"Assert.Throws() failed\nExpected: {typeof(T).Name}\nActual:   nothing was thrown");

                /// <summary>Equal, comparing collections item by item as xUnit does.</summary>
                private static bool Matches(object? expected, object? actual)
                {
                    if (expected is IEnumerable expectedItems and not string && actual is IEnumerable actualItems and not string)
                    {
                        var left = expectedItems.Cast<object?>().ToList();
                        var right = actualItems.Cast<object?>().ToList();
                        return left.Count == right.Count && left.Zip(right).All(pair => Matches(pair.First, pair.Second));
                    }

                    return Equals(expected, actual);
                }

                private static int Count(IEnumerable collection) => collection.Cast<object?>().Count();

                private static string Show(object? value) => value switch
                {
                    null => "null",
                    string text => $"\"{text}\"",
                    char character => $"'{character}'",
                    IEnumerable items => "[" + string.Join(", ", items.Cast<object?>().Take(ShownItems).Select(Show))
                        + (items.Cast<object?>().Skip(ShownItems).Any() ? ", …]" : "]"),
                    IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                    _ => value.ToString() ?? string.Empty,
                };
            }
        }
        """;

    /// <summary>
    /// Whether the code is tests with nothing to run: a [Fact], [Theory], [Test], [TestCase] or [UnityTest], but no top-level
    /// statements and no Main.
    /// </summary>
    public static bool NeedsEntryPoint(IEnumerable<SyntaxTree> trees)
    {
        ArgumentNullException.ThrowIfNull(trees);
        var hasTests = false;
        foreach (var node in trees.SelectMany(tree => tree.GetRoot().DescendantNodes()))
        {
            switch (node)
            {
                case GlobalStatementSyntax:
                    return false;
                case MethodDeclarationSyntax { Identifier.Text: "Main" } method when method.Modifiers.Any(SyntaxKind.StaticKeyword):
                    return false;
                case AttributeSyntax attribute when IsTestAttribute(attribute):
                    hasTests = true;
                    break;
            }
        }

        return hasTests;
    }

    private static bool IsTestAttribute(AttributeSyntax attribute) =>
        attribute.Name.ToString().Split('.')[^1] is "Fact" or "FactAttribute" or "Theory" or "TheoryAttribute"
            or "Test" or "TestAttribute" or "TestCase" or "TestCaseAttribute" or "UnityTest" or "UnityTestAttribute";
}
